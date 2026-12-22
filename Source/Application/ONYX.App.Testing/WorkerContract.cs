using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WorkerContract
{
	private const string Harmless = "--replay-selftest";

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		List<string> list = new List<string>();
		WorkerRunner.WorkerResult workerResult = WorkerRunner.RunEx(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adA(), 60000);
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlA();
		bool flag3 = workerResult.Ok && !workerResult.TimedOut && !workerResult.Cancelled;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(workerResult.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxA());
		defaultInterpolatedStringHandler.AppendFormatted(workerResult.TimedOut);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dla());
		defaultInterpolatedStringHandler.AppendFormatted(workerResult.Cancelled);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(workerResult.Why);
		Chk(text3, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlB();
		bool flag4 = WorkerRunner.LastRunTimedOut == workerResult.TimedOut;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlb());
		defaultInterpolatedStringHandler.AppendFormatted(WorkerRunner.LastRunTimedOut);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlC());
		defaultInterpolatedStringHandler.AppendFormatted(workerResult.TimedOut);
		Chk(text4, flag4, defaultInterpolatedStringHandler.ToStringAndClear());
		WorkerRunner.WorkerResult workerResult2 = WorkerRunner.RunEx(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adA(), 1);
		if (workerResult2.Ok)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlc());
		}
		else
		{
			string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlD();
			bool flag5 = workerResult2.TimedOut && !workerResult2.Ok;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dld());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult2.TimedOut);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult2.Ok);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult2.Why);
			Chk(text5, flag5, defaultInterpolatedStringHandler.ToStringAndClear());
			string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlE();
			bool flag6 = WorkerRunner.LastRunTimedOut == workerResult2.TimedOut;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlb());
			defaultInterpolatedStringHandler.AppendFormatted(WorkerRunner.LastRunTimedOut);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlC());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult2.TimedOut);
			Chk(text6, flag6, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource())
		{
			cancellationTokenSource.Cancel();
			WorkerRunner.WorkerResult workerResult3 = WorkerRunner.RunEx(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adA(), 60000, cancellationTokenSource.Token);
			string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dle();
			bool flag7 = !workerResult3.TimedOut;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dld());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult3.TimedOut);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult3.Why);
			Chk(text7, flag7, defaultInterpolatedStringHandler.ToStringAndClear());
			string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlF();
			bool flag8 = WorkerRunner.LastRunTimedOut == workerResult3.TimedOut;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlb());
			defaultInterpolatedStringHandler.AppendFormatted(WorkerRunner.LastRunTimedOut);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlC());
			defaultInterpolatedStringHandler.AppendFormatted(workerResult3.TimedOut);
			Chk(text8, flag8, defaultInterpolatedStringHandler.ToStringAndClear());
			string text9 = WorkerRunner.Run(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adA(), 60000);
			string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlf();
			bool flag9 = text9 != null && NoStamps(text9) == NoStamps(workerResult.Output);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlG());
			defaultInterpolatedStringHandler.AppendFormatted((text9 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlg() + text9.Length));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlH());
			defaultInterpolatedStringHandler.AppendFormatted((workerResult.Output == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlg() + workerResult.Output.Length));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlh());
			defaultInterpolatedStringHandler.AppendFormatted(NoStamps(text9).Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(NoStamps(workerResult.Output).Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Chk(text10, flag9, defaultInterpolatedStringHandler.ToStringAndClear());
			bool? value = DiesOnClose(8192u);
			bool? flag10 = DiesOnClose(0u);
			string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlI();
			bool flag11 = WorkerRunner.KillOnCloseJobReady && value.GetValueOrDefault() && flag10 == false;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dli());
			defaultInterpolatedStringHandler.AppendFormatted(WorkerRunner.KillOnCloseJobReady);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlJ());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlj());
			defaultInterpolatedStringHandler.AppendFormatted(flag10?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq());
			Chk(text11, flag11, defaultInterpolatedStringHandler.ToStringAndClear());
			foreach (string item in list)
			{
				Console.WriteLine(item);
			}
			string value2;
			if (fail != 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlK());
				defaultInterpolatedStringHandler.AppendFormatted(fail);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
				defaultInterpolatedStringHandler.AppendFormatted(pass);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
				value2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dlk());
				defaultInterpolatedStringHandler.AppendFormatted(pass);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
				value2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Console.WriteLine(value2);
			return (fail != 0) ? 1 : 0;
		}
		void Chk(string text2, bool flag2, string detail)
		{
			if (flag2)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
		static bool? DiesOnClose(uint flags)
		{
			nint num = WorkerRunner.CreateJob(flags);
			if (num == IntPtr.Zero)
			{
				return null;
			}
			using Process process = Ping();
			if (process != null)
			{
				try
				{
					if (!WorkerRunner.AssignToJob(num, process))
					{
						return null;
					}
					WorkerRunner.CloseJob(num);
					num = IntPtr.Zero;
					return process.WaitForExit(3000);
				}
				finally
				{
					WorkerRunner.CloseJob(num);
					try
					{
						if (!process.HasExited)
						{
							process.Kill();
						}
					}
					catch
					{
					}
				}
			}
			WorkerRunner.CloseJob(num);
			return null;
		}
		static string NoStamps(string? t)
		{
			if (t != null)
			{
				return string.Join('\n', t.Split('\n').Select(delegate(string l)
				{
					string text12 = l.TrimEnd('\r');
					int num2 = text12.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi(), StringComparison.Ordinal);
					if (num2 <= 0 || !text12.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFa(), StringComparison.Ordinal))
					{
						return text12;
					}
					string text13 = text12;
					int num3 = num2 + 2;
					return text13.Substring(num3, text13.Length - num3);
				}));
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		static Process? Ping()
		{
			return Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dll())
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true
			});
		}
	}
}
