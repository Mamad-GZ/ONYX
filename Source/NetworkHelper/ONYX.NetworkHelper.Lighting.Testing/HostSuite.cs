using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HostSuite : IRgbSelftestSuite
{
	private sealed class SchedulingDevice : IRgbDevice, IRgbPortControl, IRgbFrameOutcomeSource
	{
		private readonly HoldGate _hold;

		private readonly FakeClock _clock;

		public DeviceHealthState State = DeviceHealthState.Active;

		public int Applies;

		public int ApplyCostMs;

		public int Closes;

		public Action? BeforeApply;

		public bool FailHealthOnApply;

		public RgbOutput? Last;

		public RgbFrameOutcome Result = RgbFrameOutcome.CompletedChanged;

		public string Id { get; }

		public RgbFamily Family => RgbFamily.AuraUsb;

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "asus";

		public string Name => "Scheduling simulator";

		public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

		public IReadOnlyList<RgbZone> Zones { get; init; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 1)
		};

		public IRgbPortControl Port => this;

		public DeviceHealthState Health => State;

		public string FieldLine => "simulated-scheduling";

		public SchedulingDevice(string id, HoldGate hold, FakeClock clock)
		{
			Id = id;
			_hold = hold;
			_clock = clock;
		}

		public bool BeginBurst(long revision)
		{
			return _hold.TryBeginBurst(Id, revision);
		}

		public void EndBurst()
		{
		}

		public void Apply(RgbOutput output)
		{
			BeforeApply?.Invoke();
			Applies++;
			Last = output;
			_clock.Advance(ApplyCostMs);
			if (FailHealthOnApply)
			{
				State = DeviceHealthState.Disabled;
			}
		}

		public RgbFrameOutcome TakeFrameOutcome()
		{
			return Result;
		}

		public void Reinit(RgbReinitReason reason)
		{
		}

		public void Close()
		{
			Closes++;
		}
	}

	private sealed class CohortFixtureDevice : IRgbDevice, IRgbPortControl
	{
		private readonly FakeClock _clock;

		private readonly HoldGate? _hold;

		public readonly List<byte> Values = new List<byte>();

		public readonly List<long> At = new List<long>();

		public readonly List<RgbOutput> Outputs = new List<RgbOutput>();

		public Action? OnApply;

		public int CostMs;

		public bool Throw;

		public string Id { get; }

		public RgbFamily Family => RgbFamily.EneDram;

		public RgbBusKind Bus => RgbBusKind.Smbus;

		public string Brand => "simulated";

		public string Name => "RAM cohort fixture";

		public RgbDeviceCaps Caps { get; }

		public IReadOnlyList<RgbZone> Zones { get; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 1)
		};

		public IRgbPortControl Port => this;

		public DeviceHealthState Health => DeviceHealthState.Active;

		public string FieldLine => "simulated-cohort";

		public CohortFixtureDevice(string id, FakeClock clock, HoldGate? hold = null, int fps = 30)
		{
			Id = id;
			_clock = clock;
			_hold = hold;
			Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, fps, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		}

		public bool BeginBurst(long revision)
		{
			return _hold?.TryBeginBurst(Id, revision) ?? true;
		}

		public void EndBurst()
		{
		}

		public void Apply(RgbOutput output)
		{
			if (Throw)
			{
				throw new InvalidOperationException("simulated-cohort-fault");
			}
			At.Add(_clock.NowMs);
			Outputs.Add(output);
			Values.Add((byte)((output.Frame.Length != 0) ? output.Frame[0].R : 0));
			OnApply?.Invoke();
			_clock.Advance(CostMs);
		}

		public void Reinit(RgbReinitReason reason)
		{
		}

		public void Close()
		{
		}
	}

	private sealed class PendingReinitDevice : IRgbDevice, IRgbPortControl
	{
		private readonly HoldGate _hold;

		public Action? OnBegin;

		public Action<RgbReinitReason>? OnReinit;

		public int Ends;

		public string Id { get; }

		public RgbFamily Family => RgbFamily.AuraUsb;

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "asus";

		public string Name => "Pending reinit simulator";

		public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

		public IReadOnlyList<RgbZone> Zones { get; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 1)
		};

		public IRgbPortControl Port => this;

		public DeviceHealthState Health => DeviceHealthState.Active;

		public string FieldLine => "simulated-pending-reinit";

		public List<string> Journal { get; } = new List<string>();

		public PendingReinitDevice(string id, HoldGate hold)
		{
			Id = id;
			_hold = hold;
		}

		public bool BeginBurst(long revision)
		{
			bool flag = _hold.TryBeginBurst(Id, revision);
			if (flag)
			{
				Action? onBegin = OnBegin;
				if (onBegin == null)
				{
					return flag;
				}
				onBegin();
			}
			return flag;
		}

		public void EndBurst()
		{
			Ends++;
		}

		public void Apply(RgbOutput output)
		{
			Journal.Add("Apply");
		}

		public void Reinit(RgbReinitReason reason)
		{
			Journal.Add(reason.ToString());
			OnReinit?.Invoke(reason);
		}

		public void Close()
		{
		}
	}

	private sealed class TestBeat(Action callback) : IDisposable
	{
		public bool Disposed;

		public Action Callback { get; } = callback;

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private sealed class MaintenanceFixtureDevice : IRgbDevice, IRgbPortControl
	{
		private readonly HoldGate _hold;

		public int Applies;

		public RgbOutput? Last;

		public string Id => "maintenance-fixture";

		public RgbFamily Family => RgbFamily.CorsairCommanderCore;

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "corsair";

		public string Name => "Maintenance fixture";

		public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 10, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 0, StreamKeepAlive: false, 5000);

		public IReadOnlyList<RgbZone> Zones { get; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 1)
		};

		public IRgbPortControl Port => this;

		public DeviceHealthState Health => DeviceHealthState.Active;

		public string FieldLine => "simulated-maintenance";

		public MaintenanceFixtureDevice(HoldGate hold)
		{
			_hold = hold;
		}

		public bool BeginBurst(long revision)
		{
			return _hold.TryBeginBurst(Id, revision);
		}

		public void EndBurst()
		{
		}

		public void Apply(RgbOutput output)
		{
			Applies++;
			Last = output;
		}

		public void Reinit(RgbReinitReason reason)
		{
		}

		public void Close()
		{
		}
	}

	private sealed class World
	{
		public readonly RgbTrace T = new RgbTrace();

		public readonly FakeClock C = new FakeClock(1000000L);

		public readonly SimHidEnumerator Hid = new SimHidEnumerator();

		public IHidEnumerator? HidOverride;

		public Func<IRgbUsbRecoveryBackend>? UsbRecoveryFactory;

		public readonly List<HidCandidate> AuraCands = new List<HidCandidate>();

		public readonly List<SimHidBackend> Auras = new List<SimHidBackend>();

		public SimGpuI2cBackend? Nv;

		public IGpuI2cBackend? NvOverride;

		public readonly List<long> NvWriteTimes = new List<long>();

		public readonly MemStore Store = new MemStore();

		public readonly FakeKill Kill = new FakeKill();

		public readonly FakeBreaker Breaker = new FakeBreaker();

		public IRgbCrashBreaker? BreakerOverride;

		public readonly RgbNativeIoState NativeIoState = new RgbNativeIoState();

		public readonly FakeConflicts Conflicts;

		public readonly FakeCloser Closer = new FakeCloser();

		public readonly FakePower Power = new FakePower();

		public readonly FakeArrival Arrival = new FakeArrival();

		public SmbiosInfo Smbios = OwnerSmbios;

		public Func<SmbusDimmGen, ISmbusBackend?>? SmbusBackend;

		public Func<ISmbusMutex?>? SmbusMutex;

		public Func<ISmbusTimerScope?>? SmbusTimer;

		public RgbHost Host;

		public LianLiSimDongle? LianLi;

		public Func<bool>? LianLiServiceProbe;

		public Func<Action, IDisposable?>? Every;

		public Func<Func<bool>, IRgbClock, Action<string>, string>? StorageIdentityRunner;

		public Func<IS40GIdentitySource?>? StorageControlSource;

		public int NvCalls => Nv?.CallCount ?? 0;

		public int NvWrites
		{
			get
			{
				SimGpuI2cBackend? nv = Nv;
				if (nv == null)
				{
					return 0;
				}
				return Enumerable.Count(nv.Calls, ((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Kind == GpuOpKind.RawWrite);
			}
		}

		public World()
		{
			Conflicts = new FakeConflicts(T);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public SimHidBackend AddAura(ushort pid, string container)
		{
			string path = "\\\\?\\hid#vid_0b05&pid_" + pid.ToString("x4") + "&mi_02#7&2f1a" + pid.ToString("x4") + "&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}";
			HidCandidate hidCandidate = new HidCandidate(path, 2821, pid, 2, 65394, 161, 65, 65, 0, container, "");
			SimHidBackend simHidBackend = Hid.Add(T, hidCandidate);
			AuraCands.Add(hidCandidate);
			Auras.Add(simHidBackend);
			simHidBackend.OnOutput = AuraResponder(Auras.Count - 1, null);
			return simHidBackend;
		}

		public Action<byte[]> AuraResponder(int i, Action<byte[]>? extra)
		{
			return (byte[] pkt) =>
			{
				SimHidBackend simHidBackend = Auras[i];
				if (pkt.Length >= 2 && pkt[0] == 236)
				{
					if (pkt[1] == 130)
					{
						simHidBackend.InputQueue.Enqueue(FwReply("AULA3-6K75-0207"));
					}
					if (pkt[1] == 176)
					{
						simHidBackend.InputQueue.Enqueue(CfgReply(3, 4, 1));
					}
				}
				extra?.Invoke(pkt);
			};
		}

		public void AddBlackwell()
		{
			Nv = new SimGpuI2cBackend(T);
			GpuQuad.TryParse("10DE:2C05:1458:4181", out var q);
			GpuBusInfo gpuBusInfo = Nv.AddBus(0, -1, q);
			Nv.SetRawReply(gpuBusInfo.Key, 117, new byte[4] { 1, 1, 1, 0 });
			SimGpuResponder inner = Nv.Responders[(gpuBusInfo.Key, 117)];
			FakeClock clock = C;
			List<long> times = NvWriteTimes;
			Nv.Responders[(gpuBusInfo.Key, 117)] = delegate(in GpuOp op, Span<byte> into)
			{
				if (op.Kind == GpuOpKind.RawWrite)
				{
					times.Add(clock.NowMs);
				}
				return inner(in op, into);
			};
		}

		public RgbHost Start()
		{
			Host = RgbHost.CreateForTest(new RgbHostDeps
			{
				Clock = C,
				HidEnumerator = (HidOverride ?? Hid),
				UsbRecoveryFactory = UsbRecoveryFactory,
				NvBackend = (NvOverride ?? Nv),
				SmbusBackend = SmbusBackend,
				SmbusMutex = SmbusMutex,
				SmbusTimer = SmbusTimer,
				Store = Store,
				Power = Power,
				Arrival = Arrival,
				Conflicts = Conflicts,
				Closer = Closer,
				Kill = Kill,
				Breaker = (BreakerOverride ?? Breaker),
				NativeIoState = NativeIoState,
				Smbios = () => Smbios,
				LianLi = ((LianLi == null) ? null : ((Func<ILianLiDongleSource>)(() => LianLi))),
				LianLiServicePresent = LianLiServiceProbe,
				Every = (Every ?? ((Func<Action, IDisposable>)((Action _) => (IDisposable?)null))),
				StorageIdentityRunner = StorageIdentityRunner,
				StorageControlSource = StorageControlSource
			});
			return Host;
		}

		public void Lease(bool game = false, bool gpuBusy = false)
		{
			Host.Status(new RgbLeaseDto
			{
				Game = game,
				GpuBusy = gpuBusy
			});
		}

		public void Pump()
		{
			Host.PumpForTest();
		}

		public void Run(int ms, int step, bool lease = true, bool game = false, bool gpuBusy = false)
		{
			for (int i = 0; i < ms; i += step)
			{
				C.Advance(step);
				if (lease)
				{
					Lease(game, gpuBusy);
				}
				Pump();
			}
		}

		public RgbHostDevice? Dev(string id)
		{
			return Host.Engine.Devices.FirstOrDefault((RgbHostDevice d) => d.Id == id);
		}
	}

	private sealed class MemStore : IRgbStateStore
	{
		public RgbStoredState State = new RgbStoredState(null, Configured: false, RamConsent: false);

		public int Saves;

		public int Flushes;

		public bool Persistent => true;

		public RgbStoredState Load()
		{
			return State;
		}

		public void SaveDebounced(RgbStoredState s)
		{
			State = s;
			Saves++;
		}

		public void Flush()
		{
			Flushes++;
		}
	}

	private sealed class FakeKill : IRgbKillSwitch
	{
		public bool AllOff { get; set; }

		public bool NoSmbus { get; set; }

		public bool NoNvapi { get; set; }

		public bool NoHid { get; set; }
	}

	private sealed class FakeBreaker : IRgbCrashBreaker
	{
		public int IoMarks;

		public int CleanStops;

		public bool Tripped { get; set; }

		public void MarkIoActive()
		{
			IoMarks++;
		}

		public void MarkCleanStop()
		{
			CleanStops++;
		}
	}

	private sealed class FakeConflicts : IRgbConflictSource
	{
		private readonly RgbTrace _t;

		public readonly HashSet<string> Processes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public readonly HashSet<string> Services = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public int Calls;

		public bool Throw;

		public bool Complete = true;

		public FakeConflicts(RgbTrace t)
		{
			_t = t;
		}

		public RgbConflictSnapshot Snapshot()
		{
			Calls++;
			_t.Add("conflict-scan");
			if (Throw)
			{
				throw new InvalidOperationException("simulated snapshot failure");
			}
			return new RgbConflictSnapshot(new HashSet<string>(Processes, StringComparer.OrdinalIgnoreCase), new HashSet<string>(Services, StringComparer.OrdinalIgnoreCase), OpenRgbPort: false, Complete);
		}
	}

	private sealed class FakeCloser : IRgbConflictCloser
	{
		public readonly List<int> Calls = new List<int>();

		public RgbCloseResultDto Close(int closeId)
		{
			Calls.Add(closeId);
			return new RgbCloseResultDto
			{
				Found = new List<string> { "LightingService" },
				Stopped = new List<string> { "LightingService" },
				Terminated = new List<string>(),
				CameBack = false
			};
		}
	}

	private sealed class FakePower : IRgbPowerEvents, IDisposable
	{
		public event Action<RgbPowerEvent>? Changed;

		public void Start()
		{
		}

		public void Fire(RgbPowerEvent e)
		{
			Changed?.Invoke(e);
		}

		public void Dispose()
		{
		}
	}

	private sealed class FakeArrival : IRgbDeviceArrival, IDisposable
	{
		public event Action<string, bool>? Changed;

		public void Start()
		{
		}

		public void Fire(string path, bool arrived)
		{
			Changed?.Invoke(path, arrived);
		}

		public void Dispose()
		{
		}
	}

	private sealed class PowerFaultFiles(MemFileOps inner) : IRgbFileOps
	{
		public bool ThrowWrites;

		public bool BadReadback;

		public bool DropWrites;

		public bool Exists(string path)
		{
			return inner.Exists(path);
		}

		public string? ReadText(string path)
		{
			if (!(path == "rgb\\breaker.json") || !BadReadback)
			{
				return inner.ReadText(path);
			}
			return "unverified";
		}

		public bool EnsureSecureFolder(string path)
		{
			return inner.EnsureSecureFolder(path);
		}

		public void WriteAtomic(string path, string text)
		{
			if (path == "rgb\\breaker.json")
			{
				if (ThrowWrites)
				{
					throw new IOException("fixture marker write failed");
				}
				if (DropWrites)
				{
					return;
				}
			}
			inner.WriteAtomic(path, text);
		}
	}

	private sealed class PowerNativeIo(bool cancelCompletes) : IHidOverlappedIo
	{
		public int Cancels;

		public bool? FreeMemory;

		public HidIoStart Begin(HidIoKind kind, nint buffer, int length)
		{
			return HidIoStart.Pending;
		}

		public bool Wait(int timeoutMs)
		{
			if (Cancels > 0)
			{
				return cancelCompletes;
			}
			return false;
		}

		public void Cancel()
		{
			Cancels++;
		}

		public bool Result(out int transferred)
		{
			transferred = 0;
			return false;
		}

		public bool SetFeature(nint buffer, int length, out int error)
		{
			error = 31;
			return false;
		}

		public void Close(bool freeMemory)
		{
			FreeMemory = freeMemory;
		}
	}

	private sealed class RuntimeFixtureDevice : IRgbDevice, IRgbPortControl, IRgbFrameOutcomeSource
	{
		public RgbFrameOutcome Result = RgbFrameOutcome.CompletedChanged;

		public string? ThrowStage;

		public int Applies;

		public int Ends;

		public string Id { get; }

		public RgbFamily Family { get; }

		public RgbBusKind Bus => RgbBusKind.Hid;

		public string Brand => "fixture";

		public string Name => "Runtime fixture";

		public string FieldLine => "fixture";

		public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

		public IReadOnlyList<RgbZone> Zones { get; } = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 1)
		};

		public IRgbPortControl Port => this;

		public DeviceHealthState Health => DeviceHealthState.Active;

		public List<RgbReinitReason> Reinits { get; } = new List<RgbReinitReason>();

		public RuntimeFixtureDevice(string id, RgbFamily family)
		{
			Id = id;
			Family = family;
		}

		private void MaybeThrow(string stage)
		{
			if (ThrowStage == stage)
			{
				throw new InvalidOperationException("private failure text");
			}
		}

		public bool BeginBurst(long revision)
		{
			MaybeThrow("begin");
			return true;
		}

		public void EndBurst()
		{
			Ends++;
			MaybeThrow("end");
		}

		public void Apply(RgbOutput output)
		{
			MaybeThrow("apply");
			Applies++;
		}

		public void Reinit(RgbReinitReason reason)
		{
			MaybeThrow("reinit");
			Reinits.Add(reason);
		}

		public RgbFrameOutcome TakeFrameOutcome()
		{
			return Result;
		}

		public void Close()
		{
		}
	}

	private sealed class DiagnosticFaultClock : IRgbClock
	{
		public long NowMs
		{
			get
			{
				throw new InvalidOperationException("diagnostic clock fixture");
			}
		}

		public DateTime UtcNow => DateTime.UnixEpoch;

		public void Sleep(int ms)
		{
			throw new InvalidOperationException("diagnostics must not sleep");
		}
	}

	private sealed class RecoveryBackend : IRgbUsbRecoveryBackend
	{
		internal int Calls;

		internal int Cycles;

		internal Action? Before;

		internal Action? After;

		internal string? Failure;

		public UsbRecoveryResult Recover(HidCandidate target, Func<bool> permitted, Func<string?> beforeCycle)
		{
			Calls++;
			Before?.Invoke();
			if (!permitted())
			{
				return new UsbRecoveryResult(Attempted: false, Completed: false, "admission_changed");
			}
			string text = beforeCycle();
			if (text != null)
			{
				return new UsbRecoveryResult(Attempted: false, Completed: false, text);
			}
			if (!permitted())
			{
				return new UsbRecoveryResult(Attempted: false, Completed: false, "admission_changed");
			}
			Cycles++;
			After?.Invoke();
			if (Failure != null)
			{
				return new UsbRecoveryResult(Attempted: true, Completed: false, Failure, 5);
			}
			return new UsbRecoveryResult(Attempted: true, Completed: true);
		}
	}

	private sealed class RecoveryEnumerator(IHidEnumerator original) : IHidEnumerator
	{
		internal SimHidBackend? Returned;

		internal bool Missing;

		public IReadOnlyList<HidCandidate> Enumerate()
		{
			if (!Missing)
			{
				if (Returned != null)
				{
					return new HidCandidate[1] { Returned.Info };
				}
				return original.Enumerate();
			}
			return Array.Empty<HidCandidate>();
		}

		public IHidBackend Open(in HidCandidate c)
		{
			if (Returned != null)
			{
				return Returned;
			}
			return original.Open(in c);
		}

		IHidBackend IHidEnumerator.Open(in HidCandidate c)
		{
			return Open(in c);
		}
	}

	private sealed class HubIo : IUsbHubIo, IDisposable
	{
		internal bool Pending;

		internal bool FailBegin;

		internal bool ResultOk = true;

		internal bool Disposed;

		internal int ResultError;

		internal int Count = 8;

		internal int Calls;

		internal int Cancels;

		internal int LastInput;

		internal int LastOutput;

		internal readonly Queue<bool> Waits = new Queue<bool>();

		internal Action<nint>? Fill;

		public bool Begin(uint code, nint buffer, int input, int output, out bool pending, out int error)
		{
			Calls++;
			LastInput = input;
			LastOutput = output;
			Fill?.Invoke(buffer);
			pending = Pending;
			error = (FailBegin ? 5 : 0);
			return !FailBegin;
		}

		public bool Wait(int ms)
		{
			if (Waits.Count > 0)
			{
				return Waits.Dequeue();
			}
			return false;
		}

		public void Cancel()
		{
			Cancels++;
		}

		public bool Result(out int transferred, out int error)
		{
			transferred = Count;
			error = ResultError;
			return ResultOk;
		}

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private sealed class LifecyclePortDevice : IRgbDevice
	{
		private readonly SchedulingDevice _inner;

		private readonly RgbBusKind _bus;

		public readonly List<RgbOutput> Outputs = new List<RgbOutput>();

		public string Id => _inner.Id;

		public RgbFamily Family
		{
			get
			{
				if (_bus != RgbBusKind.Smbus)
				{
					return _inner.Family;
				}
				return RgbFamily.EneDram;
			}
		}

		public RgbBusKind Bus => _bus;

		public string Brand => _inner.Brand;

		public string Name => _inner.Name;

		public RgbDeviceCaps Caps { get; }

		public IReadOnlyList<RgbZone> Zones => _inner.Zones;

		public IRgbPortControl Port => _inner.Port;

		public string FieldLine => _inner.FieldLine;

		public LifecyclePortDevice(SchedulingDevice inner, bool readOnly = false, RgbBusKind? bus = null)
		{
			_inner = inner;
			_bus = bus ?? inner.Bus;
			Caps = new RgbDeviceCaps((_bus == RgbBusKind.Smbus) ? RgbClass.SmbusRam : RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, readOnly);
		}

		public void Apply(RgbOutput output)
		{
			Outputs.Add(output);
			_inner.Apply(output);
		}

		public void Reinit(RgbReinitReason reason)
		{
			_inner.Reinit(reason);
		}

		public void Close()
		{
			_inner.Close();
		}
	}

	private const string AsusMfr = "ASUSTeK COMPUTER INC.";

	private const string OwnerBoard = "ROG STRIX Z890-F GAMING WIFI";

	private const string OwnerQuad = "10DE:2C05:1458:4181";

	private const string OwnerNvId = "nv:10de:2c05:1458:4181:0:75";

	private const string ContainerA = "{11111111-2222-3333-4444-555555555555}";

	private const string ContainerB = "{66666666-7777-8888-9999-aaaaaaaaaaaa}";

	private const string PlainFw = "AULA3-6K75-0207";

	private static readonly SmbiosInfo OwnerSmbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "ROG STRIX Z890-F GAMING WIFI", new SmbiosMemory("Controller0-ChannelA-DIMM1", "V-Color Technology Inc", "TMXFCL2480838KS-DK", 34, 9), new SmbiosMemory("Controller0-ChannelB-DIMM1", "V-Color Technology Inc", "TMXFCL2480838KS-DK", 34, 9));

	private const string CorsairInfoHex = "1C 1B 00 06 00 00 00 00 05 02 2C 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00";

	private static readonly Rgb8 RamGreen = new Rgb8(0, byte.MaxValue, 0);

	private static readonly Rgb8 RamBlue = new Rgb8(0, 0, byte.MaxValue);

	public string Name => "host";

	public int Order => 70;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static void HostTopologyEvidence(RgbTest t)
	{
		World world = new World();
		world.Start();
		world.Lease();
		world.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		world.Pump();
		SchedulingDevice schedulingDevice = new SchedulingDevice("geometry:fixture", world.Host.Hold, world.C)
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, 12)
				{
					MaxLeds = 300
				}
			}
		};
		RgbHostDevice rgbHostDevice = new RgbHostDevice(schedulingDevice, world.Host.HidLane, world.C);
		world.Host.Engine.EnqueueRegister(rgbHostDevice, null, null);
		world.Pump();
		RgbLedPoint[] points = rgbHostDevice.Points;
		RgbOutput lastComposed = rgbHostDevice.LastComposed;
		Rgb8[] scratch = rgbHostDevice.Scratch;
		int openCount = world.Hid.OpenCount;
		string text = RgbScene.ArgbKey(schedulingDevice.Id, 0);
		RgbSceneDto rgbSceneDto = Scene("static", "#112233", 100, 50, null, 0L);
		Dictionary<string, List<RgbArgbSegmentDto>> dictionary = new Dictionary<string, List<RgbArgbSegmentDto>>();
		error = text;
		dictionary[error] = new List<RgbArgbSegmentDto>
		{
			new RgbArgbSegmentDto
			{
				Offset = 0,
				Count = 3,
				Order = 1
			},
			new RgbArgbSegmentDto
			{
				Offset = 6,
				Count = 3,
				Order = 0,
				Reverse = true
			}
		};
		rgbSceneDto.ArgbSegments = dictionary;
		t.Check("topology-host/geometry-scene-accepted", world.Host.Apply(rgbSceneDto, out status, out error));
		world.C.Advance(100L);
		world.Pump();
		t.Check("topology-host/layout-remaps-and-invalidates-composition", points != rgbHostDevice.Points && lastComposed != rgbHostDevice.LastComposed && !rgbHostDevice.Points[3].Enabled && rgbHostDevice.Points[6].Enabled);
		int ok;
		if (rgbHostDevice.Points.Length == 12 && scratch == rgbHostDevice.Scratch)
		{
			RgbOutput? last = schedulingDevice.Last;
			if (last != null && last.Frame.Length == 12)
			{
				ok = ((schedulingDevice.Last.Frame[3] == Rgb8.Black) ? 1 : 0);
				goto IL_0247;
			}
		}
		ok = 0;
		goto IL_0247;
		IL_0247:
		t.Check("topology-host/layout-preserves-physical-length-and-scratch", (byte)ok != 0);
		t.Check("topology-host/layout-does-not-discover-reopen-or-close", world.Dev(schedulingDevice.Id) == rgbHostDevice && schedulingDevice.Closes == 0 && world.Hid.OpenCount == openCount);
		RgbLedPoint[] points2 = rgbHostDevice.Points;
		rgbSceneDto.ArgbSegments[text].Reverse();
		world.Host.Apply(rgbSceneDto, out status, out error);
		world.C.Advance(100L);
		world.Pump();
		t.Check("topology-host/equivalent-segment-list-order-does-not-remap", points2 == rgbHostDevice.Points && world.Dev(schedulingDevice.Id) == rgbHostDevice && schedulingDevice.Closes == 0);
		RgbSceneDto dto = Scene("static", "#112233", 100, 50, null, 0L);
		world.Host.Apply(dto, out status, out error);
		world.C.Advance(100L);
		world.Pump();
		t.Check("topology-host/removing-layout-restores-map-without-rescan", rgbHostDevice.Points.All((RgbLedPoint p) => p.Enabled) && rgbHostDevice.Points.Length == 12 && schedulingDevice.Closes == 0 && world.Hid.OpenCount == openCount);
		world.Host.Stop();
		World world2 = new World();
		world2.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world2.Start();
		world2.Lease();
		SchedulingDevice schedulingDevice2 = new SchedulingDevice("geometry:fixture", world2.Host.Hold, world2.C)
		{
			Zones = schedulingDevice.Zones
		};
		RgbHostDevice rgbHostDevice2 = new RgbHostDevice(schedulingDevice2, world2.Host.HidLane, world2.C);
		world2.Host.Engine.EnqueueRegister(rgbHostDevice2, null, null);
		world2.Pump();
		int ok2;
		if (!rgbHostDevice2.Points[3].Enabled && rgbHostDevice2.Points.Length == 12)
		{
			RgbOutput? last2 = schedulingDevice2.Last;
			ok2 = ((last2 != null && last2.Frame.Length == 12) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("topology-host/new-device-uses-restored-layout-at-register", (byte)ok2 != 0);
		world2.Host.Stop();
	}

	private static void StorageWorkerEvidence(RgbTest t)
	{
		World world = new World();
		S40GControlFixtureSource source = new S40GControlFixtureSource(world.C)
		{
			UseAdmission = true
		};
		world.StorageControlSource = () => source;
		world.Start();
		world.Lease();
		world.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		world.Host.Engine.StepForTest();
		t.Check("storage-host/control-identity-is-on-independent-storage-lane", world.Host.StorageLane.HasWork && world.Host.StorageLane != world.Host.HidLane && world.Host.Lanes.Contains(world.Host.StorageLane));
		world.Pump();
		S40GControlFixtureSource.Io io = source.Ios.Single();
		RgbHostDevice rgbHostDevice = world.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.S40G);
		t.Check("storage-host/verified-device-registers-on-own-lane-without-ram-consent", rgbHostDevice.Lane == world.Host.StorageLane && io.Reads == 160 && io.Writes == 4 && !world.Host.Consent && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == 1);
		int reads = io.Reads;
		int writes = io.Writes;
		world.Conflicts.Complete = false;
		world.C.Advance(250L);
		rgbHostDevice.Lane.Publish(rgbHostDevice.Id, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = world.Host.Revision + 1
		});
		rgbHostDevice.Lane.PumpOnce();
		t.Check("storage-host/incomplete-fresh-owner-refuses-output", io.Writes == writes && rgbHostDevice.Deferred > 0 && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Deferred) > 0);
		world.Conflicts.Complete = true;
		world.Conflicts.Processes.Add("SignalRgb");
		world.C.Advance(250L);
		rgbHostDevice.Lane.Publish(rgbHostDevice.Id, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = world.Host.Revision + 2
		});
		rgbHostDevice.Lane.PumpOnce();
		t.Check("storage-host/fresh-known-owner-refuses-output", io.Writes == writes);
		world.Conflicts.Processes.Clear();
		int calls = world.Conflicts.Calls;
		rgbHostDevice.Lane.Publish(rgbHostDevice.Id, new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = world.Host.Revision + 3
		});
		world.C.Advance(250L);
		rgbHostDevice.Lane.PumpOnce();
		t.Check("storage-host/one-fresh-owner-census-per-two-packet-burst", world.Conflicts.Calls == calls + 1);
		t.Check("storage-host/owner-exit-does-not-reopen-or-repeat-identity", io.Reads == reads && source.Ios.Count == 1 && io.Writes == writes + 2);
		world.Host.Stop();
		t.Check("storage-host/stop-closes-own-handle-once-without-io", io.DisposeCount == 1 && io.Writes == writes + 2);
		ManualResetEventSlim entered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				World world2 = new World();
				S40GControlFixtureSource blockingSource = new S40GControlFixtureSource(world2.C);
				blockingSource.BeforeIo = (S40GRequest request) =>
				{
					if (!entered.IsSet)
					{
						entered.Set();
						release.Wait(2000);
					}
				};
				world2.StorageControlSource = () => blockingSource;
				world2.Start();
				world2.Lease();
				world2.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out status, out error);
				world2.Host.Engine.StepForTest();
				Task<int> task = Task.Run((Func<int>)world2.Host.StorageLane.PumpOnce);
				try
				{
					t.Check("storage-host/independent-worker-fixture-active", entered.Wait(1000));
					SchedulingDevice schedulingDevice = new SchedulingDevice("storage-fast-hid", world2.Host.Hold, world2.C);
					RgbHostDevice device = new RgbHostDevice(schedulingDevice, world2.Host.HidLane, world2.C);
					world2.Host.HidLane.Add(device);
					world2.Host.HidLane.Publish(schedulingDevice.Id, new RgbOutput
					{
						Revision = 1L
					});
					world2.Host.HidLane.PumpOnce();
					t.Check("storage-host/slow-storage-cannot-block-hid-frame", schedulingDevice.Applies == 1 && !release.IsSet && !task.IsCompleted);
				}
				finally
				{
					release.Set();
					task.Wait(1000);
					world2.Pump();
					world2.Host.Stop();
				}
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (entered != null)
			{
				((IDisposable)entered).Dispose();
			}
		}
	}

	private void HidRecovery(RgbTest t)
	{
		World world = Prepared(out var backend);
		Fail(world, backend);
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		int ok;
		if (rgbHostDevice.Health == DeviceHealthState.Disabled)
		{
			HidPort? hidPort = rgbHostDevice.HidPort;
			ok = ((hidPort != null && hidPort.TerminalFailure == TxResult.BusError) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("hid-recovery/io-fault-latched", (byte)ok != 0);
		string text = RgbFieldLog.StatsLine(world.Host.Engine.Devices, world.Host.Lanes, "animate");
		t.Check("hid-recovery/stalled-counter-logs-current-fault", text.Contains("health=Disabled") && text.Contains("hid_failure=BusError") && text.Contains("yield=none") && text.Contains("owner_hold=none") && text.Contains("checked=1"));
		int openCount = world.Hid.OpenCount;
		int callCount = backend.CallCount;
		world.Host.Discovery.BeginPass();
		world.Host.Discovery.HidPass(null);
		world.Pump();
		t.Check("hid-recovery/ordinary-pass-keeps-latch", world.Hid.OpenCount == openCount && backend.CallCount == callCount && world.Dev("aura:1aa6:0") == rgbHostDevice);
		backend.FailAll = false;
		int count = backend.OutputLog.Count;
		Rescan(world);
		RgbHostDevice rgbHostDevice2 = world.Dev("aura:1aa6:0");
		byte[][] array = backend.OutputLog.Skip(count).ToArray();
		int ok2;
		if (world.Hid.OpenCount == openCount + 1 && rgbHostDevice2 != null && rgbHostDevice != rgbHostDevice2)
		{
			HidPort? hidPort2 = rgbHostDevice2.HidPort;
			if (hidPort2 != null && hidPort2.Promoted && rgbHostDevice2.Health == DeviceHealthState.Active)
			{
				ok2 = (rgbHostDevice.Removed ? 1 : 0);
				goto IL_01cd;
			}
		}
		ok2 = 0;
		goto IL_01cd;
		IL_01cd:
		t.Check("hid-recovery/rescan-new-promoted-port", (byte)ok2 != 0);
		t.Check("hid-recovery/reidentify-before-color", array.Length == 16 && array[0][1] == 130 && array[1][1] == 176 && array.Skip(2).All((byte[] p) =>
		{
			byte b = p[1];
			return (b == 53 || b == 64) ? true : false;
		}));
		int ok3;
		if (rgbHostDevice.Health == DeviceHealthState.Disabled)
		{
			HidPort? hidPort3 = rgbHostDevice.HidPort;
			ok3 = ((hidPort3 != null && hidPort3.TerminalFailure == TxResult.BusError) ? 1 : 0);
		}
		else
		{
			ok3 = 0;
		}
		t.Check("hid-recovery/old-terminal-latch-remains", (byte)ok3 != 0);
		backend.FailAll = true;
		world.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out RgbStatusDto _, out string error);
		world.Pump();
		openCount = world.Hid.OpenCount;
		callCount = backend.CallCount;
		Rescan(world, 10001);
		t.Check("hid-recovery/cooldown-no-open-or-io", world.Hid.OpenCount == openCount && backend.CallCount == callCount);
		World world2 = Prepared(out var backend2);
		Fail(world2, backend2);
		RgbHostDevice rgbHostDevice3 = world2.Dev("aura:1aa6:0");
		int openCount2 = world2.Hid.OpenCount;
		int count2 = backend2.OutputLog.Count;
		Rescan(world2);
		Rescan(world2);
		t.Check("hid-recovery/persistent-two-identities-only", world2.Hid.OpenCount == openCount2 + 2 && backend2.OutputLog.Count == count2 && world2.Dev("aura:1aa6:0") == rgbHostDevice3 && rgbHostDevice3.Health == DeviceHealthState.Disabled);
		openCount = world2.Hid.OpenCount;
		callCount = backend2.CallCount;
		Rescan(world2);
		Rescan(world2);
		t.Check("hid-recovery/session-budget-no-further-io", world2.Hid.OpenCount == openCount && backend2.CallCount == callCount);
		World world3 = Prepared(out var backend3);
		Fail(world3, backend3);
		world3.Conflicts.Services.Add("LightingService");
		openCount = world3.Hid.OpenCount;
		callCount = backend3.CallCount;
		Rescan(world3);
		t.Check("hid-recovery/owner-present-no-open-or-io", world3.Hid.OpenCount == openCount && backend3.CallCount == callCount);
		world3.Conflicts.Services.Clear();
		world3.Conflicts.Complete = false;
		Rescan(world3);
		t.Check("hid-recovery/unknown-ownership-no-open-or-io", world3.Hid.OpenCount == openCount && backend3.CallCount == callCount);
		world3.Conflicts.Complete = true;
		backend3.FailAll = false;
		Rescan(world3);
		world3.Run(3500, 250);
		Rescan(world3);
		int ok4;
		if (world3.Hid.OpenCount == openCount + 1)
		{
			RgbHostDevice? rgbHostDevice4 = world3.Dev("aura:1aa6:0");
			ok4 = ((rgbHostDevice4 != null && rgbHostDevice4.Health == DeviceHealthState.Active) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("hid-recovery/refused-owner-does-not-spend-budget", (byte)ok4 != 0);
		World world4 = Prepared(out var backend4);
		Fail(world4, backend4);
		backend4.FailAll = false;
		world4.Conflicts.Services.Add("LightingService");
		world4.Host.Engine.EnqueueScanAt(world4.C.NowMs);
		world4.Pump();
		openCount = world4.Hid.OpenCount;
		callCount = backend4.CallCount;
		RgbHostDevice? rgbHostDevice5 = world4.Dev("aura:1aa6:0");
		t.Check("hid-recovery/owner-return-starts-yielded", rgbHostDevice5 != null && rgbHostDevice5.Yielded);
		world4.Conflicts.Services.Clear();
		world4.Host.Engine.EnqueueScanAt(world4.C.NowMs);
		world4.Pump();
		world4.Run(2750, 250);
		t.Check("hid-recovery/owner-clear-settle-no-early-io", world4.Hid.OpenCount == openCount && backend4.CallCount == callCount);
		world4.Run(1000, 250);
		int ok5;
		if (world4.Hid.OpenCount == openCount + 1)
		{
			RgbHostDevice? rgbHostDevice6 = world4.Dev("aura:1aa6:0");
			ok5 = ((rgbHostDevice6 != null && rgbHostDevice6.Health == DeviceHealthState.Active) ? 1 : 0);
		}
		else
		{
			ok5 = 0;
		}
		t.Check("hid-recovery/owner-return-reidentifies-without-rescan", (byte)ok5 != 0);
		World world5 = Prepared(out var backend5);
		Fail(world5, backend5);
		backend5.FailAll = false;
		openCount = world5.Hid.OpenCount;
		world5.Power.Fire(RgbPowerEvent.Suspend);
		world5.Power.Fire(RgbPowerEvent.Resume);
		world5.Run(2750, 250);
		t.Check("hid-recovery/resume-waits-for-settle", world5.Hid.OpenCount == openCount);
		world5.Run(1000, 250);
		int ok6;
		if (world5.Hid.OpenCount == openCount + 1)
		{
			RgbHostDevice? rgbHostDevice7 = world5.Dev("aura:1aa6:0");
			ok6 = ((rgbHostDevice7 != null && rgbHostDevice7.Health == DeviceHealthState.Active) ? 1 : 0);
		}
		else
		{
			ok6 = 0;
		}
		t.Check("hid-recovery/resume-reidentifies-terminal-port", (byte)ok6 != 0);
		World world6 = Prepared(out var backend6);
		world6.Power.Fire(RgbPowerEvent.Suspend);
		world6.Power.Fire(RgbPowerEvent.Resume);
		backend6.FailAll = true;
		world6.Run(3500, 250);
		RgbHostDevice? rgbHostDevice8 = world6.Dev("aura:1aa6:0");
		t.Check("hid-recovery/first-resume-write-can-be-lost", rgbHostDevice8 != null && rgbHostDevice8.Health == DeviceHealthState.Lost);
		backend6.FailAll = false;
		openCount = world6.Hid.OpenCount;
		world6.Run(10000, 250);
		int ok7;
		if (world6.Hid.OpenCount == openCount + 1)
		{
			RgbHostDevice? rgbHostDevice9 = world6.Dev("aura:1aa6:0");
			ok7 = ((rgbHostDevice9 != null && rgbHostDevice9.Health == DeviceHealthState.Active) ? 1 : 0);
		}
		else
		{
			ok7 = 0;
		}
		t.Check("hid-recovery/lost-window-end-recovers-without-arrival", (byte)ok7 != 0);
		t.Check("hid-recovery/governor-and-rejection-are-terminal", !HidRecoveryBudget.Recoverable(RgbFamily.AuraUsb, promoted: true, DeviceHealthState.Disabled, TxResult.RateLimited) && !HidRecoveryBudget.Recoverable(RgbFamily.AuraUsb, promoted: true, DeviceHealthState.Rejected, TxResult.BusError) && !HidRecoveryBudget.Recoverable(RgbFamily.AuraUsb, promoted: false, DeviceHealthState.Lost, TxResult.BusError) && !HidRecoveryBudget.Recoverable(RgbFamily.MysticLight, promoted: true, DeviceHealthState.Disabled, TxResult.BusError));
		World world7 = Prepared(out var backend7);
		byte[] array2 = backend7.OutputLog.First((byte[] p) => p[1] == 64);
		HidPort hidPort4 = world7.Dev("aura:1aa6:0").HidPort;
		for (int num = 0; num < 700; num++)
		{
			hidPort4.Send(HidReportKind.Output, array2);
		}
		t.Check("hid-recovery/actual-governor-terminal-reason", hidPort4.Health == DeviceHealthState.Disabled && hidPort4.TerminalFailure == TxResult.RateLimited);
		openCount = world7.Hid.OpenCount;
		callCount = backend7.CallCount;
		Rescan(world7);
		t.Check("hid-recovery/rescan-never-resets-governor", world7.Hid.OpenCount == openCount && backend7.CallCount == callCount && world7.Dev("aura:1aa6:0").HidPort == hidPort4);
		World world8 = Prepared(out var backend8);
		Fail(world8, backend8);
		backend8.FailAll = false;
		world8.Host.Discovery.HidBus.Close("test persistent bus stop");
		openCount = world8.Hid.OpenCount;
		callCount = backend8.CallCount;
		Rescan(world8);
		t.Check("hid-recovery/rescan-never-resets-bus-stop", world8.Host.Discovery.HidBus.Closed && world8.Hid.OpenCount == openCount && backend8.CallCount == callCount);
		HidRecoveryBudget hidRecoveryBudget = new HidRecoveryBudget();
		HidCandidate previous = world.AuraCands[0];
		t.Check("hid-recovery/changed-descriptor-refused-without-budget", !hidRecoveryBudget.TryBegin(in previous, previous with
		{
			OutputLen = 66
		}, 0L, out int _, out string refused) && refused == "collection_changed" && hidRecoveryBudget.TryBegin(in previous, in previous, 0L, out int attempt2, out error) && attempt2 == 1);
		static void Fail(World w, SimHidBackend simHidBackend)
		{
			simHidBackend.FailAll = true;
			w.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto _, out string _);
			w.Pump();
		}
		static World Prepared(out SimHidBackend reference)
		{
			World world9 = new World();
			reference = world9.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			world9.Start();
			world9.Lease();
			world9.Host.Rescan(out string error2);
			world9.Pump();
			world9.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error2);
			world9.Pump();
			return world9;
		}
		static void Rescan(World w, int advance = 30000)
		{
			w.C.Advance(advance);
			w.Lease();
			w.Host.Rescan(out string _);
			w.Pump();
		}
	}

	private static void LianLiLoopRetry(RgbTest t)
	{
		World world = Pending();
		RgbHostDevice rgbHostDevice = world.Dev("lianli:72ab3c");
		int uploads = world.LianLi.Groups[0].Uploads;
		long num = rgbHostDevice?.RetryAtMs ?? long.MinValue;
		RgbDevicePlan rgbDevicePlan = rgbHostDevice?.Plan;
		t.Check("lianli-retry/native-free-loop-has-no-render-stream", rgbDevicePlan != null && rgbDevicePlan.Kind == RgbOutputKind.Hw && rgbDevicePlan.Fps == 0 && uploads == 2, "uploads=" + uploads + " plan=" + rgbHostDevice?.Plan?.Code);
		t.Check("lianli-retry/unconfirmed-zero-fps-output-wakes-host", num == world.C.NowMs + 3000 && rgbHostDevice != null && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Deferred) == 1);
		world.LianLi.RejectAbove = int.MaxValue;
		if (num > world.C.NowMs)
		{
			world.C.Advance(num - world.C.NowMs - 1);
		}
		world.Lease();
		world.Pump();
		t.Check("lianli-retry/host-does-not-publish-before-cooldown", world.LianLi.Groups[0].Uploads == uploads);
		world.C.Advance(1L);
		world.Lease();
		world.Pump();
		t.Check("lianli-retry/host-republishes-without-scene-edit", world.LianLi.Groups[0].Uploads == uploads + 1 && rgbHostDevice != null && rgbHostDevice.RetryAtMs == long.MinValue && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == 1);
		int uploads2 = world.LianLi.Groups[0].Uploads;
		world.Run(5000, 250);
		t.Check("lianli-retry/confirmed-native-loop-returns-to-idle", world.LianLi.Groups[0].Uploads == uploads2);
		world.Host.Stop();
		World world2 = Pending();
		world2.LianLi.RejectAbove = int.MaxValue;
		world2.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto _, out string _);
		world2.Lease();
		world2.Pump();
		int uploads3 = world2.LianLi.Groups[0].Uploads;
		world2.Run(5000, 250);
		int ok;
		if (world2.LianLi.Groups[0].Uploads == uploads3 && world2.LianLi.Groups[0].LastFrames == 1)
		{
			byte[] raw = world2.LianLi.Groups[0].LastRaw;
			if (raw != null)
			{
				ok = (Enumerable.Range(0, raw.Length / 3).All((int i) => raw[i * 3] == 0 && raw[i * 3 + 1] == byte.MaxValue && raw[i * 3 + 2] == 0) ? 1 : 0);
				goto IL_0329;
			}
		}
		ok = 0;
		goto IL_0329;
		IL_0329:
		t.Check("lianli-retry/latest-static-scene-supersedes-loop-retry", (byte)ok != 0);
		world2.Host.Stop();
		static World Pending()
		{
			World world3 = new World();
			world3.LianLi = new LianLiSimDongle
			{
				RejectAbove = 0
			};
			world3.LianLi.Add(76, 3, 33, 3);
			world3.Start();
			world3.Lease();
			world3.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out string error2);
			world3.Host.Rescan(out error2);
			world3.Pump();
			return world3;
		}
	}

	private static void LifecycleEvidence(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		using RgbHostLane rgbHostLane = new RgbHostLane("stop-external-pump", clock, holdGate, threaded: false);
		ManualResetEventSlim entered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				SchedulingDevice schedulingDevice = new SchedulingDevice("stop-in-flight", holdGate, clock)
				{
					BeforeApply = () =>
					{
						entered.Set();
						release.Wait(2000);
					}
				};
				RgbHostDevice rgbHostDevice = new RgbHostDevice(schedulingDevice, rgbHostLane, clock);
				rgbHostLane.Add(rgbHostDevice);
				rgbHostLane.Publish(rgbHostDevice.Id, new RgbOutput
				{
					Revision = 1L
				});
				Task<int> task = Task.Run((Func<int>)rgbHostLane.PumpOnce);
				try
				{
					t.Check("lifecycle/no-thread-fixture-pump-is-active", entered.Wait(1000));
					long tickCount = Environment.TickCount64;
					t.Check("lifecycle/no-thread-stop-needs-idle-lease-and-is-bounded", !rgbHostLane.Stop(10) && Environment.TickCount64 - tickCount < 500 && schedulingDevice.Closes == 0 && !task.IsCompleted);
					release.Set();
					task.Wait(1000);
					t.Check("lifecycle/no-thread-stop-succeeds-after-native-owner-returns", rgbHostLane.Stop(1000));
					rgbHostDevice.Close();
					rgbHostDevice.Close();
					t.Check("lifecycle/in-flight-handle-closed-once-only-after-pump", schedulingDevice.Closes == 1 && schedulingDevice.Applies == 1);
				}
				finally
				{
					release.Set();
					task.Wait(1000);
				}
				RgbHostLane reentrant = new RgbHostLane("stop-self-pump", clock, holdGate, threaded: false);
				try
				{
					bool unsafeStop = true;
					reentrant.Post(() =>
					{
						unsafeStop = reentrant.Stop(0);
					});
					reentrant.PumpOnce();
					t.Check("lifecycle/reentrant-pump-is-not-proof-of-idle", !unsafeStop && reentrant.Stop(0));
					World world = new World();
					world.Start();
					SchedulingDevice schedulingDevice2 = new SchedulingDevice("pending-registration", world.Host.Hold, world.C);
					RgbHostDevice rgbHostDevice2 = new RgbHostDevice(schedulingDevice2, world.Host.HidLane, world.C);
					world.Host.Engine.EnqueueRegister(rgbHostDevice2, null, null);
					world.Host.Stop();
					t.Check("lifecycle/stopped-engine-drains-unprocessed-register-handles", schedulingDevice2.Closes == 1 && schedulingDevice2.Applies == 0 && rgbHostDevice2.Removed);
					SchedulingDevice schedulingDevice3 = new SchedulingDevice("after-stop-registration", world.Host.Hold, world.C);
					RgbHostDevice rgbHostDevice3 = new RgbHostDevice(schedulingDevice3, world.Host.HidLane, world.C);
					world.Host.Engine.EnqueueRegister(rgbHostDevice3, null, null);
					t.Check("lifecycle/post-stop-handoff-stays-with-discovery-owner-and-closes", schedulingDevice3.Closes == 1 && schedulingDevice3.Applies == 0 && rgbHostDevice3.Removed);
					World racing = new World();
					racing.Start();
					SchedulingDevice[] fresh = (from i in Enumerable.Range(0, 64)
						select new SchedulingDevice("handoff-race:" + i, racing.Host.Hold, racing.C)).ToArray();
					ManualResetEventSlim start = new ManualResetEventSlim();
					try
					{
						Task task2 = Task.Run(() =>
						{
							start.Wait(1000);
							SchedulingDevice[] array = fresh;
							foreach (SchedulingDevice inner in array)
							{
								racing.Host.Engine.EnqueueRegister(new RgbHostDevice(inner, racing.Host.HidLane, racing.C), null, null);
							}
						});
						Task task3 = Task.Run(() =>
						{
							start.Wait(1000);
							racing.Host.Stop();
						});
						start.Set();
						Task.WaitAll(new Task[2] { task2, task3 }, 2000);
						t.Check("lifecycle/concurrent-stop-handoff-never-leaks-or-double-closes", fresh.All((SchedulingDevice d) => d.Closes == 1 && d.Applies == 0));
						World world2 = new World();
						world2.Start();
						world2.Lease();
						SchedulingDevice schedulingDevice4 = new SchedulingDevice("retired-duplicate", world2.Host.Hold, world2.C);
						world2.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice4, world2.Host.HidLane, world2.C), null, null);
						world2.Pump();
						SchedulingDevice schedulingDevice5 = new SchedulingDevice("retired-duplicate", world2.Host.Hold, world2.C);
						world2.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice5, world2.Host.HidLane, world2.C), null, null);
						world2.Host.Engine.StepForTest();
						world2.Host.Stop();
						t.Check("lifecycle/rejected-registration-retirement-survives-lane-stop", schedulingDevice4.Closes == 1 && schedulingDevice5.Closes == 1 && schedulingDevice5.Applies == 0);
						ManualResetEventSlim ioEntered = new ManualResetEventSlim();
						try
						{
							ManualResetEventSlim ioRelease = new ManualResetEventSlim();
							try
							{
								World world3 = new World();
								S40GControlFixtureSource source = new S40GControlFixtureSource(world3.C);
								source.BeforeIo = (S40GRequest _) =>
								{
									if (!ioEntered.IsSet)
									{
										ioEntered.Set();
										ioRelease.Wait(3000);
									}
								};
								world3.StorageControlSource = () => source;
								world3.Start();
								world3.Lease();
								world3.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out RgbStatusDto _, out string _);
								world3.Host.Engine.StepForTest();
								Task<int> task4 = Task.Run((Func<int>)world3.Host.StorageLane.PumpOnce);
								try
								{
									t.Check("lifecycle/storage-identity-native-owner-active", ioEntered.Wait(1000));
									S40GControlFixtureSource.Io io = source.Ios.Single();
									world3.Host.Stop();
									t.Check("lifecycle/host-stop-never-closes-in-flight-storage-handle", io.DisposeCount == 0 && !task4.IsCompleted && io.Writes == 0);
									ioRelease.Set();
									task4.Wait(1000);
									t.Check("lifecycle/identity-after-stop-closes-on-owner-without-registration", io.DisposeCount == 1 && io.Reads == 0 && io.Writes == 0 && world3.Host.Engine.Devices.Count == 0);
								}
								finally
								{
									ioRelease.Set();
									task4.Wait(1000);
								}
							}
							finally
							{
								if (ioRelease != null)
								{
									((IDisposable)ioRelease).Dispose();
								}
							}
						}
						finally
						{
							if (ioEntered != null)
							{
								((IDisposable)ioEntered).Dispose();
							}
						}
					}
					finally
					{
						if (start != null)
						{
							((IDisposable)start).Dispose();
						}
					}
				}
				finally
				{
					if (reentrant != null)
					{
						((IDisposable)reentrant).Dispose();
					}
				}
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (entered != null)
			{
				((IDisposable)entered).Dispose();
			}
		}
	}

	private static void StorageDeferredLatestEvidence(RgbTest t)
	{
		World world = new World();
		S40GControlFixtureSource source = new S40GControlFixtureSource(world.C)
		{
			UseAdmission = true
		};
		world.StorageControlSource = () => source;
		world.Start();
		world.Lease();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		world.Pump();
		S40GControlFixtureSource.Io io = source.Ios.Single();
		RgbHostDevice rgbHostDevice = world.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.S40G);
		int writes = io.Writes;
		long returned = rgbHostDevice.Telemetry.Returned;
		int calls = world.Conflicts.Calls;
		world.Conflicts.Complete = false;
		world.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out status, out error);
		world.C.Advance(250L);
		world.Pump();
		long retryAtMs = rgbHostDevice.RetryAtMs;
		t.Check("storage-host/static-owner-deferral-is-one-second-no-io", retryAtMs == world.C.NowMs + 1000 && io.Writes == writes && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Deferred) == 1 && rgbHostDevice.Telemetry.Returned == returned && rgbHostDevice.HeldByHost == 0);
		world.Pump();
		world.C.Advance(500L);
		world.Pump();
		t.Check("storage-host/static-owner-defer-does-not-spin-or-consume-again", io.Writes == writes && rgbHostDevice.RetryAtMs == retryAtMs && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Deferred) == 1 && world.Conflicts.Calls == calls + 1);
		world.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world.Pump();
		t.Check("storage-host/newer-scene-replaces-owner-deferred-static-frame", io.Writes == writes && rgbHostDevice.RetryAtMs == world.C.NowMs + 1000);
		world.Conflicts.Complete = true;
		world.C.Advance(1000L);
		world.Pump();
		S40GRequest[] array = io.Calls.Where((S40GRequest r) => r.Buffer.Length > 80 && r.Buffer[80] == 251).Skip(writes).ToArray();
		t.Check("storage-host/owner-recovery-replays-latest-scene-without-user-rescan", io.Writes == writes + 2 && array.Length == 2 && array[0].Buffer.AsSpan(208, 3).SequenceEqual(new byte[3] { 0, 255, 0 }) && source.Ios.Count == 1 && io.Reads == 160, "writes=" + io.Writes + "/" + writes + " packets=" + array.Length + " first=" + ((array.Length == 0) ? "none" : Convert.ToHexString(array[0].Buffer.AsSpan(208, 3))) + " reads=" + io.Reads + " open=" + source.Ios.Count);
		t.Check("storage-host/ownership-retry-consumed-after-success", rgbHostDevice.RetryAtMs == long.MinValue && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == 2);
		world.Host.Stop();
		FakeClock fakeClock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		S40GControlFixtureSource.Io io2 = new S40GControlFixtureSource.Io(fakeClock)
		{
			FailWriteAt = 2
		};
		S40GDevice s40GDevice = new S40GDevice("retry-terminal", "fixture", S40GControlFixtureSource.Profile(), io2, holdGate, () => true, fakeClock);
		s40GDevice.Port.BeginBurst(1L);
		s40GDevice.Apply(new RgbOutput
		{
			Kind = RgbOutputKind.Off,
			Revision = 1L
		});
		s40GDevice.Port.EndBurst();
		IRgbFrameDropSource rgbFrameDropSource = (IRgbFrameDropSource)s40GDevice.Port;
		t.Check("storage-host/native-terminal-failure-does-not-schedule-retry", s40GDevice.Port.Health == DeviceHealthState.Disabled && s40GDevice.TakeFrameOutcome() == RgbFrameOutcome.Partial && !rgbFrameDropSource.TakeFrameDrop(out var retryAtMs2));
		s40GDevice.Reinit(RgbReinitReason.Resume);
		fakeClock.Advance(1000L);
		t.Check("storage-host/ownership-retry-never-resets-native-terminal-latch", !s40GDevice.Port.BeginBurst(2L) && !rgbFrameDropSource.TakeFrameDrop(out retryAtMs2) && io2.Writes == 2);
		s40GDevice.Close();
	}

	private static void SchedulingEvidence(RgbTest t)
	{
		FakeClock clock = new FakeClock(0L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		RgbHostLane lane = new RgbHostLane("schedule-fixture", clock, holdGate, threaded: false);
		try
		{
			SchedulingDevice schedulingDevice = new SchedulingDevice("schedule", holdGate, clock);
			RgbHostDevice rgbHostDevice = new RgbHostDevice(schedulingDevice, lane, clock);
			lane.Add(rgbHostDevice);
			List<int> jobs = new List<int>();
			for (int i = 0; i < 20; i++)
			{
				int n = i;
				lane.Post(() =>
				{
					jobs.Add(n);
				});
			}
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Revision = 1L
			});
			lane.PumpOnce();
			t.Check("scheduling/work-count-budget-leaves-time-for-frame", jobs.Count == 8 && schedulingDevice.Applies == 1 && lane.HasWork);
			lane.PumpOnce();
			lane.PumpOnce();
			t.Check("scheduling/work-fifo-survives-turn-boundaries", jobs.SequenceEqual(Enumerable.Range(0, 20)) && !lane.HasWork);
			int timedJobs = 0;
			lane.Post(() =>
			{
				timedJobs++;
				clock.Advance(5L);
			});
			for (int num = 0; num < 12; num++)
			{
				lane.Post(() =>
				{
					timedJobs++;
				});
			}
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 2L
			});
			lane.PumpOnce();
			t.Check("scheduling/work-time-budget-keeps-atomic-job", timedJobs == 1 && schedulingDevice.Applies == 2 && lane.HasWork);
			while (lane.HasWork)
			{
				lane.PumpOnce();
			}
			int spawned = 0;
			Action replenish = null;
			replenish = () =>
			{
				if (++spawned < 100)
				{
					lane.Post(replenish);
				}
			};
			lane.Post(replenish);
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 3L
			});
			lane.PumpOnce();
			t.Check("scheduling/replenished-work-cannot-starve-frame", spawned == 8 && schedulingDevice.Applies == 3);
			while (lane.HasWork)
			{
				lane.PumpOnce();
			}
			RgbOutput rgbOutput = new RgbOutput
			{
				Revision = 4L,
				FrameSequence = 7L,
				RenderUs = 25L,
				Frame = new Rgb8[1]
				{
					new Rgb8(1, 2, 3)
				}
			};
			lane.Publish(rgbHostDevice.Id, rgbOutput);
			clock.Advance(5L);
			lane.Publish(rgbHostDevice.Id, rgbOutput);
			clock.Advance(7L);
			lane.PumpOnce();
			string text = rgbHostDevice.Telemetry.Summary();
			t.Check("scheduling/latest-envelope-queue-age-not-first-publish", text.Contains("publish_age_us=7000") && text.Contains("frame_seq=7") && text.Contains("render_us=25") && lane.Lane.Superseded == 1);
			int ok;
			if (rgbOutput.PublishedAtUs == -1 && rgbOutput.PublishSequence == 0L)
			{
				RgbOutput last = schedulingDevice.Last;
				if (last != null && last.PublishedAtUs >= 0 && schedulingDevice.Last.Frame == rgbOutput.Frame)
				{
					ok = ((schedulingDevice.Last != rgbOutput) ? 1 : 0);
					goto IL_0425;
				}
			}
			ok = 0;
			goto IL_0425;
			IL_0425:
			t.Check("scheduling/publication-does-not-mutate-cached-output", (byte)ok != 0);
			long num2 = rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged);
			schedulingDevice.Result = RgbFrameOutcome.Partial;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 5L
			});
			lane.PumpOnce();
			t.Check("scheduling/partial-frame-never-counts-accepted", rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Partial) == 1 && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == num2);
			schedulingDevice.Result = RgbFrameOutcome.CompletedUnchanged;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 6L
			});
			lane.PumpOnce();
			t.Check("scheduling/no-op-separate-from-changed-completion", rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedUnchanged) == 1 && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == num2);
			schedulingDevice.Result = RgbFrameOutcome.Unknown;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 7L
			});
			lane.PumpOnce();
			t.Check("scheduling/void-apply-return-not-proof-of-acceptance", rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Unknown) == 1 && rgbHostDevice.Telemetry.Returned == schedulingDevice.Applies);
			t.Check("scheduling/trace-has-correlation-and-first-partial", rgbHostDevice.Telemetry.TakeTrace(rgbHostDevice.Id, out string trace) && trace.Contains("first_failure rev=5") && trace.Contains("published_us=") && trace.Contains("taken_us=") && trace.Contains("outcome=Partial") && !rgbHostDevice.Telemetry.TakeTrace(rgbHostDevice.Id, out string _));
			holdGate.SetPolicy(RgbPolicy.HoldGame);
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 8L
			});
			lane.PumpOnce();
			int applies = schedulingDevice.Applies;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 8L
			});
			lane.PumpOnce();
			t.Check("scheduling/policy-hold-never-becomes-tx-success", schedulingDevice.Applies == applies && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Held) == 1 && rgbHostDevice.HeldByHost == 1);
			holdGate.SetPolicy(RgbPolicy.Animate);
			schedulingDevice.Result = RgbFrameOutcome.CompletedChanged;
			schedulingDevice.FailHealthOnApply = true;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 9L
			});
			lane.PumpOnce();
			t.Check("scheduling/terminal-port-overrides-stale-success", rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Failed) == 1 && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == num2);
			schedulingDevice.State = DeviceHealthState.Active;
			schedulingDevice.Result = RgbFrameOutcome.Partial;
			lane.Publish(rgbHostDevice.Id, new RgbOutput
			{
				Revision = 10L
			});
			lane.PumpOnce();
			t.Check("scheduling/terminal-health-preserves-partial-evidence", rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Partial) == 2 && rgbHostDevice.Telemetry.Count(RgbFrameOutcome.Failed) == 1 && schedulingDevice.State == DeviceHealthState.Disabled);
			schedulingDevice.FailHealthOnApply = false;
			schedulingDevice.State = DeviceHealthState.Active;
			schedulingDevice.Result = RgbFrameOutcome.CompletedUnchanged;
			for (int num3 = 0; num3 < 138; num3++)
			{
				lane.Publish(rgbHostDevice.Id, new RgbOutput
				{
					Revision = 10 + num3
				});
				lane.PumpOnce();
			}
			string text2 = rgbHostDevice.Telemetry.Trace(rgbHostDevice.Id);
			t.Check("scheduling/history-bounded-and-first-failure-preserved", rgbHostDevice.Telemetry.Summary().Contains("sample_n=128") && text2.Contains("first_failure rev=5") && text2.Split("| recent").Length == 5);
			using RgbHostLane rgbHostLane = new RgbHostLane("unknown-fixture", clock, holdGate, threaded: false);
			RgbHostDevice rgbHostDevice2 = new RgbHostDevice(new MaintenanceFixtureDevice(holdGate), rgbHostLane, clock);
			rgbHostLane.Add(rgbHostDevice2);
			rgbHostLane.Publish(rgbHostDevice2.Id, new RgbOutput
			{
				Revision = 1L
			});
			rgbHostLane.PumpOnce();
			t.Check("scheduling/legacy-driver-remains-explicitly-unknown", rgbHostDevice2.Telemetry.Count(RgbFrameOutcome.Unknown) == 1 && rgbHostDevice2.Telemetry.Count(RgbFrameOutcome.CompletedChanged) == 0L && rgbHostDevice2.Telemetry.Summary().Contains("physical_fps=unknown"));
			RgbHostDevice rgbHostDevice3 = new RgbHostDevice(new SchedulingDevice("slow", holdGate, clock)
			{
				ApplyCostMs = 50
			}, rgbHostLane, clock);
			rgbHostLane.Add(rgbHostDevice3);
			rgbHostLane.Publish(rgbHostDevice3.Id, new RgbOutput
			{
				Revision = 2L
			});
			rgbHostLane.PumpOnce();
			t.Check("scheduling/per-device-apply-cost-not-shared-lane-percentile", rgbHostDevice3.Telemetry.Summary().Contains("apply_p50_us=50000") && rgbHostDevice2.Telemetry.Summary().Contains("apply_p50_us=0"));
			PhysicalHidWorkers(t);
			HostTopologyEvidence(t);
			StorageWorkerEvidence(t);
			LifecycleEvidence(t);
			SystemPowerLifecycleEvidence(t);
			StorageDeferredLatestEvidence(t);
		}
		finally
		{
			if (lane != null)
			{
				((IDisposable)lane).Dispose();
			}
		}
	}

	private static void PhysicalHidWorkers(RgbTest t)
	{
		World world = new World();
		world.Start();
		world.Lease();
		HidCandidate hidCandidate = new HidCandidate("simulated-a", 2821, 6822, 2, 65280, 1, 65, 65, 65, "{11111111-2222-3333-4444-555555555555}", "");
		RgbHostLane hidLane = world.Host.GetHidLane(hidCandidate);
		RgbHostLane hidLane2 = world.Host.GetHidLane(hidCandidate with
		{
			Path = "simulated-b",
			Interface = 3
		});
		RgbHostLane hidLane3 = world.Host.GetHidLane(hidCandidate with
		{
			ContainerId = "{66666666-7777-8888-9999-aaaaaaaaaaaa}"
		});
		t.Check("hid-workers/container-shares-collections-independent-device-splits", hidLane == hidLane2 && hidLane != hidLane3 && hidLane != world.Host.HidLane);
		t.Check("hid-workers/unknown-identity-preserves-shared-lane", world.Host.GetHidLane(hidCandidate with
		{
			ContainerId = ""
		}) == world.Host.HidLane && world.Host.GetHidLane(hidCandidate with
		{
			ContainerId = Guid.Empty.ToString()
		}) == world.Host.HidLane);
		ManualResetEventSlim entered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				using ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim();
				SchedulingDevice schedulingDevice = new SchedulingDevice("worker-slow", world.Host.Hold, world.C)
				{
					BeforeApply = () =>
					{
						entered.Set();
						release.Wait(2000);
					}
				};
				RgbHostDevice rgbHostDevice = new RgbHostDevice(schedulingDevice, hidLane, world.C);
				hidLane.Add(rgbHostDevice);
				hidLane.Publish(schedulingDevice.Id, new RgbOutput
				{
					Revision = 1L
				});
				Task<int> task = Task.Run((Func<int>)hidLane.PumpOnce);
				try
				{
					t.Check("hid-workers/slow-controller-is-active", entered.Wait(1000));
					SchedulingDevice schedulingDevice2 = new SchedulingDevice("worker-same", world.Host.Hold, world.C)
					{
						BeforeApply = manualResetEventSlim.Set
					};
					RgbHostDevice device = new RgbHostDevice(schedulingDevice2, hidLane2, world.C);
					hidLane2.Add(device);
					hidLane2.Publish(schedulingDevice2.Id, new RgbOutput
					{
						Revision = 1L
					});
					Task<int> task2 = Task.Run((Func<int>)hidLane2.PumpOnce);
					SchedulingDevice schedulingDevice3 = new SchedulingDevice("worker-fast", world.Host.Hold, world.C);
					RgbHostDevice device2 = new RgbHostDevice(schedulingDevice3, hidLane3, world.C);
					hidLane3.Add(device2);
					hidLane3.Publish(schedulingDevice3.Id, new RgbOutput
					{
						Revision = 1L
					});
					hidLane3.PumpOnce();
					t.Check("hid-workers/slow-independent-device-does-not-block-fast", schedulingDevice3.Applies == 1 && !release.IsSet && !task.IsCompleted);
					t.Check("hid-workers/shared-container-pumps-never-overlap", !manualResetEventSlim.Wait(20));
					using IDisposable disposable = world.Host.TryHidDiscoveryLease(10);
					t.Check("hid-workers/discovery-never-mutates-active-handle", disposable == null && schedulingDevice.Closes == 0);
					release.Set();
					t.Check("hid-workers/blocked-and-ordered-pumps-finish", Task.WaitAll(new Task[2] { task, task2 }, 1000) && schedulingDevice2.Applies == 1);
				}
				finally
				{
					release.Set();
					task.Wait(1000);
				}
				using (IDisposable disposable2 = world.Host.TryHidDiscoveryLease(0))
				{
					t.Check("hid-workers/completed-transfer-allows-lifecycle-lease", disposable2 != null);
					rgbHostDevice.Close();
					rgbHostDevice.Close();
					t.Check("hid-workers/wrapper-closes-owned-handle-once", schedulingDevice.Closes == 1);
				}
				for (int num = 3; num <= 8; num++)
				{
					world.Host.GetHidLane(hidCandidate with
					{
						ContainerId = new Guid(num, 0, 0, new byte[8]).ToString()
					});
				}
				t.Check("hid-workers/thread-count-bounded-and-overflow-shared", world.Host.Lanes.Count == 12 && world.Host.GetHidLane(hidCandidate with
				{
					ContainerId = new Guid(99, 0, 0, new byte[8]).ToString()
				}) == world.Host.HidLane);
				world.Host.Stop();
				t.Check("hid-workers/stopped-host-cannot-create-or-start-new-worker", world.Host.GetHidLane(hidCandidate with
				{
					ContainerId = new Guid(100, 0, 0, new byte[8]).ToString()
				}) == world.Host.HidLane && world.Host.Lanes.All((RgbHostLane l) => !l.Running));
				World world2 = new World();
				SimHidBackend simHidBackend = world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
				world2.Start();
				world2.Lease();
				world2.Host.Rescan(out string error);
				world2.Pump();
				world2.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error);
				world2.Pump();
				RgbHostDevice rgbHostDevice2 = world2.Dev("aura:1aa6:0");
				ManualResetEventSlim hidEntered = new ManualResetEventSlim();
				try
				{
					ManualResetEventSlim hidRelease = new ManualResetEventSlim();
					try
					{
						Action<byte[]> responder = simHidBackend.OnOutput;
						simHidBackend.OnOutput = (byte[] report) =>
						{
							responder?.Invoke(report);
							hidEntered.Set();
							hidRelease.Wait(2000);
						};
						world2.C.Advance(100L);
						rgbHostDevice2.Lane.Publish(rgbHostDevice2.Id, new RgbOutput
						{
							Kind = RgbOutputKind.Frame,
							Revision = world2.Host.Revision + 1,
							Frame = Enumerable.Repeat(new Rgb8(0, byte.MaxValue, 0), rgbHostDevice2.Zones.Sum((RgbZone z) => z.LedCount)).ToArray()
						});
						Task<int> task3 = Task.Run((Func<int>)rgbHostDevice2.Lane.PumpOnce);
						try
						{
							t.Check("hid-workers/arrival-fixture-in-flight", hidEntered.Wait(1000));
							rgbHostDevice2.HidPort.MarkLost();
							int openCount = world2.Hid.OpenCount;
							world2.Host.Discovery.BeginPass();
							world2.Host.Discovery.HidPass(new string[1] { world2.AuraCands[0].Path });
							t.Check("hid-workers/arrival-defers-close-and-reidentify-in-flight", world2.Hid.OpenCount == openCount && !simHidBackend.Disposed && world2.Dev(rgbHostDevice2.Id) == rgbHostDevice2);
							hidRelease.Set();
							task3.Wait(1000);
							simHidBackend.OnOutput = responder;
							world2.Pump();
							t.Check("hid-workers/lifecycle-busy-retry-has-backoff", world2.Hid.OpenCount == openCount);
							world2.C.Advance(1000L);
							world2.Lease();
							world2.Pump();
							t.Check("hid-workers/arrival-reidentify-after-transfer-finished", world2.Hid.OpenCount == openCount + 1 && world2.Dev(rgbHostDevice2.Id) != rgbHostDevice2 && rgbHostDevice2.Removed && simHidBackend.Disposed, "opens=" + world2.Hid.OpenCount + "/" + openCount + " old_removed=" + rgbHostDevice2.Removed + " disposed=" + simHidBackend.Disposed + " same=" + (world2.Dev(rgbHostDevice2.Id) == rgbHostDevice2) + " health=" + rgbHostDevice2.Health);
						}
						finally
						{
							hidRelease.Set();
							task3.Wait(1000);
							simHidBackend.OnOutput = responder;
							world2.Host.Stop();
						}
					}
					finally
					{
						if (hidRelease != null)
						{
							((IDisposable)hidRelease).Dispose();
						}
					}
				}
				finally
				{
					if (hidEntered != null)
					{
						((IDisposable)hidEntered).Dispose();
					}
				}
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (entered != null)
			{
				((IDisposable)entered).Dispose();
			}
		}
	}

	private static void CpuScheduling(RgbTest t)
	{
		List<(ThreadPriority Priority, bool Eco)> changes = new List<(ThreadPriority, bool)>();
		RgbThreadQos rgbThreadQos = new RgbThreadQos("fixture", (ThreadPriority priority, bool eco) =>
		{
			changes.Add((priority, eco));
		});
		rgbThreadQos.SetActive(active: false);
		rgbThreadQos.SetActive(active: false);
		rgbThreadQos.SetActive(active: true);
		for (int num = 0; num < 100; num++)
		{
			rgbThreadQos.SetActive(active: true);
		}
		rgbThreadQos.SetActive(active: false);
		t.Check("cpu-scheduling/active-normal-no-eco-idle-restored", changes.SequenceEqual(new (ThreadPriority, bool)[3]
		{
			(ThreadPriority.BelowNormal, true),
			(ThreadPriority.Normal, false),
			(ThreadPriority.BelowNormal, true)
		}));
		t.Check("cpu-scheduling/animation-responsive-between-publications", RgbThreadQos.Responsive(parked: false, pending: false, animate: true, 1));
		t.Check("cpu-scheduling/no-device-no-promotion", !RgbThreadQos.Responsive(parked: false, pending: false, animate: true, 0));
		t.Check("cpu-scheduling/hold-idle-low-priority", !RgbThreadQos.Responsive(parked: false, pending: false, animate: false, 1));
		t.Check("cpu-scheduling/pending-control-responsive", RgbThreadQos.Responsive(parked: false, pending: true, animate: false, 1));
		t.Check("cpu-scheduling/power-and-recovery-win", !RgbThreadQos.Responsive(parked: true, pending: true, animate: true, 1));
		World world = new World();
		world.Start();
		world.Host.Engine.EnqueueRemove("absent-scheduling-fixture");
		EngineWait(world, "remove-to-empty", indefinite: true);
		World world2 = new World();
		world2.Start();
		world2.Lease();
		MaintenanceFixtureDevice maintenanceFixtureDevice = new MaintenanceFixtureDevice(world2.Host.Hold);
		world2.Host.Engine.EnqueueRegister(new RgbHostDevice(maintenanceFixtureDevice, world2.Host.HidLane, world2.C), null, "scheduling-fixture");
		world2.Host.Apply(Scene("breath", "#112233", 100, 50, null, 0L), out RgbStatusDto _, out string _);
		world2.Pump();
		t.Check("cpu-scheduling/expiry-positive-animation-control", world2.Host.Hold.Policy == RgbPolicy.Animate && world2.Host.Engine.Devices.Count == 1 && maintenanceFixtureDevice.Applies > 0, "policy=" + world2.Host.Hold.Policy.ToString() + " devices=" + world2.Host.Engine.Devices.Count + " applies=" + maintenanceFixtureDevice.Applies);
		world2.C.Advance(15001L);
		EngineWait(world2, "animate-to-expired-hold", indefinite: false);
		List<(ThreadPriority Priority, bool Eco)> laneChanges = new List<(ThreadPriority, bool)>();
		RgbThreadQos qos = new RgbThreadQos("fixture-lane", (ThreadPriority priority, bool eco) =>
		{
			laneChanges.Add((priority, eco));
		});
		RgbHostLane lane = new RgbHostLane("fixture", new FakeClock(1000000L), new HoldGate(), threaded: false);
		try
		{
			int work = 0;
			int waits = 0;
			lane.Post(() =>
			{
				work++;
				lane.ParkForPower();
			});
			lane.RunLoop(qos, (int delay) =>
			{
				waits++;
				t.Check("cpu-scheduling/lane-power-park-before-indefinite-wait", delay == -1 && lane.PowerParked && work == 1);
				lane.RequestStop();
			});
			t.Check("cpu-scheduling/lane-work-to-power-idle-qos", waits == 1 && laneChanges.SequenceEqual(new (ThreadPriority, bool)[2]
			{
				(ThreadPriority.Normal, false),
				(ThreadPriority.BelowNormal, true)
			}));
		}
		finally
		{
			if (lane != null)
			{
				((IDisposable)lane).Dispose();
			}
		}
		void EngineWait(World world3, string name, bool indefinite)
		{
			List<(ThreadPriority Priority, bool Eco)> transitions = new List<(ThreadPriority, bool)>();
			RgbThreadQos qos2 = new RgbThreadQos("fixture-engine", (ThreadPriority priority, bool eco) =>
			{
				transitions.Add((priority, eco));
			});
			int waits2 = 0;
			world3.Host.Engine.RunLoop(qos2, (int delay) =>
			{
				waits2++;
				t.Check("cpu-scheduling/" + name + "-before-wait", (!indefinite || delay == -1) && world3.Host.Hold.Policy == RgbPolicy.HoldNoLease);
				world3.Host.Engine.Stop(0);
			});
			t.Check("cpu-scheduling/" + name + "-active-to-idle", waits2 == 1 && transitions.SequenceEqual(new (ThreadPriority, bool)[2]
			{
				(ThreadPriority.Normal, false),
				(ThreadPriority.BelowNormal, true)
			}));
		}
	}

	public void Run(RgbTest t)
	{
		t.Check("isolation/shared-never-created-at-start", !RgbHost.SharedEverCreated && RgbHost.Shared == null);
		string text = RgbHost.BoardIdentityLine(new SmbiosInfo("MSI\r\n", "B760\"TEST", Array.Empty<SmbiosMemory>()));
		t.Check("diagnostics/board-identity-bounded-clean", text.Contains("MSI") && text.Contains("B760TEST") && !text.Contains('\n'));
		t.Check("diagnostics/board-identity-length", RgbHost.BoardIdentityLine(new SmbiosInfo(new string('X', 500), new string('Y', 500), Array.Empty<SmbiosMemory>())).Length < 220);
		OwnerBench(t, 6822, "1aa6");
		OwnerBench(t, 7149, "1bed");
		LeasePolicy(t);
		HoldGameBursts(t);
		FpsCap(t);
		FrameCadence(t);
		RamCohort(t);
		RamTimerBoost(t);
		EneRamOwner(t);
		EneBootIdentityDeadline(t);
		EneRamTransient(t);
		EneRamTrip(t);
		RamLastState(t);
		SuspendResumeLost(t);
		PowerCheckpointLifecycle(t);
		AuraDirectRefreshScheduling(t);
		UsbRecoverySafety(t);
		OpsValidation(t);
		OffSwitches(t);
		BootRestorePremium(t);
		Yield(t);
		EarlyFieldStats(t);
		SupportEvidenceDiagnostics(t);
		SplitFieldStats(t);
		EffectFieldEvidence(t);
		NvDeferral(t);
		NvLatencyRecovery(t);
		DiscoveryNeverInGame(t);
		GameLeaseSticky(t);
		NvRetryAfterBusy(t);
		HidRejectedNotReprobed(t);
		SmbusSessionLatches(t);
		OcpcContinuationScheduling(t);
		RamLiveCancellation(t);
		RamIdentityAudit(t);
		GeilDdr5DoesNotOpenSmbus(t);
		GeilCandidateConsentAndControl(t);
		RamRouteSelection(t);
		KingmaxDoesNotOpenSmbus(t);
		KingmaxArchonConsentAndControl(t);
		AdataIdentityDiagnostic(t);
		B760FusionDiscovery(t);
		B850FusionDiscovery(t);
		MysticLegacyGen2Discovery(t);
		B850FusionPendingTakeover(t);
		PendingReinitEvidence(t);
		RuntimeEvidenceDiagnostics(t);
		HidLostRevive(t);
		HidRecovery(t);
		SchedulingEvidence(t);
		CpuScheduling(t);
		ArgbRelayout(t);
		RamWaitsForRamSoftware(t);
		LianLiDiscovery(t);
		LianLiLoopRetry(t);
		LianLiOwnership(t);
		LianLiLcdVideoPreparation(t);
		NewHidOwnershipAndMaintenance(t);
		StorageIdentityAdmission(t);
		t.Check("isolation/shared-never-created-at-end", !RgbHost.SharedEverCreated && RgbHost.Shared == null);
		RgbSelftestRunner.Capture.Trace = null;
	}

	private void OwnerBench(RgbTest t, ushort pid, string tag)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(pid, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Start();
		string text = "bench-" + tag + "/";
		string text2 = "aura:" + tag + ":0";
		world.Run(40000, 1000, lease: false);
		t.Check(text + "no-traffic-before-configured", world.Hid.OpenCount == 0 && simHidBackend.CallCount == 0 && world.NvCalls == 0 && world.Conflicts.Calls == 0, "open " + world.Hid.OpenCount + " nv " + world.NvCalls + " scans " + world.Conflicts.Calls);
		world.Lease();
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
		world.Run(3000, 500);
		t.Check(text + "lease-and-arrival-still-no-traffic", world.Hid.OpenCount == 0 && simHidBackend.CallCount == 0 && world.NvCalls == 0);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check(text + "status-before-scan", !rgbStatusDto.Configured && !rgbStatusDto.Scanned && !rgbStatusDto.Scanning && (rgbStatusDto.Devices?.Count ?? (-1)) == 0 && rgbStatusDto.Policy == "animate" && rgbStatusDto.LeaseOk, Describe(rgbStatusDto));
		t.Check(text + "rescan-accepted", world.Host.Rescan(out string error) && error == null, error ?? "");
		world.Pump();
		t.Eq(text + "aura-identity-two-reports", 2, simHidBackend.OutputLog.Count);
		t.Hex(text + "aura-identity-ec82", Pad("EC 82"), At(simHidBackend.OutputLog, 0));
		t.Hex(text + "aura-identity-ecb0", Pad("EC B0"), At(simHidBackend.OutputLog, 1));
		t.Eq(text + "nv-identity-two-calls", 2, world.NvCalls);
		t.Check(text + "nv-identity-query-then-read", world.Nv.Calls.Count == 2 && world.Nv.Calls[0].Kind == GpuOpKind.RawWrite && world.Nv.Calls[0].Addr == 117 && world.Nv.Calls[0].Data.Length == 64 && world.Nv.Calls[1].Kind == GpuOpKind.RawRead && world.Nv.Calls[1].ReadLen == 4);
		RgbStatusDto rgbStatusDto2 = world.Host.Status(null);
		t.Check(text + "status-after-scan", rgbStatusDto2.Scanned && !rgbStatusDto2.Scanning && !rgbStatusDto2.Configured && Ids(rgbStatusDto2) == text2 + ",nv:10de:2c05:1458:4181:0:75", Describe(rgbStatusDto2));
		t.Check(text + "groups", Groups(rgbStatusDto2) == "mb:1:board:static:ok,argb:4:headers:static:ok,gpu:1:card:static:ok", Groups(rgbStatusDto2));
		t.Check(text + "group-names", Group(rgbStatusDto2, "mb")?.Name == "ROG STRIX Z890-F GAMING WIFI" && Group(rgbStatusDto2, "gpu")?.Name == "Gigabyte GeForce RTX 5070 Ti Gaming OC" && Group(rgbStatusDto2, "gpu")?.Leds == "multi", Group(rgbStatusDto2, "gpu")?.Name ?? "");
		t.Check(text + "transports", rgbStatusDto2.Transports?.Hid == "ok" && rgbStatusDto2.Transports?.Nvapi == "ok" && rgbStatusDto2.Transports?.Smbus == "no_consent" && rgbStatusDto2.Ram?.Smbios == "vcolor_ddr5", rgbStatusDto2.Transports?.Hid + "/" + rgbStatusDto2.Transports?.Nvapi + "/" + rgbStatusDto2.Transports?.Smbus + "/" + rgbStatusDto2.Ram?.Smbios);
		world.Run(3000, 500);
		t.Check(text + "no-writes-before-configured", simHidBackend.OutputLog.Count == 2 && world.NvCalls == 2);
		long revision = world.Host.Revision;
		t.Check(text + "apply-accepted", world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out string error2) && status != null && status.Configured, error2 ?? "");
		t.Check(text + "apply-bumps-revision", world.Host.Revision == revision + 1 && status?.Rev == world.Host.Revision);
		t.Check(text + "apply-persisted", world.Store.State.Configured && world.Store.State.Scene?.Looks?["all"].Color == "#ff0000" && world.Store.Saves >= 1);
		world.Pump();
		t.Eq(text + "aura-first-frame-14-reports", 16, simHidBackend.OutputLog.Count);
		t.Check(text + "aura-direct-entry-then-frames", simHidBackend.OutputLog.Skip(2).Take(4).All((byte[] x) => x[1] == 53 && x[5] == byte.MaxValue) && simHidBackend.OutputLog.Skip(6).All((byte[] x) => x[1] == 64));
		t.Eq(text + "nv-first-frame-six-writes", 6, world.NvWrites - 1);
		t.Eq(text + "nv-total-calls", 8, world.NvCalls);
		t.Check(text + "nv-spacing-120ms", Spaced(world.NvWriteTimes.Skip(1).ToList(), 120), string.Join(",", world.NvWriteTimes));
		world.Run(5000, 250);
		t.Check(text + "static-zero-further-traffic", simHidBackend.OutputLog.Count == 16 && world.NvCalls == 8, "aura " + simHidBackend.OutputLog.Count + " nv " + world.NvCalls);
		RgbStatusDto rgbStatusDto3 = world.Host.Status(null);
		string row = text + "devices-owned";
		List<RgbDeviceDto>? devices = rgbStatusDto3.Devices;
		t.Check(row, devices != null && devices.All((RgbDeviceDto d) => d.State == "owned") && rgbStatusDto3.Configured, Describe(rgbStatusDto3));
		world.Host.Stop();
		world.Run(1000, 500, lease: false);
		t.Check(text + "stop-sends-nothing-flushes-closes", simHidBackend.OutputLog.Count == 16 && world.NvCalls == 8 && world.Store.Flushes == 1 && simHidBackend.Disposed && world.Breaker.CleanStops == 1 && world.Breaker.IoMarks == 1, "flush " + world.Store.Flushes + " disposed " + simHidBackend.Disposed + " clean " + world.Breaker.CleanStops + " io " + world.Breaker.IoMarks);
	}

	private void ArgbRelayout(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out error);
		world.Pump();
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		List<RgbArgbHeaderDto> list = rgbStatusDto.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "aura:1aa6:0")?.ArgbHeaders;
		t.Check("argb/status-headers-60-of-120", list != null && list.Count > 0 && list.All((RgbArgbHeaderDto h) => h.Leds == 60 && h.Max == 120), Describe(rgbStatusDto));
		t.Check("argb/control-no-led-beyond-60", !Beyond(simHidBackend.OutputLog, 0));
		int openCount = world.Hid.OpenCount;
		int count = simHidBackend.OutputLog.Count;
		RgbSceneDto rgbSceneDto = Scene("static", "#00ff00", 100, 50, null, 0L);
		rgbSceneDto.ArgbLeds = new Dictionary<string, int> { ["aura:1aa6:0#0"] = 120 };
		t.Check("argb/apply-accepted", world.Host.Apply(rgbSceneDto, out status, out string error2), error2 ?? "");
		world.Pump();
		world.Run(500, 100);
		List<byte[]> list2 = simHidBackend.OutputLog.Skip(count).ToList();
		RgbStatusDto rgbStatusDto2 = world.Host.Status(null);
		List<RgbArgbHeaderDto> list3 = rgbStatusDto2.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "aura:1aa6:0")?.ArgbHeaders;
		t.Check("argb/re-identified-same-id", world.Hid.OpenCount == openCount + 1 && (from x in list2.Take(2)
			select x[1]).SequenceEqual(new byte[2] { 130, 176 }) && Ids(rgbStatusDto2).Contains("aura:1aa6:0"), "opens " + openCount + "->" + world.Hid.OpenCount + " first " + string.Join(",", from x in list2.Take(2)
			select x[1].ToString("x2")));
		t.Check("argb/status-header0-120-rest-60", list3 != null && list3.Count > 1 && list3[0].Leds == 120 && list3.Skip(1).All((RgbArgbHeaderDto h) => h.Leds == 60), Describe(rgbStatusDto2));
		List<byte[]> list4 = list2.Where((byte[] x) => x[1] == 64 && (x[2] & 0x7F) == 0 && x[3] >= 60).ToList();
		int ok;
		if (((IEnumerable<byte[]>)list4).Select((Func<byte[], int>)((byte[] x) => x[3])).SequenceEqual(new int[3] { 60, 80, 100 }) && list4.All((byte[] x) => x[4] == 20))
		{
			if ((list4[list4.Count - 1][2] & 0x80) != 0)
			{
				ok = ((!Beyond(list2, 1)) ? 1 : 0);
				goto IL_0417;
			}
		}
		ok = 0;
		goto IL_0417;
		IL_0417:
		t.Check("argb/channel0-to-led-119", (byte)ok != 0, "hi " + string.Join(",", list4.Select((byte[] x) => x[3] + "+" + x[4])));
		RgbSceneDto? scene = world.Store.State.Scene;
		t.Check("argb/persisted", scene != null && scene.ArgbLeds?["aura:1aa6:0#0"] == 120);
		int openCount2 = world.Hid.OpenCount;
		RgbSceneDto rgbSceneDto2 = Scene("static", "#0000ff", 100, 50, null, 0L);
		rgbSceneDto2.ArgbLeds = new Dictionary<string, int> { ["aura:1aa6:0#0"] = 120 };
		world.Host.Apply(rgbSceneDto2, out status, out error);
		world.Pump();
		world.Run(500, 100);
		t.Check("argb/same-length-no-reidentify", world.Hid.OpenCount == openCount2);
		world.Host.Stop();
		world.Run(500, 100, lease: false);
		static bool Beyond(IEnumerable<byte[]> log, int ch)
		{
			return log.Any((byte[] x) => x[1] == 64 && (x[2] & 0x7F) == ch && x[3] >= 60);
		}
	}

	private void LeasePolicy(RgbTest t)
	{
		World world = new World();
		world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Pump();
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check("lease/none-is-hold", rgbStatusDto.Policy == "hold" && !rgbStatusDto.LeaseOk && world.Host.Hold.Policy == RgbPolicy.HoldNoLease);
		world.Lease();
		world.Pump();
		RgbStatusDto rgbStatusDto2 = world.Host.Status(null);
		t.Check("lease/fresh-no-game-is-animate", rgbStatusDto2.Policy == "animate" && rgbStatusDto2.LeaseOk && world.Host.Hold.Policy == RgbPolicy.Animate);
		world.C.Advance(16000L);
		world.Pump();
		RgbStatusDto rgbStatusDto3 = world.Host.Status(null);
		t.Check("lease/expiry-is-hold-no-lease", rgbStatusDto3.Policy == "hold" && !rgbStatusDto3.LeaseOk && world.Host.Hold.Policy == RgbPolicy.HoldNoLease);
		world.Lease(game: true);
		world.Pump();
		RgbStatusDto rgbStatusDto4 = world.Host.Status(null);
		t.Check("lease/game-is-hold-game", rgbStatusDto4.Policy == "hold_game" && rgbStatusDto4.LeaseOk && world.Host.Hold.Policy == RgbPolicy.HoldGame && world.Host.Hold.DetectionAllowed);
		long epoch = world.Host.Hold.Epoch;
		world.Lease(game: true);
		world.Pump();
		t.Check("lease/renew-same-policy-no-epoch-bump", world.Host.Hold.Epoch == epoch);
		world.Lease();
		world.Pump();
		t.Check("lease/game-end-is-animate", world.Host.Hold.Policy == RgbPolicy.Animate && world.Host.Hold.Epoch == epoch + 1);
	}

	private void HoldGameBursts(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto status, out error);
		world.Pump();
		int count = simHidBackend.OutputLog.Count;
		int nvCalls = world.NvCalls;
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		RgbHostDevice rgbHostDevice2 = world.Dev("nv:10de:2c05:1458:4181:0:75");
		if (rgbHostDevice == null || rgbHostDevice2 == null)
		{
			t.Check("hold/devices", ok: false, "aura " + (rgbHostDevice != null) + " nv " + (rgbHostDevice2 != null));
			return;
		}
		long sent = rgbHostDevice.Sent;
		long sent2 = rgbHostDevice2.Sent;
		world.Lease(game: true);
		world.Pump();
		t.Check("hold/enter-game-one-burst-each", rgbHostDevice.Sent == sent + 1 && rgbHostDevice2.Sent == sent2 + 1, "aura " + (rgbHostDevice.Sent - sent) + " nv " + (rgbHostDevice2.Sent - sent2));
		t.Check("hold/enter-game-static-zero-bytes", simHidBackend.OutputLog.Count == count && world.NvCalls == nvCalls);
		sent = rgbHostDevice.Sent;
		sent2 = rgbHostDevice2.Sent;
		world.Host.Apply(Scene("breath", "#00ffff", 100, 40, null, 0L), out status, out error);
		world.Lease(game: true);
		world.Pump();
		t.Check("hold/game-change-one-burst-each", rgbHostDevice.Sent == sent + 1 && rgbHostDevice2.Sent == sent2 + 1, "aura " + (rgbHostDevice.Sent - sent) + " nv " + (rgbHostDevice2.Sent - sent2));
		RgbOutput? lastComposed = rgbHostDevice.LastComposed;
		int ok;
		if (lastComposed != null && lastComposed.Kind == RgbOutputKind.Hw)
		{
			RgbOutput? lastComposed2 = rgbHostDevice2.LastComposed;
			if (lastComposed2 != null && lastComposed2.Kind == RgbOutputKind.Hw && simHidBackend.OutputLog.Count > count)
			{
				ok = ((world.NvWrites >= 7) ? 1 : 0);
				goto IL_027c;
			}
		}
		ok = 0;
		goto IL_027c;
		IL_027c:
		t.Check("hold/game-change-is-hw-mode", (byte)ok != 0);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check("hold/status-anim-hw", Group(rgbStatusDto, "mb")?.Anim == "hw" && Group(rgbStatusDto, "gpu")?.Anim == "hw" && rgbStatusDto.Policy == "hold_game", Groups(rgbStatusDto));
		int count2 = simHidBackend.OutputLog.Count;
		int nvCalls2 = world.NvCalls;
		long heldByHost = rgbHostDevice.HeldByHost;
		long held = rgbHostDevice.Lane.Lane.Held;
		rgbHostDevice.Lane.Publish(rgbHostDevice.Id, rgbHostDevice.LastComposed);
		world.Host.NvLane.Publish(rgbHostDevice2.Id, rgbHostDevice2.LastComposed);
		world.Pump();
		t.Check("hold/second-frame-held", rgbHostDevice.HeldByHost == heldByHost + 1 && rgbHostDevice.Lane.Lane.Held == held + 1 && simHidBackend.OutputLog.Count == count2 && world.NvCalls == nvCalls2, "held " + (rgbHostDevice.HeldByHost - heldByHost));
		long num = rgbHostDevice.Sent + rgbHostDevice2.Sent;
		world.Run(10000, 500, lease: true, game: true);
		t.Check("hold/zero-sends-while-holding", simHidBackend.OutputLog.Count == count2 && world.NvCalls == nvCalls2 && rgbHostDevice.Sent + rgbHostDevice2.Sent == num);
		world.Lease();
		world.Pump();
		t.Check("hold/game-end-reinit-resends", simHidBackend.OutputLog.Count > count2 && world.NvCalls > nvCalls2);
	}

	private void FpsCap(RgbTest t)
	{
		World w = new World();
		SimHidBackend simHidBackend = w.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		w.Start();
		w.Lease();
		w.Host.Rescan(out string error);
		w.Pump();
		List<long> frames = new List<long>();
		simHidBackend.OnOutput = w.AuraResponder(0, (byte[] pkt) =>
		{
			if (pkt.Length > 1 && pkt[1] == 64)
			{
				if (frames.Count != 0)
				{
					List<long> list = frames;
					if (list[list.Count - 1] == w.C.NowMs)
					{
						return;
					}
				}
				frames.Add(w.C.NowMs);
			}
		});
		w.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error);
		for (int num = 0; num < 2100; num++)
		{
			w.C.Advance(1L);
			if (num % 1000 == 0)
			{
				w.Lease();
			}
			w.Pump();
		}
		int num2 = 0;
		int i;
		for (i = 0; i < frames.Count; i++)
		{
			int val = Enumerable.Count(frames, (long f) => f >= frames[i] && f < frames[i] + 1000);
			num2 = Math.Max(num2, val);
		}
		t.Check("fps/at-most-30-in-any-second", num2 <= 30, "max " + num2);
		t.Check("fps/positive-control-streams", frames.Count >= 50, "frames " + frames.Count);
		RgbHostDevice rgbHostDevice = w.Dev("aura:1aa6:0");
		RgbDevicePlan rgbDevicePlan = rgbHostDevice?.Plan;
		t.Check("fps/plan-full-30", rgbDevicePlan != null && rgbDevicePlan.Streaming && rgbDevicePlan.Fps == 30 && rgbHostDevice.IntervalMs == 34, rgbHostDevice?.Plan?.Code ?? "");
		t.Check("fps/port-never-tripped", rgbHostDevice != null && rgbHostDevice.Inner.Port.Health == DeviceHealthState.Active);
		RgbStatusDto st = w.Host.Status(null);
		int ok;
		if (Group(st, "argb")?.Anim == "full")
		{
			RgbGroupDto? rgbGroupDto = Group(st, "argb");
			ok = ((rgbGroupDto != null && rgbGroupDto.Fps == 30) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("fps/status-anim-full-30", (byte)ok != 0, Groups(st));
	}

	private void FrameCadence(RgbTest t)
	{
		(List<long>, bool, int) tuple = Jittered(legacyRelativeDeadline: false);
		(List<long>, bool, int) tuple2 = Jittered(legacyRelativeDeadline: true);
		t.Check("cadence/jitter-at-least-28-complete-fps", tuple.Item1.Count >= 1680 && tuple.Item3 == 34, "frames=" + tuple.Item1.Count + " interval=" + tuple.Item3);
		t.Check("cadence/jitter-keeps-30-sliding-cap", MaxFramesInWindow(tuple.Item1, 1000, 0) <= 30 && tuple.Item2, "max=" + MaxFramesInWindow(tuple.Item1, 1000, 0));
		t.Check("cadence/negative-relative-deadline-loses-rate", tuple2.Item1.Count < 1680 && tuple2.Item1.Count >= 1500 && tuple2.Item2 && tuple.Item1.Count > tuple2.Item1.Count + 60, "anchored=" + tuple.Item1.Count + " relative=" + tuple2.Item1.Count);
		t.Eq("cadence/late-wake-keeps-phase", 68L, RgbEngine.NextFrameDue(34L, 35L, 34));
		t.Eq("cadence/overdue-skips-historical-slots", 10030L, RgbEngine.NextFrameDue(34L, 10000L, 34));
		t.Eq("cadence/early-revision-keeps-deadline", 102L, RgbEngine.NextFrameDue(102L, 90L, 34));
		t.Eq("cadence/deadline-overflow-saturates", long.MaxValue, RgbEngine.NextFrameDue(9223372036854775797L, 9223372036854775798L, 34));
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		List<long> complete = new List<long>();
		simHidBackend.OnOutput = world.AuraResponder(0, (byte[] pkt) =>
		{
			if (pkt.Length >= 5 && pkt[1] == 64 && pkt[2] == 130 && pkt[3] + pkt[4] == 60)
			{
				complete.Add(world.C.NowMs);
			}
		});
		world.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error);
		world.Pump();
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		long nextFrameMs = rgbHostDevice.NextFrameMs;
		world.C.Advance(nextFrameMs - world.C.NowMs - 3);
		long num = world.Host.BumpRevision();
		world.Pump();
		RgbOutput? lastComposed = rgbHostDevice.LastComposed;
		t.Check("cadence/early-revision-publishes-on-existing-grid", lastComposed != null && lastComposed.Revision == num && rgbHostDevice.NextFrameMs == nextFrameMs && complete.Count == 2);
		int count = complete.Count;
		world.C.Advance(10000L);
		world.Lease();
		world.Pump();
		t.Check("cadence/long-pause-sends-one-latest-frame", complete.Count == count + 1 && rgbHostDevice.NextFrameMs > world.C.NowMs && rgbHostDevice.NextFrameMs - world.C.NowMs <= rgbHostDevice.IntervalMs && rgbHostDevice.LastComposed?.Revision == world.Host.Revision && rgbHostDevice.Inner.Port.Health == DeviceHealthState.Active);
		world.Lease(game: true);
		world.Pump();
		int count2 = complete.Count;
		world.Run(2000, 50, lease: true, game: true);
		RgbDevicePlan? plan = rgbHostDevice.Plan;
		t.Check("cadence/game-still-holds-after-jitter", plan != null && !plan.Streaming && complete.Count == count2);
		world.Host.Stop();
		static (List<long> Frames, bool Active, int Interval) Jittered(bool legacyRelativeDeadline)
		{
			World w = new World();
			SimHidBackend simHidBackend2 = w.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			w.Start();
			w.Lease();
			w.Host.Rescan(out string error2);
			w.Pump();
			List<long> frames = new List<long>();
			simHidBackend2.OnOutput = w.AuraResponder(0, (byte[] pkt) =>
			{
				if (pkt.Length >= 5 && pkt[1] == 64 && pkt[2] == 130 && pkt[3] + pkt[4] == 60)
				{
					frames.Add(w.C.NowMs);
				}
			});
			w.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error2);
			w.Pump();
			RgbHostDevice rgbHostDevice2 = w.Dev("aura:1aa6:0");
			long start = w.C.NowMs;
			long end = start + 60000;
			int[] array = new int[4] { 1, 4, 2, 3 };
			int num2 = 0;
			while (w.C.NowMs < end)
			{
				w.C.Advance(Math.Max(1L, rgbHostDevice2.NextFrameMs - w.C.NowMs) + array[num2++ % array.Length]);
				w.Lease();
				w.Pump();
				if (legacyRelativeDeadline)
				{
					rgbHostDevice2.NextFrameMs = w.C.NowMs + rgbHostDevice2.IntervalMs;
				}
			}
			bool item = rgbHostDevice2.Inner.Port.Health == DeviceHealthState.Active;
			int intervalMs = rgbHostDevice2.IntervalMs;
			w.Host.Stop();
			return (Frames: frames.Where((long at) => at >= start && at < end).ToList(), Active: item, Interval: intervalMs);
		}
	}

	private void RamCohort(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		RgbLane lane = new RgbLane("cohort", fakeClock);
		try
		{
			CohortFixtureDevice a = new CohortFixtureDevice("cohort-a", fakeClock)
			{
				CostMs = 10
			};
			CohortFixtureDevice cohortFixtureDevice = new CohortFixtureDevice("cohort-b", fakeClock)
			{
				CostMs = 15
			};
			lane.Add(a);
			lane.Add(cohortFixtureDevice);
			lane.SetPacing(a.Id, 34, 25);
			lane.SetPacing(cohortFixtureDevice.Id, 34, 25);
			bool posted = false;
			bool incorrectlyIdle = false;
			a.OnApply = () =>
			{
				a.OnApply = null;
				incorrectlyIdle = lane.WaitIdle(0);
				Task<bool> task = Task.Run(() => lane.PublishBatch(Pair(2)));
				posted = task.Wait(2000) && task.Result;
			};
			t.Check("ram-cohort/atomic-publish-admitted", lane.PublishBatch(Pair(1)));
			lane.Pump();
			t.Check("ram-cohort/io-does-not-hold-publication-lock", posted);
			t.Check("ram-cohort/frozen-transfer-not-idle-between-members", !incorrectlyIdle);
			t.Check("ram-cohort/frozen-pair-before-first-io", a.Values.SequenceEqual(new byte[1] { 1 }) && cohortFixtureDevice.Values.SequenceEqual(new byte[1] { 1 }) && lane.HasPending);
			int num = lane.Pump();
			t.Check("ram-cohort/slower-member-duty-controls-next-pair", num == 45 && a.Values.Count == 1 && cohortFixtureDevice.Values.Count == 1, "wait=" + num);
			fakeClock.Advance(num);
			lane.Pump();
			t.Check("ram-cohort/latest-pair-delivered-together", a.Values.SequenceEqual(new byte[2] { 1, 2 }) && cohortFixtureDevice.Values.SequenceEqual(new byte[2] { 1, 2 }));
			t.Check("ram-cohort/per-stick-duty-not-increased", a.At[1] - a.At[0] >= 40 && cohortFixtureDevice.At[1] - cohortFixtureDevice.At[0] >= 60);
			RgbLane legacy = new RgbLane("separate", new FakeClock(1000000L));
			try
			{
				CohortFixtureDevice la = new CohortFixtureDevice(a.Id, new FakeClock(1000000L));
				CohortFixtureDevice lb = new CohortFixtureDevice(cohortFixtureDevice.Id, new FakeClock(1000000L));
				legacy.Add(la);
				legacy.Add(lb);
				lb.OnApply = () =>
				{
					lb.OnApply = null;
					legacy.Publish(la.Id, Frame(2));
				};
				legacy.Publish(la.Id, Frame(1));
				legacy.Publish(lb.Id, Frame(1));
				legacy.Pump();
				t.Check("ram-cohort/negative-single-mailbox-mixes-samples", la.Values.SequenceEqual(new byte[1] { 2 }) && lb.Values.SequenceEqual(new byte[1] { 1 }));
				RgbLane validation = new RgbLane("validation", fakeClock);
				try
				{
					CohortFixtureDevice cohortFixtureDevice2 = new CohortFixtureDevice(a.Id, fakeClock);
					CohortFixtureDevice vb = new CohortFixtureDevice(cohortFixtureDevice.Id, fakeClock);
					validation.Add(cohortFixtureDevice2);
					validation.Add(vb);
					RgbLanePublication[] array = Pair(3);
					array[1] = new RgbLanePublication("missing", Frame(3));
					RgbLanePublication[] array2 = Pair(3);
					array2[1] = array2[0];
					t.Check("ram-cohort/missing-or-duplicate-refuses-entire-batch", !validation.PublishBatch(array) && !validation.PublishBatch(array2) && !validation.HasPending && cohortFixtureDevice2.Values.Count == 0 && vb.Values.Count == 0);
					cohortFixtureDevice2.OnApply = () =>
					{
						validation.Remove(vb.Id);
					};
					validation.PublishBatch(Pair(3));
					validation.Pump();
					t.Check("ram-cohort/removal-during-first-transfer-skips-second", cohortFixtureDevice2.Values.Count == 1 && vb.Values.Count == 0 && validation.Skipped == 1);
					using RgbLane rgbLane = new RgbLane("faults", fakeClock);
					CohortFixtureDevice cohortFixtureDevice3 = new CohortFixtureDevice(a.Id, fakeClock)
					{
						Throw = true
					};
					CohortFixtureDevice cohortFixtureDevice4 = new CohortFixtureDevice(cohortFixtureDevice.Id, fakeClock);
					rgbLane.Add(cohortFixtureDevice3);
					rgbLane.Add(cohortFixtureDevice4);
					rgbLane.PublishBatch(Pair(4));
					rgbLane.Pump();
					t.Check("ram-cohort/member-fault-does-not-stop-survivor", rgbLane.IsFaulted(cohortFixtureDevice3.Id) && cohortFixtureDevice4.Values.SequenceEqual(new byte[1] { 4 }));
					t.Check("ram-cohort/faulted-batch-refused-survivor-single-admitted", !rgbLane.PublishBatch(Pair(5)) && rgbLane.Publish(cohortFixtureDevice4.Id, Frame(5)));
					rgbLane.Pump();
					t.Check("ram-cohort/survivor-not-starved", cohortFixtureDevice4.Values.SequenceEqual(new byte[2] { 4, 5 }));
					RgbLane edited = new RgbLane("edit-during-transfer", fakeClock);
					try
					{
						CohortFixtureDevice xa = new CohortFixtureDevice(a.Id, fakeClock);
						CohortFixtureDevice xb = new CohortFixtureDevice(cohortFixtureDevice.Id, fakeClock);
						edited.Add(xa);
						edited.Add(xb);
						xa.OnApply = () =>
						{
							xa.OnApply = null;
							edited.Publish(xa.Id, new RgbOutput
							{
								Kind = RgbOutputKind.Off,
								Revision = 8L
							});
							edited.Publish(xb.Id, new RgbOutput
							{
								Kind = RgbOutputKind.Off,
								Revision = 8L
							});
						};
						edited.PublishBatch(Pair(6));
						edited.Pump();
						t.Check("ram-cohort/scene-off-cannot-split-in-flight-pair", xa.Outputs.Count == 1 && xb.Outputs.Count == 1 && xa.Outputs[0].Revision == 7 && xb.Outputs[0].Revision == 7);
						edited.Pump();
						int ok;
						if (xa.Outputs.Count == 2 && xb.Outputs.Count == 2)
						{
							List<RgbOutput> outputs = xa.Outputs;
							if (outputs[outputs.Count - 1].Kind == RgbOutputKind.Off)
							{
								List<RgbOutput> outputs2 = xb.Outputs;
								ok = ((outputs2[outputs2.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
								goto IL_07b1;
							}
						}
						ok = 0;
						goto IL_07b1;
						IL_07b1:
						t.Check("ram-cohort/scene-off-remains-latest-for-next-dispatch", (byte)ok != 0);
						RgbSceneDto rgbSceneDto = Scene("wave", "#ff0000", 100, 50, null, 0L);
						rgbSceneDto.PowerFx = "none";
						World world = new World();
						world.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
						world.Start();
						world.Lease();
						CohortFixtureDevice cohortFixtureDevice5 = new CohortFixtureDevice(a.Id, world.C, world.Host.Hold);
						CohortFixtureDevice cohortFixtureDevice6 = new CohortFixtureDevice(cohortFixtureDevice.Id, world.C, world.Host.Hold);
						RgbHostDevice rgbHostDevice = new RgbHostDevice(cohortFixtureDevice5, world.Host.SmbusLane, world.C);
						RgbHostDevice rgbHostDevice2 = new RgbHostDevice(cohortFixtureDevice6, world.Host.SmbusLane, world.C);
						world.Host.Engine.EnqueueRegister(rgbHostDevice, null, "simulated-cohort");
						world.Host.Engine.EnqueueRegister(rgbHostDevice2, null, "simulated-cohort");
						world.Pump();
						rgbHostDevice.NextFrameMs = world.C.NowMs + 34;
						rgbHostDevice2.NextFrameMs = world.C.NowMs + 67;
						int count = cohortFixtureDevice5.Outputs.Count;
						int count2 = cohortFixtureDevice6.Outputs.Count;
						world.C.Advance(35L);
						world.Lease();
						world.Pump();
						int ok2;
						if (cohortFixtureDevice5.Outputs.Count == count + 1 && cohortFixtureDevice6.Outputs.Count == count2 + 1 && rgbHostDevice.NextFrameMs == rgbHostDevice2.NextFrameMs)
						{
							List<RgbOutput> outputs3 = cohortFixtureDevice5.Outputs;
							Rgb8[] frame = outputs3[outputs3.Count - 1].Frame;
							List<RgbOutput> outputs4 = cohortFixtureDevice6.Outputs;
							ok2 = (frame.SequenceEqual(outputs4[outputs4.Count - 1].Frame) ? 1 : 0);
						}
						else
						{
							ok2 = 0;
						}
						t.Check("ram-cohort/engine-realigns-independent-cadence", (byte)ok2 != 0);
						List<RgbOutput> outputs5 = cohortFixtureDevice5.Outputs;
						long publishedAtUs = outputs5[outputs5.Count - 1].PublishedAtUs;
						List<RgbOutput> outputs6 = cohortFixtureDevice6.Outputs;
						int ok3;
						if (publishedAtUs == outputs6[outputs6.Count - 1].PublishedAtUs)
						{
							List<RgbOutput> outputs7 = cohortFixtureDevice5.Outputs;
							long publishSequence = outputs7[outputs7.Count - 1].PublishSequence;
							List<RgbOutput> outputs8 = cohortFixtureDevice6.Outputs;
							ok3 = ((publishSequence != outputs8[outputs8.Count - 1].PublishSequence) ? 1 : 0);
						}
						else
						{
							ok3 = 0;
						}
						t.Check("ram-cohort/host-stamps-one-publication-time", (byte)ok3 != 0);
						t.Check("ram-cohort/engine-preserves-30fps-and-25percent", rgbHostDevice.IntervalMs == 34 && rgbHostDevice2.IntervalMs == 34 && rgbHostDevice.RamDutyPct == 25 && rgbHostDevice2.RamDutyPct == 25);
						world.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out RgbStatusDto status, out string error);
						world.Run(100, 10);
						int count3 = cohortFixtureDevice5.Outputs.Count;
						int count4 = cohortFixtureDevice6.Outputs.Count;
						world.Run(1000, 10);
						t.Check("ram-cohort/static-remains-event-driven", cohortFixtureDevice5.Outputs.Count == count3 && cohortFixtureDevice6.Outputs.Count == count4);
						RgbSceneDto rgbSceneDto2 = Scene("static", "#0000ff", 100, 50, null, 0L);
						rgbSceneDto2.On = false;
						rgbSceneDto2.PowerFx = "none";
						world.Host.Apply(rgbSceneDto2, out status, out error);
						world.Run(100, 10);
						List<RgbOutput> outputs9 = cohortFixtureDevice5.Outputs;
						int ok4;
						if (outputs9[outputs9.Count - 1].Kind == RgbOutputKind.Off)
						{
							List<RgbOutput> outputs10 = cohortFixtureDevice6.Outputs;
							ok4 = ((outputs10[outputs10.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
						}
						else
						{
							ok4 = 0;
						}
						t.Check("ram-cohort/off-still-reaches-each-member", (byte)ok4 != 0);
						world.Host.Apply(rgbSceneDto, out status, out error);
						world.Run(100, 10);
						world.Lease(game: true);
						world.Pump();
						world.Run(100, 10, lease: true, game: true);
						int count5 = cohortFixtureDevice5.Outputs.Count;
						int count6 = cohortFixtureDevice6.Outputs.Count;
						world.Run(2000, 10, lease: true, game: true);
						int ok5;
						if (cohortFixtureDevice5.Outputs.Count == count5 && cohortFixtureDevice6.Outputs.Count == count6)
						{
							RgbDevicePlan? plan = rgbHostDevice.Plan;
							if (plan != null && !plan.Streaming)
							{
								RgbDevicePlan? plan2 = rgbHostDevice2.Plan;
								ok5 = ((plan2 != null && !plan2.Streaming) ? 1 : 0);
								goto IL_0c6b;
							}
						}
						ok5 = 0;
						goto IL_0c6b;
						IL_0c6b:
						t.Check("ram-cohort/game-hold-does-not-stream", (byte)ok5 != 0);
						world.Host.Stop();
						World world2 = new World();
						world2.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
						world2.Start();
						world2.Lease();
						CohortFixtureDevice cohortFixtureDevice7 = new CohortFixtureDevice("mixed-fast", world2.C, world2.Host.Hold);
						CohortFixtureDevice cohortFixtureDevice8 = new CohortFixtureDevice("mixed-slow", world2.C, world2.Host.Hold, 4);
						RgbHostDevice rgbHostDevice3 = new RgbHostDevice(cohortFixtureDevice7, world2.Host.SmbusLane, world2.C);
						RgbHostDevice rgbHostDevice4 = new RgbHostDevice(cohortFixtureDevice8, world2.Host.SmbusLane, world2.C);
						world2.Host.Engine.EnqueueRegister(rgbHostDevice3, null, "simulated-mixed");
						world2.Host.Engine.EnqueueRegister(rgbHostDevice4, null, "simulated-mixed");
						world2.Pump();
						int count7 = cohortFixtureDevice8.Outputs.Count;
						int count8 = cohortFixtureDevice7.Outputs.Count;
						world2.C.Advance(70L);
						world2.Lease();
						world2.Pump();
						t.Check("ram-cohort/mixed-4-and-30fps-remain-independent", cohortFixtureDevice7.Outputs.Count > count8 && cohortFixtureDevice8.Outputs.Count == count7 && rgbHostDevice3.IntervalMs == 34 && rgbHostDevice4.IntervalMs == 255);
						world2.Run(1000, 10);
						t.Check("ram-cohort/mixed-slow-cap-not-raised", cohortFixtureDevice8.At.Count >= 3 && cohortFixtureDevice8.At.Zip(cohortFixtureDevice8.At.Skip(1), (long x, long y) => y - x).All((long x) => x >= 255));
						world2.Host.Stop();
						World world3 = new World();
						world3.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
						world3.Start();
						world3.Lease();
						CohortFixtureDevice cohortFixtureDevice9 = new CohortFixtureDevice("order-slow", world3.C, world3.Host.Hold, 4);
						CohortFixtureDevice cohortFixtureDevice10 = new CohortFixtureDevice("order-fast-a", world3.C, world3.Host.Hold);
						CohortFixtureDevice cohortFixtureDevice11 = new CohortFixtureDevice("order-fast-b", world3.C, world3.Host.Hold);
						RgbHostDevice rgbHostDevice5 = new RgbHostDevice(cohortFixtureDevice9, world3.Host.SmbusLane, world3.C);
						RgbHostDevice rgbHostDevice6 = new RgbHostDevice(cohortFixtureDevice10, world3.Host.SmbusLane, world3.C);
						RgbHostDevice rgbHostDevice7 = new RgbHostDevice(cohortFixtureDevice11, world3.Host.SmbusLane, world3.C);
						RgbHostDevice[] array3 = new RgbHostDevice[3] { rgbHostDevice5, rgbHostDevice6, rgbHostDevice7 };
						foreach (RgbHostDevice dev in array3)
						{
							world3.Host.Engine.EnqueueRegister(dev, null, "simulated-order");
						}
						world3.Pump();
						rgbHostDevice5.NextFrameMs = world3.C.NowMs + 200;
						rgbHostDevice6.NextFrameMs = world3.C.NowMs + 34;
						rgbHostDevice7.NextFrameMs = world3.C.NowMs + 67;
						int count9 = cohortFixtureDevice9.Outputs.Count;
						int count10 = cohortFixtureDevice10.Outputs.Count;
						int count11 = cohortFixtureDevice11.Outputs.Count;
						world3.C.Advance(35L);
						world3.Lease();
						world3.Pump();
						int ok6;
						if (cohortFixtureDevice10.Outputs.Count == count10 + 1 && cohortFixtureDevice11.Outputs.Count == count11 + 1 && cohortFixtureDevice9.Outputs.Count == count9)
						{
							List<RgbOutput> outputs11 = cohortFixtureDevice10.Outputs;
							long publishedAtUs2 = outputs11[outputs11.Count - 1].PublishedAtUs;
							List<RgbOutput> outputs12 = cohortFixtureDevice11.Outputs;
							ok6 = ((publishedAtUs2 == outputs12[outputs12.Count - 1].PublishedAtUs) ? 1 : 0);
						}
						else
						{
							ok6 = 0;
						}
						t.Check("ram-cohort/slow-discovered-first-does-not-split-fast-peers", (byte)ok6 != 0);
						world3.Host.Stop();
						World world4 = new World();
						world4.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
						world4.Start();
						world4.Lease();
						CohortFixtureDevice cohortFixtureDevice12 = new CohortFixtureDevice("survivor-dead", world4.C, world4.Host.Hold)
						{
							Throw = true
						};
						CohortFixtureDevice cohortFixtureDevice13 = new CohortFixtureDevice("survivor-a", world4.C, world4.Host.Hold);
						CohortFixtureDevice cohortFixtureDevice14 = new CohortFixtureDevice("survivor-b", world4.C, world4.Host.Hold);
						RgbHostDevice rgbHostDevice8 = new RgbHostDevice(cohortFixtureDevice13, world4.Host.SmbusLane, world4.C);
						RgbHostDevice rgbHostDevice9 = new RgbHostDevice(cohortFixtureDevice14, world4.Host.SmbusLane, world4.C);
						world4.Host.Engine.EnqueueRegister(new RgbHostDevice(cohortFixtureDevice12, world4.Host.SmbusLane, world4.C), null, "simulated-fault");
						world4.Host.Engine.EnqueueRegister(rgbHostDevice8, null, "simulated-survivor");
						world4.Host.Engine.EnqueueRegister(rgbHostDevice9, null, "simulated-survivor");
						world4.Pump();
						rgbHostDevice8.NextFrameMs = world4.C.NowMs + 34;
						rgbHostDevice9.NextFrameMs = world4.C.NowMs + 67;
						int count12 = cohortFixtureDevice13.Outputs.Count;
						int count13 = cohortFixtureDevice14.Outputs.Count;
						world4.C.Advance(35L);
						world4.Lease();
						world4.Pump();
						t.Check("ram-cohort/faulted-active-port-does-not-split-survivors", world4.Host.SmbusLane.Lane.IsFaulted(cohortFixtureDevice12.Id) && cohortFixtureDevice13.Outputs.Count == count12 + 1 && cohortFixtureDevice14.Outputs.Count == count13 + 1 && rgbHostDevice8.NextFrameMs == rgbHostDevice9.NextFrameMs);
						world4.Host.Stop();
						RgbSceneDto rgbSceneDto3 = Scene("wave", "#ff0000", 0, 50, null, 0L);
						rgbSceneDto3.PowerFx = "none";
						World world5 = new World();
						world5.Store.State = new RgbStoredState(rgbSceneDto3, Configured: true, RamConsent: false);
						world5.Start();
						world5.Lease();
						CohortFixtureDevice cohortFixtureDevice15 = new CohortFixtureDevice("black-a", world5.C, world5.Host.Hold);
						CohortFixtureDevice cohortFixtureDevice16 = new CohortFixtureDevice("black-b", world5.C, world5.Host.Hold);
						world5.Host.Engine.EnqueueRegister(new RgbHostDevice(cohortFixtureDevice15, world5.Host.SmbusLane, world5.C), null, "simulated-black");
						world5.Host.Engine.EnqueueRegister(new RgbHostDevice(cohortFixtureDevice16, world5.Host.SmbusLane, world5.C), null, "simulated-black");
						world5.Pump();
						int count14 = cohortFixtureDevice15.Outputs.Count;
						int count15 = cohortFixtureDevice16.Outputs.Count;
						world5.Run(1000, 10);
						t.Check("ram-cohort/all-unchanged-stream-does-not-republish", count14 > 0 && count15 > 0 && cohortFixtureDevice15.Outputs.Count == count14 && cohortFixtureDevice16.Outputs.Count == count15);
						world5.Host.Stop();
						int[] array4 = new int[3] { 1, 2, 4 };
						for (int num2 = 0; num2 < array4.Length; num2++)
						{
							int num3 = array4[num2];
							FakeClock dc = new FakeClock(1000000L);
							using RgbLane rgbLane2 = new RgbLane("duty-" + num3, dc);
							CohortFixtureDevice[] array5 = (from i in Enumerable.Range(0, num3)
								select new CohortFixtureDevice("duty-" + i, dc)
								{
									CostMs = i + 5
								}).ToArray();
							RgbLanePublication[] array6 = array5.Select((CohortFixtureDevice x) => new RgbLanePublication(x.Id, Frame(1))).ToArray();
							int share = RgbEngine.RamShare(num3);
							CohortFixtureDevice[] array7 = array5;
							foreach (CohortFixtureDevice cohortFixtureDevice17 in array7)
							{
								rgbLane2.Add(cohortFixtureDevice17);
								rgbLane2.SetPacing(cohortFixtureDevice17.Id, 34, share);
							}
							for (int num5 = 0; num5 < 4; num5++)
							{
								if (num3 == 1)
								{
									rgbLane2.Publish(array5[0].Id, Frame((byte)(num5 + 1)));
								}
								else
								{
									for (int num6 = 0; num6 < array6.Length; num6++)
									{
										array6[num6] = new RgbLanePublication(array5[num6].Id, Frame((byte)(num5 + 1)));
									}
									rgbLane2.PublishBatch(array6);
								}
								int num7 = rgbLane2.Pump();
								if (num7 > 0)
								{
									dc.Advance(num7);
									rgbLane2.Pump();
								}
							}
							t.Check("ram-cohort/duty-preserved-for-" + num3 + "-sticks", array5.All((CohortFixtureDevice d) => d.At.Count == 4 && d.At.Zip(d.At.Skip(1), (long x, long y) => y - x).All((long gap) => gap >= Math.Max(34, d.CostMs * 100 / share))) && share * num3 <= 50);
						}
					}
					finally
					{
						if (edited != null)
						{
							((IDisposable)edited).Dispose();
						}
					}
				}
				finally
				{
					if (validation != null)
					{
						((IDisposable)validation).Dispose();
					}
				}
			}
			finally
			{
				if (legacy != null)
				{
					((IDisposable)legacy).Dispose();
				}
			}
		}
		finally
		{
			if (lane != null)
			{
				((IDisposable)lane).Dispose();
			}
		}
		static RgbOutput Frame(byte value)
		{
			return new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Revision = 7L,
				Frame = new Rgb8[1]
				{
					new Rgb8(value, 0, 0)
				}
			};
		}
		static RgbLanePublication[] Pair(byte value)
		{
			return new RgbLanePublication[2]
			{
				new RgbLanePublication("cohort-a", Frame(value)),
				new RgbLanePublication("cohort-b", Frame(value))
			};
		}
	}

	private void RamWaitsForRamSoftware(RgbTest t)
	{
		World w = new World();
		SimSmbusBackend smbus = new SimSmbusBackend(w.T, isPiix4: false, SmbusDimmGen.Ddr5);
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		byte[] array = new byte[2] { 113, 115 };
		foreach (byte addr in array)
		{
			byte[] mem = new byte[65536];
			byte[] bytes = Encoding.ASCII.GetBytes("AUDA0-E6K5-0101");
			Array.Copy(bytes, 0, mem, 4096, bytes.Length);
			mem[7170] = 8;
			mem[7171] = 8;
			mem[7187] = 5;
			int ptr = 0;
			SimSmbusDevice simSmbusDevice = smbus.AddDevice(addr);
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				switch (op.Command)
				{
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
				case 175:
					return new byte[1] { (byte)(op.Command - 160) };
				case 129:
					return new byte[1] { mem[ptr] };
				default:
					return new byte[1] { 255 };
				}
			};
			simSmbusDevice.OnWrite = (SmbusOp op) =>
			{
				byte[] data = op.Data;
				if (op.Command == 0)
				{
					ptr = (data[0] << 8) | data[1];
				}
				else if (op.Command == 1)
				{
					mem[ptr] = data[0];
				}
				else if (op.Command == 3)
				{
					Array.Copy(data, 0, mem, ptr, data.Length);
				}
				return true;
			};
		}
		w.SmbusBackend = (SmbusDimmGen _) => smbus;
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => new FakeTimerScope(w.T);
		w.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true);
		w.Conflicts.Processes.Add("LightingService");
		w.Start();
		w.Lease();
		w.Run(25000, 100);
		int num = Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram);
		t.Check("ram-wait/no-smbus-traffic-while-armoury-runs", num == 0 && smbus.Log.Count == 0 && mutex.AcquireCalls == 0, "rams=" + num + " log=" + smbus.Log.Count);
		t.Check("ram-wait/logged", RgbSelftestRunner.Capture.Count("smbus detection waits for Armoury Crate to close") == 1);
		w.Conflicts.Processes.Clear();
		w.Run(35000, 250);
		num = Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram);
		t.Check("ram-wait/detected-after-it-closed", num == 2 && RgbSelftestRunner.Capture.Count("smbus detection resumes") == 1, "rams=" + num);
		w.Host.Stop();
		w.Run(500, 100, lease: false);
	}

	private void EneRamOwner(RgbTest t)
	{
		World w = new World();
		SimSmbusBackend smbus = new SimSmbusBackend(w.T, isPiix4: false, SmbusDimmGen.Ddr5);
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		List<SmbusDimmGen> gens = new List<SmbusDimmGen>();
		byte[] array = new byte[4] { 113, 115, 116, 118 };
		foreach (byte addr in array)
		{
			byte[] mem = new byte[65536];
			byte[] bytes = Encoding.ASCII.GetBytes("AUDA0-E6K5-0101");
			Array.Copy(bytes, 0, mem, 4096, bytes.Length);
			mem[7170] = 8;
			mem[7171] = 8;
			mem[7187] = 5;
			int ptr = 0;
			SimSmbusDevice simSmbusDevice = smbus.AddDevice(addr);
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				switch (op.Command)
				{
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
				case 175:
					return new byte[1] { (byte)(op.Command - 160) };
				case 129:
					return new byte[1] { mem[ptr] };
				default:
					return new byte[1] { 255 };
				}
			};
			simSmbusDevice.OnWrite = (SmbusOp op) =>
			{
				byte[] data = op.Data;
				if (op.Command == 0)
				{
					ptr = (data[0] << 8) | data[1];
				}
				else if (op.Command == 1)
				{
					mem[ptr] = data[0];
				}
				else if (op.Command == 3)
				{
					Array.Copy(data, 0, mem, ptr, data.Length);
				}
				return true;
			};
		}
		w.SmbusBackend = (SmbusDimmGen g) =>
		{
			gens.Add(g);
			return smbus;
		};
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => new FakeTimerScope(w.T);
		w.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true);
		RgbSelftestRunner.Capture.Trace = w.T;
		w.Start();
		w.Lease();
		w.Run(22000, 100);
		List<string> values = (from x in w.Host.Engine.Devices
			where x.Family == RgbFamily.EneDram
			select x.Id into x
			orderby x
			select x).ToList();
		t.Check("ene-owner/backend-built-for-ddr5", gens.Count == 1 && gens[0] == SmbusDimmGen.Ddr5, string.Join(",", gens));
		t.Check("ene-owner/four-controllers-registered", string.Join(",", values) == "ram:e71,ram:e73,ram:e74,ram:e76", string.Join(",", values));
		Rgb8 eneWant = RgbFxMath.ToLed(new Rgb8(124, 77, byte.MaxValue));
		t.Check("ene-owner/colour-written", smbus.Log.Any(((byte Addr, SmbusOp Op) l) => l.Addr == 113 && l.Op.Write && l.Op.Command == 3 && l.Op.Data.SequenceEqual(new byte[3] { eneWant.R, eneWant.B, eneWant.G })));
		t.Check("ene-owner/only-70-77-and-no-write-to-77", smbus.Log.All(((byte Addr, SmbusOp Op) l) => l.Addr >= 112 && l.Addr <= 119) && !smbus.Log.Any(((byte Addr, SmbusOp Op) l) => l.Addr == 119 && l.Op.Write) && smbus.DeniedCount == 0, "denied " + smbus.DeniedCount);
		t.Check("ene-owner/mutex-balanced", mutex.AcquireCalls > 0 && mutex.AcquireCalls == mutex.ReleaseCalls && !mutex.Held);
		t.Check("ene-owner/no-log-inside-mutex-hold", !w.T.LogInsideHold());
		RgbStatusDto rgbStatusDto = w.Host.Status(null);
		int ok;
		if (rgbStatusDto.Transports?.Smbus == "ok")
		{
			RgbRamDto ram = rgbStatusDto.Ram;
			if (ram != null && ram.Consent && ram.Smbios == "vcolor_ddr5" && ram.Sticks == 4)
			{
				ok = ((Group(rgbStatusDto, "ram")?.Name == "V-Color") ? 1 : 0);
				goto IL_04a0;
			}
		}
		ok = 0;
		goto IL_04a0;
		IL_04a0:
		t.Check("ene-owner/status", (byte)ok != 0, rgbStatusDto.Transports?.Smbus + " " + rgbStatusDto.Ram?.Smbios + " " + Groups(rgbStatusDto));
	}

	private static byte[] AddEne(SimSmbusBackend smbus, byte addr)
	{
		byte[] mem = new byte[65536];
		byte[] bytes = Encoding.ASCII.GetBytes("AUDA0-E6K5-0101");
		Array.Copy(bytes, 0, mem, 4096, bytes.Length);
		mem[7170] = 8;
		mem[7171] = 8;
		mem[7187] = 5;
		int ptr = 0;
		SimSmbusDevice simSmbusDevice = smbus.AddDevice(addr);
		simSmbusDevice.OnRead = (SmbusOp op) =>
		{
			switch (op.Command)
			{
			case 160:
			case 161:
			case 162:
			case 163:
			case 164:
			case 165:
			case 166:
			case 167:
			case 168:
			case 169:
			case 170:
			case 171:
			case 172:
			case 173:
			case 174:
			case 175:
				return new byte[1] { (byte)(op.Command - 160) };
			case 129:
				return new byte[1] { mem[ptr] };
			default:
				return new byte[1] { 255 };
			}
		};
		simSmbusDevice.OnWrite = (SmbusOp op) =>
		{
			byte[] data = op.Data;
			if (op.Command == 0)
			{
				ptr = (data[0] << 8) | data[1];
			}
			else if (op.Command == 1)
			{
				mem[ptr] = data[0];
			}
			else if (op.Command == 3)
			{
				Array.Copy(data, 0, mem, ptr, data.Length);
			}
			return true;
		};
		return mem;
	}

	private void EneRamTransient(RgbTest t)
	{
		World w = new World();
		SimSmbusBackend smbus = new SimSmbusBackend(w.T, isPiix4: false, SmbusDimmGen.Ddr5);
		byte[] mem = AddEne(smbus, 113);
		w.SmbusBackend = (SmbusDimmGen _) => smbus;
		w.SmbusMutex = () => new FakeSmbusMutex(w.T);
		w.SmbusTimer = () => new FakeTimerScope(w.T);
		w.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true);
		w.Start();
		w.Lease();
		w.Run(22000, 100);
		smbus.FailAt[smbus.CallCount + 1] = TxResult.BusError;
		w.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto _, out string _);
		w.Run(3000, 100);
		bool ok = Enumerable.Range(0, 8).All((int k) => mem[33024 + 3 * k] == 0 && mem[33024 + 3 * k + 1] == 0 && mem[33024 + 3 * k + 2] == byte.MaxValue);
		t.Check("ene-transient/no-trip", w.Host.Consent && !w.Host.RamTripped && Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram) == 1, "consent " + w.Host.Consent + " tripped " + w.Host.RamTripped);
		t.Check("ene-transient/static-colour-arrives-after-retry", ok);
		t.Check("ene-transient/logged", RgbSelftestRunner.Capture.Count("smbus: transient BusError at 0x71 (1/8 in 60s), retried in 200ms") == 1);
		w.Host.Stop();
		w.Run(500, 100, lease: false);
	}

	private void EneRamTrip(RgbTest t)
	{
		World w = new World();
		SimSmbusBackend smbus = new SimSmbusBackend(w.T, isPiix4: false, SmbusDimmGen.Ddr5);
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		AddEne(smbus, 113);
		AddEne(smbus, 115);
		w.SmbusBackend = (SmbusDimmGen _) => smbus;
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => new FakeTimerScope(w.T);
		w.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true);
		RgbSelftestRunner.Capture.Trace = w.T;
		w.Start();
		w.Lease();
		w.Run(22000, 100);
		t.Check("ene-trip/driven-before", Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram) == 2 && w.Host.Consent && !w.Host.RamTripped);
		for (int num = 1; num <= 40; num++)
		{
			smbus.FailAt[smbus.CallCount + num] = TxResult.BusError;
		}
		w.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		w.Run(30000, 100);
		t.Check("ene-trip/consent-off-and-tripped", !w.Host.Consent && w.Host.RamTripped, "consent " + w.Host.Consent + " tripped " + w.Host.RamTripped);
		t.Check("ene-trip/persisted", w.Store.State.RamTripped && !w.Store.State.RamConsent);
		RgbStatusDto rgbStatusDto = w.Host.Status(null);
		RgbRamDto ram = rgbStatusDto.Ram;
		t.Check("ene-trip/status", ram != null && ram.Tripped && !ram.Consent && rgbStatusDto.Transports?.Smbus == "no_consent", rgbStatusDto.Ram?.Tripped + " " + rgbStatusDto.Transports?.Smbus);
		int callCount = smbus.CallCount;
		w.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out status, out error);
		w.Run(5000, 100);
		t.Eq("ene-trip/no-traffic-after", callCount, smbus.CallCount);
		int ok;
		if (w.Host.RamConsent(1, out RgbStatusDto status2, out error) && !w.Host.RamTripped && w.Host.Consent)
		{
			ram = status2?.Ram;
			if (ram != null && !ram.Tripped)
			{
				ok = ((!w.Store.State.RamTripped) ? 1 : 0);
				goto IL_0435;
			}
		}
		ok = 0;
		goto IL_0435;
		IL_0435:
		t.Check("ene-trip/user-reenables", (byte)ok != 0);
		smbus.FailAt.Clear();
		w.Run(25000, 100);
		t.Check("ene-trip/reenable-brings-back-all-modules", Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram) == 2 && RgbSelftestRunner.Capture.Count("checked again (user turned ram lighting on)") == 1, "rams=" + Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice x) => x.Family == RgbFamily.EneDram));
		World w2 = new World();
		SimSmbusBackend smbus2 = new SimSmbusBackend(w2.T, isPiix4: false, SmbusDimmGen.Ddr5);
		AddEne(smbus2, 113);
		w2.SmbusBackend = (SmbusDimmGen _) => smbus2;
		w2.SmbusMutex = () => new FakeSmbusMutex(w2.T);
		w2.SmbusTimer = () => new FakeTimerScope(w2.T);
		w2.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true, RamTripped: true);
		w2.Start();
		w2.Lease();
		w2.Run(22000, 100);
		t.Check("ene-trip/survives-restart", !w2.Host.Consent && w2.Host.RamTripped && smbus2.CallCount == 0, "calls " + smbus2.CallCount);
		World w4 = new World
		{
			Smbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME Z390-A", new SmbiosMemory("DIMM_A2", "G Skill Intl", "F4-3600C16-8GTZR", 26), new SmbiosMemory("DIMM_B2", "G Skill Intl", "F4-3600C16-8GTZR", 26))
		};
		SimSmbusBackend smbus4 = new SimSmbusBackend(w4.T);
		AddEne(smbus4, 112);
		w4.SmbusBackend = (SmbusDimmGen _) => smbus4;
		w4.SmbusMutex = () => new FakeSmbusMutex(w4.T);
		w4.SmbusTimer = () => new FakeTimerScope(w4.T);
		w4.Store.State = new RgbStoredState(Scene("static", "#7c4dff", 100, 50, null, 0L), Configured: true, RamConsent: true);
		w4.Start();
		w4.Lease();
		w4.Run(22000, 100);
		for (int num2 = 1; num2 <= 40; num2++)
		{
			smbus4.FailAt[smbus4.CallCount + num2] = TxResult.BusError;
		}
		w4.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out status, out error);
		w4.Run(30000, 100);
		t.Check("ene-trip/ddr4-no-persistent-trip", w4.Host.Consent && !w4.Host.RamTripped && w4.Host.Engine.Devices.Any((RgbHostDevice x) => x.Family == RgbFamily.EneDram), "consent " + w4.Host.Consent);
	}

	private void RamTimerBoost(RgbTest t)
	{
		World w = new World
		{
			Smbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME Z390-A", new SmbiosMemory("DIMM_A2", "Corsair", "CMW16GX4M2D3600C18", 26), new SmbiosMemory("DIMM_B2", "Corsair", "CMW16GX4M2D3600C18", 26))
		};
		SimSmbusBackend smbus = new SimSmbusBackend(w.T);
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		FakeTimerScope timer = new FakeTimerScope(w.T);
		byte[] info = Info(256);
		SimSmbusDevice stick = smbus.AddDevice(88);
		stick.Regs[67] = 27;
		stick.Regs[68] = 4;
		stick.Regs[66] = CorsairDramCrc8.Compute(info);
		int index = 0;
		List<long> writes = new List<long>();
		smbus.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = smbus.Log;
			var (b, smbusOp) = log[log.Count - 1];
			if (b == 88)
			{
				if (smbusOp.Write && smbusOp.Command == 33)
				{
					index = 0;
				}
				else if (!smbusOp.Write && smbusOp.Command == 64)
				{
					stick.Regs[64] = info[index++ % info.Length];
				}
				if (smbusOp.Write && smbusOp.Command != 33 && smbusOp.Command != 97)
				{
					writes.Add(w.C.NowMs);
				}
			}
		};
		w.SmbusBackend = (SmbusDimmGen _) => smbus;
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => timer;
		w.Store.State = new RgbStoredState(Scene("wave", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: true);
		RgbSelftestRunner.Capture.Trace = w.T;
		w.Start();
		w.Lease();
		w.Pump();
		t.Check("ram/no-smbus-before-boot-delay", smbus.CallCount == 0 && mutex.AcquireCalls == 0);
		w.Run(20500, 100);
		RgbHostDevice rgbHostDevice = w.Host.Engine.Devices.FirstOrDefault((RgbHostDevice x) => x.Family == RgbFamily.CorsairDram);
		t.Check("ram/detected-after-20s", rgbHostDevice != null && smbus.CallCount > 0, "calls " + smbus.CallCount);
		t.Check("ram/timer-boost-in-animate", timer.Calls.Contains(value: true));
		w.Run(2000, 10);
		int num = MaxFramesInWindow(writes.ToList(), 1000, 50);
		t.Eq("ram/duty-shared-between-sticks", "25 25 12 6 5", string.Join(" ", new int[5] { 1, 2, 4, 8, 16 }.Select(RgbEngine.RamShare)));
		t.Check("ram/at-most-corsair-fps", num <= 30 && num >= 2, "max " + num);
		RgbDevicePlan rgbDevicePlan = rgbHostDevice?.Plan;
		t.Check("ram/plan-slow-corsair-fps-duty-25", rgbDevicePlan != null && rgbDevicePlan.Streaming && rgbDevicePlan.Fps == 30 && rgbDevicePlan.DutyPct == 25, rgbHostDevice?.Plan?.Code ?? "");
		t.Check("ram/mutex-balanced", mutex.AcquireCalls > 0 && mutex.AcquireCalls == mutex.ReleaseCalls && !mutex.Held, mutex.AcquireCalls + "/" + mutex.ReleaseCalls);
		t.Check("ram/no-log-inside-mutex-hold", !w.T.LogInsideHold());
		RgbStatusDto rgbStatusDto = w.Host.Status(null);
		int ok;
		if (rgbStatusDto.Transports?.Smbus == "ok")
		{
			RgbRamDto ram = rgbStatusDto.Ram;
			if (ram != null && ram.Consent && ram.Smbios == "corsair_ddr4" && ram.Sticks == 1 && Group(rgbStatusDto, "ram")?.Anim == "slow")
			{
				RgbGroupDto? rgbGroupDto = Group(rgbStatusDto, "ram");
				ok = ((rgbGroupDto != null && rgbGroupDto.Fps == 30) ? 1 : 0);
				goto IL_0503;
			}
		}
		ok = 0;
		goto IL_0503;
		IL_07db:
		int ok2;
		t.Check("ram/consent-off-status", (byte)ok2 != 0);
		RgbSelftestRunner.Capture.Trace = null;
		return;
		IL_0503:
		t.Check("ram/status", (byte)ok != 0, rgbStatusDto.Transports?.Smbus + " " + Groups(rgbStatusDto));
		w.Lease(game: true);
		w.Pump();
		int count = timer.Calls.Count;
		int count2 = writes.Count;
		w.Run(5000, 50, lease: true, game: true);
		t.Check("ram/no-timer-boost-call-in-hold", !timer.Calls.Skip(count).Contains(value: true), string.Join(",", timer.Calls.Skip(count)));
		t.Check("ram/hold-static-no-stream", MaxFramesInWindow(writes.Skip(count2).ToList(), 5000, 50) <= 1 && rgbHostDevice != null && rgbHostDevice.Plan?.Streaming == false, "frames " + MaxFramesInWindow(writes.Skip(count2).ToList(), 5000, 50));
		int callCount = smbus.CallCount;
		w.Lease();
		t.Check("ram/consent-off-accepted", w.Host.RamConsent(0, out RgbStatusDto status, out string _) && !w.Store.State.RamConsent);
		w.Pump();
		w.Run(2000, 100);
		int ok3;
		if (smbus.CallCount == callCount && w.Host.Engine.Devices.All((RgbHostDevice x) => x.Family != RgbFamily.CorsairDram) && timer.Calls.Count > 0)
		{
			IReadOnlyList<bool> calls = timer.Calls;
			ok3 = ((!calls[calls.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok3 = 0;
		}
		t.Check("ram/consent-off-closes-sends-nothing", (byte)ok3 != 0, "calls " + (smbus.CallCount - callCount));
		status = w.Host.Status(null);
		if (status != null)
		{
			RgbRamDto ram = status.Ram;
			if (ram != null && !ram.Consent && ram.Sticks == 0)
			{
				RgbTransportsDto transports = status.Transports;
				if (transports != null)
				{
					ok2 = ((transports.Smbus == "no_consent") ? 1 : 0);
					goto IL_07db;
				}
			}
		}
		ok2 = 0;
		goto IL_07db;
	}

	private void RamLastState(RgbTest t)
	{
		SmbusBatch batch = RamBatch(RamGreen);
		World world = RamEngineWorld(out List<(long, byte[])> frames, out RgbHostDevice ram);
		if (!HasRam(t, ram, "drag"))
		{
			return;
		}
		world.Run(1500, 10);
		int count = frames.Count;
		int num = RamDropped(ram);
		Rgb8 c = Rgb8.Black;
		RgbStatusDto status;
		string error;
		for (int i = 0; i < 30; i++)
		{
			c = new Rgb8((byte)(10 + 8 * i), (byte)(200 - 5 * i), (byte)(7 * i));
			world.Host.Apply(Scene("static", c.ToHex(), 100, 50, null, 0L), out status, out error);
			world.Run(50, 10);
		}
		world.Run(1500, 10);
		List<(long, byte[])> list = frames.Skip(count).ToList();
		int num2 = MaxFramesInWindow(list.Select(((long At, byte[] Data) f) => f.At).ToList(), 1000, 0);
		Rgb8 rgb = RgbFxMath.ToLed(c);
		int ok;
		if (list.Count > 0)
		{
			ok = ((Led0(list[list.Count - 1].Item2) == rgb) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		string[] array = new string[6]
		{
			"frames=",
			list.Count.ToString(),
			" last=",
			null,
			null,
			null
		};
		string text;
		if (list.Count <= 0)
		{
			text = "-";
		}
		else
		{
			text = Led0(list[list.Count - 1].Item2).ToHex();
		}
		array[3] = text;
		array[4] = " want=";
		array[5] = rgb.ToHex();
		t.Check("ram-last/drag-20-rev-per-s-final-colour-on-dimm", (byte)ok != 0, string.Concat(array));
		t.Check("ram-last/drag-coalesced-no-drop-at-most-cap-per-s", list.Count >= 2 && list.Count <= 30 && num2 <= 30 && RamDropped(ram) == num && ram.Retries == 0, "frames=" + list.Count + " max=" + num2 + " dropped=" + (RamDropped(ram) - num) + " retries=" + ram.Retries);
		World world2 = RamEngineWorld(out List<(long, byte[])> frames2, out RgbHostDevice ram2);
		if (!HasRam(t, ram2, "breath-static"))
		{
			return;
		}
		world2.Host.Apply(Scene("breath", "#ff0000", 100, 80, null, 0L), out status, out error);
		world2.Run(2500, 10);
		bool flag = ram2.Plan?.Streaming ?? false;
		long bNow = world2.C.NowMs;
		int num3 = MaxFramesInWindow(frames2.Where(((long At, byte[] Data) f) => f.At > bNow - 1500).Select(((long At, byte[] Data) f) => f.At).ToList(), 1000, 0);
		world2.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world2.Run(1500, 10);
		t.Check("ram-last/breath-window-was-full", flag && num3 >= 3, "streaming=" + flag + " max=" + num3);
		int ok2;
		if (frames2.Count > 0)
		{
			List<(long, byte[])> list2 = frames2;
			if (Led0(list2[list2.Count - 1].Item2) == RamBlue && RamDropped(ram2) == 0)
			{
				RgbDevicePlan plan = ram2.Plan;
				ok2 = ((plan != null && !plan.Streaming) ? 1 : 0);
				goto IL_040a;
			}
		}
		ok2 = 0;
		goto IL_040a;
		IL_1091:
		string[] array2 = new string[8] { "last=", null, null, null, null, null, null, null };
		List<(long, byte[])> frames3;
		string text2;
		if (frames3.Count <= 0)
		{
			text2 = "-";
		}
		else
		{
			List<(long, byte[])> list3 = frames3;
			text2 = RgbTest.ToHex(list3[list3.Count - 1].Item2);
		}
		array2[1] = text2;
		array2[2] = " at=";
		long num4;
		long nowMs;
		if (frames3.Count <= 0)
		{
			num4 = -1L;
		}
		else
		{
			List<(long, byte[])> list4 = frames3;
			num4 = list4[list4.Count - 1].Item1 - nowMs;
		}
		long num5 = num4;
		array2[3] = num5.ToString();
		array2[4] = " elapsed=";
		long num6;
		array2[5] = num6.ToString();
		array2[6] = " retries=";
		RgbHostDevice ram3;
		array2[7] = ram3.Retries.ToString();
		int ok3;
		t.Check("ram-last/suspend-dropped-off-retried-within-deadline", (byte)ok3 != 0, string.Concat(array2));
		World world3 = RamEngineWorld(out List<(long, byte[])> frames4, out RgbHostDevice ram4);
		if (!HasRam(t, ram4, "hold-suspend-drop"))
		{
			return;
		}
		world3.Run(1500, 10);
		world3.Lease(game: true);
		world3.Pump();
		world3.Run(1500, 50, lease: true, game: true);
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)ram4.Inner.Port;
		long nowMs2 = world3.C.NowMs;
		bool flag2 = smbusDeviceHandle.BeginBurst(9223372036854775800L) && smbusDeviceHandle.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle.EndBurst();
		world3.C.Advance(100L);
		long nowMs3 = world3.C.NowMs;
		world3.Power.Fire(RgbPowerEvent.Suspend);
		long num7 = world3.C.NowMs - nowMs3;
		int ok4;
		if (flag2 && frames4.Count > 0)
		{
			List<(long, byte[])> list5 = frames4;
			if (FrameBlack(list5[list5.Count - 1].Item2))
			{
				List<(long, byte[])> list6 = frames4;
				if (list6[list6.Count - 1].Item1 >= nowMs2 + 1000)
				{
					ok4 = ((num7 <= 1500) ? 1 : 0);
					goto IL_127b;
				}
			}
		}
		ok4 = 0;
		goto IL_127b;
		IL_0eaf:
		int ok5;
		bool flag3;
		bool flag4;
		List<(long, byte[])> list7;
		long nowMs4;
		int num8;
		World world4;
		t.Check("ram-last/hold-drop-republished-with-refund-burst", (byte)ok5 != 0, "fill=" + flag3 + " droppedNow=" + flag4 + " blue=" + list7.Count + " at=" + ((list7.Count > 0) ? (list7[0].Item1 - nowMs4) : (-1)) + " max=" + num8 + " policy=" + world4.Host.Engine.Policy);
		World world5 = RamEngineWorld(out frames3, out ram3);
		if (!HasRam(t, ram3, "suspend-drop"))
		{
			return;
		}
		world5.Run(1500, 10);
		SmbusDeviceHandle smbusDeviceHandle2 = (SmbusDeviceHandle)ram3.Inner.Port;
		nowMs = world5.C.NowMs;
		for (int num9 = 0; num9 < 30; num9++)
		{
			smbusDeviceHandle2.Execute(batch);
			world5.C.Advance(20L);
		}
		long nowMs5 = world5.C.NowMs;
		world5.Power.Fire(RgbPowerEvent.Suspend);
		num6 = world5.C.NowMs - nowMs5;
		if (frames3.Count > 0)
		{
			List<(long, byte[])> list8 = frames3;
			if (FrameBlack(list8[list8.Count - 1].Item2))
			{
				List<(long, byte[])> list9 = frames3;
				if (list9[list9.Count - 1].Item1 >= nowMs + 1000 && num6 <= 1500 && ram3.Retries >= 1)
				{
					ok3 = ((RgbSelftestRunner.Capture.Count("retried=1") == 1) ? 1 : 0);
					goto IL_1091;
				}
			}
		}
		ok3 = 0;
		goto IL_1091;
		IL_127b:
		string[] array3 = new string[8]
		{
			"fill=",
			flag2.ToString(),
			" last=",
			null,
			null,
			null,
			null,
			null
		};
		string text3;
		if (frames4.Count <= 0)
		{
			text3 = "-";
		}
		else
		{
			List<(long, byte[])> list10 = frames4;
			text3 = RgbTest.ToHex(list10[list10.Count - 1].Item2);
		}
		array3[3] = text3;
		array3[4] = " at=";
		long num10;
		if (frames4.Count <= 0)
		{
			num10 = -1L;
		}
		else
		{
			List<(long, byte[])> list11 = frames4;
			num10 = list11[list11.Count - 1].Item1 - nowMs2;
		}
		num5 = num10;
		array3[5] = num5.ToString();
		array3[6] = " elapsed=";
		array3[7] = num7.ToString();
		t.Check("ram-last/hold-suspend-dropped-off-retried-within-deadline", (byte)ok4 != 0, string.Concat(array3));
		World world6 = RamEngineWorld(out List<(long, byte[])> frames5, out RgbHostDevice ram5);
		if (!HasRam(t, ram5, "backstop"))
		{
			return;
		}
		world6.Host.Apply(Scene("breath", "#ff0000", 100, 80, null, 0L), out status, out error);
		world6.Run(1500, 10);
		SmbusDeviceHandle smbusDeviceHandle3 = (SmbusDeviceHandle)ram5.Inner.Port;
		int count2 = frames5.Count;
		long retries = ram5.Retries;
		int framesDropped = smbusDeviceHandle3.FramesDropped;
		for (int num11 = 0; num11 < 3000; num11 += 10)
		{
			if (num11 % 100 == 0)
			{
				smbusDeviceHandle3.Execute(batch);
			}
			world6.Run(10, 10);
		}
		for (int num12 = 0; num12 < 100; num12++)
		{
			smbusDeviceHandle3.Execute(batch);
		}
		world6.Run(1500, 10);
		int num13 = MaxFramesInWindow(frames5.Skip(count2).Select(((long At, byte[] Data) f) => f.At).ToList(), 1000, 0);
		t.Check("ram-last/backstop-caps-wire-with-retries-active", num13 <= 30 && num13 >= 2 && ram5.Retries > retries && smbusDeviceHandle3.FramesDropped > framesDropped && smbusDeviceHandle3.Health == DeviceHealthState.Active, "max=" + num13 + " retries=" + (ram5.Retries - retries) + " dropped=" + (smbusDeviceHandle3.FramesDropped - framesDropped) + " health=" + smbusDeviceHandle3.Health);
		return;
		IL_0c17:
		int ok6;
		bool flag5;
		List<(long, byte[])> list12;
		long nowMs6;
		int num14;
		t.Check("ram-last/animate-drop-republished-at-window", (byte)ok6 != 0, "droppedNow=" + flag5 + " blue=" + list12.Count + " at=" + ((list12.Count > 0) ? (list12[0].Item1 - nowMs6) : (-1)) + " max=" + num14);
		world4 = RamEngineWorld(out List<(long, byte[])> frames6, out RgbHostDevice ram6);
		if (!HasRam(t, ram6, "hold-drop"))
		{
			return;
		}
		world4.Run(1500, 10);
		world4.Lease(game: true);
		world4.Pump();
		world4.Run(1500, 50, lease: true, game: true);
		SmbusDeviceHandle smbusDeviceHandle4 = (SmbusDeviceHandle)ram6.Inner.Port;
		int count3 = frames6.Count;
		nowMs4 = world4.C.NowMs;
		flag3 = smbusDeviceHandle4.BeginBurst(9223372036854775800L) && smbusDeviceHandle4.Execute(batch) == TxResult.Ok;
		smbusDeviceHandle4.EndBurst();
		int framesDropped2 = smbusDeviceHandle4.FramesDropped;
		world4.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world4.Pump();
		int num15;
		if (smbusDeviceHandle4.FramesDropped == framesDropped2 + 1)
		{
			List<(long, byte[])> list13 = frames6;
			num15 = ((Led0(list13[list13.Count - 1].Item2) == RamGreen) ? 1 : 0);
		}
		else
		{
			num15 = 0;
		}
		flag4 = (byte)num15 != 0;
		world4.Run(2000, 50, lease: true, game: true);
		List<(long, byte[])> list14 = frames6.Skip(count3).ToList();
		list7 = list14.Where(((long At, byte[] Data) f) => Led0(f.Data) == RamBlue).ToList();
		num8 = MaxFramesInWindow(list14.Select(((long At, byte[] Data) f) => f.At).ToList(), 1000, 0);
		if ((flag3 & flag4) && list14.Count > 0)
		{
			if (Led0(list14[list14.Count - 1].Item2) == RamBlue && list7.Count == 1 && list7[0].Item1 >= nowMs4 + 1000 && num8 <= 1)
			{
				ok5 = ((world4.Host.Engine.Policy == RgbPolicy.HoldGame) ? 1 : 0);
				goto IL_0eaf;
			}
		}
		ok5 = 0;
		goto IL_0eaf;
		IL_06f1:
		int full;
		List<(long, byte[])> list15;
		int num16;
		string[] array4 = new string[8]
		{
			"full=",
			full.ToString(),
			" frames=",
			list15.Count.ToString(),
			" mid=",
			num16.ToString(),
			" last=",
			null
		};
		List<(long, byte[])> frames7;
		string text4;
		if (frames7.Count <= 0)
		{
			text4 = "-";
		}
		else
		{
			List<(long, byte[])> list16 = frames7;
			text4 = RgbTest.ToHex(list16[list16.Count - 1].Item2);
		}
		array4[7] = text4;
		int ok7;
		t.Check("power/fade-off-streams-then-black", (byte)ok7 != 0, string.Concat(array4));
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.PowerFx = "none";
		World world7;
		world7.Host.Apply(rgbSceneDto, out status, out error);
		world7.Run(1500, 10);
		RgbSceneDto rgbSceneDto2 = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto2.PowerFx = "none";
		rgbSceneDto2.On = false;
		long pn0 = world7.C.NowMs;
		world7.Host.Apply(rgbSceneDto2, out status, out error);
		world7.Run(300, 10);
		List<(long, byte[])> list17 = frames7.Where(((long At, byte[] Data) f) => f.At > pn0).ToList();
		int count4 = list17.Count;
		int ok8;
		if (count4 >= 1 && count4 <= 2)
		{
			ok8 = (FrameBlack(list17[list17.Count - 1].Item2) ? 1 : 0);
		}
		else
		{
			ok8 = 0;
		}
		t.Check("power/none-switches-at-once", (byte)ok8 != 0, "frames=" + list17.Count);
		World world8 = RamEngineWorld(out List<(long, byte[])> frames8, out RgbHostDevice ram7);
		if (!HasRam(t, ram7, "breath-suspend"))
		{
			return;
		}
		world8.Host.Apply(Scene("breath", "#ff0000", 100, 80, null, 0L), out status, out error);
		world8.Run(2500, 10);
		long nowMs7 = world8.C.NowMs;
		world8.Power.Fire(RgbPowerEvent.Suspend);
		long num17 = world8.C.NowMs - nowMs7;
		int ok9;
		if (frames8.Count > 0)
		{
			List<(long, byte[])> list18 = frames8;
			if (FrameBlack(list18[list18.Count - 1].Item2))
			{
				List<(long, byte[])> list19 = frames8;
				if (list19[list19.Count - 1].Item1 >= nowMs7 && num17 <= 1500 && world8.Host.Lanes.All((RgbHostLane l) => l.Paused))
				{
					ok9 = ((RamDropped(ram7) == 0) ? 1 : 0);
					goto IL_09a4;
				}
			}
		}
		ok9 = 0;
		goto IL_09a4;
		IL_040a:
		string text5;
		if (frames2.Count <= 0)
		{
			text5 = "-";
		}
		else
		{
			List<(long, byte[])> list20 = frames2;
			text5 = Led0(list20[list20.Count - 1].Item2).ToHex();
		}
		t.Check("ram-last/breath-then-static-lands-on-dimm", (byte)ok2 != 0, "last=" + text5 + " dropped=" + RamDropped(ram2));
		World world9 = RamEngineWorld(out List<(long, byte[])> frames9, out RgbHostDevice ram8);
		if (!HasRam(t, ram8, "breath-off"))
		{
			return;
		}
		world9.Host.Apply(Scene("breath", "#ff0000", 100, 80, null, 0L), out status, out error);
		world9.Run(2500, 10);
		RgbSceneDto rgbSceneDto3 = Scene("breath", "#ff0000", 100, 80, null, 0L);
		rgbSceneDto3.On = false;
		world9.Host.Apply(rgbSceneDto3, out status, out error);
		world9.Run(1500, 10);
		int ok10;
		if (frames9.Count > 0)
		{
			List<(long, byte[])> list21 = frames9;
			if (FrameBlack(list21[list21.Count - 1].Item2))
			{
				ok10 = ((RamDropped(ram8) == 0) ? 1 : 0);
				goto IL_0532;
			}
		}
		ok10 = 0;
		goto IL_0532;
		IL_0532:
		string text6;
		if (frames9.Count <= 0)
		{
			text6 = "-";
		}
		else
		{
			List<(long, byte[])> list22 = frames9;
			text6 = RgbTest.ToHex(list22[list22.Count - 1].Item2);
		}
		t.Check("ram-last/breath-then-off-lands-black", (byte)ok10 != 0, "last=" + text6 + " dropped=" + RamDropped(ram8));
		world7 = RamEngineWorld(out frames7, out RgbHostDevice ram9);
		if (!HasRam(t, ram9, "power-fade"))
		{
			return;
		}
		RgbSceneDto rgbSceneDto4 = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto4.PowerFx = "fade";
		world7.Host.Apply(rgbSceneDto4, out status, out error);
		world7.Run(1500, 10);
		int num18;
		if (frames7.Count <= 0)
		{
			num18 = 0;
		}
		else
		{
			List<(long, byte[])> list23 = frames7;
			num18 = Peak(list23[list23.Count - 1].Item2);
		}
		full = num18;
		RgbSceneDto rgbSceneDto5 = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto5.PowerFx = "fade";
		rgbSceneDto5.On = false;
		long pw0 = world7.C.NowMs;
		world7.Host.Apply(rgbSceneDto5, out status, out error);
		world7.Run(1300, 10);
		list15 = frames7.Where(((long At, byte[] Data) f) => f.At > pw0 && f.At < pw0 + 800).ToList();
		num16 = Enumerable.Count(list15, ((long At, byte[] Data) f) => Peak(f.Data) > 8 && Peak(f.Data) < full - 8);
		if (full > 200 && num16 >= 5 && frames7.Count > 0)
		{
			List<(long, byte[])> list24 = frames7;
			if (FrameBlack(list24[list24.Count - 1].Item2))
			{
				ok7 = ((RamDropped(ram9) == 0) ? 1 : 0);
				goto IL_06f1;
			}
		}
		ok7 = 0;
		goto IL_06f1;
		IL_09a4:
		string[] array5 = new string[6] { "last=", null, null, null, null, null };
		string text7;
		if (frames8.Count <= 0)
		{
			text7 = "-";
		}
		else
		{
			List<(long, byte[])> list25 = frames8;
			text7 = RgbTest.ToHex(list25[list25.Count - 1].Item2);
		}
		array5[1] = text7;
		array5[2] = " elapsed=";
		array5[3] = num17.ToString();
		array5[4] = " dropped=";
		array5[5] = RamDropped(ram7).ToString();
		t.Check("ram-last/breath-then-suspend-dimm-off", (byte)ok9 != 0, string.Concat(array5));
		World world10 = RamEngineWorld(out List<(long, byte[])> frames10, out RgbHostDevice ram10);
		if (!HasRam(t, ram10, "animate-drop"))
		{
			return;
		}
		world10.Run(1500, 10);
		SmbusDeviceHandle smbusDeviceHandle5 = (SmbusDeviceHandle)ram10.Inner.Port;
		nowMs6 = world10.C.NowMs;
		for (int num19 = 0; num19 < 30; num19++)
		{
			smbusDeviceHandle5.Execute(batch);
			world10.C.Advance(20L);
		}
		int framesDropped3 = smbusDeviceHandle5.FramesDropped;
		long retries2 = ram10.Retries;
		world10.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world10.Pump();
		int num20;
		if (smbusDeviceHandle5.FramesDropped == framesDropped3 + 1 && ram10.Retries == retries2 + 1)
		{
			List<(long, byte[])> list26 = frames10;
			num20 = ((Led0(list26[list26.Count - 1].Item2) == RamGreen) ? 1 : 0);
		}
		else
		{
			num20 = 0;
		}
		flag5 = (byte)num20 != 0;
		world10.Run(1500, 10);
		list12 = frames10.Where(((long At, byte[] Data) f) => Led0(f.Data) == RamBlue).ToList();
		num14 = MaxFramesInWindow(frames10.Select(((long At, byte[] Data) f) => f.At).ToList(), 1000, 0);
		if (flag5)
		{
			List<(long, byte[])> list27 = frames10;
			if (Led0(list27[list27.Count - 1].Item2) == RamBlue && list12.Count == 1 && list12[0].Item1 >= nowMs6 + 1000 && list12[0].Item1 <= nowMs6 + 1000 + RgbEngine.RamPacingMs(30) + 20)
			{
				ok6 = ((num14 <= 30) ? 1 : 0);
				goto IL_0c17;
			}
		}
		ok6 = 0;
		goto IL_0c17;
		static int Peak(byte[] d)
		{
			Rgb8 rgb2 = Led0(d);
			return Math.Max(rgb2.R, Math.Max(rgb2.G, rgb2.B));
		}
	}

	private static World RamEngineWorld(out List<(long At, byte[] Data)> frames, out RgbHostDevice? ram)
	{
		World w = RamWorld(stick: true, out SimSmbusBackend smbus, out List<long> _);
		List<(long At, byte[] Data)> list = new List<(long, byte[])>();
		frames = list;
		SimSmbusBackend sb = smbus;
		Action<int> inner = sb.OnXfer;
		sb.OnXfer = (int i) =>
		{
			inner?.Invoke(i);
			List<(byte Addr, SmbusOp Op)> log = sb.Log;
			var (b, smbusOp) = log[log.Count - 1];
			if (b == 88 && smbusOp.Write && smbusOp.Command == 49)
			{
				list.Add((w.C.NowMs, (byte[])(smbusOp.Data ?? Array.Empty<byte>()).Clone()));
			}
		};
		w.Start();
		w.Lease();
		w.Pump();
		w.Run(20500, 100);
		ram = w.Host.Engine.Devices.FirstOrDefault((RgbHostDevice x) => x.Family == RgbFamily.CorsairDram);
		return w;
	}

	private static bool HasRam(RgbTest t, [NotNullWhen(true)] RgbHostDevice? ram, string tag)
	{
		if (ram?.Inner.Port is SmbusDeviceHandle)
		{
			return true;
		}
		t.Check("ram-last/setup-" + tag, ok: false, "no corsair ram device after the boot smbus pass");
		return false;
	}

	private static SmbusBatch RamBatch(Rgb8 c)
	{
		return CorsairDramFrames.ToBatch(CorsairDramFrames.Build(10, reverse: false, Enumerable.Repeat(c, 10).ToArray()));
	}

	private static Rgb8 Led0(byte[] d)
	{
		if (d.Length < 4)
		{
			return Rgb8.Black;
		}
		return new Rgb8(d[1], d[2], d[3]);
	}

	private static bool FrameBlack(byte[] d)
	{
		if (d.Length < 31 || d[0] != 10)
		{
			return false;
		}
		for (int i = 1; i <= 30; i++)
		{
			if (d[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	private static int RamDropped(RgbHostDevice? d)
	{
		if (!(d?.Inner.Port is SmbusDeviceHandle smbusDeviceHandle))
		{
			return -1;
		}
		return smbusDeviceHandle.FramesDropped;
	}

	private void SuspendResumeLost(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out error);
		world.Pump();
		world.Run(1000, 250);
		int count = simHidBackend.OutputLog.Count;
		int nvWrites = world.NvWrites;
		long nowMs = world.C.NowMs;
		world.Power.Fire(RgbPowerEvent.Suspend);
		long num = world.C.NowMs - nowMs;
		List<byte[]> list = simHidBackend.OutputLog.Skip(count).ToList();
		t.Eq("suspend/aura-off-10-reports", 10, list.Count);
		t.Check("suspend/aura-off-all-black", list.All((byte[] x) => x[1] == 64) && list.All((byte[] x) => AllZeroColours(x)));
		t.Eq("suspend/nv-off-six-writes", 6, world.NvWrites - nvWrites);
		t.Check("suspend/within-deadline", num <= 1500, "elapsed " + num);
		t.Check("suspend/lanes-paused", world.Host.Lanes.All((RgbHostLane l) => l.Paused));
		int count2 = simHidBackend.OutputLog.Count;
		int nvCalls = world.NvCalls;
		world.Run(2000, 250);
		t.Check("suspend/nothing-while-asleep", simHidBackend.OutputLog.Count == count2 && world.NvCalls == nvCalls);
		world.Power.Fire(RgbPowerEvent.Resume);
		world.Pump();
		t.Check("resume/no-write-before-3s", simHidBackend.OutputLog.Count == count2 && world.NvCalls == nvCalls && world.Host.Lanes.All((RgbHostLane l) => !l.Paused));
		simHidBackend.FailAll = true;
		world.Run(3200, 100);
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		t.Check("resume/failure-in-window-is-lost", rgbHostDevice != null && rgbHostDevice.Inner.Port.Health == DeviceHealthState.Lost, rgbHostDevice?.Inner.Port.Health.ToString() ?? "none");
		t.Eq("resume/other-device-reapplied-six", 6, world.NvWrites - (nvWrites + 6));
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check("resume/status-lost", rgbStatusDto.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "aura:1aa6:0")?.State == "lost" && Group(rgbStatusDto, "mb")?.State == "error", Describe(rgbStatusDto));
		simHidBackend.FailAll = false;
		int openCount = world.Hid.OpenCount;
		int count3 = simHidBackend.OutputLog.Count;
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
		world.Pump();
		t.Check("lost/arrival-debounced-2s", world.Hid.OpenCount == openCount);
		world.Run(2200, 100);
		t.Check("lost/reidentified-once", world.Hid.OpenCount == openCount + 1, "opens " + (world.Hid.OpenCount - openCount));
		t.Eq("lost/reidentify-2-plus-full-frame-14", 16, simHidBackend.OutputLog.Count - count3);
		RgbHostDevice rgbHostDevice2 = world.Dev("aura:1aa6:0");
		t.Check("lost/new-port-active", rgbHostDevice2 != null && rgbHostDevice2 != rgbHostDevice && rgbHostDevice2.Inner.Port.Health == DeviceHealthState.Active);
		string[] array = new string[3] { "#0000ff", "#00ff00", "#ffffff" };
		for (int num2 = 2; num2 <= 4; num2++)
		{
			simHidBackend.FailAll = true;
			world.Arrival.Fire(world.AuraCands[0].Path, arrived: false);
			world.Host.Apply(Scene("static", array[num2 - 2], 100, 50, null, 0L), out status, out error);
			world.Pump();
			RgbHostDevice rgbHostDevice3 = world.Dev("aura:1aa6:0");
			t.Check("lost/removal-window-" + num2 + "-is-lost", rgbHostDevice3 != null && rgbHostDevice3.Inner.Port.Health == DeviceHealthState.Lost, rgbHostDevice3?.Inner.Port.Health.ToString() ?? "none");
			simHidBackend.FailAll = false;
			int openCount2 = world.Hid.OpenCount;
			world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
			world.Run(2200, 100);
			RgbHostDevice rgbHostDevice4 = world.Dev("aura:1aa6:0");
			if (num2 <= 3)
			{
				t.Check("lost/revive-" + num2 + "-ok", world.Hid.OpenCount == openCount2 + 1 && rgbHostDevice4 != null && rgbHostDevice4.Inner.Port.Health == DeviceHealthState.Active);
			}
			else
			{
				t.Check("lost/revive-limit-3", world.Hid.OpenCount == openCount2 && rgbHostDevice4 != null && rgbHostDevice4.Inner.Port.Health == DeviceHealthState.Lost, "opens " + (world.Hid.OpenCount - openCount2));
			}
		}
		World world2 = new World();
		SimHidBackend simHidBackend2 = world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world2.Start();
		world2.Lease();
		world2.Host.Rescan(out error);
		world2.Pump();
		world2.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out status, out error);
		world2.Pump();
		world2.Power.Fire(RgbPowerEvent.Suspend);
		world2.Power.Fire(RgbPowerEvent.Resume);
		world2.Run(11000, 250);
		simHidBackend2.FailAll = true;
		world2.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out status, out error);
		world2.Pump();
		RgbHostDevice? rgbHostDevice5 = world2.Dev("aura:1aa6:0");
		t.Check("resume/failure-after-window-disables", rgbHostDevice5 != null && rgbHostDevice5.Inner.Port.Health == DeviceHealthState.Disabled);
		World world3 = new World();
		SimHidBackend simHidBackend3 = world3.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world3.Start();
		world3.Lease();
		world3.Host.Rescan(out error);
		world3.Pump();
		world3.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L, sleepOff: false), out status, out error);
		world3.Pump();
		int count4 = simHidBackend3.OutputLog.Count;
		world3.Power.Fire(RgbPowerEvent.Suspend);
		t.Check("suspend/sleep-off-false-sends-nothing", simHidBackend3.OutputLog.Count == count4 && world3.Host.Lanes.All((RgbHostLane l) => l.Paused));
	}

	private void OpsValidation(RgbTest t)
	{
		World world = new World();
		world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Pump();
		long revision = world.Host.Revision;
		t.Check("ops/apply-null-rejected", !world.Host.Apply(null, out RgbStatusDto status, out string error) && error == "bad_scene:null" && status == null, error ?? "");
		RgbSceneDto dto = Scene("sparkle", "#ff0000", 100, 50, null, 0L);
		t.Check("ops/apply-bad-fx-rejected", !world.Host.Apply(dto, out RgbStatusDto status2, out string error2) && error2 == "bad_scene:bad_fx", error2 ?? "");
		RgbSceneDto dto2 = Scene("static", "#ff0000", 100, 50, "lava", Unix(world.C.UtcNow) + 777600);
		t.Check("ops/apply-lease-too-far-rejected", !world.Host.Apply(dto2, out status2, out string error3) && error3 == "bad_scene:lease_too_far", error3 ?? "");
		RgbSceneDto dto3 = Scene("static", "#ff0000", 101, 50, null, 0L);
		t.Check("ops/apply-out-of-range-rejected-not-clamped", !world.Host.Apply(dto3, out status2, out string error4) && error4 == "bad_scene:bad_range", error4 ?? "");
		t.Check("ops/rejects-change-nothing", world.Host.Revision == revision && !world.Host.Status(null).Configured && world.Store.Saves == 0);
		t.Check("ops/rescan-first-ok", world.Host.Rescan(out string error5) && error5 == null);
		t.Check("ops/rescan-rate-limited", !world.Host.Rescan(out string error6) && error6 == "rate_limited", error6 ?? "");
		world.Pump();
		world.C.Advance(10000L);
		world.Lease();
		t.Check("ops/rescan-after-10s-ok", world.Host.Rescan(out string error7) && error7 == null, error7 ?? "");
		world.C.Advance(10000L);
		world.Lease(game: true);
		t.Check("ops/rescan-in-game-ok", world.Host.Rescan(out string error8) && error8 == null, error8 ?? "");
		world.Lease();
		t.Check("ops/consent-2-rejected", !world.Host.RamConsent(2, out status2, out string error9) && error9 == "bad_value");
		t.Check("ops/consent-negative-rejected", !world.Host.RamConsent(-1, out status2, out string error10) && error10 == "bad_value");
		t.Check("ops/consent-null-rejected", !world.Host.RamConsent(null, out status2, out string error11) && error11 == "bad_value");
		t.Check("ops/consent-1-persisted", world.Host.RamConsent(1, out RgbStatusDto status3, out string error12) && world.Store.State.RamConsent && status3 != null && status3.Ram?.Consent == true);
		t.Check("ops/consent-0-persisted", world.Host.RamConsent(0, out RgbStatusDto status4, out error12) && !world.Store.State.RamConsent && status4 != null && status4.Ram?.Consent == false);
		t.Check("ops/close-4-rejected", !world.Host.ConflictClose(4, out RgbCloseResultDto result, out string error13) && error13 == "bad_close_id" && world.Closer.Calls.Count == 0);
		t.Check("ops/close-0-and-null-rejected", !world.Host.ConflictClose(0, out result, out error12) && !world.Host.ConflictClose(null, out result, out error12) && world.Closer.Calls.Count == 0);
		t.Check("ops/close-9-rejected", !world.Host.ConflictClose(9, out result, out error12) && world.Closer.Calls.Count == 0);
		t.Check("ops/close-1-runs", world.Host.ConflictClose(1, out RgbCloseResultDto result2, out error12) && result2 != null && result2.Stopped?.Contains("LightingService") == true && world.Closer.Calls.SequenceEqual(new int[1] { 1 }));
		RgbLastCloseDto lastClose = world.Host.Status(null).LastClose;
		int ok;
		if (lastClose != null && lastClose.Id == 1 && lastClose.Done && lastClose.Error == null && lastClose.Seq >= 1)
		{
			RgbCloseResultDto? result3 = lastClose.Result;
			ok = ((result3 != null && result3.Stopped?.Contains("LightingService") == true) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("ops/close-result-in-status", (byte)ok != 0, (lastClose == null) ? "null" : (lastClose.Id + "/" + lastClose.Done));
		t.Check("ops/close-rate-limited", !world.Host.ConflictClose(2, out result, out string error14) && error14 == "rate_limited" && world.Closer.Calls.Count == 1);
		world.C.Advance(10000L);
		t.Check("ops/close-after-10s-ok", world.Host.ConflictClose(8, out result, out error12) && world.Closer.Calls.SequenceEqual(new int[2] { 1, 8 }));
		int calls = world.Conflicts.Calls;
		world.Lease();
		world.Pump();
		world.Run(11000, 500);
		t.Check("ops/close-rescans-at-3-5-and-10-5s", world.Conflicts.Calls >= calls + 2, "scans " + (world.Conflicts.Calls - calls));
	}

	private void OffSwitches(RgbTest t)
	{
		BreakerRecovery(t);
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Kill.AllOff = true;
		world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world.Start();
		world.Lease();
		world.Run(2000, 500);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check("off/kill-switch-status", rgbStatusDto.OffReason == "kill_switch" && rgbStatusDto.Transports?.Hid == "off" && rgbStatusDto.Transports?.Smbus == "off", rgbStatusDto.OffReason ?? "null");
		t.Check("off/kill-switch-no-boot-traffic", world.Hid.OpenCount == 0 && simHidBackend.CallCount == 0);
		t.Check("off/kill-switch-rescan-refused", !world.Host.Rescan(out string error) && error == "kill_switch", error ?? "");
		World world2 = new World();
		SimHidBackend simHidBackend2 = world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world2.Breaker.Tripped = true;
		world2.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world2.Start();
		world2.Lease();
		world2.Run(2000, 500);
		t.Check("off/breaker-status", world2.Host.Status(null).OffReason == "crash_breaker");
		t.Check("off/breaker-no-traffic-no-io-mark", world2.Hid.OpenCount == 0 && simHidBackend2.CallCount == 0 && world2.Breaker.IoMarks == 0);
		t.Check("off/breaker-rescan-refused", !world2.Host.Rescan(out string error2) && error2 == "crash_breaker", error2 ?? "");
		World world3 = new World();
		SimHidBackend simHidBackend3 = world3.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world3.Kill.NoHid = true;
		world3.AddBlackwell();
		world3.Start();
		world3.Lease();
		world3.Host.Rescan(out string _);
		world3.Pump();
		t.Check("off/no-hid-only-hid-off", world3.Hid.OpenCount == 0 && simHidBackend3.CallCount == 0 && world3.NvCalls == 2 && world3.Host.Status(null).Transports?.Hid == "off");
	}

	private static void BreakerRecovery(RgbTest t)
	{
		World world = Blocked(out var files);
		t.Check("recovery/status-offers-click-with-zero-hardware-io", world.Host.Status(null).RecoveryAvailable && world.Hid.OpenCount == 0);
		t.Check("recovery/ordinary-rescan-never-consumes-retry", !world.Host.Rescan(out string error) && error == "crash_breaker" && !files.Exists("rgb\\breaker-recovery.json"));
		t.Check("recovery/invalid-intent-refused-before-io", !world.Host.Rescan(3, out string error2) && error2 == "bad_value" && world.Hid.OpenCount == 0);
		t.Check("recovery/click-enqueues-normal-boot-not-inline-hardware", world.Host.Rescan(1, out string error3) && world.Hid.OpenCount == 0 && files.Exists("rgb\\breaker-recovery.json") && world.Host.Status(null).OffReason == null);
		t.Check("recovery/repeated-click-cannot-schedule-another-pass", !world.Host.Rescan(1, out error3) && !world.Host.Status(null).RecoveryAvailable);
		world.Run(4000, 250);
		t.Check("recovery/real-host-detects-and-applies-after-explicit-click", world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.AuraUsb) && world.Auras[0].CallCount > 2 && world.Hid.OpenCount == 1 && world.Host.Status(null).OffReason == null);
		int ok;
		if (!world.Host.Consent)
		{
			RgbRamDto? ram = world.Host.Status(null).Ram;
			ok = ((ram != null && !ram.Consent) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("recovery/ram-consent-is-not-promoted", (byte)ok != 0);
		world.Host.Stop();
		t.Check("recovery/host-clean-stop-preserves-receipt-and-unlocks-normal-start", !new RgbCrashBreaker(files, world.C).Tripped && files.Exists("rgb\\breaker-recovery.json"));
		List<long> list = new List<long>();
		World world2 = Blocked(out var files2, ramConsent: true, list);
		long nowMs = world2.C.NowMs;
		world2.Host.Rescan(1, out error3);
		world2.Run(19500, 250);
		t.Check("recovery/consented-ram-still-waits-for-boot-settle", list.Count == 0 && world2.Host.Consent);
		world2.Run(1000, 250);
		t.Check("recovery/consented-ram-probes-once-after-normal-delay", list.Count == 1 && list[0] - nowMs >= 20000);
		world2.Host.Stop();
		World world3 = new World();
		MemFileOps memFileOps = new MemFileOps();
		long trippedUntil = new DateTimeOffset(world3.C.UtcNow).ToUnixTimeMilliseconds() + 1000;
		memFileOps.Put("rgb\\breaker.json", RgbCrashBreaker.Serialize(ioActive: false, Array.Empty<long>(), trippedUntil));
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, world3.C);
		world3.C.Advance(500L);
		rgbCrashBreaker.TryRecover(out error3);
		rgbCrashBreaker.MarkIoActive();
		world3.C.Advance(1000L);
		rgbCrashBreaker.MarkIncompleteStop();
		world3.BreakerOverride = new RgbCrashBreaker(memFileOps, world3.C);
		world3.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		SimHidBackend simHidBackend = world3.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world3.Start();
		world3.Lease();
		world3.Run(4000, 250);
		t.Check("recovery/incomplete-past-original-expiry-cannot-auto-probe", world3.Host.Status(null).OffReason == "crash_breaker" && world3.Hid.OpenCount == 0 && simHidBackend.CallCount == 0 && !world3.Host.Status(null).RecoveryAvailable);
		world3.Host.Stop();
		World world4 = Blocked(out var files3);
		world4.Lease(game: true);
		world4.Pump();
		t.Check("recovery/game-refusal-does-not-spend-attempt", !world4.Host.Status(null).RecoveryAvailable && !world4.Host.Rescan(1, out string error4) && error4 == "busy_game" && !files3.Exists("rgb\\breaker-recovery.json"));
		world4.Host.Stop();
		World world5 = Blocked(out var files4);
		files4.FailWrites = true;
		t.Check("recovery/host-persist-failure-is-still-zero-io", !world5.Host.Rescan(1, out string error5) && error5 == "recovery_persist_failed" && world5.Host.Status(null).OffReason == "crash_breaker" && !world5.Host.Status(null).RecoveryAvailable && world5.Hid.OpenCount == 0);
		world5.Host.Stop();
		World world6 = Blocked(out var files5);
		world6.Kill.AllOff = true;
		t.Check("recovery/kill-switch-remains-authoritative", !world6.Host.Rescan(1, out string error6) && error6 == "kill_switch" && world6.Hid.OpenCount == 0 && !files5.Exists("rgb\\breaker-recovery.json"));
		world6.Host.Stop();
		World world7 = Blocked(out var files6);
		world7.Host.OnPower(RgbPowerEvent.Suspend);
		world7.Pump();
		t.Check("recovery/suspend-refusal-retains-budget", !world7.Host.Rescan(1, out string error7) && error7 == "busy" && !files6.Exists("rgb\\breaker-recovery.json"));
		world7.Host.Stop();
		World world8 = Blocked(out var files7);
		ManualResetEventSlim entered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				world8.Host.HidLane.Post(() =>
				{
					entered.Set();
					release.Wait(5000);
				});
				Task<int> task = Task.Run((Func<int>)world8.Host.HidLane.PumpOnce);
				try
				{
					t.Check("recovery/fixture-owner-in-flight", entered.Wait(2000));
					t.Check("recovery/unsettled-owner-is-never-overlapped", !world8.Host.Rescan(1, out string error8) && error8 == "busy" && world8.Hid.OpenCount == 0 && !files7.Exists("rgb\\breaker-recovery.json"));
				}
				finally
				{
					release.Set();
					task.Wait(2000);
					world8.Host.Stop();
				}
				World world9 = Blocked(out files2);
				world9.C.Advance(86401000L);
				world9.Lease();
				t.Check("recovery/expired-cooldown-releases-startup-latch-without-restart", world9.Host.Status(null).RecoveryAvailable && world9.Host.Rescan(1, out error3) && world9.Host.Status(null).OffReason == null);
				world9.Host.Stop();
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (entered != null)
			{
				((IDisposable)entered).Dispose();
			}
		}
		static World Blocked(out MemFileOps reference, bool ramConsent = false, List<long>? ramOpens = null)
		{
			World w = new World();
			reference = new MemFileOps();
			long trippedUntil2 = new DateTimeOffset(w.C.UtcNow).ToUnixTimeMilliseconds() + 86400000;
			reference.Put("rgb\\breaker.json", RgbCrashBreaker.Serialize(ioActive: false, Array.Empty<long>(), trippedUntil2));
			w.BreakerOverride = new RgbCrashBreaker(reference, w.C);
			w.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, ramConsent);
			if (ramOpens != null)
			{
				w.SmbusBackend = (SmbusDimmGen _) =>
				{
					ramOpens.Add(w.C.NowMs);
					return (ISmbusBackend?)null;
				};
				w.SmbusMutex = () => new FakeSmbusMutex(w.T);
				w.SmbusTimer = () => new FakeTimerScope(w.T);
			}
			w.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			w.Start();
			w.Lease();
			w.Run(1000, 250);
			return w;
		}
	}

	private void BootRestorePremium(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool b in array)
		{
			World world = new World();
			SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			long premUntil = (b ? (Unix(world.C.UtcNow) + 86400) : (Unix(world.C.UtcNow) - 3600));
			world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, "lava", premUntil), Configured: true, RamConsent: false);
			world.Start();
			world.Pump();
			RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
			Rgb8[] array2 = rgbHostDevice?.LastComposed?.Frame ?? Array.Empty<Rgb8>();
			bool flag = array2.Length == 184 && array2.All((Rgb8 c) => c == new Rgb8(byte.MaxValue, 0, 0));
			string text = (b ? "boot/valid-prem-until/" : "boot/expired-prem-until/");
			if (!b)
			{
				t.Check(text + "renders-free-look", flag && rgbHostDevice != null && rgbHostDevice.Plan?.Premium == false, "frame " + array2.Length);
				t.Check(text + "hold-no-lease-one-frame", world.Host.Hold.Policy == RgbPolicy.HoldNoLease && rgbHostDevice != null && rgbHostDevice.Sent == 1 && simHidBackend.OutputLog.Count == 16, "sent " + rgbHostDevice?.Sent + " out " + simHidBackend.OutputLog.Count);
				IReadOnlyList<string> events = world.T.Events;
				int num = IndexOf(events, (string e) => e == "conflict-scan");
				int num2 = IndexOf(events, (string e) => e.StartsWith("hid out EC 35", StringComparison.Ordinal) || e.StartsWith("hid out EC 40", StringComparison.Ordinal) || e.StartsWith("hid out EC 36", StringComparison.Ordinal));
				t.Check(text + "conflict-scan-before-first-write", num >= 0 && num2 > num, "scan " + num + " light " + num2);
				t.Check(text + "boot-without-lease-or-rescan", world.Host.Status(null).Configured && world.Hid.OpenCount == 1);
				continue;
			}
			string row = text + "renders-premium-snapshot";
			int ok;
			if (!flag && array2.Length == 184)
			{
				RgbDevicePlan rgbDevicePlan = rgbHostDevice?.Plan;
				ok = ((rgbDevicePlan != null && rgbDevicePlan.Premium && rgbDevicePlan.Snapshot) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0, rgbHostDevice?.Plan?.Code ?? "");
			long num3 = rgbHostDevice?.Sent ?? (-1);
			int count = simHidBackend.OutputLog.Count;
			world.C.UtcNow = world.C.UtcNow.AddDays(2.0);
			world.Pump();
			Rgb8[] array3 = world.Dev("aura:1aa6:0")?.LastComposed?.Frame ?? Array.Empty<Rgb8>();
			t.Check(text + "expiry-returns-to-free-look", array3.Length == 184 && array3.All((Rgb8 c) => c == new Rgb8(byte.MaxValue, 0, 0)));
			t.Check(text + "expiry-reaches-hardware-in-hold", rgbHostDevice?.Sent == num3 + 1 && simHidBackend.OutputLog.Count > count, "sent " + ((rgbHostDevice != null) ? new long?(rgbHostDevice.Sent - num3) : ((long?)null)) + " reports " + (simHidBackend.OutputLog.Count - count));
		}
		World world2 = new World();
		SimHidBackend simHidBackend2 = world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.Looks["all"].Fx = "strobe";
		world2.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world2.Start();
		world2.Run(3000, 500, lease: false);
		t.Check("boot/tampered-scene-ignored", !world2.Host.Status(null).Configured && world2.Hid.OpenCount == 0 && simHidBackend2.CallCount == 0);
	}

	private void Yield(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Conflicts.Processes.Add("lightingservice");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff00ff", 100, 50, null, 0L), out RgbStatusDto _, out error);
		world.Pump();
		world.Run(2000, 250);
		t.Check("yield/aura-receives-nothing", simHidBackend.OutputLog.Count == 2, "reports " + simHidBackend.OutputLog.Count);
		t.Check("yield/unrelated-brand-still-driven", world.NvWrites == 7, "nv writes " + world.NvWrites);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		RgbDeviceDto rgbDeviceDto = rgbStatusDto.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "aura:1aa6:0");
		t.Check("yield/device-state", rgbDeviceDto?.State == "yielded" && rgbDeviceDto.Reason == "C1", rgbDeviceDto?.State + "/" + rgbDeviceDto?.Reason);
		RgbConflictDto conflict = rgbStatusDto.Conflict;
		t.Check("yield/banner", conflict != null && conflict.Src == "C1" && conflict.Name == "Armoury Crate" && conflict.CloseId == 1 && string.Join(",", rgbStatusDto.Conflict.Devices ?? new List<string>()) == "mb,argb" && string.Join(",", rgbStatusDto.ConflictSources ?? new List<string>()) == "C1", rgbStatusDto.Conflict?.Src ?? "none");
		t.Check("yield/group-state", Group(rgbStatusDto, "mb")?.State == "yield" && Group(rgbStatusDto, "gpu")?.State == "ok", Groups(rgbStatusDto));
		world.Conflicts.Processes.Clear();
		world.Run(34000, 1000);
		t.Eq("yield/reown-full-frame-14", 16, simHidBackend.OutputLog.Count);
		RgbStatusDto rgbStatusDto2 = world.Host.Status(null);
		t.Check("yield/reowned-banner-cleared", rgbStatusDto2.Conflict == null && (rgbStatusDto2.Devices?.All((RgbDeviceDto d) => d.State == "owned") ?? false), Describe(rgbStatusDto2));
	}

	private static void SplitFieldStats(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		HoldGate hold = new HoldGate();
		RgbHostLane lane = new RgbHostLane("smbus", clock, hold, threaded: false);
		try
		{
			RgbHostDevice[] array = Enumerable.Range(0, 4).Select((int i) =>
			{
				RgbHostDevice rgbHostDevice = new RgbHostDevice(new CohortFixtureDevice("ram:split" + i, clock, hold), lane, clock);
				lane.Add(rgbHostDevice);
				return rgbHostDevice;
			}).ToArray();
			RgbHostLane[] lanes = new RgbHostLane[1] { lane };
			string text = RgbFieldLog.StatsLine(array, lanes, "split-test");
			t.Check("diagnostics/split-stats-positive-control-combined-exceeds-cap", text.Length > 1000);
			string[] array2 = array.Select((RgbHostDevice d) => RgbFieldLog.DeviceStatsLine(d, "split-test")).ToArray();
			t.Check("diagnostics/split-stats-every-device-under-cap", array2.Length == 4 && array2.Zip(array).All(((string First, RgbHostDevice Second) p) => p.First.Length <= 1000 && p.First.Contains(p.Second.Id, StringComparison.Ordinal) && p.First.Contains("accepted_changed=", StringComparison.Ordinal) && !p.First.Contains("detail_omitted", StringComparison.Ordinal)));
			string text2 = RgbFieldLog.LaneStatsLine(lane, "split-test");
			t.Check("diagnostics/split-stats-lane-retains-cost-and-members", text2.Length <= 1000 && text2.Contains("devices=4", StringComparison.Ordinal) && text2.Contains("p50=", StringComparison.Ordinal) && text2.Contains("p99=", StringComparison.Ordinal));
			RgbFieldLog rgbFieldLog = new RgbFieldLog();
			rgbFieldLog.MaybeStats(0L, streaming: true, force: true, array, lanes, "split-test");
			int num = DeviceRows();
			int num2 = LaneRows();
			for (int num3 = 1; num3 < 1000; num3++)
			{
				rgbFieldLog.MaybeStats(num3, streaming: true, force: true, array, lanes, "split-test");
			}
			t.Check("diagnostics/split-stats-existing-cadence-no-flood", num == 4 && num2 == 1 && DeviceRows() == num && LaneRows() == num2 && lane.Lane.Applied == 0);
		}
		finally
		{
			if (lane != null)
			{
				((IDisposable)lane).Dispose();
			}
		}
		static int DeviceRows()
		{
			return RgbSelftestRunner.Capture.Count("stats_device policy=split-test");
		}
		static int LaneRows()
		{
			return RgbSelftestRunner.Capture.Count("stats_lane policy=split-test");
		}
	}

	private void EarlyFieldStats(RgbTest t)
	{
		World world = new World();
		world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string _);
		world.Pump();
		IReadOnlyList<RgbHostDevice> devices = world.Host.Engine.Devices;
		t.Check("klevv/stats-device-fixture", devices.Count > 0);
		RgbFieldLog rgbFieldLog = new RgbFieldLog();
		RgbHostDevice[] devices2 = Array.Empty<RgbHostDevice>();
		RgbHostLane[] lanes = Array.Empty<RgbHostLane>();
		int num = Count();
		rgbFieldLog.MaybeStats(0L, streaming: false, force: true, devices2, lanes, "klevv-test");
		rgbFieldLog.MaybeStats(1L, streaming: true, force: false, devices2, lanes, "klevv-test");
		rgbFieldLog.MaybeStats(60000L, streaming: true, force: false, devices2, lanes, "klevv-test");
		t.Check("klevv/stats-no-premature-sample", Count() == num + 1);
		rgbFieldLog.MaybeStats(60001L, streaming: true, force: false, devices2, lanes, "klevv-test");
		t.Check("klevv/policy-log-does-not-delay-first-stats", Count() == num + 2);
		rgbFieldLog.MaybeStats(70000L, streaming: true, force: false, devices, lanes, "klevv-test");
		rgbFieldLog.MaybeStats(129999L, streaming: true, force: false, devices, lanes, "klevv-test");
		t.Check("klevv/new-device-no-log-flood", Count() == num + 2);
		rgbFieldLog.MaybeStats(130000L, streaming: true, force: false, devices, lanes, "klevv-test");
		t.Check("klevv/new-device-stats-after-one-minute", Count() == num + 3);
		rgbFieldLog.MaybeStats(729999L, streaming: true, force: false, devices, lanes, "klevv-test");
		t.Check("klevv/steady-state-ten-minute-interval", Count() == num + 3);
		rgbFieldLog.MaybeStats(730000L, streaming: true, force: false, devices, lanes, "klevv-test");
		t.Check("klevv/steady-state-sample", Count() == num + 4);
		for (int i = 1; i < 1000; i++)
		{
			rgbFieldLog.MaybeStats(730000 + i, streaming: false, force: true, devices, lanes, "klevv-test");
		}
		t.Eq("diagnostics/policy-storm-no-stats-flood", num + 4, Count());
		t.Check("diagnostics/stats-include-render-plan", RgbFieldLog.StatsLine(devices, lanes, "test").Contains(" plan="));
		RgbHostDevice rgbHostDevice = devices[0];
		rgbHostDevice.NextPlanLogMs = long.MinValue;
		rgbHostDevice.PlanLogPending = true;
		int num2 = RgbSelftestRunner.Capture.Count("render " + rgbHostDevice.Id);
		RgbFieldLog.MaybePlan(rgbHostDevice, 0L);
		for (int j = 1; j < 1000; j++)
		{
			rgbHostDevice.PlanLogPending = true;
			RgbFieldLog.MaybePlan(rgbHostDevice, j);
		}
		t.Eq("diagnostics/render-changes-coalesced", num2 + 1, RgbSelftestRunner.Capture.Count("render " + rgbHostDevice.Id));
		RgbFieldLog.MaybePlan(rgbHostDevice, 60000L);
		RgbFieldLog.MaybePlan(rgbHostDevice, 120000L);
		t.Eq("diagnostics/render-latest-once-then-idle", num2 + 2, RgbSelftestRunner.Capture.Count("render " + rgbHostDevice.Id));
		world.Host.Stop();
		static int Count()
		{
			return RgbSelftestRunner.Capture.Count("stats policy=klevv-test");
		}
	}

	private void EffectFieldEvidence(RgbTest t)
	{
		World w = new World();
		w.AddAura(6575, "{11111111-2222-3333-4444-555555555555}");
		w.Start();
		w.Lease();
		w.Host.Rescan(out string error);
		w.Pump();
		RgbSceneDto dto = Manual();
		t.Check("diagnostics/effect-scene-accepted", w.Host.Apply(dto, out RgbStatusDto status, out string error2) && error2 == null);
		w.Pump();
		string text = RgbFieldLog.SceneLine(w.Host.Scene);
		t.Check("diagnostics/effect-effective-motion-and-palette", text.Contains("active=my1") && text.Contains("type=custom motion=vapor_g style=grad dir=l speed=37") && text.Contains("smooth=0") && text.Contains("palette=#ff0000,#00ff00,#0000ff") && text.Contains("render_palette=#ff0000,#00ff00,#0000ff,#ff0000") && text.Contains("gpu on=1 premium=0"));
		t.Check("diagnostics/effect-private-name-excluded", !text.Contains("private") && !text.Contains("Users") && !text.Contains("C:") && !text.Contains("until") && text.Length <= 1000);
		RgbHostDevice rgbHostDevice = w.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.AuraUsb);
		Dictionary<string, string> states = new Dictionary<string, string>(StringComparer.Ordinal);
		int recorded = 0;
		rgbHostDevice.PlanLogPending = true;
		rgbHostDevice.NextPlanLogMs = 60000L;
		int num = RgbSelftestRunner.Capture.Count("render " + rgbHostDevice.Id);
		RgbFieldLog.MaybePlan(rgbHostDevice, 1L, State);
		t.Check("diagnostics/effect-short-test-state-before-throttle", recorded == 3 && states["render_scene_" + rgbHostDevice.Id].Contains("motion=vapor_g") && states["render_" + rgbHostDevice.Id].Contains("plan=f30") && states["render_" + rgbHostDevice.Id].Contains("physical_output=not_verified") && RgbSelftestRunner.Capture.Count("render " + rgbHostDevice.Id) == num);
		for (int num2 = 2; num2 < 1000; num2++)
		{
			RgbFieldLog.MaybePlan(rgbHostDevice, num2, State);
		}
		t.Eq("diagnostics/effect-unchanged-context-no-state-flood", 3, recorded);
		RgbSceneDto rgbSceneDto = Manual("vapor_s", "#ffff00", "star");
		Dictionary<string, List<RgbArgbSegmentDto>> dictionary = new Dictionary<string, List<RgbArgbSegmentDto>>();
		error = rgbHostDevice.Id + "#0";
		dictionary[error] = new List<RgbArgbSegmentDto>
		{
			new RgbArgbSegmentDto
			{
				Offset = 0,
				Count = 12,
				Order = 1,
				Reverse = true
			},
			new RgbArgbSegmentDto
			{
				Offset = 12,
				Count = 12,
				Order = 0,
				Reverse = false
			}
		};
		rgbSceneDto.ArgbSegments = dictionary;
		t.Check("diagnostics/effect-same-id-edit-accepted", w.Host.Apply(rgbSceneDto, out status, out error) && Pumped(w));
		rgbHostDevice.PlanLogPending = true;
		RgbFieldLog.MaybePlan(rgbHostDevice, 1001L, State);
		t.Check("diagnostics/effect-same-id-edit-visible", recorded == 6 && RgbFieldLog.SceneLine(w.Host.Scene) != text && states["render_scene_" + rgbHostDevice.Id].Contains("motion=vapor_s style=star") && states["render_scene_" + rgbHostDevice.Id].Contains("palette=#ff0000,#ffff00,#0000ff"));
		string text2 = states["topology_" + rgbHostDevice.Id];
		t.Check("diagnostics/effect-actual-topology-and-segment-order", text2.Contains("zones=5 points=184") && text2.Contains("ArgbHeader:0 start=4 leds=60 geometry=explicit_segments component_type=unspecified segments=2 fits=1[12+12:0:0][0+12:1:1]") && text2.Contains("ArgbHeader:1 start=64 leds=60 geometry=default_case") && text2.Contains("physical_wiring=unknown") && !text2.Contains("private"));
		w.C.Advance(5000L);
		t.Check("diagnostics/effect-general-log-records-same-id-edit", w.Host.Apply(Manual("flow", "#00ffff", ""), out status, out error) && RgbSelftestRunner.Capture.Lines.Any((string line) => line.Contains("apply rev=") && line.Contains("motion=flow") && line.Contains("palette=#ff0000,#00ffff,#0000ff")));
		t.Check("diagnostics/effect-lines-bounded-and-free-mode-distinct", states.Values.All((string line) => line.Length <= 1000) && !RgbFieldLog.SceneLine(RgbScene.Default).Contains("type=custom") && RgbFieldLog.SceneLine(RgbScene.Default).Contains("active=none power=none type=free"));
		w.Host.Stop();
		World world = new World();
		SimHidBackend hid = world.AddAura(6575, "{11111111-2222-3333-4444-555555555555}");
		hid.OnOutput = (byte[] pkt) =>
		{
			if (pkt.Length >= 2)
			{
				if (pkt[1] == 130)
				{
					hid.InputQueue.Enqueue(FwReply("AULA3-6K75-0207"));
				}
				if (pkt[1] == 176)
				{
					hid.InputQueue.Enqueue(CfgReply(4, 60, 8));
				}
			}
		};
		world.Start();
		world.Lease();
		world.Host.Rescan(out error);
		world.Pump();
		world.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out status, out error);
		world.Pump();
		RgbHostDevice rgbHostDevice2 = world.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.AuraUsb);
		string text3 = RgbFieldLog.TopologyLine(rgbHostDevice2);
		t.Check("diagnostics/effect-topology-cap-with-positive-control", rgbHostDevice2.Zones.Count == 13 && text3.Contains("zones=13") && text3.Contains("zones_omitted=7") && text3.Length <= 1000 && !text2.Contains("zones_omitted="));
		world.Host.Stop();
		RgbSceneDto Manual(string motion = "vapor_s", string second = "#00ff00", string style = "grad")
		{
			RgbSceneDto rgbSceneDto2 = Scene("static", "#123456", 100, 50, "my1", Unix(w.C.UtcNow) + 3600);
			rgbSceneDto2.Smooth = false;
			rgbSceneDto2.Mine = new List<RgbMineDto>
			{
				new RgbMineDto
				{
					Id = "my1",
					Name = "C:\\Users\\private",
					Motion = motion,
					Pal = new List<string> { "#ff0000", second, "#0000ff" },
					Devs = new Dictionary<string, bool> { ["gpu"] = false }
				}
			};
			rgbSceneDto2.Prem.Cfg["my1"] = new RgbPremCfgDto
			{
				Speed = 37,
				Dir = "l",
				Style = style
			};
			return rgbSceneDto2;
		}
		void State(string key, string line)
		{
			states[key] = line;
			recorded++;
		}
	}

	private void NvDeferral(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out error);
		world.Pump();
		int nvWrites = world.NvWrites;
		int count = simHidBackend.OutputLog.Count;
		world.Lease(game: false, gpuBusy: true);
		world.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world.Pump();
		world.Run(3000, 250, lease: true, game: false, gpuBusy: true);
		t.Check("nv-defer/gpu-busy-no-nv-writes", world.NvWrites == nvWrites && simHidBackend.OutputLog.Count > count, "nv " + (world.NvWrites - nvWrites));
		world.Lease();
		world.Pump();
		t.Eq("nv-defer/gpu-idle-then-six", 6, world.NvWrites - nvWrites);
		int nvWrites2 = world.NvWrites;
		world.Host.NoteGpuQuietForTest();
		world.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out status, out error);
		world.Pump();
		world.Run(4000, 250);
		t.Check("nv-defer/quiet-5s-no-nv-writes", world.NvWrites == nvWrites2, "nv " + (world.NvWrites - nvWrites2));
		world.Run(1500, 250);
		t.Eq("nv-defer/after-quiet-six", 6, world.NvWrites - nvWrites2);
	}

	private void DiscoveryNeverInGame(RgbTest t)
	{
		World world = new World();
		world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error);
		world.Pump();
		SimHidBackend simHidBackend = world.AddAura(7149, "{66666666-7777-8888-9999-aaaaaaaaaaaa}");
		world.Lease(game: true);
		world.Pump();
		int openCount = world.Hid.OpenCount;
		world.Arrival.Fire(world.AuraCands[1].Path, arrived: true);
		world.Run(5000, 250, lease: true, game: true);
		t.Check("game/arrival-identified-in-game", world.Hid.OpenCount == openCount + 1 && simHidBackend.CallCount > 0);
		world.Lease();
		world.Pump();
		t.Check("game/after-game-deferred-pass-runs", world.Hid.OpenCount == openCount + 1 && world.Dev("aura:1bed:0") != null && simHidBackend.OutputLog.Count == 16, "opens " + (world.Hid.OpenCount - openCount) + " reports " + simHidBackend.OutputLog.Count);
	}

	private void GameLeaseSticky(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.AddBlackwell();
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto _, out error);
		world.Pump();
		world.Lease(game: true);
		world.Pump();
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		RgbHostDevice rgbHostDevice2 = world.Dev("nv:10de:2c05:1458:4181:0:75");
		long epoch = world.Host.Hold.Epoch;
		long num = (rgbHostDevice?.Sent ?? 0) + (rgbHostDevice2?.Sent ?? 0);
		int count = simHidBackend.OutputLog.Count;
		int nvCalls = world.NvCalls;
		int calls = world.Conflicts.Calls;
		SimHidBackend simHidBackend2 = world.AddAura(7149, "{66666666-7777-8888-9999-aaaaaaaaaaaa}");
		int openCount = world.Hid.OpenCount;
		world.Arrival.Fire(world.AuraCands[1].Path, arrived: true);
		world.Run(20000, 500, lease: false);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		t.Check("sticky/expired-game-lease-stays-hold-game", rgbStatusDto.Policy == "hold_game" && !rgbStatusDto.LeaseOk && world.Host.Hold.Policy == RgbPolicy.HoldGame, rgbStatusDto.Policy ?? "");
		t.Check("sticky/no-epoch-bump-no-burst", world.Host.Hold.Epoch == epoch && simHidBackend.OutputLog.Count == count && world.NvCalls == nvCalls, "sent " + ((rgbHostDevice?.Sent ?? 0) + (rgbHostDevice2?.Sent ?? 0) - num));
		t.Check("sticky/discovery-yes-conflict-scan-no", world.Hid.OpenCount == openCount + 1 && simHidBackend2.CallCount > 0 && world.Conflicts.Calls == calls, "opens " + (world.Hid.OpenCount - openCount) + " scans " + (world.Conflicts.Calls - calls));
		t.Check("sticky/rescan-ok-in-game", world.Host.Rescan(out string error2) && error2 == null, error2 ?? "");
		world.Lease();
		world.Pump();
		t.Check("sticky/explicit-game-false-releases", world.Host.Hold.Policy == RgbPolicy.Animate && world.Host.Hold.Epoch == epoch + 1);
		World world2 = new World();
		world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world2.Start();
		world2.Lease();
		world2.Pump();
		world2.C.Advance(16000L);
		world2.Pump();
		t.Check("sticky/non-game-expiry-is-no-lease", world2.Host.Hold.Policy == RgbPolicy.HoldNoLease);
		world2.Lease(game: true);
		world2.Pump();
		world2.C.Advance(14401000L);
		world2.Pump();
		t.Check("sticky/ends-after-cap", world2.Host.Hold.Policy == RgbPolicy.HoldNoLease);
	}

	private void NvRetryAfterBusy(RgbTest t)
	{
		World world = new World();
		world.AddBlackwell();
		world.Start();
		world.Lease(game: false, gpuBusy: true);
		world.Host.Rescan(out string error);
		world.Pump();
		t.Check("nv-retry/busy-zero-identity-traffic", world.NvCalls == 0 && world.Host.Discovery.NvRetryArmed, "nv " + world.NvCalls);
		world.Lease();
		world.Host.Discovery.PumpNvRetryForTest();
		world.Run(1000, 250);
		t.Check("nv-retry/after-busy-bound", world.Dev("nv:10de:2c05:1458:4181:0:75") != null && world.NvCalls >= 2, "nv " + world.NvCalls);
		World world2 = new World();
		world2.AddBlackwell();
		world2.Start();
		world2.Lease();
		world2.Host.NoteGpuQuietForTest();
		world2.Host.Rescan(out error);
		world2.Pump();
		t.Check("nv-retry/quiet-window-zero-identity-traffic", world2.NvCalls == 0 && world2.Host.Discovery.NvRetryArmed, "nv " + world2.NvCalls);
		world2.Run(5500, 250);
		world2.Host.Discovery.PumpNvRetryForTest();
		world2.Run(1000, 250);
		t.Check("nv-retry/after-quiet-bound", world2.Dev("nv:10de:2c05:1458:4181:0:75") != null, "nv " + world2.NvCalls);
	}

	private void HidRejectedNotReprobed(RgbTest t)
	{
		World world = new World();
		world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}").OnOutput = null;
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Run(1000, 250);
		int openCount = world.Hid.OpenCount;
		t.Check("hid-reject/identified-once-rejected", openCount == 1 && world.Dev("aura:1aa6:0") == null, "opens " + openCount);
		world.C.Advance(10000L);
		world.Lease();
		world.Host.Rescan(out error);
		world.Run(1000, 250);
		world.Arrival.Fire("\\\\?\\hid#vid_048d&pid_5702#7&aa&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", arrived: true);
		world.Run(2500, 250);
		t.Check("hid-reject/rescan-and-other-arrival-no-open", world.Hid.OpenCount == openCount, "opens " + (world.Hid.OpenCount - openCount));
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
		world.Run(2500, 250);
		t.Check("hid-reject/same-path-arrival-one-retry", world.Hid.OpenCount == openCount + 1, "opens " + (world.Hid.OpenCount - openCount));
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
		world.Run(2500, 250);
		t.Check("hid-reject/second-arrival-no-more", world.Hid.OpenCount == openCount + 1, "opens " + (world.Hid.OpenCount - openCount));
	}

	private static World RamWorld(bool stick, out SimSmbusBackend smbus, out List<long> idWrites)
	{
		World w = new World
		{
			Smbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME Z390-A", new SmbiosMemory("DIMM_A2", "Corsair", "CMW16GX4M2D3600C18", 26))
		};
		smbus = new SimSmbusBackend(w.T);
		SimSmbusBackend sb = smbus;
		List<long> ids = new List<long>();
		idWrites = ids;
		if (stick)
		{
			byte[] info = Info(256);
			SimSmbusDevice dev = smbus.AddDevice(88);
			dev.Regs[67] = 27;
			dev.Regs[68] = 4;
			dev.Regs[66] = CorsairDramCrc8.Compute(info);
			int index = 0;
			smbus.OnXfer = (int _) =>
			{
				List<(byte Addr, SmbusOp Op)> log = sb.Log;
				var (b, smbusOp) = log[log.Count - 1];
				if (b == 88)
				{
					if (smbusOp.Write && smbusOp.Command == 33)
					{
						index = 0;
					}
					else if (!smbusOp.Write && smbusOp.Command == 64)
					{
						dev.Regs[64] = info[index++ % info.Length];
					}
					if (smbusOp.Write && smbusOp.Command == 97)
					{
						ids.Add(w.C.NowMs);
					}
				}
			};
		}
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		FakeTimerScope timer = new FakeTimerScope(w.T);
		w.SmbusBackend = (SmbusDimmGen _) => sb;
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => timer;
		w.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: true);
		return w;
	}

	private void RamIdentityAudit(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		string row;
		int ok;
		World world2;
		for (int i = 0; i < array.Length; t.Check(row, (byte)ok != 0), world2.Host.Stop(), i++)
		{
			bool ramConsent = array[i];
			int opens = 0;
			World world = new World();
			world.Smbios = SimSmbios.Build("MSI", "Test", new SmbiosMemory("B2", "Unknown", "Unlisted-RGB", 34, 9));
			world.SmbusBackend = (SmbusDimmGen _) =>
			{
				opens++;
				return (ISmbusBackend?)null;
			};
			world2 = world;
			world2.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, ramConsent);
			world2.Start();
			world2.Lease();
			world2.Run(20500, 250);
			RgbStatusDto rgbStatusDto = world2.Host.Status(null);
			row = "identity/unknown-present-no-bus/" + ramConsent;
			if (rgbStatusDto.Ram?.Smbios == "unidentified")
			{
				RgbGroupDto rgbGroupDto = Group(rgbStatusDto, "ram");
				if (rgbGroupDto != null && rgbGroupDto.State == "unsupported" && rgbGroupDto.Count == 1 && opens == 0)
				{
					ok = ((world2.Host.RamPregate == "unsupported") ? 1 : 0);
					continue;
				}
			}
			ok = 0;
		}
	}

	private void B760FusionDiscovery(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool b in array)
		{
			World world = new World
			{
				Smbios = SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B760M DS3H AX DDR4")
			};
			HidCandidate c = new HidCandidate("\\\\?\\hid#vid_048d&pid_5702&mi_01#b760", 1165, 22274, 1, 65417, 204, 0, 0, 64, "{11111111-2222-3333-4444-555555555555}", "IT5702");
			SimHidBackend simHidBackend = world.Hid.Add(world.T, c);
			byte[] reply = new byte[64];
			reply[0] = 204;
			reply[1] = 1;
			reply[4] = 2;
			reply[6] = 10;
			reply[8] = 17;
			Encoding.ASCII.GetBytes("IT5702-SIMULATED").CopyTo(reply, 12);
			simHidBackend.FeatureResponder = (byte[] _) => reply;
			if (b)
			{
				world.Hid.Add(world.T, c);
			}
			world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			world.Start();
			world.Lease();
			world.Host.Rescan(out string error);
			world.Run(1000, 250);
			RgbStatusDto rgbStatusDto = world.Host.Status(null);
			if (b)
			{
				t.Check("b760/duplicate-path-still-zero-io", world.Hid.OpenCount == 0 && simHidBackend.CallCount == 0);
			}
			else
			{
				int ok;
				if (world.Hid.OpenCount == 1 && Group(rgbStatusDto, "mb") != null && Group(rgbStatusDto, "argb") != null)
				{
					List<RgbDeviceDto>? devices = rgbStatusDto.Devices;
					ok = ((devices != null && devices.Single().ArgbHeaders?.Count == 1) ? 1 : 0);
				}
				else
				{
					ok = 0;
				}
				t.Check("b760/mi1-host-registers-mb-and-argb", (byte)ok != 0);
				int count = simHidBackend.FeatureSetLog.Count;
				int num = RgbSelftestRunner.Capture.Count("profile=b760m-ds3h-ax-ddr4");
				world.C.Advance(10000L);
				world.Lease();
				world.Host.Rescan(out error);
				world.Pump();
				t.Check("b760/rescan-no-reopen-or-log-spam", world.Hid.OpenCount == 1 && simHidBackend.FeatureSetLog.Count == count && num == 1 && RgbSelftestRunner.Capture.Count("profile=b760m-ds3h-ax-ddr4") == num);
			}
			world.Host.Stop();
		}
	}

	private void B850FusionDiscovery(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool b in array)
		{
			World world = new World
			{
				Smbios = SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE")
			};
			SimHidBackend simHidBackend = world.Hid.Add(world.T, new HidCandidate("\\\\?\\hid#vid_048d&pid_5711&mi_00#lamp", 1165, 22289, 0, 89, 1, 0, 0, 64, "{11111111-2222-3333-4444-555555555555}", "IT5711"));
			HidCandidate c = new HidCandidate("\\\\?\\hid#vid_048d&pid_5711&mi_01#rgb", 1165, 22289, 1, 65417, 204, 0, 0, 64, "{11111111-2222-3333-4444-555555555555}", "IT5711");
			SimHidBackend backend = world.Hid.Add(world.T, c);
			byte[] reply = new byte[64];
			reply[0] = 204;
			reply[1] = 1;
			reply[4] = 8;
			reply[5] = 48;
			reply[7] = 95;
			reply[8] = 17;
			reply[9] = 1;
			Encoding.ASCII.GetBytes("IT5711-SIMULATED").CopyTo(reply, 12);
			byte[] cal = new byte[64];
			cal[0] = 204;
			backend.FeatureResponder = (byte[] _) =>
			{
				byte[]? array2 = backend.FeatureSetLog.LastOrDefault();
				return (((array2 != null) ? new byte?(array2[1]) : ((byte?)null)) != 97) ? reply : cal;
			};
			if (b)
			{
				world.Hid.Add(world.T, c);
			}
			world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			world.Start();
			world.Lease();
			world.Host.Rescan(out string error);
			world.Run(1000, 250);
			RgbStatusDto rgbStatusDto = world.Host.Status(null);
			if (b)
			{
				t.Check("b850/duplicate-path-zero-io", world.Hid.OpenCount == 0 && backend.CallCount == 0 && simHidBackend.CallCount == 0);
			}
			else
			{
				int ok;
				if (world.Hid.OpenCount == 1 && simHidBackend.CallCount == 0 && Group(rgbStatusDto, "mb") != null && Group(rgbStatusDto, "argb") != null)
				{
					List<RgbDeviceDto>? devices = rgbStatusDto.Devices;
					ok = ((devices != null && devices.Single().ArgbHeaders?.Count == 3) ? 1 : 0);
				}
				else
				{
					ok = 0;
				}
				t.Check("b850/host-selects-rgb-not-lamparray", (byte)ok != 0);
				int count = backend.FeatureSetLog.Count;
				world.C.Advance(10000L);
				world.Lease();
				world.Host.Rescan(out error);
				world.Pump();
				t.Check("b850/rescan-no-reopen-or-log-spam", world.Hid.OpenCount == 1 && backend.FeatureSetLog.Count == count && RgbSelftestRunner.Capture.Count("profile=b850m-force") == 1);
			}
			world.Host.Stop();
		}
	}

	private void B850FusionPendingTakeover(RgbTest t)
	{
		World world = new World
		{
			Smbios = SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE")
		};
		SimHidBackend simHidBackend = world.Hid.Add(world.T, new HidCandidate("\\\\?\\hid#vid_048d&pid_5711&mi_00#pending-lamp", 1165, 22289, 0, 89, 1, 0, 0, 64, "{11111111-2222-3333-4444-555555555555}", "IT5711"));
		SimHidBackend backend = world.Hid.Add(world.T, new HidCandidate("\\\\?\\hid#vid_048d&pid_5711&mi_01#pending-rgb", 1165, 22289, 1, 65417, 204, 0, 0, 64, "{11111111-2222-3333-4444-555555555555}", "IT5711"));
		byte[] reply = new byte[64];
		reply[0] = 204;
		reply[1] = 1;
		reply[4] = 1;
		reply[6] = 29;
		reply[7] = 6;
		reply[11] = 3;
		Encoding.ASCII.GetBytes("IT5711-GIGABYTE V1.0.29.6").CopyTo(reply, 12);
		BitConverter.GetBytes(65538u).CopyTo(reply, 44);
		BitConverter.GetBytes(65538u).CopyTo(reply, 48);
		BitConverter.GetBytes(131328u).CopyTo(reply, 52);
		BitConverter.GetBytes(1460781056u).CopyTo(reply, 56);
		byte[] cal = new byte[64];
		cal[0] = 204;
		BitConverter.GetBytes(65538u).CopyTo(cal, 4);
		backend.FeatureResponder = (byte[] _) =>
		{
			byte[]? array = backend.FeatureSetLog.LastOrDefault();
			return (((array != null) ? new byte?(array[1]) : ((byte?)null)) != 97) ? reply : cal;
		};
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.ArgbLeds = Enumerable.Range(0, 3).ToDictionary((int i) => "fusion2:5711:0#" + i, (int _) => 20);
		world.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world.Conflicts.Processes.Add("GCC");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Run(1000, 250);
		RgbHostDevice rgbHostDevice = world.Dev("fusion2:5711:0");
		int ok;
		if (rgbHostDevice != null && rgbHostDevice.Yielded && rgbHostDevice.Inner is GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice)
		{
			Fusion2ConfigTable table = gigabyteFusion2UsbDevice.Table;
			if (table != null && table.Firmware == "1.0.29.6" && table.Flags == 3 && Enumerable.Count(rgbHostDevice.Zones, (RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader && z.LedCount == 20) == 3 && simHidBackend.CallCount == 0)
			{
				ok = ((world.Hid.OpenCount == 1) ? 1 : 0);
				goto IL_0323;
			}
		}
		ok = 0;
		goto IL_0323;
		IL_077d:
		int ok2;
		t.Check("b850-pending/profile-mode-mask-and-count-bucket", (byte)ok2 != 0);
		t.Eq("b850-pending/takeover-control-evidence-once", 1, RgbSelftestRunner.Capture.Count("fusion2 control id=fusion2:5711:0 reason=Takeover lamparray=1 x1_sent_total=1 full_mask=0xF0"));
		t.Eq("b850-pending/takeover-reset-scope-evidence", 1, RgbSelftestRunner.Capture.Count("reason=Takeover lamparray=1 x1_sent_total=1 full_mask=0xF0 reset_scope=controller reset_banks=11 reset_mask=0x7FF output_mask=0xF0"));
		List<byte[]> packets;
		RgbStatusDto status;
		if (rgbHostDevice != null)
		{
			int count = packets.Count;
			int num = Enumerable.Count(packets, (byte[] x) =>
			{
				byte b = x[1];
				return b >= 36 && b <= 39 && x[2] == 0 && x[3] == 0;
			});
			int num2 = Enumerable.Count(packets, (byte[] x) =>
			{
				byte b = x[1];
				return ((uint)(b - 88) <= 1u || b == 98) ? true : false;
			});
			rgbHostDevice.Reinit(RgbReinitReason.ReOwn);
			rgbHostDevice.Reinit(RgbReinitReason.GameEdge);
			RgbSceneDto rgbSceneDto2 = Scene("static", "#0000ff", 100, 50, null, 0L);
			rgbSceneDto2.ArgbLeds = rgbSceneDto.ArgbLeds;
			world.Host.Apply(rgbSceneDto2, out status, out error);
			world.Pump();
			world.Run(1000, 250);
			t.Check("b850-pending/reown-full-reset-without-x1-before-blue", HostB850ResetPrefix(packets, count, x1: false) && At(packets, count + 13).Length == 64 && At(packets, count + 13)[1] == 50);
			t.Check("b850-pending/reown-then-game-edge-clears-and-applies-blue", Enumerable.Count(packets, (byte[] x) =>
			{
				byte b = x[1];
				return b >= 36 && b <= 39 && x[2] == 0 && x[3] == 0;
			}) == num + 4 && Enumerable.Count(packets, (byte[] x) =>
			{
				byte b = x[1];
				return ((uint)(b - 88) <= 1u || b == 98) ? true : false;
			}) == num2 + 6 && new byte[3] { 88, 89, 98 }.All((byte cmd) => packets.Last((byte[] x) => x[1] == cmd)[7] == byte.MaxValue));
			world.Lease(game: true);
			world.Pump();
			world.Lease();
			world.Pump();
			world.Run(1000, 250);
		}
		t.Check("b850-pending/later-reown-and-game-edge-no-extra-x1", Enumerable.Count(packets, (byte[] x) => x[1] == 72) == 1 && rgbHostDevice?.Inner is GigabyteFusion2UsbDevice { LampArrayOffSent: 1 } && RgbSelftestRunner.Capture.Count("fusion2 control id=fusion2:5711:0 reason=ReOwn lamparray=1 x1_sent_total=1 full_mask=0xF0") == 1);
		if (rgbHostDevice != null)
		{
			int count2 = packets.Count;
			rgbHostDevice.Reinit(RgbReinitReason.Reenumerated);
			RgbSceneDto rgbSceneDto3 = Scene("static", "#00ff00", 100, 50, null, 0L);
			rgbSceneDto3.ArgbLeds = rgbSceneDto.ArgbLeds;
			world.Host.Apply(rgbSceneDto3, out status, out error);
			world.Pump();
			world.Run(1000, 250);
			t.Check("b850-pending/reenumerated-full-reset-single-new-x1", HostB850ResetPrefix(packets, count2, x1: true) && packets.Skip(count2).Count((byte[] x) => x[1] == 72) == 1 && rgbHostDevice.Inner is GigabyteFusion2UsbDevice { LampArrayOffSent: 2 } && new byte[3] { 88, 89, 98 }.All((byte cmd) => packets.Last((byte[] x) => x[1] == cmd)[5] == byte.MaxValue));
			t.Eq("b850-pending/reenumerated-reset-scope-evidence", 1, RgbSelftestRunner.Capture.Count("reason=Reenumerated lamparray=1 x1_sent_total=2 full_mask=0xF0 reset_scope=controller reset_banks=11 reset_mask=0x7FF output_mask=0xF0"));
		}
		world.Host.Stop();
		return;
		IL_0323:
		t.Check("b850-pending/exact-identity-yielded-before-first-output", (byte)ok != 0);
		world.Lease(game: true);
		world.Pump();
		world.Lease();
		world.Pump();
		t.Check("b850-pending/gcc-and-game-edge-zero-active-io", backend.FeatureSetLog.Count == 2 && backend.FeatureSetLog.All((byte[] x) =>
		{
			byte b = x[1];
			return (uint)(b - 96) <= 1u;
		}) && rgbHostDevice != null && rgbHostDevice.Sent == 0, "reports=" + backend.FeatureSetLog.Count + " sent=" + rgbHostDevice?.Sent);
		t.Check("b850-pending/close-request-accepted", world.Host.ConflictClose(3, out RgbCloseResultDto _, out string error2) && error2 == null && world.Closer.Calls.SequenceEqual(new int[1] { 3 }));
		world.Conflicts.Processes.Clear();
		world.Run(34000, 500);
		packets = backend.FeatureSetLog;
		int num3 = packets.FindIndex((byte[] x) => x[1] == 72);
		int num4 = packets.FindIndex((byte[] x) =>
		{
			switch (x[1])
			{
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 88:
			case 89:
			case 98:
				return true;
			default:
				return false;
			}
		});
		t.Check("b850-pending/takeover-survives-reown-one-x1-before-control", num3 == 2 && num4 > num3 && Enumerable.Count(packets, (byte[] x) => x[1] == 72) == 1 && rgbHostDevice?.Inner is GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice4 && gigabyteFusion2UsbDevice4.LampArrayOffSent == 1, "x1=" + num3 + " control=" + num4);
		t.Hex("b850-pending/x1-exact-no-lamparray-on", Pad("CC 48 00", 64), At(packets, num3));
		t.Check("b850-pending/full-controller-reset-before-first-physical-output", HostB850ResetPrefix(packets, num3, x1: true) && At(packets, num3 + 14).Length == 64 && At(packets, num3 + 14)[1] == 50 && At(packets, num3 + 14)[2] == 11);
		t.Check("b850-pending/all-three-headers-direct-20-red-grb", new byte[3] { 88, 89, 98 }.All((byte cmd) =>
		{
			byte[][] array = packets.Where((byte[] x) => x[1] == cmd).ToArray();
			return array.Length == 2 && array[0][2] == 0 && array[0][3] == 0 && array[0][4] == 57 && array[1][2] == 57 && array[1][3] == 0 && array[1][4] == 3 && array.All((byte[] x) => Enumerable.Range(0, x[4] / 3).All((int i) => x[5 + i * 3] == 0 && x[6 + i * 3] == byte.MaxValue && x[7 + i * 3] == 0));
		}));
		if (packets.Any((byte[] x) => x[1] == 50 && x[2] == 11) && rgbHostDevice?.Inner is GigabyteFusion2UsbDevice gigabyteFusion2UsbDevice5)
		{
			Fusion2Layout layout = gigabyteFusion2UsbDevice5.Layout;
			if (layout != null && layout.FullMask == 240 && packets.Skip(num3 + 14).Any((byte[] x) => x[1] == 40 && Fusion2ConfigTable.U32(x, 2) == 16) && (from x in packets.Skip(num3 + 14)
				where x[1] == 40
				select x).All((byte[] x) => (Fusion2ConfigTable.U32(x, 2) & 0xFFFFFF0Fu) == 0) && !packets.Any((byte[] x) =>
			{
				byte b = x[1];
				return (b == 52 || b == 71 || b == 94) ? true : false;
			}))
			{
				ok2 = ((world.Host.Status(null).Devices?.Single().State == "owned") ? 1 : 0);
				goto IL_077d;
			}
		}
		ok2 = 0;
		goto IL_077d;
	}

	private static bool HostB850ResetPrefix(List<byte[]> packets, int start, bool x1)
	{
		string[] second = new string[13]
		{
			"CC 20", "CC 21", "CC 22", "CC 23", "CC 24", "CC 25", "CC 26", "CC 27", "CC 90", "CC 91",
			"CC 92", "CC 28 FF 07", "CC 31"
		};
		string[] source = ((!x1) ? Array.Empty<string>() : new string[1] { "CC 48 00" }).Concat(second).ToArray();
		if (start >= 0)
		{
			return source.Select((string head, int i) => RgbTest.ToHex(At(packets, start + i)) == Pad(head, 64)).All((bool result) => result);
		}
		return false;
	}

	private static void PendingReinitEvidence(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		using RgbHostLane lane = new RgbHostLane("pending-reinit", clock, holdGate, threaded: false);
		RgbOutput output = new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = new Rgb8[1]
			{
				new Rgb8(byte.MaxValue, 0, 0)
			},
			Revision = 1L
		};
		RgbReinitReason[] array = new RgbReinitReason[5]
		{
			RgbReinitReason.Takeover,
			RgbReinitReason.Resume,
			RgbReinitReason.ReOwn,
			RgbReinitReason.GameEdge,
			RgbReinitReason.Reenumerated
		};
		string[] array2 = new string[25]
		{
			"Takeover", "Resume,Takeover", "ReOwn,Takeover", "GameEdge,Takeover", "Reenumerated", "Resume,Takeover", "Resume", "ReOwn", "Resume", "Reenumerated",
			"ReOwn,Takeover", "ReOwn", "ReOwn", "ReOwn", "Reenumerated", "GameEdge,Takeover", "Resume", "ReOwn", "GameEdge", "Reenumerated",
			"Reenumerated", "Reenumerated", "Reenumerated", "Reenumerated", "Reenumerated"
		};
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				PendingReinitDevice pendingReinitDevice = new PendingReinitDevice("pending:" + i + ":" + j, holdGate);
				RgbHostDevice rgbHostDevice = new RgbHostDevice(pendingReinitDevice, lane, clock);
				rgbHostDevice.Reinit(array[i]);
				rgbHostDevice.Reinit(array[j]);
				flag &= pendingReinitDevice.Journal.Count == 0;
				rgbHostDevice.ApplyInBurst(output);
				t.Eq("reinit-pending/" + array[i].ToString() + "-then-" + array[j], array2[i * array.Length + j] + ",Apply", string.Join(",", pendingReinitDevice.Journal));
				int count = pendingReinitDevice.Journal.Count;
				rgbHostDevice.ApplyInBurst(output);
				flag2 &= pendingReinitDevice.Journal.Count == count + 1 && pendingReinitDevice.Journal.Last() == "Apply";
			}
		}
		t.Check("reinit-pending/all-pairs-no-driver-call-at-request", flag);
		t.Check("reinit-pending/all-pairs-drained-once", flag2);
		PendingReinitDevice injected = new PendingReinitDevice("pending:injected", holdGate);
		RgbHostDevice injectedHost = new RgbHostDevice(injected, lane, clock);
		injected.OnReinit = (RgbReinitReason _) =>
		{
			injected.OnReinit = null;
			injectedHost.Reinit(RgbReinitReason.Resume);
		};
		injectedHost.Reinit(RgbReinitReason.Takeover);
		injectedHost.ApplyInBurst(output);
		t.Eq("reinit-pending/request-inside-reinit-waits-for-next-apply", "Takeover,Apply", string.Join(",", injected.Journal));
		injectedHost.ApplyInBurst(output);
		t.Eq("reinit-pending/request-inside-reinit-preserved", "Takeover,Apply,Resume,Apply", string.Join(",", injected.Journal));
		string[] array3 = new string[4] { "yield", "removed", "ownership", "lifecycle" };
		foreach (string guard in array3)
		{
			PendingReinitDevice pendingReinitDevice2 = new PendingReinitDevice("pending:guard:" + guard, holdGate);
			RgbHostDevice d = new RgbHostDevice(pendingReinitDevice2, lane, clock);
			pendingReinitDevice2.OnBegin = () =>
			{
				if (guard == "yield")
				{
					d.Yielded = true;
				}
				else if (guard == "removed")
				{
					d.Removed = true;
				}
				else if (guard == "ownership")
				{
					d.OwnershipHold = "ownership_unknown";
				}
				else
				{
					d.LifecycleOutputAllowed = (RgbOutput _) => false;
				}
			};
			d.Reinit(RgbReinitReason.Takeover);
			d.ApplyInBurst(output);
			t.Check("reinit-pending/begin-then-" + guard + "-keeps-request", pendingReinitDevice2.Journal.Count == 0 && pendingReinitDevice2.Ends == 1);
			pendingReinitDevice2.OnBegin = null;
			d.Yielded = false;
			d.Removed = false;
			d.OwnershipHold = null;
			d.LifecycleOutputAllowed = null;
			d.ApplyInBurst(output);
			t.Eq("reinit-pending/" + guard + "-cleared-takeover-positive", "Takeover,Apply", string.Join(",", pendingReinitDevice2.Journal));
		}
		array3 = new string[4] { "yield", "removed", "ownership", "lifecycle" };
		foreach (string guard2 in array3)
		{
			PendingReinitDevice pendingReinitDevice3 = new PendingReinitDevice("pending:reinit-guard:" + guard2, holdGate);
			RgbHostDevice d2 = new RgbHostDevice(pendingReinitDevice3, lane, clock);
			pendingReinitDevice3.OnReinit = (RgbReinitReason _) =>
			{
				if (guard2 == "yield")
				{
					d2.Yielded = true;
				}
				else if (guard2 == "removed")
				{
					d2.Removed = true;
				}
				else if (guard2 == "ownership")
				{
					d2.OwnershipHold = "ownership_unknown";
				}
				else
				{
					d2.LifecycleOutputAllowed = (RgbOutput rgbOutput) => false;
				}
			};
			d2.Reinit(RgbReinitReason.Takeover);
			d2.ApplyInBurst(output);
			t.Check("reinit-pending/reinit-then-" + guard2 + "-blocks-output", pendingReinitDevice3.Journal.SequenceEqual(new string[1] { "Takeover" }) && pendingReinitDevice3.Ends == 1 && d2.Sent == 0);
			pendingReinitDevice3.OnReinit = null;
			d2.Yielded = false;
			d2.Removed = false;
			d2.OwnershipHold = null;
			d2.LifecycleOutputAllowed = null;
			d2.ApplyInBurst(output);
			t.Eq("reinit-pending/reinit-" + guard2 + "-cleared-output-positive", "Takeover,Apply", string.Join(",", pendingReinitDevice3.Journal));
		}
		RgbDriverContext ctx = new RgbDriverContext
		{
			Clock = clock,
			Host = RgbHostKind.Helper,
			Hold = holdGate
		};
		RgbReinitReason[][] array4 = new RgbReinitReason[2][]
		{
			new RgbReinitReason[2]
			{
				RgbReinitReason.Takeover,
				RgbReinitReason.ReOwn
			},
			new RgbReinitReason[2]
			{
				RgbReinitReason.Reenumerated,
				RgbReinitReason.ReOwn
			}
		};
		foreach (RgbReinitReason[] array5 in array4)
		{
			int free = 0;
			LianLiBusyDevice lianLiBusyDevice = new LianLiBusyDevice("lianli:pending:" + array5[0], ctx, () =>
			{
				free++;
			}, "fixture-owned");
			RgbHostDevice rgbHostDevice2 = new RgbHostDevice(lianLiBusyDevice, lane, clock);
			rgbHostDevice2.Reinit(array5[0]);
			rgbHostDevice2.Reinit(array5[1]);
			t.Check("reinit-pending/lianli-" + array5[0].ToString() + "-request-no-callback", free == 0 && lianLiBusyDevice.Freed == 0);
			rgbHostDevice2.ApplyInBurst(output);
			rgbHostDevice2.ApplyInBurst(output);
			t.Check("reinit-pending/lianli-" + array5[0].ToString() + "-and-reown-one-callback", free == 1 && lianLiBusyDevice.Freed == 1);
		}
	}

	private void GeilDdr5DoesNotOpenSmbus(RgbTest t)
	{
		t.Check("geil-ddr5/brand-and-field-alias-same-class", RgbHost.ClassifyRam(Inventory("GeIL", "GeIL", 34)) == "geil_ddr5" && RgbHost.ClassifyRam(Inventory("Golden Empire", "Golden Empire", 34)) == "geil_ddr5" && RgbHost.ClassifyRam(Inventory("GeIL", " Golden Empire ", 34)) == "geil_ddr5");
		t.Check("geil-ddr5/alias-does-not-upgrade-other-generations-or-mixed-vendors", RgbHost.ClassifyRam(Inventory("Golden Empire", "Golden Empire", 26)) == "geil_other" && RgbHost.ClassifyRam(Inventory("Golden Empire", "Unrelated Vendor", 34)) == "geil_other");
		t.Check("geil-ddr5/alias-rejects-prefix-and-suffix", RgbHost.ClassifyRam(Inventory("Not Golden Empire", "Not Golden Empire", 34)) == "none" && RgbHost.ClassifyRam(Inventory("Golden Empire Clone", "Golden Empire Clone", 34)) == "none");
		int opens = 0;
		World w = new World
		{
			Smbios = Inventory("Golden Empire", "Golden Empire", 34),
			SmbusBackend = (SmbusDimmGen _) =>
			{
				opens++;
				return (ISmbusBackend?)null;
			}
		};
		w.Store.State = new RgbStoredState(Scene("breath", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: true);
		w.Start();
		w.Lease();
		w.Run(60000, 250);
		w.Host.Rescan(out string error);
		w.Run(1000, 250);
		t.Check("geil-ddr5/consent-and-rescan-no-smbus", opens == 0 && w.Host.RamPregate == "unsupported");
		RgbStatusDto rgbStatusDto = w.Host.Status(null);
		int ok;
		if (rgbStatusDto.Ram?.Smbios == "geil_ddr5" && RgbRamClass.Display("geil_ddr5") == "GeIL" && !RgbRamClass.Supported("geil_ddr5"))
		{
			RgbGroupDto rgbGroupDto = Group(rgbStatusDto, "ram");
			ok = ((rgbGroupDto != null && rgbGroupDto.State == "unsupported") ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("geil-ddr5/recognized-but-not-write-enabled", (byte)ok != 0);
		RgbRamDto ram = rgbStatusDto.Ram;
		int ok2;
		if (ram != null && ram.Sticks == 0)
		{
			RgbGroupDto rgbGroupDto = Group(rgbStatusDto, "ram");
			if (rgbGroupDto != null && rgbGroupDto.Count == 2 && !RgbRamClass.DiagnosticOnly("geil_ddr5"))
			{
				ok2 = ((!RgbFamilyRegistry.Smbus.Any((ISmbusFamily f) => f.PreGate(w.Host.Facts, out string _))) ? 1 : 0);
				goto IL_0310;
			}
		}
		ok2 = 0;
		goto IL_0310;
		IL_0310:
		t.Check("geil-ddr5/field-alias-keeps-two-modules-without-controller-admission", (byte)ok2 != 0);
		t.Check("geil-ddr5/actionable-gate-log", RgbSelftestRunner.Capture.Lines.Any((string s) => s.Contains("ram assessment=unsupported") && s.Contains("detail=geil_controller_unverified")));
		int num = RgbSelftestRunner.Capture.Count("geil_controller_unverified");
		for (int num2 = 0; num2 < 10; num2++)
		{
			w.C.Advance(10000L);
			w.Lease();
			w.Host.Rescan(out error);
			w.Pump();
		}
		t.Check("geil-ddr5/rescan-no-diagnostic-spam", opens == 0 && RgbSelftestRunner.Capture.Count("geil_controller_unverified") == num);
		string text = RgbHost.RamDimmsLine(SimSmbios.Build("Gigabyte", "B760 DS3H", (from i in Enumerable.Range(0, 100)
			select new SmbiosMemory("A" + i, "GeIL\r\nInjected", new string('X', 1000), 34, 9)).ToArray()));
		t.Check("diagnostics/ram-inventory-bounded-single-line", text.Length < 1200 && !text.Contains('\n') && !text.Contains('\r') && text.Contains("count=100"));
		w.Host.Stop();
		static SmbiosInfo Inventory(string first, string second, byte type = 34)
		{
			return SimSmbios.Build("ASUSTeK COMPUTER INC.", "OTHER-UNVERIFIED-BOARD", new SmbiosMemory("Controller0-DIMM0", first, "CL40-40-40 D5-4800", type, 9), new SmbiosMemory("Controller1-DIMM0", second, "CL40-40-40 D5-4800", type, 9));
		}
	}

	private void GeilCandidateConsentAndControl(RgbTest t)
	{
		World world = Make(out var bus, out var _);
		world.Start();
		world.Lease();
		world.Run(30000, 250);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		int ok;
		RgbRamDto ram;
		if (bus.CallCount == 0)
		{
			ram = rgbStatusDto.Ram;
			if (ram != null && !ram.Consent && ram.Smbios == "geil_aura_sdk_ddr5" && ram.Sticks == 0 && !RgbRamClass.Supported("geil_aura_sdk_ddr5"))
			{
				ok = ((!RgbRamClass.Supported("geil_ddr5")) ? 1 : 0);
				goto IL_0096;
			}
		}
		ok = 0;
		goto IL_0096;
		IL_0096:
		t.Check("geil-candidate/exact-field-unsupported-without-preconsent-io", (byte)ok != 0);
		t.Check("geil-candidate/explicit-consent-accepted", world.Host.RamConsent(1, out RgbStatusDto status, out string error) && error == null);
		world.Run(7000, 250);
		ram = world.Host.Status(null).Ram;
		t.Check("geil-candidate/direct-is-default-without-raw-fallback", ram != null && ram.Route == "direct" && ram.RouteReady && world.Host.Status(null).Transports?.Smbus == "unsupported" && bus.CallCount == 0);
		world.Host.SelectRamRoute(1, out status, out string error2);
		world.Run(1500, 100);
		RgbStatusDto rgbStatusDto2 = world.Host.Status(null);
		int ok2;
		if (rgbStatusDto2.Transports?.Smbus == "unsupported")
		{
			ram = rgbStatusDto2.Ram;
			ok2 = ((ram != null && ram.Smbios == "geil_aura_sdk_ddr5" && ram.Consent && ram.Sticks == 0 && !ram.AuraAvailable && ram.Route == "direct") ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("geil-candidate/retired-sdk-not-advertised-to-app", (byte)ok2 != 0);
		t.Check("geil-candidate/helper-never-opens-or-probes-sdk-dimms", bus.CallCount == 0 && world.Host.Engine.Devices.All((RgbHostDevice d) => d.Family != RgbFamily.EneDram));
		string[] array = new string[3] { "#ff0000", "#00ff00", "#0000ff" };
		foreach (string text in array)
		{
			world.Host.Apply(Scene("static", text, 100, 50, null, 0L), out status, out error2);
			world.Run(1500, 100);
			t.Check("geil-candidate/scene-" + text.Substring(1) + "-does-not-enter-direct-driver", bus.CallCount == 0);
		}
		t.Check("geil-candidate/lighting-service-has-no-retired-sdk-dependency", world.Host.ConflictClose(1, out RgbCloseResultDto result, out string error3) && error3 == null);
		world.Run(11000, 250);
		world.Host.RamConsent(0, out status, out error2);
		world.Pump();
		t.Check("geil-candidate/withdrawal-removes-sdk-route-permission", world.Host.Status(null).Transports?.Smbus == "no_consent" && bus.CallCount == 0);
		t.Check("geil-candidate/withdrawal-restores-normal-asus-close", world.Host.ConflictClose(1, out result, out string error4) && error4 == null && world.Closer.Calls.SequenceEqual(new int[2] { 1, 1 }) && bus.CallCount == 0);
		world.Host.Stop();
		(string, int, bool)[] array2 = new (string, int, bool)[3]
		{
			("absent", 0, false),
			("one", 1, false),
			("unknown", 2, true)
		};
		for (int num = 0; num < array2.Length; num++)
		{
			(string, int, bool) tuple = array2[num];
			World world2 = Make(out var bus2, out var _, tuple.Item2, tuple.Item3);
			world2.Start();
			world2.Lease();
			world2.Host.RamConsent(1, out status, out error2);
			world2.Run(7000, 250);
			t.Check("geil-candidate/" + tuple.Item1 + "-no-silent-direct-fallback", bus2.CallCount == 0 && world2.Host.Engine.Devices.All((RgbHostDevice d) => d.Family != RgbFamily.EneDram));
			world2.Run(6000, 250);
			t.Check("geil-candidate/" + tuple.Item1 + "-no-automatic-probe-loop", bus2.CallCount == 0);
			world2.Host.Stop();
		}
		static World Make(out SimSmbusBackend reference2, out byte[][] reference, int populated = 2, bool unknown = false)
		{
			World world3 = new World
			{
				Smbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "PRIME H610M-A WIFI", new SmbiosMemory("Controller0-DIMM0", "Golden Empire", "CL40-40-40 D5-4800", 34, 9), new SmbiosMemory("Controller1-DIMM0", "Golden Empire", "CL40-40-40 D5-4800", 34, 9))
			};
			SimSmbusBackend backend = new SimSmbusBackend(world3.T, isPiix4: false, SmbusDimmGen.Ddr5);
			reference = new byte[populated][];
			for (int i = 0; i < populated; i++)
			{
				reference[i] = AddEne(backend, (byte)((i == 0) ? 112 : 115));
				if (unknown)
				{
					reference[i][4096] = 63;
				}
			}
			world3.SmbusBackend = (SmbusDimmGen _) => backend;
			world3.SmbusMutex = () => new FakeSmbusMutex(world3.T);
			world3.SmbusTimer = () => new FakeTimerScope(world3.T);
			world3.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			reference2 = backend;
			return world3;
		}
	}

	private void KingmaxDoesNotOpenSmbus(RgbTest t)
	{
		t.Check("kingmax/manufacturer-aliases", DramIdentity.IsKingmaxManufacturer("KINGMAX") && DramIdentity.IsKingmaxManufacturer("Kingmax Semiconductor") && DramIdentity.IsKingmaxManufacturer("Kingmax Semiconductor Inc.") && !DramIdentity.IsKingmaxManufacturer("Kingston") && !DramIdentity.IsKingmaxManufacturer("Not Kingmax Semiconductor"));
		int opens = 0;
		World world = new World();
		world.Smbios = SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE", new SmbiosMemory("DIMM 1", "Kingmax Semiconductor", "UNKNOWN-SKU", 34, 9));
		world.SmbusBackend = (SmbusDimmGen _) =>
		{
			opens++;
			return (ISmbusBackend?)null;
		};
		World world2 = world;
		world2.Store.State = new RgbStoredState(Scene("breath", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: true);
		world2.Start();
		world2.Lease();
		world2.Run(60000, 250);
		RgbStatusDto rgbStatusDto = world2.Host.Status(null);
		int ok;
		if (opens == 0 && world2.Host.RamPregate == "unsupported" && rgbStatusDto.Ram?.Smbios == "kingmax_ddr5")
		{
			RgbGroupDto rgbGroupDto = Group(rgbStatusDto, "ram");
			if (rgbGroupDto != null && rgbGroupDto.State == "unsupported" && RgbRamClass.Display("kingmax_ddr5") == "KINGMAX")
			{
				ok = ((!RgbRamClass.Supported("kingmax_ddr5")) ? 1 : 0);
				goto IL_019d;
			}
		}
		ok = 0;
		goto IL_019d;
		IL_019d:
		t.Check("kingmax/visible-unsupported-zero-smbus", (byte)ok != 0);
		int num = RgbSelftestRunner.Capture.Count("kingmax_controller_unverified");
		for (int num2 = 0; num2 < 10; num2++)
		{
			world2.C.Advance(10000L);
			world2.Lease();
			world2.Host.Rescan(out string _);
			world2.Pump();
		}
		t.Check("kingmax/rescans-no-probe-or-log-spam", opens == 0 && num == 1 && RgbSelftestRunner.Capture.Count("kingmax_controller_unverified") == num);
		t.Check("kingmax/does-not-match-kingston", RgbHost.ClassifyRam(SimSmbios.Build("Gigabyte", "B850M FORCE", new SmbiosMemory("A1", "Kingston", "KVR56", 34, 9))) != "kingmax_ddr5");
		world2.Host.Stop();
	}

	private static RgbStoredState KingmaxState(bool consent = true, bool confirmed = true, bool tripped = false)
	{
		RgbStoredState rgbStoredState = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, consent, tripped);
		typeof(RgbStoredState).GetProperty("KingmaxControlConsent")?.SetValue(rgbStoredState, confirmed);
		return rgbStoredState;
	}

	private static bool KingmaxConfirmed(RgbStoredState state)
	{
		object obj = typeof(RgbStoredState).GetProperty("KingmaxControlConsent")?.GetValue(state);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	private static World KingmaxWorld(out SimSmbusBackend backend, out byte[] memory, out List<SmbusDimmGen> opens)
	{
		World world = new World
		{
			Smbios = RamIdentityDiagnosticSuite.Kingmax()
		};
		SimSmbusBackend bus = new SimSmbusBackend(world.T, isPiix4: true, SmbusDimmGen.Ddr5)
		{
			Port = 2
		};
		memory = AddEne(bus, 113);
		Convert.FromHexString("0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00").CopyTo(memory, 7168);
		Convert.FromHexString("E709F608DFFA").CopyTo(memory, 4133);
		Convert.FromHexString("08DFFA803E88").CopyTo(memory, 4144);
		List<SmbusDimmGen> built = new List<SmbusDimmGen>();
		world.SmbusBackend = (SmbusDimmGen generation) =>
		{
			built.Add(generation);
			return bus;
		};
		world.SmbusMutex = () => new FakeSmbusMutex(world.T);
		world.SmbusTimer = () => new FakeTimerScope(world.T);
		backend = bus;
		opens = built;
		return world;
	}

	private void KingmaxArchonConsentAndControl(RgbTest t)
	{
		World world = KingmaxWorld(out SimSmbusBackend backend, out byte[] memory, out List<SmbusDimmGen> opens);
		world.Store.State = KingmaxState(consent: true, confirmed: false);
		world.Start();
		world.Lease();
		world.Run(60000, 250);
		int ok;
		if (opens.Count == 0 && backend.CallCount == 0)
		{
			RgbRamDto? ram = world.Host.Status(null).Ram;
			if (ram != null && !ram.Consent && world.Host.Engine.Devices.Count == 0)
			{
				ok = ((!KingmaxConfirmed(world.Store.State)) ? 1 : 0);
				goto IL_00b0;
			}
		}
		ok = 0;
		goto IL_00b0;
		IL_00b0:
		t.Check("kingmax-control/old-diagnostic-consent-never-enables-new-control", (byte)ok != 0);
		string error;
		for (int i = 0; i < 3; i++)
		{
			world.C.Advance(10000L);
			world.Lease();
			world.Host.Rescan(out error);
			world.Pump();
		}
		t.Check("kingmax-control/legacy-rescan-still-zero-smbus", opens.Count == 0 && backend.CallCount == 0);
		t.Check("kingmax-control/fresh-consent-operation-accepted", world.Host.RamConsent(1, out RgbStatusDto status, out string error2) && error2 == null);
		world.Run(5000, 250);
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		int ok2;
		if (opens.Count == 1 && opens[0] == SmbusDimmGen.Ddr5)
		{
			RgbRamDto ram2 = rgbStatusDto.Ram;
			if (ram2 != null && ram2.Consent && ram2.Smbios == "kingmax_archon_ddr5" && ram2.Sticks == 1 && world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Id == "ram:e71" && d.Family == RgbFamily.EneDram))
			{
				ok2 = (KingmaxConfirmed(world.Store.State) ? 1 : 0);
				goto IL_0203;
			}
		}
		ok2 = 0;
		goto IL_0203;
		IL_0203:
		t.Check("kingmax-control/explicit-consent-opens-and-promotes-captured-gen2", (byte)ok2 != 0);
		t.Check("kingmax-control/host-static-red-full-eight-leds", Enumerable.Range(0, 8).All((int num2) => memory[33024 + 3 * num2] == byte.MaxValue && memory[33025 + 3 * num2] == 0 && memory[33026 + 3 * num2] == 0));
		(string, string, byte[])[] array = new (string, string, byte[])[2]
		{
			("green", "#00ff00", new byte[3] { 0, 0, 255 }),
			("blue", "#0000ff", new byte[3] { 0, 255, 0 })
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string Row, string Hex, byte[] Wire) entry = array[num];
			world.Host.Apply(Scene("static", entry.Hex, 100, 50, null, 0L), out status, out error);
			world.Run(1000, 100);
			t.Check("kingmax-control/host-static-" + entry.Row, Enumerable.Range(0, 8).All((int num2) => memory.AsSpan(33024 + 3 * num2, 3).SequenceEqual(entry.Wire)));
		}
		RgbSceneDto rgbSceneDto = Scene("static", "#0000ff", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		world.Lease();
		world.Host.Apply(rgbSceneDto, out status, out error);
		world.Run(5000, 100);
		t.Check("kingmax-control/host-off-clears-eight-leds", Enumerable.Range(0, 24).All((int num2) => memory[33024 + num2] == 0), Convert.ToHexString(memory.AsSpan(33024, 24)));
		t.Check("kingmax-control/captured-profile-logged-and-gigabyte-addresses-bounded", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("kingmax_archon_ddr5_auda8_exact")) && backend.Log.All(((byte Addr, SmbusOp Op) x) =>
		{
			var (b, _) = x;
			return b >= 112 && b <= 119 && x.Addr != 116 && (x.Addr != 119 || !x.Op.Write);
		}) && backend.Port == 2 && !world.T.LogInsideHold());
		world.Host.RamConsent(0, out status, out error);
		world.Pump();
		int callCount = backend.CallCount;
		world.Run(5000, 250);
		RgbRamDto? ram3 = world.Host.Status(null).Ram;
		t.Check("kingmax-control/withdrawal-removes-controller-and-stops-io", ram3 != null && !ram3.Consent && world.Host.Engine.Devices.All((RgbHostDevice d) => d.Family != RgbFamily.EneDram) && backend.CallCount == callCount);
		world.Host.Stop();
		World world2 = KingmaxWorld(out SimSmbusBackend _, out byte[] memory2, out List<SmbusDimmGen> opens2);
		world2.Store.State = KingmaxState();
		world2.Start();
		world2.Lease();
		world2.Run(25000, 250);
		t.Check("kingmax-control/persisted-confirmation-restores-control", opens2.Count == 1 && world2.Host.Engine.Devices.Any((RgbHostDevice d) => d.Id == "ram:e71") && (world2.Host.Status(null).Ram?.Consent ?? false));
		world2.Host.Stop();
		string[] array2 = new string[5] { "withdrawn", "tripped", "hold", "game", "gcc" };
		foreach (string text in array2)
		{
			World world3 = KingmaxWorld(out SimSmbusBackend backend3, out memory2, out List<SmbusDimmGen> opens3);
			world3.Store.State = KingmaxState(text != "withdrawn", confirmed: true, text == "tripped");
			if ((text == "hold" || text == "game") ? true : false)
			{
				world3.Store.State = world3.Store.State with
				{
					Scene = Scene("breath", "#ff0000", 100, 50, null, 0L)
				};
			}
			if (text == "gcc")
			{
				world3.Conflicts.Processes.Add("GCC");
			}
			world3.Start();
			world3.Run(25000, 250, text != "hold", text == "game");
			if ((text == "hold" || text == "game") ? true : false)
			{
				t.Check("kingmax-control/" + text + "-preserves-allowed-discovery", opens3.Count == 1 && world3.Host.Engine.Devices.Any((RgbHostDevice d) => d.Id == "ram:e71"));
				int callCount2 = backend3.CallCount;
				world3.Run(5000, 250, text != "hold", text == "game");
				t.Check("kingmax-control/" + text + "-no-ongoing-animation-io", callCount2 == backend3.CallCount);
			}
			else
			{
				t.Check("kingmax-control/" + text + "-blocks-discovery-and-control", opens3.Count == 0 && backend3.CallCount == 0 && world3.Host.Engine.Devices.Count == 0);
			}
			if ((text == "withdrawn" || text == "tripped") ? true : false)
			{
				world3.Host.RamConsent(1, out status, out error);
			}
			if (text == "gcc")
			{
				world3.Conflicts.Processes.Clear();
			}
			int callCount3 = backend3.CallCount;
			world3.Lease();
			world3.Run(35000, 250);
			t.Check("kingmax-control/" + text + "-released-positive-control", opens3.Count == 1 && world3.Host.Engine.Devices.Any((RgbHostDevice d) => d.Id == "ram:e71"));
			if ((text == "hold" || text == "game") ? true : false)
			{
				t.Check("kingmax-control/" + text + "-released-animation-io-positive", backend3.CallCount > callCount3);
			}
			world3.Host.Stop();
		}
		(string, SmbiosMemory[])[] array3 = new (string, SmbiosMemory[])[7]
		{
			("wrong-part", new SmbiosMemory[1]
			{
				new SmbiosMemory("A2", "Kingmax", "OTHER", 34, 9)
			}),
			("wrong-vendor", new SmbiosMemory[1]
			{
				new SmbiosMemory("A2", "Kingston", "HZH2MH4-S28", 34, 9)
			}),
			("conflicting-gskill", new SmbiosMemory[1]
			{
				new SmbiosMemory("A2", "G.Skill", "HZH2MH4-S28", 34, 9)
			}),
			("ddr4", new SmbiosMemory[1]
			{
				new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 26, 9)
			}),
			("wrong-form", new SmbiosMemory[1]
			{
				new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34, 13)
			}),
			("mixed-brands", new SmbiosMemory[2]
			{
				new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34, 9),
				new SmbiosMemory("B2", "G.Skill", "F5-6000J3038F16G", 34, 9)
			}),
			("five-modules", Enumerable.Repeat(new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34, 9), 5).ToArray())
		};
		for (int num = 0; num < array3.Length; num++)
		{
			(string, SmbiosMemory[]) tuple = array3[num];
			World world4 = KingmaxWorld(out SimSmbusBackend backend4, out memory2, out List<SmbusDimmGen> opens4);
			world4.Smbios = SimSmbios.Build("Gigabyte", "B850M FORCE", tuple.Item2);
			world4.Store.State = KingmaxState();
			world4.Start();
			world4.Lease();
			world4.Host.RamConsent(1, out status, out error);
			world4.Run(60000, 250);
			t.Check("kingmax-control/population-refused-no-backend-open-" + tuple.Item1, opens4.Count == 0 && backend4.CallCount == 0 && world4.Host.Engine.Devices.Count == 0);
			world4.Host.Stop();
		}
		World world5 = KingmaxWorld(out SimSmbusBackend backend5, out memory2, out List<SmbusDimmGen> opens5);
		world5.Smbios = SimSmbios.Build("Gigabyte", "B850M FORCE", new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34, 9), new SmbiosMemory("B2", "Corsair", "CMH32GX5M2B6000C30", 34, 9));
		world5.Store.State = KingmaxState();
		world5.Start();
		world5.Lease();
		world5.Host.RamConsent(1, out status, out error);
		world5.Run(5000, 250);
		t.Check("kingmax-control/mixed-corsair-preserves-corsair-gate-without-ene-probe", new CorsairDramFamily().PreGate(new RgbPlatformFacts(world5.Smbios), out error) && !new EneDramFamily().PreGate(new RgbPlatformFacts(world5.Smbios), out error) && world5.Host.RamPregate == "ok" && backend5.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr < 112 || x.Addr > 119) && !world5.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.EneDram), "opens=" + opens5.Count + " addr=" + string.Join(",", backend5.Log.Select(((byte Addr, SmbusOp Op) x) => x.Addr.ToString("X2")).Distinct()) + " " + Describe(world5.Host.Status(null)) + " gate=" + world5.Host.RamPregate);
		world5.Host.Stop();
	}

	private static SmbiosInfo AdataDiagnosticPopulation()
	{
		return SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B850M FORCE", new SmbiosMemory("A2", "ADATA", "AX5U5200C3816G-DCLAR", 34, 9));
	}

	private void AdataIdentityDiagnostic(RgbTest t)
	{
		World world = new World
		{
			Smbios = AdataDiagnosticPopulation()
		};
		SimSmbusBackend bus = new SimSmbusBackend(world.T, isPiix4: true, SmbusDimmGen.Ddr5)
		{
			Port = 2
		};
		FakeSmbusMutex mx = new FakeSmbusMutex(world.T);
		SimSmbusDevice simSmbusDevice = bus.AddDevice(113);
		for (int i = 0; i < 16; i++)
		{
			simSmbusDevice.Regs[160 + i] = (byte)i;
		}
		int opens = 0;
		world.SmbusBackend = (SmbusDimmGen _) =>
		{
			opens++;
			return bus;
		};
		world.SmbusMutex = () => mx;
		world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world.Conflicts.Processes.Add("GCC");
		world.Start();
		world.Lease();
		world.Run(25000, 250);
		t.Check("adata-diag/no-consent-no-open", opens == 0 && bus.CallCount == 0);
		world.Host.RamConsent(1, out RgbStatusDto status, out string error);
		world.Pump();
		t.Check("adata-diag/gcc-blocks-probe", opens == 0 && bus.CallCount == 0);
		world.Conflicts.Processes.Clear();
		world.Run(35000, 250);
		t.Check("adata-diag/one-open-bounded-reads", opens == 1 && bus.CallCount == 390 && bus.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr != 116 && (!x.Op.Write || (x.Addr == 113 && x.Op.Command == 0))) && Enumerable.Count(bus.Log, ((byte Addr, SmbusOp Op) x) => x.Op.Write) == 184);
		t.Check("adata-diag/amd-mux-restored", bus.Port == 2 && bus.PortCalls > 0 && mx.AcquireCalls == mx.ReleaseCalls && !mx.Held);
		int ok;
		if (world.Host.Engine.Devices.Count == 0)
		{
			RgbGroupDto rgbGroupDto = Group(world.Host.Status(null), "ram");
			if (rgbGroupDto != null && rgbGroupDto.State == "unsupported" && world.Host.RamSmbiosClass == "adata_lancer_ddr5")
			{
				ok = ((world.Host.Discovery.Smbus == null) ? 1 : 0);
				goto IL_02f4;
			}
		}
		ok = 0;
		goto IL_02f4;
		IL_02f4:
		t.Check("adata-diag/no-driver-or-control", (byte)ok != 0);
		t.Eq("adata-diag/summary-once", 1, RgbSelftestRunner.Capture.Count("ram identity diagnostic model="));
		t.Eq("adata-diag/signature-in-summary", 1, RgbSelftestRunner.Capture.Count("71=ene-signature"));
		for (int num = 0; num < 10; num++)
		{
			world.C.Advance(10000L);
			world.Lease();
			world.Host.Rescan(out error);
			world.Pump();
		}
		world.Host.RamConsent(0, out status, out error);
		world.Pump();
		world.Host.RamConsent(1, out status, out error);
		world.Pump();
		t.Check("adata-diag/rescan-toggle-no-repeat", opens == 1 && bus.CallCount == 390 && RgbSelftestRunner.Capture.Count("ram identity diagnostic model=") == 1);
		world.Host.Stop();
		World world2 = new World
		{
			Smbios = AdataDiagnosticPopulation()
		};
		int fails = 0;
		world2.SmbusBackend = (SmbusDimmGen _) =>
		{
			fails++;
			return (ISmbusBackend?)null;
		};
		world2.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: true);
		world2.Start();
		world2.Lease();
		world2.Run(25000, 250, lease: true, game: true);
		t.Eq("adata-diag/game-no-open", 0, fails);
		world2.Lease();
		world2.Pump();
		world2.C.Advance(10000L);
		world2.Lease();
		world2.Host.Rescan(out error);
		world2.Pump();
		t.Eq("adata-diag/idle-open-attempt", 1, fails);
		world2.Host.RamConsent(0, out status, out error);
		world2.Pump();
		world2.Host.RamConsent(1, out status, out error);
		world2.Pump();
		t.Check("adata-diag/open-failure-once", fails == 1 && RgbSelftestRunner.Capture.Count("ram identity diagnostic open_failed") == 1);
		world2.Host.Stop();
	}

	private void SmbusSessionLatches(RgbTest t)
	{
		int fails = 0;
		World world = RamWorld(stick: false, out SimSmbusBackend smbus, out List<long> idWrites);
		world.SmbusBackend = (SmbusDimmGen _) =>
		{
			fails++;
			return (ISmbusBackend?)null;
		};
		world.Start();
		world.Lease();
		world.Run(20500, 250);
		t.Check("smbus-latch/open-failed-once", fails == 1 && world.Host.Status(null).Transports?.Smbus == "unavailable", "fails " + fails + " " + world.Host.Status(null).Transports?.Smbus);
		world.Host.RamConsent(0, out RgbStatusDto status, out string error);
		world.Run(500, 250);
		world.Host.RamConsent(1, out status, out error);
		world.Run(2000, 250);
		t.Check("smbus-latch/consent-toggle-no-reopen-after-failure", fails == 1, "fails " + fails);
		int opens = 0;
		World world2 = RamWorld(stick: true, out SimSmbusBackend gs, out List<long> idWrites2);
		world2.SmbusBackend = (SmbusDimmGen _) =>
		{
			opens++;
			return gs;
		};
		world2.Start();
		world2.Lease();
		string text = world2.Host.Status(null).Transports?.Smbus;
		world2.Run(20500, 250);
		int num = Enumerable.Count(world2.Host.Engine.Devices, (RgbHostDevice d) => d.Family == RgbFamily.CorsairDram);
		t.Check("smbus-latch/pending-then-found", text == "pending" && num == 1 && opens == 1, "pending " + text + " ram " + num);
		int count = idWrites2.Count;
		world2.C.Advance(10000L);
		world2.Lease();
		world2.Host.Rescan(out error);
		world2.Run(2000, 250);
		t.Check("smbus-latch/rescan-bound-dimm-no-reidentify", Enumerable.Count(world2.Host.Engine.Devices, (RgbHostDevice d) => d.Family == RgbFamily.CorsairDram) == 1 && idWrites2.Count == count, "ids " + (idWrites2.Count - count));
		world2.Host.RamConsent(1, out status, out error);
		world2.Run(1000, 250);
		t.Check("smbus-latch/same-consent-no-op", opens == 1 && idWrites2.Count == count);
		for (int num2 = 0; num2 < 5; num2++)
		{
			world2.Host.RamConsent(0, out status, out error);
			world2.Run(500, 250);
			world2.Host.RamConsent(1, out status, out error);
			world2.Run(1500, 250);
		}
		t.Check("smbus-latch/consent-toggles-capped", opens <= 4 && opens >= 2, "opens " + opens);
		World world3 = RamWorld(stick: false, out smbus, out idWrites);
		world3.Start();
		world3.Lease();
		world3.Run(22000, 250);
		RgbStatusDto rgbStatusDto = world3.Host.Status(null);
		t.Check("smbus-latch/complete-pass-no-module-unsupported", rgbStatusDto.Transports?.Smbus == "ok" && Group(rgbStatusDto, "ram")?.State == "unsupported", rgbStatusDto.Transports?.Smbus + " " + Groups(rgbStatusDto));
	}

	private void HidLostRevive(RgbTest t)
	{
		World world = new World();
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out error);
		world.Pump();
		RgbHostDevice rgbHostDevice = world.Dev("aura:1aa6:0");
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: false);
		world.Run(2500, 250);
		t.Check("revive/static-removal-is-lost", rgbHostDevice != null && rgbHostDevice.Inner.Port.Health == DeviceHealthState.Lost, rgbHostDevice?.Inner.Port.Health.ToString() ?? "none");
		int openCount = world.Hid.OpenCount;
		world.Arrival.Fire(world.AuraCands[0].Path, arrived: true);
		world.Run(2500, 250);
		RgbHostDevice rgbHostDevice2 = world.Dev("aura:1aa6:0");
		t.Check("revive/static-replug-new-port", world.Hid.OpenCount == openCount + 1 && rgbHostDevice2 != null && rgbHostDevice2 != rgbHostDevice && rgbHostDevice2.Inner.Port.Health == DeviceHealthState.Active, "opens " + (world.Hid.OpenCount - openCount));
		int count = simHidBackend.OutputLog.Count;
		world.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world.Pump();
		t.Check("revive/static-replug-writes", simHidBackend.OutputLog.Count > count);
		World world2 = new World();
		world2.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world2.Start();
		world2.Lease();
		world2.Host.Rescan(out error);
		world2.Pump();
		world2.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out status, out error);
		world2.Pump();
		int openCount2 = world2.Hid.OpenCount;
		RgbHostDevice rgbHostDevice3 = world2.Dev("aura:1aa6:0");
		world2.Arrival.Fire(world2.AuraCands[0].Path, arrived: true);
		world2.Run(2500, 250);
		RgbHostDevice rgbHostDevice4 = world2.Dev("aura:1aa6:0");
		t.Check("revive/missed-removal-reidentifies-once", world2.Hid.OpenCount == openCount2 + 1 && rgbHostDevice4 != null && rgbHostDevice4 != rgbHostDevice3 && rgbHostDevice4.Inner.Port.Health == DeviceHealthState.Active, "opens " + (world2.Hid.OpenCount - openCount2));
		World world3 = new World();
		world3.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world3.Start();
		world3.Lease();
		world3.Host.Rescan(out error);
		world3.Pump();
		world3.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out status, out error);
		world3.Pump();
		world3.C.Advance(16000L);
		world3.Pump();
		int openCount3 = world3.Hid.OpenCount;
		world3.Arrival.Fire(world3.AuraCands[0].Path, arrived: true);
		world3.Run(3000, 250, lease: false);
		t.Check("revive/no-lease-arrival-no-io", world3.Hid.OpenCount == openCount3, "opens " + (world3.Hid.OpenCount - openCount3));
		world3.Lease();
		world3.Run(2500, 250);
		int ok;
		if (world3.Hid.OpenCount == openCount3 + 1)
		{
			RgbHostDevice? rgbHostDevice5 = world3.Dev("aura:1aa6:0");
			ok = ((rgbHostDevice5 != null && rgbHostDevice5.Inner.Port.Health == DeviceHealthState.Active) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("revive/no-lease-arrival-revives-after-lease", (byte)ok != 0, "opens " + (world3.Hid.OpenCount - openCount3));
	}

	private static void LianLiDiscovery(RgbTest t)
	{
		World world = new World
		{
			LianLi = new LianLiSimDongle()
		};
		world.LianLi.Add(76, 3, 33, 3);
		world.LianLi.Add(169, 1, 28, 4);
		world.Start();
		world.Lease();
		t.Check("lianli/rescan", world.Host.Rescan(out string error) && error == null, error ?? "");
		world.Pump();
		RgbStatusDto rgbStatusDto = world.Host.Status(null);
		RgbDeviceDto rgbDeviceDto = rgbStatusDto.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "lianli:72ab3c");
		int ok;
		if (rgbDeviceDto != null && rgbDeviceDto.Brand == "lianli")
		{
			RgbFanDto fans = rgbDeviceDto.Fans;
			if (fans != null && fans.Brand == "lianli" && fans.Fans == 4 && fans.Groups == 2)
			{
				ok = ((rgbDeviceDto.ZoneKeys == null) ? 1 : 0);
				goto IL_0113;
			}
		}
		ok = 0;
		goto IL_0113;
		IL_0485:
		int ok2;
		RgbStatusDto rgbStatusDto2;
		t.Check("lianli/freed-real-device", (byte)ok2 != 0, Ids(rgbStatusDto2));
		return;
		IL_0113:
		t.Check("lianli/registered-with-fans", (byte)ok != 0, Ids(rgbStatusDto));
		RgbGroupDto rgbGroupDto = Group(rgbStatusDto, "argb");
		t.Check("lianli/argb-row-no-headers", rgbGroupDto != null && rgbGroupDto.Count == 0 && rgbGroupDto.Kind == "headers", Groups(rgbStatusDto));
		t.Check("lianli/apply-uploads", world.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto _, out string error2) && Pumped(world) && world.LianLi.Groups.All((LianLiSimDongle.Group g) => g.Uploads >= 1));
		int opens = world.LianLi.Opens;
		world.Host.Rescan(out error2);
		world.Pump();
		t.Check("lianli/healthy-not-reopened", world.LianLi.Opens == opens);
		World world2 = new World
		{
			LianLi = new LianLiSimDongle
			{
				Busy = true
			}
		};
		world2.LianLi.Add(76, 3, 33, 3);
		world2.Conflicts.Processes.Add("L-Connect 3");
		world2.Start();
		world2.Lease();
		world2.Host.Rescan(out error2);
		world2.Run(32000, 250);
		RgbStatusDto rgbStatusDto3 = world2.Host.Status(null);
		RgbDeviceDto rgbDeviceDto2 = rgbStatusDto3.Devices?.FirstOrDefault((RgbDeviceDto d) => d.Id == "lianli:busy");
		t.Check("lianli/busy-placeholder-yields", rgbDeviceDto2 != null && rgbDeviceDto2.State == "yielded" && world2.LianLi.Opens == 0, Ids(rgbStatusDto3) + " " + string.Join(",", rgbStatusDto3.Devices?.Select((RgbDeviceDto d) => d.Id + ":" + d.State) ?? Array.Empty<string>()));
		RgbConflictDto conflict = rgbStatusDto3.Conflict;
		t.Check("lianli/l-connect-banner", conflict != null && conflict.Name == "L-Connect" && conflict.CloseId == 11 && (rgbStatusDto3.Conflict.Devices?.Contains("argb") ?? false), rgbStatusDto3.Conflict?.Name ?? "no banner");
		world2.LianLi.Busy = false;
		world2.Conflicts.Processes.Clear();
		world2.Run(32000, 250);
		rgbStatusDto2 = world2.Host.Status(null);
		List<RgbDeviceDto>? devices = rgbStatusDto2.Devices;
		if (devices != null && devices.Any((RgbDeviceDto d) =>
		{
			if (d.Id == "lianli:72ab3c")
			{
				RgbFanDto fans2 = d.Fans;
				if (fans2 != null)
				{
					return fans2.Fans == 3;
				}
				return false;
			}
			return false;
		}))
		{
			List<RgbDeviceDto>? devices2 = rgbStatusDto2.Devices;
			if (devices2 == null || !devices2.Any((RgbDeviceDto d) => d.Id == "lianli:busy"))
			{
				ok2 = ((rgbStatusDto2.Conflict == null) ? 1 : 0);
				goto IL_0485;
			}
		}
		ok2 = 0;
		goto IL_0485;
	}

	private static void LianLiOwnership(RgbTest t)
	{
		string[] array = new string[3] { "LConnectService", "OpenRGB", "SignalRgb" };
		foreach (string text in array)
		{
			World world = new World
			{
				LianLi = new LianLiSimDongle()
			};
			world.LianLi.Add(76, 3, 33, 3);
			world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			if (text == "LConnectService")
			{
				world.Conflicts.Services.Add(text);
			}
			else
			{
				world.Conflicts.Processes.Add(text);
			}
			world.Start();
			world.Run(5000, 250, lease: false);
			t.Check("lianli-owner/boot-no-open/" + text, world.LianLi.OpenAttempts == 0 && world.LianLi.Opens == 0);
			t.Check("lianli-owner/boot-banner/" + text, world.Host.Status(null).Conflict != null);
			int num = RgbSelftestRunner.Capture.Count("lianli ownership waiting");
			world.Run(65000, 1000, lease: false);
			t.Check("lianli-owner/blocked-no-retry-spam/" + text, world.LianLi.OpenAttempts == 0 && RgbSelftestRunner.Capture.Count("lianli ownership waiting") == num);
			world.Conflicts.Services.Clear();
			world.Conflicts.Processes.Clear();
			world.Run(35000, 1000, lease: false);
			t.Check("lianli-owner/recover-without-ui/" + text, world.LianLi.Opens == 1);
			world.Host.Stop();
		}
		bool running = false;
		bool unknown = false;
		int queries = 0;
		List<TestBeat> beats = new List<TestBeat>();
		World world2 = new World
		{
			LianLi = new LianLiSimDongle(),
			LianLiServiceProbe = () =>
			{
				queries++;
				if (unknown)
				{
					throw new InvalidOperationException("test");
				}
				return running;
			},
			Every = (Action callback) =>
			{
				TestBeat testBeat2 = new TestBeat(callback);
				beats.Add(testBeat2);
				return testBeat2;
			}
		};
		world2.LianLi.Add(76, 3, 33, 3);
		world2.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world2.Start();
		world2.Run(1500, 250);
		t.Check("lianli-owner/onyx-first-acquires", world2.LianLi.Opens == 1 && beats.Count == 1);
		TestBeat testBeat = beats[0];
		running = true;
		world2.Run(1250, 250, lease: true, game: true);
		t.Check("lianli-owner/late-service-in-game-releases-both", world2.LianLi.Disposed == 2 && testBeat.Disposed);
		int count = world2.LianLi.Envelopes.Count;
		testBeat.Callback();
		world2.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		world2.Pump();
		t.Check("lianli-owner/no-heartbeat-or-queued-colour-after-release", world2.LianLi.Envelopes.Count == count && world2.LianLi.WritesAfterDispose == 0);
		int calls = world2.Conflicts.Calls;
		int num2 = queries;
		int num3 = RgbSelftestRunner.Capture.Count("lianli ownership waiting");
		world2.Run(10000, 250, lease: false);
		t.Check("lianli-owner/bounded-monitor-no-open-retry", queries - num2 <= 11 && world2.Conflicts.Calls - calls <= 1 && world2.LianLi.OpenAttempts == 1);
		t.Check("lianli-owner/one-release-no-log-spam", RgbSelftestRunner.Capture.Count("ownership released") == 1 && RgbSelftestRunner.Capture.Count("lianli ownership waiting") == num3);
		running = false;
		world2.Run(2000, 250, lease: false);
		t.Check("lianli-owner/no-reacquire-before-quiet", world2.LianLi.Opens == 1);
		running = true;
		world2.Run(1000, 250, lease: false);
		running = false;
		world2.Run(2000, 250, lease: false);
		t.Check("lianli-owner/respawn-resets-quiet", world2.LianLi.Opens == 1);
		world2.Run(3000, 250, lease: false);
		t.Check("lianli-owner/reacquire-after-stable-absence", world2.LianLi.Opens == 2 && beats.Count == 2);
		unknown = true;
		world2.Run(1250, 250, lease: false);
		t.Check("lianli-owner/service-query-failure-releases", world2.LianLi.Disposed == 4 && beats[1].Disposed);
		world2.Run(5000, 250, lease: false);
		t.Check("lianli-owner/service-query-failure-no-retry", world2.LianLi.Opens == 2);
		unknown = false;
		world2.Run(5000, 250, lease: false);
		t.Check("lianli-owner/recover-from-query-failure", world2.LianLi.Opens == 3);
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		world2.Host.Apply(rgbSceneDto, out status, out error);
		world2.Pump();
		t.Check("lianli-owner/off-writes-black-on-owned-link-then-releases", world2.LianLi.Disposed == 6 && beats[2].Disposed && world2.LianLi.Groups.All((LianLiSimDongle.Group g) => g.LastRaw != null && g.LastRaw.All((byte v) => v == 0)));
		int openAttempts = world2.LianLi.OpenAttempts;
		world2.Run(5000, 250);
		world2.Host.Rescan(out error);
		world2.Pump();
		t.Check("lianli-owner/off-rescan-does-not-reacquire", world2.LianLi.OpenAttempts == openAttempts);
		world2.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		world2.Run(5000, 250);
		t.Check("lianli-owner/on-reconnects", world2.LianLi.Opens == 4);
		world2.Host.Stop();
		foreach (TestBeat item in beats)
		{
			item.Callback();
		}
		t.Check("lianli-owner/stop-idempotent-no-late-timer-io", world2.LianLi.Disposed == 8 && world2.LianLi.WritesAfterDispose == 0);
		World world3 = new World
		{
			LianLi = new LianLiSimDongle()
		};
		world3.LianLi.Add(76, 3, 33, 3);
		world3.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world3.Start();
		world3.Run(5000, 250, lease: false);
		t.Check("lianli-owner/saved-off-never-opens", world3.LianLi.OpenAttempts == 0);
		world3.Host.Stop();
		World world4 = new World
		{
			LianLi = new LianLiSimDongle
			{
				Absent = true
			},
			LianLiServiceProbe = () =>
			{
				throw new Exception("must not query without hardware");
			}
		};
		world4.Start();
		world4.Host.Rescan(out error);
		world4.Run(65000, 1000);
		int ok;
		if (!world4.Host.Discovery.LianLiSeen && world4.LianLi.OpenAttempts == 0)
		{
			List<RgbDeviceDto>? devices = world4.Host.Status(null).Devices;
			ok = ((devices == null || !devices.Any((RgbDeviceDto d) => d.Brand == "lianli")) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("lianli-owner/absent-no-monitor-or-phantom", (byte)ok != 0);
		world4.Host.Stop();
		World world5 = new World
		{
			LianLi = new LianLiSimDongle()
		};
		world5.LianLi.Add(76, 3, 33, 3);
		world5.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world5.Start();
		world5.Run(1500, 250);
		world5.Conflicts.Processes.Add("OpenRGB");
		world5.Host.Engine.EnqueueScanAt(world5.C.NowMs);
		world5.Pump();
		t.Check("lianli-owner/c8-yield-releases-real-connection", world5.LianLi.Disposed == 2 && (world5.Host.Status(null).Devices?.Any((RgbDeviceDto d) => d.Brand == "lianli" && d.State == "yielded") ?? false));
		world5.Conflicts.Processes.Clear();
		world5.Run(35000, 1000);
		t.Check("lianli-owner/c8-reconnects-new-driver", world5.LianLi.Opens == 2 && world5.LianLi.WritesAfterDispose == 0);
		world5.Conflicts.Throw = true;
		world5.Host.Engine.EnqueueScanAt(world5.C.NowMs);
		world5.Run(1500, 250);
		t.Check("lianli-owner/failed-snapshot-releases", world5.LianLi.Disposed == 4);
		int calls2 = world5.Conflicts.Calls;
		world5.Run(10000, 250);
		t.Check("lianli-owner/failed-snapshot-not-polled-each-second", world5.Conflicts.Calls == calls2 && world5.LianLi.Opens == 2);
		world5.Conflicts.Throw = false;
		world5.Run(35000, 1000);
		t.Check("lianli-owner/failed-snapshot-recovery", world5.LianLi.Opens == 3);
		world5.Host.Stop();
		int[] array2 = new int[2] { 2, 3 };
		for (int i = 0; i < array2.Length; i++)
		{
			int raceCall = array2[i];
			int calls3 = 0;
			int raceBeats = 0;
			World world6 = new World
			{
				LianLi = new LianLiSimDongle(),
				LianLiServiceProbe = () => ++calls3 == raceCall,
				Every = (Action _) =>
				{
					raceBeats++;
					return (IDisposable?)null;
				}
			};
			world6.LianLi.Add(76, 3, 33, 3);
			world6.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			world6.Start();
			world6.Pump();
			t.Check("lianli-owner/acquire-race-no-live-link/" + raceCall, raceBeats == 0 && world6.LianLi.Disposed == world6.LianLi.Opens * 2);
			world6.Run(5000, 250);
			t.Check("lianli-owner/acquire-race-recovers/" + raceCall, raceBeats == 1 && world6.LianLi.Opens * 2 - world6.LianLi.Disposed == 2);
			world6.Host.Stop();
		}
	}

	private static bool Pumped(World w)
	{
		w.Pump();
		return true;
	}

	private void NvLatencyRecovery(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = array[i];
			World w = new World();
			SimNvapiApi simNvapiApi = new SimNvapiApi();
			simNvapiApi.AddGpu(4096L, 738529502u, 1098978392u);
			simNvapiApi.AddDevice(4096L, 117).RawReply = new byte[4] { 1, 1, 1, 0 };
			NvapiI2cBackend nvapiI2cBackend = new NvapiI2cBackend(simNvapiApi, w.C);
			w.NvOverride = nvapiI2cBackend;
			w.Start();
			w.Lease();
			w.Host.Rescan(out string error);
			w.Pump();
			w.Host.Apply(Scene("wave", "#ff0000", 100, 50, null, 0L), out RgbStatusDto status, out error);
			w.Run(1000, 200);
			RgbHostDevice rgbHostDevice = w.Host.Engine.Devices.Single();
			string text = "nv-latency/" + flag + "/";
			t.Check(text + "active-control", rgbHostDevice.Port.Health == DeviceHealthState.Active && simNvapiApi.WriteCalls > 1);
			simNvapiApi.OnI2c = () =>
			{
				w.C.Advance(100L);
			};
			w.Host.Apply(Scene("static", "#00ff00", 100, 50, null, 0L), out status, out error);
			w.Run(1000, 200);
			int i2cCalls = simNvapiApi.I2cCalls;
			t.Check(text + "stopped-visible", nvapiI2cBackend.LatencyTripped && w.Host.Status(null).Transports?.Nvapi == "latency_wait");
			w.Run(10000, 500);
			w.Host.Rescan(out error);
			w.Pump();
			t.Check(text + "early-rescan-no-wire", simNvapiApi.I2cCalls == i2cCalls && !rgbHostDevice.Removed);
			w.Run(60000, 500);
			t.Check(text + "no-auto-revival", simNvapiApi.I2cCalls == i2cCalls && rgbHostDevice.Port.Health == DeviceHealthState.Disabled && w.Host.Status(null).Transports?.Nvapi == "latency_retry");
			simNvapiApi.OnI2c = null;
			w.Lease(game: false, gpuBusy: true);
			w.Host.Rescan(out error);
			w.Pump();
			t.Check(text + "busy-keeps-recovery-pending", simNvapiApi.I2cCalls == i2cCalls && nvapiI2cBackend.LatencyTripped);
			if (flag)
			{
				simNvapiApi.StatusNext.Enqueue(-1);
			}
			w.Lease();
			w.Run(7000, 250);
			w.Host.Discovery.PumpNvRetryForTest();
			w.Pump();
			w.Run(1000, 250);
			string detail = "removed=" + rgbHostDevice.Removed + " health=" + rgbHostDevice.Port.Health.ToString() + " calls=" + simNvapiApi.I2cCalls + "/" + i2cCalls + " transport=" + w.Host.Status(null).Transports?.Nvapi + " enum=" + simNvapiApi.EnumCalls + " logs=" + string.Join(";", RgbSelftestRunner.Capture.Lines.TakeLast(8));
			if (flag)
			{
				t.Check(text + "failed-probe-keeps-stopped", nvapiI2cBackend.LatencyTripped && !rgbHostDevice.Removed && w.Host.Status(null).Transports?.Nvapi == "latency_restart", detail);
			}
			else
			{
				RgbHostDevice rgbHostDevice2 = w.Host.Engine.Devices.Single();
				t.Check(text + "same-id-replaced-and-active", rgbHostDevice.Removed && rgbHostDevice != rgbHostDevice2 && rgbHostDevice.Id == rgbHostDevice2.Id && rgbHostDevice2.Port.Health == DeviceHealthState.Active && simNvapiApi.I2cCalls > i2cCalls && simNvapiApi.EnumCalls == 1 && w.Host.Status(null).Transports?.Nvapi == "ok", detail);
				simNvapiApi.OnI2c = () =>
				{
					w.C.Advance(100L);
				};
				w.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
				w.Run(1000, 200);
			}
			i2cCalls = simNvapiApi.I2cCalls;
			w.Run(70000, 500);
			w.Host.Rescan(out error);
			w.Pump();
			t.Check(text + "repeat-rescan-no-retry-loop", simNvapiApi.I2cCalls == i2cCalls && nvapiI2cBackend.LatencyTripped && w.Host.Status(null).Transports?.Nvapi == "latency_restart");
			w.Host.Stop();
		}
	}

	private void NewHidOwnershipAndMaintenance(RgbTest t)
	{
		World world = new World
		{
			Smbios = SimSmbios.Build("ASRock", "X870 Pro RS WiFi")
		};
		HidCandidate c = new HidCandidate("\\\\?\\hid#vid_26ce&pid_01a2#asrock-host", 9934, 418, -1, 65280, 1, 65, 65, 0, "{asrock-host}", "");
		SimHidBackend backend = world.Hid.Add(world.T, c);
		backend.OnOutput = (byte[] p) =>
		{
			byte[] array = new byte[65];
			array[2] = p[1];
			array[4] = p[3];
			if (p[1] == 20)
			{
				if (p[3] == 2)
				{
					new byte[8] { 1, 30, 80, 80, 30, 30, 30, 80 }.CopyTo(array, 5);
				}
				else if (p[3] == 1)
				{
					array[5] = 141;
				}
			}
			backend.InputQueue.Enqueue(array);
		};
		world.Store.State = new RgbStoredState(Scene("static", "#112233", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world.Conflicts.Processes.Add("AsrPolychromeRGB");
		world.Start();
		world.Lease();
		world.Run(4000, 250);
		t.Check("new-hid/owner-before-open-zero-io", world.Hid.OpenCount == 0 && backend.CallCount == 0 && world.Host.Discovery.HidAwaitingOwner);
		world.Conflicts.Processes.Clear();
		world.Conflicts.Complete = false;
		world.Run(34000, 250);
		t.Check("new-hid/incomplete-owner-before-open-zero-io", world.Hid.OpenCount == 0 && backend.CallCount == 0 && world.Host.Discovery.HidAwaitingOwner);
		world.Conflicts.Complete = true;
		world.Run(34000, 250);
		t.Check("new-hid/owner-exit-resumes-without-manual-rescan", world.Hid.OpenCount == 1 && world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.AsRockPolychromeUsb) && backend.OutputLog.Any((byte[] p) => p[1] == 16));
		world.Conflicts.Complete = false;
		world.Run(34000, 250);
		int callCount = backend.CallCount;
		world.Host.Apply(Scene("static", "#778899", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		world.Run(4000, 250);
		t.Check("new-hid/incomplete-active-scan-stops-scene-writes", backend.CallCount == callCount && world.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.AsRockPolychromeUsb).OwnershipHold == "ownership_unknown");
		world.Conflicts.Complete = true;
		world.Run(38000, 250);
		t.Check("new-hid/complete-active-scan-settles-and-replays", backend.CallCount > callCount && world.Host.Engine.Devices.Single((RgbHostDevice d) => d.Family == RgbFamily.AsRockPolychromeUsb).OwnershipHold == null);
		int callCount2 = backend.CallCount;
		world.Conflicts.Processes.Add("SignalRgb");
		world.Run(34000, 250);
		int callCount3 = backend.CallCount;
		world.Run(6000, 250);
		t.Check("new-hid/identified-owner-yield-stops-io", callCount3 == callCount2 && backend.CallCount == callCount3);
		world.Host.Stop();
		World world2 = new World();
		world2.Store.State = new RgbStoredState(Scene("static", "#112233", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world2.Start();
		world2.Lease();
		MaintenanceFixtureDevice device = new MaintenanceFixtureDevice(world2.Host.Hold);
		RgbHostDevice rgbHostDevice = new RgbHostDevice(device, world2.Host.HidLane, world2.C);
		world2.Host.Engine.EnqueueRegister(rgbHostDevice, null, "maintenance-fixture");
		world2.Pump();
		t.Check("maintenance-host/initial-static-output", device.Applies == 1);
		world2.Run(4500, 250);
		t.Check("maintenance-host/no-early-refresh", device.Applies == 1);
		world2.Run(1000, 250);
		t.Check("maintenance-host/static-refreshed-at-cadence", device.Applies == 2);
		RgbSceneDto rgbSceneDto = Scene("static", "#112233", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		world2.Host.Apply(rgbSceneDto, out status, out error);
		world2.Pump();
		int applies = device.Applies;
		world2.Run(6000, 250);
		int ok;
		if (device.Applies > applies)
		{
			RgbOutput? last = device.Last;
			ok = ((last != null && last.Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("maintenance-host/cached-black-refreshed-without-lighting-up", (byte)ok != 0);
		world2.Conflicts.Complete = false;
		world2.Run(34000, 250);
		int applies2 = device.Applies;
		world2.Run(12000, 250);
		t.Check("maintenance-host/incomplete-scan-stops-periodic", device.Applies == applies2 && rgbHostDevice.OwnershipHold == "ownership_unknown");
		world2.Conflicts.Complete = true;
		world2.Run(38000, 250);
		int ok2;
		if (device.Applies > applies2 && rgbHostDevice.OwnershipHold == null)
		{
			RgbOutput? last2 = device.Last;
			ok2 = ((last2 != null && last2.Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("maintenance-host/complete-scan-restores-black-after-settle", (byte)ok2 != 0);
		world2.Lease(game: true);
		world2.Pump();
		int applies3 = device.Applies;
		world2.Run(12000, 250, lease: true, game: true);
		t.Check("maintenance-host/game-stops-periodic", device.Applies == applies3);
		world2.Lease();
		world2.Run(1000, 250);
		world2.Conflicts.Processes.Add("iCUEDevicePluginHost");
		world2.Run(34000, 250);
		int applies4 = device.Applies;
		world2.Run(12000, 250);
		t.Check("maintenance-host/owner-stops-periodic", device.Applies == applies4 && world2.Host.Engine.Devices.Single((RgbHostDevice d) => d.Id == device.Id).Yielded);
		world2.Conflicts.Processes.Clear();
		world2.Run(38000, 250);
		t.Check("maintenance-host/reown-resumes", device.Applies > applies4);
		world2.Run(17000, 250, lease: false);
		int applies5 = device.Applies;
		world2.Run(12000, 250, lease: false);
		t.Check("maintenance-host/no-lease-stops-periodic", device.Applies == applies5);
		world2.Host.Stop();
	}

	private void StorageIdentityAdmission(RgbTest t)
	{
		World world = new World();
		int calls = 0;
		bool admitted = false;
		world.StorageIdentityRunner = (Func<bool> allowed, IRgbClock clock, Action<string> log) =>
		{
			calls++;
			admitted = allowed();
			return "result=fixture data_writes=0";
		};
		world.Start();
		world.Lease();
		world.Run(4000, 250);
		t.Check("storage-host/unconfigured-no-job", calls == 0);
		RgbSceneDto rgbSceneDto = Scene("static", "#112233", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		world.Host.Apply(rgbSceneDto, out RgbStatusDto status, out string error);
		world.Run(4000, 250);
		t.Check("storage-host/off-no-job", calls == 0);
		world.Lease(game: true);
		world.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out status, out error);
		world.Run(4000, 250, lease: true, game: true);
		t.Check("storage-host/game-no-job", calls == 0);
		world.Run(17000, 250, lease: false);
		t.Check("storage-host/no-fresh-lease-no-job", calls == 0);
		world.Conflicts.Processes.Add("iCUE");
		world.Lease();
		world.Run(4000, 250);
		t.Check("storage-host/owner-defers-unspent", calls == 0);
		world.Conflicts.Processes.Clear();
		world.Run(34000, 250);
		t.Check("storage-host/owner-exit-admits-without-ram-consent", ((calls == 1) & admitted) && !world.Host.Consent);
		world.Host.Rescan(out error);
		world.Run(65000, 250);
		t.Check("storage-host/once-per-session-despite-rescan", calls == 1);
		world.Host.Stop();
		World world2 = new World();
		int unknownCalls = 0;
		world2.StorageIdentityRunner = (Func<bool> a, IRgbClock c, Action<string> l) =>
		{
			unknownCalls++;
			return "fixture";
		};
		world2.Store.State = new RgbStoredState(Scene("static", "#112233", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world2.Conflicts.Throw = true;
		world2.Start();
		world2.Lease();
		world2.Run(4000, 250);
		t.Check("storage-host/unknown-owner-no-job", unknownCalls == 0);
		world2.Conflicts.Throw = false;
		world2.Conflicts.Complete = false;
		world2.Run(34000, 250);
		t.Check("storage-host/incomplete-owner-no-job", unknownCalls == 0);
		world2.Conflicts.Complete = true;
		world2.Run(34000, 250);
		t.Check("storage-host/unknown-recovery-admits", unknownCalls == 1);
		world2.Host.Stop();
		World race = new World();
		bool ownerStops = false;
		bool gameStops = false;
		race.Store.State = new RgbStoredState(Scene("static", "#112233", 100, 50, null, 0L), Configured: true, RamConsent: false);
		race.StorageIdentityRunner = (Func<bool> allowed, IRgbClock clock, Action<string> log) =>
		{
			race.Conflicts.Processes.Add("SignalRgb");
			race.C.Advance(1001L);
			ownerStops = !allowed();
			race.Conflicts.Processes.Clear();
			race.C.Advance(1001L);
			race.Lease(game: true);
			gameStops = !allowed();
			return "result=held data_writes=0";
		};
		race.Start();
		race.Lease();
		race.Pump();
		t.Check("storage-host/in-flight-owner-and-game-stop-next-io", ownerStops & gameStops);
		race.Host.Stop();
		World world3 = new World();
		int killCalls = 0;
		world3.Kill.NoHid = true;
		world3.Store.State = new RgbStoredState(Scene("static", "#112233", 100, 50, null, 0L), Configured: true, RamConsent: false);
		world3.StorageIdentityRunner = (Func<bool> a, IRgbClock c, Action<string> l) =>
		{
			killCalls++;
			return "fixture";
		};
		world3.Start();
		world3.Lease();
		world3.Run(4000, 250);
		t.Check("storage-host/transport-kill-no-job", killCalls == 0);
		world3.Host.Stop();
	}

	private static RgbSceneDto Scene(string fx, string color, int bright = 100, int speed = 50, string? prem = null, long premUntil = 0L, bool sleepOff = true)
	{
		return new RgbSceneDto
		{
			V = 1,
			On = true,
			SleepOff = sleepOff,
			Looks = new Dictionary<string, RgbLookDto> { ["all"] = new RgbLookDto
			{
				Fx = fx,
				Color = color,
				Bright = bright,
				Speed = speed
			} },
			Prem = new RgbPremDto
			{
				Active = prem,
				Bright = 100,
				Cfg = new Dictionary<string, RgbPremCfgDto>()
			},
			PremUntilUnix = premUntil
		};
	}

	private static long Unix(DateTime utc)
	{
		return new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)).ToUnixTimeSeconds();
	}

	private static byte[] Info(ushort pid)
	{
		byte[] array = (from x in "1C 1B 00 06 00 00 00 00 05 02 2C 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 04 00 00 00".Split(' ', StringSplitOptions.RemoveEmptyEntries)
			select Convert.ToByte(x, 16)).ToArray();
		array[2] = (byte)(pid & 0xFF);
		array[3] = (byte)(pid >> 8);
		return array;
	}

	private static byte[] FwReply(string s)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		array[1] = 2;
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		Array.Copy(bytes, 0, array, 2, Math.Min(16, bytes.Length));
		return array;
	}

	private static byte[] CfgReply(int argb, int total, int rgb12v)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		array[1] = 48;
		array[6] = (byte)argb;
		array[31] = (byte)total;
		array[33] = (byte)rgb12v;
		return array;
	}

	private static string Pad(string lead, int len = 65)
	{
		string[] array = lead.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		byte[] array2 = new byte[len];
		for (int i = 0; i < array.Length && i < len; i++)
		{
			array2[i] = Convert.ToByte(array[i], 16);
		}
		return RgbTest.ToHex(array2);
	}

	private static byte[] At(List<byte[]> list, int i)
	{
		if (i < 0 || i >= list.Count)
		{
			return Array.Empty<byte>();
		}
		return list[i];
	}

	private static bool AllZeroColours(byte[] pkt)
	{
		if (pkt.Length < 5)
		{
			return false;
		}
		byte b = pkt[4];
		for (int i = 5; i < 5 + 3 * b && i < pkt.Length; i++)
		{
			if (pkt[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	private static bool Spaced(List<long> times, int minMs)
	{
		for (int i = 1; i < times.Count; i++)
		{
			if (times[i] - times[i - 1] < minMs)
			{
				return false;
			}
		}
		return times.Count > 0;
	}

	private static int MaxFramesInWindow(List<long> writes, int windowMs, int gapMs)
	{
		List<long> frames = new List<long>();
		foreach (long write in writes)
		{
			if (frames.Count != 0)
			{
				List<long> list = frames;
				if (write - list[list.Count - 1] < gapMs)
				{
					continue;
				}
			}
			frames.Add(write);
		}
		int num = 0;
		int i;
		for (i = 0; i < frames.Count; i++)
		{
			num = Math.Max(num, Enumerable.Count(frames, (long f) => f >= frames[i] && f < frames[i] + windowMs));
		}
		return num;
	}

	private static int IndexOf(IReadOnlyList<string> list, Func<string, bool> pred)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (pred(list[i]))
			{
				return i;
			}
		}
		return -1;
	}

	private static string Ids(RgbStatusDto st)
	{
		return string.Join(",", (st.Devices ?? new List<RgbDeviceDto>()).Select((RgbDeviceDto d) => d.Id));
	}

	private static RgbGroupDto? Group(RgbStatusDto st, string id)
	{
		return st.Groups?.FirstOrDefault((RgbGroupDto g) => g.Id == id);
	}

	private static string Groups(RgbStatusDto st)
	{
		return string.Join(",", (st.Groups ?? new List<RgbGroupDto>()).Select((RgbGroupDto g) => g.Id + ":" + g.Count + ":" + g.Kind + ":" + g.Anim + ":" + g.State));
	}

	private static string Describe(RgbStatusDto st)
	{
		return "policy=" + st.Policy + " configured=" + st.Configured + " scanned=" + st.Scanned + " devices=[" + string.Join(",", (st.Devices ?? new List<RgbDeviceDto>()).Select((RgbDeviceDto d) => d.Id + ":" + d.State)) + "] groups=[" + Groups(st) + "]";
	}

	private static (World W, SimHidBackend Usb) DirectRefreshWorld(Action<World>? prepare = null)
	{
		World world = new World
		{
			Smbios = SimSmbios.Build("ASUSTeK COMPUTER INC.", "TUF GAMING Z590-PLUS WIFI")
		};
		SimHidBackend usb = world.AddAura(6575, "{11111111-2222-3333-4444-555555555555}");
		usb.OnOutput = (byte[] packet) =>
		{
			if (packet[1] == 130)
			{
				usb.InputQueue.Enqueue(FwReply("AULA3-AR32-0207"));
			}
			if (packet[1] == 176)
			{
				byte[] array = new byte[65];
				array[0] = 236;
				array[1] = 48;
				Convert.FromHexString("1E9F02010000783C00010000783C0000000000000000000000000004060201F400000000000000000000000000000000000000000000000000000000").CopyTo(array, 4);
				usb.InputQueue.Enqueue(array);
			}
		};
		prepare?.Invoke(world);
		world.Start();
		world.Lease();
		world.Host.Rescan(out string error);
		world.Pump();
		world.Host.Apply(Scene("static", "#ff0000", 100, 50, null, 0L), out RgbStatusDto _, out error);
		world.Pump();
		return (W: world, Usb: usb);
	}

	private void AuraDirectRefreshScheduling(RgbTest t)
	{
		(World, SimHidBackend) tuple = DirectRefreshWorld();
		RgbHostDevice rgbHostDevice = tuple.Item1.Dev("aura:19af:0");
		long revision = tuple.Item1.Host.Revision;
		long retries = rgbHostDevice.Retries;
		t.Check("direct-refresh/static-arms-engine-deadline", tuple.Item2.OutputLog.Count == 12 && rgbHostDevice.RefreshAtMs == tuple.Item1.C.NowMs + 5000);
		tuple.Item1.Run(4900, 100);
		t.Eq("direct-refresh/static-no-premature-writes", 12, tuple.Item2.OutputLog.Count);
		tuple.Item1.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out RgbStatusDto status, out string error);
		tuple.Item1.Pump();
		int count = tuple.Item2.OutputLog.Count;
		tuple.Item1.Run(100, 100);
		List<byte[]> list = tuple.Item2.OutputLog.Skip(count).ToList();
		t.Check("direct-refresh/static-deadline-publishes-latest-colour", list.Count == 10 && list.Take(3).All((byte[] b) => b[1] == 53) && list.Skip(3).All((byte[] b) => b[1] == 64 && b[5] == 0 && b[6] == 0 && b[7] == byte.MaxValue));
		t.Check("direct-refresh/refresh-is-not-revision-or-frame-drop", tuple.Item1.Host.Revision == revision + 1 && rgbHostDevice.Retries == retries);
		tuple.Item1.Run(25000, 100);
		t.Check("direct-refresh/host-spends-exactly-six-reasserts", Enumerable.Count(tuple.Item2.OutputLog, (byte[] b) => b[1] == 53) == 21 && rgbHostDevice.RefreshAtMs == long.MinValue);
		int count2 = tuple.Item2.OutputLog.Count;
		tuple.Item1.Run(60000, 1000);
		t.Eq("direct-refresh/static-silent-after-budget", count2, tuple.Item2.OutputLog.Count);
		tuple.Item1.Host.Stop();
		string[] array = new string[7] { "off", "game", "lease", "suspend", "yield", "remove", "stop" };
		foreach (string text in array)
		{
			(World, SimHidBackend) tuple2 = DirectRefreshWorld();
			RgbHostDevice rgbHostDevice2 = tuple2.Item1.Dev("aura:19af:0");
			tuple2.Item1.Run(1000, 100);
			switch (text)
			{
			case "off":
			{
				RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
				rgbSceneDto.On = false;
				tuple2.Item1.Host.Apply(rgbSceneDto, out status, out error);
				break;
			}
			case "game":
				tuple2.Item1.Lease(game: true);
				break;
			case "lease":
				tuple2.Item1.C.Advance(20000L);
				break;
			case "suspend":
				tuple2.Item1.Host.OnPower(RgbPowerEvent.Suspend);
				break;
			case "yield":
				tuple2.Item1.Conflicts.Processes.Add("OpenRGB");
				tuple2.Item1.Run(31000, 250);
				break;
			case "remove":
				tuple2.Item1.Arrival.Fire(tuple2.Item1.AuraCands[0].Path, arrived: false);
				break;
			case "stop":
				tuple2.Item1.Host.Stop();
				break;
			}
			if (text == "off")
			{
				tuple2.Item1.Run(3000, 100);
			}
			tuple2.Item1.Pump();
			int count3 = tuple2.Item2.OutputLog.Count;
			tuple2.Item1.Run(12000, 250, text != "lease", text == "game");
			t.Check("direct-refresh/" + text + "-cannot-send-maintenance", tuple2.Item2.OutputLog.Count == count3);
			if (text == "game")
			{
				long sent = rgbHostDevice2.Sent;
				tuple2.Item1.Run(5000, 250, lease: true, game: true);
				t.Eq("direct-refresh/game-has-no-republish-loop", sent, rgbHostDevice2.Sent);
			}
			tuple2.Item1.Host.Stop();
		}
		(World, SimHidBackend) tuple3 = DirectRefreshWorld();
		tuple3.Item1.Host.OnPower(RgbPowerEvent.Suspend);
		tuple3.Item1.Run(35000, 1000);
		int count4 = tuple3.Item2.OutputLog.Count;
		tuple3.Item1.Host.OnPower(RgbPowerEvent.Resume);
		tuple3.Item1.Pump();
		t.Eq("direct-refresh/resume-does-not-bypass-settle-delay", count4, tuple3.Item2.OutputLog.Count);
		tuple3.Item1.Run(4000, 100);
		t.Check("direct-refresh/resume-rearms-through-normal-lane", tuple3.Item2.OutputLog.Count > count4 && tuple3.Item1.Dev("aura:19af:0").RefreshAtMs > tuple3.Item1.C.NowMs);
		tuple3.Item1.Host.Stop();
		array = new string[3] { "breaker", "kill", "hid-off" };
		foreach (string mode in array)
		{
			(World, SimHidBackend) tuple4 = DirectRefreshWorld((World w) =>
			{
				w.Breaker.Tripped = mode == "breaker";
				w.Kill.AllOff = mode == "kill";
				w.Kill.NoHid = mode == "hid-off";
			});
			tuple4.Item1.Run(40000, 1000);
			t.Check("direct-refresh/" + mode + "-prevents-discovery-and-maintenance", tuple4.Item2.OutputLog.Count == 0 && tuple4.Item1.Hid.OpenCount == 0 && tuple4.Item1.Host.Engine.Devices.Count == 0);
			tuple4.Item1.Host.Stop();
		}
		(World, SimHidBackend) tuple5 = DirectRefreshWorld();
		RgbHostDevice rgbHostDevice3 = tuple5.Item1.Dev("aura:19af:0");
		tuple5.Item1.C.Advance(5000L);
		tuple5.Item1.Lease();
		tuple5.Item1.Host.Engine.Step();
		t.Check("direct-refresh/busy-lane-deadline-consumed-once", rgbHostDevice3.RefreshAtMs == long.MinValue);
		for (int num2 = 0; num2 < 20; num2++)
		{
			tuple5.Item1.Host.Engine.Step();
		}
		t.Check("direct-refresh/busy-lane-no-repeated-usb-traffic", tuple5.Item2.OutputLog.Count == 12);
		tuple5.Item1.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out status, out error);
		tuple5.Item1.Pump();
		List<byte[]> list2 = tuple5.Item2.OutputLog.Skip(12).ToList();
		t.Check("direct-refresh/queued-refresh-coalesces-to-latest-scene", list2.Count == 10 && list2.Skip(3).All((byte[] b) => b[1] == 64 && b[5] == 0 && b[6] == 0 && b[7] == byte.MaxValue));
		tuple5.Item1.Host.Stop();
	}

	private void EneBootIdentityDeadline(RgbTest t)
	{
		World w = new World();
		SimSmbusBackend bus = new SimSmbusBackend(w.T, isPiix4: false, SmbusDimmGen.Ddr5);
		FakeSmbusMutex mutex = new FakeSmbusMutex(w.T);
		Dictionary<byte, byte[]> dictionary = new byte[4] { 113, 115, 116, 118 }.ToDictionary((byte a) => a, (byte a) => AddEne(bus, a));
		foreach (var (b2, array2) in dictionary)
		{
			array2[32801] = 5;
			array2.AsSpan(33024, 24).Fill(byte.MaxValue);
			if (b2 >= 116)
			{
				array2[7187] = 0;
			}
		}
		SimSmbusDevice simSmbusDevice = bus.Devices[118];
		Func<SmbusOp, bool> write = simSmbusDevice.OnWrite;
		Func<SmbusOp, byte[]?> read = simSmbusDevice.OnRead;
		int pointer = 0;
		int stalls = 0;
		simSmbusDevice.OnWrite = (SmbusOp op) =>
		{
			if (op.Command == 0)
			{
				pointer = (op.Data[0] << 8) | op.Data[1];
			}
			return write(op);
		};
		simSmbusDevice.OnRead = (SmbusOp op) =>
		{
			byte[] array3 = read(op);
			if (op.Command == 129 && pointer == 7168 && stalls == 0)
			{
				stalls++;
				w.C.Advance(151L);
				return new byte[1] { (byte)(array3[0] ^ 0x80) };
			}
			return array3;
		};
		w.SmbusBackend = (SmbusDimmGen _) => bus;
		w.SmbusMutex = () => mutex;
		w.SmbusTimer = () => new FakeTimerScope(w.T);
		RgbSceneDto rgbSceneDto = Scene("static", "#7c4dff", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		w.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: true);
		RgbSelftestRunner.Capture.Trace = w.T;
		try
		{
			w.Start();
			w.Lease();
			w.Run(22000, 100);
			RgbStatusDto rgbStatusDto = w.Host.Status(null);
			int ok;
			if (stalls == 1 && Enumerable.Count(w.Host.Engine.Devices, (RgbHostDevice d) => d.Family == RgbFamily.EneDram) == 4)
			{
				RgbRamDto ram = rgbStatusDto.Ram;
				if (ram != null && ram.Sticks == 4 && ram.Consent)
				{
					ok = ((rgbStatusDto.Transports?.Smbus == "ok") ? 1 : 0);
					goto IL_02e7;
				}
			}
			ok = 0;
			goto IL_02e7;
			IL_02e7:
			t.Check("ene-boot-identity-deadline/initial-boot-registers-four-without-rescan", (byte)ok != 0);
			t.Check("ene-boot-identity-deadline/persisted-global-off-reaches-all-four", dictionary.Values.All((byte[] bytes) => bytes[32800] == 1 && bytes.AsSpan(33024, 24).ToArray().All((byte b3) => b3 == 0)));
			Dictionary<byte, int> before = dictionary.Keys.ToDictionary((byte a) => a, (byte a) => bus.Devices[a].Writes.Count);
			w.Host.Apply(Scene("breath", "#7c4dff", 100, 50, null, 0L), out RgbStatusDto _, out string _);
			w.Run(2000, 100);
			t.Check("ene-boot-identity-deadline/shared-effect-reaches-late-fourth", dictionary.Keys.All((byte a) => bus.Devices[a].Writes.Skip(before[a]).Any(((byte Cmd, SmbusProtocol Protocol, byte[] Data) x) => x.Cmd == 3 && x.Data.Any((byte b3) => b3 != 0))));
			t.Check("ene-boot-identity-deadline/same-bus-and-safety-bounds", RgbSelftestRunner.Capture.Count("ene identity retry device=ram:e76") == 1 && !w.T.LogInsideHold() && !mutex.Held && mutex.AcquireCalls == mutex.ReleaseCalls && bus.DeniedCount == 0 && bus.Log.All(((byte Addr, SmbusOp Op) x) =>
			{
				var (b3, _) = x;
				return b3 >= 112 && b3 <= 119 && (x.Addr != 119 || !x.Op.Write);
			}));
		}
		finally
		{
			w.Host.Stop();
			RgbSelftestRunner.Capture.Trace = null;
		}
	}

	private static void LianLiLcdVideoPreparation(RgbTest t)
	{
		World world = Ready();
		int ioThread = 0;
		int currentManagedThreadId = Environment.CurrentManagedThreadId;
		world.LianLi.BeforeVideoWrite = () =>
		{
			ioThread = Environment.CurrentManagedThreadId;
		};
		int opens = world.LianLi.Opens;
		int count = world.LianLi.Envelopes.Count;
		RgbScene scene = world.Host.Scene;
		long revision = world.Host.Revision;
		t.Check("lianli-video/host-prepares-owned-lane", Request(world) == null && ioThread == currentManagedThreadId && world.LianLi.VideoStarts.Count == 1 && world.LianLi.VideoFrames.Count == 2);
		t.Check("lianli-video/host-preserves-rgb-and-handles", scene == world.Host.Scene && revision == world.Host.Revision && world.LianLi.Opens == opens && world.LianLi.Envelopes.Count == count);
		t.Check("lianli-video/cached-without-queue", world.Host.EnsureLianLiLcdVideoMode() == null && !world.Host.HidLane.HasWork && world.LianLi.VideoStarts.Count == 1);
		world.Host.Discovery.PowerIoOwner.Reinit(RgbReinitReason.ReOwn);
		t.Check("lianli-video/reinit-requires-owner-queue", Request(world) == null && world.LianLi.VideoStarts.Count == 2);
		world.Host.Stop();
		t.Check("lianli-video/stopped-no-reacquire", world.Host.EnsureLianLiLcdVideoMode() == "wireless_rf_off" && world.LianLi.Opens == opens && world.LianLi.WritesAfterDispose == 0);
		bool blockedService = false;
		World world2 = Ready(() => blockedService);
		blockedService = true;
		t.Check("lianli-video/fresh-service-ownership-check", Request(world2) == "wireless_rf_foreign" && world2.LianLi.VideoStarts.Count == 0 && world2.LianLi.Opens == 1);
		world2.Host.Stop();
		bool unknownService = false;
		World world3 = Ready(() =>
		{
			if (!unknownService)
			{
				return false;
			}
			throw new IOException("fixture");
		});
		unknownService = true;
		t.Check("lianli-video/unknown-service-no-io", Request(world3) == "wireless_rf_ownership_unknown" && world3.LianLi.VideoStarts.Count == 0);
		world3.Host.Stop();
		World world4 = Ready();
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.On = false;
		world4.Host.Apply(rgbSceneDto, out RgbStatusDto _, out string error);
		int ok;
		if (world4.Host.EnsureLianLiLcdVideoMode() == "wireless_rf_off")
		{
			RgbScene? scene2 = world4.Host.Scene;
			if (scene2 != null && !scene2.On)
			{
				ok = ((world4.LianLi.VideoStarts.Count == 0) ? 1 : 0);
				goto IL_0351;
			}
		}
		ok = 0;
		goto IL_0351;
		IL_0351:
		t.Check("lianli-video/off-never-enables-rgb", (byte)ok != 0);
		world4.Host.Stop();
		World world5 = new World();
		world5.Start();
		error = Request(world5);
		bool flag = ((error == "wireless_rf_unavailable" || error == "wireless_rf_ownership_unknown") ? true : false);
		t.Check("lianli-video/no-owner-no-discovery", flag && world5.Host.Engine.Devices.Count == 0);
		world5.Host.Stop();
		World busy = Ready();
		Task<string> task = Task.Run(() => busy.Host.EnsureLianLiLcdVideoMode());
		if (!SpinWait.SpinUntil(() => busy.Host.HidLane.HasWork, 1000))
		{
			throw new InvalidOperationException("video request not queued");
		}
		t.Check("lianli-video/single-flight-bounds-queue", busy.Host.EnsureLianLiLcdVideoMode() == "wireless_rf_busy" && busy.LianLi.VideoStarts.Count == 0);
		busy.Host.HidLane.PumpOnce();
		task.Wait(2000);
		t.Check("lianli-video/single-flight-completes-once", task.IsCompletedSuccessfully && task.Result == null && busy.LianLi.VideoStarts.Count == 1);
		busy.Host.Stop();
		World cancelledQueue = Ready();
		bool callerCancelled = false;
		t.Check("lianli-video/already-cancelled-no-queue", cancelledQueue.Host.EnsureLianLiLcdVideoMode(() => true) == "cancelled" && !cancelledQueue.Host.HidLane.HasWork && cancelledQueue.LianLi.VideoStarts.Count == 0);
		Task<string> task2 = Task.Run(() => cancelledQueue.Host.EnsureLianLiLcdVideoMode(() => Volatile.Read(in callerCancelled)));
		if (!SpinWait.SpinUntil(() => cancelledQueue.Host.HidLane.HasWork, 1000))
		{
			throw new InvalidOperationException("cancel request not queued");
		}
		Volatile.Write(ref callerCancelled, value: true);
		cancelledQueue.Host.HidLane.PumpOnce();
		task2.Wait(2000);
		t.Check("lianli-video/caller-cancel-before-owner-no-io", task2.IsCompletedSuccessfully && task2.Result == "cancelled" && cancelledQueue.LianLi.VideoStarts.Count == 0 && cancelledQueue.LianLi.VideoFrames.Count == 0 && cancelledQueue.LianLi.Opens == 1);
		Volatile.Write(ref callerCancelled, value: false);
		cancelledQueue.LianLi.BeforeVideoWrite = () =>
		{
			if (cancelledQueue.LianLi.VideoStarts.Count > 0)
			{
				Volatile.Write(ref callerCancelled, value: true);
			}
		};
		t.Check("lianli-video/caller-cancel-stops-next-preparation-packet", Request(cancelledQueue, () => Volatile.Read(in callerCancelled)) == "cancelled" && cancelledQueue.LianLi.VideoStarts.Count == 1 && cancelledQueue.LianLi.VideoFrames.Count == 1 && !cancelledQueue.Host.Discovery.PowerIoOwner.LcdVideoModeReady);
		cancelledQueue.LianLi.BeforeVideoWrite = null;
		Volatile.Write(ref callerCancelled, value: false);
		t.Check("lianli-video/cancelled-preparation-retries-from-first-packet", Request(cancelledQueue) == null && cancelledQueue.LianLi.VideoStarts.Count == 2 && cancelledQueue.LianLi.VideoFrames.Count == 3);
		t.Check("lianli-video/caller-cancel-also-precedes-cache", cancelledQueue.Host.EnsureLianLiLcdVideoMode(() => true) == "cancelled" && !cancelledQueue.Host.HidLane.HasWork && cancelledQueue.LianLi.VideoStarts.Count == 2);
		t.Check("lianli-video/throwing-cancellation-fails-closed", cancelledQueue.Host.EnsureLianLiLcdVideoMode(() =>
		{
			throw new IOException("fixture");
		}) == "cancelled" && !cancelledQueue.Host.HidLane.HasWork && cancelledQueue.LianLi.VideoStarts.Count == 2);
		cancelledQueue.Host.Stop();
		World world6 = Ready();
		long tickCount = Environment.TickCount64;
		t.Check("lianli-video/wait-bounded", world6.Host.EnsureLianLiLcdVideoMode() == "wireless_rf_busy" && Environment.TickCount64 - tickCount < 2500);
		t.Check("lianli-video/expired-request-does-not-grow-queue", world6.Host.EnsureLianLiLcdVideoMode() == "wireless_rf_busy");
		world6.Host.HidLane.PumpOnce();
		t.Check("lianli-video/expired-queued-request-no-late-io", world6.LianLi.VideoStarts.Count == 0 && world6.LianLi.Opens == 1);
		t.Check("lianli-video/retry-after-expired-queue-drain", Request(world6) == null && world6.LianLi.VideoStarts.Count == 1);
		world6.Host.Stop();
		static World Ready(Func<bool>? service = null)
		{
			World world7 = new World();
			world7.LianLi = new LianLiSimDongle();
			world7.LianLiServiceProbe = service;
			world7.LianLi.Add(76, 3, 33, 3);
			world7.LianLi.Add(169, 1, 28, 4);
			world7.Start();
			world7.Lease();
			world7.Host.Rescan(out string _);
			world7.Pump();
			return world7;
		}
		static string? Request(World w, Func<bool>? cancelled = null)
		{
			Task<string> job = Task.Run(() => w.Host.EnsureLianLiLcdVideoMode(cancelled));
			if (!SpinWait.SpinUntil(() => w.Host.HidLane.HasWork || job.IsCompleted, 1000))
			{
				throw new InvalidOperationException("video request was not queued");
			}
			w.Host.HidLane.PumpOnce();
			if (!job.Wait(2000))
			{
				throw new InvalidOperationException("video owner request did not finish");
			}
			return job.Result;
		}
	}

	private void OcpcContinuationScheduling(RgbTest t)
	{
		World world = Ready(out var bus);
		int callCount = bus.CallCount;
		int num = callCount;
		t.Check("ocpc-continuation/positive-real-initial-pass", num > 0 && world.Host.Discovery.SmbusPassComplete);
		world.Host.Discovery.HandleSmbusAbort("candidate_stage_pending");
		world.Host.Discovery.HandleSmbusAbort("candidate_stage_pending");
		world.Pump();
		t.Check("ocpc-continuation/enqueue-does-not-run-or-spin", bus.CallCount == callCount && world.Host.PumpForTest(20) < 20);
		world.C.Advance(999L);
		world.Lease();
		world.Pump();
		t.Eq("ocpc-continuation/not-before-one-second", callCount, bus.CallCount);
		world.C.Advance(1L);
		world.Lease();
		world.Pump();
		t.Check("ocpc-continuation/one-real-pass-after-one-second", bus.CallCount == callCount + num && world.Host.Discovery.SmbusPassComplete, "calls=" + (bus.CallCount - callCount));
		callCount = bus.CallCount;
		world.Run(12000, 250);
		t.Check("ocpc-continuation/completion-does-not-repeat", bus.CallCount == callCount && world.Host.PumpForTest(20) < 20);
		world.Host.Stop();
		string[] array = new string[2] { "candidate_timeout", "completed" };
		foreach (string text in array)
		{
			World world2 = Ready(out var bus2);
			int callCount2 = bus2.CallCount;
			world2.Host.Discovery.HandleSmbusAbort("candidate_stage_pending");
			world2.Pump();
			world2.C.Advance(250L);
			world2.Lease();
			world2.Host.Engine.EnqueueRescan();
			world2.Pump();
			t.Check("ocpc-continuation/explicit-pass-supersedes-stage/" + text, bus2.CallCount == callCount2 * 2 && world2.Host.Discovery.SmbusPassComplete);
			if (text != "completed")
			{
				world2.Host.Discovery.HandleSmbusAbort(text);
			}
			int callCount3 = bus2.CallCount;
			world2.Run(3000, 250);
			t.Check("ocpc-continuation/superseded-timer-does-not-revive/" + text, bus2.CallCount == callCount3 && world2.Host.PumpForTest(20) < 20, "calls=" + (bus2.CallCount - callCount3));
			world2.Host.Stop();
		}
		array = new string[10] { "candidate_budget", "crasx_budget", "candidate_session_budget", "candidate_pass_limit", "candidate_lifetime_exhausted", "candidate_timeout", "candidate_quarantine", "held", "mutex", "unknown" };
		foreach (string text2 in array)
		{
			World world3 = Ready(out var bus3);
			int callCount4 = bus3.CallCount;
			world3.Host.Discovery.HandleSmbusAbort(text2);
			world3.Pump();
			world3.Run(5000, 250);
			t.Check("ocpc-continuation/no-auto-queue/" + text2, bus3.CallCount == callCount4);
			bool flag;
			switch (text2)
			{
			case "candidate_budget":
			case "crasx_budget":
			case "candidate_session_budget":
			case "candidate_pass_limit":
			case "candidate_lifetime_exhausted":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			bool flag2 = flag;
			t.Check("ocpc-continuation/truthful-log/" + text2, RgbSelftestRunner.Capture.Count("smbus detection aborted (" + text2 + "), automatic_retry=false " + (flag2 ? "bounded_work=exhausted" : "external_trigger_required=true")) == 1);
			world3.Host.Stop();
		}
		array = new string[4] { "consent", "kill", "owner", "suspend" };
		foreach (string text3 in array)
		{
			World world4 = Ready(out var bus4);
			int callCount5 = bus4.CallCount;
			world4.Host.Discovery.HandleSmbusAbort("candidate_stage_pending");
			world4.Pump();
			string error;
			switch (text3)
			{
			case "consent":
			{
				world4.Host.RamConsent(0, out RgbStatusDto _, out error);
				world4.Pump();
				break;
			}
			case "kill":
				world4.Kill.NoSmbus = true;
				world4.Host.RefreshKillSwitches();
				break;
			case "owner":
				world4.Conflicts.Processes.Add("LightingService");
				world4.Host.Engine.EnqueueRescan();
				world4.Pump();
				break;
			case "suspend":
				world4.Power.Fire(RgbPowerEvent.Suspend);
				world4.Pump();
				break;
			}
			world4.Run(3000, 250);
			t.Check("ocpc-continuation/rechecks-admission/" + text3, bus4.CallCount == callCount5 && !world4.Host.Ctx.CanDetectRam(), "calls=" + (bus4.CallCount - callCount5) + " can_detect=" + world4.Host.Ctx.CanDetectRam() + " suspended=" + world4.Host.Engine.Suspended + " owner=" + world4.Host.Engine.RamConflictPresent(out error));
			world4.Host.Stop();
		}
		World world5 = Ready(out var bus5);
		world5.Run(17000, 250, lease: false);
		int callCount6 = bus5.CallCount;
		world5.Host.Discovery.HandleSmbusAbort("candidate_stage_pending");
		world5.Pump();
		world5.Run(1000, 250, lease: false);
		t.Check("ocpc-continuation/no-lease-preserves-discovery-only-policy", world5.Host.Hold.Policy == RgbPolicy.HoldNoLease && bus5.CallCount > callCount6 && bus5.Log.All(((byte Addr, SmbusOp Op) entry) => !entry.Op.Write));
		world5.Host.Stop();
		static World Ready(out SimSmbusBackend smbus)
		{
			World world6 = RamWorld(stick: false, out smbus, out List<long> _);
			world6.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			world6.Start();
			world6.Lease();
			world6.Run(21000, 250);
			return world6;
		}
	}

	private static bool PowerMarkerActive(MemFileOps files)
	{
		bool ioActive;
		List<long> unclean;
		long trippedUntil;
		return RgbCrashBreaker.TryParse(files.ReadText("rgb\\breaker.json") ?? "", out ioActive, out unclean, out trippedUntil) & ioActive;
	}

	private static MemFileOps PowerSnapshot(MemFileOps files)
	{
		MemFileOps memFileOps = new MemFileOps();
		foreach (var (relPath, text3) in files.Files)
		{
			memFileOps.Put(relPath, text3);
		}
		return memFileOps;
	}

	private static (World W, MemFileOps F, PowerFaultFiles Faults, SimHidBackend Usb) PowerWorld(RgbTest t, bool trial = true, bool systemPower = false, string label = "primary", Action<World>? prepare = null)
	{
		World world = new World();
		MemFileOps memFileOps = new MemFileOps();
		PowerFaultFiles powerFaultFiles = new PowerFaultFiles(memFileOps);
		prepare?.Invoke(world);
		long num = new DateTimeOffset(world.C.UtcNow).ToUnixTimeMilliseconds();
		if (trial)
		{
			memFileOps.Put("rgb\\breaker.json", RgbCrashBreaker.Serialize(ioActive: false, Array.Empty<long>(), num + 86400000));
		}
		world.BreakerOverride = new RgbCrashBreaker(powerFaultFiles, world.C);
		RgbSceneDto rgbSceneDto = Scene("static", "#dd4422", 100, 50, null, 0L);
		rgbSceneDto.SleepOff = false;
		rgbSceneDto.SystemPower = systemPower;
		rgbSceneDto.PowerFx = "fade";
		world.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		world.Start();
		world.Lease();
		world.Host.Engine.Step();
		if (trial)
		{
			t.Check("power-checkpoint/fixture-" + label + "/explicit-trial", world.Host.Rescan(1, out string error) && error == null);
		}
		world.Pump();
		if (world.LianLi != null)
		{
			world.Run(5000, 250);
		}
		if (systemPower)
		{
			world.Host.Lifecycle(1, new RgbLeaseDto(), out RgbStatusDto _, out string _);
			world.Run(6000, 100);
		}
		t.Check("power-checkpoint/fixture-" + label + "/positive-real-device-and-marker", world.Host.Engine.Devices.Count > 0 && simHidBackend.OutputLog.Count > 0 && PowerMarkerActive(memFileOps));
		return (W: world, F: memFileOps, Faults: powerFaultFiles, Usb: simHidBackend);
	}

	private static void PowerCheckpointLifecycle(RgbTest t)
	{
		(World W, MemFileOps F, PowerFaultFiles Faults, SimHidBackend Usb) a = PowerWorld(t);
		try
		{
			string text = a.F.ReadText("rgb\\breaker-recovery.json");
			a.W.Host.OnPower(RgbPowerEvent.Suspend);
			t.Check("power-checkpoint/suspend-persists-nonterminal-quiescence", !PowerMarkerActive(a.F) && a.W.Host.Engine.Suspended && a.W.Host.Lanes.All((RgbHostLane l) => l.PowerParked));
			t.Check("power-checkpoint/retry-budget-and-history-retained", text == a.F.ReadText("rgb\\breaker-recovery.json") && a.F.ReadText("rgb\\breaker.json").Contains("\"v\":2"));
			RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(PowerSnapshot(a.F), a.W.C);
			t.Check("power-checkpoint/cold-boot-after-complete-suspend-not-a-crash", !rgbCrashBreaker.Tripped && !rgbCrashBreaker.PreviousStopIncomplete);
			List<bool> nativeChecks = new List<bool>();
			Action<byte[]> responder = a.Usb.OnOutput;
			a.Usb.OnOutput = (byte[] packet) =>
			{
				nativeChecks.Add(PowerMarkerActive(a.F));
				responder?.Invoke(packet);
			};
			int queued = 0;
			a.W.Host.HidLane.Post(() =>
			{
				nativeChecks.Add(PowerMarkerActive(a.F));
				queued++;
			});
			RgbHostLane hidLane = a.W.Host.GetHidLane(new HidCandidate("fixture-late", 2821, 6822, 2, 65394, 161, 65, 65, 0, "{66666666-7777-8888-9999-aaaaaaaaaaaa}", ""));
			hidLane.Post(() =>
			{
				nativeChecks.Add(PowerMarkerActive(a.F));
				queued++;
			});
			int writes = a.F.Writes;
			a.W.Host.OnPower(RgbPowerEvent.Suspend);
			a.W.Run(31000, 1000);
			t.Check("power-checkpoint/queued-work-and-late-worker-remain-fenced", queued == 0 && hidLane.PowerParked && a.F.Writes == writes && !PowerMarkerActive(a.F));
			a.W.Host.OnPower(RgbPowerEvent.Resume);
			a.W.Pump();
			a.W.Run(4000, 100);
			t.Check("power-checkpoint/rearm-before-any-native-or-queued-work", queued == 2 && nativeChecks.Count > 2 && nativeChecks.All((bool x) => x) && PowerMarkerActive(a.F) && !a.W.Host.Engine.Suspended);
			t.Check("power-checkpoint/genuine-active-crash-after-resume-still-relocks", new RgbCrashBreaker(PowerSnapshot(a.F), a.W.C).Tripped);
			for (int num = 0; num < 3; num++)
			{
				a.W.Host.OnPower(RgbPowerEvent.Suspend);
				a.W.Host.OnPower(RgbPowerEvent.Resume);
				a.W.Pump();
			}
			t.Check("power-checkpoint/repeated-resume-keeps-spent-budget-and-active-marker", PowerMarkerActive(a.F) && text == a.F.ReadText("rgb\\breaker-recovery.json"));
			a.W.Host.OnPower(RgbPowerEvent.Suspend);
			int count = a.F.WriteLog.Count;
			a.W.Host.Stop();
			int num2 = (from s in a.F.WriteLog.Skip(count)
				where s == "rgb\\breaker.json"
				select s).Count();
			t.Check("power-checkpoint/teardown-rearms-then-stops-cleanly", num2 == 2 && !PowerMarkerActive(a.F) && !new RgbCrashBreaker(PowerSnapshot(a.F), a.W.C).Tripped);
		}
		finally
		{
			a.W.Host.Stop();
		}
		string[] array = new string[5] { "hid", "smbus", "nv", "storage", "physical" };
		foreach (string text2 in array)
		{
			(World, MemFileOps, PowerFaultFiles, SimHidBackend) tuple = PowerWorld(t, trial: true, systemPower: false, "busy-" + text2);
			ManualResetEventSlim entered = new ManualResetEventSlim();
			try
			{
				ManualResetEventSlim release = new ManualResetEventSlim();
				try
				{
					RgbHostLane rgbHostLane = text2 switch
					{
						"hid" => tuple.Item1.Host.HidLane, 
						"smbus" => tuple.Item1.Host.SmbusLane, 
						"nv" => tuple.Item1.Host.NvLane, 
						"storage" => tuple.Item1.Host.StorageLane, 
						_ => tuple.Item1.Host.Lanes.Last(), 
					};
					rgbHostLane.Post(() =>
					{
						entered.Set();
						release.Wait(10000);
					});
					Task<int> task = Task.Run((Func<int>)rgbHostLane.PumpOnce);
					try
					{
						bool flag = entered.Wait(2000);
						long tickCount = Environment.TickCount64;
						tuple.Item1.Host.OnPower(RgbPowerEvent.Suspend);
						t.Check("power-checkpoint/" + text2 + "/inflight-not-marked-quiescent", flag && !task.IsCompleted && PowerMarkerActive(tuple.Item2) && Environment.TickCount64 - tickCount < 3000);
						t.Check("power-checkpoint/" + text2 + "/interrupted-trial-keeps-crash-protection", new RgbCrashBreaker(PowerSnapshot(tuple.Item2), tuple.Item1.C).Tripped);
					}
					finally
					{
						release.Set();
						task.Wait(2000);
						tuple.Item1.Host.Stop();
					}
				}
				finally
				{
					if (release != null)
					{
						((IDisposable)release).Dispose();
					}
				}
			}
			finally
			{
				if (entered != null)
				{
					((IDisposable)entered).Dispose();
				}
			}
		}
		(World W, MemFileOps F, PowerFaultFiles Faults, SimHidBackend Usb) reentrant = PowerWorld(t, trial: true, systemPower: false, "reentrant");
		try
		{
			reentrant.W.Host.HidLane.Post(() =>
			{
				reentrant.W.Host.OnPower(RgbPowerEvent.Suspend);
			});
			reentrant.W.Host.HidLane.PumpOnce();
			t.Check("power-checkpoint/reentrant-native-owner-never-certifies-itself", PowerMarkerActive(reentrant.F) && reentrant.W.Host.Engine.Suspended);
		}
		finally
		{
			reentrant.W.Host.Stop();
		}
		array = new string[3] { "write", "readback", "dropped" };
		string error;
		foreach (string text3 in array)
		{
			(World, MemFileOps, PowerFaultFiles, SimHidBackend) tuple2 = PowerWorld(t, trial: true, systemPower: false, "failure-" + text3);
			try
			{
				tuple2.Item1.Host.OnPower(RgbPowerEvent.Suspend);
				int count2 = tuple2.Item4.OutputLog.Count;
				tuple2.Item3.ThrowWrites = text3 == "write";
				tuple2.Item3.BadReadback = text3 == "readback";
				tuple2.Item3.DropWrites = text3 == "dropped";
				tuple2.Item1.Host.OnPower(RgbPowerEvent.Resume);
				tuple2.Item1.Pump();
				tuple2.Item1.Run(5000, 100);
				RgbStatusDto rgbStatusDto = tuple2.Item1.Host.Status(new RgbLeaseDto());
				t.Check("power-checkpoint/" + text3 + "/rearm-failure-denies-all-resumed-io", tuple2.Item4.OutputLog.Count == count2 && tuple2.Item1.Host.Engine.Suspended && tuple2.Item1.Host.Lanes.All((RgbHostLane l) => l.PowerParked) && rgbStatusDto.OffReason == "crash_breaker" && !rgbStatusDto.RecoveryAvailable);
				t.Check("power-checkpoint/" + text3 + "/ordinary-or-explicit-rescan-cannot-bypass", !tuple2.Item1.Host.Rescan(out error) && !tuple2.Item1.Host.Rescan(1, out error));
			}
			finally
			{
				tuple2.Item3.ThrowWrites = (tuple2.Item3.BadReadback = (tuple2.Item3.DropWrites = false));
				tuple2.Item1.Host.Stop();
			}
		}
		(World W, MemFileOps F, PowerFaultFiles Faults, SimHidBackend Usb) uncertain = PowerWorld(t, trial: true, systemPower: false, "uncertain");
		try
		{
			uncertain.Faults.BadReadback = true;
			uncertain.W.Host.OnPower(RgbPowerEvent.Suspend);
			uncertain.Faults.BadReadback = false;
			List<bool> checks = new List<bool>();
			Action<byte[]> responder2 = uncertain.Usb.OnOutput;
			uncertain.Usb.OnOutput = (byte[] p) =>
			{
				checks.Add(PowerMarkerActive(uncertain.F));
				responder2?.Invoke(p);
			};
			uncertain.W.Host.OnPower(RgbPowerEvent.Resume);
			uncertain.W.Run(4000, 100);
			t.Check("power-checkpoint/failed-checkpoint-readback-still-forces-fresh-active-write", checks.Count > 0 && checks.All((bool x) => x) && PowerMarkerActive(uncertain.F));
		}
		finally
		{
			uncertain.W.Host.Stop();
		}
		(World, MemFileOps, PowerFaultFiles, SimHidBackend) tuple3 = PowerWorld(t, trial: true, systemPower: true, "shutdown");
		try
		{
			tuple3.Item1.Host.Engine.ShutdownFromService();
			t.Check("power-checkpoint/shutdown-final-off-can-checkpoint-without-terminal-stop", tuple3.Item1.Host.Engine.LifecycleDone && tuple3.Item1.Host.Lanes.All((RgbHostLane l) => l.PowerParked) && !PowerMarkerActive(tuple3.Item2) && !new RgbCrashBreaker(PowerSnapshot(tuple3.Item2), tuple3.Item1.C).Tripped);
			tuple3.Item1.Host.OnPower(RgbPowerEvent.Resume);
			tuple3.Item1.Pump();
			t.Check("power-checkpoint/duplicate-resume-cannot-cancel-accepted-shutdown", tuple3.Item1.Host.Engine.Lifecycle == "off" && !PowerMarkerActive(tuple3.Item2));
			tuple3.Item1.Host.Lifecycle(3, new RgbLeaseDto(), out RgbStatusDto _, out error);
			tuple3.Item1.Run(3000, 100);
			t.Check("power-checkpoint/shutdown-cancel-rearms-before-restoring-output", PowerMarkerActive(tuple3.Item2) && tuple3.Item1.Host.Engine.Lifecycle == "running" && tuple3.Item1.Host.Lanes.All((RgbHostLane l) => !l.PowerParked));
		}
		finally
		{
			tuple3.Item1.Host.Stop();
		}
		Action heartbeat = null;
		(World W, MemFileOps F, PowerFaultFiles Faults, SimHidBackend Usb) wireless = PowerWorld(t, trial: true, systemPower: false, "wireless", (World w) =>
		{
			w.LianLi = new LianLiSimDongle();
			w.LianLi.Add(76, 3, 33, 3);
			w.Every = (Action beat) =>
			{
				heartbeat = beat;
				return (IDisposable?)null;
			};
		});
		ManualResetEventSlim beatEntered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim beatRelease = new ManualResetEventSlim();
			try
			{
				int once = 0;
				wireless.W.LianLi.BeforeWrite = () =>
				{
					if (Interlocked.Increment(ref once) == 1)
					{
						beatEntered.Set();
						beatRelease.Wait(10000);
					}
				};
				Task task2 = Task.Run(() =>
				{
					heartbeat?.Invoke();
				});
				try
				{
					bool flag2 = beatEntered.Wait(2000);
					wireless.W.Host.OnPower(RgbPowerEvent.Suspend);
					t.Check("power-checkpoint/heartbeat-native-owner-is-also-drained", flag2 && !task2.IsCompleted && PowerMarkerActive(wireless.F));
				}
				finally
				{
					beatRelease.Set();
					task2.Wait(2000);
					wireless.W.LianLi.BeforeWrite = null;
				}
				try
				{
					wireless.W.Host.OnPower(RgbPowerEvent.Resume);
					wireless.W.Run(5000, 250);
					wireless.W.Host.OnPower(RgbPowerEvent.Suspend);
					int count3 = wireless.W.LianLi.Envelopes.Count;
					heartbeat?.Invoke();
					t.Check("power-checkpoint/idle-heartbeat-is-fenced-before-clearing-marker", !PowerMarkerActive(wireless.F) && wireless.W.LianLi.Envelopes.Count == count3);
					wireless.W.Host.OnPower(RgbPowerEvent.Resume);
					wireless.W.Run(5000, 250);
					bool callback = false;
					wireless.W.LianLi.BeforeWrite = () =>
					{
						if (!callback)
						{
							callback = true;
							wireless.W.Host.OnPower(RgbPowerEvent.Suspend);
						}
					};
					heartbeat?.Invoke();
					t.Check("power-checkpoint/reentrant-heartbeat-cannot-certify-its-own-native-call", callback && PowerMarkerActive(wireless.F) && wireless.W.Host.Engine.Suspended);
					wireless.W.LianLi.BeforeWrite = null;
					wireless.W.Host.OnPower(RgbPowerEvent.Resume);
					wireless.W.Run(5000, 250);
					ManualResetEventSlim stopEntered = new ManualResetEventSlim();
					try
					{
						ManualResetEventSlim stopRelease = new ManualResetEventSlim();
						try
						{
							int stopOnce = 0;
							wireless.W.LianLi.BeforeWrite = () =>
							{
								if (Interlocked.Increment(ref stopOnce) == 1)
								{
									stopEntered.Set();
									stopRelease.Wait(10000);
								}
							};
							Task task3 = Task.Run(() =>
							{
								heartbeat?.Invoke();
							});
							try
							{
								bool flag3 = stopEntered.Wait(2000);
								int disposed = wireless.W.LianLi.Disposed;
								long tickCount2 = Environment.TickCount64;
								wireless.W.Host.Stop();
								t.Check("power-checkpoint/stop-drains-auxiliary-owner-within-budget-without-closing-its-handle", flag3 && !task3.IsCompleted && Environment.TickCount64 - tickCount2 < 2500 && wireless.W.LianLi.Disposed == disposed);
								RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(PowerSnapshot(wireless.F), wireless.W.C);
								t.Check("power-checkpoint/auxiliary-stop-timeout-preserves-incomplete-and-trial-lock", rgbCrashBreaker2.PreviousStopIncomplete && rgbCrashBreaker2.Tripped && PowerMarkerActive(wireless.F));
							}
							finally
							{
								stopRelease.Set();
								task3.Wait(2000);
								wireless.W.LianLi.BeforeWrite = null;
							}
						}
						finally
						{
							if (stopRelease != null)
							{
								((IDisposable)stopRelease).Dispose();
							}
						}
					}
					finally
					{
						if (stopEntered != null)
						{
							((IDisposable)stopEntered).Dispose();
						}
					}
				}
				finally
				{
					wireless.W.Host.Stop();
				}
				bool[] array2 = new bool[2] { true, false };
				for (int num3 = 0; num3 < array2.Length; num3++)
				{
					bool flag4 = array2[num3];
					(World, MemFileOps, PowerFaultFiles, SimHidBackend) tuple4 = PowerWorld(t, trial: true, systemPower: false, "native-cancel-" + flag4);
					PowerNativeIo powerNativeIo = new PowerNativeIo(flag4);
					using HidTransferCore hidTransferCore = new HidTransferCore(powerNativeIo, 65, 65, 0, "power-native", null, tuple4.Item1.NativeIoState);
					try
					{
						bool flag5 = hidTransferCore.Write(new byte[65]);
						tuple4.Item1.Host.OnPower(RgbPowerEvent.Suspend);
						t.Check("power-checkpoint/native-cancel-" + flag4 + "/kernel-completion-controls-checkpoint", !flag5 && hidTransferCore.Stuck == !flag4 && tuple4.Item1.NativeIoState.Unsettled == !flag4 && PowerMarkerActive(tuple4.Item2) == !flag4 && powerNativeIo.Cancels == 1);
						hidTransferCore.Dispose();
						tuple4.Item1.Host.Stop();
						RgbCrashBreaker rgbCrashBreaker3 = new RgbCrashBreaker(PowerSnapshot(tuple4.Item2), tuple4.Item1.C);
						t.Check("power-checkpoint/native-cancel-" + flag4 + "/disposal-cannot-forge-clean-stop", rgbCrashBreaker3.PreviousStopIncomplete == !flag4 && rgbCrashBreaker3.Tripped == !flag4 && powerNativeIo.FreeMemory == flag4);
					}
					finally
					{
						tuple4.Item1.Host.Stop();
					}
				}
				World world = new World();
				MemFileOps inner = new MemFileOps();
				world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
				world.BreakerOverride = new RgbCrashBreaker(new PowerFaultFiles(inner)
				{
					DropWrites = true
				}, world.C);
				SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
				try
				{
					world.Start();
					world.Lease();
					world.Run(35000, 1000);
					t.Check("power-checkpoint/initial-arm-failure-never-starts-probe-or-output", simHidBackend.OutputLog.Count == 0 && world.Host.Status(null).OffReason == "crash_breaker");
				}
				finally
				{
					world.Host.Stop();
				}
			}
			finally
			{
				if (beatRelease != null)
				{
					((IDisposable)beatRelease).Dispose();
				}
			}
		}
		finally
		{
			if (beatEntered != null)
			{
				((IDisposable)beatEntered).Dispose();
			}
		}
	}

	private void RamLiveCancellation(RgbTest t)
	{
		World world = RamWorld(stick: true, out SimSmbusBackend smbus, out List<long> idWrites);
		try
		{
			world.Start();
			world.Lease();
			world.Run(21000, 250);
			t.Check("ram-live-cancellation/positive-real-corsair-registry-and-identity", world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.CorsairDram) && Enumerable.Count(smbus.Log, ((byte Addr, SmbusOp Op) x) => x.Addr == 88 && !x.Op.Write && x.Op.Command == 64) >= 32 && world.Host.Ctx.CanDetectRam());
		}
		finally
		{
			world.Host.Stop();
		}
		string[] array = new string[5] { "consent", "kill", "owner", "lane-pause", "stop" };
		foreach (string reason in array)
		{
			World world2 = RamWorld(stick: true, out SimSmbusBackend bus, out idWrites);
			Action<int> respond = bus.OnXfer;
			int callsAtChange = -1;
			bool changed = false;
			bool changeAccepted = false;
			Task stopping = null;
			bus.OnXfer = (int index) =>
			{
				respond?.Invoke(index);
				List<(byte Addr, SmbusOp Op)> log = bus.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (!changed && tuple.Item1 == 88 && !tuple.Item2.Write && tuple.Item2.Command == 64)
				{
					changed = true;
					callsAtChange = bus.CallCount;
					switch (reason)
					{
					case "consent":
					{
						changeAccepted = world2.Host.RamConsent(0, out RgbStatusDto _, out string error) && error == null;
						break;
					}
					case "kill":
						world2.Kill.NoSmbus = true;
						world2.Host.RefreshKillSwitches();
						changeAccepted = world2.Host.KillSmbus;
						break;
					case "owner":
					{
						world2.Conflicts.Processes.Add("LightingService");
						world2.Host.Tracker.Update(world2.Conflicts.Snapshot(), Array.Empty<RgbConflictDevice>());
						changeAccepted = world2.Host.Engine.RamConflictPresent(out string _);
						break;
					}
					case "lane-pause":
						world2.Host.SmbusLane.Pause();
						changeAccepted = world2.Host.SmbusLane.Paused;
						break;
					case "stop":
						stopping = Task.Run((Action)world2.Host.Stop);
						changeAccepted = SpinWait.SpinUntil(() => !world2.Host.Ctx.CanDetectRam(), 2000);
						break;
					}
				}
			};
			try
			{
				world2.Start();
				world2.Lease();
				world2.Run(21000, 250);
				bool flag = stopping == null || stopping.Wait(3000);
				t.Check("ram-live-cancellation/" + reason + "/real-host-state-revokes-during-identity", ((changed & changeAccepted) && !world2.Host.Ctx.CanDetectRam()) & flag);
				t.Check("ram-live-cancellation/" + reason + "/finishes-only-admitted-four-read-batch", callsAtChange > 0 && bus.CallCount == callsAtChange + 3 && bus.Log.Skip(callsAtChange - 1).All(((byte Addr, SmbusOp Op) x) => x.Addr == 88 && !x.Op.Write && x.Op.Command == 64), "at=" + callsAtChange + " final=" + bus.CallCount);
				t.Check("ram-live-cancellation/" + reason + "/no-incomplete-device-or-next-address", world2.Host.Engine.Devices.All((RgbHostDevice d) => d.Bus != RgbBusKind.Smbus) && bus.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr == 88) && Enumerable.Count(bus.Log, ((byte Addr, SmbusOp Op) x) => !x.Op.Write && x.Op.Command == 64) == 4);
				int callCount = bus.CallCount;
				world2.Run(2000, 250);
				t.Check("ram-live-cancellation/" + reason + "/queued-work-does-not-resume-io", bus.CallCount == callCount);
			}
			finally
			{
				bus.OnXfer = respond;
				world2.Host.Stop();
			}
		}
		RamSuspendDuringStandaloneDetection(t, "ram-live-cancellation/");
	}

	private static void RamSuspendDuringStandaloneDetection(RgbTest t, string prefix)
	{
		World world = RamWorld(stick: false, out SimSmbusBackend bus, out List<long> _);
		try
		{
			world.Start();
			world.Lease();
			world.Run(21000, 250);
			GuardedSmbus smbus = world.Host.Discovery.Smbus;
			t.Check(prefix + "suspend/positive-live-host-bus-before-discovery", smbus != null && !smbus.Closed && world.Host.Ctx.CanDetectRam() && bus.CallCount > 0);
			if (smbus == null)
			{
				return;
			}
			byte[] info = Info(256);
			SimSmbusDevice dimm = bus.AddDevice(88);
			dimm.Regs[67] = 27;
			dimm.Regs[68] = 4;
			dimm.Regs[66] = CorsairDramCrc8.Compute(info);
			int readIndex = 0;
			int callsAtSuspend = -1;
			bus.ResetCounters();
			bus.OnXfer = (int _) =>
			{
				List<(byte Addr, SmbusOp Op)> log = bus.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (tuple.Item1 == 88)
				{
					if (tuple.Item2.Write && tuple.Item2.Command == 33)
					{
						readIndex = 0;
					}
					if (!tuple.Item2.Write && tuple.Item2.Command == 64)
					{
						dimm.Regs[64] = info[readIndex++ % info.Length];
						if (callsAtSuspend < 0)
						{
							callsAtSuspend = bus.CallCount;
							world.Host.OnPower(RgbPowerEvent.Suspend);
						}
					}
				}
			};
			CorsairDramFamily corsairDramFamily = new CorsairDramFamily();
			IReadOnlyList<IRgbDevice> readOnlyList = corsairDramFamily.Detect(smbus, new RgbPlatformFacts(world.Smbios), world.Host.Ctx);
			t.Check(prefix + "suspend/real-power-callback-revokes-during-identity", callsAtSuspend > 0 && world.Host.Engine.Suspended && world.Host.SmbusLane.Paused && !world.Host.Ctx.CanDetectRam());
			t.Check(prefix + "suspend/only-admitted-batch-no-promotion", bus.CallCount == callsAtSuspend + 3 && readOnlyList.Count == 0 && corsairDramFamily.LastAbort == "held" && bus.Log.Skip(callsAtSuspend - 1).All(((byte Addr, SmbusOp Op) x) => x.Addr == 88 && !x.Op.Write && x.Op.Command == 64), "at=" + callsAtSuspend + " final=" + bus.CallCount + " abort=" + corsairDramFamily.LastAbort);
			int callCount = bus.CallCount;
			world.Pump();
			t.Check(prefix + "suspend/no-io-while-power-held", bus.CallCount == callCount);
		}
		finally
		{
			bus.OnXfer = null;
			world.Host.Stop();
		}
	}

	private void RamRouteSelection(RgbTest t)
	{
		World world = RamWorld(stick: true, out SimSmbusBackend smbus, out List<long> _);
		world.Start();
		world.Lease();
		world.Run(21000, 250);
		t.Check("ram-route/withdrawn/positive-direct-ram-control", world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.CorsairDram));
		int callCount = smbus.CallCount;
		int ok;
		RgbRamDto ram;
		if (!world.Host.SelectRamRoute(1, out RgbStatusDto status, out string error) && error == "aura_route_removed")
		{
			ram = world.Host.Status(null).Ram;
			ok = ((ram != null && ram.Route == "direct" && ram.RouteReady && !ram.AuraAvailable) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("ram-route/withdrawn/reject-aura-without-changing-owner", (byte)ok != 0);
		world.Host.Apply(Scene("wave", "#00ff00", 100, 50, null, 0L), out status, out string error2);
		world.Run(3000, 100);
		t.Check("ram-route/withdrawn/direct-ram-still-animates-after-rejected-switch", smbus.CallCount > callCount && world.Host.Engine.Devices.Any((RgbHostDevice d) => d.Family == RgbFamily.CorsairDram));
		int ok2;
		if (world.Host.SelectRamRoute(0, out RgbStatusDto status2, out error2))
		{
			ram = status2?.Ram;
			ok2 = ((ram != null && ram.Route == "direct" && ram.RouteReady) ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("ram-route/withdrawn/direct-command-idempotent", (byte)ok2 != 0);
		t.Check("ram-route/withdrawn/invalid-command-still-rejected", !world.Host.SelectRamRoute(2, out status, out string error3) && error3 == "bad_value");
		world.Host.Stop();
		string[] array = new string[4] { "ASUSTeK COMPUTER INC.", "ASUS", "Micro-Star International", "Gigabyte Technology Co., Ltd." };
		foreach (string text in array)
		{
			World world2 = new World();
			world2.Smbios = SimSmbios.Build(text, "TEST BOARD", new SmbiosMemory("A2", "V-Color", "Any", 34, 9));
			World world3 = world2;
			world3.Start();
			t.Check("ram-route/withdrawn/unavailable-" + text, !RgbRamRoute.Available(world3.Host.Smbios) && !world3.Host.SelectRamRoute(1, out status, out string error4) && error4 == "aura_route_removed");
			world3.Host.Stop();
		}
		RgbSceneDto scene = Scene("wave", "#ff0000", 100, 50, null, 0L);
		RgbStoredState rgbStoredState = new RgbStoredState(scene, Configured: true, RamConsent: true, RamTripped: true, KingmaxControlConsent: true);
		string text2 = RgbStateStore.Serialize(rgbStoredState).Replace("\"ram_route\":\"direct\"", "\"ram_route\":\"aura\"");
		FakeClock fakeClock = new FakeClock(1000000L);
		bool flag = RgbStateStore.TryParseState(RgbStateStore.Serialize(rgbStoredState), fakeClock.UtcNow, out RgbStoredState state, out string reason);
		bool flag2 = RgbStateStore.TryParseState(text2, fakeClock.UtcNow, out RgbStoredState state2, out string reason2);
		t.Check("ram-route/withdrawn/legacy-aura-setting-migrates-without-losing-scene-or-consents", (flag & flag2) && state2.RamRoute == "direct" && state2.Configured && state2.RamConsent && state2.RamTripped && state2.KingmaxControlConsent && RgbStateStore.Serialize(state2) == RgbStateStore.Serialize(state), reason + ":" + reason2);
		t.Check("ram-route/withdrawn/serializer-never-reintroduces-aura", RgbStateStore.Serialize(rgbStoredState with
		{
			RamRoute = "aura"
		}) == RgbStateStore.Serialize(rgbStoredState));
		t.Check("ram-route/withdrawn/unknown-route-remains-invalid", !RgbStateStore.TryParseState(text2.Replace("\"aura\"", "\"other\""), fakeClock.UtcNow, out RgbStoredState _, out error2));
		World world4 = new World();
		SimHidBackend simHidBackend = world4.AddAura(6575, "{11111111-2222-3333-4444-555555555555}");
		world4.Store.State = new RgbStoredState(scene, Configured: true, RamConsent: true, RamTripped: false, KingmaxControlConsent: false, "aura");
		world4.Start();
		world4.Lease();
		world4.Run(3000, 100);
		ram = world4.Host.Status(null).Ram;
		t.Check("ram-route/withdrawn/saved-aura-cannot-hold-direct-asus-headers", ram != null && ram.Route == "direct" && ram.RouteReady && !ram.AuraAvailable && simHidBackend.OutputLog.Count > 2 && world4.Host.Status(null).Transports?.Smbus != "aura_sdk_app");
		world4.Host.Stop();
	}

	private static void RuntimeEvidenceDiagnostics(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		Dictionary<string, string> kept;
		List<string> failures;
		using (RgbHostLane lane = new RgbHostLane("runtime-evidence", clock, holdGate, threaded: false))
		{
			kept = new Dictionary<string, string>(StringComparer.Ordinal);
			failures = new List<string>();
			PendingReinitDevice pendingReinitDevice = new PendingReinitDevice("runtime:legacy", holdGate);
			RgbHostDevice rgbHostDevice = new RgbHostDevice(pendingReinitDevice, lane, clock);
			int wake = 0;
			rgbHostDevice.EngineWake = () =>
			{
				wake++;
			};
			rgbHostDevice.ApplyInBurst(Frame(10L, streaming: false, 1L));
			Capture(rgbHostDevice);
			string text = kept["support/runtime:first:" + rgbHostDevice.Id];
			t.Check("runtime-evidence/legacy-return-is-not-transport-acceptance", text.Contains("apply_returned=1") && text.Contains("driver_outcome=Unknown") && text.Contains("physical_output=not_verified") && failures.Count == 0);
			t.Check("runtime-evidence/output-revision-frame-and-publication-correlate", text.Contains("output_revision=10") && text.Contains("frame_seq=1") && text.Contains("publish_seq=21"));
			t.Check("runtime-evidence/first-static-completion-wakes-only-diagnostics", wake == 1 && pendingReinitDevice.Journal.SequenceEqual(new string[1] { "Apply" }));
			RgbFamily[] values = Enum.GetValues<RgbFamily>();
			for (int num = 0; num < values.Length; num++)
			{
				RgbFamily family = values[num];
				RuntimeFixtureDevice runtimeFixtureDevice = new RuntimeFixtureDevice("runtime:" + family, family);
				RgbHostDevice rgbHostDevice2 = new RgbHostDevice(runtimeFixtureDevice, lane, clock);
				rgbHostDevice2.ApplyInBurst(Frame(11L, streaming: false, 1L));
				Capture(rgbHostDevice2);
				t.Check("runtime-evidence/all-families-" + family, kept.TryGetValue("support/runtime:latest:" + rgbHostDevice2.Id, out string value) && value.Contains("driver_outcome=CompletedChanged") && value.Contains("apply_returned=1") && runtimeFixtureDevice.Applies == 1);
			}
			RuntimeFixtureDevice runtimeFixtureDevice2 = new RuntimeFixtureDevice("runtime:fault", RgbFamily.AuraUsb);
			RgbHostDevice rgbHostDevice3 = new RgbHostDevice(runtimeFixtureDevice2, lane, clock)
			{
				EngineWake = () =>
				{
					wake++;
				}
			};
			runtimeFixtureDevice2.Result = RgbFrameOutcome.Partial;
			rgbHostDevice3.ApplyInBurst(Frame(12L, streaming: false, 1L));
			Capture(rgbHostDevice3);
			string text2 = kept["support/runtime:failure:" + rgbHostDevice3.Id];
			t.Check("runtime-evidence/actual-partial-is-retained-as-failure", text2.Contains("output_revision=12") && text2.Contains("driver_outcome=Partial") && failures.Contains(text2));
			runtimeFixtureDevice2.Result = RgbFrameOutcome.CompletedChanged;
			clock.Advance(500L);
			rgbHostDevice3.ApplyInBurst(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 13L,
				FrameSequence = 2L,
				PublishSequence = 22L
			});
			Capture(rgbHostDevice3);
			clock.Advance(500L);
			rgbHostDevice3.ApplyInBurst(Frame(14L, streaming: false, 1L));
			Capture(rgbHostDevice3);
			clock.Advance(5000L);
			rgbHostDevice3.ApplyInBurst(Frame(14L, streaming: true, 100L));
			Capture(rgbHostDevice3);
			t.Check("runtime-evidence/first-failure-survives-later-success", kept["support/runtime:failure:" + rgbHostDevice3.Id] == text2);
			t.Check("runtime-evidence/short-off-and-static-survive-animation", kept["support/runtime:off:" + rgbHostDevice3.Id].Contains("output_revision=13") && kept["support/runtime:static:" + rgbHostDevice3.Id].Contains("output_revision=14") && kept["support/runtime:latest:" + rgbHostDevice3.Id].Contains("frame_seq=100"));
			runtimeFixtureDevice2.Result = RgbFrameOutcome.Failed;
			clock.Advance(5000L);
			rgbHostDevice3.ApplyInBurst(Frame(21L, streaming: false, 1L));
			Capture(rgbHostDevice3);
			runtimeFixtureDevice2.Result = RgbFrameOutcome.CompletedChanged;
			clock.Advance(500L);
			rgbHostDevice3.ApplyInBurst(Frame(22L, streaming: false, 1L));
			Capture(rgbHostDevice3);
			t.Check("runtime-evidence/latest-failure-updates-without-losing-original", kept["support/runtime:failure:" + rgbHostDevice3.Id].Contains("output_revision=21") && failures.Contains(text2) && kept["support/runtime:latest:" + rgbHostDevice3.Id].Contains("output_revision=22"));
			RuntimeFixtureDevice runtimeFixtureDevice3 = new RuntimeFixtureDevice("runtime:broken-sink", RgbFamily.AuraUsb)
			{
				Result = RgbFrameOutcome.Failed
			};
			RgbHostDevice rgbHostDevice4 = new RgbHostDevice(runtimeFixtureDevice3, lane, clock);
			rgbHostDevice4.ApplyInBurst(Frame(23L, streaming: false, 1L));
			long num2 = RgbFieldLog.MaybeRuntime(clock.NowMs, new RgbHostDevice[1] { rgbHostDevice4 }, (string _, string _, bool _) =>
			{
				throw new InvalidOperationException("broken sink");
			});
			clock.Advance(5000L);
			Capture(rgbHostDevice4);
			t.Check("runtime-evidence/broken-diagnostic-sink-is-contained-and-original-retried", num2 <= clock.NowMs && kept["support/runtime:first:" + rgbHostDevice4.Id].Contains("output_revision=23") && kept["support/runtime:failure:" + rgbHostDevice4.Id].Contains("output_revision=23") && runtimeFixtureDevice3.Applies == 1);
			RuntimeFixtureDevice runtimeFixtureDevice4 = new RuntimeFixtureDevice("runtime:broken-wake", RgbFamily.AuraUsb);
			RgbHostDevice rgbHostDevice5 = new RgbHostDevice(runtimeFixtureDevice4, lane, clock)
			{
				EngineWake = () =>
				{
					throw new InvalidOperationException("broken diagnostic wake");
				}
			};
			rgbHostDevice5.ApplyInBurst(Frame(24L, streaming: false, 1L));
			Capture(rgbHostDevice5);
			t.Check("runtime-evidence/broken-diagnostic-wake-does-not-fault-apply", runtimeFixtureDevice4.Applies == 1 && runtimeFixtureDevice4.Ends == 1 && kept["support/runtime:latest:" + rgbHostDevice5.Id].Contains("driver_outcome=CompletedChanged") && !kept.ContainsKey("support/runtime:failure:" + rgbHostDevice5.Id));
			clock.Advance(1L);
			rgbHostDevice5.ApplyInBurst(Frame(25L, streaming: false, 1L));
			RgbFieldLog.MaybeRuntime(clock.NowMs, new RgbHostDevice[1] { rgbHostDevice5 }, Keep, force: true);
			t.Check("runtime-evidence/final-flush-uses-real-time-without-another-apply", kept["support/runtime:latest:" + rgbHostDevice5.Id].Contains("output_revision=25") && kept["support/runtime:latest:" + rgbHostDevice5.Id].Contains("at_ms=" + clock.NowMs) && runtimeFixtureDevice4.Applies == 2);
			RgbFrameOutcome[] array = new RgbFrameOutcome[3]
			{
				RgbFrameOutcome.Held,
				RgbFrameOutcome.Deferred,
				RgbFrameOutcome.Unknown
			};
			for (int num = 0; num < array.Length; num++)
			{
				RgbFrameOutcome result = array[num];
				RgbHostDevice rgbHostDevice6 = new RgbHostDevice(new RuntimeFixtureDevice("runtime:not-failure:" + result, RgbFamily.AuraUsb)
				{
					Result = result
				}, lane, clock);
				rgbHostDevice6.ApplyInBurst(Frame(15L, streaming: false, 1L));
				Capture(rgbHostDevice6);
				t.Check("runtime-evidence/" + result.ToString() + "-is-not-fabricated-failure", !kept.ContainsKey("support/runtime:failure:" + rgbHostDevice6.Id));
			}
			string[] array2 = new string[4] { "begin", "reinit", "apply", "end" };
			string error;
			foreach (string text3 in array2)
			{
				RuntimeFixtureDevice runtimeFixtureDevice5 = new RuntimeFixtureDevice("runtime:throws:" + text3, RgbFamily.AuraUsb)
				{
					ThrowStage = text3
				};
				RgbHostDevice rgbHostDevice7 = new RgbHostDevice(runtimeFixtureDevice5, lane, clock);
				if (text3 == "reinit")
				{
					rgbHostDevice7.Reinit(RgbReinitReason.Takeover);
				}
				bool flag = false;
				try
				{
					rgbHostDevice7.ApplyInBurst(Frame(16L, streaming: false, 1L));
				}
				catch (InvalidOperationException)
				{
					flag = true;
				}
				Capture(rgbHostDevice7);
				error = text3 switch
				{
					"begin" => "PortBeginException", 
					"reinit" => "ReinitException", 
					"apply" => "ApplyException", 
					_ => "PortEndException", 
				};
				string text4 = error;
				string text5 = kept["support/runtime:failure:" + rgbHostDevice7.Id];
				t.Check("runtime-evidence/exception-" + text3 + "-preserved-at-correct-stage", flag && text5.Contains("stage=" + text4) && text5.Contains("exception=InvalidOperationException") && !text5.Contains("private failure text"));
				t.Check("runtime-evidence/exception-" + text3 + "-retains-original-hresult", text5.Contains("exception_hr=" + new InvalidOperationException().HResult.ToString("X8")));
				t.Check("runtime-evidence/exception-" + text3 + "-retains-actual-return-boundary", text5.Contains("apply_returned=" + ((text3 == "end") ? 1 : 0)) && runtimeFixtureDevice5.Ends == ((!(text3 == "begin")) ? 1 : 0));
			}
			RuntimeFixtureDevice runtimeFixtureDevice6 = new RuntimeFixtureDevice("runtime:reinit", RgbFamily.AuraUsb);
			RgbHostDevice rgbHostDevice8 = new RgbHostDevice(runtimeFixtureDevice6, lane, clock);
			rgbHostDevice8.Reinit(RgbReinitReason.Takeover);
			rgbHostDevice8.Reinit(RgbReinitReason.Resume);
			rgbHostDevice8.Reinit(RgbReinitReason.Resume);
			Capture(rgbHostDevice8);
			t.Check("runtime-evidence/queued-reinit-not-described-as-executed", runtimeFixtureDevice6.Reinits.Count == 0 && kept["support/runtime:summary:" + rgbHostDevice8.Id].Contains("reinit_requested=3 reinit_returned=0"));
			rgbHostDevice8.ApplyInBurst(Frame(17L, streaming: false, 1L));
			clock.Advance(500L);
			Capture(rgbHostDevice8);
			t.Check("runtime-evidence/reinit-request-and-coalesced-return-distinct", runtimeFixtureDevice6.Reinits.SequenceEqual(new RgbReinitReason[2]
			{
				RgbReinitReason.Resume,
				RgbReinitReason.Takeover
			}) && kept["support/runtime:summary:" + rgbHostDevice8.Id].Contains("reinit_requested=3 reinit_returned=2"));
			RuntimeFixtureDevice inner = new RuntimeFixtureDevice("runtime:stream", RgbFamily.AuraUsb);
			RgbHostDevice stream = new RgbHostDevice(inner, lane, clock);
			int streamWakes = 0;
			stream.EngineWake = () =>
			{
				streamWakes++;
			};
			stream.ApplyInBurst(Frame(18L, streaming: true, 1L));
			Capture(stream);
			string text6 = kept["support/runtime:latest:" + stream.Id];
			for (int num3 = 2; num3 < 102; num3++)
			{
				clock.Advance(1L);
				stream.ApplyInBurst(Frame(18L, streaming: true, num3));
				Capture(stream);
			}
			t.Check("runtime-evidence/stream-has-no-per-frame-wake-or-format", streamWakes == 1 && kept["support/runtime:latest:" + stream.Id] == text6);
			clock.Advance(5000L);
			Capture(stream);
			t.Check("runtime-evidence/stream-latest-summary-is-bounded-and-current", kept["support/runtime:latest:" + stream.Id].Contains("frame_seq=101") && kept.Where((KeyValuePair<string, string> k) => k.Key.EndsWith(":" + stream.Id, StringComparison.Ordinal)).All((KeyValuePair<string, string> k) => k.Value.Length <= 1000));
			RuntimeFixtureDevice runtimeFixtureDevice7 = new RuntimeFixtureDevice("runtime:held", RgbFamily.AuraUsb);
			RgbHostDevice rgbHostDevice9 = new RgbHostDevice(runtimeFixtureDevice7, lane, clock)
			{
				Yielded = true
			};
			rgbHostDevice9.ApplyInBurst(Frame(19L, streaming: false, 1L));
			Capture(rgbHostDevice9);
			t.Check("runtime-evidence/host-held-output-has-reason-and-no-apply", runtimeFixtureDevice7.Applies == 0 && kept["support/runtime:latest:" + rgbHostDevice9.Id].Contains("gate=Yielded") && !kept.ContainsKey("support/runtime:failure:" + rgbHostDevice9.Id));
			RuntimeFixtureDevice runtimeFixtureDevice8 = new RuntimeFixtureDevice("runtime:deferred", RgbFamily.AuraUsb);
			RgbHostDevice rgbHostDevice10 = new RgbHostDevice(runtimeFixtureDevice8, lane, clock, () => true);
			rgbHostDevice10.ApplyInBurst(Frame(20L, streaming: false, 1L));
			Capture(rgbHostDevice10);
			t.Check("runtime-evidence/host-deferred-output-preserves-cause", runtimeFixtureDevice8.Applies == 0 && kept["support/runtime:latest:" + rgbHostDevice10.Id].Contains("gate=NvDeferred") && kept["support/runtime:latest:" + rgbHostDevice10.Id].Contains("driver_outcome=Deferred"));
			World world = new World();
			SimHidBackend simHidBackend = world.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
			world.Start();
			world.Lease();
			int capturedByEngine = 0;
			world.Host.FieldLog.RuntimeEvidenceSinkForTest = (string key, string line, bool failure) =>
			{
				capturedByEngine++;
				Keep(key, line, failure);
			};
			world.Host.Rescan(out error);
			world.Pump();
			t.Check("runtime-evidence/static-integration-identity-positive-control", simHidBackend.OutputLog.Count == 2 && world.Host.Engine.Devices.Count == 1, "packets=" + simHidBackend.OutputLog.Count + " devices=" + world.Host.Engine.Devices.Count);
			RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
			rgbSceneDto.PowerFx = "none";
			int num4 = capturedByEngine;
			world.Host.Apply(rgbSceneDto, out RgbStatusDto status, out error);
			world.Pump();
			int count = simHidBackend.OutputLog.Count;
			long revision = world.Host.Revision;
			world.Run(10000, 100);
			t.Check("runtime-evidence/static-diagnostic-deadlines-send-zero-extra-packets", count > 2 && simHidBackend.OutputLog.Count == count && world.Host.Revision == revision && capturedByEngine > num4, "packets=" + count + "->" + simHidBackend.OutputLog.Count + " revision=" + revision + "->" + world.Host.Revision + " snapshots=" + num4 + "->" + capturedByEngine);
			RgbSceneDto rgbSceneDto2 = Scene("static", "#000000", 100, 50, null, 0L);
			rgbSceneDto2.On = false;
			rgbSceneDto2.PowerFx = "none";
			num4 = capturedByEngine;
			world.Host.Apply(rgbSceneDto2, out status, out error);
			world.Pump();
			int count2 = simHidBackend.OutputLog.Count;
			revision = world.Host.Revision;
			world.Run(10000, 100);
			t.Check("runtime-evidence/off-diagnostic-deadlines-send-zero-extra-packets", count2 > count && simHidBackend.OutputLog.Count == count2 && world.Host.Revision == revision && capturedByEngine > num4, "packets=" + count2 + "->" + simHidBackend.OutputLog.Count + " revision=" + revision + "->" + world.Host.Revision + " snapshots=" + num4 + "->" + capturedByEngine);
			world.Host.Stop();
		}
		void Capture(RgbHostDevice device)
		{
			RgbFieldLog.MaybeRuntime(clock.NowMs, new RgbHostDevice[1] { device }, Keep);
		}
		static RgbOutput Frame(long rev, bool streaming = false, long sequence = 1L)
		{
			return new RgbOutput
			{
				Kind = RgbOutputKind.Frame,
				Frame = new Rgb8[1]
				{
					new Rgb8(byte.MaxValue, 0, 0)
				},
				Revision = rev,
				Streaming = streaming,
				FrameSequence = sequence,
				PublishSequence = sequence + 20
			};
		}
		void Keep(string key, string line, bool failure)
		{
			kept[key] = line;
			if (failure)
			{
				failures.Add(line);
			}
		}
	}

	private void SupportEvidenceDiagnostics(RgbTest t)
	{
		SmbiosInfo smbiosInfo = new SmbiosInfo("Gigabyte\r\n", "B660\"TEST", Array.Empty<SmbiosMemory>())
		{
			BiosVendor = "AMI",
			BiosVersion = "F32",
			BiosReleaseDate = "10/01/2026",
			BoardRevision = "1.2"
		};
		string text = RgbHost.PlatformEvidenceLine(smbiosInfo);
		t.Check("support/platform-cached-bios-and-board-revision", text.Contains("bios_version=\"F32\"") && text.Contains("bios_vendor=\"AMI\"") && text.Contains("bios_date=\"10/01/2026\"") && text.Contains("board_revision=\"1.2\"") && text.Contains("additional_io=0") && !text.Contains('\n') && !text.Contains("B660\""));
		SmbiosInfo smbios = smbiosInfo with
		{
			BiosVendor = new string('x', 500),
			BiosVersion = new string('y', 500),
			BiosReleaseDate = new string('z', 500),
			BoardRevision = new string('q', 500)
		};
		t.Check("support/platform-fields-bounded", RgbHost.PlatformEvidenceLine(smbios).Length <= 1024);
		World world = new World();
		RgbSceneDto rgbSceneDto = Scene("wave", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.PowerFx = "none";
		world.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world.Start();
		world.Lease();
		CohortFixtureDevice cohortFixtureDevice = new CohortFixtureDevice("support-ram", world.C, world.Host.Hold);
		RgbHostDevice rgbHostDevice = new RgbHostDevice(cohortFixtureDevice, world.Host.SmbusLane, world.C);
		world.Host.Engine.EnqueueRegister(rgbHostDevice, null, "simulated-support");
		world.Pump();
		t.Check("support/non-asus-fixture-has-real-render-and-output", rgbHostDevice.PlanScene != null && cohortFixtureDevice.Outputs.Count > 0);
		Dictionary<string, string> states = new Dictionary<string, string>(StringComparer.Ordinal);
		int writes = 0;
		rgbHostDevice.PlanLogPending = true;
		rgbHostDevice.NextPlanLogMs = long.MaxValue;
		RgbFieldLog.MaybePlan(rgbHostDevice, 1L, State);
		t.Check("support/non-asus-retains-scene-and-real-zone-topology", rgbHostDevice.Family == RgbFamily.EneDram && writes == 3 && states["render_scene_" + rgbHostDevice.Id].Contains("ram on=1") && states["topology_" + rgbHostDevice.Id].Contains("RamStick:0") && states["topology_" + rgbHostDevice.Id].Contains("physical_wiring=unknown"));
		for (int i = 2; i < 100; i++)
		{
			RgbFieldLog.MaybePlan(rgbHostDevice, i, State);
		}
		t.Eq("support/unchanged-non-asus-context-does-not-flood", 3, writes);
		RgbFieldLog rgbFieldLog = new RgbFieldLog();
		Dictionary<string, string> evidence = new Dictionary<string, string>();
		int samples = 0;
		RgbHostDevice[] devices = new RgbHostDevice[1] { rgbHostDevice };
		RgbHostLane[] lanes = new RgbHostLane[1] { world.Host.SmbusLane };
		int count = cohortFixtureDevice.Outputs.Count;
		int num = RgbSelftestRunner.Capture.Count("stats policy=support-test");
		rgbFieldLog.MaybeStats(0L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		rgbFieldLog.MaybeStats(4999L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		t.Check("support/early-stats-waits-for-real-sample-window", samples == 0);
		rgbFieldLog.MaybeStats(5000L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		t.Check("support/early-stats-retains-device-and-lane-with-no-io", samples == 2 && evidence["support/performance:device:" + rgbHostDevice.Id].Contains("accepted_changed=") && evidence["support/performance:lane:smbus"].Contains("devices=1") && cohortFixtureDevice.Outputs.Count == count && RgbSelftestRunner.Capture.Count("stats policy=support-test") == num);
		for (int j = 5001; j < 6000; j++)
		{
			rgbFieldLog.MaybeStats(j, streaming: true, force: false, devices, lanes, "support-test", Keep);
		}
		t.Eq("support/early-stats-only-once-per-stream-start", 2, samples);
		rgbFieldLog.MaybeStats(7000L, streaming: false, force: false, devices, lanes, "support-test", Keep);
		rgbFieldLog.MaybeStats(9000L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		rgbFieldLog.MaybeStats(13999L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		t.Eq("support/resumed-stats-has-a-fresh-window", 2, samples);
		rgbFieldLog.MaybeStats(14000L, streaming: true, force: false, devices, lanes, "support-test", Keep);
		t.Eq("support/resumed-stats-captures-cached-counters", 4, samples);
		world.Host.Stop();
		RequestAndDiscoveryEvidence(t);
		void Keep(string key, string value)
		{
			evidence[key] = value;
			samples++;
		}
		void State(string key, string value)
		{
			states[key] = value;
			writes++;
		}
	}

	private void RequestAndDiscoveryEvidence(RgbTest t)
	{
		World w = new World();
		SimHidBackend simHidBackend = w.AddAura(6822, "{11111111-2222-3333-4444-555555555555}");
		w.Start();
		w.Lease();
		t.Check("support/intent-invalid-rescan-has-receipt-with-zero-io", !w.Host.Rescan(7, out string error) && error == "bad_value" && w.Hid.OpenCount == 0 && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("intent operation=rescan") && l.Contains("result=rejected reason=bad_value") && l.Contains("physical_output=not_verified")));
		t.Check("support/intent-queued-is-not-physical-completion", w.Host.Rescan(out string error2) && w.Hid.OpenCount == 0 && simHidBackend.OutputLog.Count == 0 && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("intent operation=rescan") && l.Contains("result=queued")));
		w.Pump();
		t.Check("support/discovery-real-pass-boundaries-and-no-false-output-proof", w.Hid.OpenCount == 1 && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=hid") && l.Contains("edge=begin")) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=hid") && l.Contains("edge=end") && l.Contains("enumeration_complete=1") && l.Contains("physical_output=not_verified")));
		t.Check("support/asus-route-label-matches-direct-code", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("asus route family=AuraUsb route=direct sdk=disabled")) && !RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("ownership=unified_sdk")));
		int count = simHidBackend.OutputLog.Count;
		t.Check("support/rescan-throttle-retained-with-no-extra-io", !w.Host.Rescan(out string error3) && error3 == "rate_limited" && simHidBackend.OutputLog.Count == count && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("result=rejected reason=rate_limited")));
		RgbSceneDto rgbSceneDto = Scene("static", "#ff0000", 100, 50, null, 0L);
		rgbSceneDto.PowerFx = "none";
		w.Host.Apply(rgbSceneDto, out RgbStatusDto _, out error2);
		t.Check("support/accepted-scene-commit-is-distinct-from-output-proof", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("intent operation=apply") && l.Contains("scene_committed=1 committed_rev=" + w.Host.Revision) && l.Contains("physical_output=not_verified")));
		w.Host.Stop();
		t.Check("support/stop-records-native-owner-completion-separately", simHidBackend.Disposed && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("host stop engine_stopped=1 all_lanes_stopped=1") && l.Contains("physical_output=not_verified")));
		World world = new World();
		world.Host = RgbHost.CreateForTest(new RgbHostDeps
		{
			Clock = world.C,
			Store = world.Store,
			Smbios = () => OwnerSmbios,
			HidFactory = () =>
			{
				throw new InvalidOperationException("private-path-never-export");
			},
			Conflicts = world.Conflicts,
			Kill = world.Kill,
			Breaker = world.Breaker
		});
		world.Lease();
		world.Host.Rescan(out error2);
		world.Pump();
		t.Check("support/discovery-original-exception-and-stage-retained", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=hid") && l.Contains("edge=error") && l.Contains("phase=backend") && l.Contains("error=InvalidOperationException") && l.Contains("hr=")) && !RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("private-path-never-export")));
		t.Check("support/discovery-error-is-not-completed-enumeration", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=hid") && l.Contains("edge=end") && l.Contains("state=error") && l.Contains("enumeration_complete=0") && l.Contains("errors=1")));
		world.Host.Stop();
		World world2 = new World();
		world2.Start();
		world2.Host.Discovery.SmbusPassComplete = true;
		world2.Host.Discovery.BeginPass();
		world2.Host.Discovery.SmbusPass();
		t.Check("support/current-pass-cannot-inherit-completion-from-older-scan", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=smbus") && l.Contains("edge=end phase=consent_gate") && l.Contains("enumeration_complete=0")));
		world2.Host.Stop();
		new RgbDiscoveryEvidence().Begin("clock-fixture", new DiagnosticFaultClock(), allowed: true, killed: false, consent: false).End("fixture", 0, allowed: true, complete: true);
		t.Check("support/diagnostic-clock-failure-cannot-abort-discovery", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("discovery bus=clock-fixture") && l.Contains("edge=end") && l.Contains("elapsed_ms=unknown")));
	}

	private static void RespondZ590(SimHidBackend usb, string fw = "AULA3-AR32-0207")
	{
		usb.OnOutput = (byte[] packet) =>
		{
			if (packet[1] == 130)
			{
				usb.InputQueue.Enqueue(FwReply(fw));
			}
			if (packet[1] == 176)
			{
				byte[] array = new byte[65];
				array[0] = 236;
				array[1] = 48;
				Convert.FromHexString("1E9F02010000783C00010000783C0000000000000000000000000004060201F400000000000000000000000000000000000000000000000000000000").CopyTo(array, 4);
				usb.InputQueue.Enqueue(array);
			}
		};
	}

	private static (World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) UsbWorld()
	{
		RecoveryBackend reset = new RecoveryBackend();
		RecoveryEnumerator hid = null;
		(World W, SimHidBackend Usb) pair = DirectRefreshWorld((World w) =>
		{
			hid = new RecoveryEnumerator(w.Hid);
			w.HidOverride = hid;
			w.UsbRecoveryFactory = () => reset;
		});
		reset.After = () =>
		{
			hid.Returned = new SimHidBackend(pair.W.T, pair.Usb.Info);
			RespondZ590(hid.Returned);
		};
		return (W: pair.W, Old: pair.Usb, Reset: reset, Hid: hid);
	}

	private void UsbRecoverySafety(RgbTest t)
	{
		(World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) a = UsbWorld();
		RgbHostDevice rgbHostDevice = a.W.Dev("aura:19af:0");
		t.Check("usb-recovery/exact-profile-offer-without-io", a.W.Host.Status(null).UsbRecoveryAvailable && a.Reset.Calls == 0);
		a.W.Host.Rescan(out string error);
		a.W.Pump();
		t.Eq("usb-recovery/ordinary-rescan-never-cycles", 0, a.Reset.Calls);
		t.Check("usb-recovery/click-queues-only", a.W.Host.Rescan(2, out error) && a.Reset.Calls == 0 && a.W.Host.UsbRecovery.State == "queued");
		t.Check("usb-recovery/duplicate-click-is-busy", !a.W.Host.Rescan(2, out string error2) && error2 == "busy");
		a.Reset.Before = () =>
		{
			t.Check("usb-recovery/all-workers-fenced-before-native", a.W.Host.Lanes.All((RgbHostLane l) => l.UsbRecoveryParked));
			t.Check("usb-recovery/old-handle-lives-until-identity-and-receipt", !a.Old.Disposed);
			t.Check("usb-recovery/crash-marker-armed-before-native", a.W.Breaker.IoMarks > 1);
		};
		a.W.Host.Apply(Scene("static", "#0000ff", 100, 50, null, 0L), out RgbStatusDto _, out error);
		a.W.Pump();
		RgbStatusDto rgbStatusDto = a.W.Host.Status(null);
		t.Check("usb-recovery/cycle-once-reidentify-fresh-instance", a.Reset.Cycles == 1 && a.Old.Disposed && rgbStatusDto.UsbRecoveryState == "rediscovered" && a.W.Dev(rgbHostDevice.Id) != rgbHostDevice);
		t.Check("usb-recovery/latest-static-frame-replayed", a.Hid.Returned.OutputLog.Any((byte[] array4) => array4[1] == 64 && array4[5] == 0 && array4[6] == 0 && array4[7] == byte.MaxValue));
		t.Check("usb-recovery/all-workers-resume-after-confirmed-completion", !a.W.Host.UsbRecoveryFenced && a.W.Host.Lanes.All((RgbHostLane l) => !l.UsbRecoveryParked));
		t.Check("usb-recovery/explicit-attempt-budget-preserved", !rgbStatusDto.UsbRecoveryAvailable && !a.W.Host.Rescan(2, out string error3) && error3 == "recovery_exhausted" && a.Reset.Cycles == 1);
		a.W.Host.Stop();
		HidCandidate info = a.Old.Info;
		t.Check("usb-recovery/descriptor-positive-control", RgbUsbRecoveryIdentity.Allowed(info));
		int num = 0;
		HidCandidate[] array = new HidCandidate[10]
		{
			info with
			{
				Vid = 5218
			},
			info with
			{
				Pid = 6822
			},
			info with
			{
				Interface = 1
			},
			info with
			{
				UsagePage = 1
			},
			info with
			{
				Usage = 1
			},
			info with
			{
				InputLen = 64
			},
			info with
			{
				OutputLen = 64
			},
			info with
			{
				FeatureLen = 65
			},
			info with
			{
				ContainerId = ""
			},
			info with
			{
				Path = "invalid"
			}
		};
		foreach (HidCandidate c in array)
		{
			t.Check("usb-recovery/descriptor-refuses-" + num++, !RgbUsbRecoveryIdentity.Allowed(c));
		}
		t.Check("usb-recovery/changed-path-same-physical-accepted", RgbUsbRecoveryIdentity.SamePhysical(info, info with
		{
			Path = info.Path.Replace("7&", "8&")
		}));
		t.Check("usb-recovery/different-physical-or-serial-rejected", !RgbUsbRecoveryIdentity.SamePhysical(info, info with
		{
			ContainerId = "{66666666-7777-8888-9999-aaaaaaaaaaaa}"
		}) && !RgbUsbRecoveryIdentity.SamePhysical(info with
		{
			Serial = "one"
		}, info with
		{
			Serial = "two"
		}));
		string[] array2 = new string[12]
		{
			"owner", "unknown-owner", "native", "game", "lease", "removed", "kill", "power", "cycle-error", "missing",
			"changed-fw", "stop"
		};
		bool flag;
		foreach (string text in array2)
		{
			(World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) b = UsbWorld();
			RgbHostDevice rgbHostDevice2 = b.W.Dev("aura:19af:0");
			b.W.Host.Rescan(2, out error);
			switch (text)
			{
			case "owner":
				b.W.Conflicts.Services.Add("LightingService");
				break;
			case "unknown-owner":
				b.W.Conflicts.Complete = false;
				break;
			case "native":
				b.W.NativeIoState.MarkUnsettled();
				break;
			case "game":
				b.W.Lease(game: true);
				break;
			case "lease":
				b.W.C.Advance(20000L);
				break;
			case "removed":
				rgbHostDevice2.Removed = true;
				break;
			case "kill":
				b.W.Kill.NoHid = true;
				b.W.Host.RefreshKillSwitches();
				break;
			case "power":
				b.Reset.Before = () =>
				{
					b.W.Host.Lifecycle(2, null, out RgbStatusDto _, out string _);
				};
				break;
			case "cycle-error":
				b.Reset.Failure = "usb_cycle_failed";
				break;
			case "missing":
				b.Reset.After = () =>
				{
					b.Hid.Missing = true;
				};
				break;
			case "changed-fw":
				b.Reset.After = () =>
				{
					b.Hid.Returned = new SimHidBackend(b.W.T, b.Old.Info);
					RespondZ590(b.Hid.Returned, "AULA3-AR32-0309");
				};
				break;
			case "stop":
				b.W.Host.Stop();
				break;
			}
			b.W.Pump();
			switch (text)
			{
			case "cycle-error":
			case "missing":
			case "changed-fw":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			bool flag2 = flag;
			t.Eq("usb-recovery/" + text + "-cycle-admission", flag2 ? 1 : 0, b.Reset.Cycles);
			if (text != "stop")
			{
				t.Check("usb-recovery/" + text + "-failure-visible", b.W.Host.UsbRecovery.State == "failed");
			}
			switch (text)
			{
			case "owner":
			case "lease":
			case "power":
			case "game":
			case "kill":
			case "unknown-owner":
			case "native":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				t.Check("usb-recovery/" + text + "-does-not-close-old-handle", !b.Old.Disposed);
			}
			if (text == "native")
			{
				t.Check("usb-recovery/uncertain-native-keeps-fence", b.W.Host.UsbRecoveryFenced && b.W.Host.Lanes.All((RgbHostLane l) => l.UsbRecoveryParked));
				b.W.Host.OnPower(RgbPowerEvent.Resume);
				b.W.Pump();
				t.Check("usb-recovery/resume-cannot-release-uncertain-usb-fence", b.W.Host.UsbRecoveryFenced && b.W.Host.Lanes.All((RgbHostLane l) => l.UsbRecoveryParked));
			}
			if (flag2)
			{
				t.Check("usb-recovery/" + text + "-cannot-reuse-old-port", b.Old.Disposed && !b.W.Host.Engine.Devices.Contains(rgbHostDevice2));
			}
			b.W.Host.Stop();
		}
		(World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) cancelled = UsbWorld();
		cancelled.Reset.Before = () =>
		{
			cancelled.W.Host.Lifecycle(2, null, out RgbStatusDto status2, out string error4);
			cancelled.W.Host.Lifecycle(3, null, out status2, out error4);
		};
		cancelled.W.Host.Rescan(2, out error);
		cancelled.W.Pump();
		t.Check("usb-recovery/shutdown-cancel-fences-old-intent-without-parking-leak", cancelled.Reset.Cycles == 0 && cancelled.W.Host.UsbRecovery.Error == "admission_changed" && cancelled.W.Host.Lanes.All((RgbHostLane l) => !l.UsbRecoveryParked && !l.PowerParked));
		cancelled.W.Host.Stop();
		(World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) arrived = UsbWorld();
		arrived.W.Host.Discovery.ExhaustRevivesForTest("aura:19af:0");
		Action afterCycle = arrived.Reset.After;
		arrived.Reset.After = () =>
		{
			arrived.W.Arrival.Fire(arrived.Old.Info.Path, arrived: false);
			arrived.W.Arrival.Fire(arrived.Old.Info.Path, arrived: true);
			afterCycle();
		};
		arrived.W.Host.Rescan(2, out error);
		arrived.W.Pump();
		RgbTest rgbTest = t;
		RgbHostDevice rgbHostDevice3 = arrived.W.Dev("aura:19af:0");
		if (rgbHostDevice3 != null && !rgbHostDevice3.Removed)
		{
			DeviceHealthState health = rgbHostDevice3.Health;
			if ((uint)(health - 1) <= 1u)
			{
				flag = true;
				goto IL_0ec0;
			}
		}
		flag = false;
		goto IL_0ec0;
		IL_0ec0:
		rgbTest.Check("usb-recovery/own-usb-arrivals-do-not-mark-replacement-lost", flag && arrived.W.Host.UsbRecovery.State == "rediscovered" && arrived.Hid.Returned.OutputLog.Any((byte[] array4) => array4[1] == 64));
		arrived.W.Arrival.Fire(arrived.Old.Info.Path, arrived: false);
		arrived.W.Pump();
		t.Check("usb-recovery/later-real-removal-is-preserved", arrived.W.Dev("aura:19af:0").Health == DeviceHealthState.Lost);
		arrived.W.Host.Stop();
		(World, SimHidBackend, RecoveryBackend, RecoveryEnumerator) tuple = UsbWorld();
		tuple.Item1.Arrival.Fire(tuple.Item2.Info.Path, arrived: false);
		t.Check("usb-recovery/queued-removal-was-healthy-at-click", tuple.Item1.Host.Rescan(2, out error));
		tuple.Item1.Pump();
		t.Check("usb-recovery/queued-removal-never-enters-native-backend", tuple.Item3.Calls == 0 && tuple.Item3.Cycles == 0);
		RgbTest rgbTest2 = t;
		int ok;
		if (!tuple.Item2.Disposed)
		{
			RgbUsbRecoveryOutcome usbRecovery = tuple.Item1.Host.UsbRecovery;
			ok = (((object)usbRecovery != null && usbRecovery.State == "failed" && usbRecovery.Error == "admission_changed") ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		rgbTest2.Check("usb-recovery/queued-removal-keeps-old-handle-and-reports-admission", (byte)ok != 0);
		t.Check("usb-recovery/queued-removal-releases-settled-fences", !tuple.Item1.Host.UsbRecoveryFenced && tuple.Item1.Host.Lanes.All((RgbHostLane l) => !l.UsbRecoveryParked));
		tuple.Item1.Host.Stop();
		bool[] array3 = new bool[2] { false, true };
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			bool removeDuringRecovery = array3[num2];
			(World W, SimHidBackend Old, RecoveryBackend Reset, RecoveryEnumerator Hid) changedPath = UsbWorld();
			changedPath.W.Host.Discovery.ExhaustRevivesForTest("aura:19af:0");
			HidCandidate replacementInfo = changedPath.Old.Info with
			{
				Path = changedPath.Old.Info.Path.Replace("7&", "8&")
			};
			t.Check("usb-recovery/changed-path-fixture-is-distinct-" + removeDuringRecovery, replacementInfo.Path != changedPath.Old.Info.Path);
			changedPath.Reset.After = () =>
			{
				changedPath.Hid.Returned = new SimHidBackend(changedPath.W.T, replacementInfo);
				RespondZ590(changedPath.Hid.Returned);
				changedPath.W.Arrival.Fire(replacementInfo.Path, arrived: true);
				if (removeDuringRecovery)
				{
					changedPath.W.Arrival.Fire(replacementInfo.Path, arrived: false);
				}
			};
			changedPath.W.Host.Rescan(2, out error);
			changedPath.W.Pump();
			rgbTest = t;
			error = "usb-recovery/changed-path-arrival-reconciled-with-real-removal-" + removeDuringRecovery;
			RgbHostDevice rgbHostDevice4 = changedPath.W.Dev("aura:19af:0");
			flag = rgbHostDevice4 != null && rgbHostDevice4.HidPath == replacementInfo.Path;
			if (flag)
			{
				bool flag3;
				if (removeDuringRecovery)
				{
					flag3 = rgbHostDevice4.Health == DeviceHealthState.Lost;
				}
				else
				{
					DeviceHealthState health = rgbHostDevice4.Health;
					bool flag4 = (uint)(health - 1) <= 1u;
					flag3 = flag4;
				}
				flag = flag3;
			}
			rgbTest.Check(error, flag);
			changedPath.W.Arrival.Fire(replacementInfo.Path, arrived: false);
			changedPath.W.Pump();
			t.Check("usb-recovery/changed-path-later-unplug-preserved-" + removeDuringRecovery, changedPath.W.Dev("aura:19af:0").Health == DeviceHealthState.Lost);
			changedPath.W.Host.Stop();
		}
		(World, SimHidBackend, RecoveryBackend, RecoveryEnumerator) tuple2 = UsbWorld();
		RgbHostLane lane = tuple2.Item1.Dev("aura:19af:0").Lane;
		ManualResetEventSlim acquired = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				Task task = Task.Run(() =>
				{
					using (lane.TryEnterExclusivePump(1000))
					{
						acquired.Set();
						release.Wait();
					}
				});
				acquired.Wait();
				tuple2.Item1.Host.Rescan(2, out error);
				tuple2.Item1.Host.Engine.Step();
				t.Check("usb-recovery/active-worker-prevents-cycle-and-close", tuple2.Item3.Cycles == 0 && !tuple2.Item2.Disposed && tuple2.Item1.Host.UsbRecovery.Error == "worker_busy");
				release.Set();
				task.GetAwaiter().GetResult();
				tuple2.Item1.Host.Stop();
				UsbControlSafety(t);
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (acquired != null)
			{
				((IDisposable)acquired).Dispose();
			}
		}
	}

	private static void UsbControlSafety(RgbTest t)
	{
		t.Check("usb-control/official-ioctl-values", ok: true);
		byte[] info = new byte[1024];
		BinaryPrimitives.WriteUInt32LittleEndian(info, 3u);
		info[4] = 18;
		info[5] = 1;
		BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(12), 2821);
		BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(14), 6575);
		BinaryPrimitives.WriteUInt32LittleEndian(info.AsSpan(31), 1u);
		t.Check("usb-control/packed-sdk-positive-vector", UsbHubControl.ConnectedTarget(info, 35, 3u));
		int[] array = new int[7] { 0, 4, 5, 12, 14, 24, 31 };
		int i;
		for (i = 0; i < array.Length; i++)
		{
			int num = array[i];
			byte[] array2 = (byte[])info.Clone();
			array2[num] ^= 1;
			t.Check("usb-control/refuses-bad-port-descriptor-or-hub-" + num, !UsbHubControl.ConnectedTarget(array2, 35, 3u));
		}
		t.Check("usb-control/refuses-short-or-wrong-port", !UsbHubControl.ConnectedTarget(info, 34, 3u) && !UsbHubControl.ConnectedTarget(info, 35, 4u));
		HubIo hubIo = new HubIo
		{
			Count = 35,
			Fill = (nint ptr) =>
			{
				Marshal.Copy(info, 0, ptr, info.Length);
			}
		};
		int win;
		using (UsbHubControl usbHubControl = new UsbHubControl(hubIo, new RgbNativeIoState()))
		{
			byte[] array3 = new byte[1024];
			BinaryPrimitives.WriteUInt32LittleEndian(array3, 3u);
			t.Check("usb-control/complete-structure-dispatched-for-input-and-output", usbHubControl.Execute(2229320u, array3, array3.Length, out var returned, out i) && returned == 35 && hubIo.LastInput == 1024 && hubIo.LastOutput == 1024 && UsbHubControl.ConnectedTarget(array3, returned, 3u));
			int calls = hubIo.Calls;
			t.Check("usb-control/short-query-input-refused-before-dispatch", !usbHubControl.Execute(2229320u, array3, 4, out i, out win) && hubIo.Calls == calls);
		}
		string[] array4 = new string[6] { "sync", "pending", "cancel-finished", "stuck", "begin-failed", "incomplete-result" };
		for (win = 0; win < array4.Length; win++)
		{
			string text = array4[win];
			RgbNativeIoState rgbNativeIoState = new RgbNativeIoState();
			HubIo hubIo2 = new HubIo();
			HubIo hubIo3 = hubIo2;
			bool pending;
			switch (text)
			{
			case "pending":
			case "cancel-finished":
			case "stuck":
				pending = true;
				break;
			default:
				pending = false;
				break;
			}
			hubIo3.Pending = pending;
			hubIo2.FailBegin = text == "begin-failed";
			hubIo2.ResultOk = text != "incomplete-result";
			hubIo2.ResultError = ((text == "incomplete-result") ? 996 : 0);
			HubIo hubIo4 = hubIo2;
			if (text == "pending")
			{
				hubIo4.Waits.Enqueue(item: true);
			}
			if (text == "cancel-finished")
			{
				hubIo4.Waits.Enqueue(item: false);
				hubIo4.Waits.Enqueue(item: true);
			}
			RgbTest rgbTest;
			string row;
			bool flag2;
			using (UsbHubControl usbHubControl2 = new UsbHubControl(hubIo4, rgbNativeIoState))
			{
				bool flag = usbHubControl2.Execute(2229316u, new byte[8], 8, out i, out var win2);
				rgbTest = t;
				row = "usb-control/" + text + "-result";
				pending = flag;
				switch (text)
				{
				case "sync":
				case "pending":
				case "cancel-finished":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				rgbTest.Check(row, pending == flag2);
				if ((text == "stuck" || text == "incomplete-result") ? true : false)
				{
					t.Check("usb-control/" + text + "-marks-unsettled", rgbNativeIoState.Unsettled);
					usbHubControl2.Execute(2229316u, new byte[8], 8, out win2, out i);
					t.Eq("usb-control/" + text + "-no-second-dispatch", 1, hubIo4.Calls);
				}
			}
			rgbTest = t;
			row = "usb-control/" + text + "-native-lifetime";
			flag2 = hubIo4.Disposed;
			pending = ((text == "stuck" || text == "incomplete-result") ? true : false);
			rgbTest.Check(row, flag2 == !pending);
		}
		HubIo hubIo5 = new HubIo();
		using UsbHubControl usbHubControl3 = new UsbHubControl(hubIo5, new RgbNativeIoState());
		t.Check("usb-control/unknown-or-malformed-control-never-dispatched", !usbHubControl3.Execute(2229316u, new byte[4], 4, out win, out i) && !usbHubControl3.Execute(uint.MaxValue, new byte[8], 8, out i, out win) && hubIo5.Calls == 0);
	}

	private static void SystemPowerLifecycleEvidence(RgbTest t)
	{
		RgbSceneDto rgbSceneDto = Scene("static", "#ff8844", 100, 50, null, 0L);
		rgbSceneDto.SystemPower = true;
		rgbSceneDto.PowerFx = "fade";
		RgbSceneValidator.TryParse(rgbSceneDto, DateTime.UnixEpoch, out RgbScene scene, out string reason);
		t.Check("system-power/opt-in-roundtrip-clones", scene.SystemPower && scene.ToDto().SystemPower && scene.WithRev(4L).SystemPower && scene.WithPremUntil(5L).SystemPower && scene.WithoutPremium().SystemPower && scene.WithPower(new RgbPowerTrans(RgbPowerFx.Fade, 0.0, 1.0, On: true)).SystemPower && scene.WithOn(on: false).SystemPower && !RgbScene.Default.SystemPower);
		World world = new World();
		long nowMs = world.C.NowMs;
		world.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: true);
		world.Start();
		world.Lease();
		world.Host.Lifecycle(1, new RgbLeaseDto(), out RgbStatusDto status, out reason);
		world.Host.Engine.Step();
		t.Check("system-power/ready-waits-initial-discovery", world.Host.Engine.Lifecycle == "waiting-devices" && !world.Host.Engine.BootInitialPassesComplete);
		world.Host.HidLane.PumpOnce();
		world.Host.Engine.Step();
		t.Check("system-power/initial-nv-inflight-still-holds-startup", world.Host.Engine.Lifecycle == "waiting-devices" && !world.Host.Engine.BootInitialPassesComplete);
		world.Host.NvLane.PumpOnce();
		LifecyclePortDevice lifecyclePortDevice = new LifecyclePortDevice(new SchedulingDevice("initial-arrival-rgb", world.Host.Hold, world.C));
		world.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice, world.Host.HidLane, world.C), null, null);
		world.Host.Engine.Step();
		t.Check("system-power/initial-passes-release-before-retry-epochs", world.Host.Engine.Lifecycle == "running" && world.Host.Engine.BootInitialPassesComplete && world.Host.Engine.BootActive && world.C.NowMs - nowMs < 10000);
		world.Host.HidLane.PumpOnce();
		t.Check("system-power/fast-initial-registration-still-gets-dark-before-fade", lifecyclePortDevice.Outputs.Count > 0 && lifecyclePortDevice.Outputs[0].Kind == RgbOutputKind.Off);
		world.C.Advance(20000L);
		world.Lease();
		world.Host.Engine.Step();
		t.Check("system-power/background-ram-and-nv-discovery-cannot-delay-ready-devices", world.Host.Engine.Lifecycle == "running" && world.Host.Discovery.Scanning && world.Host.SmbusLane.HasWork);
		world.Host.Stop();
		World world2 = new World();
		long nowMs2 = world2.C.NowMs;
		world2.Start();
		world2.Lease();
		world2.Host.Rescan(out reason);
		world2.Pump();
		world2.Host.Engine.EnqueueRescan();
		world2.Host.Engine.Step();
		t.Check("system-power/later-manual-rescan-positive-control-is-in-flight", world2.Host.Discovery.Scanned && world2.Host.Discovery.Scanning && world2.Host.HidLane.HasWork && world2.Host.NvLane.HasWork);
		world2.Host.Apply(rgbSceneDto, out status, out reason);
		world2.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world2.Host.Engine.Step();
		t.Check("system-power/previously-completed-initial-scan-does-not-wait-45-seconds", world2.Host.Engine.Lifecycle == "running" && world2.C.NowMs - nowMs2 < 1000);
		t.Check("system-power/later-rescan-cannot-block-first-system-power-opt-in", world2.Host.Engine.BootInitialPassesComplete && world2.Host.Discovery.Scanning && world2.Host.Engine.Lifecycle == "running");
		world2.Host.Stop();
		World world3 = new World();
		long nowMs3 = world3.C.NowMs;
		world3.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world3.Start();
		world3.Lease();
		SchedulingDevice schedulingDevice = new SchedulingDevice("lifecycle-rgb", world3.Host.Hold, world3.C);
		world3.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice, world3.Host.HidLane, world3.C), null, null);
		world3.Pump();
		RgbOutput? last = schedulingDevice.Last;
		int ok;
		if (last != null && last.Kind == RgbOutputKind.Off)
		{
			RgbScene? scene2 = world3.Host.Scene;
			if (scene2 != null && scene2.On)
			{
				RgbSceneDto? scene3 = world3.Store.State.Scene;
				if (scene3 != null && scene3.On)
				{
					ok = ((world3.Host.Engine.Lifecycle == "waiting-ready") ? 1 : 0);
					goto IL_063e;
				}
			}
		}
		ok = 0;
		goto IL_063e;
		IL_0eb8:
		int ok2;
		t.Check("system-power/shutdown-before-discovery-completes-stays-dark", (byte)ok2 != 0);
		World world4;
		world4.Run(31000, 1000);
		SchedulingDevice schedulingDevice2;
		RgbOutput? last2 = schedulingDevice2.Last;
		t.Check("system-power/discovery-finish-does-not-restart-shutdown", last2 != null && last2.Kind == RgbOutputKind.Off && world4.Host.Engine.Lifecycle == "off");
		world4.Host.Stop();
		RgbSceneDto rgbSceneDto2 = Scene("static", "#ff8844", 100, 50, null, 0L);
		rgbSceneDto2.SystemPower = true;
		rgbSceneDto2.On = false;
		World world5 = new World();
		world5.Store.State = new RgbStoredState(rgbSceneDto2, Configured: true, RamConsent: false);
		world5.Start();
		world5.Lease();
		SchedulingDevice schedulingDevice3 = new SchedulingDevice("desired-off", world5.Host.Hold, world5.C);
		world5.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice3, world5.Host.HidLane, world5.C), null, null);
		world5.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world5.Run(32000, 1000);
		RgbOutput? last3 = schedulingDevice3.Last;
		int ok3;
		if (last3 != null && last3.Kind == RgbOutputKind.Off)
		{
			RgbScene? scene4 = world5.Host.Scene;
			if (scene4 != null && !scene4.On)
			{
				RgbSceneDto? scene5 = world5.Store.State.Scene;
				ok3 = ((scene5 != null && !scene5.On) ? 1 : 0);
				goto IL_1063;
			}
		}
		ok3 = 0;
		goto IL_1063;
		IL_1549:
		int ok4;
		t.Check("system-power/volatile-ram-takeover-reaches-desired-effect", (byte)ok4 != 0);
		World world6;
		world6.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world6.Run(1800, 100);
		LifecyclePortDevice lifecyclePortDevice2;
		List<RgbOutput> outputs = lifecyclePortDevice2.Outputs;
		t.Check("system-power/volatile-ram-shutdown-finishes-off-with-scene-preserved", outputs[outputs.Count - 1].Kind == RgbOutputKind.Off && world6.Host.Engine.LifecycleDone && (world6.Store.State.Scene?.On ?? false));
		world6.Host.Stop();
		SystemPowerResumeEvidence(t);
		return;
		IL_0870:
		int ok5;
		t.Check("system-power/duplicate-shutdown-bounded-final-off", (byte)ok5 != 0);
		world3.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world3.Run(500, 100);
		int ok6;
		if (world3.Host.Engine.Lifecycle == "off")
		{
			RgbOutput? last4 = schedulingDevice.Last;
			ok6 = ((last4 != null && last4.Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok6 = 0;
		}
		t.Check("system-power/ready-cannot-cancel-shutdown", (byte)ok6 != 0);
		world3.Host.Lifecycle(3, new RgbLeaseDto(), out status, out reason);
		world3.Run(1500, 100);
		int ok7;
		if (world3.Host.Engine.Lifecycle == "running")
		{
			RgbOutput? last5 = schedulingDevice.Last;
			if ((last5 == null || last5.Kind != RgbOutputKind.Off) && !world3.Host.Engine.LifecycleDone)
			{
				ok7 = ((world3.Store.State.Scene?.On ?? false) ? 1 : 0);
				goto IL_0988;
			}
		}
		ok7 = 0;
		goto IL_0988;
		IL_063e:
		t.Check("system-power/saved-on-first-output-dark-without-ready", (byte)ok != 0);
		world3.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world3.Pump();
		t.Check("system-power/ready-devices-start-without-30-second-retry-wait", world3.Host.Engine.Lifecycle == "running" && world3.C.NowMs - nowMs3 < 1000);
		world3.Run(31000, 250);
		int ok8;
		if (world3.Host.Engine.Lifecycle == "running")
		{
			RgbOutput? last6 = schedulingDevice.Last;
			if (last6 == null || last6.Kind != RgbOutputKind.Off)
			{
				RgbScene? scene6 = world3.Host.Scene;
				if (scene6 != null && scene6.On)
				{
					ok8 = ((world3.Store.State.Scene?.On ?? false) ? 1 : 0);
					goto IL_073b;
				}
			}
		}
		ok8 = 0;
		goto IL_073b;
		IL_073b:
		t.Check("system-power/discovery-ready-restores-desired-scene", (byte)ok8 != 0);
		int applies = schedulingDevice.Applies;
		world3.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world3.Pump();
		int ok9;
		if (world3.Host.Engine.Lifecycle == "shutting-down" && !world3.Host.Engine.LifecycleDone)
		{
			RgbOutput? last7 = schedulingDevice.Last;
			ok9 = ((last7 == null || last7.Kind != RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok9 = 0;
		}
		t.Check("system-power/shutdown-animation-before-final-off", (byte)ok9 != 0);
		world3.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world3.Run(1800, 100);
		if (world3.Host.Engine.Lifecycle == "off" && world3.Host.Engine.LifecycleDone)
		{
			RgbOutput? last8 = schedulingDevice.Last;
			if (last8 != null && last8.Kind == RgbOutputKind.Off && schedulingDevice.Applies > applies)
			{
				ok5 = ((world3.Store.State.Scene?.On ?? false) ? 1 : 0);
				goto IL_0870;
			}
		}
		ok5 = 0;
		goto IL_0870;
		IL_1063:
		t.Check("system-power/desired-off-never-turned-on", (byte)ok3 != 0);
		world5.Host.Stop();
		World world7 = new World();
		world7.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world7.Start();
		world7.Lease();
		SchedulingDevice schedulingDevice4 = new SchedulingDevice("shutdown-game-hold", world7.Host.Hold, world7.C);
		world7.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice4, world7.Host.HidLane, world7.C), null, null);
		world7.Pump();
		world7.Lease(game: true);
		world7.Host.Lifecycle(2, new RgbLeaseDto
		{
			Game = true
		}, out status, out reason);
		world7.Pump();
		int ok10;
		if (world7.Host.Engine.LifecycleDone)
		{
			RgbOutput? last9 = schedulingDevice4.Last;
			ok10 = ((last9 != null && last9.Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok10 = 0;
		}
		t.Check("system-power/game-hold-final-off-without-stream", (byte)ok10 != 0);
		world7.Host.Stop();
		World world8 = new World();
		world8.Start();
		world8.Lease();
		world8.Host.Apply(Scene("static", "#112233", 100, 50, null, 0L), out status, out reason);
		SchedulingDevice schedulingDevice5 = new SchedulingDevice("legacy-no-power", world8.Host.Hold, world8.C);
		world8.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice5, world8.Host.HidLane, world8.C), null, null);
		world8.Pump();
		int applies2 = schedulingDevice5.Applies;
		world8.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world8.Pump();
		t.Check("system-power/old-scenes-default-disabled-no-shutdown-write", schedulingDevice5.Applies == applies2 && world8.Host.Engine.Lifecycle == "disabled");
		t.Check("system-power/invalid-lifecycle-value-rejected", !world8.Host.Lifecycle(4, null, out status, out string error) && error == "bad_range");
		world8.Host.Stop();
		World world9 = new World();
		world9.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world9.Start();
		world9.Lease();
		SchedulingDevice schedulingDevice6 = new SchedulingDevice("lifecycle-readonly", world9.Host.Hold, world9.C);
		LifecyclePortDevice inner = new LifecyclePortDevice(schedulingDevice6, readOnly: true);
		world9.Host.Engine.EnqueueRegister(new RgbHostDevice(inner, world9.Host.HidLane, world9.C), null, null);
		world9.Pump();
		world9.Host.Engine.ShutdownFromService();
		t.Check("system-power/service-shutdown-skips-readonly-with-completion", schedulingDevice6.Applies == 0 && world9.Host.Engine.LifecycleDone);
		world9.Host.Stop();
		world6 = new World();
		world6.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: true);
		world6.Start();
		world6.Lease();
		world6.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world6.Run(32000, 1000);
		lifecyclePortDevice2 = new LifecyclePortDevice(new SchedulingDevice("late-volatile-ram", world6.Host.Hold, world6.C)
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 8)
			}
		}, readOnly: false, RgbBusKind.Smbus);
		world6.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice2, world6.Host.SmbusLane, world6.C), null, null);
		world6.Pump();
		t.Check("system-power/volatile-ram-takeover-starts-dark", lifecyclePortDevice2.Outputs.Count > 0 && lifecyclePortDevice2.Outputs[0].Kind == RgbOutputKind.Off && (world6.Store.State.Scene?.On ?? false));
		world6.Run(1800, 100);
		if (lifecyclePortDevice2.Outputs.Count > 1)
		{
			List<RgbOutput> outputs2 = lifecyclePortDevice2.Outputs;
			if (outputs2[outputs2.Count - 1].Kind != RgbOutputKind.Off)
			{
				RgbHostDevice? rgbHostDevice = world6.Dev(lifecyclePortDevice2.Id);
				ok4 = ((rgbHostDevice != null && rgbHostDevice.LifecycleArrivalAtMs == long.MinValue) ? 1 : 0);
				goto IL_1549;
			}
		}
		ok4 = 0;
		goto IL_1549;
		IL_0988:
		t.Check("system-power/cancel-restores-stored-on", (byte)ok7 != 0);
		world3.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world3.Run(300, 100);
		LifecyclePortDevice lifecyclePortDevice3 = new LifecyclePortDevice(new SchedulingDevice("arrival-during-shutdown", world3.Host.Hold, world3.C));
		world3.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice3, world3.Host.HidLane, world3.C), null, null);
		world3.Pump();
		t.Check("system-power/arrival-during-shutdown-fade-never-lit", lifecyclePortDevice3.Outputs.Count > 0 && lifecyclePortDevice3.Outputs.All((RgbOutput o) => o.Kind == RgbOutputKind.Off));
		world3.Host.Lifecycle(3, new RgbLeaseDto(), out status, out reason);
		world3.Run(1500, 100);
		int ok11;
		if (world3.Host.Engine.Lifecycle == "running")
		{
			RgbOutput? last10 = schedulingDevice.Last;
			ok11 = ((last10 == null || last10.Kind != RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok11 = 0;
		}
		t.Check("system-power/cancel-active-fade-does-not-leave-late-off", (byte)ok11 != 0);
		SchedulingDevice schedulingDevice7 = new SchedulingDevice("late-lifecycle-rgb", world3.Host.Hold, world3.C);
		world3.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice7, world3.Host.HidLane, world3.C), null, null);
		world3.Pump();
		RgbHostDevice? rgbHostDevice2 = world3.Dev(schedulingDevice7.Id);
		int ok12;
		if (rgbHostDevice2 != null && rgbHostDevice2.LastOffRevision > 0)
		{
			RgbOutput? last11 = schedulingDevice7.Last;
			ok12 = (((last11 != null && last11.Kind == RgbOutputKind.Off) || (schedulingDevice7.Last?.Frame.All((Rgb8 c) => c == Rgb8.Black) ?? false)) ? 1 : 0);
		}
		else
		{
			ok12 = 0;
		}
		t.Check("system-power/late-arrival-dark-first", (byte)ok12 != 0);
		world3.Run(1600, 100);
		RgbOutput? last12 = schedulingDevice7.Last;
		int ok13;
		if (last12 == null || last12.Kind != RgbOutputKind.Off)
		{
			RgbHostDevice? rgbHostDevice3 = world3.Dev(schedulingDevice7.Id);
			ok13 = ((rgbHostDevice3 != null && rgbHostDevice3.LifecycleArrivalAtMs == long.MinValue) ? 1 : 0);
		}
		else
		{
			ok13 = 0;
		}
		t.Check("system-power/late-arrival-starts-once-then-runs", (byte)ok13 != 0);
		int applies3 = schedulingDevice.Applies;
		world3.Host.Stop();
		t.Check("system-power/ordinary-stop-does-not-write-off", schedulingDevice.Applies == applies3);
		World world10 = new World();
		world10.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world10.Start();
		world10.Lease();
		SchedulingDevice schedulingDevice8 = new SchedulingDevice("late-ready", world10.Host.Hold, world10.C);
		world10.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice8, world10.Host.HidLane, world10.C), null, null);
		world10.Run(50000, 1000);
		RgbOutput? last13 = schedulingDevice8.Last;
		t.Check("system-power/readiness-deadline-never-substitutes-app-ready", last13 != null && last13.Kind == RgbOutputKind.Off);
		world10.Host.Lifecycle(1, new RgbLeaseDto(), out status, out reason);
		world10.Run(1500, 100);
		RgbOutput? last14 = schedulingDevice8.Last;
		t.Check("system-power/late-app-ready-releases-dark-barrier", last14 == null || last14.Kind != RgbOutputKind.Off);
		world10.Host.Stop();
		world4 = new World();
		world4.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
		world4.Start();
		world4.Lease();
		schedulingDevice2 = new SchedulingDevice("shutdown-before-scan", world4.Host.Hold, world4.C);
		world4.Host.Engine.EnqueueRegister(new RgbHostDevice(schedulingDevice2, world4.Host.HidLane, world4.C), null, null);
		world4.Pump();
		world4.Host.Lifecycle(2, new RgbLeaseDto(), out status, out reason);
		world4.Pump();
		int ok14;
		if (world4.Host.Engine.Lifecycle == "off")
		{
			RgbOutput? last15 = schedulingDevice2.Last;
			ok14 = ((last15 != null && last15.Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok14 = 0;
		}
		t.Check("system-power/shutdown-from-startup-dark-never-flashes-on", (byte)ok14 != 0);
		world4.Run(1800, 100);
		if (world4.Host.Engine.LifecycleDone)
		{
			RgbOutput? last16 = schedulingDevice2.Last;
			if (last16 != null && last16.Kind == RgbOutputKind.Off)
			{
				ok2 = (world4.Host.Engine.BootActive ? 1 : 0);
				goto IL_0eb8;
			}
		}
		ok2 = 0;
		goto IL_0eb8;
	}

	private static void SystemPowerResumeEvidence(RgbTest t)
	{
		var (world, lifecyclePortDevice) = Ready();
		t.Check("system-power/resume-positive-control-lit-before-shutdown", Lit(lifecyclePortDevice.Outputs.LastOrDefault()));
		Shutdown(world);
		int ok;
		if (world.Host.Engine.Lifecycle == "off" && world.Host.Engine.LifecycleDone)
		{
			List<RgbOutput> outputs = lifecyclePortDevice.Outputs;
			ok = ((outputs[outputs.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("system-power/resume-positive-control-shutdown-latched-off", (byte)ok != 0);
		world.Host.Lifecycle(1, new RgbLeaseDto(), out RgbStatusDto status, out string error);
		world.Pump();
		Resume(world);
		int ok2;
		if (world.Host.Engine.Lifecycle == "waiting-ready" && !world.Host.Engine.LifecycleDone)
		{
			RgbScene? scene = world.Host.Scene;
			if (scene != null && scene.On)
			{
				ok2 = ((world.Store.State.Scene?.On ?? false) ? 1 : 0);
				goto IL_012f;
			}
		}
		ok2 = 0;
		goto IL_012f;
		IL_0afe:
		int ok3;
		t.Check("system-power/resume-late-ram-dark-before-colored-takeover", (byte)ok3 != 0);
		World item;
		item.Host.Stop();
		var (world2, lifecyclePortDevice2) = Ready();
		Shutdown(world2);
		Resume(world2);
		world2.Host.Lifecycle(2, new RgbLeaseDto(), out status, out error);
		world2.Pump();
		world2.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world2.Power.Fire(RgbPowerEvent.Resume);
		world2.Run(5000, 100);
		int ok4;
		if (world2.Host.Engine.Lifecycle == "off" && world2.Host.Engine.LifecycleDone)
		{
			List<RgbOutput> outputs2 = lifecyclePortDevice2.Outputs;
			ok4 = ((outputs2[outputs2.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("system-power/new-shutdown-during-resume-wait-remains-dark", (byte)ok4 != 0);
		world2.Host.Stop();
		World item2 = Ready().World;
		SchedulingDevice schedulingDevice = new SchedulingDevice("resume-readonly", item2.Host.Hold, item2.C);
		LifecyclePortDevice lifecyclePortDevice3 = new LifecyclePortDevice(schedulingDevice, readOnly: true);
		item2.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice3, item2.Host.HidLane, item2.C), null, null);
		item2.Pump();
		Shutdown(item2);
		Resume(item2);
		item2.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		item2.Run(5000, 100);
		t.Check("system-power/resume-recovery-never-writes-readonly-device", item2.Host.Engine.Lifecycle == "running" && lifecyclePortDevice3.Outputs.Count == 0 && schedulingDevice.Applies == 0);
		item2.Host.Stop();
		return;
		IL_08aa:
		int ok5;
		t.Check("system-power/resume-preserves-master-off", (byte)ok5 != 0);
		World world3;
		world3.Host.Stop();
		var (world4, lifecyclePortDevice4) = Ready();
		Resume(world4);
		world4.Run(5000, 100);
		int ok6;
		if (world4.Host.Engine.Lifecycle == "running")
		{
			List<RgbOutput> outputs3 = lifecyclePortDevice4.Outputs;
			ok6 = (Lit(outputs3[outputs3.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok6 = 0;
		}
		t.Check("system-power/ordinary-sleep-needs-no-new-startup-ready", (byte)ok6 != 0);
		world4.Host.Stop();
		var (world5, lifecyclePortDevice5) = Ready(on: true, systemPower: false);
		Shutdown(world5);
		Resume(world5);
		world5.Run(5000, 100);
		int ok7;
		if (world5.Host.Engine.Lifecycle == "disabled")
		{
			List<RgbOutput> outputs4 = lifecyclePortDevice5.Outputs;
			ok7 = (Lit(outputs4[outputs4.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok7 = 0;
		}
		t.Check("system-power/opt-out-resume-retains-legacy-scene", (byte)ok7 != 0);
		world5.Host.Stop();
		item = Ready().World;
		Shutdown(item);
		Resume(item);
		LifecyclePortDevice lifecyclePortDevice6 = new LifecyclePortDevice(new SchedulingDevice("resume-late-ram", item.Host.Hold, item.C)
		{
			Zones = new RgbZone[1]
			{
				new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 8)
			}
		}, readOnly: false, RgbBusKind.Smbus);
		item.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice6, item.Host.SmbusLane, item.C), null, null);
		item.Pump();
		item.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		item.Run(6000, 100);
		if (lifecyclePortDevice6.Outputs.Count > 1 && lifecyclePortDevice6.Outputs[0].Kind == RgbOutputKind.Off)
		{
			List<RgbOutput> outputs5 = lifecyclePortDevice6.Outputs;
			if (Lit(outputs5[outputs5.Count - 1]))
			{
				ok3 = ((item.Store.State.Scene?.On ?? false) ? 1 : 0);
				goto IL_0afe;
			}
		}
		ok3 = 0;
		goto IL_0afe;
		IL_012f:
		t.Check("system-power/hybrid-resume-clears-off-requires-fresh-ready", (byte)ok2 != 0);
		long nowMs = world.C.NowMs;
		int count = lifecyclePortDevice.Outputs.Count;
		world.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world.Pump();
		world.C.Advance(2999L);
		world.Lease();
		world.Pump();
		t.Check("system-power/hybrid-resume-preserves-three-second-no-write-barrier", lifecyclePortDevice.Outputs.Count == count && world.C.NowMs - nowMs == 2999);
		world.C.Advance(1L);
		world.Lease();
		world.Pump();
		int ok8;
		if (world.Host.Engine.Lifecycle == "running" && lifecyclePortDevice.Outputs.Count > count)
		{
			List<RgbOutput> outputs6 = lifecyclePortDevice.Outputs;
			ok8 = ((!Lit(outputs6[outputs6.Count - 1])) ? 1 : 0);
		}
		else
		{
			ok8 = 0;
		}
		t.Check("system-power/hybrid-resume-starts-fade-after-barrier", (byte)ok8 != 0);
		world.Run(1800, 100);
		List<RgbOutput> outputs7 = lifecyclePortDevice.Outputs;
		t.Check("system-power/hybrid-resume-restores-colored-desired-effect", Lit(outputs7[outputs7.Count - 1]) && world.Host.Scene?.ToDto().Looks?["all"].Fx == "static" && (world.Store.State.Scene?.On ?? false));
		Shutdown(world);
		world.Power.Fire(RgbPowerEvent.Resume);
		world.Pump();
		world.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world.Run(5000, 100);
		int ok9;
		if (world.Host.Engine.Lifecycle == "off" && world.Host.Engine.LifecycleDone)
		{
			List<RgbOutput> outputs8 = lifecyclePortDevice.Outputs;
			ok9 = ((outputs8[outputs8.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok9 = 0;
		}
		t.Check("system-power/duplicate-resume-and-ready-cannot-cancel-new-shutdown", (byte)ok9 != 0);
		world.Host.Stop();
		var (world6, lifecyclePortDevice7) = Ready();
		world6.Host.Lifecycle(2, new RgbLeaseDto(), out status, out error);
		world6.Run(300, 100);
		t.Check("system-power/interrupted-resume-positive-control-active-shutdown", world6.Host.Engine.Lifecycle == "shutting-down");
		Resume(world6);
		world6.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world6.Run(6000, 100);
		int ok10;
		if (world6.Host.Engine.Lifecycle == "running" && !world6.Host.Engine.LifecycleDone)
		{
			List<RgbOutput> outputs9 = lifecyclePortDevice7.Outputs;
			ok10 = (Lit(outputs9[outputs9.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok10 = 0;
		}
		t.Check("system-power/resume-invalidates-interrupted-shutdown-and-old-off", (byte)ok10 != 0);
		world6.Host.Stop();
		var (queued, lifecyclePortDevice8) = Ready();
		queued.Host.HidLane.Pause();
		queued.Host.HidLane.Post(() =>
		{
			queued.C.Advance(2000L);
		});
		queued.Host.HidLane.Post(() =>
		{
			queued.C.Advance(2000L);
		});
		queued.Host.Engine.ShutdownFromService();
		long staleOffRevision = queued.Host.Revision;
		t.Check("system-power/resume-stale-off-positive-control-queued", queued.Host.HidLane.HasWork && queued.Host.Engine.Lifecycle == "off" && lifecyclePortDevice8.Outputs.All((RgbOutput o) => o.Revision != staleOffRevision));
		queued.Power.Fire(RgbPowerEvent.Suspend);
		queued.Host.Engine.Step();
		queued.Power.Fire(RgbPowerEvent.Resume);
		queued.Host.Engine.Step();
		queued.Pump();
		t.Check("system-power/resume-generation-rejects-queued-shutdown-off", queued.Host.Engine.Lifecycle == "waiting-ready" && lifecyclePortDevice8.Outputs.All((RgbOutput o) => o.Revision != staleOffRevision));
		queued.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		queued.Run(6000, 100);
		int ok11;
		if (queued.Host.Engine.Lifecycle == "running")
		{
			List<RgbOutput> outputs10 = lifecyclePortDevice8.Outputs;
			ok11 = (Lit(outputs10[outputs10.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok11 = 0;
		}
		t.Check("system-power/resume-queued-off-cannot-darken-restored-effect", (byte)ok11 != 0);
		queued.Host.Stop();
		var (world7, lifecyclePortDevice9) = Ready();
		Shutdown(world7);
		Resume(world7);
		world7.Run(46000, 1000);
		int ok12;
		if (world7.Host.Engine.Lifecycle == "waiting-ready")
		{
			List<RgbOutput> outputs11 = lifecyclePortDevice9.Outputs;
			ok12 = ((outputs11[outputs11.Count - 1].Kind == RgbOutputKind.Off) ? 1 : 0);
		}
		else
		{
			ok12 = 0;
		}
		t.Check("system-power/resume-old-ready-and-deadline-cannot-release-dark", (byte)ok12 != 0);
		world7.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world7.Run(1800, 100);
		int ok13;
		if (world7.Host.Engine.Lifecycle == "running")
		{
			List<RgbOutput> outputs12 = lifecyclePortDevice9.Outputs;
			ok13 = (Lit(outputs12[outputs12.Count - 1]) ? 1 : 0);
		}
		else
		{
			ok13 = 0;
		}
		t.Check("system-power/resume-late-fresh-ready-restores-scene", (byte)ok13 != 0);
		world7.Host.Stop();
		LifecyclePortDevice lifecyclePortDevice10;
		(world3, lifecyclePortDevice10) = Ready(on: false);
		Shutdown(world3);
		Resume(world3);
		world3.Host.Lifecycle(1, new RgbLeaseDto(), out status, out error);
		world3.Run(5000, 100);
		if (world3.Host.Engine.Lifecycle == "running" && lifecyclePortDevice10.Outputs.All((RgbOutput o) => !Lit(o)))
		{
			RgbScene? scene2 = world3.Host.Scene;
			if (scene2 != null && !scene2.On)
			{
				RgbSceneDto? scene3 = world3.Store.State.Scene;
				ok5 = ((scene3 != null && !scene3.On) ? 1 : 0);
				goto IL_08aa;
			}
		}
		ok5 = 0;
		goto IL_08aa;
		static bool Lit(RgbOutput? output)
		{
			if (output != null && output.Kind == RgbOutputKind.Frame)
			{
				return output.Frame.Any((Rgb8 c) => c != Rgb8.Black);
			}
			return false;
		}
		static (World World, LifecyclePortDevice Device) Ready(bool on = true, bool systemPower = true)
		{
			RgbSceneDto rgbSceneDto = Scene("static", "#ff8844", 100, 50, null, 0L);
			rgbSceneDto.SystemPower = systemPower;
			rgbSceneDto.PowerFx = "fade";
			rgbSceneDto.On = on;
			World world8 = new World();
			world8.Store.State = new RgbStoredState(rgbSceneDto, Configured: true, RamConsent: false);
			world8.Start();
			world8.Lease();
			LifecyclePortDevice lifecyclePortDevice11 = new LifecyclePortDevice(new SchedulingDevice("resume-lifecycle", world8.Host.Hold, world8.C));
			world8.Host.Engine.EnqueueRegister(new RgbHostDevice(lifecyclePortDevice11, world8.Host.HidLane, world8.C), null, null);
			world8.Host.Lifecycle(1, new RgbLeaseDto(), out RgbStatusDto _, out string _);
			world8.Run(1800, 100);
			return (World: world8, Device: lifecyclePortDevice11);
		}
		static void Resume(World w)
		{
			w.Power.Fire(RgbPowerEvent.Suspend);
			w.Pump();
			w.Power.Fire(RgbPowerEvent.Resume);
			w.Pump();
		}
		static void Shutdown(World w)
		{
			w.Host.Lifecycle(2, new RgbLeaseDto(), out RgbStatusDto _, out string _);
			w.Run(1800, 100);
		}
	}

	private void MysticLegacyGen2Discovery(RgbTest t)
	{
		string[] array = new string[3] { "7E25SIM", "", "unreadable" };
		string error;
		foreach (string text in array)
		{
			World world = new World
			{
				Smbios = SimSmbios.Build("Micro-Star International Co., Ltd.", MysticLegacyGen2Profile.TomahawkMax.Name)
			};
			world.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			SimHidBackend simHidBackend = world.Hid.Add(world.T, MysticLegacyDiscoverySuite.Candidate(text));
			simHidBackend.FeatureResponder = (byte[] _) => MysticLegacyDiscoverySuite.Response(185, 82);
			world.Start();
			world.Lease();
			world.Host.Rescan(out error);
			world.Run(1000, 100);
			RgbStatusDto rgbStatusDto = world.Host.Status(null);
			string text2;
			if (text.Length != 0)
			{
				text2 = ((text == "unreadable") ? "invalid" : "parsed");
			}
			else
			{
				text2 = "missing";
			}
			string row = "msi7e25/host-admits/" + text2;
			int ok;
			if (world.Hid.OpenCount == 1 && world.Dev("mystic:7e25")?.Inner is MysticLegacyGen2Device)
			{
				List<RgbDeviceDto>? devices = rgbStatusDto.Devices;
				ok = ((devices != null && devices.Single().ArgbHeaders?.Count == 3) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			t.Check(row, (byte)ok != 0);
			t.Check("msi7e25/host-sends-direct/" + text2, simHidBackend.FeatureSetLog.Any((byte[] p) => p[0] == 82) && simHidBackend.FeatureSetLog.Any((byte[] p) => p[0] == 83) && simHidBackend.OutputLog.Count == 0 && simHidBackend.FeatureSetLog.Where((byte[] p) => p[0] == 82).All((byte[] p) => p.Length == 185 && p[184] == 0));
			RgbSceneDto rgbSceneDto = Scene("wave", "#ff0000", 100, 50, null, 0L);
			rgbSceneDto.ArgbLeds = new Dictionary<string, int>
			{
				["mystic:7e25#0"] = 80,
				["mystic:7e25#1"] = 81,
				["mystic:7e25#2"] = 82
			};
			bool flag = world.Host.Apply(rgbSceneDto, out RgbStatusDto _, out string error2);
			world.Run(2000, 100);
			int[] array2 = world.Dev("mystic:7e25")?.Inner.Zones.Where((RgbZone z) => z.Kind == RgbZoneKind.ArgbHeader).Select((RgbZone z) => z.LedCount).ToArray();
			t.Check("msi7e25/rediscovery-three-independent-counts/" + text2, flag && array2 != null && array2.SequenceEqual(new int[3] { 80, 81, 82 }) && (from p in simHidBackend.FeatureSetLog
				where p[0] == 83 && p[2] == 4
				select p[3]).Distinct().Count() == 3, "applied=" + flag + " error=" + error2 + " opens=" + world.Hid.OpenCount + " counts=" + string.Join(",", array2 ?? Array.Empty<int>()) + " selectors=" + string.Join(",", (from p in simHidBackend.FeatureSetLog
				where p[0] == 83
				select p[2] + ":" + p[3]).Distinct()));
			world.Host.Stop();
		}
		array = new string[2] { "UNKNOWN (MS-7E25)", "MAG Z790 TOMAHAWK WIFI (MS-7D91)" };
		foreach (string text3 in array)
		{
			World world2 = new World
			{
				Smbios = SimSmbios.Build("MSI", text3)
			};
			world2.Store.State = new RgbStoredState(Scene("static", "#ff0000", 100, 50, null, 0L), Configured: true, RamConsent: false);
			SimHidBackend simHidBackend2 = world2.Hid.Add(world2.T, MysticLegacyDiscoverySuite.Candidate(""));
			simHidBackend2.FeatureResponder = (byte[] _) => MysticLegacyDiscoverySuite.Response(185, 82);
			world2.Start();
			world2.Lease();
			world2.Host.Rescan(out error);
			world2.Run(1000, 100);
			t.Check("msi7e25/unknown-model-no-open/" + text3, world2.Hid.OpenCount == 0 && simHidBackend2.CallCount == 0 && world2.Dev("mystic:7e25") == null);
			t.Check("msi7e25/rejection-specific/" + text3, RgbSelftestRunner.Capture.Count("legacy_gen2_model") > 0);
			world2.Host.Stop();
		}
	}
}
