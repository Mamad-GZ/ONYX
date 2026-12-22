using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class MaxCoolPhase
{
	internal readonly record struct Setup(int ShippedOffsetKhz, int CoolLockMhz, double StockScore, float? CoolPowerW, float? CoolTempC, float? StockPowerW, float? StockTempC, float? StockMv, double PowerFloor, double TempFloor, string Golden, EngineTuning? Tuning = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEf());
			builder.Append(ShippedOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEG());
			builder.Append(CoolLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAI());
			builder.Append(CoolPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAi());
			builder.Append(CoolTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZO());
			builder.Append(StockPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZo());
			builder.Append(StockTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZQ());
			builder.Append(Tuning.ToString());
			return true;
		}
	}

	internal readonly record struct Outcome(bool Accepted, int LockMhz, int OffsetKhz, double PerfPct, float? TempC, float? PowerW, float? HotC, float? FanPct, int UvMv, bool Unstable, string Why)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZR());
			builder.Append(Accepted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCE());
			builder.Append(LockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gau());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
			builder.Append(HotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAk());
			builder.Append(UvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZS());
			builder.Append(Unstable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal static int LockFor(int coolLockMhz, EngineTuning.MaxCoolT t)
	{
		return (int)Math.Round((double)coolLockMhz * t.LockRatio);
	}

	internal static int LockFor(int coolLockMhz)
	{
		return LockFor(coolLockMhz, EngineTuning.Builtin.MaxCool);
	}

	internal static bool ClockMoved(float? measuredMhz, double coolLockMhz)
	{
		if (measuredMhz.HasValue)
		{
			return (double)measuredMhz.GetValueOrDefault() <= coolLockMhz * 0.99;
		}
		return true;
	}

	internal static (bool Accepted, string Why) Decide(bool unstable, bool clockOk, bool powerWin, bool tempWin, bool blind, string basis)
	{
		if (unstable)
		{
			return (Accepted: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epr());
		}
		if (!clockOk)
		{
			return (Accepted: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erb());
		}
		if (powerWin || tempWin || blind)
		{
			return (Accepted: true, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erC() + basis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erc());
		}
		return (Accepted: false, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erD() + basis + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erc());
	}

	public static IEnumerable<TuneIntent> Run(TuneCtx ctx, Setup s)
	{
		EngineTuning.MaxCoolT tune = (s.Tuning ?? EngineTuning.Builtin).MaxCool;
		int lock2 = LockFor(s.CoolLockMhz, tune);
		yield return new TuneIntent.Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOR());
		yield return new TuneIntent.SetLevers(new LeverSet(s.ShippedOffsetKhz, lock2, 0, 0, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEg());
		if (!ctx.LeversSeated)
		{
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), 0, Degenerate: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cWB());
			ctx.MaxCool = new Outcome(Accepted: false, lock2, s.ShippedOffsetKhz, 0.0, null, null, null, null, 0, Unstable: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEH());
			yield break;
		}
		yield return new TuneIntent.Bench(tune.BenchSeconds, Sampled: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg());
		BenchObserved o = ctx.Bench;
		bool flag = s.Golden.Length > 0 && o.Hash.Length > 0 && o.Hash != s.Golden;
		bool unstable = o.Died || o.Score <= 0.0 || flag;
		var (num, num2, basis) = GpuTuneService.MaxCoolBasis(s.CoolPowerW, s.CoolTempC, s.StockPowerW, s.StockTempC);
		float? num3;
		float? watt;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			watt = o.Watt;
			if (watt.HasValue)
			{
				float valueOrDefault2 = watt.GetValueOrDefault();
				num3 = valueOrDefault - valueOrDefault2;
				goto IL_0576;
			}
		}
		num3 = null;
		goto IL_0576;
		IL_02bc:
		float? num4;
		float? num5 = num4;
		bool clockOk = ClockMoved(o.Mhz, s.CoolLockMhz);
		float? num6;
		int num7 = ((num6.HasValue && (double)num6.GetValueOrDefault() >= s.PowerFloor) ? 1 : 0);
		bool powerWin = (byte)num7 != 0;
		int num8 = ((num5.HasValue && (double)num5.GetValueOrDefault() >= s.TempFloor) ? 1 : 0);
		bool tempWin = (byte)num8 != 0;
		bool blind = !o.Watt.HasValue && !o.EdgeC.HasValue;
		(bool, string) tuple2 = Decide(unstable, clockOk, powerWin, tempWin, blind, basis);
		if (!tuple2.Item1)
		{
			string why = tuple2.Item2;
			yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), 1, Degenerate: true, why);
			ctx.MaxCool = new Outcome(Accepted: false, lock2, s.ShippedOffsetKhz, 0.0, o.EdgeC, o.Watt, o.PeakHotC, o.FanPct, 0, unstable, why);
			yield break;
		}
		watt = s.StockMv;
		int num9;
		if (watt.HasValue)
		{
			float valueOrDefault3 = watt.GetValueOrDefault();
			watt = o.Mv ?? o.PeakMv;
			if (watt.HasValue)
			{
				float valueOrDefault4 = watt.GetValueOrDefault();
				if (valueOrDefault3 > valueOrDefault4)
				{
					num9 = (int)Math.Round(valueOrDefault3 - valueOrDefault4);
					goto IL_04a4;
				}
			}
		}
		num9 = 0;
		goto IL_04a4;
		IL_04a4:
		int uvMv = num9;
		ctx.MaxCool = new Outcome(Accepted: true, lock2, s.ShippedOffsetKhz, (s.StockScore > 0.0) ? Math.Round(o.Score / s.StockScore * 100.0, 1) : 0.0, o.EdgeC, o.Watt, o.PeakHotC, o.FanPct, uvMv, Unstable: false, tuple2.Item2);
		yield return new TuneIntent.ClosePhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), 1, Degenerate: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV());
		yield break;
		IL_0576:
		num6 = num3;
		if (num2.HasValue)
		{
			float valueOrDefault5 = num2.GetValueOrDefault();
			watt = o.EdgeC;
			if (watt.HasValue)
			{
				float valueOrDefault6 = watt.GetValueOrDefault();
				num4 = valueOrDefault5 - valueOrDefault6;
				goto IL_02bc;
			}
		}
		num4 = null;
		goto IL_02bc;
	}
}
