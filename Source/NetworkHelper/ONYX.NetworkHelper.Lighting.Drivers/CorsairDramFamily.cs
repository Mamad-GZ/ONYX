using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class CorsairDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	internal enum Path
	{
		None,
		Ddr4,
		Ddr5
	}

	private enum Step
	{
		Value,
		Absent,
		Abort
	}

	public const byte FirstAddress = 88;

	public const byte LastAddress = 95;

	public const byte FirstAddressDdr5 = 24;

	public const byte LastAddressDdr5 = 27;

	public const int Ddr5FrameSlots = 12;

	public const int FormFactorDimm = 9;

	public const int MemoryTypeDdr4 = 26;

	public const int MemoryTypeDdr5 = 34;

	public const int DetectGapMs = 10;

	public const int InfoRetryDelayMs = 10;

	public const string ReasonOk = "ok";

	public const string ReasonNoCorsair = "no_corsair";

	public const string ReasonNotDdr4 = "not_ddr4";

	public const string ReasonUnknown = "unknown";

	public const string ReasonDdr5NotRgb = "ddr5_not_rgb";

	public const string AbortMutex = "mutex";

	public const string AbortHeld = "held";

	public const string AbortClosed = "closed";

	public const string AbortRate = "rate";

	public const string AbortBug = "bug";

	private const byte RegFamily = 67;

	private const byte RegProtocol = 68;

	private static readonly SmbusBatch InfoStart = new SmbusBatch(SmbusOp.WriteByteData(97, 0), SmbusOp.WriteByteData(33, 0));

	private static readonly SmbusBatch ReadFour = new SmbusBatch(SmbusOp.ReadByteData(64), SmbusOp.ReadByteData(64), SmbusOp.ReadByteData(64), SmbusOp.ReadByteData(64));

	private static readonly RgbDeviceCaps BindCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private readonly object _sync = new object();

	private readonly Dictionary<byte, SmbusDeviceHandle> _handles = new Dictionary<byte, SmbusDeviceHandle>();

	private readonly HashSet<byte> _givenUp = new HashSet<byte>();

	private readonly HashSet<byte> _failed = new HashSet<byte>();

	private readonly HashSet<byte> _reported = new HashSet<byte>();

	private readonly Dictionary<byte, int> _crcStrikes = new Dictionary<byte, int>();

	public const int CrcStrikesMax = 3;

	public RgbFamily Family => RgbFamily.CorsairDram;

	public string? LastAbort { get; private set; }

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		return GatePath(facts?.Smbios, out reason) != Path.None;
	}

	internal static Path GatePath(SmbiosInfo? smbios, out string reason)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			reason = "unknown";
			return Path.None;
		}
		if (readOnlyList.Any((SmbiosMemory m) => LegacyCorsairDramFamily.IsRgbPart(m.PartNumber)))
		{
			reason = "legacy_protocol";
			return Path.None;
		}
		bool flag = false;
		foreach (SmbiosMemory item in readOnlyList)
		{
			if (IsCorsairModule(item, logUnmatched: true))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			reason = "no_corsair";
			return Path.None;
		}
		if (readOnlyList.Any((SmbiosMemory m) => IsCorsairModule(m, logUnmatched: false) && DramIdentity.CorsairGenerationConflicts(m)))
		{
			reason = "unknown";
			return Path.None;
		}
		bool flag2 = true;
		bool flag3 = false;
		foreach (SmbiosMemory item2 in readOnlyList)
		{
			if (item2.MemoryType != 26)
			{
				flag2 = false;
				if (item2.MemoryType != 34)
				{
					flag3 = true;
				}
			}
		}
		if (!flag2)
		{
			if (!flag3 && readOnlyList.All((SmbiosMemory m) => m.MemoryType == 34))
			{
				if (Ddr5Gate(smbios))
				{
					reason = "ok";
					return Path.Ddr5;
				}
				reason = "ddr5_not_rgb";
				return Path.None;
			}
			reason = (flag3 ? "unknown" : "not_ddr4");
			return Path.None;
		}
		reason = "ok";
		return Path.Ddr4;
	}

	public static bool Ddr5Gate(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		if (!readOnlyList.All((SmbiosMemory m) => m.MemoryType == 34 && m.FormFactor == 9) || readOnlyList.Any((SmbiosMemory m) => IsCorsairModule(m, logUnmatched: false) && DramIdentity.CorsairGenerationConflicts(m)))
		{
			return false;
		}
		return readOnlyList.Any((SmbiosMemory m) => IsCorsairModule(m, logUnmatched: false) && !m.PartNumber.Trim().StartsWith("CMK", StringComparison.OrdinalIgnoreCase) && !m.PartNumber.Trim().StartsWith("CMS", StringComparison.OrdinalIgnoreCase));
	}

	public static bool IsDdr5Model(CorsairDramModel? m)
	{
		if ((object)m != null)
		{
			if ((object)m != CorsairDramModels.DominatorPlatinumDdr5 && (object)m != CorsairDramModels.VengeanceDdr5 && (object)m != CorsairDramModels.DominatorTitaniumDdr5 && (object)m != CorsairDramModels.VengeanceShugoDdr5)
			{
				return (object)m == CorsairDramModels.VengeanceRsDdr5;
			}
			return true;
		}
		return false;
	}

	public static string SmbiosClass(SmbiosInfo? smbios)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return "unknown";
		}
		if (!readOnlyList.Any((SmbiosMemory m) => IsCorsairModule(m, logUnmatched: false)))
		{
			return "none";
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (SmbiosMemory item in readOnlyList)
		{
			if (item.MemoryType == 26)
			{
				num++;
			}
			else if (item.MemoryType == 34)
			{
				num2++;
			}
			else
			{
				num3++;
			}
		}
		if (num3 > 0)
		{
			return "unknown";
		}
		if (readOnlyList.Any((SmbiosMemory m) => IsCorsairModule(m, logUnmatched: false) && DramIdentity.CorsairGenerationConflicts(m)))
		{
			return "corsair_mixed";
		}
		if (num2 == 0)
		{
			return "corsair_ddr4";
		}
		if (num == 0)
		{
			if (!Ddr5Gate(smbios))
			{
				return "corsair_ddr5_other";
			}
			return "corsair_ddr5";
		}
		return "corsair_mixed";
	}

	public static bool IsCorsairModule(SmbiosMemory m, bool logUnmatched)
	{
		if ((object)m == null || !PartMatches(m.PartNumber))
		{
			return false;
		}
		if (ManufacturerMatches(m.Manufacturer))
		{
			return true;
		}
		if (DramIdentity.CorsairRgbFallback(m))
		{
			if (logUnmatched)
			{
				string text = Clean(m.PartNumber);
				RgbLog.Once("corsair:part-fallback:" + text, "corsair: unknown smbios manufacturer, RGB SKU " + text + "; controller identity required");
			}
			return true;
		}
		if (logUnmatched)
		{
			string text2 = m.Manufacturer ?? "";
			RgbLog.Once("corsair:mfr:" + text2, "corsair: smbios manufacturer not matched \"" + Clean(text2) + "\" part \"" + Clean(m.PartNumber) + "\"");
		}
		return false;
	}

	public static bool PartMatches(string? part)
	{
		return part?.Trim().StartsWith("CM", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public static bool ManufacturerMatches(string? manufacturer)
	{
		if (manufacturer == null)
		{
			return false;
		}
		string text = manufacturer.Trim();
		if (text.Contains("corsair", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (string.Equals(text, "029E", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!text.StartsWith("7F7F9E", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		for (int i = 6; i < text.Length; i++)
		{
			if (text[i] != '0')
			{
				return false;
			}
		}
		return true;
	}

	public static CorsairDramModel? FallbackModel(SmbiosInfo? smbios)
	{
		string text = null;
		foreach (SmbiosMemory item in smbios?.Memory ?? Array.Empty<SmbiosMemory>())
		{
			if (IsCorsairModule(item, logUnmatched: false))
			{
				string text2 = item.PartNumber.Trim();
				if (text2.Length < 3)
				{
					return null;
				}
				string text3 = text2.Substring(0, 3).ToUpperInvariant();
				if (text == null)
				{
					text = text3;
				}
				else if (text != text3)
				{
					return null;
				}
			}
		}
		return CorsairDramModels.ByPartPrefix(text);
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null)
		{
			return Array.Empty<IRgbDevice>();
		}
		Path path = GatePath(facts.Smbios, out string reason);
		int num;
		switch (path)
		{
		case Path.None:
			RgbLog.Once("corsair:detect:gate:" + reason, "corsair: detect skipped, smbios gate " + reason);
			return Array.Empty<IRgbDevice>();
		default:
			num = 3;
			break;
		case Path.Ddr4:
			num = 1;
			break;
		}
		SmbusDimmGen smbusDimmGen = (SmbusDimmGen)num;
		if (bus.Generation != smbusDimmGen)
		{
			RgbLog.Once("corsair:detect:gen", "corsair: detect skipped, bus generation " + bus.Generation.ToString() + " != " + smbusDimmGen);
			return Array.Empty<IRgbDevice>();
		}
		if (bus.Closed)
		{
			LastAbort = "closed";
			return Array.Empty<IRgbDevice>();
		}
		string text = SmbiosClass(facts.Smbios);
		CorsairDramModel fallback = ((path == Path.Ddr4) ? FallbackModel(facts.Smbios) : null);
		byte b = (byte)((path == Path.Ddr4) ? 88 : 24);
		byte b2 = (byte)((path == Path.Ddr4) ? 95 : 27);
		List<IRgbDevice> list = new List<IRgbDevice>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(ctx.CanDetectRam);
		try
		{
			if (!detectionScope.Allowed)
			{
				LastAbort = "held";
				return list;
			}
			bus.BeginDetectionPass();
			for (int i = b; i <= b2; i++)
			{
				byte addr = (byte)i;
				string text2 = SessionLatch(addr);
				if (text2 != null)
				{
					stringBuilder.Append(' ').Append(addr.ToString("X2")).Append('=')
						.Append(text2);
					continue;
				}
				if (flag)
				{
					ctx.Clock.Sleep(10);
				}
				flag = true;
				byte value;
				string note;
				switch (ProbeRead(bus, addr, 67, out value, out note))
				{
				case Step.Abort:
					return AbortPass(note, addr, stringBuilder);
				case Step.Absent:
					stringBuilder.Append(' ').Append(addr.ToString("X2")).Append('=')
						.Append(note);
					continue;
				}
				bool flag3;
				if (path == Path.Ddr5)
				{
					bool flag2 = (uint)(value - 26) <= 1u;
					flag3 = !flag2;
				}
				else
				{
					bool flag2 = (uint)(value - 26) <= 2u;
					flag3 = !flag2;
				}
				if (flag3)
				{
					stringBuilder.Append(' ').Append(addr.ToString("X2")).Append("=43:")
						.Append(value.ToString("X2"));
					continue;
				}
				byte value2;
				switch (ProbeRead(bus, addr, 68, out value2, out note))
				{
				case Step.Abort:
					return AbortPass(note, addr, stringBuilder);
				case Step.Absent:
					stringBuilder.Append(' ').Append(addr.ToString("X2")).Append('=')
						.Append(value.ToString("X2"))
						.Append('/')
						.Append(note);
					continue;
				}
				if (path == Path.Ddr5)
				{
					bool flag2 = ((value2 == 1 || value2 == 4) ? true : false);
					flag3 = !flag2;
				}
				else
				{
					bool flag2 = ((value2 == 1 || (uint)(value2 - 3) <= 1u) ? true : false);
					flag3 = !flag2;
				}
				if (flag3)
				{
					stringBuilder.Append(' ').Append(addr.ToString("X2")).Append('=')
						.Append(value.ToString("X2"))
						.Append("/44:")
						.Append(value2.ToString("X2"));
					continue;
				}
				stringBuilder.Append(' ').Append(addr.ToString("X2")).Append('=')
					.Append(value.ToString("X2"))
					.Append('/')
					.Append(value2.ToString("X2"));
				if (Identify(bus, addr, value, value2, fallback, text, ctx, path, out CorsairDramDevice device, out string abortReason) == Step.Abort)
				{
					return AbortPass(abortReason, addr, stringBuilder);
				}
				if (device != null)
				{
					list.Add(device);
				}
				else
				{
					stringBuilder.Append(":x");
				}
			}
			if (!detectionScope.Allowed)
			{
				LastAbort = "held";
				return Array.Empty<IRgbDevice>();
			}
			lock (_sync)
			{
				foreach (IRgbDevice item in list)
				{
					if (item is CorsairDramDevice corsairDramDevice)
					{
						_reported.Add(corsairDramDevice.Address);
					}
				}
			}
			RgbLog.Once("corsair:scan", "corsair: scan smbios=" + text + " modules=[" + Modules(facts.Smbios) + "]" + stringBuilder);
			return list;
		}
		finally
		{
			if (detectionScope.Cancelled)
			{
				lock (_sync)
				{
					byte[] array = _handles.Keys.Where((byte a) => !_reported.Contains(a)).ToArray();
					foreach (byte b3 in array)
					{
						DeviceHealthState health = _handles[b3].Health;
						if ((uint)(health - 3) <= 1u)
						{
							_failed.Add(b3);
						}
						bus.RemovePermit(b3);
						_handles.Remove(b3);
					}
				}
			}
		}
	}

	private static Step ProbeRead(GuardedSmbus bus, byte addr, byte reg, out byte value, out string note)
	{
		TxResult txResult = bus.Probe.ReadByteData(addr, reg, out value);
		if (!bus.DetectionAdmissionAllowed)
		{
			note = "held";
			return Step.Abort;
		}
		switch (txResult)
		{
		case TxResult.Ok:
			note = "";
			return Step.Value;
		case TxResult.Nack:
			note = "nak";
			return Step.Absent;
		case TxResult.Timeout:
			if (bus.ConsecutiveMutexTimeouts > 0 || bus.Paused)
			{
				note = "mutex";
				return Step.Abort;
			}
			goto case TxResult.Busy;
		case TxResult.Busy:
		case TxResult.BusError:
			note = "io:" + txResult;
			return Step.Absent;
		default:
			note = AbortReasonFor(txResult);
			return Step.Abort;
		}
	}

	private static string AbortReasonFor(TxResult r)
	{
		return r switch
		{
			TxResult.Timeout => "mutex", 
			TxResult.Held => "held", 
			TxResult.TransportClosed => "closed", 
			TxResult.RateLimited => "rate", 
			_ => "bug", 
		};
	}

	private Step Identify(GuardedSmbus bus, byte addr, byte fam, byte ver, CorsairDramModel? fallback, string smbiosClass, RgbDriverContext ctx, Path path, out CorsairDramDevice? device, out string abortReason)
	{
		device = null;
		abortReason = "";
		string text = CorsairDramDevice.DeviceIdFor(addr);
		SmbusDeviceHandle smbusDeviceHandle;
		try
		{
			smbusDeviceHandle = bus.Bind(addr, CorsairDramInfoPolicy.Instance, BindCaps, text);
		}
		catch (InvalidOperationException ex)
		{
			RgbLog.Once("corsair:bind:" + text, "corsair " + text + ": bind refused " + ex.Message);
			ref string reference = ref abortReason;
			string text2;
			if (bus.DetectionAdmissionAllowed)
			{
				text2 = (bus.Closed ? "closed" : "bug");
			}
			else
			{
				text2 = "held";
			}
			reference = text2;
			return Step.Abort;
		}
		lock (_sync)
		{
			bool flag = _handles.TryGetValue(addr, out SmbusDeviceHandle value);
			if (flag)
			{
				DeviceHealthState health = value.Health;
				bool flag2 = (uint)(health - 3) <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				_failed.Add(addr);
			}
			_handles[addr] = smbusDeviceHandle;
		}
		byte[] array = new byte[32];
		byte devCrc = 0;
		byte b = 0;
		bool flag3 = false;
		for (int i = 0; i < 2; i++)
		{
			if (flag3)
			{
				break;
			}
			if (i > 0)
			{
				ctx.Clock.Sleep(10);
			}
			TxResult txResult = ReadInfoOnce(smbusDeviceHandle, array, out devCrc);
			if (!bus.DetectionAdmissionAllowed)
			{
				abortReason = "held";
				return Step.Abort;
			}
			switch (txResult)
			{
			case TxResult.Ok:
				b = CorsairDramCrc8.Compute(array);
				flag3 = b == devCrc;
				continue;
			case TxResult.Aborted:
				continue;
			}
			DeviceHealthState health = smbusDeviceHandle.Health;
			if ((uint)(health - 3) <= 1u)
			{
				return Step.Value;
			}
			abortReason = AbortReasonFor(txResult);
			return Step.Abort;
		}
		if (!flag3)
		{
			int value2;
			lock (_sync)
			{
				_crcStrikes.TryGetValue(addr, out value2);
				value2 = (_crcStrikes[addr] = value2 + 1);
			}
			if (value2 < 3)
			{
				RgbLog.Once("corsair:crc:" + text + ":" + value2, "corsair " + text + ": device info crc mismatch dev=" + devCrc.ToString("X2") + " ours=" + b.ToString("X2") + " after retry, retried on the next pass (" + value2 + "/" + 3 + ")");
				return Step.Value;
			}
			GiveUp(addr);
			RgbLog.Once("corsair:crc:" + text, "corsair " + text + ": device info crc mismatch dev=" + devCrc.ToString("X2") + " ours=" + b.ToString("X2") + " after " + value2 + " passes, not driven this session");
			return Step.Value;
		}
		CorsairDramInfo info = CorsairDramInfo.Parse(array);
		if (info.Vid != 6940)
		{
			GiveUp(addr);
			RgbLog.Once("corsair:vid:" + text, "corsair " + text + ": vid " + info.Vid.ToString("X4") + " is not corsair, not driven");
			return Step.Value;
		}
		CorsairDramModel corsairDramModel = CorsairDramModels.ByPid(info.Pid);
		string text3 = "pid";
		if ((object)corsairDramModel == null && (object)fallback != null)
		{
			corsairDramModel = fallback;
			text3 = "prefix";
		}
		else if ((object)corsairDramModel != null && (object)fallback != null && fallback.Leds != corsairDramModel.Leds)
		{
			RgbLog.Once("corsair:prefix-mismatch:" + text, "corsair " + text + ": pid model leds=" + corsairDramModel.Leds + " but part prefix says " + fallback.Leds + ", trusting pid");
		}
		string text4 = null;
		bool flag4;
		if (path == Path.Ddr5)
		{
			bool flag = ((ver == 1 || ver == 4) ? true : false);
			flag4 = flag;
		}
		else
		{
			flag4 = ver == 4;
		}
		if (!flag4 || info.Protocol < 4)
		{
			text4 = ((ver == 3) ? "fw_update" : "protocol");
		}
		else if ((object)corsairDramModel == null)
		{
			text4 = "unknown_model";
		}
		else if (path == Path.Ddr5 && !IsDdr5Model(corsairDramModel))
		{
			text4 = "ddr4_pid";
		}
		bool flag5 = text4 == null;
		if (flag5)
		{
			try
			{
				if (!smbusDeviceHandle.TryPromote(CorsairDramDirectPolicy.Instance))
				{
					abortReason = "held";
					return Step.Abort;
				}
			}
			catch (InvalidOperationException ex2)
			{
				RgbLog.Once("corsair:promote:" + text, "corsair " + text + ": promote refused " + ex2.Message);
				return Step.Value;
			}
		}
		else
		{
			RgbLog.Once("corsair:readonly:" + text, "corsair " + text + ": detected, not driven (" + text4 + ") reg44=" + ver.ToString("X2") + " info28=" + info.Protocol + " pid=" + info.Pid.ToString("X4"));
		}
		CorsairDramModel corsairDramModel2 = corsairDramModel ?? CorsairDramModels.Unknown;
		string fieldLine = "corsair " + text + " addr=0x" + addr.ToString("X2") + " smbios=" + smbiosClass + " reg43=0x" + fam.ToString("X2") + " reg44=0x" + ver.ToString("X2") + " vid=0x" + info.Vid.ToString("X4") + " pid=0x" + info.Pid.ToString("X4") + " fw=" + info.Firmware + " info28=" + info.Protocol + " model=" + (((object)corsairDramModel == null) ? "unknown" : corsairDramModel2.Name) + " leds=" + corsairDramModel2.Leds + " reverse=" + (corsairDramModel2.Reverse ? 1 : 0) + " from=" + (((object)corsairDramModel == null) ? "none" : text3) + " state=" + (flag5 ? "driven" : ("readonly:" + text4));
		device = new CorsairDramDevice(smbusDeviceHandle, corsairDramModel2, !flag5, text4, info, fam, ver, fieldLine, path == Path.Ddr5);
		return Step.Value;
	}

	private static TxResult ReadInfoOnce(SmbusDeviceHandle h, byte[] info, out byte devCrc)
	{
		devCrc = 0;
		TxResult txResult = h.Execute(InfoStart);
		if (txResult != TxResult.Ok)
		{
			return txResult;
		}
		byte[] array = new byte[4];
		for (int i = 0; i < 32; i += 4)
		{
			txResult = h.Execute(ReadFour, array);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			Buffer.BlockCopy(array, 0, info, i, 4);
		}
		return h.ReadByteData(66, out devCrc);
	}

	private string? SessionLatch(byte addr)
	{
		lock (_sync)
		{
			if (_givenUp.Contains(addr))
			{
				return "given_up";
			}
			bool flag = _handles.TryGetValue(addr, out SmbusDeviceHandle value);
			bool flag2 = flag;
			if (flag2)
			{
				DeviceHealthState health = value.Health;
				bool flag3 = (uint)(health - 3) <= 1u;
				flag2 = flag3;
			}
			if (flag2)
			{
				_failed.Add(addr);
			}
			if (_failed.Contains(addr))
			{
				return "disabled";
			}
			if (flag && _reported.Contains(addr))
			{
				return "bound";
			}
			return null;
		}
	}

	public void BeginBusSession()
	{
		lock (_sync)
		{
			foreach (var (item, smbusDeviceHandle2) in _handles)
			{
				DeviceHealthState health = smbusDeviceHandle2.Health;
				if ((uint)(health - 3) <= 1u)
				{
					_failed.Add(item);
				}
			}
			_handles.Clear();
			_reported.Clear();
		}
	}

	private void GiveUp(byte addr)
	{
		lock (_sync)
		{
			_givenUp.Add(addr);
		}
	}

	private IReadOnlyList<IRgbDevice> AbortPass(string reason, byte addr, StringBuilder scan)
	{
		LastAbort = reason;
		RgbLog.Once("corsair:abort:" + reason, "corsair: detection aborted (" + reason + ") at 0x" + addr.ToString("X2") + ", nothing marked absent;" + scan);
		return Array.Empty<IRgbDevice>();
	}

	private static string Modules(SmbiosInfo smbios)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SmbiosMemory item in smbios.Memory)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(Clean(item.Manufacturer)).Append('/').Append(Clean(item.PartNumber))
				.Append('/')
				.Append(item.MemoryType);
		}
		return stringBuilder.ToString();
	}

	private static string Clean(string? s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(Math.Min(s.Length, 32));
		string text = s.Trim();
		foreach (char c in text)
		{
			if (stringBuilder.Length >= 32)
			{
				break;
			}
			stringBuilder.Append((c >= ' ' && c <= '~' && c != '"') ? c : '?');
		}
		return stringBuilder.ToString();
	}
}
