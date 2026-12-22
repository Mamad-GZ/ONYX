using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class RyujinLcdSuite : IRgbSelftestSuite
{
	internal sealed class Clock
	{
		public long Now = 1000000L;
	}

	internal sealed class SimRyujin : IRyujinLink, IDisposable
	{
		private readonly Clock _clock;

		private readonly Queue<byte[]> _q = new Queue<byte[]>();

		public readonly List<byte[]> Sent = new List<byte[]>();

		public readonly Dictionary<(byte, byte), byte[]> Files = new Dictionary<(byte, byte), byte[]>();

		public int JpgMap = 120;

		public int GifMap = 6;

		public int FreeKb = 5740;

		public int Backlight = 64;

		public int StandbyBacklight = 80;

		public (byte Kind, byte Slot) Shown = (Kind: 20, Slot: 0);

		private (byte Type, byte Slot) _sel;

		private bool _writing;

		private int _size;

		private readonly List<byte> _rx = new List<byte>();

		public int DropAckAt = -1;

		public int Chunks;

		public int StallNext;

		public int ReadCapMs = int.MaxValue;

		public int PauseAtChunk = -1;

		public int PauseMs;

		private long _pauseDue = -1L;

		public readonly string[] SysLabels = new string[4];

		public readonly string[] SysValues = new string[4];

		public int Gen = 2;

		public int Wallpaper = -1;

		public int SysBegins;

		public int SysCommits;

		public int SysTheme = -1;

		public int SysCount;

		public bool Noise;

		public bool Disposed;

		public bool IgnoreBacklight;

		public bool IgnoreStandby;

		public byte? StallOn;

		public SimRyujin(Clock c)
		{
			_clock = c;
		}

		private static byte[] R(params byte[] b)
		{
			byte[] array = new byte[65];
			Array.Copy(b, array, b.Length);
			return array;
		}

		private void Reply(byte[] r)
		{
			if (Noise)
			{
				_q.Enqueue(R(236, 154, 0, 51));
			}
			_q.Enqueue(r);
		}

		public bool Send(byte[] r)
		{
			Sent.Add(r);
			if (StallOn == r[1] && StallNext > 0)
			{
				StallNext--;
				return true;
			}
			switch (r[1])
			{
			case 113:
				Reply(R(236, 113, 1));
				Reply(R(238, 18));
				break;
			case 241:
			{
				byte[] array = R(236, 113, 0, 1);
				BitConverter.GetBytes((Gen == 3) ? 32424 : 16040).CopyTo(array, 4);
				BitConverter.GetBytes(FreeKb).CopyTo(array, 8);
				if (Gen == 3)
				{
					array[12] = 16;
					array[17] = 16;
					BitConverter.GetBytes(JpgMap).CopyTo(array, 18);
					array[22] = 16;
					BitConverter.GetBytes(GifMap).CopyTo(array, 23);
				}
				else
				{
					array[15] = (byte)JpgMap;
					array[17] = (byte)GifMap;
				}
				Reply(array);
				break;
			}
			case 114:
				_sel = (Type: r[3], Slot: r[4]);
				Reply(R(236, 114));
				break;
			case 115:
				if (r[2] == 1)
				{
					if (IsShown(_sel))
					{
						Reply(R(238, 19, 16, 1));
					}
					else
					{
						_writing = true;
						_rx.Clear();
						Reply(R(238, 19, 0, 1));
					}
				}
				else if (r[2] == byte.MaxValue)
				{
					if (_writing && _rx.Count >= _size && _size > 0)
					{
						Files[_sel] = _rx.Take(_size).ToArray();
						SetBit(_sel, on: true);
						FreeKb -= (_size + 1023) / 1024;
					}
					_writing = false;
					Reply(R(238, 19, 0, 255));
				}
				else
				{
					if (r[2] != 3)
					{
						break;
					}
					if (IsShown(_sel))
					{
						Reply((Gen == 3) ? R(238, 19, 0, 3) : R(238, 19, 16, 3));
					}
					else
					{
						if (Files.Remove(_sel, out var value))
						{
							FreeKb += (value.Length + 1023) / 1024;
						}
						SetBit(_sel, on: false);
						Reply(R(238, 19, 0, 3));
					}
				}
				break;
			case 127:
				_size = r[3] | (r[4] << 8) | (r[5] << 16) | (r[6] << 24);
				Reply(R(236, 127, 0, 0, 16));
				break;
			case 93:
				Reply(R(236, 93));
				break;
			case 83:
				if (Gen == 3)
				{
					byte b = r[2];
					SysLabels[b] = Encoding.ASCII.GetString(r, 3, 18).TrimEnd('\0');
					SysValues[b] = Encoding.UTF8.GetString(r, 21, 43).TrimEnd('\0');
					Reply(R(236, 83));
				}
				else
				{
					byte b2 = r[2];
					SysLabels[b2] = Encoding.ASCII.GetString(r, 3, 36).TrimEnd('\0');
					SysValues[b2] = Encoding.UTF8.GetString(r, 39, 25).TrimEnd('\0');
					Reply(R(236, 83));
				}
				break;
			case 82:
				if (Gen == 3)
				{
					if (r[2] == 130)
					{
						SysBegins++;
					}
					else
					{
						SysCommits++;
						SysCount = r[3] + 1;
						SysTheme = 0;
					}
					Reply(R(236, 82));
				}
				else
				{
					SysTheme = r[2];
					SysCount = r[3] + 1;
					Reply(R(236, 82));
				}
				break;
			case 96:
				Wallpaper = r[5];
				Reply(R(236, 96));
				break;
			case 81:
				Shown = (Kind: r[2], Slot: (byte)((r[2] != 20) ? r[4] : 0));
				Reply(R(236, 81));
				break;
			case 220:
			{
				byte[] array2 = R(236, 92, 0);
				array2[7] = (byte)Backlight;
				array2[12] = (byte)StandbyBacklight;
				Reply(array2);
				break;
			}
			case 92:
				if (!IgnoreBacklight)
				{
					Backlight = r[7];
				}
				if (!IgnoreStandby)
				{
					StandbyBacklight = r[12];
				}
				Reply(R(236, 92));
				break;
			}
			return true;
		}

		private bool IsShown((byte Type, byte Slot) s)
		{
			if (Gen != 3 || s.Type != 1)
			{
				(byte Kind, byte Slot) shown = Shown;
				byte item = shown.Kind;
				byte item2 = shown.Slot;
				byte b = RyujinLcdProtocol.KindOf(s.Type);
				byte item3 = s.Slot;
				if (item == b)
				{
					return item2 == item3;
				}
				return false;
			}
			if (Shown.Kind == 31)
			{
				return Wallpaper == s.Slot;
			}
			return false;
		}

		private void SetBit((byte Type, byte Slot) s, bool on)
		{
			int num = 1 << (int)s.Slot;
			if (s.Type == 2)
			{
				GifMap = (on ? (GifMap | num) : (GifMap & ~num));
			}
			else
			{
				JpgMap = (on ? (JpgMap | num) : (JpgMap & ~num));
			}
		}

		public byte[]? Read(int timeoutMs)
		{
			if (_q.Count > 0)
			{
				return _q.Dequeue();
			}
			int num = Math.Min(timeoutMs, ReadCapMs);
			if (_pauseDue >= 0)
			{
				num = (int)Math.Min(num, Math.Max(1L, _pauseDue - _clock.Now));
				_clock.Now += num;
				if (_clock.Now >= _pauseDue)
				{
					_pauseDue = -1L;
					return R(238, 20);
				}
				return null;
			}
			_clock.Now += num;
			return null;
		}

		public bool Bulk(byte[] chunk)
		{
			if (chunk.Length != 4096 || !_writing)
			{
				return false;
			}
			_rx.AddRange(chunk);
			int num = Chunks++;
			if (num == PauseAtChunk)
			{
				_pauseDue = _clock.Now + PauseMs;
			}
			else if (num != DropAckAt)
			{
				Reply(R(238, 20));
			}
			return true;
		}

		public void Dispose()
		{
			Disposed = true;
		}
	}

	private sealed class Rig
	{
		public readonly Clock Clock = new Clock();

		public readonly SimRyujin Sim;

		public readonly RgbLcdService Svc;

		public readonly List<Action> Queue = new List<Action>();

		public RyujinOpen? OpenAs;

		public int Opens;

		public Rig(bool deferred = false, RyujinModel? model = null)
		{
			RyujinModel model2 = model;
			Rig rig = this;
			Sim = new SimRyujin(Clock)
			{
				Gen = (model2?.Gen ?? 2)
			};
			RyujinModel ryujinModel = model2;
			if ((object)ryujinModel != null && ryujinModel.Gen == 3)
			{
				Sim.JpgMap = 3;
				Sim.GifMap = 7;
				Sim.FreeKb = 21880;
			}
			Svc = new RgbLcdService(delegate
			{
				rig.Opens++;
				return rig.OpenAs ?? new RyujinOpen(rig.Sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), model2);
			}, () => rig.Clock.Now, delegate(Action a)
			{
				if (deferred)
				{
					rig.Queue.Add(a);
				}
				else
				{
					a();
				}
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
				byte[] data = file.Skip(num).Take(196608).ToArray();
				Do(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
					Seq = num2,
					Data = data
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
	}

	private sealed class StandbyLink : IRyujinLink, IDisposable
	{
		private readonly Clock _clock;

		private readonly Queue<byte[]> _input = new Queue<byte[]>();

		public readonly List<byte[]> Sent = new List<byte[]>();

		public byte[] Status = RyujinLcdProtocol.Cmd(236, 92);

		public bool RefuseWrite;

		public bool MuteAck;

		public bool IgnoreStandby;

		public bool StaleAfterAck;

		public string? BadStatus;

		private int _reads;

		public StandbyLink(Clock clock)
		{
			_clock = clock;
			for (int i = 3; i < Status.Length; i++)
			{
				Status[i] = (byte)(i * 3);
			}
			Status[7] = 64;
			Status[12] = 80;
		}

		public bool Send(byte[] report)
		{
			Sent.Add((byte[])report.Clone());
			if (report[1] == 220)
			{
				_reads++;
				byte[] array = (byte[])Status.Clone();
				string badStatus = BadStatus;
				if (badStatus != null && (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrP() || _reads > 1))
				{
					if (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrL())
					{
						array = array.Take(20).ToArray();
					}
					else if (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frl())
					{
						array[1] = 97;
					}
					else if (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDV() || ((badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrP()) ? true : false))
					{
						array[12] = 101;
					}
					else if (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iS())
					{
						array[7]++;
					}
					else if (badStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP())
					{
						array[23]++;
					}
				}
				_input.Enqueue(array);
			}
			else if (report[1] == 92)
			{
				if (RefuseWrite)
				{
					return false;
				}
				byte b = Status[12];
				Status = (byte[])report.Clone();
				Status[2] = 0;
				if (IgnoreStandby)
				{
					Status[12] = b;
				}
				if (!MuteAck)
				{
					_input.Enqueue(RyujinLcdProtocol.Cmd(236, 92));
				}
				if (StaleAfterAck)
				{
					byte[] array2 = (byte[])Status.Clone();
					array2[12] = report[12];
					_input.Enqueue(array2);
				}
			}
			return true;
		}

		public byte[]? Read(int timeoutMs)
		{
			if (_input.Count > 0)
			{
				return _input.Dequeue();
			}
			_clock.Now += timeoutMs;
			return null;
		}

		public bool Bulk(byte[] chunk)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggk());
		}

		public void Dispose()
		{
		}
	}

	private sealed class OpenFailureLog : IRgbLogSink
	{
		public readonly List<string> Lines = new List<string>();

		public void Line(string text)
		{
			Lines.Add(text);
		}
	}

	public string Name => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRk();

	public int Order => 60;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Guard(t);
		Validate(t);
		Upload(t);
		Staging(t);
		DeleteShown(t);
		Busy(t);
		Failures(t);
		Sys(t);
		Gen3(t);
		Power(t);
		Standby(t);
	}

	private static void Gen3(RgbTest t)
	{
		try
		{
			Gen3Body(t);
		}
		catch (Exception ex)
		{
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRL(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.StackTrace?.Replace(Environment.NewLine, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
		}
	}

	private static void Gen3Body(RgbTest t)
	{
		RyujinModel m3 = RyujinModel.ByPid(6818);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRl(), m3.Gen == 3 && RyujinModel.ByPid(6874).Gen == 3 && RyujinModel.ByPid(6878).Gen == 3 && RyujinModel.ByPid(7115).Gen == 3 && RyujinModel.ByPid(6536) == RyujinModel.II && (object)RyujinModel.ByPid(6318) == null && m3.Slots == 10 && m3.SysMax == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] r3 = RyujinLcdProtocol.Cmd(236, 113, 0, 1, 168, 126, 0, 0, 120, 85, 0, 0, 16, 0, 0, 0, 0, 16, 3, 2, 0, 0, 16, 63, 2, 0, 0);
		RyujinLcdProtocol.Disk disk = RyujinLcdProtocol.ParseDisk(r3, m3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRM(), (object)disk != null && disk.TotalKb == 32424 && disk.FreeKb == 21880 && disk.JpgMap == 515 && disk.GifMap == 575 && RyujinLcdProtocol.ParseDisk(r3, RyujinModel.II).JpgMap != 515, disk?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRm(), RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Wallpaper3(9)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Wallpaper3(10)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Slideshow3()) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Slideshow3()) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Wallpaper3(1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Play(17, 1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Playlist(17, 1)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Playlist(16, 9)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Select(1, 9)) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Select(1, 9)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Begin(3)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Commit(2)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Begin(4)) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Sys3Begin(1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.SysConfig(1, 2)) && !RyujinLcdProtocol.Allowed(m3, C(new byte[5] { 236, 26, 1, 50, 50 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[3] { 236, 16, 170 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[2] { 236, 130 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[5] { 236, 96, 0, 2, 0 })), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRN(), Hex(RyujinLcdProtocol.Sys3Begin(3), 21) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRn() && Hex(RyujinLcdProtocol.Sys3Commit(3), 27) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRO() && Hex(RyujinLcdProtocol.Sys3Item(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRo()).Skip(21).ToArray(), 7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRP() && Hex(RyujinLcdProtocol.Wallpaper3(9), 6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig = new Rig(deferred: false, m3);
		byte[] array4 = Jpeg(320, 240, 192, 6000);
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto = rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array4, out ok, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRQ();
		int num;
		RgbLcdJobDto job;
		if (ok)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Ok && job.Slot == 9 && rig.Sim.Files[(1, 9)].SequenceEqual(array4) && rig.Sim.Wallpaper == 9 && rig.Sim.Shown.Kind == 31 && rgbLcdDto.Model == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PD() && rgbLcdDto.Gen == 3 && rgbLcdDto.SysMax == 3 && ((uint)rgbLcdDto.Jpg & 0x200u) != 0)
			{
				num = (rig.Sim.Sent.All((byte[] r2) => RyujinLcdProtocol.Allowed(m3, r2)) ? 1 : 0);
				goto IL_04d9;
			}
		}
		num = 0;
		goto IL_04d9;
		IL_04d9:
		t.Check(row, (byte)num != 0, err + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgbLcdDto.Job?.Err);
		bool ok2;
		string err2;
		RgbLcdDto rgbLcdDto2 = rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 5, 3000), out ok2, out err2);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRq();
		job = rgbLcdDto2.Job;
		int num2;
		if (job != null && job.Ok && job.Slot == 9)
		{
			(byte Kind, byte Slot) shown = rig.Sim.Shown;
			byte item = shown.Kind;
			byte item2 = shown.Slot;
			num2 = ((item == 16 && item2 == 9) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 9
		}, out ok2, out err2);
		bool ok3;
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 9
		}, out ok3, out err2);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRR();
		int num3;
		if (ok3)
		{
			job = rgbLcdDto3.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() && job.Ok && !rig.Sim.Files.ContainsKey((1, 9)) && (rgbLcdDto3.Jpg & 0x200) == 0)
			{
				num3 = ((rig.Sim.Shown.Kind == 20) ? 1 : 0);
				goto IL_066a;
			}
		}
		num3 = 0;
		goto IL_066a;
		IL_066a:
		string[] array5 = new string[12]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRr(),
			rgbLcdDto3.Job?.Act,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO(),
			(rgbLcdDto3.Job?.Ok).ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS(),
			rgbLcdDto3.Job?.Err,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRS(),
			rgbLcdDto3.Jpg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC()),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtz(),
			null,
			null,
			null
		};
		(byte, byte) shown2 = rig.Sim.Shown;
		array5[9] = shown2.ToString();
		array5[10] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRs();
		array5[11] = rig.Sim.Wallpaper.ToString();
		t.Check(row3, (byte)num3 != 0, string.Concat(array5));
		rig.Sim.Sent.Clear();
		bool ok4;
		string err3;
		RgbLcdDto rgbLcdDto4 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = Items(4)
		}, out ok4, out err3);
		List<string> values = rig.Sim.Sent.Select((byte[] array3) => array3[1].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + ((array3[1] == 82) ? array3[2].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())).ToList();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRT(), ok4 && rgbLcdDto4.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), values) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRt() && rig.Sim.SysCount == 3 && rig.Sim.SysLabels[2] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRU() && rig.Sim.Shown.Kind == 33, err3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), values));
		rig.Sim.Sent.Clear();
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = Items(4)
		}, out ok2, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRu(), rig.Sim.Sent.Select((byte[] array3) => array3[1]).SequenceEqual(new byte[3] { 83, 83, 83 }) && rig.Sim.SysBegins == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig(deferred: false, m3);
		rig2.Sim.JpgMap = 7;
		rig2.Sim.GifMap = 15;
		RgbLcdDto rgbLcdDto5 = rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 2), out ok2, out err2);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRV();
		job = rgbLcdDto5.Job;
		t.Check(row4, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ot() && !rig2.Sim.Sent.Any((byte[] array3) => array3[1] == 115), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static byte[] C(byte[] b)
		{
			return RyujinLcdProtocol.Cmd(b);
		}
		static string Hex(byte[] b, int n)
		{
			return BitConverter.ToString(b, 0, n).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		}
		static List<RgbLcdSysItemDto> Items(int n)
		{
			return Enumerable.Range(0, n).Select(delegate(int i)
			{
				RgbLcdSysItemDto rgbLcdSysItemDto = new RgbLcdSysItemDto();
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggL();
				int num4 = i;
				rgbLcdSysItemDto.Label = text + num4;
				num4 = i;
				rgbLcdSysItemDto.Value = num4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggl();
				return rgbLcdSysItemDto;
			}).ToList();
		}
	}

	private static void Sys(RgbTest t)
	{
		byte[] array4 = RyujinLcdProtocol.SysItem(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRW());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRw(), Hex(array4, 14) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRX() && array4.Skip(14).Take(25).All((byte b3) => b3 == 0) && Hex(array4.Skip(39).ToArray(), 7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRx() && array4.Skip(46).All((byte b3) => b3 == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRY(), Hex(RyujinLcdProtocol.SysConfig(1, 4), 21) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRy() && Hex(RyujinLcdProtocol.SysConfig(0, 1), 4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRz(), RyujinLcdProtocol.Allowed(array4) && RyujinLcdProtocol.Allowed(RyujinLcdProtocol.SysConfig(0, 2)) && RyujinLcdProtocol.Allowed(RyujinLcdProtocol.SysShow()) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 82, 2, 0)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 83, 4)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 83, 0, 216)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 81, 33, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrA(), RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRo()) && RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fra()) && !RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmz()) && !RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmz()) && !RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && !RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frb()) && !RyujinLcdProtocol.SysTextOk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(), new string('9', 25)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig = new Rig();
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = Items(new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrC(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frc()
			})
		}, out bool ok, out string err);
		List<byte> list = rig.Sim.Sent.Select((byte[] r) => r[1]).ToList();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrD();
		int num;
		if (ok && rgbLcdDto.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
		{
			var (b4, b5) = rig.Sim.Shown;
			if (b4 == 33 && b5 == 0 && rig.Sim.SysTheme == 1 && rig.Sim.SysCount == 2 && rig.Sim.SysLabels[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXk() && rig.Sim.SysValues[1] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frc())
			{
				num = (list.SequenceEqual(new byte[6] { 220, 92, 83, 83, 82, 81 }) ? 1 : 0);
				goto IL_0393;
			}
		}
		num = 0;
		goto IL_0393;
		IL_0393:
		t.Check(row, (byte)num != 0, err + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list.Select((byte b3) => b3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()))));
		rig.Sim.Sent.Clear();
		rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = Items(new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frd(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrE()
			})
		}, out ok, out string err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fre(), ok && rig.Sim.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 83, 83, 82 }) && rig.Sim.SysValues[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frd() && rgbLcdDto.Job == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Sim.Sent.Clear();
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 0,
			Items = Items(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frd()
			})
		}, out ok, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrF(), ok && rig.Sim.Sent.Any((byte[] r) => r[1] == 81) && rig.Sim.SysTheme == 0 && rig.Sim.SysCount == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 3
		}, out bool _, out err2);
		rig.Sim.Sent.Clear();
		rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 0,
			Items = Items(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXH(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frd()
			})
		}, out ok, out err2);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frf();
		int num2;
		if (ok && rig.Sim.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 33))
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			num2 = ((job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK()) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 2,
			Items = Items(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
			})
		}, out bool ok3, out string err3);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 0,
			Items = Items(new string[10]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrG(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHq(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtA(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KS(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frg(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cDS()
			})
		}, out bool ok4, out string err4);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 0,
			Items = Items(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJQ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
			})
		}, out bool ok5, out string err5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrH(), !ok3 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && !ok4 && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN() && !ok5 && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frh(), RgbSelftestRunner.Capture.Lines.Count((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggM())) == 0 && RgbSelftestRunner.Capture.Lines.Count((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggm())) == 3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		List<string> opens = new List<string>();
		Clock clock = new Clock();
		SimRyujin sim = new SimRyujin(clock);
		RgbLcdService rgbLcdService = new RgbLcdService(delegate
		{
			opens.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggo());
			return new RyujinOpen(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}, () => clock.Now, delegate(Action a)
		{
			a();
		}, delegate
		{
			opens.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PQ());
			return new RyujinOpen(sim, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		});
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out RgbLcdDto dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Value = 1,
			Items = Items(new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()
			})
		}, out dto, out err2);
		byte[] array5 = Gif(320, 240, 2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Size = array5.Length
		}, out dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = array5
		}, out dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()
		}, out dto, out err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrI(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), opens) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fri(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), opens));
		static string Hex(byte[] array3, int n)
		{
			return BitConverter.ToString(array3, 0, n).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		}
		static List<RgbLcdSysItemDto> Items(string[] lv)
		{
			return (from i in Enumerable.Range(0, lv.Length / 2)
				select new RgbLcdSysItemDto
				{
					Label = lv[2 * i],
					Value = lv[2 * i + 1]
				}).ToList();
		}
	}

	private static void Standby(RgbTest t)
	{
		Clock clock = new Clock();
		StandbyLink standbyLink = new StandbyLink(clock);
		byte[] original = (byte[])standbyLink.Status.Clone();
		byte[] expected = RyujinLcdProtocol.WriteStandbyBacklight(original, 0);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrJ(), expected[2] == 1 && expected[12] == 0 && (from i in Enumerable.Range(0, 64)
			where (i != 2 && i != 12) || 1 == 0
			select i).All((int i) => expected[i] == original[i]) && RyujinLcdProtocol.Allowed(expected), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = original.Concat(new byte[1]).ToArray();
		byte[] status = original.Concat(new byte[1] { 1 }).ToArray();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frj(), RyujinLcdProtocol.ValidStandbyStatus(array) && RyujinLcdProtocol.WriteStandbyBacklight(array, 0).SequenceEqual(expected) && !RyujinLcdProtocol.ValidStandbyStatus(status) && !RyujinLcdProtocol.ValidStandbyStatus(array.Concat(new byte[1]).ToArray()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		RyujinLcdSession ryujinLcdSession = new RyujinLcdSession(standbyLink, () => clock.Now);
		string? text = ryujinLcdSession.SetStandbyBacklight(0);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrK();
		int num;
		if (text == null)
		{
			byte[] st = ryujinLcdSession.StandbyStatus;
			if (st != null && st[12] == 0 && (from i in Enumerable.Range(0, 64)
				where i != 12
				select i).All((int i) => st[i] == original[i]))
			{
				num = (standbyLink.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 220, 92, 220 }) ? 1 : 0);
				goto IL_03b3;
			}
		}
		num = 0;
		goto IL_03b3;
		IL_022d:
		string row2;
		int num2;
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig;
		rig.Sim.IgnoreStandby = true;
		rig.Queue[0]();
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrT();
		RgbLcdDto rgbLcdDto = rig.Info();
		int num3;
		if (rgbLcdDto != null && rgbLcdDto.Backlight == 64 && rgbLcdDto.StandbyBacklight == 80)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !job.Running && !job.Ok)
			{
				num3 = ((job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od()) ? 1 : 0);
				goto IL_0a57;
			}
		}
		num3 = 0;
		goto IL_0a57;
		IL_02de:
		string row4;
		int num4;
		t.Check(row4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig = new Rig(deferred: true);
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 0
		}, out ok, out err);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out bool ok2, out string err2);
		row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frs();
		if (ok)
		{
			RgbLcdJobDto job2 = rgbLcdDto2.Job;
			if (job2 != null && job2.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && job2.Running && !job2.Ok && rig.Sim.Sent.Count == 0 && !ok2)
			{
				num2 = ((err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi()) ? 1 : 0);
				goto IL_022d;
			}
		}
		num2 = 0;
		goto IL_022d;
		IL_03b3:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frk(), ryujinLcdSession.SetStandbyBacklight(80) == null && standbyLink.Status[12] == 80 && standbyLink.Status[7] == 64 && standbyLink.Sent.All(delegate(byte[] r)
		{
			byte b3 = r[1];
			return (b3 == 92 || b3 == 220) ? true : false;
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string[] array2 = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eDV(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()
		};
		foreach (string text2 in array2)
		{
			Clock c = new Clock();
			StandbyLink standbyLink2 = new StandbyLink(c)
			{
				BadStatus = text2
			};
			string text3 = new RyujinLcdSession(standbyLink2, () => c.Now).SetStandbyBacklight(0);
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrM() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frm(), text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od() && standbyLink2.Sent.Count((byte[] r) => r[1] == 92) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Clock staleClock = new Clock();
		StandbyLink standbyLink3 = new StandbyLink(staleClock)
		{
			IgnoreStandby = true,
			StaleAfterAck = true
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrN(), new RyujinLcdSession(standbyLink3, () => staleClock.Now).SetStandbyBacklight(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od() && standbyLink3.Status[12] == 80 && standbyLink3.Sent.Count((byte[] r) => r[1] == 92) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool[] array3 = new bool[2] { false, true };
		foreach (bool flag in array3)
		{
			Clock c2 = new Clock();
			StandbyLink standbyLink4 = new StandbyLink(c2)
			{
				RefuseWrite = flag,
				MuteAck = !flag
			};
			t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrM() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frn()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fro(), new RyujinLcdSession(standbyLink4, () => c2.Now).SetStandbyBacklight(0) == (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG()) && standbyLink4.Sent.Count((byte[] r) => r[1] == 92) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Clock invalidClock = new Clock();
		StandbyLink standbyLink5 = new StandbyLink(invalidClock)
		{
			BadStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrP()
		};
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frp(), new RyujinLcdSession(standbyLink5, () => invalidClock.Now).SetStandbyBacklight(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PG() && standbyLink5.Sent.All((byte[] r) => r[1] == 220), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Clock unconfirmedClock = new Clock();
		StandbyLink standbyLink6 = new StandbyLink(unconfirmedClock)
		{
			MuteAck = true,
			BadStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrL()
		};
		standbyLink6.Status[12] = 0;
		RyujinLcdSession ryujinLcdSession2 = new RyujinLcdSession(standbyLink6, () => unconfirmedClock.Now);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrQ(), ryujinLcdSession2.SetStandbyBacklight(80) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG() && !RyujinLcdProtocol.ValidStandbyStatus(ryujinLcdSession2.StandbyStatus) && standbyLink6.Status[12] == 80 && standbyLink6.Sent.Count((byte[] r) => r[1] == 92) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Clock boundsClock = new Clock();
		StandbyLink standbyLink7 = new StandbyLink(boundsClock);
		RyujinLcdSession ryujinLcdSession3 = new RyujinLcdSession(standbyLink7, () => boundsClock.Now);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frq(), ryujinLcdSession3.SetStandbyBacklight(-1) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && ryujinLcdSession3.SetStandbyBacklight(101) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && new RyujinLcdSession(standbyLink7, () => boundsClock.Now, RyujinModel.ByPid(6818)).SetStandbyBacklight(0) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.os() && standbyLink7.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig();
		RgbLcdDto rgbLcdDto3 = rig2.Info();
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
			Seq = 1,
			Value = 1,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf(),
					Value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrR()
				}
			}
		}, out bool ok3, out err);
		rig2.Sim.Sent.Clear();
		bool ok4;
		string err3;
		RgbLcdDto rgbLcdDto4 = rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 0
		}, out ok4, out err3);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frr();
		int num5;
		if (ok4 && err3 == null && rgbLcdDto4 != null && rgbLcdDto4.Backlight == 64 && rgbLcdDto4.StandbyBacklight == 0 && rgbLcdDto4.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
		{
			RgbLcdJobDto job3 = rgbLcdDto4.Job;
			if (job3 != null && job3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS() && !job3.Running && job3.Ok && rgbLcdDto4.Jpg == rgbLcdDto3.Jpg && rgbLcdDto4.Gif == rgbLcdDto3.Gif && rgbLcdDto4.FreeKb == rgbLcdDto3.FreeKb && rig2.Sim.SysValues[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrR() && rig2.Sim.Shown.Kind == 33)
			{
				num5 = (rig2.Sim.Sent.All(delegate(byte[] r)
				{
					byte b2 = r[1];
					return (b2 == 92 || b2 == 220) ? true : false;
				}) ? 1 : 0);
				goto IL_0c03;
			}
		}
		num5 = 0;
		goto IL_0c03;
		IL_0a57:
		t.Check(row3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig();
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out ok3, out err);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[30]
		}, out ok3, out err);
		bool ok5;
		string err4;
		RgbLcdDto rgbLcdDto5 = rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 0
		}, out ok5, out err4);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 101
		}, out bool ok6, out string err5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frt(), !ok5 && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && rgbLcdDto5.Staged == 30 && !ok6 && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && rig3.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig(deferred: false, RyujinModel.ByPid(6818));
		RgbLcdDto rgbLcdDto6 = rig4.Info();
		rig4.Sim.Sent.Clear();
		rig4.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 0
		}, out bool ok7, out string err6);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrU(), rgbLcdDto6.StandbyBacklight == -1 && !ok7 && err6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.os() && rig4.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return;
		IL_0c03:
		t.Check(row5, (byte)num5 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok3, out err);
		rig2.Sim.Sent.Clear();
		RgbLcdDto rgbLcdDto7 = rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oS(),
			Value = 80
		}, out ok3, out err);
		row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrS();
		if (rgbLcdDto7 != null && rgbLcdDto7.Backlight == 0 && rgbLcdDto7.StandbyBacklight == 80)
		{
			RgbLcdJobDto job4 = rgbLcdDto7.Job;
			if (job4 != null && job4.Ok && rig2.Sim.Backlight == 0)
			{
				num4 = (rig2.Sim.Sent.All(delegate(byte[] r)
				{
					byte b = r[1];
					return (b == 92 || b == 220) ? true : false;
				}) ? 1 : 0);
				goto IL_02de;
			}
		}
		num4 = 0;
		goto IL_02de;
	}

	private static void Power(RgbTest t)
	{
		RyujinModel[] array = new RyujinModel[2]
		{
			RyujinModel.II,
			RyujinModel.ByPid(6818)
		};
		bool ok2;
		string err2;
		RgbLcdJobDto job;
		foreach (RyujinModel model in array)
		{
			Rig rig = new Rig(deferred: false, model);
			RgbLcdDto rgbLcdDto = rig.Info();
			rig.Sim.Shown = (Kind: 16, Slot: 1);
			rig.Sim.Sent.Clear();
			bool ok;
			string err;
			RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
				Value = 0
			}, out ok, out err);
			string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fru() + model.Gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrV();
			int num2;
			if (ok && err == null)
			{
				job = rgbLcdDto2.Job;
				if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Ok && !job.Running && rgbLcdDto2.Backlight == 0 && rig.Sim.Backlight == 0)
				{
					var (b, b2) = rig.Sim.Shown;
					if (b == 16 && b2 == 1 && rgbLcdDto2.Jpg == rgbLcdDto.Jpg && rgbLcdDto2.Gif == rgbLcdDto.Gif && rgbLcdDto2.FreeKb == rgbLcdDto.FreeKb && rig.Sim.Sent.Count((byte[] r) => r[1] == 92) == 1 && rig.Sim.Sent.Single((byte[] r) => r[1] == 92)[12] == 80 && rig.Sim.Sent.All(delegate(byte[] r)
					{
						byte b3 = r[1];
						return (b3 == 92 || b3 == 220) ? true : false;
					}))
					{
						num2 = (rig.Sim.Sent.All((byte[] r) => RyujinLcdProtocol.Allowed(model, r)) ? 1 : 0);
						goto IL_024f;
					}
				}
			}
			num2 = 0;
			goto IL_024f;
			IL_024f:
			t.Check(row, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
				Value = 58
			}, out ok2, out err2);
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fru() + model.Gen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frv();
			job = rgbLcdDto3.Job;
			int num3;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Ok && !job.Running && rgbLcdDto3.Backlight == 58 && rig.Sim.Backlight == 58)
			{
				(byte Kind, byte Slot) shown = rig.Sim.Shown;
				byte item = shown.Kind;
				byte item2 = shown.Slot;
				num3 = ((item == 16 && item2 == 1) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			t.Check(row2, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		Rig rig2 = new Rig(deferred: true);
		bool ok3;
		RgbLcdDto rgbLcdDto4 = rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok3, out err2);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 50
		}, out bool ok4, out string err3);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrW();
		int num4;
		if (ok3)
		{
			job = rgbLcdDto4.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && job.Running && !job.Ok && rig2.Sim.Sent.Count == 0 && !ok4 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi())
			{
				num4 = ((rig2.Queue.Count == 1) ? 1 : 0);
				goto IL_0409;
			}
		}
		num4 = 0;
		goto IL_0409;
		IL_0409:
		t.Check(row3, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig2.Sim.IgnoreBacklight = true;
		rig2.Queue[0]();
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frw();
		job = rig2.Info().Job;
		t.Check(row4, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM() && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Od() && rig2.Sim.Backlight == 64, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig3 = new Rig();
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = -1
		}, out bool ok5, out string err4);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 101
		}, out bool ok6, out string err5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrX(), !ok5 && !ok6 && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && rig3.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Size = 100
		}, out ok2, out err2);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[50]
		}, out ok2, out err2);
		bool ok7;
		RgbLcdDto rgbLcdDto5 = rig3.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(),
			Value = 0
		}, out ok7, out err3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frx(), !ok7 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi() && rgbLcdDto5.Staged == 50 && rig3.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	internal static byte[] Jpeg(int w, int h, byte sof = 192, int pad = 0)
	{
		List<byte> list = new List<byte>
		{
			byte.MaxValue,
			216,
			byte.MaxValue,
			224,
			0,
			16
		};
		list.AddRange(new byte[14]);
		byte[] obj = new byte[10] { 255, 0, 0, 17, 8, 0, 0, 0, 0, 3 };
		obj[1] = sof;
		obj[5] = (byte)(h >> 8);
		obj[6] = (byte)h;
		obj[7] = (byte)(w >> 8);
		obj[8] = (byte)w;
		list.AddRange(obj);
		list.AddRange(new byte[9]);
		list.AddRange(new byte[4] { 255, 218, 0, 2 });
		list.AddRange(from i in Enumerable.Range(0, pad)
			select (byte)(i * 7));
		list.AddRange(new byte[2] { 255, 217 });
		return list.ToArray();
	}

	internal static byte[] Gif(int w, int h, int frames, int payload = 40, bool trailer = true)
	{
		List<byte> list = new List<byte>();
		list.AddRange("GIF89a"u8.ToArray());
		list.AddRange(new byte[7]
		{
			(byte)w,
			(byte)(w >> 8),
			(byte)h,
			(byte)(h >> 8),
			128,
			0,
			0
		});
		list.AddRange(new byte[6]);
		int f;
		for (f = 0; f < frames; f++)
		{
			list.AddRange(new byte[8] { 33, 249, 4, 4, 4, 0, 0, 0 });
			list.AddRange(new byte[11]
			{
				44,
				0,
				0,
				0,
				0,
				(byte)w,
				(byte)(w >> 8),
				(byte)h,
				(byte)(h >> 8),
				0,
				2
			});
			for (int num = payload; num > 0; num -= 255)
			{
				int num2 = Math.Min(255, num);
				list.Add((byte)num2);
				list.AddRange(from i in Enumerable.Range(0, num2)
					select (byte)(i + f));
			}
			list.Add(0);
		}
		if (trailer)
		{
			list.Add(59);
		}
		return list.ToArray();
	}

	private static void Guard(RgbTest t)
	{
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrY(), new byte[13][]
		{
			RyujinLcdProtocol.Refresh(),
			RyujinLcdProtocol.DiskInfo(),
			RyujinLcdProtocol.Select(1, 7),
			RyujinLcdProtocol.WriteBegin(),
			RyujinLcdProtocol.WriteEnd(),
			RyujinLcdProtocol.Delete(),
			RyujinLcdProtocol.Status(),
			RyujinLcdProtocol.Size(70000),
			RyujinLcdProtocol.Playlist(16, 3),
			RyujinLcdProtocol.Play(17, 0),
			RyujinLcdProtocol.PresetList(),
			RyujinLcdProtocol.PresetPlay(),
			RyujinLcdProtocol.WriteBacklight(C(new byte[2] { 236, 92 }), 30)
		}.All(RyujinLcdProtocol.Allowed), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fry(), new byte[10][]
		{
			C(new byte[3] { 236, 26, 1 }),
			C(new byte[3] { 236, 33, 1 }),
			C(new byte[2] { 236, 154 }),
			C(new byte[5] { 236, 114, 1, 1, 8 }),
			C(new byte[5] { 236, 81, 16, 1, 8 }),
			C(new byte[8] { 236, 92, 1, 0, 0, 0, 0, 101 }),
			C(new byte[3] { 236, 115, 2 }),
			C(new byte[4] { 238, 113, 1, 1 }),
			new byte[2] { 236, 241 },
			C(new byte[8] { 236, 93, 0, 1, 20, 1, 0, 5 })
		}.All((byte[] r) => !RyujinLcdProtocol.Allowed(r)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FrZ();
		byte[] array = RyujinLcdProtocol.WriteBacklight(C(new byte[13]
		{
			236, 92, 0, 7, 7, 7, 7, 64, 9, 9,
			9, 9, 80
		}), 250);
		t.Check(row, array[2] == 1 && array[7] == 100 && array[12] == 80 && array[3] == 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Frz(), RyujinLcdProtocol.Size(1829).Take(7).SequenceEqual(new byte[7] { 236, 127, 2, 37, 7, 0, 0 }) && RyujinLcdProtocol.Size(500146).Take(7).SequenceEqual(new byte[7] { 236, 127, 2, 178, 161, 7, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSA(), RyujinLcdProtocol.FreeSlot(6) == 7 && RyujinLcdProtocol.FreeSlot(120) == 7 && RyujinLcdProtocol.FreeSlot(127) == 7 && RyujinLcdProtocol.FreeSlot(254) == 0 && RyujinLcdProtocol.FreeSlot(255) == -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		static byte[] C(byte[] b)
		{
			return RyujinLcdProtocol.Cmd(b);
		}
	}

	private static void Validate(RgbTest t)
	{
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSB(), V(Jpeg(320, 240, 192), 1));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw(), V(Jpeg(640, 480, 192), 1));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL(), V(Jpeg(320, 240, 194), 1));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL(), V(Gif(320, 240, 1), 1));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSd(), V(Gif(320, 240, 24), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSe(), V(Gif(320, 240, 500, 8), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mx(), V(Gif(320, 240, 501, 8), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw(), V(Gif(240, 320, 3), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL(), V(Gif(320, 240, 3, 40, trailer: false), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL(), V(Gif(320, 240, 3).Take(60).ToArray(), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSh(), V(Gif(320, 240, 2, 900), 2));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm(), V(Jpeg(320, 240, 192), 3));
		t.Eq(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), V(new byte[10], 1));
		static string V(byte[] f, byte type)
		{
			if (!RyujinLcdProtocol.Validate(f, type, out var frames, out var reason))
			{
				return reason;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fse() + frames;
		}
	}

	private static void Upload(RgbTest t)
	{
		Rig rig = new Rig();
		byte[] file = Gif(320, 240, 24, 30000);
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto = rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), file, out ok, out err);
		RgbLcdJobDto job = rgbLcdDto.Job;
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSJ(), ok && job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() && !job.Running && job.Ok && job.Pct == 100 && job.Slot == 7 && job.Type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), err + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + job?.Err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSj(), rig.Sim.Files.TryGetValue((2, 7), out var value) && value.SequenceEqual(file), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSK();
		byte b;
		byte b2;
		(b, b2) = rig.Sim.Shown;
		t.Check(row, b == 16 && b2 == 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSk(), rgbLcdDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && ((uint)rgbLcdDto.Gif & 0x80u) != 0 && rgbLcdDto.Jpg == 120 && rgbLcdDto.FreeKb == 5740 - (file.Length + 1023) / 1024 && rgbLcdDto.TotalKb == 16040 && rgbLcdDto.Backlight == 64 && rgbLcdDto.Staged == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSL(), rig.Sim.Sent.Any((byte[] r) => (r[1] == 127 && r[5] != 0) || (r[1] == 127 && file.Length >= 65536)) && rig.Sim.Chunks == (file.Length + 4095) / 4096, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSl(), rig.Sim.Sent.All(RyujinLcdProtocol.Allowed), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), from r in rig.Sim.Sent
			where !RyujinLcdProtocol.Allowed(r)
			select r[1].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt())));
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSM(), rig.Sim.Disposed, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSm(), RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggN())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig2 = new Rig();
		rig2.Sim.Noise = true;
		rig2.Sim.StallOn = 114;
		rig2.Sim.StallNext = 1;
		rig2.Sim.JpgMap = 63;
		rig2.Sim.GifMap = 0;
		byte[] array = Jpeg(320, 240, 192, 9000);
		bool ok2;
		string err2;
		RgbLcdDto rgbLcdDto2 = rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), array, out ok2, out err2);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSN();
		int num;
		if (ok2)
		{
			RgbLcdJobDto job2 = rgbLcdDto2.Job;
			if (job2 != null && job2.Ok && job2.Slot == 7 && rig2.Sim.Files[(1, 7)].SequenceEqual(array) && rig2.Sim.Sent.Count((byte[] r) => r[1] == 114) >= 2)
			{
				(byte Kind, byte Slot) shown = rig2.Sim.Shown;
				b2 = shown.Kind;
				b = shown.Slot;
				num = ((b2 == 17 && b == 7) ? 1 : 0);
				goto IL_0623;
			}
		}
		num = 0;
		goto IL_0623;
		IL_0623:
		t.Check(row2, (byte)num != 0, err2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + rgbLcdDto2.Job?.Err);
		bool ok3;
		string err3;
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 30
		}, out ok3, out err3);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSn();
		int num2;
		if (ok3)
		{
			RgbLcdJobDto job3 = rgbLcdDto3.Job;
			if (job3 != null && job3.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg() && job3.Ok && rig.Sim.Backlight == 30)
			{
				num2 = ((rgbLcdDto3.Backlight == 30) ? 1 : 0);
				goto IL_043b;
			}
		}
		num2 = 0;
		goto IL_043b;
		IL_043b:
		t.Check(row3, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
			Value = 101
		}, out bool ok4, out string err4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fod(), !ok4 && err4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR() && rig.Sim.Backlight == 30, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 3
		}, out bool ok5, out err3);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSO();
		int num3;
		if (ok5)
		{
			(byte Kind, byte Slot) shown2 = rig.Sim.Shown;
			b = shown2.Kind;
			b2 = shown2.Slot;
			num3 = ((b == 17 && b2 == 3) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		t.Check(row4, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out bool ok6, out err3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSo(), ok6 && rig.Sim.Shown.Kind == 20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSP(),
			Slot = 1
		}, out bool ok7, out string err5);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Slot = 8
		}, out bool ok8, out string err6);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSp()
		}, out bool ok9, out string err7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSQ(), !ok7 && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm() && !ok8 && err6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NM() && !ok9 && err7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Staging(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[10]
		}, out bool ok, out string err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSq(), !ok && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Size = 20971520
		}, out bool ok2, out string err2);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSR(), !ok2 && err2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSr(),
			Size = 1000
		}, out bool ok3, out string err3);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSS(), !ok3 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] array = Gif(320, 240, 4, 300000);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.me(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Size = array.Length
		}, out bool _, out string err4);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 1,
			Data = array.Take(100).ToArray()
		}, out bool ok5, out string err5);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSs(), !ok5 && err5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = new byte[196609]
		}, out bool ok6, out string err6);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FST(), !ok6 && err6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok7;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 0,
			Data = array.Take(196608).ToArray()
		}, out ok7, out err4);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSt(), ok7 && rgbLcdDto.Staged == 196608, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mf()
		}, out bool ok8, out string err7);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSU(), !ok8 && err7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml() && rig.Sim.Sent.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Clock.Now += 120001L;
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mF(),
			Seq = 1,
			Data = array.Skip(196608).ToArray()
		}, out bool ok9, out string err8);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSu(), !ok9 && err8 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		byte[] file = Gif(320, 240, 501, 8);
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), file, out bool ok10, out string err9);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSV(), !ok10 && err9 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mx() && rig.Sim.Sent.Count == 0 && rig.Info().Staged == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void DeleteShown(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 10, 2000), out bool _, out string err);
		int freeKb = rig.Sim.FreeKb;
		bool ok2;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(),
			Slot = 7
		}, out ok2, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSv();
		int num;
		if (ok2)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() && job.Ok && !rig.Sim.Files.ContainsKey((2, 7)) && rig.Sim.Shown.Kind == 20 && (rgbLcdDto.Gif & 0x80) == 0)
			{
				num = ((rig.Sim.FreeKb > freeKb) ? 1 : 0);
				goto IL_00eb;
			}
		}
		num = 0;
		goto IL_00eb;
		IL_00eb:
		t.Check(row, (byte)num != 0, rgbLcdDto.Job?.Err);
		bool ok3;
		RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 3
		}, out ok3, out err);
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSW();
		int num2;
		if (ok3)
		{
			RgbLcdJobDto job2 = rgbLcdDto2.Job;
			if (job2 != null && job2.Ok)
			{
				num2 = (((rgbLcdDto2.Jpg & 8) == 0) ? 1 : 0);
				goto IL_016d;
			}
		}
		num2 = 0;
		goto IL_016d;
		IL_016d:
		t.Check(row2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Busy(RgbTest t)
	{
		Rig rig = new Rig(deferred: true);
		RgbLcdDto rgbLcdDto = rig.Info();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSw(), rig.Queue.Count == 1 && rgbLcdDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() && rgbLcdDto.Job == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Info();
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out bool ok, out string err);
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSX(), rig.Queue.Count == 1 && !ok && err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Queue[0]();
		rig.Queue.Clear();
		RgbLcdDto rgbLcdDto2 = rig.Info();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSx(), rgbLcdDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && rgbLcdDto2.FreeKb == 5740 && rgbLcdDto2.Job == null && rig.Queue.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 3
		}, out bool ok2, out string _);
		rig.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK(),
			Type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(),
			Slot = 4
		}, out bool ok3, out string err3);
		RgbLcdDto rgbLcdDto3 = rig.Info();
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSY();
		int num;
		RgbLcdJobDto job;
		if (ok2 && !ok3 && err3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi())
		{
			job = rgbLcdDto3.Job;
			if (job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && job.Running && job.Slot == 3)
			{
				num = ((rig.Queue.Count == 1) ? 1 : 0);
				goto IL_01d2;
			}
		}
		num = 0;
		goto IL_01d2;
		IL_01d2:
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Queue[0]();
		rig.Queue.Clear();
		rig.Clock.Now += 3001L;
		RgbLcdDto rgbLcdDto4 = rig.Info();
		string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSy();
		job = rgbLcdDto4.Job;
		t.Check(row2, job != null && job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() && !job.Running && job.Ok && job.Slot == 3 && rig.Queue.Count == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Failures(RgbTest t)
	{
		Rig rig = new Rig();
		rig.OpenAs = new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		rig.Info();
		RgbLcdDto rgbLcdDto = rig.Info();
		t.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSZ(), rgbLcdDto.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() && rgbLcdDto.Job == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool ok;
		string err;
		RgbLcdDto rgbLcdDto2 = new Rig
		{
			OpenAs = new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSz())
		}.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out ok, out err);
		string row = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsA();
		int num;
		RgbLcdJobDto job;
		if (rgbLcdDto2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt() && rgbLcdDto2.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FSz())
		{
			job = rgbLcdDto2.Job;
			num = ((job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nu()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		t.Check(row, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		OpenFailureLog openFailureLog = new OpenFailureLog();
		IRgbLogSink sink = RgbLog.Sink;
		try
		{
			RgbLog.Sink = openFailureLog;
			Rig rig2 = new Rig
			{
				OpenAs = new RyujinOpen(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsa())
			};
			RgbLcdDto rgbLcdDto3 = rig2.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 2), out ok, out err);
			string row2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsB();
			job = rgbLcdDto3.Job;
			t.Check(row2, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nx() && rgbLcdDto3.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsa() && openFailureLog.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggn())) && rig2.Sim.Sent.Count == 0 && rig2.Sim.Chunks == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			RgbLog.Sink = sink;
		}
		Rig rig3 = new Rig();
		rig3.Sim.DropAckAt = 3;
		bool ok2;
		RgbLcdDto rgbLcdDto4 = rig3.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 4, 40000), out ok2, out err);
		string row3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsb();
		int num2;
		if (ok2)
		{
			job = rgbLcdDto4.Job;
			if (job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PN() && rig3.Sim.Sent.Last((byte[] r) => r[1] == 115)[2] == byte.MaxValue && rig3.Sim.Chunks == 4)
			{
				num2 = ((rig3.Sim.Shown.Kind == 20) ? 1 : 0);
				goto IL_02f3;
			}
		}
		num2 = 0;
		goto IL_02f3;
		IL_02f3:
		t.Check(row3, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig4 = new Rig();
		rig4.Sim.GifMap = 255;
		RgbLcdDto rgbLcdDto5 = rig4.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 2), out ok, out err);
		string row4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsC();
		job = rgbLcdDto5.Job;
		t.Check(row4, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ot() && !rig4.Sim.Sent.Any((byte[] r) => r[1] == 115), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig5 = new Rig();
		rig5.Sim.ReadCapMs = 5000;
		rig5.Sim.PauseAtChunk = 3;
		rig5.Sim.PauseMs = 6500;
		byte[] array = Gif(320, 240, 6, 40000);
		RgbLcdDto rgbLcdDto6 = rig5.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), array, out ok, out err);
		string row5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsc();
		job = rgbLcdDto6.Job;
		t.Check(row5, job != null && job.Ok && rig5.Sim.Files[(2, 7)].SequenceEqual(array) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggO())), rgbLcdDto6.Job?.Err);
		Rig rig6 = new Rig();
		rig6.Sim.JpgMap = 31;
		rig6.Sim.GifMap = 3;
		RgbLcdDto rgbLcdDto7 = rig6.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mK(), Jpeg(320, 240, 192), out ok, out err);
		string row6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsD();
		job = rgbLcdDto7.Job;
		t.Check(row6, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ot() && !rig6.Sim.Sent.Any((byte[] r) => r[1] == 115) && RyujinLcdProtocol.FileCount(120, 6) == 6 && RyujinLcdProtocol.FileCount(255, 255) == 16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig7 = new Rig();
		rig7.Sim.FreeKb = 10;
		RgbLcdDto rgbLcdDto8 = rig7.Send(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PA(), Gif(320, 240, 3, 20000), out ok, out err);
		string row7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fsd();
		job = rgbLcdDto8.Job;
		t.Check(row7, job != null && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OJ() && !rig7.Sim.Sent.Any((byte[] r) => r[1] == 115), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Rig rig8 = new Rig();
		rig8.Sim.StallOn = 93;
		rig8.Sim.StallNext = 99;
		RgbLcdDto rgbLcdDto9 = rig8.Do(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
		}, out ok, out err);
		string row8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsE();
		job = rgbLcdDto9.Job;
		t.Check(row8, job != null && !job.Running && !job.Ok && job.Err == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nG() && rig8.Sim.Sent.Count((byte[] r) => r[1] == 93) == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}
}
