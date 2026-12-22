using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibreHardwareMonitor.Hardware;
using ONYX.App.Engine;
using ONYX.App.Models;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class HealthMonitorService : IDisposable
{
	private sealed class Sticky
	{
		private readonly object _sync = new object();

		private float? _value;

		private long _atMs;

		public float? Value
		{
			get
			{
				lock (_sync)
				{
					float? value = _value;
					float? result;
					if (value.HasValue)
					{
						float valueOrDefault = value.GetValueOrDefault();
						if (StickyAlive(_atMs, Environment.TickCount64))
						{
							result = valueOrDefault;
							goto IL_004f;
						}
					}
					result = null;
					goto IL_004f;
					IL_004f:
					return result;
				}
			}
		}

		public (float? Value, long AtMs) Read()
		{
			lock (_sync)
			{
				float? value = _value;
				float? item;
				if (value.HasValue)
				{
					float valueOrDefault = value.GetValueOrDefault();
					if (StickyAlive(_atMs, Environment.TickCount64))
					{
						item = valueOrDefault;
						goto IL_004f;
					}
				}
				item = null;
				goto IL_004f;
				IL_004f:
				return (Value: item, AtMs: _atMs);
			}
		}

		public void Set(float? fresh, int measuredAgeMs = 0)
		{
			if (!fresh.HasValue)
			{
				return;
			}
			float valueOrDefault = fresh.GetValueOrDefault();
			long num = Environment.TickCount64 - Math.Max(0, measuredAgeMs);
			lock (_sync)
			{
				float? value = _value;
				if (!value.HasValue || num >= _atMs)
				{
					_value = valueOrDefault;
					_atMs = num;
				}
			}
		}
	}

	private enum HlpKind
	{
		Temp,
		Power,
		Clock
	}

	private sealed record HelperCpuInfo(IReadOnlyList<string>? Sensors, string? TempSrc, string? PowerSrc, string? ClockSrc)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfU());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfu());
			builder.Append(Sensors);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfV());
			builder.Append((object?)TempSrc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfv());
			builder.Append((object?)PowerSrc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfW());
			builder.Append((object?)ClockSrc);
			return true;
		}
	}

	private enum CpuMsr
	{
		Unknown,
		Live,
		Dead
	}

	private static class TimerRes
	{
		private struct PowerThrottling
		{
			public uint Version;

			public uint ControlMask;

			public uint StateMask;
		}

		[DllImport("winmm.dll")]
		private static extern uint timeBeginPeriod(uint p);

		[DllImport("winmm.dll")]
		private static extern uint timeEndPeriod(uint p);

		[DllImport("kernel32.dll")]
		private static extern bool SetProcessInformation(nint h, int cls, ref PowerThrottling info, int len);

		static TimerRes()
		{
			try
			{
				PowerThrottling info = new PowerThrottling
				{
					Version = 1u,
					ControlMask = 4u,
					StateMask = 0u
				};
				using Process process = Process.GetCurrentProcess();
				SetProcessInformation(process.Handle, 4, ref info, Marshal.SizeOf<PowerThrottling>());
			}
			catch
			{
			}
		}

		public static void Begin()
		{
			try
			{
				timeBeginPeriod(1u);
			}
			catch
			{
			}
		}

		public static void End()
		{
			try
			{
				timeEndPeriod(1u);
			}
			catch
			{
			}
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private sealed class MemoryStatusEx
	{
		public uint dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatusEx));

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;
	}

	public readonly record struct DriveUsage(string Letter, int UsedPct, int FreeGb, int TotalGb)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfw());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfX());
			builder.Append((object?)Letter);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfx());
			builder.Append(UsedPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfY());
			builder.Append(FreeGb.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfy());
			builder.Append(TotalGb.ToString());
			return true;
		}
	}

	internal const int CheckIntervalMs = 7000;

	private const int HotIntervalMs = 3000;

	private readonly AgentSettingsService _settingsService;

	private readonly ServerApiClient _api;

	private readonly System.Windows.Forms.Timer _timer;

	private readonly Dictionary<string, DateTime> _lastSentUtc = new Dictionary<string, DateTime>();

	private readonly Dictionary<string, DateTime> _overSinceUtc = new Dictionary<string, DateTime>();

	private Computer? _computer;

	private bool _sensorsAvailable;

	private volatile bool _running;

	private bool _busy;

	private readonly object _sensorGate = new object();

	private const int StickyMs = 20000;

	private readonly Sticky _cpuTemp = new Sticky();

	private readonly Sticky _gpuTemp = new Sticky();

	private readonly Sticky _gpuPower = new Sticky();

	private readonly Sticky _gpuClock = new Sticky();

	private readonly Sticky _gpuThermalMax = new Sticky();

	private readonly Sticky _gpuHotSpot = new Sticky();

	private readonly Sticky _gpuVramTemp = new Sticky();

	private readonly Sticky _cpuPower = new Sticky();

	private readonly Sticky _cpuClock = new Sticky();

	private readonly Sticky _ramUsed = new Sticky();

	private readonly Sticky _gpuFanRpm = new Sticky();

	private readonly Sticky _gpuFanPct = new Sticky();

	private readonly Sticky _gpuLoad = new Sticky();

	private readonly Sticky _gpuVram = new Sticky();

	private readonly Sticky _gpuMemClock = new Sticky();

	private readonly Sticky _cpuLoad = new Sticky();

	private readonly Sticky _gpuVolt = new Sticky();

	private int _gpuTicks;

	private int _gpuEdgeSeen;

	private int _gpuHotSeen;

	private int _gpuVramSeen;

	private volatile float _ramTotalGb;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private volatile float _hlpCpuTemp;

	private volatile float _hlpCpuPower;

	private volatile float _hlpCpuClock;

	private volatile int _hlpGpuPowerPcm;

	private volatile float _hlpGpuHotspotC;

	private long _hlpAskedAtMs = -1L;

	private long _hlpOkAtMs = -1L;

	private volatile int _hlpAgeMs = -1;

	private volatile bool _hlpAnswering;

	private volatile string _hlpLastFail = string.Empty;

	private volatile bool _hlpStaleLogged;

	private volatile bool _hlpBusy;

	private volatile int _hlpSweepSeenMs = -1;

	private volatile int _hlpAgelessRun;

	private long _cadenceLogAtMs = -1L;

	private volatile int _cadenceLogPeriodMs;

	internal const int HlpGapMs = 3000;

	internal const int HlpGapFloorMs = 500;

	internal const int HlpDemandWindowMs = 5000;

	private const int HlpIdleFloorMs = 250;

	internal const int HlpStaleMs = 30000;

	private readonly object _demandGate = new object();

	private int _demandGapMs = -1;

	private long _demandAtMs = -1L;

	internal const int SweepUnknown = -1;

	internal const int AgelessRepliesToDemote = 3;

	private const int CadenceLogFloorMs = 30000;

	private HelperCpuInfo? _hlpCpuInfo;

	private CpuMsr _cpuMsr;

	private bool _cpuMsrLiveAtInit;

	private int _cpuMsrMisses;

	private DateTime _cpuMsrDeadUtc;

	private const int CpuMsrMissesToGiveUp = 3;

	private static readonly TimeSpan CpuMsrRetryGap = TimeSpan.FromMinutes(5.0);

	private bool _lhmNvmlDetached;

	private volatile bool _ovlBusy;

	private long _lastOvlReadMs = -1L;

	private volatile bool _ovlOffLogged;

	private const int SweepIdleFloorMs = 250;

	private volatile bool _gpuKickBusy;

	private DateTime _lastGpuKick = DateTime.MinValue;

	private const double TempHysteresisC = 2.0;

	private const double PctHysteresis = 3.0;

	private long _lastCpuHwAtMs = -1L;

	private volatile int _cpuHwCostMs;

	internal const int CpuHwUpdateMinGapMs = 2500;

	private string? _gpuPowerSource;

	private readonly HashSet<string> _gpuPowerSourcesLogged = new HashSet<string>(StringComparer.Ordinal);

	private double? _gpuTdpW;

	private (int Usage, int Fields, int Instant, int Average)? _nvmlLastFailRc;

	private long _nvmlWarnAtMs;

	private bool _nvmlNoPowerSensor;

	private const int NvmlWarnGapMs = 60000;

	private readonly Func<float?> _readNvidiaVoltageMv = () => GpuInfo.HasNvidia ? GpuVoltage.ReadCoreMv() : null;

	private static readonly string[] VramUsedSensorNames = new string[2]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvq()
	};

	private readonly object _cpuLoadGate = new object();

	private long _cpuPrevIdle;

	private long _cpuPrevBusy;

	private float? _cpuLoadLast;

	private const int CpuLoadMinWindowMs = 200;

	private Stopwatch? _cpuLoadWindow;

	private const int HlpHotspotGiveUp = 3;

	private int _hlpHotspotMisses;

	private bool _hlpHotspotLogged;

	private string? _gpuTempLastFail;

	private long _gpuTempWarnAtMs;

	private int _gpuTempFailsSinceWarn;

	private const int GpuTempWarnGapMs = 60000;

	private bool _gpuTickFailed;

	private HardwareType? _primaryGpuType;

	private IHardware? _pinnedGpu;

	private bool _pinnedGpuResolved;

	private bool _amdSensorsIsolated;

	private string _amdSensorPci = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private string _amdSensorDriver = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private AmdHardwareSensors.Sample? _amdSensorSample;

	private List<DriveUsage> _drives = new List<DriveUsage>();

	private static int _driveScanRunning;

	private static List<DriveUsage> _lastDrives = new List<DriveUsage>();

	public AlertSettingsDto Settings { get; private set; } = new AlertSettingsDto();


	public bool GpuSensorsProbed
	{
		get
		{
			if (Volatile.Read(ref _gpuEdgeSeen) != 1)
			{
				return Volatile.Read(ref _gpuTicks) >= 5;
			}
			return true;
		}
	}

	public bool GpuEdgeAvailable => Volatile.Read(ref _gpuEdgeSeen) == 1;

	public bool GpuHotspotAvailable => Volatile.Read(ref _gpuHotSeen) == 1;

	public bool GpuVramAvailable => Volatile.Read(ref _gpuVramSeen) == 1;

	public bool SensorsRunning => _running;

	public float? LastCpuTempC => _cpuTemp.Value;

	public float? LastGpuTempC => _gpuTemp.Value;

	public (float? TempC, long AtMs) LastGpuTempSample => _gpuTemp.Read();

	public float? LastGpuThermalMaxC => _gpuThermalMax.Value;

	public float? LastGpuHotspotC => _gpuHotSpot.Value;

	public float? LastGpuVramTempC => _gpuVramTemp.Value;

	public float? LastGpuPowerW => _gpuPower.Value;

	public float? LastGpuClockMhz => _gpuClock.Value;

	public float? LastCpuPowerW => _cpuPower.Value;

	public float? LastCpuClockMhz => _cpuClock.Value;

	public float? LastRamUsedGb => _ramUsed.Value;

	public float RamTotalGb => _ramTotalGb;

	public float? LastGpuFanRpm => _gpuFanRpm.Value;

	public float? LastGpuFanPct => _gpuFanPct.Value;

	public static float? LastGpuFanPctStatic { get; private set; }

	public static bool GpuSensorsSampled { get; private set; }

	public float? LastGpuLoadPct => _gpuLoad.Value;

	public float? LastGpuVramMb => _gpuVram.Value;

	public float? LastGpuMemClockMhz => _gpuMemClock.Value;

	public float? LastCpuLoadPct => _cpuLoad.Value;

	public float? LastGpuVoltageV => _gpuVolt.Value;

	internal bool CpuMsrInProcess => _cpuMsr == CpuMsr.Live;

	public IReadOnlyList<DriveUsage> Drives => _drives;

	public event Action<AlertLogItem>? AlertRaised;

	internal static bool StickyAlive(long atMs, long nowMs)
	{
		return nowMs - atMs <= 20000;
	}

	private void NoteGpuCaps((float? Edge, float? HotSpot, float? Junction) t)
	{
		Interlocked.Increment(ref _gpuTicks);
		float? num;
		(num, _, _) = t;
		if (num.HasValue)
		{
			Volatile.Write(ref _gpuEdgeSeen, 1);
		}
		num = t.HotSpot;
		if (num.HasValue)
		{
			Volatile.Write(ref _gpuHotSeen, 1);
		}
		num = t.Junction;
		if (num.HasValue)
		{
			Volatile.Write(ref _gpuVramSeen, 1);
		}
	}

	public HealthMonitorService(AgentSettingsService settingsService, ServerApiClient api)
	{
		_settingsService = settingsService;
		_api = api;
		_timer = new System.Windows.Forms.Timer
		{
			Interval = 7000
		};
		_timer.Tick += async delegate
		{
			await TickAsync();
		};
		ReloadAlertConfig();
		LoadCooldowns();
	}

	private TimeSpan CooldownRetention()
	{
		TimeSpan timeSpan = TimeSpan.FromMinutes(Math.Max(1, Settings.CooldownMinutes));
		TimeSpan timeSpan2 = TimeSpan.FromHours(24.0);
		if (!(timeSpan > timeSpan2))
		{
			return timeSpan2;
		}
		return timeSpan;
	}

	private static bool TryParseUtc(string? iso, out DateTime utc)
	{
		utc = default(DateTime);
		if (string.IsNullOrEmpty(iso))
		{
			return false;
		}
		if (!DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return false;
		}
		utc = result.ToUniversalTime();
		return true;
	}

	private void LoadCooldowns()
	{
		try
		{
			Dictionary<string, string> alertCooldownAt = _settingsService.Settings.AlertCooldownAt;
			if (alertCooldownAt.Count == 0)
			{
				return;
			}
			TimeSpan timeSpan = CooldownRetention();
			bool flag = false;
			foreach (string item in alertCooldownAt.Keys.ToList())
			{
				if (TryParseUtc(alertCooldownAt[item], out var utc) && DateTime.UtcNow - utc < timeSpan && utc <= DateTime.UtcNow)
				{
					_lastSentUtc[item] = utc;
					continue;
				}
				alertCooldownAt.Remove(item);
				flag = true;
			}
			if (flag)
			{
				_settingsService.Save();
			}
		}
		catch
		{
		}
	}

	private void MarkSent(string key)
	{
		DateTime utcNow = DateTime.UtcNow;
		_lastSentUtc[key] = utcNow;
		try
		{
			Dictionary<string, string> alertCooldownAt = _settingsService.Settings.AlertCooldownAt;
			alertCooldownAt[key] = utcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
			TimeSpan timeSpan = CooldownRetention();
			foreach (string item in alertCooldownAt.Keys.ToList())
			{
				if (!TryParseUtc(alertCooldownAt[item], out var utc) || utcNow - utc >= timeSpan)
				{
					alertCooldownAt.Remove(item);
				}
			}
			_settingsService.Save();
		}
		catch
		{
		}
	}

	public void ReloadAlertConfig()
	{
		AgentSettings settings = _settingsService.Settings;
		Settings = new AlertSettingsDto
		{
			AlertsEnabled = (settings.AlertsEnabled ? 1 : 0),
			CpuWarnC = settings.AlertCpuWarnC,
			CpuCritC = settings.AlertCpuCritC,
			GpuWarnC = settings.AlertGpuWarnC,
			GpuCritC = settings.AlertGpuCritC,
			RamWarnPct = settings.AlertRamWarnPct,
			CooldownMinutes = settings.AlertCooldownMin,
			FpsEnabled = (settings.FpsEnabled ? 1 : 0),
			DiskFreePct = settings.AlertDiskFreePct
		};
	}

	public void ApplyServerSettings(AlertSettingsDto? dto)
	{
		ReloadAlertConfig();
	}

	public void Start()
	{
		if (!_running)
		{
			_running = true;
			_ovlOffLogged = false;
			InitSensors();
			try
			{
				_drives = ReadAllDrivesGuarded();
				SyncDiskRules(_drives);
			}
			catch
			{
			}
			_timer.Start();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dup());
			defaultInterpolatedStringHandler.AppendFormatted(_sensorsAvailable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duq());
			defaultInterpolatedStringHandler.AppendFormatted(_cpuMsrLiveAtInit ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dur());
			float? item = ReadGpuTemps().Edge;
			defaultInterpolatedStringHandler.AppendFormatted((item.HasValue && item.GetValueOrDefault() > 0f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public void Stop()
	{
		if (_running)
		{
			_running = false;
			_timer.Stop();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duS());
		}
	}

	internal static (bool Fresh, int AgeMs) HelperSampleAge(long okAtMs, int reportedAgeMs, long nowMs, int maxAgeMs)
	{
		if (okAtMs < 0)
		{
			return (Fresh: false, AgeMs: 0);
		}
		int num = (int)Math.Clamp(nowMs - okAtMs, 0L, 2147483647L);
		int num2 = (int)((reportedAgeMs < 0) ? num : Math.Min((long)reportedAgeMs + (long)num, 2147483647L));
		return (Fresh: num2 <= maxAgeMs, AgeMs: num2);
	}

	internal static bool ShouldLogHelperStale(bool alreadyLogged, bool fresh, long okAtMs)
	{
		if (!fresh && !alreadyLogged)
		{
			return okAtMs >= 0;
		}
		return false;
	}

	internal static int AgeOrUnknown(int? reportedAgeMs)
	{
		if (reportedAgeMs.HasValue)
		{
			int valueOrDefault = reportedAgeMs.GetValueOrDefault();
			if (valueOrDefault >= 0)
			{
				return valueOrDefault;
			}
		}
		return -1;
	}

	private float? CpuFallback(float? own, HlpKind kind)
	{
		int ageMs;
		return CpuFallback(own, kind, out ageMs);
	}

	private float? CpuFallback(float? own, HlpKind kind, out int ageMs)
	{
		ageMs = 0;
		if (own.HasValue)
		{
			float valueOrDefault = own.GetValueOrDefault();
			if (valueOrDefault > 0f)
			{
				return valueOrDefault;
			}
		}
		QueryHelperSensorsThrottled();
		long okAtMs = Volatile.Read(ref _hlpOkAtMs);
		var (flag, num) = HelperSampleAge(okAtMs, _hlpAgeMs, Environment.TickCount64, 30000);
		NoteHelperCacheState(flag, okAtMs);
		if (!flag)
		{
			return null;
		}
		float num2 = kind switch
		{
			HlpKind.Temp => _hlpCpuTemp, 
			HlpKind.Power => _hlpCpuPower, 
			_ => _hlpCpuClock, 
		};
		if (num2 <= 0f)
		{
			return null;
		}
		ageMs = num;
		return num2;
	}

	private void NoteHelperCacheState(bool fresh, long okAtMs)
	{
		if (fresh)
		{
			if (_hlpStaleLogged)
			{
				_hlpStaleLogged = false;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dus());
			}
		}
		else if (ShouldLogHelperStale(_hlpStaleLogged, fresh, okAtMs))
		{
			_hlpStaleLogged = true;
			string hlpLastFail = _hlpLastFail;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duT());
			defaultInterpolatedStringHandler.AppendFormatted(30000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dut());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duU() + ((hlpLastFail.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duu() + hlpLastFail)));
		}
	}

	internal static (int GapMs, long AtMs) FoldSensorDemand(int curGapMs, long curAtMs, int gapMs, long nowMs)
	{
		if (curAtMs >= 0 && gapMs > curGapMs && nowMs - curAtMs <= 5000)
		{
			return (GapMs: curGapMs, AtMs: curAtMs);
		}
		return (GapMs: gapMs, AtMs: nowMs);
	}

	internal static int LiveDemandMs(int demandGapMs, long demandAtMs, long nowMs)
	{
		if (demandAtMs >= 0 && nowMs - demandAtMs <= 5000)
		{
			return demandGapMs;
		}
		return -1;
	}

	internal static int HelperPollGapMs(int demandGapMs, long demandAtMs, bool helperAnswering, long nowMs, int seenSweepMs = -1)
	{
		if (!helperAnswering)
		{
			return 3000;
		}
		int num = LiveDemandMs(demandGapMs, demandAtMs, nowMs);
		if (num < 0)
		{
			return 3000;
		}
		if (seenSweepMs < 0)
		{
			return Math.Clamp(num, 1000, 3000);
		}
		return Math.Clamp(num, Math.Clamp(seenSweepMs / 2, 500, 3000), 3000);
	}

	internal static int CpuHwGateMs(int wantGapMs, int lastCostMs)
	{
		int val = ((wantGapMs <= 0) ? 2500 : Math.Clamp(wantGapMs, 500, 2500));
		int val2 = (int)((lastCostMs > 0) ? Math.Min(2147483647L, (long)lastCostMs * 6L) : 0);
		return Math.Clamp(Math.Max(val, val2), 500, 30000);
	}

	internal static int FoldSeenSweep(int prevMs, int ageMs)
	{
		if (prevMs < 0 && ageMs < 0)
		{
			return -1;
		}
		int num = ((prevMs < 0) ? 2000 : Math.Max(0, prevMs));
		return Math.Max(Math.Max(0, ageMs), num - num / 8);
	}

	internal static (int SeenMs, int AgelessRun) FoldHelperEvidence(int prevSeenMs, int prevRun, int ageMs)
	{
		if (ageMs >= 0)
		{
			return (SeenMs: FoldSeenSweep(prevSeenMs, ageMs), AgelessRun: 0);
		}
		int num = ((prevRun >= 3) ? prevRun : (prevRun + 1));
		return (SeenMs: (num >= 3) ? (-1) : FoldSeenSweep(prevSeenMs, ageMs), AgelessRun: num);
	}

	internal static bool ShouldLogCadence(int prevPeriodMs, int periodMs, long lastAtMs, long nowMs)
	{
		if (lastAtMs >= 0)
		{
			if (nowMs - lastAtMs >= 30000)
			{
				return Math.Abs(periodMs - prevPeriodMs) * 4 >= Math.Max(prevPeriodMs, periodMs);
			}
			return false;
		}
		return true;
	}

	private void NoteSensorDemand(int gapMs)
	{
		long tickCount = Environment.TickCount64;
		lock (_demandGate)
		{
			(_demandGapMs, _demandAtMs) = FoldSensorDemand(_demandGapMs, _demandAtMs, gapMs, tickCount);
		}
	}

	private int CurrentDemandMs()
	{
		long tickCount = Environment.TickCount64;
		lock (_demandGate)
		{
			return LiveDemandMs(_demandGapMs, _demandAtMs, tickCount);
		}
	}

	private void NoteCpuHwCost(long startedTicks)
	{
		int sweepMs = (int)Math.Clamp(Stopwatch.GetElapsedTime(startedTicks).TotalMilliseconds, 0.0, 2147483647.0);
		_cpuHwCostMs = SensorCadence.FoldSweepCost(_cpuHwCostMs, sweepMs);
		Volatile.Write(ref _lastCpuHwAtMs, Environment.TickCount64);
	}

	private void NoteCadence(int pollGapMs)
	{
		int hlpSweepSeenMs = _hlpSweepSeenMs;
		int cpuHwCostMs = _cpuHwCostMs;
		int num = CpuHwGateMs(CurrentDemandMs(), cpuHwCostMs);
		int num2 = ((hlpSweepSeenMs < 0) ? 2000 : hlpSweepSeenMs);
		SensorCadence.Cadence cadence = SensorCadence.Compose(num2, pollGapMs, num, CpuMsrInProcess);
		long tickCount = Environment.TickCount64;
		if (ShouldLogCadence(_cadenceLogPeriodMs, cadence.PeriodMs, Volatile.Read(ref _cadenceLogAtMs), tickCount))
		{
			_cadenceLogPeriodMs = cadence.PeriodMs;
			Volatile.Write(ref _cadenceLogAtMs, tickCount);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(107, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duV());
			defaultInterpolatedStringHandler.AppendFormatted(cadence.PeriodMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsH());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duv());
			defaultInterpolatedStringHandler.AppendFormatted(cadence.WorstAgeMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duW());
			defaultInterpolatedStringHandler.AppendFormatted(cadence.Bind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duw());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (hlpSweepSeenMs >= 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duX());
				defaultInterpolatedStringHandler.AppendFormatted(hlpSweepSeenMs);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dux());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duY());
			defaultInterpolatedStringHandler.AppendFormatted(pollGapMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duy());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duZ());
			defaultInterpolatedStringHandler.AppendFormatted(cpuHwCostMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSG());
			LogService.Info(text + text2 + defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	internal static long SweepGateStamp(long startedAtMs, long endedAtMs, int gapMs, int idleFloorMs)
	{
		int num = Math.Min(idleFloorMs, Math.Max(0, gapMs / 2));
		return Math.Max(startedAtMs, endedAtMs + num - gapMs);
	}

	private void QueryHelperSensorsThrottled()
	{
		if (_hlpBusy)
		{
			return;
		}
		long startedMs = Environment.TickCount64;
		int gap;
		lock (_demandGate)
		{
			gap = HelperPollGapMs(_demandGapMs, _demandAtMs, _hlpAnswering, startedMs, _hlpSweepSeenMs);
		}
		long num = Volatile.Read(ref _hlpAskedAtMs);
		if (num >= 0 && startedMs - num < gap)
		{
			return;
		}
		_hlpBusy = true;
		Volatile.Write(ref _hlpAskedAtMs, startedMs);
		Task.Run(async delegate
		{
			try
			{
				NetworkHelperClient.CpuSensorReading cpuSensorReading = await _helper.GetCpuSensorsAsync(gap).ConfigureAwait(continueOnCapturedContext: false);
				if ((object)cpuSensorReading != null)
				{
					NetworkHelperClient.CpuSensorReading cpuSensorReading2 = cpuSensorReading;
					_hlpCpuTemp = cpuSensorReading2.Temp;
					_hlpCpuPower = cpuSensorReading2.Power;
					_hlpCpuClock = cpuSensorReading2.Clock;
					_hlpGpuPowerPcm = cpuSensorReading2.GpuPowerPcm;
					_hlpGpuHotspotC = cpuSensorReading2.GpuHotspotC;
					if (cpuSensorReading2.GpuHotspotC > 0f)
					{
						Volatile.Write(ref _hlpHotspotMisses, 0);
					}
					else
					{
						Interlocked.Increment(ref _hlpHotspotMisses);
					}
					int num2 = AgeOrUnknown(cpuSensorReading2.AgeMs);
					_hlpAgeMs = num2;
					(int, int) tuple = FoldHelperEvidence(_hlpSweepSeenMs, _hlpAgelessRun, num2);
					_hlpAgelessRun = tuple.Item2;
					_hlpSweepSeenMs = tuple.Item1;
					Volatile.Write(ref _hlpCpuInfo, new HelperCpuInfo(cpuSensorReading2.Sensors, cpuSensorReading2.TempSrc, cpuSensorReading2.PowerSrc, cpuSensorReading2.ClockSrc));
					_hlpLastFail = string.Empty;
					_hlpAnswering = true;
					Volatile.Write(ref _hlpOkAtMs, Environment.TickCount64);
					NoteCadence(gap);
				}
				else
				{
					_hlpAnswering = false;
					_hlpLastFail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giW();
				}
			}
			catch (Exception ex)
			{
				_hlpAnswering = false;
				_hlpLastFail = ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
			}
			finally
			{
				Volatile.Write(ref _hlpAskedAtMs, SweepGateStamp(startedMs, Environment.TickCount64, gap, 250));
				_hlpBusy = false;
			}
		});
	}

	public (IReadOnlyList<string>? Sensors, string? TempSrc, string? PowerSrc, string? ClockSrc, int? AgeMs)? HelperCpuSensors()
	{
		HelperCpuInfo helperCpuInfo = Volatile.Read(ref _hlpCpuInfo);
		if ((object)helperCpuInfo == null)
		{
			return null;
		}
		long num = Volatile.Read(ref _hlpOkAtMs);
		int hlpAgeMs = _hlpAgeMs;
		if (num < 0 || hlpAgeMs < 0)
		{
			return (helperCpuInfo.Sensors, helperCpuInfo.TempSrc, helperCpuInfo.PowerSrc, helperCpuInfo.ClockSrc, null);
		}
		int item = HelperSampleAge(num, hlpAgeMs, Environment.TickCount64, 30000).AgeMs;
		return (helperCpuInfo.Sensors, helperCpuInfo.TempSrc, helperCpuInfo.PowerSrc, helperCpuInfo.ClockSrc, item);
	}

	public string SensorPathSummary()
	{
		if (!_running)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duz();
		}
		float? own;
		float? item;
		float? item2;
		float? item3;
		float? num3;
		lock (_sensorGate)
		{
			own = ReadCpuTemp();
			(float?, float?, float?) tuple = ReadGpuTemps();
			item = tuple.Item1;
			item2 = tuple.Item2;
			item3 = tuple.Item3;
			num3 = MaxTemp(tuple.Item2, tuple.Item3);
		}
		float? num4 = CpuFallback(own, HlpKind.Temp);
		object obj;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (own.HasValue)
		{
			float valueOrDefault = own.GetValueOrDefault();
			if (valueOrDefault > 0f)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVb());
				obj = defaultInterpolatedStringHandler.ToStringAndClear();
				goto IL_012a;
			}
		}
		if (num4.HasValue)
		{
			float valueOrDefault2 = num4.GetValueOrDefault();
			if (valueOrDefault2 > 0f)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVB());
				obj = defaultInterpolatedStringHandler.ToStringAndClear();
				goto IL_012a;
			}
		}
		obj = ((Volatile.Read(ref _hlpAskedAtMs) < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVA());
		goto IL_012a;
		IL_012a:
		string value = (string)obj;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVC());
		defaultInterpolatedStringHandler.AppendFormatted(_sensorsAvailable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVc());
		defaultInterpolatedStringHandler.AppendFormatted(_cpuMsrLiveAtInit ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVd());
		defaultInterpolatedStringHandler.AppendFormatted(_cpuMsr);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVE());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVe());
		defaultInterpolatedStringHandler.AppendFormatted(F(item));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVF());
		defaultInterpolatedStringHandler.AppendFormatted(F(item2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVf());
		defaultInterpolatedStringHandler.AppendFormatted(F(item3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVG());
		defaultInterpolatedStringHandler.AppendFormatted(F(num3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		return defaultInterpolatedStringHandler.ToStringAndClear();
		static string F(float? num2)
		{
			if (num2.HasValue)
			{
				float valueOrDefault3 = num2.GetValueOrDefault();
				if (valueOrDefault3 > 0f)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				}
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT();
		}
	}

	public float? GpuMemoryJunctionC()
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		lock (_sensorGate)
		{
			return ReadGpuSensor(SensorType.Temperature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), 1f, 130f);
		}
	}

	public (float? FanPct, float? FanRpm, float? PowerW) GpuFanPowerEvidence()
	{
		if (!_running || !_sensorsAvailable || _computer == null)
		{
			return (FanPct: null, FanRpm: null, PowerW: null);
		}
		lock (_sensorGate)
		{
			ReadGpuTemps();
			return (FanPct: ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f), FanRpm: ReadGpuSensor(SensorType.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0f, 12000f), PowerW: ReadGpuPowerW());
		}
	}

	public string GpuLiveSnapshot()
	{
		if (!_running)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVh();
		}
		if (!_sensorsAvailable || _computer == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVI();
		}
		lock (_sensorGate)
		{
			(float?, float?, float?) tuple = ReadGpuTemps();
			(float?, string) tuple2 = ReadGpuSensorNamed(SensorType.SmallData, 0f, 200000f, VramUsedSensorNames);
			float? num3 = ReadGpuPowerW();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 13);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEN());
			defaultInterpolatedStringHandler.AppendFormatted(F(ReadGpuCoreClockMhz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
			defaultInterpolatedStringHandler.AppendFormatted(F(ReadGpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), 50f, 40000f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYc());
			defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVF());
			defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVi());
			defaultInterpolatedStringHandler.AppendFormatted(F(tuple.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cqZ());
			defaultInterpolatedStringHandler.AppendFormatted(F(ReadGpuSensor(SensorType.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0f, 12000f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diX()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(F(ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLx());
			defaultInterpolatedStringHandler.AppendFormatted(F(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC()));
			defaultInterpolatedStringHandler.AppendFormatted(Src((!num3.HasValue) ? null : _gpuPowerSource));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahN());
			defaultInterpolatedStringHandler.AppendFormatted(F(ReadGpuLoadPct(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVJ());
			defaultInterpolatedStringHandler.AppendFormatted(F(tuple2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd()));
			defaultInterpolatedStringHandler.AppendFormatted(Src(tuple2.Item2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVj());
			float? num4 = ReadGpuVoltageV();
			string value;
			if (num4.HasValue)
			{
				float valueOrDefault = num4.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duP());
				value = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT();
			}
			defaultInterpolatedStringHandler.AppendFormatted(value);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		static string F(float? num2, string u)
		{
			if (!num2.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT();
			}
			float valueOrDefault2 = num2.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(0, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler3.AppendFormatted(u);
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		static string Src(string? s)
		{
			if (s != null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo() + s + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private string? WinningCpuTempSensorName()
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		string item = CpuTempPick(ReadCpuTempSensors(update: false)).Name;
		if (item.Length != 0)
		{
			return item;
		}
		return null;
	}

	public IEnumerable<string> DescribeCpuTempSensors()
	{
		if (!_running)
		{
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfz();
			yield break;
		}
		if (!_sensorsAvailable || _computer == null)
		{
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGA();
			yield break;
		}
		Dictionary<string, (int N, float Min, float Max, bool Dist)> groups = new Dictionary<string, (int, float, float, bool)>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		string value = WinningCpuTempSensorName();
		foreach (IHardware item in _computer.Hardware)
		{
			if (item.HardwareType != HardwareType.Cpu)
			{
				continue;
			}
			ISensor[] sensors = item.Sensors;
			foreach (ISensor sensor in sensors)
			{
				if (sensor.SensorType == SensorType.Temperature)
				{
					float valueOrDefault = sensor.Value.GetValueOrDefault(float.NaN);
					string text = Regex.Replace(sensor.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dul(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duM());
					bool flag = sensor.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe(), StringComparison.OrdinalIgnoreCase);
					(int, float, float, bool) value2;
					if (text == sensor.Name && !flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM());
						defaultInterpolatedStringHandler.AppendFormatted<string>(sensor.Name, -30);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						defaultInterpolatedStringHandler.AppendFormatted<string>(float.IsNaN(valueOrDefault) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : valueOrDefault.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()), 6);
						list.Add(defaultInterpolatedStringHandler.ToStringAndClear() + (sensor.Name.Equals(value, StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
					}
					else if (groups.TryGetValue(text, out value2))
					{
						groups[text] = (value2.Item1 + 1, Math.Min(value2.Item2, valueOrDefault), Math.Max(value2.Item3, valueOrDefault), flag);
					}
					else
					{
						groups[text] = (1, valueOrDefault, valueOrDefault, flag);
					}
				}
			}
		}
		if (list.Count == 0 && groups.Count == 0)
		{
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGB();
			yield break;
		}
		foreach (string item2 in list)
		{
			yield return item2;
		}
		foreach (KeyValuePair<string, (int, float, float, bool)> item3 in groups)
		{
			item3.Deconstruct(out var key, out var value3);
			string value4 = key;
			(int, float, float, bool) tuple = value3;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(value4, -30);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler2.AppendFormatted(tuple.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUU());
			defaultInterpolatedStringHandler2.AppendFormatted(tuple.Item1);
			yield return defaultInterpolatedStringHandler2.ToStringAndClear() + (tuple.Item4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private bool CpuMsrWorthTrying()
	{
		if (_cpuMsr != CpuMsr.Dead)
		{
			return true;
		}
		if (DateTime.UtcNow - _cpuMsrDeadUtc < CpuMsrRetryGap)
		{
			return false;
		}
		_cpuMsrDeadUtc = DateTime.UtcNow;
		return true;
	}

	private void NoteCpuMsr(bool gotValue)
	{
		if (gotValue)
		{
			if (_cpuMsr != CpuMsr.Live)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVK());
				_cpuMsr = CpuMsr.Live;
			}
			_cpuMsrMisses = 0;
		}
		else if (_cpuMsr != CpuMsr.Dead && ++_cpuMsrMisses >= 3)
		{
			_cpuMsr = CpuMsr.Dead;
			_cpuMsrDeadUtc = DateTime.UtcNow;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVk());
		}
	}

	private void InitSensors()
	{
		try
		{
			IntelGclStartupGuard.EnsureBeforeOpen();
			_amdSensorsIsolated = GpuInfo.Primary == GpuVendor.Amd;
			if (_amdSensorsIsolated)
			{
				_amdSensorPci = ((GpuInfo.PrimaryPciMatches == 1) ? GpuInfo.PrimaryPciId : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				_amdSensorDriver = GpuInfo.CurrentIdentity.NameDriver;
			}
			_computer = new Computer
			{
				IsCpuEnabled = true,
				IsGpuEnabled = !_amdSensorsIsolated
			};
			_computer.Open();
			IntelGpuProviderDiagnostic.CaptureAfterOpen(_computer);
			DetachLhmNvml();
			_sensorsAvailable = true;
			if (_amdSensorsIsolated)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVL());
			}
			_pinnedGpu = null;
			_pinnedGpuResolved = false;
			_primaryGpuType = null;
			_cpuMsrLiveAtInit = DumpCpuSensorsOnce();
			if (!_cpuMsrLiveAtInit)
			{
				_cpuMsr = CpuMsr.Dead;
				_cpuMsrDeadUtc = DateTime.UtcNow;
			}
		}
		catch (Exception ex)
		{
			_sensorsAvailable = false;
			_computer = null;
			IntelGpuProviderDiagnostic.CaptureInitializationFailure(ex.GetType().Name);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVl() + ex.GetType().Name + ((ex.Message.Length > 0) ? (": " + ex.Message) : string.Empty) + ((ex.InnerException != null && ex.InnerException.Message.Length > 0) ? (" | inner " + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message) : string.Empty) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVM());
		}
	}

	private void DetachLhmNvml()
	{
		_lhmNvmlDetached = LhmNvml.Detach(out var why);
		if (_lhmNvmlDetached && _computer != null)
		{
			LhmNvml.ClearNvmlSensors(_computer);
		}
		Computer computer = _computer;
		if (computer != null && computer.Hardware.Any((IHardware h) => h.HardwareType == HardwareType.GpuNvidia))
		{
			NvmlHostClient.NoteNvidiaPresent();
			if (_lhmNvmlDetached)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVm() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVN());
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVn() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVO());
			}
		}
		NvmlHostClient.EnsureStarted();
	}

	private bool DumpCpuSensorsOnce()
	{
		bool result = false;
		try
		{
			if (_computer == null)
			{
				return false;
			}
			foreach (IHardware item in _computer.Hardware)
			{
				if (item.HardwareType != HardwareType.Cpu)
				{
					continue;
				}
				item.Update();
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				ISensor[] sensors = item.Sensors;
				foreach (ISensor sensor in sensors)
				{
					num4++;
					if (sensor.Value.HasValue)
					{
						num3++;
					}
					if (sensor.SensorType != SensorType.Temperature)
					{
						continue;
					}
					num++;
					float? value = sensor.Value;
					if (value.HasValue)
					{
						float valueOrDefault = value.GetValueOrDefault();
						if (valueOrDefault > 0f && valueOrDefault < 130f)
						{
							num2++;
							result = true;
						}
					}
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVo());
				defaultInterpolatedStringHandler.AppendFormatted(item.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TL());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVP());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVp());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVQ() + ex.Message);
		}
		return result;
	}

	internal static (bool Refuse, bool Log) OverlayKickGate(bool running, bool alreadyLogged)
	{
		return (Refuse: !running, Log: !running && !alreadyLogged);
	}

	public void KickOverlaySensors(int minGapMs)
	{
		NoteSensorDemand(minGapMs);
		(bool Refuse, bool Log) tuple = OverlayKickGate(_running, _ovlOffLogged);
		var (flag, _) = tuple;
		if (tuple.Log)
		{
			_ovlOffLogged = true;
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVq();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVR());
			defaultInterpolatedStringHandler.AppendFormatted(20000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVr());
			LogService.Warn(text + defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVS());
		}
		if (flag || _ovlBusy)
		{
			return;
		}
		long startedMs = Environment.TickCount64;
		long num = Volatile.Read(ref _lastOvlReadMs);
		if (num >= 0 && startedMs - num < minGapMs)
		{
			return;
		}
		_ovlBusy = true;
		Volatile.Write(ref _lastOvlReadMs, startedMs);
		Task.Run(delegate
		{
			TimerRes.Begin();
			try
			{
				lock (_sensorGate)
				{
					int num2 = CpuHwGateMs(CurrentDemandMs(), _cpuHwCostMs);
					long num3 = Volatile.Read(ref _lastCpuHwAtMs);
					bool flag2 = num3 < 0 || Environment.TickCount64 - num3 >= num2;
					long timestamp = Stopwatch.GetTimestamp();
					float? own = ReadCpuTemp(flag2);
					if (flag2)
					{
						NoteCpuHwCost(timestamp);
					}
					int ageMs;
					float? fresh = CpuFallback(own, HlpKind.Temp, out ageMs);
					_cpuTemp.Set(fresh, ageMs);
					(float?, float?, float?) t = ReadGpuTemps();
					_gpuTemp.Set(t.Item1);
					_gpuThermalMax.Set(MaxTemp(t.Item2, t.Item3));
					NoteGpuCaps(t);
					_gpuHotSpot.Set(t.Item2);
					_gpuVramTemp.Set(t.Item3);
					_gpuPower.Set(ReadGpuPowerW());
					_gpuClock.Set(ReadGpuCoreClockMhz());
					int ageMs2;
					float? fresh2 = CpuFallback(ReadCpuSensor(SensorType.Power, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvR()), HlpKind.Power, out ageMs2);
					_cpuPower.Set(fresh2, ageMs2);
					int ageMs3;
					float? fresh3 = CpuFallback(ReadCpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()), HlpKind.Clock, out ageMs3);
					_cpuClock.Set(fresh3, ageMs3);
					_gpuFanRpm.Set(ReadGpuSensor(SensorType.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0f, 12000f));
					_gpuFanPct.Set(ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f));
					LastGpuFanPctStatic = _gpuFanPct.Value;
					GpuSensorsSampled = true;
					_gpuLoad.Set(ReadGpuLoadPct());
					_gpuVram.Set(ReadGpuVramUsedMb());
					_gpuMemClock.Set(ReadGpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), 50f, 40000f));
					_gpuVolt.Set(ReadGpuVoltageV());
					_cpuLoad.Set(ReadCpuLoad());
					var (num4, num5, _) = ReadRam();
					_ramUsed.Set((num4 > 0.0) ? new float?((float)num4) : null);
					if (num5 > 0)
					{
						_ramTotalGb = num5;
					}
				}
			}
			catch
			{
			}
			finally
			{
				TimerRes.End();
				Volatile.Write(ref _lastOvlReadMs, SweepGateStamp(startedMs, Environment.TickCount64, minGapMs, 250));
				_ovlBusy = false;
			}
		});
	}

	public void KickGpuSensors(int minGapMs)
	{
		if (_gpuKickBusy || !_running || (DateTime.UtcNow - _lastGpuKick).TotalMilliseconds < (double)minGapMs)
		{
			return;
		}
		_gpuKickBusy = true;
		Task.Run(delegate
		{
			try
			{
				lock (_sensorGate)
				{
					(float?, float?, float?) t = ReadGpuTemps();
					_gpuTemp.Set(t.Item1);
					_gpuThermalMax.Set(MaxTemp(t.Item2, t.Item3));
					NoteGpuCaps(t);
					_gpuHotSpot.Set(t.Item2);
					_gpuVramTemp.Set(t.Item3);
					_gpuFanRpm.Set(ReadGpuSensor(SensorType.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0f, 12000f));
					_gpuFanPct.Set(ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f));
					LastGpuFanPctStatic = _gpuFanPct.Value;
					GpuSensorsSampled = true;
					_gpuLoad.Set(ReadGpuLoadPct());
					_gpuVolt.Set(ReadGpuVoltageV());
				}
			}
			catch
			{
			}
			finally
			{
				_lastGpuKick = DateTime.UtcNow;
				_gpuKickBusy = false;
			}
		});
	}

	public GpuTuneService.GpuLive ReadGpuLive()
	{
		try
		{
			lock (_sensorGate)
			{
				(float?, float?, float?) tuple = ReadGpuTemps();
				return new GpuTuneService.GpuLive(null, ReadGpuPowerW(), ReadGpuCoreClockMhz(), tuple.Item1, tuple.Item2, tuple.Item3 ?? GpuMemoryJunctionC(), ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f), ReadGpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), 50f, 40000f), ReadGpuLoadPct());
			}
		}
		catch
		{
			return default(GpuTuneService.GpuLive);
		}
	}

	private async Task TickAsync()
	{
		if (_busy || !_running)
		{
			return;
		}
		_busy = true;
		try
		{
			if (Settings.AlertsEnabled == 0)
			{
				_overSinceUtc.Clear();
				return;
			}
			(float? cpuT, float? gpuT, (double usedGb, int totalGb, double pct) ram, List<DriveUsage> disk, float? gpuPower, float? gpuClock, float? cpuPower, float? cpuClock, float? gpuFanRpm, float? gpuFanPct, float? gpuLoad, float? gpuVram, float? gpuMemClk, float? gpuVolt, float? cpuLoad) sr = await Task.Run(delegate
			{
				TimerRes.Begin();
				try
				{
					lock (_sensorGate)
					{
						long timestamp = Stopwatch.GetTimestamp();
						float? item = ReadCpuTemp();
						NoteCpuHwCost(timestamp);
						(float?, float?, float?) tuple2 = ReadGpuTemps();
						_gpuThermalMax.Set(MaxTemp(tuple2.Item2, tuple2.Item3));
						NoteGpuCaps(tuple2);
						_gpuHotSpot.Set(tuple2.Item2);
						_gpuVramTemp.Set(tuple2.Item3);
						var (item2, _, _) = tuple2;
						return (cpuT: item, gpuT: item2, ram: ReadRam(), disk: ReadAllDrivesGuarded(), gpuPower: ReadGpuPowerW(), gpuClock: ReadGpuCoreClockMhz(), cpuPower: ReadCpuSensor(SensorType.Power, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvR()), cpuClock: ReadCpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()), gpuFanRpm: ReadGpuSensor(SensorType.Fan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0f, 12000f), gpuFanPct: ReadGpuSensor(SensorType.Control, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVH(), 0f, 100f), gpuLoad: ReadGpuLoadPct(), gpuVram: ReadGpuVramUsedMb(), gpuMemClk: ReadGpuSensor(SensorType.Clock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), 50f, 40000f), gpuVolt: ReadGpuVoltageV(), cpuLoad: ReadCpuLoad());
					}
				}
				finally
				{
					TimerRes.End();
				}
			});
			int ageMs;
			float? cpuTemp = CpuFallback(sr.cpuT, HlpKind.Temp, out ageMs);
			float? gpuTemp = sr.gpuT;
			var (num, ramTotalGb, ramPct) = sr.ram;
			if (ramTotalGb > 0)
			{
				_ramTotalGb = ramTotalGb;
			}
			int ramUsedGb = ((num > 0.0) ? ((int)Math.Round(num)) : 0);
			_drives = sr.disk;
			SyncDiskRules(sr.disk);
			DriveUsage driveUsage = ((sr.disk.Count > 0) ? sr.disk.OrderBy((DriveUsage d) => d.FreeGb).First() : default(DriveUsage));
			string diskLetter = driveUsage.Letter ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			int diskFreeGb = driveUsage.FreeGb;
			_cpuTemp.Set(cpuTemp, ageMs);
			_gpuTemp.Set(gpuTemp);
			_gpuPower.Set(sr.gpuPower);
			_gpuClock.Set(sr.gpuClock);
			int ageMs2;
			float? fresh = CpuFallback(sr.cpuPower, HlpKind.Power, out ageMs2);
			_cpuPower.Set(fresh, ageMs2);
			int ageMs3;
			float? fresh2 = CpuFallback(sr.cpuClock, HlpKind.Clock, out ageMs3);
			_cpuClock.Set(fresh2, ageMs3);
			_ramUsed.Set((num > 0.0) ? new float?((float)num) : null);
			_gpuFanRpm.Set(sr.gpuFanRpm);
			_gpuFanPct.Set(sr.gpuFanPct);
			_gpuLoad.Set(sr.gpuLoad);
			_gpuVram.Set(sr.gpuVram);
			_gpuMemClock.Set(sr.gpuMemClk);
			_gpuVolt.Set(sr.gpuVolt);
			_cpuLoad.Set(sr.cpuLoad);
			AgentSettings local = _settingsService.Settings;
			if (!local.AlertCpuOn)
			{
				_overSinceUtc.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St());
			}
			else if (cpuTemp.HasValue)
			{
				float valueOrDefault = cpuTemp.GetValueOrDefault();
				if (Sustained(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), valueOrDefault, Settings.CpuWarnC, 2.0))
				{
					string severity = ((valueOrDefault >= (float)Settings.CpuCritC) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
					await RaiseAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), severity, valueOrDefault, cpuTemp, gpuTemp, ramUsedGb, ramTotalGb, diskLetter, diskFreeGb);
				}
			}
			GpuTempAlertRules.Input x = new GpuTempAlertRules.Input(gpuTemp, LastGpuHotspotC, LastGpuVramTempC, local.AlertGpuOn, local.AlertGpuHotspotOn && GpuHotspotAvailable, local.AlertGpuVramOn && GpuVramAvailable, Settings.GpuWarnC, Settings.GpuCritC, local.AlertGpuHotspotC, local.AlertGpuHotspotC + 5, local.AlertGpuVramC, local.AlertGpuVramC + 5);
			string[] types = GpuTempAlertRules.Types;
			foreach (string text in types)
			{
				if (!GpuTempAlertRules.Enabled(in x, text))
				{
					_overSinceUtc.Remove(text);
				}
			}
			foreach (GpuTempAlertRules.Candidate item3 in GpuTempAlertRules.Candidates(in x))
			{
				if (Sustained(item3.Type, item3.Value, item3.ThresholdC, 2.0))
				{
					await RaiseAsync(item3.Type, item3.Severity, item3.Value, cpuTemp, gpuTemp, ramUsedGb, ramTotalGb, diskLetter, diskFreeGb, null, item3.Tested);
				}
			}
			if (!local.AlertRamOn)
			{
				_overSinceUtc.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI());
			}
			else if (ramTotalGb > 0 && Sustained(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), ramPct, Settings.RamWarnPct, 3.0))
			{
				await RaiseAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), ramPct, cpuTemp, gpuTemp, ramUsedGb, ramTotalGb, diskLetter, diskFreeGb);
			}
			foreach (DriveUsage item4 in sr.disk)
			{
				DiskAlertRule diskAlertRule = FindRule(local, item4.Letter);
				if (diskAlertRule == null || !diskAlertRule.Enabled)
				{
					_overSinceUtc.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfZ() + item4.Letter);
				}
				else if (Sustained(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfZ() + item4.Letter, item4.UsedPct, diskAlertRule.ThresholdPct, 3.0))
				{
					HealthMonitorService healthMonitorService = this;
					string type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv();
					string severity2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se();
					double value = item4.FreeGb;
					float? cpuTemp2 = cpuTemp;
					string letter = item4.Letter;
					int freeGb = item4.FreeGb;
					string cooldownKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfZ() + item4.Letter;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGh());
					defaultInterpolatedStringHandler.AppendFormatted(item4.UsedPct);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGI());
					defaultInterpolatedStringHandler.AppendFormatted(diskAlertRule.ThresholdPct);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGi());
					await healthMonitorService.RaiseAsync(type, severity2, value, cpuTemp2, gpuTemp, ramUsedGb, ramTotalGb, letter, freeGb, cooldownKey, defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			foreach (string item5 in _overSinceUtc.Keys.Where((string k) => k.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfZ(), StringComparison.Ordinal) && !sr.disk.Any((DriveUsage d) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfZ() + d.Letter == k)).ToList())
			{
				_overSinceUtc.Remove(item5);
			}
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGJ(), ex);
		}
		finally
		{
			_busy = false;
			int num2 = ((_overSinceUtc.Count > 0) ? 3000 : 7000);
			if (_running && _timer.Interval != num2)
			{
				_timer.Interval = num2;
			}
		}
	}

	private bool Sustained(string key, double value, double threshold, double margin)
	{
		DateTime value2;
		bool flag = _overSinceUtc.TryGetValue(key, out value2);
		if (!(flag ? (value > threshold - margin) : (value >= threshold)))
		{
			_overSinceUtc.Remove(key);
			return false;
		}
		if (!flag)
		{
			_overSinceUtc[key] = DateTime.UtcNow;
			return false;
		}
		int num = Math.Clamp(_settingsService.Settings.AlertSustainSec, 3, 30);
		return (DateTime.UtcNow - value2).TotalSeconds >= (double)num;
	}

	private static DiskAlertRule? FindRule(AgentSettings s, string letter)
	{
		foreach (DiskAlertRule diskAlert in s.DiskAlerts)
		{
			if (string.Equals(diskAlert.Drive, letter, StringComparison.OrdinalIgnoreCase))
			{
				return diskAlert;
			}
		}
		return null;
	}

	private void SyncDiskRules(List<DriveUsage> drives)
	{
		AgentSettings settings = _settingsService.Settings;
		bool flag = settings.DiskAlerts.Count == 0;
		int num = Math.Clamp(100 - Settings.DiskFreePct, 50, 99);
		bool flag2 = false;
		foreach (DriveUsage drife in drives)
		{
			if (FindRule(settings, drife.Letter) == null)
			{
				settings.DiskAlerts.Add(new DiskAlertRule
				{
					Drive = drife.Letter,
					ThresholdPct = (flag ? num : 90),
					Enabled = false
				});
				flag2 = true;
			}
		}
		if (flag2)
		{
			_settingsService.Save();
		}
	}

	private async Task RaiseAsync(string type, string severity, double value, float? cpuTemp, float? gpuTemp, int ramUsedGb, int ramTotalGb, string diskLetter, int diskFreeGb, string? cooldownKey = null, string? tested = null)
	{
		if (RuntimeStatus.BenchmarkRunning)
		{
			return;
		}
		string key = cooldownKey ?? type;
		TimeSpan timeSpan = TimeSpan.FromMinutes(Math.Max(1, Settings.CooldownMinutes));
		if (!_lastSentUtc.TryGetValue(key, out var value2) || !(DateTime.UtcNow - value2 < timeSpan))
		{
			await SampleTopCpuProcessAsync();
			MarkSent(key);
			AppendAlertLog(type, value, diskLetter, severity);
			var (value3, text) = AlertKind(type);
			string lastHealthAlertDisplay;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (text.Length <= 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				lastHealthAlertDisplay = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				lastHealthAlertDisplay = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			RuntimeStatus.LastHealthAlertDisplay = lastHealthAlertDisplay;
			RuntimeStatus.LastHealthAlertAtUtc = DateTime.UtcNow;
			try
			{
				this.AlertRaised?.Invoke(new AlertLogItem
				{
					Type = type,
					Value = Math.Round(value, 1),
					Drive = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv()) ? diskLetter : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
					Severity = severity,
					AtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy())
				});
			}
			catch
			{
			}
			string value4 = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv() && !string.IsNullOrEmpty(diskLetter)) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGD() + diskLetter) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string value5 = (string.IsNullOrEmpty(tested) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGd() + tested));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGE());
			defaultInterpolatedStringHandler.AppendFormatted(type);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGe());
			defaultInterpolatedStringHandler.AppendFormatted(severity);
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGF());
			defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendFormatted(value5);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static (string Label, string Unit) AlertKind(string type)
	{
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
			{
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su()))
				{
					if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV()))
					{
						if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
						{
							if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv())
							{
								return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVt(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqT());
							}
							return (Label: type, Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						}
						return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVT(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					}
					return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
				}
				return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVs(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			}
			return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
		}
		return (Label: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), Unit: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
	}

	private void AppendAlertLog(string type, double value, string drive, string severity)
	{
		try
		{
			List<AlertLogItem> alertLog = _settingsService.Settings.AlertLog;
			alertLog.Insert(0, new AlertLogItem
			{
				Type = type,
				Value = Math.Round(value, 1),
				Drive = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv()) ? drive : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()),
				Severity = severity,
				AtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy())
			});
			while (alertLog.Count > 10)
			{
				alertLog.RemoveAt(alertLog.Count - 1);
			}
			_settingsService.Save();
		}
		catch
		{
		}
	}

	public async Task<TestAlertOutcome> SendTestAlertAsync()
	{
		float? lastCpuTempC = LastCpuTempC;
		double num = ((!lastCpuTempC.HasValue) ? 0.0 : Math.Round(lastCpuTempC.GetValueOrDefault(), 1));
		double value = num;
		AppendAlertLog(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(), value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGG());
		defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
		RuntimeStatus.LastHealthAlertDisplay = defaultInterpolatedStringHandler.ToStringAndClear();
		RuntimeStatus.LastHealthAlertAtUtc = DateTime.UtcNow;
		try
		{
			this.AlertRaised?.Invoke(new AlertLogItem
			{
				Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St(),
				Value = value,
				Drive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
				Severity = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(),
				AtUtc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy())
			});
		}
		catch
		{
		}
		AgentSettings settings = _settingsService.Settings;
		if (!TelegramBotService.IsConfigured(settings))
		{
			LogService.Info("telegram test alert: bot not configured");
			return TestAlertOutcome.NotPaired;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("ONYX — هشدار آزمایشی");
			stringBuilder.AppendLine(RuntimeStatus.LastHealthAlertDisplay);
			float? lastGpuTempC = LastGpuTempC;
			if (lastGpuTempC.HasValue)
			{
				stringBuilder.AppendLine("GPU " + Math.Round(lastGpuTempC.Value, 0).ToString(CultureInfo.InvariantCulture) + "°C");
			}
			float? lastRamUsedGb = LastRamUsedGb;
			float ramTotalGb = RamTotalGb;
			if (lastRamUsedGb.HasValue && ramTotalGb > 0f)
			{
				stringBuilder.AppendLine("RAM " + lastRamUsedGb.Value.ToString("F1", CultureInfo.InvariantCulture) + "/" + ramTotalGb.ToString("F0", CultureInfo.InvariantCulture) + " GB");
			}
			return (await TelegramBotService.SendAsync(settings, stringBuilder.ToString()).ConfigureAwait(continueOnCapturedContext: false) != null) ? TestAlertOutcome.Failed : TestAlertOutcome.Sent;
		}
		catch
		{
			return TestAlertOutcome.Failed;
		}
	}

	private static string TypeLabel(string type)
	{
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
			{
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
				{
					if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVv();
					}
					return type;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVV();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVu();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVU();
	}

	private float? ReadCpuTemp(bool update = true)
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		if (!CpuMsrWorthTrying())
		{
			return null;
		}
		try
		{
			float item = CpuTempPick(ReadCpuTempSensors(update)).Value;
			float? result = ((item > 0f) ? new float?(item) : null);
			if (update)
			{
				NoteCpuMsr(result.HasValue && result.GetValueOrDefault() > 0f);
			}
			return result;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVW() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			if (update)
			{
				NoteCpuMsr(gotValue: false);
			}
			return null;
		}
	}

	private List<(string Name, float Value)> ReadCpuTempSensors(bool update)
	{
		List<(string, float)> list = new List<(string, float)>();
		if (_computer == null)
		{
			return list;
		}
		foreach (IHardware item in _computer.Hardware)
		{
			if (item.HardwareType != HardwareType.Cpu)
			{
				continue;
			}
			if (update)
			{
				item.Update();
			}
			ISensor[] sensors = item.Sensors;
			foreach (ISensor sensor in sensors)
			{
				if (sensor.SensorType == SensorType.Temperature)
				{
					float? value = sensor.Value;
					if (value.HasValue)
					{
						float valueOrDefault = value.GetValueOrDefault();
						list.Add((sensor.Name, valueOrDefault));
					}
				}
			}
		}
		return list;
	}

	internal static (float Value, string Name) CpuTempPick(IReadOnlyList<(string Name, float Value)> temps)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		string item = string.Empty;
		string item2 = string.Empty;
		string item3 = string.Empty;
		string item4 = string.Empty;
		int num5 = int.MaxValue;
		foreach (var (text, num6) in temps)
		{
			if (string.IsNullOrEmpty(text) || !(num6 > 0f) || !(num6 < 130f) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (num6 > num4)
			{
				num4 = num6;
				item4 = text;
			}
			int num7 = CpuPackageRank(text);
			if (num7 >= 0)
			{
				if (num7 < num5 || (num7 == num5 && num6 > num))
				{
					num5 = num7;
					num = num6;
					item = text;
				}
			}
			else if (text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMg(), StringComparison.OrdinalIgnoreCase))
			{
				if (num6 > num2)
				{
					num2 = num6;
					item2 = text;
				}
			}
			else if (!text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMH(), StringComparison.OrdinalIgnoreCase) && (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), StringComparison.OrdinalIgnoreCase) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMI(), StringComparison.OrdinalIgnoreCase)) && num6 > num3)
			{
				num3 = num6;
				item3 = text;
			}
		}
		if (num > 0f)
		{
			return (Value: num, Name: item);
		}
		if (num2 > 0f)
		{
			return (Value: num2, Name: item2);
		}
		if (num3 > 0f)
		{
			return (Value: num3, Name: item3);
		}
		return (Value: num4, Name: item4);
	}

	internal static int CpuPackageRank(string name)
	{
		if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMI(), StringComparison.OrdinalIgnoreCase))
		{
			return -1;
		}
		if (name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		if (name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(), StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		if (name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwP(), StringComparison.OrdinalIgnoreCase))
		{
			return 2;
		}
		if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMF(), StringComparison.OrdinalIgnoreCase))
		{
			return 3;
		}
		if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMf(), StringComparison.OrdinalIgnoreCase))
		{
			return 4;
		}
		if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMG(), StringComparison.OrdinalIgnoreCase))
		{
			return 5;
		}
		return -1;
	}

	private float? ReadGpuPowerW()
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		if (_amdSensorsIsolated && _gpuTickFailed)
		{
			return null;
		}
		try
		{
			var (num, source) = PrimaryGpuType() switch
			{
				HardwareType.GpuNvidia => (!_lhmNvmlDetached) ? ReadGpuSensorNamed(SensorType.Power, 5f, 1500f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw()) : (null, null), 
				HardwareType.GpuAmd => ReadGpuSensorNamed(SensorType.Power, 5f, 1500f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK()), 
				_ => ReadGpuSensorNamed(SensorType.Power, 5f, 1500f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVx()), 
			};
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				return NotePowerSource(source, valueOrDefault);
			}
			if (_amdSensorsIsolated)
			{
				_gpuPowerSource = null;
				return null;
			}
			float? num2 = ReadNvidiaPowerNvml();
			if (num2.HasValue)
			{
				float valueOrDefault2 = num2.GetValueOrDefault();
				return NotePowerSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVY(), valueOrDefault2);
			}
			num2 = ReadNvidiaPowerViaHelper();
			if (num2.HasValue)
			{
				float valueOrDefault3 = num2.GetValueOrDefault();
				return NotePowerSource(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVy(), valueOrDefault3);
			}
			_gpuPowerSource = null;
			return null;
		}
		catch
		{
			return null;
		}
	}

	private float NotePowerSource(string? source, float watts)
	{
		_gpuPowerSource = source;
		if (source != null && _gpuPowerSourcesLogged.Add(source))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVZ() + source + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + ((source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		}
		return watts;
	}

	private float? ReadNvidiaPowerViaHelper()
	{
		if (!GpuInfo.HasNvidia)
		{
			return null;
		}
		QueryHelperSensorsThrottled();
		int hlpGpuPowerPcm = _hlpGpuPowerPcm;
		if (hlpGpuPowerPcm <= 0)
		{
			return null;
		}
		double? gpuTdpW = _gpuTdpW;
		if (!gpuTdpW.HasValue)
		{
			double? num = NvmlQuery.PowerDefaultLimitW();
			if (!num.HasValue && (object)NvmlHostClient.Current == null && !NvmlHostClient.WillNotAnswer)
			{
				return null;
			}
			double valueOrDefault = num.GetValueOrDefault();
			_gpuTdpW = valueOrDefault;
			string message;
			if (!(valueOrDefault > 0.0))
			{
				message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvA();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dva());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvB());
				message = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			LogService.Info(message);
		}
		gpuTdpW = _gpuTdpW;
		if (gpuTdpW.HasValue)
		{
			double valueOrDefault2 = gpuTdpW.GetValueOrDefault();
			if (!(valueOrDefault2 <= 0.0))
			{
				float num2 = (float)((double)hlpGpuPowerPcm / 100000.0 * valueOrDefault2);
				if (!(num2 > 0f) || !(num2 < 2000f))
				{
					return null;
				}
				return num2;
			}
		}
		return null;
	}

	internal static bool NvmlAllNotSupported(int rcUsage, int rcInstant, int rcAverage)
	{
		if (rcUsage == 3 && rcInstant == 3)
		{
			return rcAverage == 3;
		}
		return false;
	}

	internal static bool ShouldWarnNvmlFailure((int Usage, int Fields, int Instant, int Average)? lastRc, long lastWarnAtMs, (int Usage, int Fields, int Instant, int Average) rc, long nowMs)
	{
		if (lastRc.HasValue)
		{
			(int, int, int, int)? tuple = lastRc;
			(int, int, int, int) tuple2 = rc;
			bool hasValue = tuple.HasValue;
			if (hasValue)
			{
				if (hasValue)
				{
					(int, int, int, int) valueOrDefault = tuple.GetValueOrDefault();
					if (valueOrDefault.Item1 != tuple2.Item1 || valueOrDefault.Item2 != tuple2.Item2 || valueOrDefault.Item3 != tuple2.Item3 || valueOrDefault.Item4 != tuple2.Item4)
					{
						goto IL_005f;
					}
				}
				return false;
			}
			goto IL_005f;
		}
		return true;
		IL_005f:
		return nowMs - lastWarnAtMs >= 60000;
	}

	private float? ReadNvidiaPowerNvml()
	{
		NvmlSample current = NvmlHostClient.Current;
		if ((object)current == null)
		{
			return null;
		}
		if (current.UsageRc == 0 && current.UsageMw != 0)
		{
			return (float)current.UsageMw / 1000f;
		}
		if (current.FieldsRc == 0)
		{
			(int, ulong)[] array = new(int, ulong)[2]
			{
				(current.InstantRc, current.InstantValue),
				(current.AverageRc, current.AverageValue)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, ulong) tuple = array[i];
				int item = tuple.Item1;
				uint num = (uint)(tuple.Item2 & 0xFFFFFFFFu);
				if (item == 0 && num != 0)
				{
					return (float)num / 1000f;
				}
			}
		}
		bool flag = NvmlAllNotSupported(current.UsageRc, current.InstantRc, current.AverageRc);
		bool nvmlNoPowerSensor = _nvmlNoPowerSensor;
		if (flag)
		{
			_nvmlNoPowerSensor = true;
		}
		(int, int, int, int) tuple2 = (current.UsageRc, current.FieldsRc, current.InstantRc, current.AverageRc);
		if (ShouldWarnNvmlFailure(_nvmlLastFailRc, _nvmlWarnAtMs, tuple2, Environment.TickCount64))
		{
			_nvmlLastFailRc = tuple2;
			_nvmlWarnAtMs = Environment.TickCount64;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvb());
			defaultInterpolatedStringHandler.AppendFormatted(current.UsageRc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvC());
			defaultInterpolatedStringHandler.AppendFormatted(current.FieldsRc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvc());
			defaultInterpolatedStringHandler.AppendFormatted(current.InstantRc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvD());
			defaultInterpolatedStringHandler.AppendFormatted(current.InstantValue);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvd());
			defaultInterpolatedStringHandler.AppendFormatted(current.AverageRc);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvD());
			defaultInterpolatedStringHandler.AppendFormatted(current.AverageValue);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = ((!flag) ? (nvmlNoPowerSensor ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dve());
			LogService.Warn(text + text2);
		}
		return null;
	}

	private float? ReadGpuCoreClockMhz()
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		if (_gpuTickFailed)
		{
			return null;
		}
		float? result;
		try
		{
			foreach (AmdHardwareSensors.Reading item in GpuSensorReadings())
			{
				int num = ((PrimaryGpuType() == HardwareType.GpuAmd) ? 5 : 100);
				if (item.SensorType != SensorType.Clock)
				{
					continue;
				}
				result = item.Value;
				if (!result.HasValue)
				{
					continue;
				}
				float valueOrDefault = result.GetValueOrDefault();
				if (!(valueOrDefault > (float)num) || !(valueOrDefault < 6000f) || !item.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				result = valueOrDefault;
				goto end_IL_002d;
			}
			result = null;
			end_IL_002d:;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	private float? ReadGpuVoltageV()
	{
		float? result = ReadGpuSensor(SensorType.Voltage, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), 0.3f, 1.6f);
		if (result.HasValue)
		{
			return result;
		}
		if (_amdSensorsIsolated)
		{
			return null;
		}
		float? num = _readNvidiaVoltageMv();
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 300f && valueOrDefault < 1600f)
			{
				return valueOrDefault / 1000f;
			}
		}
		return null;
	}

	private float? ReadGpuLoadPct()
	{
		if (!_sensorsAvailable || _computer == null || _gpuTickFailed)
		{
			return null;
		}
		try
		{
			IHardware[] array = GpuTargets().ToArray();
			if (array.Length == 1 && GpuLoadResolver.IsIntelIntegrated(array[0]))
			{
				return GpuLoadResolver.ReadIntelIntegratedD3dLoad(array[0]);
			}
			return ReadGpuSensor(SensorType.Load, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), 0f, 100f);
		}
		catch
		{
			return null;
		}
	}

	private float? ReadGpuSensor(SensorType type, string nameContains, float lo, float hi)
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		if (_gpuTickFailed)
		{
			return null;
		}
		try
		{
			float? result = null;
			foreach (AmdHardwareSensors.Reading item in GpuSensorReadings())
			{
				if (item.SensorType != type)
				{
					continue;
				}
				float? value = item.Value;
				if (value.HasValue)
				{
					float valueOrDefault = value.GetValueOrDefault();
					if (valueOrDefault >= lo && valueOrDefault <= hi && (nameContains.Length == 0 || item.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase)))
					{
						result = ((!result.HasValue) ? valueOrDefault : Math.Max(result.Value, valueOrDefault));
					}
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	private (float? Value, string? Name) ReadGpuSensorNamed(SensorType type, float lo, float hi, params string[] namesInOrder)
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return (Value: null, Name: null);
		}
		if (_gpuTickFailed)
		{
			return (Value: null, Name: null);
		}
		try
		{
			foreach (string text in namesInOrder)
			{
				float? item = null;
				foreach (AmdHardwareSensors.Reading item2 in GpuSensorReadings())
				{
					if (item2.SensorType != type)
					{
						continue;
					}
					float? value = item2.Value;
					if (value.HasValue)
					{
						float valueOrDefault = value.GetValueOrDefault();
						if (!(valueOrDefault < lo) && !(valueOrDefault > hi) && item2.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
						{
							item = ((!item.HasValue) ? valueOrDefault : Math.Max(item.Value, valueOrDefault));
						}
					}
				}
				if (item.HasValue)
				{
					return (Value: item, Name: text);
				}
			}
			return (Value: null, Name: null);
		}
		catch
		{
			return (Value: null, Name: null);
		}
	}

	private float? ReadGpuVramUsedMb()
	{
		return ReadGpuSensorNamed(SensorType.SmallData, 0f, 200000f, VramUsedSensorNames).Value;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);

	private float? ReadCpuLoad()
	{
		try
		{
			lock (_cpuLoadGate)
			{
				if (!GetSystemTimes(out var idle, out var kernel, out var user))
				{
					return _cpuLoadLast;
				}
				long num = kernel - idle + user;
				if (_cpuLoadWindow == null)
				{
					_cpuPrevIdle = idle;
					_cpuPrevBusy = num;
					_cpuLoadWindow = Stopwatch.StartNew();
					return null;
				}
				if (_cpuLoadWindow.ElapsedMilliseconds < 200)
				{
					return _cpuLoadLast;
				}
				long num2 = idle - _cpuPrevIdle;
				long num3 = num - _cpuPrevBusy;
				_cpuPrevIdle = idle;
				_cpuPrevBusy = num;
				_cpuLoadWindow.Restart();
				long num4 = num2 + num3;
				if (num4 <= 0)
				{
					return _cpuLoadLast;
				}
				_cpuLoadLast = Math.Clamp((float)num3 * 100f / (float)num4, 0f, 100f);
				return _cpuLoadLast;
			}
		}
		catch
		{
			return _cpuLoadLast;
		}
	}

	private float? ReadCpuSensor(SensorType type, string nameContains)
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return null;
		}
		if (_cpuMsr == CpuMsr.Dead)
		{
			return null;
		}
		try
		{
			bool flag = type == SensorType.Clock;
			float? result = null;
			float num = 0f;
			int num2 = 0;
			foreach (IHardware item in _computer.Hardware)
			{
				if (item.HardwareType != HardwareType.Cpu)
				{
					continue;
				}
				ISensor[] sensors = item.Sensors;
				foreach (ISensor sensor in sensors)
				{
					if (sensor.SensorType != type)
					{
						continue;
					}
					float? value = sensor.Value;
					if (!value.HasValue)
					{
						continue;
					}
					float valueOrDefault = value.GetValueOrDefault();
					if (valueOrDefault <= 0f || !sensor.Name.Contains(nameContains, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (flag)
					{
						if (!(valueOrDefault >= 10000f))
						{
							num += valueOrDefault;
							num2++;
						}
					}
					else
					{
						result = ((!result.HasValue) ? valueOrDefault : Math.Max(result.Value, valueOrDefault));
					}
				}
			}
			if (flag)
			{
				return (num2 == 0) ? null : new float?(num / (float)num2);
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	private float? ReadGpuTemp()
	{
		return ReadGpuTemps().Edge;
	}

	internal static (float? Edge, float? HotSpot, float? Junction) ProjectGpuTemperatures(IEnumerable<AmdHardwareSensors.Reading> readings)
	{
		float? num = null;
		float? num2 = null;
		float? item = null;
		float? item2 = null;
		float? num3 = null;
		foreach (AmdHardwareSensors.Reading reading in readings)
		{
			if (reading.SensorType != SensorType.Temperature)
			{
				continue;
			}
			float? value = reading.Value;
			if (!value.HasValue)
			{
				continue;
			}
			float valueOrDefault = value.GetValueOrDefault();
			if (valueOrDefault <= 0f || valueOrDefault >= 130f)
			{
				continue;
			}
			num3 = ((!num3.HasValue) ? valueOrDefault : Math.Max(num3.Value, valueOrDefault));
			string name = reading.Name;
			if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvF(), StringComparison.OrdinalIgnoreCase))
			{
				item = ((!item.HasValue) ? valueOrDefault : Math.Max(item.Value, valueOrDefault));
			}
			else if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvf(), StringComparison.OrdinalIgnoreCase) || name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvG(), StringComparison.OrdinalIgnoreCase))
			{
				item2 = ((!item2.HasValue) ? valueOrDefault : Math.Max(item2.Value, valueOrDefault));
			}
			else
			{
				if (name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dVg(), StringComparison.OrdinalIgnoreCase) || name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvg(), StringComparison.OrdinalIgnoreCase) || name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvH(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK(), StringComparison.OrdinalIgnoreCase))
				{
					float valueOrDefault2 = num.GetValueOrDefault();
					if (!num.HasValue)
					{
						valueOrDefault2 = valueOrDefault;
						num = valueOrDefault2;
					}
				}
				else
				{
					float valueOrDefault3 = num2.GetValueOrDefault();
					if (!num2.HasValue)
					{
						valueOrDefault3 = valueOrDefault;
						num2 = valueOrDefault3;
					}
				}
			}
		}
		return (Edge: num ?? num2 ?? num3, HotSpot: item, Junction: item2);
	}

	private (float? Edge, float? HotSpot, float? Junction) ReadGpuTemps()
	{
		if (!_sensorsAvailable || _computer == null)
		{
			return (Edge: null, HotSpot: null, Junction: null);
		}
		try
		{
			_gpuTickFailed = false;
			if (_amdSensorsIsolated)
			{
				_amdSensorSample = null;
				AmdHardwareSensors.Sample sample = AmdIoSession.Call<AmdHardwareSensors.Sample>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bhc(), null, mutation: false, Array.Empty<object>());
				if (!AmdHardwareSensors.Accept(sample, _amdSensorPci, _amdSensorDriver, Environment.TickCount64))
				{
					_gpuTickFailed = true;
					return (Edge: null, HotSpot: null, Junction: null);
				}
				_amdSensorSample = sample;
			}
			else
			{
				foreach (IHardware item in GpuTargets())
				{
					item.Update();
				}
			}
			(float?, float?, float?) tuple = ProjectGpuTemperatures(GpuSensorReadings());
			return (Edge: tuple.Item1, HotSpot: tuple.Item2 ?? HelperGpuHotspotC(), Junction: tuple.Item3);
		}
		catch (Exception ex)
		{
			_gpuTickFailed = true;
			NoteGpuTempFailure(ex);
			return (Edge: null, HotSpot: null, Junction: null);
		}
	}

	private float? HelperGpuHotspotC()
	{
		if (GpuInfo.Primary != GpuVendor.Nvidia)
		{
			return null;
		}
		if (_hlpGpuHotspotC <= 0f && Volatile.Read(ref _hlpHotspotMisses) >= 3)
		{
			return null;
		}
		QueryHelperSensorsThrottled();
		float hlpGpuHotspotC = _hlpGpuHotspotC;
		if (hlpGpuHotspotC <= 0f)
		{
			return null;
		}
		if (!HelperSampleAge(Volatile.Read(ref _hlpOkAtMs), -1, Environment.TickCount64, 30000).Fresh)
		{
			return null;
		}
		if (!_hlpHotspotLogged)
		{
			_hlpHotspotLogged = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvh());
			defaultInterpolatedStringHandler.AppendFormatted(hlpGpuHotspotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return hlpGpuHotspotC;
	}

	internal static bool ShouldWarnGpuTempFailure(string? lastFail, long lastWarnAtMs, string fail, long nowMs)
	{
		if (lastFail != null)
		{
			if (lastFail != fail)
			{
				return nowMs - lastWarnAtMs >= 60000;
			}
			return false;
		}
		return true;
	}

	private void NoteGpuTempFailure(Exception ex)
	{
		string text = ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
		long tickCount = Environment.TickCount64;
		_gpuTempFailsSinceWarn++;
		if (ShouldWarnGpuTempFailure(_gpuTempLastFail, _gpuTempWarnAtMs, text, tickCount))
		{
			int num = _gpuTempFailsSinceWarn - 1;
			_gpuTempLastFail = text;
			_gpuTempWarnAtMs = tickCount;
			_gpuTempFailsSinceWarn = 0;
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvI();
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvi();
			string text4;
			if (num <= 0)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvJ());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			LogService.Warn(text2 + text + text3 + text4);
		}
	}

	private static float? MaxTemp(float? a, float? b)
	{
		if (a.HasValue)
		{
			float valueOrDefault = a.GetValueOrDefault();
			float value;
			if (b.HasValue)
			{
				float valueOrDefault2 = b.GetValueOrDefault();
				value = Math.Max(valueOrDefault, valueOrDefault2);
			}
			else
			{
				value = valueOrDefault;
			}
			return value;
		}
		return b;
	}

	private HardwareType PrimaryGpuType()
	{
		if (_amdSensorsIsolated)
		{
			return HardwareType.GpuAmd;
		}
		HardwareType? primaryGpuType = _primaryGpuType;
		if (primaryGpuType.HasValue)
		{
			return primaryGpuType.GetValueOrDefault();
		}
		if (_computer == null)
		{
			return HardwareType.GpuNvidia;
		}
		HardwareType? hardwareType = null;
		HardwareType? hardwareType2 = null;
		HardwareType? hardwareType3 = null;
		foreach (IHardware item in _computer.Hardware)
		{
			if (item.HardwareType == HardwareType.GpuNvidia)
			{
				hardwareType = HardwareType.GpuNvidia;
			}
			else if (item.HardwareType == HardwareType.GpuAmd)
			{
				hardwareType2 = HardwareType.GpuAmd;
			}
			else if (item.HardwareType == HardwareType.GpuIntel)
			{
				hardwareType3 = HardwareType.GpuIntel;
			}
		}
		HardwareType? hardwareType4 = hardwareType ?? hardwareType2 ?? hardwareType3;
		if (hardwareType4.HasValue)
		{
			HardwareType valueOrDefault = hardwareType4.GetValueOrDefault();
			_primaryGpuType = valueOrDefault;
			return valueOrDefault;
		}
		return HardwareType.GpuNvidia;
	}

	private IEnumerable<AmdHardwareSensors.Reading> GpuSensorReadings()
	{
		if (_amdSensorsIsolated)
		{
			AmdHardwareSensors.Sample amdSensorSample = _amdSensorSample;
			if (AmdHardwareSensors.Accept(amdSensorSample, _amdSensorPci, _amdSensorDriver, Environment.TickCount64))
			{
				AmdHardwareSensors.Reading[] values = amdSensorSample.Values;
				for (int i = 0; i < values.Length; i++)
				{
					yield return values[i];
				}
			}
			yield break;
		}
		foreach (IHardware item in GpuTargets())
		{
			ISensor[] sensors = item.Sensors;
			ISensor[] array = sensors;
			foreach (ISensor sensor in array)
			{
				yield return new AmdHardwareSensors.Reading(sensor.SensorType, sensor.Name, sensor.Value);
			}
		}
	}

	private IEnumerable<IHardware> GpuTargets()
	{
		if (_computer == null)
		{
			yield break;
		}
		HardwareType target = PrimaryGpuType();
		if (!_pinnedGpuResolved)
		{
			ResolvePinnedGpu(target);
		}
		IHardware pinnedGpu = _pinnedGpu;
		if (pinnedGpu != null)
		{
			yield return pinnedGpu;
			yield break;
		}
		foreach (IHardware item in _computer.Hardware)
		{
			if (item.HardwareType == target)
			{
				yield return item;
			}
		}
	}

	internal static int PickSensorAdapter(IReadOnlyList<string> adapterNames, string primaryDescription)
	{
		if (adapterNames.Count == 0)
		{
			return -1;
		}
		if (adapterNames.Count == 1)
		{
			return 0;
		}
		string text = GpuInfo.NormalizeAdapterName(primaryDescription);
		if (text.Length == 0)
		{
			return -1;
		}
		for (int i = 0; i < adapterNames.Count; i++)
		{
			if (GpuInfo.NormalizeAdapterName(adapterNames[i] ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == text)
			{
				return i;
			}
		}
		return -1;
	}

	private void ResolvePinnedGpu(HardwareType target)
	{
		if (_computer == null)
		{
			_pinnedGpuResolved = true;
			return;
		}
		try
		{
			List<IHardware> list = new List<IHardware>();
			foreach (IHardware item in _computer.Hardware)
			{
				if (item.HardwareType == target)
				{
					list.Add(item);
				}
			}
			if (list.Count <= 1)
			{
				_pinnedGpu = ((list.Count == 1) ? list[0] : null);
				_pinnedGpuResolved = true;
				return;
			}
			int num = PickSensorAdapter(list.Select((IHardware h) => h.Name).ToList(), GpuInfo.PrimaryDescription);
			_pinnedGpu = ((num >= 0) ? list[num] : null);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvj());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
			defaultInterpolatedStringHandler.AppendFormatted(target);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvK());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list.Select((IHardware h) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj() + h.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()));
			IHardware pinnedGpu = _pinnedGpu;
			LogService.Info(text + text2 + ((pinnedGpu != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvl() + pinnedGpu.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvM()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvk() + GpuInfo.PrimaryDescription + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvL())));
			_pinnedGpuResolved = true;
		}
		catch
		{
			_pinnedGpu = null;
			_pinnedGpuResolved = true;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx([In][Out] MemoryStatusEx lpBuffer);

	private static (double usedGb, int totalGb, double pct) ReadRam()
	{
		try
		{
			MemoryStatusEx memoryStatusEx = new MemoryStatusEx();
			if (GlobalMemoryStatusEx(memoryStatusEx) && memoryStatusEx.ullTotalPhys != 0L)
			{
				int item = (int)Math.Round((double)memoryStatusEx.ullTotalPhys / 1073741824.0);
				return (usedGb: (double)(memoryStatusEx.ullTotalPhys - memoryStatusEx.ullAvailPhys) / 1073741824.0, totalGb: item, pct: memoryStatusEx.dwMemoryLoad);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvm() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		return (usedGb: 0.0, totalGb: 0, pct: 0.0);
	}

	private static List<DriveUsage> ReadAllDrivesGuarded(int timeoutMs = 4000)
	{
		if (Interlocked.CompareExchange(ref _driveScanRunning, 1, 0) == 1)
		{
			return Volatile.Read(ref _lastDrives);
		}
		Task<List<DriveUsage>> task = Task.Run(delegate
		{
			try
			{
				return ReadAllDrives();
			}
			finally
			{
				Volatile.Write(ref _driveScanRunning, 0);
			}
		});
		if (!task.Wait(timeoutMs))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvN());
			defaultInterpolatedStringHandler.AppendFormatted(timeoutMs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvn());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return Volatile.Read(ref _lastDrives);
		}
		List<DriveUsage> result = task.Result;
		Volatile.Write(ref _lastDrives, result);
		return result;
	}

	private static List<DriveUsage> ReadAllDrives()
	{
		List<DriveUsage> list = new List<DriveUsage>();
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo driveInfo in drives)
			{
				if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady && driveInfo.TotalSize > 0)
				{
					long availableFreeSpace = driveInfo.AvailableFreeSpace;
					int value = (int)Math.Round((double)(driveInfo.TotalSize - availableFreeSpace) * 100.0 / (double)driveInfo.TotalSize);
					list.Add(new DriveUsage(driveInfo.Name.TrimEnd('\\', '/', ':'), Math.Clamp(value, 0, 100), (int)(availableFreeSpace / 1073741824), (int)(driveInfo.TotalSize / 1073741824)));
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvO() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		return list;
	}

	private static async Task<(string name, int pct)> SampleTopCpuProcessAsync()
	{
		try
		{
			Dictionary<int, (string name, double cpuMs)> first = SnapshotCpuTimes();
			await Task.Delay(1000);
			Dictionary<int, (string name, double cpuMs)> dictionary = SnapshotCpuTimes();
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			double num = 0.0;
			foreach (var (key, tuple2) in dictionary)
			{
				if (first.TryGetValue(key, out (string, double) value))
				{
					double num3 = tuple2.Item2 - value.Item2;
					if (num3 > num && tuple2.Item1.Length > 0 && !IsNoiseProcess(tuple2.Item1))
					{
						num = num3;
						(text, _) = tuple2;
					}
				}
			}
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			{
				return (name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM(), pct: 0);
			}
			int value2 = (int)Math.Round(num / (1000.0 * (double)Environment.ProcessorCount) * 100.0);
			return (name: text, pct: Math.Clamp(value2, 0, 100));
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGf() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return (name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM(), pct: 0);
		}
	}

	private static Dictionary<int, (string name, double cpuMs)> SnapshotCpuTimes()
	{
		Dictionary<int, (string, double)> dictionary = new Dictionary<int, (string, double)>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				dictionary[process.Id] = (process.ProcessName, process.TotalProcessorTime.TotalMilliseconds);
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		return dictionary;
	}

	private static bool IsNoiseProcess(string name)
	{
		if (!(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvo()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dAZ()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dAu()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ame()) && !(name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvP()) && 0 == 0 && !name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), StringComparison.OrdinalIgnoreCase))
		{
			return name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvp(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public void Dispose()
	{
		Stop();
		_timer.Dispose();
		_sensorsAvailable = false;
		NvmlHostClient.Shutdown();
		Computer computer = _computer;
		if (computer != null && !Task.Run(delegate
		{
			lock (_sensorGate)
			{
				try
				{
					computer.Close();
				}
				catch
				{
				}
				_computer = null;
			}
		}).Wait(2000))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvQ());
		}
	}
}
