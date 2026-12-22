using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraDramHost : IDisposable
{
	internal sealed class Options
	{
		internal IRgbClock Clock { get; init; } = SystemRgbClock.Instance;


		internal Func<AuraDramEnvironmentState> Probe { get; init; } = AuraDramEnvironment.Probe;


		internal Func<IAuraDramSession> Session { get; init; } = () => new AuraDramClient();


		internal bool Manual { get; init; }
	}

	private sealed record Inputs(RgbScene Scene, bool Eligible, bool Paused, long Epoch, bool Configured, long LeaseUntil, int Scope, int ExpectedModules)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTF());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exl());
			builder.Append(Scene);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrY());
			builder.Append(Eligible.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GrZ());
			builder.Append(Paused.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Grz());
			builder.Append(Epoch.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSA());
			builder.Append(Configured.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSa());
			builder.Append(LeaseUntil.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cn());
			builder.Append(Scope.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSB());
			builder.Append(ExpectedModules.ToString());
			return true;
		}
	}

	private sealed class RenderDevice : IRgbDevice
	{
		private AuraDramInfo _003Cinfo_003EP;

		internal AuraDramInfo Info => _003Cinfo_003EP;

		private RgbGroup Group => AuraDramTopology.Group(_003Cinfo_003EP.Type);

		public string Id => _003Cinfo_003EP.Id;

		public RgbFamily Family
		{
			get
			{
				if (_003Cinfo_003EP.Type != 458752)
				{
					if (_003Cinfo_003EP.Type != 131072)
					{
						return RgbFamily.AuraUsb;
					}
					return RgbFamily.AsusEneGpu;
				}
				return RgbFamily.EneDram;
			}
		}

		public RgbBusKind Bus
		{
			get
			{
				if (_003Cinfo_003EP.Type != 458752)
				{
					if (_003Cinfo_003EP.Type != 131072)
					{
						return RgbBusKind.Hid;
					}
					return RgbBusKind.NvI2c;
				}
				return RgbBusKind.Smbus;
			}
		}

		public int LedCount => _003Cinfo_003EP.Leds;

		public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA();

		public string Name => _003Cinfo_003EP.Name;

		public string FieldLine => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSb() + _003Cinfo_003EP.Leds;

		public RgbDeviceCaps Caps { get; }

		public IReadOnlyList<RgbZone> Zones { get; }

		public IRgbPortControl Port
		{
			get
			{
				throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSC());
			}
		}

		public RenderDevice(AuraDramInfo info, int ordinal)
		{
			_003Cinfo_003EP = info;
			Caps = new RgbDeviceCaps((_003Cinfo_003EP.Type == 458752) ? RgbClass.SmbusRam : ((_003Cinfo_003EP.Type == 131072) ? RgbClass.GpuNv : RgbClass.UsbDirect), RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
			RgbGroup group = AuraDramTopology.Group(_003Cinfo_003EP.Type);
			RgbZoneKind kind = _003Cinfo_003EP.Type switch
			{
				458752u => RgbZoneKind.RamStick, 
				131072u => RgbZoneKind.GpuZone, 
				69632u => RgbZoneKind.ArgbHeader, 
				_ => RgbZoneKind.MbStrip, 
			};
			Zones = new RgbZone[1]
			{
				new RgbZone(group, kind, ordinal, _003Cinfo_003EP.Leds)
			};
		}

		public void Apply(RgbOutput output)
		{
			throw new NotSupportedException();
		}

		public void Reinit(RgbReinitReason reason)
		{
		}

		public void Close()
		{
		}
	}

	internal const int MaxFps = 30;

	internal const int ProbeIntervalMs = 1000;

	internal const int ResumeSettleMs = 3000;

	internal const int RetryCooldownMs = 30000;

	internal const int MaxAttempts = 3;

	private readonly Options _o;

	private readonly object _sync = new object();

	private readonly object _stepGate = new object();

	private volatile bool _routeBlocked;

	private readonly AutoResetEvent _kick = new AutoResetEvent(initialState: false);

	private readonly Thread? _thread;

	private Inputs _input = new Inputs(RgbScene.Default, Eligible: false, Paused: false, 0L, Configured: false, 0L, 0, 0);

	private readonly Timer? _permissionWatch;

	private long _inputVersion;

	private long _renderVersion = -1L;

	private long _nextFrame;

	private long _nextProbe;

	private long _epoch;

	private long _origin;

	private long _resumeUntil;

	private long _lastAttempt = -4611686018427387904L;

	private long _frameSequence;

	private long _frames;

	private long _maxLatency;

	private long _logAt;

	private int _attempts;

	private volatile bool _stop;

	private volatile bool _shutdown;

	private volatile bool _startupWaiting;

	private bool _fault;

	private bool _retry;

	private bool _previousOn;

	private IAuraDramSession? _session;

	private RenderDevice[] _devices = Array.Empty<RenderDevice>();

	private AuraDramInfo[] _published = Array.Empty<AuraDramInfo>();

	private RgbOutput?[] _last = Array.Empty<RgbOutput>();

	private string _state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();

	private string? _issue;

	private volatile bool _scanned;

	private AuraDramEnvironmentState _environment = new AuraDramEnvironmentState(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzN(), null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

	private RgbAudio _audio;

	private long _audioAt = -4611686018427387904L;

	private RgbPowerTrans? _transition;

	private bool _powerOn;

	private readonly ManualResetEventSlim _shutdownDone = new ManualResetEventSlim(initialState: true);

	internal bool Scanned => _scanned;

	internal bool HasUnconfirmedRelease { get; private set; }

	internal event Action? Changed;

	internal AuraDramHost(Options? options = null)
	{
		_o = options ?? new Options();
		if (_o.Manual)
		{
			return;
		}
		_permissionWatch = new Timer(delegate
		{
			if (!Permitted())
			{
				RevokeSession();
			}
		}, null, 250, 250);
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezn()
		};
		_thread.Start();
	}

	internal void SetInputs(RgbScene scene, bool eligible, bool paused, long epoch, bool configured, long leaseUntil = long.MaxValue, int scope = 0, int expectedModules = 0)
	{
		bool flag = false;
		lock (_sync)
		{
			Inputs inputs = new Inputs(scene, eligible, paused, epoch, configured, leaseUntil, scope, expectedModules);
			if (inputs != _input)
			{
				_input = inputs;
				_inputVersion++;
			}
			flag = !eligible || !configured;
		}
		if (flag)
		{
			RevokeSession();
		}
		_kick.Set();
	}

	internal void SetAudio(RgbAudio audio)
	{
		lock (_sync)
		{
			_audio = audio;
			_audioAt = _o.Clock.NowMs;
		}
	}

	internal bool CloseForRouteChange()
	{
		_routeBlocked = true;
		RevokeSession();
		_kick.Set();
		lock (_stepGate)
		{
			CloseSession();
			return _session == null && !HasUnconfirmedRelease;
		}
	}

	internal void ResumeRoute()
	{
		lock (_stepGate)
		{
			if (HasUnconfirmedRelease)
			{
				return;
			}
			_fault = false;
			_attempts = 0;
			_nextProbe = 0L;
			_renderVersion = -1L;
			_routeBlocked = false;
		}
		_kick.Set();
	}

	internal void Rescan()
	{
		lock (_sync)
		{
			_retry = true;
		}
		_kick.Set();
	}

	internal void OnResume()
	{
		RevokeSession();
		lock (_sync)
		{
			_resumeUntil = _o.Clock.NowMs + 3000;
			_retry = true;
			_renderVersion = -1L;
		}
		_kick.Set();
	}

	internal void WaitForSystemStartup()
	{
		_startupWaiting = true;
	}

	internal void CompleteSystemStartup()
	{
		_startupWaiting = false;
		lock (_sync)
		{
			_renderVersion = -1L;
		}
		_kick.Set();
	}

	internal Task BeginSystemShutdown(DateTime deadline)
	{
		if (Volatile.Read(ref _session) == null || !Permitted())
		{
			return Task.CompletedTask;
		}
		_shutdown = true;
		_shutdownDone.Reset();
		lock (_sync)
		{
			_renderVersion = -1L;
		}
		_kick.Set();
		if (_o.Manual)
		{
			return Task.CompletedTask;
		}
		return Task.Run(() => _shutdownDone.Wait((deadline > DateTime.UtcNow) ? (deadline - DateTime.UtcNow) : TimeSpan.Zero));
	}

	internal void CancelSystemShutdown()
	{
		_shutdown = false;
		_shutdownDone.Set();
		lock (_sync)
		{
			_transition = null;
			_renderVersion = -1L;
		}
		_kick.Set();
	}

	internal void Decorate(RgbWebStateDto state, RgbStatusDto? direct = null)
	{
		Inputs input;
		string text4;
		string issue;
		AuraDramInfo[] source;
		lock (_sync)
		{
			input = _input;
			if (!input.Eligible && !input.Configured)
			{
				return;
			}
			text4 = _state;
			issue = _issue;
			source = _published;
		}
		if (!state.Ram.AuraAvailable || state.Ram.Route != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA())
		{
			return;
		}
		if (state.Ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext())
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			issue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext();
			source = Array.Empty<AuraDramInfo>();
		}
		if (state.Ram.RouteIssue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO())
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
			issue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO();
			source = Array.Empty<AuraDramInfo>();
		}
		if (input.Eligible)
		{
			RgbWebConflictDto conflict = state.Conflict;
			if (conflict != null && conflict.Id == 1)
			{
				conflict.CanClose = false;
				AuraDramEnvironmentState environment = _environment;
				if ((object)environment != null && environment.Error == null && environment.Owner == null)
				{
					state.Conflict = null;
				}
			}
		}
		HashSet<RgbGroup> hashSet = source.Select((AuraDramInfo d) => AuraDramTopology.Group(d.Type)).Append(RgbGroup.Ram).ToHashSet();
		if (((uint)input.Scope & (true ? 1u : 0u)) != 0 && !hashSet.Contains(RgbGroup.Mb) && !hashSet.Contains(RgbGroup.Argb))
		{
			hashSet.Add(RgbGroup.Argb);
		}
		if (((uint)input.Scope & 2u) != 0)
		{
			hashSet.Add(RgbGroup.Gpu);
		}
		foreach (RgbGroup group in hashSet)
		{
			string id = RgbWireNames.Group(group);
			AuraDramInfo[] array = source.Where((AuraDramInfo d) => AuraDramTopology.Group(d.Type) == group).ToArray();
			RgbWebDeviceDto rgbWebDeviceDto = state.Devices.FirstOrDefault((RgbWebDeviceDto d) => d.Id == id);
			int? num = direct?.Devices?.Count(delegate(RgbDeviceDto d)
			{
				List<string> groups = d.Groups;
				RgbFamily result2;
				return groups != null && groups.Contains(id) && Enum.TryParse<RgbFamily>(d.Family, out result2) && !RgbRamRoute.IsOtherAsusFamily(result2) && !RgbRamRoute.IsRamFamily(result2);
			});
			int? num2 = num;
			int valueOrDefault = num2.GetValueOrDefault();
			string text5 = ((group == RgbGroup.Ram && !string.IsNullOrWhiteSpace(state.Ram.Name)) ? state.Ram.Name : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), array.Select((AuraDramInfo d) => d.Name).Distinct()));
			if (valueOrDefault > 0 && rgbWebDeviceDto != null)
			{
				text5 = rgbWebDeviceDto.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep() + text5;
			}
			if (rgbWebDeviceDto != null)
			{
				state.Devices.Remove(rgbWebDeviceDto);
			}
			List<RgbWebDeviceDto> devices = state.Devices;
			RgbWebDeviceDto rgbWebDeviceDto2 = new RgbWebDeviceDto();
			rgbWebDeviceDto2.Id = id;
			rgbWebDeviceDto2.Name = ((text5.Length > 0) ? text5 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezo());
			rgbWebDeviceDto2.Count = array.Length + valueOrDefault;
			RgbWebDeviceDto rgbWebDeviceDto3 = rgbWebDeviceDto2;
			rgbWebDeviceDto3.Kind = group switch
			{
				RgbGroup.Ram => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exy(), 
				RgbGroup.Gpu => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExX(), 
				RgbGroup.Argb => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExY(), 
				_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDy(), 
			};
			rgbWebDeviceDto2.On = state.On && state.DevOn.GetValueOrDefault(id, defaultValue: true);
			string state2 = ((!(text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH())) ? ((!(text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq())) ? ((!(text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My())) ? ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exx()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT());
			rgbWebDeviceDto2.State = state2;
			rgbWebDeviceDto2.Issue = VisibleIssue(text4, issue);
			rgbWebDeviceDto2.Anim = ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT());
			rgbWebDeviceDto2.Leds = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk();
			rgbWebDeviceDto2.Fps = ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH()) ? 30 : 0);
			devices.Add(rgbWebDeviceDto2);
		}
		RgbFamily result;
		HashSet<string> asusIds = (from d in (direct?.Devices ?? new List<RgbDeviceDto>()).Where((RgbDeviceDto d) => Enum.TryParse<RgbFamily>(d.Family, out result) && RgbRamRoute.IsOtherAsusFamily(result))
			select d.Id).ToHashSet();
		if (asusIds != null)
		{
			state.ArgbHeaders.RemoveAll((RgbWebArgbHeaderDto h) => asusIds.Any((string text3) => h.Key.StartsWith(text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH(), StringComparison.Ordinal)));
		}
		if (asusIds != null)
		{
			state.DevZones.RemoveAll((RgbWebZoneDto z) => asusIds.Contains(z.Dev));
		}
		int num3 = source.Count((AuraDramInfo d) => d.Type == 458752);
		state.Zones.RamSlots = ((num3 == 4) ? new List<int> { 0, 1, 2, 3 } : new List<int>());
		if (hashSet.Contains(RgbGroup.Gpu))
		{
			state.Zones.Gpu = ((text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		}
	}

	private static string? VisibleIssue(string state, string? issue)
	{
		if (issue == null)
		{
			return null;
		}
		bool isEn = UiLang.IsEn;
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzP();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezp();
		}
		if (state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzQ() + issue + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezq();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzR() + issue;
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezr();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzS();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezg())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezs();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzT();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezf())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezt();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzU();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzH())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezu();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzV();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzL() || ((issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzM()) ? true : false))
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezv();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzW();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezk())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezw();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzX();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezx())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzY();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezy();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzZ())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezz();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAA();
		}
		if (issue == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAa())
		{
			if (!isEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAB();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAb();
		}
		if (!isEn)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAC();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAc();
	}

	private void State(string state, string? issue = null)
	{
		bool flag = false;
		lock (_sync)
		{
			flag = _state != state || _issue != issue;
			_state = state;
			_issue = issue;
		}
		if (flag)
		{
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAD() + state + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + (issue ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()));
			try
			{
				this.Changed?.Invoke();
			}
			catch
			{
			}
		}
	}

	private Inputs Input()
	{
		lock (_sync)
		{
			return _input;
		}
	}

	private void PublishScanned()
	{
		if (_scanned)
		{
			return;
		}
		_scanned = true;
		try
		{
			this.Changed?.Invoke();
		}
		catch
		{
		}
	}

	private bool Permitted()
	{
		if (!_stop && !_routeBlocked)
		{
			Inputs inputs = Input();
			if ((object)inputs != null && inputs.Eligible && inputs.Configured)
			{
				return _o.Clock.NowMs < inputs.LeaseUntil;
			}
		}
		return false;
	}

	private void RevokeSession()
	{
		try
		{
			Volatile.Read(ref _session)?.Revoke();
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAE() + ex.GetType().Name);
		}
	}

	private void CloseSession()
	{
		IAuraDramSession auraDramSession = Volatile.Read(ref _session);
		if (auraDramSession != null)
		{
			AuraDramClose auraDramClose = auraDramSession.Close();
			if (!auraDramClose.Ended || !auraDramClose.Released)
			{
				HasUnconfirmedRelease = true;
				_fault = true;
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAe() + auraDramClose.Ended + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAF() + auraDramClose.Released + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAf() + auraDramClose.Forced + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nM() + auraDramClose.Detail);
			}
			if (auraDramClose.Ended)
			{
				Volatile.Write(ref _session, null);
				_devices = Array.Empty<RenderDevice>();
				_last = Array.Empty<RgbOutput>();
			}
			if (auraDramClose.Ended && auraDramClose.Released && !_fault)
			{
				_attempts = 0;
			}
		}
	}

	private void Loop()
	{
		try
		{
			while (!_stop)
			{
				int value = Step();
				_kick.WaitOne(Math.Clamp(value, 1, 1000));
			}
		}
		finally
		{
			try
			{
				CloseSession();
			}
			catch (Exception ex)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAG() + ex);
			}
			_shutdownDone.Set();
		}
	}

	internal int Step()
	{
		lock (_stepGate)
		{
			return StepCore();
		}
	}

	private int StepCore()
	{
		Inputs input = Input();
		long nowMs = _o.Clock.NowMs;
		try
		{
			if (!Permitted())
			{
				CloseSession();
				State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), HasUnconfirmedRelease ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAa() : null);
				return 1000;
			}
			bool retry;
			lock (_sync)
			{
				retry = _retry;
				_retry = false;
			}
			if (retry && nowMs - _lastAttempt >= 30000 && _attempts < 3 && !HasUnconfirmedRelease)
			{
				CloseSession();
				if (!HasUnconfirmedRelease)
				{
					_fault = false;
					_nextProbe = 0L;
					_renderVersion = -1L;
				}
			}
			if (_fault)
			{
				State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), HasUnconfirmedRelease ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAa() : (_issue ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAg()));
				_scanned = true;
				return 1000;
			}
			if (nowMs < _resumeUntil)
			{
				CloseSession();
				return (int)Math.Min(1000L, _resumeUntil - nowMs);
			}
			if (nowMs >= _nextProbe)
			{
				_nextProbe = nowMs + 1000;
				AuraDramEnvironmentState auraDramEnvironmentState = _o.Probe();
				if (auraDramEnvironmentState != _environment)
				{
					RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAH() + auraDramEnvironmentState.SdkVersion + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAh() + auraDramEnvironmentState.ServiceIdentity + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + auraDramEnvironmentState.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CsF() + auraDramEnvironmentState.Owner);
				}
				if (_session != null && auraDramEnvironmentState.Error == null && auraDramEnvironmentState.Owner == null && _environment.ServiceIdentity.Length > 0 && auraDramEnvironmentState.ServiceIdentity != _environment.ServiceIdentity)
				{
					RevokeSession();
					CloseSession();
					_renderVersion = -1L;
				}
				_environment = auraDramEnvironmentState;
			}
			if (_fault)
			{
				State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAa());
				return 1000;
			}
			if (_environment.Error != null || _environment.Owner != null)
			{
				CloseSession();
				_scanned = true;
				State((_environment.Owner != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ewq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _environment.Owner ?? _environment.Error);
				return 1000;
			}
			if (_session == null)
			{
				if (_attempts >= 3)
				{
					_fault = true;
					State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAI());
					return 1000;
				}
				if (!Permitted())
				{
					return 1000;
				}
				_attempts++;
				_lastAttempt = nowMs;
				State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pP());
				IAuraDramSession auraDramSession = _o.Session();
				Volatile.Write(ref _session, auraDramSession);
				if (!Permitted())
				{
					auraDramSession.Revoke();
					CloseSession();
					return 1000;
				}
				AuraDramInfo[] array = auraDramSession.Open();
				AuraDramTopology.Validate(array);
				ValidateCoverage(array, Input());
				if (!Permitted())
				{
					auraDramSession.Revoke();
					CloseSession();
					return 1000;
				}
				Dictionary<RgbGroup, int> ordinals = new Dictionary<RgbGroup, int>();
				_devices = array.Select(delegate(AuraDramInfo d)
				{
					RgbGroup key = AuraDramTopology.Group(d.Type);
					int valueOrDefault = ordinals.GetValueOrDefault(key);
					ordinals[key] = valueOrDefault + 1;
					return new RenderDevice(d, valueOrDefault);
				}).ToArray();
				lock (_sync)
				{
					_published = array;
				}
				_last = new RgbOutput[array.Length];
				_renderVersion = -1L;
				PublishScanned();
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAi() + array.Count((AuraDramInfo d) => d.Type == 458752) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAJ() + array.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAj() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array.Select((AuraDramInfo d) => d.Type.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC()))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAK() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array.Select((AuraDramInfo d) => d.Leds)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKp() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array.Select((AuraDramInfo d) => d.Name)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAk());
			}
			ValidateCoverage(_devices.Select((RenderDevice d) => d.Info).ToArray(), Input());
			if (_startupWaiting && !_shutdown)
			{
				return 1000;
			}
			input = Input();
			nowMs = _o.Clock.NowMs;
			if (!Permitted())
			{
				return 1000;
			}
			long inputVersion;
			lock (_sync)
			{
				inputVersion = _inputVersion;
			}
			if (_epoch != input.Epoch)
			{
				_epoch = input.Epoch;
				_origin = nowMs - (new DateTimeOffset(_o.Clock.UtcNow).ToUnixTimeMilliseconds() - input.Epoch);
				_renderVersion = -1L;
			}
			double num = ((input.Epoch > 0) ? Math.Max(0.0, (double)(nowMs - _origin) / 1000.0) : ((double)nowMs / 1000.0));
			bool flag = input.Scene.On && !_shutdown;
			if (_renderVersion < 0 || _previousOn != flag)
			{
				if (_previousOn != flag && input.Scene.PowerFx != 0)
				{
					_transition = new RgbPowerTrans(input.Scene.PowerFx, num, RgbPower.Dur(input.Scene.PowerFx, flag), flag);
				}
				_previousOn = flag;
			}
			RgbPowerTrans transition = _transition;
			if ((object)transition != null && transition.Progress(num) >= 1.0)
			{
				_transition = null;
			}
			RgbPowerTrans transition2 = _transition;
			RgbScene scene = (((object)transition2 != null) ? input.Scene.WithPower(transition2) : input.Scene.WithOn(flag));
			bool flag2 = inputVersion != _renderVersion || _last.Any((RgbOutput o) => o == null) || _powerOn != flag;
			bool flag3 = (object)_transition != null || (!input.Paused && _devices.Any((RenderDevice d) => RgbResolver.Resolve(scene, d, RgbPolicy.Animate, true, 30)?.Streaming ?? false));
			if (_last.All((RgbOutput o) => o != null) && nowMs < _nextFrame)
			{
				return (int)Math.Max(1L, _nextFrame - nowMs);
			}
			if (!flag2 && !flag3)
			{
				return 1000;
			}
			lock (_sync)
			{
				RgbAudioFeed.Current = ((nowMs - _audioAt <= 400) ? _audio : RgbAudio.Silent);
			}
			RgbOutput[] array2 = new RgbOutput[_devices.Length];
			Rgb8[][] frames = new Rgb8[_devices.Length][];
			for (int j = 0; j < _devices.Length; j++)
			{
				RenderDevice renderDevice = _devices[j];
				RgbDevicePlan plan = RgbResolver.Resolve(scene, renderDevice, (input.Paused && (object)_transition == null) ? RgbPolicy.HoldGame : RgbPolicy.Animate, true, 30);
				RgbLedPoint[] array3 = RgbLedMap.Map(renderDevice, scene, j);
				array2[j] = RgbRenderer.Compose(plan, scene, array3, num, true, new Rgb8[renderDevice.LedCount], _last[j], inputVersion);
				frames[j] = ((array2[j].Kind == RgbOutputKind.Off) ? new Rgb8[renderDevice.LedCount] : array2[j].Frame);
				if (frames[j].Length != renderDevice.LedCount)
				{
					throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAL());
				}
			}
			if (Enumerable.Range(0, _devices.Length).Any((int i) => _last[i] == null || !frames[i].AsSpan().SequenceEqual((_last[i].Kind == RgbOutputKind.Off) ? new Rgb8[_devices[i].LedCount] : _last[i].Frame)))
			{
				if (!Permitted())
				{
					return 1000;
				}
				_session.Write(frames, ++_frameSequence);
				_frames++;
				_attempts = 0;
			}
			_last = array2;
			_renderVersion = inputVersion;
			_powerOn = flag;
			_maxLatency = Math.Max(_maxLatency, _o.Clock.NowMs - nowMs);
			_nextFrame = Math.Max(nowMs + 34, _o.Clock.NowMs);
			if (_o.Clock.NowMs >= _logAt)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAl() + _frames + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAM() + 30 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAm() + _maxLatency + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAN() + input.Epoch);
				_logAt = _o.Clock.NowMs + 60000;
			}
			State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH());
			if (_shutdown && (object)_transition == null && !flag)
			{
				_shutdownDone.Set();
			}
			return (int)(flag3 ? Math.Max(1L, _nextFrame - _o.Clock.NowMs) : 1000);
		}
		catch (Exception ex)
		{
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAn() + (ex as AuraDramException)?.Stage + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAO() + ((ex as AuraDramException)?.NativeHResult ?? ex.HResult) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nM() + ex);
			_fault = Permitted();
			_scanned = true;
			string state = (_fault ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
			string issue = ((!_fault) ? null : ((!(ex is AuraDramException ex2) || !(ex2.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAo())) ? ((ex is AuraDramException ex3 && ex3.Stage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiK()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAg()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzZ()));
			State(state, issue);
			try
			{
				CloseSession();
			}
			catch (Exception ex4)
			{
				HasUnconfirmedRelease = true;
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAP() + ex4);
			}
			_shutdownDone.Set();
			return 1000;
		}
	}

	public void Dispose()
	{
		_stop = true;
		_permissionWatch?.Dispose();
		RevokeSession();
		_kick.Set();
		if (_o.Manual)
		{
			CloseSession();
			return;
		}
		Thread thread = _thread;
		if (thread != null && !thread.Join(11000))
		{
			try
			{
				Volatile.Read(ref _session)?.Abort();
			}
			catch (Exception ex)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAp() + ex);
			}
			if (!_thread.Join(2500))
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAQ());
			}
		}
	}

	private static void ValidateCoverage(AuraDramInfo[] info, Inputs input)
	{
		if (((uint)input.Scope & 0xFFFFFFFCu) != 0 || (input.ExpectedModules > 0 && info.Count((AuraDramInfo d) => d.Type == 458752) != input.ExpectedModules) || (((uint)input.Scope & (true ? 1u : 0u)) != 0 && !info.Any(delegate(AuraDramInfo d)
		{
			uint type = d.Type;
			return (type == 65536 || type == 69632) ? true : false;
		})) || (((uint)input.Scope & 2u) != 0 && !info.Any((AuraDramInfo d) => d.Type == 131072)))
		{
			throw new AuraDramException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAq() + input.Scope + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAR() + input.ExpectedModules + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAr() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), info.Select((AuraDramInfo d) => d.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + d.Type.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC()))));
		}
	}
}
