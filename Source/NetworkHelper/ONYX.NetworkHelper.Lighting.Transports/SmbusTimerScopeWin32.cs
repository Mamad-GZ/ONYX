using System;
using System.Runtime.InteropServices;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class SmbusTimerScopeWin32 : ISmbusTimerScope, IDisposable
{
	private struct PowerThrottlingState
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private static readonly TimerRequestLedger Shared = new TimerRequestLedger(BeginNative, EndNative);

	private static int _optedOut;

	private readonly TimerScopeCore _core;

	public static int ActiveRequests => Shared.Refs;

	public bool On => _core.On;

	public SmbusTimerScopeWin32()
	{
		RgbHardwareGuard.OnConstruct("smbus-timer");
		_core = new TimerScopeCore(Shared);
	}

	public void Want(bool on)
	{
		_core.Want(on);
	}

	public void Dispose()
	{
		_core.Want(on: false);
	}

	private static bool BeginNative()
	{
		OptOutOnce();
		try
		{
			return timeBeginPeriod(1u) == 0;
		}
		catch
		{
			return false;
		}
	}

	private static void EndNative()
	{
		try
		{
			timeEndPeriod(1u);
		}
		catch
		{
		}
	}

	private static void OptOutOnce()
	{
		if (Interlocked.Exchange(ref _optedOut, 1) != 0)
		{
			return;
		}
		try
		{
			PowerThrottlingState info = new PowerThrottlingState
			{
				Version = 1u,
				ControlMask = 4u,
				StateMask = 0u
			};
			SetProcessInformation(new IntPtr(-1), 4, ref info, Marshal.SizeOf<PowerThrottlingState>());
		}
		catch
		{
		}
	}

	[DllImport("winmm.dll")]
	private static extern uint timeBeginPeriod(uint period);

	[DllImport("winmm.dll")]
	private static extern uint timeEndPeriod(uint period);

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetProcessInformation(nint process, int infoClass, ref PowerThrottlingState info, int size);
}
