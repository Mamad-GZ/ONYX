using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

		public string State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();

		public ushort Pid = 1;

		public bool Se;

		public bool Foreign;

		public int Opens;

		public readonly DeepCoolService Svc;

		public Rig()
		{
			Svc = new DeepCoolService(delegate
			{
				Opens++;
				return (State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? new DeepCoolOpen(Sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), DeepCoolModel.ByPid(Pid), Se) : new DeepCoolOpen(null, State, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}, () => Now, delegate(Action a)
			{
				a();
			}, () => Foreign);
		}

		public RgbLcdDto Dc(string mode = "temp", float temp = 48f, int usage = 12, bool expectOk = true)
		{
			Svc.Handle(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ(),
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

	private static readonly DeepCoolReading R48 = new DeepCoolReading(48.2f, 12, 65, 4800, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA();

	public int Order => 62;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new(string, Action<RgbTest>)[5]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFS(), Models),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil(), Bytes),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol(), Guard),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFs(), Service),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFT(), Router)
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
				t.Check(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFt(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.StackTrace?.Replace(Environment.NewLine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
			}
		}
	}

	private static string Hex(byte[] r, int n)
	{
		return BitConverter.ToString(r, 0, n).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
	}

	private static void Models(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFU(), K(1) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFu() && K(2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFu() && K(3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFu() && K(4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFu() && K(6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFV() && K(8) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFv() && K(10) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFW() && K(13) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFw() && K(15) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFw() && K(31) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFw() && K(41) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFw() && K(44) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFw() && K(16) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFX() && K(17) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFx() && K(18) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFx() && K(5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() && K(7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() && K(12) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() && K(19) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from p in Enumerable.Range(1, 45)
			select K((ushort)p)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFY(), DeepCoolProtocol.ModeSupported(DeepCoolKind.Ak, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()) && !DeepCoolProtocol.ModeSupported(DeepCoolKind.Ak, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) && DeepCoolProtocol.ModeSupported(DeepCoolKind.Ls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()) && !DeepCoolProtocol.ModeSupported(DeepCoolKind.Ls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()) && DeepCoolProtocol.ModeSupported(DeepCoolKind.Ag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()) && DeepCoolModel.ByPid(1).SingleValue && !DeepCoolModel.ByPid(10).SingleValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static string K(ushort pid)
		{
			return DeepCoolModel.ByPid(pid)?.Kind.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
		}
	}

	private static void Bytes(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFy(), Hex(DeepCoolProtocol.Init(DeepCoolKind.Ak, se: false)[0], 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFZ() && Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48), 8) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFz(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48), 8));
		byte[] r = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48 with
		{
			Usage = 37,
			Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()
		});
		byte[] r2 = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48 with
		{
			Usage = 100,
			Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()
		});
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfA(), Hex(r, 7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffa() && Hex(r2, 7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfB(), Hex(r, 7));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffb(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ak, se: true, R48), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfC() && Hex(DeepCoolProtocol.Init(DeepCoolKind.Ak, se: true)[0], 2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfD(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffd() && Hex(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48 with
		{
			Usage = 100,
			Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()
		}), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfE() && DeepCoolProtocol.Init(DeepCoolKind.Ag, se: false).Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffe(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ls, se: false, R48 with
		{
			PowerW = 250,
			Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()
		}), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<byte[]> list = DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fff(), list.Count == 2 && Hex(list[0], 9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfG() && Hex(list[1], 9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffg(), Hex(list[0], 9) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + Hex(list[1], 9));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfH(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48), 18) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffh(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48), 18));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfI(), Hex(DeepCoolProtocol.Status(DeepCoolKind.AkPro, se: false, R48), 18) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfJ(), Hex(DeepCoolProtocol.Status(DeepCoolKind.AkProF, se: false, R48), 20) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffj(), Hex(DeepCoolProtocol.Status(DeepCoolKind.AkProF, se: false, R48), 20));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfK(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48), 19) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffk(), Hex(DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48), 19));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfL(), DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48).Length == 64 && DeepCoolProtocol.Status(DeepCoolKind.Ak, se: true, R48).Length == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
				if (flag && deepCoolKind != 0)
				{
					continue;
				}
				foreach (byte[] item2 in DeepCoolProtocol.Init(deepCoolKind, flag))
				{
					if (!DeepCoolProtocol.Allowed(deepCoolKind, flag, item2))
					{
						list.Add(deepCoolKind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffl());
					}
				}
				string[] array2 = new string[3]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM()
				};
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
						list.Add(deepCoolKind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + text);
					}
				}
			}
		}
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfM(), list.Count == 0, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		byte[] array3 = DeepCoolProtocol.Status(DeepCoolKind.Ak, se: false, R48);
		byte[] array4 = DeepCoolProtocol.Status(DeepCoolKind.Ld, se: false, R48);
		byte[] item = DeepCoolProtocol.Status(DeepCoolKind.Lq, se: false, R48);
		List<string> list2 = (from x in new(string, DeepCoolKind, bool, byte[])[15]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffm(), DeepCoolKind.Ak, false, Mut(array3, 1, 153)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfN(), DeepCoolKind.Ak, false, Mut(array3, 3, 10)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffn(), DeepCoolKind.Ak, false, Mut(array3, 6, 1)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfO(), DeepCoolKind.Ak, false, Mut(array3, 40, 1)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffo(), DeepCoolKind.Ak, false, Mut(array3, 2, 0)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfP(), DeepCoolKind.Ak, true, array3),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffp(), DeepCoolKind.Ld, false, Mut(array4, 16, 0)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfQ(), DeepCoolKind.Ld, false, Mut(array4, 17, 23)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffq(), DeepCoolKind.Ld, false, item),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfR(), DeepCoolKind.Lq, false, array4),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffr(), DeepCoolKind.Ld, false, Mut(array4, 30, 1)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfS(), DeepCoolKind.Ak, false, array3[..32]),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffs(), DeepCoolKind.Ag, false, Mut(DeepCoolProtocol.Status(DeepCoolKind.Ag, se: false, R48), 2, 1)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfT(), DeepCoolKind.Ld, false, Mut(DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false)[0], 5, 4)),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fft(), DeepCoolKind.AkPro, false, DeepCoolProtocol.Init(DeepCoolKind.Ld, se: false)[0])
			}
			where DeepCoolProtocol.Allowed(x.Item2, x.Item3, x.Item4)
			select x.Item1).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfU(), list2.Count == 0 && !DeepCoolProtocol.Allowed(DeepCoolKind.Ak, se: false, null), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
		static byte[] Mut(byte[] r, int num, byte v)
		{
			byte[] obj = (byte[])r.Clone();
			obj[num] = v;
			return obj;
		}
	}

	private static void Service(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto, out string err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffu(), dto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() && dto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && dto.Model == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ma() && dto.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfV() && dto.SysMax == 2 && rig.Sim.Sent.Count == 0, dto.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + dto.Model);
		RgbLcdDto rgbLcdDto = rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		rig.Now += 1000L;
		rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml(), 48f, 37);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffv(), rig.Sim.Sent.Count == 3 && rig.Sim.Sent[0][1] == 170 && rig.Sim.Sent[1][1] == 19 && rig.Sim.Sent[2][1] == 76 && rig.Sim.Sent[2][4] == 3 && rig.Sim.Sent[2][5] == 7 && rgbLcdDto.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rig.Opens == 1, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), rig.Sim.Sent.Select((byte[] r) => Hex(r, 6))));
		rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfW();
		List<byte[]> sent = rig.Sim.Sent;
		t.Check(row, sent[sent.Count - 1][1] == 19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ(),
			Dc = new RgbLcdDcDto
			{
				Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Biv(),
				Temp = 40f
			}
		}, out RgbLcdDto dto2, out string err2);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ(),
			Dc = new RgbLcdDcDto
			{
				Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(),
				Temp = 40f,
				Usage = 101
			}
		}, out dto2, out string err3);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ()
		}, out dto2, out string err4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffw(), err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sim.Fail = true;
		RgbLcdDto rgbLcdDto2 = rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		rig.Sim = new SimDc();
		rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		int count = rig.Sim.Sent.Count;
		rig.Now += 3000L;
		rig.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfX(), rgbLcdDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() && count == 0 && rig.Sim.Sent.Count == 2 && rig.Sim.Sent[0][1] == 170 && rig.Opens == 2, rgbLcdDto2.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rig.Sim.Sent.Count);
		rig.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()
		}, out RgbLcdDto dto3, out err);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffx();
		List<byte[]> sent2 = rig.Sim.Sent;
		t.Check(row2, sent2[sent2.Count - 1][1] == 170 && rig.Sim.Disposed && dto3.Sys == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig
		{
			Se = true
		};
		rig2.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfY(), rig2.Sim.Sent.Count == 2 && rig2.Sim.Sent[0][0] == 0 && rig2.Sim.Sent[0][1] == 170 && rig2.Sim.Sent[1][0] == 0 && rig2.Sim.Sent[1][1] == 19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig
		{
			Pid = 10
		};
		rig3.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		rig3.Now += 1000L;
		rig3.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffy(), rig3.Sim.Sent.Count == 4 && rig3.Sim.Sent[0][5] == 3 && rig3.Sim.Sent[1][5] == 2 && rig3.Sim.Sent[2][4] == 11 && rig3.Sim.Sent.All((byte[] r) => DeepCoolProtocol.Allowed(DeepCoolKind.Ld, se: false, r)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig3.Svc.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()
		}, out dto2, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FfZ(), rig3.Sim.Sent.Count == 4 && rig3.Sim.Disposed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdDto rgbLcdDto3 = new Rig
		{
			State = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()
		}.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ffz(), rgbLcdDto3.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && rgbLcdDto3.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		new DeepCoolService(() => new DeepCoolOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGB(), DeepCoolModel.ByPid(15)), () => 1000L, delegate(Action a)
		{
			a();
		}).Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto4, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGA(), dto4.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My() && dto4.Model == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Me() && dto4.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGa() && dto4.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig
		{
			Foreign = true
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGb(), rig4.Dc(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()).Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Router(RgbTest t)
	{
		long now = 1000000L;
		string seen = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA();
		SimDc sim = new SimDc();
		DeepCoolService deepcool = new DeepCoolService(() => new DeepCoolOpen(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), DeepCoolModel.ByPid(18)), () => now, delegate(Action a)
		{
			a();
		});
		LianLiLcdService lianli = new LianLiLcdService(() => new LianLiOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => now, delegate
		{
		});
		RgbLcdService ryujin = new RgbLcdService(() => new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => now, delegate(Action a)
		{
			a();
		});
		RgbLcdRouter rgbLcdRouter = new RgbLcdRouter(ryujin, lianli, () => seen, () => now, deepcool);
		RgbLcdDto dto;
		string err;
		bool flag = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
					Value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
				}
			}
		}, out dto, out err);
		RgbLcdDto dto2;
		string err2;
		bool flag2 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ(),
			Dc = new RgbLcdDcDto
			{
				Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(),
				Temp = 50f,
				Usage = 20,
				Power = 90,
				Freq = 5000
			}
		}, out dto2, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGC(), !flag && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oq() && dto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() && flag2 && dto2.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGc() && sim.Sent.Count == 1 && sim.Sent[0][3] == 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(ok: !rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out RgbLcdDto _, out string err3) && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr(), row: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGD(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		seen = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op();
		now += 5001L;
		t.Check(ok: !rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ(),
			Dc = new RgbLcdDcDto
			{
				Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(),
				Temp = 50f
			}
		}, out RgbLcdDto dto4, out string err4) && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr() && dto4.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() && sim.Sent.Count == 1, row: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGd(), detail: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdRouter rgbLcdRouter2 = new RgbLcdRouter(ryujin, lianli, () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA(), () => now);
		rgbLcdRouter2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto5, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FGE(), dto5.Family == null && rgbLcdRouter2.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
