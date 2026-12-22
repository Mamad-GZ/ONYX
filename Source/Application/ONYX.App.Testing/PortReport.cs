using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class PortReport
{
	internal static int Run()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzT());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czt());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzU());
		Console.WriteLine();
		NetworkHelperClient networkHelperClient = new NetworkHelperClient();
		int pass = 0;
		int fail = 0;
		NvGpuPort nvGpuPort = new NvGpuPort(networkHelperClient, delegate
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCk());
		}, () => AbortReason.None);
		(bool, int, int, int, bool, string) result = networkHelperClient.GpuClockGetAsync().GetAwaiter().GetResult();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czu());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqb());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzV());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item4 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czv());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzW());
		defaultInterpolatedStringHandler.AppendFormatted(NetworkHelperClient.LastCoreVia);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZt());
		defaultInterpolatedStringHandler.AppendFormatted(result.Item6 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		Console.WriteLine();
		(bool, int) tuple = nvGpuPort.ReadCore();
		string value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czw();
		var (flag2, _) = tuple;
		string value5;
		if (!tuple.Item1)
		{
			value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czx());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzY());
			value5 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Chk(value4, flag2, value5);
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czy(), result.Item5, result.Item5 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzZ());
		if (!tuple.Item1)
		{
			Console.WriteLine();
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAA());
			return 1;
		}
		Console.WriteLine();
		NvGpuPort nvGpuPort2 = new NvGpuPort(networkHelperClient, delegate
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fCk());
		}, () => AbortReason.None);
		Stopwatch stopwatch = Stopwatch.StartNew();
		nvGpuPort2.PreCool();
		string value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAa();
		bool flag3 = stopwatch.ElapsedMilliseconds < 1000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAB());
		defaultInterpolatedStringHandler.AppendFormatted(EngineTuning.Builtin.Therm.BrakeEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAb());
		Chk(value6, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
		stopwatch.Restart();
		nvGpuPort2.RecoverDriver();
		string value7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAC();
		bool flag4 = stopwatch.ElapsedMilliseconds >= 9500;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 2);
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAc());
		defaultInterpolatedStringHandler.AppendFormatted(10000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAD());
		Chk(value7, flag4, defaultInterpolatedStringHandler.ToStringAndClear());
		MemObserved memObserved = nvGpuPort2.MemBench(1);
		string value8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAd();
		bool flag5 = !memObserved.Ok && memObserved.Errors == -1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAE());
		defaultInterpolatedStringHandler.AppendFormatted(memObserved.Gbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAe());
		defaultInterpolatedStringHandler.AppendFormatted(memObserved.Errors);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
		defaultInterpolatedStringHandler.AppendFormatted(memObserved.Ok);
		Chk(value8, flag5, defaultInterpolatedStringHandler.ToStringAndClear());
		if (tuple.Item2 != 0)
		{
			Console.WriteLine();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAF());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAf());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAG());
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAg());
			return 0;
		}
		try
		{
			LeverWrite leverWrite = nvGpuPort.Write(new LeverSet(15000, 0, 0, 0, 0, 0));
			string value9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAH();
			bool flag6 = leverWrite.Seat != LeverSeat.Refused;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Why);
			Chk(value9, flag6, defaultInterpolatedStringHandler.ToStringAndClear());
			string value10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAh();
			bool flag7 = leverWrite.Seat == LeverSeat.Seated;
			string value11;
			if (leverWrite.Seat != LeverSeat.Seated)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
				defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
				defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Why);
				value11 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				value11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAI();
			}
			Chk(value10, flag7, value11);
			if (leverWrite.Why.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP(), StringComparison.OrdinalIgnoreCase))
			{
				Console.WriteLine();
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAi());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAJ());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAj());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAK());
				Console.WriteLine();
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAk());
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAL() + AppContext.BaseDirectory.TrimEnd('\\') + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				Console.WriteLine();
			}
			(bool, int) tuple3 = nvGpuPort.ReadCore();
			string value12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAl();
			bool flag8 = tuple3.Item1 && tuple3.Item2 == 15000;
			string value13;
			if (!tuple3.Item1)
			{
				value13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAM();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAm());
				defaultInterpolatedStringHandler.AppendFormatted(15);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAN());
				defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				value13 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Chk(value12, flag8, value13);
		}
		finally
		{
			nvGpuPort.RestoreStock();
			(bool, int) tuple4 = nvGpuPort.ReadCore();
			string value14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAn();
			bool flag9 = tuple4.Item1 && tuple4.Item2 == 0;
			string value15;
			if (!tuple4.Item1)
			{
				value15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAO();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czx());
				defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item2 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAo());
				value15 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			Chk(value14, flag9, value15);
		}
		Console.WriteLine();
		string value16;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAP());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNY());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BNy());
			value16 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAp());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAQ());
			value16 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value16);
		return (fail != 0) ? 1 : 0;
		void Chk(string value2, bool flag, string value3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler2.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler2.AppendFormatted(value2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(value3);
			Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
			if (flag)
			{
				pass++;
			}
			else
			{
				fail++;
			}
		}
	}
}
