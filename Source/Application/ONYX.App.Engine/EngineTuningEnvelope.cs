using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class EngineTuningEnvelope
{
	internal enum Dir
	{
		Both,
		TightenDown,
		TightenUp
	}

	internal sealed record Key(string Name, bool IsInt, double Min, double Max, Dir Dir, Func<EngineTuning, double> Get, Func<EngineTuning, double, EngineTuning> Set)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GgO());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdf());
			builder.Append(IsInt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZR());
			builder.Append(Min.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsd());
			builder.Append(Max.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ie());
			builder.Append(Dir.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGR());
			builder.Append(Get);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdG());
			builder.Append(Set);
			return true;
		}
	}

	internal sealed record Bound(EngineTuning Tuning, IReadOnlyList<string> Applied, IReadOnlyList<string> Clamped, string? Error)
	{
		internal bool Ok => Error == null;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdg());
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdH());
			builder.Append(Tuning.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdh());
			builder.Append(Applied);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdI());
			builder.Append(Clamped);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			return true;
		}
	}

	internal static readonly IReadOnlyList<Key> Keys = new Key[70]
	{
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZi(), 0.0, 1.0, (EngineTuning t) => t.Run.EngineDrivesCard, (EngineTuning t, double v) => t with
		{
			Run = t.Run with
			{
				EngineDrivesCard = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZJ(), 0.0, 1.0, (EngineTuning t) => t.Run.AmdEngineDrivesCard, (EngineTuning t, double v) => t with
		{
			Run = t.Run with
			{
				AmdEngineDrivesCard = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs(), 15000.0, 60000.0, (EngineTuning t) => t.Scan.StepKhz, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				StepKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQW(), 60000.0, 450000.0, (EngineTuning t) => t.Scan.FallbackCeilingKhz, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				FallbackCeilingKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQw(), 2.0, 8.0, (EngineTuning t) => t.Scan.FlatLimitSteps, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				FlatLimitSteps = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQX(), 0.6, 0.99, (EngineTuning t) => t.Scan.StableFloorRatio, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				StableFloorRatio = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQx(), 0.95, 1.0, (EngineTuning t) => t.Scan.KneeRatio, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				KneeRatio = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQY(), 8.0, 20.0, (EngineTuning t) => t.Scan.BenchSeconds, (EngineTuning t, double v) => t with
		{
			Scan = t.Scan with
			{
				BenchSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyn(), 1.0, 4.0, (EngineTuning t) => t.Margin.BinsBase, (EngineTuning t, double v) => t with
		{
			Margin = t.Margin with
			{
				BinsBase = (int)v
			}
		}, Dir.TightenUp),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVv(), 1.0, 4.0, (EngineTuning t) => t.Margin.BinsHang, (EngineTuning t, double v) => t with
		{
			Margin = t.Margin with
			{
				BinsHang = (int)v
			}
		}, Dir.TightenUp),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyO(), 1.0, 4.0, (EngineTuning t) => t.Margin.BinsFatalCap, (EngineTuning t, double v) => t with
		{
			Margin = t.Margin with
			{
				BinsFatalCap = (int)v
			}
		}, Dir.TightenUp),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVx(), 2.0, 5.0, (EngineTuning t) => t.Base.Runs, (EngineTuning t, double v) => t with
		{
			Base = t.Base with
			{
				Runs = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQy(), 8.0, 20.0, (EngineTuning t) => t.Base.BenchSeconds, (EngineTuning t, double v) => t with
		{
			Base = t.Base with
			{
				BenchSeconds = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvA(), 0.5, 5.0, (EngineTuning t) => t.Noise.MaxScoreSdPct, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				MaxScoreSdPct = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQZ(), 1.0, 4.0, (EngineTuning t) => t.Noise.GainSigmaMult, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				GainSigmaMult = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQz(), 0.05, 1.0, (EngineTuning t) => t.Noise.GainMinPct, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				GainMinPct = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqA(), 2.0, 6.0, (EngineTuning t) => t.Noise.UnstableSigmaMult, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				UnstableSigmaMult = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqa(), 0.01, 0.05, (EngineTuning t) => t.Noise.UnstableDropMin, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				UnstableDropMin = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqB(), 0.05, 0.12, (EngineTuning t) => t.Noise.UnstableDropMax, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				UnstableDropMax = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqb(), 1.0, 4.0, (EngineTuning t) => t.Noise.TempSigmaMult, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				TempSigmaMult = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqC(), 1.0, 4.0, (EngineTuning t) => t.Noise.PowerSigmaMult, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				PowerSigmaMult = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqc(), 1.0, 4.0, (EngineTuning t) => t.Noise.MvSigmaMult, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				MvSigmaMult = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqD(), 0.5, 5.0, (EngineTuning t) => t.Noise.PowerFloorMinW, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				PowerFloorMinW = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqd(), 0.0, 1000.0, (EngineTuning t) => t.Noise.RankPinnedBonus, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				RankPinnedBonus = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqE(), 5.0, 50.0, (EngineTuning t) => t.Noise.RankRunsCap, (EngineTuning t, double v) => t with
		{
			Noise = t.Noise with
			{
				RankRunsCap = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvc(), 20.0, 90.0, (EngineTuning t) => t.Gate.SoakSeconds, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				SoakSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqe(), 8.0, 30.0, (EngineTuning t) => t.Gate.BurstSeconds, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				BurstSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqF(), 1.0, 4.0, (EngineTuning t) => t.Gate.BurstRepeats, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				BurstRepeats = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqf(), 0.0, 120.0, (EngineTuning t) => t.Gate.LightSeconds, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				LightSeconds = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyD(), 0.8, 0.99, (EngineTuning t) => t.Gate.PerfFloorRatio, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				PerfFloorRatio = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqG(), 0.8, 0.99, (EngineTuning t) => t.Gate.CoolingFloorRatio, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				CoolingFloorRatio = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqg(), 8.0, 20.0, (EngineTuning t) => t.Gate.BenchSeconds, (EngineTuning t, double v) => t with
		{
			Gate = t.Gate with
			{
				BenchSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqH(), 0.0, 480000.0, (EngineTuning t) => t.Uv.WalkDownReachKhz, (EngineTuning t, double v) => t with
		{
			Uv = t.Uv with
			{
				WalkDownReachKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvg(), 8.0, 20.0, (EngineTuning t) => t.Uv.BenchSeconds, (EngineTuning t, double v) => t with
		{
			Uv = t.Uv with
			{
				BenchSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqh(), 0.0, 600.0, (EngineTuning t) => t.Warm.BudgetSeconds, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				BudgetSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqI(), 0.0, 120.0, (EngineTuning t) => t.Warm.FanEscalationBonusSeconds, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				FanEscalationBonusSeconds = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqi(), 0.5, 3.0, (EngineTuning t) => t.Warm.TempPlateauC, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				TempPlateauC = (float)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqJ(), 0.005, 0.05, (EngineTuning t) => t.Warm.ScorePlateauRatio, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				ScorePlateauRatio = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvi(), 3.0, 15.0, (EngineTuning t) => t.Warm.HeadroomC, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				HeadroomC = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqj(), 5.0, 30.0, (EngineTuning t) => t.Warm.FanStepPct, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				FanStepPct = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqK(), 55.0, 100.0, (EngineTuning t) => t.Warm.FanCeilingPct, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				FanCeilingPct = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqk(), 8.0, 20.0, (EngineTuning t) => t.Warm.BenchSeconds, (EngineTuning t, double v) => t with
		{
			Warm = t.Warm with
			{
				BenchSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvL(), 78.0, 90.0, (EngineTuning t) => t.Therm.BrakeEdgeC, (EngineTuning t, double v) => t with
		{
			Therm = t.Therm with
			{
				BrakeEdgeC = (int)v
			}
		}, Dir.TightenDown),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqL(), 95.0, 110.0, (EngineTuning t) => t.Therm.BrakeHotspotC, (EngineTuning t, double v) => t with
		{
			Therm = t.Therm with
			{
				BrakeHotspotC = (int)v
			}
		}, Dir.TightenDown),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvm(), 8.0, 20.0, (EngineTuning t) => t.Cap.ProbeBenchSeconds, (EngineTuning t, double v) => t with
		{
			Cap = t.Cap with
			{
				ProbeBenchSeconds = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvf(), 0.8, 0.99, (EngineTuning t) => t.MaxCool.LockRatio, (EngineTuning t, double v) => t with
		{
			MaxCool = t.MaxCool with
			{
				LockRatio = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eql(), 8.0, 40.0, (EngineTuning t) => t.MaxCool.BenchSeconds, (EngineTuning t, double v) => t with
		{
			MaxCool = t.MaxCool with
			{
				BenchSeconds = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvS(), 1.0, 4.0, (EngineTuning t) => t.Amd.CombPlateauSteps, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				CombPlateauSteps = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqM(), 1.0, 5.0, (EngineTuning t) => t.Amd.CoolMaxAttempts, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				CoolMaxAttempts = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqm(), 0.9, 0.99, (EngineTuning t) => t.Amd.CoolClockUnmovedRatio, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				CoolClockUnmovedRatio = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqN(), 70.0, 95.0, (EngineTuning t) => t.Amd.ClockCoolPerfFloorPct, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				ClockCoolPerfFloorPct = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqn(), 90.0, 99.0, (EngineTuning t) => t.Amd.PowerCoolPerfFloorPct, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				PowerCoolPerfFloorPct = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqO(), 5.0, 50.0, (EngineTuning t) => t.Amd.UvStepMv, (EngineTuning t, double v) => t with
		{
			Amd = t.Amd with
			{
				UvStepMv = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqo(), 8.0, 30.0, (EngineTuning t) => t.Vram.StepBenchSeconds, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				StepBenchSeconds = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqP(), 0.9, 0.999, (EngineTuning t) => t.Vram.RegressionRatio, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				RegressionRatio = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqp(), 0.1, 5.0, (EngineTuning t) => t.Vram.MinBandwidthGainPct, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MinBandwidthGainPct = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CUe(), 60.0, 105.0, (EngineTuning t) => t.Vram.MemTempCeilingC, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MemTempCeilingC = (int)v
			}
		}, Dir.TightenDown),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cyq(), 60.0, 90.0, (EngineTuning t) => t.Vram.MemTempFloorC, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MemTempFloorC = (int)v
			}
		}, Dir.TightenDown),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyR(), 0.0, 10.0, (EngineTuning t) => t.Vram.MemTempRiseC, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MemTempRiseC = (int)v
			}
		}, Dir.TightenDown),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqQ(), -5.0, 0.0, (EngineTuning t) => t.Vram.MeasuredLossPct, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MeasuredLossPct = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWB(), 2.0, 8.0, (EngineTuning t) => t.Vram.GainPairs, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				GainPairs = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvU(), 0.02, 0.15, (EngineTuning t) => t.Vram.MaxRelative, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MaxRelative = v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CWA(), 50000.0, 400000.0, (EngineTuning t) => t.Vram.UnreadableStockCapKhz, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				UnreadableStockCapKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvW(), 4.0, 16.0, (EngineTuning t) => t.Vram.StepDivisor, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				StepDivisor = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvw(), 25000.0, 200000.0, (EngineTuning t) => t.Vram.StepMinKhz, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				StepMinKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqq(), 50000.0, 500000.0, (EngineTuning t) => t.Vram.StepMaxKhz, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				StepMaxKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqR(), 25000.0, 200000.0, (EngineTuning t) => t.Vram.MinDriverRangeKhz, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MinDriverRangeKhz = (int)v
			}
		}),
		I(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eqr(), 25000.0, 200000.0, (EngineTuning t) => t.Vram.MinHeadroomKhz, (EngineTuning t, double v) => t with
		{
			Vram = t.Vram with
			{
				MinHeadroomKhz = (int)v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cvn(), 1.0, 10.0, (EngineTuning t) => t.Guard.ClockStuckGainMultiple, (EngineTuning t, double v) => t with
		{
			Guard = t.Guard with
			{
				ClockStuckGainMultiple = v
			}
		}),
		D(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvO(), 0.05, 1.0, (EngineTuning t) => t.Guard.ClockStuckMinGainPct, (EngineTuning t, double v) => t with
		{
			Guard = t.Guard with
			{
				ClockStuckMinGainPct = v
			}
		})
	};

	private static Key I(string name, double min, double max, Func<EngineTuning, double> get, Func<EngineTuning, double, EngineTuning> set, Dir dir = Dir.Both)
	{
		return new Key(name, IsInt: true, min, max, dir, get, set);
	}

	private static Key D(string name, double min, double max, Func<EngineTuning, double> get, Func<EngineTuning, double, EngineTuning> set, Dir dir = Dir.Both)
	{
		return new Key(name, IsInt: false, min, max, dir, get, set);
	}

	internal static Key? Find(string name)
	{
		foreach (Key key in Keys)
		{
			if (string.Equals(key.Name, name, StringComparison.Ordinal))
			{
				return key;
			}
		}
		return null;
	}

	internal static Bound Bind(EngineTuning builtin, IEnumerable<KeyValuePair<string, double>>? plan)
	{
		EngineTuning engineTuning = builtin;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (plan == null)
		{
			return new Bound(engineTuning, list, list2, null);
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, double> item in plan)
		{
			item.Deconstruct(out var key, out var value);
			string text = key;
			double num = value;
			Key key2 = Find(text);
			if ((object)key2 == null)
			{
				return new Bound(builtin, Array.Empty<string>(), Array.Empty<string>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQt() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			}
			if (!hashSet.Add(text))
			{
				return new Bound(builtin, Array.Empty<string>(), Array.Empty<string>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQU() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			}
			if (double.IsNaN(num) || double.IsInfinity(num))
			{
				return new Bound(builtin, Array.Empty<string>(), Array.Empty<string>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQu() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQV());
			}
			if (key2.IsInt && Math.Abs(num - Math.Round(num)) > 0.0)
			{
				return new Bound(builtin, Array.Empty<string>(), Array.Empty<string>(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQu() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQv());
			}
			double val = ((key2.Dir == Dir.TightenDown) ? Math.Min(key2.Max, key2.Get(builtin)) : key2.Max);
			double num2 = ((key2.Dir == Dir.TightenUp) ? Math.Max(key2.Min, key2.Get(builtin)) : key2.Min);
			double num3 = Math.Clamp(num, num2, Math.Max(num2, val));
			if (num3 != num)
			{
				list2.Add(text);
			}
			engineTuning = key2.Set(engineTuning, num3);
			list.Add(text);
		}
		return new Bound(engineTuning, list, list2, null);
	}
}
