using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class EneCandidateDramSuite : IRgbSelftestSuite
{
	private sealed class World
	{
		internal readonly PacingClock Clock = new PacingClock();

		internal readonly HoldGate Hold = new HoldGate();

		internal readonly SimSmbusBackend Backend;

		internal readonly FakeSmbusMutex Mutex;

		internal readonly GuardedSmbus Bus;

		internal readonly EneDramFamily Family = new EneDramFamily();

		private readonly SmbiosInfo _smbios;

		internal int DataWrites;

		internal bool BadWrite;

		internal World(SmbiosInfo smbios)
		{
			_smbios = smbios;
			RgbTrace trace = new RgbTrace();
			SmbusDimmGen gen = SmbusDimm.FromSmbios(smbios);
			Backend = new SimSmbusBackend(trace, isPiix4: false, gen);
			Mutex = new FakeSmbusMutex(trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, gen);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		internal byte[] Add(byte addr, string firmware = "DIMM_LED-0102", string failure = "")
		{
			byte[] memory = new byte[65536];
			Encoding.ASCII.GetBytes(firmware).CopyTo(memory, 4096);
			byte b = (byte)((firmware == "AUDA0-E6K5-0101") ? 8 : 5);
			memory[7170] = b;
			memory[7171] = b;
			memory[7187] = 5;
			int pointer = 0;
			Dictionary<int, int> counts = new Dictionary<int, int>();
			SimSmbusDevice simSmbusDevice = Backend.AddDevice(addr);
			simSmbusDevice.OnWrite = (SmbusOp op) =>
			{
				int num = EneDram.PointerOf(in op);
				if (num >= 0)
				{
					pointer = num;
					return true;
				}
				byte command = op.Command;
				if ((command == 1 || command == 3) ? true : false)
				{
					DataWrites++;
					byte[] array = op.Data ?? Array.Empty<byte>();
					BadWrite |= pointer == 33017 || pointer == 33016 || (pointer == 32928 && ((IEnumerable<byte>)array).Contains((byte)170));
					array.CopyTo(memory, pointer);
					return true;
				}
				return false;
			};
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				byte command = op.Command;
				if (command >= 160 && command <= 175)
				{
					return new byte[1] { (byte)(op.Command - 160) };
				}
				if (EneDram.IsDataRead(in op))
				{
					counts.TryGetValue(pointer, out var value);
					counts[pointer] = value + 1;
					return new byte[1] { (byte)(memory[pointer] ^ ((value == 1 && ((failure == "unstable-name" && pointer == 4096) || (failure == "unstable-config" && pointer == 7231))) ? 1 : 0)) };
				}
				return (byte[]?)null;
			};
			return memory;
		}

		internal IReadOnlyList<IRgbDevice> Detect()
		{
			List<IRgbDevice> list = new List<IRgbDevice>();
			for (int i = 0; i < 12; i++)
			{
				list.AddRange(Family.Detect(Bus, new RgbPlatformFacts(_smbios), new RgbDriverContext
				{
					Clock = Clock,
					Host = RgbHostKind.Helper,
					Hold = Hold
				}));
				if (Family.LastAbort != "candidate_stage_pending")
				{
					break;
				}
			}
			return list;
		}
	}

	private sealed class PacingClock : IRgbClock
	{
		private readonly FakeClock _inner = new FakeClock(1000000L);

		internal Action? AfterSleep;

		public long NowMs => _inner.NowMs;

		public DateTime UtcNow => _inner.UtcNow;

		internal void Advance(long ms)
		{
			_inner.Advance(ms);
		}

		public void Sleep(int ms)
		{
			_inner.Sleep(ms);
			AfterSleep?.Invoke();
		}
	}

	public string Name => "ene-model-candidates";

	public int Order => 73;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static SmbiosInfo Population(EneCandidateDramModels.Model row, int count = 2)
	{
		return SimSmbios.Build("Gigabyte Technology Co., Ltd.", "B660 GAMING X DDR4", (from i in Enumerable.Range(0, count)
			select new SmbiosMemory("DIMM" + i, row.Vendor, row.Part, (row.Generation == 4) ? 26 : 34, 9)).ToArray());
	}

	public void Run(RgbTest t)
	{
		EneCandidateDramModels.Model[] models = EneCandidateDramModels.Models;
		foreach (EneCandidateDramModels.Model model in models)
		{
			RgbPlatformFacts rgbPlatformFacts = new RgbPlatformFacts(Population(model));
			t.Check("gate/exact-" + model.Part, new EneDramFamily().PreGate(rgbPlatformFacts, out string reason) && EneDramFamily.SmbiosClass(rgbPlatformFacts.Smbios) == model.Class && RgbRamClass.Supported(model.Class));
			SmbiosMemory[] array = new SmbiosMemory[4]
			{
				new SmbiosMemory("A2", "Other", model.Part, (model.Generation == 4) ? 26 : 34, 9),
				new SmbiosMemory("A2", model.Vendor, model.Part, (model.Generation == 4) ? 34 : 26, 9),
				new SmbiosMemory("A2", model.Vendor, model.Part, (model.Generation == 4) ? 26 : 34, 13),
				new SmbiosMemory("A2", model.Vendor, model.Part + "-UNKNOWN", (model.Generation == 4) ? 26 : 34, 9)
			};
			foreach (SmbiosMemory smbiosMemory in array)
			{
				SmbiosInfo smbios = SimSmbios.Build("board", "model", rgbPlatformFacts.Smbios.Memory[0], smbiosMemory);
				World world = new World(smbios);
				world.Add(113);
				t.Check("gate/zero-io-" + model.Part + "-" + smbiosMemory.Manufacturer + "-" + smbiosMemory.MemoryType + "-" + smbiosMemory.FormFactor + "-" + smbiosMemory.PartNumber, !world.Family.PreGate(new RgbPlatformFacts(smbios), out reason) && world.Detect().Count == 0 && world.Backend.CallCount == 0);
			}
			World world2 = new World(rgbPlatformFacts.Smbios);
			byte[] array2 = world2.Add(113, (model.Generation == 4) ? "DIMM_LED-0102" : "AUDA0-E6K5-0101");
			byte[] array3 = world2.Add(115, (model.Generation == 4) ? "DIMM_LED-0103" : "AUDA0-E6K5-0101");
			IReadOnlyList<IRgbDevice> readOnlyList = world2.Detect();
			t.Check("identity/paired-" + model.Part, readOnlyList.Count == 2 && world2.DataWrites == 0 && readOnlyList.All((IRgbDevice d) => d.FieldLine.Contains("config_exact64=true") && d.FieldLine.Contains("physical_output=unverified")) && !world2.Backend.Log.Any(((byte Addr, SmbusOp Op) x) => x.Addr == 116));
			foreach (IRgbDevice item in readOnlyList)
			{
				item.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Frame,
					Revision = 1L,
					Frame = Enumerable.Repeat(new Rgb8(12, 34, 56), 8).ToArray()
				});
			}
			ushort num = (ushort)((model.Generation == 4) ? 32768 : 33024);
			t.Check("control/colour-" + model.Part, array2[num] == 12 && array2[num + 1] == 56 && array2[num + 2] == 34 && array3[num] == 12 && world2.DataWrites > 0);
			world2.Clock.Advance(1000L);
			foreach (IRgbDevice item2 in readOnlyList)
			{
				item2.Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = 2L
				});
			}
			t.Check("control/off-no-save-" + model.Part, array2.AsSpan(num, 24).ToArray().All((byte x) => x == 0) && array3.AsSpan(num, 24).ToArray().All((byte x) => x == 0) && !world2.BadWrite && !world2.Mutex.Held);
		}
		EneCandidateDramModels.Model row = EneCandidateDramModels.Models[0];
		World world3 = new World(Population(row));
		world3.Backend.AddDevice(112).OnRead = (SmbusOp _) => new byte[1] { 165 };
		IReadOnlyList<IRgbDevice> readOnlyList2 = world3.Detect();
		string[] source = RgbSelftestRunner.Capture.Lines.ToArray();
		t.Check("diagnostic-map/existing-probes-only-no-extra-io", readOnlyList2.Count == 0 && world3.Backend.CallCount == 12 && world3.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write && x.Op.Command == 160 && x.Addr != 116));
		t.Check("diagnostic-map/non-ene-response-retains-byte-and-attempt-count", source.Any((string x) => x.Contains("addr=70") && x.Contains("field=address_scan result=signature_mismatch") && x.Contains("bytes=A5 reads_requested=1 reads_completed=1")));
		t.Check("diagnostic-map/nack-is-not-no-probe", source.Any((string x) => x.Contains("addr=71") && x.Contains("field=address_scan result=nack") && x.Contains("bytes= reads_requested=1 reads_completed=0")));
		t.Check("diagnostic-map/gigabyte74-skip-is-explicit", source.Any((string x) => x.Contains("addr=74") && x.Contains("field=address_scan result=skipped reason=gigabyte_collision_guard reads=0 additional_io=0")));
		string[] array4 = new string[6] { "unknown", "micron", "unstable-name", "unstable-config", "invalid-config", "timeout" };
		foreach (string text in array4)
		{
			World world4 = new World(Population(row));
			byte[] array5 = world4.Add(113, (text == "unknown") ? "NEW-UNKNOWN-FW" : "DIMM_LED-0102", text);
			if (text == "micron")
			{
				EneDram.Micron.CopyTo(array5, 4133);
			}
			if (text == "invalid-config")
			{
				array5[7170] = byte.MaxValue;
			}
			if (text == "timeout")
			{
				world4.Backend.FailAt[20] = TxResult.Timeout;
			}
			t.Check("reject/" + text, world4.Detect().Count == 0 && world4.DataWrites == 0 && !world4.Bus.HasPermit(113) && !world4.Mutex.Held);
		}
		EneCandidateDramModels.Model row2 = EneCandidateDramModels.Models.First((EneCandidateDramModels.Model x) => x.Generation == 4 && x.Vendor != "ocpc");
		World world5 = new World(Population(row2));
		world5.Add(119);
		t.Check("candidate/shared77-no-pointer-or-remap", world5.Detect().Count == 0 && world5.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write) && RgbSelftestRunner.Capture.Lines.Any((string x) => x.Contains("default_address_identity_deferred")));
		World world6 = new World(SimSmbios.Build("ASUSTeK COMPUTER INC.", "BOARD", Population(row2, 1).Memory.ToArray()));
		world6.Add(119);
		t.Check("candidate/singleton77-standard-identity", world6.Detect().Count == 1 && world6.DataWrites == 0 && !world6.BadWrite);
		World world7 = new World(Population(row2, 1));
		world7.Add(119);
		t.Check("candidate/singleton77-incomplete-scan-stays-read-only", world7.Detect().Count == 0 && world7.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		World retry = new World(Population(row));
		retry.Add(113);
		retry.Backend.OnXfer = (int n) =>
		{
			if (n == 27)
			{
				retry.Mutex.Script.Enqueue(SmbusMutexWait.Timeout);
			}
		};
		t.Check("ocpc/transient-capture-removes-permit", retry.Detect().Count == 0 && retry.Family.LastAbort != null && !retry.Bus.HasPermit(113));
		retry.Backend.OnXfer = null;
		retry.Clock.Advance(1000L);
		t.Check("ocpc/transient-capture-can-retry", retry.Detect().Count == 1 && retry.DataWrites == 0 && !retry.Mutex.Held);
		World world8 = new World(Population(row));
		world8.Add(113);
		t.Check("ocpc/rescan-first-controller", world8.Detect().Count == 1);
		world8.Add(115);
		world8.Add(117);
		t.Check("ocpc/rescan-counts-owned-controller", world8.Detect().Count == 0 && world8.DataWrites == 0 && world8.Bus.HasPermit(113));
		World world9 = new World(Population(EneCandidateDramModels.Models.First((EneCandidateDramModels.Model x) => x.Generation == 5)));
		world9.Add(113, "AUDA0-E6K5-0101");
		world9.Detect();
		world9.Add(117, "AUDA0-E6K5-0101");
		t.Check("candidate/rescan-does-not-inherit-vcolor-slot-alias", world9.Detect().Single().Zones.Single().Index == 5);
		World world10 = new World(Population(row));
		world10.Add(113);
		world10.Hold.SetPolicy(RgbPolicy.HoldNoLease);
		t.Check("ocpc/no-lease-no-io", world10.Detect().Count == 0 && world10.Backend.CallCount == 0 && world10.Family.LastAbort == "candidate_held");
		World deadline = new World(Population(row));
		deadline.Add(113);
		deadline.Clock.AfterSleep = () =>
		{
			deadline.Clock.Advance(30000L);
		};
		t.Check("ocpc/no-probe-after-budget-expires-in-pacing", deadline.Detect().Count == 0 && deadline.Backend.CallCount == 1 && deadline.Family.LastAbort == "candidate_budget" && deadline.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write));
		World leaseEdge = new World(Population(row));
		leaseEdge.Add(113);
		leaseEdge.Clock.AfterSleep = () =>
		{
			leaseEdge.Hold.SetPolicy(RgbPolicy.HoldNoLease);
		};
		t.Check("ocpc/lease-edge-in-pacing-stops-before-probe", leaseEdge.Detect().Count == 0 && leaseEdge.Backend.CallCount == 1 && leaseEdge.Family.LastAbort == "candidate_held" && !leaseEdge.Mutex.Held);
		World lostEvidence = new World(Population(row));
		lostEvidence.Add(113);
		lostEvidence.Add(115);
		lostEvidence.Clock.AfterSleep = () =>
		{
			if (lostEvidence.Backend.Log.LastOrDefault().Addr == 113 && lostEvidence.Backend.Log.LastOrDefault().Op.Command == 175)
			{
				lostEvidence.Bus.BeginDetectionPass();
			}
		};
		t.Check("ocpc/bind-refusal-reports-abort-and-removes-capture-latch", lostEvidence.Detect().Count == 0 && lostEvidence.Family.LastAbort == "candidate_bug" && !lostEvidence.Bus.HasPermit(113) && lostEvidence.DataWrites == 0 && !lostEvidence.Mutex.Held);
		lostEvidence.Clock.AfterSleep = null;
		lostEvidence.Clock.Advance(1000L);
		t.Check("ocpc/bind-refusal-does-not-consume-retry", lostEvidence.Detect().Count == 2 && lostEvidence.DataWrites == 0);
		SmbusDimmGen[] array6 = new SmbusDimmGen[3]
		{
			SmbusDimmGen.Ddr5Fury,
			SmbusDimmGen.Ddr4Crucial,
			SmbusDimmGen.Ddr4Aorus
		};
		for (int i = 0; i < array6.Length; i++)
		{
			SmbusDimmGen smbusDimmGen = array6[i];
			for (int num2 = 0; num2 < 128; num2++)
			{
				bool flag;
				if (smbusDimmGen == SmbusDimmGen.Ddr5Fury)
				{
					flag = num2 >= 96 && num2 <= 99;
				}
				else
				{
					bool flag2;
					if (smbusDimmGen == SmbusDimmGen.Ddr4Aorus)
					{
						flag2 = num2 == 103;
					}
					else
					{
						bool flag3;
						switch (num2)
						{
						case 32:
						case 33:
						case 34:
						case 35:
						case 57:
						case 58:
						case 59:
						case 60:
							flag3 = true;
							break;
						default:
							flag3 = false;
							break;
						}
						flag2 = flag3;
					}
					flag = flag2;
				}
				bool flag4 = flag;
				t.Check("window/" + smbusDimmGen.ToString() + "/" + num2.ToString("X2"), SmbusAllowlist.Allows((byte)num2, write: true, smbusDimmGen) == flag4 && (!flag4 || !SmbusDenylist.Denies((byte)num2, write: true, SmbusProtocol.ByteData, smbusDimmGen)) && SmbusDenylist.Denies((byte)num2, write: true, SmbusProtocol.Quick, smbusDimmGen));
			}
		}
	}
}
