using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class EneDramSuite : IRgbSelftestSuite
{
	private sealed class Ene
	{
		public readonly byte Strap;

		public readonly byte[] Mem = new byte[65536];

		public int Ptr;

		public bool Selected;

		public int SigOffset;

		public bool IsXtreem;

		public int MaxBlock;

		public bool RejectLong;

		public readonly List<(int Reg, byte[] Data)> DataWrites = new List<(int, byte[])>();

		public Ene(string name, int leds, byte strap = 0, byte channel = 5)
		{
			Strap = strap;
			byte[] bytes = Encoding.ASCII.GetBytes(name);
			Array.Copy(bytes, 0, Mem, 4096, Math.Min(bytes.Length, 16));
			Mem[7170] = (byte)leds;
			Mem[7171] = (byte)leds;
			Mem[7187] = channel;
			Mem[32801] = 1;
		}

		public static Ene Xt(byte strap = 0, bool goodId = true)
		{
			Ene ene = new Ene("", 15, strap, 5)
			{
				IsXtreem = true
			};
			ene.Mem[61468] = 0;
			ene.Mem[61469] = 0;
			ene.Mem[16384] = (byte)(goodId ? 119 : 0);
			ene.Mem[16385] = 66;
			return ene;
		}

		public byte ReadCmd(byte cmd)
		{
			byte b = cmd;
			if (b >= 160)
			{
				if (b <= 175)
				{
					if (b == 160 && IsXtreem)
					{
						return 32;
					}
					return (byte)(cmd - 160 + SigOffset);
				}
			}
			else
			{
				if (b >= 144)
				{
					return (byte)(16 + cmd - 144);
				}
				switch (b)
				{
				case 129:
					return Mem[Ptr];
				case 0:
					return 0;
				}
			}
			return byte.MaxValue;
		}

		public string Colour(int k, ushort baseReg)
		{
			return Mem[baseReg + 3 * k].ToString("X2") + Mem[baseReg + 3 * k + 1].ToString("X2") + Mem[baseReg + 3 * k + 2].ToString("X2");
		}
	}

	private sealed class World
	{
		public readonly RgbTrace Trace = new RgbTrace();

		public readonly FakeClock Clock = new FakeClock(1000000L);

		public readonly HoldGate Hold = new HoldGate();

		public readonly SimSmbusBackend Backend;

		public readonly FakeSmbusMutex Mutex;

		public readonly GuardedSmbus Bus;

		public readonly EneDramFamily Family = new EneDramFamily();

		public readonly RgbDriverContext Ctx;

		public Func<bool>? RamAllowed;

		public RgbPlatformFacts Facts;

		private readonly Dictionary<byte, List<Ene>> _at = new Dictionary<byte, List<Ene>>();

		public World(SmbiosInfo smbios, SmbusDimmGen? busGen = null)
		{
			SmbusDimmGen gen = busGen ?? SmbusDimm.FromSmbios(smbios);
			Backend = new SimSmbusBackend(Trace, isPiix4: false, gen);
			Mutex = new FakeSmbusMutex(Trace);
			Hold.SetPolicy(RgbPolicy.Animate);
			Bus = new GuardedSmbus(Backend, Mutex, Hold, Clock, gen);
			Ctx = new RgbDriverContext
			{
				Clock = Clock,
				Host = RgbHostKind.Helper,
				Hold = Hold,
				RamDetectionAllowed = () => RamAllowed?.Invoke() ?? true
			};
			Facts = new RgbPlatformFacts(smbios);
			RgbLog.ResetLatchesForTest();
			RgbSelftestRunner.Capture.Clear();
		}

		public Ene Add(byte addr, Ene e)
		{
			if (!_at.TryGetValue(addr, out List<Ene> value))
			{
				value = (_at[addr] = new List<Ene>());
			}
			value.Add(e);
			Hook(addr);
			return e;
		}

		public IReadOnlyList<Ene> At(byte addr)
		{
			if (!_at.TryGetValue(addr, out List<Ene> value))
			{
				return Array.Empty<Ene>();
			}
			return value;
		}

		private void Hook(byte addr)
		{
			SimSmbusDevice obj = (Backend.Devices.TryGetValue(addr, out SimSmbusDevice value) ? value : Backend.AddDevice(addr));
			obj.OnRead = (SmbusOp op) => Read(addr, op);
			obj.OnWrite = (SmbusOp op) => Write(addr, op);
		}

		private byte[]? Read(byte addr, SmbusOp op)
		{
			if (!_at.TryGetValue(addr, out List<Ene> value) || value.Count == 0)
			{
				return null;
			}
			byte b = byte.MaxValue;
			foreach (Ene item in value)
			{
				b &= item.ReadCmd(op.Command);
			}
			return new byte[1] { b };
		}

		private bool Write(byte addr, SmbusOp op)
		{
			if (!_at.TryGetValue(addr, out List<Ene> value) || value.Count == 0)
			{
				return false;
			}
			byte[] array = op.Data ?? Array.Empty<byte>();
			List<(Ene, byte)> list = new List<(Ene, byte)>();
			foreach (Ene item in value)
			{
				if (op.Protocol == SmbusProtocol.WordData && op.Command == 0)
				{
					item.Ptr = (array[0] << 8) | array[1];
				}
				else if (op.Protocol == SmbusProtocol.ByteData && op.Command == 1)
				{
					item.DataWrites.Add((item.Ptr, (byte[])array.Clone()));
					if (item.Ptr == (item.IsXtreem ? 57592 : 33016))
					{
						item.Selected = array[0] == item.Strap;
					}
					else if (item.Ptr == (item.IsXtreem ? 57593 : 33017))
					{
						if (item.Selected)
						{
							list.Add((item, (byte)(array[0] >> 1)));
						}
					}
					else
					{
						item.Mem[item.Ptr] = array[0];
					}
				}
				else if (op.Protocol == SmbusProtocol.BlockData && op.Command == 3)
				{
					if (item.RejectLong && array.Length > 3)
					{
						return false;
					}
					item.DataWrites.Add((item.Ptr, (byte[])array.Clone()));
					Array.Copy(array, 0, item.Mem, item.Ptr, (item.MaxBlock > 0) ? Math.Min(item.MaxBlock, array.Length) : array.Length);
				}
			}
			foreach (var (ene, addr2) in list)
			{
				value.Remove(ene);
				ene.Selected = false;
				Add(addr2, ene);
			}
			if (value.Count == 0)
			{
				Backend.Devices.Remove(addr);
			}
			return true;
		}

		public IReadOnlyList<IRgbDevice> Detect()
		{
			return Family.Detect(Bus, Facts, Ctx);
		}

		public int WritesTo(byte addr)
		{
			return Enumerable.Count(Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == addr && l.Op.Write);
		}

		public int DataWritesTo(byte addr)
		{
			return Enumerable.Count(Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == addr && l.Op.Write && l.Op.Command != 0);
		}

		public bool OnlyAddresses(Func<byte, bool> ok)
		{
			return Backend.Log.All(((byte Addr, SmbusOp Op) l) => ok(l.Addr));
		}
	}

	private const string Asus = "ASUSTeK COMPUTER INC.";

	private const string OwnerBoard = "ROG STRIX Z890-F GAMING WIFI";

	internal const string KingmaxCapturedConfigHex = "0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00";

	public string Name => "ene-dram";

	public int Order => 34;

	public RgbHostKind Host => RgbHostKind.Helper;

	private static void BootIdentityDeadline(RgbTest t)
	{
		(World, Ene[]) tuple = OwnerWorld();
		t.Check("boot-identity-deadline/positive-four-controller-identity", tuple.Item1.Detect().Count == 4 && tuple.Item2.All((Ene c) => c.DataWrites.Count == 0));
		(string, ushort, int)[] array = new (string, ushort, int)[6]
		{
			("name", 4096, 1),
			("micron-a", 4133, 1),
			("micron-b", 4144, 1),
			("config-first", 7168, 1),
			("config-second", 7168, 2),
			("state", 32800, 1)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string Name, ushort Reg, int Occurrence) entry = array[num];
			(World, Ene[]) tuple2 = OwnerWorld();
			World w = tuple2.Item1;
			Ene[] item = tuple2.Item2;
			Ene chip = item[^1];
			SimSmbusDevice simSmbusDevice = w.Backend.Devices[118];
			Func<SmbusOp, byte[]?> original = simSmbusDevice.OnRead;
			int visits = 0;
			int stalls = 0;
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				byte[] array6 = original(op);
				if (op.Command == 129 && chip.Ptr == entry.Reg && ++visits == entry.Occurrence)
				{
					stalls++;
					w.Clock.Advance(151L);
					return new byte[1] { (byte)(array6[0] ^ 0x80) };
				}
				return array6;
			};
			EneDramDevice[] array2 = w.Detect().OfType<EneDramDevice>().ToArray();
			t.Check("boot-identity-deadline/" + entry.Name + "/same-pass-recovers-four", stalls == 1 && array2.Length == 4 && w.Family.LastAbort == null, "found=" + array2.Length + " abort=" + w.Family.LastAbort);
			t.Check("boot-identity-deadline/" + entry.Name + "/identity-is-read-only-and-mutex-released", item.All((Ene c) => c.DataWrites.Count == 0) && !w.Mutex.Held && !w.Bus.Closed && w.Mutex.AcquireCalls == w.Mutex.ReleaseCalls);
			EneDramDevice[] array3 = array2;
			for (int num2 = 0; num2 < array3.Length; num2++)
			{
				array3[num2].Apply(new RgbOutput
				{
					Kind = RgbOutputKind.Off,
					Revision = 950L
				});
			}
			t.Check("boot-identity-deadline/" + entry.Name + "/off-reaches-missing-third-physical-slot", item.All((Ene c) => c.Mem[32800] == 1 && c.Mem.AsSpan(33024, 24).ToArray().All((byte b) => b == 0)));
			w.Clock.Advance(1000L);
			array3 = array2;
			for (int num2 = 0; num2 < array3.Length; num2++)
			{
				array3[num2].Apply(Frame(951L, Enumerable.Repeat(new Rgb8(20, 30, 40), 8).ToArray()));
			}
			t.Check("boot-identity-deadline/" + entry.Name + "/same-devices-can-follow-an-effect", item.All((Ene c) => Enumerable.Range(0, 8).All((int i) => c.Colour(i, 33024) == "14281E")));
			t.Check("boot-identity-deadline/" + entry.Name + "/no-save-remap-or-new-address", w.OnlyAddresses((byte a) => a >= 112 && a <= 119) && w.WritesTo(119) == 0 && item.All((Ene c) => c.DataWrites.All(((int Reg, byte[] Data) x) =>
			{
				var (num3, _) = x;
				return ((num3 == 32800 || num3 == 32928) ? true : false) || (x.Reg >= 33024 && x.Reg + x.Data.Length <= 33048);
			})));
		}
		ushort[] array4 = new ushort[2] { 4096, 7168 };
		for (int num = 0; num < array4.Length; num++)
		{
			ushort reg = array4[num];
			(World, Ene[]) tuple2 = OwnerWorld();
			World w2 = tuple2.Item1;
			Ene chip2 = tuple2.Item2[^1];
			SimSmbusDevice simSmbusDevice2 = w2.Backend.Devices[118];
			Func<SmbusOp, byte[]?> original2 = simSmbusDevice2.OnRead;
			int stalls2 = 0;
			simSmbusDevice2.OnRead = (SmbusOp op) =>
			{
				byte[] result = original2(op);
				if (op.Command == 129 && chip2.Ptr == reg)
				{
					stalls2++;
					w2.Clock.Advance(151L);
				}
				return result;
			};
			IReadOnlyList<IRgbDevice> readOnlyList = w2.Detect();
			t.Check("boot-identity-deadline/persistent-" + reg.ToString("X4") + "/bounded-incomplete-not-programming-bug", readOnlyList.Count == 3 && stalls2 == 3 && w2.Family.LastAbort == "identity_incomplete" && !w2.Bus.HasPermit(118) && !w2.Bus.Closed && chip2.DataWrites.Count == 0 && !w2.Mutex.Held, "found=" + readOnlyList.Count + " stalls=" + stalls2 + " abort=" + w2.Family.LastAbort);
			simSmbusDevice2.OnRead = original2;
			w2.Clock.Advance(2000L);
			w2.Backend.ResetCounters();
			IReadOnlyList<IRgbDevice> readOnlyList2 = w2.Detect();
			t.Check("boot-identity-deadline/persistent-" + reg.ToString("X4") + "/later-trigger-revalidates-only-unfinished", readOnlyList2.Count == 1 && readOnlyList2[0].Id == "ram:e76" && w2.Family.LastAbort == null && w2.Backend.Log.All(((byte Addr, SmbusOp Op) x) => !x.Op.Write || x.Addr == 118) && w2.Backend.Log.All(((byte Addr, SmbusOp Op) x) =>
			{
				byte item2 = x.Addr;
				bool flag = ((item2 == 113 || (uint)(item2 - 115) <= 1u) ? true : false);
				return !flag;
			}));
		}
		(World World, Ene[] Chips) shared = OwnerWorld();
		Ene sharedChip = shared.Chips[^1];
		SimSmbusDevice simSmbusDevice3 = shared.World.Backend.Devices[118];
		Func<SmbusOp, byte[]?> sharedRead = simSmbusDevice3.OnRead;
		HashSet<int> interruptedFields = new HashSet<int>();
		simSmbusDevice3.OnRead = (SmbusOp op) =>
		{
			byte[] result = sharedRead(op);
			bool flag = op.Command == 129;
			if (flag)
			{
				int ptr = sharedChip.Ptr;
				bool flag2 = ((ptr == 4096 || ptr == 4133 || ptr == 7168) ? true : false);
				flag = flag2;
			}
			if (flag && interruptedFields.Add(sharedChip.Ptr))
			{
				shared.World.Clock.Advance(151L);
			}
			return result;
		};
		t.Check("boot-identity-deadline/retry-budget-shared-across-fields", shared.World.Detect().Count == 3 && interruptedFields.Count == 3 && shared.World.Family.LastAbort == "identity_incomplete" && !shared.World.Bus.HasPermit(118) && sharedChip.DataWrites.Count == 0);
		TxResult[] array5 = new TxResult[9]
		{
			TxResult.Nack,
			TxResult.Timeout,
			TxResult.BusError,
			TxResult.Denied,
			TxResult.ProgrammingError,
			TxResult.RateLimited,
			TxResult.Held,
			TxResult.NotPermitted,
			TxResult.TransportClosed
		};
		for (int num = 0; num < array5.Length; num++)
		{
			TxResult failure = array5[num];
			(World World, Ene[] Chips) fault = OwnerWorld();
			int failedAt = -1;
			int attempts = 0;
			fault.World.Backend.OnXfer = (int n) =>
			{
				List<(byte Addr, SmbusOp Op)> log = fault.World.Backend.Log;
				(byte, SmbusOp) tuple3 = log[log.Count - 1];
				if (tuple3.Item1 == 118 && tuple3.Item2.Command == 129 && fault.Chips[^1].Ptr == 7168)
				{
					attempts++;
					failedAt = n;
					fault.World.Backend.FailAt[n] = failure;
				}
			};
			IReadOnlyList<IRgbDevice> readOnlyList3 = fault.World.Detect();
			t.Check("boot-identity-deadline/no-retry-for-" + failure, attempts == 1 && fault.World.Backend.CallCount == failedAt && readOnlyList3.Count == 3 && !fault.World.Bus.HasPermit(118) && fault.Chips.All((Ene c) => c.DataWrites.Count == 0) && !fault.World.Mutex.Held);
		}
		(World World, Ene[] Chips) canceled = OwnerWorld();
		bool allowed = true;
		canceled.World.RamAllowed = () => allowed;
		SimSmbusDevice simSmbusDevice4 = canceled.World.Backend.Devices[118];
		Func<SmbusOp, byte[]?> read = simSmbusDevice4.OnRead;
		int callsAtCancel = -1;
		simSmbusDevice4.OnRead = (SmbusOp op) =>
		{
			byte[] result = read(op);
			if (op.Command == 129 && canceled.Chips[^1].Ptr == 7168)
			{
				allowed = false;
				callsAtCancel = canceled.World.Backend.CallCount;
				canceled.World.Clock.Advance(151L);
			}
			return result;
		};
		t.Check("boot-identity-deadline/revocation-wins-over-retry", canceled.World.Detect().Count == 3 && canceled.World.Family.LastAbort == "held" && callsAtCancel > 0 && canceled.World.Backend.CallCount == callsAtCancel && !canceled.World.Bus.HasPermit(118) && !canceled.World.Mutex.Held && canceled.Chips.All((Ene c) => c.DataWrites.Count == 0));
		static (World World, Ene[] Chips) OwnerWorld()
		{
			World world = new World(OwnerVColor());
			Ene[] array6 = new byte[4] { 113, 115, 116, 118 }.Select((byte addr) => world.Add(addr, new Ene("AUDA0-E6K5-0101", 8, 0, (byte)((addr < 116) ? 5 : 0)))).ToArray();
			Ene[] array7 = array6;
			foreach (Ene obj in array7)
			{
				obj.Mem[32801] = 5;
				obj.Mem.AsSpan(33024, 24).Fill(byte.MaxValue);
			}
			return (World: world, Chips: array6);
		}
	}

	public void Run(RgbTest t)
	{
		Gate(t);
		Classes(t);
		IdentityAudit(t);
		Klevv(t);
		CrasXDdr4(t);
		CrasXSingletonDefault(t);
		IdentityDdr4(t);
		Delta0103(t);
		Rejections(t);
		Remap(t);
		LiveRamPermission(t);
		Ddr5(t);
		KingmaxArchon(t);
		TeamDdr5AudaZone10(t);
		Owner(t);
		BootIdentityDeadline(t);
		OwnerDirection(t);
		ZeroTraffic(t);
		Frames(t);
		Blocks(t);
		Refusals(t);
		Xtreem(t);
		FastMotion(t);
		MotionEvidence(t);
		FrameOutcomes(t);
		FirmwareSaveRefused(t);
	}

	private static void FirmwareSaveRefused(RgbTest t)
	{
		byte[] array = new byte[4] { 113, 115, 116, 118 };
		for (int i = 0; i < array.Length; i++)
		{
			byte b = array[i];
			World world = new World(OwnerVColor());
			Ene e = world.Add(b, new Ene("AUDA0-E6K5-0101", 8, 0, (byte)((b < 116) ? 5 : 0)));
			EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
			SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)eneDramDevice.Port;
			string text = b.ToString("X2");
			t.Check("save-refusal/discovery-no-data-write-" + text, e.DataWrites.Count == 0);
			e.Mem[32801] = 5;
			byte[] array2 = e.Mem.AsSpan(7168, 35).ToArray();
			world.Clock.Advance(5000L);
			world.Backend.ResetCounters();
			world.Mutex.ResetCounters();
			SmbusBatch batch = new SmbusBatch(EneDram.Pointer(32928), SmbusOp.WriteByteData(1, 170));
			SmbusBatch batch2 = new SmbusBatch(EneDram.Pointer(32801), SmbusOp.WriteByteData(1, 0));
			t.Eq("save-refusal/aa-refused-" + text, TxResult.SaveRefused, smbusDeviceHandle.Execute(batch));
			t.Eq("save-refusal/autonomous-mode-refused-" + text, TxResult.NotPermitted, smbusDeviceHandle.Execute(batch2));
			world.Hold.SetPolicy(RgbPolicy.HoldGame);
			smbusDeviceHandle.BeginBurst(700L);
			t.Eq("save-refusal/aa-refused-in-hold-burst-" + text, TxResult.SaveRefused, smbusDeviceHandle.Execute(batch));
			smbusDeviceHandle.EndBurst();
			world.Hold.SetPolicy(RgbPolicy.Animate);
			t.Check("save-refusal/no-backend-or-mutex-call-" + text, world.Backend.CallCount == 0 && world.Mutex.AcquireCalls == 0 && e.DataWrites.Count == 0);
			eneDramDevice.Apply(Frame(701L, Enumerable.Repeat(new Rgb8(20, 30, 40), 8).ToArray()));
			t.Check("save-refusal/runtime-direct-frame-" + text, e.Mem[32800] == 1 && Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == "14281E"));
			world.Clock.Advance(1000L);
			eneDramDevice.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 702L
			});
			t.Check("save-refusal/volatile-off-" + text, Enumerable.Range(0, 24).All((int num) => e.Mem[33024 + num] == 0));
			int callCount = world.Backend.CallCount;
			eneDramDevice.Reinit(RgbReinitReason.Resume);
			t.Eq("save-refusal/reinit-no-io-" + text, callCount, world.Backend.CallCount);
			world.Clock.Advance(1000L);
			eneDramDevice.Apply(Frame(703L, Enumerable.Repeat(new Rgb8(50, 60, 70), 8).ToArray()));
			t.Check("save-refusal/resume-reenters-direct-" + text, e.Mem[32800] == 1 && Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == "32463C") && smbusDeviceHandle.Health == DeviceHealthState.Active);
			t.Check("save-refusal/no-save-or-mode-config-remap-write-" + text, e.DataWrites.All(((int Reg, byte[] Data) x) =>
			{
				var (num, _) = x;
				return (((uint)(num - 32801) > 2u && (uint)(num - 33016) > 1u) || 1 == 0) && (x.Reg != 32928 || !((IEnumerable<byte>)x.Data).Contains((byte)170));
			}) && array2.AsSpan().SequenceEqual(e.Mem.AsSpan(7168, 35)) && e.Mem[32801] == 5);
		}
	}

	private static SmbiosMemory Mod(string mfr, string part, int type, string loc = "DIMM_A2")
	{
		return new SmbiosMemory(loc, mfr, part, type, 9);
	}

	private static SmbiosInfo Info(params SmbiosMemory[] m)
	{
		return new SmbiosInfo("ASUSTeK COMPUTER INC.", "ROG STRIX Z890-F GAMING WIFI", m);
	}

	private static SmbiosInfo InfoOn(string mfr, string board, params SmbiosMemory[] m)
	{
		return new SmbiosInfo(mfr, board, m);
	}

	private static SmbiosInfo GskillDdr4()
	{
		return Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 26), Mod("G Skill Intl", "F4-3600C16-8GTZR", 26, "DIMM_B2"));
	}

	private static SmbiosInfo GskillDdr5()
	{
		return Info(Mod("G Skill Intl", "F5-6000J3040G32G", 34), Mod("G Skill Intl", "F5-6000J3040G32G", 34, "DIMM_B2"));
	}

	private static SmbiosInfo OwnerVColor()
	{
		return Info(Mod("V-Color Technology Inc", "TMXFCL2480838KS-DK", 34, "Controller0-ChannelA-DIMM1"), Mod("V-Color Technology Inc", "TMXFCL2480838KS-DK", 34, "Controller0-ChannelB-DIMM1"));
	}

	private static void Gate(RgbTest t)
	{
		t.Eq("gate/gskill-ddr4", "Ddr4/ok/GSkill", G(GskillDdr4()));
		t.Eq("gate/gskill-ddr5", "Ddr5/ok/GSkill", G(GskillDdr5()));
		t.Eq("gate/owner-vcolor-ddr5", "Ddr5/ok/VColor", G(OwnerVColor()));
		t.Eq("gate/teamgroup-ddr4", "Ddr4/ok/TeamGroup", G(Info(Mod("Team Group Inc.", "TF3D48G3200HC16C", 26))));
		t.Eq("gate/teamgroup-ddr5-owner-decision", "Ddr5/ok/TeamGroup", G(Info(Mod("TEAMGROUP", "FF3D532G7200HC34A", 34))));
		t.Eq("gate/gskill-plus-vcolor-ddr5", "Ddr5/ok/None", G(Info(Mod("G.Skill", "F5-6000J3040G32G", 34), Mod("V-Color Technology Inc", "TMXFCL2480838KS-DK", 34))));
		t.Eq("gate/vcolor-ddr4-not-ene", "None/vcolor_ddr4/VColor", G(Info(Mod("V-Color", "TL48G32S816", 26))));
		t.Eq("gate/gskill-plus-patriot-zero", "None/mixed/None", G(Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 26), Mod("Patriot", "PVS416G320C6K", 26))));
		t.Eq("gate/kingston", "None/no_ene/None", G(Info(Mod("Kingston", "KF560C36-16", 34))));
		t.Eq("gate/type-0-unknown", "None/unknown/GSkill", G(Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 0))));
		t.Eq("gate/mixed-generation", "None/unknown/GSkill", G(Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 26), Mod("G Skill Intl", "F5-6000J3040G32G", 34))));
		t.Eq("gate/gskill-f4-part-on-ddr5-unknown", "None/unknown/GSkill", G(Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 34))));
		t.Eq("gate/empty-unknown", "None/unknown/None", G(SmbiosInfo.Empty));
		t.Eq("gate/jep106-short", "Ddr4/ok/GSkill", G(Info(Mod("04CD", "F4-3600C16-8GTZR", 26))));
		t.Eq("gate/unknown-vendor-gskill-part", "Ddr5/ok/GSkill", G(Info(Mod("Unknown", "F5-6000J2836G48GX2-TZ5NR", 34), Mod("", "F5-6000J2836G48GX2-TZ5NR", 34, "DIMM_B2"))));
		t.Check("gate/other-vendor-f5-part-not-gskill", G(Info(Mod("Kingston", "F5-6000J2836G48G", 34))).StartsWith("None/"));
		t.Check("gate/unknown-vendor-other-part", G(Info(Mod("Unknown", "KF560C36-32", 34))).StartsWith("None/"));
		t.Check("brand/part-shape", EneBrands.PartLooksGSkill("F5-6000J3040G32G") && EneBrands.PartLooksGSkill(" f4-3600C16-8GTZR") && !EneBrands.PartLooksGSkill("F5-60") && !EneBrands.PartLooksGSkill("F6-6000J") && !EneBrands.PartLooksGSkill("F5-60X0J"));
		t.Eq("class/unknown-vendor-gskill-ddr5", "gskill_ddr5", EneDramFamily.SmbiosClass(Info(Mod("Unknown", "F5-6000J2836G48GX2-TZ5NR", 34))));
		t.Eq("gate/jep106-long-0x", "Ddr4/ok/GSkill", G(Info(Mod("0x7F7F7F7FCD000000", "F4-3600C16-8GTZR", 26))));
		t.Eq("gate/jep106-teamgroup", "Ddr4/ok/TeamGroup", G(Info(Mod("7F7F7F7FEF", "TF3D48G3200HC16C", 26))));
		t.Eq("gate/jep106-swapped-rejected", "None/no_ene/None", G(Info(Mod("CD04", "F4-3600C16-8GTZR", 26))));
		t.Eq("gate/jep106-wrong-bank-rejected", "None/no_ene/None", G(Info(Mod("7F7F7FCD", "F4-3600C16-8GTZR", 26))));
		static string G(SmbiosInfo s)
		{
			string reason;
			EneBrand brand;
			return EneDramFamily.Gate(s, out reason, out brand).ToString() + "/" + reason + "/" + brand;
		}
	}

	private static void Classes(RgbTest t)
	{
		t.Eq("class/owner", "vcolor_ddr5", EneDramFamily.SmbiosClass(OwnerVColor()));
		t.Eq("class/gskill-ddr4", "gskill_ddr4", EneDramFamily.SmbiosClass(GskillDdr4()));
		t.Eq("class/mixed-ene-ddr5", "ene_ddr5", EneDramFamily.SmbiosClass(Info(Mod("G.Skill", "F5-6000J3040G32G", 34), Mod("V-Color Technology Inc", "TMXFCL2480838KS-DK", 34))));
		t.Eq("class/gskill-plus-vcolor-ddr4", "vcolor_ddr4", EneDramFamily.SmbiosClass(Info(Mod("G.Skill", "F4-3600C16-8GTZR", 26), Mod("V-Color", "TL48G32S816", 26))));
		t.Check("class/not-this-family", EneDramFamily.SmbiosClass(Info(Mod("Kingston", "KF560C36-16", 34))) == null);
		t.Check("ramclass/supported-set", RgbRamClass.Supported("vcolor_ddr5") && RgbRamClass.Supported("gskill_ddr4") && RgbRamClass.Supported("corsair_ddr4") && !RgbRamClass.Supported("vcolor_ddr4") && RgbRamClass.Supported("corsair_ddr5") && !RgbRamClass.Supported("corsair_ddr5_other") && !RgbRamClass.Supported("gskill_mixed") && !RgbRamClass.Supported("none") && !RgbRamClass.Supported(null));
		t.Check("ramclass/display", RgbRamClass.Display("vcolor_ddr5") == "V-Color" && RgbRamClass.Display("gskill_ddr4") == "G.Skill" && RgbRamClass.Display("ene_ddr5") == "" && RgbRamClass.Display("none") == "" && RgbRamClass.Display("corsair_ddr4") == "Corsair");
		t.Check("ramclass/known-brand", RgbRamClass.KnownBrand("corsair_mixed") && RgbRamClass.KnownBrand("vcolor_ddr4") && !RgbRamClass.KnownBrand("none") && !RgbRamClass.KnownBrand("unknown"));
	}

	private static void IdentityAudit(RgbTest t)
	{
		SmbiosInfo[] array = new SmbiosInfo[5]
		{
			Info(Mod("G.Skill", "F4-3600C16-8GTZR", 34)),
			Info(Mod("G.Skill", "F5-6000J3040G32G", 26)),
			Info(Mod("G.Skill", "F5-6000J3040G32G", 34), Mod("Unknown", "Unlisted", 34)),
			Info(Mod("TeamGroup", "FF3D532G7200HC34A", 34), Mod("Kingston", "KF560C36-16", 34)),
			Info(Mod("V-Color", "TMXFCL2480838KS-DK", 34), Mod("Patriot", "PVVR532G600C36K", 34))
		};
		for (int i = 0; i < array.Length; i++)
		{
			World world = new World(array[i]);
			world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			string cls = RgbHost.ClassifyRam(array[i]);
			t.Check("audit/partial-or-contradictory-visible-" + i, RgbRamClass.KnownBrand(cls) && !RgbRamClass.Supported(cls) && world.Detect().Count == 0 && world.Backend.CallCount == 0);
		}
		string[] array2 = new string[4] { "N/A", "Not Specified", "To Be Filled By O.E.M.", "FFFF" };
		foreach (string text in array2)
		{
			t.Check("audit/shared-placeholder-" + DramIdentity.Normalize(text), RgbHost.ClassifyRam(Info(Mod(text, "F5-6000J2836G48GX2-TZ5NR", 34))) == "gskill_ddr5" && RgbHost.ClassifyRam(Info(Mod(text, "KD5AGU880-60B280G", 34))) == "klevv_ddr5");
		}
		array2 = new string[3] { "FF3D532G7200HC34A", "TMXFCL2480838KS-DK", "FUTURE-RGB" };
		foreach (string text2 in array2)
		{
			World world2 = new World(Info(Mod("Unknown", text2, 34)));
			t.Check("audit/unverified-part-visible-without-probe-" + text2, RgbHost.ClassifyRam(world2.Facts.Smbios) == "unidentified" && world2.Detect().Count == 0 && world2.Backend.CallCount == 0);
		}
		t.Eq("audit/known-other-vendor-remains-none", "none", RgbHost.ClassifyRam(Info(Mod("Kingston", "KF560C36-16", 34))));
	}

	private static void Klevv(RgbTest t)
	{
		SmbiosInfo field = InfoOn("Micro-Star International Co., Ltd.", "PRO B850-P WIFI (MS-7E56)", Mod("Unknown", "KD5KGUD80-60B280G", 34), Mod("Unknown", "KD5KGUD80-60B280G", 34, "DIMM_B2"));
		t.Eq("klevv/field-smbios-class", "klevv_ddr5", RgbHost.ClassifyRam(field));
		t.Check("klevv/ui-supported-and-name", RgbRamClass.Supported("klevv_ddr5") && RgbRamClass.Display("klevv_ddr5") == "KLEVV" && !RgbRamClass.Supported("klevv_other"));
		string[] array = new string[6] { "KLEVV", "Essencore Limited", "ESSENCORE", "", "Unknown", "0000" };
		foreach (string text in array)
		{
			SmbiosInfo smbios = Info(Mod(text, " kd5kgud80-60b280g ", 34));
			t.Check("klevv/vendor-" + ((text.Length == 0) ? "empty" : text.Replace(' ', '-')), new EneDramFamily().PreGate(new RgbPlatformFacts(smbios), out string _));
		}
		NoTraffic("known-non-rgb-zero-traffic", Info(Mod("KLEVV", "KD5AGU880-56K300F", 34)));
		NoTraffic("unknown-klevv-model-zero-traffic", Info(Mod("KLEVV", "KD5FUTURE-RGB", 34)));
		NoTraffic("truncated-part-zero-traffic", Info(Mod("Unknown", "KD5KGUD80-60B280", 34)));
		NoTraffic("conflicting-vendor-zero-traffic", Info(Mod("G.Skill", "KD5KGUD80-60B280G", 34)));
		NoTraffic("ddr4-zero-traffic", Info(Mod("KLEVV", "KD5KGUD80-60B280G", 26)));
		NoTraffic("unknown-generation-zero-traffic", Info(Mod("KLEVV", "KD5KGUD80-60B280G", 0)));
		NoTraffic("sodimm-zero-traffic", Info(new SmbiosMemory("DIMM_A2", "KLEVV", "KD5KGUD80-60B280G", 34, 13)));
		NoTraffic("mixed-ene-brands-zero-traffic", Info(Mod("KLEVV", "KD5KGUD80-60B280G", 34), Mod("G.Skill", "F5-6000J3040G32G", 34)));
		NoTraffic("mixed-patriot-zero-traffic", Info(Mod("KLEVV", "KD5KGUD80-60B280G", 34), Mod("Patriot", "PVV532G600C36K", 34)));
		t.Eq("klevv/unsupported-model-visible", "klevv_other", RgbHost.ClassifyRam(Info(Mod("KLEVV", "KD5FUTURE-RGB", 34))));
		World world = new World(field);
		Ene a = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene b = world.Add(115, new Ene("AUDA0-E6K5-0101", 10, 0, 5));
		Ene ene = world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		List<EneDramDevice> list = world.Detect().OfType<EneDramDevice>().ToList();
		t.Check("klevv/two-independent-controllers", list.Count == 2 && list.All((EneDramDevice d) => d.Name == "KLEVV") && string.Join(",", list.Select((EneDramDevice d) => d.Id)) == "ram:e71,ram:e73");
		t.Check("klevv/detection-no-colour-writes", a.DataWrites.Count == 0 && b.DataWrites.Count == 0);
		foreach (EneDramDevice item in list)
		{
			item.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(18, 52, 86), item.LedCount).ToArray()));
		}
		t.Check("klevv/colours-both-modules-rbg", Enumerable.Range(0, 8).All((int k) => a.Colour(k, 33024) == "125634") && Enumerable.Range(0, 10).All((int k) => b.Colour(k, 33024) == "125634"));
		int callCount = world.Backend.CallCount;
		foreach (EneDramDevice item2 in list)
		{
			item2.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(18, 52, 86), item2.LedCount).ToArray()));
		}
		t.Eq("klevv/static-frame-silent", callCount, world.Backend.CallCount);
		t.Check("klevv/no-remap-or-spd-access", world.OnlyAddresses((byte addr) => addr >= 112 && addr <= 119) && world.WritesTo(119) == 0 && ene.DataWrites.Count == 0 && a.DataWrites.Concat(b.DataWrites).All(((int Reg, byte[] Data) x) => x.Reg != 33016 && x.Reg != 33017 && (x.Reg != 32928 || !((IEnumerable<byte>)x.Data).Contains((byte)170))));
		Reject("bad-signature-zero-writes", new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			SigOffset = 1
		}, noPointers: true);
		Reject("unknown-firmware-no-colour-writes", new Ene("NEW_KLEVV_FW", 8, 0, 5));
		Reject("ddr4-controller-rejected", new Ene("DIMM_LED-0102", 5, 0, 5));
		Reject("bad-config-rejected", new Ene("AUDA0-E6K5-0101", 255, 0, 5));
		Reject("unnamed-channel-rejected", new Ene("AUDA0-E6K5-0101", 8, 0, 0));
		Ene ene2 = new Ene("AUDA0-E6K5-0101", 8, 0, 5);
		Array.Copy(EneDram.Micron, 0, ene2.Mem, 4144, 6);
		Reject("micron-marker-rejected", ene2);
		world.Clock.Advance(61000L);
		a.SigOffset = 1;
		a.DataWrites.Clear();
		list.FirstOrDefault()?.Apply(Frame(3L, Enumerable.Repeat(Rgb8.Black, 8).ToArray()));
		t.Check("klevv/identity-change-stops-writes", a.DataWrites.Count == 0);
		void NoTraffic(string row, SmbiosInfo info)
		{
			World world2 = new World(info);
			world2.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			t.Check("klevv/" + row, world2.Detect().Count == 0 && world2.Backend.CallCount == 0);
		}
		void Reject(string row, Ene controller, bool noPointers = false)
		{
			World world2 = new World(field);
			world2.Add(113, controller);
			t.Check("klevv/" + row, world2.Detect().Count == 0 && controller.DataWrites.Count == 0 && (!noPointers || world2.WritesTo(113) == 0));
		}
	}

	private static SmbiosInfo CrasXField(bool corsair = true)
	{
		return InfoOn("ASUSTeK COMPUTER INC.", "PRIME B760-PLUS D4", (!corsair) ? new SmbiosMemory[2]
		{
			Mod("KLEVV", "KD48GU880-32A160X", 26),
			Mod("KLEVV", "KD48GU880-32A160X", 26, "DIMM_B2")
		} : new SmbiosMemory[4]
		{
			Mod("Corsair", "CMW16GX4M2E3200C16", 26, "DIMM_A1"),
			Mod("KLEVV", "KD48GU880-32A160X", 26),
			Mod("Corsair", "CMW16GX4M2E3200C16", 26, "DIMM_B1"),
			Mod("KLEVV", "KD48GU880-32A160X", 26, "DIMM_B2")
		});
	}

	private static SimSmbusDevice AddCrasXCorsairFixture(World w, byte address)
	{
		byte[] info = Convert.FromHexString("1C1B00010000000005022C010000000000000000000000000000000004000000");
		SimSmbusDevice simSmbusDevice = w.Backend.AddDevice(address);
		int index = 0;
		simSmbusDevice.OnRead = (SmbusOp op) =>
		{
			byte b = op.Command switch
			{
				67 => (byte)27, 
				68 => (byte)4, 
				66 => CorsairDramCrc8.Compute(info), 
				64 => info[index++ % info.Length], 
				_ => (byte)0, 
			};
			return new byte[1] { b };
		};
		simSmbusDevice.OnWrite = (SmbusOp op) =>
		{
			if (op.Command == 33)
			{
				index = 0;
			}
			return true;
		};
		return simSmbusDevice;
	}

	private static void CrasXDdr4(RgbTest t)
	{
		t.Eq("cras-x/gate-exact-alone", "Ddr4/ok/Klevv", G(CrasXField(corsair: false)));
		t.Eq("cras-x/gate-field-corsair-mix", "Ddr4/ok/Klevv", G(CrasXField()));
		t.Eq("cras-x/alone-smbios-class", "klevv_ddr4", EneDramFamily.SmbiosClass(CrasXField(corsair: false)));
		t.Check("cras-x/field-module-attribution", KlevvDramModels.CrasXModuleCount(CrasXField()) == 2 && KlevvDramModels.IsCrasXPopulation(CrasXField()));
		t.Check("cras-x/normalization-exact-not-prefix", KlevvDramModels.IsCrasX(" kd48gu880-32a160x ") && !KlevvDramModels.IsCrasX("KD48GU880-32A160X-NEW") && !KlevvDramModels.IsCrasX("KD48GU880-34A170X") && !KlevvDramModels.IsCrasX("KD48GU880-32A160"));
		string[] array = new string[5] { "KLEVV", "Essencore Limited", "Unknown", "", "0000" };
		foreach (string text in array)
		{
			SmbiosInfo s = Info(Mod(text, "KD48GU880-32A160X", 26));
			t.Check("cras-x/vendor-" + ((text.Length == 0) ? "empty" : text.Replace(' ', '-')), KlevvDramModels.IsCrasXPopulation(s) && G(s) == "Ddr4/ok/Klevv");
		}
		(string, SmbiosInfo)[] array2 = new (string, SmbiosInfo)[20]
		{
			("different-cras-x-sku", Info(Mod("KLEVV", "KD48GU880-34A170X", 26))),
			("prefix-lookalike", Info(Mod("KLEVV", "KD48GU880-32A160X-NEW", 26))),
			("truncated-sku", Info(Mod("Unknown", "KD48GU880-32A160", 26))),
			("known-vendor-conflict", Info(Mod("Kingston", "KD48GU880-32A160X", 26))),
			("gskill-vendor-conflict", Info(Mod("G.Skill", "KD48GU880-32A160X", 26))),
			("teamgroup-vendor-conflict", Info(Mod("TeamGroup", "KD48GU880-32A160X", 26))),
			("generation-conflict", Info(Mod("KLEVV", "KD48GU880-32A160X", 34))),
			("unknown-generation", Info(Mod("KLEVV", "KD48GU880-32A160X", 0))),
			("sodimm", Info(new SmbiosMemory("A2", "KLEVV", "KD48GU880-32A160X", 26, 13))),
			("unknown-form", Info(new SmbiosMemory("A2", "KLEVV", "KD48GU880-32A160X", 26))),
			("unknown-corsair-sku", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Corsair", "CM-FUTURE-RGB", 26))),
			("corsair-non-rgb", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Corsair", "CMK16GX4M2B3200C16", 26))),
			("corsair-generation-conflict", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Corsair", "CMH32GX5M2B6000C30", 26))),
			("corsair-vendor-conflict", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Kingston", "CMW16GX4M2E3200C16", 26))),
			("corsair-unknown-form", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), new SmbiosMemory("B2", "Corsair", "CMW16GX4M2E3200C16", 26))),
			("patriot-vendor", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Patriot", "PVS416G320C6K", 26))),
			("patriot-part", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Unknown", "PVS416G320C6K", 26))),
			("mixed-ddr5", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("KLEVV", "KD5AGU880-60A300G", 34))),
			("other-ene-brand", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("G.Skill", "F4-3600C16-8GTZR", 26))),
			("more-than-four-modules", Info((from num4 in Enumerable.Range(0, 5)
				select Mod("KLEVV", "KD48GU880-32A160X", 26, "D" + num4)).ToArray()))
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, SmbiosInfo) tuple = array2[i];
			string item = tuple.Item1;
			SmbiosInfo item2 = tuple.Item2;
			World world = new World(item2, SmbusDimmGen.Ddr4);
			Ene ene = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			t.Check("cras-x/reject-" + item + "-zero-io", !KlevvDramModels.IsCrasXPopulation(item2) && world.Detect().Count == 0 && world.Backend.CallCount == 0 && ene.DataWrites.Count == 0);
		}
		bool[] array3 = new bool[2] { false, true };
		foreach (bool b in array3)
		{
			string text2 = (b ? "mixed" : "alone");
			World world2 = new World(CrasXField(b));
			Ene a = world2.Add(113, new Ene("DIMM_LED-0102", 5, 0, 5));
			Ene b2 = world2.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			Ene ene2 = world2.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			List<EneDramDevice> list = world2.Detect().OfType<EneDramDevice>().ToList();
			RgbTest rgbTest = t;
			string row = "cras-x/" + text2 + "-both-firmware-variants";
			int ok;
			if (list.Count == 2 && string.Join(",", list.Select((EneDramDevice d) => d.Id)) == "ram:e71,ram:e73")
			{
				EneDramDevice eneDramDevice = list[0];
				if (eneDramDevice != null && eneDramDevice.LedCount == 5 && eneDramDevice.Name == "KLEVV")
				{
					eneDramDevice = list[1];
					ok = ((eneDramDevice != null && eneDramDevice.LedCount == 8 && eneDramDevice.Name == "KLEVV") ? 1 : 0);
					goto IL_0906;
				}
			}
			ok = 0;
			goto IL_0906;
			IL_0906:
			rgbTest.Check(row, (byte)ok != 0);
			t.Check("cras-x/" + text2 + "-detect-no-data-writes", a.DataWrites.Count == 0 && b2.DataWrites.Count == 0);
			(byte Addr, SmbusOp Op)[] identityOps = world2.Backend.Log.ToArray();
			t.Check("cras-x/" + text2 + "-pointer-read-pairs-adjacent", (from x in identityOps.Select(((byte Addr, SmbusOp Op) op, int item3) => (op: op, i: item3))
				where x.op.Op.Write
				select x).All((((byte Addr, SmbusOp Op) op, int i) x) => x.i + 1 < identityOps.Length && identityOps[x.i + 1].Addr == x.op.Addr && EneDram.IsDataRead(in identityOps[x.i + 1].Op)));
			t.Check("cras-x/" + text2 + "-default77-signature-only", world2.Backend.Log.Any(((byte Addr, SmbusOp Op) l) => l.Addr == 119) && world2.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Addr == 119).All(((byte Addr, SmbusOp Op) l) => !l.Op.Write && EneDram.IsSignatureRead(in l.Op)) && ene2.DataWrites.Count == 0 && world2.WritesTo(119) == 0);
			foreach (EneDramDevice item4 in list)
			{
				item4.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(18, 52, 86), item4.LedCount).ToArray()));
			}
			t.Check("cras-x/" + text2 + "-variant-colour-base-and-rbg", Enumerable.Range(0, 5).All((int k3) => a.Colour(k3, 32768) == "125634") && Enumerable.Range(0, 8).All((int k3) => b2.Colour(k3, 33024) == "125634"));
			t.Check("cras-x/" + text2 + "-only-established-colour-registers", a.DataWrites.Concat(b2.DataWrites).All(((int Reg, byte[] Data) x) =>
			{
				int item3 = x.Reg;
				bool flag = ((item3 == 32800 || item3 == 32928) ? true : false);
				return flag || (x.Reg >= 32768 && x.Reg < 32783) || (x.Reg >= 33024 && x.Reg < 33048);
			}));
		}
		World world3 = new World(CrasXField());
		SimSmbusDevice simSmbusDevice = AddCrasXCorsairFixture(world3, 88);
		SimSmbusDevice simSmbusDevice2 = AddCrasXCorsairFixture(world3, 90);
		Ene k1 = world3.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene k2 = world3.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		List<CorsairDramDevice> list2 = new CorsairDramFamily().Detect(world3.Bus, world3.Facts, world3.Ctx).OfType<CorsairDramDevice>().ToList();
		int count = world3.Backend.Log.Count;
		List<EneDramDevice> list3 = world3.Detect().OfType<EneDramDevice>().ToList();
		t.Check("cras-x/shared-bus-four-controllers-bind", list2.Count == 2 && list3.Count == 2 && list2.All((CorsairDramDevice d) => d.LedCount == 10) && list3.All((EneDramDevice d) => d.LedCount == 8));
		t.Check("cras-x/shared-bus-detection-windows-disjoint", world3.Backend.Log.Take(count).All(((byte Addr, SmbusOp Op) l) =>
		{
			var (b3, _) = l;
			return b3 >= 88 && b3 <= 95;
		}) && world3.Backend.Log.Skip(count).All(((byte Addr, SmbusOp Op) l) =>
		{
			switch (l.Addr)
			{
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
				return true;
			default:
				return false;
			}
		}));
		int num = k1.DataWrites.Count + k2.DataWrites.Count;
		foreach (CorsairDramDevice item5 in list2)
		{
			item5.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(17, 34, 51), item5.LedCount).ToArray()));
		}
		t.Check("cras-x/shared-bus-corsair-colours-only-corsair", simSmbusDevice.Writes.Any(((byte Cmd, SmbusProtocol Protocol, byte[] Data) x) => x.Cmd == 49) && simSmbusDevice2.Writes.Any(((byte Cmd, SmbusProtocol Protocol, byte[] Data) x) => x.Cmd == 49) && k1.DataWrites.Count + k2.DataWrites.Count == num);
		int num2 = simSmbusDevice.Writes.Count + simSmbusDevice2.Writes.Count;
		foreach (EneDramDevice item6 in list3)
		{
			item6.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(68, 85, 102), item6.LedCount).ToArray()));
		}
		t.Check("cras-x/shared-bus-klevv-colours-only-klevv", Enumerable.Range(0, 8).All((int k3) => k1.Colour(k3, 33024) == "446655" && k2.Colour(k3, 33024) == "446655") && simSmbusDevice.Writes.Count + simSmbusDevice2.Writes.Count == num2);
		t.Check("cras-x/shared-bus-never-spd-or-remap", world3.Backend.DeniedCount == 0 && world3.Backend.Log.All(((byte Addr, SmbusOp Op) l) =>
		{
			switch (l.Addr)
			{
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
				return true;
			default:
				return false;
			}
		}) && world3.WritesTo(119) == 0 && k1.DataWrites.Concat(k2.DataWrites).All(((int Reg, byte[] Data) x) =>
		{
			int item3 = x.Reg;
			bool flag = (uint)(item3 - 33016) <= 1u;
			return !flag;
		}));
		World world4 = new World(CrasXField(), SmbusDimmGen.Ddr5);
		world4.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		t.Check("cras-x/bus-generation-conflict-zero-io", world4.Detect().Count == 0 && world4.Backend.CallCount == 0);
		World world5 = new World(CrasXField(corsair: false));
		Ene ene3 = world5.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			SigOffset = 1
		});
		t.Check("cras-x/signature-mismatch-no-pointer-writes", world5.Detect().Count == 0 && world5.WritesTo(113) == 0 && ene3.DataWrites.Count == 0);
		RejectedEvidence("unknown-firmware", new Ene("CRASX_TEST_FW", 8, 0, 5));
		RejectedEvidence("rejected-config", new Ene("AUDA0-E6K5-0101", 255, 0, 5));
		World world6 = new World(CrasXField(corsair: false));
		Ene ene4 = world6.Add(112, new Ene("CRASX_TEST_A", 8, 0, 5));
		Ene ene5 = world6.Add(113, new Ene("CRASX_TEST_B", 8, 0, 5));
		Ene ene6 = world6.Add(114, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world6.Detect();
		t.Check("cras-x/identity-capture-count-bounded-by-exact-module-count", world6.WritesTo(112) > 0 && world6.WritesTo(113) > 0 && world6.WritesTo(114) == 0 && ene4.DataWrites.Concat(ene5.DataWrites).Concat(ene6.DataWrites).Count() == 0);
		World budget = new World(CrasXField(corsair: false));
		budget.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		budget.Backend.OnXfer = (int num4) =>
		{
			if (num4 == 1)
			{
				budget.Clock.Advance(15000L);
			}
		};
		t.Check("cras-x/budget-exhaustion-before-identity-no-writes", budget.Detect().Count == 0 && budget.Backend.Log.All(((byte Addr, SmbusOp Op) l) => !l.Op.Write) && budget.Family.LastAbort != null);
		int callCount = budget.Backend.CallCount;
		budget.Detect();
		t.Eq("cras-x/cumulative-budget-rescan-zero-io", callCount, budget.Backend.CallCount);
		World slow = new World(CrasXField(corsair: false));
		Ene ene7 = slow.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		slow.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = slow.Backend.Log;
			if (log[log.Count - 1].Op.Command == 129)
			{
				slow.Clock.Advance(101L);
			}
		};
		t.Check("cras-x/slow-pair-stops-after-one-completed-read", slow.Detect().Count == 0 && ene7.DataWrites.Count == 0 && Enumerable.Count(slow.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113 && l.Op.Write) == 1 && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("field=name") && l.Contains("bytes_first=1 bytes_second=0") && l.Contains("reads_requested=1 reads_completed=1") && l.Contains("result=slow")));
		t.Check("cras-x/slow-pair-retains-timing-and-last-register", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("field=summary result=slow") && l.Contains("pair_ms_max=101") && l.Contains("last_pair_reg=1000 last_pair_tx=Ok") && l.Contains("data_writes=0 promoted=false")) && !slow.Bus.HasPermit(113));
		int expected = Enumerable.Count(slow.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113);
		slow.Detect();
		t.Eq("cras-x/slow-identity-latched-no-retry-io", expected, Enumerable.Count(slow.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113));
		World world7 = new World(CrasXField(corsair: false));
		Ene resumeA = world7.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene resumeB = world7.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		List<EneDramDevice> list4 = world7.Detect().OfType<EneDramDevice>().ToList();
		int count2 = world7.Backend.Log.Count;
		world7.Family.BeginBusSession();
		GuardedSmbus reopenedBus = new GuardedSmbus(world7.Backend, world7.Mutex, world7.Hold, world7.Clock, world7.Backend.Gen);
		List<EneDramDevice> list5 = world7.Family.Detect(reopenedBus, world7.Facts, world7.Ctx).OfType<EneDramDevice>().ToList();
		t.Check("cras-x/healthy-devices-rebind-on-fresh-bus", list4.Count == 2 && list5.Count == 2 && list5.All((EneDramDevice d) => reopenedBus.HasPermit(d.Address)) && list4[0] != list5[0]);
		t.Check("cras-x/rebind-revalidates-current-controller-identity", world7.Backend.Log.Skip(count2).Count(((byte Addr, SmbusOp Op) l) =>
		{
			if (l.Op.Write)
			{
				int num4 = EneDram.PointerOf(in l.Op);
				if (num4 >= 4096)
				{
					return num4 < 4112;
				}
				return false;
			}
			return false;
		}) == 64 && resumeA.DataWrites.Count == 0 && resumeB.DataWrites.Count == 0);
		foreach (EneDramDevice item7 in list5)
		{
			item7.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(33, 67, 101), item7.LedCount).ToArray()));
		}
		t.Check("cras-x/rebound-devices-receive-colour", Enumerable.Range(0, 8).All((int k3) => resumeA.Colour(k3, 33024) == "216543" && resumeB.Colour(k3, 33024) == "216543"));
		World world8 = new World(Info(Mod("KLEVV", "KD48GU880-32A160X", 26)));
		Ene ene8 = world8.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		int count3 = world8.Detect().Count;
		Array.Clear(ene8.Mem, 4096, 16);
		Encoding.ASCII.GetBytes("CRASX_CHANGED").CopyTo(ene8.Mem, 4096);
		world8.Family.BeginBusSession();
		GuardedSmbus guardedSmbus = new GuardedSmbus(world8.Backend, world8.Mutex, world8.Hold, world8.Clock, world8.Backend.Gen);
		RgbSelftestRunner.Capture.Clear();
		t.Check("cras-x/rebind-unknown-current-firmware-refused", count3 == 1 && world8.Family.Detect(guardedSmbus, world8.Facts, world8.Ctx).Count == 0 && ene8.DataWrites.Count == 0 && !guardedSmbus.HasPermit(113) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("field=summary result=firmware_not_accepted")));
		World held = new World(CrasXField(corsair: false));
		Ene heldA = held.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene heldB = held.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		held.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = held.Backend.Log;
			if (log[log.Count - 1].Op.Command == 129)
			{
				held.Hold.SetPolicy(RgbPolicy.HoldNoLease);
			}
		};
		t.Check("cras-x/lease-lost-mid-capture-defers-without-writes", held.Detect().Count == 0 && heldA.DataWrites.Count + heldB.DataWrites.Count == 0 && !held.Bus.HasPermit(113) && (held.Family.LastAbort?.Contains("held", StringComparison.Ordinal) ?? false));
		held.Backend.OnXfer = null;
		held.Hold.SetPolicy(RgbPolicy.Animate);
		List<EneDramDevice> list6 = held.Detect().OfType<EneDramDevice>().ToList();
		t.Check("cras-x/lease-restored-retries-transient-capture", list6.Count == 2 && heldA.DataWrites.Count + heldB.DataWrites.Count == 0);
		foreach (EneDramDevice item8 in list6)
		{
			item8.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(52, 86, 120), item8.LedCount).ToArray()));
		}
		t.Check("cras-x/lease-restored-devices-receive-colour", Enumerable.Range(0, 8).All((int k3) => heldA.Colour(k3, 33024) == "347856" && heldB.Colour(k3, 33024) == "347856"));
		World heldSecond = new World(CrasXField(corsair: false));
		Ene firstReady = heldSecond.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene secondReady = heldSecond.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		heldSecond.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = heldSecond.Backend.Log;
			(byte, SmbusOp) tuple2 = log[log.Count - 1];
			if (tuple2.Item1 == 115 && tuple2.Item2.Command == 129)
			{
				heldSecond.Hold.SetPolicy(RgbPolicy.HoldNoLease);
			}
		};
		List<EneDramDevice> list7 = heldSecond.Detect().OfType<EneDramDevice>().ToList();
		RgbTest rgbTest2 = t;
		int ok2;
		if (list7.Count == 1 && list7[0].Address == 113 && heldSecond.Bus.HasPermit(113) && !heldSecond.Bus.HasPermit(115))
		{
			string? lastAbort = heldSecond.Family.LastAbort;
			if (lastAbort != null && lastAbort.Contains("held", StringComparison.Ordinal))
			{
				ok2 = ((firstReady.DataWrites.Count + secondReady.DataWrites.Count == 0) ? 1 : 0);
				goto IL_1b54;
			}
		}
		ok2 = 0;
		goto IL_1b54;
		IL_1b54:
		rgbTest2.Check("cras-x/second-capture-held-retains-first-valid-device", (byte)ok2 != 0);
		int num3 = Enumerable.Count(heldSecond.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113);
		heldSecond.Backend.OnXfer = null;
		heldSecond.Hold.SetPolicy(RgbPolicy.Animate);
		List<EneDramDevice> list8 = heldSecond.Detect().OfType<EneDramDevice>().ToList();
		t.Check("cras-x/second-capture-resume-no-duplicate-first-device", list8.Count == 1 && list8[0].Address == 115 && Enumerable.Count(heldSecond.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113) == num3 && heldSecond.Family.LastAbort == null);
		foreach (EneDramDevice item9 in list7.Concat(list8))
		{
			item9.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(69, 103, 137), item9.LedCount).ToArray()));
		}
		t.Check("cras-x/second-capture-resume-both-devices-receive-colour", Enumerable.Range(0, 8).All((int k3) => firstReady.Colour(k3, 33024) == "458967" && secondReady.Colour(k3, 33024) == "458967"));
		static string G(SmbiosInfo smbios)
		{
			string reason;
			EneBrand brand;
			return EneDramFamily.Gate(smbios, out reason, out brand).ToString() + "/" + reason + "/" + brand;
		}
		void RejectedEvidence(string text3, Ene e)
		{
			for (int j = 35; j < 64; j++)
			{
				e.Mem[7168 + j] = (byte)(128 + j);
			}
			string expected2 = Convert.ToHexString(e.Mem.AsSpan(7168, 64));
			World world9 = new World(CrasXField(corsair: false));
			world9.Add(113, e);
			t.Check("cras-x/" + text3 + "-not-driven", world9.Detect().Count == 0 && e.DataWrites.Count == 0);
			t.Check("cras-x/" + text3 + "-raw-64-byte-config-retained", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(expected2, StringComparison.Ordinal)));
			t.Check("cras-x/" + text3 + "-explicit-rejection-and-io-counts", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("field=summary result=" + ((text3 == "unknown-firmware") ? "firmware_not_accepted" : "config_not_sane"), StringComparison.Ordinal) && l.Contains("pair_ms_max=") && l.Contains("last_pair_reg=") && l.Contains("remap=false data_writes=0 promoted=false")));
			List<int> pointerList = new List<int>();
			foreach ((byte Addr, SmbusOp Op) l in world9.Backend.Log)
			{
				if (l.Addr == 113 && l.Op.Write)
				{
					pointerList.Add(EneDram.PointerOf(in l.Op));
				}
			}
			int[] source = pointerList.ToArray();
			t.Check("cras-x/" + text3 + "-double-name-and-config-capture", source.Count((int p) => p >= 4096 && p < 4112) == 32 && source.Count((int p) => p >= 7168 && p < 7232) == 128);
			t.Check("cras-x/" + text3 + "-identity-only-no-state-or-data-write", source.All((int p) => EneDram.InDiagnosticReadSet(p)) && world9.DataWritesTo(113) == 0);
			int num4 = Enumerable.Count(world9.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113);
			int count4 = RgbSelftestRunner.Capture.Lines.Count;
			world9.Detect();
			t.Check("cras-x/" + text3 + "-repeated-scan-no-identity-io-or-log", Enumerable.Count(world9.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113) == num4 && RgbSelftestRunner.Capture.Lines.Count == count4);
			world9.Family.BeginBusSession();
			GuardedSmbus guardedSmbus2 = new GuardedSmbus(world9.Backend, world9.Mutex, world9.Hold, world9.Clock, world9.Backend.Gen);
			world9.Family.Detect(guardedSmbus2, world9.Facts, world9.Ctx);
			t.Check("cras-x/" + text3 + "-terminal-rejection-survives-new-bus", Enumerable.Count(world9.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 113) == num4 && e.DataWrites.Count == 0 && !guardedSmbus2.HasPermit(113));
		}
	}

	private static SmbiosInfo CrasXSingleton()
	{
		return InfoOn("ASUSTeK COMPUTER INC.", "PRIME B760-PLUS D4", Mod("KLEVV", "KD48GU880-32A160X", 26));
	}

	private static void CrasXSingletonDefault(RgbTest t)
	{
		(string, string, int, ushort)[] array = new (string, string, int, ushort)[2]
		{
			("gen1", "DIMM_LED-0102", 5, 32768),
			("gen2", "AUDA0-E6K5-0101", 8, 33024)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, int, ushort) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			int leds = tuple.Item3;
			ushort colourBase = tuple.Item4;
			World world = new World(CrasXSingleton());
			Ene e = world.Add(119, new Ene(item2, leds, 0, 5));
			EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().SingleOrDefault();
			t.Check("cras-x-singleton/" + item + "-owned-default-address", eneDramDevice != null && eneDramDevice.Address == 119 && eneDramDevice.Id == "ram:e77" && eneDramDevice.Name == "KLEVV" && eneDramDevice.ZoneIndex == 0 && eneDramDevice.LedCount == leds && world.Bus.HasPermit(119));
			t.Check("cras-x-singleton/" + item + "-logical-zone-not-inferred-physical-slot", eneDramDevice?.FieldLine.Contains("scope=exact_singleton_default77 physical_slot=unknown remap=false", StringComparison.Ordinal) ?? false);
			t.Check("cras-x-singleton/" + item + "-full-scan-before-identity", (from a in (from l in world.Backend.Log.TakeWhile(((byte Addr, SmbusOp Op) l) => !l.Op.Write)
					where !l.Op.Write && l.Op.Command == 160
					select l.Addr).Distinct()
				orderby a
				select a).SequenceEqual(from a in Enumerable.Range(57, 5).Concat(Enumerable.Range(112, 8))
				select (byte)a into a
				orderby a
				select a));
			t.Check("cras-x-singleton/" + item + "-detection-no-data-or-remap-writes", e.DataWrites.Count == 0 && world.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) =>
			{
				if (l.Op.Command == 0)
				{
					if (!EneDram.InDiagnosticReadSet(EneDram.PointerOf(in l.Op)))
					{
						int num = EneDram.PointerOf(in l.Op);
						if (num >= 32800)
						{
							return num <= 32803;
						}
						return false;
					}
					return true;
				}
				return false;
			}));
			eneDramDevice?.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(18, 52, 86), leds).ToArray()));
			t.Check("cras-x-singleton/" + item + "-colour-only-owned77-existing-protocol", Enumerable.Range(0, leds).All((int k) => e.Colour(k, colourBase) == "125634") && world.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) => l.Addr == 119) && e.DataWrites.All(((int Reg, byte[] Data) x) =>
			{
				var (num, _) = x;
				return ((num == 32800 || num == 32928) ? true : false) || (x.Reg >= colourBase && x.Reg < colourBase + 3 * leds);
			}) && e.DataWrites.All(((int Reg, byte[] Data) x) =>
			{
				var (num, _) = x;
				return (uint)(num - 33016) > 1u && (x.Reg != 32928 || !((IEnumerable<byte>)x.Data).Contains((byte)170));
			}));
			int callCount = world.Backend.CallCount;
			eneDramDevice?.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(18, 52, 86), leds).ToArray()));
			t.Eq("cras-x-singleton/" + item + "-same-frame-zero-additional-io", callCount, world.Backend.CallCount);
		}
		RejectIdentity("unknown-firmware", new Ene("CRASX_NEW_FW", 8, 0, 5));
		RejectIdentity("invalid-config", new Ene("AUDA0-E6K5-0101", 255, 0, 5));
		(string, SmbiosInfo)[] array2 = new (string, SmbiosInfo)[9]
		{
			("two-crasx-dimms", CrasXField(corsair: false)),
			("crasx-plus-corsair", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Corsair", "CMW16GX4M2E3200C16", 26))),
			("crasx-plus-unknown-module", Info(Mod("KLEVV", "KD48GU880-32A160X", 26), Mod("Unknown", "Unlisted", 26))),
			("wrong-part", Info(Mod("KLEVV", "KD48GU880-34A170X", 26))),
			("contradictory-vendor", Info(Mod("G.Skill", "KD48GU880-32A160X", 26))),
			("unknown-generation", Info(Mod("KLEVV", "KD48GU880-32A160X", 0))),
			("wrong-ddr5-generation", Info(Mod("KLEVV", "KD48GU880-32A160X", 34))),
			("sodimm", Info(new SmbiosMemory("A2", "KLEVV", "KD48GU880-32A160X", 26, 13))),
			("missing-form", Info(new SmbiosMemory("A2", "KLEVV", "KD48GU880-32A160X", 26)))
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, SmbiosInfo) tuple2 = array2[i];
			string item3 = tuple2.Item1;
			World world2 = new World(tuple2.Item2, SmbusDimmGen.Ddr4);
			Ene ene = world2.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			t.Check("cras-x-singleton/" + item3 + "-default-zero-pointers", world2.Detect().OfType<EneDramDevice>().All((EneDramDevice d) => d.Address != 119) && world2.WritesTo(119) == 0 && ene.DataWrites.Count == 0);
		}
		World world3 = new World(CrasXField(corsair: false));
		Ene ene2 = world3.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene ene3 = world3.Add(119, new Ene("AUDA0-E6K5-0101", 8, 1, 5));
		t.Check("cras-x-singleton/identical-shared77-signature-does-not-authorize-remap", world3.Detect().Count == 0 && world3.WritesTo(119) == 0 && ene2.DataWrites.Count == 0 && ene3.DataWrites.Count == 0 && world3.At(119).Count == 2 && !world3.Bus.HasPermit(119) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("reason=shared_dimm_population") && l.Contains("identity_required=exclusive_controller_address slot_protocol=unverified")));
		World world4 = new World(CrasXSingleton());
		world4.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			SigOffset = 1
		});
		t.Check("cras-x-singleton/bad-default-signature-zero-pointers", world4.Detect().Count == 0 && world4.WritesTo(119) == 0);
		World world5 = new World(CrasXSingleton());
		Ene ene4 = world5.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world5.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		t.Check("cras-x-singleton/additional-ene-hit-default-deferred", world5.Detect().OfType<EneDramDevice>().All((EneDramDevice d) => d.Address != 119) && world5.WritesTo(119) == 0 && ene4.DataWrites.Count == 0);
		World world6 = new World(CrasXSingleton());
		world6.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world6.Backend.FailAt[1] = TxResult.BusError;
		t.Check("cras-x-singleton/scan-io-anomaly-default-zero-pointers", world6.Detect().OfType<EneDramDevice>().All((EneDramDevice d) => d.Address != 119) && world6.WritesTo(119) == 0);
		World world7 = new World(InfoOn("Gigabyte Technology Co., Ltd.", "Z390 AORUS", Mod("KLEVV", "KD48GU880-32A160X", 26)));
		world7.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		t.Check("cras-x-singleton/excluded-scan-address-default-zero-pointers", world7.Detect().Count == 0 && world7.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Addr != 116) && world7.WritesTo(119) == 0);
		World world8 = new World(CrasXSingleton());
		Ene ene5 = world8.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world8.Add(113, new Ene("CRASX_NEW_FW", 8, 0, 5));
		world8.Detect();
		world8.Backend.Devices.Remove(113);
		world8.Detect();
		t.Check("cras-x-singleton/latched-other-controller-does-not-prove-singleton", world8.WritesTo(119) == 0 && ene5.DataWrites.Count == 0);
		World world9 = new World(Info(Mod("Unknown", "KD48GU880-32A160X", 26)));
		world9.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		RgbTest rgbTest = t;
		EneDramDevice eneDramDevice2 = world9.Detect().OfType<EneDramDevice>().SingleOrDefault();
		rgbTest.Check("cras-x-singleton/exact-part-accepted-vendor-fallback", eneDramDevice2 != null && eneDramDevice2.Address == 119 && eneDramDevice2.ZoneIndex == 0);
		World interrupted = new World(CrasXSingleton());
		Ene ene6 = interrupted.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		interrupted.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = interrupted.Backend.Log;
			if (log[log.Count - 1].Addr == 57)
			{
				interrupted.Hold.SetPolicy(RgbPolicy.HoldNoLease);
			}
		};
		t.Check("cras-x-singleton/incomplete-scan-default-zero-pointers", interrupted.Detect().Count == 0 && interrupted.WritesTo(119) == 0 && ene6.DataWrites.Count == 0);
		interrupted.Backend.OnXfer = null;
		interrupted.Hold.SetPolicy(RgbPolicy.Animate);
		RgbTest rgbTest2 = t;
		eneDramDevice2 = interrupted.Detect().OfType<EneDramDevice>().SingleOrDefault();
		rgbTest2.Check("cras-x-singleton/complete-resumed-scan-can-own-default", eneDramDevice2 != null && eneDramDevice2.Address == 119 && eneDramDevice2.ZoneIndex == 0 && ene6.DataWrites.Count == 0);
		World held = new World(CrasXSingleton());
		Ene heldDefault = held.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		held.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = held.Backend.Log;
			if (log[log.Count - 1].Op.Command == 129)
			{
				held.Hold.SetPolicy(RgbPolicy.HoldNoLease);
			}
		};
		t.Check("cras-x-singleton/held-capture-defers-without-data-writes", held.Detect().Count == 0 && heldDefault.DataWrites.Count == 0 && !held.Bus.HasPermit(119) && (held.Family.LastAbort?.Contains("held", StringComparison.Ordinal) ?? false));
		held.Backend.OnXfer = null;
		held.Hold.SetPolicy(RgbPolicy.Animate);
		EneDramDevice eneDramDevice3 = held.Detect().OfType<EneDramDevice>().SingleOrDefault();
		t.Check("cras-x-singleton/lease-restored-revalidates-default", eneDramDevice3 != null && eneDramDevice3.Address == 119 && eneDramDevice3.ZoneIndex == 0 && heldDefault.DataWrites.Count == 0);
		eneDramDevice3?.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(33, 67, 101), 8).ToArray()));
		t.Check("cras-x-singleton/resumed-default-receives-colour", Enumerable.Range(0, 8).All((int k) => heldDefault.Colour(k, 33024) == "216543"));
		World world10 = new World(CrasXSingleton());
		Ene ene7 = world10.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice4 = world10.Detect().OfType<EneDramDevice>().SingleOrDefault();
		world10.Family.BeginBusSession();
		GuardedSmbus guardedSmbus = new GuardedSmbus(world10.Backend, world10.Mutex, world10.Hold, world10.Clock, world10.Backend.Gen);
		int count = world10.Backend.Log.Count;
		EneDramDevice eneDramDevice5 = world10.Family.Detect(guardedSmbus, world10.Facts, world10.Ctx).OfType<EneDramDevice>().SingleOrDefault();
		t.Check("cras-x-singleton/fresh-bus-revalidates-and-rebinds-default", eneDramDevice4 != null && eneDramDevice5 != null && eneDramDevice5.Address == 119 && eneDramDevice5.ZoneIndex == 0 && eneDramDevice4 != eneDramDevice5 && guardedSmbus.HasPermit(119) && world10.Backend.Log.Skip(count).Count(((byte Addr, SmbusOp Op) l) =>
		{
			if (l.Op.Write)
			{
				int num = EneDram.PointerOf(in l.Op);
				if (num >= 4096)
				{
					return num < 4112;
				}
				return false;
			}
			return false;
		}) == 32 && ene7.DataWrites.Count == 0);
		Array.Clear(ene7.Mem, 4096, 16);
		Encoding.ASCII.GetBytes("CRASX_CHANGED").CopyTo(ene7.Mem, 4096);
		world10.Family.BeginBusSession();
		GuardedSmbus guardedSmbus2 = new GuardedSmbus(world10.Backend, world10.Mutex, world10.Hold, world10.Clock, world10.Backend.Gen);
		t.Check("cras-x-singleton/fresh-bus-changed-firmware-refused", world10.Family.Detect(guardedSmbus2, world10.Facts, world10.Ctx).Count == 0 && !guardedSmbus2.HasPermit(119) && ene7.DataWrites.Count == 0 && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("addr=77 field=summary result=firmware_not_accepted")));
		World world11 = new World(Info(Mod("KLEVV", "KD5AGU880-60A300G", 34)));
		Ene ene8 = world11.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		t.Check("cras-x-singleton/ddr5-default-remains-zero-writes", world11.Detect().Count == 0 && world11.WritesTo(119) == 0 && ene8.DataWrites.Count == 0);
		void RejectIdentity(string row, Ene ene9)
		{
			for (int j = 35; j < 64; j++)
			{
				ene9.Mem[7168 + j] = (byte)(64 + j);
			}
			string raw = Convert.ToHexString(ene9.Mem.AsSpan(7168, 64));
			World world12 = new World(CrasXSingleton());
			world12.Add(119, ene9);
			t.Check("cras-x-singleton/" + row + "-not-promoted-no-data-writes", world12.Detect().Count == 0 && ene9.DataWrites.Count == 0 && !world12.Bus.HasPermit(119));
			t.Check("cras-x-singleton/" + row + "-full-double-raw-config-evidence", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("addr=77 field=config") && l.Contains("bytes_first=64 bytes_second=64") && l.Contains("first=" + raw) && l.Contains("second=" + raw)));
			t.Check("cras-x-singleton/" + row + "-identity-pointers-only", world12.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Op.Write).All(((byte Addr, SmbusOp Op) l) => l.Addr == 119 && l.Op.Command == 0 && EneDram.InDiagnosticReadSet(EneDram.PointerOf(in l.Op))));
		}
	}

	private static void IdentityDdr4(RgbTest t)
	{
		World world = new World(GskillDdr4());
		Ene ene = world.Add(112, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		IReadOnlyList<IRgbDevice> readOnlyList = world.Detect();
		EneDramDevice eneDramDevice = readOnlyList.OfType<EneDramDevice>().SingleOrDefault();
		t.Check("v1/bound-at-70", readOnlyList.Count == 1 && eneDramDevice != null && eneDramDevice.Address == 112 && eneDramDevice.LedCount == 8 && eneDramDevice.Id == "ram:e70" && eneDramDevice.Name == "G.Skill" && eneDramDevice.ZoneIndex == 0, string.Join(",", readOnlyList.Select((IRgbDevice x) => x.Id)));
		t.Check("v1/no-data-write-before-bind", ene.DataWrites.Count == 0 && world.DataWritesTo(112) == 0);
		t.Check("v1/only-candidate-addresses", world.OnlyAddresses((byte a) =>
		{
			switch (a)
			{
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 112:
			case 113:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
				return true;
			default:
				return false;
			}
		}));
		t.Eq("v1/no-remap-writes-without-77", 0, world.WritesTo(119));
		t.Check("v1/field-line", eneDramDevice?.FieldLine.Contains("name=AUDA0-E6K5-0101 leds=8 base=0x8100", StringComparison.Ordinal) ?? false, eneDramDevice?.FieldLine ?? "");
		int num = Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 112);
		IReadOnlyList<IRgbDevice> readOnlyList2 = world.Detect();
		t.Check("v1/rescan-bound-zero-traffic", readOnlyList2.Count == 0 && Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 112) == num);
	}

	private static void Delta0103(RgbTest t)
	{
		SmbiosInfo smbiosInfo = Info(Mod("Team Group Inc.", "TF3D48G3200HC16C", 26));
		World world = new World(smbiosInfo);
		Ene model = world.Add(113, new Ene("DIMM_LED-0103", 5, 0, 5));
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().SingleOrDefault();
		int ok;
		if (eneDramDevice != null && eneDramDevice.LedCount == 5 && eneDramDevice.Name == "TeamGroup")
		{
			(ushort, int)? tuple = EneDram.Generation("DIMM_LED-0103");
			bool hasValue = tuple.HasValue;
			if (hasValue)
			{
				if (hasValue)
				{
					(ushort, int) valueOrDefault = tuple.GetValueOrDefault();
					if (valueOrDefault.Item1 != 32768 || valueOrDefault.Item2 != 5)
					{
						goto IL_0102;
					}
				}
				if (eneDramDevice.FieldLine.Contains("name=DIMM_LED-0103 leds=5 base=0x8000"))
				{
					ok = ((model.DataWrites.Count == 0) ? 1 : 0);
					goto IL_0103;
				}
			}
		}
		goto IL_0102;
		IL_0103:
		t.Check("delta0103/exact-firmware-gen1-ddr4", (byte)ok != 0);
		Rgb8[] leds = (from i in Enumerable.Range(0, 5)
			select new Rgb8((byte)(16 + i), (byte)(32 + i), (byte)(48 + i))).ToArray();
		eneDramDevice?.Apply(Frame(1L, leds));
		t.Check("delta0103/gen1-wire-order-and-volatile-registers", Enumerable.Range(0, 5).All((int k) => model.Colour(k, 32768) == (20 - k).ToString("X2") + (52 - k).ToString("X2") + (36 - k).ToString("X2")) && model.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num2, _) = x;
			if ((num2 != 32800 && num2 != 32928) || 1 == 0)
			{
				var (num3, _) = x;
				if (num3 >= 32768)
				{
					return num3 < 32783;
				}
				return false;
			}
			return true;
		}) && model.DataWrites.All(((int Reg, byte[] Data) x) => x.Reg != 32928 || !((IEnumerable<byte>)x.Data).Contains((byte)170)));
		if (eneDramDevice != null)
		{
			SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)eneDramDevice.Port;
			int callCount = world.Backend.CallCount;
			t.Check("delta0103/no-gen2-or-out-of-range-write", smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33024), SmbusOp.WriteBlockData(3, new byte[3]))) == TxResult.NotPermitted && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(32783), SmbusOp.WriteBlockData(3, new byte[3]))) == TxResult.NotPermitted && world.Backend.CallCount == callCount);
		}
		(string, SmbiosInfo, Ene)[] array = new (string, SmbiosInfo, Ene)[5]
		{
			("ddr5", Info(Mod("TEAMGROUP", "FF3D532G7200HC34A", 34)), new Ene("DIMM_LED-0103", 5, 0, 5)),
			("too-many-leds", smbiosInfo, new Ene("DIMM_LED-0103", 8, 0, 5)),
			("unknown-channel", smbiosInfo, new Ene("DIMM_LED-0103", 5, 0, 0)),
			("unknown-suffix", smbiosInfo, new Ene("DIMM_LED-0104", 5, 0, 5)),
			("bad-signature", smbiosInfo, new Ene("DIMM_LED-0103", 5, 0, 5)
			{
				SigOffset = 1
			})
		};
		for (int num = 0; num < array.Length; num++)
		{
			(string, SmbiosInfo, Ene) tuple2 = array[num];
			string item = tuple2.Item1;
			SmbiosInfo item2 = tuple2.Item2;
			Ene item3 = tuple2.Item3;
			World world2 = new World(item2);
			world2.Add(113, item3);
			t.Check("delta0103/reject-" + item + "-no-data-write", world2.Detect().Count == 0 && item3.DataWrites.Count == 0);
			if (item == "bad-signature")
			{
				t.Check("delta0103/bad-signature-no-pointer", world2.WritesTo(113) == 0);
			}
		}
		World world3 = new World(smbiosInfo);
		Ene ene = world3.Add(119, new Ene("DIMM_LED-0103", 5, 1, 5));
		EneDramDevice eneDramDevice2 = world3.Detect().OfType<EneDramDevice>().SingleOrDefault();
		t.Check("delta0103/existing-ddr4-remap-policy", eneDramDevice2 != null && eneDramDevice2.Address == 113 && eneDramDevice2.LedCount == 5 && ene.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num2, _) = x;
			return (uint)(num2 - 33016) <= 1u;
		}));
		return;
		IL_0102:
		ok = 0;
		goto IL_0103;
	}

	private static void TeamDdr5AudaZone10(RgbTest t)
	{
		byte[] raw = Convert.FromHexString("0000010A00000000000000190000000000000019000000000000000000000000000000");
		SmbiosInfo smbiosInfo = InfoOn("ASUSTeK COMPUTER INC.", "TUF GAMING B760-PLUS WIFI", Mod("Team Group Inc", "UD5-6400", 34, "Controller0-DIMM1"), Mod("Team Group Inc", "UD5-6400", 34, "Controller1-DIMM1"));
		t.Check("team-ddr5-zone10/field-remains-invalid-for-generic-parser", raw.Length == 35 && !EneDram.ConfigSane(raw, 10, out var leds));
		t.Check("team-ddr5-zone10/exact-context-resolves-ten", EneDram.TryTeamDdr5AudaZone10(smbiosInfo, "AUDA0-E6K5-0101", raw, out var leds2) && leds2 == 10);
		bool flag = true;
		for (int i = 0; i < raw.Length; i++)
		{
			byte[] array = (byte[])raw.Clone();
			array[i] ^= 1;
			flag &= !EneDram.TryTeamDdr5AudaZone10(smbiosInfo, "AUDA0-E6K5-0101", array, out leds);
		}
		t.Check("team-ddr5-zone10/every-table-byte-is-required", flag && !EneDram.TryTeamDdr5AudaZone10(smbiosInfo, "AUDA0-E6K5-0101", raw.AsSpan(0, raw.Length - 1), out leds) && !EneDram.TryTeamDdr5AudaZone10(smbiosInfo, "AUDA0-E6K5-0101", raw.Concat(new byte[1]).ToArray(), out leds));
		World w = new World(smbiosInfo);
		Ene ene = w.Add(113, Fixture());
		Ene ene2 = w.Add(115, Fixture());
		EneDramDevice[] array2 = w.Detect().OfType<EneDramDevice>().ToArray();
		t.Check("team-ddr5-zone10/two-field-controllers-register", array2.Length == 2 && array2.All((EneDramDevice d) => d != null && d.LedCount == 10 && d.Name == "TeamGroup") && string.Join(",", array2.Select((EneDramDevice d) => d.Id)) == "ram:e71,ram:e73");
		t.Check("team-ddr5-zone10/detection-no-rgb-data-writes", ene.DataWrites.Count == 0 && ene2.DataWrites.Count == 0 && w.DataWritesTo(113) == 0 && w.DataWritesTo(115) == 0);
		t.Check("team-ddr5-zone10/full-double-config-capture", new byte[2] { 113, 115 }.All((byte addr) => Enumerable.Count(w.Backend.Log, ((byte Addr, SmbusOp Op) l) =>
		{
			if (l.Addr == addr)
			{
				int num = EneDram.PointerOf(in l.Op);
				if (num >= 7168)
				{
					return num < 7203;
				}
				return false;
			}
			return false;
		}) == 70));
		t.Check("team-ddr5-zone10/explicit-compatibility-evidence", array2.All((EneDramDevice d) => d.FieldLine.Contains("compatibility=team_ddr5_auda_zone10_exact")) && Enumerable.Count(RgbSelftestRunner.Capture.Lines, (string l) => l.Contains("ene compatibility device=ram:e", StringComparison.Ordinal) && l.Contains("raw_total=1 zone_leds=10 resolved_leds=10", StringComparison.Ordinal) && l.Contains("colour_bounds=8100-811D remap=false save=false physical_output=unverified", StringComparison.Ordinal)) == 2);
		Ene[] array3 = new Ene[2] { ene, ene2 };
		foreach (Ene obj in array3)
		{
			obj.Mem[33023] = 204;
			obj.Mem[33054] = 221;
			obj.Mem[57600] = 238;
		}
		Rgb8[] leds3 = (from num in Enumerable.Range(0, 10)
			select new Rgb8((byte)(16 + num), (byte)(32 + num), (byte)(48 + num))).ToArray();
		EneDramDevice[] array4 = array2;
		for (leds = 0; leds < array4.Length; leds++)
		{
			array4[leds].Apply(Frame(801L, leds3));
		}
		t.Check("team-ddr5-zone10/ten-led-v2-rbg-order", new Ene[2] { ene, ene2 }.All((Ene e) => Enumerable.Range(0, 10).All((int k) => e.Colour(k, 33024) == (25 - k).ToString("X2") + (57 - k).ToString("X2") + (41 - k).ToString("X2"))));
		t.Check("team-ddr5-zone10/frame-stays-in-thirty-byte-window", new Ene[2] { ene, ene2 }.All((Ene e) => e.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num, _) = x;
			return ((num == 32800 || num == 32928) ? true : false) || (x.Reg >= 33024 && x.Reg + x.Data.Length <= 33054);
		}) && e.Mem[33023] == 204 && e.Mem[33054] == 221 && e.Mem[57600] == 238));
		w.Clock.Advance(1000L);
		array4 = array2;
		for (leds = 0; leds < array4.Length; leds++)
		{
			array4[leds].Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 802L
			});
		}
		t.Check("team-ddr5-zone10/off-clears-all-ten-leds", new Ene[2] { ene, ene2 }.All((Ene e) => Enumerable.Range(0, 30).All((int num) => e.Mem[33024 + num] == 0)));
		int callCount = w.Backend.CallCount;
		array4 = array2;
		for (leds = 0; leds < array4.Length; leds++)
		{
			array4[leds].Reinit(RgbReinitReason.Resume);
		}
		t.Eq("team-ddr5-zone10/resume-reinit-no-io", callCount, w.Backend.CallCount);
		w.Clock.Advance(1000L);
		array4 = array2;
		for (leds = 0; leds < array4.Length; leds++)
		{
			array4[leds].Apply(Frame(803L, Enumerable.Repeat(new Rgb8(65, 82, 99), 10).ToArray()));
		}
		t.Check("team-ddr5-zone10/resume-restores-ten-led-direct", new Ene[2] { ene, ene2 }.All((Ene e) => e.Mem[32800] == 1 && Enumerable.Range(0, 10).All((int k) => e.Colour(k, 33024) == "416352")));
		t.Check("team-ddr5-zone10/config-and-other-registers-preserved", new Ene[2] { ene, ene2 }.All((Ene e) => raw.AsSpan().SequenceEqual(e.Mem.AsSpan(7168, 35)) && e.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num, _) = x;
			return (((uint)(num - 32801) > 2u && (uint)(num - 33016) > 1u) || 1 == 0) && (x.Reg != 32928 || !((IEnumerable<byte>)x.Data).Contains((byte)170));
		})) && w.OnlyAddresses((byte addr) => addr >= 112 && addr <= 119) && w.WritesTo(119) == 0);
		World world = new World(smbiosInfo);
		Ene ene3 = world.Add(113, Fixture());
		SmbusDeviceHandle smbusDeviceHandle = world.Detect().OfType<EneDramDevice>().SingleOrDefault()?.Port as SmbusDeviceHandle;
		int callCount2 = world.Backend.CallCount;
		t.Check("team-ddr5-zone10/firmware-save-still-refused", smbusDeviceHandle != null && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(32928), SmbusOp.WriteByteData(1, 170))) == TxResult.SaveRefused);
		t.Check("team-ddr5-zone10/remap-and-foreign-window-refused", smbusDeviceHandle != null && smbusDeviceHandle.Execute(EneDram.Remap(1, 113)) == TxResult.NotPermitted && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(57600), SmbusOp.WriteBlockData(3, new byte[3]))) == TxResult.NotPermitted && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(32768), SmbusOp.WriteBlockData(3, new byte[3]))) == TxResult.NotPermitted);
		t.Check("team-ddr5-zone10/eleventh-led-and-crossing-block-refused", smbusDeviceHandle != null && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33054), SmbusOp.WriteBlockData(3, new byte[3]))) == TxResult.NotPermitted && smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33051), SmbusOp.WriteBlockData(3, new byte[6]))) == TxResult.NotPermitted && world.Backend.CallCount == callCount2 && ene3.DataWrites.Count == 0);
		Reject("gskill", GskillDdr5(), Fixture());
		Reject("vcolor", OwnerVColor(), Fixture());
		Reject("mixed-ene-vendors", Info(Mod("Team Group Inc", "UD5-6400", 34), Mod("G.Skill", "F5-6000J3040G32G", 34)), Fixture());
		Reject("mixed-corsair", Info(Mod("Team Group Inc", "UD5-6400", 34), Mod("Corsair", "CMH32GX5M2B6000C30", 34)), Fixture(), null, noPointers: true);
		Reject("ddr4", Info(Mod("Team Group Inc", "UD5-6400", 26)), Fixture());
		Reject("sodimm", Info(new SmbiosMemory("DIMM_A2", "Team Group Inc", "UD5-6400", 34, 13)), Fixture());
		Reject("unknown-vendor", Info(Mod("Unknown", "UD5-6400", 34)), Fixture(), null, noPointers: true);
		Reject("unknown-firmware", smbiosInfo, Fixture("AUDA0-E6K5-01X1"));
		Reject("ddr4-firmware", smbiosInfo, Fixture("DIMM_LED-0102"));
		Reject("bad-signature", smbiosInfo, new Ene("AUDA0-E6K5-0101", 1, 0, 5)
		{
			SigOffset = 1
		}, null, noPointers: true);
		Ene ene4 = Fixture();
		Array.Copy(EneDram.Micron, 0, ene4.Mem, 4144, 6);
		Reject("micron", smbiosInfo, ene4);
		Ene ene5 = Fixture();
		ene5.Mem[7179] ^= 1;
		Reject("altered-extra-metadata", smbiosInfo, ene5);
		Ene ene6 = Fixture();
		ene6.Mem[7170] = 10;
		Reject("generic-max-count-is-not-permission", smbiosInfo, ene6);
		Reject("unstable-name", smbiosInfo, Fixture(), (World bad, Ene e) =>
		{
			int starts = 0;
			bad.Backend.Devices[113].OnRead = (SmbusOp op) => new byte[1] { (byte)((op.Command != 129 || e.Ptr != 4096) ? e.ReadCmd(op.Command) : ((++starts % 2 == 0) ? 85 : 65)) };
		});
		Reject("unstable-config", smbiosInfo, Fixture(), (World bad, Ene e) =>
		{
			int starts = 0;
			bad.Backend.Devices[113].OnRead = (SmbusOp op) => new byte[1] { (byte)((op.Command != 129 || e.Ptr != 7170) ? e.ReadCmd(op.Command) : ((++starts % 2 != 0) ? 1 : 2)) };
		});
		Reject("config-read-failure", smbiosInfo, Fixture(), (World bad, Ene e) =>
		{
			bad.Backend.Devices[113].OnRead = (SmbusOp op) => (op.Command != 129 || e.Ptr != 7168) ? new byte[1] { e.ReadCmd(op.Command) } : null;
		});
		Reject("runtime-state-read-failure", smbiosInfo, Fixture(), (World bad, Ene e) =>
		{
			bad.Backend.Devices[113].OnRead = (SmbusOp op) => (op.Command != 129 || e.Ptr != 32800) ? new byte[1] { e.ReadCmd(op.Command) } : null;
		});
		World world2 = new World(smbiosInfo);
		Ene ene7 = world2.Add(119, Fixture());
		t.Check("team-ddr5-zone10/default77-remains-signature-only", world2.Detect().Count == 0 && world2.WritesTo(119) == 0 && ene7.DataWrites.Count == 0);
		World world3 = new World(smbiosInfo);
		Ene ene8 = world3.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		RgbTest rgbTest = t;
		EneDramDevice eneDramDevice = world3.Detect().OfType<EneDramDevice>().SingleOrDefault();
		rgbTest.Check("team-ddr5-zone10/ordinary-valid-team-profile-unchanged", eneDramDevice != null && eneDramDevice.LedCount == 8 && ene8.DataWrites.Count == 0 && !RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("ene compatibility device=", StringComparison.Ordinal)));
		World world4 = new World(smbiosInfo);
		Ene ene9 = world4.Add(113, Fixture());
		EneDramDevice eneDramDevice2 = world4.Detect().OfType<EneDramDevice>().SingleOrDefault();
		eneDramDevice2?.Apply(Frame(804L, Enumerable.Repeat(new Rgb8(5, 6, 7), 10).ToArray()));
		world4.Clock.Advance(61000L);
		ene9.SigOffset = 1;
		ene9.DataWrites.Clear();
		eneDramDevice2?.Apply(Frame(805L, Enumerable.Repeat(new Rgb8(8, 9, 10), 10).ToArray()));
		t.Check("team-ddr5-zone10/identity-change-trips-existing-ddr5-breaker", eneDramDevice2 != null && ene9.DataWrites.Count == 0 && eneDramDevice2.TakeFault() == "identity_changed");
		Ene Fixture(string name = "AUDA0-E6K5-0101")
		{
			Ene ene10 = new Ene(name, 1, 0, 5);
			raw.CopyTo(ene10.Mem, 7168);
			return ene10;
		}
		void Reject(string row, SmbiosInfo info, Ene fixture, Action<World, Ene>? hook = null, bool noPointers = false)
		{
			World world5 = new World(info);
			world5.Add(113, fixture);
			hook?.Invoke(world5, fixture);
			t.Check("team-ddr5-zone10/reject-" + row + "-no-data-write", world5.Detect().Count == 0 && fixture.DataWrites.Count == 0 && world5.DataWritesTo(113) == 0 && (!noPointers || world5.WritesTo(113) == 0));
		}
	}

	private static void Rejections(RgbTest t)
	{
		One("v2a/crucial-like-name-rejected", new Ene("2018-06", 8, 0, 5), 57);
		Ene ene = new Ene("DIMM_LED-0102", 5, 0, 5);
		Array.Copy(EneDram.Micron, 0, ene.Mem, 4144, 6);
		One("v2b/micron-at-1030-rejected", ene, 57);
		Ene ene2 = new Ene("DIMM_LED-0102", 5, 0, 5);
		Array.Copy(EneDram.Micron, 0, ene2.Mem, 4133, 6);
		One("v2b/micron-at-1025-rejected", ene2, 57);
		One("v3/asus-board-name-rejected", new Ene("AUMA0-E6K5-0106", 8, 0, 5), 57);
		One("v4/255-leds-rejected", new Ene("AUDA0-E6K5-0101", 255, 0, 5), 113);
		Ene ene3 = new Ene("AUDA0-E6K5-0101", 8, 0, 5);
		ene3.Mem[7172] = 8;
		ene3.Mem[7188] = 5;
		One("v4b/zone-sum-mismatch-rejected", ene3, 113);
		One("v4c/unknown-channel-rejected", new Ene("AUDA0-E6K5-0101", 8, 0, 0), 113);
		One("v4d/gen1-over-5-leds-rejected", new Ene("DIMM_LED-0102", 8, 0, 5), 113);
		World world = new World(GskillDdr4());
		world.Add(57, new Ene("DIMM_LED-0102", 5, 0, 5));
		RgbTest rgbTest = t;
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().SingleOrDefault();
		rgbTest.Check("v2/positive-gen1-at-39", eneDramDevice != null && eneDramDevice.LedCount == 5 && eneDramDevice.ZoneIndex == 8);
		World world2 = new World(GskillDdr4());
		Ene ene4 = world2.Add(114, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			SigOffset = 1
		});
		t.Check("sig/mismatch-zero-writes", world2.Detect().Count == 0 && world2.WritesTo(114) == 0 && ene4.DataWrites.Count == 0);
		void One(string row, Ene e, byte addr = 57)
		{
			World world3 = new World(GskillDdr4());
			world3.Add(addr, e);
			IReadOnlyList<IRgbDevice> readOnlyList = world3.Detect();
			t.Check(row, readOnlyList.Count == 0 && e.DataWrites.Count == 0 && world3.DataWritesTo(addr) == 0, "found " + readOnlyList.Count + " data writes " + e.DataWrites.Count);
		}
	}

	private static void Remap(RgbTest t)
	{
		World world = new World(GskillDdr4());
		Ene ene = world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 1, 5));
		Ene ene2 = world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 3, 5));
		List<EneDramDevice> source = world.Detect().OfType<EneDramDevice>().ToList();
		t.Check("v5/sticks-at-71-and-73", string.Join(",", from d in source
			select d.Address.ToString("X2") into x
			orderby x
			select x) == "71,73" && world.At(113).SequenceEqual(new Ene[1] { ene }) && world.At(115).SequenceEqual(new Ene[1] { ene2 }) && world.At(119).Count == 0, string.Join(",", source.Select((EneDramDevice d) => d.Address.ToString("X2"))));
		int num = Enumerable.Count(world.Backend.Log, ((byte Addr, SmbusOp Op) l) =>
		{
			bool flag2 = l.Addr == 119 && l.Op.Write;
			if (flag2)
			{
				bool flag3 = l.Op.Command == 1;
				if (!flag3)
				{
					int num2 = EneDram.PointerOf(in l.Op);
					bool flag4 = (uint)(num2 - 33016) <= 1u;
					flag3 = flag4;
				}
				flag2 = flag3;
			}
			return flag2;
		});
		bool flag = world.Backend.Log.Where(((byte Addr, SmbusOp Op) l) => l.Addr == 119 && l.Op.Write && l.Op.Command != 1).All(((byte Addr, SmbusOp Op) l) =>
		{
			int num2 = EneDram.PointerOf(in l.Op);
			return (uint)(num2 - 33016) <= 1u || EneDram.InReadSet(EneDram.PointerOf(in l.Op));
		});
		t.Check("v5/exactly-16-remap-writes-to-77", (num == 16) & flag, "remap " + num);
		IEnumerable<string> values = from x in ene.DataWrites.Where(((int Reg, byte[] Data) x) =>
			{
				var (num2, _) = x;
				return (uint)(num2 - 33016) <= 1u;
			})
			select x.Reg.ToString("X4") + "=" + x.Data[0].ToString("X2");
		t.Eq("v5/slot-and-address-values", "80F8=00,80F9=E0,80F8=01,80F9=E2", string.Join(",", values));
		t.Check("v5/no-other-data-writes-before-bind", ene.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num2, _) = x;
			return (uint)(num2 - 33016) <= 1u;
		}) && ene2.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num2, _) = x;
			return (uint)(num2 - 33016) <= 1u;
		}));
		t.Check("v5/77-permit-removed", !world.Bus.HasPermit(119));
		world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 2, 5));
		int expected = world.WritesTo(119);
		world.Detect();
		t.Eq("v5/once-per-session", expected, world.WritesTo(119));
		World world2 = new World(InfoOn("ASRock", "B760 Pro RS", Mod("G Skill Intl", "F4-3600C16-8GTZR", 26)));
		world2.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world2.Detect();
		t.Check("v7f/no-remap-board-zero-writes", world2.WritesTo(119) == 0 && world2.Backend.Log.Any(((byte Addr, SmbusOp Op) l) => l.Addr == 119));
		World world3 = new World(InfoOn("Gigabyte Technology Co., Ltd.", "Z390 AORUS", Mod("G Skill Intl", "F4-3600C16-8GTZR", 26)));
		world3.Detect();
		t.Check("ddr4/gigabyte-skips-74", world3.Backend.Log.All(((byte Addr, SmbusOp Op) l) => l.Addr != 116) && world3.Backend.Log.Any(((byte Addr, SmbusOp Op) l) => l.Addr == 117));
		World world4 = new World(GskillDdr4());
		world4.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world4.Add(119, new Ene("DIMM_LED-0102", 5, 1, 5));
		world4.Detect();
		t.Eq("v5/garbled-name-at-77-zero-writes", world4.WritesTo(119) - Enumerable.Count(world4.Backend.Log, ((byte Addr, SmbusOp Op) l) => l.Addr == 119 && l.Op.Write && l.Op.Command == 0), 0);
	}

	private static void LiveRamPermission(RgbTest t)
	{
		string[] array = new string[6] { "initial", "throw", "first-probe", "name", "config", "state" };
		foreach (string stage in array)
		{
			World w = new World(GskillDdr4());
			Ene ene = w.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			Ene ene2 = w.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			string text = stage;
			bool flag = ((text == "initial" || text == "throw") ? true : false);
			bool allowed = !flag;
			w.RamAllowed = () =>
			{
				if (!(stage == "throw") || allowed)
				{
					return allowed;
				}
				throw new InvalidOperationException("simulated admission source failure");
			};
			int revokedAt = 0;
			w.Backend.OnXfer = (int count) =>
			{
				List<(byte Addr, SmbusOp Op)> log = w.Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				int num2 = EneDram.PointerOf(in tuple.Item2);
				if (revokedAt == 0 && ((stage == "first-probe" && count == 1) || (tuple.Item1 == 113 && ((stage == "name" && num2 == 4104) || (stage == "config" && num2 == 7176) || (stage == "state" && num2 == 32800)))))
				{
					allowed = false;
					revokedAt = count;
				}
			};
			IReadOnlyList<IRgbDevice> readOnlyList = w.Detect();
			text = "live-permission/" + stage + "/stops-at-current-atomic-batch";
			flag = readOnlyList.Count == 0 && w.Family.LastAbort == "held";
			if (flag)
			{
				string text2 = stage;
				bool flag2 = ((text2 == "initial" || text2 == "throw") ? true : false);
				flag = (flag2 ? (w.Backend.CallCount == 0) : (revokedAt > 0 && w.Backend.CallCount <= revokedAt + ((!(stage == "first-probe")) ? 3 : 0)));
			}
			t.Check(text, flag);
			t.Check("live-permission/" + stage + "/no-colour-or-leaked-identity-permit", ene.DataWrites.Count == 0 && ene2.DataWrites.Count == 0 && !w.Bus.HasPermit(113) && !w.Bus.HasPermit(115) && w.Bus.Health.Disabled == 0);
			allowed = true;
			w.RamAllowed = () => allowed;
			w.Backend.OnXfer = null;
			w.Clock.Advance(1000L);
			t.Check("live-permission/" + stage + "/explicit-restoration-rechecks-full-identity", w.Detect().Count == 2 && w.Family.LastAbort == null && w.Bus.Health.Disabled == 0);
		}
		World paced = new World(GskillDdr4());
		paced.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		paced.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		paced.RamAllowed = () => paced.Backend.CallCount < 40 || paced.Clock.NowMs < 500;
		t.Check("live-permission/burst-pause/rechecks-before-next-probe", paced.Detect().Count == 0 && paced.Backend.CallCount == 40 && paced.Family.LastAbort == "held" && paced.Backend.Log.All(((byte Addr, SmbusOp Op) entry) => !entry.Op.Write));
		paced.RamAllowed = () => true;
		paced.Clock.Advance(1000L);
		t.Check("live-permission/burst-pause/restoration-does-not-mark-absent", paced.Detect().Count == 2);
		World partial = new World(GskillDdr4());
		partial.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		partial.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		bool permitted = true;
		partial.RamAllowed = () => permitted;
		partial.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = partial.Backend.Log;
			(byte, SmbusOp) tuple = log[log.Count - 1];
			if (tuple.Item1 == 115 && EneDram.PointerOf(in tuple.Item2) == 4096)
			{
				permitted = false;
			}
		};
		IReadOnlyList<IRgbDevice> readOnlyList2 = partial.Detect();
		t.Check("live-permission/partial/earlier-complete-controller-retained", readOnlyList2.Count == 1 && readOnlyList2[0] is EneDramDevice { Address: 113 } && partial.Family.LastAbort == "held" && partial.Bus.HasPermit(113) && !partial.Bus.HasPermit(115));
		permitted = true;
		partial.Backend.OnXfer = null;
		partial.Clock.Advance(1000L);
		IReadOnlyList<IRgbDevice> readOnlyList3 = partial.Detect();
		t.Check("live-permission/partial/restored-pass-only-adds-second-controller", readOnlyList3.Count == 1 && readOnlyList3[0] is EneDramDevice { Address: 115 } && partial.Family.LastAbort == null && partial.Detect().Count == 0);
		World before = new World(GskillDdr4());
		Ene ene3 = before.Add(119, new Ene("AUDA0-E6K5-0101", 8, 1, 5));
		Ene ene4 = before.Add(119, new Ene("AUDA0-E6K5-0101", 8, 3, 5));
		bool mayAssign = true;
		before.RamAllowed = () => mayAssign;
		before.Backend.OnXfer = (int _) =>
		{
			List<(byte Addr, SmbusOp Op)> log = before.Backend.Log;
			(byte, SmbusOp) tuple = log[log.Count - 1];
			if (tuple.Item1 == 112 && !tuple.Item2.Write && tuple.Item2.Command == 0)
			{
				mayAssign = false;
			}
		};
		t.Check("live-permission/before-assignment/no-address-write-after-vacancy-probe", before.Detect().Count == 0 && before.Family.LastAbort == "held" && ene3.DataWrites.Count == 0 && ene4.DataWrites.Count == 0 && !before.Bus.HasPermit(119));
		mayAssign = true;
		before.Backend.OnXfer = null;
		before.Clock.Advance(1000L);
		t.Check("live-permission/before-assignment/restoration-allows-first-real-attempt", before.Detect().Count == 2 && before.At(113).Count == 1 && before.At(115).Count == 1 && before.Family.LastAbort == null);
		World atomic = new World(GskillDdr4());
		Ene ene5 = atomic.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene ene6 = atomic.Add(119, new Ene("AUDA0-E6K5-0101", 8, 2, 5));
		bool atomicAllowed = true;
		int startedAt = 0;
		atomic.RamAllowed = () => atomicAllowed;
		atomic.Backend.OnXfer = (int count) =>
		{
			if (startedAt == 0)
			{
				List<(byte Addr, SmbusOp Op)> log = atomic.Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (EneDram.PointerOf(in tuple.Item2) == 33016)
				{
					atomicAllowed = false;
					startedAt = count;
				}
			}
		};
		t.Check("live-permission/atomic-remap/admitted-four-ops-finish-without-next-probe", atomic.Detect().Count == 0 && startedAt > 0 && atomic.Backend.CallCount == startedAt + 3 && atomic.Family.LastAbort == "held" && atomic.At(112).Count == 1 && !atomic.Bus.HasPermit(119) && atomic.Bus.Health.Disabled == 0);
		int num = ene5.DataWrites.Count + ene6.DataWrites.Count;
		atomicAllowed = true;
		atomic.Backend.OnXfer = null;
		atomic.Clock.Advance(1000L);
		IReadOnlyList<IRgbDevice> readOnlyList4 = atomic.Detect();
		t.Check("live-permission/atomic-remap/restoration-validates-moved-controller-without-replay", readOnlyList4.Count == 1 && readOnlyList4[0] is EneDramDevice { Address: 112 } && atomic.Family.LastAbort == null && ene5.DataWrites.Count + ene6.DataWrites.Count == num && atomic.At(119).Count == 1);
		atomic.Family.BeginBusSession();
		atomic.Clock.Advance(1000L);
		t.Check("live-permission/atomic-remap/reopen-keeps-consumed-address-attempt", atomic.Detect().Count == 1 && ene5.DataWrites.Count + ene6.DataWrites.Count == num && atomic.At(119).Count == 1);
		World xt = new World(TeamDdr4());
		xt.Add(113, Ene.Xt(0));
		bool xtAllowed = true;
		int xtRevokedAt = 0;
		xt.RamAllowed = () => xtAllowed;
		xt.Backend.OnXfer = (int count) =>
		{
			if (xtRevokedAt == 0)
			{
				List<(byte Addr, SmbusOp Op)> log = xt.Backend.Log;
				(byte, SmbusOp) tuple = log[log.Count - 1];
				if (EneDram.PointerOf(in tuple.Item2) == 16384)
				{
					xtAllowed = false;
					xtRevokedAt = count;
				}
			}
		};
		t.Check("live-permission/xtreem/identity-stops-within-current-batch", xt.Detect().Count == 0 && xtRevokedAt > 0 && xt.Backend.CallCount == xtRevokedAt + 3 && xt.Family.LastAbort == "held" && !xt.Bus.HasPermit(113) && xt.DataWritesTo(113) == 0);
		xtAllowed = true;
		xt.Backend.OnXfer = null;
		xt.Clock.Advance(1000L);
		t.Check("live-permission/xtreem/restoration-revalidates", xt.Detect().Count == 1 && xt.Family.LastAbort == null);
	}

	private static void Ddr5(RgbTest t)
	{
		World world = new World(GskillDdr5());
		world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		Ene ene = world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		List<EneDramDevice> source = world.Detect().OfType<EneDramDevice>().ToList();
		t.Check("v6/bound-71-73", string.Join(",", source.Select((EneDramDevice d) => d.Address.ToString("X2"))) == "71,73");
		t.Check("v6/zero-writes-to-77", world.WritesTo(119) == 0 && ene.DataWrites.Count == 0);
		t.Check("v6/only-70-77", world.OnlyAddresses((byte a) => a >= 112 && a <= 119));
		World world2 = new World(GskillDdr5());
		world2.Add(114, new Ene("DIMM_LED-0102", 5, 0, 5));
		t.Check("v6/gen1-name-rejected-on-ddr5", world2.Detect().Count == 0 && world2.DataWritesTo(114) == 0);
		World world3 = new World(GskillDdr5(), SmbusDimmGen.Ddr4);
		world3.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		t.Check("v6/bus-generation-mismatch-zero-traffic", world3.Detect().Count == 0 && world3.Backend.Log.Count == 0);
	}

	private static SmbiosInfo KingmaxPopulation(params SmbiosMemory[] modules)
	{
		return InfoOn("Gigabyte Technology Co., Ltd.", "B850M FORCE", (modules.Length != 0) ? modules : new SmbiosMemory[1] { Mod("Kingmax Semiconductor", "HZH2MH4-S28", 34) });
	}

	private static Ene CapturedKingmax()
	{
		Ene ene = new Ene("AUDA0-E6K5-0101", 8, 0, 5);
		Convert.FromHexString("0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00").CopyTo(ene.Mem, 7168);
		Convert.FromHexString("E709F608DFFA").CopyTo(ene.Mem, 4133);
		Convert.FromHexString("08DFFA803E88").CopyTo(ene.Mem, 4144);
		ene.Mem[32800] = (ene.Mem[32801] = (ene.Mem[32802] = (ene.Mem[32803] = 0)));
		return ene;
	}

	private static void KingmaxArchon(RgbTest t)
	{
		string[] array = new string[3] { "KINGMAX", "Kingmax Semiconductor", "Kingmax Semiconductor Inc." };
		foreach (string text in array)
		{
			RgbPlatformFacts rgbPlatformFacts = new RgbPlatformFacts(KingmaxPopulation(Mod(text, " hzh2mh4-s28 ", 34)));
			t.Check("kingmax-archon/exact-alias-" + DramIdentity.Normalize(text), new EneDramFamily().PreGate(rgbPlatformFacts, out string reason) && reason == "ok" && RgbHost.ClassifyRam(rgbPlatformFacts.Smbios) == "kingmax_archon_ddr5" && RgbRamClass.Supported("kingmax_archon_ddr5") && !RgbRamClass.DiagnosticOnly("kingmax_archon_ddr5"));
		}
		(string, SmbiosInfo)[] array2 = new (string, SmbiosInfo)[12]
		{
			("unknown-part", KingmaxPopulation(Mod("Kingmax", "HZH2MH4-S29", 34))),
			("missing-part", KingmaxPopulation(Mod("Kingmax", "", 34))),
			("kingston", KingmaxPopulation(Mod("Kingston", "HZH2MH4-S28", 34))),
			("unknown-vendor", KingmaxPopulation(Mod("Unknown", "HZH2MH4-S28", 34))),
			("conflicting-ene-vendor", KingmaxPopulation(Mod("G.Skill", "HZH2MH4-S28", 34))),
			("ddr4", KingmaxPopulation(Mod("Kingmax", "HZH2MH4-S28", 26))),
			("sodimm", KingmaxPopulation(new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34, 13))),
			("unknown-form", KingmaxPopulation(new SmbiosMemory("A2", "Kingmax", "HZH2MH4-S28", 34))),
			("corsair-mix", KingmaxPopulation(Mod("Kingmax", "HZH2MH4-S28", 34), Mod("Corsair", "CMH32GX5M2B6000C30", 34))),
			("gskill-mix", KingmaxPopulation(Mod("Kingmax", "HZH2MH4-S28", 34), Mod("G.Skill", "F5-6000J3040G32G", 34))),
			("unknown-kingmax-mix", KingmaxPopulation(Mod("Kingmax", "HZH2MH4-S28", 34), Mod("Kingmax", "OTHER", 34))),
			("five-modules", KingmaxPopulation(Enumerable.Repeat(Mod("Kingmax", "HZH2MH4-S28", 34), 5).ToArray()))
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, SmbiosInfo) tuple = array2[i];
			World world = new World(tuple.Item2);
			world.Add(113, CapturedKingmax());
			t.Check("kingmax-archon/population-rejected-zero-traffic-" + tuple.Item1, !world.Family.PreGate(world.Facts, out string _) && world.Detect().Count == 0 && world.Backend.CallCount == 0);
		}
		World world2 = new World(KingmaxPopulation());
		Ene chip = world2.Add(113, CapturedKingmax());
		Ene ene = world2.Add(116, CapturedKingmax());
		Ene ene2 = world2.Add(119, CapturedKingmax());
		EneDramDevice[] array3 = world2.Detect().OfType<EneDramDevice>().ToArray();
		t.Check("kingmax-archon/field-capture-promoted-one-eight-led-controller", array3.Length == 1 && array3[0].Address == 113 && array3[0].LedCount == 8 && array3[0].FieldLine.Contains("base=0x8100") && array3[0].FieldLine.Contains("kingmax_archon_ddr5_auda8_exact"));
		t.Check("kingmax-archon/discovery-read-only-no-74-or-default-pointer", chip.DataWrites.Count == 0 && ene.DataWrites.Count == 0 && ene2.DataWrites.Count == 0 && world2.Backend.Log.All(((byte Addr, SmbusOp Op) x) => x.Addr != 116 && (x.Addr != 119 || !x.Op.Write)));
		if (array3.Length == 1)
		{
			EneDramDevice eneDramDevice = array3[0];
			SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)eneDramDevice.Port;
			(string, Rgb8, string)[] array4 = new (string, Rgb8, string)[3]
			{
				("red", new Rgb8(byte.MaxValue, 0, 0), "FF0000"),
				("green", new Rgb8(0, byte.MaxValue, 0), "0000FF"),
				("blue", new Rgb8(0, 0, byte.MaxValue), "00FF00")
			};
			for (int i = 0; i < array4.Length; i++)
			{
				(string Row, Rgb8 Colour, string Wire) entry = array4[i];
				world2.Clock.Advance(1000L);
				eneDramDevice.Apply(Frame(1000 + world2.Clock.NowMs, Enumerable.Repeat(entry.Colour, 8).ToArray()));
				t.Check("kingmax-archon/direct-frame-eight-leds-" + entry.Row, chip.Mem[32800] == 1 && Enumerable.Range(0, 8).All((int k) => chip.Colour(k, 33024) == entry.Wire));
			}
			world2.Clock.Advance(1000L);
			eneDramDevice.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 12000L
			});
			t.Check("kingmax-archon/off-clears-all-eight-leds", Enumerable.Range(0, 24).All((int num) => chip.Mem[33024 + num] == 0));
			world2.Clock.Advance(1000L);
			t.Eq("kingmax-archon/last-led-valid-block-positive-control", TxResult.Ok, smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33045), SmbusOp.WriteBlockData(3, new byte[3] { 1, 2, 3 }))));
			int callCount = world2.Backend.CallCount;
			t.Eq("kingmax-archon/colour-lower-bound-refused", TxResult.NotPermitted, smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33021), SmbusOp.WriteBlockData(3, new byte[3]))));
			t.Eq("kingmax-archon/colour-upper-bound-refused", TxResult.NotPermitted, smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33048), SmbusOp.WriteBlockData(3, new byte[3]))));
			t.Eq("kingmax-archon/last-led-crossing-block-refused", TxResult.NotPermitted, smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(33045), SmbusOp.WriteBlockData(3, new byte[6]))));
			t.Eq("kingmax-archon/flash-save-refused", TxResult.SaveRefused, smbusDeviceHandle.Execute(new SmbusBatch(EneDram.Pointer(32928), SmbusOp.WriteByteData(1, 170))));
			t.Check("kingmax-archon/refusals-have-zero-native-calls", callCount == world2.Backend.CallCount);
			t.Check("kingmax-archon/only-volatile-direct-and-bounded-colours", chip.DataWrites.Count > 0 && chip.DataWrites.All(((int Reg, byte[] Data) x) => (x.Reg == 32800 && x.Data.SequenceEqual(new byte[1] { 1 })) || (x.Reg == 32928 && x.Data.SequenceEqual(new byte[1] { 1 })) || (x.Reg >= 33024 && x.Reg + x.Data.Length <= 33048)) && chip.Mem.AsSpan(7168, 64).SequenceEqual(Convert.FromHexString("0101080800000000000000050000000000000005000000000000000000000000000000000102030405060708090A0B0C0D0E0F1011121314151617FF0000FF00")));
		}
		(string, Action<Ene>)[] array5 = new (string, Action<Ene>)[9]
		{
			("signature", (Ene e) =>
			{
				e.SigOffset = 1;
			}),
			("unknown-name", (Ene e) =>
			{
				e.Mem[4109] = 50;
			}),
			("micron-a", (Ene e) =>
			{
				EneDram.Micron.CopyTo(e.Mem, 4133);
			}),
			("micron-b", (Ene e) =>
			{
				EneDram.Micron.CopyTo(e.Mem, 4144);
			}),
			("config-header", (Ene e) =>
			{
				e.Mem[7168] ^= 1;
			}),
			("config-led-count", (Ene e) =>
			{
				e.Mem[7170] ^= 1;
			}),
			("config-channel", (Ene e) =>
			{
				e.Mem[7187] ^= 1;
			}),
			("config-tail-35", (Ene e) =>
			{
				e.Mem[7203] ^= 1;
			}),
			("config-tail-63", (Ene e) =>
			{
				e.Mem[7231] ^= 1;
			})
		};
		for (int i = 0; i < array5.Length; i++)
		{
			(string, Action<Ene>) tuple2 = array5[i];
			World world3 = new World(KingmaxPopulation());
			Ene ene3 = world3.Add(113, CapturedKingmax());
			tuple2.Item2(ene3);
			t.Check("kingmax-archon/identity-rejected-zero-data-write-" + tuple2.Item1, world3.Detect().Count == 0 && ene3.DataWrites.Count == 0);
		}
		(string, int, bool)[] array6 = new (string, int, bool)[3]
		{
			("unstable-name", 4096, false),
			("unstable-config-tail", 7231, false),
			("read-failure", 4096, true)
		};
		for (int i = 0; i < array6.Length; i++)
		{
			(string Row, int Reg, bool Nack) entry2 = array6[i];
			World world4 = new World(KingmaxPopulation());
			Ene model = world4.Add(113, CapturedKingmax());
			SimSmbusDevice simSmbusDevice = world4.Backend.Devices[113];
			Func<SmbusOp, byte[]?> ordinary = simSmbusDevice.OnRead;
			int reads = 0;
			simSmbusDevice.OnRead = (SmbusOp op) =>
			{
				if (op.Command != 129 || model.Ptr != entry2.Reg)
				{
					return ordinary(op);
				}
				return (!entry2.Nack) ? new byte[1] { (byte)((uint)model.Mem[model.Ptr] ^ ((++reads % 2 == 0) ? 1u : 0u)) } : null;
			};
			t.Check("kingmax-archon/incomplete-identity-never-promoted-" + entry2.Row, world4.Detect().Count == 0 && model.DataWrites.Count == 0);
		}
		World world5 = new World(KingmaxPopulation());
		Ene ene4 = world5.Add(119, CapturedKingmax());
		t.Check("kingmax-archon/default77-signature-only-no-remap", world5.Detect().Count == 0 && world5.WritesTo(119) == 0 && ene4.DataWrites.Count == 0);
		World world6 = new World(GskillDdr5());
		Ene ene5 = world6.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice2 = world6.Detect().OfType<EneDramDevice>().FirstOrDefault();
		t.Check("kingmax-archon/ordinary-gskill-config-not-constrained-to-kingmax-capture", eneDramDevice2 != null && eneDramDevice2.LedCount == 8 && ene5.DataWrites.Count == 0 && !eneDramDevice2.FieldLine.Contains("kingmax_archon"));
	}

	private static void Owner(RgbTest t)
	{
		World world = new World(OwnerVColor());
		world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world.Add(116, new Ene("AUDA0-E6K5-0101", 8, 0, 0));
		world.Add(118, new Ene("AUDA0-E6K5-0101", 8, 0, 0));
		List<EneDramDevice> source = world.Detect().OfType<EneDramDevice>().ToList();
		t.Check("owner/four-controllers", string.Join(",", source.Select((EneDramDevice d) => d.Id)) == "ram:e71,ram:e73,ram:e74,ram:e76" && source.All((EneDramDevice d) => d.Name == "V-Color" && d.LedCount == 8), string.Join(",", source.Select((EneDramDevice d) => d.Id + ":" + d.Name)));
		t.Check("owner/zone-indices-physical-order", string.Join(",", source.Select((EneDramDevice d) => d.ZoneIndex)) == "1,3,0,2", string.Join(",", source.Select((EneDramDevice d) => d.Id + "=" + d.ZoneIndex)));
		t.Check("zone/8-slot-board-keeps-address", EneDramFamily.ZoneFor(116, new byte[2] { 112, 116 }, EneDramFamily.Path.Ddr5) == 4 && EneDramFamily.ZoneFor(116, new byte[1] { 116 }, EneDramFamily.Path.Ddr4) == 4 && EneDramFamily.ZoneFor(58, new byte[1] { 58 }, EneDramFamily.Path.Ddr4) == 9);
		t.Check("owner/no-traffic-outside-70-77", world.OnlyAddresses((byte a) => a >= 112 && a <= 119) && world.WritesTo(119) == 0);
		World world2 = new World(GskillDdr5());
		world2.Add(116, new Ene("AUDA0-E6K5-0101", 8, 0, 0));
		t.Check("owner/unnamed-channel-still-rejected-for-gskill", world2.Detect().Count == 0 && world2.DataWritesTo(116) == 0);
		World world3 = new World(OwnerVColor());
		world3.Add(116, new Ene("AUDA0-E6K5-0101", 255, 0, 0));
		t.Check("owner/vcolor-unnamed-but-255-leds-rejected", world3.Detect().Count == 0);
	}

	private static void OwnerDirection(RgbTest t)
	{
		byte[] config = new Ene("AUDA0-E6K5-0101", 8, 0, 5).Mem.AsSpan(7168, 35).ToArray();
		t.Check("owner-direction/exact-part-and-controller-admitted", Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024));
		t.Check("owner-direction/trimmed-case-insensitive-part", Admitted(Info(Mod("V-Color Technology Inc", " tmxfcl2480838ks-dk ", 34)), "AUDA0-E6K5-0101", 33024));
		(string, SmbiosInfo)[] array = new (string, SmbiosInfo)[13]
		{
			("null", null),
			("empty", SmbiosInfo.Empty),
			("other-vcolor-part", Info(Mod("V-Color", "TMXFCL2480838KS-WK", 34))),
			("missing-part", Info(Mod("V-Color", "", 34))),
			("gskill", GskillDdr5()),
			("mixed-parts", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 34), Mod("V-Color", "TMXFCL2480838KS-WK", 34))),
			("mixed-brands", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 34), Mod("G.Skill", "F5-6000J3040G32G", 34))),
			("conflicting-vendor", Info(Mod("Corsair", "TMXFCL2480838KS-DK", 34))),
			("unknown-vendor", Info(Mod("Unknown", "TMXFCL2480838KS-DK", 34))),
			("ddr4", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 26))),
			("unknown-generation", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 0))),
			("sodimm", Info(new SmbiosMemory("A2", "V-Color", "TMXFCL2480838KS-DK", 34, 13))),
			("unknown-form", Info(new SmbiosMemory("A2", "V-Color", "TMXFCL2480838KS-DK", 34)))
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, SmbiosInfo) tuple = array[i];
			t.Check("owner-direction/reject-" + tuple.Item1, !Admitted(tuple.Item2, "AUDA0-E6K5-0101", 33024));
		}
		t.Check("owner-direction/reject-other-firmware-and-base", !Admitted(OwnerVColor(), "AUDA0-E6K5-0102", 33024) && !Admitted(OwnerVColor(), "DIMM_LED-0102", 33024) && !Admitted(OwnerVColor(), null, 33024) && !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 32768));
		byte[] array2 = (byte[])config.Clone();
		array2[0] ^= 1;
		byte[] array3 = (byte[])config.Clone();
		array3[2] = (array3[3] = 7);
		byte[] array4 = (byte[])config.Clone();
		array4[2] = (array4[3] = 9);
		byte[] array5 = (byte[])config.Clone();
		array5[19] = 127;
		t.Check("owner-direction/reject-unstable-config", !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, null, array2));
		t.Check("owner-direction/reject-wrong-length-count-or-channel", !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, config[..^1], config[..^1]) && !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, config.Concat(new byte[1]).ToArray()) && !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, array3, array3) && !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, array4, array4) && !Admitted(OwnerVColor(), "AUDA0-E6K5-0101", 33024, array5, array5));
		World w = new World(OwnerVColor());
		Ene[] array6 = new byte[4] { 113, 115, 116, 118 }.Select((byte a) => w.Add(a, new Ene("AUDA0-E6K5-0101", 8, 0, (byte)((a < 116) ? 5 : 0)))).ToArray();
		byte[][] second = array6.Select((Ene e) => e.Mem.AsSpan(7168, 35).ToArray()).ToArray();
		EneDramDevice[] array7 = w.Detect().OfType<EneDramDevice>().ToArray();
		t.Check("owner-direction/four-controllers-forward-no-discovery-data-write", array7.Length == 4 && array7.All((EneDramDevice d) => !d.ReverseLogical && d.FieldLine.Contains("orientation=forward profile=vcolor-xfinity-ddr5-tmxfcl2480838ks-dk") && d.FieldLine.Contains("physical_evidence=user_direction")) && array6.All((Ene e) => e.DataWrites.Count == 0) && string.Join(",", array7.Select((EneDramDevice d) => d.ZoneIndex)) == "1,3,0,2");
		Rgb8[] colours = (from num in Enumerable.Range(0, 8)
			select new Rgb8((byte)(16 + num), (byte)(32 + num), (byte)(48 + num))).ToArray();
		EneDramDevice[] array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			array8[i].Apply(Frame(900L, colours));
		}
		t.Check("owner-direction/logical-top-to-wire-zero-rbg", array6.All(Forward) && array6.All((Ene e) => Enumerable.Count(e.DataWrites, ((int Reg, byte[] Data) x) => x.Reg >= 33024) == 8));
		int callCount = w.Backend.CallCount;
		array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			array8[i].Apply(Frame(901L, colours));
		}
		t.Check("owner-direction/repeated-frame-no-extra-io", w.Backend.CallCount == callCount);
		int callCount2 = w.Backend.CallCount;
		array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			array8[i].Reinit(RgbReinitReason.Resume);
		}
		t.Check("owner-direction/reinit-no-io", w.Backend.CallCount == callCount2);
		w.Clock.Advance(1000L);
		array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			array8[i].Apply(Frame(902L, colours));
		}
		t.Check("owner-direction/resume-keeps-forward-order", array6.All(Forward) && array6.All((Ene e) => e.Mem[32800] == 1));
		w.Clock.Advance(1000L);
		array8 = array7;
		for (int i = 0; i < array8.Length; i++)
		{
			array8[i].Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 903L
			});
		}
		t.Check("owner-direction/off-clears-all-controller-colours", array6.All((Ene e) => Enumerable.Range(0, 24).All((int num) => e.Mem[33024 + num] == 0)));
		t.Check("owner-direction/no-new-window-save-or-remap", array6.Zip(second).All(((Ene First, byte[] Second) pair) => pair.Second.AsSpan().SequenceEqual(pair.First.Mem.AsSpan(7168, 35)) && pair.First.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			var (num, _) = x;
			return ((num == 32800 || num == 32928) ? true : false) || (x.Reg >= 33024 && x.Reg + x.Data.Length <= 33048);
		}) && !pair.First.DataWrites.Any(((int Reg, byte[] Data) x) => x.Reg == 32928 && ((IEnumerable<byte>)x.Data).Contains((byte)170))) && w.WritesTo(119) == 0);
		(string, SmbiosInfo, int)[] array9 = new (string, SmbiosInfo, int)[5]
		{
			("gskill", GskillDdr5(), 8),
			("other-vcolor-part", Info(Mod("V-Color", "TMXFCL2480838KS-WK", 34)), 8),
			("mixed-vcolor-parts", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 34), Mod("V-Color", "OTHER", 34)), 8),
			("mixed-ene-brands", Info(Mod("V-Color", "TMXFCL2480838KS-DK", 34), Mod("G.Skill", "F5-6000J3040G32G", 34)), 8),
			("other-led-count", OwnerVColor(), 7)
		};
		for (int i = 0; i < array9.Length; i++)
		{
			(string Row, SmbiosInfo Info, int Leds) entry = array9[i];
			World world = new World(entry.Info);
			Ene model = world.Add(113, new Ene("AUDA0-E6K5-0101", entry.Leds, 0, 5));
			EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
			eneDramDevice.Apply(Frame(904L, colours.Take(entry.Leds).ToArray()));
			t.Check("owner-direction/default-reverse-preserved-" + entry.Row, eneDramDevice.ReverseLogical && !eneDramDevice.FieldLine.Contains("orientation=forward") && Enumerable.Range(0, entry.Leds).All((int k) => model.Colour(k, 33024) == colours[entry.Leds - 1 - k].R.ToString("X2") + colours[entry.Leds - 1 - k].B.ToString("X2") + colours[entry.Leds - 1 - k].G.ToString("X2")));
		}
		bool Admitted(SmbiosInfo? info, string? name = "AUDA0-E6K5-0101", ushort colourBase = 33024, byte[]? first = null, byte[]? array10 = null)
		{
			return EneDramFamily.VColorXfinityForward(info, name, colourBase, first ?? config, array10 ?? config);
		}
		bool Forward(Ene e)
		{
			return Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == colours[k].R.ToString("X2") + colours[k].B.ToString("X2") + colours[k].G.ToString("X2"));
		}
	}

	private static void ZeroTraffic(RgbTest t)
	{
		(string, SmbiosInfo)[] array = new (string, SmbiosInfo)[6]
		{
			("v7a/gskill-plus-patriot", Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 26), Mod("Patriot", "PVS416G320C6K", 26))),
			("v7b/ddr5-plus-kingston", Info(Mod("G Skill Intl", "F5-6000J3040G32G", 34), Mod("Kingston", "KF560C36-16", 34))),
			("v7d/type-0", Info(Mod("G Skill Intl", "F4-3600C16-8GTZR", 0))),
			("v7e/cd04-only", Info(Mod("CD04", "F4-3600C16-8GTZR", 26))),
			("v7/vcolor-ddr4", Info(Mod("V-Color", "TL48G32S816", 26))),
			("v7/corsair-only", Info(Mod("Corsair", "CMW16GX4M2D3600C18", 26)))
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, SmbiosInfo) tuple = array[i];
			string item = tuple.Item1;
			World world = new World(tuple.Item2, SmbusDimmGen.Ddr4);
			world.Add(112, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			world.Add(119, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			t.Check(item, world.Detect().Count == 0 && world.Backend.Log.Count == 0 && world.Backend.CallCount == 0, "calls " + world.Backend.CallCount);
		}
	}

	private static RgbOutput Frame(long rev, params Rgb8[] leds)
	{
		return new RgbOutput
		{
			Kind = RgbOutputKind.Frame,
			Frame = leds,
			Revision = rev
		};
	}

	private static void Frames(RgbTest t)
	{
		World world = new World(GskillDdr5());
		Ene ene = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
		ene.DataWrites.Clear();
		world.Backend.ResetCounters();
		world.Mutex.ResetCounters();
		Rgb8 element = new Rgb8(124, 77, byte.MaxValue);
		eneDramDevice.Apply(Frame(1L, Enumerable.Repeat(element, 8).ToArray()));
		t.Eq(actual: string.Join(",", ene.DataWrites.Select(((int Reg, byte[] Data) x) => x.Reg.ToString("X4") + ":" + Convert.ToHexString(x.Data))), row: "v8/enter-direct-then-8-blocks-rbg", expected: "8020:01,80A0:01," + string.Join(",", from k in Enumerable.Range(0, 8)
			select (33024 + 3 * k).ToString("X4") + ":7CFF4D"));
		t.Eq("v8/20-transactions", 20, world.Backend.CallCount);
		t.Eq("v8/five-mutex-holds", 5, world.Mutex.AcquireCalls);
		int callCount = world.Backend.CallCount;
		eneDramDevice.Apply(Frame(2L, Enumerable.Repeat(element, 8).ToArray()));
		t.Eq("v8/same-frame-sends-nothing", callCount, world.Backend.CallCount);
		Rgb8[] array = Enumerable.Repeat(element, 8).ToArray();
		array[0] = new Rgb8(byte.MaxValue, 0, 0);
		ene.DataWrites.Clear();
		world.Clock.Advance(1000L);
		eneDramDevice.Apply(Frame(3L, array));
		t.Eq("v8/only-changed-led-top-is-wire-7", "8115:FF0000", string.Join(",", ene.DataWrites.Select(((int Reg, byte[] Data) x) => x.Reg.ToString("X4") + ":" + Convert.ToHexString(x.Data))));
		World world2 = new World(GskillDdr4());
		Ene e9 = world2.Add(114, new Ene("DIMM_LED-0102", 5, 0, 5));
		world2.Detect().OfType<EneDramDevice>().Single()
			.Apply(Frame(1L, new Rgb8(byte.MaxValue, 0, 0), new Rgb8(0, byte.MaxValue, 0), new Rgb8(0, 0, byte.MaxValue), new Rgb8(byte.MaxValue, byte.MaxValue, byte.MaxValue), Rgb8.Black));
		t.Eq("v9/gen1-colour-order-reversed", "000000,FFFFFF,00FF00,0000FF,FF0000", string.Join(",", from k in Enumerable.Range(0, 5)
			select e9.Colour(k, 32768)));
		World world3 = new World(OwnerVColor());
		Ene ec = world3.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice2 = world3.Detect().OfType<EneDramDevice>().Single();
		world3.Clock.Advance(5000L);
		int capN = 30;
		for (int num = 0; num <= capN; num++)
		{
			eneDramDevice2.Apply(Frame(10 + num, Enumerable.Repeat(new Rgb8((byte)(16 + num), 0, 0), 8).ToArray()));
		}
		t.Check("cap/thirty-full-frames-thirty-first-dropped-whole", capN == 30 && eneDramDevice2.Caps.StreamMaxFps == capN && Enumerable.Range(0, 8).All((int k) => ec.Mem[33024 + 3 * k] == 16 + capN - 1), string.Join(",", from k in Enumerable.Range(0, 8)
			select ec.Mem[33024 + 3 * k].ToString("X2")));
		world3.Clock.Advance(1100L);
		eneDramDevice2.Apply(Frame(20L, Enumerable.Repeat(new Rgb8(80, 0, 0), 8).ToArray()));
		t.Check("cap/next-second-passes", Enumerable.Range(0, 8).All((int k) => ec.Mem[33024 + 3 * k] == 80));
		world3.Clock.Advance(61000L);
		ec.SigOffset = 5;
		ec.DataWrites.Clear();
		eneDramDevice2.Apply(Frame(30L, Enumerable.Repeat(new Rgb8(96, 0, 0), 8).ToArray()));
		ec.SigOffset = 0;
		eneDramDevice2.Apply(Frame(31L, Enumerable.Repeat(new Rgb8(112, 0, 0), 8).ToArray()));
		t.Check("health/changed-signature-stops-writes", ec.DataWrites.Count == 0);
		World world4 = new World(OwnerVColor());
		Ene eo = world4.Add(118, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		world4.Detect().OfType<EneDramDevice>().Single()
			.Apply(new RgbOutput
			{
				Kind = RgbOutputKind.Off,
				Revision = 1L
			});
		t.Check("off/black-frame", eo.Mem[32800] == 1 && Enumerable.Range(0, 24).All((int i) => eo.Mem[33024 + i] == 0) && Enumerable.Count(eo.DataWrites, ((int Reg, byte[] Data) x) => x.Reg >= 33024) == 8);
	}

	private static void Blocks(RgbTest t)
	{
		Rgb8 rgb = new Rgb8(124, 77, byte.MaxValue);
		Rgb8 element = new Rgb8(16, 224, 48);
		Rgb8 element2 = new Rgb8(byte.MaxValue, 160, 0);
		string text = string.Join(",", Enumerable.Repeat("1030E0", 8));
		World world = new World(GskillDdr5());
		Ene ene = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice.Apply(Frame(1L, Enumerable.Repeat(rgb, 8).ToArray()));
		t.Check("blocks/first-frame-single", eneDramDevice.BlockState == "trial" && Enumerable.Count(ene.DataWrites, ((int Reg, byte[] Data) x) => x.Reg >= 33024) == 8 && ene.DataWrites.All(((int Reg, byte[] Data) x) => x.Data.Length <= 3));
		ene.DataWrites.Clear();
		world.Backend.ResetCounters();
		world.Mutex.ResetCounters();
		world.Clock.Advance(1000L);
		eneDramDevice.Apply(Frame(2L, Enumerable.Repeat(element, 8).ToArray()));
		t.Check("blocks/verified-two-blocks-one-read", eneDramDevice.BlockState == "multi" && Wire(ene) == text && string.Join(",", ene.DataWrites.Select(((int Reg, byte[] Data) x) => x.Reg.ToString("X4") + ":" + x.Data.Length)) == "8100:15,810F:9" && world.Backend.CallCount == 6 && world.Mutex.AcquireCalls == 2 && RgbSelftestRunner.Capture.Count("15-byte colour blocks verified") == 1, string.Join(",", ene.DataWrites.Select(((int Reg, byte[] Data) x) => x.Reg.ToString("X4") + ":" + x.Data.Length)) + " calls " + world.Backend.CallCount);
		ene.DataWrites.Clear();
		world.Backend.ResetCounters();
		world.Clock.Advance(1000L);
		eneDramDevice.Apply(Frame(3L, Enumerable.Repeat(element2, 8).ToArray()));
		t.Check("blocks/multi-frame-is-four-transactions", world.Backend.CallCount == 4 && ene.DataWrites.Count == 2 && Wire(ene) == string.Join(",", Enumerable.Repeat("FF00A0", 8)), "calls " + world.Backend.CallCount);
		Rgb8[] array = Enumerable.Repeat(element2, 8).ToArray();
		array[0] = rgb;
		array[2] = rgb;
		ene.DataWrites.Clear();
		world.Clock.Advance(1000L);
		eneDramDevice.Apply(Frame(4L, array));
		t.Check("blocks/sparse-change-one-run", string.Join(",", ene.DataWrites.Select(((int Reg, byte[] Data) x) => x.Reg.ToString("X4") + ":" + x.Data.Length)) == "810F:9" && ene.Colour(5, 33024) == "7CFF4D" && ene.Colour(6, 33024) == "FF00A0" && ene.Colour(7, 33024) == "7CFF4D");
		t.Check("blocks/plan", string.Join(" ", from b in EneDramDevice.Plan(new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 }, 5)
			select b.Start + "+" + b.Count) == "0+5 5+3" && string.Join(" ", from b in EneDramDevice.Plan(new int[3] { 0, 6, 7 }, 5)
			select b.Start + "+" + b.Count) == "0+1 6+2" && string.Join(" ", from b in EneDramDevice.Plan(new int[2] { 1, 3 }, 1)
			select b.Start + "+" + b.Count) == "1+1 3+1");
		World world2 = new World(OwnerVColor());
		Ene ene2 = world2.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			MaxBlock = 3
		});
		EneDramDevice eneDramDevice2 = world2.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice2.Apply(Frame(1L, Enumerable.Repeat(rgb, 8).ToArray()));
		world2.Clock.Advance(1000L);
		eneDramDevice2.Apply(Frame(2L, Enumerable.Repeat(element, 8).ToArray()));
		t.Check("blocks/partial-chip-falls-back-and-repairs", eneDramDevice2.BlockState == "single" && Wire(ene2) == text && RgbSelftestRunner.Capture.Count("multi-LED colour block not accepted (read back") == 1, Wire(ene2));
		ene2.DataWrites.Clear();
		world2.Clock.Advance(1000L);
		eneDramDevice2.Apply(Frame(3L, Enumerable.Repeat(element2, 8).ToArray()));
		t.Check("blocks/single-stays-for-session", ene2.DataWrites.Count == 8 && ene2.DataWrites.All(((int Reg, byte[] Data) x) => x.Data.Length == 3));
		World world3 = new World(OwnerVColor());
		Ene e = world3.Add(116, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			RejectLong = true
		});
		EneDramDevice eneDramDevice3 = world3.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice3.Apply(Frame(1L, Enumerable.Repeat(rgb, 8).ToArray()));
		world3.Clock.Advance(1000L);
		eneDramDevice3.Apply(Frame(2L, Enumerable.Repeat(element, 8).ToArray()));
		world3.Clock.Advance(1000L);
		eneDramDevice3.Apply(Frame(3L, Enumerable.Repeat(element, 8).ToArray()));
		t.Check("blocks/nack-falls-back-next-frame-complete", eneDramDevice3.BlockState == "single" && Wire(e) == text && eneDramDevice3.Port is SmbusDeviceHandle smbusDeviceHandle && smbusDeviceHandle.Health != DeviceHealthState.Disabled, eneDramDevice3.BlockState + " " + Wire(e));
		World world4 = new World(OwnerVColor());
		Ene ene3 = world4.Add(118, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice4 = world4.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice4.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 32, 48), 8).ToArray()));
		ene3.DataWrites.Clear();
		world4.Clock.Advance(1000L);
		eneDramDevice4.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(144, 32, 96), 8).ToArray()));
		t.Check("blocks/unverifiable-stays-single", eneDramDevice4.BlockState == "trial" && ene3.DataWrites.Count == 8 && ene3.DataWrites.All(((int Reg, byte[] Data) x) => x.Data.Length == 3));
		EneDirectPolicy eneDirectPolicy = new EneDirectPolicy(33024, 8, xtreem: false, 5);
		SmbusOp data = SmbusOp.ReadByteData(129);
		t.Check("blocks/policy", eneDirectPolicy.AllowsBatch(Pr(33024, B(15))) && eneDirectPolicy.AllowsBatch(Pr(33039, B(9))) && eneDirectPolicy.AllowsBatch(Pr(33047, data)) && !eneDirectPolicy.AllowsBatch(Pr(33024, B(18))) && !eneDirectPolicy.AllowsBatch(Pr(33039, B(12))) && !eneDirectPolicy.AllowsBatch(Pr(33024, B(4))) && !eneDirectPolicy.AllowsBatch(Pr(33025, B(3))) && !eneDirectPolicy.AllowsBatch(Pr(32800, data)) && !eneDirectPolicy.AllowsBatch(Pr(32928, data)) && !eneDirectPolicy.AllowsBatch(Pr(32928, SmbusOp.WriteByteData(1, 170))) && !new EneDirectPolicy(57600, 15, xtreem: true).AllowsBatch(Pr(57600, B(6))) && !new EneDirectPolicy(57600, 15, xtreem: true).AllowsBatch(Pr(57600, data)) && !new EneDirectPolicy(33024, 8).AllowsBatch(Pr(33024, B(15))));
		static SmbusOp B(int n)
		{
			return SmbusOp.WriteBlockData(3, new byte[n]);
		}
		static SmbusOp[] Pr(ushort reg, SmbusOp smbusOp)
		{
			return new SmbusOp[2]
			{
				EneDram.Pointer(reg),
				smbusOp
			};
		}
		static string Wire(Ene ene4)
		{
			return string.Join(",", from k in Enumerable.Range(0, 8)
				select ene4.Colour(k, 33024));
		}
	}

	private static SmbiosInfo TeamDdr4()
	{
		return Info(Mod("Team Group Inc.", "TF10D48G3200HC16C", 26), Mod("Team Group Inc.", "TF10D48G3200HC16C", 26, "DIMM_B2"));
	}

	private static void Xtreem(RgbTest t)
	{
		World world = new World(TeamDdr4());
		Ene x = world.Add(119, Ene.Xt(0));
		List<EneDramDevice> list = world.Detect().OfType<EneDramDevice>().ToList();
		int ok;
		EneDramDevice eneDramDevice;
		if (list.Count == 1)
		{
			eneDramDevice = list[0];
			if (eneDramDevice != null && eneDramDevice.Address == 112 && eneDramDevice.LedCount == 15)
			{
				ok = (world.At(112).SequenceEqual(new Ene[1] { x }) ? 1 : 0);
				goto IL_0092;
			}
		}
		ok = 0;
		goto IL_0092;
		IL_0092:
		t.Check("v10/xtreem-remapped-to-70", (byte)ok != 0, string.Join(",", list.Select((EneDramDevice d) => d.Id)));
		t.Eq("v10/remap-registers-e0f8-e0f9", "E0F8=00,E0F9=E0", string.Join(",", from d in x.DataWrites.Where(((int Reg, byte[] Data) d) =>
			{
				var (num, _) = d;
				return (uint)(num - 57592) <= 1u;
			}).Take(2)
			select d.Reg.ToString("X4") + "=" + d.Data[0].ToString("X2")));
		t.Check("v10/no-standard-registers-touched", x.DataWrites.All(((int Reg, byte[] Data) d) =>
		{
			var (num, _) = d;
			return (uint)(num - 57592) <= 1u;
		}));
		World world2 = new World(TeamDdr4());
		Ene ene = world2.Add(119, Ene.Xt(0, goodId: false));
		world2.Detect();
		t.Check("v10/bad-identity-no-remap-no-writes", ene.DataWrites.Count == 0 && world2.DataWritesTo(119) == 0);
		EneDramDevice eneDramDevice2 = list.Single();
		x.DataWrites.Clear();
		eneDramDevice2.Apply(Frame(1L, default, new Rgb8(byte.MaxValue, 0, 0), default, default, default, default, default, default, default, default, default, default, default, default, new Rgb8(0, byte.MaxValue, 0)));
		t.Check("v11/enter-direct-e020-e02f", x.DataWrites.Count >= 2 && x.DataWrites[0].Reg == 57376 && x.DataWrites[0].Data[0] == 1 && x.DataWrites[1].Reg == 57391 && x.DataWrites[1].Data[0] == 1);
		t.Eq("v11/logical-1-to-block-14", "FF0000", x.Colour(14, 57600));
		t.Eq("v11/logical-14-to-block-7", "0000FF", x.Colour(7, 57600));
		t.Check("v11/other-blocks-black", Enumerable.Range(0, 15).Where((int j) =>
		{
			bool flag = ((j == 7 || j == 14) ? true : false);
			return !flag;
		}).All((int j) => x.Colour(j, 57600) == "000000"));
		World world3 = new World(GskillDdr4());
		Ene ene2 = world3.Add(112, Ene.Xt(0));
		t.Check("xtreem/not-on-gskill-system", world3.Detect().Count == 0 && ene2.DataWrites.Count == 0 && world3.WritesTo(112) == 0);
		World world4 = new World(Info(Mod("TEAMGROUP", "FF3D532G7200HC34A", 34)));
		Ene ene3 = world4.Add(113, Ene.Xt(0));
		t.Check("xtreem/not-on-ddr5", world4.Detect().Count == 0 && ene3.DataWrites.Count == 0 && world4.WritesTo(113) == 0);
		World world5 = new World(TeamDdr4());
		world5.Add(113, Ene.Xt(0));
		eneDramDevice = world5.Detect().OfType<EneDramDevice>().SingleOrDefault();
		t.Check("xtreem/pre-remapped-bound", eneDramDevice != null && eneDramDevice.Address == 113 && eneDramDevice.LedCount == 15);
		EneDirectPolicy eneDirectPolicy = new EneDirectPolicy(57600, 15, xtreem: true);
		t.Check("xtreem/policy-positive", eneDirectPolicy.AllowsBatch(Pair(57376, SmbusOp.WriteByteData(1, 1))) && eneDirectPolicy.AllowsBatch(Pair(57391, SmbusOp.WriteByteData(1, 1))) && eneDirectPolicy.AllowsBatch(Pair(57642, SmbusOp.WriteBlockData(3, new byte[3]))));
		t.Check("xtreem/policy-refusals", !eneDirectPolicy.AllowsBatch(Pair(57377, SmbusOp.WriteByteData(1, 1))) && !eneDirectPolicy.AllowsBatch(Pair(57391, SmbusOp.WriteByteData(1, 160))) && !eneDirectPolicy.AllowsBatch(Pair(57645, SmbusOp.WriteBlockData(3, new byte[3]))) && !eneDirectPolicy.AllowsBatch(Pair(58112, SmbusOp.WriteBlockData(3, new byte[3]))) && !eneDirectPolicy.AllowsBatch(Pair(32800, SmbusOp.WriteByteData(1, 1))));
		EneRemapPolicy xtreem = EneRemapPolicy.Xtreem;
		t.Check("xtreem/remap-policy", xtreem.AllowsBatch(R(1, 226)) && !xtreem.AllowsBatch(R(0, 160)) && !xtreem.AllowsBatch(R(1, 224)) && !EneRemapPolicy.Instance.AllowsBatch(R(1, 226)));
		static SmbusOp[] Pair(ushort reg, SmbusOp data)
		{
			return new SmbusOp[2]
			{
				EneDram.Pointer(reg),
				data
			};
		}
		static SmbusOp[] R(byte s, byte v)
		{
			return new SmbusOp[4]
			{
				EneDram.Pointer(57592),
				SmbusOp.WriteByteData(1, s),
				EneDram.Pointer(57593),
				SmbusOp.WriteByteData(1, v)
			};
		}
	}

	private static void FastMotion(RgbTest t)
	{
		(string, SmbiosInfo, byte, Ene, ushort)[] array = new (string, SmbiosInfo, byte, Ene, ushort)[6]
		{
			("ddr4-gen1", GskillDdr4(), 114, new Ene("DIMM_LED-0102", 5, 0, 5), 32768),
			("ddr5-gen2", OwnerVColor(), 113, new Ene("AUDA0-E6K5-0101", 8, 0, 5), 33024),
			("ddr5-ten-leds", OwnerVColor(), 115, new Ene("AUDA0-E6K5-0101", 10, 0, 5), 33024),
			("xtreem-fifteen-leds", TeamDdr4(), 112, Ene.Xt(0), 57600),
			("crasx77-gen1", CrasXSingleton(), 119, new Ene("DIMM_LED-0102", 5, 0, 5), 32768),
			("crasx77-gen2", CrasXSingleton(), 119, new Ene("AUDA0-E6K5-0101", 8, 0, 5), 33024)
		};
		string row2;
		int ok2;
		World world;
		EneDramDevice eneDramDevice;
		bool flag;
		int callCount;
		string text;
		Ene e;
		(string Row, SmbiosInfo Info, byte Addr, Ene Model, ushort Base) c;
		for (int i = 0; i < array.Length; t.Check(row2, (byte)ok2 != 0), world.Clock.Advance(999L), eneDramDevice.Apply(Frame(32L, Enumerable.Repeat(new Rgb8(112, 0, 48), eneDramDevice.LedCount).ToArray())), flag = world.Backend.CallCount == callCount, world.Clock.Advance(1L), eneDramDevice.Apply(Frame(33L, Enumerable.Repeat(new Rgb8(112, 0, 48), eneDramDevice.LedCount).ToArray())), t.Check(text + "sliding-window-boundary-and-retry", flag && eneDramDevice.MotionStats.ColourComplete == 31 && Enumerable.Range(0, eneDramDevice.LedCount).All((int k) => e.Colour(k, c.Base) == "703000")), t.Check(text + "address-save-and-remap-boundaries-preserved", world.OnlyAddresses((byte a) => a == c.Addr) && world.Backend.DeniedCount == 0 && e.DataWrites.All(((int Reg, byte[] Data) x) =>
		{
			int item7 = x.Reg;
			bool flag4 = (((uint)(item7 - 33016) <= 1u || (uint)(item7 - 57592) <= 1u) ? true : false);
			bool flag5 = !flag4;
			if (flag5)
			{
				int item8 = x.Reg;
				bool flag6 = ((item8 == 32928 || item8 == 57391) ? true : false);
				flag5 = !flag6 || !((IEnumerable<byte>)x.Data).Contains((byte)170);
			}
			return flag5;
		})), i++)
		{
			c = array[i];
			world = new World(c.Info);
			e = world.Add(c.Addr, c.Model);
			eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
			SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)eneDramDevice.Port;
			world.Clock.Advance(2000L);
			world.Backend.ResetCounters();
			world.Mutex.ResetCounters();
			e.DataWrites.Clear();
			for (int j = 0; j < 30; j++)
			{
				eneDramDevice.Apply(Frame(j + 1, Enumerable.Repeat(new Rgb8((byte)(16 + j), 0, 48), eneDramDevice.LedCount).ToArray()));
			}
			text = "motion30/" + c.Row + "/";
			string row = text + "first-window-thirty-complete";
			int ok;
			if (eneDramDevice.Caps.StreamMaxFps == 30 && smbusDeviceHandle.Caps.StreamMaxFps == 30)
			{
				EneDramDevice.MotionCounts motionStats = eneDramDevice.MotionStats;
				if (motionStats.ChangedAttempts == 30 && motionStats.ColourComplete == 30 && motionStats.ColourIncomplete == 0L && Enumerable.Range(0, eneDramDevice.LedCount).All((int k) => e.Colour(k, c.Base) == "2D3000") && smbusDeviceHandle.Rate.Dropped == 0)
				{
					ok = ((smbusDeviceHandle.FramesDropped == 0) ? 1 : 0);
					goto IL_02c2;
				}
			}
			ok = 0;
			goto IL_02c2;
			IL_02c2:
			t.Check(row, (byte)ok != 0, "complete=" + eneDramDevice.MotionStats.ColourComplete + " raw_drops=" + smbusDeviceHandle.Rate.Dropped);
			if (c.Model.IsXtreem)
			{
				t.Check(text + "initialization-fits-bounded-governor", world.Mutex.AcquireCalls == 241 && world.Backend.CallCount == 904 && eneDramDevice.BlockState == "single");
			}
			callCount = world.Backend.CallCount;
			int acquireCalls = world.Mutex.AcquireCalls;
			eneDramDevice.Apply(Frame(31L, Enumerable.Repeat(new Rgb8(112, 0, 48), eneDramDevice.LedCount).ToArray()));
			row2 = text + "thirty-first-refused-before-mutex-or-wire";
			if (world.Backend.CallCount == callCount && world.Mutex.AcquireCalls == acquireCalls)
			{
				EneDramDevice.MotionCounts motionStats = eneDramDevice.MotionStats;
				if (motionStats.ColourComplete == 30 && motionStats.ColourIncomplete == 1 && motionStats.LastResult == TxResult.RateLimited && smbusDeviceHandle.FramesDropped == 1 && smbusDeviceHandle.Health == DeviceHealthState.Active)
				{
					ok2 = (Enumerable.Range(0, eneDramDevice.LedCount).All((int k) => e.Colour(k, c.Base) == "2D3000") ? 1 : 0);
					continue;
				}
			}
			ok2 = 0;
		}
		(string, int, int, bool, int)[] array2 = new (string, int, int, bool, int)[7]
		{
			("fast-ene-bounded-request", 30, 999, true, 242),
			("other-fast-default", 30, 0, true, 240),
			("legacy-fifteen", 15, 2, true, 120),
			("legacy-four", 4, 2, true, 32),
			("low-one", 1, 2, true, 32),
			("non-ram", 30, 2, true, 240),
			("identity", 30, 2, false, 100)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, int, int, bool, int) tuple = array2[i];
			string item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			bool item4 = tuple.Item4;
			int item5 = tuple.Item5;
			World world2 = new World(OwnerVColor());
			world2.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			world2.Detect();
			RgbDeviceCaps caps = new RgbDeviceCaps((!(item == "non-ram")) ? RgbClass.SmbusRam : RgbClass.UsbDirect, RgbHwModes.None, item2, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
			SmbusDeviceHandle smbusDeviceHandle2 = world2.Bus.Bind(113, EneIdentityPolicy.Instance, caps, "rate-fixture:" + item);
			if (item4)
			{
				smbusDeviceHandle2.Promote(new EneDirectPolicy(33024, 8), item3);
			}
			world2.Backend.ResetCounters();
			bool flag2 = true;
			byte value;
			for (int num = 0; num < item5; num++)
			{
				flag2 &= smbusDeviceHandle2.ReadByteData(160, out value) == TxResult.Ok;
			}
			TxResult txResult = smbusDeviceHandle2.ReadByteData(160, out value);
			t.Check("motion30/raw-governor/" + item, flag2 && txResult == TxResult.RateLimited && world2.Backend.CallCount == item5 && smbusDeviceHandle2.Health != DeviceHealthState.Disabled && smbusDeviceHandle2.FramesDropped == 0);
		}
		(int, int)[] array3 = new (int, int)[3]
		{
			(2, 1),
			(4, 1),
			(4, 2)
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(int, int) tuple2 = array3[i];
			int item6 = tuple2.Item1;
			int costPerOp = tuple2.Item2;
			World w = new World(OwnerVColor());
			byte[] addresses = new byte[4] { 113, 115, 116, 118 }.Take(item6).ToArray();
			byte[] array4 = addresses;
			foreach (byte addr in array4)
			{
				w.Add(addr, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			}
			EneDramDevice[] array5 = w.Detect().OfType<EneDramDevice>().ToArray();
			EneDramDevice[] array6 = array5;
			for (int num2 = 0; num2 < array6.Length; num2++)
			{
				array6[num2].Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 32, 48), 8).ToArray()));
			}
			w.Clock.Advance(1000L);
			array6 = array5;
			for (int num2 = 0; num2 < array6.Length; num2++)
			{
				array6[num2].Apply(Frame(2L, Enumerable.Repeat(new Rgb8(32, 48, 64), 8).ToArray()));
			}
			w.Clock.Advance(2000L);
			w.Backend.ResetCounters();
			w.Backend.OnXfer = (int _) =>
			{
				w.Clock.Advance(costPerOp);
			};
			using RgbLane rgbLane = new RgbLane("ene-motion-fixture", w.Clock);
			array6 = array5;
			foreach (EneDramDevice eneDramDevice2 in array6)
			{
				rgbLane.Add(eneDramDevice2);
				rgbLane.SetPacing(eneDramDevice2.Id, RgbEngine.RamPacingMs(eneDramDevice2.Caps.StreamMaxFps), RgbEngine.RamShare(item6));
			}
			long[] baseline = array5.Select((EneDramDevice d) => d.MotionStats.ColourComplete).ToArray();
			long nowMs = w.Clock.NowMs;
			long num3 = 10L;
			while (w.Clock.NowMs < nowMs + 1000)
			{
				Rgb8 element = new Rgb8((byte)(num3 % 200 + 1), (byte)(num3 % 190 + 1), 80);
				array6 = array5;
				foreach (EneDramDevice eneDramDevice3 in array6)
				{
					rgbLane.Publish(eneDramDevice3.Id, Frame(num3, Enumerable.Repeat(element, 8).ToArray()));
				}
				rgbLane.Pump();
				w.Clock.Advance(1L);
				num3++;
			}
			long[] array7 = array5.Select((EneDramDevice d, int num6) => d.MotionStats.ColourComplete - baseline[num6]).ToArray();
			long num4 = w.Clock.NowMs - nowMs;
			int num5 = w.Backend.CallCount * costPerOp;
			string text2 = "motion30/duty/" + item6 + "-dimms-" + costPerOp + "ms-per-op/";
			t.Check(text2 + "cost-limits-actual-completion", array5.Length == item6 && array5.All((EneDramDevice d) => d.BlockState == "multi") && ((costPerOp == 1) ? array7.All((long n) => n >= 28 && n <= 30) : array7.All((long n) => n >= 12 && n <= 16)), "per_device=" + string.Join(",", array7) + " wire_ms=" + num5);
			t.Check(text2 + "total-duty-and-guards-remain-bounded", num5 <= num4 * 50 / 100 + item6 * 4 * costPerOp && array5.All((EneDramDevice d) => ((SmbusDeviceHandle)d.Port).FramesDropped == 0 && d.MotionStats.ColourIncomplete == 0) && rgbLane.Faults == 0L && w.Backend.DeniedCount == 0 && w.OnlyAddresses((byte a) => addresses.Contains(a)));
		}
		RgbPolicy[] array8 = new RgbPolicy[2]
		{
			RgbPolicy.HoldNoLease,
			RgbPolicy.HoldGame
		};
		for (int i = 0; i < array8.Length; i++)
		{
			RgbPolicy policy = array8[i];
			World world3 = new World(OwnerVColor());
			Ene e2 = world3.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
			EneDramDevice eneDramDevice4 = world3.Detect().OfType<EneDramDevice>().Single();
			eneDramDevice4.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 0, 0), 8).ToArray()));
			world3.Clock.Advance(2000L);
			world3.Hold.SetPolicy(policy);
			world3.Backend.ResetCounters();
			using RgbLane rgbLane2 = new RgbLane("ene-held-fixture", world3.Clock);
			rgbLane2.Add(eneDramDevice4);
			rgbLane2.Publish(eneDramDevice4.Id, Frame(2L, Enumerable.Repeat(new Rgb8(32, 0, 0), 8).ToArray()));
			rgbLane2.Pump();
			int callCount2 = world3.Backend.CallCount;
			long colourComplete = eneDramDevice4.MotionStats.ColourComplete;
			rgbLane2.Publish(eneDramDevice4.Id, Frame(2L, Enumerable.Repeat(new Rgb8(48, 0, 0), 8).ToArray()));
			rgbLane2.Pump();
			bool flag3 = rgbLane2.Held == 1 && world3.Backend.CallCount == callCount2 && eneDramDevice4.MotionStats.ColourComplete == colourComplete;
			rgbLane2.Publish(eneDramDevice4.Id, Frame(3L, Enumerable.Repeat(new Rgb8(64, 0, 0), 8).ToArray()));
			rgbLane2.Pump();
			t.Check("motion30/hold/" + policy.ToString() + "-same-revision-and-extra-frame-zero-io", flag3 && world3.Backend.CallCount == callCount2 && eneDramDevice4.MotionStats.ColourComplete == colourComplete && eneDramDevice4.MotionStats.LastResult == TxResult.RateLimited);
			world3.Clock.Advance(1000L);
			rgbLane2.Publish(eneDramDevice4.Id, Frame(3L, Enumerable.Repeat(new Rgb8(64, 0, 0), 8).ToArray()));
			rgbLane2.Pump();
			t.Check("motion30/hold/" + policy.ToString() + "-one-second-retry-still-one-frame", eneDramDevice4.MotionStats.ColourComplete == colourComplete + 1 && Enumerable.Range(0, 8).All((int k) => e2.Colour(k, 33024) == "400000") && eneDramDevice4.Port.Health == DeviceHealthState.Active && rgbLane2.Faults == 0);
		}
	}

	private static void FrameOutcomes(RgbTest t)
	{
		World world = new World(OwnerVColor());
		Ene e = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
		Rgb8[] leds = Enumerable.Repeat(new Rgb8(16, 0, 0), 8).ToArray();
		Rgb8[] leds2 = Enumerable.Repeat(new Rgb8(32, 0, 0), 8).ToArray();
		eneDramDevice.Apply(Frame(1L, leds));
		t.Check("frame-outcome/complete-consumed-once", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
		int callCount = world.Backend.CallCount;
		eneDramDevice.Apply(Frame(2L, leds));
		t.Check("frame-outcome/unchanged-is-distinct-and-no-wire", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedUnchanged && world.Backend.CallCount == callCount);
		world.Clock.Advance(1000L);
		world.Backend.ResetCounters();
		world.Backend.FailAt[7] = TxResult.BusError;
		eneDramDevice.Apply(Frame(3L, leds2));
		t.Check("frame-outcome/accepted-prefix-is-partial", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.Partial && e.Colour(0, 33024) == "200000" && e.Colour(7, 33024) == "100000");
		world.Clock.Advance(1000L);
		world.Backend.ResetCounters();
		eneDramDevice.Apply(Frame(4L, leds2));
		t.Check("frame-outcome/retry-completes-full-colour", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.CompletedChanged && Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == "200000"));
		world.Clock.Advance(1000L);
		world.Backend.ResetCounters();
		Dictionary<int, TxResult> failAt = world.Backend.FailAt;
		TxResult value = (world.Backend.FailAt[2] = TxResult.Busy);
		failAt[1] = value;
		eneDramDevice.Apply(Frame(5L, leds));
		t.Check("frame-outcome/transport-busy-defers-before-colour", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.Deferred && world.Backend.CallCount == 2 && eneDramDevice.MotionStats.LastResult == TxResult.Busy && Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == "200000"));
		eneDramDevice.Apply(null);
		t.Check("frame-outcome/invalid-output-clears-stale-result", eneDramDevice.TakeFrameOutcome() == RgbFrameOutcome.Unknown);
		eneDramDevice.Close();
		eneDramDevice.Apply(Frame(6L, leds));
		t.Eq("frame-outcome/closed-device-is-failed", RgbFrameOutcome.Failed, eneDramDevice.TakeFrameOutcome());
		World world2 = new World(OwnerVColor());
		world2.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice2 = world2.Detect().OfType<EneDramDevice>().Single();
		world2.Clock.Advance(2000L);
		for (int num = 0; num < 30; num++)
		{
			eneDramDevice2.Apply(Frame(num + 1, Enumerable.Repeat(new Rgb8((byte)(num + 1), 0, 0), 8).ToArray()));
		}
		eneDramDevice2.Apply(Frame(31L, leds));
		t.Check("frame-outcome/governor-refusal-defers", eneDramDevice2.TakeFrameOutcome() == RgbFrameOutcome.Deferred && eneDramDevice2.MotionStats.LastResult == TxResult.RateLimited && eneDramDevice2.MotionStats.ColourComplete == 30);
		World world3 = new World(OwnerVColor());
		world3.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice3 = world3.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice3.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 32, 48), 8).ToArray()));
		world3.Clock.Advance(1000L);
		world3.Backend.ResetCounters();
		world3.Backend.FailAt[6] = TxResult.BusError;
		eneDramDevice3.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(32, 48, 64), 8).ToArray()));
		t.Eq("frame-outcome/failed-block-verification-is-partial", RgbFrameOutcome.Partial, eneDramDevice3.TakeFrameOutcome());
	}

	private static void MotionEvidence(RgbTest t)
	{
		World world = new World(OwnerVColor());
		Ene e = world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice = world.Detect().OfType<EneDramDevice>().Single();
		Rgb8 element = new Rgb8(16, 0, 0);
		Rgb8 element2 = new Rgb8(32, 0, 0);
		eneDramDevice.Apply(Frame(1L, Enumerable.Repeat(element, 8).ToArray()));
		int callCount = world.Backend.CallCount;
		eneDramDevice.Apply(Frame(2L, Enumerable.Repeat(element, 8).ToArray()));
		EneDramDevice.MotionCounts motionStats = eneDramDevice.MotionStats;
		t.Check("motion-evidence/unchanged-apply-is-not-colour-completion", motionStats.ChangedAttempts == 1 && motionStats.UnchangedSkips == 1 && motionStats.ColourComplete == 1 && motionStats.ColourIncomplete == 0L && motionStats.ColourBatchesOk == 4 && world.Backend.CallCount == callCount);
		world.Clock.Advance(1000L);
		world.Backend.ResetCounters();
		world.Backend.FailAt[7] = TxResult.BusError;
		eneDramDevice.Apply(Frame(3L, Enumerable.Repeat(element2, 8).ToArray()));
		motionStats = eneDramDevice.MotionStats;
		t.Check("motion-evidence/partly-written-frame-is-incomplete", motionStats.ColourComplete == 1 && motionStats.ColourIncomplete == 1 && motionStats.ColourBatchesOk == 5 && motionStats.LastResult == TxResult.BusError && e.Colour(0, 33024) == "200000" && e.Colour(7, 33024) == "100000" && eneDramDevice.Port.Health == DeviceHealthState.Active);
		world.Clock.Advance(1000L);
		world.Backend.ResetCounters();
		eneDramDevice.Apply(Frame(4L, Enumerable.Repeat(element2, 8).ToArray()));
		motionStats = eneDramDevice.MotionStats;
		t.Check("motion-evidence/partial-retry-counts-only-full-completion", motionStats.ColourComplete == 2 && motionStats.ColourIncomplete == 1 && motionStats.LastResult == TxResult.Ok && Enumerable.Range(0, 8).All((int k) => e.Colour(k, 33024) == "200000"));
		RgbSelftestRunner.Capture.Clear();
		callCount = world.Backend.CallCount;
		world.Clock.Advance(60001L);
		eneDramDevice.Apply(Frame(5L, Enumerable.Repeat(element2, 8).ToArray()));
		string text = RgbSelftestRunner.Capture.Lines.SingleOrDefault((string l) => l.Contains("ene motion device=", StringComparison.Ordinal));
		t.Check("motion-evidence/bounded-log-reports-protocol-not-led-fps", text != null && text.Contains("colour_complete=2 colour_incomplete=1", StringComparison.Ordinal) && text.Contains("unchanged_skips=2", StringComparison.Ordinal) && text.Contains("completed_changed_hz=", StringComparison.Ordinal) && text.Contains("policy_cap=30 evidence=software_protocol_completion", StringComparison.Ordinal) && world.Backend.CallCount == callCount);
		for (int num = 0; num < 100; num++)
		{
			eneDramDevice.Apply(Frame(6 + num, Enumerable.Repeat(element2, 8).ToArray()));
		}
		t.Check("motion-evidence/no-per-apply-log-or-extra-io", RgbSelftestRunner.Capture.Count("ene motion device=") == 1 && world.Backend.CallCount == callCount);
		world.Clock.Advance(60000L);
		eneDramDevice.Apply(Frame(107L, Enumerable.Repeat(element2, 8).ToArray()));
		t.Check("motion-evidence/next-window-excludes-earlier-completions", RgbSelftestRunner.Capture.Count("ene motion device=") == 2 && RgbSelftestRunner.Capture.Lines.Last().Contains("colour_complete=0 colour_incomplete=0", StringComparison.Ordinal) && RgbSelftestRunner.Capture.Lines.Last().Contains("completed_changed_hz=0.000", StringComparison.Ordinal) && world.Backend.CallCount == callCount);
		World world2 = new World(OwnerVColor());
		Ene ve = world2.Add(115, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		EneDramDevice eneDramDevice2 = world2.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice2.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 32, 48), 8).ToArray()));
		world2.Clock.Advance(1000L);
		world2.Backend.ResetCounters();
		world2.Backend.FailAt[6] = TxResult.BusError;
		eneDramDevice2.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(32, 48, 64), 8).ToArray()));
		int ok;
		if (eneDramDevice2.BlockState == "single")
		{
			motionStats = eneDramDevice2.MotionStats;
			ok = ((motionStats.ColourComplete == 1 && motionStats.ColourIncomplete == 1 && motionStats.LastResult == TxResult.BusError) ? 1 : 0);
		}
		else
		{
			ok = 0;
		}
		t.Check("motion-evidence/readback-io-failure-not-complete", (byte)ok != 0);
		world2.Clock.Advance(1000L);
		world2.Backend.ResetCounters();
		eneDramDevice2.Apply(Frame(3L, Enumerable.Repeat(new Rgb8(32, 48, 64), 8).ToArray()));
		motionStats = eneDramDevice2.MotionStats;
		t.Check("motion-evidence/readback-failure-retry-complete", motionStats.ColourComplete == 2 && motionStats.ColourIncomplete == 1 && motionStats.LastResult == TxResult.Ok && Enumerable.Range(0, 8).All((int k) => ve.Colour(k, 33024) == "204030"));
		World world3 = new World(OwnerVColor());
		Ene re = world3.Add(116, new Ene("AUDA0-E6K5-0101", 8, 0, 5)
		{
			MaxBlock = 3
		});
		EneDramDevice eneDramDevice3 = world3.Detect().OfType<EneDramDevice>().Single();
		eneDramDevice3.Apply(Frame(1L, Enumerable.Repeat(new Rgb8(16, 32, 48), 8).ToArray()));
		world3.Clock.Advance(1000L);
		eneDramDevice3.Apply(Frame(2L, Enumerable.Repeat(new Rgb8(32, 48, 64), 8).ToArray()));
		int ok2;
		if (eneDramDevice3.BlockState == "single")
		{
			motionStats = eneDramDevice3.MotionStats;
			if (motionStats.ChangedAttempts == 2 && motionStats.ColourComplete == 2 && motionStats.ColourIncomplete == 0L && motionStats.LastResult == TxResult.Ok)
			{
				ok2 = (Enumerable.Range(0, 8).All((int k) => re.Colour(k, 33024) == "204030") ? 1 : 0);
				goto IL_06d7;
			}
		}
		ok2 = 0;
		goto IL_06d7;
		IL_06d7:
		t.Check("motion-evidence/readback-mismatch-repaired-as-one-completion", (byte)ok2 != 0);
	}

	private static void Refusals(RgbTest t)
	{
		World world = new World(OwnerVColor());
		world.Add(113, new Ene("AUDA0-E6K5-0101", 8, 0, 5));
		SmbusDeviceHandle smbusDeviceHandle = (SmbusDeviceHandle)world.Detect().OfType<EneDramDevice>().Single()
			.Port;
		world.Backend.ResetCounters();
		(string, SmbusBatch, TxResult)[] array = new (string, SmbusBatch, TxResult)[11]
		{
			("v12/apply-aa-is-save", new SmbusBatch(EneDram.Pointer(32928), SmbusOp.WriteByteData(1, 170)), TxResult.SaveRefused),
			("v12/mode-register", new SmbusBatch(EneDram.Pointer(32801), SmbusOp.WriteByteData(1, 1)), TxResult.NotPermitted),
			("v12/address-register-on-bound", new SmbusBatch(EneDram.Pointer(33017), SmbusOp.WriteByteData(1, 226)), TxResult.NotPermitted),
			("v12/block-k8-on-8-leds", new SmbusBatch(EneDram.Pointer(33048), SmbusOp.WriteBlockData(3, new byte[3])), TxResult.NotPermitted),
			("v12/block-n4", new SmbusBatch(EneDram.Pointer(33024), SmbusOp.WriteBlockData(3, new byte[4])), TxResult.NotPermitted),
			("v12/colour-apply-802f", new SmbusBatch(EneDram.Pointer(32815), SmbusOp.WriteByteData(1, 1)), TxResult.NotPermitted),
			("v12/byte-to-colour-reg", new SmbusBatch(EneDram.Pointer(33024), SmbusOp.WriteByteData(1, 1)), TxResult.NotPermitted),
			("v12/apply-zero", new SmbusBatch(EneDram.Pointer(32928), SmbusOp.WriteByteData(1, 0)), TxResult.NotPermitted),
			("v12/lone-data-write", new SmbusBatch(SmbusOp.WriteByteData(1, 1)), TxResult.NotPermitted),
			("v12/misaligned-colour", new SmbusBatch(EneDram.Pointer(33025), SmbusOp.WriteBlockData(3, new byte[3])), TxResult.NotPermitted),
			("v12/read-after-promote", new SmbusBatch(EneDram.Pointer(4096), SmbusOp.ReadByteData(129)), TxResult.NotPermitted)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, SmbusBatch, TxResult) tuple = array[i];
			string item = tuple.Item1;
			SmbusBatch item2 = tuple.Item2;
			TxResult item3 = tuple.Item3;
			TxResult txResult = smbusDeviceHandle.Execute(item2, new byte[4]);
			t.Check(item, txResult == item3 && world.Backend.CallCount == 0, txResult.ToString() + " calls " + world.Backend.CallCount);
		}
		t.Eq("v12/positive-direct-entry", TxResult.Ok, smbusDeviceHandle.Execute(EneDram.EnterDirect));
		EneRemapPolicy instance = EneRemapPolicy.Instance;
		t.Check("v12/remap-to-50-refused", !instance.AllowsBatch(R(0, 160)));
		t.Check("v12/remap-to-74-refused", !instance.AllowsBatch(R(0, 232)));
		t.Check("v12/remap-slot-4-refused", !instance.AllowsBatch(R(4, 232)));
		t.Check("v12/remap-slot-target-mismatch-refused", !instance.AllowsBatch(R(1, 224)));
		t.Check("v12/remap-positive-slot-2", instance.AllowsBatch(R(2, 228)));
		t.Check("v12/remap-byte-values", !instance.AllowsWrite(1, SmbusProtocol.ByteData, new byte[1] { 160 }) && instance.AllowsWrite(1, SmbusProtocol.ByteData, new byte[1] { 230 }));
		t.Check("v12/identity-policy-no-data-writes", !EneIdentityPolicy.Instance.AllowsWrite(1, SmbusProtocol.ByteData, new byte[1] { 1 }) && !EneIdentityPolicy.Instance.AllowsWrite(0, SmbusProtocol.WordData, new byte[2] { 128, 160 }) && EneIdentityPolicy.Instance.AllowsWrite(0, SmbusProtocol.WordData, new byte[2] { 16, 0 }));
		t.Eq("v12/pointer-wire-order-high-first", "8020", Convert.ToHexString(EneDram.Pointer(32800).Data));
		static SmbusOp[] R(byte s, byte v)
		{
			return new SmbusOp[4]
			{
				EneDram.Pointer(33016),
				SmbusOp.WriteByteData(1, s),
				EneDram.Pointer(33017),
				SmbusOp.WriteByteData(1, v)
			};
		}
	}
}
