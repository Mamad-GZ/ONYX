using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdGpuService
{
	public sealed record Range(int Min, int Max, int Default)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsc());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsD());
			builder.Append(Min.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsd());
			builder.Append(Max.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsE());
			builder.Append(Default.ToString());
			return true;
		}
	}

	public sealed record Sensors(int CoreMhz, int MemMhz, int EdgeC, int? HotspotC, int FanRpm, int FanPct, int CoreMv, int PowerW, int UsagePct, int? MemC = null, int? MemThrottlePct = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fse());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsF());
			builder.Append(CoreMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erj());
			builder.Append(MemMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erk());
			builder.Append(HotspotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsf());
			builder.Append(FanRpm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsG());
			builder.Append(CoreMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsg());
			builder.Append(UsagePct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
			builder.Append(MemC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsH());
			builder.Append(MemThrottlePct.ToString());
			return true;
		}
	}

	internal enum ProbeVerdict
	{
		Landed,
		LandedOnRetry,
		NoLand,
		Refused,
		Unreadable,
		Untestable
	}

	internal readonly record struct ProbeOutcome(ProbeVerdict Verdict, int Asked1, int? Read1, int? Asked2, int? Read2, int? LeftAt, bool RestoreLanded, bool RestoreRefused, int Grid, int RetryStep = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsh());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsI());
			builder.Append(Verdict.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsi());
			builder.Append(Asked1.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsJ());
			builder.Append(Read1.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsj());
			builder.Append(Asked2.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsK());
			builder.Append(Read2.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsk());
			builder.Append(LeftAt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsL());
			builder.Append(RestoreLanded.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsl());
			builder.Append(RestoreRefused.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsM());
			builder.Append(Grid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsm());
			builder.Append(RetryStep.ToString());
			return true;
		}
	}

	private static readonly object _gate = new object();

	private static bool _initTried;

	private static nint _ctx;

	private static int _adapter = -1;

	private static string _nativeAdapterIdentity = string.Empty;

	private static bool _nativeAdapterIdentityKnown;

	private static AmdAdl.OD8SingleInitSetting[]? _init;

	private static int _od8DriverCount;

	private static bool _odn;

	private const int RecoverGapSec = 5;

	private static DateTime _lastAvailRecoverUtc = DateTime.MinValue;

	private static volatile int _odnBit = -1;

	private static (int Version, int Caps) _overdriveInfo;

	private static bool _reinitInFlight;

	internal const int VoltAnchorMinGapSteps = 3;

	private static bool? _writeOk;

	private static DateTime _writeProbedUtc;

	private const int ForceProbeMinGapMs = 3000;

	private static readonly HashSet<string> _missSaid = new HashSet<string>(StringComparer.Ordinal);

	private static int _verifyChecked;

	private static int _verifyMissed;

	private static readonly Regex Rdna1NameRx = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOv(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private const int ProbeRetryStepCoreMhz = 10;

	private const int ProbeStepVram = 5;

	private static int _writeProbeRuns;

	private static List<int> _writableIds = new List<int>();

	private static List<int> _probedIds = new List<int>();

	private static Dictionary<int, ProbeOutcome> _probeOutcomes = new Dictionary<int, ProbeOutcome>();

	private static Dictionary<int, int> _leverGrid = new Dictionary<int, int>();

	private static bool _lastProbeUserInitiated;

	[ThreadStatic]
	private static bool _inWriteProbe;

	private static int _odWritesThisRun;

	private static int _powerId = -1;

	private static readonly int[] PowerIdCandidates = new int[5] { 23, 30, 17, 73, 46 };

	private static bool _wasEverReady;

	private static string? _lastWriteError;

	private static int Od8Count
	{
		get
		{
			if (_od8DriverCount <= 0)
			{
				return 77;
			}
			return Math.Min(_od8DriverCount, 77);
		}
	}

	public static bool Available
	{
		get
		{
			if (AmdIoSession.ShouldRoute)
			{
				return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA(), false, false);
			}
			lock (_gate)
			{
				EnsureInit();
				return _init != null || _odn;
			}
		}
	}

	public static bool WasEverReady
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				return _wasEverReady;
			}
			return AmdIoSession.WasEverReady;
		}
		private set
		{
			_wasEverReady = value;
		}
	}

	public static bool? OverdriveNIfKnown
	{
		get
		{
			if (AmdIoSession.ShouldRoute)
			{
				return AmdIoSession.Cached<bool?>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmi(), null, Array.Empty<object>());
			}
			return _odnBit switch
			{
				1 => true, 
				0 => false, 
				_ => null, 
			};
		}
	}

	public static bool IsOverdriveN
	{
		get
		{
			if (AmdIoSession.ShouldRoute)
			{
				return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmq(), false, false);
			}
			lock (_gate)
			{
				EnsureInit();
				return _odn;
			}
		}
	}

	public static bool OdnPowerStockKnown
	{
		get
		{
			if (AmdIoSession.ShouldRoute)
			{
				return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dms(), false, false);
			}
			lock (_gate)
			{
				EnsureInit();
				return _odn && AmdOdn.PowerStockKnown;
			}
		}
	}

	public static bool SupportsVoltageCap => (object)RangeOf(37) != null;

	public static bool SupportsPower => (object)RangeOf(9) != null;

	public static bool SupportsCoreClock => (object)RangeOf(0) != null;

	public static bool SupportsVram => (object)RangeOf(8) != null;

	public static bool SupportsFastTimings => (object)RangeOf(14) != null;

	public static bool SupportsFanCurve => (object)RangeOf(20) != null;

	public static string? LastWriteError
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				return _lastWriteError;
			}
			return AmdIoSession.LastFailure.Detail ?? AmdIoSession.Cached<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNA(), null, Array.Empty<object>());
		}
		private set
		{
			_lastWriteError = value;
		}
	}

	public static (int Version, int Caps) OverdriveInfo
	{
		get
		{
			if (AmdIoSession.ShouldRoute)
			{
				return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNs(), (0, 0), false);
			}
			lock (_gate)
			{
				EnsureInit();
				return _overdriveInfo;
			}
		}
		private set
		{
			_overdriveInfo = value;
		}
	}

	public static bool WriteSupported
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				return _writeOk.GetValueOrDefault(true);
			}
			if (!AmdIoSession.IsQuarantined)
			{
				return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnH(), true);
			}
			return false;
		}
	}

	public static bool WriteProbed
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				bool? writeOk = _writeOk;
				return writeOk.HasValue;
			}
			return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnh(), false);
		}
	}

	internal static (int Checked, int Missed) WriteVerifyCounters
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				return (Checked: _verifyChecked, Missed: _verifyMissed);
			}
			return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnt(), (0, 0));
		}
	}

	public static int OverdriveWritesThisRun
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				return Volatile.Read(ref _odWritesThisRun) + AmdOdn.WritesThisRun;
			}
			return AmdIoSession.ObservedWritesThisRun;
		}
	}

	public static string PowerSensorInfo
	{
		get
		{
			if (!AmdIoSession.ShouldRoute)
			{
				if (!_odn)
				{
					if (_powerId < 0)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOM();
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOm());
					defaultInterpolatedStringHandler.AppendFormatted(_powerId);
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DON();
			}
			return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOM());
		}
	}

	public static bool TryRecoverAvailability()
	{
		if (AmdIoSession.ShouldRoute)
		{
			if (AmdIoSession.IsQuarantined && !AmdIoSession.TryRestorePending())
			{
				return false;
			}
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmH(), false, false);
		}
		lock (_gate)
		{
			EnsureInit();
			if (_init != null || _odn)
			{
				return true;
			}
			if (!GpuInfo.HasAmd)
			{
				return false;
			}
			if ((DateTime.UtcNow - _lastAvailRecoverUtc).TotalSeconds < 5.0)
			{
				return false;
			}
			_lastAvailRecoverUtc = DateTime.UtcNow;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmh());
			return ReinitAdl();
		}
	}

	private static void EnsureInit()
	{
		if (!AmdIoSession.IsOwner)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmI());
		}
		if (_initTried)
		{
			return;
		}
		_initTried = true;
		try
		{
			EnsureInitCore();
		}
		finally
		{
			_odnBit = (_odn ? 1 : 0);
		}
	}

	private static void EnsureInitCore()
	{
		if (!GpuInfo.HasAmd)
		{
			return;
		}
		try
		{
			if (AmdAdl.ADL2_Main_Control_Create(AmdAdl.AllocDelegate, 1, out _ctx) != 0 || AmdAdl.ADL2_Adapter_NumberOfAdapters_Get(_ctx, out var num) != 0 || num <= 0)
			{
				return;
			}
			int num2 = Marshal.SizeOf<AmdAdl.AdapterInfo>();
			nint num3 = Marshal.AllocHGlobal(num2 * num);
			try
			{
				if (AmdAdl.ADL2_Adapter_AdapterInfo_Get(_ctx, num3, num2 * num) != 0)
				{
					return;
				}
				string text = GpuInfo.NormalizeAdapterName(GpuInfo.PrimaryDescription);
				List<(int, string)> list = new List<(int, string)>();
				int num4 = -1;
				for (int i = 0; i < num; i++)
				{
					AmdAdl.AdapterInfo adapterInfo = Marshal.PtrToStructure<AmdAdl.AdapterInfo>(num3 + i * num2);
					if (adapterInfo.VendorID == 1002 && adapterInfo.Exist != 0 && AmdAdl.ADL2_Adapter_Active_Get(_ctx, adapterInfo.AdapterIndex, out var active) == 0 && active != 0)
					{
						list.Add((adapterInfo.AdapterIndex, adapterInfo.AdapterName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
						if (num4 < 0 && text.Length > 0 && GpuInfo.NormalizeAdapterName(adapterInfo.AdapterName ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == text)
						{
							num4 = adapterInfo.AdapterIndex;
						}
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				_adapter = ((num4 >= 0) ? num4 : list[0].Item1);
				for (int j = 0; j < num; j++)
				{
					AmdAdl.AdapterInfo adapterInfo2 = Marshal.PtrToStructure<AmdAdl.AdapterInfo>(num3 + j * num2);
					if (adapterInfo2.AdapterIndex == _adapter)
					{
						_nativeAdapterIdentityKnown = !string.IsNullOrWhiteSpace(adapterInfo2.UDID) || !string.IsNullOrWhiteSpace(adapterInfo2.PNPString);
						_nativeAdapterIdentity = adapterInfo2.UDID + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + adapterInfo2.PNPString + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + adapterInfo2.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + adapterInfo2.DeviceNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + adapterInfo2.FunctionNumber;
					}
				}
				if (list.Count > 1 || num4 < 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
					defaultInterpolatedStringHandler.AppendFormatted(list.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmj());
					string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					string text3 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list.Select<(int, string), string>(delegate((int Index, string Name) x)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(3, 2);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
						defaultInterpolatedStringHandler5.AppendFormatted(x.Index);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
						defaultInterpolatedStringHandler5.AppendFormatted(x.Name);
						return defaultInterpolatedStringHandler5.ToStringAndClear();
					}));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmK());
					defaultInterpolatedStringHandler.AppendFormatted(_adapter);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					LogService.Info(text2 + text3 + defaultInterpolatedStringHandler.ToStringAndClear() + ((num4 >= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dml() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmk() + GpuInfo.PrimaryDescription + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmL())));
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num3);
			}
			if (_adapter < 0)
			{
				return;
			}
			if (AmdAdl.ADL2_Overdrive_Caps(_ctx, _adapter, out var supported, out var enabled, out var version) != 0 || supported == 0)
			{
				OverdriveInfo = (Version: version, Caps: 0);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(62, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmM());
				defaultInterpolatedStringHandler2.AppendFormatted(supported);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmm());
				defaultInterpolatedStringHandler2.AppendFormatted(enabled);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.za());
				defaultInterpolatedStringHandler2.AppendFormatted(version);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				return;
			}
			switch (version)
			{
			case 7:
				if (AmdOdn.Init(_ctx, _adapter))
				{
					_odn = true;
					WasEverReady = true;
					OverdriveInfo = (Version: version, Caps: AmdOdn.Flags);
				}
				else
				{
					OverdriveInfo = (Version: version, Caps: 0);
				}
				break;
			default:
			{
				OverdriveInfo = (Version: version, Caps: 0);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(54, 3);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmN());
				defaultInterpolatedStringHandler4.AppendFormatted(version);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmn());
				defaultInterpolatedStringHandler4.AppendFormatted(supported);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmm());
				defaultInterpolatedStringHandler4.AppendFormatted(enabled);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmO());
				break;
			}
			case 8:
			{
				AmdAdl.OD8InitSetting oD8InitSetting = default(AmdAdl.OD8InitSetting);
				oD8InitSetting.count = 77;
				oD8InitSetting.od8SettingTable = new AmdAdl.OD8SingleInitSetting[77];
				AmdAdl.OD8InitSetting init = oD8InitSetting;
				if (AmdAdl.ADL2_Overdrive8_Init_Setting_Get(_ctx, _adapter, ref init) == 0)
				{
					_init = init.od8SettingTable;
					_od8DriverCount = init.count;
					WasEverReady = true;
					OverdriveInfo = (Version: version, Caps: init.overdrive8Capabilities);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(45, 3);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmo());
					defaultInterpolatedStringHandler3.AppendFormatted(_adapter);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmP());
					defaultInterpolatedStringHandler3.AppendFormatted(init.overdrive8Capabilities, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmm());
					defaultInterpolatedStringHandler3.AppendFormatted(enabled);
					LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmp() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public static Range? RangeOf(int id)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<Range>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmQ(), null, mutation: false, new object[1] { id });
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				return AmdOdn.RangeOf(id);
			}
			if (_init == null || id < 0 || id >= _init.Length)
			{
				return null;
			}
			AmdAdl.OD8SingleInitSetting oD8SingleInitSetting = _init[id];
			return (oD8SingleInitSetting.maxValue > oD8SingleInitSetting.minValue) ? new Range(oD8SingleInitSetting.minValue, oD8SingleInitSetting.maxValue, oD8SingleInitSetting.defaultValue) : null;
		}
	}

	internal static (int TopMv, int TopMhz, int PrevMhz)? OdnMemTop()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<(int, int, int)?>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmR(), null, mutation: false, Array.Empty<object>());
		}
		lock (_gate)
		{
			return _odn ? AmdOdn.MemTopState() : null;
		}
	}

	internal static string? OdnMemoryNowText()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmr(), null, mutation: false, Array.Empty<object>());
		}
		lock (_gate)
		{
			return _odn ? AmdOdn.MemoryTableText(0) : null;
		}
	}

	internal static (int Resets, int Writes) OdnMemoryWriteCounts()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmS(), (0, 0), false);
		}
		lock (_gate)
		{
			return AmdOdn.MemoryWriteCounts();
		}
	}

	public static void LogVoltageLeverSurvey()
	{
		if (AmdIoSession.ShouldRoute)
		{
			AmdIoSession.Call<object>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmT(), null, mutation: false, Array.Empty<object>());
			return;
		}
		try
		{
			if (!GpuInfo.HasAmd)
			{
				return;
			}
			List<(int, string)> list = new List<(int, string)>
			{
				(37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmt()),
				(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmU()),
				(5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmu()),
				(7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmV()),
				(46, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmv())
			};
			for (int i = 0; i < 6; i++)
			{
				int item = 39 + i;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmW());
				defaultInterpolatedStringHandler.AppendFormatted(i + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				defaultInterpolatedStringHandler.AppendFormatted(39 + i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				list.Add((item, defaultInterpolatedStringHandler.ToStringAndClear()));
			}
			List<string> list2 = new List<string>();
			foreach (var item4 in list)
			{
				int item2 = item4.Item1;
				string item3 = item4.Item2;
				Range range = RangeOf(item2);
				if ((object)range != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 4);
					defaultInterpolatedStringHandler2.AppendFormatted(item3);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmw());
					defaultInterpolatedStringHandler2.AppendFormatted(range.Min);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIZ());
					defaultInterpolatedStringHandler2.AppendFormatted(range.Max);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
					defaultInterpolatedStringHandler2.AppendFormatted(range.Default);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					list2.Add(defaultInterpolatedStringHandler2.ToStringAndClear() + (RangeIsOffset(range) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmX()));
				}
			}
			LogService.Info((list2.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmy() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmY() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list2)));
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmZ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public static int? CurrentOf(int id)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<int?>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmz(), null, mutation: false, new object[1] { id });
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				return AmdOdn.CurrentOf(id);
			}
			if (_init == null || id < 0 || id >= 77)
			{
				return null;
			}
			try
			{
				AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
				oD8CurrentSetting.count = Od8Count;
				oD8CurrentSetting.Od8SettingTable = new int[77];
				AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
				return (AmdAdl.ADL2_Overdrive8_Current_Setting_Get(_ctx, _adapter, ref current) == 0) ? new int?(current.Od8SettingTable[id]) : null;
			}
			catch
			{
				return null;
			}
		}
	}

	internal static string AdlErrText(int rc)
	{
		switch (rc)
		{
		case 0:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur();
		case 1:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNa();
		case -1:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNB();
		case -2:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNb();
		case -3:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNC();
		case -4:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNc();
		case -5:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DND();
		case -6:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNd();
		case -7:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNE();
		case -8:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNe();
		case -9:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNF();
		case -10:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNf();
		case -11:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNG();
		case -12:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNg();
		case -20:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNH();
		case -21:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNh();
		case -22:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNI();
		case -23:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNi();
		case -24:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNJ();
		case -25:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNj();
		default:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNK());
			defaultInterpolatedStringHandler.AppendFormatted(rc);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		}
	}

	internal static bool Landed(int asked, int? readBack, int tolerance)
	{
		if (readBack.HasValue)
		{
			return Math.Abs(readBack.GetValueOrDefault() - asked) <= tolerance;
		}
		return true;
	}

	private static bool SetRaw(string what, params (int id, int val)[] changes)
	{
		return SetRawCore(what, verify: true, note: true, changes);
	}

	private static bool SetRawCore(string what, bool verify, bool note, params (int id, int val)[] changes)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNk(), false, true, what, verify, note, changes);
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				var (flag, text) = AmdOdn.Set(changes);
				if (flag)
				{
					LastWriteError = null;
					if (note)
					{
						for (int i = 0; i < changes.Length; i++)
						{
							var (id, raw) = changes[i];
							AmdLeverLedger.Note(id, raw);
						}
					}
					if (verify)
					{
						VerifyLanded(what, changes);
					}
					return true;
				}
				LastWriteError = text;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
				defaultInterpolatedStringHandler.AppendFormatted(what);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNL());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNl());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), changes.Select(delegate((int id, int val) c)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler5.AppendFormatted(c.id);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
					defaultInterpolatedStringHandler5.AppendFormatted(c.val);
					return defaultInterpolatedStringHandler5.ToStringAndClear();
				})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				LogReadbackAfterReject(changes);
				return false;
			}
			if (_init == null)
			{
				LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNM();
				return false;
			}
			if (!_inWriteProbe)
			{
				bool? writeOk = _writeOk;
				if (!writeOk.HasValue)
				{
					ProbeBeforeFirstWrite();
				}
			}
			try
			{
				AmdAdl.OD8SetSetting oD8SetSetting = default(AmdAdl.OD8SetSetting);
				oD8SetSetting.count = Od8Count;
				oD8SetSetting.od8SettingTable = new AmdAdl.OD8SingleSetSetting[77];
				AmdAdl.OD8SetSetting set = oD8SetSetting;
				(int, int)[] array = changes;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
				for (int j = 0; j < array.Length; j++)
				{
					(int, int) tuple3 = array[j];
					int item = tuple3.Item1;
					int item2 = tuple3.Item2;
					AmdAdl.OD8SingleInitSetting oD8SingleInitSetting = _init[item];
					if (oD8SingleInitSetting.maxValue <= oD8SingleInitSetting.minValue)
					{
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(27, 1);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNm());
						defaultInterpolatedStringHandler2.AppendFormatted(item);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNN());
						LastWriteError = defaultInterpolatedStringHandler2.ToStringAndClear();
						defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 4);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
						defaultInterpolatedStringHandler2.AppendFormatted(what);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNn());
						defaultInterpolatedStringHandler2.AppendFormatted(item);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNO());
						defaultInterpolatedStringHandler2.AppendFormatted(oD8SingleInitSetting.minValue);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIZ());
						defaultInterpolatedStringHandler2.AppendFormatted(oD8SingleInitSetting.maxValue);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
						return false;
					}
					int value = Math.Clamp(item2, oD8SingleInitSetting.minValue, oD8SingleInitSetting.maxValue);
					set.od8SettingTable[item] = new AmdAdl.OD8SingleSetSetting
					{
						value = value,
						requested = 1
					};
				}
				AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
				oD8CurrentSetting.count = Od8Count;
				oD8CurrentSetting.Od8SettingTable = new int[77];
				AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
				DebtBeforeOd8(set);
				int num = AmdAdl.ADL2_Overdrive8_Setting_Set(_ctx, _adapter, ref set, ref current);
				if (num == 0)
				{
					LastWriteError = null;
					Interlocked.Increment(ref _odWritesThisRun);
					if (note)
					{
						array = changes;
						for (int k = 0; k < array.Length; k++)
						{
							int item3 = array[k].Item1;
							AmdLeverLedger.Note(item3, set.od8SettingTable[item3].value);
						}
					}
					DebtAfterOd8(set);
					if (verify)
					{
						VerifyLanded(what, changes);
					}
					return true;
				}
				DebtAfterOd8(set);
				LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNo() + AdlErrText(num) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
				defaultInterpolatedStringHandler2.AppendFormatted(what);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNP());
				defaultInterpolatedStringHandler2.AppendFormatted(AdlErrText(num));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNl());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), changes.Select(delegate((int id, int val) c)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler4.AppendFormatted(c.id);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
					defaultInterpolatedStringHandler4.AppendFormatted(c.val);
					return defaultInterpolatedStringHandler4.ToStringAndClear();
				})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				LogReadbackAfterReject(changes);
				return false;
			}
			catch (Exception ex)
			{
				LastWriteError = ex.GetType().Name;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 3);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
				defaultInterpolatedStringHandler3.AppendFormatted(what);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNp());
				defaultInterpolatedStringHandler3.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler3.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
				return false;
			}
		}
	}

	private static void LogReadbackAfterReject((int id, int val)[] changes)
	{
		try
		{
			IEnumerable<string> values = changes.Select(delegate((int id, int val) c)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnq());
				defaultInterpolatedStringHandler.AppendFormatted(c.id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsN());
				defaultInterpolatedStringHandler.AppendFormatted(c.val);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsn());
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				int? num = CurrentOf(c.id);
				return text + ((!num.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : num.GetValueOrDefault().ToString(CultureInfo.InvariantCulture));
			});
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNQ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), values));
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNq() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private static bool ResetRaw(string what, params int[] ids)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNR(), false, true, what, ids);
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				var (flag, text) = AmdOdn.Reset(ids);
				if (flag)
				{
					LastWriteError = null;
					VerifyReset(what, ids);
					ForgetIfAtFactory(ids);
					SettleCompletedReset(ids);
					return true;
				}
				LastWriteError = text;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNr());
				defaultInterpolatedStringHandler.AppendFormatted(what);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNL());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNl());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), ids) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				return false;
			}
			if (_init == null)
			{
				LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNM();
				return false;
			}
			try
			{
				AmdAdl.OD8SetSetting oD8SetSetting = default(AmdAdl.OD8SetSetting);
				oD8SetSetting.count = Od8Count;
				oD8SetSetting.od8SettingTable = new AmdAdl.OD8SingleSetSetting[77];
				AmdAdl.OD8SetSetting set = oD8SetSetting;
				int num = 0;
				foreach (int num2 in ids)
				{
					if (_init[num2].maxValue > _init[num2].minValue)
					{
						set.od8SettingTable[num2] = new AmdAdl.OD8SingleSetSetting
						{
							requested = 1,
							reset = 1
						};
						num++;
					}
				}
				if (num == 0)
				{
					LastWriteError = null;
					return true;
				}
				AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
				oD8CurrentSetting.count = Od8Count;
				oD8CurrentSetting.Od8SettingTable = new int[77];
				AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
				DebtBeforeOd8(set);
				int num3 = AmdAdl.ADL2_Overdrive8_Setting_Set(_ctx, _adapter, ref set, ref current);
				if (num3 == 0)
				{
					LastWriteError = null;
					Interlocked.Increment(ref _odWritesThisRun);
					VerifyReset(what, ids);
					DebtAfterOd8(set);
					ForgetIfAtFactory(ids);
					SettleCompletedReset(ids);
					return true;
				}
				DebtAfterOd8(set);
				LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNS() + AdlErrText(num3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(44, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNr());
				defaultInterpolatedStringHandler2.AppendFormatted(what);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNP());
				defaultInterpolatedStringHandler2.AppendFormatted(AdlErrText(num3));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNl());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), ids) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				return false;
			}
			catch (Exception ex)
			{
				LastWriteError = ex.GetType().Name;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(26, 3);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNr());
				defaultInterpolatedStringHandler3.AppendFormatted(what);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNp());
				defaultInterpolatedStringHandler3.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler3.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
				return false;
			}
		}
	}

	internal static bool ReinitAdl()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNT(), false, false);
		}
		lock (_gate)
		{
			if (_reinitInFlight)
			{
				return false;
			}
			_reinitInFlight = true;
			try
			{
				AmdHardwareSensors.Reset();
				try
				{
					if (_ctx != IntPtr.Zero)
					{
						AmdAdl.ADL2_Main_Control_Destroy(_ctx);
					}
				}
				catch
				{
				}
				_ctx = IntPtr.Zero;
				_adapter = -1;
				_init = null;
				_od8DriverCount = 0;
				_odn = false;
				_initTried = false;
				EnsureInit();
				bool flag = _init != null || _odn;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNt() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNU()));
				return flag;
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNV() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return false;
			}
			finally
			{
				_reinitInFlight = false;
			}
		}
	}

	public static IEnumerable<string> DescribeLevers()
	{
		if (AmdIoSession.ShouldRoute)
		{
			string[] array = AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIs(), Array.Empty<string>(), false);
			for (int i = 0; i < array.Length; i++)
			{
				yield return array[i];
			}
			yield break;
		}
		(int, string, string)[] array3 = new(int, string, string)[9]
		{
			(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()),
			(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()),
			(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()),
			(37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()),
			(9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()),
			(14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			(15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
			(20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()),
			(19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl())
		};
		(int Id, string Name, string Unit)[] array2 = array3;
		for (int i = 0; i < array2.Length; i++)
		{
			(int Id, string Name, string Unit) tuple = array2[i];
			int item = tuple.Id;
			string item2 = tuple.Name;
			string item3 = tuple.Unit;
			Range range = RangeOf(item);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if ((object)range == null)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsR());
				defaultInterpolatedStringHandler.AppendFormatted(item, -2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item2, -18);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsr());
				yield return defaultInterpolatedStringHandler.ToStringAndClear();
				continue;
			}
			int? num = CurrentOf(item);
			string value = (LeverIsOffset(item) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhk());
			string text;
			if (_probedIds.Contains(item))
			{
				if (!_writableIds.Contains(item))
				{
					text = ProbeFailLabel(ProbeOutcomeOf(item));
				}
				else if (LearnedGridOf(item) <= 1)
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsS();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fss());
					defaultInterpolatedStringHandler.AppendFormatted(LearnedGridOf(item));
					defaultInterpolatedStringHandler.AppendFormatted(item3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvn();
			}
			string value2 = text;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 11);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsR());
			defaultInterpolatedStringHandler.AppendFormatted(item, -2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted<string>(item2, -18);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(range.Min);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler.AppendFormatted(range.Max);
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
			defaultInterpolatedStringHandler.AppendFormatted(range.Default);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsT());
			defaultInterpolatedStringHandler.AppendFormatted(num?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fst());
			defaultInterpolatedStringHandler.AppendFormatted(MinDelta(item));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler.AppendFormatted(MaxDelta(item));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			yield return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	internal static bool RangeIsOffset(Range r)
	{
		if ((object)r != null && r.Default == 0)
		{
			return r.Min < 0;
		}
		return false;
	}

	public static bool LeverIsOffset(int id)
	{
		Range range = RangeOf(id);
		if ((object)range != null)
		{
			return RangeIsOffset(range);
		}
		return false;
	}

	internal static int RawFromDelta(Range r, int delta)
	{
		if (!RangeIsOffset(r))
		{
			return r.Default + delta;
		}
		return delta;
	}

	internal static int MinDelta(Range r)
	{
		return r.Min - ((!RangeIsOffset(r)) ? r.Default : 0);
	}

	internal static int MaxDelta(Range r)
	{
		return r.Max - ((!RangeIsOffset(r)) ? r.Default : 0);
	}

	public static int MinDelta(int id)
	{
		Range range = RangeOf(id);
		if ((object)range == null)
		{
			return 0;
		}
		return MinDelta(range);
	}

	public static int MaxDelta(int id)
	{
		Range range = RangeOf(id);
		if ((object)range == null)
		{
			return 0;
		}
		return MaxDelta(range);
	}

	internal static int StoredVoltAnchorMv(int storedMv, bool overdriveN)
	{
		if (!overdriveN)
		{
			return 0;
		}
		return Math.Min(0, storedMv);
	}

	internal static int PlanVoltageAnchor(Range r, float? stockLoadMv, int stepMv, bool overdriveN)
	{
		if (!overdriveN)
		{
			return 0;
		}
		if (!RangeIsOffset(r) && stockLoadMv.HasValue)
		{
			float valueOrDefault = stockLoadMv.GetValueOrDefault();
			if (!(valueOrDefault <= 0f) && stepMv > 0)
			{
				int num = r.Default - (int)Math.Round(valueOrDefault);
				if (num < 3 * stepMv)
				{
					return 0;
				}
				return -(num / stepMv * stepMv);
			}
		}
		return 0;
	}

	internal static int VoltRawFromDelta(Range r, int deltaMv, int anchorMv)
	{
		if (!RangeIsOffset(r) && deltaMv < 0 && anchorMv < 0)
		{
			return Math.Max(r.Min, r.Default + anchorMv + deltaMv);
		}
		return RawFromDelta(r, deltaMv);
	}

	internal static int VoltDeltaFromRaw(Range r, int raw, int anchorMv)
	{
		if (RangeIsOffset(r))
		{
			return raw;
		}
		int num = raw - r.Default;
		if (num >= 0 || anchorMv >= 0)
		{
			return num;
		}
		return num - anchorMv;
	}

	public static int? VoltageDeltaNow(int anchorMv)
	{
		Range range = RangeOf(37);
		if ((object)range != null)
		{
			int? num = CurrentOf(37);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				return VoltDeltaFromRaw(range, valueOrDefault, anchorMv);
			}
		}
		return null;
	}

	public static bool SetVoltageDeltaMv(int deltaMv, int anchorMv)
	{
		Range range = RangeOf(37);
		if ((object)range != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNv());
			defaultInterpolatedStringHandler.AppendFormatted(deltaMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (anchorMv >= 0 || deltaMv >= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNw());
				defaultInterpolatedStringHandler.AppendFormatted(anchorMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return SetRaw(text + text2, (37, VoltRawFromDelta(range, deltaMv, anchorMv)));
		}
		return false;
	}

	public static bool SetCoreClockDeltaMhz(int deltaMhz)
	{
		Range range = RangeOf(0);
		if ((object)range != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNX());
			defaultInterpolatedStringHandler.AppendFormatted(deltaMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			return SetRaw(defaultInterpolatedStringHandler.ToStringAndClear(), (0, RawFromDelta(range, deltaMhz)));
		}
		return false;
	}

	public static bool ResetVoltageCap()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNx(), 37);
	}

	public static bool SetPowerPct(int pct)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNY());
		defaultInterpolatedStringHandler.AppendFormatted(pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		return SetRaw(defaultInterpolatedStringHandler.ToStringAndClear(), (9, pct));
	}

	public static bool ResetPower()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), 9);
	}

	public static bool RestorePowerPct(int pct)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNy(), false, true, pct);
		}
		lock (_gate)
		{
			return RestoreRawCore(9, pct, delegate(int v)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsO());
				defaultInterpolatedStringHandler.AppendFormatted(v);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				return SetRawCore(defaultInterpolatedStringHandler.ToStringAndClear(), true, false, (9, v));
			}, () => CurrentOf(9), ProbeToleranceFor(9));
		}
	}

	internal static bool RestoreRawCore(int id, int value, Func<int, bool> write, Func<int?> read, int tolerance)
	{
		if (!write(value))
		{
			return false;
		}
		int? num = read();
		if (num.HasValue && Math.Abs(num.GetValueOrDefault() - value) <= tolerance)
		{
			AmdLeverLedger.Forget(id);
		}
		return true;
	}

	public static bool ResetCoreClock()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNZ(), default(int));
	}

	public static bool SetVramFmaxDeltaMhz(int deltaMhz)
	{
		Range range = RangeOf(8);
		if ((object)range != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNz());
			defaultInterpolatedStringHandler.AppendFormatted(deltaMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			return SetRaw(defaultInterpolatedStringHandler.ToStringAndClear(), (8, RawFromDelta(range, deltaMhz)));
		}
		return false;
	}

	public static bool ResetVram()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), 8, 14);
	}

	public static bool ResetVramClock()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnA(), 8);
	}

	public static bool SetFanFlatPct(int pct)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dna(), false, true, pct);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (IsOverdriveN)
		{
			LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnB();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnb());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnC());
			defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnB());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		List<(int, int)> list = new List<(int, int)>(11);
		int num = int.MinValue;
		for (int i = 0; i < 5; i++)
		{
			int num2 = 19 + i * 2;
			Range? range = RangeOf(num2);
			int num3 = range?.Min ?? 25;
			int num4 = range?.Max ?? 100;
			if (num4 <= num3)
			{
				num3 = 25;
				num4 = 100;
			}
			int num5 = Math.Clamp(num3 + (num4 - num3) * i / 4, num3, num4);
			if (num5 <= num)
			{
				num5 = Math.Min(num4, num + 1);
			}
			num = num5;
			list.Add((num2, num5));
			list.Add((20 + i * 2, pct));
		}
		if ((object)RangeOf(15) != null)
		{
			List<(int, int)> list2 = new List<(int, int)>(list) { (15, 0) };
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnc());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnD());
			if (SetRaw(defaultInterpolatedStringHandler.ToStringAndClear(), list2.ToArray()))
			{
				return true;
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnd());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnc());
		defaultInterpolatedStringHandler.AppendFormatted(pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		return SetRaw(defaultInterpolatedStringHandler.ToStringAndClear(), list.ToArray());
	}

	private static IEnumerable<int> FanIds()
	{
		yield return 15;
		for (int i = 0; i < 5; i++)
		{
			yield return 19 + i * 2;
			yield return 20 + i * 2;
		}
	}

	public static string SnapshotFan()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), false);
		}
		if (IsOverdriveN)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		List<string> list = new List<string>(11);
		foreach (int item in FanIds())
		{
			if ((object)RangeOf(item) != null)
			{
				int? num = CurrentOf(item);
				if (!num.HasValue)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				int valueOrDefault = num.GetValueOrDefault();
				list.Add(item.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + valueOrDefault.ToString(CultureInfo.InvariantCulture));
			}
		}
		if (list.Count <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), list);
	}

	internal static List<(int Id, int Val)>? ParseFanSnapshot(string? snapshot)
	{
		if (string.IsNullOrWhiteSpace(snapshot))
		{
			return null;
		}
		List<(int, int)> list = new List<(int, int)>(11);
		string[] array = snapshot.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length != 2 || !int.TryParse(array2[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || !int.TryParse(array2[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				return null;
			}
			list.Add((result, result2));
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	public static bool RestoreFan(string snapshot)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dne(), false, true, snapshot);
		}
		List<(int, int)> list = ParseFanSnapshot(snapshot);
		if (list == null)
		{
			return false;
		}
		List<(int, int)> list2 = new List<(int, int)>(11);
		foreach (var (num, item) in list)
		{
			if ((object)RangeOf(num) != null)
			{
				list2.Add((num, item));
			}
		}
		if (list2.Count == 0)
		{
			return false;
		}
		return SetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnF(), list2.ToArray());
	}

	public static bool ResetFan()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv(), 15, 19, 21, 23, 25, 27, 20, 22, 24, 26, 28);
	}

	public static bool ResetTune()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csE(), 0, 1, 8, 9, 14, 37);
	}

	public static bool ResetTuneExceptPower()
	{
		return ResetRaw(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnf(), 0, 1, 8, 14, 37);
	}

	public static bool ResetAll()
	{
		bool flag = ResetTune();
		if (!ResetFan())
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnG() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dng()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		return flag;
	}

	public static bool CanWrite(bool force = false, bool userInitiated = false)
	{
		if (AmdIoSession.ShouldRoute)
		{
			if (AmdIoSession.UiThread)
			{
				if (!force)
				{
					return WriteSupported;
				}
				return false;
			}
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnI(), false, force, force, userInitiated);
		}
		if (force)
		{
			bool? writeOk = _writeOk;
			if (writeOk.HasValue && (DateTime.UtcNow - _writeProbedUtc).TotalMilliseconds < 3000.0 && (!userInitiated || _lastProbeUserInitiated))
			{
				force = false;
			}
		}
		if (!force)
		{
			bool? writeOk2 = _writeOk;
			if (writeOk2.HasValue)
			{
				return writeOk2.GetValueOrDefault();
			}
		}
		if (!force)
		{
			LastWriteError = null;
			return true;
		}
		lock (_gate)
		{
			EnsureInit();
			if (_init == null && !_odn)
			{
				LastWriteError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dni();
				_writeOk = false;
				_writeProbedUtc = DateTime.UtcNow;
				return false;
			}
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<int, ProbeOutcome> dictionary = new Dictionary<int, ProbeOutcome>();
		bool inWriteProbe = _inWriteProbe;
		_inWriteProbe = true;
		try
		{
			int[] array = new int[3] { 0, 37, 9 };
			foreach (int num in array)
			{
				Range range = RangeOf(num);
				if ((object)range == null)
				{
					continue;
				}
				int? num2 = CurrentOf(num);
				if (num2.HasValue)
				{
					int valueOrDefault = num2.GetValueOrDefault();
					list.Add(num);
					ProbeOutcome o = (dictionary[num] = ProbeLeverRoundTrip(num, range, valueOrDefault, userInitiated));
					if (ProbeWritable(o))
					{
						list2.Add(num);
					}
				}
			}
		}
		finally
		{
			_inWriteProbe = inWriteProbe;
		}
		int count = list.Count;
		if (count == 0)
		{
			LastWriteError = null;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnJ());
			_writeOk = true;
			_writeProbedUtc = DateTime.UtcNow;
			return true;
		}
		bool flag = list2.Count > 0;
		_writeProbeRuns++;
		string[] obj = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnj(),
			flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti(),
			null,
			null,
			null
		};
		string text;
		if (!flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnK());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnk());
			defaultInterpolatedStringHandler.AppendFormatted(LastWriteError);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnL());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(list2.Count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler2.AppendFormatted(count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnl());
			defaultInterpolatedStringHandler2.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		obj[3] = text;
		obj[4] = (dictionary.Values.Any(SilentNoLand) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnM() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), dictionary.Where(delegate(KeyValuePair<int, ProbeOutcome> kv)
		{
			KeyValuePair<int, ProbeOutcome> keyValuePair2 = kv;
			return SilentNoLand(keyValuePair2.Value);
		}).Select(delegate(KeyValuePair<int, ProbeOutcome> kv)
		{
			KeyValuePair<int, ProbeOutcome> keyValuePair = kv;
			return keyValuePair.Key;
		})) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text2;
		if (_writeProbeRuns <= 1)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnm());
			defaultInterpolatedStringHandler3.AppendFormatted(_writeProbeRuns);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnN());
			text2 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		obj[5] = text2;
		LogService.Info(string.Concat(obj));
		if (flag)
		{
			LastWriteError = null;
		}
		_writeOk = flag;
		_writeProbedUtc = DateTime.UtcNow;
		_probeOutcomes = dictionary;
		_leverGrid = LearnGrids(dictionary);
		_lastProbeUserInitiated = userInitiated;
		_writableIds = list2;
		_probedIds = list;
		return flag;
	}

	private static void VerifyLanded(string what, (int id, int val)[] changes)
	{
		for (int i = 0; i < changes.Length; i++)
		{
			(int id, int val) tuple = changes[i];
			int item = tuple.id;
			int item2 = tuple.val;
			Range range = RangeOf(item);
			if ((object)range != null)
			{
				Report(what, item, Math.Clamp(item2, range.Min, range.Max));
			}
		}
	}

	private static void VerifyReset(string what, int[] ids)
	{
		foreach (int id in ids)
		{
			Range range = RangeOf(id);
			if ((object)range != null)
			{
				Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnn() + what, id, range.Default);
			}
		}
	}

	private static void ForgetIfAtFactory(int[] ids)
	{
		foreach (int num in ids)
		{
			if (!AmdLeverLedger.Noted(num).HasValue)
			{
				continue;
			}
			Range range = RangeOf(num);
			if ((object)range == null)
			{
				continue;
			}
			int? num2 = CurrentOf(num);
			if (num2.HasValue)
			{
				int valueOrDefault = num2.GetValueOrDefault();
				if (Math.Abs(RangeIsOffset(range) ? valueOrDefault : (valueOrDefault - range.Default)) <= ForgetToleranceOf(num, _odn, DriftToleranceOf(num)))
				{
					AmdLeverLedger.Forget(num);
					continue;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnO());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dno());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnP());
				defaultInterpolatedStringHandler.AppendFormatted(range.Default);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnp());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	internal static int ForgetToleranceOf(int id, bool isOverdriveN, int driftTolerance)
	{
		if (!isOverdriveN || id != 9)
		{
			return driftTolerance;
		}
		return 0;
	}

	internal static int DriftToleranceOf(int id)
	{
		switch (id)
		{
		case 0:
		case 8:
			return Math.Max(15, StepOf(id));
		case 37:
			return Math.Max(10, StepOf(id));
		default:
			return Math.Max(2, StepOf(id));
		}
	}

	private static void Report(string what, int id, int asked)
	{
		int? num = CurrentOf(id);
		int num2 = ProbeToleranceFor(id);
		_verifyChecked++;
		if (!Landed(asked, num, num2))
		{
			_verifyMissed++;
			HashSet<string> missSaid = _missSaid;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(asked);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			if (missSaid.Add(defaultInterpolatedStringHandler.ToStringAndClear()))
			{
				LogService.Warn(NotLandedLine(what, id, asked, num, num2));
			}
		}
	}

	internal static string NotLandedLine(string what, int id, int asked, int? got, int tol)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmJ());
		defaultInterpolatedStringHandler.AppendFormatted(what);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnQ());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnq());
		defaultInterpolatedStringHandler.AppendFormatted(id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnR());
		defaultInterpolatedStringHandler.AppendFormatted(asked);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnr());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnS());
		defaultInterpolatedStringHandler.AppendFormatted(tol);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dns());
		return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnT();
	}

	internal static void ResetWriteVerifyCounters()
	{
		if (AmdIoSession.ShouldRoute)
		{
			AmdIoSession.Call<object>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnU(), null, mutation: false, Array.Empty<object>());
			return;
		}
		lock (_gate)
		{
			_verifyChecked = 0;
			_verifyMissed = 0;
			_missSaid.Clear();
		}
	}

	internal static ProbeOutcome JudgeWriteProbe(int id, Range r, int cur, int step, int retryStep, Func<int, bool> write, Func<int?> read, Func<int, bool> restore)
	{
		step = Math.Max(1, step);
		int num = ProbeTargetFor(id, r, cur, step);
		if (num == cur)
		{
			return new ProbeOutcome(ProbeVerdict.Untestable, num, null, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		}
		if (!write(num))
		{
			return new ProbeOutcome(ProbeVerdict.Refused, num, null, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		}
		int? num2 = read();
		int num3 = ((num2.HasValue && Math.Abs(num2.GetValueOrDefault() - num) <= step - 1) ? 1 : 0);
		bool flag = (byte)num3 != 0;
		if (!restore(cur))
		{
			return new ProbeOutcome((!flag) ? ((!num2.HasValue) ? ProbeVerdict.Unreadable : ProbeVerdict.NoLand) : ProbeVerdict.Landed, num, num2, null, null, flag ? new int?(num) : null, RestoreLanded: false, RestoreRefused: true, (!flag) ? 1 : step);
		}
		if (!num2.HasValue)
		{
			return new ProbeOutcome(ProbeVerdict.Unreadable, num, null, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		}
		if (flag)
		{
			return new ProbeOutcome(ProbeVerdict.Landed, num, num2, null, null, null, RestoreLanded: true, RestoreRefused: false, (num2 != num) ? 1 : step);
		}
		if (retryStep <= step)
		{
			return new ProbeOutcome(ProbeVerdict.NoLand, num, num2, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		}
		int num4 = ProbeTargetFor(id, r, cur, retryStep);
		if (num4 == cur)
		{
			return new ProbeOutcome(ProbeVerdict.NoLand, num, num2, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		}
		if (!write(num4))
		{
			return new ProbeOutcome(ProbeVerdict.Refused, num, num2, num4, null, null, RestoreLanded: true, RestoreRefused: false, 1, retryStep);
		}
		int? num5 = read();
		int num6 = retryStep / 2;
		int num7 = ((num5.HasValue && Math.Abs(num5.GetValueOrDefault() - num4) <= num6) ? 1 : 0);
		bool flag2 = (byte)num7 != 0;
		bool flag3 = !restore(cur);
		int? num8 = (flag3 ? null : read());
		if (num8.HasValue && Math.Abs(num8.GetValueOrDefault() - cur) <= num6)
		{
			if (!num5.HasValue)
			{
				return new ProbeOutcome(ProbeVerdict.Unreadable, num, num2, num4, null, null, RestoreLanded: true, RestoreRefused: false, 1, retryStep);
			}
			if (!flag2)
			{
				return new ProbeOutcome(ProbeVerdict.NoLand, num, num2, num4, num5, null, RestoreLanded: true, RestoreRefused: false, 1, retryStep);
			}
			return new ProbeOutcome(ProbeVerdict.LandedOnRetry, num, num2, num4, num5, null, RestoreLanded: true, RestoreRefused: false, (num8 != cur) ? 1 : GridOf(cur, num2.Value, num5.Value), retryStep);
		}
		bool flag4 = restore(cur);
		flag3 = flag3 || !flag4;
		int? num9 = (flag4 ? read() : null);
		int num10 = ((num9.HasValue && Math.Abs(num9.GetValueOrDefault() - cur) <= num6) ? 1 : 0);
		bool flag5 = (byte)num10 != 0;
		return new ProbeOutcome(LeftAt: (!(!flag2 || flag5)) ? ((!flag4) ? new int?(num4) : (num9 ?? num5)) : null, Verdict: (!num5.HasValue) ? ProbeVerdict.Unreadable : ProbeVerdict.NoLand, Asked1: num, Read1: num2, Asked2: num4, Read2: num5, RestoreLanded: flag5, RestoreRefused: flag3, Grid: 1, RetryStep: retryStep);
	}

	internal static int GridOf(int cur, int read1, int read2)
	{
		int[] array = new int[2] { 5, 2 };
		foreach (int num in array)
		{
			if (read1 % num == 0 && read2 % num == 0 && (cur - read2) % num == 0)
			{
				return num;
			}
		}
		return 1;
	}

	internal static bool SilentNoLand(ProbeOutcome o)
	{
		if (o.Verdict == ProbeVerdict.NoLand)
		{
			int? asked = o.Asked2;
			if (asked.HasValue)
			{
				int valueOrDefault = asked.GetValueOrDefault();
				if (!o.RestoreRefused && o.RestoreLanded)
				{
					asked = o.Read2;
					if (asked.HasValue)
					{
						return Math.Abs(asked.GetValueOrDefault() - valueOrDefault) > o.RetryStep / 2;
					}
				}
			}
		}
		return false;
	}

	internal static bool RetryMovedNotReturned(ProbeOutcome o)
	{
		if (o.Verdict == ProbeVerdict.NoLand)
		{
			int? asked = o.Asked2;
			if (asked.HasValue)
			{
				int valueOrDefault = asked.GetValueOrDefault();
				if (!o.RestoreLanded)
				{
					asked = o.Read2;
					if (asked.HasValue)
					{
						return Math.Abs(asked.GetValueOrDefault() - valueOrDefault) <= o.RetryStep / 2;
					}
				}
			}
		}
		return false;
	}

	internal static bool ProbeWritable(ProbeOutcome o)
	{
		ProbeVerdict verdict = o.Verdict;
		if ((uint)verdict <= 1u || verdict == ProbeVerdict.Untestable)
		{
			return true;
		}
		return false;
	}

	internal static bool ProvenWritable(ProbeOutcome o)
	{
		if ((uint)o.Verdict <= 1u)
		{
			return true;
		}
		return false;
	}

	internal static int? ProbeNotesLeftAt(ProbeOutcome o, int cur, Range r, int driftTol)
	{
		if (!o.RestoreRefused && RetryMovedNotReturned(o))
		{
			int? leftAt = o.LeftAt;
			if (leftAt.HasValue)
			{
				int valueOrDefault = leftAt.GetValueOrDefault();
				if (Math.Abs(RangeIsOffset(r) ? cur : (cur - r.Default)) <= driftTol)
				{
					return valueOrDefault;
				}
			}
		}
		return null;
	}

	internal static bool IsRdna1Name(string? adapterName)
	{
		if (adapterName != null && adapterName.Length > 0)
		{
			return Rdna1NameRx.IsMatch(adapterName);
		}
		return false;
	}

	internal static string ProbeFailLabel(ProbeOutcome? outcome)
	{
		if (outcome.HasValue)
		{
			ProbeOutcome valueOrDefault = outcome.GetValueOrDefault();
			switch (valueOrDefault.Verdict)
			{
			case ProbeVerdict.NoLand:
				if (RetryMovedNotReturned(valueOrDefault))
				{
					if (!valueOrDefault.RestoreRefused)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjM();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjm();
				}
				if (valueOrDefault.Asked2.HasValue)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjQ();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjq();
			case ProbeVerdict.Unreadable:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjr();
			default:
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjR();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjR();
	}

	internal static int ProbeRetryStepOf(int id, bool overdriveN, bool userInitiated)
	{
		if (!(!overdriveN && userInitiated) || id != 0)
		{
			return 0;
		}
		return 10;
	}

	internal static string ProbeLogLine(int id, int cur, int step, int retryStep, ProbeOutcome o)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnu());
		defaultInterpolatedStringHandler.AppendFormatted(id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnV());
		defaultInterpolatedStringHandler.AppendFormatted(o.Asked1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnv());
		defaultInterpolatedStringHandler.AppendFormatted(o.Read1?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		int? asked = o.Asked2;
		string text2;
		if (asked.HasValue)
		{
			int valueOrDefault = asked.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnw());
			defaultInterpolatedStringHandler.AppendFormatted(retryStep);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnX());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnv());
			defaultInterpolatedStringHandler.AppendFormatted(o.Read2?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnx());
			defaultInterpolatedStringHandler.AppendFormatted(o.RestoreLanded ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dny() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnY());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(cur);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnW());
			defaultInterpolatedStringHandler.AppendFormatted(step);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text3 = text2;
		string text4;
		switch (o.Verdict)
		{
		case ProbeVerdict.LandedOnRetry:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnZ());
			defaultInterpolatedStringHandler.AppendFormatted(o.Grid);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnz());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			break;
		case ProbeVerdict.NoLand:
			if (RetryMovedNotReturned(o))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOA());
				defaultInterpolatedStringHandler.AppendFormatted(o.Read2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOa());
				defaultInterpolatedStringHandler.AppendFormatted(o.LeftAt?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				break;
			}
			if (o.Asked2.HasValue && !o.RestoreLanded)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOB();
				break;
			}
			if (o.Asked2.HasValue && o.Read2 == o.Read1)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOb();
				break;
			}
			if (o.Asked2.HasValue)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOC());
				defaultInterpolatedStringHandler.AppendFormatted(o.Read2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOc());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				break;
			}
			goto default;
		case ProbeVerdict.Refused:
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOD();
			break;
		default:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bhm());
			defaultInterpolatedStringHandler.AppendFormatted(o.Verdict);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOd());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			break;
		}
		return text + text3 + text4;
	}

	private static ProbeOutcome ProbeLeverRoundTrip(int id, Range r, int cur, bool userInitiated)
	{
		lock (_gate)
		{
			int step = StepOf(id);
			int num = ProbeRetryStepOf(id, IsOverdriveN, userInitiated);
			ProbeOutcome probeOutcome = JudgeWriteProbe(id, r, cur, step, num, delegate(int v)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fso());
				defaultInterpolatedStringHandler5.AppendFormatted(id);
				return SetRawCore(defaultInterpolatedStringHandler5.ToStringAndClear(), false, false, (id, v));
			}, () => CurrentOf(id), delegate(int v)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(23, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOf());
				defaultInterpolatedStringHandler4.AppendFormatted(id);
				return SetRawCore(defaultInterpolatedStringHandler4.ToStringAndClear(), false, false, (id, v));
			});
			if (probeOutcome.RestoreRefused)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOE());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOe());
				defaultInterpolatedStringHandler.AppendFormatted(cur);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOF());
				int? leftAt = probeOutcome.LeftAt;
				if (leftAt.HasValue)
				{
					int valueOrDefault = leftAt.GetValueOrDefault();
					AmdLeverLedger.Note(id, valueOrDefault);
				}
			}
			else if (!probeOutcome.Asked2.HasValue)
			{
				ProbeVerdict verdict = probeOutcome.Verdict;
				if (verdict != ProbeVerdict.Refused && verdict != ProbeVerdict.Untestable)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(23, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOf());
					defaultInterpolatedStringHandler2.AppendFormatted(id);
					Report(defaultInterpolatedStringHandler2.ToStringAndClear(), id, cur);
				}
			}
			else if (!probeOutcome.RestoreLanded)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(124, 4);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnu());
				defaultInterpolatedStringHandler3.AppendFormatted(id);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOG());
				defaultInterpolatedStringHandler3.AppendFormatted(num);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOg());
				defaultInterpolatedStringHandler3.AppendFormatted(cur);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOH());
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOh());
				defaultInterpolatedStringHandler3.AppendFormatted(CurrentOf(id)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOI());
				LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
				int? num2 = ProbeNotesLeftAt(probeOutcome, cur, r, DriftToleranceOf(id));
				if (num2.HasValue)
				{
					int valueOrDefault2 = num2.GetValueOrDefault();
					AmdLeverLedger.Note(id, valueOrDefault2);
				}
			}
			if (probeOutcome.Verdict != 0 && probeOutcome.Read1.HasValue)
			{
				LogService.Info(ProbeLogLine(id, cur, step, num, probeOutcome));
			}
			return probeOutcome;
		}
	}

	internal static int ProbeTargetFor(int id, Range r, int cur, int step)
	{
		if (step <= 0)
		{
			return cur;
		}
		bool flag = id switch
		{
			0 => true, 
			8 => true, 
			9 => true, 
			37 => false, 
			_ => true, 
		};
		int num = cur - step;
		int num2 = cur + step;
		if (flag && num >= r.Min)
		{
			return num;
		}
		if (!flag && num2 <= r.Max)
		{
			return num2;
		}
		if (num2 <= r.Max)
		{
			return num2;
		}
		if (num >= r.Min)
		{
			return num;
		}
		return cur;
	}

	internal static int ProbeToleranceFor(int id)
	{
		return Math.Max(0, StepOf(id) - 1);
	}

	internal static int StepOf(int id)
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOi(), 1, false, id);
		}
		if (IsOverdriveN)
		{
			return AmdOdn.StepOf(id);
		}
		return StepOfOd8(id, LearnedGridOf(id));
	}

	internal static int StepOfOd8(int id, int learnedGrid)
	{
		if (id != 8)
		{
			if (id != 0 || learnedGrid <= 1)
			{
				return 1;
			}
			return learnedGrid;
		}
		return 5;
	}

	internal static int LearnedGridOf(int id)
	{
		if (!AmdIoSession.ShouldRoute)
		{
			if (!_leverGrid.TryGetValue(id, out var value))
			{
				return 1;
			}
			return value;
		}
		return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOJ(), 1, id);
	}

	internal static int CoreSeatToleranceMhz(bool overdriveN, int odnStep, int learnedGrid)
	{
		if (!overdriveN)
		{
			if (learnedGrid <= 1)
			{
				return 1;
			}
			return learnedGrid - 1;
		}
		return odnStep;
	}

	internal static int CoreSeatToleranceMhz()
	{
		if (!AmdIoSession.ShouldRoute)
		{
			if (!IsOverdriveN)
			{
				return CoreSeatToleranceMhz(overdriveN: false, 1, LearnedGridOf(0));
			}
			return CoreSeatToleranceMhz(overdriveN: true, AmdOdn.StepOf(0), 1);
		}
		return AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOj(), 1, false);
	}

	internal static Dictionary<int, int> LearnGrids(IReadOnlyDictionary<int, ProbeOutcome> outcomes)
	{
		return outcomes.Where((KeyValuePair<int, ProbeOutcome> kv) => (uint)kv.Value.Verdict <= 1u && kv.Value.Grid > 1).ToDictionary((KeyValuePair<int, ProbeOutcome> kv) => kv.Key, (KeyValuePair<int, ProbeOutcome> kv) => kv.Value.Grid);
	}

	internal static ProbeOutcome? ProbeOutcomeOf(int id)
	{
		if (!AmdIoSession.ShouldRoute)
		{
			if (!_probeOutcomes.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}
		return AmdIoSession.Cached<ProbeOutcome?>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOK(), null, new object[1] { id });
	}

	public static bool LeverWritable(int id)
	{
		if (!AmdIoSession.ShouldRoute)
		{
			if (_probedIds.Contains(id))
			{
				return _writableIds.Contains(id);
			}
			return true;
		}
		if (!AmdIoSession.IsQuarantined)
		{
			return AmdIoSession.Cached(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOk(), true, id);
		}
		return false;
	}

	private static void ProbeBeforeFirstWrite()
	{
		try
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOL());
			CanWrite(force: true);
		}
		catch
		{
		}
	}

	public static void EnsureWriteProbed()
	{
		if (AmdIoSession.ShouldRoute)
		{
			AmdIoSession.Call<object>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOl(), null, mutation: true, Array.Empty<object>());
			return;
		}
		lock (_gate)
		{
			EnsureInit();
			if (!_odn && _init != null)
			{
				bool? writeOk = _writeOk;
				if (!writeOk.HasValue && !_inWriteProbe)
				{
					ProbeBeforeFirstWrite();
				}
			}
		}
	}

	public static void ScheduleStartupFanSamples()
	{
		if (!GpuInfo.HasAmd)
		{
			return;
		}
		Task.Run(async delegate
		{
			try
			{
				(int, int)[] array = new(int, int)[2]
				{
					(90, 90000),
					(600, 510000)
				};
				for (int i = 0; i < array.Length; i++)
				{
					(int, int) tuple = array[i];
					var (atSec, _) = tuple;
					await Task.Delay(tuple.Item2).ConfigureAwait(continueOnCapturedContext: false);
					Sensors sensors = ReadSensors();
					string message;
					if ((object)sensors != null)
					{
						IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
						IFormatProvider provider = invariantCulture;
						DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(47, 4, invariantCulture);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIw());
						handler.AppendFormatted(atSec);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIX());
						handler.AppendFormatted(sensors.FanRpm);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIx());
						handler.AppendFormatted(sensors.FanPct);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIY());
						handler.AppendFormatted(sensors.EdgeC);
						handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
						string text = string.Create(provider, ref handler);
						invariantCulture = CultureInfo.InvariantCulture;
						IFormatProvider provider2 = invariantCulture;
						DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(44, 4, invariantCulture);
						int? hotspotC = sensors.HotspotC;
						string value;
						if (hotspotC.HasValue)
						{
							int valueOrDefault = hotspotC.GetValueOrDefault();
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIy());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
							value = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						handler2.AppendFormatted(value);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
						handler2.AppendFormatted(sensors.PowerW);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIZ());
						handler2.AppendFormatted(sensors.UsagePct);
						handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIz());
						handler2.AppendFormatted(OverdriveWritesThisRun);
						message = text + string.Create(provider2, ref handler2);
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(75, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gIw());
						defaultInterpolatedStringHandler2.AppendFormatted(atSec);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giA());
						defaultInterpolatedStringHandler2.AppendFormatted(OverdriveWritesThisRun);
						message = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					LogService.Info(message);
				}
			}
			catch
			{
			}
		});
	}

	public static Sensors? ReadSensors()
	{
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<Sensors>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOO(), null, mutation: false, Array.Empty<object>());
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				return AmdOdn.ReadSensors();
			}
			if (_init == null)
			{
				return null;
			}
			try
			{
				AmdAdl.PMLogDataOutput pm = new AmdAdl.PMLogDataOutput
				{
					sensors = new AmdAdl.SingleSensorData[256]
				};
				if (AmdAdl.ADL2_New_QueryPMLogData_Get(_ctx, _adapter, ref pm) != 0)
				{
					return null;
				}
				int? hotspotC = ((pm.sensors[27].supported != 0) ? new int?(pm.sensors[27].value) : null);
				int powerW = 0;
				if (_powerId >= 0)
				{
					powerW = Val(_powerId);
				}
				else
				{
					int[] powerIdCandidates = PowerIdCandidates;
					foreach (int num in powerIdCandidates)
					{
						int num2 = Val(num);
						if (num2 >= 1 && num2 <= 1000)
						{
							_powerId = num;
							powerW = num2;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOo());
							defaultInterpolatedStringHandler.AppendFormatted(num);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOP());
							defaultInterpolatedStringHandler.AppendFormatted(num2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
							string text = defaultInterpolatedStringHandler.ToStringAndClear();
							string text2;
							if (num == 23)
							{
								text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							}
							else
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOp());
								defaultInterpolatedStringHandler.AppendFormatted(23);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOQ());
								text2 = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							LogService.Info(text + text2);
							break;
						}
					}
				}
				return new Sensors(Val(1), Val(2), Val(8), hotspotC, Val(14), Val(15), Val(21), powerW, Val(19), Opt(9), Opt(53));
				int? Opt(int id)
				{
					if (pm.sensors[id].supported == 0)
					{
						return null;
					}
					return pm.sensors[id].value;
				}
				int Val(int id)
				{
					if (pm.sensors[id].supported == 0)
					{
						return 0;
					}
					return pm.sensors[id].value;
				}
			}
			catch
			{
				return null;
			}
		}
	}

	public static IEnumerable<string> DumpPmLog()
	{
		if (AmdIoSession.ShouldRoute)
		{
			string[] array = AmdIoSession.Call(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOt(), Array.Empty<string>(), false);
			for (int i = 0; i < array.Length; i++)
			{
				yield return array[i];
			}
			yield break;
		}
		lock (_gate)
		{
			EnsureInit();
			if (_odn)
			{
				foreach (string item in AmdOdn.Dump())
				{
					yield return item;
				}
				yield break;
			}
			if (_init == null)
			{
				yield break;
			}
			AmdAdl.PMLogDataOutput pm = new AmdAdl.PMLogDataOutput
			{
				sensors = new AmdAdl.SingleSensorData[256]
			};
			int num;
			try
			{
				num = AmdAdl.ADL2_New_QueryPMLogData_Get(_ctx, _adapter, ref pm);
			}
			catch
			{
				yield break;
			}
			if (num != 0)
			{
				yield break;
			}
			for (int i = 0; i < 256; i++)
			{
				if (pm.sensors[i].supported != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsU());
					defaultInterpolatedStringHandler.AppendFormatted(i, -3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsu());
					defaultInterpolatedStringHandler.AppendFormatted(pm.sensors[i].value);
					yield return defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
		}
	}

	internal static AmdLegacyRecoveryProof? ReadLegacyRecoveryProof()
	{
		if (AmdIoSession.UiThread || AmdIoSession.IsQuarantined)
		{
			return null;
		}
		if (AmdIoSession.ShouldRoute)
		{
			return AmdIoSession.Call<AmdLegacyRecoveryProof>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOq(), null, mutation: false, Array.Empty<object>());
		}
		lock (_gate)
		{
			try
			{
				if (!AmdIoSession.IsOwner || _ctx == IntPtr.Zero || _adapter < 0 || _odn || _overdriveInfo.Version != 8)
				{
					return null;
				}
				string text = GpuInfo.FreshPrimaryPciIdForRecovery();
				if (!GpuRecoveryState.CardKeyValid(text) || !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOR(), StringComparison.OrdinalIgnoreCase) || !string.Equals(text, GpuInfo.PrimaryPciId, StringComparison.OrdinalIgnoreCase) || !LegacyNativeTargetMatches(text))
				{
					return null;
				}
				ConfigureNativeDebt();
				string identity = AmdRestoreDebt.Identity;
				byte[] array = AmdRestoreDebt.ReadSettledLegacyJournal(identity);
				if (array == null)
				{
					return null;
				}
				AmdAdl.OD8InitSetting oD8InitSetting = default(AmdAdl.OD8InitSetting);
				oD8InitSetting.count = 77;
				oD8InitSetting.od8SettingTable = new AmdAdl.OD8SingleInitSetting[77];
				AmdAdl.OD8InitSetting init = oD8InitSetting;
				bool flag = AmdAdl.ADL2_Overdrive8_Init_Setting_Get(_ctx, _adapter, ref init) != 0;
				if (!flag)
				{
					int count = init.count;
					flag = ((count < 1 || count > 77) ? true : false);
				}
				if (flag)
				{
					return null;
				}
				AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
				oD8CurrentSetting.count = init.count;
				oD8CurrentSetting.Od8SettingTable = new int[77];
				AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
				if (AmdAdl.ADL2_Overdrive8_Current_Setting_Get(_ctx, _adapter, ref current) != 0 || current.count != init.count)
				{
					return null;
				}
				int[] array2 = new int[4] { 0, 37, 9, 8 };
				foreach (int num in array2)
				{
					if (num >= init.count || num >= init.od8SettingTable.Length || num >= current.Od8SettingTable.Length)
					{
						return null;
					}
					AmdAdl.OD8SingleInitSetting oD8SingleInitSetting = init.od8SettingTable[num];
					if (oD8SingleInitSetting.maxValue <= oD8SingleInitSetting.minValue || oD8SingleInitSetting.defaultValue < oD8SingleInitSetting.minValue || oD8SingleInitSetting.defaultValue > oD8SingleInitSetting.maxValue || current.Od8SettingTable[num] != oD8SingleInitSetting.defaultValue)
					{
						return null;
					}
				}
				if (!string.Equals(text, GpuInfo.FreshPrimaryPciIdForRecovery(), StringComparison.OrdinalIgnoreCase) || !LegacyNativeTargetMatches(text))
				{
					return null;
				}
				byte[] array3 = AmdRestoreDebt.ReadSettledLegacyJournal(identity);
				if (array3 == null || !array.SequenceEqual(array3))
				{
					return null;
				}
				using SHA256 sHA = SHA256.Create();
				return new AmdLegacyRecoveryProof(text, identity, BitConverter.ToString(sHA.ComputeHash(array)).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), current.Od8SettingTable[0], current.Od8SettingTable[37], current.Od8SettingTable[9], current.Od8SettingTable[8]);
			}
			catch
			{
				return null;
			}
		}
	}

	private static bool LegacyNativeTargetMatches(string key)
	{
		int num = 0;
		bool flag = !_nativeAdapterIdentityKnown || AmdAdl.ADL2_Adapter_NumberOfAdapters_Get(_ctx, out num) != 0;
		if (!flag)
		{
			flag = ((num < 1 || num > 128) ? true : false);
		}
		if (flag)
		{
			return false;
		}
		int num2 = Marshal.SizeOf<AmdAdl.AdapterInfo>();
		nint num3 = Marshal.AllocHGlobal(num2 * num);
		try
		{
			if (AmdAdl.ADL2_Adapter_AdapterInfo_Get(_ctx, num3, num2 * num) != 0)
			{
				flag = false;
			}
			else
			{
				List<AmdAdl.AdapterInfo> list = new List<AmdAdl.AdapterInfo>();
				for (int i = 0; i < num; i++)
				{
					list.Add(Marshal.PtrToStructure<AmdAdl.AdapterInfo>(num3 + i * num2));
				}
				flag = LegacyNativeRowsMatch(key, _adapter, _nativeAdapterIdentity, list, (int index) => (Code: AmdAdl.ADL2_Adapter_Active_Get(_ctx, index, out var active), Active: active));
			}
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
		return flag;
	}

	internal static bool LegacyNativeRowsMatch(string key, int selectedIndex, string expectedIdentity, IReadOnlyList<AmdAdl.AdapterInfo> rows, Func<int, (int Code, int Active)> readActive)
	{
		int count = rows.Count;
		bool flag = ((count < 1 || count > 128) ? true : false);
		if (flag)
		{
			return false;
		}
		List<AmdAdl.AdapterInfo> list = new List<AmdAdl.AdapterInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (AmdAdl.AdapterInfo row in rows)
		{
			if (row.VendorID != 1002 || row.Exist == 0)
			{
				continue;
			}
			if (row.AdapterIndex < 0 || !hashSet.Add(row.AdapterIndex))
			{
				flag = false;
			}
			else
			{
				string text = AmdLegacyRecoveryEvidence.PciKey(row.UDID);
				string text2 = AmdLegacyRecoveryEvidence.PciKey(row.PNPString);
				if ((text.Length <= 0 || text2.Length <= 0 || !(text != text2)) && (text.Length != 0 || text2.Length != 0))
				{
					if (string.Equals((text.Length > 0) ? text : text2, key, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(row);
					}
					continue;
				}
				flag = false;
			}
			goto IL_025b;
		}
		List<AmdAdl.AdapterInfo> list2 = list.Where((AmdAdl.AdapterInfo adapterInfo) => adapterInfo.AdapterIndex == selectedIndex).ToList();
		if (list2.Count != 1)
		{
			return false;
		}
		AmdAdl.AdapterInfo adapterInfo2 = list2[0];
		if (adapterInfo2.BusNumber < 0 || adapterInfo2.DeviceNumber < 0 || adapterInfo2.FunctionNumber < 0 || Identity(adapterInfo2) != expectedIdentity)
		{
			return false;
		}
		bool flag2 = false;
		using (List<AmdAdl.AdapterInfo>.Enumerator enumerator2 = list.GetEnumerator())
		{
			while (true)
			{
				if (enumerator2.MoveNext())
				{
					AmdAdl.AdapterInfo current2 = enumerator2.Current;
					if (current2.BusNumber != adapterInfo2.BusNumber || current2.DeviceNumber != adapterInfo2.DeviceNumber || current2.FunctionNumber != adapterInfo2.FunctionNumber)
					{
						flag = false;
						break;
					}
					(int, int) tuple = readActive(current2.AdapterIndex);
					bool flag3 = tuple.Item1 != 0;
					if (!flag3)
					{
						count = tuple.Item2;
						flag3 = ((count < 0 || count > 1) ? true : false);
					}
					if (flag3)
					{
						flag = false;
						break;
					}
					if (tuple.Item2 != 0)
					{
						if (Identity(current2) != expectedIdentity)
						{
							flag = false;
							break;
						}
						flag2 |= current2.AdapterIndex == selectedIndex;
					}
					continue;
				}
				return flag2;
			}
		}
		goto IL_025b;
		IL_025b:
		return flag;
		static string Identity(AmdAdl.AdapterInfo adapterInfo)
		{
			return adapterInfo.UDID + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + adapterInfo.PNPString + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + adapterInfo.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + adapterInfo.DeviceNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + adapterInfo.FunctionNumber;
		}
	}

	private static string Hash(string s)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
	}

	internal static void ConfigureNativeDebt()
	{
		if (!AmdIoSession.IsOwner)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOr());
		}
		EnsureInit();
		string nameDriver = GpuInfo.CurrentIdentity.NameDriver;
		AmdRestoreDebt.Identity = (NativeDebtIdentityKnown(_adapter, _nativeAdapterIdentityKnown, GpuInfo.PrimaryPciId, nameDriver) ? Hash(GpuInfo.PrimaryPciId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + nameDriver + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + _nativeAdapterIdentity + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + _overdriveInfo.Version) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AmdRestoreDebt.Read = ReadDebtDomain;
		AmdRestoreDebt.Write = RestoreDebtDomain;
		AmdRestoreDebt.WriteBatch = RestoreDebtDomains;
		AmdRestoreDebt.Capabilities = DebtCapabilities;
		AmdRestoreDebt.StructuralCapabilities = DebtStructuralCapabilities;
		AmdRestoreDebt.MatchesFactoryTarget = (string name, int[] a, int[] b) => (a.Length == 1 && b.Length == 1 && name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(name.Substring(4, name.Length - 4), out var result3)) ? (Math.Abs((long)a[0] - (long)b[0]) <= ForgetToleranceOf(result3, isOverdriveN: false, DriftToleranceOf(result3))) : a.AsSpan().SequenceEqual(b);
		AmdRestoreDebt.MatchesTarget = (string name, int[] a, int[] b) => (a.Length == 1 && b.Length == 1 && name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(name.Substring(4, name.Length - 4), out var result2)) ? (Math.Abs((long)a[0] - (long)b[0]) <= ProbeToleranceFor(result2)) : a.AsSpan().SequenceEqual(b);
		AmdRestoreDebt.LedgerIds = delegate(string name)
		{
			if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV())
			{
				return new int[3] { 0, 1, 37 };
			}
			if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu())
			{
				return new int[1] { 8 };
			}
			if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW())
			{
				return new int[1] { 9 };
			}
			int result;
			return (name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(name.Substring(4, name.Length - 4), out result)) ? new int[1] { result } : Array.Empty<int>();
		};
	}

	internal static bool NativeDebtIdentityKnown(int adapter, bool nativeIdentifyingFieldKnown, string? primaryPci, string? driver)
	{
		string[] array = (primaryPci ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split(':');
		if (adapter >= 0 && nativeIdentifyingFieldKnown && GpuIdentity.Known(driver) && array.Length == 4 && array.All((string p) => p.Length == 4 && ushort.TryParse(p, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var _)) && array[0].Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bdi(), StringComparison.OrdinalIgnoreCase) && array[1] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOS())
		{
			if (!(array[2] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOS()))
			{
				return array[3] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOS();
			}
			return true;
		}
		return false;
	}

	private static string DebtCapabilities(string domain)
	{
		if (domain.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOs(), StringComparison.Ordinal))
		{
			if (!_odn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return AmdOdn.DebtCapabilities(domain);
		}
		if (domain.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(domain.Substring(4, domain.Length - 4), out var result) && _init != null && result >= 0 && result < _init.Length)
		{
			Range range = RangeOf(result);
			if ((object)range != null)
			{
				return Hash(JsonSerializer.Serialize(new
				{
					Version = _overdriveInfo.Version,
					Caps = _overdriveInfo.Caps,
					Count = Od8Count,
					Id = result,
					Range = range
				}));
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private static string DebtStructuralCapabilities(string domain)
	{
		if (domain.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(domain.Substring(4, domain.Length - 4), out var result) && _init != null && result >= 0 && result < _init.Length)
		{
			Range range = RangeOf(result);
			if ((object)range != null)
			{
				return Hash(JsonSerializer.Serialize(new
				{
					Version = _overdriveInfo.Version,
					Caps = _overdriveInfo.Caps,
					Count = Od8Count,
					Id = result,
					Min = range.Min,
					Max = range.Max
				}));
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private static int[]? ReadDebtDomain(string name)
	{
		if (name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOs(), StringComparison.Ordinal))
		{
			if (!_odn)
			{
				return null;
			}
			return AmdOdn.ReadDebtDomain(name);
		}
		if (name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(name.Substring(4, name.Length - 4), out var result))
		{
			int? num = CurrentOf(result);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				return new int[1] { valueOrDefault };
			}
		}
		return null;
	}

	private static bool RestoreDebtDomains(IReadOnlyList<AmdRestoreDebt.Domain> domains)
	{
		AmdRestoreDebt.Domain[] array = domains.Where((AmdRestoreDebt.Domain x) => x.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal)).ToArray();
		if (array.Length != 0)
		{
			AmdAdl.OD8SetSetting oD8SetSetting = default(AmdAdl.OD8SetSetting);
			oD8SetSetting.count = Od8Count;
			oD8SetSetting.od8SettingTable = new AmdAdl.OD8SingleSetSetting[77];
			AmdAdl.OD8SetSetting set = oD8SetSetting;
			AmdRestoreDebt.Domain[] array2 = array;
			int num = 0;
			while (num < array2.Length)
			{
				AmdRestoreDebt.Domain domain = array2[num];
				string name = domain.Name;
				if (int.TryParse(name.Substring(4, name.Length - 4), out var result) && result >= 0 && result < set.od8SettingTable.Length && domain.Original.Length == 1)
				{
					Range range = RangeOf(result);
					if ((object)range != null && domain.Original[0] >= range.Min && domain.Original[0] <= range.Max)
					{
						set.od8SettingTable[result] = new AmdAdl.OD8SingleSetSetting
						{
							requested = 1,
							value = domain.Original[0]
						};
						num++;
						continue;
					}
				}
				return false;
			}
			AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
			oD8CurrentSetting.count = Od8Count;
			oD8CurrentSetting.Od8SettingTable = new int[77];
			AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
			if (AmdAdl.ADL2_Overdrive8_Setting_Set(_ctx, _adapter, ref set, ref current) != 0)
			{
				return false;
			}
			Interlocked.Increment(ref _odWritesThisRun);
		}
		foreach (AmdRestoreDebt.Domain item in domains.Where((AmdRestoreDebt.Domain x) => !x.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal)))
		{
			if (!RestoreDebtDomain(item.Name, item.Original))
			{
				return false;
			}
		}
		return true;
	}

	private static bool RestoreDebtDomain(string name, int[] values)
	{
		if (name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOs(), StringComparison.Ordinal))
		{
			if (_odn)
			{
				return AmdOdn.RestoreDebtDomain(name, values);
			}
			return false;
		}
		if (name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal) && int.TryParse(name.Substring(4, name.Length - 4), out var result) && values.Length == 1)
		{
			Range range = RangeOf(result);
			if ((object)range != null && values[0] >= range.Min && values[0] <= range.Max)
			{
				AmdAdl.OD8SetSetting oD8SetSetting = default(AmdAdl.OD8SetSetting);
				oD8SetSetting.count = Od8Count;
				oD8SetSetting.od8SettingTable = new AmdAdl.OD8SingleSetSetting[77];
				AmdAdl.OD8SetSetting set = oD8SetSetting;
				set.od8SettingTable[result] = new AmdAdl.OD8SingleSetSetting
				{
					requested = 1,
					value = values[0]
				};
				AmdAdl.OD8CurrentSetting oD8CurrentSetting = default(AmdAdl.OD8CurrentSetting);
				oD8CurrentSetting.count = Od8Count;
				oD8CurrentSetting.Od8SettingTable = new int[77];
				AmdAdl.OD8CurrentSetting current = oD8CurrentSetting;
				int num = AmdAdl.ADL2_Overdrive8_Setting_Set(_ctx, _adapter, ref set, ref current);
				if (num == 0)
				{
					Interlocked.Increment(ref _odWritesThisRun);
				}
				return num == 0;
			}
		}
		return false;
	}

	private static void SettleCompletedReset(int[] ids)
	{
		AmdRestoreDebt.SettleReset(delegate(AmdRestoreDebt.Domain domain, int[] now)
		{
			if (domain.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOs(), StringComparison.Ordinal))
			{
				if (!_odn)
				{
					return (AmdRestoreDebt.ResetSettlement?)null;
				}
				return AmdOdn.ProjectResetSettlement(domain, now, ids);
			}
			if (domain.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT(), StringComparison.Ordinal))
			{
				string name = domain.Name;
				if (int.TryParse(name.Substring(4, name.Length - 4), out var result) && ids.Contains(result) && now.Length == 1)
				{
					Range range = RangeOf(result);
					if ((object)range != null)
					{
						if (Math.Abs((long)now[0] - (long)range.Default) > ForgetToleranceOf(result, isOverdriveN: false, DriftToleranceOf(result)))
						{
							return (AmdRestoreDebt.ResetSettlement?)null;
						}
						return new AmdRestoreDebt.ResetSettlement((int[])now.Clone(), new int[1] { result });
					}
				}
			}
			return (AmdRestoreDebt.ResetSettlement?)null;
		});
	}

	private static void DebtBeforeOd8(AmdAdl.OD8SetSetting set)
	{
		ConfigureNativeDebt();
		for (int i = 0; i < set.od8SettingTable.Length; i++)
		{
			AmdAdl.OD8SingleSetSetting oD8SingleSetSetting = set.od8SettingTable[i];
			if (oD8SingleSetSetting.requested != 0)
			{
				int num = ((oD8SingleSetSetting.reset != 0 && _init != null) ? _init[i].defaultValue : oD8SingleSetSetting.value);
				AmdRestoreDebt.Before(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT() + i, ReadDebtDomain(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT() + i), new int[1] { num }, (oD8SingleSetSetting.reset == 0) ? null : new int[1] { num });
			}
		}
	}

	private static void DebtAfterOd8(AmdAdl.OD8SetSetting set)
	{
		for (int i = 0; i < set.od8SettingTable.Length; i++)
		{
			if (set.od8SettingTable[i].requested != 0)
			{
				AmdRestoreDebt.After(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOT() + i);
			}
		}
	}

	internal static object? NativeDispatch(string operation, JsonElement a)
	{
		if (operation != null)
		{
			switch (operation.Length)
			{
			case 9:
				switch (operation[0])
				{
				case 'A':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA())
					{
						return Available;
					}
					break;
				case 'C':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmz())
					{
						return CurrentOf(a[0].GetInt32());
					}
					break;
				case 'R':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNT())
					{
						return ReinitAdl();
					}
					break;
				case 'O':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmR())
					{
						return OdnMemTop();
					}
					break;
				case 'D':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOt())
					{
						return DumpPmLog().ToArray();
					}
					break;
				}
				break;
			case 13:
				switch (operation[0])
				{
				case 'O':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNs())
					{
						return OverdriveInfo;
					}
					break;
				case 'S':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dna())
					{
						return SetFanFlatPct(a[0].GetInt32());
					}
					break;
				}
				break;
			case 20:
				switch (operation[0])
				{
				case 'O':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmS())
					{
						return OdnMemoryWriteCounts();
					}
					break;
				case 'C':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOj())
					{
						return CoreSeatToleranceMhz();
					}
					break;
				}
				break;
			case 11:
				switch (operation[0])
				{
				case 'R':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOO())
					{
						return ReadSensors();
					}
					break;
				case 'S':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnE())
					{
						return SnapshotFan();
					}
					break;
				}
				break;
			case 10:
				switch (operation[0])
				{
				case 'R':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dne())
					{
						return RestoreFan(a[0].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					}
					break;
				case 'S':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNk())
					{
						return SetRawCore(a[0].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), a[1].GetBoolean(), a[2].GetBoolean(), a[3].Deserialize<(int, int)[]>(AmdIoSession.Json) ?? Array.Empty<(int, int)>());
					}
					break;
				}
				break;
			case 8:
				switch (operation[0])
				{
				case 'R':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNR())
					{
						return ResetRaw(a[0].GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), a[1].Deserialize<int[]>() ?? Array.Empty<int>());
					}
					break;
				case 'C':
					if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnI())
					{
						return CanWrite(a[0].GetBoolean(), a[1].GetBoolean());
					}
					break;
				}
				break;
			case 12:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmq())
				{
					return IsOverdriveN;
				}
				break;
			case 7:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmQ())
				{
					return RangeOf(a[0].GetInt32());
				}
				break;
			case 23:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOq())
				{
					return ReadLegacyRecoveryProof();
				}
				break;
			case 22:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmH())
				{
					return TryRecoverAvailability();
				}
				break;
			case 16:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmr())
				{
					return OdnMemoryNowText();
				}
				break;
			case 18:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dms())
				{
					return OdnPowerStockKnown;
				}
				break;
			case 19:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc())
				{
					return AmdHardwareSensors.Read();
				}
				break;
			case 15:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNy())
				{
					return RestorePowerPct(a[0].GetInt32());
				}
				break;
			case 14:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIs())
				{
					return DescribeLevers().ToArray();
				}
				break;
			case 6:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOi())
				{
					return StepOf(a[0].GetInt32());
				}
				break;
			case 17:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOl())
				{
					return NativeVoid(EnsureWriteProbed);
				}
				break;
			case 24:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnU())
				{
					return NativeVoid(ResetWriteVerifyCounters);
				}
				break;
			case 21:
				if (operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmT())
				{
					return NativeVoid(LogVoltageLeverSurvey);
				}
				break;
			}
		}
		throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOU() + operation);
	}

	private static object? NativeVoid(Action action)
	{
		action();
		return null;
	}

	internal static Dictionary<string, JsonElement> NativeState()
	{
		Dictionary<string, JsonElement> state = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhA(), _init != null || _odn, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOu(), WasEverReady, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmq(), _odn, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmi(), OverdriveNIfKnown, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dms(), _odn && AmdOdn.PowerStockKnown, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnH(), WriteSupported, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnh(), WriteProbed, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNA(), LastWriteError, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dnt(), WriteVerifyCounters, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOV(), OverdriveWritesThisRun, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOn(), PowerSensorInfo, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNs(), _overdriveInfo, Array.Empty<object>());
		Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOj(), CoreSeatToleranceMhz(), Array.Empty<object>());
		for (int i = 0; i < 77; i++)
		{
			Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmQ(), RangeOf(i), new object[1] { i });
			Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOi(), StepOf(i), new object[1] { i });
			Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOJ(), LearnedGridOf(i), new object[1] { i });
			Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOK(), ProbeOutcomeOf(i), new object[1] { i });
			Put(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOk(), LeverWritable(i), new object[1] { i });
		}
		return state;
		void Put(string op, object? value, object?[] args)
		{
			state[op + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + JsonSerializer.Serialize(args, AmdIoSession.Json)] = JsonSerializer.SerializeToElement(value, AmdIoSession.Json);
		}
	}
}
