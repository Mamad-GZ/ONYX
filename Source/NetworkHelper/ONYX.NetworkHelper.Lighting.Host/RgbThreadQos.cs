using System;
using System.Runtime.InteropServices;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbThreadQos
{
	private struct ThrottleState
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private const int ThreadPowerThrottling = 3;

	private const uint Version = 1u;

	private const uint ExecutionSpeed = 1u;

	private readonly string _who;

	private readonly Action<ThreadPriority, bool>? _applyForTest;

	private bool? _active;

	[DllImport("kernel32.dll")]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	private static extern nint GetCurrentThread();

	[DllImport("kernel32.dll", SetLastError = true)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetThreadInformation(nint thread, int infoClass, ref ThrottleState info, int size);

	internal RgbThreadQos(string who, Action<ThreadPriority, bool>? applyForTest = null)
	{
		_who = who;
		_applyForTest = applyForTest;
	}

	internal static bool Responsive(bool parked, bool pending, bool animate, int devices)
	{
		if (!parked)
		{
			if (!pending)
			{
				if (animate)
				{
					return devices > 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void SetActive(bool active)
	{
		if (_active == active)
		{
			return;
		}
		_active = active;
		ThreadPriority threadPriority = ((!active) ? ThreadPriority.BelowNormal : ThreadPriority.Normal);
		if (_applyForTest != null)
		{
			_applyForTest(threadPriority, !active);
			return;
		}
		try
		{
			Thread.CurrentThread.Priority = threadPriority;
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:rgb-priority", "RGB thread priority unavailable (" + ex.GetType().Name + ")");
		}
		try
		{
			ThrottleState info = new ThrottleState
			{
				Version = 1u,
				ControlMask = 1u,
				StateMask = ((!active) ? 1u : 0u)
			};
			if (!SetThreadInformation(GetCurrentThread(), 3, ref info, Marshal.SizeOf<ThrottleState>()))
			{
				RgbLog.Once("host:ecoqos", "RGB power QoS unavailable for " + _who + " (" + Marshal.GetLastWin32Error() + ")");
			}
		}
		catch (Exception ex2)
		{
			RgbLog.Once("host:ecoqos", "RGB power QoS unavailable for " + _who + " (" + ex2.GetType().Name + ")");
		}
	}
}
