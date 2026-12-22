using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class Lc3LcdProtocol
{
	public sealed record Identity(string Model, string MainFirmware, string SecondaryFirmware, string Vendor)
	{
		public bool Compatible
		{
			get
			{
				if (string.Equals(Model, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nN(), StringComparison.Ordinal))
				{
					return MainFirmware.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUB(), StringComparison.Ordinal);
				}
				return false;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUb());
			builder.Append((object?)Model);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUC());
			builder.Append((object?)MainFirmware);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUc());
			builder.Append((object?)SecondaryFirmware);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUD());
			builder.Append((object?)Vendor);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUd());
			builder.Append(Compatible.ToString());
			return true;
		}
	}

	public sealed record Disk(int TotalKb, int FreeKb)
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
			return true;
		}
	}

	public const ushort Vid = 2821;

	public const ushort Pid = 6991;

	public const ushort UsagePage = 65394;

	public const ushort Usage = 161;

	public const byte BulkOut = 2;

	public const int Report = 65;

	public const int ConfigLength = 14;

	public const int Width = 480;

	public const int Height = 480;

	public const int Chunk = 4096;

	public const int JpegSlots = 10;

	public const int MaxJpegBytes = 60000;

	public const int AnimationSlots = 6;

	public const int MaxAnimationBytes = 16777216;

	public const int SysMaxItems = 1;

	public const int SysLabelLength = 17;

	public const int SysValueLength = 5;

	public const string Model = "ROG STRIX LC III LCD";

	public const string SourceCommit = "9a0b896b6c6ac428462a7c674c9fdd9011d15879";

	private static byte[] Frame(params byte[] bytes)
	{
		byte[] array = new byte[65];
		array[0] = 236;
		Array.Copy(bytes, 0, array, 1, bytes.Length);
		return array;
	}

	public static bool IsReadCommand(byte command)
	{
		switch (command)
		{
		case 129:
		case 130:
		case 133:
		case 134:
		case 137:
		case 208:
		case 220:
		case 221:
		case 241:
			return true;
		default:
			return false;
		}
	}

	public static byte[] Read(byte command)
	{
		if (!IsReadCommand(command))
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NF());
		}
		return Frame(command);
	}

	public static byte[] Status()
	{
		return Read(220);
	}

	public static byte[] DiskInfo()
	{
		return Read(241);
	}

	public static byte[] BeginUpload()
	{
		return Frame(113, 1, 1);
	}

	public static byte[] OpenSlot()
	{
		return Frame(115, 1);
	}

	public static byte[] CommitUpload()
	{
		return Frame(115, 255);
	}

	public static byte[] DeleteSlot()
	{
		return Frame(115, 3);
	}

	public static byte[] Preset()
	{
		return Frame(81, 20);
	}

	public static byte[] Blank()
	{
		return Frame(81, 0);
	}

	public static byte[] SysConfig()
	{
		return Frame(94, 0, 0, 0, 0, 0, 1, 255, 255, 255, 1, 255, 255, 255, 0, 255, 255, 255, 0, 255, 255, 255, 0, 255, 255, 255, 0, 255, 255, 255);
	}

	public static byte[] StageSys()
	{
		return Frame(93, 0, 1, 33, 0, 0, 0, 0, 5);
	}

	public static byte[] CommitSys()
	{
		return Frame(81, 31);
	}

	public static bool SysTextOk(string? label, string? value)
	{
		if (!string.IsNullOrWhiteSpace(label) && label.Length <= 17 && label.All((char c) => c >= ' ' && c <= '~') && value != null)
		{
			int length = value.Length;
			if (length > 0 && length <= 5)
			{
				if (!(value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf()))
				{
					if (value.All(delegate(char c)
					{
						switch (c)
						{
						case '+':
						case '-':
						case '.':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
							return true;
						default:
							return false;
						}
					}) && double.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
					{
						return double.IsFinite(result);
					}
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public static byte[] SysValue(string label, string value)
	{
		if (!SysTextOk(label, value))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NG());
		}
		byte[] array = Frame(95, 0, 0);
		Encoding.ASCII.GetBytes(label).CopyTo(array, 4);
		Encoding.ASCII.GetBytes(value.PadLeft(5)).CopyTo(array, 21);
		return array;
	}

	private static bool SysValueAllowed(byte[] r)
	{
		if (r[2] != 0 || r[3] != 0 || r.Skip(26).Any((byte b) => b != 0))
		{
			return false;
		}
		string label = Encoding.ASCII.GetString(r, 4, 17).TrimEnd('\0');
		string value = Encoding.ASCII.GetString(r, 21, 5).TrimStart(' ');
		if (SysTextOk(label, value))
		{
			return r.SequenceEqual(SysValue(label, value));
		}
		return false;
	}

	private static byte Slot(int slot)
	{
		if (slot < 0 || slot >= 10)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ng());
		}
		return (byte)slot;
	}

	public static byte[] SelectJpeg(int slot)
	{
		byte[] obj = new byte[4] { 114, 1, 1, 0 };
		obj[3] = Slot(slot);
		return Frame(obj);
	}

	public static byte[] StageJpeg(int slot)
	{
		byte[] obj = new byte[9] { 93, 0, 1, 17, 1, 0, 0, 0, 5 };
		obj[5] = Slot(slot);
		return Frame(obj);
	}

	public static byte[] PlayJpeg(int slot)
	{
		byte[] obj = new byte[4] { 81, 17, 1, 0 };
		obj[3] = Slot(slot);
		return Frame(obj);
	}

	private static byte AnimationSlot(int slot)
	{
		if (slot < 0 || slot >= 6)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ng());
		}
		return (byte)slot;
	}

	public static byte[] SelectAnimation(int slot)
	{
		return Frame(114, 1, 0, AnimationSlot(slot));
	}

	public static byte[] StageAnimation(int slot)
	{
		byte[] obj = new byte[9] { 93, 0, 1, 20, 1, 0, 0, 0, 1 };
		obj[5] = AnimationSlot(slot);
		return Frame(obj);
	}

	public static byte[] PlayAnimation(int slot)
	{
		byte[] obj = new byte[4] { 81, 20, 1, 0 };
		obj[3] = AnimationSlot(slot);
		return Frame(obj);
	}

	public static byte[] AnimationLength(int length)
	{
		if (length <= 0 || length > 16777216)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NH());
		}
		return Frame(127, 2, (byte)length, (byte)(length >> 8), (byte)(length >> 16), (byte)(length >> 24));
	}

	public static byte[] JpegLength(int length)
	{
		if (length <= 0 || length > 60000)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NH());
		}
		return Frame(127, 2, (byte)length, (byte)(length >> 8));
	}

	public static byte[] WriteBacklight(byte[] config, int percent)
	{
		if (percent < 0 || percent > 100)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nh());
		}
		byte[] array = CopyConfig(config);
		array[2] = (array[6] = (array[12] = (byte)percent));
		return WriteConfig(array);
	}

	public static byte[] WriteRotation(byte[] config, int degrees)
	{
		if (degrees != 0 && degrees != 15)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NI());
		}
		byte[] array = CopyConfig(config);
		array[0] = (byte)degrees;
		return WriteConfig(array);
	}

	private static byte[] CopyConfig(byte[] config)
	{
		if (config == null || config.Length != 14)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ni(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iQ());
		}
		return (byte[])config.Clone();
	}

	private static byte[] WriteConfig(byte[] config)
	{
		byte[] array = Frame(92, 1);
		Array.Copy(config, 0, array, 3, 14);
		return array;
	}

	public static bool Allowed(byte[]? r)
	{
		byte[] r2 = r;
		if (r2 == null || r2.Length != 65 || r2[0] != 236)
		{
			return false;
		}
		if (IsReadCommand(r2[1]))
		{
			return Zero(2);
		}
		int num2;
		switch (r2[1])
		{
		case 113:
			if (r2[2] == 1 && r2[3] == 1)
			{
				return Zero(4);
			}
			return false;
		case 114:
			if (r2[2] == 1 && ((r2[3] == 1 && r2[4] < 10) || (r2[3] == 0 && r2[4] < 6)))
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
				uint num = ReadUInt32(r2, 3);
				if (num != 0 && num <= 16777216)
				{
					num2 = (Zero(7) ? 1 : 0);
					goto IL_02ef;
				}
			}
			num2 = 0;
			goto IL_02ef;
		case 81:
		{
			byte b3 = r2[2];
			if (((b3 != 0 && b3 != 20 && b3 != 31) || !Zero(3)) && (r2[2] != 17 || r2[3] != 1 || r2[4] >= 10 || !Zero(5)))
			{
				if (r2[2] == 20 && r2[3] == 1 && r2[4] < 6)
				{
					return Zero(5);
				}
				return false;
			}
			return true;
		}
		case 93:
			if (!r2.SequenceEqual(StageSys()))
			{
				if (r2[2] == 0 && r2[3] == 1 && r2[5] == 1 && r2[7] == 0 && r2[8] == 0 && Zero(10))
				{
					if (r2[4] != 17 || r2[6] >= 10 || r2[9] != 5)
					{
						if (r2[4] == 20 && r2[6] < 6)
						{
							return r2[9] == 1;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		case 94:
			return r2.SequenceEqual(SysConfig());
		case 95:
			return SysValueAllowed(r2);
		case 92:
			if (r2[2] == 1 && r2[5] <= 100 && r2[9] <= 100 && r2[15] <= 100)
			{
				return Zero(17);
			}
			return false;
		default:
			{
				return false;
			}
			IL_02ef:
			return (byte)num2 != 0;
		}
		bool Zero(int from)
		{
			return r2.Skip(from).All((byte b2) => b2 == 0);
		}
	}

	public static bool IsResponse(byte[]? r, byte command)
	{
		if (r != null)
		{
			int num = r.Length;
			if (num >= 3 && num <= 65 && r[0] == 236)
			{
				return r[1] == (command & 0x7F);
			}
		}
		return false;
	}

	public static byte[]? ParseConfig(byte[]? r)
	{
		if (!IsResponse(r, 220) || r[2] != 0 || r.Length < 17)
		{
			return null;
		}
		return r.Skip(3).Take(14).ToArray();
	}

	public static string? ParseString(byte[]? r, byte command)
	{
		if (!IsResponse(r, command) || r[2] != 0)
		{
			return null;
		}
		byte[] array = r.Skip(3).TakeWhile((byte b) => b != 0).ToArray();
		if (array.Length == 0 || !array.All((byte b) => b >= 32 && b <= 126))
		{
			return null;
		}
		return Encoding.ASCII.GetString(array);
	}

	public static Disk? ParseDisk(byte[]? r)
	{
		if (!IsResponse(r, 241) || r[2] != 0 || r.Length < 12 || r[3] != 1)
		{
			return null;
		}
		uint num = ReadUInt32(r, 4);
		uint num2 = ReadUInt32(r, 8);
		if (num > int.MaxValue || num == 0 || false || num2 > num)
		{
			return null;
		}
		return new Disk((int)num, (int)num2);
	}

	private static uint ReadUInt32(byte[] b, int at)
	{
		return (uint)(b[at] | (b[at + 1] << 8) | (b[at + 2] << 16) | (b[at + 3] << 24));
	}

	public static IEnumerable<byte[]> Chunks(byte[] file, int chunkSize = 4096)
	{
		if ((chunkSize <= 0 || chunkSize > 4096) ? true : false)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUF());
		}
		for (int at = 0; at < file.Length; at += chunkSize)
		{
			byte[] array = new byte[Math.Min(chunkSize, file.Length - at)];
			Array.Copy(file, at, array, 0, array.Length);
			yield return array;
		}
	}

	public static bool ValidateJpeg(byte[]? f, out string reason)
	{
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
		if (f == null || f.Length < 32 || f.Length > 60000)
		{
			return false;
		}
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
		if (f[0] != byte.MaxValue || f[1] != 216 || f[^2] != byte.MaxValue || f[^1] != 217)
		{
			return false;
		}
		int num = 2;
		bool flag = false;
		while (num + 4 <= f.Length)
		{
			if (f[num] != byte.MaxValue)
			{
				return false;
			}
			byte b = f[num + 1];
			bool flag2;
			switch (b)
			{
			case byte.MaxValue:
				num++;
				continue;
			case 0:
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
			case 217:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			if (flag2)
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
			{
				if (flag || num2 < 11 || f[num + 4] != 8)
				{
					return false;
				}
				byte b2 = f[num + 9];
				if ((b2 != 1 && b2 != 3) || num2 != 8 + 3 * b2)
				{
					return false;
				}
				int num3 = (f[num + 5] << 8) | f[num + 6];
				if (((f[num + 7] << 8) | f[num + 8]) != 480 || num3 != 480)
				{
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw();
					return false;
				}
				flag = true;
				break;
			}
			case 193:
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
			case 218:
				if (!flag || num2 < 6 || num + 2 + num2 >= f.Length - 2)
				{
					return false;
				}
				reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				return true;
			}
			num += 2 + num2;
		}
		return false;
	}
}
