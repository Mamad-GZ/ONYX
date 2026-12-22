using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ScreenshotSelftest
{
	private static int _fail;

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!ok)
		{
			_fail++;
		}
	}

	private static string F(float v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture);
	}

	private static byte Gray(float l, float sdrScale, float whiteL)
	{
		ScreenshotService.ToneMap(l, l, l, sdrScale, whiteL, out var R, out var _, out var _);
		return R;
	}

	public static int Run()
	{
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clT());
		byte[] array = new byte[8] { 0, 1, 10, 50, 128, 200, 254, 255 };
		float scale = 1f / 3f;
		float[] array2 = array.Select(ScreenshotService.DecodeSrgb).ToArray();
		float wSdr = ScreenshotService.EstimateWhite(array2);
		ScreenshotSelftest.R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clt(), wSdr <= 1.0625f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clU() + F(wSdr));
		int num = 0;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		byte[] array3 = array;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (byte b in array3)
		{
			byte b2 = Gray(ScreenshotService.DecodeSrgb(b) / scale, scale, wSdr);
			if (b2 == b)
			{
				num++;
				continue;
			}
			string text2 = text;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(b);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(b2);
			text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clu();
		bool ok = num == array.Length;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendFormatted(text);
		ScreenshotSelftest.R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		int num2 = array.Count((byte c) => Gray(ScreenshotService.DecodeSrgb(c) / scale, 1f, wSdr) == c);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clV();
		bool ok2 = num2 < array.Length;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(array.Length);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clv());
		ScreenshotSelftest.R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array4 = new float[10000];
		for (int j = 0; j < array4.Length; j++)
		{
			array4[j] = ((j < 100) ? 6f : 0.5f);
		}
		float num3 = ScreenshotService.EstimateWhite(array4);
		ScreenshotSelftest.R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clW(), MathF.Abs(num3 - 6f) <= 0.0625f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clU() + F(num3));
		byte b3 = Gray(num3, 1f, num3);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clw();
		bool ok3 = b3 >= 254;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clX());
		defaultInterpolatedStringHandler.AppendFormatted(b3);
		ScreenshotSelftest.R(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
		byte b4 = Gray(0.5f, 1f, num3);
		byte b5 = Gray(0.5f, 1f, 1f);
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clx();
		bool ok4 = b4 == b5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clY());
		defaultInterpolatedStringHandler.AppendFormatted(b4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cly());
		defaultInterpolatedStringHandler.AppendFormatted(b5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		ScreenshotSelftest.R(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
		byte b6 = Gray(1f, 1f, num3);
		byte b7 = Gray(3f, 1f, num3);
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clZ();
		bool ok5 = b6 < b7 && b7 < byte.MaxValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clz());
		defaultInterpolatedStringHandler.AppendFormatted(b6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMA());
		defaultInterpolatedStringHandler.AppendFormatted(b7);
		ScreenshotSelftest.R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
		int num4 = -1;
		bool ok6 = true;
		for (int k = 0; k <= 400; k++)
		{
			byte num5 = Gray(num3 * (float)k / 400f, 1f, num3);
			if (num5 < num4)
			{
				ok6 = false;
			}
			num4 = num5;
		}
		ScreenshotSelftest.R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMa(), ok6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMB());
		ScreenshotService.ToneMap(3f, 1.5f, 0.3f, 1f, num3, out var R, out var G, out var B);
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMb();
		bool ok7 = R > G && G > B;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMC());
		defaultInterpolatedStringHandler.AppendFormatted(R);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(G);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(B);
		ScreenshotSelftest.R(name6, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		ScreenshotService.ToneMap(-0.5f, float.NaN, 0.2f, 1f, 1f, out var R2, out var G2, out var B2);
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMc();
		bool ok8 = R2 == 0 && G2 == 0 && B2 == Gray(0.2f, 1f, 1f);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(R2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(G2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(B2);
		ScreenshotSelftest.R(name7, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
		float[] array5 = new float[10000];
		for (int l = 0; l < array5.Length; l++)
		{
			array5[l] = ((l < 5) ? 50f : 0.5f);
		}
		float num6 = ScreenshotService.EstimateWhite(array5);
		ScreenshotSelftest.R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMD(), num6 <= 1.0625f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.clU() + F(num6));
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMd());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cME();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}
}
