using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public static class TlLcdControllerProtocol
{
	public const ushort Vid = 1046;

	public const ushort Pid = 29554;

	public const ushort UsagePage = 65307;

	public const int PacketSize = 64;

	public const int HeaderSize = 6;

	public const byte ReportId = 1;

	public const byte Command = 161;

	public static byte[] Query()
	{
		byte[] array = new byte[64];
		array[0] = 1;
		array[1] = 161;
		return array;
	}

	public static bool Allowed(ReadOnlySpan<byte> packet)
	{
		if (packet.Length != 64 || packet[0] != 1 || packet[1] != 161)
		{
			return false;
		}
		ReadOnlySpan<byte> readOnlySpan = packet.Slice(2, packet.Length - 2);
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			if (readOnlySpan[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool TryParse(byte[]? response, out List<TlLcdControllerFanReading> fans)
	{
		fans = new List<TlLcdControllerFanReading>();
		if (response == null || response.Length < 6 || response.Length > 64 || response[0] != 1 || response[1] != 161)
		{
			return false;
		}
		byte b = response[5];
		if (b > response.Length - 6 || b % 3 != 0)
		{
			return false;
		}
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
		for (int i = 6; i < 6 + b; i += 3)
		{
			byte b2 = response[i];
			int num = (b2 >> 4) & 3;
			int num2 = b2 & 0xF;
			if (!hashSet.Add((num, num2)))
			{
				return false;
			}
			bool flag = (b2 & 0x80) != 0;
			bool flag2 = (b2 & 0x40) != 0;
			int? rpm = ((flag && !flag2) ? new int?((response[i + 1] << 8) | response[i + 2]) : ((int?)null));
			fans.Add(new TlLcdControllerFanReading(num, num2, rpm, flag, flag2));
		}
		return true;
	}
}
