using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public readonly record struct CorsairDramInfo(ushort Vid, ushort Pid, byte Protocol, string Firmware)
{
	public const int Length = 32;

	public static CorsairDramInfo Parse(ReadOnlySpan<byte> info)
	{
		if (info.Length != 32)
		{
			throw new ArgumentException("Corsair device info must be 32 bytes", "info");
		}
		ushort vid = (ushort)(info[0] | (info[1] << 8));
		ushort pid = (ushort)(info[2] | (info[3] << 8));
		string firmware = info[9] + "." + info[8] + "." + ((info[11] << 8) | info[10]);
		return new CorsairDramInfo(vid, pid, info[28], firmware);
	}
}
