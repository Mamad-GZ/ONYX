using System;
using System.Net.NetworkInformation;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class NetThroughputSampler : IDisposable
{
	private const int SampleMs = 1000;

	private const int StaleMs = 15000;

	private readonly object _gate = new object();

	private readonly Timer _timer;

	private long _rx;

	private long _tx;

	private DateTime _at;

	private DateTime _valueAt;

	private double _down;

	private double _up;

	private bool _disposed;

	private int _sampling;

	public double? DownMbps
	{
		get
		{
			lock (_gate)
			{
				return Fresh ? new double?(_down) : null;
			}
		}
	}

	public double? UpMbps
	{
		get
		{
			lock (_gate)
			{
				return Fresh ? new double?(_up) : null;
			}
		}
	}

	private bool Fresh
	{
		get
		{
			if (_valueAt != default(DateTime))
			{
				return (DateTime.UtcNow - _valueAt).TotalMilliseconds <= 15000.0;
			}
			return false;
		}
	}

	public NetThroughputSampler()
	{
		_timer = new Timer(delegate
		{
			SampleNow();
		}, null, 0, 1000);
	}

	private void SampleNow()
	{
		if (Interlocked.Exchange(ref _sampling, 1) == 1)
		{
			return;
		}
		try
		{
			SampleCore();
		}
		finally
		{
			Interlocked.Exchange(ref _sampling, 0);
		}
	}

	private void SampleCore()
	{
		long num = 0L;
		long num2 = 0L;
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus == OperationalStatus.Up)
				{
					NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
					if ((networkInterfaceType == NetworkInterfaceType.Ethernet || networkInterfaceType == NetworkInterfaceType.Wireless80211) && !IsVirtualAdapter(networkInterface.Description + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + networkInterface.Name))
					{
						IPv4InterfaceStatistics iPv4Statistics = networkInterface.GetIPv4Statistics();
						num += iPv4Statistics.BytesReceived;
						num2 += iPv4Statistics.BytesSent;
					}
				}
			}
		}
		catch
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		lock (_gate)
		{
			if (_at != default(DateTime))
			{
				double totalSeconds = (utcNow - _at).TotalSeconds;
				if (totalSeconds >= 0.2)
				{
					_down = (double)Math.Max(0L, num - _rx) * 8.0 / 1000000.0 / totalSeconds;
					_up = (double)Math.Max(0L, num2 - _tx) * 8.0 / 1000000.0 / totalSeconds;
					_valueAt = utcNow;
				}
			}
			_rx = num;
			_tx = num2;
			_at = utcNow;
		}
	}

	private static bool IsVirtualAdapter(string s)
	{
		s = s.ToLowerInvariant();
		if (!s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVp()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ead()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaE()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eae()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaF()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaf()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaG()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eag()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaH()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eah()) && !s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaI()))
		{
			return s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eai());
		}
		return true;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		try
		{
			_timer.Dispose();
		}
		catch
		{
		}
	}
}
