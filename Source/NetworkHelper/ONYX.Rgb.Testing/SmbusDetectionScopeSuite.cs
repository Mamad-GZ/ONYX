using System;
using System.Linq;

namespace ONYX.Rgb.Testing;

public sealed class SmbusDetectionScopeSuite : IRgbSelftestSuite
{
	private sealed class FixturePolicy : SmbusRegisterPolicy
	{
		public override bool AllowsRead(byte reg)
		{
			return reg != 254;
		}

		public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
		{
			return reg != 254;
		}

		public override bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
		{
			return reg == 130;
		}
	}

	private sealed class WriteOnlyPolicy : SmbusRegisterPolicy
	{
		public override bool AllowsRead(byte reg)
		{
			return false;
		}

		public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
		{
			return reg == 0;
		}
	}

	private sealed class HookMutex : ISmbusMutex, IDisposable
	{
		public readonly FakeSmbusMutex Inner;

		public Action? AfterAcquire;

		public HookMutex(RgbTrace trace)
		{
			Inner = new FakeSmbusMutex(trace);
		}

		public SmbusMutexWait Acquire(int timeoutMs)
		{
			SmbusMutexWait result = Inner.Acquire(timeoutMs);
			Action? afterAcquire = AfterAcquire;
			if (afterAcquire != null)
			{
				afterAcquire();
				return result;
			}
			return result;
		}

		public void Release()
		{
			Inner.Release();
		}

		public void Dispose()
		{
			Inner.Dispose();
		}
	}

	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly HookMutex Mutex;

		public readonly GuardedSmbus Bus;

		public bool Allowed = true;

		public bool ThrowAdmission;

		public int AdmissionCalls;

		public int RevokeOnAdmission;

		public bool NoIo
		{
			get
			{
				if (Backend.CallCount == 0 && Backend.PortCalls == 0 && Mutex.Inner.AcquireCalls == 0)
				{
					return Mutex.Inner.ReleaseCalls == 0;
				}
				return false;
			}
		}

		public World(bool piix4 = false)
		{
			Backend = new SimSmbusBackend(Trace, piix4);
			Mutex = new HookMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, Backend.Gen);
			Backend.AddDevice(88).Regs[67] = 28;
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			RgbSelftestRunner.Capture.Trace = Trace;
		}

		public bool Admit()
		{
			AdmissionCalls++;
			if (ThrowAdmission)
			{
				throw new InvalidOperationException("injected admission failure");
			}
			if (RevokeOnAdmission != 0 && AdmissionCalls == RevokeOnAdmission)
			{
				Allowed = false;
			}
			return Allowed;
		}

		public SmbusDeviceHandle Bind(byte address = 88, bool promote = false)
		{
			if (!Backend.Devices.ContainsKey(address))
			{
				Backend.AddDevice(address).Regs[67] = 28;
			}
			Bus.BeginDetectionPass();
			Bus.Probe.ReadByteData(address, 67, out var value);
			Bus.Probe.ReadByteData(address, 68, out value);
			SmbusDeviceHandle smbusDeviceHandle = Bus.Bind(address, new FixturePolicy(), Caps, "scope-fixture:" + address.ToString("X2"));
			if (promote)
			{
				smbusDeviceHandle.Promote(new FixturePolicy());
			}
			ResetIo();
			return smbusDeviceHandle;
		}

		public void ResetIo()
		{
			Backend.ResetCounters();
			Mutex.Inner.ResetCounters();
			Trace.Clear();
			RgbSelftestRunner.Capture.Clear();
		}
	}

	private static readonly RgbDeviceCaps Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	public string Name => "smbus-detection-scope";

	public int Order => 11;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		StickyAdmission(t);
		MutexBoundaries(t);
		AtomicBatch(t);
		PromotionAndPermits(t);
		ExistingSafetyGates(t);
	}

	private static void StickyAdmission(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		byte value;
		foreach (bool flag in array)
		{
			string text = (flag ? "throwing" : "pre-revoked");
			World world = new World(piix4: true)
			{
				Allowed = false,
				ThrowAdmission = flag
			};
			using (GuardedSmbus.DetectionScope detectionScope = world.Bus.BeginDetectionScope(world.Admit))
			{
				t.Eq(text + "/probe-held", TxResult.Held, world.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + "/no-native-port-or-mutex", world.NoIo && detectionScope.Cancelled && !world.Bus.Closed);
				int admissionCalls = world.AdmissionCalls;
				world.Allowed = true;
				world.ThrowAdmission = false;
				world.Bus.BeginDetectionPass();
				t.Eq(text + "/restoration-does-not-resume-old-pass", TxResult.Held, world.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + "/cancel-is-sticky", !detectionScope.Allowed && world.AdmissionCalls == admissionCalls && world.NoIo);
			}
			using GuardedSmbus.DetectionScope detectionScope2 = world.Bus.BeginDetectionScope(world.Admit);
			SmbusDeviceHandle smbusDeviceHandle = world.Bind(88);
			t.Check(text + "/new-explicit-pass-can-identify", detectionScope2.Allowed && !detectionScope2.Cancelled && smbusDeviceHandle.TryPromote(new FixturePolicy()) && smbusDeviceHandle.Promoted);
			t.Eq(text + "/new-pass-can-control", TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 66))));
		}
		World world2 = new World(piix4: true)
		{
			RevokeOnAdmission = 2
		};
		using GuardedSmbus.DetectionScope detectionScope3 = world2.Bus.BeginDetectionScope(world2.Admit);
		t.Eq("pre-lock/recheck-held", TxResult.Held, world2.Bus.Probe.ReadByteData(88, 67, out value));
		t.Check("pre-lock/no-mutex-or-native", world2.NoIo && detectionScope3.Cancelled);
	}

	private static void MutexBoundaries(RgbTest t)
	{
		SmbusMutexWait[] array = new SmbusMutexWait[2]
		{
			SmbusMutexWait.Acquired,
			SmbusMutexWait.Abandoned
		};
		byte value;
		for (int i = 0; i < array.Length; i++)
		{
			SmbusMutexWait item = array[i];
			string text = "mutex/" + item.ToString().ToLowerInvariant();
			World w = new World(piix4: true);
			w.Backend.Port = 3;
			w.Mutex.Inner.Script.Enqueue(item);
			w.Mutex.AfterAcquire = () =>
			{
				w.Allowed = false;
			};
			using (GuardedSmbus.DetectionScope detectionScope = w.Bus.BeginDetectionScope(w.Admit))
			{
				t.Eq(text + "/cancel-while-waiting", TxResult.Held, w.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + "/balanced-without-native-or-port", detectionScope.Cancelled && w.Backend.CallCount == 0 && w.Backend.PortCalls == 0 && w.Backend.Port == 3 && w.Mutex.Inner.AcquireCalls == 1 && w.Mutex.Inner.ReleaseCalls == 1 && !w.Mutex.Inner.Held && !w.Bus.Closed);
				t.Eq(text + "/next-batch-held", TxResult.Held, w.Bus.Probe.ReadByteData(88, 68, out value));
				t.Check(text + "/no-reacquire-or-deferred-log-leak", w.Mutex.Inner.AcquireCalls == 1 && !w.Trace.LogInsideHold());
			}
			w.Mutex.AfterAcquire = null;
			w.Allowed = true;
			using (w.Bus.BeginDetectionScope(w.Admit))
			{
				t.Eq(text + "/fresh-pass-control", TxResult.Ok, w.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + "/fresh-pass-port-restored", w.Backend.Port == 3 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 2 && w.Mutex.Inner.ReleaseCalls == 2);
			}
		}
		array = new SmbusMutexWait[2]
		{
			SmbusMutexWait.Timeout,
			SmbusMutexWait.Unavailable
		};
		for (int i = 0; i < array.Length; i++)
		{
			SmbusMutexWait smbusMutexWait = array[i];
			World world = new World(piix4: true);
			world.Mutex.Inner.Script.Enqueue(smbusMutexWait);
			using GuardedSmbus.DetectionScope detectionScope2 = world.Bus.BeginDetectionScope(world.Admit);
			t.Eq("mutex/" + smbusMutexWait.ToString() + "/original-result", (smbusMutexWait == SmbusMutexWait.Timeout) ? TxResult.Timeout : TxResult.TransportClosed, world.Bus.Probe.ReadByteData(88, 67, out value));
			t.Check("mutex/" + smbusMutexWait.ToString() + "/never-releases-unacquired", world.Mutex.Inner.ReleaseCalls == 0 && world.Backend.CallCount == 0 && world.Backend.PortCalls == 0 && !detectionScope2.Cancelled);
		}
	}

	private static void AtomicBatch(RgbTest t)
	{
		for (int i = 1; i <= 4; i++)
		{
			string text = "atomic/cancel-at-" + i;
			World w = new World(piix4: true);
			SmbusDeviceHandle smbusDeviceHandle = w.Bind(88);
			w.Backend.Port = 3;
			byte pointer = 0;
			w.Backend.Devices[88].OnWrite = (SmbusOp op) =>
			{
				pointer = op.Data[0];
				return true;
			};
			w.Backend.Devices[88].OnRead = (SmbusOp _) => new byte[1] { (byte)(pointer + 1) };
			int boundary = i;
			w.Backend.OnXfer = (int n) =>
			{
				if (n == boundary)
				{
					w.Allowed = false;
				}
			};
			using GuardedSmbus.DetectionScope detectionScope = w.Bus.BeginDetectionScope(w.Admit);
			byte[] array = new byte[2];
			TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 32), SmbusOp.ReadByteData(1), SmbusOp.WriteByteData(0, 48), SmbusOp.ReadByteData(1)), array);
			t.Check(text + "/admitted-pairs-finish-in-order", txResult == TxResult.Ok && w.Backend.CallCount == 4 && array.SequenceEqual(new byte[2] { 33, 49 }) && !detectionScope.Cancelled);
			t.Check(text + "/piix-restored-before-release", w.Backend.Port == 3 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 1 && w.Mutex.Inner.ReleaseCalls == 1 && !w.Mutex.Inner.Held && w.Trace.Events.TakeLast(2).SequenceEqual(new string[2] { "port=3", "mutex-" }));
			t.Eq(text + "/next-batch-not-admitted", TxResult.Held, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 64), SmbusOp.ReadByteData(1)), new byte[1]));
			t.Check(text + "/no-next-native-or-port", detectionScope.Cancelled && w.Backend.CallCount == 4 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 1 && smbusDeviceHandle.Health == DeviceHealthState.Identified);
		}
		World deadline = new World(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle2 = deadline.Bind(88);
		deadline.Backend.Port = 2;
		deadline.Backend.OnXfer = (int _) =>
		{
			deadline.Allowed = false;
			deadline.Clock.Advance(151L);
		};
		using (deadline.Bus.BeginDetectionScope(deadline.Admit))
		{
			t.Eq("atomic/existing-batch-deadline-not-bypassed", TxResult.Aborted, smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 1), SmbusOp.ReadByteData(1)), new byte[1]));
			t.Check("atomic/deadline-still-restores-port", deadline.Backend.CallCount == 1 && deadline.Backend.Port == 2 && deadline.Mutex.Inner.ReleaseCalls == 1 && smbusDeviceHandle2.Health == DeviceHealthState.Identified);
		}
	}

	private static void PromotionAndPermits(RgbTest t)
	{
		World world = new World();
		SmbusDeviceHandle smbusDeviceHandle = world.Bind(89, promote: true);
		SmbusDeviceHandle pending;
		using (GuardedSmbus.DetectionScope detectionScope = world.Bus.BeginDetectionScope(world.Admit))
		{
			pending = world.Bind(88);
			world.Allowed = false;
			t.Check("promotion/final-admission-required", !pending.TryPromote(new FixturePolicy()) && !pending.Promoted && pending.Health == DeviceHealthState.Identified && detectionScope.Cancelled && world.NoIo);
			t.Throws<InvalidOperationException>("promotion/public-entry-also-held", () =>
			{
				pending.Promote(new FixturePolicy());
			});
		}
		t.Check("permits/cancel-removes-new-temporary-only", !world.Bus.HasPermit(88) && world.Bus.HasPermit(89));
		t.Eq("permits/cancelled-handle-cannot-write-after-scope", TxResult.NotPermitted, pending.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1))));
		t.Eq("permits/active-frames-are-not-globally-cancelled", TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2))));
		World world2 = new World();
		SmbusDeviceHandle smbusDeviceHandle2 = world2.Bind(88, promote: true);
		using (GuardedSmbus.DetectionScope detectionScope2 = world2.Bus.BeginDetectionScope(world2.Admit))
		{
			world2.Bind(88);
			world2.Allowed = false;
			t.Check("permits/rebinding-existing-address-cancelled", !detectionScope2.Allowed);
		}
		t.Check("permits/preexisting-address-not-revoked", world2.Bus.HasPermit(88));
		t.Eq("permits/original-handle-remains-usable", TxResult.Ok, smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 3))));
		World world3 = new World();
		using (GuardedSmbus.DetectionScope detectionScope3 = world3.Bus.BeginDetectionScope(world3.Admit))
		{
			SmbusDeviceHandle handle = world3.Bind(88);
			detectionScope3.Retain(handle);
			world3.Bind(89, promote: true);
			world3.Bind(90);
			world3.Allowed = false;
			t.Check("permits/partial-cancellation-observed", !detectionScope3.Allowed);
		}
		t.Check("permits/completed-readonly-and-promoted-results-retained", world3.Bus.HasPermit(88) && world3.Bus.HasPermit(89) && !world3.Bus.HasPermit(90));
		World bind = new World();
		bind.Bus.Probe.ReadByteData(88, 67, out var value);
		bind.Bus.Probe.ReadByteData(88, 68, out value);
		bind.ResetIo();
		bind.Allowed = false;
		using (bind.Bus.BeginDetectionScope(bind.Admit))
		{
			t.Throws<InvalidOperationException>("bind/evidence-does-not-bypass-revoked-admission", () =>
			{
				bind.Bus.Bind(88, new FixturePolicy(), Caps, "blocked");
			});
			t.Throws<InvalidOperationException>("bind/smbios-only-does-not-bypass-revoked-admission", () =>
			{
				bind.Bus.BindWithoutProbe(119, new WriteOnlyPolicy(), Caps, "blocked-unprobed");
			});
			t.Check("bind/denied-creates-no-permit-or-io", !bind.Bus.HasPermit(88) && !bind.Bus.HasPermit(119) && bind.NoIo);
		}
	}

	private static void ExistingSafetyGates(RgbTest t)
	{
		World world = new World();
		SmbusDeviceHandle smbusDeviceHandle = world.Bind(88);
		byte value;
		using (GuardedSmbus.DetectionScope detectionScope = world.Bus.BeginDetectionScope(world.Admit))
		{
			t.Eq("guards/spd-denylist", TxResult.Denied, world.Bus.Probe.ReadByteData(80, 0, out value));
			t.Eq("guards/non-allowlisted-address", TxResult.Denied, world.Bus.Probe.ReadByteData(8, 0, out value));
			t.Eq("guards/protocol-denylist", TxResult.Denied, smbusDeviceHandle.Execute(new SmbusBatch(new SmbusOp(Write: true, SmbusProtocol.Quick, 0, Array.Empty<byte>(), 0))));
			t.Eq("guards/save-shape", TxResult.SaveRefused, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1))));
			t.Eq("guards/register-policy", TxResult.NotPermitted, smbusDeviceHandle.ReadByteData(254, out value));
			t.Eq("guards/invalid-shape", TxResult.ShapeRefused, smbusDeviceHandle.Execute(new SmbusBatch(new SmbusOp(Write: true, SmbusProtocol.ByteData, 0, new byte[2], 0))));
			t.Check("guards/rejections-do-not-reach-mutex", world.NoIo && !detectionScope.Cancelled);
			t.Eq("guards/valid-positive-control", TxResult.Ok, smbusDeviceHandle.ReadByteData(67, out value));
		}
		World world2 = new World();
		world2.Bus.Health.Close("injected-test-close");
		using (world2.Bus.BeginDetectionScope(world2.Admit))
		{
			t.Eq("guards/closed-transport", TxResult.TransportClosed, world2.Bus.Probe.ReadByteData(88, 67, out value));
			t.Check("guards/closed-no-io", world2.NoIo);
		}
		World world3 = new World();
		SmbusDeviceHandle smbusDeviceHandle2 = world3.Bind(88);
		smbusDeviceHandle2.HealthObj.Fail(TxResult.Timeout, "injected-test-disable");
		using (world3.Bus.BeginDetectionScope(world3.Admit))
		{
			t.Eq("guards/disabled-device", TxResult.DeviceDisabled, smbusDeviceHandle2.ReadByteData(67, out value));
			t.Check("guards/disabled-no-io", world3.NoIo);
		}
		World fault = new World(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle3 = fault.Bind(88);
		fault.Backend.Port = 4;
		fault.Backend.FailAt[1] = TxResult.Timeout;
		fault.Backend.OnXfer = (int _) =>
		{
			fault.Allowed = false;
		};
		using (GuardedSmbus.DetectionScope detectionScope2 = fault.Bus.BeginDetectionScope(fault.Admit))
		{
			t.Eq("guards/admitted-native-fault-not-rewritten-held", TxResult.Timeout, smbusDeviceHandle3.ReadByteData(67, out value));
			t.Check("guards/native-fault-preserves-health-and-cleanup", smbusDeviceHandle3.Health == DeviceHealthState.Disabled && !fault.Bus.HasPermit(88) && fault.Backend.CallCount == 1 && fault.Backend.Port == 4 && fault.Backend.PortCalls == 3 && fault.Mutex.Inner.ReleaseCalls == 1 && !detectionScope2.Cancelled);
			t.Check("guards/native-fault-does-not-reopen-admission", !detectionScope2.Allowed && detectionScope2.Cancelled);
		}
		World world4 = new World();
		using (world4.Bus.BeginDetectionScope(world4.Admit))
		{
			int num = 0;
			for (int num2 = 0; num2 < 100; num2++)
			{
				if (world4.Bus.Probe.ReadByteData(88, 67, out value) == TxResult.Ok)
				{
					num++;
				}
			}
			t.Eq("guards/identity-budget-positive-control", 100, num);
			t.Eq("guards/identity-budget-remains-bounded", TxResult.RateLimited, world4.Bus.Probe.ReadByteData(88, 67, out value));
			t.Eq("guards/rate-limit-adds-no-native-call", 100, world4.Backend.CallCount);
			world4.Clock.Advance(1000L);
			t.Eq("guards/rate-window-recovers-normally", TxResult.Ok, world4.Bus.Probe.ReadByteData(88, 67, out value));
		}
	}
}
