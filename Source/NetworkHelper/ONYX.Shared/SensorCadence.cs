using System;
using System.Collections.Generic;
using System.Globalization;

namespace ONYX.Shared;

internal static class SensorCadence
{
	internal readonly record struct Cadence(int PeriodMs, int WorstAgeMs, string Bind);

	internal const int HelperSweepDefaultGapMs = 2000;

	internal const int HelperSweepFloorMs = 500;

	internal const int HelperSweepMaxGapMs = 30000;

	internal const int SweepDutyDivisor = 6;

	internal const int DemandWindowMs = 5000;

	internal const int AppPollFloorMs = 1000;

	internal const int AppPollDefaultGapMs = 3000;

	internal const int AppInProcCpuGapMs = 2500;

	internal const int AppStaleMs = 30000;

	internal static int FoldSweepCost(int prevCostMs, int sweepMs)
	{
		return Math.Max(Math.Max(0, sweepMs), Math.Max(0, prevCostMs) / 2);
	}

	internal static (int GapMs, long AtMs) FoldDemand(int curGapMs, long curAtMs, int gapMs, long nowMs)
	{
		if (curAtMs >= 0 && gapMs > curGapMs && nowMs - curAtMs <= 5000)
		{
			return (GapMs: curGapMs, AtMs: curAtMs);
		}
		return (GapMs: gapMs, AtMs: nowMs);
	}

	internal static int SweepGapMs(int demandGapMs, long demandAtMs, long nowMs, int lastCostMs)
	{
		int val = ((demandAtMs < 0 || demandGapMs <= 0 || nowMs - demandAtMs > 5000) ? 2000 : Math.Clamp(demandGapMs, 500, 2000));
		int val2 = (int)((lastCostMs > 0) ? Math.Min(2147483647L, (long)lastCostMs * 6L) : 0);
		return Math.Clamp(Math.Max(val, val2), 500, 30000);
	}

	internal static int ParseDemandMs(string? arg)
	{
		bool flag = arg == null;
		if (!flag)
		{
			int length = arg.Length;
			bool flag2 = ((length > 8 || length == 0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return -1;
		}
		if (!int.TryParse(arg, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return -1;
		}
		return result;
	}

	internal static List<string>? InventoryOnWire(List<string>? inventory, bool asked)
	{
		if (!asked)
		{
			return null;
		}
		return inventory;
	}

	internal static Cadence Compose(int helperSweepGapMs, int appPollGapMs, int appInProcGapMs, bool msrInProcess)
	{
		int num = Math.Max(1, appPollGapMs);
		if (msrInProcess)
		{
			int num2 = QuantizeUp(Math.Max(0, appInProcGapMs), num);
			return new Cadence(num2, num2, (appInProcGapMs > num) ? "in-proc-cpu-gate" : "app-sweep");
		}
		int num3 = Math.Max(0, helperSweepGapMs);
		return new Cadence(Math.Max(num3, num), num3 + num, (num3 >= num) ? "helper-sweep" : "app-poll");
	}

	internal static int QuantizeUp(int gateMs, int stepMs)
	{
		if (stepMs <= 0)
		{
			return gateMs;
		}
		long num = ((long)gateMs + (long)stepMs - 1) / stepMs;
		return (int)Math.Min(2147483647L, num * stepMs);
	}
}
