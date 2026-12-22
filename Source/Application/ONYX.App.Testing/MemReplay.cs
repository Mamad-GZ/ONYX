using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class MemReplay
{
	private static bool _capChecked;

	private static readonly Regex RxProfile = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcC());

	private static readonly Regex RxPlan = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDD());

	private static readonly Regex RxStock = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGF());

	private static readonly Regex RxClean = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGf());

	private static readonly Regex RxDone = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDG());

	private static readonly Regex RxCleanBw = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcF());

	private static readonly Regex RxRegress = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcO());

	private static readonly Regex RxFloor = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDJ());

	private static readonly string[] MustRun = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcA(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDB(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGg()
	};

	internal static int Run(string[] roots)
	{
		List<string> list = Collect(roots);
		if (list.Count == 0)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfA());
			return 3;
		}
		int fails = 0;
		Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.Ordinal);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<string> list2 = new List<string>();
		string[] array2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string item in list.OrderBy((string x) => x))
		{
			string[] array;
			try
			{
				array = ReadLog(item);
			}
			catch (Exception ex)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adt());
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(item));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				continue;
			}
			num++;
			string fileName = Path.GetFileName(item);
			if (!array.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPA())))
			{
				continue;
			}
			num2++;
			int num4 = 0;
			foreach (Match item2 in array.SelectMany((string l) => RxProfile.Matches(l).Cast<Match>()))
			{
				string value6 = item2.Groups[1].Value;
				int num5 = int.Parse(item2.Groups[2].Value);
				int num6 = int.Parse(item2.Groups[3].Value);
				int num7 = GpuTuneService.MemFinalOffsetKhz(num6 * 1000, value6, null) / 1000;
				int num8 = GpuTuneService.MemFinalOffsetKhz(num6 * 1000 + 999, value6, null) / 1000;
				num4++;
				if (num7 != num8)
				{
					num3++;
					string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfa() + fileName;
					bool flag4 = num5 == num7 || num5 == num8;
					string value7;
					if (num5 != num7 && num5 != num8)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfB());
						defaultInterpolatedStringHandler.AppendFormatted(value6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfb());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfC());
						defaultInterpolatedStringHandler.AppendFormatted(num7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
						defaultInterpolatedStringHandler.AppendFormatted(num8);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfc());
						defaultInterpolatedStringHandler.AppendFormatted(num5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value7 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azD());
						defaultInterpolatedStringHandler.AppendFormatted(value6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfb());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfD());
						defaultInterpolatedStringHandler.AppendFormatted(num5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfd());
						defaultInterpolatedStringHandler.AppendFormatted(num7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
						defaultInterpolatedStringHandler.AppendFormatted(num8);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfE());
						value7 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					R(text3, flag4, value7);
				}
				else
				{
					string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfa() + fileName;
					bool flag5 = num7 == num5;
					string value8;
					if (num7 != num5)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfB());
						defaultInterpolatedStringHandler.AppendFormatted(value6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfb());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfe());
						defaultInterpolatedStringHandler.AppendFormatted(num7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfF());
						defaultInterpolatedStringHandler.AppendFormatted(num5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value8 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azD());
						defaultInterpolatedStringHandler.AppendFormatted(value6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfb());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfD());
						defaultInterpolatedStringHandler.AppendFormatted(num5);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						value8 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					R(text4, flag5, value8);
				}
			}
			Match match = array.Select((string l) => RxStock.Match(l)).FirstOrDefault((Match x) => x.Success);
			if (!_capChecked)
			{
				_capChecked = true;
				(int, int, int) tuple = GpuTuneService.MemSweepPlan(0, 3000000);
				num4++;
				string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cff();
				bool flag6 = tuple.Item2 <= 200000;
				string value9;
				if (tuple.Item2 > 200000)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfG());
					defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfg());
					value9 = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfH();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfh());
					defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfI());
					value9 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				R(text5, flag6, value9);
				(int, int, int) tuple2 = GpuTuneService.MemSweepPlan(4050000, 1000000);
				num4++;
				string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfi();
				bool flag7 = tuple2.Item2 == 324000;
				string value10;
				if (tuple2.Item2 != 324000)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfJ());
					defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfj());
					value10 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					value10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfK();
				}
				R(text6, flag7, value10);
			}
			Match match2 = array.Select((string l) => RxPlan.Match(l)).FirstOrDefault((Match x) => x.Success);
			if (match != null && match.Success && match2 != null && match2.Success)
			{
				int num9 = int.Parse(match.Groups[1].Value) * 1000;
				int num10 = int.Parse(match2.Groups[1].Value) * 1000;
				int num11 = int.Parse(match2.Groups[2].Value);
				int num12 = int.Parse(match2.Groups[3].Value);
				(int, int, int) tuple3 = GpuTuneService.MemSweepPlan(num9, num10);
				bool num13 = tuple3.Item2 / 1000 == num11 && tuple3.Item3 / 1000 == num12;
				num4++;
				string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfk() + fileName;
				bool flag8 = num13;
				string value11;
				if (!num13)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfL());
					defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfl());
					defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item3 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfM());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfm());
					defaultInterpolatedStringHandler.AppendFormatted(num11);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(num12);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfN());
					defaultInterpolatedStringHandler.AppendFormatted(num9 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfn());
					defaultInterpolatedStringHandler.AppendFormatted(num10 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
					value11 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfo());
					defaultInterpolatedStringHandler.AppendFormatted(num9 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfP());
					defaultInterpolatedStringHandler.AppendFormatted(num10 / 1000);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfp());
					defaultInterpolatedStringHandler.AppendFormatted(num11);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfl());
					defaultInterpolatedStringHandler.AppendFormatted(num12);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					value11 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				R(text7, flag8, value11);
				List<int> list3 = (from x in (from x in array.SelectMany((string l) => RxClean.Matches(l).Cast<Match>())
						select int.Parse(x.Groups[1].Value)).Distinct()
					orderby x
					select x).ToList();
				if (list3.Count > 0)
				{
					int num14 = Math.Max(1, tuple3.Item3);
					HashSet<int> grid = new HashSet<int>();
					for (int i = 1; i * num14 <= tuple3.Item2; i++)
					{
						grid.Add(i * num14 / 1000);
					}
					List<int> list4 = list3.Where((int o) => !grid.Contains(o)).ToList();
					num4++;
					string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfQ() + fileName;
					bool flag9 = list4.Count == 0;
					string value12;
					if (list4.Count != 0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfq());
						defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list4.Take(6)));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bHV());
						defaultInterpolatedStringHandler.AppendFormatted(num14);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfR());
						defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfr());
						value12 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
						defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfS());
						defaultInterpolatedStringHandler.AppendFormatted(num14 / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfs());
						value12 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					R(text8, flag9, value12);
				}
			}
			foreach (Match item3 in array.SelectMany((string l) => RxDone.Matches(l).Cast<Match>()))
			{
				int num15 = int.Parse(item3.Groups[1].Value);
				int num16 = int.Parse(item3.Groups[2].Value);
				string value13 = item3.Groups[3].Value;
				int num17 = GpuTuneService.MemFinalOffsetKhz(num15 * 1000, value13, null) / 1000;
				int num18 = GpuTuneService.MemFinalOffsetKhz(num15 * 1000 + 999, value13, null) / 1000;
				num4++;
				string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfT() + fileName;
				bool flag10 = num16 == num17 || num16 == num18;
				string value14;
				if (num16 != num17 && num16 != num18)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cft());
					defaultInterpolatedStringHandler.AppendFormatted(num17);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfF());
					defaultInterpolatedStringHandler.AppendFormatted(num16);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfU());
					defaultInterpolatedStringHandler.AppendFormatted(num15);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfu());
					defaultInterpolatedStringHandler.AppendFormatted(value13);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					value14 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfV());
					defaultInterpolatedStringHandler.AppendFormatted(num15);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfv());
					defaultInterpolatedStringHandler.AppendFormatted(value13);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfW());
					defaultInterpolatedStringHandler.AppendFormatted(num16);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					value14 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				R(text9, flag10, value14);
			}
			foreach (Match item4 in array.SelectMany((string l) => RxFloor.Matches(l).Cast<Match>()))
			{
				if (match2 != null && match2.Success)
				{
					int num19 = int.Parse(item4.Groups[1].Value) * 1000;
					int stepKhz = int.Parse(match2.Groups[3].Value) * 1000;
					int sweepMaxKhz = int.Parse(match2.Groups[2].Value) * 1000;
					bool num20 = GpuTuneService.MemBoundaryUnknown(num19, num19, stepKhz, sweepMaxKhz);
					num4++;
					string text10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfw() + fileName;
					bool flag11 = num20;
					string value15;
					if (!num20)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfX());
						defaultInterpolatedStringHandler.AppendFormatted(num19 / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfx());
						value15 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfY());
						defaultInterpolatedStringHandler.AppendFormatted(num19 / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfy());
						value15 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					R(text10, flag11, value15);
				}
			}
			List<(int, double)> list5 = new List<(int, double)>();
			array2 = array;
			foreach (string input in array2)
			{
				Match match3 = RxCleanBw.Match(input);
				if (match3.Success)
				{
					list5.Add((int.Parse(match3.Groups[1].Value), double.Parse(match3.Groups[2].Value)));
					continue;
				}
				Match match4 = RxRegress.Match(input);
				if (match4.Success)
				{
					list5.Add((int.Parse(match4.Groups[1].Value), double.Parse(match4.Groups[2].Value)));
					continue;
				}
				Match match5 = RxDone.Match(input);
				if (!match5.Success)
				{
					continue;
				}
				int num21 = int.Parse(match5.Groups[1].Value);
				if (list5.Count > 0)
				{
					double num22 = 0.0;
					int num23 = 0;
					foreach (var (num24, num25) in list5)
					{
						if (VramSweepRules.Regressed(num25, num22))
						{
							break;
						}
						num22 = Math.Max(num22, num25);
						num23 = num24;
					}
					num4++;
					string text11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfZ() + fileName;
					bool flag12 = num23 == num21;
					string value16;
					if (num23 != num21)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfz());
						defaultInterpolatedStringHandler.AppendFormatted(num23);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGA());
						defaultInterpolatedStringHandler.AppendFormatted(num21);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGa());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
						defaultInterpolatedStringHandler.AppendFormatted(list5.Count);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGB());
						value16 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
						defaultInterpolatedStringHandler.AppendFormatted(list5.Count);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGb());
						defaultInterpolatedStringHandler.AppendFormatted(num23);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGC());
						value16 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					R(text11, flag12, value16);
				}
				list5.Clear();
			}
			if (num4 == 0)
			{
				list2.Add(fileName);
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFV());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFv());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGc());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (KeyValuePair<string, int> item5 in counts.OrderBy((KeyValuePair<string, int> k) => k.Key))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afK());
			defaultInterpolatedStringHandler.AppendFormatted<string>(item5.Key, -24);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item5.Value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFN());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (num3 > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGD());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (list2.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFQ());
			defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGd());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		array2 = MustRun;
		foreach (string text12 in array2)
		{
			if (!counts.ContainsKey(text12))
			{
				fails++;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
				defaultInterpolatedStringHandler.AppendFormatted<string>(text12, -56);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afP());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		string value17;
		if (fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGE());
			defaultInterpolatedStringHandler.AppendFormatted(fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value17 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CGe();
		}
		Console.WriteLine(value17);
		return (fails != 0) ? 1 : 0;
		void R(string text2, bool flag3, string value5)
		{
			string key = text2.Split('/')[0];
			counts[key] = ((!counts.TryGetValue(key, out var value18)) ? 1 : (value18 + 1));
			if (!flag3)
			{
				fails++;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler2.AppendFormatted<string>(flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(text2, -56);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(value5);
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
	}

	internal static List<string> CorpusFiles(string[] roots)
	{
		return Collect(roots);
	}

	internal static string[] ReadLogLines(string path)
	{
		return ReadLog(path);
	}

	private static List<string> Collect(string[] roots)
	{
		List<string> list = roots.ToList();
		if (list.Count == 0)
		{
			for (DirectoryInfo directoryInfo = new DirectoryInfo(AppContext.BaseDirectory); directoryInfo != null; directoryInfo = directoryInfo.Parent)
			{
				string text = Path.Combine(directoryInfo.FullName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ada());
				if (Directory.Exists(text))
				{
					list.Add(text);
					break;
				}
			}
		}
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			try
			{
				if (File.Exists(item))
				{
					list2.Add(item);
				}
				else if (Directory.Exists(item))
				{
					list2.AddRange(from x in Directory.EnumerateFiles(item, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adB(), SearchOption.AllDirectories)
						where x.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cxe(), StringComparison.OrdinalIgnoreCase) || x.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fye(), StringComparison.OrdinalIgnoreCase)
						select x);
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adb());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		return list2.Select(Path.GetFullPath).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static string[] ReadLog(string path)
	{
		using Stream stream = File.OpenRead(path);
		using Stream stream2 = (path.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BCl(), StringComparison.OrdinalIgnoreCase) ? new GZipStream(stream, CompressionMode.Decompress) : stream);
		using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
		return streamReader.ReadToEnd().Split('\n');
	}
}
