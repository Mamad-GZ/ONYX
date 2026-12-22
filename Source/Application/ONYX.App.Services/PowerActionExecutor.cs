using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class PowerActionExecutor
{
	public static string CommentPrefix => StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU();

	private static string L(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	[DllImport("powrprof.dll", SetLastError = true)]
	private static extern bool SetSuspendState(bool hibernate, bool forceCritical, bool disableWakeEvent);

	public static async Task<PowerActionResult> SleepAsync(int probeMs, Action<PowerActionResult>? onLateFailure)
	{
		Action<PowerActionResult> onLateFailure2 = onLateFailure;
		Task<PowerActionResult> call;
		try
		{
			call = Task.Run(delegate
			{
				if (SetSuspendState(hibernate: false, forceCritical: false, disableWakeEvent: false))
				{
					return PowerActionResult.Success();
				}
				int lastWin32Error = Marshal.GetLastWin32Error();
				string message = new Win32Exception(lastWin32Error).Message;
				return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKS() + lastWin32Error, L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKs() + message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKT() + message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
			});
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKX(), ex);
			return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKx(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKy()));
		}
		if (await Task.WhenAny(call, Task.Delay(Math.Max(500, probeMs))).ConfigureAwait(continueOnCapturedContext: false) == call)
		{
			return call.Result;
		}
		_ = call.ContinueWith(delegate(Task<PowerActionResult> t)
		{
			if (t.Status == TaskStatus.RanToCompletion && !t.Result.Ok)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKu() + t.Result.ErrorCode);
				onLateFailure2?.Invoke(t.Result);
			}
		}, TaskScheduler.Default);
		return PowerActionResult.Progressing();
	}

	public static async Task<PowerActionResult> HibernateAsync(int probeMs)
	{
		try
		{
			Task<PowerActionResult> call = Task.Run(delegate
			{
				if (SetSuspendState(hibernate: true, forceCritical: false, disableWakeEvent: false))
				{
					return PowerActionResult.Success();
				}
				int lastWin32Error = Marshal.GetLastWin32Error();
				return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKS() + lastWin32Error, L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKt() + new Win32Exception(lastWin32Error).Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKU() + new Win32Exception(lastWin32Error).Message + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
			});
			return (await Task.WhenAny(call, Task.Delay(Math.Max(500, probeMs))).ConfigureAwait(continueOnCapturedContext: false) == call) ? call.Result : PowerActionResult.Progressing();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKV(), ex);
			return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKv(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKw()));
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool LockWorkStation();

	public static PowerActionResult Lock()
	{
		try
		{
			return LockWorkStation() ? PowerActionResult.Success() : PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFM(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFN()));
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFn(), ex);
			return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFO(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFN()));
		}
	}

	public static PowerActionResult Shutdown(string why = "app")
	{
		return RunShutdownExe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFP() + CommentPrefix + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
	}

	public static PowerActionResult Restart(string why = "app")
	{
		return RunShutdownExe(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFp() + CommentPrefix + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
	}

	private static PowerActionResult RunShutdownExe(string arguments)
	{
		try
		{
			string text = Path.Combine(Environment.SystemDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFQ());
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = (File.Exists(text) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFQ()),
				Arguments = arguments,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFq() + arguments);
			using Process process = Process.Start(startInfo);
			if (process == null)
			{
				return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFR(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFS()));
			}
			if (!process.WaitForExit(10000))
			{
				return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFT()));
			}
			int exitCode = process.ExitCode;
			string text2;
			switch (exitCode)
			{
			case 0:
				return PowerActionResult.Success();
			case 1190:
				text2 = L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFU());
				break;
			case 1115:
				text2 = L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFV());
				break;
			case 5:
				text2 = L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFW());
				break;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFw());
				defaultInterpolatedStringHandler.AppendFormatted(exitCode);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFX());
				string fa = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFx());
				defaultInterpolatedStringHandler.AppendFormatted(exitCode);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
				text2 = L(fa, defaultInterpolatedStringHandler.ToStringAndClear());
				break;
			}
			}
			string message = text2;
			return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFY() + exitCode, message);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFy(), ex);
			return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.et(), L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFz()));
		}
	}
}
