using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class CorsairCommanderCoreProtocol
{
	internal const ushort Vid = 6940;

	internal const ushort Pid = 3100;

	internal const int ReportLength = 97;

	internal const int ResponseLength = 96;

	internal const int Channels = 7;

	internal const int PumpLeds = 29;

	internal const int FanSlots = 34;

	internal const int RgbBytes = 699;

	internal const int ReplyTimeoutMs = 250;

	internal const int MaxReplies = 4;

	internal static byte[] Command(byte command, byte channel, params byte[] data)
	{
		if (data.Length > 93)
		{
			throw new ArgumentOutOfRangeException("data");
		}
		byte[] array = new byte[97];
		array[1] = 8;
		array[2] = command;
		array[3] = channel;
		data.CopyTo(array, 4);
		return array;
	}

	internal static byte[] Firmware()
	{
		return Command(2, 19);
	}

	internal static byte[] Mode(bool software)
	{
		return Command(1, 3, 0, (byte)((!software) ? 1 : 2));
	}

	internal static byte[] Open(byte endpoint)
	{
		return Command(13, 0, endpoint, 0);
	}

	internal static byte[] CloseEndpoint()
	{
		return Command(5, 1, default(byte));
	}

	internal static byte[] ReadLeds()
	{
		return Command(8, 0, 1);
	}

	internal static byte[] ReadMode()
	{
		return Command(2, 3);
	}

	internal static bool Ticket238(CorsairCommanderCoreProfile profile, string firmware, int[] counts)
	{
		if (profile.Pid == 3100 && profile.ReportLength == 97 && firmware == "2.11.221")
		{
			return counts.SequenceEqual(new int[7] { 29, 8, 8, 0, 0, 0, 0 });
		}
		return false;
	}

	internal static bool ValidOriginalTopology(ReadOnlySpan<byte> data)
	{
		if (data.Length != 15 || data[0] != 7 || data[1] != 1 || data[2] != 8)
		{
			return false;
		}
		for (int i = 3; i < 15; i += 2)
		{
			if (data[i] > 1 || data[i + 1] > 6)
			{
				return false;
			}
		}
		return true;
	}

	internal static byte[] Topology(ReadOnlySpan<byte> original)
	{
		if (!ValidOriginalTopology(original))
		{
			throw new ArgumentException("Unrecognized Commander RGB topology");
		}
		return WriteFirst(13, original, original.Length);
	}

	internal static bool TryTopology(ReadOnlySpan<byte> payload, out byte[] original)
	{
		original = Array.Empty<byte>();
		if (payload.Length < 17 || payload[0] != 13 || payload[1] != 0 || !ValidOriginalTopology(payload.Slice(2, 15)))
		{
			return false;
		}
		original = payload.Slice(2, 15).ToArray();
		return true;
	}

	internal static bool TryReply(ReadOnlySpan<byte> input, byte command, out int payloadOffset, out byte status, int reportLength = 97)
	{
		payloadOffset = 0;
		status = byte.MaxValue;
		int num = ((input.Length == reportLength && input[0] == 0) ? 1 : ((input.Length != reportLength - 1) ? (-1) : 0));
		if (num < 0 || input[num] != 0 || input[num + 1] != command)
		{
			return false;
		}
		status = input[num + 2];
		payloadOffset = num + 3;
		return true;
	}

	internal static bool TryFirmware(ReadOnlySpan<byte> payload, out string version)
	{
		version = ((payload.Length >= 3) ? (payload[0] + "." + payload[1] + "." + payload[2]) : "truncated");
		if (payload.Length >= 3 && payload[0] == 2 && payload[1] != byte.MaxValue)
		{
			return payload[2] != byte.MaxValue;
		}
		return false;
	}

	internal static bool TryLedCounts(ReadOnlySpan<byte> payload, out int[] counts, out string reason)
	{
		counts = Array.Empty<int>();
		reason = "led_table_shape";
		if (payload.Length < 31 || payload[0] != 15 || payload[1] != 0 || payload[2] != 7)
		{
			return false;
		}
		int[] array = new int[7];
		for (int i = 0; i < 7; i++)
		{
			int num = 3 + i * 4;
			int num2 = payload[num] | (payload[num + 1] << 8);
			int num3 = payload[num + 2] | (payload[num + 3] << 8);
			if ((uint)(num2 - 2) > 1u)
			{
				reason = "led_mode_" + i + "_" + num2;
				return false;
			}
			if (num2 == 3)
			{
				if (i == 0 || num3 != 0)
				{
					reason = "disconnected_count_" + i + "_" + num3;
					return false;
				}
			}
			else
			{
				bool flag2;
				if (i == 0)
				{
					bool flag = ((num3 == 24 || num3 == 29) ? true : false);
					flag2 = !flag;
				}
				else
				{
					bool flag = ((num3 < 1 || num3 > 34) ? true : false);
					flag2 = flag;
				}
				if (flag2)
				{
					reason = "led_count_" + i + "_" + num3;
					return false;
				}
			}
			array[i] = num3;
		}
		counts = array;
		reason = "ok";
		return true;
	}

	internal static byte[] Topology()
	{
		byte[] array = new byte[15]
		{
			7, 1, 8, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0
		};
		for (int i = 3; i < array.Length; i += 2)
		{
			array[i] = 1;
			array[i + 1] = 6;
		}
		return WriteFirst(13, array, array.Length);
	}

	private static byte[] WriteFirst(byte type, ReadOnlySpan<byte> data, int total, CorsairCommanderCoreProfile? profile = null)
	{
		if ((object)profile == null)
		{
			profile = CorsairCommanderCoreProfile.Original;
		}
		byte[] array = new byte[6 + Math.Min(data.Length, profile.ReportLength - 10)];
		array[0] = (byte)(total + 2);
		array[1] = (byte)(total + 2 >> 8);
		array[4] = type;
		data.Slice(0, array.Length - 6).CopyTo(array.AsSpan(6));
		return profile.Command(6, 0, array);
	}

	internal static byte[][] FramePackets(int[] counts, ReadOnlySpan<Rgb8> colors, CorsairCommanderCoreProfile? profile = null)
	{
		if ((object)profile == null)
		{
			profile = CorsairCommanderCoreProfile.Original;
		}
		bool flag = counts.Length != 7;
		if (!flag)
		{
			int num = counts[0];
			bool flag2 = ((num == 24 || num == 29) ? true : false);
			flag = !flag2;
		}
		if (flag || counts.Skip(1).Any((int n) => (n < 0 || n > 34) ? true : false) || colors.Length != counts.Sum())
		{
			throw new ArgumentException("CORE RGB topology/frame mismatch");
		}
		byte[] array = new byte[699];
		int num2 = 0;
		for (int num3 = 0; num3 < 7; num3++)
		{
			int num4 = ((num3 != 0) ? ((counts[0] + (num3 - 1) * 34) * 3) : 0);
			for (int num5 = 0; num5 < counts[num3]; num5++)
			{
				Rgb8 rgb = colors[num2++];
				array[num4++] = rgb.R;
				array[num4++] = rgb.G;
				array[num4++] = rgb.B;
			}
		}
		List<byte[]> list = new List<byte[]>
		{
			profile.Resize(Open(34)),
			WriteFirst(18, array, array.Length, profile)
		};
		for (int num6 = profile.ReportLength - 10; num6 < array.Length; num6 += profile.ReportLength - 4)
		{
			list.Add(profile.Command(7, 0, array.AsSpan(num6, Math.Min(profile.ReportLength - 4, array.Length - num6)).ToArray()));
		}
		list.Add(profile.Resize(CloseEndpoint()));
		return list.ToArray();
	}

	internal static bool TailZero(ReadOnlySpan<byte> report, int start)
	{
		for (int i = start; i < report.Length; i++)
		{
			if (report[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
