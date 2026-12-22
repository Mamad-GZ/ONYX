using System;
using System.Runtime.InteropServices;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbPowerWatchWin32 : IRgbPowerEvents, IDisposable
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint PowerCallback(nint context, uint type, nint setting);

	private struct DeviceNotifySubscribeParameters
	{
		public nint Callback;

		public nint Context;
	}

	public const uint PbtApmSuspend = 4u;

	public const uint PbtApmResumeAutomatic = 18u;

	private const uint DeviceNotifyCallback = 2u;

	private readonly object _gate = new object();

	private readonly PowerCallback _callback;

	private nint _params;

	private nint _registration;

	private bool _disposed;

	public event Action<RgbPowerEvent>? Changed;

	public RgbPowerWatchWin32()
	{
		RgbHardwareGuard.OnConstruct("power");
		_callback = OnPower;
	}

	public static RgbPowerEvent? MapPowerEvent(uint type)
	{
		return type switch
		{
			4u => (RgbPowerEvent?)RgbPowerEvent.Suspend, 
			18u => RgbPowerEvent.Resume, 
			_ => null, 
		};
	}

	public void Start()
	{
		lock (_gate)
		{
			if (!_disposed && _registration == IntPtr.Zero)
			{
				_params = Marshal.AllocHGlobal(Marshal.SizeOf<DeviceNotifySubscribeParameters>());
				Marshal.StructureToPtr(new DeviceNotifySubscribeParameters
				{
					Callback = Marshal.GetFunctionPointerForDelegate(_callback),
					Context = IntPtr.Zero
				}, _params, fDeleteOld: false);
				uint num = PowerRegisterSuspendResumeNotification(2u, _params, out var registrationHandle);
				if (num != 0 || registrationHandle == IntPtr.Zero)
				{
					Marshal.FreeHGlobal(_params);
					_params = IntPtr.Zero;
					RgbLog.Once("power-register", "power notifications unavailable (code " + num + ")");
				}
				else
				{
					_registration = registrationHandle;
				}
			}
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			if (_registration != IntPtr.Zero)
			{
				PowerUnregisterSuspendResumeNotification(_registration);
				_registration = IntPtr.Zero;
			}
			if (_params != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(_params);
				_params = IntPtr.Zero;
			}
		}
		GC.KeepAlive(_callback);
	}

	private uint OnPower(nint context, uint type, nint setting)
	{
		try
		{
			RgbPowerEvent? rgbPowerEvent = MapPowerEvent(type);
			if (rgbPowerEvent.HasValue)
			{
				Changed?.Invoke(rgbPowerEvent.Value);
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("power-handler-fault", "power handler fault: " + ex.GetType().Name);
		}
		return 0u;
	}

	[DllImport("powrprof.dll")]
	private static extern uint PowerRegisterSuspendResumeNotification(uint flags, nint recipient, out nint registrationHandle);

	[DllImport("powrprof.dll")]
	private static extern uint PowerUnregisterSuspendResumeNotification(nint registrationHandle);
}
