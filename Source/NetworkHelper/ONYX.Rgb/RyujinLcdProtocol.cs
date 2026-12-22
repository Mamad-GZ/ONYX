using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ONYX.Rgb;

public static class RyujinLcdProtocol
{
	public sealed record Disk(int TotalKb, int FreeKb, int JpgMap, int GifMap);

	public const ushort Vid = 2821;

	public const ushort Pid = 6536;

	public const ushort UsagePage = 65394;

	public const int Report = 64;

	public const int Chunk = 4096;

	public const byte TypeJpg = 1;

	public const byte TypeGif = 2;

	public const byte KindJpg = 17;

	public const byte KindGif = 16;

	public const byte KindPreset = 20;

	public const byte KindSys = 33;

	public const int SysMaxItems = 4;

	public const int SysLabelMax = 11;

	public const int SysValueMax = 24;

	public const int SysLabelAt = 3;

	public const int SysValueAt = 39;

	public const string SysGlyphs = "℃\u218c↊㎓";

	public const int Backlight = 7;

	public const int StandbyBacklight = 12;

	public const int Width = 320;

	public const int Height = 240;

	public const int MaxGifFrames = 500;

	public const int MaxFileBytes = 16777216;

	public const int Slots = 8;

	public const int MaxFiles = 7;

	public const byte ModeSlideshow = 31;

	public const int Sys3LabelAt = 3;

	public const int Sys3LabelBytes = 18;

	public const int Sys3ValueAt = 21;

	private static readonly byte[] Sys3CommitTail = new byte[5] { 2, 2, 0, 0, 0 }.Concat(Enumerable.Repeat(byte.MaxValue, 17)).ToArray();

	private static readonly byte[] SysTail = new byte[17]
	{
		2, 2, 0, 0, 0, 0, 255, 255, 255, 0,
		255, 255, 255, 0, 255, 255, 255
	};

	public static int FileCount(int jpgMap, int gifMap)
	{
		int num = 0;
		for (int i = 0; i < 16; i++)
		{
			num += ((jpgMap >> i) & 1) + ((gifMap >> i) & 1);
		}
		return num;
	}

	public static byte[] Cmd(params byte[] b)
	{
		byte[] array = new byte[64];
		Array.Copy(b, array, b.Length);
		return array;
	}

	public static byte[] Refresh()
	{
		return Cmd(236, 113, 1, 1);
	}

	public static byte[] DiskInfo()
	{
		return Cmd(236, 241);
	}

	public static byte[] Select(byte type, byte slot)
	{
		return Cmd(236, 114, 1, type, slot);
	}

	public static byte[] WriteBegin()
	{
		return Cmd(236, 115, 1);
	}

	public static byte[] WriteEnd()
	{
		return Cmd(236, 115, 255);
	}

	public static byte[] Delete()
	{
		return Cmd(236, 115, 3);
	}

	public static byte[] Status()
	{
		return Cmd(236, 220);
	}

	public static byte[] Size(int len)
	{
		if (len >= 65536)
		{
			return Cmd(236, 127, 2, (byte)len, (byte)(len >> 8), (byte)(len >> 16), (byte)(len >> 24));
		}
		return Cmd(236, 127, 2, (byte)len, (byte)(len >> 8));
	}

	public static byte KindOf(byte type)
	{
		if (type != 2)
		{
			return 17;
		}
		return 16;
	}

	public static byte[] Playlist(byte kind, byte slot)
	{
		return Cmd(236, 93, 0, 1, kind, 1, slot, 5);
	}

	public static byte[] Play(byte kind, byte slot)
	{
		return Cmd(236, 81, kind, 1, slot);
	}

	public static byte[] PresetList()
	{
		return Cmd(236, 93, 0, 1, 20, 0, 0, 5);
	}

	public static byte[] PresetPlay()
	{
		return Cmd(236, 81, 20);
	}

	public static byte[] SysShow()
	{
		return Cmd(236, 81, 33);
	}

	public static byte[] Wallpaper3(byte slot)
	{
		return Cmd(236, 96, 0, 1, 16, slot);
	}

	public static byte[] Slideshow3()
	{
		return Cmd(236, 81, 31);
	}

	public static byte[] Sys3Begin(int count)
	{
		byte[] array = Cmd(236, 82, 130, (byte)(count - 1));
		Array.Copy(SysTail, 0, array, 4, SysTail.Length);
		return array;
	}

	public static byte[] Sys3Commit(int count)
	{
		byte[] array = Cmd(236, 82, 2, (byte)(count - 1));
		Array.Copy(Sys3CommitTail, 0, array, 4, Sys3CommitTail.Length);
		return array;
	}

	public static byte[] Sys3Item(int index, string label, string value)
	{
		bool flag = ((index < 0 || index >= 3) ? true : false);
		if (flag || !SysTextOk(label, value))
		{
			throw new ArgumentException("bad sys item");
		}
		byte[] array = Cmd(236, 83, (byte)index);
		byte[] bytes = Encoding.ASCII.GetBytes(label);
		Array.Copy(bytes, 0, array, 3, bytes.Length);
		byte[] bytes2 = Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes2, 0, array, 21, bytes2.Length);
		return array;
	}

	public static byte[] SysConfig(int theme, int count)
	{
		byte[] array = Cmd(236, 82, (byte)theme, (byte)(count - 1));
		Array.Copy(SysTail, 0, array, 4, SysTail.Length);
		return array;
	}

	public static bool SysTextOk(string? label, string? value)
	{
		if (label == null || value == null || label.Length > 11 || value.Length == 0)
		{
			return false;
		}
		if (label.Any((char c) => (c < ' ' || c > '~') ? true : false) || value.Any((char c) => ((c < ' ' || c > '~') ? true : false) && "℃\u218c↊㎓".IndexOf(c) < 0))
		{
			return false;
		}
		return Encoding.UTF8.GetByteCount(value) <= 24;
	}

	public static byte[] SysItem(int index, string label, string value)
	{
		bool flag = ((index < 0 || index >= 4) ? true : false);
		if (flag || !SysTextOk(label, value))
		{
			throw new ArgumentException("bad sys item");
		}
		byte[] array = Cmd(236, 83, (byte)index);
		byte[] bytes = Encoding.ASCII.GetBytes(label);
		Array.Copy(bytes, 0, array, 3, bytes.Length);
		byte[] bytes2 = Encoding.UTF8.GetBytes(value);
		Array.Copy(bytes2, 0, array, 39, bytes2.Length);
		return array;
	}

	public static byte[] WriteBacklight(byte[] status, int value)
	{
		byte[] array = Cmd();
		Array.Copy(status, array, Math.Min(64, status.Length));
		array[0] = 236;
		array[1] = 92;
		array[2] = 1;
		array[7] = (byte)Math.Clamp(value, 0, 100);
		return array;
	}

	public static bool ValidStandbyStatus(byte[]? status)
	{
		if (status != null && (status.Length == 64 || (status.Length == 65 && status[64] == 0)) && status[0] == 236 && status[1] == 92 && status[7] <= 100)
		{
			return status[12] <= 100;
		}
		return false;
	}

	public static byte[] WriteStandbyBacklight(byte[] status, int value)
	{
		if (!ValidStandbyStatus(status))
		{
			throw new ArgumentException("bad status", "status");
		}
		if ((value < 0 || value > 100) ? true : false)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		byte[] array = status.Take(64).ToArray();
		array[2] = 1;
		array[12] = (byte)value;
		return array;
	}

	public static IEnumerable<byte[]> Chunks(byte[] file)
	{
		for (int at = 0; at < file.Length; at += 4096)
		{
			byte[] array = new byte[4096];
			Array.Copy(file, at, array, 0, Math.Min(4096, file.Length - at));
			yield return array;
		}
	}

	public static Disk? ParseDisk(byte[]? r, RyujinModel model)
	{
		if (model.Gen != 3)
		{
			return ParseDisk(r);
		}
		if (r == null || r.Length < 27 || r[0] != 236 || r[1] != 113 || r[3] != 1 || r[17] != 16 || r[22] != 16)
		{
			return null;
		}
		return new Disk(BitConverter.ToInt32(r, 4), BitConverter.ToInt32(r, 8), BitConverter.ToInt32(r, 18) & 0xFFFF, BitConverter.ToInt32(r, 23) & 0xFFFF);
	}

	public static Disk? ParseDisk(byte[]? r)
	{
		if (r == null || r.Length < 18 || r[0] != 236 || r[1] != 113 || r[3] != 1)
		{
			return null;
		}
		return new Disk(BitConverter.ToInt32(r, 4), BitConverter.ToInt32(r, 8), r[15], r[17]);
	}

	public static int FreeSlot(int map)
	{
		return FreeSlot(map, 8);
	}

	public static int FreeSlot(int map, int slots)
	{
		for (int num = slots - 1; num >= 0; num--)
		{
			if ((map & (1 << num)) == 0)
			{
				return num;
			}
		}
		return -1;
	}

	public static bool Allowed(RyujinModel model, byte[]? r)
	{
		if (model.Gen != 3)
		{
			return Allowed(r);
		}
		if (r == null || r.Length != 64 || r[0] != 236)
		{
			return false;
		}
		int slots = model.Slots;
		switch (r[1])
		{
		case 113:
			if (r[2] == 1 && r[3] == 1)
			{
				return Zero(4);
			}
			return false;
		case 220:
		case 241:
			return Zero(2);
		case 114:
			if (r[2] == 1 && (r[3] == 1 || r[3] == 2) && r[4] < slots)
			{
				return Zero(5);
			}
			return false;
		case 115:
		{
			byte b = r[2];
			if ((b == 1 || b == 3 || b == byte.MaxValue) ? true : false)
			{
				return Zero(3);
			}
			return false;
		}
		case 127:
			if (r[2] == 2)
			{
				return Zero(7);
			}
			return false;
		case 93:
			if (r[2] == 0 && r[3] == 1 && r[7] == 5 && Zero(8))
			{
				if (r[4] != 16 || r[5] != 1 || r[6] >= slots)
				{
					if (r[4] == 20 && r[5] == 0)
					{
						return r[6] == 0;
					}
					return false;
				}
				return true;
			}
			return false;
		case 81:
		{
			bool flag = r[2] == 16 && r[3] == 1 && r[4] < slots;
			if (!flag)
			{
				byte b = r[2];
				bool flag2 = ((b == 20 || b == 31 || b == 33) ? true : false);
				flag = flag2 && r[3] == 0 && r[4] == 0;
			}
			if (flag)
			{
				return Zero(5);
			}
			return false;
		}
		case 96:
			if (r[2] == 0 && r[3] == 1 && r[4] == 16 && r[5] < slots)
			{
				return Zero(6);
			}
			return false;
		case 82:
			if (r[2] != 130 || r[3] >= 3 || !r.Skip(4).Take(SysTail.Length).SequenceEqual(SysTail) || !Zero(4 + SysTail.Length))
			{
				if (r[2] == 2 && r[3] < 3 && r.Skip(4).Take(Sys3CommitTail.Length).SequenceEqual(Sys3CommitTail))
				{
					return Zero(4 + Sys3CommitTail.Length);
				}
				return false;
			}
			return true;
		case 83:
			if (r[2] < 3)
			{
				return r.Skip(3).Take(18).All((byte b2) => b2 == 0 || (b2 >= 32 && b2 <= 126));
			}
			return false;
		case 92:
			if (r[2] == 1)
			{
				return r[7] <= 100;
			}
			return false;
		default:
			return false;
		}
		bool Zero(int from)
		{
			return r.Skip(from).All((byte b2) => b2 == 0);
		}
	}

	public static bool Allowed(byte[]? r)
	{
		if (r == null || r.Length != 64 || r[0] != 236)
		{
			return false;
		}
		switch (r[1])
		{
		case 113:
			if (r[2] == 1)
			{
				return r[3] == 1;
			}
			return false;
		case 220:
		case 241:
			return true;
		case 114:
			if (r[2] == 1 && (r[3] == 1 || r[3] == 2))
			{
				return r[4] < 8;
			}
			return false;
		case 115:
		{
			byte b = r[2];
			if (b == 1 || b == 3 || b == byte.MaxValue)
			{
				return true;
			}
			return false;
		}
		case 127:
			return r[2] == 2;
		case 93:
		{
			bool flag = r[2] == 0 && r[3] == 1;
			if (flag)
			{
				byte b = r[4];
				bool flag2 = (uint)(b - 16) <= 1u;
				flag = (flag2 && r[5] == 1 && r[6] < 8) || (r[4] == 20 && r[5] == 0 && r[6] == 0);
			}
			return flag;
		}
		case 81:
		{
			byte b = r[2];
			bool flag = (uint)(b - 16) <= 1u;
			bool flag2 = flag && r[3] == 1 && r[4] < 8;
			if (!flag2)
			{
				byte b2 = r[2];
				bool flag3 = ((b2 == 20 || b2 == 33) ? true : false);
				flag2 = flag3 && r[3] == 0 && r[4] == 0;
			}
			return flag2;
		}
		case 82:
			if (r[2] <= 1 && r[3] < 4 && r.Skip(4).Take(SysTail.Length).SequenceEqual(SysTail))
			{
				return r.Skip(4 + SysTail.Length).All((byte b3) => b3 == 0);
			}
			return false;
		case 83:
			if (r[2] < 4)
			{
				return r.Skip(3).Take(36).All((byte b3) => b3 == 0 || (b3 >= 32 && b3 <= 126));
			}
			return false;
		case 92:
			if (r[2] == 1)
			{
				return r[7] <= 100;
			}
			return false;
		default:
			return false;
		}
	}

	public static bool Validate(byte[]? f, byte type, out int frames, out string reason)
	{
		frames = 0;
		reason = "";
		if (f == null || f.Length < 32 || f.Length > 16777216)
		{
			reason = "bad_size";
			return false;
		}
		switch (type)
		{
		case 1:
		{
			if (!JpegDims(f, out var w, out var h))
			{
				reason = "bad_format";
				return false;
			}
			if (w != 320 || h != 240)
			{
				reason = "bad_dims";
				return false;
			}
			frames = 1;
			return true;
		}
		case 2:
			if (f[0] != 71 || f[1] != 73 || f[2] != 70 || f[3] != 56 || (f[4] != 55 && f[4] != 57) || f[5] != 97)
			{
				reason = "bad_format";
				return false;
			}
			if (f[6] + (f[7] << 8) != 320 || f[8] + (f[9] << 8) != 240)
			{
				reason = "bad_dims";
				return false;
			}
			frames = GifFrames(f);
			if (frames < 0)
			{
				reason = "bad_format";
				return false;
			}
			if (frames < 1 || frames > 500)
			{
				reason = "bad_frames";
				return false;
			}
			return true;
		default:
			reason = "bad_type";
			return false;
		}
	}

	internal static bool JpegDims(byte[] f, out int w, out int h)
	{
		w = (h = 0);
		if (f[0] != byte.MaxValue || f[1] != 216)
		{
			return false;
		}
		int num = 2;
		while (num + 4 <= f.Length)
		{
			if (f[num] != byte.MaxValue)
			{
				return false;
			}
			byte b = f[num + 1];
			bool flag;
			switch (b)
			{
			case byte.MaxValue:
				num++;
				continue;
			case 1:
			case 208:
			case 209:
			case 210:
			case 211:
			case 212:
			case 213:
			case 214:
			case 215:
			case 216:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				num += 2;
				continue;
			}
			if ((uint)(b - 217) <= 1u)
			{
				return false;
			}
			int num2 = (f[num + 2] << 8) | f[num + 3];
			if (num2 < 2 || num + 2 + num2 > f.Length)
			{
				return false;
			}
			if ((uint)(b - 192) <= 1u)
			{
				if (num2 < 7)
				{
					return false;
				}
				h = (f[num + 5] << 8) | f[num + 6];
				w = (f[num + 7] << 8) | f[num + 8];
				return true;
			}
			if (b >= 194 && b <= 207 && b != 196 && b != 200 && b != 204)
			{
				return false;
			}
			num += 2 + num2;
		}
		return false;
	}

	public static int GifFrames(byte[] f)
	{
		int i = 13;
		if (f.Length < 14)
		{
			return -1;
		}
		if ((f[10] & 0x80) != 0)
		{
			i += 3 << (f[10] & 7) + 1;
		}
		int num = 0;
		while (i < f.Length)
		{
			switch (f[i])
			{
			case 59:
				return num;
			case 33:
				if (i + 2 > f.Length || !SkipSub(f, ref i, i + 2))
				{
					return -1;
				}
				break;
			case 44:
				if (i + 10 <= f.Length)
				{
					byte b = f[i + 9];
					int num2 = i + 10;
					if ((b & 0x80) != 0)
					{
						num2 += 3 << (b & 7) + 1;
					}
					if (num2 + 1 > f.Length || !SkipSub(f, ref i, num2 + 1))
					{
						return -1;
					}
					if (++num > 500)
					{
						return num;
					}
					break;
				}
				goto default;
			default:
				return -1;
			}
		}
		return -1;
	}

	private static bool SkipSub(byte[] f, ref int i, int start)
	{
		byte b;
		for (int j = start; j < f.Length; j += b + 1)
		{
			b = f[j];
			if (b == 0)
			{
				i = j + 1;
				return true;
			}
		}
		return false;
	}
}
