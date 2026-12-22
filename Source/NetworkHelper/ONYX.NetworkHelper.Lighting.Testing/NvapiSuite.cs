using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class NvapiSuite : IRgbSelftestSuite
{
	private struct NvI2cInfoV3Layout
	{
		public uint Version;

		public uint DisplayMask;

		public byte IsDdcPort;

		public byte DevAddress;

		public nint RegAddress;

		public uint RegAddrSize;

		public nint Data;

		public uint Size;

		public uint LegacySpeed;

		public int SpeedKhz;

		public byte PortId;

		public uint IsPortIdSet;
	}

	private const long H0 = 4096L;

	private const long H1 = 8192L;

	private const uint OwnerDev = 738529502u;

	private const uint OwnerSub = 1098978392u;

	private const uint Master5080Dev = 738332894u;

	private const uint Master5080Sub = 1098257496u;

	private const uint EneDev = 570626270u;

	private const uint EneSub = 2289045571u;

	private const uint Fusion1Dev = 453382366u;

	private const uint Fusion1Sub = 927732824u;

	private const uint MsiV2Dev = 646189278u;

	private const uint MsiV2Sub = 1359090786u;

	private const string V2Literal = "40 00 03 00 00 00 00 00 00 54 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00";

	private const string V12Literal = "40 00 03 00 00 00 00 00 00 D0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00";

	private readonly List<SimNvapiApi> _sims = new List<SimNvapiApi>();

	private const int SlowSampleMsForTest = 20;

	public string Name => "nvapi";

	public int Order => 21;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Layout(t);
		Validate(t);
		QuadAndEnumerate(t);
		State(t);
		Vectors(t);
		Zotac4ASpeed(t);
		V3ThroughGuard(t);
		V8ThroughGuard(t);
		V9ThroughGuard(t);
		V13(t);
		Deny(t);
		Refusals(t);
		V11(t);
		Session0(t);
		SlowCallCutoff(t);
		LatencyRecovery(t);
		BoundedDiagnostics(t);
		NativeStatic(t);
		t.Eq("sim/no-malformed-image", 0, _sims.Sum((SimNvapiApi s) => s.Malformed));
		t.Check("sim/receive-buffers-zeroed", _sims.All((SimNvapiApi s) => s.Calls.All((SimNvCall c) => c.ZeroedBeforeRead)));
		t.Check("sim/port-1-no-ddc-everywhere", _sims.All((SimNvapiApi s) => s.Calls.All((SimNvCall c) => c.Info[52] == 1 && c.Info[8] == 0)));
	}

	private void SlowCallCutoff(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		foreach (bool flag in array)
		{
			int[] array2 = new int[2] { 0, -1 };
			for (int j = 0; j < array2.Length; j++)
			{
				int item = array2[j];
				FakeClock clock = new FakeClock(1000000L);
				SimNvapiApi simNvapiApi = Sim();
				simNvapiApi.AddGpu(4096L, 612634846u, 956306530u);
				simNvapiApi.AddGpu(8192L, 738529502u, 1098978392u);
				simNvapiApi.AddDevice(4096L, 104).Regs[34] = 19;
				NvapiI2cBackend nvapiI2cBackend = new NvapiI2cBackend(simNvapiApi, clock);
				IReadOnlyList<GpuBusInfo> readOnlyList = nvapiI2cBackend.Enumerate();
				GpuBusKey key = readOnlyList[0].Key;
				string text = "latency/" + (flag ? "write" : "read") + "/" + item;
				GpuOp op = (flag ? GpuOp.WriteByteData(48, 68) : GpuOp.ReadByteData(34));
				byte[] array3 = new byte[1];
				simNvapiApi.OnI2c = () =>
				{
					clock.Advance(99L);
				};
				t.Check(text + "/below-limit", nvapiI2cBackend.Execute(key, 104, in op, array3) == 0 && !nvapiI2cBackend.LatencyTripped);
				simNvapiApi.OnI2c = () =>
				{
					clock.Advance(100L);
				};
				simNvapiApi.StatusNext.Enqueue(item);
				array3[0] = 0;
				t.Check(text + "/trip", nvapiI2cBackend.Execute(key, 104, in op, array3) == -910010 && nvapiI2cBackend.LatencyTripped && nvapiI2cBackend.TransportState == "unavailable" && array3[0] == 0);
				int totalApiCalls = simNvapiApi.TotalApiCalls;
				clock.Advance(60000L);
				int num = nvapiI2cBackend.Execute(key, 104, GpuOp.WriteByteData(49, 85), Span<byte>.Empty);
				int num2 = nvapiI2cBackend.Execute(readOnlyList[1].Key, 117, GpuOp.RawRead(4), new byte[4]);
				IReadOnlyList<GpuBusInfo> readOnlyList2 = nvapiI2cBackend.Enumerate();
				t.Check(text + "/latched-no-api", num == -910010 && num2 == -910010 && readOnlyList2.Count == 0 && simNvapiApi.TotalApiCalls == totalApiCalls);
			}
		}
	}

	private void LatencyRecovery(RgbTest t)
	{
		bool[] array = new bool[2] { false, true };
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = array[i];
			FakeClock clock = new FakeClock(1000000L);
			SimNvapiApi simNvapiApi = Sim();
			simNvapiApi.AddGpu(4096L, 612634846u, 956306530u);
			simNvapiApi.AddGpu(8192L, 738529502u, 1098978392u);
			simNvapiApi.AddDevice(4096L, 104).Regs[34] = 19;
			NvapiI2cBackend nvapiI2cBackend = new NvapiI2cBackend(simNvapiApi, clock);
			GpuBusKey key = nvapiI2cBackend.Enumerate()[0].Key;
			simNvapiApi.OnI2c = () =>
			{
				clock.Advance(100L);
			};
			nvapiI2cBackend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
			int totalApiCalls = simNvapiApi.TotalApiCalls;
			string text = "recovery/" + flag + "/";
			clock.Advance(59999L);
			t.Check(text + "cooldown-no-native-call", !nvapiI2cBackend.TryRecoverLatency() && simNvapiApi.TotalApiCalls == totalApiCalls && nvapiI2cBackend.LatencyState == "latency_wait");
			clock.Advance(1L);
			t.Check(text + "ready-not-automatic", nvapiI2cBackend.LatencyTripped && nvapiI2cBackend.LatencyState == "latency_retry");
			if (flag)
			{
				simNvapiApi.Gpus[1] = (new IntPtr(8192L), 738332894u, 1098257496u, 0);
			}
			simNvapiApi.OnI2c = null;
			t.Check(text + "verify-original-handles", nvapiI2cBackend.TryRecoverLatency() == !flag && simNvapiApi.EnumCalls == 1 && simNvapiApi.IdsHandles.TakeLast(2).SequenceEqual(new nint[2]
			{
				new IntPtr(4096L),
				new IntPtr(8192L)
			}));
			if (!flag)
			{
				t.Check(text + "wire-restored", nvapiI2cBackend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]) == 0);
				simNvapiApi.OnI2c = () =>
				{
					clock.Advance(100L);
				};
				nvapiI2cBackend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
			}
			totalApiCalls = simNvapiApi.TotalApiCalls;
			clock.Advance(600000L);
			t.Check(text + "one-attempt-per-session", !nvapiI2cBackend.TryRecoverLatency() && nvapiI2cBackend.LatencyState == "latency_restart" && nvapiI2cBackend.Execute(key, 104, GpuOp.WriteByteData(48, 1), Span<byte>.Empty) == -910010 && simNvapiApi.TotalApiCalls == totalApiCalls);
		}
	}

	private void BoundedDiagnostics(RgbTest t)
	{
		FakeClock clock = new FakeClock(0L);
		SimNvapiApi simNvapiApi = Sim();
		simNvapiApi.AddGpu(4096L, 612634846u, 956306530u);
		simNvapiApi.AddDevice(4096L, 104).Regs[34] = 19;
		NvapiI2cBackend backend = new NvapiI2cBackend(simNvapiApi, clock);
		GpuBusKey key = backend.Enumerate()[0].Key;
		CaptureLogSink capture = RgbSelftestRunner.Capture;
		int count = capture.Lines.Count;
		for (int i = 0; i < 2000; i++)
		{
			backend.Execute(key, 104, GpuOp.WriteByteData(48, 1), Span<byte>.Empty);
			backend.PollDiagnostics();
		}
		t.Check("diagnostics/success-burst-no-log", capture.Lines.Count == count);
		int num = capture.Count("nvapi first I2C error:");
		for (int j = 0; j < 100; j++)
		{
			simNvapiApi.StatusNext.Enqueue(-1);
			backend.Execute(key, 104, GpuOp.WriteByteData(49, 2), Span<byte>.Empty);
		}
		t.Check("diagnostics/error-storm-one-detail", capture.Count("nvapi first I2C error:") == num + 1 && capture.Lines.Last().Contains("pci=10DE:2484:1462:3900", StringComparison.OrdinalIgnoreCase) && capture.Lines.Last().Contains("reg=0x31 len=1 elapsed=0ms status=-1", StringComparison.Ordinal));
		simNvapiApi.OnI2c = () =>
		{
			clock.Advance(20L);
		};
		backend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
		int num2 = capture.Count("nvapi I2C summary");
		int totalApiCalls = simNvapiApi.TotalApiCalls;
		clock.Advance(60000 - clock.NowMs - 1);
		backend.PollDiagnostics();
		t.Eq("diagnostics/no-early-summary", num2, capture.Count("nvapi I2C summary"));
		clock.Advance(1L);
		backend.PollDiagnostics();
		t.Check("diagnostics/accurate-summary-no-hardware", capture.Count("nvapi I2C summary") == num2 + 1 && capture.Lines.Last().Contains("reads=1 writes=2100 errors=100 slow20=1 total_ms=20 max_ms=20 cutoff=0") && simNvapiApi.TotalApiCalls == totalApiCalls);
		for (int num3 = 0; num3 < 10000; num3++)
		{
			backend.PollDiagnostics();
		}
		clock.Advance(600000L);
		backend.PollDiagnostics();
		t.Eq("diagnostics/repeated-polls-and-idle-silent", num2 + 1, capture.Count("nvapi I2C summary"));
		clock.Advance(600000L);
		bool nonblocking = false;
		simNvapiApi.OnI2c = () =>
		{
			nonblocking = Task.Run((Action)backend.PollDiagnostics).Wait(TimeSpan.FromSeconds(2.0));
		};
		backend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
		t.Check("diagnostics/busy-driver-poll-does-not-wait", nonblocking);
		simNvapiApi.OnI2c = () =>
		{
			clock.Advance(100L);
		};
		int num4 = capture.Count("nvapi RGB latency cutoff:");
		backend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
		for (int num5 = 0; num5 < 1000; num5++)
		{
			backend.Execute(key, 104, GpuOp.ReadByteData(34), new byte[1]);
		}
		t.Check("diagnostics/cutoff-once-with-identity", capture.Count("nvapi RGB latency cutoff:") == num4 + 1 && capture.Lines.Last().Contains("pci=10DE:2484:1462:3900", StringComparison.OrdinalIgnoreCase) && capture.Lines.Last().Contains("reg=0x22 len=1 elapsed=100ms status=0"));
	}

	private static void Layout(RgbTest t)
	{
		t.Check("layout/x64-process", Environment.Is64BitProcess);
		t.Eq("layout/size-64", 64, 64);
		t.Eq("layout/marshal-size-64", 64, Marshal.SizeOf<NvI2cInfoV3Layout>());
		Type typeFromHandle = typeof(NvI2cInfoV3Layout);
		t.Eq("layout/off-version", 0, (int)Marshal.OffsetOf(typeFromHandle, "Version"));
		t.Eq("layout/off-displayMask", 4, (int)Marshal.OffsetOf(typeFromHandle, "DisplayMask"));
		t.Eq("layout/off-isDdcPort", 8, (int)Marshal.OffsetOf(typeFromHandle, "IsDdcPort"));
		t.Eq("layout/off-devAddress", 9, (int)Marshal.OffsetOf(typeFromHandle, "DevAddress"));
		t.Eq("layout/off-regAddress", 16, (int)Marshal.OffsetOf(typeFromHandle, "RegAddress"));
		t.Eq("layout/off-regAddrSize", 24, (int)Marshal.OffsetOf(typeFromHandle, "RegAddrSize"));
		t.Eq("layout/off-data", 32, (int)Marshal.OffsetOf(typeFromHandle, "Data"));
		t.Eq("layout/off-size", 40, (int)Marshal.OffsetOf(typeFromHandle, "Size"));
		t.Eq("layout/off-legacySpeed", 44, (int)Marshal.OffsetOf(typeFromHandle, "LegacySpeed"));
		t.Eq("layout/off-speedKhz", 48, (int)Marshal.OffsetOf(typeFromHandle, "SpeedKhz"));
		t.Eq("layout/off-portId", 52, (int)Marshal.OffsetOf(typeFromHandle, "PortId"));
		t.Eq("layout/off-isPortIdSet", 56, (int)Marshal.OffsetOf(typeFromHandle, "IsPortIdSet"));
		t.Eq("layout/spec-offsets", "00 04 08 09 10 18 20 28 2C 30 34 38", string.Join(" ", new int[12]
		{
			0, 4, 8, 9, 16, 24, 32, 40, 44, 48,
			52, 56
		}.Select((int o) => o.ToString("X2"))));
		t.Eq("layout/version-word", 196672u, 196672u);
		byte[] array = NvI2cInfo.Build(234, hasRegister: false, 64);
		if (Environment.Is64BitProcess)
		{
			NvI2cInfo.SetPointers(array, new IntPtr(1234605616436508552L), new IntPtr(81985529216486895L));
			t.Hex("layout/reg-pointer-bytes", "88 77 66 55 44 33 22 11", array.AsSpan(16, 8));
			t.Hex("layout/data-pointer-bytes", "EF CD AB 89 67 45 23 01", array.AsSpan(32, 8));
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			NvI2cInfoV3Layout nvI2cInfoV3Layout;
			try
			{
				nvI2cInfoV3Layout = Marshal.PtrToStructure<NvI2cInfoV3Layout>(gCHandle.AddrOfPinnedObject());
			}
			finally
			{
				gCHandle.Free();
			}
			t.Check("layout/struct-roundtrip", nvI2cInfoV3Layout.Version == 196672 && nvI2cInfoV3Layout.DisplayMask == 0 && nvI2cInfoV3Layout.IsDdcPort == 0 && nvI2cInfoV3Layout.DevAddress == 234 && nvI2cInfoV3Layout.RegAddress == new IntPtr(1234605616436508552L) && nvI2cInfoV3Layout.RegAddrSize == 0 && nvI2cInfoV3Layout.Data == new IntPtr(81985529216486895L) && nvI2cInfoV3Layout.Size == 64 && nvI2cInfoV3Layout.LegacySpeed == 65535 && nvI2cInfoV3Layout.SpeedKhz == 0 && nvI2cInfoV3Layout.PortId == 1 && nvI2cInfoV3Layout.IsPortIdSet == 1, "fields " + nvI2cInfoV3Layout.Version.ToString("X8") + " " + nvI2cInfoV3Layout.DevAddress.ToString("X2") + " " + nvI2cInfoV3Layout.Size + " " + nvI2cInfoV3Layout.PortId + " " + nvI2cInfoV3Layout.IsPortIdSet);
			NvI2cInfo.ClearPointers(array);
			t.Check("layout/clear-pointers", array.AsSpan(16, 8).ToArray().All((byte b) => b == 0) && array.AsSpan(32, 8).ToArray().All((byte b) => b == 0));
		}
		t.Throws<ArgumentException>("layout/build-rejects-unshifted", () =>
		{
			NvI2cInfo.Build(117, hasRegister: false, 4);
		});
		t.Throws<ArgumentOutOfRangeException>("layout/build-rejects-65", () =>
		{
			NvI2cInfo.Build(234, hasRegister: false, 65);
		});
		t.Throws<ArgumentOutOfRangeException>("layout/build-rejects-0", () =>
		{
			NvI2cInfo.Build(234, hasRegister: false, 0);
		});
		t.Eq("layout/img-template-is-v2", "40 00 03 00 00 00 00 00 00 54 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00", Img("54", 1, 1));
	}

	private static void Validate(RgbTest t)
	{
		byte[] array = NvI2cInfo.Build(84, hasRegister: true, 1);
		t.Check("validate/good", NvI2cInfo.Validate(array, new byte[1] { 32 }, new byte[1], write: false, out string reason));
		Bad(t, "validate/ddc", 84, reg: true, 1, (byte[] b) =>
		{
			b[8] = 1;
		}, "ddc");
		Bad(t, "validate/port-2", 84, reg: true, 1, (byte[] b) =>
		{
			b[52] = 2;
		}, "port");
		Bad(t, "validate/speed", 84, reg: true, 1, (byte[] b) =>
		{
			b[48] = 6;
		}, "speed");
		Bad(t, "validate/display-mask", 84, reg: true, 1, (byte[] b) =>
		{
			b[4] = 1;
		}, "displayMask");
		Bad(t, "validate/pointer-preset", 84, reg: true, 1, (byte[] b) =>
		{
			b[32] = 1;
		}, "pointer-preset");
		Bad(t, "validate/padding", 84, reg: true, 1, (byte[] b) =>
		{
			b[10] = 1;
		}, "padding");
		byte[] array2 = new byte[3] { 160, 108, 48 };
		for (int num = 0; num < array2.Length; num++)
		{
			byte devAddress = array2[num];
			byte[] array3 = NvI2cInfo.Build(devAddress, hasRegister: true, 1);
			t.Check("validate/denied-dev-" + devAddress.ToString("X2"), !NvI2cInfo.Validate(array3, new byte[1], new byte[1], write: false, out string reason2) && reason2 == "denied-address", reason2);
		}
		t.Check("validate/sapphire-0x28-passes", NvI2cInfo.Validate(NvI2cInfo.Build(80, hasRegister: true, 1), new byte[1], new byte[1], write: false, out reason));
		t.Check("validate/reg-mismatch", !NvI2cInfo.Validate(NvI2cInfo.Build(84, hasRegister: true, 1), null, new byte[1], write: false, out string reason3) && reason3 == "regAddrSize", reason3);
		t.Check("validate/size-mismatch", !NvI2cInfo.Validate(NvI2cInfo.Build(84, hasRegister: true, 2), new byte[1], new byte[1], write: true, out string reason4) && reason4 == "size", reason4);
		t.Check("validate/read-over-32", !NvI2cInfo.Validate(NvI2cInfo.Build(234, hasRegister: false, 33), null, new byte[33], write: false, out string reason5) && reason5 == "size", reason5);
		t.Check("validate/reg-write-over-33", !NvI2cInfo.Validate(NvI2cInfo.Build(206, hasRegister: true, 34), new byte[1] { 3 }, new byte[34], write: true, out string reason6) && reason6 == "size", reason6);
		t.Check("validate/raw-write-64-ok", NvI2cInfo.Validate(NvI2cInfo.Build(234, hasRegister: false, 64), null, new byte[64], write: true, out reason));
	}

	private void Zotac4ASpeed(RgbTest t)
	{
		var (nvapiI2cBackend, simNvapiApi, readOnlyList) = Make((4096L, 788795614u, 392436186u, 0), (8192L, 738529502u, 1098978392u, 0));
		simNvapiApi.AddDevice(4096L, 74);
		simNvapiApi.AddDevice(4096L, 73);
		simNvapiApi.AddDevice(8192L, 74);
		int num = nvapiI2cBackend.Execute(readOnlyList[0].Key, 74, GpuOp.ReadI2cBlock(90, 32), new byte[32]);
		t.Check("4a/identity-10khz-enum-2", num == 0 && simNvapiApi.Calls.Count == 1 && simNvapiApi.Calls[0].Info[48] == 2 && simNvapiApi.Calls[0].Info[9] == 148 && simNvapiApi.Calls[0].Reg.SequenceEqual(new byte[1] { 90 }));
		byte[] array = new byte[10] { 0, 1, 0, 18, 52, 86, 45, 10, 8, 0 };
		int ok;
		if (nvapiI2cBackend.Execute(readOnlyList[0].Key, 74, GpuOp.WriteI2cBlock(90, array), Span<byte>.Empty) == 0)
		{
			List<SimNvCall> calls = simNvapiApi.Calls;
			if (calls[calls.Count - 1].Write)
			{
				List<SimNvCall> calls2 = simNvapiApi.Calls;
				if (calls2[calls2.Count - 1].Info[48] == 2)
				{
					List<SimNvCall> calls3 = simNvapiApi.Calls;
					ok = (calls3[calls3.Count - 1].Data.SequenceEqual(array) ? 1 : 0);
					goto IL_01d9;
				}
			}
		}
		ok = 0;
		goto IL_01d9;
		IL_01d9:
		t.Check("4a/write-10khz-no-length-prefix", (byte)ok != 0);
		nvapiI2cBackend.Execute(readOnlyList[1].Key, 74, GpuOp.ReadI2cBlock(90, 32), new byte[32]);
		nvapiI2cBackend.Execute(readOnlyList[0].Key, 73, GpuOp.RawRead(32), new byte[32]);
		t.Check("4a/speed-does-not-leak-to-other-gpu-or-address", simNvapiApi.Calls.Count == 4 && simNvapiApi.Calls[2].Info[48] == 0 && simNvapiApi.Calls[3].Info[48] == 0);
		t.Throws<ArgumentOutOfRangeException>("4a/reject-10khz-other-address", () =>
		{
			NvI2cInfo.Build(146, hasRegister: true, 32, 2u);
		});
		t.Throws<ArgumentOutOfRangeException>("4a/reject-literal-10-as-enum", () =>
		{
			NvI2cInfo.Build(148, hasRegister: true, 32, 10u);
		});
		Bad(t, "4a/validate-reject-speed-other-address", 146, reg: true, 32, (byte[] x) =>
		{
			x[48] = 2;
		}, "speed");
	}

	private static void Bad(RgbTest t, string row, byte dev, bool reg, int size, Action<byte[]> mutate, string reason)
	{
		byte[] array = NvI2cInfo.Build(dev, reg, size);
		mutate(array);
		bool flag = NvI2cInfo.Validate(array, (!reg) ? null : new byte[1] { 32 }, new byte[size], write: false, out string reason2);
		t.Check(row, !flag && reason2 == reason, "ok=" + flag + " why=" + reason2);
	}

	private void QuadAndEnumerate(RgbTest t)
	{
		t.Eq("v1/split", "10DE:2C05:1458:4181", GpuQuad.FromNv(738529502u, 1098978392u).ToString());
		(NvapiI2cBackend B, SimNvapiApi Sim, IReadOnlyList<GpuBusInfo> Infos) tuple = Make((4096L, 738529502u, 1098978392u, 0));
		SimNvapiApi item = tuple.Sim;
		IReadOnlyList<GpuBusInfo> item2 = tuple.Infos;
		t.Eq("v1/one-bus", 1, item2.Count);
		t.Eq("v1/key", new GpuBusKey(GpuBusType.Nv, 0, -1), (item2.Count > 0) ? item2[0].Key : default(GpuBusKey));
		t.Eq("v1/quad-from-handle", "10DE:2C05:1458:4181", (item2.Count > 0) ? item2[0].Quad.ToString() : "");
		t.Check("v1/ids-asked-that-handle", item.IdsHandles.Count == 1 && item.IdsHandles[0] == new IntPtr(4096L));
		t.Eq("v1/enumerate-no-i2c", 0, item.I2cCalls);
		t.Check("v1/allowlist-row-0x75", GpuAllowlist.IsEnabled(item2[0].Quad, GpuBusType.Nv, 117));
		var (nvapiI2cBackend, simNvapiApi, readOnlyList) = Make((4096L, 738529502u, 1098978392u, 0), (8192L, 646189278u, 1359090786u, 0));
		t.Eq("v1/two-quads", "10DE:2C05:1458:4181|10DE:2684:1462:5102", string.Join("|", readOnlyList.Select((GpuBusInfo i) => i.Quad.ToString())));
		simNvapiApi.AddDevice(4096L, 104);
		simNvapiApi.AddDevice(8192L, 104).Regs[34] = 90;
		byte[] array = new byte[1];
		int num = nvapiI2cBackend.Execute(readOnlyList[1].Key, 104, GpuOp.ReadByteData(34), array);
		t.Check("v1/key1-goes-to-handle1", num == 0 && simNvapiApi.Calls.Count == 1 && simNvapiApi.Calls[0].Handle == new IntPtr(8192L) && array[0] == 90, "st=" + num);
		int num2 = nvapiI2cBackend.Execute(readOnlyList[0].Key, 104, GpuOp.ReadByteData(34), array);
		t.Check("v1/key0-goes-to-handle0", num2 == 0 && simNvapiApi.Calls.Count == 2 && simNvapiApi.Calls[1].Handle == new IntPtr(4096L) && array[0] == 0);
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		var (nvapiI2cBackend2, simNvapiApi2, readOnlyList2) = Make((4096L, 738529502u, 1098978392u, -1), (8192L, 738529502u, 1098978392u, 0));
		t.Eq("enum/skip-failed-ids-count", 1, readOnlyList2.Count);
		t.Eq("enum/skip-keeps-handle-index", 1, (readOnlyList2.Count > 0) ? readOnlyList2[0].Key.Index : (-99));
		t.Eq("enum/skip-asked-both", 2, simNvapiApi2.IdsCalls);
		t.Eq("enum/skip-no-i2c", 0, simNvapiApi2.I2cCalls);
		t.Eq("enum/skip-logged-once", 1, RgbSelftestRunner.Capture.Count("pci ids status -1"));
		simNvapiApi2.AddDevice(4096L, 117);
		int totalApiCalls = simNvapiApi2.TotalApiCalls;
		int num3 = nvapiI2cBackend2.Execute(new GpuBusKey(GpuBusType.Nv, 0, -1), 117, GpuOp.RawRead(4), new byte[4]);
		t.Check("enum/skipped-handle-refused", num3 == -910004 && simNvapiApi2.TotalApiCalls == totalApiCalls, "st=" + num3);
		int num4 = nvapiI2cBackend2.Execute(readOnlyList2[0].Key, 117, GpuOp.RawRead(4), new byte[4]);
		t.Check("enum/kept-handle-positive", num4 == -1 && simNvapiApi2.I2cCalls == 1 && simNvapiApi2.Calls[0].Handle == new IntPtr(8192L), "st=" + num4);
		IReadOnlyList<GpuBusInfo> item3 = Make((4096L, 1941901314u, 3830455714u, 0)).Infos;
		t.Eq("enum/non-nvidia-skipped", 0, item3.Count);
		SimNvapiApi simNvapiApi3 = Sim();
		simNvapiApi3.AddGpu(4096L, 738529502u, 1098978392u);
		simNvapiApi3.EnumCountOverride = 65;
		NvapiI2cBackend nvapiI2cBackend3 = new NvapiI2cBackend(simNvapiApi3);
		t.Check("enum/count-out-of-range", nvapiI2cBackend3.Enumerate().Count == 0 && simNvapiApi3.IdsCalls == 0 && nvapiI2cBackend3.TransportState == "unavailable", nvapiI2cBackend3.TransportState);
	}

	private void State(RgbTest t)
	{
		NvapiI2cBackend nvapiI2cBackend = new NvapiI2cBackend(Sim());
		t.Eq("state/before-enumerate", "none", nvapiI2cBackend.TransportState);
		t.Eq("state/type-nv", GpuBusType.Nv, nvapiI2cBackend.Type);
		SimNvapiApi simNvapiApi = Sim();
		simNvapiApi.InitStatus = -910006;
		NvapiI2cBackend nvapiI2cBackend2 = new NvapiI2cBackend(simNvapiApi);
		t.Check("state/library-missing", nvapiI2cBackend2.Enumerate().Count == 0 && nvapiI2cBackend2.TransportState == "none" && simNvapiApi.EnumCalls == 0, nvapiI2cBackend2.TransportState);
		SimNvapiApi simNvapiApi2 = Sim();
		simNvapiApi2.InitStatus = -1;
		NvapiI2cBackend nvapiI2cBackend3 = new NvapiI2cBackend(simNvapiApi2);
		t.Check("state/init-failed", nvapiI2cBackend3.Enumerate().Count == 0 && nvapiI2cBackend3.TransportState == "unavailable", nvapiI2cBackend3.TransportState);
		simNvapiApi2.InitStatus = 0;
		simNvapiApi2.AddGpu(4096L, 738529502u, 1098978392u);
		t.Check("state/init-retried-after-fail", nvapiI2cBackend3.Enumerate().Count == 1 && simNvapiApi2.InitCalls == 2 && nvapiI2cBackend3.TransportState == "ok", nvapiI2cBackend3.TransportState);
		nvapiI2cBackend3.Enumerate();
		t.Check("state/init-once-after-success", simNvapiApi2.InitCalls == 2 && simNvapiApi2.EnumCalls == 2, "init=" + simNvapiApi2.InitCalls + " enum=" + simNvapiApi2.EnumCalls);
		SimNvapiApi simNvapiApi3 = Sim();
		simNvapiApi3.InitStatus = -910007;
		NvapiI2cBackend nvapiI2cBackend4 = new NvapiI2cBackend(simNvapiApi3);
		nvapiI2cBackend4.Enumerate();
		t.Eq("state/no-i2c-interface", "unavailable", nvapiI2cBackend4.TransportState);
		SimNvapiApi simNvapiApi4 = Sim();
		simNvapiApi4.InitStatus = -6;
		NvapiI2cBackend nvapiI2cBackend5 = new NvapiI2cBackend(simNvapiApi4);
		nvapiI2cBackend5.Enumerate();
		t.Eq("state/no-nvidia-gpu", "none", nvapiI2cBackend5.TransportState);
		SimNvapiApi simNvapiApi5 = Sim();
		simNvapiApi5.EnumStatus = -6;
		NvapiI2cBackend nvapiI2cBackend6 = new NvapiI2cBackend(simNvapiApi5);
		nvapiI2cBackend6.Enumerate();
		t.Eq("state/enum-not-found", "none", nvapiI2cBackend6.TransportState);
		SimNvapiApi simNvapiApi6 = Sim();
		simNvapiApi6.EnumStatus = -1;
		NvapiI2cBackend nvapiI2cBackend7 = new NvapiI2cBackend(simNvapiApi6);
		nvapiI2cBackend7.Enumerate();
		t.Eq("state/enum-failed", "unavailable", nvapiI2cBackend7.TransportState);
		NvapiI2cBackend nvapiI2cBackend8 = new NvapiI2cBackend(Sim());
		nvapiI2cBackend8.Enumerate();
		t.Eq("state/zero-gpus", "none", nvapiI2cBackend8.TransportState);
	}

	private void Vectors(RgbTest t)
	{
		(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple = One(503582942u, 2256998467u);
		NvapiI2cBackend item = tuple.B;
		SimNvapiApi item2 = tuple.Sim;
		GpuBusInfo item3 = tuple.Bus;
		SimNvapiDevice simNvapiDevice = item2.AddDevice(4096L, 42);
		simNvapiDevice.Regs[32] = 21;
		simNvapiDevice.Regs[33] = 137;
		byte[] array = new byte[1];
		int actual = item.Execute(item3.Key, 42, GpuOp.ReadByteData(32), array);
		t.Eq("v2/status", 0, actual);
		t.Hex("v2/struct", "40 00 03 00 00 00 00 00 00 54 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00", item2.Calls[0].Info);
		t.Hex("v2/reg", "20", item2.Calls[0].Reg);
		t.Check("v2/read-call", !item2.Calls[0].Write && item2.Calls[0].Data.Length == 1);
		t.Hex("v2/reply-20", "15", array);
		item.Execute(item3.Key, 42, GpuOp.ReadByteData(33), array);
		t.Hex("v2/reply-21", "89", array);
		t.Hex("v2/reg-21", "21", item2.Calls[1].Reg);
		var (nvapiI2cBackend, simNvapiApi, gpuBusInfo) = One(570626270u, 2289045571u);
		simNvapiApi.AddDevice(4096L, 103);
		GpuOp op = GpuOp.WriteWordData(0, 8320);
		int actual2 = nvapiI2cBackend.Execute(gpuBusInfo.Key, 103, in op, Span<byte>.Empty);
		t.Eq("v4/status", 0, actual2);
		t.Check("v4/write-call", simNvapiApi.Calls[0].Write);
		t.Hex("v4/struct", Img("CE", 1, 2), simNvapiApi.Calls[0].Info);
		t.Hex("v4/reg", "00", simNvapiApi.Calls[0].Reg);
		t.Hex("v4/data", "80 20", simNvapiApi.Calls[0].Data);
		actual2 = nvapiI2cBackend.Execute(gpuBusInfo.Key, 103, GpuOp.WriteSmbusBlock(3, new byte[3] { 255, 0, 0 }), Span<byte>.Empty);
		t.Eq("v5/status", 0, actual2);
		t.Hex("v5/struct", Img("CE", 1, 4), simNvapiApi.Calls[1].Info);
		t.Hex("v5/reg", "03", simNvapiApi.Calls[1].Reg);
		t.Hex("v5/data", "03 FF 00 00", simNvapiApi.Calls[1].Data);
		(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple3 = One(461443294u, 856036450u);
		NvapiI2cBackend item4 = tuple3.B;
		SimNvapiApi item5 = tuple3.Sim;
		GpuBusInfo item6 = tuple3.Bus;
		SimNvapiDevice simNvapiDevice2 = item5.AddDevice(4096L, 104);
		int actual3 = item4.Execute(item6.Key, 104, GpuOp.WriteByteData(54, 100), Span<byte>.Empty);
		t.Eq("v6/status", 0, actual3);
		t.Hex("v6/struct", Img("D0", 1, 1), item5.Calls[0].Info);
		t.Hex("v6/reg", "36", item5.Calls[0].Reg);
		t.Hex("v6/data", "64", item5.Calls[0].Data);
		t.Eq("v6/landed", (byte)100, simNvapiDevice2.Regs[54]);
		var (nvapiI2cBackend2, simNvapiApi2, gpuBusInfo2) = One(654577886u, 1086264408u);
		simNvapiApi2.AddDevice(4096L, 113).RawReply = new byte[4] { 171, 16, 82, 7 };
		int actual4 = nvapiI2cBackend2.Execute(gpuBusInfo2.Key, 113, GpuOp.RawWrite(Frame(8, 171)), Span<byte>.Empty);
		t.Eq("v7/write-status", 0, actual4);
		t.Hex("v7/write-struct", Img("E2", 0, 8), simNvapiApi2.Calls[0].Info);
		t.Check("v7/write-raw-no-reg", simNvapiApi2.Calls[0].Reg == null);
		t.Hex("v7/write-data", "AB 00 00 00 00 00 00 00", simNvapiApi2.Calls[0].Data);
		byte[] array2 = new byte[4];
		actual4 = nvapiI2cBackend2.Execute(gpuBusInfo2.Key, 113, GpuOp.RawRead(4), array2);
		t.Eq("v7/read-status", 0, actual4);
		t.Hex("v7/read-struct", Img("E2", 0, 4), simNvapiApi2.Calls[1].Info);
		t.Check("v7/read-raw-no-reg", simNvapiApi2.Calls[1].Reg == null && !simNvapiApi2.Calls[1].Write);
		t.Hex("v7/reply", "AB 10 52 07", array2);
		var (nvapiI2cBackend3, simNvapiApi3, gpuBusInfo3) = One(453382366u, 927732824u);
		simNvapiApi3.AddDevice(4096L, 71);
		nvapiI2cBackend3.Execute(gpuBusInfo3.Key, 71, GpuOp.RawWrite(new byte[4] { 171, 0, 0, 0 }), Span<byte>.Empty);
		t.Check("v9/frame-not-split", simNvapiApi3.I2cCalls == 1 && simNvapiApi3.Calls[0].Data.Length == 4);
		t.Hex("v9/frame-struct", Img("8E", 0, 4), simNvapiApi3.Calls[0].Info);
		byte[] array3 = new byte[4] { 171, 0, 0, 0 };
		foreach (byte b in array3)
		{
			nvapiI2cBackend3.Execute(gpuBusInfo3.Key, 71, GpuOp.RawWrite(new byte[1] { b }), Span<byte>.Empty);
		}
		t.Check("v9/bytes-not-merged", simNvapiApi3.I2cCalls == 5 && simNvapiApi3.Calls.Skip(1).All((SimNvCall c) => c.Data.Length == 1));
		var (nvapiI2cBackend4, simNvapiApi4, gpuBusInfo4) = One(646189278u, 1359090786u);
		simNvapiApi4.AddDevice(4096L, 104);
		int actual5 = nvapiI2cBackend4.Execute(gpuBusInfo4.Key, 104, GpuOp.WriteI2cBlock(39, new byte[3] { 0, 128, 255 }), Span<byte>.Empty);
		t.Eq("v12/status", 0, actual5);
		t.Hex("v12/struct", "40 00 03 00 00 00 00 00 00 D0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 03 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00", simNvapiApi4.Calls[0].Info);
		t.Hex("v12/reg", "27", simNvapiApi4.Calls[0].Reg);
		t.Hex("v12/data", "00 80 FF", simNvapiApi4.Calls[0].Data);
		(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple7 = One(503582942u, 2256998467u);
		NvapiI2cBackend item7 = tuple7.B;
		SimNvapiApi item8 = tuple7.Sim;
		GpuBusInfo item9 = tuple7.Bus;
		SimNvapiDevice simNvapiDevice3 = item8.AddDevice(4096L, 42);
		simNvapiDevice3.Regs[64] = 52;
		simNvapiDevice3.Regs[65] = 18;
		byte[] array4 = new byte[2];
		int num = item7.Execute(item9.Key, 42, GpuOp.ReadWordData(64), array4);
		t.Check("map/read-word", num == 0 && array4[0] == 52 && array4[1] == 18 && NvI2cInfo.ReadSize(item8.Calls[0].Info) == 2);
		byte[] array5 = new byte[3];
		num = item7.Execute(item9.Key, 42, GpuOp.ReadI2cBlock(64, 3), array5);
		t.Check("map/read-i2c-block", num == 0 && NvI2cInfo.ReadSize(item8.Calls[1].Info) == 3 && item8.Calls[1].Reg[0] == 64);
	}

	private void V3ThroughGuard(RgbTest t)
	{
		GpuQuad q = GpuQuad.FromNv(570626270u, 2289045571u);
		GpuAllowRow gpuAllowRow = RowOr(t, "v3/allowlist-row", q, 103);
		if ((object)gpuAllowRow != null)
		{
			(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple = One(570626270u, 2289045571u);
			NvapiI2cBackend item = tuple.B;
			SimNvapiApi item2 = tuple.Sim;
			GpuBusInfo item3 = tuple.Bus;
			SimNvapiDevice simNvapiDevice = item2.AddDevice(4096L, 103);
			for (int i = 0; i < 16; i++)
			{
				simNvapiDevice.Regs[160 + i] = (byte)i;
			}
			GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(item, item3, new HoldGate(), new FakeClock(1000000L)).ForCandidate(gpuAllowRow);
			byte[] array = new byte[1];
			bool flag = gpuIdentityChannel.Execute(GpuOp.ReadByte(), array) == TxResult.Ok;
			for (int j = 0; j < 16; j++)
			{
				flag &= gpuIdentityChannel.Execute(GpuOp.ReadByteData((byte)(160 + j)), array) == TxResult.Ok && array[0] == j;
			}
			t.Check("v3/ramp-passes", flag);
			t.Eq("v3/calls-17", 17, item2.I2cCalls);
			t.Eq("v3/zero-writes", 0, item2.WriteCalls);
			t.Hex("v3/presence-struct", Img("CE", 0, 1), item2.Calls[0].Info);
			t.Check("v3/presence-no-reg", item2.Calls[0].Reg == null);
			t.Hex("v3/sig-a7-struct", Img("CE", 1, 1), item2.Calls[8].Info);
			t.Hex("v3/sig-a7-reg", "A7", item2.Calls[8].Reg);
			t.Check("v3/evidence-unknown", gpuIdentityChannel.HasEvidence && gpuIdentityChannel.State == DeviceHealthState.Unknown);
			(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple2 = One(570626270u, 2289045571u);
			NvapiI2cBackend item4 = tuple2.B;
			SimNvapiApi item5 = tuple2.Sim;
			GpuBusInfo item6 = tuple2.Bus;
			SimNvapiDevice simNvapiDevice2 = item5.AddDevice(4096L, 103);
			for (int k = 0; k < 16; k++)
			{
				simNvapiDevice2.Regs[160 + k] = (byte)k;
			}
			item5.StatusNext.Enqueue(-1);
			GpuIdentityChannel gpuIdentityChannel2 = new GuardedGpuI2c(item4, item6, new HoldGate(), new FakeClock(1000000L)).ForCandidate(gpuAllowRow);
			byte[] array2 = new byte[1];
			TxResult txResult = gpuIdentityChannel2.Execute(GpuOp.ReadByte(), array2);
			TxResult txResult2 = gpuIdentityChannel2.Execute(GpuOp.ReadByteData(0), array2);
			bool flag2 = true;
			for (int l = 0; l < 16; l++)
			{
				flag2 &= gpuIdentityChannel2.Execute(GpuOp.ReadByteData((byte)(160 + l)), array2) == TxResult.Ok && array2[0] == l;
			}
			t.Check("v3/fallback-sequence", (txResult == TxResult.BusError && txResult2 == TxResult.Ok) & flag2, txResult.ToString() + " " + txResult2);
			t.Eq("v3/fallback-calls-18", 18, item5.I2cCalls);
			t.Eq("v3/fallback-zero-writes", 0, item5.WriteCalls);
			t.Hex("v3/fallback-struct", Img("CE", 1, 1), item5.Calls[1].Info);
			t.Hex("v3/fallback-reg", "00", item5.Calls[1].Reg);
			t.Check("v3/fallback-not-rejected", gpuIdentityChannel2.State == DeviceHealthState.Unknown && gpuIdentityChannel2.HasEvidence);
		}
	}

	private void V8ThroughGuard(RgbTest t)
	{
		GpuQuad q = GpuQuad.FromNv(738529502u, 1098978392u);
		GpuAllowRow gpuAllowRow = RowOr(t, "v8/allowlist-row", q, 117);
		if ((object)gpuAllowRow != null)
		{
			var (backend, simNvapiApi, bus) = One(738529502u, 1098978392u);
			simNvapiApi.AddDevice(4096L, 117).RawReply = new byte[4] { 1, 1, 1, 0 };
			GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(backend, bus, new HoldGate(), new FakeClock(1000000L)).ForCandidate(gpuAllowRow);
			byte[] array = new byte[4];
			TxResult actual = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array);
			t.Eq("v8/pair-ok", TxResult.Ok, actual);
			t.Eq("v8/two-calls", 2, simNvapiApi.I2cCalls);
			t.Check("v8/write-then-read", simNvapiApi.Calls.Count == 2 && simNvapiApi.Calls[0].Write && !simNvapiApi.Calls[1].Write);
			t.Hex("v8/write-struct", Img("EA", 0, 64), simNvapiApi.Calls[0].Info);
			t.Hex("v8/write-data", string.Concat("10 01", string.Concat(Enumerable.Repeat(" 00", 62))), simNvapiApi.Calls[0].Data);
			t.Hex("v8/read-struct", Img("EA", 0, 4), simNvapiApi.Calls[1].Info);
			t.Hex("v8/reply", "01 01 01 00", array);
			t.Check("v8/owner-handle", simNvapiApi.Calls.All((SimNvCall c) => c.Handle == new IntPtr(4096L)));
			t.Check("v8/evidence", gpuIdentityChannel.HasEvidence);
		}
	}

	private void V9ThroughGuard(RgbTest t)
	{
		GpuQuad q = GpuQuad.FromNv(453382366u, 927732824u);
		GpuAllowRow gpuAllowRow = RowOr(t, "v9/allowlist-row", q, 71);
		if ((object)gpuAllowRow != null)
		{
			t.Eq("v9/row-writeLen-4", 4, gpuAllowRow.WriteLen);
			var (backend, simNvapiApi, bus) = One(453382366u, 927732824u);
			simNvapiApi.AddDevice(4096L, 71).RawReply = new byte[4] { 171, 16, 0, 0 };
			GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(backend, bus, new HoldGate(), new FakeClock(1000000L)).ForCandidate(gpuAllowRow);
			TxResult txResult = gpuIdentityChannel.Execute(GpuOp.RawWrite(new byte[1] { 171 }));
			t.Check("v9/framing-b-refused", txResult == TxResult.ShapeRefused && simNvapiApi.I2cCalls == 0, txResult.ToString());
			byte[] array = new byte[4];
			TxResult txResult2 = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(new byte[4] { 171, 0, 0, 0 }), GpuOp.RawRead(4), array);
			t.Check("v9/framing-a-one-write-one-read", txResult2 == TxResult.Ok && simNvapiApi.WriteCalls == 1 && simNvapiApi.ReadCalls == 1, txResult2.ToString());
			t.Hex("v9/framing-a-data", "AB 00 00 00", simNvapiApi.Calls[0].Data);
			t.Hex("v9/framing-a-reply", "AB 10 00 00", array);
		}
	}

	private void V13(RgbTest t)
	{
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		var (nvapiI2cBackend, simNvapiApi, gpuBusInfo) = One(738529502u, 1098978392u);
		simNvapiApi.AddDevice(4096L, 117).RawReply = new byte[4] { 1, 1, 1, 0 };
		byte[] array = new byte[4];
		simNvapiApi.ReturnedSizeNext = 4u;
		int num = nvapiI2cBackend.Execute(gpuBusInfo.Key, 117, GpuOp.RawRead(4), array);
		t.Check("v13/size-4-pass", num == 0 && RgbTest.ToHex(array) == "01 01 01 00", "st=" + num + " " + RgbTest.ToHex(array));
		t.Eq("v13/size-4-no-log", 0, RgbSelftestRunner.Capture.Count("read size"));
		simNvapiApi.ReturnedSizeNext = 2u;
		array.AsSpan().Fill(238);
		num = nvapiI2cBackend.Execute(gpuBusInfo.Key, 117, GpuOp.RawRead(4), array);
		t.Check("v13/size-2-accepted-zero-tail", num == 0 && RgbTest.ToHex(array) == "01 01 00 00", "st=" + num + " " + RgbTest.ToHex(array));
		t.Eq("v13/size-2-logged-4-2", 1, RgbSelftestRunner.Capture.Count("read size 4/2"));
		simNvapiApi.FillFullBuffer = true;
		simNvapiApi.ReturnedSizeNext = 2u;
		num = nvapiI2cBackend.Execute(gpuBusInfo.Key, 117, GpuOp.RawRead(4), array);
		t.Check("v13/tail-cleared-by-backend", num == 0 && RgbTest.ToHex(array) == "01 01 00 00", RgbTest.ToHex(array));
		t.Eq("v13/short-logged-once", 1, RgbSelftestRunner.Capture.Count("read size 4/2"));
		simNvapiApi.FillFullBuffer = false;
		simNvapiApi.ReturnedSizeNext = 5u;
		num = nvapiI2cBackend.Execute(gpuBusInfo.Key, 117, GpuOp.RawRead(4), array);
		t.Eq("v13/size-5-overflow", -910005, num);
		GpuQuad q = GpuQuad.FromNv(738529502u, 1098978392u);
		GpuAllowRow gpuAllowRow = RowOr(t, "v13/allowlist-row", q, 117);
		if ((object)gpuAllowRow != null)
		{
			var (backend, simNvapiApi2, bus) = One(738529502u, 1098978392u);
			simNvapiApi2.AddDevice(4096L, 117).RawReply = new byte[4] { 1, 1, 1, 0 };
			GpuIdentityChannel gpuIdentityChannel = new GuardedGpuI2c(backend, bus, new HoldGate(), new FakeClock(1000000L)).ForCandidate(gpuAllowRow);
			simNvapiApi2.ReturnedSizeNext = 5u;
			TxResult txResult = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array);
			t.Check("v13/overflow-rejects", txResult == TxResult.BusError && gpuIdentityChannel.State == DeviceHealthState.Rejected, txResult.ToString() + " " + gpuIdentityChannel.State);
			int i2cCalls = simNvapiApi2.I2cCalls;
			TxResult txResult2 = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array);
			t.Check("v13/rejected-silent", txResult2 == TxResult.DeviceDisabled && simNvapiApi2.I2cCalls == i2cCalls, txResult2.ToString());
		}
	}

	private void Deny(RgbTest t)
	{
		(NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) tuple = One(738529502u, 1098978392u);
		NvapiI2cBackend item = tuple.B;
		SimNvapiApi item2 = tuple.Sim;
		GpuBusInfo item3 = tuple.Bus;
		byte[] array = new byte[8] { 80, 54, 24, 87, 55, 31, 128, 208 };
		for (int i = 0; i < array.Length; i++)
		{
			byte b = array[i];
			if (b <= 127)
			{
				item2.AddDevice(4096L, b);
			}
			int totalApiCalls = item2.TotalApiCalls;
			int num = item.Execute(item3.Key, b, GpuOp.ReadByteData(0), new byte[1]);
			int num2 = item.Execute(item3.Key, b, GpuOp.WriteByteData(0, 1), Span<byte>.Empty);
			int num3 = item.Execute(item3.Key, b, GpuOp.RawWrite(new byte[1] { 1 }), Span<byte>.Empty);
			t.Check("deny/0x" + b.ToString("X2") + "-zero-api-calls", num == -910001 && num2 == -910001 && num3 == -910001 && item2.TotalApiCalls == totalApiCalls, "rs=" + num + " ws=" + num2 + " calls=" + (item2.TotalApiCalls - totalApiCalls));
		}
		item2.AddDevice(4096L, 42);
		int i2cCalls = item2.I2cCalls;
		int num4 = item.Execute(item3.Key, 42, GpuOp.ReadByteData(0), new byte[1]);
		t.Check("deny/positive-0x2A-reaches-api", num4 == 0 && item2.I2cCalls == i2cCalls + 1, "st=" + num4);
		item2.AddDevice(4096L, 40);
		int num5 = item.Execute(item3.Key, 40, GpuOp.ReadByteData(0), new byte[1]);
		int ok;
		if (num5 == 0)
		{
			List<SimNvCall> calls = item2.Calls;
			ok = ((NvI2cInfo.DevAddress(calls[calls.Count - 1].Info) == 80) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("deny/0x28-shifted-0x50-not-denied", (byte)ok != 0, "st=" + num5);
		t.Eq("deny/sim-denied-nothing", 0, item2.Malformed);
	}

	private void Refusals(RgbTest t)
	{
		var (b, sim, bus) = One(738529502u, 1098978392u);
		sim.AddDevice(4096L, 117);
		Refused("refuse/raw-write-65", -910003, GpuOp.RawWrite(new byte[65]));
		Accepted("accept/raw-write-64", GpuOp.RawWrite(new byte[64]), 64);
		Refused("refuse/smbus-block-33", -910003, GpuOp.WriteSmbusBlock(3, new byte[33]));
		Accepted("accept/smbus-block-32", GpuOp.WriteSmbusBlock(3, new byte[32]), 33);
		RgbTest rgbTest = t;
		List<SimNvCall> calls = sim.Calls;
		rgbTest.Eq("accept/smbus-block-32-count-byte", (byte)32, calls[calls.Count - 1].Data[0]);
		Refused("refuse/i2c-block-33", -910003, GpuOp.WriteI2cBlock(39, new byte[33]));
		Accepted("accept/i2c-block-32", GpuOp.WriteI2cBlock(39, new byte[32]), 32);
		Refused("refuse/read-block-33", -910003, GpuOp.ReadI2cBlock(0, 33), 33);
		Accepted("accept/read-block-32", GpuOp.ReadI2cBlock(0, 32), 32, 32);
		Refused("refuse/raw-read-33", -910003, GpuOp.RawRead(33), 33);
		Refused("refuse/raw-write-empty", -910002, GpuOp.RawWrite(Array.Empty<byte>()));
		Refused("refuse/smbus-block-empty", -910002, GpuOp.WriteSmbusBlock(3, Array.Empty<byte>()));
		Refused("refuse/raw-read-0", -910002, GpuOp.RawRead(0));
		Refused("refuse/read-into-too-short", -910002, GpuOp.ReadWordData(0), 1);
		Refused("refuse/default-op-quick-like", -910002, default);
		int totalApiCalls = sim.TotalApiCalls;
		int num = b.Execute(new GpuBusKey(GpuBusType.Nv, 5, -1), 117, GpuOp.RawRead(4), new byte[4]);
		int num2 = b.Execute(new GpuBusKey(GpuBusType.Amd, 0, -1), 117, GpuOp.RawRead(4), new byte[4]);
		int num3 = b.Execute(new GpuBusKey(GpuBusType.Nv, 0, 3), 117, GpuOp.RawRead(4), new byte[4]);
		t.Check("refuse/unknown-keys", num == -910004 && num2 == -910004 && num3 == -910004 && sim.TotalApiCalls == totalApiCalls, num + " " + num2 + " " + num3);
		t.Check("status/own-refusals-marked", NvapiStatus.IsTransportRefusal(-910001) && NvapiStatus.IsTransportRefusal(-910009) && !NvapiStatus.IsTransportRefusal(-137) && !NvapiStatus.IsTransportRefusal(-1));
		void Accepted(string row, GpuOp op, int wireSize, int readLen = 0)
		{
			int i2cCalls = sim.I2cCalls;
			int num4 = b.Execute(bus.Key, 117, in op, new byte[readLen]);
			RgbTest rgbTest2 = t;
			int ok;
			if (num4 == 0 && sim.I2cCalls == i2cCalls + 1)
			{
				List<SimNvCall> calls2 = sim.Calls;
				ok = ((NvI2cInfo.ReadSize(calls2[calls2.Count - 1].Info) == (uint)wireSize) ? 1 : 0);
			}
			else
			{
				ok = 0;
			}
			rgbTest2.Check(row, (byte)ok != 0, "st=" + num4);
		}
		void Refused(string row, int want, GpuOp op, int readLen = 0)
		{
			int totalApiCalls2 = sim.TotalApiCalls;
			int num4 = b.Execute(bus.Key, 117, in op, new byte[readLen]);
			t.Check(row, num4 == want && sim.TotalApiCalls == totalApiCalls2, "st=" + num4 + " calls=" + (sim.TotalApiCalls - totalApiCalls2));
		}
	}

	private void V11(RgbTest t)
	{
		GpuQuad q = GpuQuad.FromNv(738332894u, 1098257496u);
		GpuAllowRow gpuAllowRow = RowOr(t, "v11/allowlist-row-x-0x71", q, 113);
		GpuAllowRow gpuAllowRow2 = RowOr(t, "v11/allowlist-row-y-0x75", q, 117);
		if ((object)gpuAllowRow != null && (object)gpuAllowRow2 != null)
		{
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
			var (backend, simNvapiApi, bus) = One(738332894u, 1098257496u);
			simNvapiApi.AddDevice(4096L, 113).RawReply = new byte[4] { 171, 16, 82, 7 };
			simNvapiApi.AddDevice(4096L, 117).RawReply = new byte[4] { 1, 2, 1, 0 };
			HoldGate holdGate = new HoldGate();
			GuardedGpuI2c guardedGpuI2c = new GuardedGpuI2c(backend, bus, holdGate, new FakeClock(1000000L));
			GpuIdentityChannel gpuIdentityChannel = guardedGpuI2c.ForCandidate(gpuAllowRow);
			GpuIdentityChannel gpuIdentityChannel2 = guardedGpuI2c.ForCandidate(gpuAllowRow2);
			byte[] array = new byte[4];
			simNvapiApi.StatusNext.Enqueue(-1);
			TxResult txResult = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(8, 171)), GpuOp.RawRead(4), array);
			t.Check("v11/x-rejected", txResult == TxResult.BusError && gpuIdentityChannel.State == DeviceHealthState.Rejected, txResult.ToString() + " " + gpuIdentityChannel.State);
			t.Eq("v11/x-one-call", 1, simNvapiApi.I2cCalls);
			t.Eq("v11/x-one-log", 1, RgbSelftestRunner.Capture.Count("reject "));
			t.Eq("v11/x-log-numeric-status", 1, RgbSelftestRunner.Capture.Count("status -1"));
			int i2cCalls = simNvapiApi.I2cCalls;
			TxResult txResult2 = gpuIdentityChannel.ExecutePair(GpuOp.RawWrite(Frame(8, 171)), GpuOp.RawRead(4), array);
			t.Check("v11/x-no-retry", txResult2 == TxResult.DeviceDisabled && simNvapiApi.I2cCalls == i2cCalls, txResult2.ToString());
			TxResult txResult3 = gpuIdentityChannel2.ExecutePair(GpuOp.RawWrite(Frame(64, 16, 1)), GpuOp.RawRead(4), array);
			t.Check("v11/y-continues", txResult3 == TxResult.Ok && RgbTest.ToHex(array) == "01 02 01 00", txResult3.ToString());
			GpuI2cTarget gpuI2cTarget = guardedGpuI2c.Bind(gpuIdentityChannel2, "nv:test:v11", new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: true));
			holdGate.SetPolicy(RgbPolicy.Animate);
			simNvapiApi.StatusNext.Enqueue(-5);
			TxResult txResult4 = gpuI2cTarget.Execute(GpuOp.RawWrite(Frame(64, 18)));
			t.Check("v11/active-disabled", txResult4 == TxResult.BusError && gpuI2cTarget.Health == DeviceHealthState.Disabled, txResult4.ToString() + " " + gpuI2cTarget.Health);
			t.Eq("v11/active-one-log", 1, RgbSelftestRunner.Capture.Count("disabled nv:test:v11"));
			t.Eq("v11/active-log-numeric-status", 1, RgbSelftestRunner.Capture.Count("status -5"));
			i2cCalls = simNvapiApi.I2cCalls;
			TxResult txResult5 = gpuI2cTarget.Execute(GpuOp.RawWrite(Frame(64, 18)));
			t.Check("v11/active-no-retry", txResult5 == TxResult.DeviceDisabled && simNvapiApi.I2cCalls == i2cCalls, txResult5.ToString());
		}
	}

	private void Session0(RgbTest t)
	{
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
		var (nvapiI2cBackend, simNvapiApi, gpuBusInfo) = One(503582942u, 2256998467u);
		simNvapiApi.AddDevice(4096L, 42);
		simNvapiApi.StatusNext.Enqueue(-137);
		int actual = nvapiI2cBackend.Execute(gpuBusInfo.Key, 42, GpuOp.ReadByteData(32), new byte[1]);
		t.Eq("session0/raw-status-passed-up", -137, actual);
		t.Check("session0/flagged", nvapiI2cBackend.Session0Denied && nvapiI2cBackend.TransportState == "session0_denied", nvapiI2cBackend.TransportState);
		t.Eq("session0/first-read-status", -137, nvapiI2cBackend.FirstReadStatus);
		t.Eq("session0/logged-once", 1, RgbSelftestRunner.Capture.Count("session0_denied"));
		simNvapiApi.StatusNext.Enqueue(-137);
		nvapiI2cBackend.Execute(gpuBusInfo.Key, 42, GpuOp.ReadByteData(33), new byte[1]);
		t.Eq("session0/still-once", 1, RgbSelftestRunner.Capture.Count("session0_denied"));
		var (nvapiI2cBackend2, simNvapiApi2, gpuBusInfo2) = One(503582942u, 2256998467u);
		simNvapiApi2.StatusNext.Enqueue(-1);
		nvapiI2cBackend2.Execute(gpuBusInfo2.Key, 42, GpuOp.ReadByteData(32), new byte[1]);
		t.Check("session0/other-error-not-flagged", !nvapiI2cBackend2.Session0Denied && nvapiI2cBackend2.TransportState == "ok", nvapiI2cBackend2.TransportState);
		var (nvapiI2cBackend3, simNvapiApi3, gpuBusInfo3) = One(503582942u, 2256998467u);
		simNvapiApi3.AddDevice(4096L, 42);
		nvapiI2cBackend3.Execute(gpuBusInfo3.Key, 42, GpuOp.ReadByteData(32), new byte[1]);
		simNvapiApi3.StatusNext.Enqueue(-137);
		nvapiI2cBackend3.Execute(gpuBusInfo3.Key, 42, GpuOp.ReadByteData(33), new byte[1]);
		t.Check("session0/only-first-read", !nvapiI2cBackend3.Session0Denied && nvapiI2cBackend3.FirstReadStatus == 0);
		var (nvapiI2cBackend4, simNvapiApi4, gpuBusInfo4) = One(503582942u, 2256998467u);
		simNvapiApi4.StatusNext.Enqueue(-137);
		nvapiI2cBackend4.Execute(gpuBusInfo4.Key, 42, GpuOp.WriteByteData(32, 0), Span<byte>.Empty);
		t.Check("session0/write-not-counted", !nvapiI2cBackend4.Session0Denied && nvapiI2cBackend4.FirstReadStatus == int.MinValue);
	}

	private static void NativeStatic(RgbTest t)
	{
		Type typeFromHandle = typeof(NvapiNative);
		t.Check("native/no-unload-id-in-il", !IlHasLdcI4(typeFromHandle, 3526090110u));
		t.Check("native/no-unload-id-const", !LiteralValues(typeFromHandle).Any((uint v) => v == 3526090110u));
		(string, uint)[] array = new (string, uint)[5]
		{
			("initialize", 22079528u),
			("enum", 3853292063u),
			("pci-ids", 769635950u),
			("write-ex", 674940506u),
			("read-ex", 1299908361u)
		};
		for (int num = 0; num < array.Length; num++)
		{
			var (text, num2) = array[num];
			t.Check("native/il-has-" + text, IlHasLdcI4(typeFromHandle, num2) && LiteralValues(typeFromHandle).Contains(num2));
		}
		t.Eq("native/exactly-five-ids", 5, LiteralValues(typeFromHandle).Count);
		ConstructorInfo constructor = typeFromHandle.GetConstructor(Type.EmptyTypes);
		t.Eq("native/guard-first", "RgbHardwareGuard.OnConstruct", ((object)constructor == null) ? "no-ctor" : FirstRealCall(constructor));
		t.Eq("native/decoder-positive", "RgbHardwareGuard.OnConstruct", FirstRealCall(typeof(NvGuardFirstProbe).GetConstructor(Type.EmptyTypes)));
		t.Check("native/decoder-negative-late", FirstRealCall(typeof(NvGuardLateProbe).GetConstructor(Type.EmptyTypes)) != "RgbHardwareGuard.OnConstruct");
		t.Check("native/decoder-negative-field-init", FirstRealCall(typeof(NvGuardFieldInitProbe).GetConstructor(Type.EmptyTypes)) != "RgbHardwareGuard.OnConstruct");
		t.Check("native/no-pinvoke-methods", !AllMethods(typeFromHandle).OfType<MethodInfo>().Any(IsPinvoke));
		t.Check("native/pinvoke-detector-positive", typeof(NvapiI2cBackend).Assembly.GetTypes().Any((Type ty) => ty.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Any(IsPinvoke)));
		string text2 = NvapiNative.LibraryPath("C:\\Windows\\System32");
		t.Check("native/path-system32-full", Path.IsPathFullyQualified(text2) && text2 == "C:\\Windows\\System32\\nvapi64.dll", text2);
		t.Check("native/empty-sysdir-not-qualified", !Path.IsPathFullyQualified(NvapiNative.LibraryPath("")));
		t.Check("native/dll-name-bare", "nvapi64.dll".IndexOfAny(new char[3] { '\\', '/', ':' }) < 0 && "nvapi64.dll".EndsWith(".dll", StringComparison.Ordinal));
		t.Check("native/not-disposable", !typeof(IDisposable).IsAssignableFrom(typeFromHandle));
	}

	private static bool IsPinvoke(MethodInfo m)
	{
		return (m.Attributes & MethodAttributes.PinvokeImpl) != 0;
	}

	private static IEnumerable<MethodBase> AllMethods(Type t)
	{
		MethodInfo[] methods = t.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < methods.Length; i++)
		{
			yield return methods[i];
		}
		ConstructorInfo[] constructors = t.GetConstructors(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < constructors.Length; i++)
		{
			yield return constructors[i];
		}
		if ((object)t.TypeInitializer != null)
		{
			yield return t.TypeInitializer;
		}
		Type[] nestedTypes = t.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
		foreach (Type t2 in nestedTypes)
		{
			foreach (MethodBase item in AllMethods(t2))
			{
				yield return item;
			}
		}
	}

	private static bool IlHasLdcI4(Type t, uint value)
	{
		byte[] array = new byte[5]
		{
			32,
			(byte)value,
			(byte)(value >> 8),
			(byte)(value >> 16),
			(byte)(value >> 24)
		};
		foreach (MethodBase item in AllMethods(t))
		{
			byte[] array2;
			try
			{
				array2 = item.GetMethodBody()?.GetILAsByteArray();
			}
			catch (InvalidOperationException)
			{
				array2 = null;
			}
			if (array2 != null && MemoryExtensions.IndexOf<byte>(array2, array) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static List<uint> LiteralValues(Type t)
	{
		List<uint> list = new List<uint>();
		Stack<Type> stack = new Stack<Type>();
		stack.Push(t);
		while (stack.Count > 0)
		{
			Type type = stack.Pop();
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.IsLiteral)
				{
					object rawConstantValue = fieldInfo.GetRawConstantValue();
					if (rawConstantValue is uint item)
					{
						list.Add(item);
					}
					else if (rawConstantValue is int item2)
					{
						list.Add((uint)item2);
					}
				}
			}
			Type[] nestedTypes = type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
			foreach (Type item3 in nestedTypes)
			{
				stack.Push(item3);
			}
		}
		return list;
	}

	private static string FirstRealCall(ConstructorInfo ctor)
	{
		byte[] array = ctor.GetMethodBody()?.GetILAsByteArray();
		if (array == null)
		{
			return "no-body";
		}
		int num = 0;
		while (num < array.Length)
		{
			byte b = array[num];
			switch (b)
			{
			case 0:
			case 2:
				num++;
				continue;
			case 114:
				if (num + 5 <= array.Length)
				{
					num += 5;
					continue;
				}
				break;
			}
			if (b == 40 && num + 5 <= array.Length)
			{
				int metadataToken = BitConverter.ToInt32(array, num + 1);
				num += 5;
				MethodBase methodBase;
				try
				{
					methodBase = ctor.Module.ResolveMethod(metadataToken);
				}
				catch (ArgumentException)
				{
					return "unresolved";
				}
				if (!(methodBase is ConstructorInfo) || !(methodBase.DeclaringType == typeof(object)))
				{
					return (methodBase?.DeclaringType?.Name ?? "?") + "." + (methodBase?.Name ?? "?");
				}
				continue;
			}
			return "op:" + b.ToString("X2");
		}
		return "none";
	}

	private SimNvapiApi Sim()
	{
		SimNvapiApi simNvapiApi = new SimNvapiApi();
		_sims.Add(simNvapiApi);
		return simNvapiApi;
	}

	private (NvapiI2cBackend B, SimNvapiApi Sim, IReadOnlyList<GpuBusInfo> Infos) Make(params (long H, uint Dev, uint Sub, int IdsStatus)[] gpus)
	{
		SimNvapiApi simNvapiApi = Sim();
		for (int i = 0; i < gpus.Length; i++)
		{
			(long, uint, uint, int) tuple = gpus[i];
			simNvapiApi.AddGpu(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
		}
		NvapiI2cBackend nvapiI2cBackend = new NvapiI2cBackend(simNvapiApi);
		return (B: nvapiI2cBackend, Sim: simNvapiApi, Infos: nvapiI2cBackend.Enumerate());
	}

	private (NvapiI2cBackend B, SimNvapiApi Sim, GpuBusInfo Bus) One(uint dev, uint sub)
	{
		var (item, item2, readOnlyList) = Make((4096L, dev, sub, 0));
		return (B: item, Sim: item2, Bus: readOnlyList[0]);
	}

	private static GpuAllowRow? RowOr(RgbTest t, string row, GpuQuad q, byte addr)
	{
		GpuAllowRow gpuAllowRow = GpuAllowlist.For(q, GpuBusType.Nv).FirstOrDefault((GpuAllowRow x) => x.Addr7 == addr);
		t.Check(row, (object)gpuAllowRow != null, "no enabled row " + q.ToString() + " 0x" + addr.ToString("X2"));
		return gpuAllowRow;
	}

	private static byte[] Frame(int n, params byte[] head)
	{
		byte[] array = new byte[n];
		head.CopyTo(array, 0);
		return array;
	}

	private static string Img(string dev, int regSize, int size)
	{
		return "40 00 03 00 00 00 00 00 00 " + dev + " 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " + regSize.ToString("X2") + " 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " + size.ToString("X2") + " 00 00 00 FF FF 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 00 00";
	}
}
