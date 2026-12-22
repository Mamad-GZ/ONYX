using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ReplayProbe
{
	public static int Run(string[] args)
	{
		int num = 20;
		int num2 = 60;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ();
		Rectangle value = new Rectangle(0, 0, 1920, 1080);
		bool flag = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgY());
		bool flag2 = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgy());
		bool flag3 = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgZ());
		bool flag4 = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgz());
		for (int i = 0; i < args.Length; i++)
		{
			if (int.TryParse(args[i], out var result))
			{
				num = Math.Clamp(result, 12, 300);
			}
			if (args[i] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brn() && i + 1 < args.Length)
			{
				text = args[++i];
			}
			if (args[i] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajl() && i + 1 < args.Length && int.TryParse(args[i + 1], out var result2))
			{
				num2 = result2;
				i++;
			}
			if (args[i] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajL())
			{
				value = Rectangle.Empty;
			}
		}
		LogService.DivertToSelftestFile = true;
		string path = new FfmpegProvisioner().Probe().Path;
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDk());
			return 2;
		}
		string tempPath = Path.GetTempPath();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHA();
		int result3 = Environment.ProcessId;
		string text3 = Path.Combine(tempPath, text2 + result3);
		Directory.CreateDirectory(text3);
		RecorderService.SetOutputDir(text3);
		ReplayBufferService.TestOmitTap = flag;
		ReplayBufferService.TestNoGateGuard = flag2;
		long offset = 0L;
		bool flag5 = false;
		try
		{
			offset = new FileInfo(LogService.SelftestLogFilePath).Length;
		}
		catch
		{
		}
		ReplayBufferService.BufOptions opt = new ReplayBufferService.BufOptions(num2, 70, Math.Max(10, num), 0, text, !flag3, Mic: false, SepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 192, value.IsEmpty ? null : new Rectangle?(value), null, LowRam: false, null, CaptureOnEncGpu: true, 24);
		string value2 = ((!flag) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHa() : (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHB()));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHC());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHc());
		string value3;
		if (!value.IsEmpty)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(value.Width);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler2.AppendFormatted(value.Height);
			value3 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHD();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHd());
		defaultInterpolatedStringHandler.AppendFormatted(!flag3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		using (ReplayBufferService replayBufferService = new ReplayBufferService())
		{
			int restartAsked = 0;
			replayBufferService.RestartRequested += delegate
			{
				Interlocked.Exchange(ref restartAsked, 1);
			};
			if (!replayBufferService.Start(path, opt))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHE() + replayBufferService.LastError);
				result3 = 1;
			}
			else
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				double num3 = (double)num * 0.6;
				double num4 = 0.0;
				bool flag6 = false;
				Task<string> task = null;
				long num5 = -1L;
				while ((task == null) ? (stopwatch.Elapsed.TotalSeconds < (double)num) : (!task.IsCompleted))
				{
					Thread.Sleep(flag4 ? 100 : 2000);
					if (Interlocked.Exchange(ref restartAsked, 0) == 1)
					{
						replayBufferService.Restart();
					}
					if (flag4 && !flag6 && stopwatch.Elapsed.TotalSeconds >= num3)
					{
						flag6 = true;
						num4 = replayBufferService.HeldSeconds;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDp());
						defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHe());
						defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						replayBufferService.TestKillEngine();
					}
					if (flag4 && flag6 && task == null && stopwatch.Elapsed.TotalSeconds >= num3 + 0.5)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDp());
						defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHf());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.Running);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHG());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.Recovering);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHg());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.CanSave);
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						task = Task.Run((Func<Task<string>?>)replayBufferService.SaveAsync);
					}
					long num6 = (long)stopwatch.Elapsed.TotalSeconds / 2;
					if (num6 != num5)
					{
						num5 = num6;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDp());
						defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHH());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.HeldSeconds, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHh());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.LiveFps, 5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHI());
						defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.Running);
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				double heldSeconds = replayBufferService.HeldSeconds;
				string text4 = ((task != null) ? task.GetAwaiter().GetResult() : replayBufferService.SaveAsync().GetAwaiter().GetResult());
				replayBufferService.StopAsync().GetAwaiter().GetResult();
				try
				{
					using FileStream fileStream = new FileStream(LogService.SelftestLogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					fileStream.Seek(offset, SeekOrigin.Begin);
					using StreamReader streamReader = new StreamReader(fileStream);
					string[] array = streamReader.ReadToEnd().Split('\n');
					foreach (string text5 in array)
					{
						if (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHi()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHJ()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHj()) || (flag4 && (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHK()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHk()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHL()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHl()) || text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHM()))))
						{
							string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrQ();
							string text7 = text5.Trim();
							int num7 = Math.Min(text5.Trim().Length, 26);
							Console.WriteLine(text6 + text7.Substring(num7, text7.Length - num7));
						}
						if (text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHj()) && text5.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHm()))
						{
							flag5 = true;
						}
					}
				}
				catch
				{
				}
				if (text4 == null)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHN());
					defaultInterpolatedStringHandler.AppendFormatted(replayBufferService.LastError);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHn());
					defaultInterpolatedStringHandler.AppendFormatted(heldSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					result3 = 1;
				}
				else
				{
					(int Frames, double Seconds) tuple = CountFrames(path, text4);
					int item = tuple.Frames;
					double item2 = tuple.Seconds;
					double num8 = ((item2 > 0.0) ? ((double)item / item2) : 0.0);
					bool flag7 = num8 >= (double)num2 * 0.8 && heldSeconds >= (double)num * 0.5;
					if (flag4)
					{
						bool flag8 = flag5 && item2 >= num4 + 1.0;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 4);
						defaultInterpolatedStringHandler.AppendFormatted(flag8 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHO());
						defaultInterpolatedStringHandler.AppendFormatted(item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHo());
						defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHP());
						defaultInterpolatedStringHandler.AppendFormatted(flag5);
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						flag7 = flag7 && flag8;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 8);
					defaultInterpolatedStringHandler.AppendFormatted(flag7 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHp());
					defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text4));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(item);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHQ());
					defaultInterpolatedStringHandler.AppendFormatted(item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHq());
					defaultInterpolatedStringHandler.AppendFormatted(num8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHR());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHr());
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHS());
					defaultInterpolatedStringHandler.AppendFormatted(heldSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHs());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					try
					{
						Directory.Delete(text3, recursive: true);
					}
					catch
					{
					}
					result3 = ((!flag7) ? 1 : 0);
				}
			}
		}
		return result3;
	}

	private static (int Frames, double Seconds) CountFrames(string ffmpeg, string file)
	{
		Process? process = Process.Start(new ProcessStartInfo(ffmpeg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHT() + file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHt())
		{
			UseShellExecute = false,
			RedirectStandardError = true,
			CreateNoWindow = true
		});
		string input = process.StandardError.ReadToEnd();
		process.WaitForExit(30000);
		int item = 0;
		double item2 = 0.0;
		foreach (Match item3 in Regex.Matches(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgS()))
		{
			item = int.Parse(item3.Groups[1].Value);
		}
		Match match = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHU());
		if (match.Success)
		{
			item2 = (double)(int.Parse(match.Groups[1].Value) * 3600 + int.Parse(match.Groups[2].Value) * 60) + double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
		}
		return (Frames: item, Seconds: item2);
	}
}
