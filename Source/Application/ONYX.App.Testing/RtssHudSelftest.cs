using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class RtssHudSelftest
{
	private static int _fails;

	private static readonly bool Stats = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjv()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk();

	private const double MeanMax = 2.2;

	private const double P99Max = 50.0;

	private const double BlurMax = 60.0;

	private const double ResizeMeanMax = 12.0;

	private const double ResizeBlurMax = 140.0;

	private const double ChartBarsMax = 1.2;

	private const double ChartLineMax = 4.0;

	private static void C(string name, string got, string want, string why = "")
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static string S(Point p)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(p.X);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(p.Y);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static int Run()
	{
		RtssTestHud.NoWinFormsSyncContext();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chC(), $"{RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chc())}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chd(), $"{RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chE())}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.che();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chF()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chf()));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chg(), $"{RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chH())}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chh(), (RtssInstall.ParseSharedFlagsBit0(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chI())?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chJ(), RtssInstall.TaskCommandFromXml(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chj()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chL(), RtssInstall.TaskCommandFromXml(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chl()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + (RtssInstall.TaskCommandFromXml(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chM()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chN(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), GameTrackerService.WithoutLaunchers(new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cho(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chp()
		}).OrderBy<string, string>((string x) => x, StringComparer.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chq());
		string tempPath = Path.GetTempPath();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chR());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
		string fakeRtss = Path.Combine(tempPath, defaultInterpolatedStringHandler.ToStringAndClear());
		try
		{
			Directory.CreateDirectory(Path.Combine(fakeRtss, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chr()));
			Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chs());
			Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cht());
			Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chu());
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chV();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.OwnStatsOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chP(), fakeRtss));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.OwnStatsOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chv(), fakeRtss));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.OwnStatsOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chW(), fakeRtss));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(RtssInstall.OwnStatsOn(null, fakeRtss));
			C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chX());
			Prof(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chu());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chx(), RtssInstall.OwnStatsOn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chY(), fakeRtss)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chy());
		}
		finally
		{
			try
			{
				Directory.Delete(fakeRtss, recursive: true);
			}
			catch
			{
			}
		}
		Size res = new Size(1920, 1080);
		Size panel = new Size(200, 150);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chZ(), S(RtssHudComposer.Place(0, custom: false, Point.Empty, Rectangle.Empty, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIA(), S(RtssHudComposer.Place(1, custom: false, Point.Empty, Rectangle.Empty, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIB(), S(RtssHudComposer.Place(2, custom: false, Point.Empty, Rectangle.Empty, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIC(), S(RtssHudComposer.Place(3, custom: false, Point.Empty, Rectangle.Empty, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cID(), S(RtssHudComposer.Place(0, custom: false, Point.Empty, Rectangle.Empty, res, panel, 3)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cId(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIe(), S(RtssHudComposer.Place(0, custom: false, Point.Empty, Rectangle.Empty, res, panel, 2, new Point(1, 1))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIG(), S(RtssHudComposer.Place(2, custom: false, Point.Empty, Rectangle.Empty, Size.Empty, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIg());
		Rectangle client = new Rectangle(100, 50, 1920, 1080);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIH(), S(RtssHudComposer.Place(1, custom: true, new Point(1060, 320), client, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cII());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIi(), S(RtssHudComposer.Place(1, custom: true, new Point(1060, 320), client, new Size(960, 540), panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIK(), S(RtssHudComposer.Place(0, custom: true, new Point(1060, 320), Rectangle.Empty, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIL(), S(RtssHudComposer.Place(1, custom: true, new Point(3000, 2000), client, res, panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIm(), S(RtssHudComposer.Place(0, custom: false, Point.Empty, Rectangle.Empty, new Size(150, 100), panel, 1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(string, int, bool, int, float, double)[] array = new(string, int, bool, int, float, double)[7]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIn(), 0, true, 1, 1f, 4.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIO(), 0, false, 2, 1f, 1.2),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIo(), 1, true, 1, 1f, 4.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIP(), 2, true, 1, 1f, 10.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIp(), 2, false, 1, 1.787f, 1.2),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIQ(), 2, true, 1, 1.787f, 4.0),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIq(), 1, true, 1, 1.787f, 4.0)
		};
		int[] array3;
		int[] array2;
		for (int i = 0; i < array.Length; i++)
		{
			(string, int, bool, int, float, double) tuple = array[i];
			string item = tuple.Item1;
			int item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			int item4 = tuple.Item4;
			float item5 = tuple.Item5;
			double item6 = tuple.Item6;
			array2 = new int[2] { 1, 2 };
			array3 = array2;
			foreach (int num in array3)
			{
				using OverlayWindow overlayWindow = RtssTestHud.Make(item2, item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), item3, clock: true, session: true, 18, 100, shadow: true, item5);
				RtssTestHud.Feed(overlayWindow, 0);
				using RtssCapture rtssCapture = new RtssCapture(num, overlayWindow.RtssShadowOn);
				using Bitmap bmp = overlayWindow.RenderRtss(rtssCapture);
				RtssTestHud.Feed(overlayWindow, 1);
				using RtssCapture rtssCapture2 = new RtssCapture(num, overlayWindow.RtssShadowOn);
				using Bitmap bitmap = overlayWindow.RenderRtss(rtssCapture2);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdK());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIR() + text, (RtssAtlas.HashOf(bmp) == RtssAtlas.HashOf(bitmap)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIr());
				string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIS() + text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIs());
				defaultInterpolatedStringHandler.AppendFormatted(rtssCapture.Glyphs.Count > 20);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIT());
				defaultInterpolatedStringHandler.AppendFormatted((!item3) ? (rtssCapture.Pieces.Count > 20) : (rtssCapture.Strips.Count > 0 && rtssCapture.Areas.Count > 0));
				C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				using RtssAtlas rtssAtlas = RtssAtlas.Build(bitmap, RtssAtlas.HashOf(bitmap), RtssAtlas.Needed(rtssCapture2, num), rtssCapture2.FontFor, num);
				string text2 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIU(), rtssAtlas, rtssCapture2, Point.Empty, Point.Empty, num, overlayWindow.RtssFgAlpha);
				using Bitmap bitmap3 = RtssEmulator.Render(rtssAtlas.Image, text2, num, Point.Empty, bitmap.Size);
				using Bitmap bitmap2 = overlayWindow.RenderForTest();
				(double mean, int p99, int max, double blurMax) tuple2 = Diff(bitmap2, bitmap3);
				double item7 = tuple2.mean;
				int item8 = tuple2.p99;
				int item9 = tuple2.max;
				double item10 = tuple2.blurMax;
				string environmentVariable = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIu());
				if (environmentVariable != null && environmentVariable.Length > 0)
				{
					Directory.CreateDirectory(environmentVariable);
					string text3 = text.Replace('/', '_');
					using (Bitmap bitmap4 = Flatten(bitmap2, bitmap2.Width, bitmap2.Height))
					{
						bitmap4.Save(Path.Combine(environmentVariable, text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIV()), ImageFormat.Png);
					}
					using (Bitmap bitmap5 = Flatten(bitmap3, bitmap3.Width, bitmap3.Height))
					{
						bitmap5.Save(Path.Combine(environmentVariable, text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIv()), ImageFormat.Png);
					}
					bitmap.Save(Path.Combine(environmentVariable, text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIW()), ImageFormat.Png);
					rtssAtlas.Image.Save(Path.Combine(environmentVariable, text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIw()), ImageFormat.Png);
					File.WriteAllText(Path.Combine(environmentVariable, text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIX()), text2);
				}
				if (Stats)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 9);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIx());
					defaultInterpolatedStringHandler.AppendFormatted(text);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIY());
					defaultInterpolatedStringHandler.AppendFormatted(item7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
					defaultInterpolatedStringHandler.AppendFormatted(item8);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIZ());
					defaultInterpolatedStringHandler.AppendFormatted(item9);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
					defaultInterpolatedStringHandler.AppendFormatted(item10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHz());
					defaultInterpolatedStringHandler.AppendFormatted(text2.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciA());
					defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Glyphs.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cia());
					defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Image.Width);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
					defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas.Image.Height);
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciB() + text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(item7 <= 2.2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted((double)item8 <= 50.0);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(item10 <= 60.0);
				string got = defaultInterpolatedStringHandler.ToStringAndClear();
				string want = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cib();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciC());
				defaultInterpolatedStringHandler.AppendFormatted(2.2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cic());
				defaultInterpolatedStringHandler.AppendFormatted(50.0);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciD());
				defaultInterpolatedStringHandler.AppendFormatted(60.0);
				C(name4, got, want, defaultInterpolatedStringHandler.ToStringAndClear());
				Rectangle rectangle = ChartBox(rtssCapture2, bitmap2.Size);
				if (!rectangle.IsEmpty)
				{
					using Bitmap a = bitmap2.Clone(rectangle, bitmap2.PixelFormat);
					using Bitmap b = bitmap3.Clone(rectangle, bitmap3.PixelFormat);
					var (num2, _, _, num3) = Diff(a, b);
					if (Stats)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cid());
						defaultInterpolatedStringHandler.AppendFormatted(text);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler.AppendFormatted(rectangle);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byu());
						defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
						defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciE() + text;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(num2 <= item6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(num3 <= 60.0);
					string got2 = defaultInterpolatedStringHandler.ToStringAndClear();
					string want2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciF());
					defaultInterpolatedStringHandler.AppendFormatted(item6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciD());
					defaultInterpolatedStringHandler.AppendFormatted(60.0);
					C(name5, got2, want2, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				List<string> list = new List<string>();
				if (!RtssOsdClient.IsAscii(text2, allowControl: false))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cif());
				}
				if (text2.Length >= 32767)
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciG());
				}
				if (!text2.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cig()))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZv());
				}
				if (Regex.IsMatch(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciH()))
				{
					list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cih());
				}
				foreach (var (_, rtssSprite2) in rtssAtlas.Glyphs)
				{
					if (rtssSprite2.W % num != 0 || rtssSprite2.H % num != 0)
					{
						list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciI());
						break;
					}
				}
				C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cii() + text, (list.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : string.Join(' ', list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciJ());
			}
		}
		array2 = new int[2] { 0, 2 };
		array3 = array2;
		foreach (int num4 in array3)
		{
			using OverlayWindow overlayWindow2 = RtssTestHud.Make(num4, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
			RtssTestHud.Feed(overlayWindow2, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKj());
			using RtssCapture sink = new RtssCapture(1, overlayWindow2.RtssShadowOn);
			using Bitmap bmp2 = overlayWindow2.RenderRtss(sink);
			RtssTestHud.Feed(overlayWindow2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKj());
			using RtssCapture sink2 = new RtssCapture(1, overlayWindow2.RtssShadowOn);
			using Bitmap bmp3 = overlayWindow2.RenderRtss(sink2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cij());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			C(defaultInterpolatedStringHandler.ToStringAndClear(), (RtssAtlas.HashOf(bmp2) == RtssAtlas.HashOf(bmp3)).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciK());
		}
		(string, bool, Action<RtssCapture>)[] array4 = new(string, bool, Action<RtssCapture>)[7]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cik(), true, delegate(RtssCapture c)
			{
				c.Glyphs.Clear();
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciL(), true, delegate(RtssCapture c)
			{
				c.Glyphs.RemoveAt(c.Glyphs.FindIndex(((RtssGlyph G, Color C, int X, int Y) g) => g.G.Ch == '7'));
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cil(), true, delegate(RtssCapture c)
			{
				for (int num40 = 0; num40 < c.Glyphs.Count; num40++)
				{
					List<(RtssGlyph G, Color C, int X, int Y)> glyphs2 = c.Glyphs;
					int index2 = num40;
					(RtssGlyph, Color, int, int) value10 = c.Glyphs[num40];
					value10.Item1 = c.Glyphs[num40].G with
					{
						Py = c.Glyphs[num40].G.Py + 64
					};
					glyphs2[index2] = value10;
				}
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciM(), true, delegate(RtssCapture c)
			{
				for (int num39 = 0; num39 < c.Glyphs.Count; num39++)
				{
					List<(RtssGlyph G, Color C, int X, int Y)> glyphs = c.Glyphs;
					int index = num39;
					(RtssGlyph, Color, int, int) value9 = c.Glyphs[num39];
					value9.Item1 = c.Glyphs[num39].G with
					{
						Px = c.Glyphs[num39].G.Px + 1
					};
					glyphs[index] = value9;
				}
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cim(), true, delegate(RtssCapture c)
			{
				c.Strips.Clear();
				c.Dots.Clear();
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciN(), true, delegate(RtssCapture c)
			{
				c.Pieces.RemoveAt(c.Pieces.FindIndex(((RtssPiece K, Color C, int X, int Y, int W, int H, int SX, int SY, int SW, int SH) p) => p.K.Kind == 2 && !p.K.Vert && p.C.A == byte.MaxValue));
			}),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cin(), false, delegate(RtssCapture c)
			{
				int x2 = c.Pieces.First(((RtssPiece K, Color C, int X, int Y, int W, int H, int SX, int SY, int SW, int SH) q) => q.K.Vert && q.C.A == byte.MaxValue).X;
				c.Pieces.RemoveAll(((RtssPiece K, Color C, int X, int Y, int W, int H, int SX, int SY, int SW, int SH) p) => p.K.Vert && p.X == x2);
			})
		};
		for (int k = 0; k < array4.Length; k++)
		{
			var (text4, graphLine, action) = array4[k];
			using OverlayWindow overlayWindow3 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine);
			RtssTestHud.Feed(overlayWindow3, 1);
			using RtssCapture rtssCapture3 = new RtssCapture(1, overlayWindow3.RtssShadowOn);
			using Bitmap bitmap6 = overlayWindow3.RenderRtss(rtssCapture3);
			action(rtssCapture3);
			using RtssAtlas rtssAtlas2 = RtssAtlas.Build(bitmap6, RtssAtlas.HashOf(bitmap6), RtssAtlas.Needed(rtssCapture3, 1), rtssCapture3.FontFor, 1);
			string text5 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas2, rtssCapture3, Point.Empty, Point.Empty, 1, overlayWindow3.RtssFgAlpha);
			using Bitmap b2 = RtssEmulator.Render(rtssAtlas2.Image, text5, 1, Point.Empty, bitmap6.Size);
			using Bitmap a2 = overlayWindow3.RenderForTest();
			var (num5, num6, _, num7) = Diff(a2, b2);
			if (Stats)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciO());
				defaultInterpolatedStringHandler.AppendFormatted(text4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIY());
				defaultInterpolatedStringHandler.AppendFormatted(num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
				defaultInterpolatedStringHandler.AppendFormatted(num6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
				defaultInterpolatedStringHandler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cio() + text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciP(), $"{num5 > 2.2 || (double)num6 > 50.0 || num7 > 60.0}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		(int, bool, float)[] array5;
		if (Stats)
		{
			array5 = new(int, bool, float)[4]
			{
				(0, true, 1f),
				(0, false, 1.787f),
				(2, true, 1.787f),
				(0, true, 3f)
			};
			for (int l = 0; l < array5.Length; l++)
			{
				var (num8, flag, num9) = array5[l];
				using OverlayWindow overlayWindow4 = RtssTestHud.Make(num8, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), flag, clock: true, session: true, 18, 100, shadow: true, num9);
				RtssTestHud.Feed(overlayWindow4, 0);
				Stopwatch stopwatch = Stopwatch.StartNew();
				RtssAtlas rtssAtlas3;
				using (RtssCapture rtssCapture4 = new RtssCapture(2, overlayWindow4.RtssShadowOn))
				{
					using Bitmap bitmap7 = overlayWindow4.RenderRtss(rtssCapture4);
					rtssAtlas3 = RtssAtlas.Build(bitmap7, RtssAtlas.HashOf(bitmap7), RtssAtlas.Needed(rtssCapture4, 2), rtssCapture4.FontFor, 2);
				}
				double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
				using MemoryStream memoryStream = new MemoryStream();
				rtssAtlas3.Image.Save(memoryStream, ImageFormat.Png);
				List<double> list2 = new List<double>();
				for (int m = 0; m < 20; m++)
				{
					RtssTestHud.Feed(overlayWindow4, m % 2);
					stopwatch.Restart();
					using RtssCapture rtssCapture5 = new RtssCapture(2, overlayWindow4.RtssShadowOn);
					using Bitmap bmp4 = overlayWindow4.RenderRtss(rtssCapture5);
					string text6 = RtssAtlas.HashOf(bmp4);
					bool num10 = RtssAtlas.Needed(rtssCapture5, 2).CoveredBy(rtssAtlas3);
					RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas3, rtssCapture5, Point.Empty, Point.Empty, 2, overlayWindow4.RtssFgAlpha);
					list2.Add(stopwatch.Elapsed.TotalMilliseconds);
					if (!num10 || text6 != rtssAtlas3.StaticHash)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cip());
						defaultInterpolatedStringHandler.AppendFormatted(m);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciQ());
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				list2.Sort();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 9);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciq());
				defaultInterpolatedStringHandler.AppendFormatted(num8 + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkM());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cir());
				defaultInterpolatedStringHandler.AppendFormatted(num9);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciS());
				defaultInterpolatedStringHandler.AppendFormatted(totalMilliseconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cis());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Image.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Image.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciT());
				defaultInterpolatedStringHandler.AppendFormatted(memoryStream.Length / 1024);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cit());
				defaultInterpolatedStringHandler.AppendFormatted(list2[10], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciU());
				defaultInterpolatedStringHandler.AppendFormatted(list2[list2.Count - 1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				foreach (IGrouping<(string, int, int, bool), KeyValuePair<RtssGlyph, RtssSprite>> item23 in (from g in rtssAtlas3.Glyphs.GroupBy(delegate(KeyValuePair<RtssGlyph, RtssSprite> kv)
					{
						KeyValuePair<RtssGlyph, RtssSprite> keyValuePair2 = kv;
						string family = keyValuePair2.Key.Family;
						keyValuePair2 = kv;
						int style = keyValuePair2.Key.Style;
						keyValuePair2 = kv;
						int item22 = keyValuePair2.Key.EmQ / 64;
						keyValuePair2 = kv;
						return (Family: family, Style: style, item22, Gdi: keyValuePair2.Key.Gdi);
					})
					orderby g.Sum((KeyValuePair<RtssGlyph, RtssSprite> kv) => kv.Value.W * kv.Value.H) descending
					select g).Take(6))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciu());
					defaultInterpolatedStringHandler.AppendFormatted(item23.Key);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciV());
					defaultInterpolatedStringHandler.AppendFormatted(item23.Count());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.civ());
					defaultInterpolatedStringHandler.AppendFormatted(item23.Sum((KeyValuePair<RtssGlyph, RtssSprite> kv) => kv.Value.W * kv.Value.H) / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciW());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciw());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Pieces.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.civ());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Pieces.Values.Sum((RtssSprite v) => v.W * v.H) / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciX());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Strips.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cix());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Dots.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.civ());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Dots.Values.Sum((RtssSprite v) => v.W * v.H) / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciY());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas3.Panel.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciy());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				rtssAtlas3.Dispose();
			}
			(int, float)[] array6 = new(int, float)[3]
			{
				(0, 1.787f),
				(2, 1.787f),
				(0, 3f)
			};
			for (int n = 0; n < array6.Length; n++)
			{
				var (num11, num12) = array6[n];
				using OverlayWindow overlayWindow5 = RtssTestHud.Make(num11, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, num12);
				RtssTestHud.Feed(overlayWindow5, 1);
				overlayWindow5.SetTestInteractive(on: true);
				overlayWindow5.EditActive = true;
				overlayWindow5.SetTestHover(on: true);
				overlayWindow5.TestPulseMs = 0L;
				using RtssCapture rtssCapture6 = new RtssCapture(2, overlayWindow5.RtssShadowOn);
				using Bitmap bitmap8 = overlayWindow5.RenderRtss(rtssCapture6);
				using RtssAtlas rtssAtlas4 = RtssAtlas.Build(bitmap8, RtssAtlas.HashOf(bitmap8), RtssAtlas.Needed(rtssCapture6, 2), rtssCapture6.FontFor, 2, rtssCapture6.DecoFor);
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				List<double> list3 = new List<double>();
				List<double> list4 = new List<double>();
				for (int num13 = 0; num13 < 20; num13++)
				{
					overlayWindow5.TestPulseMs = num13 * 45;
					stopwatch2.Restart();
					using RtssCapture rtssCapture7 = new RtssCapture(2, overlayWindow5.RtssShadowOn);
					using Bitmap bmp5 = overlayWindow5.RenderRtss(rtssCapture7);
					bool num14 = RtssAtlas.Needed(rtssCapture7, 2).CoveredBy(rtssAtlas4) && RtssAtlas.HashOf(bmp5) == rtssAtlas4.StaticHash;
					RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas4, rtssCapture7, Point.Empty, Point.Empty, 2, overlayWindow5.RtssFgAlpha);
					list3.Add(stopwatch2.Elapsed.TotalMilliseconds);
					if (!num14)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciZ());
						defaultInterpolatedStringHandler.AppendFormatted(num13);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciQ());
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					}
					stopwatch2.Restart();
					RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas4, rtssCapture7, new Point(2 * num13, 2 * num13), Point.Empty, 2, overlayWindow5.RtssFgAlpha);
					list4.Add(stopwatch2.Elapsed.TotalMilliseconds);
				}
				list3.Sort();
				list4.Sort();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciz());
				defaultInterpolatedStringHandler.AppendFormatted(num11 + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cir());
				defaultInterpolatedStringHandler.AppendFormatted(num12);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJA());
				defaultInterpolatedStringHandler.AppendFormatted(list3[10], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciU());
				defaultInterpolatedStringHandler.AppendFormatted(list3[list3.Count - 1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJa());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJB());
				defaultInterpolatedStringHandler.AppendFormatted(list4[10], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciU());
				defaultInterpolatedStringHandler.AppendFormatted(list4[list4.Count - 1], _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJb());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas4.Image.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas4.Image.Height);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		array5 = new(int, bool, float)[4]
		{
			(0, false, 2f),
			(1, true, 2f),
			(2, true, 2f),
			(0, true, 4f)
		};
		for (int num15 = 0; num15 < array5.Length; num15++)
		{
			var (num16, graphLine2, num17) = array5[num15];
			using OverlayWindow overlayWindow6 = RtssTestHud.Make(num16, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine2, clock: true, session: true, 18, 100, shadow: true, num17);
			RtssTestHud.FeedVarying(overlayWindow6, 0.0);
			using RtssCapture rtssCapture8 = new RtssCapture(2, overlayWindow6.RtssShadowOn);
			using Bitmap bitmap9 = overlayWindow6.RenderRtss(rtssCapture8);
			string text7 = RtssAtlas.HashOf(bitmap9);
			using RtssAtlas rtssAtlas5 = RtssAtlas.Build(bitmap9, text7, RtssAtlas.Needed(rtssCapture8, 2), rtssCapture8.FontFor, 2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJC());
			defaultInterpolatedStringHandler.AppendFormatted(num16 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wz());
			defaultInterpolatedStringHandler.AppendFormatted(num17);
			string text8 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (Stats)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJc());
				defaultInterpolatedStringHandler.AppendFormatted(text8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJD());
				defaultInterpolatedStringHandler.AppendFormatted(bitmap9.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(bitmap9.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJd());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas5.Image.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas5.Image.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas5.Panel.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciy());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJE() + text8;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas5.Image.Width <= 2048);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas5.Image.Height <= 2048);
			string got3 = defaultInterpolatedStringHandler.ToStringAndClear();
			string want3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJe());
			defaultInterpolatedStringHandler.AppendFormatted(2048);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJF());
			C(name6, got3, want3, defaultInterpolatedStringHandler.ToStringAndClear());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJf() + text8, RtssAtlas.Needed(rtssCapture8, 2).CoveredBy(rtssAtlas5).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJG());
			int num18 = 0;
			int num19 = 1;
			while (num17 < 2.5f && num19 <= 24)
			{
				RtssTestHud.FeedVarying(overlayWindow6, (double)num19 * 0.5);
				using (RtssCapture rtssCapture9 = new RtssCapture(2, overlayWindow6.RtssShadowOn))
				{
					using Bitmap bmp6 = overlayWindow6.RenderRtss(rtssCapture9);
					if (RtssAtlas.HashOf(bmp6) != text7 || !RtssAtlas.Needed(rtssCapture9, 2).CoveredBy(rtssAtlas5))
					{
						num18++;
					}
				}
				num19++;
			}
			if (num17 < 2.5f)
			{
				C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJg() + text8, $"{num18}", _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJH());
			}
		}
		using (OverlayWindow overlayWindow7 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()))
		{
			RtssTestHud.Feed(overlayWindow7, 0);
			using RtssCapture rtssCapture10 = new RtssCapture(1, overlayWindow7.RtssShadowOn);
			using (overlayWindow7.RenderRtss(rtssCapture10))
			{
				RtssNeeds rtssNeeds = RtssAtlas.Needed(rtssCapture10, 1);
				using OverlayWindow overlayWindow8 = RtssTestHud.Make(2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
				RtssTestHud.Feed(overlayWindow8, 0);
				using RtssCapture rtssCapture11 = new RtssCapture(1, overlayWindow8.RtssShadowOn);
				using Bitmap bitmap10 = overlayWindow8.RenderRtss(rtssCapture11);
				foreach (RtssGlyph glyph in rtssNeeds.Glyphs)
				{
					rtssNeeds.Glyphs.Add(glyph);
				}
				string got4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJh();
				try
				{
					using (RtssAtlas.Build(bitmap10, RtssAtlas.HashOf(bitmap10), rtssNeeds, rtssCapture11.FontFor, 1))
					{
					}
				}
				catch (Exception ex)
				{
					got4 = ex.GetType().Name;
				}
				C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJI(), got4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJi());
			}
		}
		using (OverlayWindow overlayWindow9 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()))
		{
			RtssTestHud.Feed(overlayWindow9, 0);
			overlayWindow9.SetTestInteractive(on: true);
			using RtssCapture sink3 = new RtssCapture(1, overlayWindow9.RtssShadowOn);
			using Bitmap bmp7 = overlayWindow9.RenderRtss(sink3);
			string text9 = RtssAtlas.HashOf(bmp7);
			overlayWindow9.EditActive = true;
			using RtssCapture sink4 = new RtssCapture(1, overlayWindow9.RtssShadowOn);
			using Bitmap bmp8 = overlayWindow9.RenderRtss(sink4);
			Thread.Sleep(130);
			using RtssCapture sink5 = new RtssCapture(1, overlayWindow9.RtssShadowOn);
			using Bitmap bmp9 = overlayWindow9.RenderRtss(sink5);
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJJ();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(RtssAtlas.HashOf(bmp8) == text9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(RtssAtlas.HashOf(bmp9) == text9);
			C(name7, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJj());
			using Bitmap bmp10 = overlayWindow9.RenderForTest();
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJK(), (RtssAtlas.HashOf(bmp10) != text9).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJk());
		}
		(int, float, int, bool)[] array7 = new(int, float, int, bool)[5]
		{
			(0, 1f, 1, false),
			(0, 1f, 2, true),
			(1, 1f, 1, true),
			(2, 1.787f, 2, false),
			(2, 1.787f, 2, true)
		};
		for (int num20 = 0; num20 < array7.Length; num20++)
		{
			var (num21, uiScale, num22, flag2) = array7[num20];
			using OverlayWindow overlayWindow10 = RtssTestHud.Make(num21, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, uiScale);
			RtssTestHud.Feed(overlayWindow10, 1);
			overlayWindow10.SetTestInteractive(on: true);
			overlayWindow10.EditActive = true;
			overlayWindow10.SetTestHover(flag2);
			overlayWindow10.TestPulseMs = 700L;
			using RtssCapture rtssCapture12 = new RtssCapture(num22, overlayWindow10.RtssShadowOn);
			using Bitmap bitmap12 = overlayWindow10.RenderRtss(rtssCapture12);
			using RtssAtlas rtssAtlas7 = RtssAtlas.Build(bitmap12, RtssAtlas.HashOf(bitmap12), RtssAtlas.Needed(rtssCapture12, num22), rtssCapture12.FontFor, num22, rtssCapture12.DecoFor);
			string text10 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas7, rtssCapture12, Point.Empty, Point.Empty, num22, overlayWindow10.RtssFgAlpha);
			using Bitmap b3 = RtssEmulator.Render(rtssAtlas7.Image, text10, num22, Point.Empty, bitmap12.Size);
			using Bitmap a3 = overlayWindow10.RenderForTest();
			(double mean, int p99, int max, double blurMax) tuple10 = Diff(a3, b3);
			double item11 = tuple10.mean;
			int item12 = tuple10.p99;
			double item13 = tuple10.blurMax;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJC());
			defaultInterpolatedStringHandler.AppendFormatted(num21 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendFormatted(uiScale.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJL());
			defaultInterpolatedStringHandler.AppendFormatted(num22);
			defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJl() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text11 = defaultInterpolatedStringHandler.ToStringAndClear();
			if (Stats)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJM());
				defaultInterpolatedStringHandler.AppendFormatted(text11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIY());
				defaultInterpolatedStringHandler.AppendFormatted(item11, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
				defaultInterpolatedStringHandler.AppendFormatted(item12);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
				defaultInterpolatedStringHandler.AppendFormatted(item13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKV());
				defaultInterpolatedStringHandler.AppendFormatted(rtssCapture12.Top.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJm());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas7.Decos.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cia());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas7.Image.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(rtssAtlas7.Image.Height);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJN() + text11;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(rtssCapture12.Top.Count > 0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(item11 <= 2.2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted((double)item12 <= 50.0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(item13 <= 60.0);
			C(name8, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJO());
			List<IGrouping<int, (string K, Color C, int X, int Y, int W, int H)>> source = rtssCapture12.Top.Where(delegate((string K, Color C, int X, int Y, int W, int H) t)
			{
				(string, Color, int, int, int, int) tuple21 = t;
				if (tuple21.Item2.A > 0)
				{
					tuple21 = t;
					return tuple21.Item2.ToArgb() != Color.White.ToArgb();
				}
				return false;
			}).GroupBy(delegate((string K, Color C, int X, int Y, int W, int H) t)
			{
				(string, Color, int, int, int, int) tuple20 = t;
				return tuple20.Item2.ToArgb();
			}).ToList();
			bool value = source.All(delegate(IGrouping<int, (string K, Color C, int X, int Y, int W, int H)> fr)
			{
				List<Rectangle> list9 = fr.Select(((string K, Color C, int X, int Y, int W, int H) t) => new Rectangle(t.X, t.Y, t.W, t.H)).ToList();
				for (int num37 = 0; num37 < list9.Count; num37++)
				{
					for (int num38 = num37 + 1; num38 < list9.Count; num38++)
					{
						if (list9[num37].IntersectsWith(list9[num38]))
						{
							return false;
						}
					}
				}
				return true;
			});
			long canvas = (long)RtssShapes.CeilZ(bitmap12.Width, num22) * (long)RtssShapes.CeilZ(bitmap12.Height, num22);
			List<IGrouping<int, (string, Color, int, int, int, int)>> list5 = source.Where((IGrouping<int, (string K, Color C, int X, int Y, int W, int H)> fr) => fr.Any(((string K, Color C, int X, int Y, int W, int H) t) => t.K == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN())).ToList();
			bool value2 = list5.All((IGrouping<int, (string K, Color C, int X, int Y, int W, int H)> fr) => fr.Sum(((string K, Color C, int X, int Y, int W, int H) t) => (long)t.W * (long)t.H) == canvas);
			string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJo() + text11;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(list5.Count == ((!flag2) ? 1 : 2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			C(name9, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJP());
		}
		using (OverlayWindow overlayWindow11 = RtssTestHud.Make(2, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, 1.787f))
		{
			RtssTestHud.Feed(overlayWindow11, 1);
			overlayWindow11.SetTestInteractive(on: true);
			overlayWindow11.EditActive = true;
			overlayWindow11.TestPulseMs = 0L;
			using RtssCapture rtssCapture13 = new RtssCapture(2, overlayWindow11.RtssShadowOn);
			using Bitmap bitmap13 = overlayWindow11.RenderRtss(rtssCapture13);
			using RtssAtlas a4 = RtssAtlas.Build(bitmap13, RtssAtlas.HashOf(bitmap13), RtssAtlas.Needed(rtssCapture13, 2), rtssCapture13.FontFor, 2, rtssCapture13.DecoFor);
			overlayWindow11.TestPulseMs = 500L;
			using RtssCapture rtssCapture14 = new RtssCapture(2, overlayWindow11.RtssShadowOn);
			using Bitmap bmp11 = overlayWindow11.RenderRtss(rtssCapture14);
			string text12 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), a4, rtssCapture13, Point.Empty, Point.Empty, 2, overlayWindow11.RtssFgAlpha);
			string text13 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), a4, rtssCapture14, Point.Empty, Point.Empty, 2, overlayWindow11.RtssFgAlpha);
			string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJp();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(RtssAtlas.HashOf(bitmap13) == RtssAtlas.HashOf(bmp11));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(RtssAtlas.Needed(rtssCapture14, 2).CoveredBy(a4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(text12 != text13);
			C(name10, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cib(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJQ());
		}
		using (OverlayWindow overlayWindow12 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()))
		{
			RtssTestHud.Feed(overlayWindow12, 1);
			overlayWindow12.SetTestInteractive(on: true);
			overlayWindow12.EditActive = true;
			overlayWindow12.TestPulseMs = 700L;
			using RtssCapture rtssCapture15 = new RtssCapture(1, overlayWindow12.RtssShadowOn);
			using Bitmap bitmap14 = overlayWindow12.RenderRtss(rtssCapture15);
			int num23 = rtssCapture15.Top.RemoveAll(((string K, Color C, int X, int Y, int W, int H) t) => t.K != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN() && t.C.R == 124 && t.C.G == 92 && t.C.B == byte.MaxValue);
			using RtssAtlas rtssAtlas8 = RtssAtlas.Build(bitmap14, RtssAtlas.HashOf(bitmap14), RtssAtlas.Needed(rtssCapture15, 1), rtssCapture15.FontFor, 1, rtssCapture15.DecoFor);
			string text14 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas8, rtssCapture15, Point.Empty, Point.Empty, 1, overlayWindow12.RtssFgAlpha);
			using Bitmap b4 = RtssEmulator.Render(rtssAtlas8.Image, text14, 1, Point.Empty, bitmap14.Size);
			using Bitmap a5 = overlayWindow12.RenderForTest();
			var (num24, num25, _, num26) = Diff(a5, b4);
			if (Stats)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJq());
				defaultInterpolatedStringHandler.AppendFormatted(num24, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
				defaultInterpolatedStringHandler.AppendFormatted(num25);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
				defaultInterpolatedStringHandler.AppendFormatted(num26, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJR());
				defaultInterpolatedStringHandler.AppendFormatted(num23);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJr();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num23 > 0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num24 > 2.2 || (double)num25 > 50.0 || num26 > 60.0);
			C(name11, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		using (OverlayWindow overlayWindow13 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU()))
		{
			overlayWindow13.Location = new Point(700, 300);
			AgentSettings s = new AgentSettings
			{
				OverlayRtss = true,
				OverlayCorner = 0,
				OverlayCustomMode = false
			};
			string[] exes = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() };
			RtssHudBridge.Input input = OverlayService.RtssInputFor(s, show: true, (IReadOnlyCollection<string>)(object)exes, overlayWindow13);
			overlayWindow13.SetTestInSizeMove(on: true);
			RtssHudBridge.Input input2 = OverlayService.RtssInputFor(s, show: true, (IReadOnlyCollection<string>)(object)exes, overlayWindow13);
			overlayWindow13.SetTestInSizeMove(on: false);
			string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJs();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 4);
			defaultInterpolatedStringHandler.AppendFormatted(input.Custom);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(input2.Custom);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(input2.CustomAt.X);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler.AppendFormatted(input2.CustomAt.Y);
			C(name12, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJt());
			OverlayService.ApplyHudDrag(s, overlayWindow13.Left, overlayWindow13.Top, null);
			RtssHudBridge.Input input3 = OverlayService.RtssInputFor(s, show: true, (IReadOnlyCollection<string>)(object)exes, overlayWindow13);
			string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJU();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(input3.Custom);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(input3.CustomAt.X);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler.AppendFormatted(input3.CustomAt.Y);
			C(name13, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJV());
		}
		OverlayWindow w = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
		try
		{
			w.Location = new Point(640, 280);
			AgentSettings s2 = new AgentSettings
			{
				OverlayRtss = true,
				OverlayCorner = 0,
				OverlayCustomMode = true,
				OverlayCustomSet = true,
				OverlayCustomX = 100,
				OverlayCustomY = 100
			};
			string[] exes2 = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJS() };
			string value3 = Full();
			w.SetTestResizing(on: true);
			RtssHudBridge.Input input4 = OverlayService.RtssInputFor(s2, show: true, (IReadOnlyCollection<string>)(object)exes2, w);
			string value4 = Full();
			w.SetTestResizing(on: false);
			w.SetTestInSizeMove(on: true);
			string value5 = Full();
			w.SetTestInSizeMove(on: false);
			string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJv();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(input4.Custom);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
			defaultInterpolatedStringHandler.AppendFormatted(input4.CustomAt.X);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler.AppendFormatted(input4.CustomAt.Y);
			C(name14, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJw());
			string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJX();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJx());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJY());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJy());
			defaultInterpolatedStringHandler.AppendFormatted(value5);
			C(name15, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJz());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjA(), OverlayService.RtssFullTickNow(null, pulse: true).ToString(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			if (w != null)
			{
				((IDisposable)w).Dispose();
			}
		}
		(int, bool, string, double)[] array8 = new(int, bool, string, double)[3]
		{
			(0, true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cja(), 8.5),
			(1, false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjB(), 8.5),
			(2, true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjb(), 14.0)
		};
		for (int num27 = 0; num27 < array8.Length; num27++)
		{
			(int, bool, string, double) tuple12 = array8[num27];
			int item14 = tuple12.Item1;
			bool item15 = tuple12.Item2;
			string item16 = tuple12.Item3;
			double item17 = tuple12.Item4;
			OverlayWindow w2 = RtssTestHud.Make(item14, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), item15);
			RtssCapture cap;
			RtssAtlas atlas;
			Bitmap direct;
			Rectangle chart;
			try
			{
				RtssTestHud.Feed(w2, 0);
				w2.SetTestInteractive(on: true);
				w2.EditActive = true;
				w2.TestPulseMs = 700L;
				cap = new RtssCapture(2, w2.RtssShadowOn);
				try
				{
					using Bitmap bitmap15 = w2.RenderRtss(cap);
					atlas = RtssAtlas.Build(bitmap15, RtssAtlas.HashOf(bitmap15), RtssAtlas.Needed(cap, 2), cap.FontFor, 2, cap.DecoFor);
					try
					{
						w2.SetTestResizing(on: true);
						w2.ResizeStep(1.5f, 3, OverlayWindow.ResizeAnchor(3, w2.Width, w2.Height));
						w2.SetTestResizing(on: false);
						direct = w2.RenderForTest();
						try
						{
							Rectangle rectangle2 = ChartBox(cap, bitmap15.Size);
							chart = Rectangle.Intersect(new Rectangle(Point.Empty, direct.Size), Rectangle.FromLTRB((int)Math.Floor((double)rectangle2.Left * 1.5), (int)Math.Floor((double)rectangle2.Top * 1.5), (int)Math.Ceiling((double)rectangle2.Right * 1.5), (int)Math.Ceiling((double)rectangle2.Bottom * 1.5)));
							(double, int, double, double) tuple13 = Vs(1.5f);
							(double, int, double, double) tuple14 = Vs(1f);
							if (Stats)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 10);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjC());
								defaultInterpolatedStringHandler.AppendFormatted(item16);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIY());
								defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
								defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
								defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjc());
								defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
								defaultInterpolatedStringHandler.AppendFormatted(chart);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjD());
								defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
								defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
								defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjc());
								defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
								Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjd() + item16;
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 5);
							defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item1 <= 12.0);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item3 <= 140.0);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(tuple13.Item4 <= item17);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjE());
							defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item1 > 12.0 || tuple14.Item3 > 140.0);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
							defaultInterpolatedStringHandler.AppendFormatted(tuple14.Item4 > item17);
							string got5 = defaultInterpolatedStringHandler.ToStringAndClear();
							string want4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cje();
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjF());
							defaultInterpolatedStringHandler.AppendFormatted(12.0);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciD());
							defaultInterpolatedStringHandler.AppendFormatted(140.0);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjf());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjG());
							defaultInterpolatedStringHandler.AppendFormatted(item17);
							C(name16, got5, want4, defaultInterpolatedStringHandler.ToStringAndClear());
						}
						finally
						{
							if (direct != null)
							{
								((IDisposable)direct).Dispose();
							}
						}
					}
					finally
					{
						if (atlas != null)
						{
							((IDisposable)atlas).Dispose();
						}
					}
				}
				finally
				{
					if (cap != null)
					{
						((IDisposable)cap).Dispose();
					}
				}
			}
			finally
			{
				if (w2 != null)
				{
					((IDisposable)w2).Dispose();
				}
			}
			(double mean, int p99, double bmax, double chart) Vs(float stretch)
			{
				string text18 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), atlas, cap, Point.Empty, Point.Empty, 2, w2.RtssFgAlpha, stretch);
				using Bitmap bitmap23 = RtssEmulator.Render(atlas.Image, text18, 2, Point.Empty, direct.Size);
				var (item18, item19, _, item20) = Diff(direct, bitmap23);
				using Bitmap a6 = direct.Clone(chart, direct.PixelFormat);
				using Bitmap b5 = bitmap23.Clone(chart, bitmap23.PixelFormat);
				double item21 = Diff(a6, b5).mean;
				return (mean: item18, p99: item19, bmax: item20, chart: item21);
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjg(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), new long[10] { 0L, 2999L, 3000L, 3999L, 4000L, 5000L, 6000L, 7000L, 7999L, 8000L }.Select(delegate(long t)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(t);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler3.AppendFormatted(At(t));
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		})), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjI(), At(60000L, busy: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cji());
		string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjJ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(OverlayService.HudInteractive(editMode: false, tabPreview: true, customMode: true));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(OverlayService.HudInteractive(editMode: true, tabPreview: false, customMode: false));
		C(name17, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjj());
		OverlayWindow w3 = RtssTestHud.Make(0, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU(), graphLine: true, clock: true, session: true, 18, 100, shadow: true, 1f, custom: true);
		try
		{
			RtssTestHud.Feed(w3, 0);
			w3.SetTestInteractive(on: true);
			w3.SetTestHover(on: true);
			int value6 = TopCount();
			w3.EditActive = true;
			w3.TestPulseMs = 700L;
			int num28 = TopCount();
			string name18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjK();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(value6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num28 > 0);
			C(name18, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjL());
		}
		finally
		{
			if (w3 != null)
			{
				((IDisposable)w3).Dispose();
			}
		}
		(int, string)[] array9 = new(int, string)[2]
		{
			(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CiZ()),
			(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJl())
		};
		for (int num29 = 0; num29 < array9.Length; num29++)
		{
			var (layout, text15) = array9[num29];
			using OverlayWindow overlayWindow14 = RtssTestHud.Make(layout, 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU());
			RtssTestHud.Feed(overlayWindow14, 0);
			overlayWindow14.SetTestInteractive(on: true);
			overlayWindow14.EditActive = true;
			overlayWindow14.TestPulseMs = 700L;
			using RtssCapture rtssCapture16 = new RtssCapture(2, overlayWindow14.RtssShadowOn);
			using Bitmap bitmap16 = overlayWindow14.RenderRtss(rtssCapture16);
			using RtssAtlas rtssAtlas9 = RtssAtlas.Build(bitmap16, RtssAtlas.HashOf(bitmap16), RtssAtlas.Needed(rtssCapture16, 2), rtssCapture16.FontFor, 2, rtssCapture16.DecoFor);
			string text16 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas9, rtssCapture16, Point.Empty, Point.Empty, 2, overlayWindow14.RtssFgAlpha);
			List<string> list6 = new List<string>();
			List<string> list7 = new List<string>();
			List<string> list8 = new List<string>();
			HashSet<string> hashSet = Shown(rtssCapture16);
			array2 = new int[3] { 5, 3, 1 };
			for (int num30 = 0; num30 < array2.Length; num30++)
			{
				int j = (overlayWindow14.EditCountdown = array2[num30]);
				int value7 = j;
				using RtssCapture rtssCapture17 = new RtssCapture(2, overlayWindow14.RtssShadowOn);
				using Bitmap bitmap17 = overlayWindow14.RenderRtss(rtssCapture17);
				list6.Add($"{RtssAtlas.HashOf(bitmap17) == RtssAtlas.HashOf(bitmap16)}{RtssAtlas.Needed(rtssCapture17, 2).CoveredBy(rtssAtlas9)}");
				HashSet<string> hashSet2 = Shown(rtssCapture17);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(hashSet.Except(hashSet2).Count());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(hashSet2.Except(hashSet).Count());
				list8.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				string text17 = RtssHudComposer.Compose(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua(), rtssAtlas9, rtssCapture17, Point.Empty, Point.Empty, 2, overlayWindow14.RtssFgAlpha);
				using Bitmap bitmap19 = RtssEmulator.Render(rtssAtlas9.Image, text17, 2, Point.Empty, bitmap17.Size);
				using Bitmap bitmap18 = overlayWindow14.RenderForTest();
				var (num32, num33, _, num34) = Diff(bitmap18, bitmap19);
				if (Stats)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjl());
					defaultInterpolatedStringHandler.AppendFormatted(text15);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(value7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIY());
					defaultInterpolatedStringHandler.AppendFormatted(num32, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIy());
					defaultInterpolatedStringHandler.AppendFormatted(num33);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIz());
					defaultInterpolatedStringHandler.AppendFormatted(num34, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				string environmentVariable2 = Environment.GetEnvironmentVariable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIu());
				if (environmentVariable2 != null && environmentVariable2.Length > 0)
				{
					Directory.CreateDirectory(environmentVariable2);
					using (Bitmap bitmap20 = Flatten(bitmap18, bitmap18.Width, bitmap18.Height))
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjM());
						defaultInterpolatedStringHandler.AppendFormatted(text15);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
						defaultInterpolatedStringHandler.AppendFormatted(value7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIV());
						bitmap20.Save(Path.Combine(environmentVariable2, defaultInterpolatedStringHandler.ToStringAndClear()), ImageFormat.Png);
					}
					using Bitmap bitmap21 = Flatten(bitmap19, bitmap19.Width, bitmap19.Height);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjM());
					defaultInterpolatedStringHandler.AppendFormatted(text15);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
					defaultInterpolatedStringHandler.AppendFormatted(value7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cIv());
					bitmap21.Save(Path.Combine(environmentVariable2, defaultInterpolatedStringHandler.ToStringAndClear()), ImageFormat.Png);
				}
				list7.Add($"{num32 <= 2.2 && (double)num33 <= 50.0 && num34 <= 60.0}");
			}
			overlayWindow14.EditCountdown = 0;
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjm() + text15, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list6), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjn());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjO() + text15, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjP());
			string name19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjp() + text15;
			string got6 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list7);
			string want5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRw();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjQ());
			defaultInterpolatedStringHandler.AppendFormatted(2.2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cic());
			defaultInterpolatedStringHandler.AppendFormatted(50.0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciD());
			defaultInterpolatedStringHandler.AppendFormatted(60.0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name19, got6, want5, defaultInterpolatedStringHandler.ToStringAndClear());
			string name20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjq() + text15;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(!text16.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjR(), StringComparison.Ordinal));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(rtssCapture16.Top.Count(((string K, Color C, int X, int Y, int W, int H) t) => t.C.A == 0) == 5);
			C(name20, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cie(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjr());
		}
		bool held = false;
		long last = 0L;
		List<long> fires = new List<long>();
		Down(1000L);
		for (long num35 = 1500L; num35 <= 2400; num35 += 33)
		{
			Down(num35);
		}
		held = false;
		Down(3000L);
		Down(9000L);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjS(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fires), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjT());
		held = false;
		last = 0L;
		fires.Clear();
		Down(1000L);
		Down(2000L);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjt(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), fires), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Console.WriteLine();
		string value8;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cju());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value8 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjV();
		}
		Console.WriteLine(value8);
		return (_fails != 0) ? 1 : 0;
		static string At(long t, bool busy = false)
		{
			var (flag3, num36) = OverlayService.EditIdle(t, 0L, busy);
			if (!flag3)
			{
				if (num36 != 0)
				{
					return num36.ToString(CultureInfo.InvariantCulture);
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
		}
		void Down(long t)
		{
			if (OverlayService.HotkeyPress(ref held, ref last, t))
			{
				fires.Add(t);
			}
		}
		string Full()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(OverlayService.RtssFullTickNow(w, pulse: false));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler2.AppendFormatted(OverlayService.RtssFullTickNow(w, pulse: true));
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		void Prof(string path, string contents)
		{
			File.WriteAllText(Path.Combine(fakeRtss, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chr(), path), contents);
		}
		static HashSet<string> Shown(RtssCapture c)
		{
			return (from t in c.Top.Where(delegate((string K, Color C, int X, int Y, int W, int H) t)
				{
					(string, Color, int, int, int, int) tuple17 = t;
					return tuple17.Item2.A > 0 && t.K != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjN();
				})
				select t.K).ToHashSet<string>(StringComparer.Ordinal);
		}
		int TopCount()
		{
			using RtssCapture rtssCapture18 = new RtssCapture(2, w3.RtssShadowOn);
			using (w3.RenderRtss(rtssCapture18))
			{
				return rtssCapture18.Top.Count;
			}
		}
	}

	private static Rectangle ChartBox(RtssCapture cap, Size img)
	{
		RectangleF r = RectangleF.Empty;
		foreach (var (source, bottom, _) in cap.Areas)
		{
			Add(RectangleF.FromLTRB(source.Min((PointF p) => p.X), source.Min((PointF p) => p.Y), source.Max((PointF p) => p.X), bottom));
		}
		foreach (var item in cap.Pieces.Where(((RtssPiece K, Color C, int X, int Y, int W, int H, int SX, int SY, int SW, int SH) p) => p.K.Vert))
		{
			Add(new RectangleF(item.X, item.Y, item.W, item.H));
		}
		if (r.IsEmpty)
		{
			return Rectangle.Empty;
		}
		Rectangle result = Rectangle.Round(r);
		result.Inflate(4, 4);
		result.Intersect(new Rectangle(Point.Empty, img));
		return result;
		void Add(RectangleF b)
		{
			r = (r.IsEmpty ? b : RectangleF.Union(r, b));
		}
	}

	private static (double mean, int p99, int max, double blurMax) Diff(Bitmap a, Bitmap b)
	{
		int num = Math.Max(a.Width, b.Width);
		int num2 = Math.Max(a.Height, b.Height);
		using Bitmap bitmap = Flatten(a, num, num2);
		using Bitmap bitmap2 = Flatten(b, num, num2);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, num, num2), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		BitmapData bitmapData2 = bitmap2.LockBits(new Rectangle(0, 0, num, num2), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		try
		{
			byte[] array = new byte[bitmapData.Stride * num2];
			byte[] array2 = new byte[bitmapData2.Stride * num2];
			Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
			Marshal.Copy(bitmapData2.Scan0, array2, 0, array2.Length);
			int[] array3 = new int[256];
			int[] array4 = new int[num * num2];
			long num3 = 0L;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					int num4 = i * bitmapData.Stride + j * 4;
					int num5 = Math.Max(Math.Abs(array[num4] - array2[num4]), Math.Max(Math.Abs(array[num4 + 1] - array2[num4 + 1]), Math.Abs(array[num4 + 2] - array2[num4 + 2])));
					array3[num5]++;
					num3 += num5;
					array4[i * num + j] = num5;
				}
			}
			double num6 = 0.0;
			for (int k = 1; k + 1 < num2; k++)
			{
				for (int l = 1; l + 1 < num; l++)
				{
					int num7 = 0;
					for (int m = -1; m <= 1; m++)
					{
						for (int n = -1; n <= 1; n++)
						{
							num7 += array4[(k + m) * num + l + n];
						}
					}
					num6 = Math.Max(num6, (double)num7 / 9.0);
				}
			}
			long num8 = (long)num * (long)num2;
			long num9 = (long)Math.Ceiling((double)num8 * 0.99);
			long num10 = 0L;
			int item = 0;
			for (int num11 = 0; num11 < 256; num11++)
			{
				num10 += array3[num11];
				if (num10 >= num9)
				{
					item = num11;
					break;
				}
			}
			int num12 = 255;
			while (num12 > 0 && array3[num12] == 0)
			{
				num12--;
			}
			return (mean: (double)num3 / (double)num8, p99: item, max: num12, blurMax: num6);
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
			bitmap2.UnlockBits(bitmapData2);
		}
	}

	private static Bitmap Flatten(Bitmap src, int w, int h)
	{
		Bitmap bitmap = new Bitmap(w, h, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.FromArgb(255, 96, 104, 112));
		graphics.DrawImageUnscaled(src, 0, 0);
		return bitmap;
	}
}
