using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
						if (Files.Remove(_sel, out byte[] value))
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
			Rig rig = this;
			Sim = new SimRyujin(Clock)
			{
				Gen = (model?.Gen ?? 2)
			};
			RyujinModel? ryujinModel = model;
			if ((object)ryujinModel != null && ryujinModel.Gen == 3)
			{
				Sim.JpgMap = 3;
				Sim.GifMap = 7;
				Sim.FreeKb = 21880;
			}
			Svc = new RgbLcdService(() =>
			{
				rig.Opens++;
				return rig.OpenAs ?? new RyujinOpen(rig.Sim, "ok", "", model);
			}, () => rig.Clock.Now, (Action a) =>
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
				byte[] data = file.Skip(num).Take(196608).ToArray();
				Do(new RgbLcdRequestDto
				{
					Act = "part",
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
				Act = "commit"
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
				if (badStatus != null && (badStatus == "initial_range" || _reads > 1))
				{
					bool flag;
					switch (badStatus)
					{
					case "truncated":
						array = array.Take(20).ToArray();
						break;
					case "wrong":
						array[1] = 97;
						break;
					case "range":
					case "initial_range":
						flag = true;
						goto IL_00b9;
					default:
						{
							flag = false;
							goto IL_00b9;
						}
						IL_00b9:
						if (flag)
						{
							array[12] = 101;
						}
						else if (badStatus == "runtime")
						{
							array[7]++;
						}
						else if (badStatus == "unknown")
						{
							array[23]++;
						}
						break;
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
			throw new InvalidOperationException("standby must not write flash");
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

	public string Name => "ryujin-lcd";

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
			t.Check("gen3/threw", ok: false, ex.GetType().Name + " " + ex.StackTrace?.Replace(Environment.NewLine, " | "));
		}
	}

	private static void Gen3Body(RgbTest t)
	{
		RyujinModel m3 = RyujinModel.ByPid(6818);
		t.Check("gen3/models", m3.Gen == 3 && RyujinModel.ByPid(6874).Gen == 3 && RyujinModel.ByPid(6878).Gen == 3 && RyujinModel.ByPid(7115).Gen == 3 && RyujinModel.ByPid(6536) == RyujinModel.II && (object)RyujinModel.ByPid(6318) == null && m3.Slots == 10 && m3.SysMax == 3);
		byte[] r = RyujinLcdProtocol.Cmd(236, 113, 0, 1, 168, 126, 0, 0, 120, 85, 0, 0, 16, 0, 0, 0, 0, 16, 3, 2, 0, 0, 16, 63, 2, 0, 0);
		RyujinLcdProtocol.Disk disk = RyujinLcdProtocol.ParseDisk(r, m3);
		t.Check("gen3/disk-as-documented", (object)disk != null && disk.TotalKb == 32424 && disk.FreeKb == 21880 && disk.JpgMap == 515 && disk.GifMap == 575 && RyujinLcdProtocol.ParseDisk(r, RyujinModel.II).JpgMap != 515, disk?.ToString() ?? "null");
		t.Check("gen3/guard", RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Wallpaper3(9)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Wallpaper3(10)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Slideshow3()) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Slideshow3()) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Wallpaper3(1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Play(17, 1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Playlist(17, 1)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Playlist(16, 9)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Select(1, 9)) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Select(1, 9)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Begin(3)) && RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Commit(2)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.Sys3Begin(4)) && !RyujinLcdProtocol.Allowed(RyujinModel.II, RyujinLcdProtocol.Sys3Begin(1)) && !RyujinLcdProtocol.Allowed(m3, RyujinLcdProtocol.SysConfig(1, 2)) && !RyujinLcdProtocol.Allowed(m3, C(new byte[5] { 236, 26, 1, 50, 50 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[3] { 236, 16, 170 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[2] { 236, 130 })) && !RyujinLcdProtocol.Allowed(m3, C(new byte[5] { 236, 96, 0, 2, 0 })));
		t.Check("gen3/sys-bytes", Hex(RyujinLcdProtocol.Sys3Begin(3), 21) == "EC 52 82 02 02 02 00 00 00 00 FF FF FF 00 FF FF FF 00 FF FF FF" && Hex(RyujinLcdProtocol.Sys3Commit(3), 27) == "EC 52 02 02 02 02 00 00 00 FF FF FF FF FF FF FF FF FF FF FF FF FF FF FF FF FF 00" && Hex(RyujinLcdProtocol.Sys3Item(0, "CPU Temp.", "48.0℃").Skip(21).ToArray(), 7) == "34 38 2E 30 E2 84 83" && Hex(RyujinLcdProtocol.Wallpaper3(9), 6) == "EC 60 00 01 10 09");
		Rig rig = new Rig(deferred: false, m3);
		byte[] array = Jpeg(320, 240, 192, 6000);
		RgbLcdDto rgbLcdDto = rig.Send("jpg", array, out bool ok, out string err);
		int ok2;
		RgbLcdJobDto job;
		if (ok)
		{
			job = rgbLcdDto.Job;
			if (job != null && job.Ok && job.Slot == 9 && rig.Sim.Files[(1, 9)].SequenceEqual(array) && rig.Sim.Wallpaper == 9 && rig.Sim.Shown.Kind == 31 && rgbLcdDto.Model == "ROG Ryujin III" && rgbLcdDto.Gen == 3 && rgbLcdDto.SysMax == 3 && (rgbLcdDto.Jpg & 0x200) != 0)
			{
				ok2 = (rig.Sim.Sent.All((byte[] r2) => RyujinLcdProtocol.Allowed(m3, r2)) ? 1 : 0);
				goto IL_04d1;
			}
		}
		ok2 = 0;
		goto IL_04d1;
		IL_04d1:
		t.Check("gen3/jpg-upload-wallpaper", (byte)ok2 != 0, err + " " + rgbLcdDto.Job?.Err);
		RgbLcdDto rgbLcdDto2 = rig.Send("gif", Gif(320, 240, 5, 3000), out bool ok3, out string err2);
		job = rgbLcdDto2.Job;
		int ok4;
		if (job != null && job.Ok && job.Slot == 9)
		{
			(byte Kind, byte Slot) shown = rig.Sim.Shown;
			byte item = shown.Kind;
			byte item2 = shown.Slot;
			ok4 = ((item == 16 && item2 == 9) ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("gen3/gif-upload", (byte)ok4 != 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 9
		}, out ok3, out err2);
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "jpg",
			Slot = 9
		}, out bool ok5, out err2);
		int ok6;
		if (ok5)
		{
			job = rgbLcdDto3.Job;
			if (job != null && job.Act == "delete" && job.Ok && !rig.Sim.Files.ContainsKey((1, 9)) && (rgbLcdDto3.Jpg & 0x200) == 0)
			{
				ok6 = ((rig.Sim.Shown.Kind == 20) ? 1 : 0);
				goto IL_0649;
			}
		}
		ok6 = 0;
		goto IL_0649;
		IL_0649:
		string[] array2 = new string[12]
		{
			"job ",
			rgbLcdDto3.Job?.Act,
			" ok=",
			(rgbLcdDto3.Job?.Ok).ToString(),
			" err=",
			rgbLcdDto3.Job?.Err,
			" jpg=",
			rgbLcdDto3.Jpg.ToString("X"),
			" shown=",
			null,
			null,
			null
		};
		(byte, byte) shown2 = rig.Sim.Shown;
		array2[9] = shown2.ToString();
		array2[10] = " wp=";
		array2[11] = rig.Sim.Wallpaper.ToString();
		t.Check("gen3/delete-shown-verified", (byte)ok6 != 0, string.Concat(array2));
		rig.Sim.Sent.Clear();
		RgbLcdDto rgbLcdDto4 = rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = Items(4)
		}, out bool ok7, out string err3);
		List<string> values = rig.Sim.Sent.Select((byte[] array3) => array3[1].ToString("X2") + ((array3[1] == 82) ? array3[2].ToString("X2") : "")).ToList();
		t.Check("gen3/sys-enter", ok7 && rgbLcdDto4.Sys == "ok" && string.Join(",", values) == "5282,53,53,53,5202,51" && rig.Sim.SysCount == 3 && rig.Sim.SysLabels[2] == "CPU 2" && rig.Sim.Shown.Kind == 33, err3 + " " + string.Join(",", values));
		rig.Sim.Sent.Clear();
		rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = Items(4)
		}, out ok3, out err2);
		t.Check("gen3/sys-update-lines-only", rig.Sim.Sent.Select((byte[] array3) => array3[1]).SequenceEqual(new byte[3] { 83, 83, 83 }) && rig.Sim.SysBegins == 1);
		Rig rig2 = new Rig(deferred: false, m3);
		rig2.Sim.JpgMap = 7;
		rig2.Sim.GifMap = 15;
		RgbLcdDto rgbLcdDto5 = rig2.Send("gif", Gif(320, 240, 2), out ok3, out err2);
		job = rgbLcdDto5.Job;
		t.Check("gen3/seven-files-full", job != null && !job.Ok && job.Err == "no_free_slot" && !rig2.Sim.Sent.Any((byte[] array3) => array3[1] == 115));
		static byte[] C(byte[] b)
		{
			return RyujinLcdProtocol.Cmd(b);
		}
		static string Hex(byte[] b, int n)
		{
			return BitConverter.ToString(b, 0, n).Replace("-", " ");
		}
		static List<RgbLcdSysItemDto> Items(int n)
		{
			return (from i in Enumerable.Range(0, n)
				select new RgbLcdSysItemDto
				{
					Label = "CPU " + i,
					Value = i + "0.0℃"
				}).ToList();
		}
	}

	private static void Sys(RgbTest t)
	{
		byte[] array = RyujinLcdProtocol.SysItem(1, "CPU Fan Spe", "1073\u218c");
		t.Check("sys/item-as-captured", Hex(array, 14) == "EC 53 01 43 50 55 20 46 61 6E 20 53 70 65" && array.Skip(14).Take(25).All((byte b3) => b3 == 0) && Hex(array.Skip(39).ToArray(), 7) == "31 30 37 33 E2 86 8C" && array.Skip(46).All((byte b3) => b3 == 0));
		t.Check("sys/config-as-captured", Hex(RyujinLcdProtocol.SysConfig(1, 4), 21) == "EC 52 01 03 02 02 00 00 00 00 FF FF FF 00 FF FF FF 00 FF FF FF" && Hex(RyujinLcdProtocol.SysConfig(0, 1), 4) == "EC 52 00 00");
		t.Check("sys/guard", RyujinLcdProtocol.Allowed(array) && RyujinLcdProtocol.Allowed(RyujinLcdProtocol.SysConfig(0, 2)) && RyujinLcdProtocol.Allowed(RyujinLcdProtocol.SysShow()) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 82, 2, 0)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 83, 4)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 83, 0, 216)) && !RyujinLcdProtocol.Allowed(RyujinLcdProtocol.Cmd(236, 81, 33, 1)));
		t.Check("sys/text-rules", RyujinLcdProtocol.SysTextOk("CPU Temp.", "48.0℃") && RyujinLcdProtocol.SysTextOk("CPU Freq.", "5.200㎓") && !RyujinLcdProtocol.SysTextOk("دمای پردازنده", "48") && !RyujinLcdProtocol.SysTextOk("CPU Temperat", "48") && !RyujinLcdProtocol.SysTextOk("CPU", "") && !RyujinLcdProtocol.SysTextOk("CPU", "48\ud83d\udd25") && !RyujinLcdProtocol.SysTextOk("CPU", new string('9', 25)));
		Rig rig = new Rig();
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = Items(new string[4] { "CPU Temp.", "44.0℃", "GPU Temp.", "45.5℃" })
		}, out bool ok, out string err);
		List<byte> list = rig.Sim.Sent.Select((byte[] r) => r[1]).ToList();
		int ok2;
		if (ok && rgbLcdDto.Sys == "ok")
		{
			var (b, b2) = rig.Sim.Shown;
			if (b == 33 && b2 == 0 && rig.Sim.SysTheme == 1 && rig.Sim.SysCount == 2 && rig.Sim.SysLabels[1] == "GPU Temp." && rig.Sim.SysValues[1] == "45.5℃")
			{
				ok2 = (list.SequenceEqual(new byte[6] { 220, 92, 83, 83, 82, 81 }) ? 1 : 0);
				goto IL_038b;
			}
		}
		ok2 = 0;
		goto IL_038b;
		IL_038b:
		t.Check("sys/enter", (byte)ok2 != 0, err + " " + string.Join(",", list.Select((byte b3) => b3.ToString("X2"))));
		rig.Sim.Sent.Clear();
		rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = Items(new string[4] { "CPU Temp.", "45.0℃", "GPU Temp.", "46.0℃" })
		}, out ok, out string err2);
		t.Check("sys/update-only", ok && rig.Sim.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 83, 83, 82 }) && rig.Sim.SysValues[0] == "45.0℃" && rgbLcdDto.Job == null);
		rig.Sim.Sent.Clear();
		rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 0,
			Items = Items(new string[2] { "CPU Temp.", "45.0℃" })
		}, out ok, out err2);
		t.Check("sys/config-change-reenters", ok && rig.Sim.Sent.Any((byte[] r) => r[1] == 81) && rig.Sim.SysTheme == 0 && rig.Sim.SysCount == 1);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 3
		}, out bool _, out err2);
		rig.Sim.Sent.Clear();
		rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 0,
			Items = Items(new string[2] { "CPU Temp.", "45.0℃" })
		}, out ok, out err2);
		int ok4;
		if (ok && rig.Sim.Sent.Any((byte[] r) => r[1] == 81 && r[2] == 33))
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			ok4 = ((job != null && job.Act == "show") ? 1 : 0);
		}
		else
		{
			ok4 = 0;
		}
		t.Check("sys/after-image-reenters", (byte)ok4 != 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 2,
			Items = Items(new string[2] { "CPU", "1" })
		}, out bool ok5, out string err3);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 0,
			Items = Items(new string[10] { "CPU", "1", "B", "2", "C", "3", "D", "4", "E", "5" })
		}, out bool ok6, out string err4);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 0,
			Items = Items(new string[2] { "پردازنده", "1" })
		}, out bool ok7, out string err5);
		t.Check("sys/rejects", !ok5 && err3 == "bad_value" && !ok6 && err4 == "bad_items" && !ok7 && err5 == "bad_items");
		t.Check("sys/no-log-per-update", Enumerable.Count(RgbSelftestRunner.Capture.Lines, (string l) => l.Contains("lcd sys ")) == 0 && Enumerable.Count(RgbSelftestRunner.Capture.Lines, (string l) => l.Contains("lcd sys_enter ok")) == 3);
		List<string> opens = new List<string>();
		Clock clock = new Clock();
		SimRyujin sim = new SimRyujin(clock);
		RgbLcdService rgbLcdService = new RgbLcdService(() =>
		{
			opens.Add("bulk");
			return new RyujinOpen(sim, "ok", "");
		}, () => clock.Now, (Action a) =>
		{
			a();
		}, () =>
		{
			opens.Add("hid");
			return new RyujinOpen(sim, "ok", "");
		});
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out RgbLcdDto dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = "sys",
			Value = 1,
			Items = Items(new string[2] { "CPU", "1" })
		}, out dto, out err2);
		byte[] array2 = Gif(320, 240, 2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "gif",
			Size = array2.Length
		}, out dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = array2
		}, out dto, out err2);
		rgbLcdService.Handle(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out dto, out err2);
		t.Check("sys/hid-only-except-upload", string.Join(",", opens) == "hid,hid,bulk", string.Join(",", opens));
		static string Hex(byte[] array3, int n)
		{
			return BitConverter.ToString(array3, 0, n).Replace("-", " ");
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
		t.Check("standby/owner-reference-byte12-only-and-write-flag", expected[2] == 1 && expected[12] == 0 && Enumerable.Range(0, 64).Where((int i) =>
		{
			bool flag2 = ((i == 2 || i == 12) ? true : false);
			return !flag2;
		}).All((int i) => expected[i] == original[i]) && RyujinLcdProtocol.Allowed(expected));
		byte[] array = original.Concat(new byte[1]).ToArray();
		byte[] status = original.Concat(new byte[1] { 1 }).ToArray();
		t.Check("standby/full-windows-padded-status-keeps-exact-64-byte-command", RyujinLcdProtocol.ValidStandbyStatus(array) && RyujinLcdProtocol.WriteStandbyBacklight(array, 0).SequenceEqual(expected) && !RyujinLcdProtocol.ValidStandbyStatus(status) && !RyujinLcdProtocol.ValidStandbyStatus(array.Concat(new byte[1]).ToArray()));
		RyujinLcdSession ryujinLcdSession = new RyujinLcdSession(standbyLink, () => clock.Now);
		string text = ryujinLcdSession.SetStandbyBacklight(0);
		int ok;
		if (text == null)
		{
			byte[] st = ryujinLcdSession.StandbyStatus;
			if (st != null && st[12] == 0 && (from i in Enumerable.Range(0, 64)
				where i != 12
				select i).All((int i) => st[i] == original[i]))
			{
				ok = (standbyLink.Sent.Select((byte[] r) => r[1]).SequenceEqual(new byte[3] { 220, 92, 220 }) ? 1 : 0);
				goto IL_020e;
			}
		}
		ok = 0;
		goto IL_020e;
		IL_0a2d:
		int ok2;
		t.Check("standby/accepted-job-is-pending-and-cannot-be-replaced", (byte)ok2 != 0);
		Rig rig;
		rig.Sim.IgnoreStandby = true;
		rig.Queue[0]();
		RgbLcdDto rgbLcdDto = rig.Info();
		int ok3;
		if (rgbLcdDto != null && rgbLcdDto.Backlight == 64 && rgbLcdDto.StandbyBacklight == 80)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == "standby" && !job.Running && !job.Ok)
			{
				ok3 = ((job.Err == "config_readback_mismatch") ? 1 : 0);
				goto IL_0ac5;
			}
		}
		ok3 = 0;
		goto IL_0ac5;
		IL_0971:
		int ok4;
		t.Check("standby/native-restore-preserves-runtime-off", (byte)ok4 != 0);
		rig = new Rig(deferred: true);
		RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 0
		}, out bool ok5, out string err);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out bool ok6, out string err2);
		if (ok5)
		{
			RgbLcdJobDto job = rgbLcdDto2.Job;
			if (job != null && job.Act == "standby" && job.Running && !job.Ok && rig.Sim.Sent.Count == 0 && !ok6)
			{
				ok2 = ((err2 == "job_busy") ? 1 : 0);
				goto IL_0a2d;
			}
		}
		ok2 = 0;
		goto IL_0a2d;
		IL_020e:
		t.Check("standby/full-readback-preserves-active-and-all-unknown-bytes", (byte)ok != 0);
		t.Check("standby/positive-restore-changes-no-runtime-scene-or-flash", ryujinLcdSession.SetStandbyBacklight(80) == null && standbyLink.Status[12] == 80 && standbyLink.Status[7] == 64 && standbyLink.Sent.All((byte[] r) =>
		{
			byte b = r[1];
			return (b == 92 || b == 220) ? true : false;
		}));
		string[] array2 = new string[5] { "truncated", "wrong", "range", "runtime", "unknown" };
		foreach (string text2 in array2)
		{
			Clock c = new Clock();
			StandbyLink standbyLink2 = new StandbyLink(c)
			{
				BadStatus = text2
			};
			string text3 = new RyujinLcdSession(standbyLink2, () => c.Now).SetStandbyBacklight(0);
			t.Check("standby/" + text2 + "-readback-rejected-without-write-replay", text3 == "config_readback_mismatch" && Enumerable.Count(standbyLink2.Sent, (byte[] r) => r[1] == 92) == 1);
		}
		Clock staleClock = new Clock();
		StandbyLink standbyLink3 = new StandbyLink(staleClock)
		{
			IgnoreStandby = true,
			StaleAfterAck = true
		};
		t.Check("standby/queued-target-status-and-ack-cannot-confirm-stale-setting", new RyujinLcdSession(standbyLink3, () => staleClock.Now).SetStandbyBacklight(0) == "config_readback_mismatch" && standbyLink3.Status[12] == 80 && Enumerable.Count(standbyLink3.Sent, (byte[] r) => r[1] == 92) == 1);
		bool[] array3 = new bool[2] { false, true };
		foreach (bool flag in array3)
		{
			Clock c2 = new Clock();
			StandbyLink standbyLink4 = new StandbyLink(c2)
			{
				RefuseWrite = flag,
				MuteAck = !flag
			};
			t.Check("standby/" + (flag ? "failed-write" : "missing-ack") + "-never-success-or-replayed", new RyujinLcdSession(standbyLink4, () => c2.Now).SetStandbyBacklight(0) == (flag ? "write_failed" : "no_reply") && Enumerable.Count(standbyLink4.Sent, (byte[] r) => r[1] == 92) == 1);
		}
		Clock invalidClock = new Clock();
		StandbyLink standbyLink5 = new StandbyLink(invalidClock)
		{
			BadStatus = "initial_range"
		};
		t.Check("standby/invalid-initial-brightness-never-written-or-clamped", new RyujinLcdSession(standbyLink5, () => invalidClock.Now).SetStandbyBacklight(0) == "no_status" && standbyLink5.Sent.All((byte[] r) => r[1] == 220));
		Clock unconfirmedClock = new Clock();
		StandbyLink standbyLink6 = new StandbyLink(unconfirmedClock)
		{
			MuteAck = true,
			BadStatus = "truncated"
		};
		standbyLink6.Status[12] = 0;
		RyujinLcdSession ryujinLcdSession2 = new RyujinLcdSession(standbyLink6, () => unconfirmedClock.Now);
		t.Check("standby/lost-ack-and-readback-never-publish-old-off-as-current", ryujinLcdSession2.SetStandbyBacklight(80) == "no_reply" && !RyujinLcdProtocol.ValidStandbyStatus(ryujinLcdSession2.StandbyStatus) && standbyLink6.Status[12] == 80 && Enumerable.Count(standbyLink6.Sent, (byte[] r) => r[1] == 92) == 1);
		Clock boundsClock = new Clock();
		StandbyLink standbyLink7 = new StandbyLink(boundsClock);
		RyujinLcdSession ryujinLcdSession3 = new RyujinLcdSession(standbyLink7, () => boundsClock.Now);
		t.Check("standby/invalid-range-and-gen3-rejected-before-device-io", ryujinLcdSession3.SetStandbyBacklight(-1) == "bad_value" && ryujinLcdSession3.SetStandbyBacklight(101) == "bad_value" && new RyujinLcdSession(standbyLink7, () => boundsClock.Now, RyujinModel.ByPid(6818)).SetStandbyBacklight(0) == "standby_unsupported" && standbyLink7.Sent.Count == 0);
		Rig rig2 = new Rig();
		RgbLcdDto rgbLcdDto3 = rig2.Info();
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "sys",
			Seq = 1,
			Value = 1,
			Items = new List<RgbLcdSysItemDto>
			{
				new RgbLcdSysItemDto
				{
					Label = "CPU",
					Value = "52℃"
				}
			}
		}, out bool ok7, out err);
		rig2.Sim.Sent.Clear();
		RgbLcdDto rgbLcdDto4 = rig2.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 0
		}, out bool ok8, out string err3);
		int ok9;
		if (ok8 && err3 == null && rgbLcdDto4 != null && rgbLcdDto4.Backlight == 64 && rgbLcdDto4.StandbyBacklight == 0 && rgbLcdDto4.Sys == "ok")
		{
			RgbLcdJobDto job = rgbLcdDto4.Job;
			if (job != null && job.Act == "standby" && !job.Running && job.Ok && rgbLcdDto4.Jpg == rgbLcdDto3.Jpg && rgbLcdDto4.Gif == rgbLcdDto3.Gif && rgbLcdDto4.FreeKb == rgbLcdDto3.FreeKb && rig2.Sim.SysValues[0] == "52℃" && rig2.Sim.Shown.Kind == 33)
			{
				ok9 = (rig2.Sim.Sent.All((byte[] r) =>
				{
					byte b = r[1];
					return (b == 92 || b == 220) ? true : false;
				}) ? 1 : 0);
				goto IL_0899;
			}
		}
		ok9 = 0;
		goto IL_0899;
		IL_0ac5:
		t.Check("standby/async-ack-with-stale-readback-fails-and-keeps-real-values", (byte)ok3 != 0);
		Rig rig3 = new Rig();
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out ok7, out err);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[30]
		}, out ok7, out err);
		RgbLcdDto rgbLcdDto5 = rig3.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 0
		}, out bool ok10, out string err4);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 101
		}, out bool ok11, out string err5);
		t.Check("standby/range-and-staging-guards-preserve-media-bytes", !ok10 && err4 == "job_busy" && rgbLcdDto5.Staged == 30 && !ok11 && err5 == "bad_value" && rig3.Sim.Sent.Count == 0);
		Rig rig4 = new Rig(deferred: false, RyujinModel.ByPid(6818));
		RgbLcdDto rgbLcdDto6 = rig4.Info();
		rig4.Sim.Sent.Clear();
		rig4.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 0
		}, out bool ok12, out string err6);
		t.Check("standby/gen3-stays-unknown-and-unsupported-without-command", rgbLcdDto6.StandbyBacklight == -1 && !ok12 && err6 == "standby_unsupported" && rig4.Sim.Sent.Count == 0);
		return;
		IL_0899:
		t.Check("standby/native-job-preserves-runtime-sys-quota-and-font-glyphs", (byte)ok9 != 0);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out ok7, out err);
		rig2.Sim.Sent.Clear();
		RgbLcdDto rgbLcdDto7 = rig2.Do(new RgbLcdRequestDto
		{
			Act = "standby",
			Value = 80
		}, out ok7, out err);
		if (rgbLcdDto7 != null && rgbLcdDto7.Backlight == 0 && rgbLcdDto7.StandbyBacklight == 80)
		{
			RgbLcdJobDto job = rgbLcdDto7.Job;
			if (job != null && job.Ok && rig2.Sim.Backlight == 0)
			{
				ok4 = (rig2.Sim.Sent.All((byte[] r) =>
				{
					byte b = r[1];
					return (b == 92 || b == 220) ? true : false;
				}) ? 1 : 0);
				goto IL_0971;
			}
		}
		ok4 = 0;
		goto IL_0971;
	}

	private static void Power(RgbTest t)
	{
		RyujinModel[] array = new RyujinModel[2]
		{
			RyujinModel.II,
			RyujinModel.ByPid(6818)
		};
		bool ok3;
		string err2;
		RgbLcdJobDto job;
		foreach (RyujinModel model in array)
		{
			Rig rig = new Rig(deferred: false, model);
			RgbLcdDto rgbLcdDto = rig.Info();
			rig.Sim.Shown = (Kind: 16, Slot: 1);
			rig.Sim.Sent.Clear();
			RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
			{
				Act = "power",
				Value = 0
			}, out bool ok, out string err);
			string row = "power/gen" + model.Gen + "-off-verifies-backlight-and-preserves-scene-storage";
			int ok2;
			if (ok && err == null)
			{
				job = rgbLcdDto2.Job;
				if (job != null && job.Act == "power" && job.Ok && !job.Running && rgbLcdDto2.Backlight == 0 && rig.Sim.Backlight == 0)
				{
					var (b, b2) = rig.Sim.Shown;
					if (b == 16 && b2 == 1 && rgbLcdDto2.Jpg == rgbLcdDto.Jpg && rgbLcdDto2.Gif == rgbLcdDto.Gif && rgbLcdDto2.FreeKb == rgbLcdDto.FreeKb && Enumerable.Count(rig.Sim.Sent, (byte[] r) => r[1] == 92) == 1 && rig.Sim.Sent.Single((byte[] r) => r[1] == 92)[12] == 80 && rig.Sim.Sent.All((byte[] r) =>
					{
						byte b3 = r[1];
						return (b3 == 92 || b3 == 220) ? true : false;
					}))
					{
						ok2 = (rig.Sim.Sent.All((byte[] r) => RyujinLcdProtocol.Allowed(model, r)) ? 1 : 0);
						goto IL_024c;
					}
				}
			}
			ok2 = 0;
			goto IL_024c;
			IL_024c:
			t.Check(row, (byte)ok2 != 0);
			RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
			{
				Act = "power",
				Value = 58
			}, out ok3, out err2);
			string row2 = "power/gen" + model.Gen + "-on-restores-positive-brightness";
			job = rgbLcdDto3.Job;
			int ok4;
			if (job != null && job.Act == "power" && job.Ok && !job.Running && rgbLcdDto3.Backlight == 58 && rig.Sim.Backlight == 58)
			{
				(byte Kind, byte Slot) shown = rig.Sim.Shown;
				byte b2 = shown.Kind;
				byte b = shown.Slot;
				ok4 = ((b2 == 16 && b == 1) ? 1 : 0);
			}
			else
			{
				ok4 = 0;
			}
			t.Check(row2, (byte)ok4 != 0);
		}
		Rig rig2 = new Rig(deferred: true);
		RgbLcdDto rgbLcdDto4 = rig2.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out bool ok5, out err2);
		rig2.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 50
		}, out bool ok6, out string err3);
		int ok7;
		if (ok5)
		{
			job = rgbLcdDto4.Job;
			if (job != null && job.Act == "power" && job.Running && !job.Ok && rig2.Sim.Sent.Count == 0 && !ok6 && err3 == "job_busy")
			{
				ok7 = ((rig2.Queue.Count == 1) ? 1 : 0);
				goto IL_03ef;
			}
		}
		ok7 = 0;
		goto IL_03ef;
		IL_03ef:
		t.Check("power/async-queued-without-early-success-and-concurrent-write-blocked", (byte)ok7 != 0);
		rig2.Sim.IgnoreBacklight = true;
		rig2.Queue[0]();
		job = rig2.Info().Job;
		t.Check("power/ack-with-stale-backlight-fails-readback", job != null && job.Act == "power" && !job.Running && !job.Ok && job.Err == "config_readback_mismatch" && rig2.Sim.Backlight == 64);
		Rig rig3 = new Rig();
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = -1
		}, out bool ok8, out string err4);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 101
		}, out bool ok9, out string err5);
		t.Check("power/range-rejected-without-usb-write", !ok8 && !ok9 && err4 == "bad_value" && err5 == "bad_value" && rig3.Sim.Sent.Count == 0);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "jpg",
			Size = 100
		}, out ok3, out err2);
		rig3.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[50]
		}, out ok3, out err2);
		RgbLcdDto rgbLcdDto5 = rig3.Do(new RgbLcdRequestDto
		{
			Act = "power",
			Value = 0
		}, out bool ok10, out err3);
		t.Check("power/staged-media-blocks-power-without-losing-bytes", !ok10 && err3 == "job_busy" && rgbLcdDto5.Staged == 50 && rig3.Sim.Sent.Count == 0);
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
		list.AddRange(new byte[10]
		{
			255,
			sof,
			0,
			17,
			8,
			(byte)(h >> 8),
			(byte)h,
			(byte)(w >> 8),
			(byte)w,
			3
		});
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
		t.Check("guard/known-commands", new byte[13][]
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
		}.All(RyujinLcdProtocol.Allowed));
		t.Check("guard/fan-pump-and-bad-refused", new byte[10][]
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
		}.All((byte[] r) => !RyujinLcdProtocol.Allowed(r)));
		byte[] array = RyujinLcdProtocol.WriteBacklight(C(new byte[13]
		{
			236, 92, 0, 7, 7, 7, 7, 64, 9, 9,
			9, 9, 80
		}), 250);
		t.Check("guard/backlight-clamps-and-keeps-status", array[2] == 1 && array[7] == 100 && array[12] == 80 && array[3] == 7);
		t.Check("guard/size-u16-and-u32", RyujinLcdProtocol.Size(1829).Take(7).SequenceEqual(new byte[7] { 236, 127, 2, 37, 7, 0, 0 }) && RyujinLcdProtocol.Size(500146).Take(7).SequenceEqual(new byte[7] { 236, 127, 2, 178, 161, 7, 0 }));
		t.Check("guard/free-slot-highest", RyujinLcdProtocol.FreeSlot(6) == 7 && RyujinLcdProtocol.FreeSlot(120) == 7 && RyujinLcdProtocol.FreeSlot(127) == 7 && RyujinLcdProtocol.FreeSlot(254) == 0 && RyujinLcdProtocol.FreeSlot(255) == -1);
		static byte[] C(byte[] b)
		{
			return RyujinLcdProtocol.Cmd(b);
		}
	}

	private static void Validate(RgbTest t)
	{
		t.Eq("validate/jpeg-ok", "ok:1", V(Jpeg(320, 240, 192), 1));
		t.Eq("validate/jpeg-dims", "bad_dims", V(Jpeg(640, 480, 192), 1));
		t.Eq("validate/jpeg-progressive", "bad_format", V(Jpeg(320, 240, 194), 1));
		t.Eq("validate/jpeg-not-jpeg", "bad_format", V(Gif(320, 240, 1), 1));
		t.Eq("validate/gif-ok", "ok:24", V(Gif(320, 240, 24), 2));
		t.Eq("validate/gif-500", "ok:500", V(Gif(320, 240, 500, 8), 2));
		t.Eq("validate/gif-501", "bad_frames", V(Gif(320, 240, 501, 8), 2));
		t.Eq("validate/gif-dims", "bad_dims", V(Gif(240, 320, 3), 2));
		t.Eq("validate/gif-no-trailer", "bad_format", V(Gif(320, 240, 3, 40, trailer: false), 2));
		t.Eq("validate/gif-cut", "bad_format", V(Gif(320, 240, 3).Take(60).ToArray(), 2));
		t.Eq("validate/gif-long-subblocks", "ok:2", V(Gif(320, 240, 2, 900), 2));
		t.Eq("validate/type", "bad_type", V(Jpeg(320, 240, 192), 3));
		t.Eq("validate/too-small", "bad_size", V(new byte[10], 1));
		static string V(byte[] f, byte type)
		{
			if (!RyujinLcdProtocol.Validate(f, type, out int frames, out string reason))
			{
				return reason;
			}
			return "ok:" + frames;
		}
	}

	private static void Upload(RgbTest t)
	{
		Rig rig = new Rig();
		byte[] file = Gif(320, 240, 24, 30000);
		RgbLcdDto rgbLcdDto = rig.Send("gif", file, out bool ok, out string err);
		RgbLcdJobDto job = rgbLcdDto.Job;
		t.Check("upload/gif-ok", ok && job != null && job.Act == "upload" && !job.Running && job.Ok && job.Pct == 100 && job.Slot == 7 && job.Type == "gif", err + " " + job?.Err);
		t.Check("upload/bytes-in-highest-free-slot", rig.Sim.Files.TryGetValue((2, 7), out byte[] value) && value.SequenceEqual(file));
		byte b;
		byte b2;
		(b, b2) = rig.Sim.Shown;
		t.Check("upload/shown", b == 16 && b2 == 7);
		t.Check("upload/snapshot-after", rgbLcdDto.State == "ok" && (rgbLcdDto.Gif & 0x80) != 0 && rgbLcdDto.Jpg == 120 && rgbLcdDto.FreeKb == 5740 - (file.Length + 1023) / 1024 && rgbLcdDto.TotalKb == 16040 && rgbLcdDto.Backlight == 64 && rgbLcdDto.Staged == 0);
		t.Check("upload/u32-size-and-chunks", rig.Sim.Sent.Any((byte[] r) => (r[1] == 127 && r[5] != 0) || (r[1] == 127 && file.Length >= 65536)) && rig.Sim.Chunks == (file.Length + 4095) / 4096);
		t.Check("upload/every-sent-allowed", rig.Sim.Sent.All(RyujinLcdProtocol.Allowed), string.Join(",", from r in rig.Sim.Sent
			where !RyujinLcdProtocol.Allowed(r)
			select r[1].ToString("X2")));
		t.Check("upload/link-closed", rig.Sim.Disposed);
		t.Check("upload/logged", RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("lcd upload gif slot 7 ok")));
		Rig rig2 = new Rig();
		rig2.Sim.Noise = true;
		rig2.Sim.StallOn = (byte)114;
		rig2.Sim.StallNext = 1;
		rig2.Sim.JpgMap = 63;
		rig2.Sim.GifMap = 0;
		byte[] array = Jpeg(320, 240, 192, 9000);
		RgbLcdDto rgbLcdDto2 = rig2.Send("jpg", array, out bool ok2, out string err2);
		int ok3;
		if (ok2)
		{
			RgbLcdJobDto job2 = rgbLcdDto2.Job;
			if (job2 != null && job2.Ok && job2.Slot == 7 && rig2.Sim.Files[(1, 7)].SequenceEqual(array) && Enumerable.Count(rig2.Sim.Sent, (byte[] r) => r[1] == 114) >= 2)
			{
				(byte Kind, byte Slot) shown = rig2.Sim.Shown;
				b2 = shown.Kind;
				b = shown.Slot;
				ok3 = ((b2 == 17 && b == 7) ? 1 : 0);
				goto IL_042a;
			}
		}
		ok3 = 0;
		goto IL_042a;
		IL_04c2:
		int ok4;
		t.Check("bright/sets-byte7", (byte)ok4 != 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 101
		}, out bool ok5, out string err3);
		t.Check("bright/range", !ok5 && err3 == "bad_value" && rig.Sim.Backlight == 30);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 3
		}, out bool ok6, out string err4);
		int ok7;
		if (ok6)
		{
			(byte Kind, byte Slot) shown2 = rig.Sim.Shown;
			b = shown2.Kind;
			b2 = shown2.Slot;
			ok7 = ((b == 17 && b2 == 3) ? 1 : 0);
		}
		else
		{
			ok7 = 0;
		}
		t.Check("show/jpg-slot", (byte)ok7 != 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out bool ok8, out err4);
		t.Check("show/preset", ok8 && rig.Sim.Shown.Kind == 20);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "png",
			Slot = 1
		}, out bool ok9, out string err5);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "gif",
			Slot = 8
		}, out bool ok10, out string err6);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "zap"
		}, out bool ok11, out string err7);
		t.Check("request/rejects", !ok9 && err5 == "bad_type" && !ok10 && err6 == "bad_slot" && !ok11 && err7 == "bad_request");
		return;
		IL_042a:
		t.Check("upload/jpeg-through-noise-and-stall", (byte)ok3 != 0, err2 + " " + rgbLcdDto2.Job?.Err);
		RgbLcdDto rgbLcdDto3 = rig.Do(new RgbLcdRequestDto
		{
			Act = "bright",
			Value = 30
		}, out bool ok12, out err4);
		if (ok12)
		{
			RgbLcdJobDto job2 = rgbLcdDto3.Job;
			if (job2 != null && job2.Act == "bright" && job2.Ok && rig.Sim.Backlight == 30)
			{
				ok4 = ((rgbLcdDto3.Backlight == 30) ? 1 : 0);
				goto IL_04c2;
			}
		}
		ok4 = 0;
		goto IL_04c2;
	}

	private static void Staging(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[10]
		}, out bool ok, out string err);
		t.Check("stage/part-without-begin", !ok && err == "no_stage");
		rig.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "gif",
			Size = 20971520
		}, out bool ok2, out string err2);
		t.Check("stage/begin-too-big", !ok2 && err2 == "bad_size");
		rig.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "bmp",
			Size = 1000
		}, out bool ok3, out string err3);
		t.Check("stage/begin-bad-type", !ok3 && err3 == "bad_type");
		byte[] array = Gif(320, 240, 4, 300000);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "begin",
			Type = "gif",
			Size = array.Length
		}, out bool _, out string err4);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 1,
			Data = array.Take(100).ToArray()
		}, out bool ok5, out string err5);
		t.Check("stage/seq-gap", !ok5 && err5 == "bad_seq");
		rig.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = new byte[196609]
		}, out bool ok6, out string err6);
		t.Check("stage/part-too-big", !ok6 && err6 == "bad_size");
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 0,
			Data = array.Take(196608).ToArray()
		}, out bool ok7, out err4);
		t.Check("stage/part-ok", ok7 && rgbLcdDto.Staged == 196608);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "commit"
		}, out bool ok8, out string err7);
		t.Check("stage/commit-incomplete", !ok8 && err7 == "bad_size" && rig.Sim.Sent.Count == 0);
		rig.Clock.Now += 120001L;
		rig.Do(new RgbLcdRequestDto
		{
			Act = "part",
			Seq = 1,
			Data = array.Skip(196608).ToArray()
		}, out bool ok9, out string err8);
		t.Check("stage/expires", !ok9 && err8 == "no_stage");
		byte[] file = Gif(320, 240, 501, 8);
		rig.Send("gif", file, out bool ok10, out string err9);
		t.Check("stage/commit-validates", !ok10 && err9 == "bad_frames" && rig.Sim.Sent.Count == 0 && rig.Info().Staged == 0);
	}

	private static void DeleteShown(RgbTest t)
	{
		Rig rig = new Rig();
		rig.Send("gif", Gif(320, 240, 10, 2000), out bool _, out string err);
		int freeKb = rig.Sim.FreeKb;
		RgbLcdDto rgbLcdDto = rig.Do(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "gif",
			Slot = 7
		}, out bool ok2, out err);
		int ok3;
		if (ok2)
		{
			RgbLcdJobDto job = rgbLcdDto.Job;
			if (job != null && job.Act == "delete" && job.Ok && !rig.Sim.Files.ContainsKey((2, 7)) && rig.Sim.Shown.Kind == 20 && (rgbLcdDto.Gif & 0x80) == 0)
			{
				ok3 = ((rig.Sim.FreeKb > freeKb) ? 1 : 0);
				goto IL_00e5;
			}
		}
		ok3 = 0;
		goto IL_00e5;
		IL_00e5:
		t.Check("delete/shown-goes-preset-first", (byte)ok3 != 0, rgbLcdDto.Job?.Err);
		RgbLcdDto rgbLcdDto2 = rig.Do(new RgbLcdRequestDto
		{
			Act = "delete",
			Type = "jpg",
			Slot = 3
		}, out bool ok4, out err);
		int ok5;
		if (ok4)
		{
			RgbLcdJobDto job = rgbLcdDto2.Job;
			if (job != null && job.Ok)
			{
				ok5 = (((rgbLcdDto2.Jpg & 8) == 0) ? 1 : 0);
				goto IL_0159;
			}
		}
		ok5 = 0;
		goto IL_0159;
		IL_0159:
		t.Check("delete/not-shown-direct", (byte)ok5 != 0);
	}

	private static void Busy(RgbTest t)
	{
		Rig rig = new Rig(deferred: true);
		RgbLcdDto rgbLcdDto = rig.Info();
		t.Check("busy/info-starts-refresh", rig.Queue.Count == 1 && rgbLcdDto.State == "unknown" && rgbLcdDto.Job == null);
		rig.Info();
		rig.Do(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out bool ok, out string err);
		t.Check("busy/refresh-blocks-jobs", rig.Queue.Count == 1 && !ok && err == "job_busy");
		rig.Queue[0]();
		rig.Queue.Clear();
		RgbLcdDto rgbLcdDto2 = rig.Info();
		t.Check("busy/refresh-fills-snapshot", rgbLcdDto2.State == "ok" && rgbLcdDto2.FreeKb == 5740 && rgbLcdDto2.Job == null && rig.Queue.Count == 0);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 3
		}, out bool ok2, out string _);
		rig.Do(new RgbLcdRequestDto
		{
			Act = "show",
			Type = "jpg",
			Slot = 4
		}, out bool ok3, out string err3);
		RgbLcdDto rgbLcdDto3 = rig.Info();
		int ok4;
		RgbLcdJobDto job;
		if (ok2 && !ok3 && err3 == "job_busy")
		{
			job = rgbLcdDto3.Job;
			if (job != null && job.Act == "show" && job.Running && job.Slot == 3)
			{
				ok4 = ((rig.Queue.Count == 1) ? 1 : 0);
				goto IL_01cd;
			}
		}
		ok4 = 0;
		goto IL_01cd;
		IL_01cd:
		t.Check("busy/second-job-refused", (byte)ok4 != 0);
		rig.Queue[0]();
		rig.Queue.Clear();
		rig.Clock.Now += 3001L;
		RgbLcdDto rgbLcdDto4 = rig.Info();
		job = rgbLcdDto4.Job;
		t.Check("busy/job-result-survives-refresh", job != null && job.Act == "show" && !job.Running && job.Ok && job.Slot == 3 && rig.Queue.Count == 1);
	}

	private static void Failures(RgbTest t)
	{
		Rig rig = new Rig();
		rig.OpenAs = new RyujinOpen(null, "none", "");
		rig.Info();
		RgbLcdDto rgbLcdDto = rig.Info();
		t.Check("open/none", rgbLcdDto.State == "none" && rgbLcdDto.Job == null);
		RgbLcdDto rgbLcdDto2 = new Rig
		{
			OpenAs = new RyujinOpen(null, "busy", "winusb 5")
		}.Do(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out bool ok, out string err);
		int ok2;
		RgbLcdJobDto job;
		if (rgbLcdDto2.State == "busy" && rgbLcdDto2.Why == "winusb 5")
		{
			job = rgbLcdDto2.Job;
			ok2 = ((job != null && !job.Ok && job.Err == "device_busy") ? 1 : 0);
		}
		else
		{
			ok2 = 0;
		}
		t.Check("open/busy-is-a-state", (byte)ok2 != 0);
		OpenFailureLog openFailureLog = new OpenFailureLog();
		IRgbLogSink sink = RgbLog.Sink;
		try
		{
			RgbLog.Sink = openFailureLog;
			Rig rig2 = new Rig
			{
				OpenAs = new RyujinOpen(null, "error", "pid=1aa2 stage=winusb_initialize error=87 candidates=1")
			};
			RgbLcdDto rgbLcdDto3 = rig2.Send("gif", Gif(320, 240, 2), out ok, out err);
			job = rgbLcdDto3.Job;
			t.Check("open/upload-failure-keeps-detail", job != null && !job.Ok && job.Err == "open_failed" && rgbLcdDto3.Why == "pid=1aa2 stage=winusb_initialize error=87 candidates=1" && openFailureLog.Lines.Any((string l) => l.Contains("lcd upload gif failed: open_failed (pid=1aa2 stage=winusb_initialize error=87 candidates=1)")) && rig2.Sim.Sent.Count == 0 && rig2.Sim.Chunks == 0);
		}
		finally
		{
			RgbLog.Sink = sink;
		}
		Rig rig3 = new Rig();
		rig3.Sim.DropAckAt = 3;
		RgbLcdDto rgbLcdDto4 = rig3.Send("gif", Gif(320, 240, 4, 40000), out bool ok3, out err);
		int ok4;
		if (ok3)
		{
			job = rgbLcdDto4.Job;
			if (job != null && !job.Ok && job.Err == "no_chunk_ack" && rig3.Sim.Sent.Last((byte[] r) => r[1] == 115)[2] == byte.MaxValue && rig3.Sim.Chunks == 4)
			{
				ok4 = ((rig3.Sim.Shown.Kind == 20) ? 1 : 0);
				goto IL_02d1;
			}
		}
		ok4 = 0;
		goto IL_02d1;
		IL_02d1:
		t.Check("fail/lost-chunk-ack-ends-write", (byte)ok4 != 0);
		Rig rig4 = new Rig();
		rig4.Sim.GifMap = 255;
		RgbLcdDto rgbLcdDto5 = rig4.Send("gif", Gif(320, 240, 2), out ok, out err);
		job = rgbLcdDto5.Job;
		t.Check("fail/no-free-slot-writes-nothing", job != null && !job.Ok && job.Err == "no_free_slot" && !rig4.Sim.Sent.Any((byte[] r) => r[1] == 115));
		Rig rig5 = new Rig();
		rig5.Sim.ReadCapMs = 5000;
		rig5.Sim.PauseAtChunk = 3;
		rig5.Sim.PauseMs = 6500;
		byte[] array = Gif(320, 240, 6, 40000);
		RgbLcdDto rgbLcdDto6 = rig5.Send("gif", array, out ok, out err);
		job = rgbLcdDto6.Job;
		t.Check("fail/flash-pause-longer-than-one-read", job != null && job.Ok && rig5.Sim.Files[(2, 7)].SequenceEqual(array) && RgbSelftestRunner.Capture.Lines.Any((string l) => l.Contains("longest ack 6500ms")), rgbLcdDto6.Job?.Err);
		Rig rig6 = new Rig();
		rig6.Sim.JpgMap = 31;
		rig6.Sim.GifMap = 3;
		RgbLcdDto rgbLcdDto7 = rig6.Send("jpg", Jpeg(320, 240, 192), out ok, out err);
		job = rgbLcdDto7.Job;
		t.Check("fail/seven-files-full", job != null && !job.Ok && job.Err == "no_free_slot" && !rig6.Sim.Sent.Any((byte[] r) => r[1] == 115) && RyujinLcdProtocol.FileCount(120, 6) == 6 && RyujinLcdProtocol.FileCount(255, 255) == 16);
		Rig rig7 = new Rig();
		rig7.Sim.FreeKb = 10;
		RgbLcdDto rgbLcdDto8 = rig7.Send("gif", Gif(320, 240, 3, 20000), out ok, out err);
		job = rgbLcdDto8.Job;
		t.Check("fail/no-space", job != null && !job.Ok && job.Err == "no_space" && !rig7.Sim.Sent.Any((byte[] r) => r[1] == 115));
		Rig rig8 = new Rig();
		rig8.Sim.StallOn = (byte)93;
		rig8.Sim.StallNext = 99;
		RgbLcdDto rgbLcdDto9 = rig8.Do(new RgbLcdRequestDto
		{
			Act = "preset"
		}, out ok, out err);
		job = rgbLcdDto9.Job;
		t.Check("fail/mute-device-finishes", job != null && !job.Running && !job.Ok && job.Err == "no_reply" && Enumerable.Count(rig8.Sim.Sent, (byte[] r) => r[1] == 93) == 2);
	}
}
