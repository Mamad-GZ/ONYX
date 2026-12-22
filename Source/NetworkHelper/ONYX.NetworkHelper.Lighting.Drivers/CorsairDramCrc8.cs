using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class CorsairDramCrc8
{
	private static readonly byte[] Table = Build();

	public static byte Compute(ReadOnlySpan<byte> data)
	{
		byte b = 0;
		ReadOnlySpan<byte> readOnlySpan = data;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			byte b2 = readOnlySpan[i];
			b = Table[b ^ b2];
		}
		return b;
	}

	private static byte[] Build()
	{
		byte[] array = new byte[256];
		for (int i = 0; i < 256; i++)
		{
			byte b = (byte)i;
			for (int j = 0; j < 8; j++)
			{
				b = (((b & 0x80) != 0) ? ((byte)((b << 1) ^ 7)) : ((byte)(b << 1)));
			}
			array[i] = b;
		}
		return array;
	}
}
