using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class FanProbePinSelftest
{
	private readonly record struct ScanRun(long WorstGapMs, bool DeadmanFired, int HighSetIndex, List<(long AtMs, double Pct)> LowFan, List<(long AtMs, double Pct)> HighFan)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.far());
			builder.Append(WorstGapMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faS());
			builder.Append(DeadmanFired.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fas());
			builder.Append(HighSetIndex.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faT());
			builder.Append(LowFan);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fat());
			builder.Append(HighFan);
			return true;
		}
	}

	private const int DeadmanCheckMs = 5000;

	private const double TicketAutoPct = 78.0;

	private static readonly int[] Steps = new int[2] { 517, 1999 };

	private static readonly int[] Latencies = new int[3] { 0, 1000, 9500 };

	private static ScanRun Scan(int stepMs, int latencyMs, bool settleToCap, bool resend, bool firstLate, Func<int, bool> sendOk, int phaseMs, int lowPct = 30, int highPct = 90)
	{
		(int, int) probeTimingMs = GpuFanCurveService.ProbeTimingMs;
		int probeMs = probeTimingMs.Item1;
		int item = probeTimingMs.Item2;
		long now = 0L;
		long lastSet = 0L;
		long nextCheck = phaseMs;
		bool manual = false;
		bool fired = false;
		int pinned = 0;
		int sends = 0;
		List<long> landed = new List<long>();
		Send(lowPct).GetAwaiter().GetResult();
		List<(long, double)> lowFan = Soak(lowPct);
		int highSetIndex = sends;
		Send(highPct).GetAwaiter().GetResult();
		long num = now;
		List<FanScanRules.SettleSample> list = new List<FanScanRules.SettleSample>();
		do
		{
			now += stepMs;
			Deadman();
			list.Add(new FanScanRules.SettleSample(now - num, settleToCap ? 86 : 60, null, Fresh: true));
		}
		while (!FanScanRules.SettleVerdict(list, now - num, item, 86, 110, junctionCut: false, 3).HasValue);
		List<(long, double)> highFan = Soak(highPct);
		now += latencyMs;
		Deadman();
		landed.Add(now);
		return new ScanRun(landed.Zip(landed.Skip(1), (long a, long b) => b - a).Max(), fired, highSetIndex, lowFan, highFan);
		void Deadman()
		{
			for (; nextCheck <= now; nextCheck += 5000L)
			{
				if (manual && nextCheck - lastSet > 45000)
				{
					manual = false;
					fired = true;
				}
			}
		}
		Task<bool> Send(int pct)
		{
			now += latencyMs;
			Deadman();
			bool num4 = sendOk(sends++);
			if (num4)
			{
				manual = true;
				lastSet = now;
				pinned = pct;
				landed.Add(now);
			}
			return Task.FromResult(num4);
		}
		List<(long AtMs, double Pct)> Soak(int pin)
		{
			List<(long, double)> list2 = new List<(long, double)>();
			long num2 = now;
			long num3 = now + probeMs;
			long? lastSendMs = (firstLate ? new long?(now) : null);
			while (now < num3)
			{
				if (resend)
				{
					lastSendMs = GpuFanCurveService.KeepProbePinAsync(pin, now, lastSendMs, Send).GetAwaiter().GetResult()
						.LastSendMs;
				}
				now += stepMs;
				Deadman();
				list2.Add((now - num2, manual ? ((double)pinned) : 78.0));
			}
			return list2;
		}
	}

	private static IEnumerable<int> Phases()
	{
		return from i in Enumerable.Range(0, 20)
			select i * 250;
	}

	private static List<(long AtMs, double Pct)> Trace(Func<long, double> pctAt, int stepMs = 517)
	{
		int item = GpuFanCurveService.ProbeTimingMs.ProbeMs;
		List<(long, double)> list = new List<(long, double)>();
		for (long num = stepMs; num <= item; num += stepMs)
		{
			list.Add((num, pctAt(num)));
		}
		return list;
	}

	internal static void Rows(Action<string, bool, string> S)
	{
		int deadman = 45000;
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLl();
		bool arg2 = GpuFanCurveService.ProbePinResendMs == 20000 && !GpuFanCurveService.ProbePinResendDue(20999L, 1000L) && GpuFanCurveService.ProbePinResendDue(21000L, 1000L);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLM());
		defaultInterpolatedStringHandler.AppendFormatted(GpuFanCurveService.ProbePinResendMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLm());
		S(arg, arg2, defaultInterpolatedStringHandler.ToStringAndClear());
		int calls = 0;
		(long?, bool?) result = GpuFanCurveService.KeepProbePinAsync(30, 123456789L, null, Count).GetAwaiter().GetResult();
		(long?, bool?) result2 = GpuFanCurveService.KeepProbePinAsync(30, 123461789L, result.Item1, Count).GetAwaiter().GetResult();
		string arg3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLN();
		int num13;
		long? num12;
		if (calls == 1)
		{
			(num12, _) = result;
			if (num12.HasValue && num12 == 123456789 && !(!result.Item2).GetValueOrDefault(true))
			{
				(num12, _) = result2;
				if (num12.HasValue && num12 == 123456789)
				{
					bool? item = result2.Item2;
					num13 = ((!item.HasValue) ? 1 : 0);
				}
				else
				{
					num13 = 0;
				}
				goto IL_01d3;
			}
		}
		num13 = 0;
		goto IL_01d3;
		IL_01d3:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLn());
		defaultInterpolatedStringHandler.AppendFormatted(calls);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		S(arg3, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(long?, bool?) result3 = GpuFanCurveService.KeepProbePinAsync(30, 50000L, null, Refuse).GetAwaiter().GetResult();
		(long?, bool?) result4 = GpuFanCurveService.KeepProbePinAsync(30, 50000L, null, Throw).GetAwaiter().GetResult();
		string arg4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLO();
		(num12, _) = result3;
		int num14;
		if (num12.HasValue && num12 == 50000 && !result3.Item2.GetValueOrDefault(true))
		{
			(num12, _) = result4;
			if (num12.HasValue && num12 == 50000)
			{
				bool? item2 = result4.Item2;
				if (item2.HasValue)
				{
					num14 = ((!item2.GetValueOrDefault()) ? 1 : 0);
					goto IL_0342;
				}
			}
			num14 = 0;
		}
		else
		{
			num14 = 0;
		}
		goto IL_0342;
		IL_0342:
		S(arg4, (byte)num14 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLo());
		long num15 = 0L;
		string value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int num16 = 0;
		int num17 = 0;
		int[] steps = Steps;
		foreach (int num18 in steps)
		{
			int[] latencies = Latencies;
			foreach (int num19 in latencies)
			{
				bool[] array = new bool[2] { false, true };
				foreach (bool flag in array)
				{
					ScanRun scanRun = Scan(num18, num19, flag, resend: true, firstLate: false, AllOk, 0);
					num17++;
					if (scanRun.DeadmanFired)
					{
						num16++;
					}
					if (scanRun.WorstGapMs > num15)
					{
						num15 = scanRun.WorstGapMs;
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLP());
						defaultInterpolatedStringHandler.AppendFormatted(num18);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLp());
						defaultInterpolatedStringHandler.AppendFormatted(num19);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLQ());
						defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
						value = defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
			}
		}
		ScanRun scanRun2 = Scan(517, 0, settleToCap: false, resend: false, firstLate: false, AllOk, 0);
		string arg5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLR();
		bool arg6 = num15 <= deadman && num16 == 0 && num17 == 12 && scanRun2.WorstGapMs > deadman && scanRun2.DeadmanFired;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLr());
		defaultInterpolatedStringHandler.AppendFormatted(num15);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLS());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLs());
		defaultInterpolatedStringHandler.AppendFormatted(deadman);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLT());
		defaultInterpolatedStringHandler.AppendFormatted(num16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLt());
		defaultInterpolatedStringHandler.AppendFormatted(scanRun2.WorstGapMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLU());
		defaultInterpolatedStringHandler.AppendFormatted(scanRun2.DeadmanFired);
		S(arg5, arg6, defaultInterpolatedStringHandler.ToStringAndClear());
		List<ScanRun> source = (from p in Phases()
			select Scan(517, 0, settleToCap: true, resend: true, firstLate: true, AllOk, p)).ToList();
		List<ScanRun> source2 = (from p in Phases()
			select Scan(517, 0, settleToCap: true, resend: true, firstLate: false, AllOk, p)).ToList();
		string arg7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLu();
		bool arg8 = source.All((ScanRun r) => r.WorstGapMs > deadman && r.DeadmanFired) && source2.All((ScanRun r) => r.WorstGapMs <= deadman && !r.DeadmanFired);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLV());
		defaultInterpolatedStringHandler.AppendFormatted(source.Max((ScanRun r) => r.WorstGapMs));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLv());
		defaultInterpolatedStringHandler.AppendFormatted(source2.Max((ScanRun r) => r.WorstGapMs));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		S(arg7, arg8, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? flag2 = GpuFanCurveService.ProbeFanHeld(30, Trace(Tonight));
		bool? value2 = GpuFanCurveService.ProbeFanHeld(30, Trace((long _) => 30.0));
		string arg9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLW();
		bool arg10 = flag2 == false && value2.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLw());
		defaultInterpolatedStringHandler.AppendFormatted(flag2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLX());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		S(arg9, arg10, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? flag3 = GpuFanCurveService.ProbeFanHeld(90, Trace(Lost));
		bool? value3 = GpuFanCurveService.ProbeFanHeld(90, Trace((long _) => 90.0));
		string arg11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLx();
		bool arg12 = flag3 == false && value3.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLY());
		defaultInterpolatedStringHandler.AppendFormatted(flag3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLy());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		S(arg11, arg12, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? value4 = GpuFanCurveService.ProbeFanHeld(70, Trace((long _) => 60.0));
		bool? flag4 = GpuFanCurveService.ProbeFanHeld(70, Trace((long _) => 59.0));
		string arg13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLZ();
		bool arg14 = value4.GetValueOrDefault() && flag4 == false;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLz());
		defaultInterpolatedStringHandler.AppendFormatted(value4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blA());
		defaultInterpolatedStringHandler.AppendFormatted(flag4);
		S(arg13, arg14, defaultInterpolatedStringHandler.ToStringAndClear());
		List<(long, double)> fan = Trace((long _) => 78.0);
		bool? flag5 = GpuFanCurveService.ProbeFanHeldOnPath(helperPin: false, 90, fan);
		bool? flag6 = GpuFanCurveService.ProbeFanHeldOnPath(helperPin: true, 90, fan);
		bool? value5 = GpuFanCurveService.ProbeFanHeldOnPath(helperPin: true, 90, Trace((long _) => 90.0));
		string arg15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bla();
		bool arg16 = !flag5.HasValue && flag6 == false && value5.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blB());
		defaultInterpolatedStringHandler.AppendFormatted<object>((!flag5.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : ((object)flag5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blb());
		defaultInterpolatedStringHandler.AppendFormatted(flag6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blC());
		defaultInterpolatedStringHandler.AppendFormatted(value5);
		S(arg15, arg16, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? value6 = GpuFanCurveService.ProbeFanHeld(30, Trace((long at) => Spin(at, 9000.0)));
		bool? flag7 = GpuFanCurveService.ProbeFanHeld(30, Trace((long at) => Spin(at, 20000.0)));
		string arg17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blc();
		bool arg18 = value6.GetValueOrDefault() && flag7 == false;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blD());
		defaultInterpolatedStringHandler.AppendFormatted(value6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bld());
		defaultInterpolatedStringHandler.AppendFormatted(flag7);
		S(arg17, arg18, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? value7 = GpuFanCurveService.ProbeFanHeld(30, Trace((long at) => Blip(at, 4000L)));
		bool? flag8 = GpuFanCurveService.ProbeFanHeld(30, Trace((long at) => Blip(at, 6000L)));
		string arg19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blE();
		bool arg20 = value7.GetValueOrDefault() && flag8 == false;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ble());
		defaultInterpolatedStringHandler.AppendFormatted(value7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blF());
		defaultInterpolatedStringHandler.AppendFormatted(flag8);
		S(arg19, arg20, defaultInterpolatedStringHandler.ToStringAndClear());
		bool? flag9 = GpuFanCurveService.ProbeFanHeld(30, new List<(long, double)>());
		bool? flag10 = GpuFanCurveService.ProbeFanHeld(30, new List<(long, double)>
		{
			(500L, 78.0),
			(9999L, 78.0)
		});
		bool? value8 = GpuFanCurveService.ProbeFanHeld(30, new List<(long, double)>
		{
			(500L, 78.0),
			(10000L, 30.0)
		});
		string arg21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blf();
		bool arg22 = !flag9.HasValue && !flag10.HasValue && value8.GetValueOrDefault();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blG());
		defaultInterpolatedStringHandler.AppendFormatted<object>((!flag9.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : ((object)flag9));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blg());
		defaultInterpolatedStringHandler.AppendFormatted<object>((!flag10.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : ((object)flag10));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blH());
		defaultInterpolatedStringHandler.AppendFormatted(value8);
		S(arg21, arg22, defaultInterpolatedStringHandler.ToStringAndClear());
		ScanRun scanRun3 = Scan(517, 0, settleToCap: false, resend: false, firstLate: false, AllOk, 0);
		ScanRun scanRun4 = Scan(517, 0, settleToCap: false, resend: true, firstLate: false, AllOk, 0);
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blh(), scanRun3.DeadmanFired && GpuFanCurveService.ProbeFanHeld(30, scanRun3.LowFan) == false && GpuFanCurveService.ProbeFanHeld(90, scanRun3.HighFan) == false && !scanRun4.DeadmanFired && GpuFanCurveService.ProbeFanHeld(30, scanRun4.LowFan).GetValueOrDefault() && GpuFanCurveService.ProbeFanHeld(90, scanRun4.HighFan).GetValueOrDefault(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blI());
		List<ScanRun> source3 = (from p in Phases()
			select Scan(517, 0, settleToCap: false, resend: true, firstLate: false, (int num11) => (uint)(num11 - 2) > 1u, p)).ToList();
		List<ScanRun> source4 = (from p in Phases()
			select Scan(517, 0, settleToCap: false, resend: true, firstLate: false, (int num11) => num11 != 2, p)).ToList();
		S(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bli(), source3.All((ScanRun r) => r.DeadmanFired && GpuFanCurveService.ProbeFanHeld(30, r.LowFan) == false) && source4.All((ScanRun r) => !r.DeadmanFired && GpuFanCurveService.ProbeFanHeld(30, r.LowFan).GetValueOrDefault()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blJ());
		int highSetIndex = Scan(517, 0, settleToCap: true, resend: true, firstLate: false, AllOk, 0).HighSetIndex;
		List<ScanRun> source5 = (from p in Phases()
			select Scan(517, 0, settleToCap: true, resend: true, firstLate: false, (int num11) => num11 <= highSetIndex, p)).ToList();
		string arg23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blj();
		bool arg24 = source5.All((ScanRun r) => r.DeadmanFired && GpuFanCurveService.ProbeFanHeld(90, r.HighFan) == false && GpuFanCurveService.ProbeFanHeld(30, r.LowFan).GetValueOrDefault());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blK());
		defaultInterpolatedStringHandler.AppendFormatted(10000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blk());
		S(arg23, arg24, defaultInterpolatedStringHandler.ToStringAndClear());
		double num20 = Math.Round(GpuFanCurveService.TempAt30FromLowProbe(70.0, 50, -0.2), 1);
		double num21 = 30.0 + (72.0 - num20) / -0.2;
		double num22 = 20.0;
		double num23 = 40.0;
		bool flag11 = new(double, double)[5]
		{
			(78.4, -0.1645),
			(65.0, -0.6),
			(58.0, -0.03),
			(70.5, -0.18),
			(0.0, -0.18)
		}.All(((double, double) c) => BitConverter.DoubleToInt64Bits(GpuFanCurveService.TempAt30FromLowProbe(c.Item1, 30, c.Item2)) == BitConverter.DoubleToInt64Bits(c.Item1));
		string arg25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blL();
		bool arg26 = num20 == 74.0 && Math.Abs(num21 - num23) < 1E-09 && Math.Abs(num22 - num23) > 19.9 && flag11;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bll());
		defaultInterpolatedStringHandler.AppendFormatted(70.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blM());
		defaultInterpolatedStringHandler.AppendFormatted(-0.2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blm());
		defaultInterpolatedStringHandler.AppendFormatted(num20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blN());
		defaultInterpolatedStringHandler.AppendFormatted(72.0);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bja());
		defaultInterpolatedStringHandler.AppendFormatted(num21, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bln());
		defaultInterpolatedStringHandler.AppendFormatted(num22, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blO());
		defaultInterpolatedStringHandler.AppendFormatted(num23, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.blo());
		defaultInterpolatedStringHandler.AppendFormatted(flag11);
		S(arg25, arg26, defaultInterpolatedStringHandler.ToStringAndClear());
		static bool AllOk(int _)
		{
			return true;
		}
		static double Blip(long at, long lenMs)
		{
			if (at < 60000 || at >= 60000 + lenMs)
			{
				return 30.0;
			}
			return 78.0;
		}
		Task<bool> Count(int _)
		{
			calls++;
			return Task.FromResult(result: true);
		}
		static double Lost(long at)
		{
			if (at >= 45000)
			{
				return 78.0;
			}
			return 90.0;
		}
		static Task<bool> Refuse(int _)
		{
			return Task.FromResult(result: false);
		}
		static double Spin(long at, double overMs)
		{
			return Math.Max(30.0, 78.0 - 48.0 * (double)at / overMs);
		}
		static Task<bool> Throw(int _)
		{
			throw new TimeoutException();
		}
		static double Tonight(long at)
		{
			if (at >= 45000)
			{
				if (at >= 50000)
				{
					return 78.0 + (double)((at / 517 % 2 == 0L) ? 1 : (-1));
				}
				return 30.0 + 48.0 * (double)(at - 45000) / 5000.0;
			}
			return 30.0;
		}
	}
}
