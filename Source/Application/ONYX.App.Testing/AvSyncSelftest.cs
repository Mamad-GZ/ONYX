using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AvSyncSelftest
{
	private static int _fail;

	private const double FlashA = 3.0;

	private const double FlashB = 6.0;

	private const double FlashC = 9.0;

	private const double BeepA = 4.5;

	private const double BeepB = 7.5;

	private const double BeepC = 10.5;

	private static void R(string name, bool ok, string detail)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
		defaultInterpolatedStringHandler.AppendFormatted<string>(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -34);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!ok)
		{
			_fail++;
		}
	}

	private static string Ff(string exe, string args)
	{
		using Process process = Process.Start(new ProcessStartInfo(exe, args)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardError = true,
			RedirectStandardOutput = true
		});
		Task<string> task = process.StandardOutput.ReadToEndAsync();
		Task<string> task2 = process.StandardError.ReadToEndAsync();
		process.WaitForExit(120000);
		return task.Result + task2.Result;
	}

	public static int Run()
	{
		_fail = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTD());
		string path = new FfmpegProvisioner().Probe().Path;
		if (path == null)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTd());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTE());
			return 1;
		}
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTe());
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTF());
		string text3 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTf());
		string text4 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTG());
		string[] obj = new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTg(),
			null,
			null,
			null,
			null,
			null,
			null
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTH());
		defaultInterpolatedStringHandler.AppendFormatted(3.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(3.25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTh());
		defaultInterpolatedStringHandler.AppendFormatted(6.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(6.25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTh());
		defaultInterpolatedStringHandler.AppendFormatted(9.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(9.25);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTI());
		obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTi();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTJ());
		defaultInterpolatedStringHandler.AppendFormatted(4.5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(4.7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTh());
		defaultInterpolatedStringHandler.AppendFormatted(7.5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(7.7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTh());
		defaultInterpolatedStringHandler.AppendFormatted(10.5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
		defaultInterpolatedStringHandler.AppendFormatted(10.7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTj();
		obj[5] = text2;
		obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
		string args = string.Concat(obj);
		Ff(path, args);
		if (!File.Exists(text2))
		{
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTK(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTk());
		}
		else
		{
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTK();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(new FileInfo(text2).Length / 1024);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VN());
			R(name, ok: true, defaultInterpolatedStringHandler.ToStringAndClear());
			List<double> list = AvSyncProbe.PickChain(AvSyncProbe.FlashTimes(path, text2));
			List<double> list2 = AvSyncProbe.BeepTimes(path, text2);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTL();
			bool ok = list.Count == 3 && list2.Count == 3;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTl());
			defaultInterpolatedStringHandler.AppendFormatted(list.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTM());
			defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
			R(name2, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			if (list.Count == 3 && list2.Count == 3)
			{
				double[] array = new double[3] { 3.0, 6.0, 9.0 };
				double[] array2 = new double[3] { 4.5, 7.5, 10.5 };
				double num = 0.0;
				double num2 = 0.0;
				for (int i = 0; i < 3; i++)
				{
					num = Math.Max(num, Math.Abs(list[i] - array[i]));
					num2 = Math.Max(num2, Math.Abs(list2[i] - array2[i]));
				}
				string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTm();
				bool ok2 = num <= 0.03;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTN());
				defaultInterpolatedStringHandler.AppendFormatted(num * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTn());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list.Select((double x) => x.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), CultureInfo.InvariantCulture))));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				R(name3, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
				string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTO();
				bool ok3 = num2 <= 0.03;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTN());
				defaultInterpolatedStringHandler.AppendFormatted(num2 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTn());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2.Select((double x) => x.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), CultureInfo.InvariantCulture))));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				R(name4, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(105, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsz());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTo());
			defaultInterpolatedStringHandler.AppendFormatted(0.2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTp());
			defaultInterpolatedStringHandler.AppendFormatted(text3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			Ff(path, defaultInterpolatedStringHandler.ToStringAndClear());
			List<double> list3 = AvSyncProbe.BeepTimes(path, text3);
			if (list3.Count == 3 && list2.Count == 3)
			{
				double num3 = 0.0;
				for (int j = 0; j < 3; j++)
				{
					num3 = Math.Max(num3, Math.Abs(list3[j] - list2[j] - 0.2));
				}
				string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTQ();
				bool ok4 = num3 <= 0.015;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTq());
				defaultInterpolatedStringHandler.AppendFormatted(200.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTR());
				defaultInterpolatedStringHandler.AppendFormatted(num3 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				R(name5, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTQ();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTr());
				defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				R(name6, ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			(int N, double Sec) tuple = AvSyncProbe.Holes(path, text2);
			int item = tuple.N;
			double item2 = tuple.Sec;
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTS();
			bool ok5 = item == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTs());
			defaultInterpolatedStringHandler.AppendFormatted(item2 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			R(name7, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(140, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsz());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTT());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTt());
			defaultInterpolatedStringHandler.AppendFormatted(text4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			Ff(path, defaultInterpolatedStringHandler.ToStringAndClear());
			(int N, double Sec) tuple2 = AvSyncProbe.Holes(path, text4);
			int item3 = tuple2.N;
			double item4 = tuple2.Sec;
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTU();
			bool ok6 = item3 >= 1 && item4 >= 0.05;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTs());
			defaultInterpolatedStringHandler.AppendFormatted(item4 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTu());
			R(name8, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		try
		{
			Directory.Delete(text, recursive: true);
		}
		catch
		{
		}
		string value;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTV());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTv();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}
}
