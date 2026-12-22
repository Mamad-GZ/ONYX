using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class Comparison
{
	internal enum Verdict
	{
		Pass,
		Fail,
		Undecidable
	}

	internal sealed record Report(int Pass, int Fail, int Undecidable, int CoincidentalAgreement, int ObservationsDivergedAt, int IntentsCompared, int PostStallCompared, IReadOnlyList<string> Divergences)
	{
		internal bool Clean => Fail == 0;

		internal string Line
		{
			get
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbl());
				defaultInterpolatedStringHandler.AppendFormatted(Pass);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZt());
				defaultInterpolatedStringHandler.AppendFormatted(Fail);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtD());
				defaultInterpolatedStringHandler.AppendFormatted(Undecidable);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbM());
				defaultInterpolatedStringHandler.AppendFormatted(CoincidentalAgreement);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbm());
				defaultInterpolatedStringHandler.AppendFormatted(IntentsCompared);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbN());
				defaultInterpolatedStringHandler.AppendFormatted(PostStallCompared);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbn());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbO());
			builder.Append(Pass.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgd());
			builder.Append(Fail.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbo());
			builder.Append(Undecidable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbP());
			builder.Append(CoincidentalAgreement.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbp());
			builder.Append(ObservationsDivergedAt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbQ());
			builder.Append(IntentsCompared.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbq());
			builder.Append(PostStallCompared.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbR());
			builder.Append(Divergences);
			return true;
		}
	}

	private readonly record struct Point(string Name, string A, string B, int AtIntent)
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbr());
			builder.Append((object?)A);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJ());
			builder.Append((object?)B);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbS());
			builder.Append(AtIntent.ToString());
			return true;
		}
	}

	internal static Report CompareDecisions(TuneOutcome a, TuneOutcome b)
	{
		(int Engine, int Card) tuple = FirstDivergences(a, b);
		int item = tuple.Engine;
		int item2 = tuple.Card;
		int num = ((item2 >= 0) ? ((item >= 0 && item <= item2) ? int.MaxValue : item2) : int.MaxValue);
		int num2 = FirstStall(a.Observations, b.Observations);
		List<Point> obj = new List<Point>
		{
			new Point(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epU(), Terminal(a), Terminal(b), 0)
		};
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epu();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
		defaultInterpolatedStringHandler.AppendFormatted(a.Shipped.Khz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		string a2 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
		defaultInterpolatedStringHandler.AppendFormatted(b.Shipped.Khz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		obj.Add(new Point(name, a2, defaultInterpolatedStringHandler.ToStringAndClear(), ResultAt(num)));
		obj.Add(new Point(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epV(), a.LadderRungs.ToString(), b.LadderRungs.ToString(), ResultAt(num)));
		obj.Add(new Point(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azc(), a.CurveNv, b.CurveNv, ResultAt(num)));
		obj.Add(new Point(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epv(), a.LockUnverified.ToString(), b.LockUnverified.ToString(), 0));
		List<Point> list = obj;
		list.AddRange(PhasePoints(a.Trace, b.Trace));
		if (item >= 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epW());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			list.Add(new Point(defaultInterpolatedStringHandler.ToStringAndClear(), (item < a.Trace.Count) ? a.Trace[item] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epw(), (item < b.Trace.Count) ? b.Trace[item] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epw(), item));
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		List<string> list2 = new List<string>();
		foreach (Point item3 in list)
		{
			bool flag = string.Equals(item3.A, item3.B, StringComparison.Ordinal);
			if (item3.AtIntent <= num)
			{
				if (flag)
				{
					num3++;
					continue;
				}
				num4++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler.AppendFormatted(item3.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epX());
				defaultInterpolatedStringHandler.AppendFormatted(Short(item3.A));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epx());
				defaultInterpolatedStringHandler.AppendFormatted(Short(item3.B));
				list2.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			num5++;
			if (flag)
			{
				num6++;
				continue;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 4);
			defaultInterpolatedStringHandler.AppendFormatted(item3.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epX());
			defaultInterpolatedStringHandler.AppendFormatted(Short(item3.A));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epx());
			defaultInterpolatedStringHandler.AppendFormatted(Short(item3.B));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epY());
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epy());
			list2.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num7 = Math.Min(a.Trace.Count, b.Trace.Count);
		int postStallCompared = ((num2 >= 0) ? Math.Max(0, num7 - num2) : 0);
		return new Report(num3, num4, num5, num6, item2, num7, postStallCompared, list2);
	}

	private static int ResultAt(int judgeableUntil)
	{
		if (judgeableUntil != int.MaxValue)
		{
			return int.MaxValue;
		}
		return 0;
	}

	private static (int Engine, int Card) FirstDivergences(TuneOutcome a, TuneOutcome b)
	{
		int num = -1;
		int num2 = -1;
		int num3 = Math.Min(a.Trace.Count, b.Trace.Count);
		for (int i = 0; i < num3; i++)
		{
			if (!string.Equals(a.Trace[i], b.Trace[i], StringComparison.Ordinal))
			{
				num = i;
				break;
			}
			if (i < a.Observations.Count && i < b.Observations.Count && !string.Equals(a.Observations[i], b.Observations[i], StringComparison.Ordinal))
			{
				num2 = i;
				break;
			}
		}
		if (num < 0 && num2 < 0 && a.Trace.Count != b.Trace.Count)
		{
			num = num3;
		}
		return (Engine: num, Card: num2);
	}

	internal static Report Repeatability(TuneOutcome a, TuneOutcome b)
	{
		int num = Math.Min(a.Observations.Count, b.Observations.Count);
		int num2 = 0;
		int num3 = 0;
		List<string> list = new List<string>();
		for (int i = 0; i < num; i++)
		{
			if (string.Equals(a.Observations[i], b.Observations[i], StringComparison.Ordinal))
			{
				num2++;
				continue;
			}
			num3++;
			if (list.Count < 8)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cVI());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epZ());
				defaultInterpolatedStringHandler.AppendFormatted(Short(a.Observations[i]));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epx());
				defaultInterpolatedStringHandler.AppendFormatted(Short(b.Observations[i]));
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		int num4 = Math.Abs(a.Observations.Count - b.Observations.Count);
		if (num4 > 0)
		{
			num3 += num4;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epz());
			defaultInterpolatedStringHandler2.AppendFormatted(a.Observations.Count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epx());
			defaultInterpolatedStringHandler2.AppendFormatted(b.Observations.Count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQA());
			defaultInterpolatedStringHandler2.AppendFormatted(num4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQa());
			list.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		return new Report(num2, num3, 0, 0, FirstDifference(a.Observations, b.Observations), num, 0, list);
	}

	private static string Terminal(TuneOutcome o)
	{
		if (!o.Finished)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQB());
			defaultInterpolatedStringHandler.AppendFormatted(o.Reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(o.Note);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQb();
	}

	private static IEnumerable<Point> PhasePoints(IReadOnlyList<string> a, IReadOnlyList<string> b)
	{
		Dictionary<string, (string Text, int At)> pa = Indexed(a);
		Dictionary<string, (string Text, int At)> pb = Indexed(b);
		foreach (string item in pa.Keys.Union(pb.Keys).OrderBy<string, string>((string k) => k, StringComparer.Ordinal))
		{
			string a2;
			int atIntent;
			if (pa.TryGetValue(item, out (string, int) value))
			{
				(a2, atIntent) = value;
			}
			else
			{
				a2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YV();
				atIntent = int.MaxValue;
			}
			string b2;
			if (pb.TryGetValue(item, out (string, int) value2))
			{
				(b2, _) = value2;
			}
			else
			{
				b2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YV();
			}
			yield return new Point(item, a2, b2, atIntent);
		}
	}

	private static Dictionary<string, (string Text, int At)> Indexed(IReadOnlyList<string> trace)
	{
		Dictionary<string, (string, int)> dictionary = new Dictionary<string, (string, int)>(StringComparer.Ordinal);
		for (int i = 0; i < trace.Count; i++)
		{
			string text = trace[i];
			if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQC(), StringComparison.Ordinal) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQc(), StringComparison.Ordinal) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYn(), StringComparison.Ordinal))
			{
				string text2 = text.Substring(0, text.IndexOf(']') + 1);
				int num = 0;
				string key = text2;
				while (dictionary.ContainsKey(key))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
					defaultInterpolatedStringHandler.AppendFormatted(++num);
					key = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				dictionary[key] = (text, i);
			}
		}
		return dictionary;
	}

	private static int FirstDifference(IReadOnlyList<string> a, IReadOnlyList<string> b)
	{
		int num = Math.Min(a.Count, b.Count);
		for (int i = 0; i < num; i++)
		{
			if (!string.Equals(a[i], b[i], StringComparison.Ordinal))
			{
				return i;
			}
		}
		if (a.Count != b.Count)
		{
			return num;
		}
		return -1;
	}

	private static int FirstStall(IReadOnlyList<string> a, IReadOnlyList<string> b)
	{
		int num = Math.Max(a.Count, b.Count);
		for (int i = 0; i < num; i++)
		{
			if (i < a.Count && IsStall(a[i]))
			{
				return i;
			}
			if (i < b.Count && IsStall(b[i]))
			{
				return i;
			}
		}
		return -1;
	}

	private static bool IsStall(string obs)
	{
		if (!obs.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQD(), StringComparison.Ordinal) && !obs.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQd(), StringComparison.Ordinal))
		{
			return obs.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cvn(), StringComparison.Ordinal);
		}
		return true;
	}

	private static string Short(string s)
	{
		if (s.Length > 46)
		{
			return s.Substring(0, 46) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}
}
