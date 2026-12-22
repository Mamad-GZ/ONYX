using System;
using System.Buffers.Binary;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public static class NvI2cInfo
{
	public const int Size = 64;

	public const uint Version = 196672u;

	public const int OffVersion = 0;

	public const int OffDisplayMask = 4;

	public const int OffIsDdcPort = 8;

	public const int OffDevAddress = 9;

	public const int OffRegAddress = 16;

	public const int OffRegAddrSize = 24;

	public const int OffData = 32;

	public const int OffSize = 40;

	public const int OffLegacySpeed = 44;

	public const int OffSpeedKhz = 48;

	public const int OffPortId = 52;

	public const int OffIsPortIdSet = 56;

	public const uint LegacySpeedUseKhz = 65535u;

	public const uint SpeedKhzDefault = 0u;

	public const uint SpeedKhz10 = 2u;

	public const byte PortId = 1;

	public const int MaxWriteSize = 64;

	public const int MaxRegisterWriteSize = 33;

	public const int MaxReadSize = 32;

	public static byte[] Build(byte devAddress8, bool hasRegister, int size, uint speedKhz = 0u)
	{
		if ((devAddress8 & 1) != 0)
		{
			throw new ArgumentException("devAddress must be the shifted 8-bit form (low bit 0)", "devAddress8");
		}
		if (size < 1 || size > 64)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		byte[] array = new byte[64];
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(0), 196672u);
		array[9] = devAddress8;
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(24), hasRegister ? 1u : 0u);
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(40), (uint)size);
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(44), 65535u);
		if (speedKhz != 0 && (speedKhz != 2 || devAddress8 != 148))
		{
			throw new ArgumentOutOfRangeException("speedKhz");
		}
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(48), speedKhz);
		array[52] = 1;
		BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(56), 1u);
		return array;
	}

	public static void SetPointers(byte[] info, nint reg, nint data)
	{
		BinaryPrimitives.WriteInt64LittleEndian(info.AsSpan(16), ((IntPtr)reg).ToInt64());
		BinaryPrimitives.WriteInt64LittleEndian(info.AsSpan(32), ((IntPtr)data).ToInt64());
	}

	public static void ClearPointers(byte[] info)
	{
		info.AsSpan(16, 8).Clear();
		info.AsSpan(32, 8).Clear();
	}

	public static uint ReadSize(ReadOnlySpan<byte> info)
	{
		return BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(40));
	}

	public static byte DevAddress(ReadOnlySpan<byte> info)
	{
		return info[9];
	}

	public static bool Validate(ReadOnlySpan<byte> info, byte[]? reg, byte[] data, bool write, out string reason)
	{
		reason = "";
		if (info.Length != 64)
		{
			reason = "length";
			return false;
		}
		if (BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(0)) != 196672)
		{
			reason = "version";
			return false;
		}
		if (BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(4)) != 0)
		{
			reason = "displayMask";
			return false;
		}
		if (info[8] != 0)
		{
			reason = "ddc";
			return false;
		}
		byte b = info[9];
		if ((b & 1) != 0)
		{
			reason = "devAddress-low-bit";
			return false;
		}
		if (GpuDenylist.Denies((byte)(b >> 1)))
		{
			reason = "denied-address";
			return false;
		}
		if (!AllZero(info.Slice(10, 6)) || !AllZero(info.Slice(28, 4)) || !AllZero(info.Slice(53, 3)) || !AllZero(info.Slice(60, 4)))
		{
			reason = "padding";
			return false;
		}
		if (!AllZero(info.Slice(16, 8)) || !AllZero(info.Slice(32, 8)))
		{
			reason = "pointer-preset";
			return false;
		}
		uint num = BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(24));
		bool num2;
		if (reg != null)
		{
			if (num != 1)
			{
				goto IL_013c;
			}
			num2 = reg.Length != 1;
		}
		else
		{
			num2 = num != 0;
		}
		if (!num2)
		{
			if (data == null)
			{
				reason = "data";
				return false;
			}
			uint num3 = BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(40));
			int num4;
			if (write)
			{
				num4 = ((reg == null) ? 64 : 33);
			}
			else
			{
				num4 = 32;
			}
			if (num3 < 1 || num3 > num4 || num3 != (uint)data.Length)
			{
				reason = "size";
				return false;
			}
			if (BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(44)) != 65535)
			{
				reason = "legacySpeed";
				return false;
			}
			uint num5 = BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(48));
			if (num5 != 0 && (num5 != 2 || DevAddress(info) != 148))
			{
				reason = "speed";
				return false;
			}
			if (info[52] != 1)
			{
				reason = "port";
				return false;
			}
			if (BinaryPrimitives.ReadUInt32LittleEndian(info.Slice(56)) != 1)
			{
				reason = "isPortIdSet";
				return false;
			}
			return true;
		}
		goto IL_013c;
		IL_013c:
		reason = "regAddrSize";
		return false;
	}

	private static bool AllZero(ReadOnlySpan<byte> s)
	{
		ReadOnlySpan<byte> readOnlySpan = s;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			if (readOnlySpan[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
