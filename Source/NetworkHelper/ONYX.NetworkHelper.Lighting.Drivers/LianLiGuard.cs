using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiGuard
{
	public byte[]? Master;

	public readonly HashSet<string> KnownTargets = new HashSet<string>(StringComparer.Ordinal);

	public void CheckControl(byte[] f, bool toReceiver)
	{
		if (f.Length != 64)
		{
			throw new InvalidOperationException("lianli: frame length");
		}
		if (f[0] == 17 && !toReceiver)
		{
			if (f[1] < 1 || f[1] > 39 || f.Skip(2).Any((byte b) => b != 0))
			{
				throw new InvalidOperationException("lianli: connect shape");
			}
			return;
		}
		if ((f[0] == 16) & toReceiver)
		{
			if (f[1] < 1 || f[1] > 26 || f.Skip(2).Any((byte b) => b != 0))
			{
				throw new InvalidOperationException("lianli: discovery shape");
			}
			return;
		}
		throw new InvalidOperationException("lianli: control " + f[0].ToString("X2"));
	}

	public void CheckVideoPreparation(byte[] frame, int deviceCount, byte channel, bool start)
	{
		byte[] master = Master;
		bool flag = master == null || master.Length != 6 || KnownTargets.Count == 0;
		if (!flag)
		{
			bool flag2 = ((deviceCount < 1 || deviceCount > 255) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			bool flag2 = ((channel < 1 || channel > 39) ? true : false);
			flag3 = flag2;
		}
		if (flag3 || frame.Length != 64 || (!start && frame[1] >= deviceCount))
		{
			throw new InvalidOperationException("lianli: video ownership");
		}
		byte[] array = (start ? LianLiProtocol.VideoStart() : LianLiProtocol.VideoPreparation(frame[1], channel));
		if ((!start && frame[1] >= deviceCount) || !frame.AsSpan().SequenceEqual(array))
		{
			throw new InvalidOperationException("lianli: video shape");
		}
	}

	public void CheckEnvelope(byte[] e, byte rxType)
	{
		if (Master == null)
		{
			throw new InvalidOperationException("lianli: no master");
		}
		if (e.Length != 240 || e[0] != 18)
		{
			throw new InvalidOperationException("lianli: envelope");
		}
		if (!e.AsSpan(8, 6).SequenceEqual(Master))
		{
			throw new InvalidOperationException("lianli: source");
		}
		string text = Convert.ToHexString(e, 2, 6);
		switch (e[1])
		{
		case 20:
			if (text != "000000000000" || rxType != byte.MaxValue)
			{
				throw new InvalidOperationException("lianli: heartbeat target");
			}
			break;
		case 32:
			if (!KnownTargets.Contains(text) || rxType == byte.MaxValue)
			{
				throw new InvalidOperationException("lianli: rgb target");
			}
			break;
		default:
			throw new InvalidOperationException("lianli: sub 12 " + e[1].ToString("X2"));
		}
	}
}
