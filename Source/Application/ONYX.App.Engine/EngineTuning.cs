using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct EngineTuning(EngineTuning.RunT Run, EngineTuning.ScanT Scan, EngineTuning.MarginT Margin, EngineTuning.BaseT Base, EngineTuning.NoiseT Noise, EngineTuning.GateT Gate, EngineTuning.UvT Uv, EngineTuning.WarmT Warm, EngineTuning.ThermT Therm, EngineTuning.CapT Cap, EngineTuning.MaxCoolT MaxCool, EngineTuning.AmdT Amd, EngineTuning.VramT Vram, EngineTuning.GuardT Guard)
{
	internal readonly record struct RunT(int EngineDrivesCard, int AmdEngineDrivesCard)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcT());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gct());
			builder.Append(EngineDrivesCard.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcU());
			builder.Append(AmdEngineDrivesCard.ToString());
			return true;
		}
	}

	internal readonly record struct ScanT(int StepKhz, int FallbackCeilingKhz, int FlatLimitSteps, double StableFloorRatio, double KneeRatio, int BenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcu());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcV());
			builder.Append(StepKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcv());
			builder.Append(FallbackCeilingKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcW());
			builder.Append(FlatLimitSteps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcw());
			builder.Append(StableFloorRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcX());
			builder.Append(KneeRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct MarginT(int BinsBase, int BinsHang, int BinsFatalCap)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcx());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcY());
			builder.Append(BinsBase.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcy());
			builder.Append(BinsHang.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcZ());
			builder.Append(BinsFatalCap.ToString());
			return true;
		}
	}

	internal readonly record struct BaseT(int Runs, int BenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcz());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDA());
			builder.Append(Runs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct NoiseT(double MaxScoreSdPct, double GainSigmaMult, double GainMinPct, double UnstableSigmaMult, double UnstableDropMin, double UnstableDropMax, double TempSigmaMult, double PowerSigmaMult, double MvSigmaMult, double PowerFloorMinW, int RankPinnedBonus, int RankRunsCap)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDa());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDB());
			builder.Append(MaxScoreSdPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDb());
			builder.Append(GainSigmaMult.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDC());
			builder.Append(GainMinPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDc());
			builder.Append(UnstableSigmaMult.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDD());
			builder.Append(UnstableDropMin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDd());
			builder.Append(UnstableDropMax.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDE());
			builder.Append(TempSigmaMult.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDe());
			builder.Append(PowerSigmaMult.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDF());
			builder.Append(MvSigmaMult.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDf());
			builder.Append(PowerFloorMinW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDG());
			builder.Append(RankPinnedBonus.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDg());
			builder.Append(RankRunsCap.ToString());
			return true;
		}
	}

	internal readonly record struct GateT(int SoakSeconds, int BurstSeconds, int BurstRepeats, double PerfFloorRatio, double CoolingFloorRatio, int BenchSeconds, int LightSeconds = 60)
	{
		internal const int LightSecondsBuiltin = 60;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDh());
			builder.Append(SoakSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDI());
			builder.Append(BurstSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDi());
			builder.Append(BurstRepeats.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDJ());
			builder.Append(PerfFloorRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDj());
			builder.Append(CoolingFloorRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDK());
			builder.Append(LightSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct UvT(int WalkDownReachKhz, int BenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDk());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDL());
			builder.Append(WalkDownReachKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct WarmT(int BudgetSeconds, int FanEscalationBonusSeconds, float TempPlateauC, double ScorePlateauRatio, int HeadroomC, int FanStepPct, int FanCeilingPct, int BenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDl());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDM());
			builder.Append(BudgetSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDm());
			builder.Append(FanEscalationBonusSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDN());
			builder.Append(TempPlateauC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDn());
			builder.Append(ScorePlateauRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDO());
			builder.Append(HeadroomC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDo());
			builder.Append(FanStepPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDP());
			builder.Append(FanCeilingPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct ThermT(int BrakeEdgeC, int BrakeHotspotC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDp());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDQ());
			builder.Append(BrakeEdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDq());
			builder.Append(BrakeHotspotC.ToString());
			return true;
		}
	}

	internal readonly record struct CapT(int ProbeBenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDr());
			builder.Append(ProbeBenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct MaxCoolT(double LockRatio, int BenchSeconds)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDS());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDs());
			builder.Append(LockRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAT());
			builder.Append(BenchSeconds.ToString());
			return true;
		}
	}

	internal readonly record struct AmdT(int CombPlateauSteps, int CoolMaxAttempts, double CoolClockUnmovedRatio, double ClockCoolPerfFloorPct, double PowerCoolPerfFloorPct, int UvStepMv)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDT());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDt());
			builder.Append(CombPlateauSteps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDU());
			builder.Append(CoolMaxAttempts.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDu());
			builder.Append(CoolClockUnmovedRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDV());
			builder.Append(ClockCoolPerfFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDv());
			builder.Append(PowerCoolPerfFloorPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gaW());
			builder.Append(UvStepMv.ToString());
			return true;
		}
	}

	internal readonly record struct VramT(int StepBenchSeconds, double RegressionRatio, double MinBandwidthGainPct, int MemTempCeilingC, double MeasuredLossPct, int GainPairs, double MaxRelative, int UnreadableStockCapKhz, int StepDivisor, int StepMinKhz, int StepMaxKhz, int MinDriverRangeKhz, int MinHeadroomKhz, int MemTempFloorC, int MemTempRiseC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDw());
			builder.Append(StepBenchSeconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDX());
			builder.Append(RegressionRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDx());
			builder.Append(MinBandwidthGainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDY());
			builder.Append(MemTempCeilingC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDy());
			builder.Append(MeasuredLossPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDZ());
			builder.Append(GainPairs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gDz());
			builder.Append(MaxRelative.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdA());
			builder.Append(UnreadableStockCapKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gda());
			builder.Append(StepDivisor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdB());
			builder.Append(StepMinKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdb());
			builder.Append(StepMaxKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdC());
			builder.Append(MinDriverRangeKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdc());
			builder.Append(MinHeadroomKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdD());
			builder.Append(MemTempFloorC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdd());
			builder.Append(MemTempRiseC.ToString());
			return true;
		}
	}

	internal readonly record struct GuardT(double ClockStuckGainMultiple, double ClockStuckMinGainPct)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdE());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gde());
			builder.Append(ClockStuckGainMultiple.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdF());
			builder.Append(ClockStuckMinGainPct.ToString());
			return true;
		}
	}

	internal static readonly EngineTuning Builtin = new EngineTuning(new RunT(0, 0), new ScanT(30000, 210000, 3, 0.93, 0.985, 6), new MarginT(2, 3, 3), new BaseT(2, 10), new NoiseT(2.0, 2.0, 0.15, 4.0, 0.03, 0.07, 2.0, 2.0, 2.0, 1.0, 100, 20), new GateT(20, 8, 2, 0.93, 0.85, 6), new UvT(240000, 6), new WarmT(120, 40, 1f, 0.015, 8, 15, 85, 10), new ThermT(90, 110), new CapT(6), new MaxCoolT(0.93, 15), new AmdT(2, 3, 0.97, 85.0, 96.0, 15), new VramT(5, 0.97, 1.0, 95, -1.0, 2, 0.06, 120000, 4, 50000, 200000, 50000, 50000, 85, 5), new GuardT(3.0, 0.15));

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQm());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQN());
		builder.Append(Run.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQn());
		builder.Append(Scan.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQO());
		builder.Append(Margin.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQo());
		builder.Append(Base.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQP());
		builder.Append(Noise.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQp());
		builder.Append(Gate.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQQ());
		builder.Append(Uv.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQq());
		builder.Append(Warm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQR());
		builder.Append(Therm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQr());
		builder.Append(Cap.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQS());
		builder.Append(MaxCool.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exn());
		builder.Append(Amd.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQs());
		builder.Append(Vram.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQT());
		builder.Append(Guard.ToString());
		return true;
	}
}
