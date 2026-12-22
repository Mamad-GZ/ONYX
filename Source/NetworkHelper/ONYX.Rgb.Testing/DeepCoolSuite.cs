using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb.Testing;

public sealed class DeepCoolSuite : IRgbSelftestSuite
{
	private sealed class SimDc : IDeepCoolLink, IDisposable
	{
		public readonly List<byte[]> Sent = new List<byte[]>();

		public bool Fail;

		public bool Disposed;

		public bool Write(byte[] r)
		{
			if (Fail)
			{
				return false;
			}
			Sent.Add((byte[])r.Clone());
			return true;
		}

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private sealed class Rig
	{
		public long Now = 1000000L;

		public SimDc Sim = new SimDc();

		public string State = "ok";

		public ushort Pid = 1;

		public bool Se;

		public bool Foreign;

		public int Opens;

		public readonly DeepCoolService Svc;

		public Rig()
		{
			Svc = new DeepCoolService(() =>
			{
				Opens++;
				return (!(State == "ok")) ? new DeepCoolOpen(null, State, "") : new DeepCoolOpen(Sim, "ok", "", DeepCoolModel.ByPid(Pid), Se);
			}, () => Now, (Action a) =>
			{
				a();
			}, () => Foreign);
		}

		public RgbLcdDto Dc(string mode = "temp", float temp = 48f, int usage = 12, bool expectOk = true)
		{
			Svc.Handle(new RgbLcdRequestDto
			{
				Act = "dc",
				Dc = new RgbLcdDcDto
				{
					Mode = mode,
					Temp = temp,
					Usage = usage,
					Power = 65,
					Freq = 4800
				}
			}, out RgbLcdDto dto, out string _);
			return dto;
		}
	}

	private static readonly DeepCoolReading R48 = new DeepCoolReading(48.2f, 12, 65, 4800, "temp");

	public string Name => "deepcool";

	public int Order => 62;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new (string, Action<RgbTest>)[5]
		{
			("models", Models),
			("bytes", Bytes),
			("guard", Guard),
			("service", Service),
			("router", Router)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, action) = array[i];
			try
			{
				action(t);
			}
			catch (Exception ex)
			{
				t.Check(text + "/threw", ok: false, ex.GetType().Name + " " + ex.StackTrace?.Replace(Environment.NewLine, " | "));
			}
		}
	}

	private static string Hex(byte[] r, int n)
	{
		return BitConverter.ToString(r, 0, n).Replace("-", " ");
	}

	private static void Models(RgbTest t)
	{
		t.Check("models/pid-map", K(1) == "Ak" && K(2) == "Ak" && K(3) == "Ak" && K(4) == "Ak" && K(6) == "Ls" && K(8) == "Ag" && K(10) == "Ld" && K(13) == "Lq" && K(15) == "Lq" && K(31) == "Lq" && K(41) == "Lq" && K(44) == "Lq" && K(16) == "AkPro" && K(17) == "AkProF" && K(18) == "AkProF" && K(5) == "-" && K(7) == "-" && K(12) == "-" && K(19) == "-", string.Join(",", from p in Enumerable.Range(1, 45)
			select K((ushort)p)));
		t.Check("models/modes", DeepCoolProtocol.ModeSupported(DeepCoolKind.Ak, "usage") && !DeepCoolProtocol.ModeSupported(DeepCoolKind.Ak, "power") && DeepCoolProtocol.ModeSupported(DeepCoolKind.Ls, "power") && !DeepCoolProtocol.ModeSupported(DeepCoolKind.Ls, "usage") && DeepCoolProtocol.ModeSupported(DeepCoolKind.Ag, "temp") && DeepCoolModel.ByPid(1).SingleValue && !DeepCoolModel.ByPid(10).SingleValue);
		static string K(ushort pid)
		{
			return DeepCoolModel.ByPid(pid)?.Kind.ToString() ?? "-";
		}
	}

	private static void Bytes(RgbTest t)
	{
		t.Check("bytes/ak-init-and-temp", Hex(DeepCoolProtocol.Init(DeepCoolKind.Ak, se: false)[0], 4) == "10 AA 00 00" && Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48), 8) == "10 13 01 00 04 08 00 00", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48), 8));
		byte[] r = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48 with
		{
			Usage = 37,
			Mode = "usage"
		});
		byte[] r2 = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48 with
		{
			Usage = 100,
			Mode = "usage"
		});
		t.Check("bytes/ak-usage-bar", Hex(r, 7) == "10 4C 04 00 03 07 00" && Hex(r2, 7) == "10 4C 0A 01 00 00 00", Hex(r, 7));
		t.Check("bytes/se-no-report-id", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: true, R48), 6) == "00 13 01 00 04 08" && Hex(DeepCoolProtocol.Init(DeepCoolKind.Ak, se: true)[0], 2) == "00 AA");
		t.Check("bytes/ag-two-digits", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48), 6) == "10 13 00 04 08 00" && Hex(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48 with
		{
			Usage = 100,
			Mode = "usage"
		}), 6) == "10 4C 00 09 09 00" && DeepCoolProtocol.Init(DeepCoolKind.Ag, se: false).Count == 0);
		t.Check("bytes/ls-power", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ls, se: false, R48 with
		{
			PowerW = 250,
			Mode = "power"
		}), 6) == "10 4C 01 02 05 00");
		List<byte[]> list = DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false);
		t.Check("bytes/ld-init", list.Count == 2 && Hex(list[0], 9) == "10 68 01 01 02 03 01 70 16" && Hex(list[1], 9) == "10 68 01 01 02 02 00 6E 16", Hex(list[0], 9) + " / " + Hex(list[1], 9));
		t.Check("bytes/ld-status", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48), 18) == "10 68 01 01 0B 01 02 05 00 41 00 42 40 00 00 0C 4C 16", Hex(DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48), 18));
		t.Check("bytes/akpro-status", Hex(DeepCoolProtocol.Status(DeepCoolKind.AkPro, se: false, R48), 18) == "10 68 01 02 0B 01 02 05 00 41 00 42 40 00 00 0C 4D 16");
		t.Check("bytes/akprof-status", Hex(DeepCoolProtocol.Status(DeepCoolKind.AkProF, se: false, R48), 20) == "10 68 01 04 0D 01 02 08 00 41 00 42 40 00 00 0C 12 C0 26 16", Hex(DeepCoolProtocol.Status(DeepCoolKind.AkProF, se: false, R48), 20));
		t.Check("bytes/lq-status", Hex(DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48), 19) == "10 68 01 08 0C 01 02 00 41 00 42 40 00 00 0C 12 C0 21 16", Hex(DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48), 19));
		t.Check("bytes/all-64", DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48).Length == 64 && DeepCoolProtocol.Status(DeepCoolKind.Ak, se: true, R48).Length == 64);
	}

	private static void Guard(RgbTest t)
	{
		List<string> list = new List<string>();
		DeepCoolKind[] values = Enum.GetValues<DeepCoolKind>();
		for (int i = 0; i < values.Length; i++)
		{
			DeepCoolKind deepCoolKind = values[i];
			bool[] array = new bool[2] { false, true };
			foreach (bool flag in array)
			{
				if (flag && deepCoolKind != DeepCoolKind.Ak)
				{
					continue;
				}
				foreach (byte[] item2 in DeepCoolProtocol.Init(deepCoolKind, flag))
				{
					if (!DeepCoolProtocol.Allowed(deepCoolKind, flag, item2))
					{
						list.Add(deepCoolKind.ToString() + ":init");
					}
				}
				string[] array2 = new string[3] { "temp", "usage", "power" };
				foreach (string text in array2)
				{
					if (!DeepCoolProtocol.Allowed(deepCoolKind, flag, DeepCoolProtocol.Status(deepCoolKind, flag, R48 with
					{
						Mode = text,
						Usage = 99,
						PowerW = 999,
						FreqMhz = 9999
					})))
					{
						list.Add(deepCoolKind.ToString() + ":" + text);
					}
				}
			}
		}
		t.Check("guard/every-built-report-allowed", list.Count == 0, string.Join(",", list));
		byte[] array3 = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48);
		byte[] array4 = DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48);
		byte[] item = DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48);
		List<string> list2 = (from x in new (string, DeepCoolKind, bool, byte[])[15]
			{
				("ak-mode", DeepCoolKind.Ak, false, Mut(array3, 1, 153)),
				("ak-digit", DeepCoolKind.Ak, false, Mut(array3, 3, 10)),
				("ak-alarm", DeepCoolKind.Ak, false, Mut(array3, 6, 1)),
				("ak-tail", DeepCoolKind.Ak, false, Mut(array3, 40, 1)),
				("ak-bar0", DeepCoolKind.Ak, false, Mut(array3, 2, 0)),
				("se-mismatch", DeepCoolKind.Ak, true, array3),
				("ld-checksum", DeepCoolKind.Ld, false, Mut(array4, 16, 0)),
				("ld-terminator", DeepCoolKind.Ld, false, Mut(array4, 17, 23)),
				("lq-on-ld", DeepCoolKind.Ld, false, item),
				("ld-on-lq", DeepCoolKind.Lq, false, array4),
				("ld-tail", DeepCoolKind.Ld, false, Mut(array4, 30, 1)),
				("short", DeepCoolKind.Ak, false, array3[..32]),
				("ag-bar", DeepCoolKind.Ag, false, Mut(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48), 2, 1)),
				("ld-init-other", DeepCoolKind.Ld, false, Mut(DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false)[0], 5, 4)),
				("pro-init", DeepCoolKind.AkPro, false, DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false)[0])
			}
			where DeepCoolProtocol.Allowed(x.Item2, x.Item3, x.Item4)
			select x.Item1).ToList();
		t.Check("guard/malformed-refused", list2.Count == 0 && !DeepCoolProtocol.Allowed(DeepCoolKind.Ak, se: false, null), string.Join(",", list2));
		static byte[] Mut(byte[] r, int num, byte v)
		{
			byte[] array5 = (byte[])r.Clone();
			array5[num] = v;
			return array5;
		}
	}

	private static void Service(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string err);
		t.Check("service/info-opens-no-write", dto.Family == "deepcool" && dto.State == "ok" && dto.Model == "DeepCool AK400 DIGITAL" && dto.Kind == "ak" && dto.SysMax == 2 && rig.Sim.Sent.Count == 0, dto.State + " " + dto.Model);
		RgbLcdDto rgbLcdDto = rig.Dc();
		rig.Now += 1000L;
		rig.Dc("usage", 48f, 37);
		t.Check("service/init-once-then-status", rig.Sim.Sent.Count == 3 && rig.Sim.Sent[0][1] == 170 && rig.Sim.Sent[1][1] == 19 && rig.Sim.Sent[2][1] == 76 && rig.Sim.Sent[2][4] == 3 && rig.Sim.Sent[2][5] == 7 && rgbLcdDto.Sys == "ok" && rig.Opens == 1, string.Join(" | ", rig.Sim.Sent.Select((byte[] r) => Hex(r, 6))));
		rig.Dc("power");
		List<byte[]> sent = rig.Sim.Sent;
		t.Check("service/unsupported-mode-shows-temp", sent[sent.Count - 1][1] == 19);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "dc",
			Dc = new RgbLcdDcDto
			{
				Mode = "fan",
				Temp = 40f
			}
		}, out RgbLcdDto dto2, out string err2);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "dc",
			Dc = new RgbLcdDcDto
			{
				Mode = "temp",
				Temp = 40f,
				Usage = 101
			}
		}, out dto2, out string err3);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "dc"
		}, out dto2, out string err4);
		t.Check("service/bad-values", err2 == "bad_value" && err3 == "bad_value" && err4 == "bad_value");
		rig.Sim.Fail = true;
		RgbLcdDto rgbLcdDto2 = rig.Dc();
		rig.Sim = new SimDc();
		rig.Dc();
		int count = rig.Sim.Sent.Count;
		rig.Now += 3000L;
		rig.Dc();
		t.Check("service/drop-reopen-reinit", rgbLcdDto2.State == "error" && count == 0 && rig.Sim.Sent.Count == 2 && rig.Sim.Sent[0][1] == 170 && rig.Opens == 2, rgbLcdDto2.State + " " + count + " " + rig.Sim.Sent.Count);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "stop"
		}, out RgbLcdDto dto3, out err);
		List<byte[]> sent2 = rig.Sim.Sent;
		t.Check("service/stop-idles-and-releases", sent2[sent2.Count - 1][1] == 170 && rig.Sim.Disposed && dto3.Sys == null);
		Rig rig2 = new Rig
		{
			Se = true
		};
		rig2.Dc();
		t.Check("service/se-offset", rig2.Sim.Sent.Count == 2 && rig2.Sim.Sent[0][0] == 0 && rig2.Sim.Sent[0][1] == 170 && rig2.Sim.Sent[1][0] == 0 && rig2.Sim.Sent[1][1] == 19);
		Rig rig3 = new Rig
		{
			Pid = 10
		};
		rig3.Dc();
		rig3.Now += 1000L;
		rig3.Dc();
		t.Check("service/ld-two-init-then-frames", rig3.Sim.Sent.Count == 4 && rig3.Sim.Sent[0][5] == 3 && rig3.Sim.Sent[1][5] == 2 && rig3.Sim.Sent[2][4] == 11 && rig3.Sim.Sent.All((byte[] r) => DeepCoolProtocol.Allowed(DeepCoolKind.Ld, se: false, r)));
		rig3.Svc.Handle(new RgbLcdRequestDto
		{
			Act = "stop"
		}, out dto2, out err);
		t.Check("service/ld-stop-sends-nothing", rig3.Sim.Sent.Count == 4 && rig3.Sim.Disposed);
		RgbLcdDto rgbLcdDto3 = new Rig
		{
			State = "none"
		}.Dc();
		t.Check("service/no-device", rgbLcdDto3.State == "none" && rgbLcdDto3.Sys == "no_device");
		new DeepCoolService(() => new DeepCoolOpen(null, "error", "hid_refused usage up=00FF", DeepCoolModel.ByPid(15)), () => 1000L, (Action a) =>
		{
			a();
		}).Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto4, out err);
		t.Check("service/open-error-keeps-model-and-reason", dto4.State == "error" && dto4.Model == "DeepCool ASSASSIN IV VC VISION" && dto4.Kind == "lq" && dto4.Why == "hid_refused usage up=00FF");
		Rig rig4 = new Rig
		{
			Foreign = true
		};
		t.Check("service/foreign-flag", rig4.Dc().Foreign);
	}

	private static void Router(RgbTest t)
	{
		long now = 1000000L;
		string seen = "deepcool";
		SimDc sim = new SimDc();
		DeepCoolService deepcool = new DeepCoolService(() => new DeepCoolOpen(sim, "ok", "", DeepCoolModel.ByPid(18)), () => now, (Action a) =>
		{
			a();
		});
		LianLiLcdService lianli = new LianLiLcdService(() => new LianLiOpen(null, "none", ""), () => now, (Action _) =>
		{
		});
		RgbLcdService ryujin = new RgbLcdService(() => new RyujinOpen(null, "none", ""), () => now, (Action a) =>
		{
			a();
		});
		RgbLcdRouter rgbLcdRouter = new RgbLcdRouter(ryujin, lianli, () => seen, () => now, deepcool);
		bool flag = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = "CPU",
					Value = "1"
				}
			}
		}, out RgbLcdDto dto, out string err);
		bool flag2 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "dc",
			Dc = new RgbLcdDcDto
			{
				Mode = "temp",
				Temp = 50f,
				Usage = 20,
				Power = 90,
				Freq = 5000
			}
		}, out RgbLcdDto dto2, out string err2);
		t.Check("router/deepcool", ((!flag && err == "use_dc" && dto.Family == "deepcool") & flag2) && dto2.Kind == "akprof" && sim.Sent.Count == 1 && sim.Sent[0][3] == 4);
		bool flag3 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out RgbLcdDto _, out string err3);
		t.Check("router/deepcool-refuses-images", !flag3 && err3 == "bad_request");
		seen = "ryujin";
		now += 5001L;
		bool flag4 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "dc",
			Dc = new RgbLcdDcDto
			{
				Mode = "temp",
				Temp = 50f
			}
		}, out RgbLcdDto dto4, out string err4);
		t.Check("router/dc-on-ryujin-refused", !flag4 && err4 == "bad_request" && dto4.Family == "ryujin" && sim.Sent.Count == 1);
		RgbLcdRouter rgbLcdRouter2 = new RgbLcdRouter(ryujin, lianli, () => "deepcool", () => now);
		rgbLcdRouter2.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto5, out err2);
		t.Check("router/without-service-ignores-deepcool", dto5.Family == null && rgbLcdRouter2.Family == "none");
	}
}
