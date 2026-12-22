using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiLink : IDisposable
{
	private readonly IUsbPipe _tx;

	private readonly IUsbPipe _rx;

	private readonly IRgbClock _clock;

	private readonly object _txLock = new object();

	public readonly LianLiGuard Guard = new LianLiGuard();

	public byte Channel;

	public int Firmware;

	private bool _firstBeat = true;

	private volatile bool _videoModeActive;

	private string? _videoInventory;

	private int _videoDeviceCount;

	private long _lastRfAt = long.MinValue;

	private bool _lastRfWasRgb;

	public int Beats;

	public int Envelopes;

	internal bool LcdVideoModeReady => _videoModeActive;

	internal int VideoDeviceCount => Volatile.Read(in _videoDeviceCount);

	public LianLiLink(IUsbPipe tx, IUsbPipe rx, IRgbClock clock)
	{
		_tx = tx;
		_rx = rx;
		_clock = clock;
	}

	private void Control(IUsbPipe io, byte[] f, bool toRx)
	{
		Guard.CheckControl(f, toRx);
		if (!io.Write(f))
		{
			throw new IOException("lianli write");
		}
	}

	private static void Drain(IUsbPipe io, int max)
	{
		byte[] buffer = new byte[512];
		for (int i = 0; i < max; i++)
		{
			if (io.Read(buffer, 5) <= 0)
			{
				break;
			}
		}
	}

	private static int Gather(IUsbPipe io, byte[] buffer, int firstMs, int pauseMs)
	{
		int num = 0;
		int timeoutMs = firstMs;
		byte[] array = new byte[64];
		while (num < buffer.Length)
		{
			int num2 = io.Read(array, timeoutMs);
			if (num2 <= 0)
			{
				break;
			}
			num2 = Math.Min(num2, buffer.Length - num);
			Array.Copy(array, 0, buffer, num, num2);
			num += num2;
			timeoutMs = pauseMs;
		}
		return num;
	}

	public bool Connect(int waitMs)
	{
		byte[] array = new byte[64];
		foreach (var item3 in LianLiProtocol.ChannelScan())
		{
			byte item = item3.Ch;
			int item2 = item3.Attempts;
			for (int i = 0; i < item2; i++)
			{
				lock (_txLock)
				{
					Drain(_tx, 16);
					Control(_tx, LianLiProtocol.ConnectRequest(item), toRx: false);
					int n = _tx.Read(array, waitMs);
					if (LianLiProtocol.ParseConnect(array, n, out byte[] master, out int firmware))
					{
						Guard.Master = master;
						Channel = item;
						Firmware = firmware;
						_videoModeActive = false;
						_videoInventory = null;
						Volatile.Write(ref _videoDeviceCount, 0);
						return true;
					}
				}
			}
		}
		return false;
	}

	public List<LianLiGroup> Discover()
	{
		int num = 1;
		List<LianLiGroup> list = new List<LianLiGroup>();
		for (int i = 0; i < 2; i++)
		{
			Drain(_rx, 64);
			Control(_rx, LianLiProtocol.DiscoveryRequest(num), toRx: true);
			byte[] array = new byte[num * 512];
			int num2 = Gather(_rx, array, 100, 10);
			list = LianLiProtocol.ParseDiscovery(array, num2, num);
			int num3 = LianLiProtocol.PagesFor((num2 >= 2) ? array[1] : 0);
			if (num3 <= num)
			{
				break;
			}
			num = num3;
		}
		foreach (LianLiGroup item in list)
		{
			if (Guard.Master != null && item.Master.AsSpan().SequenceEqual(Guard.Master))
			{
				Guard.KnownTargets.Add(item.MacHex);
			}
		}
		LianLiGroup[] array2 = list.Where((LianLiGroup d) => Guard.Master != null && d.Master.AsSpan().SequenceEqual(Guard.Master)).ToArray();
		string text = string.Join("|", array2.Select((LianLiGroup d) => d.MacHex + ":" + d.Channel + ":" + d.RxType + ":" + d.Type + ":" + d.FanCountRaw + ":" + Convert.ToHexString(d.FanTypes)));
		lock (_txLock)
		{
			if (_videoInventory != text)
			{
				_videoModeActive = false;
			}
			_videoInventory = text;
			Volatile.Write(ref _videoDeviceCount, array2.Length);
			return list;
		}
	}

	public void Send(byte[] env, byte channel, byte rxType)
	{
		Guard.CheckEnvelope(env, rxType);
		byte[][] array = LianLiProtocol.RfFrames(env, channel, rxType);
		lock (_txLock)
		{
			byte[][] array2 = array;
			foreach (byte[] frame in array2)
			{
				if (!_tx.Write(frame))
				{
					throw new IOException("lianli rf write");
				}
			}
			_lastRfAt = _clock.NowMs;
			_lastRfWasRgb = env[1] == 32;
			Envelopes++;
		}
	}

	internal void InvalidateVideoMode()
	{
		lock (_txLock)
		{
			_videoModeActive = false;
		}
	}

	internal bool EnsureLcdVideoMode(int deviceCount, Func<bool> stillOwned)
	{
		lock (_txLock)
		{
			if (!stillOwned())
			{
				return false;
			}
			if (_videoModeActive)
			{
				return true;
			}
			byte[] frame = LianLiProtocol.VideoStart();
			Guard.CheckVideoPreparation(frame, deviceCount, Channel, start: true);
			if (!stillOwned())
			{
				return false;
			}
			if (!_tx.Write(frame))
			{
				throw new IOException("lianli video start write");
			}
			_clock.Sleep(2);
			if (_lastRfAt != long.MinValue)
			{
				long num = (_lastRfWasRgb ? 10 : 5) - (_clock.NowMs - _lastRfAt);
				if (num > 0)
				{
					_clock.Sleep((int)num);
				}
			}
			bool flag = false;
			try
			{
				for (int i = 0; i < deviceCount; i++)
				{
					if (!stillOwned())
					{
						return false;
					}
					byte[] frame2 = LianLiProtocol.VideoPreparation(i, Channel);
					Guard.CheckVideoPreparation(frame2, deviceCount, Channel, start: false);
					if (!stillOwned())
					{
						return false;
					}
					flag = true;
					if (!_tx.Write(frame2))
					{
						throw new IOException("lianli video preparation write");
					}
					_clock.Sleep(1);
				}
			}
			finally
			{
				if (flag)
				{
					_lastRfAt = _clock.NowMs;
					_lastRfWasRgb = false;
					_clock.Sleep(5);
				}
			}
			if (!stillOwned())
			{
				return false;
			}
			_videoModeActive = true;
			return true;
		}
	}

	public void Beat(DateTime now)
	{
		byte[] env = LianLiProtocol.Heartbeat(Guard.Master, _firstBeat, now);
		_firstBeat = false;
		Send(env, Channel, byte.MaxValue);
		Beats++;
	}

	public byte[] Paint(LianLiGroup d, byte[] raw, int frames, int intervalMs, byte[]? compressed = null)
	{
		int ledCount = LianLiProtocol.GroupLeds(d);
		List<byte[]> list = LianLiProtocol.SetRgbEnvelopes(d.Mac, Guard.Master, ledCount, raw, frames, intervalMs, compressed);
		Send(list[0], d.Channel, d.RxType);
		_clock.Sleep(2);
		Send(list[0], d.Channel, d.RxType);
		for (int i = 1; i < list.Count; i++)
		{
			Send(list[i], d.Channel, d.RxType);
		}
		return list[0].AsSpan(14, 4).ToArray();
	}

	public void Dispose()
	{
		InvalidateVideoMode();
		try
		{
			_tx.Dispose();
		}
		finally
		{
			_rx.Dispose();
		}
	}
}
