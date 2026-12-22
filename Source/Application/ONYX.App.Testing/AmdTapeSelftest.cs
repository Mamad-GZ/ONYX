using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AmdTapeSelftest
{
	internal static int Run(string? dir)
	{
		if (dir == null)
		{
			dir = FindCorpus();
		}
		if (dir == null || !Directory.Exists(dir))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLJ());
			return 1;
		}
		int pass = 0;
		int fail = 0;
		CheckGateEvidenceContracts(Chk);
		List<AmdTape> list = new List<AmdTape>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		int num = 0;
		foreach (string item2 in Directory.GetFiles(dir).OrderBy<string, string>((string x) => x, StringComparer.Ordinal))
		{
			IEnumerable<string> source;
			try
			{
				source = ReadAll(item2);
			}
			catch
			{
				continue;
			}
			List<string> list2 = source.ToList();
			if (!list2.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyF(), StringComparison.Ordinal)))
			{
				continue;
			}
			foreach (AmdTape item3 in AmdTape.ParseAll(Path.GetFileName(item2), list2))
			{
				string skipReason = item3.SkipReason;
				if (skipReason != null)
				{
					dictionary[skipReason] = dictionary.GetValueOrDefault(skipReason) + 1;
					continue;
				}
				if (item3.RunId.Length > 0 && !hashSet2.Add(item3.RunId))
				{
					num++;
					continue;
				}
				list.Add(item3);
				if (item3.Gpu.Length > 0)
				{
					hashSet.Add(item3.Gpu.Split('|')[0].Trim());
				}
			}
		}
		List<AmdTape> list3 = new List<AmdTape>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		List<AmdTape> list4 = new List<AmdTape>();
		foreach (string item4 in Directory.GetFiles(dir).OrderBy<string, string>((string x) => x, StringComparer.Ordinal))
		{
			List<string> list5;
			try
			{
				list5 = ReadAll(item4).ToList();
			}
			catch
			{
				continue;
			}
			if (!list5.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyF(), StringComparison.Ordinal)))
			{
				continue;
			}
			foreach (AmdTape item5 in AmdTape.ParseAll(Path.GetFileName(item4), list5))
			{
				string coolSkipReason = item5.CoolSkipReason;
				if (coolSkipReason != null)
				{
					dictionary2[coolSkipReason] = dictionary2.GetValueOrDefault(coolSkipReason) + 1;
				}
				else
				{
					list3.Add(item5);
				}
				if (item5.MaxCoolSkipReason == null)
				{
					list4.Add(item5);
				}
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLj());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLK());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (KeyValuePair<string, int> item6 in dictionary2.OrderByDescending((KeyValuePair<string, int> k) => k.Value))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLk());
			defaultInterpolatedStringHandler.AppendFormatted(item6.Value, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(item6.Key);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<string> list6 = new List<string>();
		foreach (AmdTape item7 in list3)
		{
			string text11 = EngineShadow.AmdCoolVerdict(item7, delegate(string m)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb() + m);
			});
			if (text11 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL())
			{
				num2++;
			}
			else if (!(text11 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl()))
			{
				num3++;
				if (item7.CoolFieldWhy.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLM(), StringComparison.Ordinal))
				{
					num4++;
				}
				else
				{
					list6.Add(item7.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLm() + item7.CoolFieldWhy + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
				}
			}
		}
		string text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLN();
		bool flag9 = list3.Count >= 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLO());
		Chk(text12, flag9, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLo());
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLP();
		bool flag10 = num2 + num3 == list3.Count;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLp());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLQ());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		Chk(text13, flag10, defaultInterpolatedStringHandler.ToStringAndClear());
		int value = list3.Count((AmdTape amdTape5) => amdTape5.Cool.Value.AppliedPowerPct < 0);
		string text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLq();
		AmdTape amdTape6 = AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLR(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLr(),
			text14
		});
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLS();
		bool flag11 = amdTape6.CoolSavedPowerPct == -15 && amdTape6.Cool.Value.AppliedPowerPct == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLs());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape6.CoolSavedPowerPct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLT());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape6.Cool?.AppliedPowerPct);
		Chk(text15, flag11, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdTape amdTape7 = AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLt(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLu()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLV(), amdTape7.CoolSavedPowerPct == 0, $"{amdTape7.CoolSavedPowerPct}");
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLv());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLW());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLw());
		double num5 = GpuTuneService.AmdCoolPerfFloorPct(-1);
		double num6 = GpuTuneService.AmdCoolPerfFloorPct(0);
		string text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLX();
		bool flag12 = 92.0 < num5 && 92.0 >= num6;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLx());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLY());
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		Chk(text16, flag12, defaultInterpolatedStringHandler.ToStringAndClear());
		string text17 = EngineShadow.AmdCoolVerdict(AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLy(), Tape(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLz())), delegate
		{
		});
		string text18 = EngineShadow.AmdCoolVerdict(AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlA(), Tape(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bla(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLz())), delegate
		{
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlB(), text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl() && text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLx() + text17 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLY() + text18);
		int num7 = list3.Count((AmdTape amdTape5) => amdTape5.Cool.Value.FromSoak);
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blb();
		bool flag13 = num7 == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlC());
		Chk(text19, flag13, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blc());
		string text20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlD().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bld(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlE());
		AmdTape amdTape8 = AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ble(), new string[2]
		{
			text20,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlF()
		});
		AmdTape.CoolObs? cool = amdTape8.Cool;
		int num8;
		if (cool.HasValue)
		{
			AmdTape.CoolObs valueOrDefault = cool.GetValueOrDefault();
			if (valueOrDefault.StockHotC.GetValueOrDefault() == 84f)
			{
				num8 = ((!valueOrDefault.EffHotC.HasValue) ? 1 : 0);
				goto IL_0966;
			}
		}
		num8 = 0;
		goto IL_0966;
		IL_0966:
		bool num9 = (byte)num8 != 0;
		string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blf();
		bool flag14 = num9;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlG());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape8.Cool?.StockHotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blg());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape8.Cool?.EffHotC);
		Chk(text21, flag14, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdTape amdTape9 = AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlH(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlF()
		});
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blh();
		cool = amdTape9.Cool;
		bool flag15 = cool.HasValue && cool.GetValueOrDefault().EffHotC.GetValueOrDefault() == 87f;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlI());
		defaultInterpolatedStringHandler.AppendFormatted(amdTape9.Cool?.EffHotC);
		Chk(text22, flag15, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bli(), list6.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlJ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list6));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blj(), num4 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlK());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blk());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlL());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bll());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlM());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blm());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLK());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		List<string> list7 = new List<string>();
		foreach (AmdTape item8 in list4)
		{
			string failedClause;
			string text23 = EngineShadow.AmdMaxCoolVerdict(item8, out failedClause, delegate(string m)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb() + m);
			});
			if (text23 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL())
			{
				num10++;
			}
			else if (text23 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN())
			{
				num12++;
			}
			else if (!(text23 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl()))
			{
				num11++;
				if (item8.MaxCoolFieldWhy.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bln(), StringComparison.Ordinal))
				{
					num13++;
				}
				else if (field(item8) && failedClause == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlO())
				{
					num14++;
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item8.Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blo());
					defaultInterpolatedStringHandler.AppendFormatted(Trunc(item8.MaxCoolFieldWhy));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlP());
					defaultInterpolatedStringHandler.AppendFormatted(failedClause);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
					list7.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blp());
				defaultInterpolatedStringHandler.AppendFormatted(item8.Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlQ());
				defaultInterpolatedStringHandler.AppendFormatted(Trunc(item8.MaxCoolFieldWhy));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blq());
				defaultInterpolatedStringHandler.AppendFormatted(failedClause);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlR());
		defaultInterpolatedStringHandler.AppendFormatted(num10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlL());
		defaultInterpolatedStringHandler.AppendFormatted(num11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bll());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(num13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blr());
		defaultInterpolatedStringHandler.AppendFormatted(num14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlS());
		defaultInterpolatedStringHandler.AppendFormatted(num12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bls());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		int num15 = list4.Count((AmdTape x) => x.MaxCoolVs.Value.AppliedFmaxMhz != 0);
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlT();
		bool flag16 = num15 == list4.Count;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num15);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blt());
		Chk(text24, flag16, defaultInterpolatedStringHandler.ToStringAndClear());
		int num16 = list4.Count((AmdTape x) => x.MaxCoolVs.Value.PowerFloor > 0.0 && x.MaxCoolVs.Value.TempFloor > 0.0);
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlU();
		bool flag17 = num16 == list4.Count;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blu());
		Chk(text25, flag17, defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlV());
		int num17 = list4.Count(delegate(AmdTape x)
		{
			AmdTape.MaxCoolObs? maxCoolVs2 = x.MaxCoolVs;
			if (maxCoolVs2.HasValue)
			{
				AmdTape.MaxCoolObs valueOrDefault6 = maxCoolVs2.GetValueOrDefault();
				float? stockW = valueOrDefault6.StockW;
				if (stockW.HasValue)
				{
					float valueOrDefault7 = stockW.GetValueOrDefault();
					float? baseW = valueOrDefault6.BaseW;
					if (baseW.HasValue)
					{
						float valueOrDefault8 = baseW.GetValueOrDefault();
						return Math.Abs(valueOrDefault7 - valueOrDefault8) > 0.01f;
					}
				}
			}
			return false;
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blv(), num17 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlW());
		int num18 = list4.Count(delegate(AmdTape x)
		{
			AmdTape.MaxCoolObs? maxCoolVs = x.MaxCoolVs;
			if (maxCoolVs.HasValue)
			{
				AmdTape.MaxCoolObs valueOrDefault3 = maxCoolVs.GetValueOrDefault();
				float? vsStockW = valueOrDefault3.VsStockW;
				if (vsStockW.HasValue)
				{
					float valueOrDefault4 = vsStockW.GetValueOrDefault();
					float? effW = valueOrDefault3.EffW;
					if (effW.HasValue)
					{
						float valueOrDefault5 = effW.GetValueOrDefault();
						effW = x.MaxCoolVs.Value.StockW;
						if (effW.HasValue)
						{
							return Math.Abs(effW.GetValueOrDefault() - (valueOrDefault5 + valueOrDefault4)) < 0.01f;
						}
						return false;
					}
				}
			}
			return true;
		});
		string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blw();
		bool flag18 = num18 == list4.Count;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		Chk(text26, flag18, defaultInterpolatedStringHandler.ToStringAndClear());
		int num19 = list4.Count((AmdTape x) => x.MaxCoolPerfPct <= 0.0);
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlX();
		bool flag19 = num12 > 0 && num12 <= num19;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blx());
		defaultInterpolatedStringHandler.AppendFormatted(num12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlY());
		defaultInterpolatedStringHandler.AppendFormatted(num19);
		Chk(text27, flag19, defaultInterpolatedStringHandler.ToStringAndClear());
		Func<string, string, string> func = EngineShadow.WorstVerdict;
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bly(), func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl() && func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL()));
		string text28 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlZ();
		bool flag20 = func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() && func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL() && func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask());
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Blz());
		defaultInterpolatedStringHandler.AppendFormatted(func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
		Chk(text28, flag20, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMA(), func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN() && func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ask() + func(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN()));
		int value2 = list4.Count((AmdTape x) => x.MaxCoolFieldAccepted == false && x.MaxCoolFieldWhy.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn(), StringComparison.Ordinal) && x.MaxCoolPerfPct > 0.0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMa());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMB());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMb());
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMC();
		bool flag21 = list4.Count >= 50;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn());
		defaultInterpolatedStringHandler.AppendFormatted(list4.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMc());
		Chk(text29, flag21, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMD(), list7.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list7));
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BME(), num14 > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMe());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMF());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLK());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (AmdTape item9 in list)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler.AppendFormatted<string>(item9.Gpu.Split('|')[0].Trim(), -26);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMf());
			defaultInterpolatedStringHandler.AppendFormatted(item9.StockScore, 6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(item9.Steps.Count, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMG());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMg());
			defaultInterpolatedStringHandler.AppendFormatted(item9.FieldCapMv, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (dictionary.Count > 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMH());
			foreach (KeyValuePair<string, int> item10 in dictionary.OrderByDescending((KeyValuePair<string, int> k) => k.Value))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
				defaultInterpolatedStringHandler.AppendFormatted(item10.Value, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted(item10.Key);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMh(), list.Count > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMI());
		string text30 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMi();
		bool flag22 = hashSet.Count >= 3;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn());
		defaultInterpolatedStringHandler.AppendFormatted(hashSet.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMJ());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), hashSet));
		Chk(text30, flag22, defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (AmdTape item11 in list)
		{
			string text31 = item11.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMj();
			bool flag23 = item11.FieldCapMv < 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMK());
			defaultInterpolatedStringHandler.AppendFormatted(item11.FieldCapMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			Chk(text31, flag23, defaultInterpolatedStringHandler.ToStringAndClear());
			Chk(item11.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMk(), item11.Steps.All((AmdTape.Step x) => x.Mv < 0) && item11.Steps.Zip(item11.Steps.Skip(1)).All(((AmdTape.Step First, AmdTape.Step Second) p) => p.Second.Mv < p.First.Mv), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BML() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), item11.Steps.Select((AmdTape.Step x) => x.Mv)));
			int num20 = item11.Steps.Min((AmdTape.Step x) => x.Mv);
			string text32 = item11.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMl();
			bool flag24 = item11.FieldCapMv >= num20;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMM());
			defaultInterpolatedStringHandler.AppendFormatted(item11.FieldCapMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMm());
			defaultInterpolatedStringHandler.AppendFormatted(num20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			Chk(text32, flag24, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMN());
		int num21 = 0;
		int num22 = 0;
		int num23 = 0;
		int num24 = 0;
		int num25 = 0;
		int num26 = 0;
		int num27 = 0;
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (AmdTape item12 in list)
		{
			AmdTapePort port = new AmdTapePort(item12);
			TuneCtx tuneCtx = new TuneCtx();
			GpuTuneService.NoiseFloor noiseFloor = new GpuTuneService.NoiseFloor(item12.NoiseScorePct, item12.NoisePowerW, item12.NoiseTempC, item12.NoiseMvSd, item12.NoiseMvQuantum, item12.NoiseTempQuantum, item12.NoisePowerQuantum, Measured: true, Pinned: false, 1);
			int floorMv;
			if (item12.SweepFloorMv == 0)
			{
				List<AmdTape.Step> steps = item12.Steps;
				floorMv = steps[steps.Count - 1].Mv;
			}
			else
			{
				floorMv = item12.SweepFloorMv;
			}
			AmdUvPhase.Setup s = new AmdUvPhase.Setup(floorMv, (item12.StepMv > 0) ? item12.StepMv : 15, item12.StockScore, noiseFloor.UnstableRatio, 0, (item12.StockMv > 0f) ? new float?(item12.StockMv) : null, (item12.StockClockMhz > 0f) ? new float?(item12.StockClockMhz) : null, noiseFloor.MvFloor, (item12.StockPowerW > 0f) ? new float?(item12.StockPowerW) : null, noiseFloor.PowerFloor, noiseFloor.ScoreGainFactor);
			TunePump.Drive(tuneCtx, AmdUvPhase.Run(tuneCtx, s, TuneEngine.Mutation.None), new LiveCardSink(port));
			AmdUvPhase.Outcome? amdUv = tuneCtx.AmdUv;
			bool flag25 = amdUv?.LeverDead ?? false;
			if (flag25)
			{
				num22++;
				if (amdUv.Value.Why == AmdUvPhase.Stop.LeverInverted)
				{
					num24++;
				}
				if (amdUv.Value.CapMv != 0)
				{
					num25++;
				}
			}
			bool flag26 = amdUv?.BoughtClock ?? false;
			if (flag26)
			{
				num23++;
				if (amdUv.Value.CapMv >= 0 || amdUv.Value.CapMv < item12.FieldCapMv)
				{
					num26++;
				}
				if (amdUv.Value.MarginMv != 4 * ((item12.StepMv > 0) ? item12.StepMv : 15))
				{
					num27++;
				}
			}
			bool flag27 = !flag25 && !flag26 && amdUv.HasValue && amdUv.GetValueOrDefault().CapMv == item12.FieldCapMv;
			if (flag27)
			{
				num21++;
			}
			if (flag26)
			{
				hashSet3.Add((item12.Gpu.Length > 0) ? item12.Gpu : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			}
			else if (!flag25)
			{
				hashSet4.Add((item12.Gpu.Length > 0) ? item12.Gpu : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zb());
			defaultInterpolatedStringHandler.AppendFormatted<string>(item12.Gpu.Split('|')[0].Trim(), -24);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMn());
			defaultInterpolatedStringHandler.AppendFormatted(amdUv?.CapMv, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMO());
			defaultInterpolatedStringHandler.AppendFormatted(item12.FieldCapMv, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMo());
			defaultInterpolatedStringHandler.AppendFormatted(flag27 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(AmdUvPhase.Wire(amdUv?.Why ?? AmdUvPhase.Stop.OurCap));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int num28 = 0;
		int num29 = 0;
		foreach (AmdTape item13 in list)
		{
			if (item13.MaxCoolFmaxMhz != 0 && !(item13.MaxCoolLoadClockMhz <= 0f))
			{
				num29++;
				int num30 = AmdMaxCoolPhase.FirstDelta(item13.MaxCoolLoadClockMhz, -1000);
				if (num30 == item13.MaxCoolFirstDeltaMhz)
				{
					num28++;
					continue;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMQ());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item13.Gpu.Split('|')[0].Trim(), -22);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMn());
				defaultInterpolatedStringHandler.AppendFormatted(num30);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMq());
				defaultInterpolatedStringHandler.AppendFormatted(item13.MaxCoolFirstDeltaMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		int num31 = 0;
		int num32 = 0;
		foreach (AmdTape item14 in list)
		{
			for (int i = 0; i + 1 < item14.MaxCoolTries.Count; i++)
			{
				num32++;
				(int, int, float) tuple = item14.MaxCoolTries[i];
				(int, int, float) tuple2 = item14.MaxCoolTries[i + 1];
				int num33 = AmdMaxCoolPhase.Deepen(tuple.Item2, tuple.Item3, (double)item14.MaxCoolLoadClockMhz * 0.93, (item14.MaxCoolDriverFloorMhz != 0) ? item14.MaxCoolDriverFloorMhz : (-100000));
				if (num33 == tuple2.Item2)
				{
					num31++;
					continue;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMR());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item14.Gpu.Split('|')[0].Trim(), -24);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMr());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMs());
				defaultInterpolatedStringHandler.AppendFormatted(num33);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMT());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMt());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMU());
				defaultInterpolatedStringHandler.AppendFormatted((double)item14.MaxCoolLoadClockMhz * 0.93, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (num32 > 0)
		{
			string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMu();
			bool flag28 = num31 == num32;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num31);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num32);
			Chk(text33, flag28, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMV());
		}
		int num34 = 0;
		int num35 = 0;
		int num36 = 0;
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>(StringComparer.Ordinal);
		List<string> list8 = new List<string>();
		foreach (AmdTape item15 in list)
		{
			foreach (AmdTape.Gate gate3 in item15.Gates)
			{
				string[] array = gate3.Label.Split(' ');
				string key = ((array != null && array.Length > 1) ? array[1] : gate3.Label);
				dictionary3[key] = dictionary3.GetValueOrDefault(key) + 1;
				if (!gate3.Passed)
				{
					num36++;
				}
				double num37 = HardGateFloor.ForLabel(gate3.Label, item15.StockScore, new GpuTuneService.NoiseFloor(item15.NoiseScorePct, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, Measured: true, Pinned: false, 1).UnstableRatio, item15.CombBaseScore, EngineTuning.Builtin.Gate);
				if (num37 <= 0.0 || gate3.Floor <= 0.0)
				{
					list8.Add(item15.Gpu.Split('|')[0].Trim() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + gate3.Label + ((num37 <= 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMv()));
					continue;
				}
				num34++;
				if (Math.Abs(Math.Round(num37) - gate3.Floor) <= 1.0)
				{
					num35++;
					continue;
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMw());
				defaultInterpolatedStringHandler.AppendFormatted<string>(item15.Gpu.Split('|')[0].Trim(), -24);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted<string>(gate3.Label, -34);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMn());
				defaultInterpolatedStringHandler.AppendFormatted(num37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMX());
				defaultInterpolatedStringHandler.AppendFormatted(gate3.Floor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (num34 > 0)
		{
			string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMx();
			bool flag29 = num35 == num34;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num35);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num34);
			Chk(text34, flag29, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMY());
		defaultInterpolatedStringHandler.AppendFormatted(dictionary3.Values.Sum());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMy());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), dictionary3.OrderByDescending((KeyValuePair<string, int> x) => x.Value).Select(delegate(KeyValuePair<string, int> x)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(x.Key);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler3.AppendFormatted(x.Value);
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		})));
		if (num36 == 0)
		{
			string text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMZ();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
			defaultInterpolatedStringHandler.AppendFormatted(dictionary3.Values.Sum());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMz());
			Console.WriteLine(text35 + defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmA());
		}
		int value3 = list.SelectMany((AmdTape x) => from _ in x.Gates.Where(delegate(AmdTape.Gate _)
			{
				AmdTape.Gate gate2 = _;
				return gate2.Label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRf(), StringComparison.Ordinal);
			})
			select new GpuTuneService.NoiseFloor(x.NoiseScorePct, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, Measured: true, Pinned: false, 1).UnstableRatio).Count((double r) => Math.Abs(r - 0.97) > 1E-09);
		int num38 = list.Sum((AmdTape x) => x.Gates.Count((AmdTape.Gate g) => g.Label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRf(), StringComparison.Ordinal)));
		if (num38 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bma());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
			defaultInterpolatedStringHandler.AppendFormatted(num38);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmb());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmC());
		}
		List<double> list9 = new List<double>();
		foreach (AmdTape item16 in list)
		{
			foreach (AmdTape.Gate gate4 in item16.Gates)
			{
				if (gate4.Passed && gate4.Floor > 0.0 && gate4.SoakScore > 0.0)
				{
					list9.Add(gate4.SoakScore / gate4.Floor - 1.0);
				}
			}
		}
		if (list9.Count > 0)
		{
			list9.Sort();
			int value4 = list9.Count((double h) => h < 0.05);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmc());
			defaultInterpolatedStringHandler.AppendFormatted(list9.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmd());
			defaultInterpolatedStringHandler.AppendFormatted(list9[0] * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmE());
			defaultInterpolatedStringHandler.AppendFormatted(list9[list9.Count / 2] * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bme());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmF());
			defaultInterpolatedStringHandler.AppendFormatted(list9[list9.Count - 1] * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
			defaultInterpolatedStringHandler.AppendFormatted(list9.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmf());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmG());
		}
		if (list8.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmg());
			defaultInterpolatedStringHandler.AppendFormatted(list8.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmH());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list8.Distinct()));
		}
		string text36 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmh();
		bool flag30 = num29 > 0 && num28 == num29;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num28);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num29);
		Chk(text36, flag30, defaultInterpolatedStringHandler.ToStringAndClear());
		int num39 = 0;
		int num40 = 0;
		int num41 = 0;
		int num42 = 0;
		int num43 = 0;
		int num44 = 0;
		int num45 = 0;
		int num46 = 0;
		int num47 = 0;
		int num48 = 0;
		int num49 = 0;
		foreach (AmdTape item17 in list)
		{
			AmdTape t3 = item17;
			if (t3.CombSteps.Count == 0 || t3.FieldCombMhz == 0 || t3.CombBaseScore <= 0.0)
			{
				continue;
			}
			num40++;
			AmdTapePort amdTapePort = new AmdTapePort(t3);
			TuneCtx tuneCtx2 = new TuneCtx();
			double combBaseScore = t3.CombBaseScore;
			int ceilingMhz;
			if (t3.CombCeilingMhz <= 0)
			{
				List<(int Mhz, double Score, double PctOfBase)> combSteps = t3.CombSteps;
				ceilingMhz = combSteps[combSteps.Count - 1].Mhz;
			}
			else
			{
				ceilingMhz = t3.CombCeilingMhz;
			}
			AmdCombinedPhase.Setup setup3 = new AmdCombinedPhase.Setup(combBaseScore, ceilingMhz, (t3.CombStepMhz > 0) ? t3.CombStepMhz : 30, t3.FieldCapMv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			TuneIntent.HardGate firstGatePlan = null;
			int scanBenches = 0;
			TuneOutcome tuneOutcome = TunePump.Drive(tuneCtx2, ObserveScan(AmdCombinedPhase.Run(tuneCtx2, setup3, TuneEngine.Mutation.None)), new LiveCardSink(amdTapePort));
			int item = t3.CombSteps.OrderByDescending(((int Mhz, double Score, double PctOfBase) x) => x.Score).First().Mhz;
			int expectedCandidate = GpuTuneService.AmdCoreMarginMhz(item, setup3.FatalMhz, setup3.Level, EngineTuning.Builtin.Margin);
			bool num50 = MatchesPlan(firstGatePlan, scanBenches);
			if (num50)
			{
				num43++;
			}
			string text37 = t3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmI();
			bool flag31 = num50;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmi());
			TuneIntent.HardGate hardGate = firstGatePlan;
			defaultInterpolatedStringHandler.AppendFormatted(((object)hardGate != null) ? new int?(hardGate.Levers.CoreOffsetKhz / 1000) : null);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmJ());
			defaultInterpolatedStringHandler.AppendFormatted(expectedCandidate);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmj());
			defaultInterpolatedStringHandler.AppendFormatted(scanBenches);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(t3.CombSteps.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmK());
			Chk(text37, flag31, defaultInterpolatedStringHandler.ToStringAndClear());
			int num51;
			if ((object)firstGatePlan != null)
			{
				TuneIntent.HardGate hardGate2 = firstGatePlan;
				if (!MatchesPlan(hardGate2 with
				{
					Levers = hardGate2.Levers with
					{
						CoreOffsetKhz = hardGate2.Levers.CoreOffsetKhz + 1000
					}
				}, scanBenches))
				{
					num51 = ((!MatchesPlan(hardGate2, t3.CombSteps.Count - 1)) ? 1 : 0);
					goto IL_2a1b;
				}
			}
			num51 = 0;
			goto IL_2a1b;
			IL_2a1b:
			bool flag32 = (byte)num51 != 0;
			Chk(t3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmk(), flag32, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmL());
			if (num50 && flag32 && item != t3.FieldCombMhz)
			{
				num44++;
			}
			AmdCombinedPhase.Outcome? amdCombined = tuneCtx2.AmdCombined;
			string text38 = EngineShadow.AmdCombinedVerdict(t3, delegate
			{
			});
			bool flag33 = tuneOutcome.Reason == AbortReason.MeasurementUnavailable && tuneOutcome.Failure.Kind == MeasurementFailureKind.CoverageUnavailable;
			if (flag33)
			{
				num41++;
				string text39 = t3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bml();
				bool flag34 = !tuneOutcome.Finished && !amdCombined.HasValue && text38 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BlN();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
				defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Reason);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmm());
				defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Failure.Key);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmN());
				defaultInterpolatedStringHandler.AppendFormatted(amdCombined?.GateWhy);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmn());
				defaultInterpolatedStringHandler.AppendFormatted(text38);
				Chk(text39, flag34, defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmO());
				defaultInterpolatedStringHandler.AppendFormatted<string>(t3.Gpu.Split('|')[0].Trim(), -21);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmo());
				defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Failure.Key);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmP());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (!flag33 && text38 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLL())
			{
				num39++;
				if (t3.CombSteps.OrderByDescending(((int Mhz, double Score, double PctOfBase) x) => x.Score).First().Mhz != t3.FieldCombMhz)
				{
					num42++;
				}
			}
			else if (!flag33)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmO());
				defaultInterpolatedStringHandler.AppendFormatted<string>(t3.Gpu.Split('|')[0].Trim(), -21);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmp());
				defaultInterpolatedStringHandler.AppendFormatted(amdCombined?.BestMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmQ());
				defaultInterpolatedStringHandler.AppendFormatted(t3.FieldCombMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmq());
				defaultInterpolatedStringHandler.AppendFormatted(amdTapePort.RanOutOfTape);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(amdCombined?.Why);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			AmdTape.Gate gate = t3.Gates.FirstOrDefault((AmdTape.Gate x) => x.Label.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZp(), StringComparison.Ordinal));
			string label = gate.Label;
			if (label == null || label.Length <= 0)
			{
				continue;
			}
			num49++;
			if (flag33)
			{
				num48++;
				continue;
			}
			if (amdCombined.HasValue)
			{
				AmdCombinedPhase.Outcome valueOrDefault2 = amdCombined.GetValueOrDefault();
				if (valueOrDefault2.ShippedMhz > 0)
				{
					string label2 = gate.Label;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmR());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.ShippedMhz);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					if (label2.Contains(defaultInterpolatedStringHandler.ToStringAndClear(), StringComparison.Ordinal))
					{
						num46++;
						if (valueOrDefault2.GateWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmr() == gate.Passed)
						{
							num45++;
							continue;
						}
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmS());
						defaultInterpolatedStringHandler.AppendFormatted<string>(t3.Gpu.Split('|')[0].Trim(), -21);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMg());
						defaultInterpolatedStringHandler.AppendFormatted(gate.Passed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bms());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmT());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.GateWhy);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmt());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.ShippedMhz);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmU());
						defaultInterpolatedStringHandler.AppendFormatted(gate.SoakScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmu());
						defaultInterpolatedStringHandler.AppendFormatted(gate.Floor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						continue;
					}
				}
			}
			num47++;
			bool MatchesPlan(TuneIntent.HardGate? plan, int measuredPoints)
			{
				if ((object)plan != null && expectedCandidate > 0 && plan.Levers.CoreOffsetKhz == expectedCandidate * 1000 && plan.Levers.AmdVoltCapMv == t3.FieldCapMv && plan.Levers.AmdPowerPct == setup3.PowerPct)
				{
					return measuredPoints >= t3.CombSteps.Count;
				}
				return false;
			}
			IEnumerable<TuneIntent> ObserveScan(IEnumerable<TuneIntent> phase)
			{
				foreach (TuneIntent item18 in phase)
				{
					if ((object)firstGatePlan == null && item18 is TuneIntent.Bench)
					{
						scanBenches++;
					}
					if (item18 is TuneIntent.HardGate hardGate3 && (object)firstGatePlan == null)
					{
						firstGatePlan = hardGate3;
					}
					yield return item18;
				}
			}
		}
		int value5 = list.Count((AmdTape x) => x.CombSteps.Count > 0 && x.FieldCombMhz > 0 && x.CombSteps.OrderByDescending(((int Mhz, double Score, double PctOfBase) y) => y.Score).First().Mhz != x.FieldCombMhz);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(165, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmV());
		defaultInterpolatedStringHandler.AppendFormatted(value5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(num40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmv());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmW());
		defaultInterpolatedStringHandler.AppendFormatted(num44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmw());
		defaultInterpolatedStringHandler.AppendFormatted(num42);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmX());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string text40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmx();
		bool flag35 = num44 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num44);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmY());
		Chk(text40, flag35, defaultInterpolatedStringHandler.ToStringAndClear());
		string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmy();
		bool flag36 = num40 > 0 && num43 == num40 && num39 + num41 == num40;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num39);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmZ());
		defaultInterpolatedStringHandler.AppendFormatted(num40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmz());
		defaultInterpolatedStringHandler.AppendFormatted(num41);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNA());
		Chk(text41, flag36, defaultInterpolatedStringHandler.ToStringAndClear());
		string text42 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNa();
		bool flag37 = num49 > 0 && num45 == num46 && num46 + num48 + num47 == num49;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 5);
		defaultInterpolatedStringHandler.AppendFormatted(num45);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNB());
		defaultInterpolatedStringHandler.AppendFormatted(num48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNb());
		defaultInterpolatedStringHandler.AppendFormatted(num47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNC());
		defaultInterpolatedStringHandler.AppendFormatted(num49);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNc());
		Chk(text42, flag37, defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(148, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BND());
		defaultInterpolatedStringHandler.AppendFormatted(num39);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNd());
		defaultInterpolatedStringHandler.AppendFormatted(num40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNE());
		defaultInterpolatedStringHandler.AppendFormatted(num41);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNe());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNF());
		defaultInterpolatedStringHandler.AppendFormatted(num43);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNf());
		defaultInterpolatedStringHandler.AppendFormatted(num45);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNG());
		defaultInterpolatedStringHandler.AppendFormatted(num48);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNg());
		defaultInterpolatedStringHandler.AppendFormatted(num47);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNH());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNh());
		int value6 = list.Count((AmdTape x) => x.CombBaseScore > 0.0 && x.CombSteps.Any(((int Mhz, double Score, double PctOfBase) st) => st.Score >= x.CombBaseScore * EngineTuning.Builtin.Scan.StableFloorRatio && st.Score < x.CombBaseScore * 0.97));
		int value7 = list.Count((AmdTape x) => x.CombSteps.Select(((int Mhz, double Score, double PctOfBase) st) => st.Score).Distinct().Count() != x.CombSteps.Count);
		List<int> list10 = list.SelectMany((AmdTape x) => from tr in x.MaxCoolTries.SkipLast(1)
			select (int)Math.Round((double)tr.ResultMhz - (double)x.MaxCoolLoadClockMhz * 0.93)).ToList();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNI());
		defaultInterpolatedStringHandler.AppendFormatted((list10.Count > 0) ? list10.Min().ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNJ());
		defaultInterpolatedStringHandler.AppendFormatted((list.Count > 0) ? list.Max((AmdTape x) => x.MaxCoolTries.Count) : 0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
		defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Amd.CoolMaxAttempts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(122, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNj());
		defaultInterpolatedStringHandler.AppendFormatted(value6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNk());
		defaultInterpolatedStringHandler.AppendFormatted(value7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNL());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string text43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNl();
		bool flag38 = num21 == list.Count - num22 - num23;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
		defaultInterpolatedStringHandler.AppendFormatted(num21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count - num22 - num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNM());
		defaultInterpolatedStringHandler.AppendFormatted(num22);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNm());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNN());
		Chk(text43, flag38, defaultInterpolatedStringHandler.ToStringAndClear());
		string text44 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNn();
		bool flag39 = num26 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num26);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNO());
		Chk(text44, flag39, defaultInterpolatedStringHandler.ToStringAndClear());
		string text45 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNo();
		bool flag40 = num27 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num27);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNP());
		Chk(text45, flag40, defaultInterpolatedStringHandler.ToStringAndClear());
		string text46 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNp();
		bool flag41 = num23 >= 30;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLn());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNQ());
		Chk(text46, flag41, defaultInterpolatedStringHandler.ToStringAndClear());
		string text47 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNq();
		bool flag42 = num25 == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
		defaultInterpolatedStringHandler.AppendFormatted(num25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNR());
		Chk(text47, flag42, defaultInterpolatedStringHandler.ToStringAndClear());
		string text48 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNr();
		bool flag43 = num23 + num24 > 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNS());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNs());
		defaultInterpolatedStringHandler.AppendFormatted(num24);
		Chk(text48, flag43, defaultInterpolatedStringHandler.ToStringAndClear());
		List<string> list11 = new List<string>();
		foreach (string item19 in hashSet3)
		{
			if (hashSet4.Contains(item19))
			{
				list11.Add(item19);
			}
		}
		string text49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNT();
		bool flag44 = list11.Count == 0;
		string text50;
		if (list11.Count != 0)
		{
			text50 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNt() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list11);
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
			defaultInterpolatedStringHandler.AppendFormatted(hashSet3.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNU());
			defaultInterpolatedStringHandler.AppendFormatted(hashSet4.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNu());
			text50 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(text49, flag44, text50);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNV());
		defaultInterpolatedStringHandler.AppendFormatted(num23);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNv());
		defaultInterpolatedStringHandler.AppendFormatted(num24);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNw());
		defaultInterpolatedStringHandler.AppendFormatted(num21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNX());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		string value8;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNx());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value8 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNZ());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNz());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnA());
			defaultInterpolatedStringHandler.AppendFormatted(hashSet.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bna());
			defaultInterpolatedStringHandler.AppendFormatted(num21);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnB());
			value8 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value8);
		return (fail != 0) ? 1 : 0;
		void Chk(string text9, bool flag8, string text10)
		{
			if (flag8)
			{
				pass++;
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text9 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + text10);
			}
		}
		static string[] Tape(string savedAxis, string perf)
		{
			string[] obj3 = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnj() + perf + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnK(),
				null
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(95, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnk());
			defaultInterpolatedStringHandler2.AppendFormatted(savedAxis);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnL());
			defaultInterpolatedStringHandler2.AppendFormatted(perf);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnl());
			obj3[1] = defaultInterpolatedStringHandler2.ToStringAndClear();
			return obj3;
		}
		static bool field(AmdTape x)
		{
			return x.MaxCoolFieldAccepted.GetValueOrDefault();
		}
	}

	private static void CheckGateEvidenceContracts(Action<string, bool, string> check)
	{
		LeverSet want = new LeverSet(90000, 0, 0, 0, -45, 0);
		AmdTape amdTape = Historical(passed: true);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnb(), amdTape.Gates.Count == 1 && amdTape.Gates[0].Passed && amdTape.Gates[0].SoakScore == 4000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnC());
		AmdTapePort amdTapePort = new AmdTapePort(amdTape);
		LeverWrite leverWrite = amdTapePort.Write(want);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnc(), leverWrite.Seat == LeverSeat.Seated && !leverWrite.AmdShapeReadBack && !leverWrite.AmdClockCeilingMhz.HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnD());
		TuneObs.Gate gate = RunGate(amdTapePort);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnd();
		bool arg2 = !gate.Ok && !gate.Died && gate.Failure.Kind == MeasurementFailureKind.CoverageUnavailable;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wu());
		defaultInterpolatedStringHandler.AppendFormatted(gate.Ok);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnE());
		defaultInterpolatedStringHandler.AppendFormatted(gate.Died);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bmm());
		defaultInterpolatedStringHandler.AppendFormatted(gate.Failure.Key);
		check(arg, arg2, defaultInterpolatedStringHandler.ToStringAndClear());
		BenchObserved benchObserved = amdTapePort.Light(20);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bne(), benchObserved.Failure.Kind == MeasurementFailureKind.CoverageUnavailable && !benchObserved.Died && (object)benchObserved.LightCoverage == null && benchObserved.Score == 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnF());
		BenchObserved benchObserved2 = amdTapePort.Burst(12);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnf(), benchObserved2.Failure.Kind == MeasurementFailureKind.CoverageUnavailable && !benchObserved2.Died, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnG());
		AmdTapePort amdTapePort2 = new AmdTapePort(Historical(passed: true, includeGate: false));
		amdTapePort2.Write(want);
		BenchObserved benchObserved3 = amdTapePort2.Bench(40, sampled: true);
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bng(), benchObserved3.Failure.Kind == MeasurementFailureKind.CoverageUnavailable && !benchObserved3.Died && !benchObserved3.TimedOut && amdTapePort2.RanOutOfTape == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnH());
		gate = RunGate(new AmdTapePort(Historical(passed: false)));
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnh(), !gate.Ok && !gate.Died && !gate.Failure.Present && gate.Soak.Score == 3800.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnI());
		check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bni(), GpuProfileRegressionSelftest.Run() == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnJ());
		static AmdTape Historical(bool passed, bool includeGate = true)
		{
			return AmdTape.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnM(), new string[5]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnN(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnn(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnO(),
				passed ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BnP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bno()
			}.Take(includeGate ? 5 : 3));
		}
		TuneObs.Gate RunGate(AmdTapePort port)
		{
			return (TuneObs.Gate)new LiveCardSink(port).Execute(new TuneIntent.HardGate(want, 3900.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bnp()));
		}
	}

	private static IEnumerable<string> ReadAll(string path)
	{
		if (!path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCl(), StringComparison.OrdinalIgnoreCase))
		{
			return File.ReadLines(path);
		}
		using FileStream stream = File.OpenRead(path);
		using GZipStream stream2 = new GZipStream(stream, CompressionMode.Decompress);
		using StreamReader streamReader = new StreamReader(stream2);
		return streamReader.ReadToEnd().Split('\n');
	}

	private static string Trunc(string s)
	{
		if (s.Length > 70)
		{
			return s.Substring(0, 70) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return s;
	}

	private static string? FindCorpus()
	{
		string text = AppContext.BaseDirectory;
		for (int i = 0; i < 8; i++)
		{
			if (text == null)
			{
				break;
			}
			if (text.Length <= 0)
			{
				break;
			}
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ada());
			if (Directory.Exists(text2))
			{
				return text2;
			}
			text = Path.GetDirectoryName(text);
		}
		return null;
	}
}
