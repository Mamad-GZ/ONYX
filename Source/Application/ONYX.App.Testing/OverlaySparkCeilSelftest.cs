using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class OverlaySparkCeilSelftest
{
	private sealed class Axis
	{
		public float Ceil;

		public int AnchorHz = -1;

		public float Feed(float[] vals, int hz)
		{
			return OverlayWindow.SparkCeilingFor(vals, hz, ref Ceil, ref AnchorHz);
		}

		public float Feed(float[] vals, int hz, int times)
		{
			float result = Ceil;
			for (int i = 0; i < times; i++)
			{
				result = Feed(vals, hz);
			}
			return result;
		}
	}

	private static int _fails;

	private static readonly float[] OldBrackets = new float[12]
	{
		30f, 60f, 90f, 120f, 144f, 165f, 180f, 240f, 300f, 360f,
		480f, 600f
	};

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
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static float[] Win(float v)
	{
		float[] array = new float[24];
		Array.Fill(array, v);
		return array;
	}

	private static string F(float v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture);
	}

	private static float OldCeiling(ReadOnlySpan<float> vals, int hz, ref float ceil, ref int anchorHz)
	{
		float num = 0f;
		ReadOnlySpan<float> readOnlySpan = vals;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			float num2 = readOnlySpan[i];
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (hz != anchorHz || ceil <= 0f)
		{
			anchorHz = hz;
			ceil = OldBracket(((hz > 0) ? ((float)hz) : num) * 1.25f);
		}
		int num3 = 0;
		readOnlySpan = vals;
		for (int j = 0; j < readOnlySpan.Length; j++)
		{
			if (readOnlySpan[j] > ceil)
			{
				num3++;
			}
		}
		if (num3 >= Math.Max(3, vals.Length / 2))
		{
			float num4 = OldBracket(num * 1.02f);
			if (num4 > ceil)
			{
				ceil = num4;
			}
		}
		return ceil;
	}

	private static float OldBracket(float want)
	{
		float[] oldBrackets = OldBrackets;
		foreach (float num in oldBrackets)
		{
			if (num >= want)
			{
				return num;
			}
		}
		return OldBrackets[^1];
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmr());
		Console.WriteLine();
		Axis axis = new Axis();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmS(), F(axis.Feed(Win(240f), 240)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmT());
		Axis axis2 = new Axis();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmt(), F(axis2.Feed(Win(144f), 144)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Axis axis3 = new Axis();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmU(), F(axis3.Feed(Win(60f), 60)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Console.WriteLine();
		Axis axis4 = new Axis();
		axis4.Feed(Win(240f), 240);
		C(got: F(axis4.Feed(Win(900f), 240)), name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmV(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmv(), why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmW());
		C(got: F(axis4.Feed(Win(144f), 240)), name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmw(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmX(), why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmx());
		float num = axis4.Feed(Win(144f), 240, 6);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmY(), F(num), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmy());
		float num2 = 144f / num * 100f;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmZ(), num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNA());
		Console.WriteLine();
		Axis axis5 = new Axis();
		axis5.Feed(Win(240f), 240);
		axis5.Feed(Win(900f), 240);
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		for (int i = 0; i < 8; i++)
		{
			text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + F(axis5.Feed(Win(144f), 240));
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNa(), text.Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNb());
		Axis axis6 = new Axis();
		axis6.Feed(Win(240f), 240);
		axis6.Feed(Win(900f), 240);
		axis6.Feed(Win(144f), 240, 6);
		float v = axis6.Feed(Win(240f), 240, 4);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNC(), F(v), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNc());
		Console.WriteLine();
		Axis axis7 = new Axis();
		axis7.Feed(Win(240f), 240);
		axis7.Feed(Win(900f), 240);
		float[] vals = new float[3] { 144f, 143f, 145f };
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CND(), F(axis7.Feed(vals, 240, 5)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNd());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNE(), F(axis7.Feed(Win(144f), 240)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CmX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNe());
		Console.WriteLine();
		Axis axis8 = new Axis();
		float v2 = axis8.Feed(Win(240f), 240);
		float[] array = Win(240f);
		array[12] = 360f;
		float v3 = axis8.Feed(array, 240);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNF(), F(v2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS() + F(v3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNG());
		float num3 = axis8.Feed(Win(400f), 240);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNg(), (num3 >= 480f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cbb() : F(num3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cbb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNH());
		float v4 = axis8.Feed(Win(60f), 60);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNh(), F(v4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cmu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNI());
		Console.WriteLine();
		Axis axis9 = new Axis();
		C(got: F(axis9.Feed(Win(120f), 0)), name: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNi(), want: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNJ(), why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNj());
		axis9.Feed(Win(900f), 0);
		float v5 = axis9.Feed(Win(120f), 0, 8);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNK(), F(v5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNk());
		Console.WriteLine();
		float ceil = 0f;
		int anchorHz = -1;
		OldCeiling(Win(240f), 240, ref ceil, ref anchorHz);
		OldCeiling(Win(900f), 240, ref ceil, ref anchorHz);
		float v6 = ceil;
		for (int j = 0; j < 40; j++)
		{
			OldCeiling(Win(144f), 240, ref ceil, ref anchorHz);
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNL(), F(v6) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS() + F(ceil), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNm(), (144f / ceil * 100f).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNn());
		float ceil2 = 0f;
		int anchorHz2 = -1;
		OldCeiling(Win(240f), 240, ref ceil2, ref anchorHz2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CKN(), F(ceil2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNO());
		Axis axis10 = new Axis();
		axis10.Feed(Win(240f), 240);
		axis10.Feed(Win(900f), 240);
		float num4 = axis10.Feed(Win(144f), 240, 40);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYE(), (Math.Abs(num4 - ceil) < 0.01f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ckw());
		float ceil3 = 0f;
		int anchorHz3 = -1;
		OldCeiling(Win(240f), 240, ref ceil3, ref anchorHz3);
		Axis axis11 = new Axis();
		axis11.Feed(Win(240f), 240);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNo(), (Math.Abs(axis11.Ceil - ceil3) < 0.01f) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNP());
		Console.WriteLine();
		Axis axis12 = new Axis();
		float v7 = axis12.Feed(Win(400f), 240);
		float v8 = axis12.Feed(Win(240f), 240);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNp(), F(v7) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS() + F(v8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNq());
		Console.WriteLine();
		string value;
		if (_fails != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNR());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CNr();
		}
		Console.WriteLine(value);
		return (_fails != 0) ? 1 : 0;
	}
}
