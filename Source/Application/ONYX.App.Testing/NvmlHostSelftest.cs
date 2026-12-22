using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using LibreHardwareMonitor.Hardware;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class NvmlHostSelftest
{
	private static int _fail;

	private static void R(string name, bool ok, string failDetail = "")
	{
		string value;
		if (!ok)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afo());
			defaultInterpolatedStringHandler.AppendFormatted<string>(name, -64);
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

	public static int Run()
	{
		_fail = 0;
		Wire();
		Rules();
		CrashRecord();
		Lhm();
		Live();
		NvmlHostClient.TestReset();
		string value;
		if (_fail != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgI());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgi();
		}
		Console.WriteLine(value);
		return (_fail != 0) ? 1 : 0;
	}

	private static void Wire()
	{
		NvmlSample nvmlSample = new NvmlSample(0, 185250u, -1, -1, 0uL, 3, ulong.MaxValue, 0, 97u, 0, 300000u, 13, 0u);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgJ(), NvmlSample.Parse(nvmlSample.ToLine()) == nvmlSample, nvmlSample.ToLine());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgj(), NvmlSample.Parse(NvmlHost.FakeSample.ToLine()) == NvmlHost.FakeSample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = nvmlSample.ToLine();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgK(), (object)NvmlSample.Parse(text.Substring(0, text.LastIndexOf('\t'))) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgk());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgL(), (object)NvmlSample.Parse(text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgM())) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgm(), (object)NvmlSample.Parse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgN()) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgn(), (object)NvmlSample.Parse(null) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Rules()
	{
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgO(), NvmlHost.IsStaleRc(15), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgo(), NvmlHost.IsStaleRc(9), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgP(), NvmlHost.IsStaleRc(18), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgp(), !NvmlHost.IsStaleRc(0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgQ(), !NvmlHost.IsStaleRc(3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		NvmlSample fakeSample = NvmlHost.FakeSample;
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgq(), !fakeSample.PowerCallsFailing, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgR(), !(fakeSample with
		{
			UsageRc = 3,
			UsageMw = 0u,
			FieldsRc = 0,
			InstantRc = 0,
			InstantValue = 90000uL
		}).PowerCallsFailing, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgr(), !(fakeSample with
		{
			UsageRc = 3,
			UsageMw = 0u,
			FieldsRc = 0,
			InstantRc = 3,
			AverageRc = 3
		}).PowerCallsFailing, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgS(), (fakeSample with
		{
			UsageRc = 999,
			UsageMw = 0u,
			FieldsRc = 999,
			InstantRc = 0,
			AverageRc = 0
		}).PowerCallsFailing, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgs(), NvmlHostClient.BackoffMs(1) == 3000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgT(), NvmlHostClient.BackoffMs(2) == 10000 && NvmlHostClient.BackoffMs(3) == 30000 && NvmlHostClient.BackoffMs(4) == 60000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgt(), NvmlHostClient.BackoffMs(5) == 300000 && NvmlHostClient.BackoffMs(50) == 300000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text = NvmlHostClient.DeathLine(31104, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgU(), -1073741819, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgu(), 3000);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgV(), !LogAlertService.IsImportant(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), text), text);
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgv(), LogAlertService.IsImportant(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgW()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgw(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgX(), StringComparison.Ordinal) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgx(), StringComparison.Ordinal), text);
	}

	private static void CrashRecord()
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgY() + RunMarkerService.NvmlHostFramePrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgy() + RunMarkerService.NvmlHostFramePrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CgZ();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgz();
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHA();
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHa(), RunMarkerService.ParseDotnetCrashText(text) == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHB(), RunMarkerService.ParseDotnetCrashText(text2)?.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHb(), StringComparison.Ordinal) ?? false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHC(), RunMarkerService.ParseDotnetCrashText(text3) != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void Lhm()
	{
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHc(), LhmNvml.Bind(out PropertyInfo _, out MethodInfo _, out string why), why);
		bool flag = LhmNvml.TestInitialize();
		string why2;
		bool flag2 = LhmNvml.Detach(out why2);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHD();
		bool ok = flag && flag2 && why2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHd();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHE());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHe());
		defaultInterpolatedStringHandler.AppendFormatted(flag2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(why2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHF(), LhmNvml.Detach(out var why3) && why3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHf(), why3);
		Computer c = new Computer
		{
			IsGpuEnabled = true
		};
		try
		{
			c.Open();
			float? value = Pkg();
			LhmNvml.Detach(out var _);
			int num = LhmNvml.ClearNvmlSensors(c);
			foreach (IHardware item in c.Hardware)
			{
				if (item.HardwareType == HardwareType.GpuNvidia)
				{
					item.Update();
				}
			}
			float? value2 = Pkg();
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHG();
			bool ok2 = value.HasValue && value.GetValueOrDefault() > 0f && num >= 1 && !value2.HasValue;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHg());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHH());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHh());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		finally
		{
			try
			{
				c.Close();
			}
			catch
			{
			}
		}
		float? Pkg()
		{
			return c.Hardware.Where((IHardware h) => h.HardwareType == HardwareType.GpuNvidia).SelectMany((IHardware h) => h.Sensors).FirstOrDefault((ISensor s) => s.SensorType == SensorType.Power && s.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw())?.Value;
		}
	}

	private static void Live()
	{
		NvmlHostClient.TestReset();
		NvmlHostClient.TestIgnoreVendor = true;
		NvmlHostClient.TestDelay = (int _) => 200;
		try
		{
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHI()
			};
			NvmlSample nvmlSample = NvmlHostClient.WaitForSample(10000);
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHi(), nvmlSample == NvmlHost.FakeSample, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHJ();
			bool ok = NvmlQuery.PowerDrawW().GetValueOrDefault() == 123.456 && NvmlQuery.PowerLimitW().GetValueOrDefault() == 250.0 && NvmlQuery.PowerDefaultLimitW().GetValueOrDefault() == 220.0 && NvmlQuery.UtilPct().GetValueOrDefault() == 42;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
			defaultInterpolatedStringHandler.AppendFormatted(NvmlQuery.PowerDrawW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlQuery.PowerLimitW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlQuery.PowerDefaultLimitW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlQuery.UtilPct());
			R(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			Process testCurrentProcess = NvmlHostClient.TestCurrentProcess;
			NvmlHostClient.Shutdown();
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHj(), testCurrentProcess != null && WaitExited(testCurrentProcess, 3000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int starts = NvmlHostClient.Starts;
			_ = NvmlHostClient.Current;
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHK(), NvmlHostClient.Starts == starts && NvmlHostClient.WillNotAnswer, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			NvmlHostClient.TestReset();
			NvmlHostClient.TestIgnoreVendor = true;
			NvmlHostClient.TestDelay = (int d) => d;
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHk()
			};
			bool flag = (object)NvmlHostClient.WaitForSample(10000) != null;
			bool flag2 = WaitUntil(() => NvmlHostClient.LastExitCode.GetValueOrDefault() == -1073741819, 10000);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHL();
			bool ok2 = flag && flag2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHl());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFb());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.LastExitCode);
			R(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
			bool flag3 = WaitUntil(() => (object)NvmlHostClient.Current == null, 10000);
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHM();
			bool ok3 = flag3 && NvmlHostClient.Starts == 1;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHm());
			defaultInterpolatedStringHandler.AppendFormatted(flag3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHN());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.Starts);
			R(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			bool num = WaitUntil(() => (object)NvmlHostClient.Current != null && NvmlHostClient.Starts >= 2, 15000);
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHn();
			bool ok4 = num;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHO());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.Starts);
			R(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
			NvmlHostClient.TestReset();
			NvmlHostClient.TestIgnoreVendor = true;
			NvmlHostClient.TestDelay = (int d) => d;
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHo()
			};
			bool flag4 = (object)NvmlHostClient.WaitForSample(10000) != null;
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHP()
			};
			bool flag5 = WaitUntil(delegate
			{
				_ = NvmlHostClient.Current;
				return NvmlHostClient.LastExitCode.GetValueOrDefault() == 2;
			}, 15000);
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHI()
			};
			bool flag6 = WaitUntil(() => (object)NvmlHostClient.Current != null && NvmlHostClient.Starts >= 3, 15000);
			string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHp();
			bool ok5 = flag4 && flag5 && flag6 && !NvmlHostClient.WillNotAnswer;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHQ());
			defaultInterpolatedStringHandler.AppendFormatted(flag4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHq());
			defaultInterpolatedStringHandler.AppendFormatted(flag5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHR());
			defaultInterpolatedStringHandler.AppendFormatted(flag6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHN());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.Starts);
			R(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			NvmlHostClient.TestReset();
			NvmlHostClient.TestIgnoreVendor = true;
			NvmlHostClient.TestDelay = (int d) => d;
			NvmlHostClient.TestHostArgs = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHP()
			};
			_ = NvmlHostClient.Current;
			bool flag7 = WaitUntil(() => NvmlHostClient.LastExitCode.GetValueOrDefault() == 2, 10000);
			for (int i = 0; i < 20; i++)
			{
				_ = NvmlHostClient.Current;
				Thread.Sleep(50);
			}
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHr();
			bool ok6 = flag7 && NvmlHostClient.Starts == 1 && NvmlHostClient.WillNotAnswer;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFc());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.LastExitCode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHN());
			defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.Starts);
			R(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
			using Process process = Process.Start(new ProcessStartInfo(Environment.ProcessPath)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				ArgumentList = 
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UR(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHI()
				}
			});
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			Thread.Sleep(300);
			process.StandardInput.Close();
			bool flag8 = WaitExited(process, 5000);
			if (!flag8)
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
			}
			R(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHS(), flag8 && process.ExitCode == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			NvmlHostClient.TestHostArgs = null;
			NvmlHostClient.TestIgnoreVendor = false;
			NvmlHostClient.TestDelay = null;
		}
	}

	internal static int LiveWatch(int seconds, bool legacy)
	{
		Computer computer = new Computer
		{
			IsGpuEnabled = true
		};
		computer.Open();
		string value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHs();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!legacy)
		{
			LhmNvml.Detach(out var why);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
			defaultInterpolatedStringHandler.AppendFormatted(why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(LhmNvml.ClearNvmlSensors(computer));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHT());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
			NvmlHostClient.NoteNvidiaPresent();
		}
		List<IHardware> gpus = computer.Hardware.Where((IHardware h) => h.HardwareType == HardwareType.GpuNvidia).ToList();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 4);
		defaultInterpolatedStringHandler.AppendFormatted(Stamp());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHt());
		defaultInterpolatedStringHandler.AppendFormatted(legacy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHU());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(gpus.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHV());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		long num = Environment.TickCount64 + (long)seconds * 1000L;
		long num2 = 0L;
		while (Environment.TickCount64 < num)
		{
			foreach (IHardware item in gpus)
			{
				item.Update();
			}
			if (Environment.TickCount64 >= num2)
			{
				num2 = Environment.TickCount64 + 1000;
				double? num3 = (legacy ? null : NvmlQuery.PowerDrawW());
				int? lastExitCode = NvmlHostClient.LastExitCode;
				string text;
				if (lastExitCode.HasValue)
				{
					int valueOrDefault = lastExitCode.GetValueOrDefault();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
				}
				string value2 = text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
				defaultInterpolatedStringHandler.AppendFormatted(Stamp());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHv());
				defaultInterpolatedStringHandler.AppendFormatted(Sensor(SensorType.Temperature, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BhK())?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHW());
				defaultInterpolatedStringHandler.AppendFormatted(Sensor(SensorType.Power, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw())?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text3;
				if (!legacy)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHX());
					defaultInterpolatedStringHandler.AppendFormatted(num3?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHx());
					defaultInterpolatedStringHandler.AppendFormatted(NvmlHostClient.Starts);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHY());
					defaultInterpolatedStringHandler.AppendFormatted(value2);
					text3 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				Console.WriteLine(text2 + text3);
			}
			Thread.Sleep(250);
		}
		NvmlHostClient.Shutdown();
		try
		{
			computer.Close();
		}
		catch
		{
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Stamp());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHy());
		defaultInterpolatedStringHandler.AppendFormatted(seconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return 0;
		float? Sensor(SensorType t, string name)
		{
			return gpus.SelectMany((IHardware g) => g.Sensors).FirstOrDefault((ISensor s) => s.SensorType == t && s.Name == name)?.Value;
		}
	}

	private static string Stamp()
	{
		return DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHZ(), CultureInfo.InvariantCulture);
	}

	private static bool WaitUntil(Func<bool> cond, int timeoutMs)
	{
		long num = Environment.TickCount64 + timeoutMs;
		while (!cond())
		{
			if (Environment.TickCount64 >= num)
			{
				return false;
			}
			Thread.Sleep(50);
		}
		return true;
	}

	private static bool WaitExited(Process p, int timeoutMs)
	{
		try
		{
			return p.WaitForExit(timeoutMs);
		}
		catch
		{
			return true;
		}
	}
}
