using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record CorsairCommanderCoreProfile(ushort Pid, int ReportLength, string Name)
{
	internal static readonly CorsairCommanderCoreProfile Original = new CorsairCommanderCoreProfile(3100, 97, "CORE / ELITE CAPELLIX");

	internal static CorsairCommanderCoreProfile? For(ushort pid)
	{
		switch (pid)
		{
		case 3100:
			return Original;
		case 3122:
			return new CorsairCommanderCoreProfile(pid, 65, "CORE v3");
		case 3101:
		case 3132:
		case 3133:
		case 3134:
			return new CorsairCommanderCoreProfile(pid, 97, "CORE");
		default:
			return null;
		}
	}

	internal bool Accepts(in HidCandidate c)
	{
		if (c.Vid == 6940 && c.Pid == Pid && c.Interface == 0 && c.UsagePage == 65346 && c.Usage == 1 && c.OutputLen == ReportLength)
		{
			if (c.InputLen != ReportLength)
			{
				return c.InputLen == ReportLength - 1;
			}
			return true;
		}
		return false;
	}

	internal bool Firmware(ReadOnlySpan<byte> p, out string version)
	{
		version = ((p.Length >= 3) ? (p[0] + "." + p[1] + "." + p[2]) : "truncated");
		bool flag = p.Length >= 3;
		if (flag)
		{
			bool flag2;
			if (Pid == 3100)
			{
				flag2 = p[0] == 2;
			}
			else
			{
				byte b = p[0];
				bool flag3 = (uint)(b - 1) <= 1u;
				flag2 = flag3;
			}
			flag = flag2;
		}
		if (flag && p[1] != byte.MaxValue)
		{
			return p[2] != byte.MaxValue;
		}
		return false;
	}

	internal byte[] Command(byte command, byte channel, params byte[] data)
	{
		if (data.Length > ReportLength - 4)
		{
			throw new ArgumentOutOfRangeException("data");
		}
		byte[] array = new byte[ReportLength];
		array[1] = 8;
		array[2] = command;
		array[3] = channel;
		data.CopyTo(array, 4);
		return array;
	}

	internal byte[] Resize(byte[] packet)
	{
		if (packet.Length > ReportLength && !CorsairCommanderCoreProtocol.TailZero(packet, ReportLength))
		{
			throw new ArgumentException("Nonzero Commander command would be truncated", "packet");
		}
		byte[] array = new byte[ReportLength];
		packet.AsSpan(0, Math.Min(packet.Length, array.Length)).CopyTo(array);
		return array;
	}
}
