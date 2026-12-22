using System;
using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class Tinyuz
{
	private sealed class Writer
	{
		public readonly List<byte> Code = new List<byte> { 0, 0, 0, 0 };

		private int _typesIndex;

		private int _typeCount;

		public int DictPosBack = 1;

		public bool HaveDataBack;

		public int DictSizeMax = 1;

		private readonly bool _literalLines;

		public Writer(bool literalLines)
		{
			_literalLines = literalLines;
		}

		private void OutType(bool bit)
		{
			if (_typeCount == 0)
			{
				_typesIndex = Code.Count;
				Code.Add(0);
			}
			if (bit)
			{
				Code[_typesIndex] = (byte)(Code[_typesIndex] | (1 << _typeCount));
			}
			_typeCount++;
			if (_typeCount == 8)
			{
				_typeCount = 0;
			}
		}

		private void OutLen(int value, int packBits)
		{
			int num = value;
			int num2 = 1;
			while (true)
			{
				int num3 = 1 << num2 * packBits;
				if (num < num3)
				{
					break;
				}
				num -= num3;
				num2++;
			}
			int num4 = num2;
			while (num4 > 0)
			{
				num4--;
				for (int i = 0; i < packBits; i++)
				{
					OutType(((num >> num4 * packBits + i) & 1) == 1);
				}
				OutType(num4 > 0);
			}
		}

		private void OutDictPos(int saved)
		{
			bool flag = saved >= 128;
			int num = (flag ? (saved - 128) : saved);
			Code.Add((byte)((num & 0x7F) | (flag ? 128 : 0)));
			if (flag)
			{
				OutLen(num >> 7, 2);
			}
		}

		public void OutLiterals(byte[] data, int start, int len)
		{
			if (_literalLines && len >= 15)
			{
				OutCtrl(1);
				OutLen(len - 15, 2);
				for (int i = 0; i < len; i++)
				{
					Code.Add(data[start + i]);
				}
			}
			else
			{
				for (int j = 0; j < len; j++)
				{
					OutType(bit: true);
					Code.Add(data[start + j]);
				}
			}
			HaveDataBack = true;
		}

		public void OutDict(int matchLen, int distance)
		{
			OutType(bit: false);
			DictSizeMax = Math.Max(DictSizeMax, distance);
			bool flag = DictPosBack == distance && HaveDataBack;
			int num = matchLen - 2;
			if (!flag && distance > 2687)
			{
				num--;
			}
			OutLen(num, 1);
			if (HaveDataBack)
			{
				OutType(flag);
			}
			if (!flag)
			{
				OutDictPos(distance);
			}
			HaveDataBack = false;
			DictPosBack = distance;
		}

		public void OutCtrl(int ctrl)
		{
			OutType(bit: false);
			OutLen(ctrl, 1);
			if (HaveDataBack)
			{
				OutType(bit: false);
			}
			OutDictPos(0);
		}

		public byte[] Finish()
		{
			OutCtrl(3);
			byte[] bytes = BitConverter.GetBytes((uint)DictSizeMax);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			for (int i = 0; i < 4; i++)
			{
				Code[i] = bytes[i];
			}
			return Code.ToArray();
		}
	}

	private sealed class Reader
	{
		private readonly byte[] _code;

		public int At;

		private uint _types;

		private int _typeCount;

		public Reader(byte[] code)
		{
			_code = code;
			At = 4;
		}

		public byte ReadByte()
		{
			if (At >= _code.Length)
			{
				throw new InvalidOperationException("tinyuz: truncated");
			}
			return _code[At++];
		}

		private uint ReadLowBits(int bitCount)
		{
			int typeCount = _typeCount;
			uint types = _types;
			if (typeCount >= bitCount)
			{
				_typeCount = typeCount - bitCount;
				_types = types >> bitCount;
				return types;
			}
			uint num = ReadByte();
			int num2 = bitCount - typeCount;
			_typeCount = 8 - num2;
			_types = num >> num2;
			return types | (num << typeCount);
		}

		public bool ReadBit()
		{
			return (ReadLowBits(1) & 1) == 1;
		}

		public int UnpackLen(int packBits)
		{
			uint num = (uint)((1 << packBits) - 1);
			int num2 = 0;
			while (true)
			{
				uint num3 = ReadLowBits(packBits + 1);
				num2 = (num2 << packBits) + (int)(num3 & num);
				if ((num3 & (uint)(1 << packBits)) == 0)
				{
					break;
				}
				num2++;
			}
			return num2;
		}

		public int UnpackDictPos()
		{
			int num = ReadByte();
			if (num < 128)
			{
				return num;
			}
			return ((num & 0x7F) | (UnpackLen(2) << 7)) + 128;
		}

		public void ClipEnd()
		{
			_typeCount = 0;
		}
	}

	private const int HeaderLen = 4;

	private const int MinLiteralLine = 15;

	private const int MinMatch = 2;

	private const int BigPosForLen = 2687;

	private const int CtrlLiteralLine = 1;

	private const int CtrlClipEnd = 2;

	private const int CtrlStreamEnd = 3;

	private const int MaxMatch = 65535;

	public const int FirmwareDict = 4096;

	public static byte[] Compress(byte[] input, int dictSize = 4096, bool literalLines = true)
	{
		int window = Math.Max(1, dictSize);
		Writer writer = new Writer(literalLines);
		int num = 0;
		int num2 = 0;
		while (num2 < input.Length)
		{
			if (BestMatch(input, num2, window, writer.DictPosBack, writer.HaveDataBack, out var bestLen, out var bestDist))
			{
				if (num < num2)
				{
					writer.OutLiterals(input, num, num2 - num);
				}
				writer.OutDict(bestLen, bestDist);
				num2 += bestLen;
				num = num2;
			}
			else
			{
				num2++;
			}
		}
		if (num < input.Length)
		{
			writer.OutLiterals(input, num, input.Length - num);
		}
		return writer.Finish();
	}

	private static bool BestMatch(byte[] input, int cursor, int window, int repeatDistance, bool haveDataBack, out int bestLen, out int bestDist)
	{
		bestLen = 0;
		bestDist = 0;
		int maxLen = Math.Min(input.Length - cursor, 65535);
		if (maxLen < 2)
		{
			return false;
		}
		int num = Math.Min(cursor, window);
		bool flag = false;
		for (int i = 1; i <= num; i++)
		{
			int num2 = MatchLenAt(i);
			int num3 = ((i > 2687) ? 3 : 2);
			if (num2 >= num3 && (!flag || num2 > bestLen))
			{
				flag = true;
				bestLen = num2;
				bestDist = i;
				if (num2 == maxLen)
				{
					break;
				}
			}
		}
		if (repeatDistance >= 1 && repeatDistance <= num)
		{
			int num4 = MatchLenAt(repeatDistance);
			int num5 = ((!haveDataBack && repeatDistance > 2687) ? 3 : 2);
			if (num4 >= num5 && (!flag || num4 + 1 >= bestLen))
			{
				bestLen = num4;
				bestDist = repeatDistance;
				return true;
			}
		}
		return flag;
		int MatchLenAt(int distance)
		{
			int num6 = cursor - distance;
			int j;
			for (j = 0; j < maxLen && input[num6 + j] == input[cursor + j]; j++)
			{
			}
			return j;
		}
	}

	public static byte[] Decompress(byte[] code, int maxOut)
	{
		if (code.Length < 4)
		{
			throw new InvalidOperationException("tinyuz: truncated");
		}
		Reader reader = new Reader(code);
		List<byte> list = new List<byte>();
		int num = 1;
		bool flag = false;
		while (true)
		{
			if (reader.ReadBit())
			{
				if (list.Count >= maxOut)
				{
					throw new InvalidOperationException("tinyuz: too large");
				}
				flag = true;
				list.Add(reader.ReadByte());
				continue;
			}
			int num2 = reader.UnpackLen(1);
			int num3;
			if (flag && reader.ReadBit())
			{
				num3 = num;
			}
			else
			{
				num3 = reader.UnpackDictPos();
				if (num3 > 2687)
				{
					num2++;
				}
			}
			flag = false;
			if (num3 != 0)
			{
				int num4 = num2 + 2;
				num = num3;
				if (num3 > list.Count)
				{
					throw new InvalidOperationException("tinyuz: bad distance");
				}
				if (list.Count + num4 > maxOut)
				{
					break;
				}
				int num5 = list.Count - num3;
				for (int i = 0; i < num4; i++)
				{
					list.Add(list[num5 + i]);
				}
				continue;
			}
			switch (num2)
			{
			case 1:
			{
				int num6 = reader.UnpackLen(2) + 15;
				if (list.Count + num6 > maxOut)
				{
					throw new InvalidOperationException("tinyuz: too large");
				}
				for (int j = 0; j < num6; j++)
				{
					list.Add(reader.ReadByte());
				}
				flag = true;
				break;
			}
			case 2:
				num = 1;
				reader.ClipEnd();
				break;
			case 3:
				return list.ToArray();
			default:
				throw new InvalidOperationException("tinyuz: control " + num2);
			}
		}
		throw new InvalidOperationException("tinyuz: too large");
	}
}
