using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class TrimSelftest
{
	private static int _fail;

	private const double TolSec = 0.2;

	private static void R(string name, bool ok, string failDetail)
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -38);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(failDetail);
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVc() + name;
		}
		Console.WriteLine(value);
		if (!ok)
		{
			_fail++;
		}
	}

	private static string PlanShape(string detail)
	{
		int num = detail.IndexOf(' ');
		if (num >= 0)
		{
			return detail.Substring(0, num);
		}
		return detail;
	}

	private static string F(double v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture);
	}

	public static int Run(string[] args)
	{
		FfmpegProvisioner.FfmpegStatus ffmpegStatus = new FfmpegProvisioner().Probe();
		if (!ffmpegStatus.Found || ffmpegStatus.Path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfE());
			return 2;
		}
		string path = ffmpegStatus.Path;
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEf() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		Directory.CreateDirectory(text);
		try
		{
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEG());
			string[] array = new string[6];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(126, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEg());
			defaultInterpolatedStringHandler.AppendFormatted(60);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgW());
			defaultInterpolatedStringHandler.AppendFormatted(15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
			array[1] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEH();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEh());
			defaultInterpolatedStringHandler.AppendFormatted(240);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			array[2] = defaultInterpolatedStringHandler.ToStringAndClear();
			array[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEI();
			array[4] = text2;
			array[5] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
			string args2 = string.Concat(array);
			if (Run(path, args2) != 0 || !File.Exists(text2))
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEi());
				return 2;
			}
			double num = Duration(path, text2);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEJ();
			bool ok = Math.Abs(num - 15.0) < 0.2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendFormatted(F(num));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEj());
			defaultInterpolatedStringHandler.AppendFormatted(15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			double num2 = TrimPlanner.FirstKeyframeAtOrAfter(path, text2, 0.0, 20.0);
			double num3 = TrimPlanner.FirstKeyframeAtOrAfter(path, text2, 0.5, 20.0);
			double num4 = TrimPlanner.FirstKeyframeAtOrAfter(path, text2, 5.0, 20.0);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEK();
			bool ok2 = Math.Abs(num2) < 0.05 && Math.Abs(num3 - 4.0) < 0.1 && Math.Abs(num4 - 8.0) < 0.1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEk());
			defaultInterpolatedStringHandler.AppendFormatted(F(num2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEL());
			defaultInterpolatedStringHandler.AppendFormatted(F(num3));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEl());
			defaultInterpolatedStringHandler.AppendFormatted(F(num4));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEM());
			R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
			(double, double, string)[] array2 = new(double, double, string)[6]
			{
				(2.0, 15.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEm()),
				(2.0, 10.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEN()),
				(8.0, 12.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEn()),
				(12.0, 15.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEO()),
				(5.0, 9.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEo()),
				(0.2, 14.5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEP())
			};
			for (int i = 0; i < array2.Length; i++)
			{
				(double, double, string) tuple = array2[i];
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				string item3 = tuple.Item3;
				double num5 = item2 - item;
				string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEp() + F(item) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEQ() + F(item2);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEq());
				defaultInterpolatedStringHandler.AppendFormatted(F(item));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(F(item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				string text4 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
				string[] array3 = new string[5]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsE(),
					null,
					null,
					null,
					null
				};
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DER());
				defaultInterpolatedStringHandler.AppendFormatted(F(item));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEr());
				defaultInterpolatedStringHandler.AppendFormatted(F(item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DES());
				array3[1] = defaultInterpolatedStringHandler.ToStringAndClear();
				array3[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEs();
				array3[3] = text4;
				array3[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
				Run(path, string.Concat(array3));
				double num6 = Duration(path, text4);
				bool ok3 = !(Math.Abs(num6 - num5) <= 0.2);
				R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DET() + text3, ok3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEt() + F(num6) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEU());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEu());
				defaultInterpolatedStringHandler.AppendFormatted(F(item));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb());
				defaultInterpolatedStringHandler.AppendFormatted(F(item2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				string text5 = Path.Combine(text, defaultInterpolatedStringHandler.ToStringAndClear());
				(List<EncodeQueueService.Step> Steps, List<string> Temps, string Detail) tuple2 = TrimPlanner.Plan(path, text2, item, item2, text5, text);
				List<EncodeQueueService.Step> item4 = tuple2.Steps;
				List<string> item5 = tuple2.Temps;
				string item6 = tuple2.Detail;
				int num7 = 0;
				foreach (EncodeQueueService.Step item9 in item4)
				{
					int num8 = Run(path, item9.Args);
					if (num8 != 0 || !File.Exists(item9.Out))
					{
						num7++;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEV());
						defaultInterpolatedStringHandler.AppendFormatted(num8);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler.AppendFormatted(item9.Args);
						Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
						break;
					}
				}
				double num9 = ((num7 == 0) ? Duration(path, text5) : 0.0);
				bool flag = num7 == 0 && Math.Abs(num9 - num5) <= 0.2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEv());
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted(PlanShape(item6));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(item4.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEW());
				defaultInterpolatedStringHandler.AppendFormatted(item3);
				string name3 = defaultInterpolatedStringHandler.ToStringAndClear();
				bool ok4 = flag;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 3);
				defaultInterpolatedStringHandler.AppendFormatted(F(num9));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEj());
				defaultInterpolatedStringHandler.AppendFormatted(F(num5));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHL());
				defaultInterpolatedStringHandler.AppendFormatted(item6);
				R(name3, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
				if (num7 == 0)
				{
					(int Frames, int Errors) tuple3 = DecodeAll(path, text5);
					int item7 = tuple3.Frames;
					int item8 = tuple3.Errors;
					double num10 = num5 * 60.0;
					bool num11 = item8 == 0 && Math.Abs((double)item7 - num10) <= 14.0;
					string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEw() + text3;
					bool ok5 = num11;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEX());
					defaultInterpolatedStringHandler.AppendFormatted(num10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					defaultInterpolatedStringHandler.AppendFormatted(item8);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEx());
					R(name4, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				foreach (string item10 in item5)
				{
					try
					{
						if (File.Exists(item10))
						{
							File.Delete(item10);
						}
					}
					catch
					{
					}
				}
			}
			NvencRows(path, text, 60);
			string sw = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kV());
			Directory.CreateDirectory(sw);
			DateTime lastWriteTimeUtc = DateTime.UtcNow.AddHours(-2.0);
			string[] array4 = new string[4]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEZ(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEz()
			};
			for (int j = 0; j < array4.Length; j++)
			{
				File.WriteAllText(P(array4[j]), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			}
			array4 = new string[3]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEY(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEy(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEZ()
			};
			for (int k = 0; k < array4.Length; k++)
			{
				File.SetLastWriteTimeUtc(P(array4[k]), lastWriteTimeUtc);
			}
			TrimPlanner.SweepStaleTemps(sw, new string[1] { P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEy()) });
			bool ok6 = !File.Exists(P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEY())) && File.Exists(P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEy())) && File.Exists(P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEZ())) && File.Exists(P(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEz()));
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeA(), ok6, string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), Directory.GetFiles(sw).Select(Path.GetFileName)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dea());
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeB(), TrimPlanner.IsTempName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deb()) && !TrimPlanner.IsTempName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeC()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dec());
			string text6 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeD());
			var (list, list2, value) = TrimPlanner.Plan(path, text2, 2.0, 15.0, text6, text);
			using (EncodeQueueService encodeQueueService = new EncodeQueueService(() => false))
			{
				encodeQueueService.Configure(path);
				EncodeQueueService.Job job = encodeQueueService.Enqueue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ded(), list[list.Count - 1].Args, text6, 13.0, null, holdWhileGame: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), (list.Count > 1) ? list : null, list2);
				Stopwatch stopwatch = Stopwatch.StartNew();
				while ((uint)job.State <= 1u && stopwatch.Elapsed.TotalSeconds < 120.0)
				{
					Thread.Sleep(100);
				}
				double num12 = Duration(path, text6);
				string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeE();
				bool ok7 = job.State == EncodeQueueService.JobState.Done && Math.Abs(num12 - 13.0) <= 0.2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
				defaultInterpolatedStringHandler.AppendFormatted(job.State);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendFormatted(F(num12));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dee());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				R(name5, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
				string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeF();
				bool ok8 = list2.All((string t) => !File.Exists(t));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
				defaultInterpolatedStringHandler.AppendFormatted(list2.Count(File.Exists));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Def());
				R(name6, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			string P(string n)
			{
				return Path.Combine(sw, n);
			}
		}
		finally
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
		string value2;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeG());
			defaultInterpolatedStringHandler2.AppendFormatted(_fail);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wt());
			value2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deg();
		}
		Console.WriteLine(value2);
		return (_fail != 0) ? 1 : 0;
	}

	private static void NvencRows(string exe, string dir, int fps)
	{
		double num = 8.0;
		double num2 = num * (double)fps;
		double num3 = (double)fps * 0.2 + 2.0;
		(string, string, int, string)[] array = new(string, string, int, string)[2]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), HwEncoder.VideoCapped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caz(), 32, 2155, HwEncoder.Effort.Balanced, lowLatency: false, live: true, 0, lowImpact: true), fps * 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeH()),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), HwEncoder.VideoCapped(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVZ(), 22, 13653, HwEncoder.Effort.Balanced, lowLatency: true, live: true), fps * 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deh())
		};
		for (int num4 = 0; num4 < array.Length; num4++)
		{
			(string, string, int, string) tuple = array[num4];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			int item3 = tuple.Item3;
			string item4 = tuple.Item4;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeI());
			defaultInterpolatedStringHandler.AppendFormatted(F(5.0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEQ());
			defaultInterpolatedStringHandler.AppendFormatted(F(13.0));
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dei() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeJ());
			string text3 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dei() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(188, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEg());
			defaultInterpolatedStringHandler.AppendFormatted(fps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgW());
			defaultInterpolatedStringHandler.AppendFormatted(15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dej());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			string args = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsG() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
			int num5;
			if (Run(exe, args) == 0 && File.Exists(text2))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvS());
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				if (Run(exe, defaultInterpolatedStringHandler.ToStringAndClear()) == 0)
				{
					num5 = ((Math.Abs(Duration(exe, text3) - 15.0) < 0.2) ? 1 : 0);
					goto IL_0267;
				}
			}
			num5 = 0;
			goto IL_0267;
			IL_0267:
			bool flag = (byte)num5 != 0;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeK() + item, flag, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dek());
			if (flag)
			{
				string text4 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeL() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				var (list, temps, _) = TrimPlanner.Plan(exe, text3, 5.0, 13.0, text4, dir, omitInBandParams: true);
				if (!item.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del()) && list.Count == 3)
				{
					int index = list.Count - 1;
					EncodeQueueService.Step value = list[list.Count - 1]with
					{
						Args = list[list.Count - 1].Args.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dem())
					};
					list[index] = value;
				}
				int num6 = RunSteps(exe, list);
				int num7;
				int num8;
				if (num6 == 0)
				{
					(num7, num8) = DecodeAll(exe, text4);
				}
				else
				{
					num7 = 0;
					num8 = 0;
				}
				bool flag2 = num8 > 0 || Math.Abs((double)num7 - num2) > num3;
				string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeN() + text;
				bool ok = list.Count == 3 && num6 == 0 && flag2;
				string failDetail;
				if (list.Count == 3)
				{
					if (num6 == 0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Den());
						defaultInterpolatedStringHandler.AppendFormatted(num7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfz());
						defaultInterpolatedStringHandler.AppendFormatted(num8);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeO());
						failDetail = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						failDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deo();
					}
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeP());
					defaultInterpolatedStringHandler.AppendFormatted(list.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dep());
					failDetail = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				R(name, ok, failDetail);
				Cleanup(temps);
				string text5 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeQ() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				(List<EncodeQueueService.Step> Steps, List<string> Temps, string Detail) tuple4 = TrimPlanner.Plan(exe, text3, 5.0, 13.0, text5, dir);
				List<EncodeQueueService.Step> item5 = tuple4.Steps;
				List<string> item6 = tuple4.Temps;
				string item7 = tuple4.Detail;
				int num9 = RunSteps(exe, item5);
				double num10 = ((num9 == 0) ? Duration(exe, text5) : 0.0);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deq());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted(PlanShape(item7));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(item5.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEW());
				defaultInterpolatedStringHandler.AppendFormatted(item4);
				string name2 = defaultInterpolatedStringHandler.ToStringAndClear();
				bool ok2 = num9 == 0 && item5.Count == 3 && Math.Abs(num10 - num) <= 0.2;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 3);
				defaultInterpolatedStringHandler.AppendFormatted(F(num10));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEj());
				defaultInterpolatedStringHandler.AppendFormatted(F(num));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHL());
				defaultInterpolatedStringHandler.AppendFormatted(item7);
				R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
				if (num9 == 0)
				{
					(int Frames, int Errors) tuple5 = DecodeAll(exe, text5);
					int item8 = tuple5.Frames;
					int item9 = tuple5.Errors;
					string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeR() + text;
					bool ok3 = item9 == 0 && Math.Abs((double)item8 - num2) <= num3;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item8);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEX());
					defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					defaultInterpolatedStringHandler.AppendFormatted(item9);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEx());
					R(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
					(int Frames, int Errors) tuple6 = DecodeAll(exe, text5, loop: true);
					int item10 = tuple6.Frames;
					int item11 = tuple6.Errors;
					string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Der() + text;
					bool ok4 = item11 == 0 && Math.Abs((double)item10 - 2.0 * num2) <= 2.0 * num3;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
					defaultInterpolatedStringHandler.AppendFormatted(item10);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEX());
					defaultInterpolatedStringHandler.AppendFormatted(2.0 * num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					defaultInterpolatedStringHandler.AppendFormatted(item11);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEx());
					R(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				Cleanup(item6);
				if (item.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Del()))
				{
					string text6 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeS());
					string text7 = Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Des());
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
					defaultInterpolatedStringHandler.AppendFormatted(text3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeT());
					defaultInterpolatedStringHandler.AppendFormatted(text6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					bool num11 = Run(exe, defaultInterpolatedStringHandler.ToStringAndClear()) == 0;
					(List<EncodeQueueService.Step> Steps, List<string> Temps, string Detail) tuple7 = TrimPlanner.Plan(exe, text6, 5.0, 13.0, text7, dir);
					List<EncodeQueueService.Step> item12 = tuple7.Steps;
					List<string> item13 = tuple7.Temps;
					int num12 = ((!num11) ? 1 : RunSteps(exe, item12));
					int num13;
					int num14;
					if (num12 == 0)
					{
						(num13, num14) = DecodeAll(exe, text7);
					}
					else
					{
						num13 = 0;
						num14 = 0;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeR());
					defaultInterpolatedStringHandler.AppendFormatted(item);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Det());
					defaultInterpolatedStringHandler.AppendFormatted(F(5.0));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEQ());
					defaultInterpolatedStringHandler.AppendFormatted(F(13.0));
					string name5 = defaultInterpolatedStringHandler.ToStringAndClear();
					bool ok5 = num12 == 0 && item12.Count == 3 && num14 == 0 && Math.Abs((double)num13 - num2) <= num3;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
					defaultInterpolatedStringHandler.AppendFormatted(num13);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEX());
					defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZQ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					defaultInterpolatedStringHandler.AppendFormatted(num14);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeU());
					defaultInterpolatedStringHandler.AppendFormatted(item12.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Deu());
					R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
					Cleanup(item13);
				}
			}
		}
	}

	private static int RunSteps(string exe, List<EncodeQueueService.Step> steps)
	{
		foreach (EncodeQueueService.Step step in steps)
		{
			int num = Run(exe, step.Args);
			if (num != 0 || !File.Exists(step.Out))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEV());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(step.Args);
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
				return 1;
			}
		}
		return 0;
	}

	private static void Cleanup(List<string> temps)
	{
		foreach (string temp in temps)
		{
			try
			{
				if (File.Exists(temp))
				{
					File.Delete(temp);
				}
			}
			catch
			{
			}
		}
	}

	private static int Run(string exe, string args)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return -1;
			}
			process.StandardError.ReadToEnd();
			process.StandardOutput.ReadToEnd();
			process.WaitForExit(120000);
			return process.ExitCode;
		}
		catch
		{
			return -1;
		}
	}

	private static string Stderr(string exe, string args)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(exe, args)
			{
				UseShellExecute = false,
				RedirectStandardError = true,
				CreateNoWindow = true
			});
			if (process == null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			string result = process.StandardError.ReadToEnd();
			process.WaitForExit(120000);
			return result;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static double Duration(string exe, string path)
	{
		if (!File.Exists(path))
		{
			return 0.0;
		}
		Match match = Regex.Match(Stderr(exe, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsI() + path + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgR());
		if (!match.Success)
		{
			return 0.0;
		}
		return (double)(int.Parse(match.Groups[1].Value) * 3600 + int.Parse(match.Groups[2].Value) * 60) + double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
	}

	private static (int Frames, int Errors) DecodeAll(string exe, string path, bool loop = false)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeV());
		defaultInterpolatedStringHandler.AppendFormatted(loop ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dev() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
		defaultInterpolatedStringHandler.AppendFormatted(path);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgr());
		string text = Stderr(exe, defaultInterpolatedStringHandler.ToStringAndClear());
		int item = 0;
		foreach (Match item3 in Regex.Matches(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgS()))
		{
			item = int.Parse(item3.Groups[1].Value);
		}
		int item2 = text.Split('\r', '\n').Count((string l) => l.Trim().Length > 0 && !l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb()));
		return (Frames: item, Errors: item2);
	}
}
