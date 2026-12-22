using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WebcamE2e
{
	private static int _fail;

	private static void R(string name, bool ok, string detail)
	{
		if (!ok)
		{
			_fail++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static int Run(string[] args)
	{
		try
		{
			return RunAsync(args).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Diy() + ex);
			return 1;
		}
	}

	private static async Task<int> RunAsync(string[] args)
	{
		CultureInfo inv = CultureInfo.InvariantCulture;
		int result;
		int seconds = ((args.Length > 1 && int.TryParse(args[1], out result)) ? Math.Clamp(result, 6, 60) : 12);
		string deviceName = ArgAfter(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRL()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Djp();
		bool keep = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrU());
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(75, 2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRl());
		handler.AppendFormatted(seconds);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRM());
		handler.AppendFormatted(deviceName);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRm());
		Console.WriteLine(handler.ToStringAndClear());
		Console.WriteLine();
		handler = new DefaultInterpolatedStringHandler(116, 1);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRN());
		handler.AppendFormatted(seconds);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRn());
		LogService.Info(handler.ToStringAndClear());
		string ff = new string[3]
		{
			Path.Combine(FfmpegProvisioner.PreferredDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc()),
			Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc()),
			Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJc())
		}.FirstOrDefault(File.Exists);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), ff != null, ff ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehl());
		if (ff == null)
		{
			return Finish(null, keep);
		}
		string enc = ((await FfmpegRunner.RunAsync(ff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRO(), 20000) == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd());
		IReadOnlyList<WebcamDevices.Device> source = WebcamDevices.ParseDeviceList(await WebcamCapture.RunCaptureAsync(ff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRo()));
		WebcamDevices.Device dev = source.FirstOrDefault((WebcamDevices.Device d) => string.Equals(d.Name, deviceName, StringComparison.OrdinalIgnoreCase));
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRP(), (object)dev != null, dev?.Name ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRp() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), source.Select((WebcamDevices.Device d) => d.Name))));
		if ((object)dev == null)
		{
			return Finish(null, keep);
		}
		WebcamDevices.Choice choice = WebcamDevices.Resolve(WebcamDevices.Choices(WebcamDevices.ParseOptions(await WebcamCapture.RunCaptureAsync(ff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRQ() + ((dev.Path.Length > 0) ? dev.Path : dev.Name).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uh());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRq(), (object)choice != null, choice?.Label ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		if ((object)choice == null)
		{
			return Finish(null, keep);
		}
		string root = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRR() + DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRr(), inv));
		Directory.CreateDirectory(root);
		RecorderService.SetOutputDir(root);
		RecorderService rec = new RecorderService();
		rec.ResumeRequested += delegate
		{
			rec.ResumeSegment();
		};
		string aCodec = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO();
		int? scaleH = 720;
		RecorderService.RecOptions opt = new RecorderService.RecOptions(30, 23, enc, SysAudio: false, Mic: false, SepTrack: false, aCodec, 128, null, scaleH, Intermediate: false, null, null, 0, 0, LightIntermediate: false, CaptureOnEncGpu: false, 0, LowImpact: false, RecorderService.CaptureBackend.Ddagrab, AllowWgcFallback: false, 0, 0L);
		Stopwatch sw = Stopwatch.StartNew();
		if (!rec.Start(ff, opt))
		{
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRS(), ok: false, rec.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			return Finish(root, keep);
		}
		string prefix = rec.NamePrefix;
		string camDir = Path.Combine(RecorderService.RecordDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF());
		Directory.CreateDirectory(camDir);
		string camPath = Path.Combine(camDir, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRs());
		using WebcamCapture cam = new WebcamCapture(preview: false, camPath, choice, dev.Name);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRT(), cam.Start(ff, dev, WebcamDevices.CaptureVideoArgs(enc)), choice.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egr() + enc);
		IFormatProvider formatProvider;
		while (sw.Elapsed.TotalSeconds < (double)seconds)
		{
			await Task.Delay(2000);
			formatProvider = inv;
			IFormatProvider provider = formatProvider;
			handler = new DefaultInterpolatedStringHandler(36, 6, formatProvider);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRt());
			handler.AppendFormatted(sw.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRU());
			handler.AppendFormatted(rec.ElapsedSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			handler.AppendFormatted(rec.State);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRu());
			handler.AppendFormatted(cam.Seconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSO());
			handler.AppendFormatted(cam.State);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendFormatted(cam.Fps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRV());
			Console.WriteLine(string.Create(provider, ref handler));
		}
		await Task.WhenAll(rec.StopAsync(), cam.StopAsync());
		string game = rec.LastFile;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRv(), game != null && File.Exists(game), (Path.GetFileName(game) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS() + (rec.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()));
		IReadOnlyList<(DateTime T0Utc, double Sec)> tl = rec.LastTimeline;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRW(), tl.Count >= 1 && tl[0].T0Utc != default(DateTime) && tl.Sum(((DateTime T0Utc, double Sec) tuple3) => tuple3.Sec) > (double)(seconds - 4), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), tl.Select(delegate((DateTime T0Utc, double Sec) tuple3)
		{
			IFormatProvider provider10 = inv;
			DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(7, 2, provider10);
			handler2.AppendFormatted(tuple3.Sec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRj());
			handler2.AppendFormatted(tuple3.T0Utc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHZ());
			return string.Create(provider10, ref handler2);
		})));
		long num = (File.Exists(camPath) ? new FileInfo(camPath).Length : 0);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRw();
		bool ok = num > 20000 && cam.T0Utc.HasValue;
		formatProvider = inv;
		IFormatProvider provider2 = formatProvider;
		handler = new DefaultInterpolatedStringHandler(20, 3, formatProvider);
		handler.AppendFormatted(num / 1024);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRX());
		handler.AppendFormatted(cam.T0Utc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHZ());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		handler.AppendFormatted(cam.Seconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		R(name, ok, string.Create(provider2, ref handler));
		if (game == null || !File.Exists(game) || tl.Count == 0 || !cam.T0Utc.HasValue || num <= 20000)
		{
			return Finish(root, keep);
		}
		double totalSeconds = (cam.T0Utc.Value - tl[0].T0Utc).TotalSeconds;
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRx();
		bool ok2 = totalSeconds > -2.0 && totalSeconds < 6.0;
		formatProvider = inv;
		IFormatProvider provider3 = formatProvider;
		handler = new DefaultInterpolatedStringHandler(31, 1, formatProvider);
		handler.AppendFormatted(totalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRY());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRy());
		R(name2, ok2, string.Create(provider3, ref handler));
		(int, int, double) tuple4 = await Probe(ff, game);
		int w = tuple4.Item1;
		int h = tuple4.Item2;
		double gameDur = tuple4.Item3;
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRZ();
		bool ok3 = w > 0 && h > 0 && gameDur > 0.0;
		formatProvider = inv;
		IFormatProvider provider4 = formatProvider;
		handler = new DefaultInterpolatedStringHandler(3, 3, formatProvider);
		handler.AppendFormatted(w);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
		handler.AppendFormatted(h);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		handler.AppendFormatted(gameDur, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		R(name3, ok3, string.Create(provider4, ref handler));
		if (w <= 0 || h <= 0 || gameDur <= 0.0)
		{
			return Finish(root, keep);
		}
		string timeline = WebcamDevices.TimelineFilter(tl.Select(((DateTime T0Utc, double Sec) tuple3) => new WebcamDevices.Segment(tuple3.T0Utc, tuple3.Sec)).ToList(), cam.T0Utc.Value);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRz(), timeline.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUh(), StringComparison.Ordinal), (timeline.Length > 80) ? (timeline.Substring(0, 80) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv()) : timeline);
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv()
		};
		string[] array2 = array;
		foreach (string shape in array2)
		{
			WebcamDevices.Layout layout = WebcamDevices.Layout.Default with
			{
				Shape = shape,
				Mirror = (shape == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKv())
			};
			(int X, int Y, int W, int H) box = WebcamDevices.BoxPixels(layout, w, h);
			string text = null;
			if (layout.Circle)
			{
				text = Path.Combine(camDir, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frA());
				WebcamDevices.WriteCircleMask(text, box.W);
			}
			string outPath = Path.Combine(camDir, prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLA());
			int num2 = (int)((double)(new FileInfo(game).Length * 8 / 1000) / gameDur);
			string videoArgs = HwEncoder.VideoCapped(enc, 23, Math.Max(1000, (int)((double)num2 * 1.15)), HwEncoder.Effort.Fast);
			string args2 = WebcamDevices.CompositeArgs(game, camPath, text, WebcamDevices.CompositeFilter(layout, w, h, timeline), videoArgs, hwDecode: true, outPath);
			Stopwatch t = Stopwatch.StartNew();
			int num3 = await FfmpegRunner.RunAsync(ff, args2, 180000);
			string name4 = shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fra();
			bool ok4 = num3 == 0 && File.Exists(outPath);
			formatProvider = inv;
			IFormatProvider provider5 = formatProvider;
			handler = new DefaultInterpolatedStringHandler(10, 2, formatProvider);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVV());
			handler.AppendFormatted(num3);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
			handler.AppendFormatted(t.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			R(name4, ok4, string.Create(provider5, ref handler));
			if (num3 != 0 || !File.Exists(outPath))
			{
				continue;
			}
			(int, int, double) obj = await Probe(ff, outPath);
			int item = obj.Item1;
			int item2 = obj.Item2;
			double item3 = obj.Item3;
			string name5 = shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frb();
			bool ok5 = item == w && item2 == h && Math.Abs(item3 - gameDur) < 0.5;
			formatProvider = inv;
			IFormatProvider provider6 = formatProvider;
			handler = new DefaultInterpolatedStringHandler(13, 4, formatProvider);
			handler.AppendFormatted(item);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(item2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendFormatted(item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frC());
			handler.AppendFormatted(gameDur, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
			R(name5, ok5, string.Create(provider6, ref handler));
			double mid = Math.Max(1.0, gameDur / 2.0);
			string fg = Path.Combine(root, shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frc());
			string fo = Path.Combine(root, shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frD());
			await Frame(ff, game, mid, fg);
			await Frame(ff, outPath, mid, fo);
			if (!File.Exists(fg) || !File.Exists(fo))
			{
				R(shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frd(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frE());
				continue;
			}
			using Bitmap a = new Bitmap(fg);
			using Bitmap b = new Bitmap(fo);
			Rectangle r = Rectangle.Inflate(new Rectangle(box.X, box.Y, box.W, box.H), -box.W * 15 / 100, -box.H * 15 / 100);
			Rectangle r2 = new Rectangle(w * 5 / 100, h * 10 / 100, w * 30 / 100, h * 30 / 100);
			double num4 = Diff(a, b, r);
			double num5 = Diff(a, b, r2);
			string name6 = shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fre();
			bool ok6 = num4 > 10.0;
			formatProvider = inv;
			IFormatProvider provider7 = formatProvider;
			handler = new DefaultInterpolatedStringHandler(17, 5, formatProvider);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frF());
			handler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
			handler.AppendFormatted(box.W);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			handler.AppendFormatted(box.H);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
			handler.AppendFormatted(box.X);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
			handler.AppendFormatted(box.Y);
			R(name6, ok6, string.Create(provider7, ref handler));
			string name7 = shape + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frf();
			bool ok7 = num5 < 5.0;
			formatProvider = inv;
			IFormatProvider provider8 = formatProvider;
			handler = new DefaultInterpolatedStringHandler(10, 1, formatProvider);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frF());
			handler.AppendFormatted(num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			R(name7, ok7, string.Create(provider8, ref handler));
			if (layout.Circle)
			{
				int num6 = Math.Max(4, box.W * 8 / 100);
				double num7 = Diff(a, b, new Rectangle(box.X + 2, box.Y + 2, num6, num6));
				string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frG();
				bool ok8 = num7 < 6.0;
				formatProvider = inv;
				IFormatProvider provider9 = formatProvider;
				handler = new DefaultInterpolatedStringHandler(28, 1, formatProvider);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frF());
				handler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frg());
				R(name8, ok8, string.Create(provider9, ref handler));
			}
		}
		return Finish(root, keep);
	}

	private static double Diff(Bitmap a, Bitmap b, Rectangle r)
	{
		r = Rectangle.Intersect(r, new Rectangle(0, 0, Math.Min(a.Width, b.Width), Math.Min(a.Height, b.Height)));
		long num = 0L;
		long num2 = 0L;
		for (int i = r.Top; i < r.Bottom; i += 2)
		{
			for (int j = r.Left; j < r.Right; j += 2)
			{
				Color pixel = a.GetPixel(j, i);
				Color pixel2 = b.GetPixel(j, i);
				num += Math.Abs(pixel.R - pixel2.R) + Math.Abs(pixel.G - pixel2.G) + Math.Abs(pixel.B - pixel2.B);
				num2 += 3;
			}
		}
		if (num2 != 0L)
		{
			return (double)num / (double)num2;
		}
		return 0.0;
	}

	private static async Task<(int W, int H, double Dur)> Probe(string ff, string file)
	{
		string input = await WebcamCapture.RunCaptureAsync(ff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		Match match = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRK());
		Match match2 = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRk());
		double item = (match.Success ? ((double)(int.Parse(match.Groups[1].Value, invariantCulture) * 3600 + int.Parse(match.Groups[2].Value, invariantCulture) * 60) + double.Parse(match.Groups[3].Value, invariantCulture)) : 0.0);
		return match2.Success ? (W: int.Parse(match2.Groups[1].Value, invariantCulture), H: int.Parse(match2.Groups[2].Value, invariantCulture), Dur: item) : (W: 0, H: 0, Dur: item);
	}

	private static Task<int> Frame(string ff, string file, double at, string png)
	{
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(57, 3, invariantCulture);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiZ());
		handler.AppendFormatted(at, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
		handler.AppendFormatted(file);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWo());
		handler.AppendFormatted(png);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return FfmpegRunner.RunAsync(ff, string.Create(invariantCulture, ref handler), 30000);
	}

	private static string? ArgAfter(string[] args, string flag)
	{
		int num = Array.IndexOf(args, flag);
		if (num < 0 || num + 1 >= args.Length)
		{
			return null;
		}
		return args[num + 1];
	}

	private static int Finish(string? root, bool keep)
	{
		RecorderService.SetOutputDir(null);
		if (root != null)
		{
			if (keep)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Diz() + root);
			}
			else
			{
				try
				{
					Directory.Delete(root, recursive: true);
				}
				catch (Exception ex)
				{
					Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJA() + ex.Message);
				}
			}
		}
		string value;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJa());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJB();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}
}
