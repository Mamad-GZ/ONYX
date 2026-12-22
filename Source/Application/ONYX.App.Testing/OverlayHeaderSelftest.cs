using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class OverlayHeaderSelftest
{
	private static int _fails;

	private const int PadV = 9;

	private const int PadH = 13;

	private const int FpsBlockH = 42;

	private const int BlkMinW = 126;

	private const float ValFontPt = 8.25f;

	private const int SmPadH = 11;

	private const int SmBlkMinW = 110;

	private static float _asc;

	private static float _desc;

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

	private static void MeasureStatFont()
	{
		using Bitmap bitmap = new Bitmap(1, 1, PixelFormat.Format32bppPArgb);
		bitmap.SetResolution(OverlayWindow.RenderDpi, OverlayWindow.RenderDpi);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		using Font font = GcFonts.Latin(8.25f, GcWeight.ExtraBold);
		int lineSpacing = font.FontFamily.GetLineSpacing(font.Style);
		_asc = font.GetHeight(graphics) * (float)font.FontFamily.GetCellAscent(font.Style) / (float)lineSpacing;
		_desc = font.GetHeight(graphics) * (float)font.FontFamily.GetCellDescent(font.Style) / (float)lineSpacing;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKQ());
		defaultInterpolatedStringHandler.AppendFormatted(font.FontFamily.Name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKq());
		defaultInterpolatedStringHandler.AppendFormatted(8.25f);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKR());
		defaultInterpolatedStringHandler.AppendFormatted(OverlayWindow.RenderDpi, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKr());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKS());
		defaultInterpolatedStringHandler.AppendFormatted(_asc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKT());
		defaultInterpolatedStringHandler.AppendFormatted(_desc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE(), CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKU());
		defaultInterpolatedStringHandler.AppendFormatted(GcFonts.LatinEmbedded);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine();
	}

	private static (float headerH, List<(string Name, float Top, float Bottom)> rows) Layout(bool fps, bool frameTime, bool low1)
	{
		int statRows = (frameTime ? 1 : 0) + (low1 ? 1 : 0);
		float num = OverlayWindow.HeaderHFor(fps, statRows, _asc, _desc, 42f);
		float headerBottom = 9f + num;
		List<(string, float, float)> list = new List<(string, float, float)>();
		int rowFromBottom = 0;
		if (frameTime)
		{
			float num2 = OverlayWindow.StatRowBaseline(rowFromBottom++, headerBottom, _asc, _desc);
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(), num2 - _asc, num2 + _desc));
		}
		if (low1)
		{
			float num3 = OverlayWindow.StatRowBaseline(rowFromBottom, headerBottom, _asc, _desc);
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajV(), num3 - _asc, num3 + _desc));
		}
		return (headerH: num, rows: list);
	}

	private static string Fit(bool fps, bool frameTime, bool low1)
	{
		(float headerH, List<(string Name, float Top, float Bottom)> rows) tuple = Layout(fps, frameTime, low1);
		var (num, _) = tuple;
		foreach (var (value, num2, num3) in tuple.rows)
		{
			if (num2 < 8.99f)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKu());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKV());
				defaultInterpolatedStringHandler.AppendFormatted(num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			if (num3 > 9f + num + 0.01f)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKv());
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKW());
				defaultInterpolatedStringHandler2.AppendFormatted(num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw();
	}

	private static (float frame, float low1) OldBaselines(float headerH)
	{
		float num = 9f + headerH - _desc;
		float item = num - (_asc + _desc) - 2f;
		return (frame: num, low1: item);
	}

	private static string OldMs(double ms)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
		defaultInterpolatedStringHandler.AppendFormatted(ms, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string NewMs(double ms)
	{
		return ms.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM();
	}

	private static string CardVal(float v, string fmt)
	{
		return v.ToString(fmt, CultureInfo.InvariantCulture);
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKX());
		Console.WriteLine();
		MeasureStatFont();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKx(), Fit(fps: true, frameTime: true, low1: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKy(), Fit(fps: true, frameTime: true, low1: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKZ(), Fit(fps: true, frameTime: false, low1: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkA(), Fit(fps: true, frameTime: false, low1: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cka());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkB(), Fit(fps: false, frameTime: true, low1: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkC(), Fit(fps: false, frameTime: true, low1: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkD(), Fit(fps: false, frameTime: false, low1: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckd());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkE(), OverlayWindow.HeaderHFor(bigBlock: false, 0, _asc, _desc, 42f).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cke());
		float num = OverlayWindow.HeaderHFor(bigBlock: false, 2, _asc, _desc, 42f);
		(float, float) tuple = OldBaselines(num);
		float num2 = OverlayWindow.StatRowBaseline(0, 9f + num, _asc, _desc);
		float num3 = OverlayWindow.StatRowBaseline(1, 9f + num, _asc, _desc);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkF();
		string got;
		if (!(Math.Abs(num2 - tuple.Item1) < 0.001f) || !(Math.Abs(num3 - tuple.Item2) < 0.001f))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckf());
			defaultInterpolatedStringHandler.AppendFormatted(num2 - tuple.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num3 - tuple.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			got = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			got = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO();
		}
		C(name, got, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkG());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckg(), OverlayWindow.CardMinWidthFor(126, 13, showSpark: false).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkI(), OverlayWindow.CardMinWidthFor(110, 11, showSpark: true).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cki(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckj(), (OverlayWindow.SparkBarW(OverlayWindow.CardMinWidthFor(126, 13, showSpark: true) - 26f) >= 3f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkL(), (OverlayWindow.SparkBarW(318f) >= 1f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckm());
		Console.WriteLine();
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		string text;
		string text2;
		string got2;
		try
		{
			Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkN(), NewMs(16.7), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkO());
			text = OldMs(16.7);
			text2 = CardVal(12.4f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cko(), NewMs(16.7) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkQ());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckq(), 118.6.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckr());
			Thread.CurrentThread.CurrentCulture = new CultureInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkS());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cks(), NewMs(16.7), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkT());
			got2 = OldMs(16.7);
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
		Console.WriteLine();
		float num4 = OverlayWindow.HeaderHFor(bigBlock: false, 1, _asc, _desc, 42f);
		float num5 = OldBaselines(num4).low1 - _asc;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckt(), (num5 < 0f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkU() + num5.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cku());
		float num6 = OldBaselines(num4).frame - _asc;
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkV();
		string got3;
		if (!(Math.Abs(num6 - 9f) < 0.01f))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(num6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			got3 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			got3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckv();
		}
		C(name2, got3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkW());
		float num7 = OverlayWindow.StatRowBaseline(0, 9f + num4, _asc, _desc) - _asc;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (Math.Abs(num7 - num5) > 1f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkX();
		string got4;
		if (!(Math.Abs(num7 - 9f) < 0.01f))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler3.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			got4 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		else
		{
			got4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckv();
		}
		C(name3, got4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckx());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkY(), 26.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckz(), (OverlayWindow.SparkBarW(0f) >= 1f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CkM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLa(), (OverlayWindow.SparkBarW(0f) >= 1f == OverlayWindow.SparkBarW(OverlayWindow.CardMinWidthFor(126, 13, showSpark: true) - 26f) >= 1f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLb(), (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckn()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bdQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLc() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLd(), got2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLe());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLF(), text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLG());
		Console.WriteLine();
		string value;
		if (_fails != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(35, 1);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLg());
			defaultInterpolatedStringHandler4.AppendFormatted(_fails);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler4.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CLH();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
	}
}
