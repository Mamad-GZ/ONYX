using System;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			Action afterAcquire = AfterAcquire;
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
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggt());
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
			SmbusDeviceHandle smbusDeviceHandle = Bus.Bind(address, new FixturePolicy(), Caps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggU() + address.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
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

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fue();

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
			string text = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuF());
			World world = new World(piix4: true)
			{
				Allowed = false,
				ThrowAdmission = flag
			};
			using (GuardedSmbus.DetectionScope detectionScope = world.Bus.BeginDetectionScope(world.Admit))
			{
				t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuG(), TxResult.Held, world.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fug(), world.NoIo && detectionScope.Cancelled && !world.Bus.Closed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				int admissionCalls = world.AdmissionCalls;
				world.Allowed = true;
				world.ThrowAdmission = false;
				world.Bus.BeginDetectionPass();
				t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuH(), TxResult.Held, world.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuh(), !detectionScope.Allowed && world.AdmissionCalls == admissionCalls && world.NoIo, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			using GuardedSmbus.DetectionScope detectionScope2 = world.Bus.BeginDetectionScope(world.Admit);
			SmbusDeviceHandle smbusDeviceHandle = world.Bind(88);
			t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuI(), detectionScope2.Allowed && !detectionScope2.Cancelled && smbusDeviceHandle.TryPromote(new FixturePolicy()) && smbusDeviceHandle.Promoted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fui(), TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 66))));
		}
		World world2 = new World(piix4: true)
		{
			RevokeOnAdmission = 2
		};
		using GuardedSmbus.DetectionScope detectionScope3 = world2.Bus.BeginDetectionScope(world2.Admit);
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuJ(), TxResult.Held, world2.Bus.Probe.ReadByteData(88, 67, out value));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuj(), world2.NoIo && detectionScope3.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuK() + item.ToString().ToLowerInvariant();
			World w = new World(piix4: true);
			w.Backend.Port = 3;
			w.Mutex.Inner.Script.Enqueue(item);
			w.Mutex.AfterAcquire = delegate
			{
				w.Allowed = false;
			};
			using (GuardedSmbus.DetectionScope detectionScope = w.Bus.BeginDetectionScope(w.Admit))
			{
				t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuk(), TxResult.Held, w.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuL(), detectionScope.Cancelled && w.Backend.CallCount == 0 && w.Backend.PortCalls == 0 && w.Backend.Port == 3 && w.Mutex.Inner.AcquireCalls == 1 && w.Mutex.Inner.ReleaseCalls == 1 && !w.Mutex.Inner.Held && !w.Bus.Closed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ful(), TxResult.Held, w.Bus.Probe.ReadByteData(88, 68, out value));
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuM(), w.Mutex.Inner.AcquireCalls == 1 && !w.Trace.LogInsideHold(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			w.Mutex.AfterAcquire = null;
			w.Allowed = true;
			using (w.Bus.BeginDetectionScope(w.Admit))
			{
				t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fum(), TxResult.Ok, w.Bus.Probe.ReadByteData(88, 67, out value));
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuN(), w.Backend.Port == 3 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 2 && w.Mutex.Inner.ReleaseCalls == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		array = new SmbusMutexWait[2]
		{
			SmbusMutexWait.Timeout,
			SmbusMutexWait.Unavailable
		};
		for (int j = 0; j < array.Length; j++)
		{
			SmbusMutexWait smbusMutexWait = array[j];
			World world = new World(piix4: true);
			world.Mutex.Inner.Script.Enqueue(smbusMutexWait);
			using GuardedSmbus.DetectionScope detectionScope3 = world.Bus.BeginDetectionScope(world.Admit);
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuK() + smbusMutexWait.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fun(), (smbusMutexWait == SmbusMutexWait.Timeout) ? TxResult.Timeout : TxResult.TransportClosed, world.Bus.Probe.ReadByteData(88, 67, out value));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuK() + smbusMutexWait.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuO(), world.Mutex.Inner.ReleaseCalls == 0 && world.Backend.CallCount == 0 && world.Backend.PortCalls == 0 && !detectionScope3.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void AtomicBatch(RgbTest t)
	{
		for (int i = 1; i <= 4; i++)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuo() + i;
			World w = new World(piix4: true);
			SmbusDeviceHandle smbusDeviceHandle = w.Bind(88);
			w.Backend.Port = 3;
			byte pointer = 0;
			w.Backend.Devices[88].OnWrite = delegate(SmbusOp op)
			{
				pointer = op.Data[0];
				return true;
			};
			w.Backend.Devices[88].OnRead = (SmbusOp _) => new byte[1] { (byte)(pointer + 1) };
			int boundary = i;
			w.Backend.OnXfer = delegate(int n)
			{
				if (n == boundary)
				{
					w.Allowed = false;
				}
			};
			using GuardedSmbus.DetectionScope detectionScope = w.Bus.BeginDetectionScope(w.Admit);
			byte[] array = new byte[2];
			TxResult txResult = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 32), SmbusOp.ReadByteData(1), SmbusOp.WriteByteData(0, 48), SmbusOp.ReadByteData(1)), array);
			t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuP(), txResult == TxResult.Ok && w.Backend.CallCount == 4 && array.SequenceEqual(new byte[2] { 33, 49 }) && !detectionScope.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fup(), w.Backend.Port == 3 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 1 && w.Mutex.Inner.ReleaseCalls == 1 && !w.Mutex.Inner.Held && w.Trace.Events.TakeLast(2).SequenceEqual(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qf()
			}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Eq(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuq(), TxResult.Held, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 64), SmbusOp.ReadByteData(1)), new byte[1]));
			t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuR(), detectionScope.Cancelled && w.Backend.CallCount == 4 && w.Backend.PortCalls == 3 && w.Mutex.Inner.AcquireCalls == 1 && smbusDeviceHandle.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World deadline = new World(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle2 = deadline.Bind(88);
		deadline.Backend.Port = 2;
		deadline.Backend.OnXfer = delegate
		{
			deadline.Allowed = false;
			deadline.Clock.Advance(151L);
		};
		using (deadline.Bus.BeginDetectionScope(deadline.Admit))
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fur(), TxResult.Aborted, smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(0, 1), SmbusOp.ReadByteData(1)), new byte[1]));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuS(), deadline.Backend.CallCount == 1 && deadline.Backend.Port == 2 && deadline.Mutex.Inner.ReleaseCalls == 1 && smbusDeviceHandle2.Health == DeviceHealthState.Identified, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fus(), !pending.TryPromote(new FixturePolicy()) && !pending.Promoted && pending.Health == DeviceHealthState.Identified && detectionScope.Cancelled && world.NoIo, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuT(), delegate
			{
				pending.Promote(new FixturePolicy());
			});
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fut(), !world.Bus.HasPermit(88) && world.Bus.HasPermit(89), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuU(), TxResult.NotPermitted, pending.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 1))));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuu(), TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 2))));
		World world2 = new World();
		SmbusDeviceHandle smbusDeviceHandle2 = world2.Bind(88, promote: true);
		using (GuardedSmbus.DetectionScope detectionScope2 = world2.Bus.BeginDetectionScope(world2.Admit))
		{
			world2.Bind(88);
			world2.Allowed = false;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuV(), !detectionScope2.Allowed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuv(), world2.Bus.HasPermit(88), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuW(), TxResult.Ok, smbusDeviceHandle2.Execute(new SmbusBatch(SmbusOp.WriteByteData(16, 3))));
		World world3 = new World();
		using (GuardedSmbus.DetectionScope detectionScope3 = world3.Bus.BeginDetectionScope(world3.Admit))
		{
			SmbusDeviceHandle handle = world3.Bind(88);
			detectionScope3.Retain(handle);
			world3.Bind(89, promote: true);
			world3.Bind(90);
			world3.Allowed = false;
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuw(), !detectionScope3.Allowed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuX(), world3.Bus.HasPermit(88) && world3.Bus.HasPermit(89) && !world3.Bus.HasPermit(90), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		World bind = new World();
		bind.Bus.Probe.ReadByteData(88, 67, out var value);
		bind.Bus.Probe.ReadByteData(88, 68, out value);
		bind.ResetIo();
		bind.Allowed = false;
		using (bind.Bus.BeginDetectionScope(bind.Admit))
		{
			t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fux(), delegate
			{
				bind.Bus.Bind(88, new FixturePolicy(), Caps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKJ());
			});
			t.Throws<InvalidOperationException>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuY(), delegate
			{
				bind.Bus.BindWithoutProbe(119, new WriteOnlyPolicy(), Caps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggu());
			});
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuy(), !bind.Bus.HasPermit(88) && !bind.Bus.HasPermit(119) && bind.NoIo, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void ExistingSafetyGates(RgbTest t)
	{
		World world = new World();
		SmbusDeviceHandle smbusDeviceHandle = world.Bind(88);
		byte value;
		using (GuardedSmbus.DetectionScope detectionScope = world.Bus.BeginDetectionScope(world.Admit))
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuZ(), TxResult.Denied, world.Bus.Probe.ReadByteData(80, 0, out value));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuz(), TxResult.Denied, world.Bus.Probe.ReadByteData(8, 0, out value));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVA(), TxResult.Denied, smbusDeviceHandle.Execute(new SmbusBatch(new SmbusOp(Write: true, SmbusProtocol.Quick, 0, Array.Empty<byte>(), 0))));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVa(), TxResult.SaveRefused, smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(130, 1))));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVB(), TxResult.NotPermitted, smbusDeviceHandle.ReadByteData(254, out value));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVb(), TxResult.ShapeRefused, smbusDeviceHandle.Execute(new SmbusBatch(new SmbusOp(Write: true, SmbusProtocol.ByteData, 0, new byte[2], 0))));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVC(), world.NoIo && !detectionScope.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVc(), TxResult.Ok, smbusDeviceHandle.ReadByteData(67, out value));
		}
		World world2 = new World();
		world2.Bus.Health.Close(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVD());
		using (world2.Bus.BeginDetectionScope(world2.Admit))
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVd(), TxResult.TransportClosed, world2.Bus.Probe.ReadByteData(88, 67, out value));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVE(), world2.NoIo, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world3 = new World();
		SmbusDeviceHandle smbusDeviceHandle2 = world3.Bind(88);
		smbusDeviceHandle2.HealthObj.Fail(TxResult.Timeout, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVe());
		using (world3.Bus.BeginDetectionScope(world3.Admit))
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVF(), TxResult.DeviceDisabled, smbusDeviceHandle2.ReadByteData(67, out value));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVf(), world3.NoIo, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World fault = new World(piix4: true);
		SmbusDeviceHandle smbusDeviceHandle3 = fault.Bind(88);
		fault.Backend.Port = 4;
		fault.Backend.FailAt[1] = TxResult.Timeout;
		fault.Backend.OnXfer = delegate
		{
			fault.Allowed = false;
		};
		using (GuardedSmbus.DetectionScope detectionScope3 = fault.Bus.BeginDetectionScope(fault.Admit))
		{
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVG(), TxResult.Timeout, smbusDeviceHandle3.ReadByteData(67, out value));
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVg(), smbusDeviceHandle3.Health == DeviceHealthState.Disabled && !fault.Bus.HasPermit(88) && fault.Backend.CallCount == 1 && fault.Backend.Port == 4 && fault.Backend.PortCalls == 3 && fault.Mutex.Inner.ReleaseCalls == 1 && !detectionScope3.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVH(), !detectionScope3.Allowed && detectionScope3.Cancelled, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		World world4 = new World();
		using (world4.Bus.BeginDetectionScope(world4.Admit))
		{
			int num = 0;
			for (int i = 0; i < 100; i++)
			{
				if (world4.Bus.Probe.ReadByteData(88, 67, out value) == TxResult.Ok)
				{
					num++;
				}
			}
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVh(), 100, num);
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVI(), TxResult.RateLimited, world4.Bus.Probe.ReadByteData(88, 67, out value));
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVi(), 100, world4.Backend.CallCount);
			world4.Clock.Advance(1000L);
			t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FVJ(), TxResult.Ok, world4.Bus.Probe.ReadByteData(88, 67, out value));
		}
	}
}
