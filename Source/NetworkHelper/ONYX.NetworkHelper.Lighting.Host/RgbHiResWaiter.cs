using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbHiResWaiter : IDisposable
{
	private sealed class TimerWaitHandle : WaitHandle
	{
		public TimerWaitHandle(SafeWaitHandle h)
		{
			SafeWaitHandle = h;
		}
	}

	private const uint CreateWaitableTimerHighResolution = 2u;

	private const uint TimerAllAccess = 2031619u;

	private readonly WaitHandle _wake;

	private readonly SafeWaitHandle? _timer;

	private readonly TimerWaitHandle? _timerHandle;

	private readonly WaitHandle[]? _pair;

	public RgbHiResWaiter(WaitHandle wake)
	{
		_wake = wake;
		try
		{
			SafeWaitHandle safeWaitHandle = CreateWaitableTimerExW(IntPtr.Zero, null, 2u, 2031619u);
			if (safeWaitHandle.IsInvalid)
			{
				safeWaitHandle.Dispose();
				RgbLog.Once("host:hires-timer", "high resolution waitable timer unavailable (" + Marshal.GetLastWin32Error() + ")");
				return;
			}
			_timer = safeWaitHandle;
			_timerHandle = new TimerWaitHandle(safeWaitHandle);
			_pair = new WaitHandle[2] { wake, _timerHandle };
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:hires-timer", "high resolution waitable timer unavailable (" + ex.GetType().Name + ")");
		}
	}

	public void Wait(int ms)
	{
		if (ms < 0)
		{
			_wake.WaitOne();
		}
		else
		{
			if (ms == 0)
			{
				return;
			}
			if (_timer != null && _pair != null)
			{
				long dueTime = -ms * 10000;
				if (SetWaitableTimer(_timer, ref dueTime, 0, IntPtr.Zero, IntPtr.Zero, resume: false))
				{
					WaitHandle.WaitAny(_pair);
					CancelWaitableTimer(_timer);
					return;
				}
			}
			_wake.WaitOne(ms);
		}
	}

	public void Dispose()
	{
		_timerHandle?.Dispose();
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	private static extern SafeWaitHandle CreateWaitableTimerExW(nint attributes, string? name, uint flags, uint access);

	[DllImport("kernel32.dll", SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWaitableTimer(SafeWaitHandle timer, ref long dueTime, int period, nint completion, nint arg, [MarshalAs(UnmanagedType.Bool)] bool resume);

	[DllImport("kernel32.dll", SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CancelWaitableTimer(SafeWaitHandle timer);
}
