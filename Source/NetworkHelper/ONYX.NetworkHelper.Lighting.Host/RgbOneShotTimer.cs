using System;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbOneShotTimer : IRgbDebounceTimer, IDisposable
{
	private readonly object _gate = new object();

	private Timer? _timer;

	private Action? _callback;

	private bool _disposed;

	public void Arm(int delayMs, Action callback)
	{
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			_callback = callback;
			if (_timer == null)
			{
				_timer = new Timer((object? _) =>
				{
					Fire();
				}, null, -1, -1);
			}
			_timer.Change(Math.Max(0, delayMs), -1);
		}
	}

	public void Cancel()
	{
		lock (_gate)
		{
			_timer?.Change(-1, -1);
			_callback = null;
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			_disposed = true;
			_callback = null;
			_timer?.Dispose();
			_timer = null;
		}
	}

	private void Fire()
	{
		Action callback;
		lock (_gate)
		{
			callback = _callback;
			_callback = null;
		}
		try
		{
			callback?.Invoke();
		}
		catch (Exception ex)
		{
			RgbLog.Once("store-timer-fault", "state timer fault: " + ex.GetType().Name);
		}
	}
}
