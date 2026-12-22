using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AvSyncProbe
{
	private struct POINT
	{
		public int X;

		public int Y;
	}

	private sealed class Stimulus : ISampleProvider
	{
		private double _p1;

		private double _p2;

		public volatile bool Beep;

		public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);


		public int Read(float[] buffer, int offset, int count)
		{
			bool beep = Beep;
			for (int i = 0; i < count; i += 2)
			{
				_p1 += 0.007853981633974482;
				if (_p1 > Math.PI * 2.0)
				{
					_p1 -= Math.PI * 2.0;
				}
				_p2 += Math.PI / 24.0;
				if (_p2 > Math.PI * 2.0)
				{
					_p2 -= Math.PI * 2.0;
				}
				buffer[offset + i + 1] = (buffer[offset + i] = (float)(0.03 * Math.Sin(_p1)) + (beep ? ((float)(0.55 * Math.Sin(_p2))) : 0f));
			}
			return count;
		}
	}

	private const int Cycles = 3;

	private const double WarmupSec = 3.0;

	private const double CycleSec = 3.0;

	private const double BeepOffsetSec = 1.5;

	private const double FlashHoldSec = 0.25;

	private const double BeepHoldSec = 0.2;

	private static Panel? _tick;

	private static int _tickPhase;

	private const double Hop = 0.005;

	[DllImport("dwmapi.dll")]
	private static extern int DwmFlush();

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(POINT pt, uint flags);

	private static int Product(string[] args, string ffmpeg, string outDir)
	{
		RecorderService.SetOutputDir(outDir);
		long val = (File.Exists(LogService.LogFilePath) ? new FileInfo(LogService.LogFilePath).Length : 0);
		string encoder = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brn()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd();
		using WasapiOut wasapiOut = new WasapiOut(AudioClientShareMode.Shared, 30);
		wasapiOut.Init(new Stimulus());
		wasapiOut.Play();
		using RecorderService recorderService = new RecorderService();
		string aCodec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();
		int? scaleH = 1080;
		RecorderService.CaptureBackend backend = RecorderService.CaptureBackend.Ddagrab;
		RecorderService.RecOptions opt = new RecorderService.RecOptions(60, 26, encoder, SysAudio: true, Mic: false, SepTrack: false, aCodec, 160, null, scaleH, Intermediate: false, null, null, 0, 0, LightIntermediate: false, CaptureOnEncGpu: false, 0, LowImpact: false, backend, AllowWgcFallback: true, 0, 0L);
		if (!recorderService.Start(ffmpeg, opt))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brp() + recorderService.LastError);
			return 1;
		}
		Thread.Sleep(5000);
		recorderService.StopAsync().GetAwaiter().GetResult();
		for (int i = 0; i < 100; i++)
		{
			if (recorderService.State == RecorderService.RecState.Idle)
			{
				break;
			}
			Thread.Sleep(100);
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			using FileStream fileStream = new FileStream(LogService.LogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			fileStream.Seek(Math.Min(val, fileStream.Length), SeekOrigin.Begin);
			text = new StreamReader(fileStream).ReadToEnd();
		}
		catch
		{
		}
		List<string> list = (from l in text.Split('\n')
			where l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHi())
			select l.Trim()).ToList();
		foreach (string item in list)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrQ() + item);
		}
		bool num = list.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAb()));
		string lastFile = recorderService.LastFile;
		long num2 = ((lastFile != null && File.Exists(lastFile)) ? new FileInfo(lastFile).Length : 0);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brq());
		defaultInterpolatedStringHandler.AppendFormatted(recorderService.LastFile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(num2 / 1024);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrR());
		defaultInterpolatedStringHandler.AppendFormatted(recorderService.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine((num && num2 > 100000) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brr());
		return (!num || num2 <= 100000) ? 1 : 0;
	}

	public static int Run(string[] args)
	{
		int num = ArgInt(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brs(), 0, 0, 8000);
		string text = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrT()) ?? Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brt());
		bool flag = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrU());
		Directory.CreateDirectory(text);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bru());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
		string text2 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		if (ffmpegStatus.Path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDk());
			return 2;
		}
		if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brv()))
		{
			return Product(args, ffmpegStatus.Path, text);
		}
		if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrW()))
		{
			return Quick(args, ffmpegStatus.Path, ffmpegStatus.Encoders);
		}
		if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brw()))
		{
			return AudioHalf(args, ffmpegStatus.Path);
		}
		double untilSec = 13.0;
		Stimulus stimulus = new Stimulus();
		WasapiOut wasapiOut;
		try
		{
			wasapiOut = new WasapiOut(AudioClientShareMode.Shared, 30);
			wasapiOut.Init(stimulus);
			wasapiOut.Play();
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrX() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			return 2;
		}
		Rectangle bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
		using Form form = new Form
		{
			FormBorderStyle = FormBorderStyle.None,
			StartPosition = FormStartPosition.Manual,
			Bounds = bounds,
			TopMost = true,
			BackColor = Color.Black,
			ShowInTaskbar = false
		};
		Panel panel = new Panel
		{
			Bounds = new Rectangle(0, 0, 160, 160),
			BackColor = Color.FromArgb(20, 20, 20)
		};
		form.Controls.Add(panel);
		_tick = panel;
		form.Show();
		form.Activate();
		Application.DoEvents();
		Thread.Sleep(700);
		double[] array = new double[3];
		double[] array2 = new double[3];
		string value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		double num2 = double.NaN;
		double num3 = double.NaN;
		List<(double, long, double)> list = new List<(double, long, double)>();
		List<string> list2 = new List<string>();
		string text3 = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brn());
		if (text3 != null)
		{
			list2.Add(text3);
		}
		else
		{
			string text4 = HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), FfmpegProvisioner.HwEncodersUsable);
			if (text4 != null)
			{
				list2.Add(text4);
			}
			list2.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		}
		bool flag2 = false;
		foreach (string item5 in list2)
		{
			AudioCaptureService audio = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brt() + Environment.ProcessId)
			{
				HoldForVideo = !args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrY())
			};
			try
			{
				bool item = audio.Start(sys: true, mic: false).sysOk;
				if (!item)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDl());
					return 1;
				}
				var (aIn, aGraph, aMap, aEnc) = audio.BuildArgs(item, micOk: false, sepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 160);
				if (num > 0)
				{
					Thread.Sleep(num);
				}
				string aCodec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();
				bool captureOnEncGpu = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bry());
				RecorderService.CaptureBackend backend = RecorderService.CaptureBackend.Ddagrab;
				(string, bool, bool, string, string) tuple2 = RecorderService.SegmentArgs(new RecorderService.RecOptions(60, 26, item5, SysAudio: true, Mic: false, SepTrack: false, aCodec, 160, null, null, Intermediate: false, null, null, 0, 0, LightIntermediate: false, captureOnEncGpu, 0, LowImpact: false, backend, AllowWgcFallback: true, 0, 0L), item5, 60, 26, aIn, aGraph, aMap, aEnc, item, micOn: false, null, text2, audio.HoldForVideo);
				string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrZ() + tuple2.Item1;
				if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brz()))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VL() + text5);
				}
				DateTime utcNow = DateTime.UtcNow;
				Stopwatch clock = Stopwatch.StartNew();
				Process ff = Process.Start(new ProcessStartInfo(ffmpegStatus.Path, text5)
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardError = true,
					RedirectStandardOutput = true,
					RedirectStandardInput = true
				});
				try
				{
					Task<string> task = ff.StandardError.ReadToEndAsync();
					List<(double W, long Frame, double Out)> prog = new List<(double, long, double)>();
					double metaAt = double.NaN;
					double metaPts = double.NaN;
					Task task2 = Task.Run(delegate
					{
						long result = -1L;
						double item4 = -1.0;
						string text7;
						while ((text7 = ff.StandardOutput.ReadLine()) != null)
						{
							if (text7.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAC(), StringComparison.Ordinal))
							{
								audio.ReleaseForVideo();
								double totalSeconds = clock.Elapsed.TotalSeconds;
								int num24 = text7.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsx(), StringComparison.Ordinal);
								double num25;
								if (num24 < 0)
								{
									num25 = 0.0;
								}
								else
								{
									string text8 = text7;
									int num26 = num24 + 9;
									num25 = Dbl(text8.Substring(num26, text8.Length - num26));
								}
								double num27 = totalSeconds - num25;
								if (double.IsNaN(metaAt) || num27 < metaAt)
								{
									metaAt = num27;
								}
								metaPts = 0.0;
							}
							else if (text7.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb(), StringComparison.Ordinal))
							{
								string text9 = text7;
								long.TryParse(text9.Substring(6, text9.Length - 6).Trim(), out result);
							}
							else if (text7.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAc(), StringComparison.Ordinal))
							{
								string text10 = text7;
								item4 = (long.TryParse(text10.Substring(12, text10.Length - 12).Trim(), out var result2) ? ((double)result2 / 1000000.0) : (-1.0));
							}
							else if (text7.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAD(), StringComparison.Ordinal))
							{
								lock (prog)
								{
									prog.Add((clock.Elapsed.TotalSeconds, result, item4));
								}
							}
						}
					});
					for (int i = 0; i < 3; i++)
					{
						double num4 = 3.0 + 3.0 * (double)i;
						double num5 = num4 + 1.5;
						Wait(clock, num4);
						form.TopMost = true;
						form.BringToFront();
						Application.DoEvents();
						form.BackColor = Color.White;
						form.Refresh();
						try
						{
							DwmFlush();
						}
						catch
						{
						}
						array[i] = clock.Elapsed.TotalSeconds;
						Wait(clock, num4 + 0.25);
						form.BackColor = Color.Black;
						form.Refresh();
						try
						{
							DwmFlush();
						}
						catch
						{
						}
						Wait(clock, num5);
						stimulus.Beep = true;
						array2[i] = clock.Elapsed.TotalSeconds;
						Wait(clock, num5 + 0.2);
						stimulus.Beep = false;
					}
					Wait(clock, untilSec);
					try
					{
						ff.StandardInput.Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA());
						ff.StandardInput.Flush();
					}
					catch
					{
					}
					try
					{
						if (!ff.WaitForExit(20000))
						{
							ff.Kill();
						}
					}
					catch
					{
					}
					try
					{
						task2.Wait(3000);
					}
					catch
					{
					}
					lock (prog)
					{
						list = prog.ToList();
					}
					DateTime? pipeConnectedUtc = audio.PipeConnectedUtc;
					double num6 = ((!pipeConnectedUtc.HasValue) ? double.NaN : (pipeConnectedUtc.GetValueOrDefault() - utcNow).TotalSeconds);
					num2 = num6;
					if (!double.IsNaN(metaAt))
					{
						num3 = metaAt - (double.IsNaN(metaPts) ? 0.0 : metaPts);
					}
					audio.Dispose();
					string text6 = task.Result.Trim();
					if (File.Exists(text2) && new FileInfo(text2).Length >= 4096)
					{
						flag2 = true;
						value = item5;
						value2 = (tuple2.Item2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
						break;
					}
					Console.WriteLine(item5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSb() + text6.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
				}
				finally
				{
					if (ff != null)
					{
						((IDisposable)ff).Dispose();
					}
				}
			}
			finally
			{
				if (audio != null)
				{
					((IDisposable)audio).Dispose();
				}
			}
		}
		try
		{
			wasapiOut.Stop();
			wasapiOut.Dispose();
		}
		catch
		{
		}
		form.Hide();
		Application.DoEvents();
		if (!flag2)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSC());
			return 1;
		}
		List<double> list3 = PickChain(FlashTimes(ffmpegStatus.Path, text2));
		List<double> list4 = BeepTimes(ffmpegStatus.Path, text2);
		(int N, double Sec) tuple3 = Holes(ffmpegStatus.Path, text2);
		int item2 = tuple3.N;
		double item3 = tuple3.Sec;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSc());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSD());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSd());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSE());
		defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(text2));
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSe());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSF());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSf());
		defaultInterpolatedStringHandler.AppendFormatted(item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(item3 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSG());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (list4.Count == 3 && !double.IsNaN(num2))
		{
			double num7 = 0.0;
			for (int j = 0; j < 3; j++)
			{
				num7 += array2[j] - list4[j];
			}
			num7 /= 3.0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSg());
			defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSH());
			defaultInterpolatedStringHandler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSh());
			defaultInterpolatedStringHandler.AppendFormatted((num2 - num7) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSi());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (list3.Count < 3 || list4.Count < 3)
		{
			Console.WriteLine((list3.Count < 3) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSJ());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSK() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list3.Select((double x) => x.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL()))) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSk() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list4.Select((double x) => x.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL()))));
			return 1;
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSL());
		double num8 = 0.0;
		for (int k = 0; k < 3; k++)
		{
			double num9 = array[k] - list3[k];
			double num10 = array2[k] - list4[k];
			double num11 = num9 - num10;
			num8 += num11;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(k + 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler.AppendFormatted(array[k], 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahn());
			defaultInterpolatedStringHandler.AppendFormatted(list3[k], 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qL());
			defaultInterpolatedStringHandler.AppendFormatted(array2[k], 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ahn());
			defaultInterpolatedStringHandler.AppendFormatted(list4[k], 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qL());
			defaultInterpolatedStringHandler.AppendFormatted(num11 * 1000.0, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		double num12 = num8 / 3.0;
		double num13 = array[0] - list3[0];
		double num14 = array2[0] - list4[0];
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSl());
		defaultInterpolatedStringHandler.AppendFormatted(num12 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSM());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSm());
		if (!double.IsNaN(num2))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSN());
			defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSn());
			defaultInterpolatedStringHandler.AppendFormatted(num14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSo());
			defaultInterpolatedStringHandler.AppendFormatted((num14 - num2) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSP());
			defaultInterpolatedStringHandler.AppendFormatted(num13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSo());
			defaultInterpolatedStringHandler.AppendFormatted((num13 - num2) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSp());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSQ());
		defaultInterpolatedStringHandler.AppendFormatted(item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSq());
		defaultInterpolatedStringHandler.AppendFormatted(item3 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		double num15 = double.NaN;
		double num16 = double.PositiveInfinity;
		int num17 = 0;
		foreach (var (num18, num19, num20) in list)
		{
			if (num19 >= 1 && !(num20 < 0.0))
			{
				double num21 = num18 - num20;
				if (double.IsNaN(num15))
				{
					num15 = num21;
				}
				if (num21 < num16)
				{
					num16 = num21;
				}
				num17++;
			}
		}
		if (num17 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSR());
			defaultInterpolatedStringHandler.AppendFormatted(num17);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSr());
			defaultInterpolatedStringHandler.AppendFormatted(num15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSS());
			defaultInterpolatedStringHandler.AppendFormatted(num16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSs());
			defaultInterpolatedStringHandler.AppendFormatted(num13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BST());
			defaultInterpolatedStringHandler.AppendFormatted((num15 - num13) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSt());
			defaultInterpolatedStringHandler.AppendFormatted((num16 - num13) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		double num22 = StreamSeconds(ffmpegStatus.Path, text2);
		double num23 = StreamSeconds(ffmpegStatus.Path, text2, video: false);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSU());
		defaultInterpolatedStringHandler.AppendFormatted(num22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSu());
		defaultInterpolatedStringHandler.AppendFormatted(num23, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSV());
		defaultInterpolatedStringHandler.AppendFormatted((num23 - num22) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSv());
		defaultInterpolatedStringHandler.AppendFormatted((num13 - num14) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSW());
		defaultInterpolatedStringHandler.AppendFormatted((num23 - num22 - (num13 - num14)) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!double.IsNaN(num3))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSw());
			defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSX());
			defaultInterpolatedStringHandler.AppendFormatted(num13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSx());
			defaultInterpolatedStringHandler.AppendFormatted((num3 - num13) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!flag)
		{
			try
			{
				File.Delete(text2);
			}
			catch
			{
			}
		}
		return 0;
	}

	private static int Quick(string[] args, string ffmpeg, IReadOnlyList<string> encoders)
	{
		int num = ArgInt(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSY(), 6, 3, 60);
		int num2 = ArgInt(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSy(), 3, 1, 10);
		string text = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrT()) ?? Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brt());
		Directory.CreateDirectory(text);
		List<string> list = new List<string>();
		string text2 = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brn());
		if (text2 != null)
		{
			list.Add(text2);
		}
		else
		{
			string text3 = HwEncoder.PickHardware(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brx(), FfmpegProvisioner.HwEncodersUsable);
			if (text3 != null)
			{
				list.Add(text3);
			}
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSZ());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSz());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsA());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsa());
		foreach (string item6 in list)
		{
			bool flag = false;
			for (int i = 0; i < num2; i++)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsB());
				defaultInterpolatedStringHandler.AppendFormatted(item6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				string text4 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsC());
				defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(item6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				using AudioCaptureService audioCaptureService = new AudioCaptureService(defaultInterpolatedStringHandler.ToStringAndClear());
				bool item = audioCaptureService.Start(sys: true, mic: false).sysOk;
				if (!item)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDl());
					return 1;
				}
				(string In, string Graph, string Map, string Enc) tuple = audioCaptureService.BuildArgs(item, micOk: false, sepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 160);
				string item2 = tuple.In;
				string item3 = tuple.Graph;
				string item4 = tuple.Map;
				string item5 = tuple.Enc;
				string text5 = HwEncoder.FrameChain(item6, null);
				bool flag2 = text5.Length == 0;
				string devLabel;
				string text6 = HwEncoder.HwDeviceArgs(item6, 0, flag2, out devLabel);
				string text7 = GrabFilter(args, 60);
				if (flag2)
				{
					text7 += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsc();
				}
				string value = ((text5.Length > 0) ? (text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsd() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()) : (text7 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()));
				string value2 = HwEncoder.VideoCq(item6, 26, HwEncoder.Effort.Balanced, live: true);
				string[] obj = new string[7]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsE(),
					text6,
					null,
					null,
					null,
					null,
					null
				};
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
				defaultInterpolatedStringHandler.AppendFormatted(item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendFormatted(item3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bse());
				defaultInterpolatedStringHandler.AppendFormatted(item4);
				obj[2] = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsF());
				defaultInterpolatedStringHandler.AppendFormatted(item5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsf());
				defaultInterpolatedStringHandler.AppendFormatted(240);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
				obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsG();
				obj[5] = text4;
				obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
				string arguments = string.Concat(obj);
				DateTime utcNow = DateTime.UtcNow;
				using Process process = Process.Start(new ProcessStartInfo(ffmpeg, arguments)
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardError = true,
					RedirectStandardInput = true
				});
				Task<string> task = process.StandardError.ReadToEndAsync();
				Thread.Sleep(num * 1000);
				try
				{
					process.StandardInput.Write(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA());
					process.StandardInput.Flush();
				}
				catch
				{
				}
				if (!process.WaitForExit(20000))
				{
					try
					{
						process.Kill();
					}
					catch
					{
					}
				}
				DateTime? pipeConnectedUtc = audioCaptureService.PipeConnectedUtc;
				double num3 = ((!pipeConnectedUtc.HasValue) ? double.NaN : (pipeConnectedUtc.GetValueOrDefault() - utcNow).TotalSeconds);
				double num4 = num3;
				audioCaptureService.Dispose();
				if (!File.Exists(text4) || new FileInfo(text4).Length < 4096)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
					defaultInterpolatedStringHandler.AppendFormatted<string>(item6, -16);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsg());
					defaultInterpolatedStringHandler.AppendFormatted(task.Result.Trim().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				}
				flag = true;
				double num5 = StreamSeconds(ffmpeg, text4);
				double num6 = StreamSeconds(ffmpeg, text4, video: false);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item6, -16);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted<string>(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa(), -10);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(num5, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
				defaultInterpolatedStringHandler.AppendFormatted(num6, 9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
				defaultInterpolatedStringHandler.AppendFormatted((num6 - num5) * 1000.0, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsH());
				defaultInterpolatedStringHandler.AppendFormatted(num4 * 1000.0, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrU()))
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsh() + text4);
					continue;
				}
				try
				{
					File.Delete(text4);
				}
				catch
				{
				}
			}
			if (flag)
			{
				break;
			}
		}
		return 0;
	}

	private static double StreamSeconds(string ffmpeg, string file, bool video = true)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI());
		defaultInterpolatedStringHandler.AppendFormatted(file);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsi());
		defaultInterpolatedStringHandler.AppendFormatted(video ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsj());
		Run(ffmpeg, defaultInterpolatedStringHandler.ToStringAndClear(), out var stderr);
		double result = -1.0;
		foreach (Match item in Regex.Matches(stderr, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsK()))
		{
			result = (double)(int.Parse(item.Groups[1].Value) * 3600 + int.Parse(item.Groups[2].Value) * 60) + double.Parse(item.Groups[3].Value, CultureInfo.InvariantCulture);
		}
		return result;
	}

	private static string GrabFilter(string[] args, int fps)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsk());
		defaultInterpolatedStringHandler.AppendFormatted(fps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsL());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static int AudioHalf(string[] args, string ffmpeg)
	{
		int num = ArgInt(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSy(), 5, 1, 50);
		string text = ArgStr(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrT()) ?? Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Brt());
		Directory.CreateDirectory(text);
		double num2 = 13.0;
		Stimulus stimulus = new Stimulus();
		WasapiOut wasapiOut;
		try
		{
			wasapiOut = new WasapiOut(AudioClientShareMode.Shared, 30);
			wasapiOut.Init(stimulus);
			wasapiOut.Play();
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrX() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			return 2;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsm());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsN());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsn());
		List<double> list = new List<double>();
		for (int i = 0; i < num; i++)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsO());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			string text2 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bso());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			using AudioCaptureService audioCaptureService = new AudioCaptureService(defaultInterpolatedStringHandler.ToStringAndClear());
			bool item = audioCaptureService.Start(sys: true, mic: false).sysOk;
			if (!item)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDl());
				return 1;
			}
			(string In, string Graph, string Map, string Enc) tuple = audioCaptureService.BuildArgs(item, micOk: false, sepTrack: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO(), 160);
			string item2 = tuple.In;
			string item3 = tuple.Graph;
			string item4 = tuple.Map;
			string item5 = tuple.Enc;
			int value = 1;
			string[] obj = new string[11]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsE(),
				item2,
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsP(),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsp());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsQ());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bse());
			defaultInterpolatedStringHandler.AppendFormatted(item4);
			obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
			obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsq();
			obj[5] = item5;
			obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsR();
			obj[7] = num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture);
			obj[8] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsr();
			obj[9] = text2;
			obj[10] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
			string arguments = string.Concat(obj);
			DateTime utcNow = DateTime.UtcNow;
			Stopwatch stopwatch = Stopwatch.StartNew();
			using Process process = Process.Start(new ProcessStartInfo(ffmpeg, arguments)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardError = true
			});
			Task<string> task = process.StandardError.ReadToEndAsync();
			double[] array = new double[3];
			for (int j = 0; j < 3; j++)
			{
				double num3 = 3.0 + 3.0 * (double)j + 1.5;
				while (stopwatch.Elapsed.TotalSeconds < num3)
				{
					Thread.Sleep(2);
				}
				stimulus.Beep = true;
				array[j] = stopwatch.Elapsed.TotalSeconds;
				while (stopwatch.Elapsed.TotalSeconds < num3 + 0.2)
				{
					Thread.Sleep(2);
				}
				stimulus.Beep = false;
			}
			while (stopwatch.Elapsed.TotalSeconds < num2 + 0.5)
			{
				Thread.Sleep(10);
			}
			try
			{
				if (!process.WaitForExit(20000))
				{
					process.Kill();
				}
			}
			catch
			{
			}
			DateTime? pipeConnectedUtc = audioCaptureService.PipeConnectedUtc;
			double num4 = ((!pipeConnectedUtc.HasValue) ? double.NaN : (pipeConnectedUtc.GetValueOrDefault() - utcNow).TotalSeconds);
			double num5 = num4;
			audioCaptureService.Dispose();
			if (!File.Exists(text2) || new FileInfo(text2).Length < 4096)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted(i + 1, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsS());
				defaultInterpolatedStringHandler.AppendFormatted(task.Result.Trim().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg()));
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			List<double> list2 = BeepTimes(ffmpeg, text2);
			try
			{
				File.Delete(text2);
			}
			catch
			{
			}
			if (list2.Count != 3)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted(i + 1, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bss());
				defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsT());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			double num6 = 0.0;
			for (int k = 0; k < 3; k++)
			{
				num6 += array[k] - list2[k];
			}
			num6 /= 3.0;
			double num7 = num5 - num6;
			list.Add(num7);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(i + 1, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler.AppendFormatted(num5, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bst());
			defaultInterpolatedStringHandler.AppendFormatted(num6, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bst());
			defaultInterpolatedStringHandler.AppendFormatted(num7 * 1000.0, 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		try
		{
			wasapiOut.Stop();
			wasapiOut.Dispose();
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsU());
			return 1;
		}
		list.Sort();
		double num8 = list[list.Count / 2];
		double num9 = list[Math.Min(list.Count - 1, (int)Math.Ceiling((double)list.Count * 0.9) - 1)];
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsu());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsV());
		defaultInterpolatedStringHandler.AppendFormatted(num8 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsv());
		defaultInterpolatedStringHandler.AppendFormatted(num9 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsW());
		defaultInterpolatedStringHandler.AppendFormatted((list[list.Count - 1] - list[0]) * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return 0;
	}

	private static void Wait(Stopwatch sw, double untilSec)
	{
		double num = 0.0;
		while (sw.Elapsed.TotalSeconds < untilSec)
		{
			double totalSeconds = sw.Elapsed.TotalSeconds;
			Panel tick = _tick;
			if (tick != null && totalSeconds - num >= 0.016)
			{
				num = totalSeconds;
				_tickPhase ^= 1;
				tick.BackColor = ((_tickPhase == 0) ? Color.FromArgb(20, 20, 20) : Color.FromArgb(28, 28, 28));
				tick.Update();
			}
			Application.DoEvents();
			if (untilSec - sw.Elapsed.TotalSeconds > 0.02)
			{
				Thread.Sleep(4);
			}
		}
	}

	internal static List<double> FlashTimes(string ffmpeg, string file)
	{
		string stderr;
		string text = Run(ffmpeg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsw() + file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsX(), out stderr);
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		double num = -1.0;
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			int num2 = text2.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsx(), StringComparison.Ordinal);
			if (num2 >= 0)
			{
				stderr = text2;
				int num3 = num2 + 9;
				num = Dbl(stderr.Substring(num3, stderr.Length - num3));
				continue;
			}
			num2 = text2.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsY(), StringComparison.Ordinal);
			if (num2 >= 0 && num >= 0.0)
			{
				list.Add(num);
				stderr = text2;
				int num4 = num2 + 5;
				list2.Add(Dbl(stderr.Substring(num4, stderr.Length - num4)));
				num = -1.0;
			}
		}
		List<double> list3 = new List<double>();
		if (list2.Count < 3)
		{
			return list3;
		}
		double num5 = list2.Min();
		double num6 = list2.Max();
		if (num6 - num5 < 40.0)
		{
			return list3;
		}
		double num7 = num5 + (num6 - num5) * 0.5;
		bool flag = false;
		for (int j = 0; j < list2.Count; j++)
		{
			if (!flag && list2[j] > num7)
			{
				flag = true;
				if (list3.Count == 0 || list[j] - list3[list3.Count - 1] > 0.5)
				{
					list3.Add(list[j]);
				}
			}
			else if (flag && list2[j] < num7)
			{
				flag = false;
			}
		}
		return list3;
	}

	internal static List<double> BeepTimes(string ffmpeg, string file)
	{
		string tempPath = Path.GetTempPath();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsy());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsZ());
		string text = Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(135, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsz());
		defaultInterpolatedStringHandler.AppendFormatted(file);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTa());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		Run(ffmpeg, defaultInterpolatedStringHandler.ToStringAndClear(), out var _);
		List<double> list = new List<double>();
		if (!File.Exists(text))
		{
			return list;
		}
		byte[] array = File.ReadAllBytes(text);
		try
		{
			File.Delete(text);
		}
		catch
		{
		}
		int num = 40;
		int num2 = array.Length / 4 / num;
		if (num2 < 100)
		{
			return list;
		}
		double[] array2 = new double[num2];
		for (int i = 0; i < num2; i++)
		{
			double num3 = 0.0;
			for (int j = 0; j < num; j++)
			{
				float num4 = BitConverter.ToSingle(array, (i * num + j) * 4);
				num3 += (double)(num4 * num4);
			}
			array2[i] = Math.Sqrt(num3 / (double)num);
		}
		int num5 = 40;
		int num6 = 600;
		List<double> list2 = new List<double>();
		double num7 = -1.0;
		int num8 = 0;
		for (int k = 0; k + num6 * 2 + num5 < num2; k++)
		{
			double num9 = 0.0;
			for (int l = 0; l < 3; l++)
			{
				for (int m = 0; m < num5; m++)
				{
					num9 += array2[k + num6 * l + m];
				}
			}
			list2.Add(num9);
			if (num9 > num7)
			{
				num7 = num9;
				num8 = k;
			}
		}
		if (list2.Count > 8)
		{
			List<double> list3 = new List<double>(list2);
			list3.Sort();
			double num10 = list3[list3.Count / 2];
			if (num10 > 0.0 && num7 < num10 * 4.0)
			{
				return list;
			}
		}
		for (int n = 0; n < 3; n++)
		{
			int num11 = num8 + num6 * n;
			int num12 = Math.Max(0, num11 - num5);
			int num13 = Math.Min(num2 - 1, num11 + 2 * num5);
			double num14 = 0.0;
			for (int num15 = num11; num15 <= Math.Min(num2 - 1, num11 + num5); num15++)
			{
				num14 = Math.Max(num14, array2[num15]);
			}
			int num16 = num11;
			for (int num17 = num12; num17 <= num13; num17++)
			{
				if (array2[num17] > num14 * 0.5)
				{
					num16 = num17;
					break;
				}
			}
			list.Add((double)num16 * 0.005);
		}
		return list;
	}

	internal static List<double> PickChain(List<double> cands)
	{
		foreach (double cand in cands)
		{
			List<double> list = new List<double>();
			for (int i = 0; i < 3; i++)
			{
				double num = cand + 3.0 * (double)i;
				double num2 = -1.0;
				double num3 = 0.2;
				foreach (double cand2 in cands)
				{
					if (Math.Abs(cand2 - num) < num3)
					{
						num3 = Math.Abs(cand2 - num);
						num2 = cand2;
					}
				}
				if (num2 < 0.0)
				{
					break;
				}
				list.Add(num2);
			}
			if (list.Count == 3)
			{
				return list;
			}
		}
		return new List<double>();
	}

	internal static (int N, double Sec) Holes(string ffmpeg, string file)
	{
		Run(ffmpeg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTB() + file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTb(), out var stderr);
		int num = 0;
		double num2 = 0.0;
		double num3 = -1.0;
		string[] array = stderr.Split('\n');
		foreach (string text in array)
		{
			int num4 = text.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTC(), StringComparison.Ordinal);
			if (num4 >= 0)
			{
				string text2 = text;
				int num5 = num4 + 14;
				num3 = Dbl(text2.Substring(num5, text2.Length - num5));
				continue;
			}
			num4 = text.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTc(), StringComparison.Ordinal);
			if (num4 >= 0)
			{
				string text3 = text;
				int num6 = num4 + 17;
				double num7 = Dbl(text3.Substring(num6, text3.Length - num6));
				if (num3 >= 0.0 && num3 < 0.2)
				{
					num3 = -1.0;
					continue;
				}
				num3 = -1.0;
				num++;
				num2 += num7;
			}
		}
		return (N: num, Sec: num2);
	}

	private static string Run(string exe, string args, out string stderr)
	{
		using Process process = Process.Start(new ProcessStartInfo(exe, args)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		});
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		process.WaitForExit(120000);
		stderr = task2.Result;
		return task.Result;
	}

	private static double Dbl(string s)
	{
		string text = s.TrimStart();
		int i;
		for (i = 0; i < text.Length && (char.IsDigit(text[i]) || text[i] == '.' || text[i] == '-' || text[i] == '+'); i++)
		{
		}
		if (!double.TryParse(text.Substring(0, i), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return -1.0;
		}
		return result;
	}

	private static string? ArgStr(string[] a, string name)
	{
		for (int i = 0; i < a.Length - 1; i++)
		{
			if (a[i] == name)
			{
				return a[i + 1];
			}
		}
		return null;
	}

	private static int ArgInt(string[] a, string name, int dflt, int lo, int hi)
	{
		string text = ArgStr(a, name);
		if (text == null || !int.TryParse(text, out var result))
		{
			return dflt;
		}
		return Math.Clamp(result, lo, hi);
	}
}
