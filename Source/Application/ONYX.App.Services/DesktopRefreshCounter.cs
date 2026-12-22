using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class DesktopRefreshCounter
{
	private struct LUID
	{
		public uint Low;

		public int High;
	}

	private struct OpenAdapterFromHdc
	{
		public nint HDc;

		public uint HAdapter;

		public LUID AdapterLuid;

		public uint VidPnSourceId;
	}

	private struct WaitForVBlank
	{
		public uint HAdapter;

		public uint HDevice;

		public uint VidPnSourceId;
	}

	private struct CloseAdapter
	{
		public uint HAdapter;
	}

	private static Thread? _thread;

	private static volatile bool _run;

	private static long _count;

	private static long _gen;

	private static readonly object _startGate = new object();

	private static long _lastCount;

	private static long _lastTicks;

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTOpenAdapterFromHdc(ref OpenAdapterFromHdc a);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTWaitForVerticalBlankEvent(ref WaitForVBlank e);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTCloseAdapter(ref CloseAdapter c);

	[DllImport("user32.dll")]
	private static extern nint GetDC(nint hWnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hWnd, nint hDC);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int EnumDisplaySettings(string? deviceName, int modeNum, ref DEVMODE devMode);

	private const int ENUM_CURRENT_SETTINGS = -1;

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct DEVMODE
	{
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;
		public short dmSpecVersion;
		public short dmDriverVersion;
		public short dmSize;
		public short dmDriverExtra;
		public int dmFields;
		public int dmPositionX;
		public int dmPositionY;
		public int dmDisplayOrientation;
		public int dmDisplayFixedOutput;
		public short dmColor;
		public short dmDuplex;
		public short dmYResolution;
		public short dmTTOption;
		public short dmCollate;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;
		public short dmLogPixels;
		public int dmBitsPerPel;
		public int dmPelsWidth;
		public int dmPelsHeight;
		public int dmDisplayFlags;
		public int dmDisplayFrequency;
	}

	// Authoritative refresh rate of the desktop display in Hz (0 = unknown).
	// This is the rate Windows and the monitor are actually configured to.
	public static int CurrentRefreshHz()
	{
		try
		{
			DEVMODE dm = default(DEVMODE);
			dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
			if (EnumDisplaySettings(null, ENUM_CURRENT_SETTINGS, ref dm) == 0)
			{
				return 0;
			}
			return dm.dmDisplayFrequency > 0 ? dm.dmDisplayFrequency : 0;
		}
		catch
		{
			return 0;
		}
	}

	private static double RefreshPeriodMs()
	{
		int hz = CurrentRefreshHz();
		return hz > 0 ? 1000.0 / hz : 0.0;
	}

	public static double? CountVBlanksPerSecond()
	{
		nint dC = GetDC(IntPtr.Zero);
		OpenAdapterFromHdc openAdapterFromHdc = default(OpenAdapterFromHdc);
		openAdapterFromHdc.HDc = dC;
		OpenAdapterFromHdc a = openAdapterFromHdc;
		try
		{
			if (D3DKMTOpenAdapterFromHdc(ref a) != 0)
			{
				return null;
			}
			WaitForVBlank waitForVBlank = default(WaitForVBlank);
			waitForVBlank.HAdapter = a.HAdapter;
			waitForVBlank.VidPnSourceId = a.VidPnSourceId;
			WaitForVBlank e = waitForVBlank;
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num = 0;
			double periodMs = RefreshPeriodMs();
			double lastFire = -1000.0;
			while (stopwatch.ElapsedMilliseconds < 1000)
			{
				if (D3DKMTWaitForVerticalBlankEvent(ref e) != 0)
				{
					return null;
				}
				// reject spurious/duplicate wakeups fired closer than half a
				// refresh period apart (some drivers signal the event more than
				// once per real v-blank, inflating the measured rate)
				if (periodMs > 0.0 && stopwatch.Elapsed.TotalMilliseconds - lastFire < periodMs * 0.55)
				{
					continue;
				}
				lastFire = stopwatch.Elapsed.TotalMilliseconds;
				num++;
			}
			double raw = (double)num / stopwatch.Elapsed.TotalSeconds;
			int auth = periodMs > 0.0 ? (int)Math.Round(1000.0 / periodMs) : 0;
			if (auth > 0 && raw > auth * 1.4)
			{
				return auth;
			}
			return raw;
		}
		finally
		{
			if (a.HAdapter != 0)
			{
				CloseAdapter closeAdapter = default(CloseAdapter);
				closeAdapter.HAdapter = a.HAdapter;
				CloseAdapter c = closeAdapter;
				D3DKMTCloseAdapter(ref c);
			}
			ReleaseDC(IntPtr.Zero, dC);
		}
	}

	public static void Enable(bool on)
	{
		lock (_startGate)
		{
			if (on == _run)
			{
				return;
			}
			_run = on;
			if (on)
			{
				_lastTicks = 0L;
				long token = Interlocked.Increment(ref _gen);
				_thread = new Thread((ThreadStart)delegate
				{
					CountLoop(token);
				})
				{
					IsBackground = true,
					Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DTz()
				};
				_thread.Start();
			}
		}
	}

	private static bool Current(long token)
	{
		if (_run)
		{
			return Interlocked.Read(ref _gen) == token;
		}
		return false;
	}

	private static void CountLoop(long token)
	{
		while (Current(token))
		{
			if (!RunSession(token))
			{
				_lastTicks = 0L;
				Thread.Sleep(500);
			}
		}
	}

	private static bool RunSession(long token)
	{
		nint dC = GetDC(IntPtr.Zero);
		OpenAdapterFromHdc openAdapterFromHdc = default(OpenAdapterFromHdc);
		openAdapterFromHdc.HDc = dC;
		OpenAdapterFromHdc a = openAdapterFromHdc;
		try
		{
			if (D3DKMTOpenAdapterFromHdc(ref a) != 0)
			{
				return false;
			}
			WaitForVBlank waitForVBlank = default(WaitForVBlank);
			waitForVBlank.HAdapter = a.HAdapter;
			waitForVBlank.VidPnSourceId = a.VidPnSourceId;
			WaitForVBlank e = waitForVBlank;
			// gate counted firings by the display's real refresh period so a
			// driver that wakes this event multiple times per v-blank cannot
			// inflate the desktop FPS above the configured refresh rate.
			double periodMs = RefreshPeriodMs();
			long lastAccept = Stopwatch.GetTimestamp();
			long periodCheck = lastAccept;
			while (Current(token))
			{
				if (D3DKMTWaitForVerticalBlankEvent(ref e) != 0)
				{
					return false;
				}
				long now = Stopwatch.GetTimestamp();
				double gapMs = (now - lastAccept) * 1000.0 / Stopwatch.Frequency;
				if (periodMs <= 0.0 || gapMs >= periodMs * 0.55)
				{
					lastAccept = now;
					Interlocked.Increment(ref _count);
				}
				if ((now - periodCheck) * 1000.0 / Stopwatch.Frequency > 4000.0)
				{
					periodCheck = now;
					double updated = RefreshPeriodMs();
					if (updated > 0.0)
					{
						periodMs = updated;
					}
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (a.HAdapter != 0)
			{
				CloseAdapter closeAdapter = default(CloseAdapter);
				closeAdapter.HAdapter = a.HAdapter;
				CloseAdapter c = closeAdapter;
				D3DKMTCloseAdapter(ref c);
			}
			ReleaseDC(IntPtr.Zero, dC);
		}
	}

	public static double? SampleHz()
	{
		if (!_run)
		{
			return null;
		}
		long timestamp = Stopwatch.GetTimestamp();
		long num = Interlocked.Read(ref _count);
		if (_lastTicks == 0L)
		{
			_lastTicks = timestamp;
			_lastCount = num;
			return null;
		}
		double num2 = (double)(timestamp - _lastTicks) / (double)Stopwatch.Frequency;
		long num3 = num - _lastCount;
		_lastTicks = timestamp;
		_lastCount = num;
		if (!(num2 > 0.05))
		{
			return null;
		}
		double hz = (double)num3 / num2;
		// final guard: never report above what the display can show
		int auth = CurrentRefreshHz();
		if (auth > 0 && hz > auth * 1.4)
		{
			return auth;
		}
		return hz;
	}
}
