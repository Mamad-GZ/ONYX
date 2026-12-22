using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class PawnIoSmbusBackend : ISmbusBackend, IDisposable
{
	public const string ModuleI801 = "SmbusI801.bin";

	public const string ModulePiix4 = "SmbusPIIX4.bin";

	public const string Sha256I801 = "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c";

	public const string Sha256Piix4 = "91f9b4b1c39e3d399ce48477a89d8f6bd3e58a2241064a4daec3a1513dff56e5";

	public const string ResourcePrefix = "rgb.pawnio.";

	private const int MaxModuleBytes = 1048576;

	private readonly IPawnIoDevice _device;

	private readonly Func<string, byte[]?> _moduleBytes;

	private readonly IReadOnlyDictionary<string, string>? _expectedSha256;

	private readonly SmbusProbePlan? _probe;

	private readonly SmbusDimmGen _gen;

	private readonly object _sync = new object();

	private SmbusOpenResult? _openResult;

	private bool _ready;

	private bool _disposed;

	public bool IsReadOnlyProbe => _probe != null;

	public PawnIoModuleKind Module { get; private set; }

	public bool IsPiix4 => Module == PawnIoModuleKind.Piix4;

	public string ControllerId { get; private set; } = string.Empty;

	public string InstalledVersion { get; private set; } = string.Empty;

	public int SleepMode { get; private set; } = -1;

	public int WriteProtection { get; private set; } = -1;

	public int LastNtStatus { get; private set; }

	internal string XferFunctionName { get; set; } = "ioctl_smbus_xfer";

	public PawnIoSmbusBackend(IPawnIoDevice device, Func<string, byte[]?> moduleBytes, SmbusDimmGen gen)
		: this(device, moduleBytes, null, null, gen)
	{
	}

	internal PawnIoSmbusBackend(IPawnIoDevice device, Func<string, byte[]?> moduleBytes, IReadOnlyDictionary<string, string>? expectedSha256Override, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
		: this(device, moduleBytes, expectedSha256Override, null, gen)
	{
	}

	private PawnIoSmbusBackend(IPawnIoDevice device, Func<string, byte[]?> moduleBytes, IReadOnlyDictionary<string, string>? expectedSha256Override, SmbusProbePlan? probe, SmbusDimmGen gen)
	{
		_device = device ?? throw new ArgumentNullException("device");
		_moduleBytes = moduleBytes ?? throw new ArgumentNullException("moduleBytes");
		_expectedSha256 = expectedSha256Override;
		_probe = probe;
		_gen = gen;
	}

	public static PawnIoSmbusBackend CreateReadOnlyProbe(IPawnIoDevice device, Func<string, byte[]?> moduleBytes, SmbusProbePlan plan)
	{
		return new PawnIoSmbusBackend(device, moduleBytes, null, plan ?? throw new ArgumentNullException("plan"), SmbusDimmGen.Unknown);
	}

	internal static PawnIoSmbusBackend CreateReadOnlyProbe(IPawnIoDevice device, Func<string, byte[]?> moduleBytes, SmbusProbePlan plan, IReadOnlyDictionary<string, string> expectedSha256Override)
	{
		return new PawnIoSmbusBackend(device, moduleBytes, expectedSha256Override, plan ?? throw new ArgumentNullException("plan"), SmbusDimmGen.Unknown);
	}

	public static byte[]? EmbeddedModule(string name)
	{
		if ((!(name == "SmbusI801.bin") && !(name == "SmbusPIIX4.bin")) || 1 == 0)
		{
			return null;
		}
		try
		{
			using Stream stream = typeof(PawnIoSmbusBackend).Assembly.GetManifestResourceStream("rgb.pawnio." + name);
			if (stream == null || stream.Length <= 0 || stream.Length > 1048576)
			{
				return null;
			}
			byte[] array = new byte[stream.Length];
			stream.ReadExactly(array);
			return array;
		}
		catch
		{
			return null;
		}
	}

	public SmbusOpenResult Open()
	{
		lock (_sync)
		{
			SmbusOpenResult? openResult = _openResult;
			if (openResult.HasValue)
			{
				return openResult.GetValueOrDefault();
			}
			SmbusOpenResult smbusOpenResult;
			try
			{
				smbusOpenResult = OpenCore();
			}
			catch (Exception ex)
			{
				smbusOpenResult = new SmbusOpenResult(SmbusOpenStatus.Unavailable, "exception " + ex.GetType().Name);
			}
			_openResult = smbusOpenResult;
			_ready = smbusOpenResult.Status == SmbusOpenStatus.Ok;
			if (!_ready)
			{
				SafeClose();
				Module = PawnIoModuleKind.None;
				RgbLog.Once("smbus:pawnio:open", "smbus: pawnio " + ((smbusOpenResult.Status == SmbusOpenStatus.ProgrammingError) ? "programming error: " : "unavailable: ") + smbusOpenResult.Detail);
			}
			else
			{
				RgbLog.Once("smbus:pawnio:open", "smbus: pawnio open " + smbusOpenResult.Detail);
			}
			return smbusOpenResult;
		}
	}

	private SmbusOpenResult OpenCore()
	{
		if (_disposed)
		{
			return Unavailable("disposed");
		}
		string text = _device.InstalledVersion();
		if (string.IsNullOrWhiteSpace(text))
		{
			return Unavailable("pawnio not installed");
		}
		InstalledVersion = text.Trim();
		if (!TryVerifiedModule("SmbusI801.bin", out byte[] bytes, out string why) || !TryVerifiedModule("SmbusPIIX4.bin", out byte[] bytes2, out why))
		{
			return Unavailable(why);
		}
		PawnIoOpenResult pawnIoOpenResult = _device.Open();
		if (pawnIoOpenResult != PawnIoOpenResult.Ok)
		{
			return Unavailable("device open " + pawnIoOpenResult);
		}
		PawnIoModuleKind pawnIoModuleKind = PawnIoModuleKind.I801;
		int status = _device.LoadModule(bytes);
		PawnIoLoadOutcome pawnIoLoadOutcome = PawnIoCells.ClassifyLoad(status);
		if (pawnIoLoadOutcome == PawnIoLoadOutcome.NoController)
		{
			_device.Close();
			pawnIoOpenResult = _device.Open();
			if (pawnIoOpenResult != PawnIoOpenResult.Ok)
			{
				return Unavailable("device reopen " + pawnIoOpenResult);
			}
			pawnIoModuleKind = PawnIoModuleKind.Piix4;
			status = _device.LoadModule(bytes2);
			pawnIoLoadOutcome = PawnIoCells.ClassifyLoad(status);
			if (pawnIoLoadOutcome == PawnIoLoadOutcome.NoController)
			{
				return Unavailable("no supported smbus controller " + PawnIoCells.Describe(status));
			}
		}
		if (pawnIoLoadOutcome != PawnIoLoadOutcome.Loaded)
		{
			return Unavailable("module load " + ModuleName(pawnIoModuleKind) + " " + PawnIoCells.Describe(status));
		}
		Module = pawnIoModuleKind;
		Span<ulong> span = stackalloc ulong[1];
		span.Clear();
		Span<ulong> output = stackalloc ulong[3];
		status = _device.Execute("ioctl_identity", span, output, out var returnedCells);
		if (status < 0)
		{
			return FromStatus(status, "identity");
		}
		if (returnedCells != 3)
		{
			return Programming("identity returned " + returnedCells + " cells");
		}
		string text2 = PawnIoCells.DecodeAscii(output[0]);
		string b = ((pawnIoModuleKind == PawnIoModuleKind.I801) ? "i801" : "PIIX4");
		if (!string.Equals(text2, b, StringComparison.Ordinal))
		{
			return Programming("identity '" + text2 + "' for module " + ModuleName(pawnIoModuleKind));
		}
		(ushort, ushort, ushort, ushort) tuple = PawnIoCells.DecodePciIds(output[2]);
		ControllerId = PawnIoCells.FormatControllerId(tuple.Item1, tuple.Item2);
		if (!PawnIoCells.IsDramController(tuple.Item1, tuple.Item2))
		{
			return Unavailable("controller not allowlisted " + ControllerId);
		}
		if (pawnIoModuleKind == PawnIoModuleKind.Piix4 && output[1] != 2816)
		{
			return Unavailable("piix4 base 0x" + output[1].ToString("X"));
		}
		Span<ulong> span2 = stackalloc ulong[3];
		span2.Clear();
		Span<ulong> output2 = stackalloc ulong[5];
		status = _device.Execute(XferFunctionName, span2, output2, out var returnedCells2);
		if (status != -1073741789)
		{
			return Programming("positive control " + PawnIoCells.Describe(status));
		}
		Span<ulong> span3 = stackalloc ulong[1] { 2uL };
		status = _device.Execute("ioctl_set_sleep_mode", span3, Span<ulong>.Empty, out returnedCells2);
		if (status < 0)
		{
			return Unavailable("sleep mode 2 refused " + PawnIoCells.Describe(status));
		}
		SleepMode = 2;
		if (pawnIoModuleKind == PawnIoModuleKind.I801)
		{
			Span<ulong> output3 = stackalloc ulong[1];
			status = _device.Execute("ioctl_write_protection", ReadOnlySpan<ulong>.Empty, output3, out returnedCells);
			WriteProtection = ((status >= 0 && returnedCells == 1) ? ((int)(output3[0] & 1)) : (-1));
		}
		return new SmbusOpenResult(SmbusOpenStatus.Ok, "pawnio " + InstalledVersion + " module " + ModuleName(pawnIoModuleKind) + " controller " + ControllerId + " sleep " + SleepMode + " wp " + WriteProtection);
	}

	public TxResult Xfer(byte addr7, in SmbusOp op, Span<byte> readInto, out int readLen)
	{
		readLen = 0;
		SmbusProbePlan probe = _probe;
		if (probe != null)
		{
			if (op.Write || op.Protocol != SmbusProtocol.ByteData || addr7 > 127 || SmbusProbeHardDeny.Denies(addr7) || (Invariant1.IsCoreDenied(addr7) && (!probe.Ddr5 || addr7 < 24 || addr7 > 27)) || !probe.Allows(addr7, op.Command))
			{
				return TxResult.Denied;
			}
		}
		else if (addr7 > 127 || (Invariant1.IsCoreDenied(addr7) && !SmbusCorsairDdr5Window.Opens(addr7, _gen)) || SmbusDenylist.Denies(addr7, op.Write, op.Protocol, _gen) || !SmbusAllowlist.Allows(addr7, op.Write, _gen))
		{
			return TxResult.Denied;
		}
		SmbusProtocol protocol = op.Protocol;
		if (((uint)(protocol - 2) > 1u && protocol != SmbusProtocol.BlockData) || 1 == 0)
		{
			return TxResult.Denied;
		}
		lock (_sync)
		{
			if (!_ready || _disposed)
			{
				return TxResult.TransportClosed;
			}
			Span<ulong> span = stackalloc ulong[9];
			if (!PawnIoCells.TryPackXfer(addr7, in op, span))
			{
				return TxResult.ProgrammingError;
			}
			if (!op.Write && readInto.Length < op.ReadLen)
			{
				return TxResult.ProgrammingError;
			}
			Span<ulong> span2 = stackalloc ulong[5];
			int status = (LastNtStatus = _device.Execute(XferFunctionName, span, span2, out var returnedCells));
			TxResult txResult = PawnIoCells.ClassifyXfer(status);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			if (returnedCells != 5)
			{
				return TxResult.ProgrammingError;
			}
			if (op.Write)
			{
				return TxResult.Ok;
			}
			return PawnIoCells.DecodeRead(in op, IsPiix4, span2, readInto.Slice(0, op.ReadLen), out readLen);
		}
	}

	public TxResult PortQuery(out int port)
	{
		port = -1;
		lock (_sync)
		{
			if (!_ready || _disposed)
			{
				return TxResult.TransportClosed;
			}
			if (!IsPiix4)
			{
				return TxResult.ProgrammingError;
			}
			return PortSelCall(ulong.MaxValue, out port);
		}
	}

	public TxResult PortSelect(int port)
	{
		if ((port != 0 && (uint)(port - 2) > 2u) || 1 == 0)
		{
			return TxResult.ProgrammingError;
		}
		lock (_sync)
		{
			if (!_ready || _disposed)
			{
				return TxResult.TransportClosed;
			}
			if (!IsPiix4)
			{
				return TxResult.ProgrammingError;
			}
			int previous;
			return PortSelCall((ulong)port, out previous);
		}
	}

	private TxResult PortSelCall(ulong arg, out int previous)
	{
		previous = -1;
		Span<ulong> span = stackalloc ulong[1] { arg };
		Span<ulong> output = stackalloc ulong[1];
		int status = (LastNtStatus = _device.Execute("ioctl_piix4_port_sel", span, output, out var returnedCells));
		TxResult txResult = PawnIoCells.ClassifyXfer(status);
		if (txResult != TxResult.Ok)
		{
			return txResult;
		}
		if (returnedCells != 1 || output[0] > 4)
		{
			return TxResult.ProgrammingError;
		}
		previous = (int)output[0];
		return TxResult.Ok;
	}

	public void Dispose()
	{
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			_ready = false;
			SafeClose();
			try
			{
				_device.Dispose();
			}
			catch
			{
			}
		}
	}

	private bool TryVerifiedModule(string name, out byte[] bytes, out string why)
	{
		bytes = Array.Empty<byte>();
		byte[] array;
		try
		{
			array = _moduleBytes(name);
		}
		catch
		{
			array = null;
		}
		if (array == null || array.Length == 0 || array.Length > 1048576)
		{
			why = "module resource missing " + name;
			return false;
		}
		string b = ExpectedSha256(name);
		if (!string.Equals(Convert.ToHexString(SHA256.HashData(array)), b, StringComparison.OrdinalIgnoreCase))
		{
			why = "module hash mismatch " + name;
			return false;
		}
		bytes = array;
		why = string.Empty;
		return true;
	}

	private string ExpectedSha256(string name)
	{
		if (_expectedSha256 != null && _expectedSha256.TryGetValue(name, out string value))
		{
			return value;
		}
		if (!(name == "SmbusI801.bin"))
		{
			return "91f9b4b1c39e3d399ce48477a89d8f6bd3e58a2241064a4daec3a1513dff56e5";
		}
		return "a0f7d066e7efda28c0e754c1f52dbd8dc280d388ba8575b514a80cb67490530c";
	}

	private void SafeClose()
	{
		try
		{
			_device.Close();
		}
		catch
		{
		}
	}

	private static string ModuleName(PawnIoModuleKind k)
	{
		if (k != PawnIoModuleKind.Piix4)
		{
			return "i801";
		}
		return "piix4";
	}

	private static SmbusOpenResult Unavailable(string detail)
	{
		return new SmbusOpenResult(SmbusOpenStatus.Unavailable, detail);
	}

	private static SmbusOpenResult Programming(string detail)
	{
		return new SmbusOpenResult(SmbusOpenStatus.ProgrammingError, detail);
	}

	private static SmbusOpenResult FromStatus(int st, string what)
	{
		if (PawnIoCells.ClassifyXfer(st) != TxResult.ProgrammingError)
		{
			return Unavailable(what + " " + PawnIoCells.Describe(st));
		}
		return Programming(what + " " + PawnIoCells.Describe(st));
	}

	TxResult ISmbusBackend.Xfer(byte addr7, in SmbusOp op, Span<byte> readInto, out int readLen)
	{
		return Xfer(addr7, in op, readInto, out readLen);
	}
}
