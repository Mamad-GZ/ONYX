using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class NetBarSelftest
{
	private delegate float CeilRule(float mbps, ref float cur);

	private static int _fails;

	private static int _passes;

	private static readonly float[] OldBrackets = new float[9] { 1f, 5f, 10f, 25f, 50f, 100f, 250f, 500f, 1000f };

	private static void C(string name, string got, string want, string why)
	{
		if (got == want)
		{
			_passes++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btf() + why);
			return;
		}
		_fails++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs());
		defaultInterpolatedStringHandler.AppendFormatted(name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtG());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btg());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static string Num(float v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture);
	}

	private static int BarPct(float value, float max)
	{
		if (!(max > 0f))
		{
			return 0;
		}
		return Math.Clamp((int)Math.Round(value / max * 100f), 4, 100);
	}

	private static float OldCeiling(float peak, ref float cur)
	{
		float num = OldBrackets[^1];
		float[] oldBrackets = OldBrackets;
		foreach (float num2 in oldBrackets)
		{
			if (num2 >= peak * 1.02f)
			{
				num = num2;
				break;
			}
		}
		if (cur <= 0f || num > cur)
		{
			cur = num;
		}
		else if (num < cur)
		{
			int num3 = Array.IndexOf(OldBrackets, cur);
			if (num3 > 0 && peak < OldBrackets[num3 - 1] * 0.9f)
			{
				cur = num;
			}
		}
		return cur;
	}

	private static string Bars(CeilRule rule, params float[] mbps)
	{
		float cur = 0f;
		List<string> list = new List<string>();
		foreach (float num in mbps)
		{
			list.Add(BarPct(num, rule(num, ref cur)).ToString(CultureInfo.InvariantCulture));
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
	}

	private static string Ceils(CeilRule rule, params float[] mbps)
	{
		float cur = 0f;
		List<string> list = new List<string>();
		foreach (float mbps2 in mbps)
		{
			list.Add(Num(rule(mbps2, ref cur)));
		}
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
	}

	private static string Inversions(CeilRule rule, int loTenths, int hiTenths)
	{
		float cur = 0f;
		int num = -1;
		List<string> list = new List<string>();
		for (int i = loTenths; i <= hiTenths; i++)
		{
			float num2 = (float)i / 10f;
			int num3 = BarPct(num2, rule(num2, ref cur));
			if (num >= 0 && num3 < num)
			{
				list.Add(Num(num2));
			}
			num = num3;
		}
		if (list.Count != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL(), list));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
	}

	public static int Run()
	{
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
		}
		catch
		{
		}
		_fails = (_passes = 0);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGH());
		Console.WriteLine();
		Teeth();
		Field();
		Sweep();
		Known();
		Console.WriteLine();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGh());
		defaultInterpolatedStringHandler.AppendFormatted(_passes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
		defaultInterpolatedStringHandler.AppendFormatted(_fails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fails != 0) ? 1 : 0;
	}

	private static void Teeth()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGi(), Bars(OldCeiling, 7f, 9f, 10.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGK(), Ceils(OldCeiling, 7f, 9f, 10.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGl(), Bars(OldCeiling, 7f, 9f, 10.1f, 9.5f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGm());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSe();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(Ceils(OldCeiling, 30f));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Ceils(OldCeiling, 200f));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Ceils(OldCeiling, 1400f));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGn());
		Console.WriteLine();
	}

	private static void Field()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGo(), Ceils(OverlayWindow.NetCeiling, 7f, 9f, 10.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGp());
		float cur = 0f;
		int value = BarPct(7f, OverlayWindow.NetCeiling(7f, ref cur));
		int num = BarPct(9f, OverlayWindow.NetCeiling(9f, ref cur));
		int num2 = BarPct(10.1f, OverlayWindow.NetCeiling(10.1f, ref cur));
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGQ();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num2 > num);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGr(), (Bars(OldCeiling, 7f, 9f, 10.1f) == Bars(OverlayWindow.NetCeiling, 7f, 9f, 10.1f)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGS());
		Console.WriteLine();
	}

	private static void Sweep()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGT(), Inversions(OverlayWindow.NetCeiling, 1, 200), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGU(), Inversions(OldCeiling, 1, 200), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGv(), Inversions(OverlayWindow.NetCeiling, 1, 10000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGX(), Inversions(OldCeiling, 1, 10000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGY());
		Console.WriteLine();
	}

	private static void Known()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGy());
		List<string> list = new List<string>();
		float[] netBrackets = OverlayWindow.NetBrackets;
		foreach (float v in netBrackets)
		{
			list.Add(Num(v));
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGZ(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL(), list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cga(), Bars(OverlayWindow.NetCeiling, 20f, 20.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgC(), Bars(OverlayWindow.NetCeiling, 50f, 50.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgd(), Bars(OverlayWindow.NetCeiling, 100f, 100.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cge(), Bars(OverlayWindow.NetCeiling, 200f, 200.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgf(), Bars(OverlayWindow.NetCeiling, 500f, 500.1f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgG());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgg(), Bars(OverlayWindow.NetCeiling, 0.5f) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Bars(OldCeiling, 0.5f), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgh());
		Console.WriteLine();
	}
}
