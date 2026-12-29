using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class HardwareOptimizationService : IDisposable
{
	private enum UvMemory
	{
		None,
		Sweep,
		PowerPin
	}

	private sealed class SavedState
	{
		public bool Applied { get; set; }

		public string PrevPowerPlan { get; set; } = string.Empty;


		public bool DvrTouched { get; set; }

		public int? PrevGameDvrEnabled { get; set; }

		public int? PrevAppCapture { get; set; }

		public bool GameModeTouched { get; set; }

		public int? PrevAutoGameMode { get; set; }

		public bool MmTouched { get; set; }

		public bool GpuPcieTouched { get; set; }

		public int? PrevAspmAc { get; set; }

		public int? PrevAspmDc { get; set; }

		public bool MmViaHelper { get; set; }

		public int? PrevSystemResponsiveness { get; set; }

		public int? PrevNetworkThrottling { get; set; }

		public List<string> StoppedServices { get; set; } = new List<string>();


		public int PrevGpuPowerPcm { get; set; }

		public bool GpuClockApplied { get; set; }

		public bool AmdWroteCoreClock { get; set; }

		public bool AmdWrotePower { get; set; }

		public bool AmdWroteVoltage { get; set; }

		public bool NvLockedClock { get; set; }

		public GpuRecoveryState GpuRecovery { get; set; } = new GpuRecoveryState();

	}

	private delegate bool EnumWindowsProc(nint hWnd, nint lParam);

	internal sealed class LiveMarkerBook
	{
		private sealed record Snap(string Tune, int VramKhz)
		{
			[CompilerGenerated]
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giU());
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
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAa());
				builder.Append((object?)Tune);
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAb());
				builder.Append(VramKhz.ToString());
				return true;
			}
		}

		private string _tuneProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		private string _tuneDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		private int _vramKhz;

		private readonly Action<string, int>? _onState;

		private Snap _snap = new Snap(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0);

		internal (string Tune, int VramKhz) State
		{
			get
			{
				Snap snap = Volatile.Read(ref _snap);
				return (Tune: snap.Tune, VramKhz: snap.VramKhz);
			}
		}

		internal bool AnyLive
		{
			get
			{
				Snap snap = Volatile.Read(ref _snap);
				if (snap.Tune.Length <= 0)
				{
					return snap.VramKhz > 0;
				}
				return true;
			}
		}

		internal LiveMarkerBook(Action<string, int>? onState = null)
		{
			_onState = onState;
		}

		private void Emit()
		{
			Volatile.Write(ref _snap, new Snap(_tuneProfile, _vramKhz));
			_onState?.Invoke(_tuneProfile, _vramKhz);
		}

		internal (string Profile, string Detail)? AfterTuneApply(bool seated, string profile, string detail, string gpu)
		{
			if (!seated)
			{
				return null;
			}
			_tuneProfile = profile;
			_tuneDetail = detail;
			Emit();
			return Now(gpu);
		}

		internal (string Profile, string Detail)? AtTuneRemoval(bool markerOnDisk, string gpu)
		{
			_tuneProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_tuneDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			Emit();
			if (!markerOnDisk)
			{
				return null;
			}
			return Now(gpu);
		}

		internal (string Profile, string Detail)? AtFailureCharged(bool markerOnDisk, string gpu)
		{
			_tuneProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_tuneDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_vramKhz = 0;
			Emit();
			if (!markerOnDisk)
			{
				return null;
			}
			return Now(gpu);
		}

		internal (string Profile, string Detail)? AfterVramLanded(int landedKhz, bool markerOnDisk, string gpu)
		{
			if (landedKhz > 0)
			{
				_vramKhz = landedKhz;
				Emit();
				return Now(gpu);
			}
			if (_vramKhz <= 0)
			{
				return null;
			}
			_vramKhz = 0;
			Emit();
			if (!markerOnDisk)
			{
				return null;
			}
			return Now(gpu);
		}

		internal void ForgetVramForRun()
		{
			_vramKhz = 0;
			Emit();
		}

		private (string Profile, string Detail) Now(string gpu)
		{
			return LiveMarker(_tuneProfile, _tuneDetail, _vramKhz, gpu);
		}
	}

	private sealed record LiveSnap(string Tune, int Level, int VramKhz, string CardKey)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAa());
			builder.Append((object?)Tune);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAB());
			builder.Append(Level.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAb());
			builder.Append(VramKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAC());
			builder.Append((object?)CardKey);
			return true;
		}
	}

	internal enum AmdPerfPowerCap
	{
		Stock,
		Raise,
		StoredCapNotRaisedOnOverdriveN
	}

	internal enum GpuTuneStep
	{
		NoOp,
		Lift,
		Apply
	}

	private struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	private struct TOKEN_PRIVILEGES
	{
		public int PrivilegeCount;

		public LUID Luid;

		public uint Attributes;
	}

	private struct PROCESS_POWER_THROTTLING_STATE
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private const int TickMs = 5000;

	private const int VramOcFailsBeforeBackoff = 3;

	private const int VramOcBackoffMinutes = 5;

	private static readonly TimeSpan SessionEndDwell = TimeSpan.FromSeconds(20.0);

	private Func<string, string?>? _winBlockOwnsService;

	private bool _amdWroteCoreClock;

	private bool _amdWroteVoltage;

	private volatile bool _gpuStartupRecoveryReady = true;

	private bool _amdWrotePower;

	private string _sigNoteLogged = string.Empty;

	private long _prevSessionId;

	private DateTime? _sessionGoneAtUtc;

	private int _vramOcFails;

	private int _vramOcFailTarget = -1;

	private DateTime _vramOcQuietUntilUtc = DateTime.MinValue;

	private static readonly Guid HighPerformancePlan = new Guid(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUe());

	private const string GameConfigStoreKey = "System\\GameConfigStore";

	private const string GameDvrKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\GameDVR";

	private const string GameBarKey = "SOFTWARE\\Microsoft\\GameBar";

	private const string MmProfileKey = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile";

	private static readonly string[] GamingStopServices = new string[7]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUh()
	};

	private readonly AgentSettingsService _settings;

	private readonly GameTrackerService _gameTracker;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private readonly System.Windows.Forms.Timer _timer;

	private readonly string _stateFile;

	private bool _prevInGame;

	// Set when the user explicitly picks a tune profile/level in the UI: the chosen tune is
	// pinned to the card even outside game scope, until the user resets it or the app exits.
	// Also set once at startup (see _startupTuneSeatPending) so the selected card is live
	// again after every launch without the user re-picking it by hand.
	private bool _uiTunePin;

	// One-shot per launch: the tuning tab's selected profile must be seated after startup
	// (parity with the manual profile switch). Consumed once GPU startup recovery is done
	// and the GPU identity is resolved.
	private bool _startupTuneSeatPending = true;

	private readonly object _gate = new object();

	private int _busy;

	private int _syncPending;

	private SavedState _state = new SavedState();

	private string? _benchmarkMode;

	private readonly Dictionary<int, (ProcessPriorityClass Priority, nint Affinity, string Name, DateTime Started)> _boosted = new Dictionary<int, (ProcessPriorityClass, nint, string, DateTime)>();

	private int _ramReleaseBusy;

	private string _lastDtoKey = string.Empty;

	private long _lastDtoTick;

	private const int DWMWA_CLOAKED = 14;

	private static readonly Dictionary<string, string[]> PersistentCards = new Dictionary<string, string[]>(StringComparer.Ordinal)
	{
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRY()] = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUI() },
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRy()] = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUi() }
	};

	private const int LeverQuantizeTolerance = 2;

	private bool? _fanScanTune;

	private bool _gpuTuneSeatUnsure;

	private readonly DiagnosticStateGate<(string Mode, bool? Core, int VramKhz, bool Active)> _gpuSupportLog = new DiagnosticStateGate<(string, bool?, int, bool)>();

	private bool? _fanScanHoldNow;

	private DriverResetCanary? _canary;

	private bool _lockedChargeSaid;

	private bool _identityHoldSaid;

	private readonly LiveMarkerBook _liveBook;

	private LiveSnap _liveSnap = new LiveSnap(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

	private DriverResetWitness? _witness;

	private DateTime _lastLiveEndUtc = DateTime.MinValue;

	private DateTime _lastGameEndUtc = DateTime.MinValue;

	private volatile bool _disposed;

	private bool _tuneSeatedByApply;

	private bool _uvLockWarned;

	private int _vramOcAppliedKhz;

	private bool _vramDebtAnswered;

	private int _vramDebtReadFails;

	private bool _vramKillSaid;

	private const int NvVramReadTolKhz = 2000;

	private string _gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private const string VramHeldReason = "کارت گرافیک هنوز شناخته نشده";

	private const int SystemMemoryListInformation = 80;

	private const int MemoryPurgeStandbyList = 4;

	private const int ProcessPowerThrottlingInfo = 4;

	private const uint PowerThrottlingCurrentVersion = 1u;

	private const uint PowerThrottlingExecutionSpeed = 1u;

	private static readonly TimeSpan ShutdownBudget = TimeSpan.FromSeconds(4.0);

	private static readonly TimeSpan ShutdownGateWait = TimeSpan.FromSeconds(2.0);

	[ThreadStatic]
	private static bool _shutdownBudgetSpent;

	private static readonly PowerPlanAccess PowerPlans = new PowerPlanAccess(BudgetSpent, delegate(string message)
	{
		LogService.Warn(message);
	});

	private readonly object _disposeGate = new object();

	private Task<bool>? _disposeTask;

	public string? VramOcBlockReason { get; private set; }

	private bool _vramRestorePending
	{
		get
		{
			return Recovery.VramRestorePending;
		}
		set
		{
			if (Recovery.VramRestorePending != value)
			{
				Recovery.VramRestorePending = value;
				PersistOrCleanupState();
			}
		}
	}

	private GpuRecoveryState Recovery
	{
		get
		{
			SavedState state = _state;
			return state.GpuRecovery ?? (state.GpuRecovery = new GpuRecoveryState());
		}
	}

	public string? GpuRecoveryBlockReason
	{
		get
		{
			if (_gpuStartupRecoveryReady)
			{
				if (!Recovery.Pending && !_vramRestorePending && !NvidiaCalibrationRecovery.Current.HasPending)
				{
					return null;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqy();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqZ();
		}
	}

	public GpuFanCurveService? FanCurve { get; set; }

	private bool GpuSuiteEnabled => _settings.Settings.GpuSuiteOn;

	public bool SystemTweaksActive { get; private set; }

	public bool RamReleaseBusy => Volatile.Read(ref _ramReleaseBusy) != 0;

	public bool RamReleaseFailed { get; private set; }

	public DateTime? RamReleaseNotNeededUtc { get; private set; }

	public string RamReleaseFailReason { get; private set; } = string.Empty;


	public string RamReleaseFailDevice { get; private set; } = string.Empty;


	private bool ScopeIsAlways => string.Equals(_settings.Settings.HwOptScope, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI(), StringComparison.OrdinalIgnoreCase);

	public bool? GpuTuneOnCard => TuneStateOnCard(_gpuTuneAppliedKey.Length > 0 && !_gpuTuneSeatUnsure, _state.GpuClockApplied);

	private bool MarkerOnDisk => _settings.Settings.GpuTuneLiveProfile.Length > 0;

	public event Action? RamReleaseChanged;

	public void AttachServiceOwnership(Func<string, string?> owns)
	{
		_winBlockOwnsService = owns;
	}

	private static bool HasOwnedGpuState(SavedState state)
	{
		if (!state.GpuClockApplied && !state.NvLockedClock && state.PrevGpuPowerPcm <= 0 && !state.AmdWroteCoreClock && !state.AmdWroteVoltage)
		{
			return state.AmdWrotePower;
		}
		return true;
	}

	private bool NvLock(int mhz)
	{
		if (!GpuMutationAllowed())
		{
			return false;
		}
		bool nvLockedClock = _state.NvLockedClock;
		_state.NvLockedClock = true;
		if (!nvLockedClock && !SaveStateFile())
		{
			_state.NvLockedClock = nvLockedClock;
			return false;
		}
		GpuRecoveryMutationResult gpuRecoveryMutationResult = LeverIo.LockCoreClockForRecovery(_helper, mhz);
		if (gpuRecoveryMutationResult.Rejected)
		{
			_state.NvLockedClock = nvLockedClock;
		}
		if (gpuRecoveryMutationResult.OutcomeUnknown)
		{
			NoteGpuMutationUnknown(gpuRecoveryMutationResult.Evidence);
		}
		if (!nvLockedClock || gpuRecoveryMutationResult.OutcomeUnknown)
		{
			PersistOrCleanupState();
		}
		return gpuRecoveryMutationResult.Ok;
	}

	private void NvUnlockIfOurs()
	{
		if (!_state.NvLockedClock)
		{
			return;
		}
		GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
		if (!RecoveryIdentityMatches() || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000)
		{
			Recovery.Begin();
			PersistOrCleanupState();
			return;
		}
		GpuRecoveryMutationResult gpuRecoveryMutationResult = LeverIo.UnlockCoreClockForRecovery(_helper);
		if (gpuRecoveryMutationResult.Ok && !gpuRecoveryMutationResult.OutcomeUnknown)
		{
			_state.NvLockedClock = false;
		}
		else
		{
			Recovery.Begin();
			Recovery.OutcomeUnknown |= gpuRecoveryMutationResult.OutcomeUnknown;
			Recovery.Failed(DateTime.UtcNow);
		}
		PersistOrCleanupState();
	}

	private bool AmdWriteVolt(int deltaMv, UvMemory memory = UvMemory.None)
	{
		if (!GpuMutationAllowed())
		{
			return false;
		}
		if (memory != 0 && !GpuTuneService.StoredUvAllowed(_settings.Settings, deltaMv, memory == UvMemory.PowerPin))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(104, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqz());
			defaultInterpolatedStringHandler.AppendFormatted(deltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRA());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		int gpuTuneAmdUvAnchorMv = _settings.Settings.GpuTuneAmdUvAnchorMv;
		int num = AmdGpuService.StoredVoltAnchorMv(gpuTuneAmdUvAnchorMv, AmdGpuService.IsOverdriveN);
		if (num != Math.Min(0, gpuTuneAmdUvAnchorMv))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRa());
			defaultInterpolatedStringHandler2.AppendFormatted(gpuTuneAmdUvAnchorMv);
			if (GpuTuneService.SayOnce(defaultInterpolatedStringHandler2.ToStringAndClear()))
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(186, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRB());
				defaultInterpolatedStringHandler2.AppendFormatted(gpuTuneAmdUvAnchorMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRb());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRC());
				defaultInterpolatedStringHandler2.AppendFormatted(deltaMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRc());
				defaultInterpolatedStringHandler2.AppendFormatted(-gpuTuneAmdUvAnchorMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRD());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		if (!LeverIo.AmdSetVoltageDeltaMv(deltaMv, num))
		{
			return false;
		}
		_amdWroteVoltage = true;
		_state.AmdWroteVoltage = true;
		PersistOrCleanupState();
		return true;
	}

	private void AmdUndoStrandedVolt(string why)
	{
		if (!_amdWroteVoltage)
		{
			return;
		}
		if (_state.GpuClockApplied)
		{
			_tuneSeatedByApply = true;
			return;
		}
		Recovery.Begin();
		bool flag = TryRestoreGpuOwnedState();
		if (!flag)
		{
			_tuneSeatedByApply = true;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRd() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRE() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()));
	}

	public HardwareOptimizationService(AgentSettingsService settings, GameTrackerService gameTracker)
	{
		_settings = settings;
		_gameTracker = gameTracker;
		_stateFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRF());
		_timer = new System.Windows.Forms.Timer
		{
			Interval = 5000
		};
		_timer.Tick += delegate
		{
			TickOffThread();
		};
		_liveBook = new LiveMarkerBook(OnBookState);
	}

	public void Start()
	{
		if (_timer.Enabled)
		{
			return;
		}
		_timer.Start();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRf());
		if (_witness == null)
		{
			_witness = new DriverResetWitness(_settings, ShouldWitnessRead, OnLoggedGpuFailure, NoteDriverResetObserved, delegate
			{
				NoteResume(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtM());
			});
		}
		_witness.Start();
		if (GpuInfo.HasAmd)
		{
			AmdLeverLedger.PurgePoisonedOnce();
		}
		AmdGpuService.ScheduleStartupFanSamples();
		AuditAmdLeversAtStartup();
		Task.Run((Action)ReassertPersistentTweaks);
	}

	public Task<bool> ReleaseRamNowAsync()
	{
		return Task.Run(() => RunRamRelease(manual: true));
	}

	private bool RunRamRelease(bool manual)
	{
		if (Interlocked.Exchange(ref _ramReleaseBusy, 1) != 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRG());
			return false;
		}
		try
		{
			RamReleaseNotNeededUtc = null;
			RamReleaseFailed = false;
			RamReleaseFailReason = string.Empty;
			RamReleaseFailDevice = string.Empty;
			RaiseRamReleaseChanged();
			List<string> excludeNames = _gameTracker.GetActiveGameExeNames().ToList();
			List<int> list = new List<int> { Environment.ProcessId };
			list.AddRange(ForegroundProcessIds());
			List<int> list2 = OnScreenWindowPids();
			if (list2 == null)
			{
				RamReleaseFailed = true;
				RamReleaseFailReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRg();
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRH());
				return false;
			}
			list.AddRange(list2);
			Task<AudioSnapshot> task = Task.Run((Func<AudioSnapshot>)AudioSessionSnapshot.Capture);
			AudioSnapshot result;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			try
			{
				if (!task.Wait(2500))
				{
					RamReleaseFailed = true;
					RamReleaseFailReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRh();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(126, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRI());
					defaultInterpolatedStringHandler.AppendFormatted(2500);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRi());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					return false;
				}
				result = task.Result;
			}
			catch (Exception ex)
			{
				RamReleaseFailed = true;
				RamReleaseFailReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRh();
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRJ() + ex.GetBaseException().GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRj());
				return false;
			}
			if (!result.Ok)
			{
				RamReleaseFailed = true;
				RamReleaseFailReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRh();
				RamReleaseFailDevice = result.BlockingDevice;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRK() + result.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRj());
				return false;
			}
			List<int> list3 = new List<int>();
			foreach (int pid in result.Pids)
			{
				list3.Add(pid);
				try
				{
					using Process process = Process.GetProcessById(pid);
					Process[] processesByName = Process.GetProcessesByName(process.ProcessName);
					foreach (Process process2 in processesByName)
					{
						using (process2)
						{
							list3.Add(process2.Id);
						}
					}
				}
				catch
				{
				}
			}
			Version result2;
			bool num = Version.TryParse(_helper.HelperVersion, out result2) && result2 >= new Version(1, 68);
			int count = list3.Count;
			bool flag = !num;
			if (flag)
			{
				list.AddRange(list3);
				list3.Clear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRk());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (result.FlowFailures + result.SessionFailures + result.DeadEndpoints <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRl());
				defaultInterpolatedStringHandler.AppendFormatted(result.FlowFailures);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRM());
				defaultInterpolatedStringHandler.AppendFormatted(result.SessionFailures);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRm());
				defaultInterpolatedStringHandler.AppendFormatted(result.DeadEndpoints);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear() + ((result.Diag.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + result.Diag) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			string value = text + text2;
			NetworkHelperClient.RamRelease ramRelease = null;
			long tickCount = Environment.TickCount64;
			string text3 = (manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH() + tickCount.ToString(CultureInfo.InvariantCulture);
			try
			{
				ramRelease = _helper.RamReleaseAsync(list, list3, excludeNames, manual, tickCount).GetAwaiter().GetResult();
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRN() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message);
			}
			if (ramRelease == null)
			{
				RamReleaseFailed = true;
				RamReleaseFailReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY();
				bool flag2 = false;
				try
				{
					flag2 = _helper.PurgeStandbyAsync().GetAwaiter().GetResult();
				}
				catch
				{
				}
				if (!flag2)
				{
					flag2 = TryPurgeStandbyDirect();
				}
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRn() + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CrK()));
				return false;
			}
			RamReleaseFailed = false;
			if (!string.IsNullOrEmpty(ramRelease.Note))
			{
				if (string.Equals(ramRelease.Note, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRO(), StringComparison.Ordinal))
				{
					RamReleaseNotNeededUtc = DateTime.UtcNow;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRo());
				defaultInterpolatedStringHandler.AppendFormatted(manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRP());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRp());
				defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Note);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				defaultInterpolatedStringHandler.AppendFormatted(Math.Max(0L, ramRelease.Total - ramRelease.Before) >> 20);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRQ());
				defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 5);
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Before);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.After);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Ms);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Trimmed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), ramRelease.Apps.Select((NetworkHelperClient.RamReleaseApp a) => a.Name)));
			string text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool num2 = (ramRelease.Nonce.Length > 0 && !string.Equals(ramRelease.Nonce, text3, StringComparison.Ordinal)) || (ramRelease.Nonce.Length == 0 && text4 == _lastDtoKey && Environment.TickCount64 - _lastDtoTick < 6000);
			_lastDtoKey = text4;
			_lastDtoTick = Environment.TickCount64;
			if (num2)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRo());
				defaultInterpolatedStringHandler.AppendFormatted(manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRP());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRq());
				defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Nonce);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFI());
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRR());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
			RamReleaseRecord ramReleaseRecord = new RamReleaseRecord
			{
				WhenUtc = DateTime.UtcNow,
				Game = (manual ? string.Empty : _gameTracker.ActiveGameName),
				Manual = manual,
				TotalBytes = ramRelease.Total,
				BeforeBytes = ramRelease.Before,
				AfterBytes = ramRelease.After,
				Purged = ramRelease.Purged,
				Apps = ramRelease.Apps.Select((NetworkHelperClient.RamReleaseApp a) => a.Name).ToList()
			};
			_settings.Settings.RamReleaseLast = ramReleaseRecord;
			try
			{
				_settings.Save();
			}
			catch (Exception ex3)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRr() + ex3.Message);
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(165, 14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRo());
			defaultInterpolatedStringHandler.AppendFormatted(manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRS());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Before >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.After >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRs());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Total >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRT());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Trimmed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRt());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), ramReleaseRecord.Apps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVM());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRU());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.SkippedActive);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRu());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.SkippedRegrow);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRV());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Purged ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRv());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Flushed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRW());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Failed);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRw());
			defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
			defaultInterpolatedStringHandler.AppendFormatted(ramRelease.Ms);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		finally
		{
			Volatile.Write(ref _ramReleaseBusy, 0);
			RaiseRamReleaseChanged();
		}
	}

	private void RaiseRamReleaseChanged()
	{
		try
		{
			this.RamReleaseChanged?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRX() + ex.GetType().Name);
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsProc callback, nint lParam);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hWnd);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(nint hWnd);

	[DllImport("dwmapi.dll")]
	private static extern int DwmGetWindowAttribute(nint hWnd, int attribute, out int value, int size);

	private static List<int>? OnScreenWindowPids()
	{
		HashSet<int> set = new HashSet<int>();
		try
		{
			if (!EnumWindows(delegate(nint h, nint _)
			{
				try
				{
					if (!IsWindowVisible(h) || IsIconic(h))
					{
						return true;
					}
					string text = ClassName(h);
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dyl()) && DwmGetWindowAttribute(h, 14, out var value, 4) == 0 && value != 0)
					{
						return true;
					}
					GetWindowThreadProcessId(h, out var processId);
					if (processId != 0)
					{
						set.Add((int)processId);
					}
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DyL())
					{
						foreach (int item in UwpCorePids(h))
						{
							set.Add(item);
						}
					}
				}
				catch
				{
					try
					{
						GetWindowThreadProcessId(h, out var processId2);
						if (processId2 != 0)
						{
							set.Add((int)processId2);
						}
					}
					catch
					{
					}
				}
				return true;
			}, IntPtr.Zero))
			{
				return null;
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return null;
		}
		return set.ToList();
	}

	private static List<int> ForegroundProcessIds()
	{
		List<int> list = new List<int>();
		try
		{
			nint foregroundWindow = GetForegroundWindow();
			if (foregroundWindow == IntPtr.Zero)
			{
				return list;
			}
			GetWindowThreadProcessId(foregroundWindow, out var processId);
			if (processId != 0)
			{
				list.Add((int)processId);
			}
			if (ClassName(foregroundWindow) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DyL())
			{
				list.AddRange(UwpCorePids(foregroundWindow));
			}
		}
		catch
		{
		}
		return list;
	}

	private static string ClassName(nint h)
	{
		StringBuilder stringBuilder = new StringBuilder(128);
		if (GetClassNameW(h, stringBuilder, stringBuilder.Capacity) <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}

	private static List<int> UwpCorePids(nint frame)
	{
		List<int> list = new List<int>();
		try
		{
			nint num = IntPtr.Zero;
			for (int i = 0; i < 8; i++)
			{
				num = FindWindowExW(frame, num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dyl(), null);
				if (num != IntPtr.Zero)
				{
					GetWindowThreadProcessId(num, out var processId);
					if (processId != 0)
					{
						list.Add((int)processId);
					}
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		return list;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassNameW(nint hWnd, StringBuilder className, int maxCount);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern nint FindWindowExW(nint parent, nint childAfter, string? className, string? windowName);

	public static bool IsPersistentCard(string? key)
	{
		if (key != null)
		{
			return PersistentCards.ContainsKey(key);
		}
		return false;
	}

	public async Task<bool> SetPersistentTweakAsync(string key, bool on)
	{
		if (!PersistentCards.TryGetValue(key, out var ids))
		{
			return false;
		}
		try
		{
			bool flag;
			int num;
			int num2;
			if (on)
			{
				(flag, num, num2) = await _helper.PolicySetCountAsync(ids).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				(flag, num, num2) = await _helper.PolicyRestoreCountAsync(ids).ConfigureAwait(continueOnCapturedContext: false);
			}
			bool flag2 = flag && num2 == 0 && (!on || num == ids.Length);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEa());
			defaultInterpolatedStringHandler.AppendFormatted(key);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler.AppendFormatted(on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEB());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LY());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return flag2;
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(30, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEa());
			defaultInterpolatedStringHandler2.AppendFormatted(key);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler2.AppendFormatted(on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cdt());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oY());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			return false;
		}
	}

	private void ReassertPersistentTweaks()
	{
		AgentSettings settings = _settings.Settings;
		List<string> list = new List<string>();
		if (settings.HwOptBgApps)
		{
			list.AddRange(PersistentCards[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRY()]);
		}
		if (settings.HwOptDoUpload)
		{
			list.AddRange(PersistentCards[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRy()]);
		}
		if (list.Count == 0)
		{
			return;
		}
		try
		{
			(bool Ok, int Applied, int Rejected) result = _helper.PolicySetCountAsync(list).GetAwaiter().GetResult();
			bool item = result.Ok;
			int item2 = result.Applied;
			int item3 = result.Rejected;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRZ());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRz());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LY());
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dra() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
		}
	}

	private void AuditAmdLeversAtStartup()
	{
		if (GpuInfo.Primary != GpuVendor.Amd || !AmdGpuService.Available)
		{
			return;
		}
		try
		{
			(int, string)[] obj = new(int, string)[7]
			{
				(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNZ()),
				(37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drB()),
				(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnA()),
				(9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drb()),
				(15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drC()),
				(20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drc()),
				(19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drD())
			};
			AmdGpuService.LogVoltageLeverSurvey();
			List<string> list = new List<string>();
			(int, string)[] array = obj;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			for (int i = 0; i < array.Length; i++)
			{
				(int, string) tuple = array[i];
				int item = tuple.Item1;
				string item2 = tuple.Item2;
				AmdGpuService.Range range = AmdGpuService.RangeOf(item);
				if ((object)range == null)
				{
					continue;
				}
				int? num = AmdGpuService.CurrentOf(item);
				if (!num.HasValue)
				{
					continue;
				}
				int valueOrDefault = num.GetValueOrDefault();
				if (Math.Abs(AmdGpuService.LeverIsOffset(item) ? valueOrDefault : (valueOrDefault - range.Default)) <= Math.Max(2, AmdGpuService.DriftToleranceOf(item)))
				{
					continue;
				}
				int? num2 = AmdLeverLedger.Noted(item);
				string text;
				if (num2.HasValue)
				{
					int valueOrDefault2 = num2.GetValueOrDefault();
					if (Math.Abs(valueOrDefault - valueOrDefault2) <= AmdGpuService.DriftToleranceOf(item))
					{
						text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drE();
						goto IL_015d;
					}
				}
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drd();
				goto IL_015d;
				IL_015d:
				string value = text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 5);
				defaultInterpolatedStringHandler.AppendFormatted(item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dre());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drF());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnP());
				defaultInterpolatedStringHandler.AppendFormatted(range.Default);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (list.Count == 0)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drf());
				return;
			}
			string level = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drG());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drg());
			LogService.Block(level, defaultInterpolatedStringHandler.ToStringAndClear() + TuningConflictService.LogSuffix(), list, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drH());
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drh(), ex);
		}
	}

	public void Stop()
	{
		if (_timer.Enabled)
		{
			_timer.Stop();
		}
		FanCurve?.Stop();
		Task.Run(delegate
		{
			try
			{
				lock (_gate)
				{
					UnboostAll();
					RestartStoppedServices();
					RestoreGpuClock();
					RestoreGpuPower();
					RestoreSystemTweaks();
					_prevInGame = false;
				}
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUJ(), ex);
			}
		});
	}

	public void RequestSync()
	{
		if (!_disposed)
		{
			TickOffThread();
		}
	}

	private void SweepLeftoverGpuOffset()
	{
		if (HasOwnedGpuState(_state))
		{
			TryRestoreGpuOwnedState();
		}
	}

	public void StartupSweep()
	{
		_gpuStartupRecoveryReady = false;
		Task.Run(delegate
		{
			try
			{
				if (!File.Exists(_stateFile))
				{
					_gpuStartupRecoveryReady = true;
					return;
				}
				SavedState savedState = JsonSerializer.Deserialize<SavedState>(File.ReadAllText(_stateFile));
				if (savedState == null)
				{
					goto IL_01e6;
				}
				if (!savedState.Applied && savedState.StoppedServices.Count <= 0 && !HasOwnedGpuState(savedState))
				{
					GpuRecoveryState gpuRecovery = savedState.GpuRecovery;
					if (gpuRecovery == null || !gpuRecovery.Pending)
					{
						GpuRecoveryState gpuRecovery2 = savedState.GpuRecovery;
						if ((gpuRecovery2 == null || !gpuRecovery2.VramRestorePending) && string.IsNullOrEmpty(savedState.GpuRecovery?.VramCardKey))
						{
							goto IL_01e6;
						}
					}
				}
				bool flag = false;
				lock (_gate)
				{
					if (_disposed)
					{
						return;
					}
					_state = savedState;
					_ = Recovery;
					if (HasOwnedGpuState(_state))
					{
						Recovery.Begin();
					}
					RestartStoppedServices();
					TryRestoreGpuOwnedState();
					if (_state.Applied)
					{
						RestoreSystemTweaks();
						flag = !_state.Applied;
					}
					else
					{
						PersistOrCleanupState();
					}
				}
				string text = RunMarkerService.Previous switch
				{
					RunMarkerService.PreviousOutcome.Died => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUj(), 
					RunMarkerService.PreviousOutcome.WindowsShutdown => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUK(), 
					RunMarkerService.PreviousOutcome.Upgraded => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUk(), 
					RunMarkerService.PreviousOutcome.IntentionalRestart => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUL(), 
					_ => string.Empty, 
				};
				if (savedState.Applied)
				{
					LogService.Warn(flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBF() + text) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUl() + text));
				}
				else
				{
					if (!HasOwnedGpuState(savedState))
					{
						GpuRecoveryState gpuRecovery3 = savedState.GpuRecovery;
						if (gpuRecovery3 == null || !gpuRecovery3.Pending)
						{
							goto IL_01ec;
						}
					}
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUM() + (Recovery.Pending ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUm()) + text);
				}
				goto IL_01ec;
				IL_01e6:
				TryDeleteStateFile();
				goto IL_01ec;
				IL_01ec:
				_gpuStartupRecoveryReady = true;
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUn(), ex);
			}
		});
	}

	private void TickOffThread()
	{
		if (_disposed)
		{
			return;
		}
		// Coalesce instead of dropping: a RequestSync issued while a sync was
		// already running used to be lost, so a profile selected right after a
		// scan was never applied until the user toggled something else.
		Interlocked.Exchange(ref _syncPending, 1);
		if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				do
				{
					Interlocked.Exchange(ref _syncPending, 0);
					lock (_gate)
					{
						if (_disposed)
						{
							return;
						}
						SyncNowLocked();
					}
				}
				while (Interlocked.Exchange(ref _syncPending, 0) == 1);
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUO(), ex);
			}
			finally
			{
				Interlocked.Exchange(ref _busy, 0);
				if (Interlocked.Exchange(ref _syncPending, 0) == 1)
				{
					TickOffThread();
				}
			}
		});
	}

	internal static bool TuneWant(bool wantSystem, bool? forced, bool? fanScanHold)
	{
		return forced ?? fanScanHold.GetValueOrDefault(wantSystem);
	}

	internal static bool ModeCarriesUndervolt(string tuneMode)
	{
		if (tuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() || tuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
		{
			return true;
		}
		return false;
	}

	internal static bool FanScanAsksAboutUndervolt(bool gamingOn, bool modeCarriesUv, bool applicable)
	{
		return gamingOn && modeCarriesUv && applicable;
	}

	internal static bool? FanScanHoldNow(bool? hold, bool gamingOn, bool modeCarriesUv)
	{
		if (gamingOn && (!hold.GetValueOrDefault() || modeCarriesUv))
		{
			return hold;
		}
		return null;
	}

	public bool FanScanShouldAskAboutUndervolt()
	{
		string tuneMode = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()).ToLowerInvariant();
		GamingStateDto gamingState = _gameTracker.GamingState;
		return FanScanAsksAboutUndervolt(gamingState != null && gamingState.Enabled == 1, ModeCarriesUndervolt(tuneMode), GpuTuneApplicable(tuneMode, _settings.Settings.GpuTuneOffsetKhz));
	}

	internal static bool? TuneStateOnCard(bool seatedByReconcile, bool clockApplied)
	{
		if (clockApplied)
		{
			if (!seatedByReconcile)
			{
				return null;
			}
			return true;
		}
		return false;
	}

	public (bool? OnCard, bool? Held) HoldGpuTuneForFanScan(bool? withUndervolt)
	{
		lock (_gate)
		{
			_fanScanTune = withUndervolt;
			try
			{
				SyncNowLocked();
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dri(), ex);
			}
			return (OnCard: GpuTuneOnCard, Held: _fanScanHoldNow);
		}
	}

	private void SyncNowLocked()
	{
		if (_disposed)
		{
			return;
		}
		NvidiaCalibrationRecovery.Current.TryRestorePending();
		if (_gpuStartupRecoveryReady && Recovery.Pending)
		{
			TryRestoreGpuOwnedState();
		}
		GamingStateDto gamingState = _gameTracker.GamingState;
		bool flag = gamingState != null && gamingState.Enabled == 1;
		bool isGameActive = _gameTracker.IsGameActive;
		bool scopeIsAlways = ScopeIsAlways;
		string benchmarkMode = _benchmarkMode;
		bool? flag2 = ((!(benchmarkMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv())) ? ((!(benchmarkMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd())) ? null : new bool?(false)) : new bool?(true));
		bool? flag3 = flag2;
		bool flag4 = flag3 ?? (flag && (isGameActive || scopeIsAlways));
		if (flag4 && !_state.Applied)
		{
			ApplySystemTweaks();
		}
		else if (!flag4 && _state.Applied)
		{
			RestoreSystemTweaks();
		}
		ReconcileVramOc(flag4 || _uiTunePin);
		// The smart GPU fan curve is a thermal layer, not a gaming tweak: it must
		// follow its profile whenever the GPU suite is on — not only while the
		// gaming toggle is up (regression: picking a fan profile with Gaming Mode
		// off silently did nothing; the control loop never started and the card's
		// fans ignored the curve).
		ReconcileFanCurve(GpuSuiteEnabled && !IdentityHeld());
		string text = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).ToLowerInvariant();
		int num = ((!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()) || _settings.Settings.GpuTuneMaxCoolLockMhz <= 0) ? ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()) ? true : false)) ? _settings.Settings.GpuTuneEffLockMhz : 0) : _settings.Settings.GpuTuneMaxCoolLockMhz);
		int num2 = num;
		bool? fanScanHold = (_fanScanHoldNow = FanScanHoldNow(_fanScanTune, flag, ModeCarriesUndervolt(text)));
		if (_gpuStartupRecoveryReady && !Recovery.Pending && flag && (isGameActive || fanScanHold.GetValueOrDefault()) && _state.GpuClockApplied && num2 > 0 && GpuSuiteEnabled && !IdentityHeld())
		{
			ReassertUvLock(text, num2);
		}
		// Seat the tuning tab's selected profile once per launch: the chosen
		// undervolt/perf card must be live again after every app start (parity with
		// the manual profile switch, which pins via _uiTunePin). Setting the pin is
		// enough — ReconcileGpuTune below (and on every later tick) applies it and
		// keeps retrying until it is actually seated.
		if (_startupTuneSeatPending && _gpuStartupRecoveryReady && !IdentityHeld())
		{
			_startupTuneSeatPending = false;
			if (!_uiTunePin && GpuTuneApplicable(text, _settings.Settings.GpuTuneOffsetKhz))
			{
				_uiTunePin = true;
				LogService.Info("HwOpt: selected GPU profile seated at startup -> " + text);
			}
		}
		ReconcileGpuTune(TuneWant(flag4, flag3 ?? (_uiTunePin ? ((bool?)true) : null), fanScanHold), flag3, fanScanHold);
		(string, bool?, int, bool) value = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), GpuTuneOnCard, _vramOcAppliedKhz, flag4);
		if (_gpuSupportLog.Changed(value, Environment.TickCount64))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drJ());
			defaultInterpolatedStringHandler.AppendFormatted(value.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drj());
			defaultInterpolatedStringHandler.AppendFormatted(value.Item2?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drK());
			defaultInterpolatedStringHandler.AppendFormatted(value.Item3 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drk());
			defaultInterpolatedStringHandler.AppendFormatted(flag4);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (flag && isGameActive)
		{
			BoostGameProcesses();
		}
		else if (_boosted.Count > 0)
		{
			UnboostAll();
		}
		bool flag5 = flag3 ?? (flag && isGameActive);
		long num3 = (flag5 ? _gameTracker.ActiveServerSessionId : 0);
		if (num3 != 0L)
		{
			_sessionGoneAtUtc = null;
			if (_prevSessionId == 0L)
			{
				OnSessionStarted(fanScanHold);
			}
			else if (num3 != _prevSessionId)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drL());
			}
			_prevSessionId = num3;
		}
		else if (_prevSessionId != 0L)
		{
			DateTime valueOrDefault = _sessionGoneAtUtc.GetValueOrDefault();
			if (!_sessionGoneAtUtc.HasValue)
			{
				valueOrDefault = DateTime.UtcNow;
				_sessionGoneAtUtc = valueOrDefault;
			}
			if (!flag3.HasValue && DateTime.UtcNow - _sessionGoneAtUtc.Value < SessionEndDwell)
			{
				return;
			}
			if (!flag3.HasValue && _gameTracker.ActiveServerSessionId != 0L)
			{
				_sessionGoneAtUtc = null;
				_prevSessionId = _gameTracker.ActiveServerSessionId;
				return;
			}
			RestartStoppedServices();
			if (!ScopeIsAlways && !fanScanHold.GetValueOrDefault() && !_uiTunePin)
			{
				RestoreGpuClock();
				RestoreGpuPower();
			}
			_uvLockWarned = false;
			PersistOrCleanupState();
			_prevSessionId = 0L;
			_sessionGoneAtUtc = null;
		}
		if (_prevInGame && !flag5)
		{
			_lastGameEndUtc = DateTime.UtcNow;
			_witness?.Kick();
		}
		_prevInGame = flag5;
		SyncCanary();
	}

	private void SyncCanary()
	{
		bool flag = _prevInGame && MarkerOnDisk && !RuntimeStatus.TuneRunning;
		if (flag && _canary == null)
		{
			_canary = DriverResetCanary.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), OnDriverResetInGame);
		}
		else if (!flag && _canary != null)
		{
			_canary.Dispose();
			_canary = null;
		}
	}

	private void OnDriverResetInGame(string evidence)
	{
		DateTime utcNow = DateTime.UtcNow;
		LiveSnap liveSnap = Volatile.Read(ref _liveSnap);
		if ((liveSnap.Tune.Length != 0 || liveSnap.VramKhz != 0) && !RuntimeStatus.TuneRunning && !_disposed)
		{
			string text = GpuTuneService.ProfileFromHalves(liveSnap.Tune, liveSnap.VramKhz);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drl());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drM());
			defaultInterpolatedStringHandler.AppendFormatted(evidence);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drm());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.GpuFailure f = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), text, utcNow, utcNow.AddSeconds(60.0), liveSnap.VramKhz, (liveSnap.CardKey.Length > 0) ? liveSnap.CardKey : GpuTuneService.CardKey, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtI() + evidence, SkipHandledCheck: false, liveSnap.Level);
			if (GpuTuneService.ChargeGpuFailure(_settings, f).HasValue)
			{
				AfterGpuFailureCharged(utcNow);
			}
		}
	}

	private bool OnLoggedGpuFailure(GpuTuneService.GpuFailure f)
	{
		if (RuntimeStatus.TuneRunning || _disposed)
		{
			return false;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (_settings.WritesHeldByLock)
		{
			if (!_lockedChargeSaid)
			{
				_lockedChargeSaid = true;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drN());
				defaultInterpolatedStringHandler.AppendFormatted(f.LiveProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drM());
				defaultInterpolatedStringHandler.AppendFormatted(f.Trigger);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
				defaultInterpolatedStringHandler.AppendFormatted(f.AtUtc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drn());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drO());
			}
			return false;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drN());
		defaultInterpolatedStringHandler.AppendFormatted(f.LiveProfile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drM());
		defaultInterpolatedStringHandler.AppendFormatted(f.Trigger);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendFormatted(f.Where);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
		defaultInterpolatedStringHandler.AppendFormatted(f.Evidence);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drm());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!GpuTuneService.ChargeGpuFailure(_settings, f).HasValue)
		{
			return false;
		}
		AfterGpuFailureCharged(f.HandledThroughUtc.AddSeconds(-30.0));
		return true;
	}

	private void AfterGpuFailureCharged(DateTime resetEndUtc)
	{
		if (_disposed)
		{
			return;
		}
		GpuLiveJournal.NoteLive(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, GpuTuneService.CardKey, GpuTuneService.TunedVendorNow());
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			WriteLiveMarker(_liveBook.AtFailureCharged(MarkerOnDisk, GpuInfo.PrimarySignature));
		}
		int delayMs = (int)Math.Clamp((resetEndUtc.AddMilliseconds(10000.0) - DateTime.UtcNow).TotalMilliseconds, 0.0, 10000.0);
		Task.Run(async delegate
		{
			try
			{
				if (delayMs > 0)
				{
					await Task.Delay(delayMs).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (!_disposed)
				{
					OnGpuProfileChanged();
					RequestSync();
				}
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giu(), ex);
			}
		});
	}

	private void NoteDriverResetObserved(DateTime resetUtc)
	{
		if (_disposed)
		{
			return;
		}
		bool flag = false;
		lock (_gate)
		{
			if (_vramOcAppliedKhz > 0)
			{
				flag = true;
				_vramOcAppliedKhz = 0;
				_liveBook.ForgetVramForRun();
			}
		}
		if (!flag)
		{
			return;
		}
		int delayMs = RecoveryDelayMs(resetUtc, DateTime.UtcNow);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(121, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dro());
		defaultInterpolatedStringHandler.AppendFormatted(resetUtc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drP());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drp());
		string value;
		if (delayMs <= 0)
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(38, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drQ());
			defaultInterpolatedStringHandler2.AppendFormatted(delayMs);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drq());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		Task.Run(async delegate
		{
			try
			{
				if (delayMs > 0)
				{
					await Task.Delay(delayMs).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (!_disposed)
				{
					RequestSync();
				}
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giV(), ex);
			}
		});
	}

	internal static int RecoveryDelayMs(DateTime resetEndUtc, DateTime nowUtc)
	{
		return (int)Math.Clamp((resetEndUtc.AddMilliseconds(10000.0) - nowUtc).TotalMilliseconds, 0.0, 10000.0);
	}

	public void NoteResume(string source)
	{
		if (_disposed)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				lock (_gate)
				{
					if (_disposed)
					{
						return;
					}
					_vramOcAppliedKhz = 0;
					_liveBook.ForgetVramForRun();
				}
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdw() + source + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdX());
				RequestSync();
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdx());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		});
	}

	public void SetBenchmarkMode(string? mode)
	{
		lock (_gate)
		{
			string benchmarkMode = _benchmarkMode;
			if (benchmarkMode == null && mode != null)
			{
				GpuLiveJournal.NoteRun(start: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBY());
			}
			_benchmarkMode = mode;
			try
			{
				SyncNowLocked();
			}
			finally
			{
				if (benchmarkMode != null && mode == null)
				{
					GpuLiveJournal.NoteRun(start: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBY());
				}
			}
		}
	}

	public bool LiftGpuTuneForCalibration()
	{
		lock (_gate)
		{
			if (_disposed || !_gpuStartupRecoveryReady)
			{
				return false;
			}
			NvidiaCalibrationRecovery.Current.TryRestorePending();
			if (NvidiaCalibrationRecovery.Current.BlocksMutations)
			{
				return false;
			}
			_fanScanTune = false;
			bool num = TryRestoreGpuOwnedState();
			if (num)
			{
				_gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drR());
			}
			if (num)
			{
				ReconcileVramOc(want: false);
			}
			return num && !_vramRestorePending;
		}
	}

	public bool CanStartGpuMemoryCalibration()
	{
		lock (_gate)
		{
			if (!CanStartGpuCalibration())
			{
				return false;
			}
			if (GpuInfo.Primary == GpuVendor.Nvidia && !LiftGpuTuneForCalibration())
			{
				return false;
			}
			ReconcileVramOc(want: false);
			return !_vramRestorePending && _vramOcAppliedKhz == 0;
		}
	}

	public bool CanStartGpuCalibration()
	{
		lock (_gate)
		{
			if (_disposed || !_gpuStartupRecoveryReady)
			{
				return false;
			}
			NvidiaCalibrationRecovery.Current.TryRestorePending();
			if (NvidiaCalibrationRecovery.Current.BlocksMutations)
			{
				return false;
			}
			if (Recovery.Pending)
			{
				TryRestoreGpuOwnedState();
			}
			if (_vramRestorePending || (!_vramDebtAnswered && _vramOcAppliedKhz == 0))
			{
				ReconcileVramOc(want: false);
			}
			return !Recovery.Pending && !_vramRestorePending;
		}
	}

	public bool ClearGpuTuneFromCard()
	{
		lock (_gate)
		{
			if (_disposed || !_gpuStartupRecoveryReady)
			{
				return false;
			}
			NvidiaCalibrationRecovery.Current.TryRestorePending();
			if (NvidiaCalibrationRecovery.Current.BlocksMutations)
			{
				return false;
			}
			return TryRestoreGpuOwnedState();
		}
	}

	public void OnGpuProfileChanged(bool forceToCard = false)
	{
		if (_disposed)
		{
			return;
		}
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			if (forceToCard)
			{
				_uiTunePin = true;
			}
			if (!_prevInGame && !ScopeIsAlways && !_uiTunePin)
			{
				return;
			}
			RestoreGpuClock();
			RestoreGpuPower();
			if (!Recovery.Pending && !HasOwnedGpuState(_state))
			{
				bool flag = false;
				string text = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()).ToLowerInvariant();
				int gpuTuneOffsetKhz = _settings.Settings.GpuTuneOffsetKhz;
				bool? fanScanTune = _fanScanTune;
				GamingStateDto gamingState = _gameTracker.GamingState;
				if (FanScanHoldNow(fanScanTune, gamingState != null && gamingState.Enabled == 1, ModeCarriesUndervolt(text)) != false && GpuTuneApplicable(text, gpuTuneOffsetKhz))
				{
					ApplyGpuTune(text, gpuTuneOffsetKhz);
					_gpuTuneAppliedKey = ((_state.GpuClockApplied && !Recovery.Pending) ? GpuTuneDesiredKey(text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					_gpuTuneSeatUnsure = Recovery.Pending || flag;
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drr() + text);
				}
			}
		}
	}

	public void ClearGpuTunePin()
	{
		lock (_gate)
		{
			_uiTunePin = false;
		}
	}

	private bool LevelAllowsPowerRaise()
	{
		return GpuTuneService.EffectiveLevel(_settings.Settings.GpuTuneLevel, _settings.Settings.GpuTuneRecipeMaxLevel) > 1;
	}

	private bool IdentityHeld()
	{
		AgentSettings settings = _settings.Settings;
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		GpuTuneService.CalibJudgement calibJudgement = GpuTuneService.JudgeStored(settings);
		bool num = IdentityHeldCore(currentIdentity.Held, calibJudgement.Verdict, settings.GpuTuneHwSignature.Length > 0 || settings.GpuTuneMemOffsetKhz > 0);
		ref bool identityHoldSaid = ref _identityHoldSaid;
		bool held = num;
		string line;
		if (!currentIdentity.Held)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drS());
			defaultInterpolatedStringHandler.AppendFormatted(calibJudgement.Why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIJ());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneHwSignature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFI());
			defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Signature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			line = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(92, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drs());
			defaultInterpolatedStringHandler2.AppendFormatted(currentIdentity.Why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drT());
			defaultInterpolatedStringHandler2.AppendFormatted(currentIdentity.Signature);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drt());
			line = defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drU();
		}
		IdentityHeldNote(ref identityHoldSaid, held, line);
		return num;
	}

	internal static bool IdentityHeldCore(bool pending, GpuTuneService.CalibValidity storedVerdict, bool somethingStored)
	{
		if (!pending)
		{
			if (somethingStored)
			{
				return storedVerdict == GpuTuneService.CalibValidity.Unknown;
			}
			return false;
		}
		return true;
	}

	internal static void IdentityHeldNote(ref bool said, bool held, string line)
	{
		if (!(!held | said))
		{
			said = true;
			LogService.Warn(line);
		}
	}

	internal static bool GpuTuneApplicableCore(bool suite, bool identityHeld, bool recipeKill, string mode, bool isAmd, bool amdAvailable, bool hasNvidia, int offsetKhz, int effLockMhz, int effCapPcm, int amdUvMv)
	{
		bool flag = suite && !identityHeld && !recipeKill;
		if (flag)
		{
			flag = ((mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir() || mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() || mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()) ? true : false);
		}
		if (flag)
		{
			if (!isAmd)
			{
				if (hasNvidia)
				{
					if (offsetKhz <= 0 && effLockMhz <= 0)
					{
						return effCapPcm > 0;
					}
					return true;
				}
				return false;
			}
			if (amdAvailable)
			{
				if (offsetKhz <= 0)
				{
					return amdUvMv < 0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private bool GpuTuneApplicable(string tuneMode, int tuneOffset)
	{
		if (!GpuSuiteEnabled)
		{
			return false;
		}
		if (IdentityHeld())
		{
			return false;
		}
		if (_settings.Settings.GpuTuneRecipeDisabled)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dru());
			return false;
		}
		if (!(tuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()) && !(tuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()) && !(tuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()))
		{
			return false;
		}
		AgentSettings settings = _settings.Settings;
		bool flag = GpuInfo.Primary == GpuVendor.Amd;
		return GpuTuneApplicableCore(suite: true, identityHeld: false, recipeKill: false, tuneMode, flag, flag && AmdGpuService.Available, GpuInfo.HasNvidia, tuneOffset, settings.GpuTuneEffLockMhz, settings.GpuTuneEffCapPcm, settings.GpuTuneAmdUvDeltaMv);
	}

	private void OnSessionStarted(bool? fanScanHold)
	{
		if (_settings.Settings.HwOptRamTrim)
		{
			Task.Run(() => RunRamRelease(manual: false));
		}
		else if (_settings.Settings.HwOptRamPurge)
		{
			Task.Run(delegate
			{
				bool flag = false;
				try
				{
					flag = _helper.PurgeStandbyAsync().GetAwaiter().GetResult();
				}
				catch
				{
				}
				if (!flag)
				{
					flag = TryPurgeStandbyDirect();
				}
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUo() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUP()));
			});
		}
		string text = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()).ToLowerInvariant();
		int gpuTuneOffsetKhz = _settings.Settings.GpuTuneOffsetKhz;
		if (GpuTuneApplicable(text, gpuTuneOffsetKhz))
		{
			if (fanScanHold != false)
			{
				ApplyGpuTune(text, gpuTuneOffsetKhz);
			}
		}
		else if (!IdentityHeld() && _settings.Settings.HwOptGpuPowerMax && _state.PrevGpuPowerPcm == 0 && (GpuInfo.HasNvidia || AmdGpuService.Available) && LevelAllowsPowerRaise())
		{
			ApplyGpuPowerMax();
		}
		if (_settings.Settings.HwOptStopServices)
		{
			List<string> list = null;
			try
			{
				list = _helper.StopServicesAsync(GamingStopServices).GetAwaiter().GetResult();
			}
			catch
			{
			}
			if (list == null)
			{
				list = TryStopServicesDirect();
			}
			if (list != null && list.Count > 0)
			{
				_state.StoppedServices = list;
				PersistOrCleanupState();
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drV() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list));
			}
			else
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drv());
			}
		}
	}

	private void ApplyGpuPowerMax()
	{
		if (!GpuMutationAllowed())
		{
			return;
		}
		if (GpuInfo.Primary == GpuVendor.Amd)
		{
			AmdGpuService.Range range = AmdGpuService.RangeOf(9);
			if ((object)range == null)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drW());
				return;
			}
			int? num = AmdGpuService.CurrentOf(9);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault >= range.Max)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drX());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else if (LeverIo.AmdSetPowerPct(range.Max))
				{
					_state.PrevGpuPowerPcm = (100 + valueOrDefault) * 1000;
					PersistOrCleanupState();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(46, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drx());
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drY());
					defaultInterpolatedStringHandler2.AppendFormatted(range.Max);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dry());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(60, 2);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drZ());
					defaultInterpolatedStringHandler3.AppendFormatted(range.Max);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drz());
					defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
				}
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drw());
			}
		}
		else
		{
			(bool, int, int, int, int) result = _helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			if (result.Item1 && result.Item2 > 0 && result.Item5 > result.Item2)
			{
				SetOwnedPowerCap(result.Item5, result.Item2);
			}
		}
	}

	internal static (string Profile, string Detail) LiveMarker(string tuneProfile, string tuneDetail, int vramKhz, string gpu)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
		defaultInterpolatedStringHandler.AppendFormatted(vramKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (tuneProfile.Length > 0)
		{
			if (vramKhz <= 0)
			{
				return (Profile: tuneProfile, Detail: tuneDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSA() + gpu);
			}
			string item = tuneProfile + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnI();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 3);
			defaultInterpolatedStringHandler.AppendFormatted(tuneDetail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSa());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSA());
			defaultInterpolatedStringHandler.AppendFormatted(gpu);
			return (Profile: item, Detail: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (vramKhz <= 0)
		{
			return (Profile: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		return (Profile: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx(), Detail: text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSA() + gpu);
	}

	private void OnBookState(string tune, int vramKhz)
	{
		AgentSettings settings = _settings.Settings;
		int level = ((tune.Length > 0) ? GpuTuneService.EffectiveLevel(settings.GpuTuneLevel, settings.GpuTuneRecipeMaxLevel) : 0);
		string cardKey = GpuTuneService.CardKey;
		string vendor = GpuTuneService.TunedVendorNow();
		Volatile.Write(ref _liveSnap, new LiveSnap(tune, level, vramKhz, cardKey));
		GpuLiveJournal.NoteLive(tune, level, vramKhz, cardKey, vendor);
		if (tune.Length == 0 && vramKhz == 0)
		{
			_lastLiveEndUtc = DateTime.UtcNow;
			_witness?.Kick();
		}
	}

	private bool ShouldWitnessRead()
	{
		if (RuntimeStatus.TuneRunning || _disposed)
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (!_liveBook.AnyLive && !(utcNow - _lastLiveEndUtc < DriverResetWitness.Grace))
		{
			return utcNow - _lastGameEndUtc < DriverResetWitness.Grace;
		}
		return true;
	}

	private void WriteLiveMarker((string Profile, string Detail)? marker)
	{
		if (marker.HasValue)
		{
			(string, string) valueOrDefault = marker.GetValueOrDefault();
			if (valueOrDefault.Item1.Length > 0)
			{
				GpuTuneService.MarkProfileLive(_settings, valueOrDefault.Item1, valueOrDefault.Item2);
			}
			else
			{
				GpuTuneService.MarkProfileCleared(_settings);
			}
			SyncCanary();
		}
	}

	private void ApplyGpuTune(string mode, int offsetKhz)
	{
		if (!GpuMutationAllowed())
		{
			return;
		}
		_tuneSeatedByApply = false;
		try
		{
			ApplyGpuTuneWrites(mode, offsetKhz);
		}
		finally
		{
			LiveMarkerBook liveBook = _liveBook;
			bool tuneSeatedByApply = _tuneSeatedByApply;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSB());
			defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSb());
			defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneCalibLevel);
			WriteLiveMarker(liveBook.AfterTuneApply(tuneSeatedByApply, mode, defaultInterpolatedStringHandler.ToStringAndClear(), GpuInfo.PrimarySignature));
		}
	}

	private void ApplyGpuTuneWrites(string mode, int offsetKhz)
	{
		string gpuTuneHwSignature = _settings.Settings.GpuTuneHwSignature;
		GpuTuneService.CalibJudgement calibJudgement = GpuTuneService.JudgeStored(_settings.Settings);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		switch (calibJudgement.Verdict)
		{
		case GpuTuneService.CalibValidity.Unknown:
			IdentityHeld();
			return;
		case GpuTuneService.CalibValidity.Expired:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(118, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSC());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTuneHwSignature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSc());
			defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.CurrentHwSignature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
			defaultInterpolatedStringHandler.AppendFormatted(calibJudgement.Why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSD());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			try
			{
				ClearGpuTuneFromCard();
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSd() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSE());
			}
			GpuTuneService.ExpireCalibration(_settings, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSe(), calibJudgement.Why);
			return;
		case GpuTuneService.CalibValidity.RescanSuggested:
			if (_sigNoteLogged != gpuTuneHwSignature)
			{
				_sigNoteLogged = gpuTuneHwSignature;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSF());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKK());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneHwSignature);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
				defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.CurrentHwSignature);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSf());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSG());
			}
			break;
		}
		if (GpuInfo.Primary == GpuVendor.Amd)
		{
			ApplyGpuTuneAmd(mode, offsetKhz);
			return;
		}
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
		{
			AgentSettings settings = _settings.Settings;
			if (settings.GpuTuneMaxCoolLockMhz > 0 && settings.GpuTuneMaxCoolOffsetKhz > 0)
			{
				bool flag = false;
				try
				{
					flag = NvLock(settings.GpuTuneMaxCoolLockMhz);
					if (flag)
					{
						flag = SetOwnedCoreOffset(settings.GpuTuneMaxCoolOffsetKhz);
						if (!flag)
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSg());
						}
					}
				}
				catch
				{
				}
				if (flag)
				{
					_state.GpuClockApplied = true;
					_tuneSeatedByApply = true;
					PersistOrCleanupState();
					(int, int) lastLockRange = _helper.LastLockRange;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSH());
					defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMaxCoolOffsetKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSh());
					defaultInterpolatedStringHandler.AppendFormatted(lastLockRange.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
					defaultInterpolatedStringHandler.AppendFormatted(lastLockRange.Item2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSI());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					return;
				}
				if (!TryRestoreGpuOwnedState())
				{
					return;
				}
			}
			if (Recovery.Pending)
			{
				return;
			}
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSi();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSJ());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMaxCoolLockMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSj());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMaxCoolOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyz());
			LogService.Warn(text + defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSK());
			mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
		}
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && _settings.Settings.GpuTuneEffLockMhz > 0)
		{
			int num = ((_settings.Settings.GpuTuneEffOffsetKhz > 0) ? _settings.Settings.GpuTuneEffOffsetKhz : offsetKhz);
			bool flag2 = false;
			try
			{
				flag2 = NvLock(_settings.Settings.GpuTuneEffLockMhz);
				if (flag2)
				{
					flag2 = SetOwnedCoreOffset(num);
				}
			}
			catch
			{
			}
			if (flag2)
			{
				_state.GpuClockApplied = true;
				_tuneSeatedByApply = true;
				PersistOrCleanupState();
				(int, int) lastLockRange2 = _helper.LastLockRange;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSH());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSh());
				defaultInterpolatedStringHandler.AppendFormatted(lastLockRange2.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				defaultInterpolatedStringHandler.AppendFormatted(lastLockRange2.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSk());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			if (!TryRestoreGpuOwnedState())
			{
				return;
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSL());
		}
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && _settings.Settings.GpuTuneEffOffsetKhz > 0)
		{
			int num2 = offsetKhz;
			int gpuTuneEffOffsetKhz = _settings.Settings.GpuTuneEffOffsetKhz;
			offsetKhz = ((num2 > 0) ? Math.Min(gpuTuneEffOffsetKhz, num2) : gpuTuneEffOffsetKhz);
			if (offsetKhz != gpuTuneEffOffsetKhz)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSl());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneEffOffsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSM());
				defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSm());
			}
		}
		bool flag3 = false;
		try
		{
			flag3 = SetOwnedCoreOffset(offsetKhz);
		}
		catch
		{
		}
		if (!flag3)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSN());
			return;
		}
		_state.GpuClockApplied = true;
		_tuneSeatedByApply = true;
		PersistOrCleanupState();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSH());
		defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
		defaultInterpolatedStringHandler.AppendFormatted(mode);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO())
		{
			bool flag4 = false;
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			try
			{
				(flag4, result, result2, result3, _) = _helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			}
			catch
			{
			}
			string[] array = (flag4 ? null : WorkerRunner.Run(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkw(), 15000)?.Split(' '));
			if ((!flag4 && (array == null || array.Length < 4 || !int.TryParse(array[0], out result) || !int.TryParse(array[1], out result2) || !int.TryParse(array[2], out result3))) || result3 <= 0)
			{
				return;
			}
			int num3 = result;
			int val = result2;
			int num4 = result3;
			int gpuTuneEffCapPcm = _settings.Settings.GpuTuneEffCapPcm;
			int num5 = Math.Max(val, (gpuTuneEffCapPcm > 0) ? Math.Min(gpuTuneEffCapPcm, num4) : (num4 * 88 / 100));
			if (num5 < num3 && _state.PrevGpuPowerPcm == 0)
			{
				bool flag5 = false;
				try
				{
					flag5 = SetOwnedPowerCap(num5, num3);
				}
				catch
				{
				}
				if (flag5)
				{
					_state.PrevGpuPowerPcm = num3;
					PersistOrCleanupState();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSn());
					defaultInterpolatedStringHandler.AppendFormatted((double)num3 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bGn());
					defaultInterpolatedStringHandler.AppendFormatted((double)num5 / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		else if ((mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir() || _settings.Settings.HwOptGpuPowerMax) && _state.PrevGpuPowerPcm == 0 && LevelAllowsPowerRaise())
		{
			ApplyGpuPowerMax();
		}
	}

	private void ApplyGpuTuneAmd(string mode, int offsetKhz)
	{
		AgentSettings s = _settings.Settings;
		if (AmdStoredPerfResultIsStale(s.GpuTunePerfPlPct, AmdGpuService.IsOverdriveN))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSO());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTunePerfPlPct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSo());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSP());
			AgentSettingsProjection.ClearStalePerfMeasurement(s);
			_settings.Save();
		}
		int gpuTuneAmdUvDeltaMv = s.GpuTuneAmdUvDeltaMv;
		bool gpuTuneAmdUvBoughtClock = s.GpuTuneAmdUvBoughtClock;
		int num = AmdMaxCoolUvToApply(s.GpuTuneAmdMaxCoolFactoryVolt, gpuTuneAmdUvDeltaMv);
		int num2 = ((s.GpuTuneAmdCoolUvMv < 0) ? s.GpuTuneAmdCoolUvMv : ((!gpuTuneAmdUvBoughtClock) ? gpuTuneAmdUvDeltaMv : 0));
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg() && GpuTuneService.AmdMaxCoolBlocked(s))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSp());
			mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
		}
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
		{
			if (s.GpuTuneAmdMaxCoolDeltaMhz < 0 && (num >= 0 || AmdWriteVolt(num)) && GpuMutationAllowed() && LeverIo.AmdSetCoreClockDeltaMhz(s.GpuTuneAmdMaxCoolDeltaMhz))
			{
				_state.GpuClockApplied = true;
				_tuneSeatedByApply = true;
				_amdWroteCoreClock = true;
				_state.AmdWroteCoreClock = true;
				PersistOrCleanupState();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSQ());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneAmdMaxCoolDeltaMhz);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				string value;
				if (num >= 0)
				{
					value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSq();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(12, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSR());
					defaultInterpolatedStringHandler3.AppendFormatted(num);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
					value = defaultInterpolatedStringHandler3.ToStringAndClear();
				}
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSr());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				return;
			}
			AmdUndoStrandedVolt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSS());
			mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
		}
		if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO())
		{
			if (gpuTuneAmdUvDeltaMv < 0 && !gpuTuneAmdUvBoughtClock && AmdWriteVolt(gpuTuneAmdUvDeltaMv, UvMemory.Sweep))
			{
				_state.GpuClockApplied = true;
				_tuneSeatedByApply = true;
				PersistOrCleanupState();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(62, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSs());
				defaultInterpolatedStringHandler4.AppendFormatted(gpuTuneAmdUvDeltaMv);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dST());
				LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
			}
			else if (s.GpuTuneAmdCoolDeltaMhz < 0 && (num2 >= 0 || AmdWriteVolt(num2)) && GpuMutationAllowed() && LeverIo.AmdSetCoreClockDeltaMhz(s.GpuTuneAmdCoolDeltaMhz))
			{
				_state.GpuClockApplied = true;
				_tuneSeatedByApply = true;
				_amdWroteCoreClock = true;
				_state.AmdWroteCoreClock = true;
				PersistOrCleanupState();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(38, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSQ());
				defaultInterpolatedStringHandler5.AppendFormatted(s.GpuTuneAmdCoolDeltaMhz);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				string text = defaultInterpolatedStringHandler5.ToStringAndClear();
				string text2;
				if (num2 >= 0)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSt();
				}
				else
				{
					defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(29, 1);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSR());
					defaultInterpolatedStringHandler5.AppendFormatted(num2);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSU());
					text2 = defaultInterpolatedStringHandler5.ToStringAndClear();
				}
				LogService.Info(text + text2);
			}
			else if (s.GpuTuneAmdCoolPowerPct < 0 && (num2 >= 0 || AmdWriteVolt(num2, UvMemory.PowerPin)) && AmdWriteCoolPower(s.GpuTuneAmdCoolPowerPct, () => LeverIo.AmdSetPowerPct(s.GpuTuneAmdCoolPowerPct)))
			{
				_state.GpuClockApplied = true;
				_tuneSeatedByApply = true;
				PersistOrCleanupState();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(41, 1);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSu());
				defaultInterpolatedStringHandler6.AppendFormatted(s.GpuTuneAmdCoolPowerPct);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				string text3 = defaultInterpolatedStringHandler6.ToStringAndClear();
				string text4;
				if (num2 >= 0)
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSV();
				}
				else
				{
					defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(40, 1);
					defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSR());
					defaultInterpolatedStringHandler6.AppendFormatted(num2);
					defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSv());
					text4 = defaultInterpolatedStringHandler6.ToStringAndClear();
				}
				LogService.Info(text3 + text4);
			}
			else
			{
				AmdUndoStrandedVolt(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSW());
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSw());
			}
			return;
		}
		bool flag = _settings.Settings.GpuTuneAmdPerfWithUv && gpuTuneAmdUvDeltaMv < 0;
		if ((object)AmdGpuService.RangeOf(0) == null || (offsetKhz <= 0 && !flag))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSX());
			return;
		}
		if (flag && !AmdWriteVolt(gpuTuneAmdUvDeltaMv))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSx());
			defaultInterpolatedStringHandler7.AppendFormatted(gpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSY());
			defaultInterpolatedStringHandler7.AppendFormatted(AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			LogService.Warn(defaultInterpolatedStringHandler7.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSy());
			flag = false;
		}
		AmdPerfPowerCap perfPowerCap = AmdPerfPowerCapDecision(s.GpuTunePerfPlPct, LevelAllowsPowerRaise(), AmdGpuService.IsOverdriveN);
		bool wantPowerMax = perfPowerCap == AmdPerfPowerCap.Raise;
		if (offsetKhz <= 0 || (GpuMutationAllowed() && LeverIo.AmdSetCoreClockDeltaMhz(offsetKhz / 1000)))
		{
			_state.GpuClockApplied = true;
			if (offsetKhz > 0 || flag)
			{
				_tuneSeatedByApply = true;
			}
			if (offsetKhz > 0)
			{
				_amdWroteCoreClock = true;
				_state.AmdWroteCoreClock = true;
			}
			PersistOrCleanupState();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(53, 2);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSZ());
			string value2;
			if (!flag)
			{
				value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhy());
				defaultInterpolatedStringHandler9.AppendFormatted(gpuTuneAmdUvDeltaMv);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dSz());
				value2 = defaultInterpolatedStringHandler9.ToStringAndClear();
			}
			defaultInterpolatedStringHandler8.AppendFormatted(value2);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmR());
			defaultInterpolatedStringHandler8.AppendFormatted(offsetKhz / 1000);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsA());
			LogService.Info(defaultInterpolatedStringHandler8.ToStringAndClear());
			ApplyPerfPowerCap();
		}
		else if (flag)
		{
			_state.GpuClockApplied = true;
			_tuneSeatedByApply = true;
			PersistOrCleanupState();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler10 = new DefaultInterpolatedStringHandler(50, 1);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsa());
			defaultInterpolatedStringHandler10.AppendFormatted(offsetKhz / 1000);
			defaultInterpolatedStringHandler10.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsB());
			LogService.Warn(defaultInterpolatedStringHandler10.ToStringAndClear());
			ApplyPerfPowerCap();
		}
		void ApplyPerfPowerCap()
		{
			if (perfPowerCap == AmdPerfPowerCap.StoredCapNotRaisedOnOverdriveN)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler11 = new DefaultInterpolatedStringHandler(86, 1);
				defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdY());
				defaultInterpolatedStringHandler11.AppendFormatted(s.GpuTunePerfPlPct);
				defaultInterpolatedStringHandler11.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdy());
				LogService.Info(defaultInterpolatedStringHandler11.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdZ());
			}
			else if (!wantPowerMax)
			{
				LogService.Info(AmdGpuService.IsOverdriveN ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdz());
			}
			else if (_state.PrevGpuPowerPcm == 0)
			{
				ApplyGpuPowerMax();
			}
		}
	}

	private bool AmdWriteCoolPower(int pct, Func<bool> write)
	{
		if (!GpuMutationAllowed())
		{
			return false;
		}
		int? num = AmdGpuService.CurrentOf(9);
		int? notedRaw = AmdLeverLedger.Noted(9);
		if (!write())
		{
			return false;
		}
		var (num2, flag) = AmdCoolPowerRestorePlan(num, pct, notedRaw, _state.PrevGpuPowerPcm, AmdGpuService.IsOverdriveN, AmdGpuService.OdnPowerStockKnown, GpuTuneService.AmdPowerValuesWeWrite(_settings.Settings, AmdGpuService.RangeOf(9)?.Max, AmdGpuService.MinDelta(9), GpuTuneService.AmdCoolLadderMayBeStranded(_settings.Settings.GpuTuneInProgress, _settings.Settings.GpuTuneInProgressMem)));
		if (num2 != _state.PrevGpuPowerPcm)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(106, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsb());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsC());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_state.PrevGpuPowerPcm = num2;
		if (flag)
		{
			_amdWrotePower = true;
			_state.AmdWrotePower = true;
		}
		return true;
	}

	internal static (int PrevPcm, bool ResetAtExit) AmdCoolPowerRestorePlan(int? curPct, int coolPct, int? notedRaw, int savedPrevPcm, bool isOverdriveN, bool odnPowerStockKnown, int[] ourPowerValues)
	{
		if (savedPrevPcm != 0)
		{
			return (PrevPcm: savedPrevPcm, ResetAtExit: false);
		}
		if (curPct.HasValue)
		{
			int valueOrDefault = curPct.GetValueOrDefault();
			int? num = GpuTuneService.AmdPowerLedgerProof(notedRaw, isOverdriveN, (IReadOnlyCollection<int>)(object)ourPowerValues);
			if (valueOrDefault == 0 || valueOrDefault == coolPct || valueOrDefault == num)
			{
				return (PrevPcm: 0, ResetAtExit: true);
			}
			return (PrevPcm: (100 + valueOrDefault) * 1000, ResetAtExit: false);
		}
		return (PrevPcm: 0, ResetAtExit: !isOverdriveN || odnPowerStockKnown);
	}

	internal static AmdPerfPowerCap AmdPerfPowerCapDecision(int perfPlPct, bool levelAllowsRaise, bool isOverdriveN)
	{
		if (perfPlPct <= 0 || !levelAllowsRaise)
		{
			return AmdPerfPowerCap.Stock;
		}
		if (!isOverdriveN)
		{
			return AmdPerfPowerCap.Raise;
		}
		return AmdPerfPowerCap.StoredCapNotRaisedOnOverdriveN;
	}

	internal static int AmdMaxCoolUvToApply(bool factoryVolt, int uvMv)
	{
		if (!factoryVolt)
		{
			return uvMv;
		}
		return 0;
	}

	internal static bool AmdStoredPerfResultIsStale(int perfPlPct, bool isOverdriveN)
	{
		if (isOverdriveN)
		{
			return perfPlPct > 0;
		}
		return false;
	}

	private static bool AmdRestoreVerified(bool wroteCoreClock)
	{
		try
		{
			bool flag = false;
			int[] array = (wroteCoreClock ? new int[2] { 0, 37 } : new int[1] { 37 });
			foreach (int id in array)
			{
				AmdGpuService.Range range = AmdGpuService.RangeOf(id);
				if ((object)range != null)
				{
					int? num = AmdGpuService.CurrentOf(id);
					if (!num.HasValue)
					{
						return false;
					}
					if (Math.Abs(num.GetValueOrDefault() - range.Default) > Math.Max(2, AmdGpuService.StepOf(id)))
					{
						return false;
					}
					flag = true;
				}
			}
			return flag || AmdGpuService.Available;
		}
		catch
		{
			return false;
		}
	}

	private void RestoreGpuClock()
	{
		TryRestoreGpuOwnedState();
	}

	private bool RecoveryIdentityMatches()
	{
		return Recovery.Matches(GpuInfo.FreshPrimaryPciIdForRecovery(), GpuTuneService.TunedVendorNow(), GpuInfo.CurrentIdentity.Known);
	}

	private bool GpuRecoveryTargetUnique(string vendor)
	{
		if (vendor != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO())
		{
			return true;
		}
		GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
		if (gpuRecoveryClockResult.HasResponse)
		{
			return gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() == 1;
		}
		return false;
	}

	private bool GpuMutationAllowed()
	{
		if (_disposed || !_gpuStartupRecoveryReady || Recovery.Pending || _vramRestorePending || NvidiaCalibrationRecovery.Current.BlocksMutations)
		{
			return false;
		}
		if (AmdIoSession.IsQuarantined)
		{
			NoteGpuMutationUnknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsc());
			return false;
		}
		string cardKey = GpuTuneService.CardKey;
		string text = GpuTuneService.TunedVendorNow().ToLowerInvariant();
		if (Recovery.Matches(cardKey, text, GpuInfo.CurrentIdentity.Known) && RecoveryIdentityMatches())
		{
			return GpuRecoveryTargetUnique(text);
		}
		if (HasOwnedGpuState(_state))
		{
			Recovery.Begin();
			PersistOrCleanupState();
			return false;
		}
		bool flag = !GpuInfo.CurrentIdentity.Known || !GpuRecoveryState.CardKeyValid(cardKey);
		if (!flag)
		{
			flag = (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx())) || 1 == 0;
		}
		if (flag)
		{
			return false;
		}
		if (!string.Equals(cardKey, GpuInfo.FreshPrimaryPciIdForRecovery(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!GpuRecoveryTargetUnique(text))
		{
			return false;
		}
		Recovery.CardKey = cardKey;
		Recovery.Vendor = text;
		return true;
	}

	private void NoteGpuMutationUnknown(string evidence)
	{
		Recovery.Begin();
		Recovery.OutcomeUnknown = true;
		Recovery.Failed(DateTime.UtcNow);
		_gpuTuneSeatUnsure = true;
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsD() + evidence);
		PersistOrCleanupState();
	}

	private bool SetOwnedPowerCap(int target, int previous)
	{
		if (!GpuMutationAllowed() || previous <= 0)
		{
			return false;
		}
		int prevGpuPowerPcm = _state.PrevGpuPowerPcm;
		if (prevGpuPowerPcm == 0)
		{
			_state.PrevGpuPowerPcm = previous;
		}
		Recovery.AttemptedPowerCapPcm = target;
		if (!SaveStateFile())
		{
			_state.PrevGpuPowerPcm = prevGpuPowerPcm;
			Recovery.AttemptedPowerCapPcm = null;
			return false;
		}
		GpuRecoveryMutationResult gpuRecoveryMutationResult = LeverIo.RestorePowerCapForRecovery(_helper, target);
		if (gpuRecoveryMutationResult.Ok)
		{
			Recovery.PowerCapPcm = target;
			Recovery.AttemptedPowerCapPcm = null;
		}
		else if (gpuRecoveryMutationResult.Rejected)
		{
			_state.PrevGpuPowerPcm = prevGpuPowerPcm;
			Recovery.AttemptedPowerCapPcm = null;
		}
		if (gpuRecoveryMutationResult.OutcomeUnknown)
		{
			NoteGpuMutationUnknown(gpuRecoveryMutationResult.Evidence);
		}
		PersistOrCleanupState();
		return gpuRecoveryMutationResult.Ok;
	}

	private bool SetOwnedCoreOffset(int khz)
	{
		if (!GpuMutationAllowed() || _disposed)
		{
			return false;
		}
		bool gpuClockApplied = _state.GpuClockApplied;
		int? attemptedCoreOffsetKhz = Recovery.AttemptedCoreOffsetKhz;
		bool flag = gpuClockApplied && Recovery.CoreOffsetKhz == khz && !Recovery.AttemptedCoreOffsetKhz.HasValue;
		_state.GpuClockApplied = true;
		if (!flag)
		{
			Recovery.AttemptedCoreOffsetKhz = khz;
		}
		if (!flag && !SaveStateFile())
		{
			_state.GpuClockApplied = gpuClockApplied;
			Recovery.AttemptedCoreOffsetKhz = attemptedCoreOffsetKhz;
			return false;
		}
		bool flag2 = RecoveryIdentityMatches();
		if (_disposed || !flag2)
		{
			_state.GpuClockApplied = gpuClockApplied;
			Recovery.AttemptedCoreOffsetKhz = attemptedCoreOffsetKhz;
			if (!flag && !SaveStateFile())
			{
				NoteGpuMutationUnknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsd());
			}
			else if (!flag2 && HasOwnedGpuState(_state))
			{
				NoteGpuMutationUnknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsE());
			}
			return false;
		}
		GpuRecoveryMutationResult gpuRecoveryMutationResult = LeverIo.SetCoreOffsetForRecovery(_helper, khz);
		if (gpuRecoveryMutationResult.Ok && !gpuRecoveryMutationResult.OutcomeUnknown)
		{
			try
			{
				GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
				bool flag3 = RecoveryIdentityMatches();
				if (_disposed || !flag3 || !gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)gpuRecoveryClockResult.DeltaKhz - (long)khz) > 1000)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dse());
					defaultInterpolatedStringHandler.AppendFormatted(khz);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsF());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsf());
					defaultInterpolatedStringHandler.AppendFormatted((gpuRecoveryClockResult.HasResponse && gpuRecoveryClockResult.Ok) ? gpuRecoveryClockResult.DeltaKhz.ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsF());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsG());
					defaultInterpolatedStringHandler.AppendFormatted(gpuRecoveryClockResult.PhysicalGpuCount?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(gpuRecoveryClockResult.Evidence);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					NoteGpuMutationUnknown(defaultInterpolatedStringHandler.ToStringAndClear());
					return false;
				}
			}
			catch (Exception ex)
			{
				NoteGpuMutationUnknown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsg() + ex.GetType().Name);
				return false;
			}
			Recovery.CoreOffsetKhz = khz;
			Recovery.AttemptedCoreOffsetKhz = null;
		}
		else if (gpuRecoveryMutationResult.Rejected)
		{
			_state.GpuClockApplied = gpuClockApplied;
			Recovery.AttemptedCoreOffsetKhz = attemptedCoreOffsetKhz;
		}
		if (gpuRecoveryMutationResult.OutcomeUnknown)
		{
			NoteGpuMutationUnknown(gpuRecoveryMutationResult.Evidence);
		}
		if (!flag || gpuRecoveryMutationResult.OutcomeUnknown)
		{
			PersistOrCleanupState();
		}
		if (gpuRecoveryMutationResult.Ok)
		{
			return !gpuRecoveryMutationResult.OutcomeUnknown;
		}
		return false;
	}

	private bool TryRestoreGpuOwnedState()
	{
		if (AmdIoSession.IsQuarantined)
		{
			Recovery.Begin();
			if (!Recovery.Due(DateTime.UtcNow) || !AmdIoSession.TryRestorePending())
			{
				if (Recovery.Due(DateTime.UtcNow))
				{
					Recovery.Failed(DateTime.UtcNow);
				}
				PersistOrCleanupState();
				return false;
			}
		}
		if (!HasOwnedGpuState(_state))
		{
			Recovery.Settled();
			PersistOrCleanupState();
			return true;
		}
		Recovery.Begin();
		if (!Recovery.Due(DateTime.UtcNow) || _settings.Settings.GpuTuneInProgress)
		{
			return false;
		}
		if (!RecoveryIdentityMatches())
		{
			if (TrySettleLegacyAmdRecovery())
			{
				return true;
			}
			Recovery.Failed(DateTime.UtcNow);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsH());
			PersistOrCleanupState();
			return false;
		}
		try
		{
			if (Recovery.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx())
			{
				RestoreOwnedAmdLevers();
			}
			else
			{
				RestoreOwnedNvidiaLevers();
			}
		}
		catch (Exception ex)
		{
			Recovery.OutcomeUnknown = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsh() + ex.GetType().Name);
		}
		bool num = !HasOwnedGpuState(_state);
		if (num)
		{
			Recovery.Settled();
			_gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_gpuTuneSeatUnsure = false;
			WriteLiveMarker(_liveBook.AtTuneRemoval(MarkerOnDisk, GpuInfo.PrimarySignature));
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsI());
		}
		else
		{
			Recovery.Failed(DateTime.UtcNow);
			_gpuTuneSeatUnsure = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsi());
		}
		PersistOrCleanupState();
		return num;
	}

	private bool ArchiveLegacyGpuRecovery(AmdLegacyRecoveryProof proof)
	{
		return LegacyGpuRecoveryArchive.TrySave(_stateFile, JsonSerializer.Serialize(_state), proof);
	}

	private bool TrySettleLegacyAmdRecovery()
	{
		if (_disposed || !string.IsNullOrEmpty(Recovery.CardKey) || !string.IsNullOrEmpty(Recovery.Vendor) || Recovery.OutcomeUnknown || !Recovery.Pending || !_state.GpuClockApplied || (!_state.AmdWroteCoreClock && !_state.AmdWroteVoltage) || _state.AmdWrotePower || _state.NvLockedClock || _state.PrevGpuPowerPcm != 0 || _vramRestorePending || !string.IsNullOrEmpty(Recovery.VramCardKey) || !string.IsNullOrEmpty(Recovery.VramVendor) || Recovery.CoreOffsetKhz.HasValue || Recovery.AttemptedCoreOffsetKhz.HasValue || Recovery.PowerCapPcm.HasValue || Recovery.AttemptedPowerCapPcm.HasValue || Recovery.MemoryOffsetKhz.HasValue || Recovery.AttemptedMemoryOffsetKhz.HasValue || AmdIoSession.IsQuarantined || !GpuInfo.CurrentIdentity.Known || !string.Equals(GpuTuneService.TunedVendorNow(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		try
		{
			VramDebtRecord vramDebtRecord = VramDebtStore.Read();
			if (vramDebtRecord == null || vramDebtRecord.Unit != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr() || vramDebtRecord.How != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsJ() || vramDebtRecord.ConfirmedRaw.HasValue || vramDebtRecord.AttemptRaw.HasValue || !string.Equals(vramDebtRecord.Card, GpuInfo.PrimaryDescription, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string text = JsonSerializer.Serialize(vramDebtRecord);
			AmdLegacyRecoveryProof amdLegacyRecoveryProof = AmdGpuService.ReadLegacyRecoveryProof();
			if ((object)amdLegacyRecoveryProof == null || !string.Equals(amdLegacyRecoveryProof.CardKey, GpuInfo.FreshPrimaryPciIdForRecovery(), StringComparison.OrdinalIgnoreCase) || !ArchiveLegacyGpuRecovery(amdLegacyRecoveryProof))
			{
				return false;
			}
			if (AmdGpuService.ReadLegacyRecoveryProof() != amdLegacyRecoveryProof || _disposed || _settings.Settings.GpuTuneInProgress || AmdIoSession.IsQuarantined || JsonSerializer.Serialize(VramDebtStore.Read()) != text || !string.Equals(amdLegacyRecoveryProof.CardKey, GpuInfo.FreshPrimaryPciIdForRecovery(), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			SavedState state = _state;
			SavedState savedState = JsonSerializer.Deserialize<SavedState>(JsonSerializer.Serialize(state));
			if (savedState == null)
			{
				return false;
			}
			bool flag2 = (savedState.AmdWroteVoltage = false);
			bool flag3 = flag2;
			flag2 = (savedState.AmdWroteCoreClock = flag3);
			bool gpuClockApplied = flag2;
			savedState.GpuClockApplied = gpuClockApplied;
			savedState.GpuRecovery.Settled();
			bool flag5 = false;
			try
			{
				_state = savedState;
				flag5 = SaveStateFile();
				if (!flag5)
				{
					return false;
				}
			}
			finally
			{
				if (!flag5)
				{
					_state = state;
				}
			}
			_amdWroteCoreClock = (_amdWroteVoltage = false);
			_gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_gpuTuneSeatUnsure = false;
			WriteLiveMarker(_liveBook.AtTuneRemoval(MarkerOnDisk, GpuInfo.PrimarySignature));
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsj());
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsK() + ex.GetType().Name);
			return false;
		}
	}

	private void RestoreOwnedNvidiaLevers()
	{
		NvidiaRecoveryLevers nvidiaRecoveryLevers = NvidiaOwnedGpuRecovery.Restore(_helper, Recovery, new NvidiaRecoveryLevers(_state.GpuClockApplied, _state.NvLockedClock, _state.PrevGpuPowerPcm));
		_state.GpuClockApplied = nvidiaRecoveryLevers.CoreApplied;
		_state.NvLockedClock = nvidiaRecoveryLevers.NvLocked;
		_state.PrevGpuPowerPcm = nvidiaRecoveryLevers.PrevPowerPcm;
	}

	private static bool AmdOwnedLeverAtDefault(int id)
	{
		try
		{
			AmdGpuService.Range range = AmdGpuService.RangeOf(id);
			int num2;
			if ((object)range != null)
			{
				int? num = AmdGpuService.CurrentOf(id);
				if (num.HasValue)
				{
					num2 = ((Math.Abs((long)num.GetValueOrDefault() - (long)range.Default) <= ((id != 9) ? Math.Max(2, AmdGpuService.DriftToleranceOf(id)) : 0)) ? 1 : 0);
					goto IL_004e;
				}
			}
			num2 = 0;
			goto IL_004e;
			IL_004e:
			return (byte)num2 != 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool AmdOwnedLeverStillOurs(int id)
	{
		try
		{
			int? num = AmdGpuService.CurrentOf(id);
			int num3;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				int? num2 = AmdLeverLedger.Noted(id);
				if (num2.HasValue)
				{
					int valueOrDefault2 = num2.GetValueOrDefault();
					num3 = ((Math.Abs((long)valueOrDefault - (long)valueOrDefault2) <= ((id != 9) ? Math.Max(2, AmdGpuService.DriftToleranceOf(id)) : 0)) ? 1 : 0);
					goto IL_005b;
				}
			}
			num3 = 0;
			goto IL_005b;
			IL_005b:
			return (byte)num3 != 0;
		}
		catch
		{
			return false;
		}
	}

	private void RestoreOwnedAmdLevers()
	{
		if (AmdIoSession.IsQuarantined && !AmdIoSession.TryRestorePending())
		{
			return;
		}
		if (_state.AmdWroteVoltage || _amdWroteVoltage)
		{
			if (!AmdOwnedLeverAtDefault(37) && AmdOwnedLeverStillOurs(37))
			{
				LeverIo.AmdResetVoltageCap();
			}
			if (AmdOwnedLeverAtDefault(37))
			{
				_state.AmdWroteVoltage = (_amdWroteVoltage = false);
			}
		}
		if (_state.AmdWroteCoreClock || _amdWroteCoreClock)
		{
			if (!AmdOwnedLeverAtDefault(0) && AmdOwnedLeverStillOurs(0))
			{
				LeverIo.AmdResetCoreClock();
			}
			if (AmdOwnedLeverAtDefault(0))
			{
				_state.AmdWroteCoreClock = (_amdWroteCoreClock = false);
			}
		}
		if (_state.PrevGpuPowerPcm > 0)
		{
			int num = _state.PrevGpuPowerPcm / 1000 - 100;
			if (AmdGpuService.CurrentOf(9) != num && AmdOwnedLeverStillOurs(9))
			{
				LeverIo.AmdRestorePowerPct(num);
			}
			if (AmdGpuService.CurrentOf(9) == num)
			{
				_state.PrevGpuPowerPcm = 0;
				_state.AmdWrotePower = (_amdWrotePower = false);
			}
		}
		else if (_state.AmdWrotePower || _amdWrotePower)
		{
			if (!AmdOwnedLeverAtDefault(9) && AmdOwnedLeverStillOurs(9))
			{
				LeverIo.AmdResetPower();
			}
			if (AmdOwnedLeverAtDefault(9))
			{
				_state.AmdWrotePower = (_amdWrotePower = false);
			}
		}
		if (!_state.AmdWroteCoreClock && !_state.AmdWroteVoltage && !_state.AmdWrotePower && !_amdWroteCoreClock && !_amdWroteVoltage && !_amdWrotePower && _state.PrevGpuPowerPcm == 0)
		{
			_state.GpuClockApplied = false;
		}
	}

	private void RestoreGpuPower()
	{
		TryRestoreGpuOwnedState();
	}

	private void ReassertUvLock(string mode, int lockMhz)
	{
		if (!GpuMutationAllowed() || GpuInfo.Primary == GpuVendor.Amd)
		{
			return;
		}
		try
		{
			AgentSettings settings = _settings.Settings;
			bool num = NvLock(lockMhz);
			int ownedCoreOffset = ((!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg()) || settings.GpuTuneMaxCoolOffsetKhz <= 0) ? ((settings.GpuTuneEffOffsetKhz > 0) ? settings.GpuTuneEffOffsetKhz : settings.GpuTuneOffsetKhz) : settings.GpuTuneMaxCoolOffsetKhz);
			if (!num)
			{
				int gpuTuneOffsetKhz = settings.GpuTuneOffsetKhz;
				bool flag = false;
				try
				{
					flag = SetOwnedCoreOffset(gpuTuneOffsetKhz);
				}
				catch
				{
				}
				if (!_uvLockWarned)
				{
					_uvLockWarned = true;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(122, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsk());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsL());
					defaultInterpolatedStringHandler.AppendFormatted(gpuTuneOffsetKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
					defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsl());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			else if (!SetOwnedCoreOffset(ownedCoreOffset) && !_uvLockWarned)
			{
				_uvLockWarned = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsM());
			}
		}
		catch
		{
		}
	}

	private string GpuTuneDesiredKey(string mode)
	{
		AgentSettings settings = _settings.Settings;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(6, 7, invariantCulture);
		handler.AppendFormatted(mode);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneOffsetKhz);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneEffOffsetKhz);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneEffLockMhz);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneMaxCoolOffsetKhz);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneMaxCoolLockMhz);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		handler.AppendFormatted(settings.GpuTuneAmdUvDeltaMv);
		return string.Create(invariantCulture, ref handler);
	}

	private void ReconcileGpuTune(bool want, bool? forced, bool? fanScanHold)
	{
		if (!_gpuStartupRecoveryReady)
		{
			return;
		}
		if (Recovery.Pending)
		{
			TryRestoreGpuOwnedState();
			if (Recovery.Pending)
			{
				return;
			}
		}
		if (_vramRestorePending || _settings.Settings.GpuTuneInProgress || forced.GetValueOrDefault())
		{
			return;
		}
		string text = (_settings.Settings.GpuTuneMode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()).ToLowerInvariant();
		int gpuTuneOffsetKhz = _settings.Settings.GpuTuneOffsetKhz;
		bool flag = GpuTuneApplicable(text, gpuTuneOffsetKhz);
		string text2 = ((want && flag) ? GpuTuneDesiredKey(text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (!_state.GpuClockApplied)
		{
			_gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		switch (ReconcileGpuTuneDecision(text2, _gpuTuneAppliedKey, _state.GpuClockApplied))
		{
		case GpuTuneStep.NoOp:
			return;
		case GpuTuneStep.Lift:
			LogService.Info(string.Concat(str1: (!want && !forced.HasValue && fanScanHold == false) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsO() : ((!want) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsn() : (_settings.Settings.GpuTuneRecipeDisabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsm())), str0: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dso(), str2: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsP()));
			RestoreGpuClock();
			RestoreGpuPower();
			PersistOrCleanupState();
			_gpuTuneAppliedKey = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			return;
		}
		if (_state.GpuClockApplied)
		{
			RestoreGpuClock();
			RestoreGpuPower();
		}
		if (!Recovery.Pending && !HasOwnedGpuState(_state))
		{
			bool flag2 = false;
			ApplyGpuTune(text, gpuTuneOffsetKhz);
			_gpuTuneAppliedKey = ((_state.GpuClockApplied && !Recovery.Pending) ? text2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			_gpuTuneSeatUnsure = Recovery.Pending || flag2;
		}
	}

	private void ReconcileFanCurve(bool want)
	{
		GpuFanCurveService fanCurve = FanCurve;
		if (fanCurve != null)
		{
			string profile = (_settings.Settings.FanCurveProfile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()).ToLowerInvariant();
			fanCurve.SetActive(want, profile, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsp());
		}
	}

	internal static int VramDesiredCore(bool want, bool tunable, bool suite, bool recipeKill, bool stale, bool held, int offKhz)
	{
		if (!(want && tunable && suite) || recipeKill || stale || held || offKhz <= 0)
		{
			return 0;
		}
		return offKhz;
	}

	internal static GpuTuneStep ReconcileGpuTuneDecision(string desired, string appliedKey, bool clockApplied)
	{
		string text = (clockApplied ? appliedKey : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (desired == text)
		{
			return GpuTuneStep.NoOp;
		}
		if (desired.Length != 0)
		{
			return GpuTuneStep.Apply;
		}
		return GpuTuneStep.Lift;
	}

	private bool VramRecoveryTargetMatches(bool isAmd, bool bindNew)
	{
		string cardKey = GpuTuneService.CardKey;
		string text = (isAmd ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfO());
		if (!new GpuRecoveryState
		{
			CardKey = (bindNew ? cardKey : Recovery.VramCardKey),
			Vendor = (bindNew ? text : Recovery.VramVendor)
		}.Matches(GpuInfo.FreshPrimaryPciIdForRecovery(), text, GpuInfo.CurrentIdentity.Known))
		{
			return false;
		}
		if (!isAmd)
		{
			GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
			if (!gpuRecoveryClockResult.HasResponse || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1)
			{
				return false;
			}
		}
		if (bindNew)
		{
			Recovery.VramCardKey = cardKey;
			Recovery.VramVendor = text;
		}
		return true;
	}

	private void ReconcileVramOc(bool want)
	{
		if (!_gpuStartupRecoveryReady)
		{
			return;
		}
		if (Recovery.Pending || _vramRestorePending)
		{
			want = false;
		}
		if (_settings.Settings.GpuTuneInProgress)
		{
			_vramOcAppliedKhz = 0;
			_vramDebtAnswered = false;
			_liveBook.ForgetVramForRun();
		}
		else
		{
			if (NvidiaCalibrationRecovery.Current.BlocksMutations)
			{
				return;
			}
			bool flag = GpuInfo.Primary == GpuVendor.Amd;
			bool tunable = (flag ? AmdGpuService.Available : GpuInfo.HasNvidia);
			int gpuTuneMemOffsetKhz = _settings.Settings.GpuTuneMemOffsetKhz;
			int? num = GpuTuneService.MemCrashCapNow(_settings.Settings);
			int num2 = GpuTuneService.MemOffsetUnderCap(gpuTuneMemOffsetKhz, num);
			if (num2 < gpuTuneMemOffsetKhz)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsQ());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemOffsetKhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				if (GpuTuneService.SayOnce(defaultInterpolatedStringHandler.ToStringAndClear()))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsq());
					defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemOffsetKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsR());
					defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsr());
					defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashKhz / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
					defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashWhy);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsS());
					defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			GpuTuneService.CalibValidity verdict = GpuTuneService.JudgeStored(_settings.Settings).Verdict;
			bool flag2 = IdentityHeld();
			bool flag3 = !flag2 && verdict == GpuTuneService.CalibValidity.Expired;
			if (flag3 && _vramOcAppliedKhz > 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dss());
			}
			if (flag2 && num2 > 0)
			{
				VramOcBlockReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsT();
			}
			else if ((object)VramOcBlockReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsT())
			{
				VramOcBlockReason = null;
			}
			bool gpuTuneRecipeMemDisabled = _settings.Settings.GpuTuneRecipeMemDisabled;
			if (gpuTuneRecipeMemDisabled && !_vramKillSaid)
			{
				_vramKillSaid = true;
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dst();
				string text2;
				if (_vramOcAppliedKhz <= 0)
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsU();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(29, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsu());
					defaultInterpolatedStringHandler2.AppendFormatted(_vramOcAppliedKhz / 1000);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				LogService.Warn(text + text2);
			}
			int num3 = VramDesiredCore(want, tunable, GpuSuiteEnabled, gpuTuneRecipeMemDisabled, flag3, flag2, num2);
			if (num3 != _vramOcFailTarget)
			{
				_vramOcFailTarget = num3;
				_vramOcFails = 0;
				_vramOcQuietUntilUtc = DateTime.MinValue;
				_vramDebtAnswered = false;
			}
			if ((_vramOcFails >= 3 || _vramDebtReadFails >= 3) && DateTime.UtcNow < _vramOcQuietUntilUtc)
			{
				return;
			}
			if (_vramOcAppliedKhz > 0)
			{
				if (num3 == _vramOcAppliedKhz)
				{
					return;
				}
				if (num3 == 0 && !VramRevertIsEarned(flag))
				{
					if (_vramDebtAnswered)
					{
						_vramOcAppliedKhz = 0;
						WriteLiveMarker(_liveBook.AfterVramLanded(0, MarkerOnDisk, GpuInfo.PrimarySignature));
					}
					return;
				}
				_vramRestorePending = true;
			}
			else if (num3 == 0 && (_vramDebtAnswered || !VramRevertIsEarned(flag)))
			{
				return;
			}
			if (num3 > 0 && _vramOcAppliedKhz == 0 && !_vramDebtAnswered)
			{
				VramRevertIsEarned(flag);
				if (_vramRestorePending)
				{
					return;
				}
			}
			if (!VramRecoveryTargetMatches(flag, num3 > 0))
			{
				if (num3 == 0)
				{
					_vramRestorePending = true;
				}
				_vramOcFails++;
				if (_vramOcFails >= 3)
				{
					_vramOcQuietUntilUtc = DateTime.UtcNow.AddMinutes(5.0);
				}
				VramOcBlockReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsV();
			}
			else
			{
				if (!SaveStateFile() || (num3 > 0 && !FlushVramAttempt(flag, num3)))
				{
					return;
				}
				if (num3 > 0)
				{
					IReadOnlyList<string> readOnlyList = TuningConflictService.Running();
					if (readOnlyList != null && readOnlyList.Count > 0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(106, 2);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsv());
						defaultInterpolatedStringHandler3.AppendFormatted(num3 / 1000);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsW());
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
						defaultInterpolatedStringHandler3.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList));
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsw());
						LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
					}
				}
				if (num3 == 0)
				{
					_vramRestorePending = true;
					if (!SaveStateFile())
					{
						return;
					}
				}
				int? targetRaw = VramTargetRaw(flag, num3);
				try
				{
					bool flag4 = ((!flag) ? LeverIo.SetMemOffset(_helper, num3) : ((object)AmdGpuService.RangeOf(8) != null && ((num3 > 0) ? LeverIo.AmdSetVramFmaxDeltaMhz(num3 / 1000) : LeverIo.AmdResetVramClock())));
					int? num4 = (flag4 ? ReadVramRawForDebt(flag) : null);
					bool num5 = flag4 && VramLanded(flag, num3, targetRaw, num4);
					string value = ((!num4.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atM() : num4.GetValueOrDefault().ToString());
					string value2 = ((!targetRaw.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : targetRaw.GetValueOrDefault().ToString());
					if (num5)
					{
						_vramOcAppliedKhz = num3;
						_vramRestorePending = false;
						if (num3 > 0)
						{
							ConfirmVramDebt(flag, num4 ?? targetRaw.GetValueOrDefault());
						}
						else
						{
							CloseVramDebt(flag);
							GpuRecoveryState recovery = Recovery;
							string text4 = (Recovery.VramVendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
							string vramCardKey = text4;
							recovery.VramCardKey = vramCardKey;
							_vramDebtAnswered = true;
							PersistOrCleanupState();
						}
						WriteLiveMarker(_liveBook.AfterVramLanded(num3, MarkerOnDisk, GpuInfo.PrimarySignature));
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
						if (_vramOcFails >= 3)
						{
							defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(74, 1);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsX());
							defaultInterpolatedStringHandler4.AppendFormatted(_vramOcFails);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsx());
							LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
						}
						VramOcBlockReason = null;
						_vramOcFails = 0;
						_vramDebtReadFails = 0;
						_vramOcQuietUntilUtc = DateTime.MinValue;
						defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(62, 4);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsY());
						defaultInterpolatedStringHandler4.AppendFormatted((num3 > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv());
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsZ());
						defaultInterpolatedStringHandler4.AppendFormatted(num3 / 1000);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsz());
						defaultInterpolatedStringHandler4.AppendFormatted(value);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTA());
						defaultInterpolatedStringHandler4.AppendFormatted(value2);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTa());
						LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
						return;
					}
					_vramRestorePending = true;
					_vramOcFails++;
					if (flag4)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(117, 3);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTB());
						defaultInterpolatedStringHandler5.AppendFormatted(num3 / 1000);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTb());
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHr());
						defaultInterpolatedStringHandler5.AppendFormatted(value2);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTC());
						defaultInterpolatedStringHandler5.AppendFormatted(value);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTc());
						LogService.Warn(defaultInterpolatedStringHandler5.ToStringAndClear() + TuningConflictService.LogSuffix());
					}
					else if (_vramOcFails == 3)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(94, 4);
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTD());
						defaultInterpolatedStringHandler6.AppendFormatted(num3 / 1000);
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTd());
						defaultInterpolatedStringHandler6.AppendFormatted(_vramOcFails);
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTE());
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTe());
						defaultInterpolatedStringHandler6.AppendFormatted(5);
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTF());
						defaultInterpolatedStringHandler6.AppendFormatted(5);
						defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
						LogService.Warn(defaultInterpolatedStringHandler6.ToStringAndClear() + TuningConflictService.LogSuffix());
					}
					else if (_vramOcFails < 3)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(32, 1);
						defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTf());
						defaultInterpolatedStringHandler7.AppendFormatted(num3 / 1000);
						defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						LogService.Info(defaultInterpolatedStringHandler7.ToStringAndClear());
					}
					if (_vramOcFails >= 3)
					{
						_vramOcQuietUntilUtc = DateTime.UtcNow.AddMinutes(5.0);
						VramOcBlockReason = ((TuningConflictService.Running().Count > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTG());
					}
				}
				catch (Exception ex)
				{
					_vramRestorePending = true;
					_vramOcFails++;
					if (_vramOcFails >= 3)
					{
						_vramOcQuietUntilUtc = DateTime.UtcNow.AddMinutes(5.0);
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(40, 2);
					defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTH());
					defaultInterpolatedStringHandler8.AppendFormatted(ex.GetType().Name);
					defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsZ());
					defaultInterpolatedStringHandler8.AppendFormatted(num3 / 1000);
					defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTh());
					LogService.Warn(defaultInterpolatedStringHandler8.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTI());
				}
			}
		}
	}

	private int? ReadVramRawForDebt(bool isAmd)
	{
		return VramDebtStore.ReadLeverRaw(isAmd, _helper);
	}

	private static int? VramTargetRaw(bool isAmd, int desiredKhz)
	{
		return VramDebtStore.TargetRaw(isAmd, desiredKhz);
	}

	private static bool VramLanded(bool isAmd, int desiredKhz, int? targetRaw, int? readBackRaw)
	{
		if (readBackRaw.HasValue)
		{
			int valueOrDefault = readBackRaw.GetValueOrDefault();
			if (targetRaw.HasValue)
			{
				int valueOrDefault2 = targetRaw.GetValueOrDefault();
				int num = ((!isAmd) ? 2000 : ((desiredKhz > 0) ? Math.Max(2, AmdGpuService.StepOf(8)) : AmdGpuService.DriftToleranceOf(8)));
				return Math.Abs(valueOrDefault - valueOrDefault2) <= num;
			}
		}
		return false;
	}

	private bool FlushVramAttempt(bool isAmd, int desiredKhz)
	{
		int? num = VramTargetRaw(isAmd, desiredKhz);
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (VramDebtStore.NoteAttempt(isAmd, valueOrDefault, ReadVramRawForDebt(isAmd)))
			{
				return true;
			}
			VramOcBlockReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTJ();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTj());
			defaultInterpolatedStringHandler.AppendFormatted(desiredKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTK());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTk());
			return false;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTi());
		return false;
	}

	private void CloseVramDebt(bool isAmd)
	{
		VramDebtStore.NoteSettled(isAmd);
	}

	private void ConfirmVramDebt(bool isAmd, int confirmedRaw)
	{
		if (!VramDebtStore.NoteConfirmed(isAmd, confirmedRaw))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTL());
		}
	}

	private void ClearVramRecoveryBinding()
	{
		GpuRecoveryState recovery = Recovery;
		string text2 = (Recovery.VramVendor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string vramCardKey = text2;
		recovery.VramCardKey = vramCardKey;
		_vramRestorePending = false;
		PersistOrCleanupState();
	}

	private bool VramRevertIsEarned(bool isAmd)
	{
		VramDebtRecord vramDebtRecord = VramDebtStore.Read();
		if (vramDebtRecord == null)
		{
			_vramDebtAnswered = true;
			ClearVramRecoveryBinding();
			bool flag = !_settings.Settings.GpuTuneRecipeMemDisabled;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTl() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTM()));
			return false;
		}
		if (!vramDebtRecord.ConfirmedRaw.HasValue && !vramDebtRecord.AttemptRaw.HasValue)
		{
			_vramDebtAnswered = true;
			ClearVramRecoveryBinding();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTN());
			return false;
		}
		if (!VramRecoveryTargetMatches(isAmd, bindNew: false))
		{
			_vramRestorePending = true;
			_vramDebtReadFails++;
			if (_vramDebtReadFails >= 3)
			{
				_vramOcQuietUntilUtc = DateTime.UtcNow.AddMinutes(5.0);
			}
			return false;
		}
		string text = (isAmd ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA());
		int? cardRaw = ReadVramRawForDebt(isAmd);
		int num = (isAmd ? AmdGpuService.DriftToleranceOf(8) : 2000);
		int owedRaw;
		VramDebtVerdict vramDebtVerdict = VramDebt.Judge(vramDebtRecord.ConfirmedRaw, vramDebtRecord.AttemptRaw, vramDebtRecord.Card, vramDebtRecord.Unit, GpuInfo.PrimaryDescription, text, cardRaw, num, out owedRaw);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTn());
		int? confirmedRaw = vramDebtRecord.ConfirmedRaw;
		string value;
		if (confirmedRaw.HasValue)
		{
			int valueOrDefault = confirmedRaw.GetValueOrDefault();
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTo() + valueOrDefault;
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTO() + vramDebtRecord.AttemptRaw;
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(vramDebtRecord.How);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTP());
		defaultInterpolatedStringHandler.AppendFormatted(vramDebtRecord.Card);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		string value2 = ((!cardRaw.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atM() : cardRaw.GetValueOrDefault().ToString());
		switch (vramDebtVerdict)
		{
		case VramDebtVerdict.Owed:
			_vramRestorePending = true;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTp());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTQ());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTq());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTR());
			defaultInterpolatedStringHandler.AppendFormatted(owedRaw);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTr());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		case VramDebtVerdict.Settled:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTS());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTs());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXS());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTT());
			CloseVramDebt(isAmd);
			_vramDebtAnswered = true;
			ClearVramRecoveryBinding();
			return false;
		case VramDebtVerdict.Unreadable:
			_vramRestorePending = true;
			_vramDebtReadFails++;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTt() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTU());
			if (_vramDebtReadFails >= 3)
			{
				_vramOcQuietUntilUtc = DateTime.UtcNow.AddMinutes(5.0);
			}
			return false;
		default:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(138, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTt());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTu());
			defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.PrimaryDescription);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTV());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTv());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			_vramDebtAnswered = true;
			_vramRestorePending = false;
			return false;
		}
	}

	private void RestartStoppedServices()
	{
		List<string> stoppedServices = _state.StoppedServices;
		if (stoppedServices.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string item in stoppedServices)
		{
			Func<string, string> winBlockOwnsService = _winBlockOwnsService;
			if (winBlockOwnsService != null)
			{
				string text = winBlockOwnsService(item);
				if (text != null)
				{
					list2.Add(item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					continue;
				}
			}
			list.Add(item);
		}
		if (list2.Count > 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTW() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTw());
		}
		if (list.Count == 0)
		{
			_state.StoppedServices = new List<string>();
			return;
		}
		bool flag = false;
		try
		{
			flag = _helper.StartServicesAsync(list).GetAwaiter().GetResult();
		}
		catch
		{
		}
		if (!flag)
		{
			TryStartServicesDirect(list);
		}
		string text2 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		foreach (string item2 in list)
		{
			bool? flag2 = IsServiceUp(item2);
			if (flag2.GetValueOrDefault())
			{
				list3.Add(item2);
			}
			else if (flag2 == false)
			{
				list4.Add(item2);
			}
			else
			{
				list5.Add(item2);
			}
		}
		if (list4.Count == 0 && list5.Count == 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTx() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list3));
		}
		else
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTx() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTY() + ((list3.Count > 0) ? string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list3) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + ((list4.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTy() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list4)) : string.Empty) + ((list5.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list5)) : string.Empty));
		}
		_state.StoppedServices = list4.Concat(list5).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static bool? IsServiceUp(string name)
	{
		try
		{
			using ServiceController serviceController = new ServiceController(name);
			return serviceController.Status == ServiceControllerStatus.Running;
		}
		catch (InvalidOperationException ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			InvalidOperationException ex = ex2;
			return ((Func<bool>)(() => ex.InnerException is Win32Exception ex3 && ex3.NativeErrorCode == 1060))();
		}).Invoke())
		{
			return true;
		}
		catch
		{
			return null;
		}
	}

	private static List<string>? TryStopServicesDirect()
	{
		List<string> list = new List<string>();
		string[] gamingStopServices = GamingStopServices;
		foreach (string text in gamingStopServices)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(text);
				if (serviceController.Status == ServiceControllerStatus.Running)
				{
					serviceController.Stop();
					list.Add(text);
				}
			}
			catch (InvalidOperationException)
			{
			}
			catch
			{
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	private static void TryStartServicesDirect(IEnumerable<string> names)
	{
		foreach (string name in names)
		{
			try
			{
				using ServiceController serviceController = new ServiceController(name);
				if (serviceController.Status == ServiceControllerStatus.Stopped)
				{
					serviceController.Start();
				}
			}
			catch
			{
			}
		}
	}

	[DllImport("ntdll.dll")]
	private static extern int NtSetSystemInformation(int infoClass, ref int info, int length);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint processHandle, uint desiredAccess, out nint tokenHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string? systemName, string name, out LUID luid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(nint tokenHandle, bool disableAll, ref TOKEN_PRIVILEGES newState, int bufferLength, nint previousState, nint returnLength);

	[DllImport("kernel32.dll")]
	private static extern nint GetCurrentProcess();

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint handle);

	private static bool TryPurgeStandbyDirect()
	{
		try
		{
			nint tokenHandle = IntPtr.Zero;
			try
			{
				if (!OpenProcessToken(GetCurrentProcess(), 40u, out tokenHandle) || !LookupPrivilegeValue(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTz(), out var luid))
				{
					return false;
				}
				TOKEN_PRIVILEGES tOKEN_PRIVILEGES = default(TOKEN_PRIVILEGES);
				tOKEN_PRIVILEGES.PrivilegeCount = 1;
				tOKEN_PRIVILEGES.Luid = luid;
				tOKEN_PRIVILEGES.Attributes = 2u;
				TOKEN_PRIVILEGES newState = tOKEN_PRIVILEGES;
				if (!AdjustTokenPrivileges(tokenHandle, disableAll: false, ref newState, 0, IntPtr.Zero, IntPtr.Zero) || Marshal.GetLastWin32Error() != 0)
				{
					return false;
				}
			}
			finally
			{
				if (tokenHandle != IntPtr.Zero)
				{
					CloseHandle(tokenHandle);
				}
			}
			int info = 4;
			return NtSetSystemInformation(80, ref info, 4) == 0;
		}
		catch
		{
			return false;
		}
	}

	private void ApplySystemTweaks()
	{
		SavedState savedState = new SavedState
		{
			Applied = true
		};
		if (_settings.Settings.HwOptPowerPlan)
		{
			Guid? activePlan = GetActivePlan();
			if (activePlan.HasValue)
			{
				Guid valueOrDefault = activePlan.GetValueOrDefault();
				if (valueOrDefault != HighPerformancePlan)
				{
					if (PowerPlans.SetActive(HighPerformancePlan))
					{
						savedState.PrevPowerPlan = valueOrDefault.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA());
					}
					else
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dta());
					}
				}
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (_settings.Settings.HwOptGpuMaxPerf)
		{
			var (num, num2) = ReadPcieAspm();
			if (num.HasValue && num2.HasValue && (num != 0 || num2 != 0))
			{
				bool num3 = PowerPlans.WriteAspm(ac: true, 0);
				bool flag = PowerPlans.WriteAspm(ac: false, 0);
				if (num3 || flag)
				{
					savedState.GpuPcieTouched = true;
					savedState.PrevAspmAc = num;
					savedState.PrevAspmDc = num2;
				}
				bool flag2 = (num3 || flag) && PowerPlans.SetActive();
				bool flag3 = num3 && flag && flag2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtB());
				defaultInterpolatedStringHandler.AppendFormatted(flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtb());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtC());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtc());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (_settings.Settings.HwOptGameDvr)
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtD());
				savedState.PrevGameDvrEnabled = registryKey.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtd()) as int?;
				registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtd(), 0, RegistryValueKind.DWord);
				using RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtE());
				savedState.PrevAppCapture = registryKey2.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dte()) as int?;
				registryKey2.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dte(), 0, RegistryValueKind.DWord);
				savedState.DvrTouched = true;
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtF() + ex.Message);
			}
		}
		if (_settings.Settings.HwOptGameMode)
		{
			try
			{
				using RegistryKey registryKey3 = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtf());
				savedState.PrevAutoGameMode = registryKey3.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtG()) as int?;
				registryKey3.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtG(), 1, RegistryValueKind.DWord);
				savedState.GameModeTouched = true;
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtg() + ex2.Message);
			}
		}
		if (_settings.Settings.HwOptMmProfile)
		{
			try
			{
				using RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtH(), writable: true);
				if (registryKey4 != null)
				{
					savedState.PrevSystemResponsiveness = registryKey4.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dth()) as int?;
					savedState.PrevNetworkThrottling = registryKey4.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtI()) as int?;
					registryKey4.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dth(), 0, RegistryValueKind.DWord);
					registryKey4.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtI(), -1, RegistryValueKind.DWord);
					savedState.MmTouched = true;
				}
			}
			catch (Exception ex3) when (((ex3 is UnauthorizedAccessException || ex3 is SecurityException) ? 1 : 0) != 0)
			{
				try
				{
					var (flag4, prevSystemResponsiveness, prevNetworkThrottling) = _helper.MmSetAsync().GetAwaiter().GetResult();
					if (flag4)
					{
						savedState.PrevSystemResponsiveness = prevSystemResponsiveness;
						savedState.PrevNetworkThrottling = prevNetworkThrottling;
						savedState.MmTouched = true;
						savedState.MmViaHelper = true;
					}
					else
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dti());
					}
				}
				catch (Exception ex4)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtJ() + ex4.Message);
				}
			}
			catch (Exception ex5)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtj() + ex5.Message);
			}
		}
		CarryGpuLedger(_state, savedState);
		_state = savedState;
		SaveStateFile();
		SystemTweaksActive = true;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtK();
		string text2 = ((savedState.PrevPowerPlan.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtk());
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtl());
		defaultInterpolatedStringHandler.AppendFormatted(savedState.DvrTouched);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtM());
		defaultInterpolatedStringHandler.AppendFormatted(savedState.GameModeTouched);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtm());
		defaultInterpolatedStringHandler.AppendFormatted(savedState.MmTouched);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(text + text2 + text3 + defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private void RestoreSystemTweaks()
	{
		SavedState state = _state;
		if (!state.Applied)
		{
			SystemTweaksActive = false;
			return;
		}
		bool flag = true;
		if (state.GpuPcieTouched)
		{
			int? prevAspmAc = state.PrevAspmAc;
			if (prevAspmAc.HasValue)
			{
				int valueOrDefault = prevAspmAc.GetValueOrDefault();
				flag &= PowerPlans.WriteAspm(ac: true, valueOrDefault);
			}
			prevAspmAc = state.PrevAspmDc;
			if (prevAspmAc.HasValue)
			{
				int valueOrDefault2 = prevAspmAc.GetValueOrDefault();
				flag &= PowerPlans.WriteAspm(ac: false, valueOrDefault2);
			}
			flag &= PowerPlans.SetActive();
			if (flag)
			{
				state.GpuPcieTouched = false;
				state.PrevAspmAc = null;
				state.PrevAspmDc = null;
			}
		}
		if (flag && state.PrevPowerPlan.Length > 0)
		{
			Guid? activePlan = GetActivePlan();
			if (!activePlan.HasValue)
			{
				flag = false;
			}
			else if (activePlan == HighPerformancePlan)
			{
				flag = Guid.TryParse(state.PrevPowerPlan, out var result) && PowerPlans.SetActive(result);
			}
			else
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtN());
			}
			if (flag)
			{
				state.PrevPowerPlan = string.Empty;
			}
		}
		if (state.DvrTouched)
		{
			try
			{
				using RegistryKey key = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtD());
				RestoreDword(key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtd(), state.PrevGameDvrEnabled);
				using RegistryKey key2 = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtE());
				RestoreDword(key2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dte(), state.PrevAppCapture);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtn() + ex.Message);
			}
		}
		if (state.GameModeTouched)
		{
			try
			{
				using RegistryKey key3 = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtf());
				RestoreDword(key3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtG(), state.PrevAutoGameMode);
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtO() + ex2.Message);
			}
		}
		if (state.MmTouched)
		{
			if (state.MmViaHelper)
			{
				if (!BudgetSpent(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dto()))
				{
					try
					{
						if (!_helper.MmRestoreAsync(state.PrevSystemResponsiveness, state.PrevNetworkThrottling).GetAwaiter().GetResult())
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtP());
						}
					}
					catch (Exception ex3)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtp() + ex3.Message);
					}
				}
			}
			else
			{
				try
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtH(), writable: true);
					if (registryKey != null)
					{
						RestoreDword(registryKey, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dth(), state.PrevSystemResponsiveness);
						RestoreDword(registryKey, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtI(), state.PrevNetworkThrottling);
					}
				}
				catch (Exception ex4)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtQ() + ex4.Message);
				}
			}
		}
		if (_shutdownBudgetSpent || !flag)
		{
			if (!flag)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtq());
			}
			PersistOrCleanupState();
		}
		else
		{
			SavedState savedState = new SavedState();
			CarryGpuLedger(state, savedState);
			_state = savedState;
			PersistOrCleanupState();
			SystemTweaksActive = false;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtR());
		}
	}

	private static void CarryGpuLedger(SavedState from, SavedState to)
	{
		to.StoppedServices = from.StoppedServices;
		to.PrevGpuPowerPcm = from.PrevGpuPowerPcm;
		to.GpuClockApplied = from.GpuClockApplied;
		to.AmdWroteCoreClock = from.AmdWroteCoreClock;
		to.AmdWrotePower = from.AmdWrotePower;
		to.AmdWroteVoltage = from.AmdWroteVoltage;
		to.NvLockedClock = from.NvLockedClock;
		to.GpuRecovery = from.GpuRecovery;
	}

	private void PersistOrCleanupState()
	{
		if (_state.Applied || _state.StoppedServices.Count > 0 || HasOwnedGpuState(_state) || Recovery.Pending || Recovery.VramRestorePending || !string.IsNullOrEmpty(Recovery.VramCardKey))
		{
			SaveStateFile();
		}
		else
		{
			TryDeleteStateFile();
		}
	}

	private static void RestoreDword(RegistryKey key, string name, int? previous)
	{
		if (previous.HasValue)
		{
			int valueOrDefault = previous.GetValueOrDefault();
			key.SetValue(name, valueOrDefault, RegistryValueKind.DWord);
		}
		else
		{
			key.DeleteValue(name, throwOnMissingValue: false);
		}
	}

	private void BoostGameProcesses()
	{
		foreach (string activeGameExeName in _gameTracker.GetActiveGameExeNames())
		{
			string text;
			if (!activeGameExeName.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase))
			{
				text = activeGameExeName;
			}
			else
			{
				string text2 = activeGameExeName;
				text = text2.Substring(0, text2.Length - 4);
			}
			string processName = text;
			Process[] processesByName;
			try
			{
				processesByName = Process.GetProcessesByName(processName);
			}
			catch
			{
				continue;
			}
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				try
				{
					if (_boosted.ContainsKey(process.Id))
					{
						continue;
					}
					ProcessPriorityClass priorityClass = process.PriorityClass;
					bool flag = ((priorityClass == ProcessPriorityClass.Normal || priorityClass == ProcessPriorityClass.Idle || priorityClass == ProcessPriorityClass.BelowNormal) ? true : false);
					AgentSettings settings = _settings.Settings;
					bool flag2 = false;
					nint num = 0;
					if (settings.HwOptCpuPriority && flag)
					{
						process.PriorityClass = ProcessPriorityClass.High;
						flag2 = true;
					}
					if (settings.HwOptCpuThrottle)
					{
						DisablePowerThrottling(process);
						flag2 = true;
					}
					if (settings.HwOptCcdLock && CcdTopology.Applicable && flag)
					{
						try
						{
							nint processorAffinity = process.ProcessorAffinity;
							nint preferredMask = (nint)CcdTopology.PreferredMask;
							if (processorAffinity != preferredMask && IsFullMask(processorAffinity))
							{
								process.ProcessorAffinity = preferredMask;
								num = processorAffinity;
								flag2 = true;
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtr());
								defaultInterpolatedStringHandler.AppendFormatted(activeGameExeName);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtS());
								defaultInterpolatedStringHandler.AppendFormatted(process.Id);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dts());
								defaultInterpolatedStringHandler.AppendFormatted(preferredMask, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							}
						}
						catch
						{
						}
					}
					if (flag2)
					{
						_boosted[process.Id] = (priorityClass, num, process.ProcessName, SafeStartTime(process));
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(50, 6);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtT());
						defaultInterpolatedStringHandler2.AppendFormatted(activeGameExeName);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtS());
						defaultInterpolatedStringHandler2.AppendFormatted(process.Id);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtt());
						defaultInterpolatedStringHandler2.AppendFormatted(priorityClass);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
						defaultInterpolatedStringHandler2.AppendFormatted(process.PriorityClass);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtU());
						defaultInterpolatedStringHandler2.AppendFormatted(settings.HwOptCpuThrottle);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtu());
						defaultInterpolatedStringHandler2.AppendFormatted(num != 0);
						LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
				}
				catch
				{
				}
				finally
				{
					process.Dispose();
				}
			}
		}
	}

	private static DateTime SafeStartTime(Process p)
	{
		try
		{
			return p.StartTime;
		}
		catch
		{
			return default(DateTime);
		}
	}

	private void UnboostAll()
	{
		foreach (KeyValuePair<int, (ProcessPriorityClass, nint, string, DateTime)> item in _boosted)
		{
			item.Deconstruct(out var key, out var value);
			int num = key;
			(ProcessPriorityClass, nint, string, DateTime) tuple = value;
			try
			{
				using Process process = Process.GetProcessById(num);
				if (!string.Equals(process.ProcessName, tuple.Item3, StringComparison.OrdinalIgnoreCase) || (tuple.Item4 != default(DateTime) && SafeStartTime(process) != tuple.Item4))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtV());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtv());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					defaultInterpolatedStringHandler.AppendFormatted(process.ProcessName);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtW());
					defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtw());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else
				{
					value = tuple;
					(process.PriorityClass, _, _, _) = value;
					if (tuple.Item2 != 0)
					{
						process.ProcessorAffinity = tuple.Item2;
					}
					RestorePowerThrottling(process);
				}
			}
			catch
			{
			}
		}
		if (_boosted.Count > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtX());
			defaultInterpolatedStringHandler2.AppendFormatted(_boosted.Count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtx());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		_boosted.Clear();
	}

	private static bool IsFullMask(nint mask)
	{
		int processorCount = Environment.ProcessorCount;
		if (processorCount >= 64)
		{
			return true;
		}
		nint num = (nint)((1L << processorCount) - 1);
		return mask == num;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessInformation(nint hProcess, int informationClass, ref PROCESS_POWER_THROTTLING_STATE info, int size);

	internal static void DisablePowerThrottling(Process p)
	{
		try
		{
			PROCESS_POWER_THROTTLING_STATE pROCESS_POWER_THROTTLING_STATE = default(PROCESS_POWER_THROTTLING_STATE);
			pROCESS_POWER_THROTTLING_STATE.Version = 1u;
			pROCESS_POWER_THROTTLING_STATE.ControlMask = 1u;
			pROCESS_POWER_THROTTLING_STATE.StateMask = 0u;
			PROCESS_POWER_THROTTLING_STATE info = pROCESS_POWER_THROTTLING_STATE;
			SetProcessInformation(p.Handle, 4, ref info, Marshal.SizeOf<PROCESS_POWER_THROTTLING_STATE>());
		}
		catch
		{
		}
	}

	private static void RestorePowerThrottling(Process p)
	{
		try
		{
			PROCESS_POWER_THROTTLING_STATE pROCESS_POWER_THROTTLING_STATE = default(PROCESS_POWER_THROTTLING_STATE);
			pROCESS_POWER_THROTTLING_STATE.Version = 1u;
			pROCESS_POWER_THROTTLING_STATE.ControlMask = 0u;
			pROCESS_POWER_THROTTLING_STATE.StateMask = 0u;
			PROCESS_POWER_THROTTLING_STATE info = pROCESS_POWER_THROTTLING_STATE;
			SetProcessInformation(p.Handle, 4, ref info, Marshal.SizeOf<PROCESS_POWER_THROTTLING_STATE>());
		}
		catch
		{
		}
	}

	private static TimeSpan BudgetLeft(TimeSpan cap)
	{
		TimeSpan? remaining = NetworkHelperClient.ThreadDeadline.Remaining;
		if (!remaining.HasValue)
		{
			return cap;
		}
		if (!(remaining.Value < cap))
		{
			return cap;
		}
		return remaining.Value;
	}

	private static bool BudgetSpent(string step)
	{
		TimeSpan? remaining = NetworkHelperClient.ThreadDeadline.Remaining;
		if (!remaining.HasValue || remaining.Value > TimeSpan.Zero)
		{
			return false;
		}
		if (!_shutdownBudgetSpent)
		{
			_shutdownBudgetSpent = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtY() + step + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dty());
		}
		return true;
	}

	private static Guid? GetActivePlan()
	{
		return PowerPlans.GetActive();
	}

	private static (int? Ac, int? Dc) ReadPcieAspm()
	{
		return PowerPlans.ReadAspm();
	}

	private bool SaveStateFile()
	{
		try
		{
			DurableFile.WriteAllText(_stateFile, JsonSerializer.Serialize(_state));
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtZ() + ex.GetType().Name);
			return false;
		}
	}

	private void TryDeleteStateFile()
	{
		try
		{
			if (File.Exists(_stateFile))
			{
				File.Delete(_stateFile);
			}
		}
		catch
		{
		}
	}

	public void ShutdownRestore()
	{
		_shutdownBudgetSpent = false;
		using (NetworkHelperClient.ThreadDeadline.Begin(ShutdownBudget))
		{
			try
			{
				if (!Monitor.TryEnter(_gate, BudgetLeft(ShutdownGateWait)))
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtz());
					return;
				}
				bool applied = _state.Applied;
				bool flag = false;
				try
				{
					try
					{
						RestoreSystemTweaks();
					}
					catch (Exception ex)
					{
						flag = true;
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUA() + ex.Message);
					}
					try
					{
						PersistOrCleanupState();
					}
					catch
					{
					}
				}
				finally
				{
					Monitor.Exit(_gate);
				}
				if (applied && !flag && !_shutdownBudgetSpent && !_state.Applied)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUa());
				}
			}
			finally
			{
				_shutdownBudgetSpent = false;
			}
		}
	}

	internal static TimeSpan ExitRestoreBudget(TimeSpan? ordinaryRemaining, bool windowsFallback)
	{
		if (!windowsFallback)
		{
			if (ordinaryRemaining.HasValue)
			{
				TimeSpan valueOrDefault = ordinaryRemaining.GetValueOrDefault();
				if (!(valueOrDefault > TimeSpan.Zero))
				{
					return TimeSpan.Zero;
				}
				return valueOrDefault;
			}
			return TimeSpan.FromSeconds(20.0);
		}
		return ShutdownBudget;
	}

	public Task<bool> DisposeAsync(TimeSpan? ordinaryRemaining = null)
	{
		lock (_disposeGate)
		{
			if (_disposeTask != null)
			{
				return _disposeTask;
			}
			_disposed = true;
			_timer.Stop();
			_timer.Dispose();
			TimeSpan timeSpan = ExitRestoreBudget(ordinaryRemaining, windowsFallback: false);
			DateTime deadlineUtc = DateTime.UtcNow + timeSpan;
			return _disposeTask = Task.Run(delegate
			{
				return DisposeRestoreCore(deadlineUtc);
			});
		}
	}

	public void Dispose()
	{
		try
		{
			DisposeAsync(ExitRestoreBudget(null, windowsFallback: true)).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUB(), ex);
		}
	}

	internal static TimeSpan ExitBudgetRemaining(DateTime deadlineUtc, DateTime nowUtc)
	{
		if (!(deadlineUtc > nowUtc))
		{
			return TimeSpan.Zero;
		}
		return deadlineUtc - nowUtc;
	}

	private bool DisposeRestoreCore(DateTime deadlineUtc)
	{
		bool flag = true;
		TimeSpan timeSpan = ExitBudgetRemaining(deadlineUtc, DateTime.UtcNow);
		using (NetworkHelperClient.ThreadDeadline.Begin(timeSpan))
		{
			using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(timeSpan);
			try
			{
				_witness?.Dispose();
			}
			catch (Exception ex)
			{
				flag = false;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUb() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			using (AmdIoSession.PushCancellation(cancellationTokenSource.Token, preserveResetDebt: false))
			{
				bool flag2 = false;
				try
				{
					flag2 = Monitor.TryEnter(_gate, BudgetLeft(ShutdownGateWait));
					if (!flag2)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUC());
						return false;
					}
					UnboostAll();
					if (!BudgetSpent(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUc()))
					{
						RestartStoppedServices();
					}
					if (GpuInfo.Primary == GpuVendor.Amd && AmdIoSession.IsQuarantined)
					{
						if (!AmdIoSession.TryRestorePending())
						{
							flag = false;
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUD());
						}
					}
					else if (!BudgetSpent(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()))
					{
						if (!TryRestoreGpuOwnedState())
						{
							flag = false;
						}
						ReconcileVramOc(want: false);
					}
					else
					{
						flag = false;
						LogService.Warn("hwopt: exit restore budget exhausted before GPU restore");
					}
					FanCurve?.Stop();
					if (!BudgetSpent(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUd()))
					{
						RestoreSystemTweaks();
					}
					else
					{
						flag = false;
						LogService.Warn("hwopt: exit restore budget exhausted before system restore");
					}
					PersistOrCleanupState();
					if (flag && (_state.Applied || _state.StoppedServices.Count > 0 || HasOwnedGpuState(_state) || Recovery.Pending || Recovery.VramRestorePending || !string.IsNullOrEmpty(Recovery.VramCardKey)))
					{
						flag = false;
						LogService.Warn("hwopt: exit restore incomplete; owned hardware state remains");
					}
				}
				catch (Exception ex2)
				{
					flag = false;
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUB(), ex2);
				}
				finally
				{
					if (flag2)
					{
						Monitor.Exit(_gate);
					}
					if (GpuInfo.HasAmd && !AmdIoSession.CloseForShutdown())
					{
						flag = false;
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUE());
					}
				}
			}
		}
		return flag;
	}
}
