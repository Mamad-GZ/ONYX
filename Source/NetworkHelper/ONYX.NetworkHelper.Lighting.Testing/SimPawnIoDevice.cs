using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class SimPawnIoDevice : IPawnIoDevice, IDisposable
{
	public static readonly byte[] DefaultI801Image = Encoding.ASCII.GetBytes("SIM-PAWNIO-MODULE SmbusI801 0.2.11");

	public static readonly byte[] DefaultPiix4Image = Encoding.ASCII.GetBytes("SIM-PAWNIO-MODULE SmbusPIIX4 0.2.11");

	public const ulong DefaultIntelPci = 9867123190673932422uL;

	public const ulong DefaultAmdPci = 9833346193366388770uL;

	public const ulong DefaultIntelBase = 61344uL;

	private static readonly HashSet<string> I801Exports = new HashSet<string>(StringComparer.Ordinal) { "ioctl_identity", "ioctl_smbus_xfer", "ioctl_set_sleep_mode", "ioctl_write_protection", "ioctl_clock_freq" };

	private static readonly HashSet<string> Piix4Exports = new HashSet<string>(StringComparer.Ordinal) { "ioctl_identity", "ioctl_smbus_xfer", "ioctl_set_sleep_mode", "ioctl_piix4_port_sel", "ioctl_clock_freq" };

	private readonly RgbTrace? _trace;

	public SimChipset Chipset { get; set; }

	public byte[] I801Image { get; set; } = DefaultI801Image;

	public byte[] Piix4Image { get; set; } = DefaultPiix4Image;

	public string? Installed { get; set; } = "2.2.0.0";

	public PawnIoOpenResult OpenResult { get; set; }

	public int? LoadStatusOverride { get; set; }

	public ulong? IdentityPci { get; set; }

	public ulong? IdentityBase { get; set; }

	public string? IdentityAscii { get; set; }

	public bool WriteProtect { get; set; } = true;

	public bool ProbeRules { get; set; }

	public SmbusDimmGen Gen { get; set; } = SmbusDimmGen.Ddr4;

	public int Port { get; set; }

	public bool AuxSelected { get; private set; }

	public bool DirtyValueCell { get; set; }

	public Dictionary<string, int> ForceStatus { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

	public Queue<int> XferStatus { get; } = new Queue<int>();

	public Dictionary<byte, SimPawnSmbusDevice> Devices { get; } = new Dictionary<byte, SimPawnSmbusDevice>();

	public List<SimPawnCall> Calls { get; } = new List<SimPawnCall>();

	public List<ulong> PortSelArgs { get; } = new List<ulong>();

	public bool IsOpen { get; private set; }

	public SimChipset Loaded { get; private set; }

	public int SleepMode { get; private set; }

	public int OpenCount { get; private set; }

	public int CloseCount { get; private set; }

	public int LoadCount { get; private set; }

	public int ExecCount { get; private set; }

	public int ClockChangeAttempts { get; private set; }

	public int DeniedReached { get; private set; }

	public int NativeCalls => LoadCount + ExecCount;

	public SimPawnIoDevice(RgbTrace? trace = null, SimChipset chipset = SimChipset.Intel)
	{
		_trace = trace;
		Chipset = chipset;
	}

	public SimPawnSmbusDevice AddDevice(byte addr7)
	{
		SimPawnSmbusDevice simPawnSmbusDevice = new SimPawnSmbusDevice();
		Devices[addr7] = simPawnSmbusDevice;
		return simPawnSmbusDevice;
	}

	public SimPawnCall? LastExec(string function)
	{
		for (int num = Calls.Count - 1; num >= 0; num--)
		{
			if (Calls[num].Kind == "exec" && Calls[num].Function == function)
			{
				return Calls[num];
			}
		}
		return null;
	}

	public IReadOnlyList<string> Labels()
	{
		return Calls.Select((SimPawnCall c) => c.Label).ToArray();
	}

	public string? InstalledVersion()
	{
		return Installed;
	}

	public PawnIoOpenResult Open()
	{
		OpenCount++;
		Record("open", "", Array.Empty<byte>(), 0, 0, Array.Empty<byte>());
		if (IsOpen)
		{
			return PawnIoOpenResult.Failed;
		}
		if (OpenResult != PawnIoOpenResult.Ok)
		{
			return OpenResult;
		}
		IsOpen = true;
		Loaded = SimChipset.None;
		return PawnIoOpenResult.Ok;
	}

	public int LoadModule(ReadOnlySpan<byte> image)
	{
		LoadCount++;
		int num = LoadCore(image);
		Record("load", "", image.ToArray(), 0, num, Array.Empty<byte>());
		return num;
	}

	private int LoadCore(ReadOnlySpan<byte> image)
	{
		if (!IsOpen)
		{
			return -1073741816;
		}
		if (Loaded != SimChipset.None)
		{
			return -1073741811;
		}
		int? loadStatusOverride = LoadStatusOverride;
		if (loadStatusOverride.HasValue)
		{
			return loadStatusOverride.GetValueOrDefault();
		}
		SimChipset simChipset = (image.SequenceEqual(I801Image) ? SimChipset.Intel : (image.SequenceEqual(Piix4Image) ? SimChipset.Amd : SimChipset.None));
		if (simChipset == SimChipset.None)
		{
			return -1073740760;
		}
		if (simChipset != Chipset)
		{
			return -1073741637;
		}
		Loaded = simChipset;
		SleepMode = 0;
		return 0;
	}

	public int Execute(string function, ReadOnlySpan<ulong> input, Span<ulong> output, out int returnedCells)
	{
		returnedCells = 0;
		if (output.Length > 64 || !PawnIoCells.TryBuildExecuteInput(function, input, out byte[] buffer))
		{
			Record("refused", function ?? "", Array.Empty<byte>(), 0, -1073741811, Array.Empty<byte>());
			return -1073741811;
		}
		if (!IsOpen)
		{
			Record("exec", function, buffer, output.Length * 8, -1073741816, Array.Empty<byte>());
			return -1073741816;
		}
		byte[] array = new byte[output.Length * 8];
		int num = DispatchRaw(buffer, array, out var returnedBytes);
		if (num >= 0)
		{
			PawnIoCells.CellsFromBytes(array, output);
			returnedCells = returnedBytes / 8;
		}
		Record("exec", function, buffer, array.Length, num, (num >= 0) ? array : Array.Empty<byte>());
		return num;
	}

	public int DispatchRaw(ReadOnlySpan<byte> input, Span<byte> output, out int returnedBytes)
	{
		returnedBytes = 0;
		ExecCount++;
		if (Loaded == SimChipset.None)
		{
			return -1073741811;
		}
		if (input.Length < 32)
		{
			return -1073741811;
		}
		ReadOnlySpan<byte> span = input.Slice(0, 32);
		int num = span.IndexOf<byte>(0);
		if (num < 0)
		{
			return -1073741811;
		}
		string text = Encoding.ASCII.GetString(span.Slice(0, num));
		if (!text.StartsWith("ioctl_", StringComparison.Ordinal))
		{
			return -1073741811;
		}
		if ((input.Length - 32) % 8 != 0 || output.Length % 8 != 0)
		{
			return -1073741811;
		}
		if (!((Loaded == SimChipset.Intel) ? I801Exports : Piix4Exports).Contains(text))
		{
			return -1073741772;
		}
		int num2 = (input.Length - 32) / 8;
		int outCount = output.Length / 8;
		ulong[] array = new ulong[num2];
		PawnIoCells.CellsFromBytes(input.Slice(32), array);
		byte[] sys = new byte[Math.Max(input.Length, output.Length)];
		input.CopyTo(sys);
		_trace?.Add("pawnio " + text);
		int num3 = (ForceStatus.TryGetValue(text, out var value) ? value : RunFunction(text, array, outCount, Put));
		if (num3 >= 0)
		{
			sys.AsSpan(0, output.Length).CopyTo(output);
			returnedBytes = output.Length;
		}
		return num3;
		void Put(int k, ulong v)
		{
			if (k < outCount)
			{
				BinaryPrimitives.WriteUInt64LittleEndian(sys.AsSpan(8 * k, 8), v);
			}
		}
	}

	private int RunFunction(string name, ulong[] inp, int outCount, Action<int, ulong> put)
	{
		switch (name)
		{
		case "ioctl_identity":
		{
			if (outCount != 3)
			{
				return -1073741811;
			}
			bool flag = Loaded == SimChipset.Intel;
			put(0, PawnIoCells.PackAscii(IdentityAscii ?? (flag ? "i801" : "PIIX4")));
			put(1, (ulong)(((long?)IdentityBase) ?? ((long)(flag ? 61344 : 2816))));
			put(2, (ulong)(((long?)IdentityPci) ?? (flag ? (-8579620883035619194L) : (-8613397880343162846L))));
			return 0;
		}
		case "ioctl_set_sleep_mode":
			if (inp.Length != 1 || inp[0] > 2)
			{
				return -1073741811;
			}
			SleepMode = (int)inp[0];
			return 0;
		case "ioctl_write_protection":
			if (outCount < 1)
			{
				return -1073741789;
			}
			put(0, (ulong)(WriteProtect ? 1 : 0));
			return 0;
		case "ioctl_piix4_port_sel":
			if (inp.Length != 1 || outCount < 1)
			{
				return -1073741811;
			}
			PortSelArgs.Add(inp[0]);
			if (inp[0] == ulong.MaxValue)
			{
				put(0, (ulong)Port);
				return 0;
			}
			if (inp[0] > 4)
			{
				return -1073741811;
			}
			put(0, (ulong)Port);
			if (inp[0] == 1)
			{
				AuxSelected = true;
			}
			else
			{
				Port = (int)inp[0];
			}
			return 0;
		case "ioctl_clock_freq":
			if (inp.Length != 1 || outCount < 1)
			{
				return -1073741811;
			}
			if (inp[0] != ulong.MaxValue)
			{
				ClockChangeAttempts++;
			}
			put(0, 100000uL);
			return 0;
		case "ioctl_smbus_xfer":
			return Xfer(inp, outCount, put);
		default:
			return -1073741772;
		}
	}

	private int Xfer(ulong[] inp, int outCount, Action<int, ulong> put)
	{
		if (inp.Length < 4)
		{
			return -1073741789;
		}
		if (inp.Length > 9 || outCount > 5)
		{
			return -1073741811;
		}
		ulong num = inp[0];
		ulong num2 = inp[1];
		ulong num3 = inp[2];
		ulong num4 = inp[3];
		if (num > 127 || num2 > 1 || num3 > 255 || num4 > 8)
		{
			return -1073741811;
		}
		bool flag = num2 == 1;
		SmbusProtocol smbusProtocol = (SmbusProtocol)num4;
		bool num5;
		if (!ProbeRules)
		{
			if ((!Invariant1.IsCoreDenied((byte)num) || SmbusCorsairDdr5Window.Opens((byte)num, Gen)) && !SmbusDenylist.Denies((byte)num, !flag, smbusProtocol, Gen))
			{
				num5 = !SmbusAllowlist.Allows((byte)num, !flag, Gen);
				goto IL_00ba;
			}
		}
		else if (flag && smbusProtocol == SmbusProtocol.ByteData)
		{
			num5 = SmbusProbeHardDeny.Denies((byte)num);
			goto IL_00ba;
		}
		goto IL_00bc;
		IL_00ce:
		bool flag3;
		if (Loaded == SimChipset.Intel)
		{
			bool flag2 = (((uint)smbusProtocol <= 5u || (uint)(smbusProtocol - 7) <= 1u) ? true : false);
			flag3 = flag2;
		}
		else
		{
			bool flag2 = (((uint)smbusProtocol <= 3u || smbusProtocol == SmbusProtocol.BlockData) ? true : false);
			flag3 = flag2;
		}
		if (!flag3)
		{
			return -1073741637;
		}
		switch (smbusProtocol)
		{
		case SmbusProtocol.ByteData:
		case SmbusProtocol.WordData:
		case SmbusProtocol.BlockData:
		case SmbusProtocol.I2cBlockData:
			flag3 = true;
			break;
		default:
			flag3 = false;
			break;
		}
		if (!flag3)
		{
			return -1073741637;
		}
		if (XferStatus.Count > 0)
		{
			int num6 = XferStatus.Dequeue();
			if (num6 < 0)
			{
				return num6;
			}
		}
		if (!Devices.TryGetValue((byte)num, out SimPawnSmbusDevice value))
		{
			return -1073741810;
		}
		int num7 = (int)num3;
		switch (smbusProtocol)
		{
		case SmbusProtocol.ByteData:
			if (flag)
			{
				if (outCount < 1)
				{
					return -1073741789;
				}
				value.Reads++;
				put(0, (ulong)((DirtyValueCell ? (-6510615555426900736L) : 0) | value.Regs[num7]));
				return 0;
			}
			if (inp.Length < 5 || inp[4] > 255)
			{
				return -1073741811;
			}
			value.Regs[num7] = (byte)inp[4];
			value.Writes.Add("b " + num7.ToString("X2") + " " + inp[4].ToString("X2"));
			return 0;
		case SmbusProtocol.WordData:
			if (flag)
			{
				if (outCount < 1)
				{
					return -1073741789;
				}
				value.Reads++;
				ulong num9 = (ulong)(value.Regs[num7] | (value.Regs[(num7 + 1) & 0xFF] << 8));
				put(0, (ulong)(DirtyValueCell ? 6510615555426877440L : 0) | num9);
				return 0;
			}
			if (inp.Length < 5 || inp[4] > 65535)
			{
				return -1073741811;
			}
			value.Regs[num7] = (byte)inp[4];
			value.Regs[(num7 + 1) & 0xFF] = (byte)(inp[4] >> 8);
			value.Writes.Add("w " + num7.ToString("X2") + " " + inp[4].ToString("X4"));
			return 0;
		case SmbusProtocol.BlockData:
		{
			if (flag)
			{
				if (outCount != 5)
				{
					return -1073741789;
				}
				byte[] array2 = value.BlockReply ?? Array.Empty<byte>();
				if (array2.Length < 1 || array2.Length > 32)
				{
					return -1073741434;
				}
				value.Reads++;
				PutBlock(Loaded == SimChipset.Amd, array2, put);
				return 0;
			}
			if (inp.Length != 9)
			{
				return -1073741811;
			}
			Span<byte> span = stackalloc byte[40];
			for (int j = 0; j < 5; j++)
			{
				BinaryPrimitives.WriteUInt64LittleEndian(span.Slice(8 * j, 8), inp[4 + j]);
			}
			byte b = span[0];
			if (b < 1 || b > 32)
			{
				return -1073741811;
			}
			value.Writes.Add("k " + num7.ToString("X2") + " " + RgbTest.ToHex(span.Slice(1, b)));
			return 0;
		}
		default:
		{
			if (!flag || inp.Length < 5 || inp[4] < 1 || inp[4] > 32 || outCount != 5)
			{
				return -1073741811;
			}
			int num8 = (int)inp[4];
			byte[] array = new byte[num8];
			for (int i = 0; i < num8; i++)
			{
				array[i] = value.Regs[(num7 + i) & 0xFF];
			}
			PutBlock(piix4: false, array, put);
			return 0;
		}
		}
		IL_00bc:
		DeniedReached++;
		goto IL_00ce;
		IL_00ba:
		if (num5)
		{
			goto IL_00bc;
		}
		goto IL_00ce;
	}

	private static void PutBlock(bool piix4, byte[] data, Action<int, ulong> put)
	{
		Span<byte> span = stackalloc byte[40];
		span.Clear();
		if (piix4)
		{
			span[0] = (byte)data.Length;
			data.AsSpan().CopyTo(span.Slice(1));
		}
		else
		{
			BinaryPrimitives.WriteUInt64LittleEndian(span.Slice(0, 8), (ulong)data.Length);
			data.AsSpan().CopyTo(span.Slice(8));
		}
		for (int i = 0; i < 5; i++)
		{
			put(i, BinaryPrimitives.ReadUInt64LittleEndian(span.Slice(8 * i, 8)));
		}
	}

	public void Close()
	{
		CloseCount++;
		Record("close", "", Array.Empty<byte>(), 0, 0, Array.Empty<byte>());
		IsOpen = false;
		Loaded = SimChipset.None;
	}

	public void Dispose()
	{
		if (IsOpen)
		{
			Close();
		}
	}

	private void Record(string kind, string function, byte[] input, int outBytes, int status, byte[] output)
	{
		Calls.Add(new SimPawnCall(kind, function, input, outBytes, status, output));
		bool flag;
		switch (kind)
		{
		case "open":
		case "close":
		case "load":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			_trace?.Add("pawnio " + kind);
		}
	}
}
