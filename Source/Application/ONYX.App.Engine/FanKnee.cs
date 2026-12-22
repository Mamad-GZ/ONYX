using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

public static class FanKnee
{
	public readonly record struct Curve(double A, double B)
	{
		public double T(double f)
		{
			return A + B * Math.Pow(Math.Max(f, 1.0), -0.6);
		}

		public double Gain10(double f)
		{
			return 6.0 * B * Math.Pow(Math.Max(f, 1.0), -1.6);
		}

		public double FanFor(double t)
		{
			if (!(t <= A + 1E-09))
			{
				return Math.Clamp(Math.Pow((t - A) / B, -1.6666666666666667), 0.0, 100.0);
			}
			return 100.0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdi());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lt());
			builder.Append(A.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJ());
			builder.Append(B.ToString());
			return true;
		}
	}

	public readonly record struct Point(double Pct, double TempC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRG());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gag());
			builder.Append(Pct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			return true;
		}
	}

	public readonly record struct Set(Point Silent, Point Balanced, Point Cool, Curve Curve, bool Flat, double OwnC = 0.0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdJ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdj());
			builder.Append(Silent.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdK());
			builder.Append(Balanced.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdk());
			builder.Append(Cool.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAv());
			builder.Append(Curve.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdL());
			builder.Append(Flat.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdl());
			builder.Append(OwnC.ToString());
			return true;
		}
	}

	internal const double N = 0.6;

	internal const double BalancedPriceC = 1.5;

	internal const double SilentPriceC = 2.5;

	internal const double CoolPriceC = 1.5;

	internal const double WeightFromC = 60.0;

	internal const double WeightFullC = 80.0;

	internal const double FlatSpanC = 4.0;

	internal const double SilentCapPct = 72.0;

	internal const double BalancedCapPct = 85.0;

	internal const double CoolOverBalancedPct = 15.0;

	internal const double CoolOwnFromC = 58.0;

	internal static double FlatSpanFor(double fLo)
	{
		if (!(fLo <= 30.0))
		{
			return 4.0 * (Math.Pow(fLo, -0.6) - Math.Pow(100.0, -0.6)) / (Math.Pow(30.0, -0.6) - Math.Pow(100.0, -0.6));
		}
		return 4.0;
	}

	internal static double Weight(double t)
	{
		return Math.Clamp((t - 60.0) / 20.0, 0.0, 1.0);
	}

	internal static Curve? Fit(IReadOnlyList<(double Pct, double TempC)> pts)
	{
		List<(double, double)> list = pts.Where(((double Pct, double TempC) p) => p.Pct > 0.0 && p.Pct <= 100.0 && double.IsFinite(p.TempC)).ToList();
		if (list.Select<(double, double), double>(((double Pct, double TempC) p) => p.Pct).Distinct().Count() < 2)
		{
			return null;
		}
		List<double> list2 = list.Select<(double, double), double>(((double Pct, double TempC) p) => Math.Pow(p.Pct, -0.6)).ToList();
		double num = list2.Average();
		double num2 = list.Average<(double, double)>(((double Pct, double TempC) p) => p.TempC);
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < list.Count; i++)
		{
			num3 += (list2[i] - num) * (list2[i] - num);
			num4 += (list2[i] - num) * (list[i].Item2 - num2);
		}
		if (num3 <= 1E-12)
		{
			return null;
		}
		double num5 = num4 / num3;
		if (num5 <= 1E-09)
		{
			return null;
		}
		return new Curve(num2 - num5 * num, num5);
	}

	internal static double KneeFan(Curve c, double fLo, double priceC, bool weighted)
	{
		fLo = Math.Clamp(fLo, 1.0, 100.0);
		if (!Worth(fLo))
		{
			return fLo;
		}
		if (Worth(100.0))
		{
			return 100.0;
		}
		double num = fLo;
		double num2 = 100.0;
		for (int i = 0; i < 50; i++)
		{
			double num3 = (num + num2) / 2.0;
			if (Worth(num3))
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return num;
		bool Worth(double f)
		{
			return c.Gain10(f) * (weighted ? Weight(c.T(f)) : 1.0) >= priceC;
		}
	}

	internal static Set? Profiles(IReadOnlyList<(double Pct, double TempC)> probes, double floorPct, double ownFanPct)
	{
		Curve? curve = Fit(probes);
		Curve c;
		double fLo;
		if (curve.HasValue)
		{
			c = curve.GetValueOrDefault();
			fLo = Math.Max(probes.Min(((double Pct, double TempC) p) => p.Pct), floorPct);
			fLo = Math.Clamp(fLo, 1.0, 100.0);
			if (c.T(fLo) - c.T(100.0) < FlatSpanFor(fLo))
			{
				double num3 = Math.Max((ownFanPct > 0.0) ? Math.Max(ownFanPct, fLo) : KneeFan(c, fLo, 1.5, weighted: false), fLo);
				return new Set(At(fLo), At(fLo), At(num3), c, Flat: true);
			}
			double num4 = Math.Min(KneeFan(c, fLo, 2.5, weighted: true), 72.0);
			double val = Math.Min(KneeFan(c, fLo, 1.5, weighted: true), 85.0);
			double val2 = KneeFan(c, fLo, 1.5, weighted: false);
			if (ownFanPct > 0.0 && c.T(ownFanPct) >= 58.0)
			{
				val2 = Math.Max(val2, ownFanPct);
			}
			val = Math.Max(val, num4);
			val2 = Math.Max(val2, Math.Min(100.0, val + 15.0));
			return new Set(At(num4), At(val), At(val2), c, Flat: false);
		}
		return null;
		Point At(double num2)
		{
			num2 = Math.Clamp(num2, fLo, 100.0);
			return new Point(Math.Round(num2, 1), Math.Round(c.T(num2), 1));
		}
	}

	internal static List<(double Pct, double TempC)> ParseProbes(string? stored)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		List<(double, double)> list = new List<(double, double)>();
		if (string.IsNullOrWhiteSpace(stored))
		{
			return list;
		}
		string[] array = stored.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2 && double.TryParse(array2[0], NumberStyles.Float, invariantCulture, out var result) && double.TryParse(array2[1], NumberStyles.Float, invariantCulture, out var result2))
			{
				list.Add((result, result2));
			}
		}
		return list;
	}

	internal static string EncodeProbes(IEnumerable<(double Pct, double TempC)> probes)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ(), probes.Select(delegate((double Pct, double TempC) p)
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 2, invariantCulture);
			handler.AppendFormatted(p.Pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			handler.AppendFormatted(p.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			return string.Create(invariantCulture, ref handler);
		}));
	}
}
