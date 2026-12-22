using System;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class DisplayWaker
{
	[Flags]
	private enum ExecState : uint
	{
		Continuous = 0x80000000u,
		DisplayRequired = 2u,
		SystemRequired = 1u
	}

	private const byte VK_F15 = 126;

	private const uint KEYEVENTF_KEYUP = 2u;

	private const uint MOUSEEVENTF_MOVE = 1u;

	[DllImport("kernel32.dll")]
	private static extern uint SetThreadExecutionState(ExecState esFlags);

	[DllImport("user32.dll")]
	private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, nuint dwExtraInfo);

	[DllImport("user32.dll")]
	private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, nuint dwExtraInfo);

	public static void HoldAwake(int holdSec = 60)
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				SetThreadExecutionState(ExecState.Continuous | ExecState.DisplayRequired | ExecState.SystemRequired);
				Thread.Sleep(Math.Clamp(holdSec, 5, 300) * 1000);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftZ() + ex.Message);
			}
			finally
			{
				try
				{
					SetThreadExecutionState(ExecState.Continuous);
				}
				catch
				{
				}
			}
		});
		thread.IsBackground = true;
		thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dte();
		thread.Start();
	}

	public static void WakeDisplay()
	{
		try
		{
			SetThreadExecutionState(ExecState.DisplayRequired);
			keybd_event(126, 0, 0u, UIntPtr.Zero);
			keybd_event(126, 0, 2u, UIntPtr.Zero);
			mouse_event(1u, 1, 0, 0u, UIntPtr.Zero);
			mouse_event(1u, -1, 0, 0u, UIntPtr.Zero);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtF() + ex.Message);
		}
	}
}
