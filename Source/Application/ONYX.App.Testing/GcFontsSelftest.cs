using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ONYX.App.Forms.Theme;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class GcFontsSelftest
{
	private sealed record FaceFile(string File, string Brand, int UnitsPerEm, int Advance)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faw());
			builder.Append((object?)File);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWI());
			builder.Append((object?)Brand);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faX());
			builder.Append(UnitsPerEm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fax());
			builder.Append(Advance.ToString());
			return true;
		}
	}

	private sealed record Row(string Key, string Face, string Gdip, string Want)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faY());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fay());
			builder.Append((object?)Face);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faZ());
			builder.Append((object?)Gdip);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faz());
			builder.Append((object?)Want);
			return true;
		}
	}

	private const string Probe = "0123456789 MHz GB W";

	private const float EmPx = 1000f;

	private const float Tolerance = 0.5f;

	private const int TableChildren = 6;

	private const int HudChildren = 3;

	private const string HudMetrics = "fps,frametime,low1,spark,gputemp,gpuload,gpuclock,cputemp,cpuload,ram,netdown,netup";

	private static readonly string[] Brands = new string[2]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM()
	};

	private static readonly (string Brand, GcWeight Weight, string Want)[] Expected = new(string, GcWeight, string)[14]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.Light, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsm()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.Regular, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsm()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.Medium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsN()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.DemiBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsn()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.Bold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsO()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.ExtraBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bso()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), GcWeight.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bso()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.Light, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsP()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.Regular, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsp()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.Medium, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsQ()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.DemiBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsq()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.Bold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsR()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.ExtraBold, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsr()),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsM(), GcWeight.Black, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsS())
	};

	private static int _fails;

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
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -42);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static int Run(string[] args)
	{
		try
		{
			List<FaceFile> oracle = ReadOracle();
			if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSg()))
			{
				Console.WriteLine(TableText(Resolve(oracle)));
				return 0;
			}
			if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSH()))
			{
				Console.WriteLine(SharedCollectionRegular(oracle));
				return 0;
			}
			return RunParent(oracle);
		}
		catch (Exception ex)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSh() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSI());
			return 1;
		}
	}

	private static int RunParent(List<FaceFile> oracle)
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSi());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSJ());
		string[] brands = Brands;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string brand in brands)
		{
			List<FaceFile> source = (from o in oracle
				where o.Brand == brand
				orderby o.Advance
				select o).ToList();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted<string>(brand, -10);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), source.Select((FaceFile f) => WeightName(f.File) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + f.Advance.ToString(CultureInfo.InvariantCulture))));
		}
		brands = Brands;
		foreach (string brand2 in brands)
		{
			List<float> list = (from v in oracle.Where((FaceFile o) => o.Brand == brand2).Select(Norm)
				orderby v
				select v).ToList();
			float num4 = ((list.Count < 2) ? 0f : list.Zip(list.Skip(1), (float a, float b) => b - a).Min());
			string text = num4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSj() + brand2.ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSK();
			string got;
			if (list.Count < 2 || !(num4 > 1f))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendFormatted(list.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSk());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				got = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				got = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSL();
			}
			C(name, got, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSl() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSM());
		}
		Console.WriteLine();
		List<Row> list2 = Resolve(oracle);
		foreach (Row item in list2)
		{
			C(item.Key, item.Face, item.Want, Why(item));
		}
		Console.WriteLine();
		string mine = TableText(list2);
		List<(int Exit, string Out)> source2 = RunChildren((from _ in Enumerable.Range(0, 6)
			select new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acL(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSg()
			}).ToList());
		int value = source2.Count(((int Exit, string Out) t) => t.Exit == 0 && t.Out == mine);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSm();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(6);
		string got2 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(6);
		C(name2, got2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSN());
		foreach (var item2 in source2.Where(((int Exit, string Out) t) => t.Exit != 0 || t.Out != mine).Take(1))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSn());
			defaultInterpolatedStringHandler.AppendFormatted(item2.Exit);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			HashSet<string> expectedLines = mine.Split('\n').ToHashSet();
			foreach (string item3 in (from l in item2.Out.Split('\n')
				where !expectedLines.Contains(l)
				select l).Take(6))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSO() + item3);
			}
		}
		string dir = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSo() + Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
		try
		{
			Directory.CreateDirectory(dir);
			List<string[]> list3 = Enumerable.Range(0, 3).Select(delegate(int num3)
			{
				string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBA();
				int num7 = num3;
				return HudArgs(Png(text4 + num7), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS());
			}).ToList();
			list3.Add(HudArgs(Png(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSP()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk()));
			int? num5 = (from h in RunChildren(list3)
				where h.Exit != 0
				select h).Select<(int, string), int?>((Func<(int, string), int?>)(((int Exit, string Out) h) => h.Exit)).FirstOrDefault();
			List<string> list4 = Enumerable.Range(0, 3).Select(delegate(int num3)
			{
				string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBA();
				int num6 = num3;
				return HashFile(Png(text3 + num6));
			}).ToList();
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSp();
			string got3;
			if (num5.HasValue)
			{
				int valueOrDefault = num5.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSq());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				got3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else if (!AllSame(list4))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
				defaultInterpolatedStringHandler.AppendFormatted(list4.Distinct().Count());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSQ());
				got3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				got3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUZ();
			}
			string want = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUZ();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSR());
			defaultInterpolatedStringHandler.AppendFormatted(3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSr());
			C(name3, got3, want, defaultInterpolatedStringHandler.ToStringAndClear());
			string text2 = HashFile(Png(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSP()));
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSS();
			string got4 = ((text2 != null && list4[0] != null) ? (AllSame((IReadOnlyCollection<string?>)(object)new string[2]
			{
				list4[0],
				text2
			}) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSs());
			C(name4, got4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bST());
		}
		finally
		{
			try
			{
				Directory.Delete(dir, recursive: true);
			}
			catch
			{
			}
		}
		Console.WriteLine();
		List<string[]> list5 = new List<string[]>();
		list5.Add(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.acL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSH()
		});
		(int, string) tuple = RunChildren(list5)[0];
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSt();
		string got5;
		if (tuple.Item1 != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSq());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
			got5 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			got5 = tuple.Item2;
		}
		C(name5, got5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSu());
		Console.WriteLine();
		string value2;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSV());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSv();
		}
		Console.WriteLine(value2);
		return (_fails != 0) ? 1 : 0;
		string Png(string tag)
		{
			return Path.Combine(dir, tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uy());
		}
	}

	private static string Why(Row r)
	{
		string key = r.Key;
		string text = ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSW()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSy() : ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSZ() : ((key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSX()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSz() : ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSx())) ? ((!(key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bSY())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsa()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsA()))));
		string text2 = text;
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsB() + r.Gdip + ((text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + text2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static List<Row> Resolve(List<FaceFile> oracle)
	{
		List<Row> list = new List<Row>();
		(string, GcWeight, string)[] expected = Expected;
		for (int i = 0; i < expected.Length; i++)
		{
			var (brand, weight, want) = expected[i];
			using Font font = ((brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb()) ? GcFonts.Latin(9f, weight) : GcFonts.Persian(9f, weight));
			list.Add(new Row(((brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsC()) + weight, Identify(font.FontFamily, font.Style, oracle.Where((FaceFile o) => o.Brand == brand).ToList()), font.FontFamily.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + font.Style, want));
		}
		return list;
	}

	private static string TableText(List<Row> rows)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), rows.Select(delegate(Row r)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
			defaultInterpolatedStringHandler.AppendFormatted(r.Key);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler.AppendFormatted(r.Face);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(r.Gdip);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	private static string SharedCollectionRegular(List<FaceFile> oracle)
	{
		Assembly assembly = typeof(GcFonts).Assembly;
		PrivateFontCollection privateFontCollection = new PrivateFontCollection();
		string[] manifestResourceNames = assembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsD(), StringComparison.OrdinalIgnoreCase))
			{
				byte[] array = ReadResource(assembly, text);
				nint num = Marshal.AllocCoTaskMem(array.Length);
				Marshal.Copy(array, 0, num, array.Length);
				privateFontCollection.AddMemoryFont(num, array.Length);
			}
		}
		using FontFamily family = new FontFamily(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb(), privateFontCollection);
		string text2 = Identify(family, FontStyle.Regular, oracle.Where((FaceFile o) => o.Brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsb()).ToList());
		GC.KeepAlive(privateFontCollection);
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsd() + text2;
	}

	private static string Identify(FontFamily family, FontStyle style, List<FaceFile> faces)
	{
		using Bitmap bitmap = new Bitmap(1, 1, PixelFormat.Format32bppPArgb);
		bitmap.SetResolution(96f, 96f);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
		using StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
		};
		using Font font = new Font(family, 1000f, style, GraphicsUnit.Pixel);
		float w = graphics.MeasureString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsE(), font, PointF.Empty, stringFormat).Width;
		List<FaceFile> list = faces.Where((FaceFile x) => Math.Abs(Norm(x) - w) <= 0.5f).ToList();
		return (list.Count == 1) ? list[0].File : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bse() + w.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
	}

	private static float Norm(FaceFile f)
	{
		return (float)f.Advance * 1000f / (float)f.UnitsPerEm;
	}

	private static string WeightName(string file)
	{
		string fileNameWithoutExtension;
		int num = (fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file)).LastIndexOf('-') + 1;
		return fileNameWithoutExtension.Substring(num, fileNameWithoutExtension.Length - num);
	}

	private static string[] HudArgs(string png, string size)
	{
		return new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajJ(),
			png,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajj(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajK(),
			size,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsF()
		};
	}

	private static List<(int Exit, string Out)> RunChildren(List<string[]> jobs)
	{
		string exe = Environment.ProcessPath ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVo());
		Task[] array = jobs.Select((string[] a) => Task.Run(() => RunChild(exe, a))).ToArray();
		Task[] array2;
		Task.WaitAll(array2 = array);
		return ((IEnumerable<Task<(int, string)>>)array2).Select((Task<(int Exit, string Out)> t) => t.Result).ToList();
	}

	private static (int Exit, string Out) RunChild(string exe, string[] args)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(exe)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		foreach (string item in args)
		{
			processStartInfo.ArgumentList.Add(item);
		}
		using Process process = Process.Start(processStartInfo) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsf());
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		if (!process.WaitForExit(120000))
		{
			try
			{
				process.Kill(entireProcessTree: true);
			}
			catch
			{
			}
			return (Exit: -1, Out: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG());
		}
		return (Exit: process.ExitCode, Out: (task.Result + task2.Result).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ()).TrimEnd());
	}

	private static string? HashFile(string path)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		return Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
	}

	private static bool AllSame(IReadOnlyCollection<string?> hashes)
	{
		if (hashes.Count > 0 && hashes.All((string h) => h != null))
		{
			return hashes.Distinct().Count() == 1;
		}
		return false;
	}

	private static List<FaceFile> ReadOracle()
	{
		Assembly assembly = typeof(GcFonts).Assembly;
		List<FaceFile> list = new List<FaceFile>();
		foreach (string item in assembly.GetManifestResourceNames().OrderBy<string, string>((string n) => n, StringComparer.Ordinal))
		{
			if (!item.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsD(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			int num = item.LastIndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsg(), StringComparison.Ordinal);
			if (num >= 0)
			{
				string text = item;
				int num2 = num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsg().Length;
				string file = text.Substring(num2, text.Length - num2);
				string text2 = Brands.FirstOrDefault((string b) => file.StartsWith(b + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw(), StringComparison.Ordinal));
				if (text2 != null)
				{
					byte[] f = ReadResource(assembly, item);
					list.Add(new FaceFile(file, text2, U16(f, Table(f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsH()) + 18), ProbeAdvance(f)));
				}
			}
		}
		return list;
	}

	private static byte[] ReadResource(Assembly asm, string name)
	{
		using Stream stream = asm.GetManifestResourceStream(name) ?? throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsh() + name);
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	private static int U16(byte[] f, int o)
	{
		return (f[o] << 8) | f[o + 1];
	}

	private static int U32(byte[] f, int o)
	{
		return (f[o] << 24) | (f[o + 1] << 16) | (f[o + 2] << 8) | f[o + 3];
	}

	private static int Table(byte[] f, string tag)
	{
		int num = U16(f, 4);
		for (int i = 0; i < num; i++)
		{
			int num2 = 12 + 16 * i;
			if (f[num2] == tag[0] && f[num2 + 1] == tag[1] && f[num2 + 2] == tag[2] && f[num2 + 3] == tag[3])
			{
				return U32(f, num2 + 8);
			}
		}
		throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsI() + tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsi());
	}

	private static int ProbeAdvance(byte[] f)
	{
		int num = Table(f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsJ());
		int num2 = U16(f, Table(f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsj()) + 34);
		int num3 = Table(f, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsK());
		int num4 = -1;
		for (int i = 0; i < U16(f, num3 + 2); i++)
		{
			int num5 = num3 + 4 + 8 * i;
			if (U16(f, num5) == 3 && U16(f, num5 + 2) == 1)
			{
				num4 = num3 + U32(f, num5 + 4);
				break;
			}
		}
		if (num4 < 0 || U16(f, num4) != 4)
		{
			throw new InvalidDataException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsk());
		}
		int num6 = U16(f, num4 + 6) / 2;
		int num7 = num4 + 14;
		int num8 = num7 + 2 * num6 + 2;
		int num9 = num8 + 2 * num6;
		int num10 = num9 + 2 * num6;
		int num11 = 0;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsE();
		foreach (char c in text)
		{
			int num12 = 0;
			for (int k = 0; k < num6; k++)
			{
				if (c > U16(f, num7 + 2 * k))
				{
					continue;
				}
				int num13 = U16(f, num8 + 2 * k);
				if (c >= num13)
				{
					short num14 = (short)U16(f, num9 + 2 * k);
					int num15 = U16(f, num10 + 2 * k);
					if (num15 == 0)
					{
						num12 = (c + num14) & 0xFFFF;
						break;
					}
					int num16 = U16(f, num10 + 2 * k + num15 + 2 * (c - num13));
					num12 = ((num16 != 0) ? ((num16 + num14) & 0xFFFF) : 0);
				}
				break;
			}
			if (num12 == 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsL());
				defaultInterpolatedStringHandler.AppendFormatted((int)c, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsl());
				throw new InvalidDataException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			num11 += U16(f, num + 4 * Math.Min(num12, num2 - 1));
		}
		return num11;
	}
}
