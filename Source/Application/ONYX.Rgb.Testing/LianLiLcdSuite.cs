using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class LianLiLcdSuite : IRgbSelftestSuite
{
	internal sealed class Clock
	{
		public long Now = 5000000L;
	}

	internal sealed class SimLianLi : ILianLiLink, IDisposable
	{
		private readonly Queue<byte[]> _a = new Queue<byte[]>();

		private readonly Queue<byte[]> _b = new Queue<byte[]>();

		private byte[]? _frame;

		private int _frameAt;

		public readonly List<byte[]> Sent = new List<byte[]>();

		public byte[]? Screen;

		public int FramesShown;

		public int Bright = -1;

		public int Mode = -1;

		public bool FailWrites;

		public bool FailControlWrites;

		public bool Mute;

		public bool Ready = true;

		public bool Stray;

		public bool Disposed;

		public string Firmware = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggD();

		private static byte[] A(byte cmd, params byte[] data)
		{
			byte[] array = new byte[64];
			array[0] = 1;
			array[1] = cmd;
			array[5] = (byte)data.Length;
			data.CopyTo(array, 6);
			return array;
		}

		public bool Write(byte[] r)
		{
			if (FailWrites || (FailControlWrites && r[1] == 12))
			{
				return false;
			}
			Sent.Add((byte[])r.Clone());
			if (Stray)
			{
				_a.Enqueue(A(153, 1, 2, 3));
				_b.Enqueue(A(153));
			}
			if (r[0] == 1)
			{
				if (Mute)
				{
					return true;
				}
				if (r[1] == 134)
				{
					_a.Enqueue(A(134, Encoding.ASCII.GetBytes(Firmware)));
					_a.Enqueue(A(134, Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggc())));
				}
				else if (r[1] == 129)
				{
					_a.Enqueue(A(129, 4, 176, 10, 40, 1, 32, 5));
				}
				return true;
			}
			int num = (r[2] << 24) | (r[3] << 16) | (r[4] << 8) | r[5];
			int num2 = (r[6] << 16) | (r[7] << 8) | r[8];
			int num3 = (r[9] << 8) | r[10];
			switch (r[1])
			{
			case 12:
				Mode = r[11];
				Bright = r[12];
				break;
			case 23:
				if (!Mute)
				{
					byte[] array = new byte[1024];
					array[0] = 2;
					array[1] = 23;
					array[10] = 1;
					array[11] = ((!Ready) ? ((byte)1) : ((byte)0));
					_b.Enqueue(array);
				}
				return true;
			case 14:
				if (num2 == 0)
				{
					_frame = new byte[num];
					_frameAt = 0;
				}
				if (_frame == null || _frameAt != num2 * 1013)
				{
					_frame = null;
					return true;
				}
				Array.Copy(r, 11, _frame, _frameAt, num3);
				_frameAt += num3;
				if (_frameAt == num)
				{
					Screen = _frame;
					FramesShown++;
					_frame = null;
				}
				break;
			}
			if (!Mute)
			{
				_b.Enqueue(new byte[4]
				{
					2,
					r[1],
					0,
					0
				});
			}
			return true;
		}

		public byte[]? Read(bool big, int timeoutMs)
		{
			Queue<byte[]> queue = (big ? _b : _a);
			if (queue.Count <= 0)
			{
				return null;
			}
			return queue.Dequeue();
		}

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private sealed class Rig
	{
		public readonly Clock Clock = new Clock();

		public SimLianLi Sim = new SimLianLi();

		public readonly LianLiLcdService Svc;

		public string OpenState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();

		public int Opens;

		public bool Foreign;

		public bool ForeignThrows;

		public Rig()
		{
			Svc = new LianLiLcdService(delegate
			{
				Opens++;
				return (OpenState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? new LianLiOpen(Sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LianLiModel.ByPid(29585)) : new LianLiOpen(null, OpenState, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}, () => Clock.Now, delegate
			{
			}, delegate
			{
				if (!ForeignThrows)
				{
					return Foreign;
				}
				throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggd());
			});
		}

		public RgbLcdDto Do(RgbLcdRequestDto r, out bool ok, out string? err)
		{
			ok = Svc.Handle(r, out var dto, out err);
			return dto;
		}

		public RgbLcdDto Info()
		{
			bool ok;
			string err;
			return Do(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}, out ok, out err);
		}

		public RgbLcdDto Send(string type, byte[] file, out bool ok, out string? err)
		{
			Do(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
				Type = type,
				Size = file.Length
			}, out ok, out err);
			if (!ok)
			{
				return Info();
			}
			int num = 0;
			int num2 = 0;
			while (num < file.Length)
			{
				Do(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
					Seq = num2,
					Data = file.Skip(num).Take(196608).ToArray()
				}, out ok, out err);
				if (!ok)
				{
					return Info();
				}
				num += 196608;
				num2++;
			}
			return Do(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()
			}, out ok, out err);
		}

		public void Run(int n)
		{
			for (int i = 0; i < n; i++)
			{
				Clock.Now += Svc.Pump();
			}
		}
	}

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOE();

	public int Order => 61;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new(string, Action<RgbTest>)[13]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol(), Guard),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eil(), Bytes),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azj(), Validate),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc(), Image),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mp(), Anim),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EeC(), Reconnect),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(), Bright),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), Power),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq(), Stop),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), Idle),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), NotReady),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FFT(), Router),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOe(), Coexist)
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

	internal static byte[] Jpeg(int pad = 3000, int side = 480)
	{
		return RyujinLcdSuite.Jpeg(side, side, 192, pad);
	}

	private static string Hex(byte[] b, int n)
	{
		return BitConverter.ToString(b, 0, n).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
	}

	private static void Coexist(RgbTest t)
	{
		Rig rig = new Rig
		{
			Foreign = true
		};
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(4000), out bool ok, out string err);
		rig.Run(4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOF(), rig.Opens == 0 && rig.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOf();
		RgbLcdDto rgbLcdDto = rig.Info();
		int num;
		if (rgbLcdDto != null && rgbLcdDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt() && rgbLcdDto.Foreign)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && !job.Running)
			{
				num = ((job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu()) ? 1 : 0);
				goto IL_00c0;
			}
		}
		num = 0;
		goto IL_00c0;
		IL_00c0:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Foreign = false;
		rig.Run(3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOG(), rig.Opens == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Foreign = true;
		rig.Run(1);
		rig.Foreign = false;
		rig.Run(3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOg(), rig.Opens == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run(3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOH(), rig.Sim.FramesShown == 1 && rig.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		int count = rig.Sim.Sent.Count;
		rig.Foreign = true;
		rig.Clock.Now += 1000L;
		rig.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOh(), rig.Sim.Disposed && rig.Sim.Sent.Count == count, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run(20);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOI(), rig.Opens == 1 && rig.Sim.Sent.Count == count, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig();
		rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(), out ok, out err);
		rig2.Run(3);
		count = rig2.Sim.Sent.Count;
		rig2.ForeignThrows = true;
		rig2.Clock.Now += 1000L;
		rig2.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOi(), rig2.Sim.Disposed && rig2.Sim.Sent.Count == count && rig2.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Guard(RgbTest t)
	{
		byte[] jpeg = Jpeg(2500);
		List<byte[]> list = new List<byte[]>
		{
			LianLiLcdProtocol.Handshake(),
			LianLiLcdProtocol.Firmware(),
			LianLiLcdProtocol.Available(),
			LianLiLcdProtocol.Control(0),
			LianLiLcdProtocol.Control(100)
		};
		list.AddRange(LianLiLcdProtocol.Frame(jpeg));
		list.AddRange(LianLiLcdProtocol.Frame(Jpeg(153540)));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOJ(), list.All(LianLiLcdProtocol.Allowed), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array3 = LianLiLcdProtocol.Frame(jpeg)[0];
		List<int> list2 = (from x in new byte[32][]
			{
				A(138, new byte[2] { 0, 100 }),
				A(139, new byte[2] { 0, 100 }),
				A(142, Array.Empty<byte>()),
				A(131, new byte[3] { 1, 2, 3 }),
				A(133, new byte[1] { 1 }),
				A(137, new byte[2] { 1, 2 }),
				A(132, Array.Empty<byte>()),
				A(136, Array.Empty<byte>()),
				A(129, new byte[1] { 1 }),
				Mut(LianLiLcdProtocol.Handshake(), 63, 1),
				LianLiLcdProtocol.B(13, 100, 0, new byte[100]),
				Ctl(new byte[8] { 0, 50, 0, 0, 0, 0, 0, 24 }),
				Ctl(new byte[8] { 4, 50, 0, 0, 0, 0, 0, 24 }),
				Ctl(new byte[8] { 5, 50, 0, 0, 0, 0, 0, 24 }),
				Ctl(new byte[8] { 1, 50, 1, 0, 0, 0, 0, 24 }),
				Ctl(new byte[8] { 1, 101, 0, 0, 0, 0, 0, 24 }),
				Ctl(new byte[8] { 1, 50, 0, 0, 0, 0, 0, 0 }),
				Ctl(new byte[8] { 1, 50, 0, 0, 0, 0, 0, 25 }),
				Ctl(new byte[8] { 1, 50, 0, 9, 0, 0, 0, 24 }),
				LianLiLcdProtocol.B(12, 9, 0, new byte[9] { 1, 50, 0, 0, 0, 0, 0, 24, 0 }),
				Mut(array3, 9, 5),
				Mut(array3, 2, 1),
				Mut(LianLiLcdProtocol.Frame(jpeg)[2], 1023, 1),
				LianLiLcdProtocol.B(14, 153601, 0, new byte[1013]),
				LianLiLcdProtocol.B(14, 3000, 5, new byte[1013]),
				Mut(LianLiLcdProtocol.Available(), 20, 1),
				LianLiLcdProtocol.B(23, 1, 0, new byte[1]),
				new byte[65],
				new byte[1025],
				Array.Empty<byte>(),
				Mut(LianLiLcdProtocol.Handshake(), 0, 2),
				LianLiLcdProtocol.B(129, 0, 0, default(ReadOnlySpan<byte>))
			}.Select((byte[] item, int i) => (r: item, i: i))
			where LianLiLcdProtocol.Allowed(x.r)
			select x.i).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOj(), list2.Count == 0 && !LianLiLcdProtocol.Allowed(null), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list2));
		static byte[] A(byte cmd, byte[] data)
		{
			byte[] array4 = LianLiLcdProtocol.A(cmd);
			array4[5] = (byte)data.Length;
			data.CopyTo(array4, 6);
			return array4;
		}
		static byte[] Ctl(byte[] p)
		{
			return LianLiLcdProtocol.B(12, 8, 0, p);
		}
		static byte[] Mut(byte[] array2, int at, byte v)
		{
			byte[] obj = (byte[])array2.Clone();
			obj[at] = v;
			return obj;
		}
	}

	private static void Bytes(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOK(), Hex(LianLiLcdProtocol.Control(55), 19) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOk() && LianLiLcdProtocol.Control(250)[12] == 100, Hex(LianLiLcdProtocol.Control(55), 19));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOL(), Hex(LianLiLcdProtocol.Handshake(), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOl() && LianLiLcdProtocol.Handshake().Length == 64 && Hex(LianLiLcdProtocol.Firmware(), 2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOM() && Hex(LianLiLcdProtocol.Available(), 11) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = Jpeg(2500);
		List<byte[]> list = LianLiLcdProtocol.Frame(array);
		byte[] array2 = list[list.Count - 1];
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FON(), list.Count == (array.Length + 1012) / 1013 && list.All((byte[] r) => r.Length == 1024 && r[1] == 14) && Hex(list[1], 11) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOn() + Hex(new byte[4]
		{
			(byte)(array.Length >> 24),
			(byte)(array.Length >> 16),
			(byte)(array.Length >> 8),
			(byte)array.Length
		}, 4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOO() && ((array2[9] << 8) | array2[10]) == array.Length - 1013 * (list.Count - 1) && list.SelectMany((byte[] r) => r.Skip(11).Take((r[9] << 8) | r[10])).SequenceEqual(array), Hex(list[1], 11) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOo() + array.Length);
		byte[] array3 = new byte[64];
		new byte[13]
		{
			1, 129, 0, 0, 0, 7, 4, 176, 10, 40,
			1, 32, 5
		}.CopyTo(array3, 0);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOP();
		LianLiHandshake? lianLiHandshake = LianLiLcdProtocol.ParseHandshake(array3);
		int num;
		if (lianLiHandshake.HasValue)
		{
			LianLiHandshake valueOrDefault = lianLiHandshake.GetValueOrDefault();
			if (valueOrDefault.FanRpm == 1200 && valueOrDefault.PumpRpm == 2600 && valueOrDefault.TempValid && (double)Math.Abs(valueOrDefault.CoolantC - 32.5f) < 0.01 && !LianLiLcdProtocol.ParseHandshake(new byte[10] { 1, 129, 0, 0, 0, 7, 0, 1, 0, 2 }).HasValue)
			{
				num = ((!LianLiLcdProtocol.ParseHandshake(new byte[10] { 1, 129, 0, 0, 0, 3, 0, 1, 0, 2 }).HasValue) ? 1 : 0);
				goto IL_02b7;
			}
		}
		num = 0;
		goto IL_02b7;
		IL_02b7:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array4 = new byte[64];
		new byte[10] { 1, 134, 0, 0, 0, 4, 49, 46, 55, 0 }.CopyTo(array4, 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOp(), LianLiLcdProtocol.Text(array4, 134) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOQ() && LianLiLcdProtocol.Text(array4, 129) == null && LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 23, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 0
		}).GetValueOrDefault() && LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 23, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 1
		}) == false && !LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 14, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 0
		}).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOq(), LianLiModel.ByPid(29585)?.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OV() && (object)LianLiModel.ByPid(29589) != null && (object)LianLiModel.ByPid(29592) != null && (object)LianLiModel.ByPid(29594) != null && (object)LianLiModel.ByPid(29554) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Validate(RgbTest t)
	{
		byte[] f3 = Jpeg(153600);
		byte[] array = Jpeg(100);
		array[^1] = 0;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOR(), V(Jpeg()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && V(RyujinLcdSuite.Jpeg(320, 240, 192, 100)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw() && V(RyujinLcdSuite.Jpeg(480, 480, 194, 100)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && V(f3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml() && V(array) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && V(null) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), V(f3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + V(array));
		byte[][] array2 = new byte[3][]
		{
			Jpeg(100),
			Jpeg(200),
			Jpeg(300)
		};
		byte[] array3 = LianLiLcdProtocol.Pack(array2, new int[3] { 10, 100, 20000 });
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOr(), LianLiLcdProtocol.ParsePack(array3, out var frames, out var delays, out var reason) && frames.Count == 3 && frames[2].SequenceEqual(array2[2]) && delays.SequenceEqual(new int[3] { 42, 100, 10000 }), reason);
		byte[] array4 = (byte[])array3.Clone();
		array4[3] = 50;
		byte[] p2 = LianLiLcdProtocol.Pack(new byte[2][]
		{
			Jpeg(100),
			RyujinLcdSuite.Jpeg(320, 240, 192, 100)
		}, new int[2] { 100, 100 });
		byte[] array5 = (byte[])array3.Clone();
		array5[4] = 4;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOS(), P(array4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && P(array3[..^1]) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && P(array3.Concat(new byte[1]).ToArray()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && P(p2) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw() && P(array5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL() && P(LianLiLcdProtocol.Pack(Array.Empty<byte[]>(), Array.Empty<int>())) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), P(array4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + P(p2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + P(array5));
		static string P(byte[] p)
		{
			if (!LianLiLcdProtocol.ParsePack(p, out var _, out var _, out var reason2))
			{
				return reason2;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		}
		static string V(byte[]? f2)
		{
			if (!LianLiLcdProtocol.ValidateJpeg(f2, out var reason3))
			{
				return reason3;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		}
	}

	private static void Image(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Sim.Stray = true;
		byte[] array = Jpeg(5000);
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto = rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out ok, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOs();
		int num;
		if (ok)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && job.Running && rgbLcdDto.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
			{
				num = ((rgbLcdDto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()) ? 1 : 0);
				goto IL_0091;
			}
		}
		num = 0;
		goto IL_0091;
		IL_0091:
		t.Check(row, (byte)num != 0, err ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run(3);
		RgbLcdDto rgbLcdDto2 = rig.Info();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOT();
		byte[] screen = rig.Sim.Screen;
		int num2;
		if (screen != null && screen.SequenceEqual(array) && rig.Sim.FramesShown == 1 && rig.Sim.Mode == 1 && rig.Sim.Bright == 100)
		{
			RgbLcdJobDto job2 = rgbLcdDto2.Job;
			if (job2 != null && job2.Ok && !job2.Running && rgbLcdDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbLcdDto2.Model == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OV())
			{
				num2 = ((rgbLcdDto2.Fw == rig.Sim.Firmware) ? 1 : 0);
				goto IL_0175;
			}
		}
		num2 = 0;
		goto IL_0175;
		IL_0175:
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOt() + rig.Sim.FramesShown + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOU() + rgbLcdDto2.Job?.Err + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOu() + rgbLcdDto2.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOV() + rgbLcdDto2.Fw);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOv(), rgbLcdDto2.Coolant == 325 && rgbLcdDto2.PumpRpm == 2600 && rgbLcdDto2.FanRpm == 1200, rgbLcdDto2.Coolant + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgbLcdDto2.PumpRpm);
		rig.Run(20);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOW(), rig.Sim.FramesShown == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOw(), rig.Sim.Sent.All(LianLiLcdProtocol.Allowed) && rig.Sim.Sent.All(delegate(byte[] r)
		{
			bool flag;
			switch (r[1])
			{
			case 131:
			case 133:
			case 138:
			case 139:
			case 142:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			return !flag;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Clock.Now += 2001L;
		int num3 = rig.Sim.Sent.Count((byte[] r) => r[1] == 129);
		rig.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOX(), rig.Sim.Sent.Count((byte[] r) => r[1] == 129) == num3 + 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Foreign = true;
		rig.Clock.Now += 1000L;
		rig.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOx(), rig.Info().Foreign, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok2;
		string err2;
		RgbLcdDto rgbLcdDto3 = rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), RyujinLcdSuite.Jpeg(320, 240, 192, 500), out ok2, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOY(), !ok2 && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw() && rgbLcdDto3.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc() && rig.Sim.FramesShown == 1, err2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Size = 100
		}, out bool ok3, out string err3);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 153601
		}, out bool ok4, out string err4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOy(), !ok3 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm() && !ok4 && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Anim(RgbTest t)
	{
		Rig rig = new Rig();
		byte[][] array = new byte[3][]
		{
			Jpeg(100),
			Jpeg(200),
			Jpeg(300)
		};
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), LianLiLcdProtocol.Pack(array, new int[3] { 100, 100, 100 }), out bool ok, out string err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOZ(), ok && rig.Info().Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mp(), err ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Clock.Now += rig.Svc.Pump();
		int framesShown = rig.Sim.FramesShown;
		List<int> list = new List<int>();
		long now = rig.Clock.Now;
		while (rig.Clock.Now - now < 1000)
		{
			int framesShown2 = rig.Sim.FramesShown;
			int val = rig.Svc.Pump();
			if (rig.Sim.FramesShown != framesShown2)
			{
				list.Add(Array.FindIndex(array, (byte[] f) => f.SequenceEqual(rig.Sim.Screen)));
			}
			rig.Clock.Now += Math.Max(1, val);
		}
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOz();
		int num;
		if (framesShown == 1)
		{
			int count = list.Count;
			if (count >= 9 && count <= 11 && list.Take(4).SequenceEqual(new int[4] { 1, 2, 0, 1 }))
			{
				num = ((rig.Info().Job?.Ok ?? false) ? 1 : 0);
				goto IL_020f;
			}
		}
		num = 0;
		goto IL_020f;
		IL_020f:
		t.Check(row, (byte)num != 0, framesShown + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
		rig.Clock.Now += 60000L;
		int framesShown3 = rig.Sim.FramesShown;
		rig.Clock.Now += rig.Svc.Pump();
		rig.Clock.Now += rig.Svc.Pump();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoA(), rig.Sim.FramesShown - framesShown3 <= 2, (rig.Sim.FramesShown - framesShown3).ToString());
	}

	private static void Reconnect(RgbTest t)
	{
		Rig rig = new Rig();
		byte[] array = Jpeg(4000);
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out bool ok, out string err);
		rig.Run(3);
		int opens = rig.Opens;
		rig.Sim.FailWrites = true;
		rig.OpenState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		rig.Clock.Now += 2001L;
		rig.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foa(), rig.Sim.Disposed && rig.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run(3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoB(), rig.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && rig.Info().Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sim = new SimLianLi();
		rig.OpenState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
		rig.Clock.Now += 3000L;
		rig.Run(1);
		int count = rig.Sim.Sent.Count;
		rig.Run(5);
		int count2 = rig.Sim.Sent.Count;
		rig.Clock.Now += 10000L;
		rig.Run(3);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fob();
		int num;
		if (count == 0 && count2 == 0 && rig.Opens > opens)
		{
			byte[] screen = rig.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig.Sim.Mode == 1)
			{
				num = ((rig.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()) ? 1 : 0);
				goto IL_01c7;
			}
		}
		num = 0;
		goto IL_01c7;
		IL_01c7:
		t.Check(row, (byte)num != 0, count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + count2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoC() + rig.Sim.FramesShown);
		Rig rig2 = new Rig();
		rig2.Sim.Mute = true;
		rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out ok, out err);
		rig2.Run(8);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foc();
		byte[] screen2 = rig2.Sim.Screen;
		t.Check(row2, screen2 != null && screen2.SequenceEqual(array) && rig2.Info().Fw == null && rig2.Sim.Sent.Count((byte[] r) => r[1] == 134) == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig
		{
			OpenState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()
		};
		rig3.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out ok, out err);
		rig3.Run(1);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoD();
		RgbLcdJobDto job = rig3.Info().Job;
		t.Check(row3, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX() && !job.Running && rig3.Info().State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Bright(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 101
		}, out bool ok, out string err);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = -1
		}, out bool ok2, out string err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fod(), !ok && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && !ok2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok3;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 40
		}, out ok3, out err2);
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(), out bool ok4, out err2);
		rig.Run(3);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoE();
		int num;
		RgbLcdJobDto job;
		if (ok3)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() && job.Ok && rig.Sim.Bright == 40 && rig.Sim.Mode == 1 && rig.Sim.FramesShown == 1)
			{
				RgbLcdDto rgbLcdDto2 = rig.Info();
				if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 40)
				{
					job = rgbLcdDto2.Job;
					if (job != null)
					{
						num = (job.Ok ? 1 : 0);
						goto IL_0158;
					}
				}
				num = 0;
				goto IL_0158;
			}
		}
		num = 0;
		goto IL_0158;
		IL_0158:
		t.Check(row, (byte)num != 0, rig.Sim.Bright + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rig.Info().Job?.Err);
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 70
		}, out ok4, out err2);
		rig.Run(2);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foe();
		job = rgbLcdDto3.Job;
		int num2;
		if (job != null && job.Running && rig.Sim.Bright == 70 && rig.Sim.FramesShown == 1)
		{
			job = rig.Info().Job;
			num2 = ((job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() && job.Ok) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Stop(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mk(), LianLiLcdProtocol.Pack(new byte[2][]
		{
			Jpeg(100),
			Jpeg(200)
		}, new int[2] { 50, 50 }), out bool ok, out string err);
		rig.Run(5);
		int framesShown = rig.Sim.FramesShown;
		bool ok2;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()
		}, out ok2, out err);
		rig.Clock.Now += 15000L;
		rig.Run(3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoF(), ok2 && rgbLcdDto.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && rig.Sim.FramesShown == framesShown && rig.Sim.Disposed, framesShown + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rig.Sim.FramesShown);
		Rig rig2 = new Rig();
		rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(100), out ok, out err);
		byte[] array = Jpeg(700);
		bool ok3;
		RgbLcdDto rgbLcdDto2 = rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Data = array
		}, out ok3, out err);
		rig2.Run(3);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Data = RyujinLcdSuite.Jpeg(320, 240, 192, 50)
		}, out bool ok4, out string err2);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fof();
		int num;
		if (ok3 && rgbLcdDto2.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe())
		{
			byte[] screen = rig2.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig2.Sim.FramesShown == 1)
			{
				RgbLcdJobDto job = rig2.Info().Job;
				if (job != null && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oG() && !ok4)
				{
					num = ((err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw()) ? 1 : 0);
					goto IL_0222;
				}
			}
		}
		num = 0;
		goto IL_0222;
		IL_0222:
		t.Check(row, (byte)num != 0, rig2.Info().Job?.Err ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoG());
	}

	private static void Power(RgbTest t)
	{
		Rig rig = new Rig();
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fog();
		int num;
		RgbLcdJobDto job;
		if (ok && err == null)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Running && !job.Ok && rgbLcdDto.Backlight == -1)
			{
				num = ((rig.Sim.Sent.Count == 0) ? 1 : 0);
				goto IL_0089;
			}
		}
		num = 0;
		goto IL_0089;
		IL_0089:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 50
		}, out bool ok2, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoH(), !ok2 && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Run(3);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foh();
		RgbLcdDto rgbLcdDto2 = rig.Info();
		int num2;
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 0 && rgbLcdDto2.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && job.Ok && rig.Sim.Bright == 0 && rig.Sim.Mode == 1 && rig.Sim.FramesShown == 0 && rig.Sim.Sent.Count((byte[] r) => r[1] == 12) == 1)
			{
				num2 = (rig.Sim.Sent.All(LianLiLcdProtocol.Allowed) ? 1 : 0);
				goto IL_0844;
			}
		}
		num2 = 0;
		goto IL_0844;
		IL_01f8:
		string row3;
		int num3;
		t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2;
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Data = Jpeg(100)
		}, out bool ok3, out string err2);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out bool ok4, out string err3);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoJ();
		int num4;
		int framesShown;
		if (!ok3 && !ok4 && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && rig2.Info().Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
		{
			job = rig2.Info().Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && job.Ok)
			{
				num4 = ((rig2.Sim.FramesShown == framesShown) ? 1 : 0);
				goto IL_02fc;
			}
		}
		num4 = 0;
		goto IL_02fc;
		IL_02fc:
		t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 66
		}, out bool ok5, out string err4);
		rig2.Run(3);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foj();
		rgbLcdDto2 = rig2.Info();
		int num5;
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 66 && rgbLcdDto2.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Ok && rig2.Sim.FramesShown == framesShown)
			{
				num5 = ((rig2.Sim.Bright == 66) ? 1 : 0);
				goto IL_0771;
			}
		}
		num5 = 0;
		goto IL_0771;
		IL_03c5:
		string row6;
		int num6;
		t.Check(row6, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig2 = new Rig();
		byte[] array = Jpeg();
		rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out ok5, out err4);
		rig2.Run(3);
		framesShown = rig2.Sim.FramesShown;
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok5, out err4);
		rig2.Run(4);
		row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foi();
		if (rig2.Info().Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oc())
		{
			byte[] screen = rig2.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig2.Sim.FramesShown == framesShown)
			{
				num3 = ((rig2.Sim.Bright == 0) ? 1 : 0);
				goto IL_01f8;
			}
		}
		num3 = 0;
		goto IL_01f8;
		IL_04ae:
		string row7;
		int num7;
		t.Check(row7, (byte)num7 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3;
		rig3.Sim.FailControlWrites = false;
		rig3.Clock.Now += 3000L;
		rig3.Run(3);
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fok();
		int num8;
		if (rig3.Sim.Sent.All((byte[] r) => r[1] != 12))
		{
			job = rig3.Info().Job;
			num8 = ((job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Ok) ? 1 : 0);
		}
		else
		{
			num8 = 0;
		}
		t.Check(row8, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig();
		rig4.OpenState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		rig4.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok5, out err4);
		rig4.Run(1);
		string row9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoL();
		job = rig4.Info().Job;
		t.Check(row9, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig5 = new Rig();
		rig5.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out ok5, out err4);
		rig5.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[50]
		}, out ok5, out err4);
		bool ok6;
		RgbLcdDto rgbLcdDto3 = rig5.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok6, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fol(), !ok6 && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && rgbLcdDto3.Staged == 50 && rig5.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig6 = new Rig();
		rig6.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = -1
		}, out bool ok7, out string err5);
		rig6.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 101
		}, out bool ok8, out string err6);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoM(), !ok7 && !ok8 && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && err6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && rig6.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0771:
		t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig3 = new Rig();
		rig3.Sim.FailControlWrites = true;
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok5, out err4);
		rig3.Run(1);
		row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoK();
		rgbLcdDto2 = rig3.Info();
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == -1)
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw())
			{
				num7 = ((rig3.Sim.Bright == -1) ? 1 : 0);
				goto IL_04ae;
			}
		}
		num7 = 0;
		goto IL_04ae;
		IL_0844:
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdDto rgbLcdDto4 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 43
		}, out ok5, out err4);
		rig.Run(3);
		row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoI();
		if (rgbLcdDto4.Backlight == 0)
		{
			job = rgbLcdDto4.Job;
			if (job != null && job.Running && !job.Ok)
			{
				rgbLcdDto2 = rig.Info();
				if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 43 && rgbLcdDto2.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())
				{
					job = rgbLcdDto2.Job;
					if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Ok && !job.Running && rig.Sim.Bright == 43)
					{
						num6 = ((rig.Sim.FramesShown == 0) ? 1 : 0);
						goto IL_03c5;
					}
				}
			}
		}
		num6 = 0;
		goto IL_03c5;
	}

	private static void Idle(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Run(10);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fom(), rig.Opens == 0 && rig.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Info();
		rig.Run(2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoN(), rig.Opens == 1 && rig.Sim.Sent.Count > 0 && rig.Sim.Sent.All(delegate(byte[] r)
		{
			bool flag = r[0] == 1;
			if (flag)
			{
				byte b = r[1];
				flag = ((b == 129 || b == 134) ? true : false);
			}
			return flag;
		}) && rig.Sim.FramesShown == 0 && rig.Sim.Mode == -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 30
		}, out bool _, out string _);
		rig.Run(2);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fon();
		int num;
		if (rig.Sim.Mode == -1)
		{
			RgbLcdDto rgbLcdDto = rig.Info();
			if (rgbLcdDto != null && rgbLcdDto.Backlight == 30)
			{
				RgbLcdJobDto job = rgbLcdDto.Job;
				if (job != null && job.Ok)
				{
					num = ((!job.Running) ? 1 : 0);
					goto IL_0143;
				}
			}
			num = 0;
		}
		else
		{
			num = 0;
		}
		goto IL_0143;
		IL_0143:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Clock.Now += 15000L;
		rig.Run(1);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoO(), rig.Sim.Disposed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void NotReady(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(), out bool _, out string _);
		rig.Run(3);
		rig.Sim.Ready = false;
		for (int i = 0; i < 3; i++)
		{
			rig.Clock.Now += 10000L;
			rig.Run(1);
		}
		rig.Run(2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foo(), rig.Sim.FramesShown == 2 && rig.Sim.Sent.Count((byte[] r) => r[1] == 12) >= 2 && !rig.Sim.Sent.Any((byte[] r) => r[0] == 1 && r[1] == 142), rig.Sim.FramesShown.ToString());
	}

	private static void Router(RgbTest t)
	{
		Clock clock = new Clock();
		SimLianLi sim = new SimLianLi();
		LianLiLcdService lianli = new LianLiLcdService(() => new LianLiOpen(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), LianLiModel.ByPid(29589)), () => clock.Now, delegate
		{
		});
		RgbLcdService ryujin = new RgbLcdService(() => new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), () => clock.Now, delegate(Action a)
		{
			a();
		});
		string seen = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb();
		int detects = 0;
		RgbLcdRouter rgbLcdRouter = new RgbLcdRouter(ryujin, lianli, delegate
		{
			detects++;
			return seen;
		}, () => clock.Now);
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto, out string err);
		RgbLcdDto dto2;
		string err2;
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
		}, out dto2, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoP(), dto.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() && !flag && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oR() && dto2.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() && rgbLcdRouter.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto _, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fop(), detects == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		seen = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		clock.Now += 5001L;
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto4, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoQ(), dto4.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() && detects == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		seen = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op();
		clock.Now += 5001L;
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto5, out err);
		RgbLcdDto dto6;
		string err3;
		bool flag2 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Data = Jpeg()
		}, out dto6, out err3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Foq(), dto5.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() && !flag2 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr() && dto6.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RgbLcdRouter rgbLcdRouter2 = new RgbLcdRouter(ryujin, lianli, () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), () => clock.Now);
		rgbLcdRouter2.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}, out RgbLcdDto dto7, out err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FoR(), dto7.Family == null && rgbLcdRouter2.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
