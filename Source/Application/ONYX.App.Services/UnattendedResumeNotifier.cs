using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class UnattendedResumeNotifier : IDisposable
{
	private struct SubscribeParams
	{
		public nint Callback;

		public nint Context;
	}

	private delegate uint DeviceNotifyCallbackRoutine(nint context, uint type, nint setting);

	private const uint DeviceNotifyCallback = 2u;

	private const uint PbtApmResumeAutomatic = 18u;

	private readonly DeviceNotifyCallbackRoutine _callback;

	private nint _handle = IntPtr.Zero;

	public event Action? AutomaticResume;

	[DllImport("powrprof.dll", SetLastError = true)]
	private static extern uint PowerRegisterSuspendResumeNotification(uint flags, ref SubscribeParams recipient, out nint handle);

	[DllImport("powrprof.dll", SetLastError = true)]
	private static extern uint PowerUnregisterSuspendResumeNotification(nint handle);

	public UnattendedResumeNotifier()
	{
		_callback = OnPowerNotify;
	}

	public bool Start()
	{
		if (_handle != IntPtr.Zero)
		{
			return true;
		}
		try
		{
			SubscribeParams subscribeParams = default(SubscribeParams);
			subscribeParams.Callback = Marshal.GetFunctionPointerForDelegate(_callback);
			subscribeParams.Context = IntPtr.Zero;
			SubscribeParams recipient = subscribeParams;
			uint num = PowerRegisterSuspendResumeNotification(2u, ref recipient, out _handle);
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ern());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErO());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ero());
			return true;
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ErP());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			return false;
		}
	}

	private uint OnPowerNotify(nint context, uint type, nint setting)
	{
		if (type == 18)
		{
			try
			{
				this.AutomaticResume?.Invoke();
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erp() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		}
		return 0u;
	}

	public void Dispose()
	{
		if (_handle != IntPtr.Zero)
		{
			try
			{
				PowerUnregisterSuspendResumeNotification(_handle);
			}
			catch
			{
			}
			_handle = IntPtr.Zero;
		}
	}
}
