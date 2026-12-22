using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RyujinLcdProtocol
{
	public sealed record Disk(int TotalKb, int FreeKb, int JpgMap, int GifMap)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dqS());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUE());
			builder.Append(TotalKb.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUe());
			builder.Append(FreeKb.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUL());
			builder.Append(JpgMap.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUl());
			builder.Append(GifMap.ToString());
			return true;
		}
	}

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
		byte[] obj = new byte[5] { 236, 114, 1, 0, 0 };
		obj[3] = type;
		obj[4] = slot;
		return Cmd(obj);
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
			byte[] obj = new byte[7] { 236, 127, 2, 0, 0, 0, 0 };
			obj[3] = (byte)len;
			obj[4] = (byte)(len >> 8);
			obj[5] = (byte)(len >> 16);
			obj[6] = (byte)(len >> 24);
			return Cmd(obj);
		}
		byte[] obj2 = new byte[5] { 236, 127, 2, 0, 0 };
		obj2[3] = (byte)len;
		obj2[4] = (byte)(len >> 8);
		return Cmd(obj2);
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
		byte[] obj = new byte[8] { 236, 93, 0, 1, 0, 1, 0, 5 };
		obj[4] = kind;
		obj[6] = slot;
		return Cmd(obj);
	}

	public static byte[] Play(byte kind, byte slot)
	{
		byte[] obj = new byte[5] { 236, 81, 0, 1, 0 };
		obj[2] = kind;
		obj[4] = slot;
		return Cmd(obj);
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
		byte[] obj = new byte[6] { 236, 96, 0, 1, 16, 0 };
		obj[5] = slot;
		return Cmd(obj);
	}

	public static byte[] Slideshow3()
	{
		return Cmd(236, 81, 31);
	}

	public static byte[] Sys3Begin(int count)
	{
		byte[] obj = new byte[4] { 236, 82, 130, 0 };
		obj[3] = (byte)(count - 1);
		byte[] array = Cmd(obj);
		Array.Copy(SysTail, 0, array, 4, SysTail.Length);
		return array;
	}

	public static byte[] Sys3Commit(int count)
	{
		byte[] obj = new byte[4] { 236, 82, 2, 0 };
		obj[3] = (byte)(count - 1);
		byte[] array = Cmd(obj);
		Array.Copy(Sys3CommitTail, 0, array, 4, Sys3CommitTail.Length);
		return array;
	}

	public static byte[] Sys3Item(int index, string label, string value)
	{
		if (index < 0 || index >= 3 || false || !SysTextOk(label, value))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PF());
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
		if (label.Any((char c) => (c < ' ' || c > '~') ? true : false) || value.Any((char c) => (c < ' ' || c > '~') && _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUM().IndexOf(c) < 0))
		{
			return false;
		}
		return Encoding.UTF8.GetByteCount(value) <= 24;
	}

	public static byte[] SysItem(int index, string label, string value)
	{
		if (index < 0 || index >= 4 || false || !SysTextOk(label, value))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PF());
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
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy());
		}
		if (value < 0 || value > 100)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk());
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
		byte[] r2 = r;
		if (model.Gen != 3)
		{
			return Allowed(r2);
		}
		if (r2 == null || r2.Length != 64 || r2[0] != 236)
		{
			return false;
		}
		int slots = model.Slots;
		switch (r2[1])
		{
		case 113:
			if (r2[2] == 1 && r2[3] == 1)
			{
				return Zero(4);
			}
			return false;
		case 220:
		case 241:
			return Zero(2);
		case 114:
			if (r2[2] == 1 && (r2[3] == 1 || r2[3] == 2) && r2[4] < slots)
			{
				return Zero(5);
			}
			return false;
		case 115:
		{
			byte b4 = r2[2];
			if (b4 == 1 || b4 == 3 || b4 == byte.MaxValue)
			{
				return Zero(3);
			}
			return false;
		}
		case 127:
			if (r2[2] == 2)
			{
				return Zero(7);
			}
			return false;
		case 93:
			if (r2[2] == 0 && r2[3] == 1 && r2[7] == 5 && Zero(8))
			{
				if (r2[4] != 16 || r2[5] != 1 || r2[6] >= slots)
				{
					if (r2[4] == 20 && r2[5] == 0)
					{
						return r2[6] == 0;
					}
					return false;
				}
				return true;
			}
			return false;
		case 81:
		{
			bool flag = r2[2] == 16 && r2[3] == 1 && r2[4] < slots;
			if (!flag)
			{
				byte b3 = r2[2];
				flag = (b3 == 20 || b3 == 31 || b3 == 33) && r2[3] == 0 && r2[4] == 0;
			}
			if (flag)
			{
				return Zero(5);
			}
			return false;
		}
		case 96:
			if (r2[2] == 0 && r2[3] == 1 && r2[4] == 16 && r2[5] < slots)
			{
				return Zero(6);
			}
			return false;
		case 82:
			if (r2[2] != 130 || r2[3] >= 3 || !r2.Skip(4).Take(SysTail.Length).SequenceEqual(SysTail) || !Zero(4 + SysTail.Length))
			{
				if (r2[2] == 2 && r2[3] < 3 && r2.Skip(4).Take(Sys3CommitTail.Length).SequenceEqual(Sys3CommitTail))
				{
					return Zero(4 + Sys3CommitTail.Length);
				}
				return false;
			}
			return true;
		case 83:
			if (r2[2] < 3)
			{
				return r2.Skip(3).Take(18).All((byte b2) => b2 == 0 || (b2 >= 32 && b2 <= 126));
			}
			return false;
		case 92:
			if (r2[2] == 1)
			{
				return r2[7] <= 100;
			}
			return false;
		default:
			return false;
		}
		bool Zero(int from)
		{
			return r2.Skip(from).All((byte b2) => b2 == 0);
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
			byte b5 = r[2];
			if (b5 == 1 || b5 == 3 || b5 == byte.MaxValue)
			{
				return true;
			}
			return false;
		}
		case 127:
			return r[2] == 2;
		case 93:
		{
			bool flag2 = r[2] == 0 && r[3] == 1;
			if (flag2)
			{
				flag2 = ((uint)(r[4] - 16) <= 1u && r[5] == 1 && r[6] < 8) || (r[4] == 20 && r[5] == 0 && r[6] == 0);
			}
			return flag2;
		}
		case 81:
		{
			bool flag = (uint)(r[2] - 16) <= 1u && r[3] == 1 && r[4] < 8;
			if (!flag)
			{
				byte b4 = r[2];
				flag = (b4 == 20 || b4 == 33) && r[3] == 0 && r[4] == 0;
			}
			return flag;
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
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (f == null || f.Length < 32 || f.Length > 16777216)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
			return false;
		}
		switch (type)
		{
		case 1:
		{
			if (!JpegDims(f, out var w, out var h))
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
				return false;
			}
			if (w != 320 || h != 240)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw();
				return false;
			}
			frames = 1;
			return true;
		}
		case 2:
			if (f[0] != 71 || f[1] != 73 || f[2] != 70 || f[3] != 56 || (f[4] != 55 && f[4] != 57) || f[5] != 97)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
				return false;
			}
			if (f[6] + (f[7] << 8) != 320 || f[8] + (f[9] << 8) != 240)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw();
				return false;
			}
			frames = GifFrames(f);
			if (frames < 0)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
				return false;
			}
			if (frames < 1 || frames > 500)
			{
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mx();
				return false;
			}
			return true;
		default:
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nm();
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
			switch (b)
			{
			case 192:
			case 193:
				if (num2 < 7)
				{
					return false;
				}
				h = (f[num + 5] << 8) | f[num + 6];
				w = (f[num + 7] << 8) | f[num + 8];
				return true;
			case 194:
			case 195:
			case 197:
			case 198:
			case 199:
			case 201:
			case 202:
			case 203:
			case 205:
			case 206:
			case 207:
				return false;
			default:
				num += 2 + num2;
				break;
			}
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
		if ((f[10] & 0x80u) != 0)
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
				if (i + 2 <= f.Length && SkipSub(f, ref i, i + 2))
				{
					continue;
				}
				return -1;
			case 44:
				if (i + 10 <= f.Length)
				{
					byte b = f[i + 9];
					int num2 = i + 10;
					if ((b & 0x80u) != 0)
					{
						num2 += 3 << (b & 7) + 1;
					}
					if (num2 + 1 > f.Length || !SkipSub(f, ref i, num2 + 1))
					{
						return -1;
					}
					if (++num <= 500)
					{
						continue;
					}
					return num;
				}
				break;
			}
			return -1;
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
