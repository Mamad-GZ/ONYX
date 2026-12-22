using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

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

		public string Firmware = "N9,01,HS,SQ,GA2,V3.0C.013,1.5";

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
					_a.Enqueue(A(134, Encoding.ASCII.GetBytes("2025-03-01")));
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

		public string OpenState = "ok";

		public int Opens;

		public bool Foreign;

		public bool ForeignThrows;

		public Rig()
		{
			Svc = new LianLiLcdService(() =>
			{
				Opens++;
				return (!(OpenState == "ok")) ? new LianLiOpen(null, OpenState, "") : new LianLiOpen(Sim, "ok", "", LianLiModel.ByPid(29585));
			}, () => Clock.Now, (Action _) =>
			{
			}, () =>
			{
				if (!ForeignThrows)
				{
					return Foreign;
				}
				throw new IOException("snapshot failed");
			});
		}

		public RgbLcdDto Do(RgbLcdRequestDto r, out bool ok, out string? err)
		{
			ok = Svc.Handle(r, out RgbLcdDto dto, out err);
			return dto;
		}

		public RgbLcdDto Info()
		{
			bool ok;
			string err;
			return Do(new RgbLcdRequestDto
			{
				Act = "info"
			}, out ok, out err);
		}

		public RgbLcdDto Send(string type, byte[] file, out bool ok, out string? err)
		{
			Do(new RgbLcdRequestDto
			{
				Act = "begin",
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
					Act = "part",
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
				Act = "commit"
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

	public string Name => "lianli-lcd";

	public int Order => 61;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		(string, Action<RgbTest>)[] array = new (string, Action<RgbTest>)[13]
		{
			("guard", Guard),
			("bytes", Bytes),
			("validate", Validate),
			("image", Image),
			("anim", Anim),
			("reconnect", Reconnect),
			("bright", Bright),
			("power", Power),
			("stop", Stop),
			("idle", Idle),
			("ready", NotReady),
			("router", Router),
			("coexist", Coexist)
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

	internal static byte[] Jpeg(int pad = 3000, int side = 480)
	{
		return RyujinLcdSuite.Jpeg(side, side, 192, pad);
	}

	private static string Hex(byte[] b, int n)
	{
		return BitConverter.ToString(b, 0, n).Replace("-", " ");
	}

	private static void Coexist(RgbTest t)
	{
		Rig rig = new Rig
		{
			Foreign = true
		};
		rig.Send("jpg", Jpeg(4000), out bool ok, out string err);
		rig.Run(4);
		t.Check("coexist/foreign-prevents-open-and-all-writes", rig.Opens == 0 && rig.Sim.Sent.Count == 0);
		RgbLcdDto rgbLcdDto = rig.Info();
		int ok2;
		if (rgbLcdDto != null && rgbLcdDto.State == "busy" && rgbLcdDto.Foreign)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && !job.Running)
			{
				ok2 = ((job.Err == "device_busy") ? 1 : 0);
				goto IL_00b9;
			}
		}
		ok2 = 0;
		goto IL_00b9;
		IL_00b9:
		t.Check("coexist/busy-status-and-pending-job-fails", (byte)ok2 != 0);
		rig.Foreign = false;
		rig.Run(3);
		t.Check("coexist/first-absence-waits", rig.Opens == 0);
		rig.Foreign = true;
		rig.Run(1);
		rig.Foreign = false;
		rig.Run(3);
		t.Check("coexist/return-resets-quiet-period", rig.Opens == 0);
		rig.Run(3);
		t.Check("coexist/fresh-quiet-period-restores-content", rig.Sim.FramesShown == 1 && rig.Info().State == "ok");
		int count = rig.Sim.Sent.Count;
		rig.Foreign = true;
		rig.Clock.Now += 1000L;
		rig.Run(1);
		t.Check("coexist/active-link-released-without-new-writes", rig.Sim.Disposed && rig.Sim.Sent.Count == count);
		rig.Run(20);
		t.Check("coexist/persistent-conflict-does-not-reopen", rig.Opens == 1 && rig.Sim.Sent.Count == count);
		Rig rig2 = new Rig();
		rig2.Send("jpg", Jpeg(), out ok, out err);
		rig2.Run(3);
		count = rig2.Sim.Sent.Count;
		rig2.ForeignThrows = true;
		rig2.Clock.Now += 1000L;
		rig2.Run(1);
		t.Check("coexist/failed-scan-releases-link-and-stops-writes", rig2.Sim.Disposed && rig2.Sim.Sent.Count == count && rig2.Info().State == "busy");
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
		t.Check("guard/known-reports", list.All(LianLiLcdProtocol.Allowed));
		byte[] r = LianLiLcdProtocol.Frame(jpeg)[0];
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
				Mut(r, 9, 5),
				Mut(r, 2, 1),
				Mut(LianLiLcdProtocol.Frame(jpeg)[2], 1023, 1),
				LianLiLcdProtocol.B(14, 153601, 0, new byte[1013]),
				LianLiLcdProtocol.B(14, 3000, 5, new byte[1013]),
				Mut(LianLiLcdProtocol.Available(), 20, 1),
				LianLiLcdProtocol.B(23, 1, 0, new byte[1]),
				new byte[65],
				new byte[1025],
				Array.Empty<byte>(),
				Mut(LianLiLcdProtocol.Handshake(), 0, 2),
				LianLiLcdProtocol.B(129, 0, 0, default)
			}.Select((byte[] item, int i) => (r: item, i: i))
			where LianLiLcdProtocol.Allowed(x.r)
			select x.i).ToList();
		t.Check("guard/pump-fan-reset-and-malformed-refused", list2.Count == 0 && !LianLiLcdProtocol.Allowed(null), string.Join(",", list2));
		static byte[] A(byte cmd, byte[] data)
		{
			byte[] array = LianLiLcdProtocol.A(cmd);
			array[5] = (byte)data.Length;
			data.CopyTo(array, 6);
			return array;
		}
		static byte[] Ctl(byte[] p)
		{
			return LianLiLcdProtocol.B(12, 8, 0, p);
		}
		static byte[] Mut(byte[] array2, int at, byte v)
		{
			byte[] array = (byte[])array2.Clone();
			array[at] = v;
			return array;
		}
	}

	private static void Bytes(RgbTest t)
	{
		t.Check("bytes/control", Hex(LianLiLcdProtocol.Control(55), 19) == "02 0C 00 00 00 08 00 00 00 00 08 01 37 00 00 00 00 00 18" && LianLiLcdProtocol.Control(250)[12] == 100, Hex(LianLiLcdProtocol.Control(55), 19));
		t.Check("bytes/handshake-firmware", Hex(LianLiLcdProtocol.Handshake(), 6) == "01 81 00 00 00 00" && LianLiLcdProtocol.Handshake().Length == 64 && Hex(LianLiLcdProtocol.Firmware(), 2) == "01 86" && Hex(LianLiLcdProtocol.Available(), 11) == "02 17 00 00 00 00 00 00 00 00 00");
		byte[] array = Jpeg(2500);
		List<byte[]> list = LianLiLcdProtocol.Frame(array);
		byte[] array2 = list[list.Count - 1];
		t.Check("bytes/frame-chunks", list.Count == (array.Length + 1012) / 1013 && list.All((byte[] r) => r.Length == 1024 && r[1] == 14) && Hex(list[1], 11) == "02 0E " + Hex(new byte[4]
		{
			(byte)(array.Length >> 24),
			(byte)(array.Length >> 16),
			(byte)(array.Length >> 8),
			(byte)array.Length
		}, 4) + " 00 00 01 03 F5" && ((array2[9] << 8) | array2[10]) == array.Length - 1013 * (list.Count - 1) && list.SelectMany((byte[] r) => r.Skip(11).Take((r[9] << 8) | r[10])).SequenceEqual(array), Hex(list[1], 11) + " len " + array.Length);
		byte[] array3 = new byte[64];
		new byte[13]
		{
			1, 129, 0, 0, 0, 7, 4, 176, 10, 40,
			1, 32, 5
		}.CopyTo(array3, 0);
		LianLiHandshake? lianLiHandshake = LianLiLcdProtocol.ParseHandshake(array3);
		int ok;
		if (lianLiHandshake.HasValue)
		{
			LianLiHandshake valueOrDefault = lianLiHandshake.GetValueOrDefault();
			if (valueOrDefault.FanRpm == 1200 && valueOrDefault.PumpRpm == 2600 && valueOrDefault.TempValid && (double)Math.Abs(valueOrDefault.CoolantC - 32.5f) < 0.01 && !LianLiLcdProtocol.ParseHandshake(new byte[10] { 1, 129, 0, 0, 0, 7, 0, 1, 0, 2 }).HasValue)
			{
				ok = ((!LianLiLcdProtocol.ParseHandshake(new byte[10] { 1, 129, 0, 0, 0, 3, 0, 1, 0, 2 }).HasValue) ? 1 : 0);
				goto IL_02b2;
			}
		}
		ok = 0;
		goto IL_02b2;
		IL_02b2:
		t.Check("bytes/parse-handshake", (byte)ok != 0);
		byte[] array4 = new byte[64];
		new byte[10] { 1, 134, 0, 0, 0, 4, 49, 46, 55, 0 }.CopyTo(array4, 0);
		t.Check("bytes/parse-firmware-available", LianLiLcdProtocol.Text(array4, 134) == "1.7" && LianLiLcdProtocol.Text(array4, 129) == null && LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 23, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 0
		}) == true && LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 23, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 1
		}) == false && !LianLiLcdProtocol.ParseAvailable(new byte[12]
		{
			2, 14, 0, 0, 0, 0, 0, 0, 0, 0,
			1, 0
		}).HasValue);
		t.Check("bytes/models", LianLiModel.ByPid(29585)?.Name == "Lian Li Galahad II LCD" && (object)LianLiModel.ByPid(29589) != null && (object)LianLiModel.ByPid(29592) != null && (object)LianLiModel.ByPid(29594) != null && (object)LianLiModel.ByPid(29554) == null);
	}

	private static void Validate(RgbTest t)
	{
		byte[] f = Jpeg(153600);
		byte[] array = Jpeg(100);
		array[^1] = 0;
		t.Check("validate/jpeg", V(Jpeg()) == "ok" && V(RyujinLcdSuite.Jpeg(320, 240, 192, 100)) == "bad_dims" && V(RyujinLcdSuite.Jpeg(480, 480, 194, 100)) == "bad_format" && V(f) == "bad_size" && V(array) == "bad_format" && V(null) == "bad_size", V(f) + " " + V(array));
		byte[][] array2 = new byte[3][]
		{
			Jpeg(100),
			Jpeg(200),
			Jpeg(300)
		};
		byte[] array3 = LianLiLcdProtocol.Pack(array2, new int[3] { 10, 100, 20000 });
		t.Check("validate/pack-roundtrip", LianLiLcdProtocol.ParsePack(array3, out List<byte[]> frames, out List<int> delays, out string reason) && frames.Count == 3 && frames[2].SequenceEqual(array2[2]) && delays.SequenceEqual(new int[3] { 42, 100, 10000 }), reason);
		byte[] array4 = (byte[])array3.Clone();
		array4[3] = 50;
		byte[] x = LianLiLcdProtocol.Pack(new byte[2][]
		{
			Jpeg(100),
			RyujinLcdSuite.Jpeg(320, 240, 192, 100)
		}, new int[2] { 100, 100 });
		byte[] array5 = (byte[])array3.Clone();
		array5[4] = 4;
		t.Check("validate/pack-refused", P(array4) == "bad_format" && P(array3[..^1]) == "bad_format" && P(array3.Concat(new byte[1]).ToArray()) == "bad_format" && P(x) == "bad_dims" && P(array5) == "bad_format" && P(LianLiLcdProtocol.Pack(Array.Empty<byte[]>(), Array.Empty<int>())) == "bad_size", P(array4) + " " + P(x) + " " + P(array5));
		static string P(byte[] p)
		{
			if (!LianLiLcdProtocol.ParsePack(p, out List<byte[]> _, out List<int> _, out string reason2))
			{
				return reason2;
			}
			return "ok";
		}
		static string V(byte[]? f2)
		{
			if (!LianLiLcdProtocol.ValidateJpeg(f2, out string reason2))
			{
				return reason2;
			}
			return "ok";
		}
	}

	private static void Image(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Sim.Stray = true;
		byte[] array = Jpeg(5000);
		RgbLcdDto rgbLcdDto = rig.Send("jpg", array, out bool ok, out string err);
		int ok2;
		if (ok)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == "upload" && job.Running && rgbLcdDto.Content == "image")
			{
				ok2 = ((rgbLcdDto.Family == "lianli") ? 1 : 0);
				goto IL_0089;
			}
		}
		ok2 = 0;
		goto IL_0089;
		IL_0089:
		t.Check("image/commit-starts-job", (byte)ok2 != 0, err ?? "");
		rig.Run(3);
		RgbLcdDto rgbLcdDto2 = rig.Info();
		byte[] screen = rig.Sim.Screen;
		int ok3;
		if (screen != null && screen.SequenceEqual(array) && rig.Sim.FramesShown == 1 && rig.Sim.Mode == 1 && rig.Sim.Bright == 100)
		{
			RgbLcdJobDto job = rgbLcdDto2.Job;
			if (job != null && job.Ok && !job.Running && rgbLcdDto2.State == "ok" && rgbLcdDto2.Model == "Lian Li Galahad II LCD")
			{
				ok3 = ((rgbLcdDto2.Fw == rig.Sim.Firmware) ? 1 : 0);
				goto IL_0159;
			}
		}
		ok3 = 0;
		goto IL_0159;
		IL_0159:
		t.Check("image/shown", (byte)ok3 != 0, "shown " + rig.Sim.FramesShown + " job " + rgbLcdDto2.Job?.Err + " state " + rgbLcdDto2.State + " fw " + rgbLcdDto2.Fw);
		t.Check("image/coolant-rpm", rgbLcdDto2.Coolant == 325 && rgbLcdDto2.PumpRpm == 2600 && rgbLcdDto2.FanRpm == 1200, rgbLcdDto2.Coolant + " " + rgbLcdDto2.PumpRpm);
		rig.Run(20);
		t.Check("image/not-resent", rig.Sim.FramesShown == 1);
		t.Check("image/only-allowed-reports", rig.Sim.Sent.All(LianLiLcdProtocol.Allowed) && rig.Sim.Sent.All((byte[] r) =>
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
		}));
		rig.Clock.Now += 2001L;
		int num = Enumerable.Count(rig.Sim.Sent, (byte[] r) => r[1] == 129);
		rig.Run(1);
		t.Check("image/polls-handshake", Enumerable.Count(rig.Sim.Sent, (byte[] r) => r[1] == 129) == num + 1);
		rig.Foreign = true;
		rig.Clock.Now += 1000L;
		rig.Run(1);
		t.Check("image/lconnect-flag", rig.Info().Foreign);
		RgbLcdDto rgbLcdDto3 = rig.Send("jpg", RyujinLcdSuite.Jpeg(320, 240, 192, 500), out bool ok4, out string err2);
		t.Check("image/bad-dims-refused", !ok4 && err2 == "bad_dims" && rgbLcdDto3.Content == "image" && rig.Sim.FramesShown == 1, err2 ?? "");
		rig.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "gif",
			Size = 100
		}, out bool ok5, out string err3);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 153601
		}, out bool ok6, out string err4);
		t.Check("image/stage-refusals", !ok5 && err3 == "bad_type" && !ok6 && err4 == "bad_size");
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
		rig.Send("pack", LianLiLcdProtocol.Pack(array, new int[3] { 100, 100, 100 }), out bool ok, out string err);
		t.Check("anim/commit", ok && rig.Info().Content == "anim", err ?? "");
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
		int ok2;
		if (framesShown == 1)
		{
			int count = list.Count;
			if (count >= 9 && count <= 11 && list.Take(4).SequenceEqual(new int[4] { 1, 2, 0, 1 }))
			{
				ok2 = ((rig.Info().Job?.Ok ?? false) ? 1 : 0);
				goto IL_020b;
			}
		}
		ok2 = 0;
		goto IL_020b;
		IL_020b:
		t.Check("anim/paced-in-order", (byte)ok2 != 0, framesShown + " " + string.Join(",", list));
		rig.Clock.Now += 60000L;
		int framesShown3 = rig.Sim.FramesShown;
		rig.Clock.Now += rig.Svc.Pump();
		rig.Clock.Now += rig.Svc.Pump();
		t.Check("anim/no-burst-after-stall", rig.Sim.FramesShown - framesShown3 <= 2, (rig.Sim.FramesShown - framesShown3).ToString());
	}

	private static void Reconnect(RgbTest t)
	{
		Rig rig = new Rig();
		byte[] array = Jpeg(4000);
		rig.Send("jpg", array, out bool ok, out string err);
		rig.Run(3);
		int opens = rig.Opens;
		rig.Sim.FailWrites = true;
		rig.OpenState = "none";
		rig.Clock.Now += 2001L;
		rig.Run(1);
		t.Check("reconnect/drop-on-failed-write", rig.Sim.Disposed && rig.Info().State == "error");
		rig.Run(3);
		t.Check("reconnect/absent", rig.Info().State == "none" && rig.Info().Content == "image");
		rig.Sim = new SimLianLi();
		rig.OpenState = "ok";
		rig.Clock.Now += 3000L;
		rig.Run(1);
		int count = rig.Sim.Sent.Count;
		rig.Run(5);
		int count2 = rig.Sim.Sent.Count;
		rig.Clock.Now += 10000L;
		rig.Run(3);
		int ok2;
		if (count == 0 && count2 == 0 && rig.Opens > opens)
		{
			byte[] screen = rig.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig.Sim.Mode == 1)
			{
				ok2 = ((rig.Info().State == "ok") ? 1 : 0);
				goto IL_01bb;
			}
		}
		ok2 = 0;
		goto IL_01bb;
		IL_01bb:
		t.Check("reconnect/settles-then-resends", (byte)ok2 != 0, count + " " + count2 + " shown " + rig.Sim.FramesShown);
		Rig rig2 = new Rig();
		rig2.Sim.Mute = true;
		rig2.Send("jpg", array, out ok, out err);
		rig2.Run(8);
		byte[] screen2 = rig2.Sim.Screen;
		t.Check("reconnect/mute-device-still-shows", screen2 != null && screen2.SequenceEqual(array) && rig2.Info().Fw == null && Enumerable.Count(rig2.Sim.Sent, (byte[] r) => r[1] == 134) == 3);
		Rig rig3 = new Rig
		{
			OpenState = "none"
		};
		rig3.Send("jpg", array, out ok, out err);
		rig3.Run(1);
		RgbLcdJobDto job = rig3.Info().Job;
		t.Check("reconnect/no-device-fails-job", job != null && !job.Ok && job.Err == "no_device" && !job.Running && rig3.Info().State == "none");
	}

	private static void Bright(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 101
		}, out bool ok, out string err);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = -1
		}, out bool ok2, out string err2);
		t.Check("bright/range", !ok && err == "bad_value" && !ok2);
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 40
		}, out bool ok3, out err2);
		rig.Send("jpg", Jpeg(), out bool ok4, out err2);
		rig.Run(3);
		int ok5;
		RgbLcdJobDto job;
		if (ok3)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Act == "bright" && job.Ok && rig.Sim.Bright == 40 && rig.Sim.Mode == 1 && rig.Sim.FramesShown == 1)
			{
				RgbLcdDto rgbLcdDto2 = rig.Info();
				if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 40)
				{
					job = rgbLcdDto2.Job;
					if (job != null)
					{
						ok5 = (job.Ok ? 1 : 0);
						goto IL_014e;
					}
				}
				ok5 = 0;
				goto IL_014e;
			}
		}
		ok5 = 0;
		goto IL_014e;
		IL_014e:
		t.Check("bright/applied-with-content", (byte)ok5 != 0, rig.Sim.Bright + " " + rig.Info().Job?.Err);
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 70
		}, out ok4, out err2);
		rig.Run(2);
		job = rgbLcdDto3.Job;
		int ok6;
		if (job != null && job.Running && rig.Sim.Bright == 70 && rig.Sim.FramesShown == 1)
		{
			job = rig.Info().Job;
			ok6 = ((job != null && job.Act == "bright" && job.Ok) ? 1 : 0);
		}
		else
		{
			ok6 = 0;
		}
		t.Check("bright/live-change", (byte)ok6 != 0);
	}

	private static void Stop(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send("pack", LianLiLcdProtocol.Pack(new byte[2][]
		{
			Jpeg(100),
			Jpeg(200)
		}, new int[2] { 50, 50 }), out bool ok, out string err);
		rig.Run(5);
		int framesShown = rig.Sim.FramesShown;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "stop"
		}, out bool ok2, out err);
		rig.Clock.Now += 15000L;
		rig.Run(3);
		t.Check("stop/animation-halts-and-releases", ok2 && rgbLcdDto.Content == "none" && rig.Sim.FramesShown == framesShown && rig.Sim.Disposed, framesShown + " " + rig.Sim.FramesShown);
		Rig rig2 = new Rig();
		rig2.Send("jpg", Jpeg(100), out ok, out err);
		byte[] array = Jpeg(700);
		RgbLcdDto rgbLcdDto2 = rig2.Do(new RgbLcdRequestDto
		{
			Act = "frame",
			Data = array
		}, out bool ok3, out err);
		rig2.Run(3);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "frame",
			Data = RyujinLcdSuite.Jpeg(320, 240, 192, 50)
		}, out bool ok4, out string err2);
		int ok5;
		if (ok3 && rgbLcdDto2.Content == "live")
		{
			byte[] screen = rig2.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig2.Sim.FramesShown == 1)
			{
				RgbLcdJobDto job = rig2.Info().Job;
				if (job != null && job.Err == "replaced" && !ok4)
				{
					ok5 = ((err2 == "bad_dims") ? 1 : 0);
					goto IL_0217;
				}
			}
		}
		ok5 = 0;
		goto IL_0217;
		IL_0217:
		t.Check("stop/live-frame", (byte)ok5 != 0, rig2.Info().Job?.Err ?? "no job");
	}

	private static void Power(RgbTest t)
	{
		Rig rig = new Rig();
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out bool ok, out string err);
		int ok2;
		RgbLcdJobDto job;
		if (ok && err == null)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Act == "power" && job.Running && !job.Ok && rgbLcdDto.Backlight == -1)
			{
				ok2 = ((rig.Sim.Sent.Count == 0) ? 1 : 0);
				goto IL_0084;
			}
		}
		ok2 = 0;
		goto IL_0084;
		IL_0084:
		t.Check("power/no-content-is-pending-until-actual-control", (byte)ok2 != 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 50
		}, out bool ok3, out err);
		t.Check("power/pending-job-cannot-be-replaced", !ok3 && err == "job_busy");
		rig.Run(3);
		RgbLcdDto rgbLcdDto2 = rig.Info();
		int ok4;
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 0 && rgbLcdDto2.Content == "none")
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == "power" && !job.Running && job.Ok && rig.Sim.Bright == 0 && rig.Sim.Mode == 1 && rig.Sim.FramesShown == 0 && Enumerable.Count(rig.Sim.Sent, (byte[] r) => r[1] == 12) == 1)
			{
				ok4 = (rig.Sim.Sent.All(LianLiLcdProtocol.Allowed) ? 1 : 0);
				goto IL_01d7;
			}
		}
		ok4 = 0;
		goto IL_01d7;
		IL_0392:
		int ok5;
		t.Check("power/off-retains-hosted-media-without-black-frame-upload", (byte)ok5 != 0);
		Rig rig2;
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "frame",
			Data = Jpeg(100)
		}, out bool ok6, out string err2);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out bool ok7, out string err3);
		int ok8;
		int framesShown;
		if (!ok6 && !ok7 && err2 == "job_busy" && err3 == "job_busy" && rig2.Info().Content == "image")
		{
			job = rig2.Info().Job;
			if (job != null && job.Act == "power" && !job.Running && job.Ok)
			{
				ok8 = ((rig2.Sim.FramesShown == framesShown) ? 1 : 0);
				goto IL_0488;
			}
		}
		ok8 = 0;
		goto IL_0488;
		IL_0488:
		t.Check("power/off-rejects-late-feeder-and-media-without-blocking-next-on", (byte)ok8 != 0);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 66
		}, out bool ok9, out string err4);
		rig2.Run(3);
		rgbLcdDto2 = rig2.Info();
		int ok10;
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 66 && rgbLcdDto2.Content == "image")
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == "power" && job.Ok && rig2.Sim.FramesShown == framesShown)
			{
				ok10 = ((rig2.Sim.Bright == 66) ? 1 : 0);
				goto IL_053b;
			}
		}
		ok10 = 0;
		goto IL_053b;
		IL_02bf:
		int ok11;
		t.Check("power/on-reports-applied-brightness-only-after-control", (byte)ok11 != 0);
		rig2 = new Rig();
		byte[] array = Jpeg();
		rig2.Send("jpg", array, out ok9, out err4);
		rig2.Run(3);
		framesShown = rig2.Sim.FramesShown;
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out ok9, out err4);
		rig2.Run(4);
		if (rig2.Info().Content == "image")
		{
			byte[] screen = rig2.Sim.Screen;
			if (screen != null && screen.SequenceEqual(array) && rig2.Sim.FramesShown == framesShown)
			{
				ok5 = ((rig2.Sim.Bright == 0) ? 1 : 0);
				goto IL_0392;
			}
		}
		ok5 = 0;
		goto IL_0392;
		IL_05f8:
		int ok12;
		t.Check("power/write-failure-completes-failed-and-never-reports-off", (byte)ok12 != 0);
		Rig rig3;
		rig3.Sim.FailControlWrites = false;
		rig3.Clock.Now += 3000L;
		rig3.Run(3);
		int ok13;
		if (rig3.Sim.Sent.All((byte[] r) => r[1] != 12))
		{
			job = rig3.Info().Job;
			ok13 = ((job != null && job.Act == "power" && !job.Ok) ? 1 : 0);
		}
		else
		{
			ok13 = 0;
		}
		t.Check("power/failed-control-is-not-automatically-replayed", (byte)ok13 != 0);
		Rig rig4 = new Rig
		{
			OpenState = "none"
		};
		rig4.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out ok9, out err4);
		rig4.Run(1);
		job = rig4.Info().Job;
		t.Check("power/missing-device-is-failed-not-off", job != null && job.Act == "power" && !job.Running && !job.Ok && job.Err == "no_device");
		Rig rig5 = new Rig();
		rig5.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out ok9, out err4);
		rig5.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[50]
		}, out ok9, out err4);
		RgbLcdDto rgbLcdDto3 = rig5.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out bool ok14, out err);
		t.Check("power/staging-blocks-control-and-preserves-bytes", !ok14 && err == "job_busy" && rgbLcdDto3.Staged == 50 && rig5.Sim.Sent.Count == 0);
		Rig rig6 = new Rig();
		rig6.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = -1
		}, out bool ok15, out string err5);
		rig6.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 101
		}, out bool ok16, out string err6);
		t.Check("power/invalid-range-has-no-device-io", !ok15 && !ok16 && err5 == "bad_value" && err6 == "bad_value" && rig6.Sim.Sent.Count == 0);
		return;
		IL_053b:
		t.Check("power/on-restores-retained-image-without-reupload", (byte)ok10 != 0);
		rig3 = new Rig();
		rig3.Sim.FailControlWrites = true;
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out ok9, out err4);
		rig3.Run(1);
		rgbLcdDto2 = rig3.Info();
		if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == -1)
		{
			job = rgbLcdDto2.Job;
			if (job != null && job.Act == "power" && !job.Running && !job.Ok && job.Err == "write")
			{
				ok12 = ((rig3.Sim.Bright == -1) ? 1 : 0);
				goto IL_05f8;
			}
		}
		ok12 = 0;
		goto IL_05f8;
		IL_01d7:
		t.Check("power/off-without-content-sends-only-known-control-no-frames", (byte)ok4 != 0);
		RgbLcdDto rgbLcdDto4 = rig.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 43
		}, out ok9, out err4);
		rig.Run(3);
		if (rgbLcdDto4.Backlight == 0)
		{
			job = rgbLcdDto4.Job;
			if (job != null && job.Running && !job.Ok)
			{
				rgbLcdDto2 = rig.Info();
				if (rgbLcdDto2 != null && rgbLcdDto2.Backlight == 43 && rgbLcdDto2.Content == "none")
				{
					job = rgbLcdDto2.Job;
					if (job != null && job.Act == "power" && job.Ok && !job.Running && rig.Sim.Bright == 43)
					{
						ok11 = ((rig.Sim.FramesShown == 0) ? 1 : 0);
						goto IL_02bf;
					}
				}
			}
		}
		ok11 = 0;
		goto IL_02bf;
	}

	private static void Idle(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Run(10);
		t.Check("idle/never-opens-without-reason", rig.Opens == 0 && rig.Sim.Sent.Count == 0);
		rig.Info();
		rig.Run(2);
		t.Check("idle/info-opens-and-reads-only", rig.Opens == 1 && rig.Sim.Sent.Count > 0 && rig.Sim.Sent.All((byte[] r) =>
		{
			bool flag = r[0] == 1;
			if (flag)
			{
				byte b = r[1];
				bool flag2 = ((b == 129 || b == 134) ? true : false);
				flag = flag2;
			}
			return flag;
		}) && rig.Sim.FramesShown == 0 && rig.Sim.Mode == -1);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 30
		}, out bool _, out string _);
		rig.Run(2);
		int ok2;
		if (rig.Sim.Mode == -1)
		{
			RgbLcdDto rgbLcdDto = rig.Info();
			if (rgbLcdDto != null && rgbLcdDto.Backlight == 30)
			{
				RgbLcdJobDto job = rgbLcdDto.Job;
				if (job != null && job.Ok)
				{
					ok2 = ((!job.Running) ? 1 : 0);
					goto IL_013c;
				}
			}
			ok2 = 0;
		}
		else
		{
			ok2 = 0;
		}
		goto IL_013c;
		IL_013c:
		t.Check("idle/bright-without-content-kept-not-sent", (byte)ok2 != 0);
		rig.Clock.Now += 15000L;
		rig.Run(1);
		t.Check("idle/releases-after-hold", rig.Sim.Disposed);
	}

	private static void NotReady(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send("jpg", Jpeg(), out bool _, out string _);
		rig.Run(3);
		rig.Sim.Ready = false;
		for (int i = 0; i < 3; i++)
		{
			rig.Clock.Now += 10000L;
			rig.Run(1);
		}
		rig.Run(2);
		t.Check("ready/three-strikes-reinit", rig.Sim.FramesShown == 2 && Enumerable.Count(rig.Sim.Sent, (byte[] r) => r[1] == 12) >= 2 && !rig.Sim.Sent.Any((byte[] r) => r[0] == 1 && r[1] == 142), rig.Sim.FramesShown.ToString());
	}

	private static void Router(RgbTest t)
	{
		Clock clock = new Clock();
		SimLianLi sim = new SimLianLi();
		LianLiLcdService lianli = new LianLiLcdService(() => new LianLiOpen(sim, "ok", "", LianLiModel.ByPid(29589)), () => clock.Now, (Action _) =>
		{
		});
		RgbLcdService ryujin = new RgbLcdService(() => new RyujinOpen(null, "none", ""), () => clock.Now, (Action a) =>
		{
			a();
		});
		string seen = "lianli";
		int detects = 0;
		RgbLcdRouter rgbLcdRouter = new RgbLcdRouter(ryujin, lianli, () =>
		{
			detects++;
			return seen;
		}, () => clock.Now);
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto, out string err);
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
		}, out RgbLcdDto dto2, out string err2);
		t.Check("router/lianli", dto.Family == "lianli" && !flag && err2 == "use_frame" && dto2.Family == "lianli" && rgbLcdRouter.Family == "lianli");
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto _, out err);
		t.Check("router/detect-cached", detects == 1);
		seen = "none";
		clock.Now += 5001L;
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto4, out err);
		t.Check("router/sticky-through-absence", dto4.Family == "lianli" && detects == 2);
		seen = "ryujin";
		clock.Now += 5001L;
		rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto5, out err);
		bool flag2 = rgbLcdRouter.Handle(new RgbLcdRequestDto
		{
			Act = "frame",
			Data = Jpeg()
		}, out RgbLcdDto dto6, out string err3);
		t.Check("router/ryujin", dto5.Family == "ryujin" && !flag2 && err3 == "bad_request" && dto6.Family == "ryujin");
		RgbLcdRouter rgbLcdRouter2 = new RgbLcdRouter(ryujin, lianli, () => "none", () => clock.Now);
		rgbLcdRouter2.Handle(new RgbLcdRequestDto
		{
			Act = "info"
		}, out RgbLcdDto dto7, out err);
		t.Check("router/none-is-ryujin-path", dto7.Family == null && rgbLcdRouter2.Family == "none");
	}
}
