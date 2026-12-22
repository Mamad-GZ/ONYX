using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class GpuPriority
{
	private const int ClassHigh = 4;

	private const int ClassRealtime = 5;

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTSetProcessSchedulingPriorityClass(nint hProcess, int priorityClass);

	[DllImport("gdi32.dll")]
	private static extern int D3DKMTGetProcessSchedulingPriorityClass(nint hProcess, out int priorityClass);

	public static void BoostCapture(Process p)
	{
		try
		{
			if (GpuInfo.Primary == GpuVendor.Intel)
			{
				return;
			}
			int cls = ((GpuInfo.ReadHagsMode().GetValueOrDefault() == 2) ? 4 : 5);
			if (TryApply(p, cls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))
			{
				return;
			}
			Task.Run(async delegate
			{
				try
				{
					await Task.Delay(1500).ConfigureAwait(continueOnCapturedContext: false);
					if (!p.HasExited && !TryApply(p, cls, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gin()) && cls == 5)
					{
						TryApply(p, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giO());
					}
				}
				catch
				{
				}
			});
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGU() + ex.GetType().Name);
		}
	}

	private static bool TryApply(Process p, int cls, string tag)
	{
		try
		{
			int num = D3DKMTSetProcessSchedulingPriorityClass(p.Handle, cls);
			int priorityClass = -1;
			D3DKMTGetProcessSchedulingPriorityClass(p.Handle, out priorityClass);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (num == 0 && priorityClass == cls)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGu());
				defaultInterpolatedStringHandler.AppendFormatted(p.Id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGV());
				defaultInterpolatedStringHandler.AppendFormatted(cls);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGv());
				defaultInterpolatedStringHandler.AppendFormatted(tag);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGW());
			defaultInterpolatedStringHandler.AppendFormatted(tag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGw());
			defaultInterpolatedStringHandler.AppendFormatted(cls);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGX());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGx());
			defaultInterpolatedStringHandler.AppendFormatted(priorityClass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGY() + tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + ex.GetType().Name);
			return false;
		}
	}
}
