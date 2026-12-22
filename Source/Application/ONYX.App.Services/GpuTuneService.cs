using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class GpuTuneService
{
	internal readonly record struct AmdStepDeath(int UvDiedMv, bool MaxCoolDied, int MaxCoolUvMv, int PinDiedMv = 0)
	{
		internal bool Any
		{
			get
			{
				if (UvDiedMv >= 0 && !MaxCoolDied)
				{
					return PinDiedMv < 0;
				}
				return true;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAk());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAL());
			builder.Append(UvDiedMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAl());
			builder.Append(MaxCoolDied.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAM());
			builder.Append(MaxCoolUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAm());
			builder.Append(PinDiedMv.ToString());
			return true;
		}
	}

	internal sealed record CrashNotice(string Scan, bool System, int Hangs, bool Remembered, bool Finished, string Utc, bool Retry = true, int FromLevel = 0, int ToLevel = 0, string VramTo = "", string Trigger = "", int CapMhz = 0, int FailMhz = 0, string Mode = "")
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAn());
			builder.Append((object?)Scan);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAO());
			builder.Append(System.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAo());
			builder.Append(Hangs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAP());
			builder.Append(Remembered.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAp());
			builder.Append(Finished.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etH());
			builder.Append((object?)Utc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAQ());
			builder.Append(Retry.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAq());
			builder.Append(FromLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAR());
			builder.Append(ToLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAr());
			builder.Append((object?)VramTo);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAS());
			builder.Append((object?)Trigger);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAs());
			builder.Append(CapMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAT());
			builder.Append(FailMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mk());
			builder.Append((object?)Mode);
			return true;
		}
	}

	internal sealed record StartupEvidence(TdrWatchService.EvidenceRead? Read, IReadOnlyList<TdrWatchService.AppReset> AppResets, DateTime FromUtc, string? SkippedWhy)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAt());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAU());
			builder.Append(Read);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAu());
			builder.Append(AppResets);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAV());
			builder.Append(FromUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAv());
			builder.Append((object?)SkippedWhy);
			return true;
		}
	}

	internal readonly record struct PreviousDeath(RunMarkerService.PreviousOutcome Outcome, RunMarkerService.MachineDeath Machine, long Bugcheck = 0L, string SuspectedDriver = "")
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAw());
			builder.Append(Outcome.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAX());
			builder.Append(Machine.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAx());
			builder.Append(Bugcheck.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAY());
			builder.Append((object?)SuspectedDriver);
			return true;
		}
	}

	internal enum SettingsRead
	{
		Ok,
		Defaults,
		Locked
	}

	internal enum StrikeVerdict
	{
		NothingLive,
		NotACrash,
		AppOnly,
		Strike,
		DriverReset,
		OwnRun
	}

	internal enum SoakDeathAct
	{
		Nothing,
		Step,
		Cap
	}

	internal readonly record struct DeathMarkerVerdict(bool Died, int RecordCoreFatalKhz, bool RecordPowerFatal, bool ClearPowerMarker)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAy());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAZ());
			builder.Append(Died.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAz());
			builder.Append(RecordCoreFatalKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaA());
			builder.Append(RecordPowerFatal.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaa());
			builder.Append(ClearPowerMarker.ToString());
			return true;
		}
	}

	internal readonly record struct AdoptedFileVerdict(bool KeepDiskSnapshot, int RecordCoreFatalKhz)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gab());
			builder.Append(KeepDiskSnapshot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAz());
			builder.Append(RecordCoreFatalKhz.ToString());
			return true;
		}
	}

	internal enum CalibValidity
	{
		Valid,
		RescanSuggested,
		Expired,
		Unknown
	}

	internal readonly record struct CalibJudgement(CalibValidity Verdict, string Why)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaC());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsI());
			builder.Append(Verdict.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	public sealed record TuneResult(int StableOffsetKhz, double BaselineMpxs, double TunedMpxs, float? TempStockC, float? TempEffC, float? PowerStockW, float? PowerEffW, string Outcome = "", string? OutcomeNote = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chd());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gac());
			builder.Append(StableOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaD());
			builder.Append(BaselineMpxs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gad());
			builder.Append(TunedMpxs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaE());
			builder.Append(TempStockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gae());
			builder.Append(TempEffC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaF());
			builder.Append(PowerStockW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaf());
			builder.Append(PowerEffW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaG());
			builder.Append((object?)Outcome);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gag());
			builder.Append((object?)OutcomeNote);
			return true;
		}
	}

	internal enum TuneLevel
	{
		MaxStability = 1,
		Normal,
		SiliconLottery
	}

	internal readonly record struct TuneSnapshot(bool IsOverdriveN, int L3CoreKhz, int L3UvOffKhz, int L3AmdUvMv, string? CurveNv, int UvMvFloor, int ClockGridKhz, bool FanPinHeld, float StockFanPct, float EffFanPct)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gah());
			builder.Append(IsOverdriveN.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaI());
			builder.Append(L3CoreKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gai());
			builder.Append(L3UvOffKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaJ());
			builder.Append(L3AmdUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTB());
			builder.Append((object?)CurveNv);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaj());
			builder.Append(UvMvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaK());
			builder.Append(ClockGridKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gak());
			builder.Append(FanPinHeld.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaL());
			builder.Append(StockFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gal());
			builder.Append(EffFanPct.ToString());
			return true;
		}
	}

	internal sealed record TuneViolation(string Rule, string Detail)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gam());
			builder.Append((object?)Rule);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ff());
			builder.Append((object?)Detail);
			return true;
		}
	}

	private readonly record struct HardVerdict(bool Ok, bool Died, string Why, double Score, string Hash, LoadStats Stats)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gan());
			builder.Append(Died.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esQ());
			builder.Append((object?)Hash);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaO());
			builder.Append(Stats);
			return true;
		}
	}

	internal readonly record struct RunEntryLatch(bool Core, bool Mem, int SwapGen)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gao());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaP());
			builder.Append(Core.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwQ());
			builder.Append(Mem.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gap());
			builder.Append(SwapGen.ToString());
			return true;
		}
	}

	internal readonly record struct PowerCapDecisionInput(bool BenchUsable, double StockPowerScore, double PlMaxScore, double ScoreGainFactor, bool FanAuthority, int DriverMaxPct)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaQ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaq());
			builder.Append(BenchUsable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaR());
			builder.Append(StockPowerScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gar());
			builder.Append(PlMaxScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gas());
			builder.Append(FanAuthority.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaT());
			builder.Append(DriverMaxPct.ToString());
			return true;
		}
	}

	internal readonly record struct TuneJudgeInput(bool IsAmd, int OffsetKhz, int MeasuredUvMv, int AmdUvDeltaMv, int EffLockMhz, double AmdUvGainPct, float? PowerStockW, float? PowerEffW, float? TempStockC, float? TempEffC, double PowerFloorW, double TempFloorC, bool MaxCoolSaved, int EffCapPcm = 0, int AmdCoolDeltaMhz = 0, int AmdCoolPowerPct = 0, float? HotStockC = null, float? HotEffC = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gat());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaU());
			builder.Append(IsAmd.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gau());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaV());
			builder.Append(MeasuredUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gav());
			builder.Append(AmdUvDeltaMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaW());
			builder.Append(EffLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaw());
			builder.Append(AmdUvGainPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaF());
			builder.Append(PowerStockW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaf());
			builder.Append(PowerEffW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaE());
			builder.Append(TempStockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gae());
			builder.Append(TempEffC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaX());
			builder.Append(PowerFloorW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gax());
			builder.Append(TempFloorC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaY());
			builder.Append(MaxCoolSaved.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gay());
			builder.Append(EffCapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaZ());
			builder.Append(AmdCoolDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaz());
			builder.Append(AmdCoolPowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBA());
			builder.Append(HotStockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBa());
			builder.Append(HotEffC.ToString());
			return true;
		}
	}

	internal enum LeverOwnership
	{
		Clean,
		Ours,
		Foreign,
		Unknown
	}

	internal readonly record struct AmdPreflightJudged(int Id, string Fa, bool Blocking, LeverOwnership Verdict, bool Blocks, bool ResetIfOurs, int Cur, int Factory, int Delta, int Tol, int? LedgerRaw, int? LedgerProof)
	{
		internal string Key
		{
			get
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(Id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(Cur);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBB());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append(Id.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBb());
			builder.Append((object?)Fa);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBC());
			builder.Append(Blocking.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZs());
			builder.Append(Verdict.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBc());
			builder.Append(Blocks.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBD());
			builder.Append(ResetIfOurs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBd());
			builder.Append(Cur.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBE());
			builder.Append(Factory.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBe());
			builder.Append(Delta.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBF());
			builder.Append(Tol.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBf());
			builder.Append(LedgerRaw.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBG());
			builder.Append(LedgerProof.ToString());
			return true;
		}
	}

	internal readonly record struct AmdPreflightPlan(AmdPreflightJudged? Block, IReadOnlyList<(AmdPreflightJudged Lever, bool Consented)> Ours, string[] Armed)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBg());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBH());
			builder.Append(Block.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBh());
			builder.Append(Ours);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBI());
			builder.Append(Armed);
			return true;
		}
	}

	internal enum AmdPreflightReset
	{
		VramClockOnly,
		TuneWithoutPower,
		Tune
	}

	internal readonly record struct AmdRunExitReset(bool CoreClock, bool VoltageCap, bool Power)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBi());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBJ());
			builder.Append(CoreClock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBj());
			builder.Append(VoltageCap.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPA());
			builder.Append(Power.ToString());
			return true;
		}
	}

	internal enum AmdMemSweepAct
	{
		LeaveAsFound,
		Reset
	}

	internal readonly record struct AmdCoreGateVerdict(string? Block, int[] SilentIds, bool DriverRefused, string Evidence, bool PressRetries = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBK());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBH());
			builder.Append((object?)Block);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBk());
			builder.Append(SilentIds);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBL());
			builder.Append(DriverRefused.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBl());
			builder.Append(PressRetries.ToString());
			return true;
		}
	}

	internal enum SoakChunkAct
	{
		Clean,
		NotDone,
		Step,
		StepCap
	}

	internal enum MemValidateStep
	{
		Continue,
		Unstable,
		TooHot
	}

	internal sealed class BenchTimeoutAbort : Exception
	{
	}

	public readonly record struct GpuLive(float? CoreMv, float? PowerW, float? ClockMhz, float? EdgeC, float? HotspotC, float? MemC, float? FanPct = null, float? MemMhz = null, float? LoadPct = null)
	{
		public bool Any
		{
			get
			{
				if (!CoreMv.HasValue && !PowerW.HasValue && !ClockMhz.HasValue)
				{
					return EdgeC.HasValue;
				}
				return true;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBm());
			builder.Append(CoreMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyw());
			builder.Append(ClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erk());
			builder.Append(HotspotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
			builder.Append(MemC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erj());
			builder.Append(MemMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRn());
			builder.Append(LoadPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBN());
			builder.Append(Any.ToString());
			return true;
		}
	}

	internal sealed record LoadStats(float? Mv, float? MvIqr, float? PeakMv, float? MvStep, float? W, float? WIqr, float? WStep, float? Mhz, float? EdgeC, float? EdgeStep, float? MaxEdgeC, float? MaxHotC, float? MemC, float? FanPct, int N, float? MemMhzMin = null, float? MemMhzMax = null, LightCoverageEvidence? LightCoverage = null, float? MhzUpper = null, float? MhzStep = null)
	{
		public static readonly LoadStats Empty = new LoadStats(null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0);

		public string Brief()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 10);
			defaultInterpolatedStringHandler.AppendFormatted(F(EdgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(F(W, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(F(Mhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(F(Mv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBn());
			defaultInterpolatedStringHandler.AppendFormatted(F(PeakMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBO());
			defaultInterpolatedStringHandler.AppendFormatted(F(MvIqr, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(F(WIqr, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBo());
			defaultInterpolatedStringHandler.AppendFormatted(F(MvStep, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBP());
			defaultInterpolatedStringHandler.AppendFormatted(F(FanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBp());
			defaultInterpolatedStringHandler.AppendFormatted(N);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			float? maxHotC = MaxHotC;
			string text2;
			if (maxHotC.HasValue)
			{
				float valueOrDefault = maxHotC.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBQ());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			maxHotC = MemC;
			string text3;
			if (maxHotC.HasValue)
			{
				float valueOrDefault2 = maxHotC.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBq());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
				text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			maxHotC = MemMhzMin;
			string text4;
			if (maxHotC.HasValue)
			{
				float valueOrDefault3 = maxHotC.GetValueOrDefault();
				maxHotC = MemMhzMax;
				if (maxHotC.HasValue)
				{
					float valueOrDefault4 = maxHotC.GetValueOrDefault();
					if (valueOrDefault3 != valueOrDefault4)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBR());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						text4 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBR());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
						text4 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					goto IL_0318;
				}
			}
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			goto IL_0318;
			IL_0318:
			return text + text2 + text3 + text4;
			static string F(float? v, string u, string fmt = "0")
			{
				if (!v.HasValue)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
				}
				return v.GetValueOrDefault().ToString(fmt) + u;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBr());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyu());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esu());
			builder.Append(MvIqr.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esq());
			builder.Append(PeakMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esT());
			builder.Append(MvStep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EjA());
			builder.Append(W.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esV());
			builder.Append(WIqr.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esU());
			builder.Append(WStep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
			builder.Append(Mhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.est());
			builder.Append(EdgeStep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esS());
			builder.Append(MaxEdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ess());
			builder.Append(MaxHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
			builder.Append(MemC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esR());
			builder.Append(FanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBS());
			builder.Append(N.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBs());
			builder.Append(MemMhzMin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBT());
			builder.Append(MemMhzMax.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esX());
			builder.Append(LightCoverage);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBt());
			builder.Append(MhzUpper.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBU());
			builder.Append(MhzStep.ToString());
			return true;
		}

		[CompilerGenerated]
		private LoadStats(LoadStats original)
		{
			Mv = original.Mv;
			MvIqr = original.MvIqr;
			PeakMv = original.PeakMv;
			MvStep = original.MvStep;
			W = original.W;
			WIqr = original.WIqr;
			WStep = original.WStep;
			Mhz = original.Mhz;
			EdgeC = original.EdgeC;
			EdgeStep = original.EdgeStep;
			MaxEdgeC = original.MaxEdgeC;
			MaxHotC = original.MaxHotC;
			MemC = original.MemC;
			FanPct = original.FanPct;
			N = original.N;
			MemMhzMin = original.MemMhzMin;
			MemMhzMax = original.MemMhzMax;
			LightCoverage = original.LightCoverage;
			MhzUpper = original.MhzUpper;
			MhzStep = original.MhzStep;
		}
	}

	private sealed record LiveStamp(GpuLive G, long AtMs)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBu());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBV());
			builder.Append(G.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBv());
			builder.Append(AtMs.ToString());
			return true;
		}
	}

	internal sealed record NoiseFloor(double ScorePct, double PowerW, double TempC, double MvSd, double MvQuantum, double TempQuantum, double PowerQuantum, bool Measured, bool Pinned, int Runs, EngineTuning.NoiseT? T = null)
	{
		private EngineTuning.NoiseT N => T ?? EngineTuning.Builtin.Noise;

		public double ScoreGainFactor => 1.0 + Math.Max(N.GainSigmaMult * ScorePct, N.GainMinPct) / 100.0;

		public double UnstableRatio => 1.0 - Math.Clamp(N.UnstableSigmaMult * ScorePct / 100.0, N.UnstableDropMin, N.UnstableDropMax);

		public double TempFloor => Math.Max(N.TempSigmaMult * TempC, TempQuantum);

		public double PowerFloor => Math.Max(N.PowerSigmaMult * PowerW, Math.Max(PowerQuantum, N.PowerFloorMinW));

		public double MvFloor => Math.Max(N.MvSigmaMult * MvSd, MvQuantum);

		public int Rank
		{
			get
			{
				if (Measured)
				{
					return (Pinned ? N.RankPinnedBonus : 0) + Math.Min(Runs, N.RankRunsCap);
				}
				return -1;
			}
		}

		public static readonly NoiseFloor Unknown = new NoiseFloor(0.5, 1.5, 1.0, 0.0, 5.0, 1.0, 1.0, Measured: false, Pinned: false, 0);

		public string Brief()
		{
			if (!Measured)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBW();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBw());
			defaultInterpolatedStringHandler.AppendFormatted(ScorePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZe());
			defaultInterpolatedStringHandler.AppendFormatted(PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBX());
			defaultInterpolatedStringHandler.AppendFormatted(TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBx());
			defaultInterpolatedStringHandler.AppendFormatted(MvSd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBY());
			defaultInterpolatedStringHandler.AppendFormatted(MvQuantum, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZG());
			defaultInterpolatedStringHandler.AppendFormatted(TempQuantum, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efq());
			defaultInterpolatedStringHandler.AppendFormatted(PowerQuantum, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBy());
			defaultInterpolatedStringHandler.AppendFormatted(Runs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(Pinned ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBZ());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbA());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gba());
			builder.Append(ScorePct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbB());
			builder.Append(MvSd.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbb());
			builder.Append(MvQuantum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbC());
			builder.Append(TempQuantum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbc());
			builder.Append(PowerQuantum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWn());
			builder.Append(Measured.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbD());
			builder.Append(Pinned.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbd());
			builder.Append(Runs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbE());
			builder.Append(T.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaS());
			builder.Append(ScoreGainFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbe());
			builder.Append(UnstableRatio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
			builder.Append(MvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbF());
			builder.Append(Rank.ToString());
			return true;
		}

		[CompilerGenerated]
		private NoiseFloor(NoiseFloor original)
		{
			ScorePct = original.ScorePct;
			PowerW = original.PowerW;
			TempC = original.TempC;
			MvSd = original.MvSd;
			MvQuantum = original.MvQuantum;
			TempQuantum = original.TempQuantum;
			PowerQuantum = original.PowerQuantum;
			Measured = original.Measured;
			Pinned = original.Pinned;
			Runs = original.Runs;
			T = original.T;
		}
	}

	private sealed class RunEffects : IRunEffects
	{
		private readonly GpuTuneService _s;

		private readonly IProgress<string> _progress;

		private readonly EngineTuning _t;

		private readonly float? _stockMemC;

		internal RunEffects(GpuTuneService s, IProgress<string> progress, EngineTuning tuning, float? stockMemC = null)
		{
			_s = s;
			_progress = progress;
			_t = tuning;
			_stockMemC = stockMemC;
		}

		public void Say(string text, int stage)
		{
			IProgress<string> progress = _progress;
			string value;
			if (stage <= 0)
			{
				value = text;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
				defaultInterpolatedStringHandler.AppendFormatted(stage);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				value = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			progress.Report(value);
		}

		public void RememberFatal(int khz, string evidence)
		{
			_s.RecordCoreFatal(khz, evidence);
		}

		public void RememberAnchor(int khz, string evidence)
		{
			_s.RecordCoreAnchor(khz, evidence);
		}

		public void RememberCrash(string phase, int uvMv, int fmaxDeltaMhz, string evidence)
		{
			_s.RecordAmdCrash(phase, uvMv, fmaxDeltaMhz, evidence, _s.AmdRunAnchorForMemory());
		}

		public void RememberPrevCap(int pcm)
		{
			_s.RememberPrevPowerPcm(pcm);
		}

		public void PersistNoise(NoiseFloor floor)
		{
			_s.PersistNoiseIfBetter(floor);
		}

		public void Gate(string label, bool passed, string why)
		{
			RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKY() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			if (passed)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkJ() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + why);
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + why);
			}
		}

		public void Close(string axis, int steps, bool degenerate, string why)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbf());
			defaultInterpolatedStringHandler.AppendFormatted(axis);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbG());
			defaultInterpolatedStringHandler.AppendFormatted(steps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPr());
			defaultInterpolatedStringHandler.AppendFormatted(degenerate ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			defaultInterpolatedStringHandler.AppendFormatted(why);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		public void MemStep(int offKhz, string verdict, double gbps, double bestGbps, long errors, float? memC)
		{
			if (!(verdict == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL()))
			{
				if (!(verdict == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz()))
				{
					if (!(verdict == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr()))
					{
						if (verdict == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ())
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(109, 3);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcN());
							defaultInterpolatedStringHandler.AppendFormatted(offKhz / 1000);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
							defaultInterpolatedStringHandler.AppendFormatted(gbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbj());
							defaultInterpolatedStringHandler.AppendFormatted(bestGbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbK());
							LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(56, 4);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbk());
							defaultInterpolatedStringHandler2.AppendFormatted(memC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbL());
							defaultInterpolatedStringHandler2.AppendFormatted(offKhz / 1000);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbl());
							defaultInterpolatedStringHandler2.AppendFormatted(MemTempText(VramSweepRules.MemCeilingC(_stockMemC, _t.Vram)));
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbM());
							defaultInterpolatedStringHandler2.AppendFormatted(MemTempText(_stockMemC));
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
							LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbm());
						}
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(41, 2);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbJ());
						defaultInterpolatedStringHandler3.AppendFormatted(errors);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMG());
						defaultInterpolatedStringHandler3.AppendFormatted(offKhz / 1000);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbi());
						LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
					}
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(38, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcK());
					defaultInterpolatedStringHandler4.AppendFormatted(offKhz / 1000);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbi());
					LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
				}
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djX());
				defaultInterpolatedStringHandler5.AppendFormatted(offKhz / 1000);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcE());
				defaultInterpolatedStringHandler5.AppendFormatted(gbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbH());
				string text = defaultInterpolatedStringHandler5.ToStringAndClear();
				string text2;
				if (memC.HasValue)
				{
					float valueOrDefault = memC.GetValueOrDefault();
					defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(8, 1);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbh());
					defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					text2 = defaultInterpolatedStringHandler5.ToStringAndClear();
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				LogService.Info(text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbI());
			}
		}
	}

	internal readonly record struct StepDown(int FromLevel, int ToLevel, string VramFrom, string VramTo)
	{
		internal bool TuneTurnedOff
		{
			get
			{
				if (FromLevel > 0)
				{
					return ToLevel == 0;
				}
				return false;
			}
		}

		internal bool Any
		{
			get
			{
				if (FromLevel <= 0)
				{
					return VramTo.Length > 0;
				}
				return true;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbn());
			builder.Append(FromLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAR());
			builder.Append(ToLevel.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbO());
			builder.Append((object?)VramFrom);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAr());
			builder.Append((object?)VramTo);
			return true;
		}
	}

	internal sealed record GpuFailure(string Trigger, string LiveProfile, DateTime AtUtc, DateTime HandledThroughUtc, int VramKhz, string CardKey, bool GpuSpecific, string Where, string Evidence, bool SkipHandledCheck = false, int LevelAtFailure = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbo());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbP());
			builder.Append((object?)Trigger);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbp());
			builder.Append((object?)LiveProfile);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvT());
			builder.Append(AtUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbQ());
			builder.Append(HandledThroughUtc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAb());
			builder.Append(VramKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAC());
			builder.Append((object?)CardKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbq());
			builder.Append(GpuSpecific.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbR());
			builder.Append((object?)Where);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbr());
			builder.Append(SkipHandledCheck.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbS());
			builder.Append(LevelAtFailure.ToString());
			return true;
		}
	}

	internal readonly record struct Incident(DateTime T0, DateTime T1, DateTime TJudge, bool Reset, int Records, string Subjects)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbs());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbT());
			builder.Append(T0.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbt());
			builder.Append(T1.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbU());
			builder.Append(TJudge.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbu());
			builder.Append(Reset.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbV());
			builder.Append(Records.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbv());
			builder.Append((object?)Subjects);
			return true;
		}
	}

	internal readonly record struct IncidentSkip(Incident Inc, string Key, string Reason, string Facts)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbw());
			builder.Append(Inc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etr());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
			builder.Append((object?)Reason);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbX());
			builder.Append((object?)Facts);
			return true;
		}
	}

	internal sealed record LoggedJudgement(GpuFailure? Charge, IReadOnlyList<Incident> Charged, IReadOnlyList<IncidentSkip> Skipped, IReadOnlyList<Incident> Pending, IReadOnlyList<Incident> ResetsNotOurs, bool AnyEvidenceWithVramLive, IReadOnlyList<GpuFailure> SupersededCaps, int DroppedHandled, string ChargeFacts)
	{
		internal static readonly LoggedJudgement Nothing = new LoggedJudgement(null, Array.Empty<Incident>(), Array.Empty<IncidentSkip>(), Array.Empty<Incident>(), Array.Empty<Incident>(), AnyEvidenceWithVramLive: false, Array.Empty<GpuFailure>(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbx());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbY());
			builder.Append(Charge);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gby());
			builder.Append(Charged);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fth());
			builder.Append(Skipped);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GbZ());
			builder.Append(Pending);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbz());
			builder.Append(ResetsNotOurs);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCA());
			builder.Append(AnyEvidenceWithVramLive.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCa());
			builder.Append(SupersededCaps);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCB());
			builder.Append(DroppedHandled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCb());
			builder.Append((object?)ChargeFacts);
			return true;
		}

		[CompilerGenerated]
		private LoggedJudgement(LoggedJudgement original)
		{
			Charge = original.Charge;
			Charged = original.Charged;
			Skipped = original.Skipped;
			Pending = original.Pending;
			ResetsNotOurs = original.ResetsNotOurs;
			AnyEvidenceWithVramLive = original.AnyEvidenceWithVramLive;
			SupersededCaps = original.SupersededCaps;
			DroppedHandled = original.DroppedHandled;
			ChargeFacts = original.ChargeFacts;
		}
	}

	internal readonly record struct BenchRunResult(double Score, string Hash, bool TimedOut, MeasurementFailure Failure, int? WorkerExitCode = null, LightWorkTrace? LightTrace = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCC());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esp());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esQ());
			builder.Append((object?)Hash);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
			builder.Append(TimedOut.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
			builder.Append(Failure.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eso());
			builder.Append(WorkerExitCode.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCc());
			builder.Append(LightTrace);
			return true;
		}
	}

	internal readonly record struct VramRunResult(double Gbps, long Errors, bool Ok, bool TimedOut, MeasurementFailure Failure, int? WorkerExitCode = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esm());
			builder.Append(Gbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esN());
			builder.Append(Errors.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
			builder.Append(TimedOut.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
			builder.Append(Failure.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eso());
			builder.Append(WorkerExitCode.ToString());
			return true;
		}
	}

	internal sealed class MeasurementUnavailableException : Exception
	{
		internal MeasurementFailure Failure { get; }

		public MeasurementUnavailableException(MeasurementFailure failure) : base(MeasurementStopText(failure))
		{
			Failure = failure;
		}
	}

	internal const string CalibrationStopGpuSoftwareSuffix = "اگه نرم\u200cافزار کارت گرافیک باز و روی تیون دستیه ببندش و دوباره بزن، اگه بازم نشد از بخش گزارش باگ بهمون خبر بده تا درستش کنیم.";

	private bool _amdOdnPowerUnknownRun;

	private int? _amdRunPowerWrittenPct;

	private bool _amdRunLeftCardUntouched;

	private int? _amdRunVoltAnchorMv;

	private float? _amdRunStockLoadMv;

	private float? _amdRunHotRefMv;

	private float? _amdRunHotRefMemMhzMin;

	private float? _amdRunUvGateMemMhzMin;

	private int _amdRunUvBenches;

	private int _amdRunUvMemOffTop;

	private int _amdRunUvStepMv;

	private int _runHangs;

	private bool _runRemembered;

	private bool _runRetryBlocked;

	private static readonly JsonSerializerOptions NoticeJson = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private const int AmdUvMaxDropMv = 120;

	internal const int StepKhz = 30000;

	internal const int MaxOffsetKhz = 210000;

	internal const int HardCapKhz = 450000;

	internal const int BenchSeconds = 10;

	private const int NvForeignTolCoreKhz = 15000;

	private const int NvForeignTolMemKhz = 50000;

	internal const int SoakSeconds = 40;

	internal const int HardBurstSeconds = 12;

	internal const int HardBurstRepeats = 2;

	private const double ScoreNoiseFactor = 1.01;

	private const int AmdUvMarginSteps = 2;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private readonly AgentSettingsService _settings;

	private readonly GameTrackerService _gameTracker;

	private int _running;

	private GpuFanCurveService.FanHold? _activeHold;

	private volatile bool _pinBroken;

	private int _pinMiss;

	private int _pinSensorWarned;

	private const int LiveFreshMs = 3000;

	private LoadStats? _lastBenchStats;

	private static int _startupStrikeJudged;

	internal const double LeverPowerFlatPct = 0.05;

	internal const double LeverClockRisePct = 0.03;

	private static readonly object _saidGate = new object();

	private static readonly HashSet<string> _said = new HashSet<string>(StringComparer.Ordinal);

	private static int _sweepDeferredLatch;

	private static int _sweepCardHalfTaken;

	internal const int BoostBinKhz = 15000;

	internal const TuneLevel LevelDefault = TuneLevel.SiliconLottery;

	internal const int LevelClockGapBins = 3;

	private int _runLevel = 3;

	private Dictionary<string, object?>? _runSnapshot;

	private bool _runSnapshotMem;

	private int _runSwapGen;

	private int _adoptedJudgedGen;

	private const int ThermalRecoveryMarginC = 6;

	private int _fanCeilingWarned;

	private bool _brakeRetried;

	private bool _fanEscalated;

	private const double AmdUvScoreWinPct = 2.0;

	private NvidiaCalibrationRecovery? _nvRecovery;

	internal const string AmdCoreNoLandText = "درایور کارتت فرمان تیون رو قبول کرد ولی مطمئن نشدم روی کارت اعمال شده، برای همین تست رو شروع نکردم. اگه باز همین شد، از بخش گزارش باگ بهمون خبر بده تا بررسیش کنیم.";

	private IReadOnlyCollection<string> _amdForeignTold = (IReadOnlyCollection<string>)(object)Array.Empty<string>();

	private string? _memForeignTold;

	private const int NvDebtTolKhz = 2000;

	private GpuCapabilityMatrix? _capMatrix;

	private static readonly Version MinTuneHelperVersion = new Version(1, 4);

	private const int MemValidateChunkSeconds = 60;

	private const int MemValidateStepDownKhz = 125000;

	private const int MemValidateAmdStepDownKhz = 62500;

	private const int MemValidateAmdFloorKhz = 5000;

	internal const string MemFailUserLine = "اورکلاک VRAM موفق نبود، گزارش خطا برای تیممون ارسال شد تا بررسی کنیم، مرسی که صبوری می\u200cکنی ❤\ufe0f";

	internal const string MemHotUserLine = "دمای حافظه\u200cی کارتت بالاست و اورکلاک VRAM براش امن نیست، برای همین چیزی اعمال نکردیم.";

	internal const string MemNoGainUserLine = "کارتت با اورکلاک VRAM کندتر شد، برای همین اعمالش نکردیم.";

	internal const string MemValidateHotUserLine = "حافظه\u200cی کارتت خیلی داغ شد، آزمون طولانی رو متوقف کردیم و آفستت دست نخورد.";

	private const int MemStockPlateauMaxBenches = 4;

	internal const string MemValidateHotReason = "mem-hot";

	internal const string MemCrashCapStopReason = "crash-cap";

	private const int MemMaxApplicableKhz = 1000000;

	internal const int MemStepSeconds = 8;

	private Func<float?>? _memTempC;

	private int _benchTimeoutsThisRun;

	internal const int AppSettleSeconds = 90;

	internal const int GameSettleSeconds = 120;

	internal const string SettleText = "سیستم هنوز سرش شلوغه، یکی دو دقیقه صبر می\u200cکنیم تا تست دقیق انجام بشه.";

	private const float MinMeaningfulMv = 500f;

	private const int PowerSanityCeilingW = 1000;

	private const float QuantStepMaxShareOfSpan = 0.5f;

	private LiveStamp? _lastLive;

	private string _journalWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG();

	private int _journalLockMhz;

	private volatile bool _engineRun;

	internal const string MemValidateCleanupReason = "native-cleanup";

	internal const string MemValidateCleanupUserLine = "ارتباط با ابزار درایور هنگام بازگردانی کارت برقرار نشد؛ مدت اعتبارسنجی\u0650 ثبت\u200cشده حفظ شد. از بخش گزارش باگ، گزارش برنامه را برای بررسی ارسال کنید.";

	internal static readonly string[] MemProfileLadder = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()
	};

	private static readonly object ChargeGate = new object();

	internal static readonly TimeSpan FaultGameEndWindow = TimeSpan.FromSeconds(90.0);

	private static readonly string[] GameDiedCauses = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByZ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYu()
	};

	private int ScanStepKhz
	{
		get
		{
			if (ActiveRecipe.StepKhz <= 0)
			{
				return 30000;
			}
			return ActiveRecipe.StepKhz;
		}
	}

	internal static int ThermalBrakeEdgeC => EngineTuning.Builtin.Therm.BrakeEdgeC;

	internal static int ThermalBrakeHotspotC => EngineTuning.Builtin.Therm.BrakeHotspotC;

	public GpuFanCurveService? FanCurve { get; set; }

	private bool PinnedEffective
	{
		get
		{
			GpuFanCurveService.FanHold activeHold = _activeHold;
			if (activeHold != null && activeHold.Pinned)
			{
				return !_pinBroken;
			}
			return false;
		}
	}

	private static bool IsAmd => GpuInfo.Primary == GpuVendor.Amd;

	public string? LastStopNote { get; private set; }

	internal MeasurementFailure LastMeasurementFailure { get; private set; }

	public string? LastStopLeverKey { get; private set; }

	public string? LastMemStopReason { get; private set; }

	public int LastMemStopLastCleanKhz { get; private set; }

	public string? LastMemValidateStopReason { get; private set; }

	public string FanCondition { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diT();


	public bool IsRunning => Volatile.Read(ref _running) == 1;

	internal static string CurrentHwSignature => GpuInfo.CurrentIdentity.Signature;

	internal static bool CurrentIdentityKnown => GpuInfo.CurrentIdentity.Known;

	internal static bool IdentityHeldNow => IdentityHeldOverride ?? GpuInfo.CurrentIdentity.Held;

	internal static bool? IdentityHeldOverride { get; set; }

	internal static int ThermalHeadroomC => EngineTuning.Builtin.Warm.HeadroomC;

	internal static int FanEscalationStepPct => EngineTuning.Builtin.Warm.FanStepPct;

	internal bool LastCorePressRetries { get; private set; }

	public string? LastClockQueryFail { get; private set; }

	public TuneRecipeService.Values ActiveRecipe { get; set; } = TuneRecipeService.Builtin;


	public GpuCapabilityMatrix CapMatrix
	{
		get
		{
			if (_capMatrix == null)
			{
				_capMatrix = new GpuCapabilityMatrix(_settings);
				_capMatrix.Load(_helper.HelperVersion);
			}
			return _capMatrix;
		}
	}

	internal static string MemCrashCapZeroUserLine
	{
		get
		{
			if (!UiLang.IsEn)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMt();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMU();
		}
	}

	public Func<GpuLive>? LiveGpuRead { get; set; }

	private static int SampleHz
	{
		get
		{
			if (!IsAmd)
			{
				return 2;
			}
			return 4;
		}
	}

	internal RunJournal? Journal { get; set; }

	internal static string CardKey => CardKeyOverride ?? CardKeyOf(GpuInfo.PrimaryPciId, GpuInfo.Primary);

	internal static string? CardKeyOverride { get; set; }

	private int? AmdDeltaOf(int id)
	{
		try
		{
			if (id == 37)
			{
				return AmdGpuService.VoltageDeltaNow(_amdRunVoltAnchorMv.GetValueOrDefault());
			}
			AmdGpuService.Range range = AmdGpuService.RangeOf(id);
			if ((object)range != null)
			{
				int? num = AmdGpuService.CurrentOf(id);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					return AmdGpuService.RangeIsOffset(range) ? valueOrDefault : (valueOrDefault - range.Default);
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	internal static string AmdLeverNotSeatedNote(string noteKey, bool powerResetWritten = true)
	{
		string text = StopKindOf(noteKey);
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwz())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHE();
		}
		if (powerResetWritten && text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHe(), StringComparison.Ordinal))
		{
			string text2 = text;
			int length = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHe().Length;
			if (int.TryParse(text2.Substring(length, text2.Length - length), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHF() + SignedPct(result) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHf();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSA();
	}

	private static string StopKindOf(string noteKey)
	{
		int num = noteKey.IndexOf(':');
		if (num >= 0)
		{
			int num2 = num + 1;
			return noteKey.Substring(num2, noteKey.Length - num2);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static string SignedPct(int pct)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXL() + pct.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ(), CultureInfo.InvariantCulture);
	}

	internal static string CalibrationStopAlertText(string stop, string? leverNotSeatedKey)
	{
		string text = stop.TrimEnd().TrimEnd('.');
		if (leverNotSeatedKey != null && StopKindOf(leverNotSeatedKey).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHe(), StringComparison.Ordinal))
		{
			return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();
		}
		return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXP();
	}

	private bool AmdOdnPowerUnknownNow()
	{
		if (_amdOdnPowerUnknownRun)
		{
			return true;
		}
		if (!AmdGpuService.IsOverdriveN)
		{
			return false;
		}
		if (!AmdOdnPowerUnknown(isOverdriveN: true, (object)AmdGpuService.RangeOf(9) != null, AmdGpuService.OdnPowerStockKnown, AmdGpuService.CurrentOf(9)))
		{
			return false;
		}
		_amdOdnPowerUnknownRun = true;
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHG());
		return true;
	}

	private bool AmdRunResetIncludesPowerNow()
	{
		return AmdRunResetIncludesPower(AmdOdnPowerUnknownNow(), _amdRunPowerWrittenPct);
	}

	private bool AmdRunResetTune()
	{
		if (!AmdRunResetIncludesPowerNow())
		{
			return LeverIo.AmdResetTuneExceptPower();
		}
		bool flag = LeverIo.AmdResetTune();
		_amdRunPowerWrittenPct = AmdRunPowerMarkAfterReset(_amdRunPowerWrittenPct, flag, AmdResetWritesPower(AmdGpuService.IsOverdriveN, AmdGpuService.OdnPowerStockKnown));
		return flag;
	}

	private bool AmdRunSetPowerPct(int pct)
	{
		if (!LeverIo.AmdSetPowerPct(pct))
		{
			return false;
		}
		_amdRunPowerWrittenPct = ((pct == 0) ? null : new int?(pct));
		return true;
	}

	private static bool AmdLeversReadFactory()
	{
		try
		{
			if ((AmdGpuService.VoltageDeltaNow(0) ?? 1) != 0)
			{
				return false;
			}
			AmdGpuService.Range range = AmdGpuService.RangeOf(0);
			if ((object)range != null)
			{
				int? num = AmdGpuService.CurrentOf(0);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					return Math.Abs(AmdGpuService.RangeIsOffset(range) ? valueOrDefault : (valueOrDefault - range.Default)) <= AmdGpuService.CoreSeatToleranceMhz();
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private int AmdRunVoltAnchor()
	{
		int? amdRunVoltAnchorMv = _amdRunVoltAnchorMv;
		if (amdRunVoltAnchorMv.HasValue)
		{
			return amdRunVoltAnchorMv.GetValueOrDefault();
		}
		AmdGpuService.Range range = AmdGpuService.RangeOf(37);
		bool isOverdriveN = AmdGpuService.IsOverdriveN;
		int num = (((object)range != null) ? AmdGpuService.PlanVoltageAnchor(range, _amdRunStockLoadMv, _amdRunUvStepMv, isOverdriveN) : 0);
		int num2 = num;
		_amdRunVoltAnchorMv = num2;
		string message;
		if ((object)range != null)
		{
			if (isOverdriveN)
			{
				float? amdRunStockLoadMv = _amdRunStockLoadMv;
				if (amdRunStockLoadMv.HasValue)
				{
					float valueOrDefault = amdRunStockLoadMv.GetValueOrDefault();
					if (num2 >= 0)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHg());
						defaultInterpolatedStringHandler.AppendFormatted(range.Default);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHH());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHh());
						defaultInterpolatedStringHandler.AppendFormatted(3 * _amdRunUvStepMv);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHI());
						message = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(114, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHi());
						defaultInterpolatedStringHandler2.AppendFormatted(num2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHJ());
						defaultInterpolatedStringHandler2.AppendFormatted(range.Default);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHj());
						defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHK());
						message = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(111, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHk());
					defaultInterpolatedStringHandler3.AppendFormatted(range.Default);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHL());
					message = defaultInterpolatedStringHandler3.ToStringAndClear();
				}
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(89, 1);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHl());
				defaultInterpolatedStringHandler4.AppendFormatted(range.Default);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHM());
				string text = defaultInterpolatedStringHandler4.ToStringAndClear();
				float? amdRunStockLoadMv2 = _amdRunStockLoadMv;
				string text2;
				if (amdRunStockLoadMv2.HasValue)
				{
					float valueOrDefault2 = amdRunStockLoadMv2.GetValueOrDefault();
					defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(49, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHm());
					defaultInterpolatedStringHandler4.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHN());
					text2 = defaultInterpolatedStringHandler4.ToStringAndClear();
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				message = text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHn();
			}
		}
		else
		{
			message = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHO();
		}
		LogService.Info(message);
		return num2;
	}

	private static BenchRunResult WithAmdIoFailure(BenchRunResult result)
	{
		MeasurementFailure lastFailure = AmdIoSession.LastFailure;
		if (!result.Failure.Present && lastFailure.Present)
		{
			return result with
			{
				Failure = lastFailure
			};
		}
		return result;
	}

	internal static TuneOutcome WithNativeCleanupFailure(TuneOutcome outcome, MeasurementFailure nativeFailure)
	{
		if (!nativeFailure.Present || outcome.Failure.Present)
		{
			return outcome;
		}
		return outcome with
		{
			Finished = false,
			Reason = (nativeFailure.IsCancelled ? AbortReason.Cancelled : AbortReason.MeasurementUnavailable),
			Failure = nativeFailure,
			Note = nativeFailure.Key,
			Human = MeasurementStopText(nativeFailure)
		};
	}

	private static bool AmdNativeWrite(Func<bool> write)
	{
		AmdIoSession.ThrowIfUnavailable();
		bool result = write();
		AmdIoSession.ThrowIfUnavailable();
		return result;
	}

	private AmdGpuPort BuildAmdPort(CancellationToken ct, Func<float?>? gpuTemp, Func<float?>? gpuHotspot, Func<float?>? gpuClock)
	{
		Func<float?> gpuClock2 = gpuClock;
		Func<float?> gpuHotspot2 = gpuHotspot;
		Func<float?> gpuTemp2 = gpuTemp;
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx();
		EngineTuning.ThermT lightThermal = EngineTuning.Builtin.Therm;
		ThermalRules.StockPeak? lightStockPeak = null;
		return new AmdGpuPort((int mhz) => AmdNativeWrite(() => LeverIo.AmdSetCoreClockDeltaMhz(mhz)), (int mv) => AmdNativeWrite(() => LeverIo.AmdSetVoltageDeltaMv(mv, AmdRunVoltAnchor())), (int pct) => AmdNativeWrite(() => AmdRunSetPowerPct(pct)), () => AmdNativeWrite(AmdRunResetTune), delegate
		{
			int? coreDeltaMhz = null;
			int? absoluteCoreCeilingMhz = null;
			try
			{
				AmdGpuService.Range range = AmdGpuService.RangeOf(0);
				if ((object)range != null)
				{
					int? num2 = AmdGpuService.CurrentOf(0);
					if (num2.HasValue)
					{
						int valueOrDefault2 = num2.GetValueOrDefault();
						bool flag2 = AmdGpuService.RangeIsOffset(range);
						coreDeltaMhz = (flag2 ? valueOrDefault2 : (valueOrDefault2 - range.Default));
						if (!flag2 && valueOrDefault2 > 0)
						{
							absoluteCoreCeilingMhz = valueOrDefault2;
						}
					}
				}
			}
			catch
			{
			}
			return new AmdGpuPort.Readback(coreDeltaMhz, AmdDeltaOf(37), AmdDeltaOf(9), AmdDeltaOf(8), absoluteCoreCeilingMhz);
		}, delegate(int seconds, bool sampled)
		{
			LoadStats loadStats;
			BenchRunResult result2;
			if (sampled)
			{
				(result2, loadStats) = RunBenchSampled(seconds, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			else
			{
				result2 = RunBench(seconds, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				loadStats = LoadStats.Empty;
			}
			result2 = WithAmdIoFailure(result2);
			if (result2.Failure.Present)
			{
				return ToObserved(result2, loadStats, sampled, null, null, _pinBroken);
			}
			double score2 = result2.Score;
			string hash2 = result2.Hash;
			bool timedOut = result2.TimedOut;
			bool flag = sampled && AmdLeversReadFactory();
			result2 = WithAmdIoFailure(result2);
			if (result2.Failure.Present)
			{
				return ToObserved(result2, loadStats, sampled, null, null, _pinBroken);
			}
			if (flag)
			{
				float? num = loadStats.Mv ?? loadStats.PeakMv;
				if (num.HasValue)
				{
					float valueOrDefault = num.GetValueOrDefault();
					if (valueOrDefault > 0f)
					{
						_amdRunStockLoadMv = valueOrDefault;
					}
				}
			}
			if (sampled && loadStats.N > 0)
			{
				AmdMemFloorObserve(why, loadStats, flag, score2, timedOut);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(21, 3);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCw());
			defaultInterpolatedStringHandler3.AppendFormatted(why);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNT());
			defaultInterpolatedStringHandler3.AppendFormatted(score2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler3.AppendFormatted((hash2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ded() + hash2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear() + (sampled ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + loadStats.Brief()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			TallyBench(result2, ct.IsCancellationRequested);
			return ToObserved(result2, loadStats, sampled, gpuClock2, gpuHotspot2, _pinBroken);
		}, delegate
		{
			if (!ct.IsCancellationRequested)
			{
				if (AmdIoSession.LastFailure.Present)
				{
					return AbortReason.MeasurementUnavailable;
				}
				if (!_gameTracker.IsGameActive)
				{
					return AbortReason.None;
				}
				return AbortReason.GameStarted;
			}
			return AbortReason.Cancelled;
		}, null, () => (gpuTemp2?.Invoke(), gpuHotspot2?.Invoke()), delegate(int seconds)
		{
			BenchRunResult result = WithAmdIoFailure(RunBenchBurst(seconds, ct));
			TallyBench(result, ct.IsCancellationRequested);
			return ToObserved(result, LoadStats.Empty, sampled: false, null, null, _pinBroken);
		}, delegate(int seconds)
		{
			(BenchRunResult Result, LoadStats Stats) tuple = RunBenchSampled(seconds, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vc(), (GpuLive g) => ThermalRules.BrakeReason(g.EdgeC, g.HotspotC, lightThermal, lightStockPeak) != null);
			BenchRunResult item = tuple.Result;
			LoadStats item2 = tuple.Stats;
			item = WithAmdIoFailure(item);
			if (item.Failure.Present)
			{
				return ToObserved(item, item2, sampled: true, null, null, _pinBroken);
			}
			double score = item.Score;
			string hash = item.Hash;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(29, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCX());
			defaultInterpolatedStringHandler2.AppendFormatted(why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNT());
			defaultInterpolatedStringHandler2.AppendFormatted(score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler2.AppendFormatted((hash.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ded() + hash) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear() + ((item2.N > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + item2.Brief()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			TallyBench(item, ct.IsCancellationRequested);
			return ToObserved(item, item2, sampled: true, gpuClock2, gpuHotspot2, _pinBroken);
		}, delegate(string w)
		{
			why = w;
			JournalPhase(w);
			MarkMaxCoolAttempt(IsMaxCoolLabel(w));
		}, delegate(int khz)
		{
			if (khz != 0)
			{
				MarkCoreAttempt(khz);
			}
			else
			{
				ClearCoreAttempt();
			}
		}, delegate(bool open)
		{
			if (open)
			{
				MarkPowerOpenAttempt();
			}
			else
			{
				ClearPowerOpenAttempt();
			}
		}, delegate(int pct)
		{
			GpuFanCurveService.FanHold activeHold = _activeHold;
			if (activeHold != null && activeHold.Pinned && !_pinBroken && pct > activeHold.Pct && activeHold.RaiseToAsync(pct).GetAwaiter().GetResult())
			{
				FanCondition = activeHold.Describe();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCx());
				defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCY());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}, MarkUvAttempt, AmdUvStepAllowedNow, delegate
		{
		}, delegate
		{
			TdrCooldown(null);
		}, new AmdGpuPort.ReadbackTol(AmdGpuService.CoreSeatToleranceMhz(), AmdGpuService.StepOf(37), 0, AmdGpuService.StepOf(8)), delegate(EngineTuning.ThermT thermal, ThermalRules.StockPeak? stock)
		{
			lightThermal = thermal;
			lightStockPeak = stock;
		});
	}

	private TuneResult? RunAmdWithEngine(IProgress<string> progress, Func<float?>? gpuTemp, CancellationToken ct, Func<float?>? gpuPowerW, Func<float?>? gpuClock, Func<float?>? gpuHotspot)
	{
		InvalidateRunStartMarks();
		_amdOdnPowerUnknownRun = false;
		_amdRunPowerWrittenPct = null;
		_amdRunLeftCardUntouched = false;
		_amdRunVoltAnchorMv = null;
		_amdRunStockLoadMv = null;
		_amdRunHotRefMv = null;
		_amdRunHotRefMemMhzMin = null;
		_amdRunUvGateMemMhzMin = null;
		_amdRunUvBenches = 0;
		_amdRunUvMemOffTop = 0;
		AmdGpuService.Range range = AmdGpuService.RangeOf(0);
		AmdGpuService.Range range2 = AmdGpuService.RangeOf(37);
		AmdGpuService.Range range3 = AmdGpuService.RangeOf(9);
		AmdIoSession.ThrowIfUnavailable();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHo());
		string value;
		if ((object)range != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(range.Min);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler2.AppendFormatted(range.Max);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHP());
			defaultInterpolatedStringHandler2.AppendFormatted(range.Default);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeK());
		string value2;
		if ((object)range2 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(9, 3);
			defaultInterpolatedStringHandler3.AppendFormatted(range2.Min);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler3.AppendFormatted(range2.Max);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHP());
			defaultInterpolatedStringHandler3.AppendFormatted(range2.Default);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			value2 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqw());
		string value3;
		if ((object)range3 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler4.AppendFormatted(range3.Min);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			defaultInterpolatedStringHandler4.AppendFormatted(range3.Max);
			value3 = defaultInterpolatedStringHandler4.ToStringAndClear();
		}
		else
		{
			value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if ((object)range == null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHp());
			LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHQ();
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHq());
			return null;
		}
		LeverIo.AmdResetWriteVerify();
		AmdIoSession.ThrowIfUnavailable();
		LogConditions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHR());
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHr());
		bool odnPowerUnknown = AmdOdnPowerUnknownNow();
		AmdIoSession.ThrowIfUnavailable();
		if (AmdCoreRunBlockedByUnknownPower(odnPowerUnknown, memRun: false))
		{
			_amdRunLeftCardUntouched = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHS());
			string text2 = (LastStopNote = AmdLeverNotSeatedNote(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			string text3 = text2;
			progress.Report(text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
			return null;
		}
		if (AmdGpuService.IsOverdriveN)
		{
			(int Resets, int Writes) tuple = AmdGpuService.OdnMemoryWriteCounts();
			int item = tuple.Resets;
			int item2 = tuple.Writes;
			string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHs();
			string text5 = AmdGpuService.OdnMemoryNowText() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHt());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHU());
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHu());
			LogService.Info(text4 + text5 + defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!AmdNativeWrite(AmdRunResetTune))
		{
			string text6 = AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHV();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHv() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHW() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHw());
			return null;
		}
		if (!AmdEngineTableWriteAllowed(_runLevel, AmdGpuService.IsOverdriveN))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHX());
			defaultInterpolatedStringHandler.AppendFormatted(_runLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHx());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHY());
			LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHy();
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHZ());
			return null;
		}
		WaitForCooldown(progress, gpuTemp, gpuHotspot, ct);
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHz());
			return null;
		}
		EngineTuning engineTuning = EngineTuningFactory.From(ActiveRecipe);
		int num = Math.Min(120, ActiveRecipe.AmdUvMaxDropMv);
		int num2 = (((object)range2 != null) ? Math.Max(AmdGpuService.MinDelta(37), -num) : 0);
		int num3 = Math.Max(1, AmdGpuService.StepOf(37));
		int num4 = Math.Max(engineTuning.Amd.UvStepMv, num3);
		if (num4 % num3 != 0)
		{
			num4 = (num4 / num3 + 1) * num3;
		}
		NoteAmdRunUvStep(num4);
		(int, bool, int, int) tuple2 = AmdCrashMemory();
		int num5 = range3?.Max ?? 0;
		bool flag = (object)range3 != null && PowerOpenIsFatalHere();
		if (flag)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhA());
		}
		int num6 = Math.Min(AmdGpuService.MaxDelta(0), ClockScanRules.SafetyCap(ActiveRecipe.HardCapKhz) / 1000);
		int driverFloorDelta = AmdGpuService.MinDelta(0);
		int num7 = Math.Max(1, engineTuning.Scan.StepKhz / 1000);
		int num8 = CoreFatalKhz() / 1000;
		int num9 = CoreAnchorKhz() / 1000;
		float? num10 = gpuTemp?.Invoke();
		bool num11 = num10.HasValue && num10.GetValueOrDefault() > 0f;
		GpuFanCurveService.FanHold activeHold = _activeHold;
		int warmUpFanPct = ((activeHold != null && activeHold.Pinned) ? activeHold.Pct : 0);
		NoiseFloor storedNoise = StoredNoise();
		bool pinnedEffective = PinnedEffective;
		int runLevel = _runLevel;
		bool hasTempSensor = num11;
		bool hasVoltLever = (object)range2 != null;
		int uvStepMv = num4;
		bool hasPowerLever = (object)range3 != null;
		int powerFloorPct = AmdRunPowerFloorPct(((object)range3 == null) ? null : new int?(AmdGpuService.MinDelta(9)), AmdResetWritesPower(AmdGpuService.IsOverdriveN, AmdGpuService.OdnPowerStockKnown));
		AmdRun.Setup s = new AmdRun.Setup(WarmUp: true, warmUpFanPct, storedNoise, pinnedEffective, runLevel, hasTempSensor, hasVoltLever, num2, uvStepMv, hasPowerLever, num5, flag, powerFloorPct, num6, num7, num8, num9, driverFloorDelta, engineTuning, (object)range2 != null && AmdGpuService.LeverIsOffset(37), AmdGpuService.IsOverdriveN, (AmdGpuService.IsOverdriveN && !AmdGpuService.LeverIsOffset(0)) ? range.Default : 0, tuple2.Item2, tuple2.Item3);
		if ((object)range3 != null && !AmdResetWritesPower(AmdGpuService.IsOverdriveN, AmdGpuService.OdnPowerStockKnown))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dha());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhB());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhb());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhC());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		string value4;
		if (!flag)
		{
			if (!s.FactoryPowerForSweep)
			{
				value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(121, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhc());
				defaultInterpolatedStringHandler5.AppendFormatted(s.StockTopClockMhz);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
				value4 = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
		}
		else
		{
			value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhD();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhd());
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfl());
		defaultInterpolatedStringHandler.AppendFormatted(num7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhE());
		defaultInterpolatedStringHandler.AppendFormatted((num8 > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhe());
		defaultInterpolatedStringHandler.AppendFormatted((num9 > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num9 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhF());
		string value5;
		if (tuple2.Item2)
		{
			if (tuple2.Item3 >= 0)
			{
				value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhf();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhG());
				defaultInterpolatedStringHandler6.AppendFormatted(tuple2.Item3);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhg());
				value5 = defaultInterpolatedStringHandler6.ToStringAndClear();
			}
		}
		else
		{
			value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhH();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value5);
		string text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text8;
		if (tuple2.Item1 >= 0)
		{
			text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhh());
			defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhI());
			text8 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text9;
		if (tuple2.Item4 >= 0)
		{
			text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(109, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhi());
			defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhJ());
			text9 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhj());
		defaultInterpolatedStringHandler.AppendFormatted(_runLevel);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhK());
		string value6 = ((!s.VoltLeverIsOffset) ? (((object)range2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhk()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kC());
		defaultInterpolatedStringHandler.AppendFormatted(value6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhL());
		LogService.Info(text7 + text8 + text9 + defaultInterpolatedStringHandler.ToStringAndClear());
		AmdGpuPort amdGpuPort = BuildAmdPort(ct, gpuTemp, gpuHotspot, gpuClock);
		TuneCtx tuneCtx = new TuneCtx
		{
			RecipeTimeoutStrikes = ActiveRecipe.TimeoutStrikes
		};
		IGpuPort port = amdGpuPort;
		RunJournal journal = Journal;
		if (journal != null && journal.Alive)
		{
			port = new JournallingPort(amdGpuPort, journal);
		}
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhl());
		_engineRun = true;
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteSetup(journal, s);
		}
		TuneOutcome outcome;
		try
		{
			outcome = TunePump.Drive(tuneCtx, AmdRun.Run(tuneCtx, s, TuneEngine.Mutation.None), new LiveCardSink(port, writesToRealSettings: true, new RunEffects(this, progress, engineTuning), engineTuning));
		}
		finally
		{
			_engineRun = false;
			JournalPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG());
		}
		outcome = WithNativeCleanupFailure(outcome, AmdIoSession.LastFailure);
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteOutcome(journal, tuneCtx, outcome);
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhM());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Finished ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Trace.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhN());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Shipped);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int) tuple3 = LeverIo.AmdWriteVerify();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhn());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhO());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dho());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((tuple3.Item2 > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		if (!outcome.Finished)
		{
			LastMeasurementFailure = (outcome.Failure.Present ? outcome.Failure : AmdIoSession.LastFailure);
			LastStopLeverKey = ((outcome.Reason == AbortReason.LeverNotSeated) ? outcome.Note : null);
			string text10 = ((outcome.Reason == AbortReason.LeverNotSeated) ? AmdLeverNotSeatedNote(outcome.Note, (!AmdGpuService.IsOverdriveN || AmdGpuService.OdnPowerStockKnown) && AmdRunResetIncludesPowerNow()) : null);
			if (text10 != null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhp() + outcome.Note + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhQ() + TuningConflictService.LogSuffix());
			}
			string lastStopNote = (outcome.Failure.Present ? MeasurementStopText(outcome.Failure) : (AmdIoSession.LastFailure.Present ? MeasurementStopText(AmdIoSession.LastFailure) : ((outcome.Human.Length > 0) ? outcome.Human : ((text10 != null) ? text10 : ((outcome.Reason != AbortReason.ThermalBrake) ? ((outcome.Reason == AbortReason.BenchTimedOut) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhq() : null) : BrakeStopNote())))));
			LastStopNote = lastStopNote;
			string value7 = ((outcome.Reason == AbortReason.Cancelled) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHz() : (outcome.Failure.Present ? MeasurementStopText(outcome.Failure) : (AmdIoSession.LastFailure.Present ? MeasurementStopText(AmdIoSession.LastFailure) : ((outcome.Human.Length <= 0) ? ((text10 != null) ? (text10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhR()) : outcome.Human))));
			progress.Report(value7);
			return null;
		}
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhr());
		AmdResultAssembler.Assembled assembled = AmdResultAssembler.Assemble(tuneCtx, new AmdResultAssembler.Inputs(_runLevel, CurrentHwSignature, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), PinnedEffective, gpuTemp?.Invoke(), gpuPowerW?.Invoke()), TuneEngine.Mutation.None);
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteResult(journal, assembled.Result);
		}
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHz());
			return null;
		}
		bool value8 = AmdMemFloorNoUv(assembled.AmdUvDeltaMv, tuneCtx);
		AmdIoSession.ThrowIfUnavailable();
		AgentSettingsProjection.Commit(_settings.Settings, assembled.Result with
		{
			AmdUvAnchorMv = _amdRunVoltAnchorMv.GetValueOrDefault(),
			AmdMemFloorBound = value8
		});
		ApplyLevel(EffectiveLevel(_settings.Settings.GpuTuneLevel, _settings.Settings.GpuTuneRecipeMaxLevel));
		_settings.Save();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(125, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhS());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.OffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhs());
		defaultInterpolatedStringHandler.AppendFormatted((assembled.AmdUvDeltaMv != 0) ? (assembled.AmdUvDeltaMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhT());
		defaultInterpolatedStringHandler.AppendFormatted((assembled.AmdCoolDeltaMhz < 0) ? (assembled.AmdCoolDeltaMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dht());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.ColdBaseline, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhU());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.StockHotScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhu());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.TunedScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhV());
		defaultInterpolatedStringHandler.AppendFormatted((assembled.ReportBaseline > 0.0) ? ((assembled.TunedScore - assembled.ReportBaseline) / assembled.ReportBaseline * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		(string Outcome, string? Note) tuple4 = JudgeOutcome(new TuneJudgeInput(IsAmd: true, assembled.OffsetKhz, assembled.UvDeltaMv, assembled.AmdUvDeltaMv, 0, assembled.AmdUvGainPct, assembled.PowerStock, assembled.PowerEff, assembled.TempStock, assembled.TempEff, assembled.PowerFloor, assembled.TempFloor, assembled.MaxCoolSaved, 0, assembled.AmdCoolDeltaMhz, _settings.Settings.GpuTuneAmdCoolPowerPct, (_settings.Settings.GpuTuneStockHotC > 0f) ? new float?(_settings.Settings.GpuTuneStockHotC) : null, (_settings.Settings.GpuTuneEffHotC > 0f) ? new float?(_settings.Settings.GpuTuneEffHotC) : null));
		string item3 = tuple4.Outcome;
		string text11 = tuple4.Note;
		string stockLimited = tuneCtx.StockLimited;
		if (stockLimited != null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhv() + stockLimited + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhW());
			text11 = ((text11 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhX() : (text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhw()));
		}
		text11 = AmdMemFloorNote(assembled.AmdUvDeltaMv, assembled.Result.AmdCoolUvMv.GetValueOrDefault(), tuneCtx, text11);
		bool empty = item3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayI();
		string clockReason = tuneCtx.AmdCombined?.Why;
		int num12;
		if (tuple2.Item1 < 0)
		{
			AmdUvPhase.Outcome? amdUv = tuneCtx.AmdUv;
			num12 = ((amdUv.HasValue && amdUv.GetValueOrDefault().Why == AmdUvPhase.Stop.OurCap) ? 1 : 0);
		}
		else
		{
			num12 = 0;
		}
		string text12 = SupportTicketDiagnostics.EmptyAmdNote(empty, clockReason, (byte)num12 != 0);
		if (text12 != null)
		{
			text11 = (string.IsNullOrEmpty(text11) ? text12 : (text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text12));
		}
		RunEndInvariantGuard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHR());
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhx() + item3 + ((text11 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())));
		return new TuneResult(assembled.OffsetKhz, assembled.ReportBaseline, assembled.TunedScore, assembled.TempStock, assembled.TempEff, assembled.PowerStock, assembled.PowerEff, item3, text11);
	}

	private void AmdMemFloorObserve(string why, LoadStats st, bool factory, double score, bool timedOut)
	{
		try
		{
			if (score <= 0.0 || timedOut)
			{
				return;
			}
			if (why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXf(), StringComparison.Ordinal))
			{
				if (factory)
				{
					_amdRunHotRefMv = st.Mv ?? st.PeakMv;
					_amdRunHotRefMemMhzMin = st.MemMhzMin;
				}
				return;
			}
			bool flag = why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhY(), StringComparison.Ordinal);
			if (!flag && !why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhy(), StringComparison.Ordinal))
			{
				return;
			}
			if (flag)
			{
				_amdRunUvGateMemMhzMin = st.MemMhzMin;
			}
			float? memMhzMin = st.MemMhzMin;
			if (!memMhzMin.HasValue)
			{
				return;
			}
			float valueOrDefault = memMhzMin.GetValueOrDefault();
			(int, int, int)? tuple = AmdGpuService.OdnMemTop();
			if (tuple.HasValue)
			{
				(int, int, int) valueOrDefault2 = tuple.GetValueOrDefault();
				_amdRunUvBenches++;
				if (!AmdMemFloor.MemAtTop(valueOrDefault, valueOrDefault2.Item2, valueOrDefault2.Item3))
				{
					_amdRunUvMemOffTop++;
				}
			}
		}
		catch
		{
		}
	}

	private bool AmdMemFloorNoUv(int shippedUvDeltaMv, TuneCtx ctx)
	{
		try
		{
			(int, int, int)? tuple = AmdGpuService.OdnMemTop();
			if (tuple.HasValue)
			{
				(int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				return AmdMemFloor.NoUvBecauseOfFloor(AmdMemFloor.Classify(_amdRunHotRefMv, _amdRunHotRefMemMhzMin, valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3), curveMeasuredMv: ctx.AmdUv?.Curve?.Select((AmdUvPhase.Point p) => p.MeasuredMv) ?? Enumerable.Empty<float?>(), shippedUvDeltaMv: shippedUvDeltaMv, stop: ctx.AmdUv?.Why, uvWhy: ctx.Amd?.UvWhy, memTopMv: valueOrDefault.Item1);
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private string? AmdMemFloorNote(int shippedUvDeltaMv, int coolUvDeltaMv, TuneCtx ctx, string? note)
	{
		try
		{
			(int, int, int)? tuple = AmdGpuService.OdnMemTop();
			if (tuple.HasValue)
			{
				(int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				AmdMemFloor.Verdict verdict = AmdMemFloor.Classify(_amdRunHotRefMv, _amdRunHotRefMemMhzMin, valueOrDefault.Item1, valueOrDefault.Item2, valueOrDefault.Item3);
				string text = ctx.Amd?.UvWhy ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
				AmdUvPhase.Stop? stop = ctx.AmdUv?.Why;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(159, 10);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhZ());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhz());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIA());
				float? amdRunHotRefMv = _amdRunHotRefMv;
				string value;
				if (amdRunHotRefMv.HasValue)
				{
					float valueOrDefault2 = amdRunHotRefMv.GetValueOrDefault();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
					value = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				else
				{
					value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIa();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIB());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				amdRunHotRefMv = _amdRunHotRefMemMhzMin;
				string value2;
				if (amdRunHotRefMv.HasValue)
				{
					float valueOrDefault3 = amdRunHotRefMv.GetValueOrDefault();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(5, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIC());
					defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					value2 = defaultInterpolatedStringHandler3.ToStringAndClear();
				}
				else
				{
					value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIb();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIc());
				defaultInterpolatedStringHandler.AppendFormatted(verdict);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhs());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendFormatted((!stop.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : string.Concat(str1: AmdUvPhase.Wire(stop.GetValueOrDefault()), str0: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dID());
				defaultInterpolatedStringHandler.AppendFormatted(_amdRunUvMemOffTop);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(_amdRunUvBenches);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				List<string> list = new List<string>();
				if (AmdMemFloorNoUv(shippedUvDeltaMv, ctx))
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dId());
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(166, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIE());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIe());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIF());
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else if (verdict == AmdMemFloor.Verdict.FloorBound && shippedUvDeltaMv == 0)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIf() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIG());
				}
				AmdGpuService.Range range = AmdGpuService.RangeOf(37);
				bool flag = (object)range != null && !AmdGpuService.RangeIsOffset(range);
				int? num = ((shippedUvDeltaMv < 0 && flag) ? new int?(AmdGpuService.VoltRawFromDelta(range, shippedUvDeltaMv, _amdRunVoltAnchorMv.GetValueOrDefault())) : null);
				BenchObserved? benchObserved = ctx.Amd?.UvSoak;
				float? num2;
				if (benchObserved.HasValue)
				{
					BenchObserved valueOrDefault4 = benchObserved.GetValueOrDefault();
					num2 = valueOrDefault4.Mv ?? valueOrDefault4.PeakMv;
				}
				else
				{
					num2 = null;
				}
				float? soakMv = num2;
				AmdMemFloor.Depth depth = AmdMemFloor.JudgeShippedDepth(num, valueOrDefault.Item1, soakMv, _amdRunUvGateMemMhzMin, valueOrDefault.Item2, valueOrDefault.Item3);
				amdRunHotRefMv = _amdRunUvGateMemMhzMin;
				bool? flag2;
				if (amdRunHotRefMv.HasValue)
				{
					float valueOrDefault5 = amdRunHotRefMv.GetValueOrDefault();
					flag2 = AmdMemFloor.MemAtTop(valueOrDefault5, valueOrDefault.Item2, valueOrDefault.Item3);
				}
				else
				{
					flag2 = null;
				}
				bool? flag3 = flag2;
				string text2;
				if (flag3.HasValue)
				{
					if (flag3.GetValueOrDefault())
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIg();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIH());
						defaultInterpolatedStringHandler.AppendFormatted(_amdRunUvGateMemMhzMin, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
						text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIh();
				}
				string text3 = text2;
				string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dII();
				string text5;
				if (soakMv.HasValue)
				{
					float valueOrDefault6 = soakMv.GetValueOrDefault();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
					text5 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIi();
				}
				string value3 = text4 + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW() + text3;
				switch (depth)
				{
				case AmdMemFloor.Depth.Overstated:
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(187, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIJ());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIj());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIK());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIk());
					defaultInterpolatedStringHandler.AppendFormatted(value3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIL());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIl());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIM());
					string item;
					if (flag3 != false)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(195, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIm());
						defaultInterpolatedStringHandler.AppendFormatted(num);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIN());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIn());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIO());
						item = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(206, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIm());
						defaultInterpolatedStringHandler.AppendFormatted(num);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIN());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIo());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIO());
						item = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					list.Add(item);
					break;
				}
				case AmdMemFloor.Depth.Contradicted:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(128, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIP());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIp());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIQ());
					defaultInterpolatedStringHandler.AppendFormatted(value3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIq());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				case AmdMemFloor.Depth.MeasuredAtFloor:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(151, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIJ());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIR());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIr());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIS());
					defaultInterpolatedStringHandler.AppendFormatted(value3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIs());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					break;
				case AmdMemFloor.Depth.Unknown:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIJ());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIR());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIT());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIt());
					break;
				}
				if (coolUvDeltaMv < 0 && flag)
				{
					int value4 = AmdGpuService.VoltRawFromDelta(range, coolUvDeltaMv, _amdRunVoltAnchorMv.GetValueOrDefault());
					if (AmdMemFloor.BelowFloor(value4, valueOrDefault.Item1))
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIU());
						defaultInterpolatedStringHandler.AppendFormatted(value4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIR());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIu());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
				if (list.Count == 0)
				{
					return note;
				}
				string text6 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list);
				return (note == null) ? text6 : (note + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + text6);
			}
			return note;
		}
		catch
		{
			return note;
		}
	}

	internal void RecordAmdCrash(string phase, int uvMv, int fmaxDeltaMhz, string how, int anchorMv = 0)
	{
		AgentSettings settings = _settings.Settings;
		string fieldSig = ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd())) ? ((!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV())) ? settings.GpuTuneAmdMaxCoolDiedSig : settings.GpuTuneAmdPinDiedSig) : settings.GpuTuneAmdUvDiedSig);
		string sig = MemoryKeyNow(fieldSig);
		bool sigKnown = GpuIdentity.Known(sig);
		if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd()))
		{
			if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV()))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				if (!(phase == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe()))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dic());
					defaultInterpolatedStringHandler.AppendFormatted(phase);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
					defaultInterpolatedStringHandler.AppendFormatted(how);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diD());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					return;
				}
				int num = Math.Min(0, uvMv);
				bool flag = Same(settings.GpuTuneAmdMaxCoolDiedSig);
				settings.GpuTuneAmdMaxCoolDiedUvMv = (flag ? Math.Max(settings.GpuTuneAmdMaxCoolDiedUvMv, num) : num);
				settings.GpuTuneAmdMaxCoolDiedSig = sig;
				if (settings.GpuTuneAmdMaxCoolDiedUvMv >= 0)
				{
					Volatile.Write(ref _runRetryBlocked, value: true);
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diA());
				defaultInterpolatedStringHandler.AppendFormatted(fmaxDeltaMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dia());
				defaultInterpolatedStringHandler.AppendFormatted(uvMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diB());
				defaultInterpolatedStringHandler.AppendFormatted(how);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIX());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + ((settings.GpuTuneAmdMaxCoolDiedUvMv < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dib()));
			}
			else
			{
				if (uvMv >= 0)
				{
					return;
				}
				int num2 = anchorMv + uvMv;
				int prevMv = (Same(settings.GpuTuneAmdPinDiedSig) ? settings.GpuTuneAmdPinDiedAbsMv : 0);
				settings.GpuTuneAmdPinDiedAbsMv = BoundaryMemory.MergeUvDeath(prevMv, num2);
				settings.GpuTuneAmdPinDiedSig = sig;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(193, 5);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIy());
				defaultInterpolatedStringHandler2.AppendFormatted(uvMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIW());
				defaultInterpolatedStringHandler2.AppendFormatted(anchorMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuD());
				defaultInterpolatedStringHandler2.AppendFormatted(num2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIw());
				defaultInterpolatedStringHandler2.AppendFormatted(how);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIX());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIZ());
				defaultInterpolatedStringHandler2.AppendFormatted(settings.GpuTuneAmdPinDiedAbsMv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIz());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		else
		{
			if (uvMv >= 0)
			{
				return;
			}
			int num3 = anchorMv + uvMv;
			int prevMv2 = (Same(settings.GpuTuneAmdUvDiedSig) ? settings.GpuTuneAmdUvDiedAbsMv : 0);
			settings.GpuTuneAmdUvDiedAbsMv = BoundaryMemory.MergeUvDeath(prevMv2, num3);
			settings.GpuTuneAmdUvDiedSig = sig;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(203, 5);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIv());
			defaultInterpolatedStringHandler3.AppendFormatted(uvMv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIW());
			defaultInterpolatedStringHandler3.AppendFormatted(anchorMv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuD());
			defaultInterpolatedStringHandler3.AppendFormatted(num3);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIw());
			defaultInterpolatedStringHandler3.AppendFormatted(how);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIX());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIx());
			defaultInterpolatedStringHandler3.AppendFormatted(settings.GpuTuneAmdUvDiedAbsMv);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIY());
			LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
		}
		Volatile.Write(ref _runRemembered, value: true);
		_settings.Save(durable: true);
		bool Same(string text)
		{
			if (text.Length > 0)
			{
				return GpuIdentity.MemoryApplies(text, sig, sigKnown);
			}
			return false;
		}
	}

	internal (int UvDiedAbsMv, bool MaxCoolDied, int MaxCoolDiedUvMv, int PinDiedAbsMv) AmdCrashMemory()
	{
		return AmdCrashMemoryOf(_settings.Settings, CurrentHwSignature, CurrentIdentityKnown);
	}

	internal static (int UvDiedAbsMv, bool MaxCoolDied, int MaxCoolDiedUvMv, int PinDiedAbsMv) AmdCrashMemoryOf(AgentSettings s, string currentSig, bool currentKnown)
	{
		int item = (Mine(s.GpuTuneAmdUvDiedSig) ? s.GpuTuneAmdUvDiedAbsMv : 0);
		bool flag = Mine(s.GpuTuneAmdMaxCoolDiedSig);
		return new ValueTuple<int, bool, int, int>(item4: Mine(s.GpuTuneAmdPinDiedSig) ? s.GpuTuneAmdPinDiedAbsMv : 0, item1: item, item2: flag, item3: flag ? s.GpuTuneAmdMaxCoolDiedUvMv : 0);
		bool Mine(string fieldSig)
		{
			if (fieldSig.Length > 0)
			{
				return GpuIdentity.MemoryApplies(fieldSig, currentSig, currentKnown);
			}
			return false;
		}
	}

	private void MarkUvAttempt(int mv, bool powerPin)
	{
		int num = Math.Min(0, mv);
		int num2 = ((num < 0) ? AmdRunVoltAnchor() : 0);
		bool flag = num < 0 && powerPin;
		AgentSettings settings = _settings.Settings;
		if (settings.GpuTuneAmdUvAttemptMv != num || settings.GpuTuneAmdUvAttemptAnchorMv != num2 || settings.GpuTuneAmdUvAttemptPin != flag)
		{
			settings.GpuTuneAmdUvAttemptMv = num;
			settings.GpuTuneAmdUvAttemptAnchorMv = num2;
			settings.GpuTuneAmdUvAttemptPin = flag;
			_settings.Save(durable: true);
		}
	}

	private bool AmdUvStepAllowedNow(int mv, bool powerPin)
	{
		(int, bool, int, int) tuple = AmdCrashMemory();
		int num = UvDeathFor(powerPin, tuple.Item1, tuple.Item4, _amdRunUvStepMv);
		if (num >= 0)
		{
			return true;
		}
		int num2 = AmdRunVoltAnchor();
		if (BoundaryMemory.UvStepAllowed(num2, mv, num))
		{
			return true;
		}
		string message;
		if (!powerPin)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(207, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIv());
			defaultInterpolatedStringHandler.AppendFormatted(mv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIW());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuD());
			defaultInterpolatedStringHandler.AppendFormatted(num2 + mv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.did());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diE());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.die());
			message = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(198, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIy());
			defaultInterpolatedStringHandler2.AppendFormatted(mv);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIW());
			defaultInterpolatedStringHandler2.AppendFormatted(num2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuD());
			defaultInterpolatedStringHandler2.AppendFormatted(num2 + mv);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diF());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diE());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dif());
			message = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		LogService.Info(message);
		return false;
	}

	internal static int UvDeathFor(bool powerPin, int uvDiedAbsMv, int pinDiedAbsMv, int sweepStepMv = 0)
	{
		if (powerPin)
		{
			return BoundaryMemory.MergeUvDeath((uvDiedAbsMv < 0 && sweepStepMv > 0) ? Math.Min(-1, uvDiedAbsMv + sweepStepMv - 1) : uvDiedAbsMv, pinDiedAbsMv);
		}
		return uvDiedAbsMv;
	}

	internal static bool StoredUvAllowed(int anchorMv, int mv, bool powerPin, int uvDiedAbsMv, int pinDiedAbsMv, int sweepStepMv = 0)
	{
		if (mv < 0)
		{
			return BoundaryMemory.UvStepAllowed(anchorMv, mv, UvDeathFor(powerPin, uvDiedAbsMv, pinDiedAbsMv, sweepStepMv));
		}
		return true;
	}

	internal static bool StoredUvAllowed(AgentSettings s, int mv, bool powerPin)
	{
		var (uvDiedAbsMv, _, _, pinDiedAbsMv) = AmdCrashMemoryOf(s, CurrentHwSignature, CurrentIdentityKnown);
		return StoredUvAllowed(AmdGpuService.StoredVoltAnchorMv(s.GpuTuneAmdUvAnchorMv, AmdGpuService.IsOverdriveN), mv, powerPin, uvDiedAbsMv, pinDiedAbsMv, s.GpuTuneAmdUvStepMv);
	}

	internal static (bool Died, int DiedUvMv) AmdMaxCoolMemoryOf(AgentSettings s)
	{
		return AmdMaxCoolMemoryOf(s, CurrentHwSignature, CurrentIdentityKnown);
	}

	internal static (bool Died, int DiedUvMv) AmdMaxCoolMemoryOf(AgentSettings s, string currentSig, bool currentKnown)
	{
		(int, bool, int, int) tuple = AmdCrashMemoryOf(s, currentSig, currentKnown);
		return (Died: tuple.Item2, DiedUvMv: tuple.Item3);
	}

	internal static bool AmdMaxCoolRetired(AgentSettings s)
	{
		return AmdMaxCoolRetired(s, CurrentHwSignature, CurrentIdentityKnown);
	}

	internal static bool AmdMaxCoolRetired(AgentSettings s, string currentSig, bool currentKnown)
	{
		(bool, int) tuple = AmdMaxCoolMemoryOf(s, currentSig, currentKnown);
		if (tuple.Item1)
		{
			return tuple.Item2 >= 0;
		}
		return false;
	}

	internal static bool AmdMaxCoolBlocked(bool memDied, int memDiedUvMv, bool storedFactoryVolt, bool storedUvFatal = false)
	{
		if (!memDied || (memDiedUvMv < 0 && storedFactoryVolt))
		{
			return !storedFactoryVolt && storedUvFatal;
		}
		return true;
	}

	internal static bool AmdMaxCoolBlocked(AgentSettings s)
	{
		(bool, int) tuple = AmdMaxCoolMemoryOf(s);
		return AmdMaxCoolBlocked(tuple.Item1, tuple.Item2, s.GpuTuneAmdMaxCoolFactoryVolt, s.GpuTuneAmdUvDeltaMv < 0 && !StoredUvAllowed(s, s.GpuTuneAmdUvDeltaMv, powerPin: false));
	}

	private void NoteAmdRunUvStep(int stepMv)
	{
		_amdRunUvStepMv = stepMv;
		_settings.Settings.GpuTuneAmdUvStepMv = stepMv;
	}

	internal int AmdRunAnchorForMemory()
	{
		return _amdRunVoltAnchorMv.GetValueOrDefault();
	}

	internal static AmdStepDeath JudgeAmdStepDeath(bool died, int coreAttemptKhz, int uvAttemptMv, bool maxCoolArmed, bool powerPinArmed)
	{
		if (died && coreAttemptKhz <= 0)
		{
			if (coreAttemptKhz >= 0)
			{
				if (uvAttemptMv >= 0)
				{
					return default(AmdStepDeath);
				}
				if (!powerPinArmed)
				{
					return new AmdStepDeath(uvAttemptMv, MaxCoolDied: false, 0);
				}
				return new AmdStepDeath(0, MaxCoolDied: false, 0, uvAttemptMv);
			}
			if (!maxCoolArmed)
			{
				return default(AmdStepDeath);
			}
			return new AmdStepDeath(0, MaxCoolDied: true, Math.Min(0, uvAttemptMv));
		}
		return default(AmdStepDeath);
	}

	internal static bool IsMaxCoolLabel(string why)
	{
		if (!why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diG(), StringComparison.Ordinal))
		{
			return why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dig(), StringComparison.Ordinal);
		}
		return true;
	}

	internal static string MaxCoolCardReason(bool memDied, int memDiedUvMv, string lastRunTag, bool storedBlocked = false)
	{
		if (memDied && memDiedUvMv >= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSB();
		}
		if (lastRunTag == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CRS() || ((lastRunTag == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oF()) ? true : false))
		{
			return memDied ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSC();
		}
		if (storedBlocked)
		{
			return memDied ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cSc();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private void MarkMaxCoolAttempt(bool armed)
	{
		if (_settings.Settings.GpuTuneAmdMaxCoolAttempt != armed)
		{
			_settings.Settings.GpuTuneAmdMaxCoolAttempt = armed;
			_settings.Save(durable: true);
		}
	}

	private void ResetRunCrashTally()
	{
		Volatile.Write(ref _runHangs, 0);
		Volatile.Write(ref _runRemembered, value: false);
		Volatile.Write(ref _runRetryBlocked, value: false);
	}

	internal static bool CountsAsHang(double score, string hash, bool cancelled)
	{
		if (!cancelled)
		{
			return ClockScanRules.WasHang(score, hash == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx());
		}
		return false;
	}

	internal static bool CountsAsHang(BenchRunResult result, bool cancelled)
	{
		if (!result.Failure.Present)
		{
			return CountsAsHang(result.Score, result.Hash, cancelled);
		}
		return false;
	}

	internal static bool CountsAsMemHang(VramRunResult result, bool cancelled)
	{
		if (!result.Failure.Present && !result.Ok)
		{
			return !cancelled;
		}
		return false;
	}

	private void TallyMemBench(VramRunResult result, bool cancelled)
	{
		if (CountsAsMemHang(result, cancelled))
		{
			Interlocked.Increment(ref _runHangs);
		}
	}

	private void TallyBench(BenchRunResult result, bool cancelled)
	{
		if (CountsAsHang(result, cancelled))
		{
			Interlocked.Increment(ref _runHangs);
		}
	}

	private void TallyBench(double score, string hash, bool cancelled)
	{
		if (CountsAsHang(score, hash, cancelled))
		{
			Interlocked.Increment(ref _runHangs);
		}
	}

	private void TallyMemBench(bool ok, bool cancelled)
	{
		if (!ok && !cancelled)
		{
			Interlocked.Increment(ref _runHangs);
		}
	}

	internal static string SerializeNotice(CrashNotice n)
	{
		return JsonSerializer.Serialize(n, NoticeJson);
	}

	internal static CrashNotice? ParseNotice(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return null;
		}
		try
		{
			CrashNotice crashNotice = JsonSerializer.Deserialize<CrashNotice>(json, NoticeJson);
			bool flag;
			if ((object)crashNotice != null)
			{
				string scan = crashNotice.Scan;
				if (scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csE() || scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa() || scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
				{
					flag = true;
					goto IL_004e;
				}
			}
			flag = false;
			goto IL_004e;
			IL_004e:
			return flag ? crashNotice : null;
		}
		catch
		{
			return null;
		}
	}

	private void WriteRunCrashNotice(string scan, bool finished)
	{
		int num = Volatile.Read(ref _runHangs);
		if (num > 0)
		{
			CrashNotice crashNotice = new CrashNotice(scan, System: false, num, Volatile.Read(ref _runRemembered), finished, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), !Volatile.Read(ref _runRetryBlocked), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			_settings.Settings.GpuTuneCrashNotice = SerializeNotice(crashNotice);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diH());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dih());
			defaultInterpolatedStringHandler.AppendFormatted(scan);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diI());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice.Remembered ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dii());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diJ());
			defaultInterpolatedStringHandler.AppendFormatted(finished ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dij());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private void WriteSystemCrashNotice(string scan, bool remembered)
	{
		CrashNotice n = new CrashNotice(scan, System: true, 1, remembered, Finished: false, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), !Volatile.Read(ref _runRetryBlocked), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		_settings.Settings.GpuTuneCrashNotice = SerializeNotice(n);
		_settings.Save(durable: true);
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diK() + scan + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diI() + (remembered ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dik()));
	}

	internal static (string Title, string Message) CrashNoticeText(CrashNotice n)
	{
		if (n.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO())
		{
			return GameCrashNoticeText(n);
		}
		string text = ((n.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dil());
		if (n.System)
		{
			return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dim(), Message: n.Remembered ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.din() + (n.Retry ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diO())) : (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diN()));
		}
		if (!n.Remembered)
		{
			return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dio(), Message: n.Finished ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diP() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diQ()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diP() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dip()));
		}
		string item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dio();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diP());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diq());
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diR());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ());
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text3 = ((!n.Finished) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dis() : (n.Retry ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dir()));
		return (Title: item, Message: text2 + text3);
	}

	internal static bool CrashNoticeOffersRescan(CrashNotice n, string cardKeyNow, bool identityKnown)
	{
		if (!(n.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()))
		{
			if (!n.System && n.Finished)
			{
				if (n.Remembered)
				{
					return n.Retry;
				}
				return false;
			}
			return true;
		}
		if (n.FromLevel > 0 && n.ToLevel == 0 && n.Trigger != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb())
		{
			return cardKeyNow.Length > 0 || identityKnown;
		}
		return false;
	}

	internal CrashNotice? PendingCrashNotice()
	{
		return ParseNotice(_settings.Settings.GpuTuneCrashNotice);
	}

	internal void ClearCrashNotice()
	{
		if (_settings.Settings.GpuTuneCrashNotice.Length != 0)
		{
			_settings.Settings.GpuTuneCrashNotice = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_settings.Save();
		}
	}

	public GpuTuneService(AgentSettingsService settings, GameTrackerService gameTracker)
	{
		_settings = settings;
		_gameTracker = gameTracker;
		SweepCrashedCalibration();
	}

	private async Task<GpuFanCurveService.FanHold?> TakeFanAsync()
	{
		if (FanCurve == null)
		{
			FanCondition = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdV();
			return null;
		}
		try
		{
			GpuFanCurveService.FanHold fanHold = await FanCurve.HoldForMeasurementAsync().ConfigureAwait(continueOnCapturedContext: false);
			FanCondition = fanHold.Describe();
			_activeHold = fanHold;
			_pinBroken = false;
			return fanHold;
		}
		catch (Exception ex)
		{
			if (_activeHold == null)
			{
				FanCurve.AbortMeasurementOwnership();
			}
			FanCondition = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdv() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			return null;
		}
	}

	internal static bool FanCurveStillOurs(string? snapshot, int wantPct)
	{
		if (snapshot != null && snapshot.Length > 0 && wantPct > 0)
		{
			int num = 0;
			string[] array = snapshot.Split(';', StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				int num2 = text.IndexOf(':');
				if (num2 <= 0 || !int.TryParse(text.Substring(0, num2), out var result))
				{
					continue;
				}
				string text2 = text;
				int num3 = num2 + 1;
				if (int.TryParse(text2.Substring(num3, text2.Length - num3), out var result2) && result >= 20 && result <= 28 && (result - 20) % 2 == 0)
				{
					if (result2 != wantPct)
					{
						return false;
					}
					num++;
				}
			}
			return num == 5;
		}
		return false;
	}

	private void CheckPinHeld(LoadStats st)
	{
		GpuFanCurveService.FanHold activeHold = _activeHold;
		if (activeHold == null || !activeHold.Pinned || _pinBroken)
		{
			return;
		}
		float? fanPct = st.FanPct;
		if (!fanPct.HasValue)
		{
			return;
		}
		float valueOrDefault = fanPct.GetValueOrDefault();
		if (Math.Abs(valueOrDefault - (float)activeHold.Pct) <= 4f)
		{
			_pinMiss = 0;
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (++_pinMiss < 2)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dit());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diU());
			defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diu());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diV());
			return;
		}
		string text = LeverIo.AmdSnapshotFan();
		if (FanCurveStillOurs(text, activeHold.Pct))
		{
			_pinMiss = 0;
			if (Interlocked.Exchange(ref _pinSensorWarned, 1) == 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.div());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diU());
				defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diW());
				string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diw();
				AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
				string text4;
				if ((object)sensors == null)
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
					defaultInterpolatedStringHandler.AppendFormatted(sensors.FanRpm, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diX());
					text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				LogService.Warn(text2 + text3 + text + text4);
			}
			return;
		}
		_pinBroken = true;
		activeHold.StopKeepAlive();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dix());
		defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diY());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
		FanCondition = defaultInterpolatedStringHandler.ToStringAndClear();
		string text5 = LeverIo.AmdSnapshotFan();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diy());
		defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diZ());
		defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.diz());
		string text6 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJA();
		string text8 = ((text5.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJa() + text5) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		AmdGpuService.Sensors sensors2 = AmdGpuService.ReadSensors();
		string text9;
		if ((object)sensors2 == null)
		{
			text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(sensors2.FanRpm, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJB());
			defaultInterpolatedStringHandler.AppendFormatted(sensors2.FanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			text9 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Warn(text6 + text7 + text8 + text9);
	}

	private async Task ReleaseFanAsync(GpuFanCurveService.FanHold? hold)
	{
		if (hold == _activeHold)
		{
			_activeHold = null;
		}
		if (hold == null)
		{
			return;
		}
		try
		{
			await hold.ReleaseAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (AmdIoUnavailableException)
		{
			throw;
		}
		catch (OperationCanceledException) when (IsAmd)
		{
			throw;
		}
		catch
		{
		}
	}

	private static string? ThermalBrakeReason(Func<float?>? edge, Func<float?>? hotspot)
	{
		string text = ThermalRules.BrakeReason(edge?.Invoke(), null, EngineTuning.Builtin.Therm);
		if (text != null)
		{
			return text;
		}
		return ThermalRules.BrakeReason(null, hotspot?.Invoke(), EngineTuning.Builtin.Therm);
	}

	private string? BrakeReason(Func<float?>? edge, Func<float?>? hotspot)
	{
		LiveStamp lastLive = _lastLive;
		if ((object)lastLive != null && Environment.TickCount64 - lastLive.AtMs <= 3000)
		{
			float? num = _lastBenchStats?.MaxEdgeC;
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault >= (float)ThermalBrakeEdgeC)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJb());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			num = _lastBenchStats?.MaxHotC;
			if (num.HasValue)
			{
				float valueOrDefault2 = num.GetValueOrDefault();
				if (valueOrDefault2 >= (float)ThermalBrakeHotspotC)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				}
			}
			num = lastLive.G.EdgeC;
			if (num.HasValue)
			{
				float valueOrDefault3 = num.GetValueOrDefault();
				if (valueOrDefault3 >= (float)ThermalBrakeEdgeC)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJb());
					defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler3.ToStringAndClear();
				}
			}
			num = lastLive.G.HotspotC;
			if (num.HasValue)
			{
				float valueOrDefault4 = num.GetValueOrDefault();
				if (valueOrDefault4 >= (float)ThermalBrakeHotspotC)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(10, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
					defaultInterpolatedStringHandler4.AppendFormatted(valueOrDefault4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
					return defaultInterpolatedStringHandler4.ToStringAndClear();
				}
			}
			if (lastLive.G.EdgeC.HasValue)
			{
				return null;
			}
		}
		return ThermalBrakeReason(edge, hotspot);
	}

	internal void RecordMemStop(string? reason, int lastCleanKhz)
	{
		LastMemStopReason = reason;
		LastMemStopLastCleanKhz = lastCleanKhz;
	}

	private void LogConditions(string tag)
	{
		GpuLive gpuLive = ReadLive();
		string value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!IsAmd)
		{
			try
			{
				var (flag, value2, value3) = _helper.GpuThrottleGetAsync().GetAwaiter().GetResult();
				if (flag)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJC());
					defaultInterpolatedStringHandler.AppendFormatted(value2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(value3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					value = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			catch
			{
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 10);
		defaultInterpolatedStringHandler.AppendFormatted(tag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJc());
		defaultInterpolatedStringHandler.AppendFormatted(FanCondition);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJD());
		defaultInterpolatedStringHandler.AppendFormatted(F(gpuLive.EdgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJd());
		defaultInterpolatedStringHandler.AppendFormatted(F(gpuLive.HotspotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJE());
		defaultInterpolatedStringHandler.AppendFormatted(F(gpuLive.PowerW, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJe());
		defaultInterpolatedStringHandler.AppendFormatted(F(gpuLive.ClockMhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJF());
		defaultInterpolatedStringHandler.AppendFormatted(F(gpuLive.MemC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJf());
		defaultInterpolatedStringHandler.AppendFormatted(CurrentHwSignature);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJG());
		defaultInterpolatedStringHandler.AppendFormatted(SampleHz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJg());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!IsAmd)
		{
			return;
		}
		foreach (string item in AmdGpuService.DescribeLevers())
		{
			LogService.Info(tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + item.TrimEnd());
		}
		static string F(float? v, string u, string fmt = "0")
		{
			if (!v.HasValue)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
			}
			return v.GetValueOrDefault().ToString(fmt) + u;
		}
	}

	private static bool WaitForCooldown(IProgress<string> progress, Func<float?>? edge, Func<float?>? hotspot, CancellationToken ct)
	{
		string text = ThermalBrakeReason(edge, hotspot);
		if (text == null)
		{
			return true;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJH() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJh());
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJI());
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < TimeSpan.FromSeconds(90.0) && !ct.IsCancellationRequested)
		{
			Thread.Sleep(3000);
			if (ThermalBrakeReason(edge, hotspot) == null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJi());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
		}
		return ThermalBrakeReason(edge, hotspot) == null;
	}

	public static void MarkProfileLive(AgentSettingsService settings, string profile, string detail)
	{
		AgentSettings settings2 = settings.Settings;
		if (!(settings2.GpuTuneLiveProfile == profile) || !(settings2.GpuTuneLiveDetail == detail))
		{
			settings2.GpuTuneLiveProfile = profile;
			settings2.GpuTuneLiveDetail = detail;
			settings.Save();
		}
	}

	public static void MarkProfileCleared(AgentSettingsService settings)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneLiveProfile.Length != 0 || settings2.GpuTuneLiveDetail.Length != 0)
		{
			settings2.GpuTuneLiveProfile = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings2.GpuTuneLiveDetail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.Save();
		}
	}

	public static void JudgeStartupCrashStrike(AgentSettingsService settings)
	{
		if (Interlocked.Exchange(ref _startupStrikeJudged, 1) == 0)
		{
			ResolveHeldLevelStep(settings);
			DateTime utcNow = DateTime.UtcNow;
			GpuLiveJournal.Timeline timeline = LoadJournalForJudge(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJJ());
			StartupEvidence startupEvidence = ReadStartupEvidence(settings.Settings, timeline, utcNow);
			TdrWatchService.LogRecent(settings, TimeSpan.FromHours(24.0));
			PreviousDeath death = new PreviousDeath(RunMarkerService.Previous, RunMarkerService.PreviousMachineDeath, RunMarkerService.PreviousBugcheck, RunMarkerService.PreviousSuspectedDriver);
			string previousDetail = RunMarkerService.PreviousDetail;
			StartupEvidence ev = startupEvidence;
			GpuLiveJournal.Timeline tl = timeline;
			DateTime? nowUtc = utcNow;
			DateTime? previousLastSeenUtc = RunMarkerService.PreviousLastSeenUtc;
			SettingsRead settingsRead = (settings.WritesHeldByLock ? SettingsRead.Locked : (settings.StartedFromDefaults ? SettingsRead.Defaults : SettingsRead.Ok));
			NoteCrashIfProfileWasLive(settings, death, previousDetail, null, null, ev, tl, nowUtc, previousLastSeenUtc, settingsRead);
			GpuLiveJournal.NoteBoot();
		}
	}

	internal static GpuLiveJournal.Timeline LoadJournalForJudge(string who)
	{
		GpuLiveJournal.Timeline timeline = GpuLiveJournal.Load();
		if (!timeline.IsUnreadable)
		{
			return timeline;
		}
		if (SayOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJj() + who))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(101, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJK());
			defaultInterpolatedStringHandler.AppendFormatted(who);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(timeline.Error);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJk());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJL());
		}
		return GpuLiveJournal.Timeline.Empty;
	}

	internal static StartupEvidence ReadStartupEvidence(AgentSettings s, GpuLiveJournal.Timeline tl, DateTime nowUtc)
	{
		DateTime dateTime = EffectiveHandledUtc(s, nowUtc);
		DateTime dateTime2 = ((dateTime > nowUtc.AddHours(-24.0)) ? dateTime : nowUtc.AddHours(-24.0)).AddMinutes(-2.0);
		if (!tl.AnyLiveIn(dateTime2, nowUtc) && tl.OwnRunOpenAtEnd != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW())
		{
			return new StartupEvidence(null, Array.Empty<TdrWatchService.AppReset>(), dateTime2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJl());
		}
		return new StartupEvidence(TdrWatchService.ReadEvidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, dateTime2, nowUtc), TdrWatchService.ReadAppResets(dateTime2), dateTime2, null);
	}

	internal static bool OwnRunOwnsDeath(string? runKind)
	{
		if (runKind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt() || runKind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa() || runKind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW())
		{
			return true;
		}
		return false;
	}

	internal static StrikeVerdict JudgeCrashStrike(string liveAtStart, PreviousDeath death, bool resetEvidence = false, bool diedInOwnRun = false)
	{
		bool flag = death.Outcome == RunMarkerService.PreviousOutcome.Died;
		if (flag && diedInOwnRun)
		{
			return StrikeVerdict.OwnRun;
		}
		if (liveAtStart.Length > 0 && flag && death.Machine != RunMarkerService.MachineDeath.None)
		{
			return StrikeVerdict.Strike;
		}
		if (resetEvidence)
		{
			return StrikeVerdict.DriverReset;
		}
		if (liveAtStart.Length == 0)
		{
			return StrikeVerdict.NothingLive;
		}
		if (!flag)
		{
			return StrikeVerdict.NotACrash;
		}
		return StrikeVerdict.AppOnly;
	}

	internal static StrikeVerdict NoteCrashIfProfileWasLive(AgentSettingsService settings, PreviousDeath death, string? detail, bool? isAmd = null, bool? overdriveN = null, StartupEvidence? ev = null, GpuLiveJournal.Timeline? tl = null, DateTime? nowUtc = null, DateTime? deadLastSeenUtc = null, SettingsRead settingsRead = SettingsRead.Ok)
	{
		AgentSettings settings2 = settings.Settings;
		DateTime dateTime = nowUtc ?? DateTime.UtcNow;
		if (tl == null)
		{
			tl = GpuLiveJournal.Timeline.Empty;
		}
		string gpuTuneLiveProfile = settings2.GpuTuneLiveProfile;
		GpuLiveJournal.LiveState? lastStateOfDeadProcess = tl.LastStateOfDeadProcess;
		string text;
		if (lastStateOfDeadProcess.HasValue)
		{
			GpuLiveJournal.LiveState valueOrDefault = lastStateOfDeadProcess.GetValueOrDefault();
			text = ProfileFromHalves(valueOrDefault.Tune, valueOrDefault.VramKhz);
		}
		else
		{
			text = gpuTuneLiveProfile;
		}
		string text2 = text;
		if (lastStateOfDeadProcess.HasValue)
		{
			GpuLiveJournal.LiveState valueOrDefault2 = lastStateOfDeadProcess.GetValueOrDefault();
			if (text2 != gpuTuneLiveProfile)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(119, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJM());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adC());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJm());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneLiveProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJN());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		string text3 = (tl.HasDeadProcessLines ? tl.OwnRunOpenAtEnd : (((!settings2.GpuTuneInProgress && !settings2.GpuTuneInProgressMem) || settings2.GpuTuneSweepDeferred) ? null : (settings2.GpuTuneInProgressMem ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt())));
		DateTime dateTime2 = EffectiveHandledUtc(settings2, dateTime);
		TdrWatchService.EvidenceRead evidenceRead = ev?.Read;
		LoggedJudgement loggedJudgement = (((object)evidenceRead != null && evidenceRead.Error == null) ? JudgeLoggedResets(evidenceRead, ev.AppResets, tl, dateTime2, dateTime, deadLastSeenUtc) : LoggedJudgement.Nothing);
		LogStartupEvidence(ev, loggedJudgement, death);
		StrikeVerdict strikeVerdict = JudgeCrashStrike(text2, death, (object)loggedJudgement.Charge != null, OwnRunOwnsDeath(text3));
		string text4 = lastStateOfDeadProcess?.Vendor;
		bool flag = GpuBugcheck(tunedVendor: (text4 == null || text4.Length <= 0) ? ((isAmd ?? CalibrationVendorIsAmd(settings2)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) : text4, code: death.Bugcheck, driver: death.SuspectedDriver);
		GpuFailure gpuFailure2;
		GpuFailure f2;
		switch (settingsRead)
		{
		case SettingsRead.Locked:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(108, 1);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJn());
			defaultInterpolatedStringHandler8.AppendFormatted(strikeVerdict);
			defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
			LogService.Warn(defaultInterpolatedStringHandler8.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJO());
			return strikeVerdict;
		}
		case SettingsRead.Defaults:
		{
			StrikeVerdict strikeVerdict2 = strikeVerdict;
			if (strikeVerdict2 != StrikeVerdict.Strike)
			{
				if (strikeVerdict2 == StrikeVerdict.DriverReset)
				{
					gpuFailure2 = loggedJudgement.Charge;
					goto IL_0977;
				}
			}
			else if (lastStateOfDeadProcess.HasValue)
			{
				GpuLiveJournal.LiveState valueOrDefault6 = lastStateOfDeadProcess.GetValueOrDefault();
				if (valueOrDefault6.VramKhz > 0)
				{
					gpuFailure2 = new GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), text2, deadLastSeenUtc.GetValueOrDefault(dateTime), dateTime, valueOrDefault6.VramKhz, (valueOrDefault6.CardKey.Length > 0) ? valueOrDefault6.CardKey : CardKey, flag || loggedJudgement.AnyEvidenceWithVramLive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), BugcheckText(death));
					goto IL_0977;
				}
			}
			gpuFailure2 = null;
			goto IL_0977;
		}
		default:
			{
				int num;
				GpuFailure f;
				object trigger;
				DateTime valueOrDefault3;
				int vramKhz;
				string cardKey;
				bool gpuSpecific;
				string where;
				string text5;
				switch (strikeVerdict)
				{
				case StrikeVerdict.NotACrash:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(99, 2);
					defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJo());
					defaultInterpolatedStringHandler7.AppendFormatted(text2);
					defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJP());
					defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJp());
					defaultInterpolatedStringHandler7.AppendFormatted(death.Outcome);
					defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJQ());
					LogService.Info(defaultInterpolatedStringHandler7.ToStringAndClear());
					MarkProfileCleared(settings);
					break;
				}
				case StrikeVerdict.AppOnly:
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJo() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJq());
					MarkProfileCleared(settings);
					break;
				case StrikeVerdict.OwnRun:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(57, 2);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJR());
					defaultInterpolatedStringHandler5.AppendFormatted(text3);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJr());
					defaultInterpolatedStringHandler5.AppendFormatted(text2);
					defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJS());
					string text8 = defaultInterpolatedStringHandler5.ToStringAndClear();
					string text9 = ((!(text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW())) ? ((text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJs()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJt());
					LogService.Info(text8 + text9 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJU());
					if (text3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW())
					{
						string text10 = lastStateOfDeadProcess?.CardKey;
						string cardKey2 = ((text10 != null && text10.Length > 0) ? text10 : CardKey);
						SoakDeathAct act = SoakDeathFor(death.Machine, flag || SoakResetEvidence(loggedJudgement, tl));
						defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(1, 3);
						defaultInterpolatedStringHandler5.AppendFormatted(death.Outcome);
						defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler5.AppendFormatted(death.Machine);
						string value2;
						if (death.Bugcheck == 0L)
						{
							value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(3, 1);
							defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES());
							defaultInterpolatedStringHandler6.AppendFormatted(death.Bugcheck, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
							value2 = defaultInterpolatedStringHandler6.ToStringAndClear();
						}
						defaultInterpolatedStringHandler5.AppendFormatted(value2);
						SoakDeath(settings, cardKey2, act, defaultInterpolatedStringHandler5.ToStringAndClear());
					}
					MarkProfileCleared(settings);
					break;
				}
				case StrikeVerdict.Strike:
				{
					string[] obj = new string[10]
					{
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJu(),
						text2,
						_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJV(),
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					string text7;
					if (text3 != null)
					{
						string text6 = text3;
						text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJv() + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJW();
					}
					else
					{
						text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
					obj[3] = text7;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(19, 3);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler3.AppendFormatted(settings2.GpuTuneLiveDetail);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJw());
					defaultInterpolatedStringHandler3.AppendFormatted(death.Machine);
					string value;
					if (death.Bugcheck == 0L)
					{
						value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(13, 1);
						defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJX());
						defaultInterpolatedStringHandler4.AppendFormatted(death.Bugcheck, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
						value = defaultInterpolatedStringHandler4.ToStringAndClear();
					}
					defaultInterpolatedStringHandler3.AppendFormatted(value);
					obj[4] = defaultInterpolatedStringHandler3.ToStringAndClear();
					obj[5] = ((death.SuspectedDriver.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJx() + death.SuspectedDriver) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJY();
					obj[7] = lastStateOfDeadProcess?.Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJy();
					obj[8] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJZ();
					obj[9] = detail;
					LogService.Warn(string.Concat(obj));
					if (lastStateOfDeadProcess.HasValue)
					{
						GpuLiveJournal.LiveState valueOrDefault5 = lastStateOfDeadProcess.GetValueOrDefault();
						if (valueOrDefault5.VramKhz > 0)
						{
							num = valueOrDefault5.VramKhz;
							goto IL_0811;
						}
					}
					num = VramKhzFromDetail(settings2.GpuTuneLiveDetail) ?? settings2.GpuTuneMemOffsetKhz;
					goto IL_0811;
				}
				case StrikeVerdict.DriverReset:
					{
						GpuFailure charge = loggedJudgement.Charge;
						GpuFailure gpuFailure = charge with
						{
							Trigger = StartupResetTrigger(charge.Trigger, death.Outcome == RunMarkerService.PreviousOutcome.Died, loggedJudgement.Charged, deadLastSeenUtc),
							HandledThroughUtc = ((charge.HandledThroughUtc > dateTime) ? charge.HandledThroughUtc : dateTime)
						};
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(110, 6);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJz());
						defaultInterpolatedStringHandler2.AppendFormatted(gpuFailure.LiveProfile);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djA());
						defaultInterpolatedStringHandler2.AppendFormatted(gpuFailure.Evidence);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
						defaultInterpolatedStringHandler2.AppendFormatted(loggedJudgement.ChargeFacts);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dja());
						defaultInterpolatedStringHandler2.AppendFormatted(death.Outcome);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
						defaultInterpolatedStringHandler2.AppendFormatted(death.Machine);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djB());
						defaultInterpolatedStringHandler2.AppendFormatted(gpuFailure.Trigger);
						LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
						ChargeGpuFailure(settings, gpuFailure, isAmd, overdriveN, dateTime);
						break;
					}
					IL_0898:
					f = new GpuFailure((string)trigger, text2, valueOrDefault3, dateTime, vramKhz, cardKey, gpuSpecific, where, BugcheckText(death), SkipHandledCheck: true, lastStateOfDeadProcess?.Level ?? 0);
					ChargeGpuFailure(settings, f, isAmd, overdriveN, dateTime);
					break;
					IL_0811:
					vramKhz = num;
					trigger = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH();
					valueOrDefault3 = deadLastSeenUtc.GetValueOrDefault(dateTime);
					text5 = lastStateOfDeadProcess?.CardKey;
					cardKey = ((text5 != null && text5.Length > 0) ? text5 : CardKey);
					gpuSpecific = flag || loggedJudgement.AnyEvidenceWithVramLive;
					if (deadLastSeenUtc.HasValue)
					{
						DateTime valueOrDefault4 = deadLastSeenUtc.GetValueOrDefault();
						if (tl.InGameAt(valueOrDefault4))
						{
							where = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO();
							goto IL_0898;
						}
					}
					where = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR();
					goto IL_0898;
				}
				foreach (GpuFailure supersededCap in loggedJudgement.SupersededCaps)
				{
					RecordMemCrash(settings2, supersededCap.VramKhz, supersededCap.CardKey, WhyOf(supersededCap));
				}
				AdvanceHandled(settings, ((object)ev == null || ev.Read?.Error == null) ? dateTime : (deadLastSeenUtc?.AddMinutes(-2.0) ?? dateTime2));
				return strikeVerdict;
			}
			IL_0977:
			f2 = gpuFailure2;
			RecordEvidenceOnDefaults(settings, f2, dateTime);
			foreach (GpuFailure supersededCap2 in loggedJudgement.SupersededCaps)
			{
				RecordMemCrash(settings2, supersededCap2.VramKhz, supersededCap2.CardKey, WhyOf(supersededCap2));
			}
			AdvanceHandled(settings, dateTime);
			return strikeVerdict;
		}
	}

	private static void AdvanceHandled(AgentSettingsService settings, DateTime targetUtc)
	{
		AgentSettings settings2 = settings.Settings;
		if (targetUtc.Ticks > settings2.GpuTuneFailHandledTicks)
		{
			settings2.GpuTuneFailHandledTicks = targetUtc.Ticks;
			settings.Save(durable: true);
			GpuLiveJournal.NoteHandled(targetUtc);
		}
	}

	internal static SoakDeathAct SoakDeathFor(RunMarkerService.MachineDeath machine, bool gpuSpecific)
	{
		if (!gpuSpecific)
		{
			if (machine != RunMarkerService.MachineDeath.None)
			{
				return SoakDeathAct.Step;
			}
			return SoakDeathAct.Nothing;
		}
		return SoakDeathAct.Cap;
	}

	internal static bool SoakResetEvidence(LoggedJudgement j, GpuLiveJournal.Timeline tl)
	{
		GpuLiveJournal.Timeline.RunIv soak = tl.Runs.LastOrDefault((GpuLiveJournal.Timeline.RunIv r) => r.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW() && !r.End.HasValue);
		if (soak.Kind != null)
		{
			return j.Skipped.Any((IncidentSkip k) => k.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx() && k.Inc.Reset && k.Inc.T1 >= soak.Start);
		}
		return false;
	}

	internal static void SoakDeath(AgentSettingsService settings, string cardKey, SoakDeathAct act, string deathText)
	{
		AgentSettings settings2 = settings.Settings;
		int gpuTuneMemOffsetKhz = settings2.GpuTuneMemOffsetKhz;
		if (gpuTuneMemOffsetKhz > 0)
		{
			switch (act)
			{
			case SoakDeathAct.Nothing:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djb());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemOffsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
				defaultInterpolatedStringHandler.AppendFormatted(deathText);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djc());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djD());
				return;
			}
			case SoakDeathAct.Cap:
				RecordMemCrash(settings2, gpuTuneMemOffsetKhz, cardKey, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djd() + DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djE(), CultureInfo.InvariantCulture));
				break;
			}
			int num = ((act == SoakDeathAct.Cap) ? MemOffsetUnderCap(gpuTuneMemOffsetKhz, MemCrashCapNow(settings2)) : MemOffsetUnderCap(MemValidateLowerKhz(CalibrationVendorIsAmd(settings2), gpuTuneMemOffsetKhz), MemCrashCapNow(settings2)));
			if (num != gpuTuneMemOffsetKhz)
			{
				settings2.GpuTuneMemOffsetKhz = num;
				settings2.GpuTuneMemValidatedMin = 0;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(91, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dje());
				defaultInterpolatedStringHandler2.AppendFormatted(gpuTuneMemOffsetKhz / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
				defaultInterpolatedStringHandler2.AppendFormatted(deathText);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djF());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler2.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + ((act == SoakDeathAct.Cap) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djf()));
			}
			settings.Save(durable: true);
		}
	}

	internal static int? VramKhzFromDetail(string detail)
	{
		Match match = Regex.Match(detail ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djg());
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return null;
		}
		return result * 1000;
	}

	private static string BugcheckText(PreviousDeath d)
	{
		string text;
		if (d.Bugcheck == 0L)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCN();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY());
			defaultInterpolatedStringHandler.AppendFormatted(d.Bugcheck, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text + ((d.SuspectedDriver.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + d.SuspectedDriver) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static void LogStartupEvidence(StartupEvidence? ev, LoggedJudgement j, PreviousDeath death)
	{
		if ((object)ev == null)
		{
			return;
		}
		string skippedWhy = ev.SkippedWhy;
		if (skippedWhy != null)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djH() + skippedWhy);
			return;
		}
		TdrWatchService.EvidenceRead read = ev.Read;
		if ((object)read == null)
		{
			return;
		}
		string error = read.Error;
		if (error != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(177, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djh());
			defaultInterpolatedStringHandler.AppendFormatted(error);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dji());
			defaultInterpolatedStringHandler.AppendFormatted(death.Outcome);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(death.Machine);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djJ());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return;
		}
		if (read.Truncated)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(122, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djj());
			defaultInterpolatedStringHandler2.AppendFormatted(read.Scanned);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtq());
			DateTime? oldestReachedUtc = read.OldestReachedUtc;
			defaultInterpolatedStringHandler2.AppendFormatted((!oldestReachedUtc.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : oldestReachedUtc.GetValueOrDefault().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFb(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djK());
			defaultInterpolatedStringHandler2.AppendFormatted(ev.FromUtc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFb(), CultureInfo.InvariantCulture));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djk());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		foreach (IncidentSkip item in j.Skipped.Take(12))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(47, 6);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djL());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Inc.T0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtu());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Inc.T1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtV());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Inc.Subjects);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtv());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Reason);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Key);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYc());
			defaultInterpolatedStringHandler3.AppendFormatted(item.Facts);
			LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
		}
		if (j.Skipped.Count > 12)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(54, 1);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djl());
			defaultInterpolatedStringHandler4.AppendFormatted(j.Skipped.Count - 12);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djM());
			LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
		}
		if (j.DroppedHandled > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(81, 1);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
			defaultInterpolatedStringHandler5.AppendFormatted(j.DroppedHandled);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djm());
			LogService.Info(defaultInterpolatedStringHandler5.ToStringAndClear());
		}
	}

	internal static bool CoolingTradeIsWorthIt(float? stockW, float? profileW, double stockScore, double profileScore)
	{
		if (stockW.HasValue)
		{
			float valueOrDefault = stockW.GetValueOrDefault();
			if (!(valueOrDefault <= 0f) && profileW.HasValue)
			{
				float valueOrDefault2 = profileW.GetValueOrDefault();
				if (stockScore <= 0.0 || profileScore <= 0.0)
				{
					return true;
				}
				double num = (double)((valueOrDefault - valueOrDefault2) / valueOrDefault) * 100.0;
				double num2 = (stockScore - profileScore) / stockScore * 100.0;
				return num >= num2;
			}
		}
		return true;
	}

	internal static bool VoltageLeverBoughtClock(float? stockWatt, float? stepWatt, float? stockClockMhz, float? stepClockMhz, double powerFloorW)
	{
		if (stockWatt.HasValue)
		{
			float valueOrDefault = stockWatt.GetValueOrDefault();
			if (!(valueOrDefault <= 0f) && stepWatt.HasValue)
			{
				float valueOrDefault2 = stepWatt.GetValueOrDefault();
				if (stockClockMhz.HasValue)
				{
					float valueOrDefault3 = stockClockMhz.GetValueOrDefault();
					if (!(valueOrDefault3 <= 100f) && stepClockMhz.HasValue)
					{
						float valueOrDefault4 = stepClockMhz.GetValueOrDefault();
						bool num = (double)(valueOrDefault - valueOrDefault2) > Math.Max(powerFloorW, (double)valueOrDefault * 0.05);
						bool flag = (double)valueOrDefault4 > (double)valueOrDefault3 * 1.03;
						return !num && flag;
					}
				}
				return false;
			}
		}
		return false;
	}

	internal static bool VoltageLeverInverted(float? stockMedianMv, float? stepMedianMv, float? stockClockMhz, float? stepClockMhz, double mvFloor)
	{
		bool voltageRose;
		return VoltageLeverInverted(stockMedianMv, stepMedianMv, stockClockMhz, stepClockMhz, mvFloor, out voltageRose);
	}

	internal static bool VoltageLeverInverted(float? stockMedianMv, float? stepMedianMv, float? stockClockMhz, float? stepClockMhz, double mvFloor, out bool voltageRose)
	{
		int num;
		if (stockMedianMv.HasValue)
		{
			float valueOrDefault = stockMedianMv.GetValueOrDefault();
			if (stepMedianMv.HasValue)
			{
				num = (((double)stepMedianMv.GetValueOrDefault() > (double)valueOrDefault + mvFloor) ? 1 : 0);
				goto IL_002e;
			}
		}
		num = 0;
		goto IL_002e;
		IL_002e:
		voltageRose = (byte)num != 0;
		int num2;
		if (stockClockMhz.HasValue)
		{
			float valueOrDefault2 = stockClockMhz.GetValueOrDefault();
			if (valueOrDefault2 > 100f && stepClockMhz.HasValue)
			{
				num2 = (((double)stepClockMhz.GetValueOrDefault() < (double)valueOrDefault2 * 0.95) ? 1 : 0);
				goto IL_0076;
			}
		}
		num2 = 0;
		goto IL_0076;
		IL_0076:
		bool flag = (byte)num2 != 0;
		return voltageRose || flag;
	}

	public static void ExpireCalibration(AgentSettingsService settings, string why, string whyKey = "card-changed")
	{
		int num = ExpireCalibrationCore(settings.Settings, whyKey, CurrentHwSignature, CurrentIdentityKnown);
		settings.Save(durable: true);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djN());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(whyKey);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dns());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djn();
		string text3;
		if (num <= 0)
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djO());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djo());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Warn(text + text2 + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
	}

	internal static int ExpireCalibrationCore(AgentSettings s, string whyKey, string currentSig, bool currentKnown)
	{
		int num = ((whyKey == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn() && currentKnown) ? s.GpuTuneCoreAnchorKhz : 0);
		AgentSettingsProjection.ClearTuneResults(s);
		AgentSettingsProjection.NoteExpiry(s, whyKey, num, currentSig);
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	internal static bool SayOnce(string key)
	{
		lock (_saidGate)
		{
			if (!_said.Add(key))
			{
				return false;
			}
			if (_said.Count > 64)
			{
				_said.Clear();
			}
			return true;
		}
	}

	public static void NoteHealthySession(AgentSettingsService settings)
	{
		if (settings.Settings.GpuTuneCrashStrikes != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djp());
			defaultInterpolatedStringHandler.AppendFormatted(settings.Settings.GpuTuneCrashStrikes);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			settings.Settings.GpuTuneCrashStrikes = 0;
			settings.Save();
		}
	}

	internal static DeathMarkerVerdict JudgeDeathMarkers(RunMarkerService.PreviousOutcome previous, int coreAttemptKhz, bool powerOpenAttempt)
	{
		bool flag = previous == RunMarkerService.PreviousOutcome.Died;
		return new DeathMarkerVerdict(flag, (flag && coreAttemptKhz > 0) ? coreAttemptKhz : 0, flag && powerOpenAttempt, !flag && powerOpenAttempt);
	}

	internal static AdoptedFileVerdict JudgeAdoptedFile(bool inProgress, string diskSnapshotJson, RunMarkerService.PreviousOutcome previous, int coreAttemptKhz)
	{
		if (!inProgress || diskSnapshotJson.Length == 0)
		{
			return default(AdoptedFileVerdict);
		}
		return new AdoptedFileVerdict(KeepDiskSnapshot: true, JudgeDeathMarkers(previous, coreAttemptKhz, powerOpenAttempt: false).RecordCoreFatalKhz);
	}

	internal static void ClearRunAttemptMarkers(AgentSettings s)
	{
		s.GpuTuneCoreAttemptKhz = 0;
		s.GpuTunePowerOpenAttempt = false;
		s.GpuTuneAmdUvAttemptMv = 0;
		s.GpuTuneAmdUvAttemptAnchorMv = 0;
		s.GpuTuneAmdUvAttemptPin = false;
		s.GpuTuneAmdMaxCoolAttempt = false;
	}

	private void SweepCrashedCalibration()
	{
		AgentSettings s = _settings.Settings;
		if (RuntimeStatus.TuneRunning)
		{
			return;
		}
		if (!s.GpuTuneInProgress)
		{
			if (s.GpuTuneSweepDeferred)
			{
				s.GpuTuneSweepDeferred = false;
				_settings.Save(durable: true);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djQ());
			}
			return;
		}
		bool flag = CurrentIdentityKnown && !GpuIdentity.StandIn(s.GpuTuneAttemptSig, CurrentHwSignature);
		bool flag2 = true;
		if (Volatile.Read(ref _sweepDeferredLatch) != 0)
		{
			return;
		}
		if (s.GpuTuneSweepDeferred)
		{
			if (!flag)
			{
				if (SayOnce(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djq()))
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djR() + GpuInfo.CurrentIdentity.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djr());
				}
				return;
			}
			if (Interlocked.Exchange(ref _sweepCardHalfTaken, 1) != 0)
			{
				return;
			}
			flag2 = false;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djS());
		}
		bool memRun = s.GpuTuneInProgressMem;
		int memAttemptAtDeath = s.GpuTuneMemAttemptKhz;
		int gpuTuneCoreAttemptKhz = s.GpuTuneCoreAttemptKhz;
		int gpuTuneAmdUvAttemptMv = s.GpuTuneAmdUvAttemptMv;
		int gpuTuneAmdUvAttemptAnchorMv = s.GpuTuneAmdUvAttemptAnchorMv;
		bool gpuTuneAmdMaxCoolAttempt = s.GpuTuneAmdMaxCoolAttempt;
		bool gpuTuneAmdUvAttemptPin = s.GpuTuneAmdUvAttemptPin;
		bool debtFileSeen = File.Exists(VramDebtStore.FilePath);
		bool sweepAmd = SweepVendorIsAmd(flag, IsAmd, s.GpuTuneAttemptSig, gpuTuneAmdUvAttemptMv != 0 || gpuTuneAmdUvAttemptAnchorMv != 0 || gpuTuneAmdMaxCoolAttempt || gpuTuneAmdUvAttemptPin, CalibrationVendorIsAmd(s), GpuInfo.HasAmd, GpuInfo.HasNvidia);
		bool flag3 = flag2 && SweepCardHalfDefers(flag, sweepAmd);
		bool flag4 = flag3 && memRun;
		int gpuTunePrevPowerPcm = s.GpuTunePrevPowerPcm;
		if (flag2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (s.GpuTuneRunSnapshot.Length > 0)
			{
				int value = AgentSettingsProjection.RestoreSnapshotJson(s, s.GpuTuneRunSnapshot);
				s.GpuTuneRunSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				_settings.Save(durable: true);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djs());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djT());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djt());
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djU());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTunePrevPowerPcm);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			DeathMarkerVerdict deathMarkerVerdict = JudgeDeathMarkers(RunMarkerService.Previous, s.GpuTuneCoreAttemptKhz, s.GpuTunePowerOpenAttempt);
			bool died = deathMarkerVerdict.Died;
			if (!died && (s.GpuTuneMemAttemptKhz > 0 || s.GpuTuneCoreAttemptKhz > 0))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(115, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dju());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				defaultInterpolatedStringHandler.AppendFormatted(RunMarkerService.Previous);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djV());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djv());
				defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneMemAttemptKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djW());
				defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneCoreAttemptKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyz());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djw());
				if (!flag4)
				{
					s.GpuTuneMemAttemptKhz = 0;
				}
				s.GpuTuneCoreAttemptKhz = 0;
				s.GpuTuneAmdUvAttemptMv = 0;
				_settings.Save(durable: true);
			}
			if (died && s.GpuTuneMemAttemptKhz > 0)
			{
				int gpuTuneMemAttemptKhz = s.GpuTuneMemAttemptKhz;
				s.GpuTuneMemFatalKhz = ((s.GpuTuneMemFatalKhz > 0) ? Math.Min(s.GpuTuneMemFatalKhz, gpuTuneMemAttemptKhz) : gpuTuneMemAttemptKhz);
				if (!flag4)
				{
					s.GpuTuneMemAttemptKhz = 0;
				}
				_settings.Save(durable: true);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djX());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemAttemptKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djx());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djY());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (deathMarkerVerdict.RecordCoreFatalKhz > 0)
			{
				RecordCoreFatal(deathMarkerVerdict.RecordCoreFatalKhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djy());
			}
			AmdStepDeath amdStepDeath = ((sweepAmd && !memRun) ? JudgeAmdStepDeath(died, gpuTuneCoreAttemptKhz, gpuTuneAmdUvAttemptMv, gpuTuneAmdMaxCoolAttempt, gpuTuneAmdUvAttemptPin) : default(AmdStepDeath));
			if (amdStepDeath.UvDiedMv < 0)
			{
				RecordAmdCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOd(), amdStepDeath.UvDiedMv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djZ(), gpuTuneAmdUvAttemptAnchorMv);
			}
			if (amdStepDeath.PinDiedMv < 0)
			{
				RecordAmdCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIV(), amdStepDeath.PinDiedMv, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djz(), gpuTuneAmdUvAttemptAnchorMv);
			}
			if (amdStepDeath.MaxCoolDied)
			{
				RecordAmdCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOe(), amdStepDeath.MaxCoolUvMv, gpuTuneCoreAttemptKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djZ());
			}
			if (s.GpuTuneAmdUvAttemptMv != 0 || s.GpuTuneAmdUvAttemptAnchorMv != 0 || s.GpuTuneAmdMaxCoolAttempt || s.GpuTuneAmdUvAttemptPin)
			{
				s.GpuTuneAmdUvAttemptMv = 0;
				s.GpuTuneAmdUvAttemptAnchorMv = 0;
				s.GpuTuneAmdMaxCoolAttempt = false;
				s.GpuTuneAmdUvAttemptPin = false;
				_settings.Save(durable: true);
			}
			if (died)
			{
				WriteSystemCrashNotice(memRun ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csE(), deathMarkerVerdict.RecordCoreFatalKhz > 0 || deathMarkerVerdict.RecordPowerFatal || amdStepDeath.Any || (memRun && memAttemptAtDeath > 0));
			}
			if (deathMarkerVerdict.RecordPowerFatal)
			{
				s.GpuTunePowerOpenFatalSig = MemoryKeyNow(s.GpuTunePowerOpenFatalSig);
				s.GpuTunePowerOpenAttempt = false;
				_settings.Save(durable: true);
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKA());
			}
			else if (deathMarkerVerdict.ClearPowerMarker)
			{
				s.GpuTunePowerOpenAttempt = false;
				_settings.Save(durable: true);
			}
		}
		if (flag3)
		{
			s.GpuTuneSweepDeferred = true;
			_settings.Save(durable: true);
			Volatile.Write(ref _sweepDeferredLatch, 1);
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKa();
			string why = GpuInfo.CurrentIdentity.Why;
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKB();
			string text3;
			if (!flag4)
			{
				text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(49, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKb());
				defaultInterpolatedStringHandler2.AppendFormatted(memAttemptAtDeath / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKC());
				text3 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			LogService.Warn(text + why + text2 + text3);
		}
		else
		{
			if (!sweepAmd && !NvidiaCalibrationRecovery.Current.NoteLegacyRun())
			{
				return;
			}
			Task.Run(delegate
			{
				if (sweepAmd && memRun)
				{
					try
					{
						VramDebtRecord vramDebtRecord = VramDebtStore.Read();
						int num = AmdGpuService.DriftToleranceOf(8);
						int? num2 = AmdGpuService.CurrentOf(8);
						int owedRaw;
						VramDebtVerdict vramDebtVerdict = ((vramDebtRecord != null) ? VramDebt.Judge(vramDebtRecord.ConfirmedRaw, vramDebtRecord.AttemptRaw, vramDebtRecord.Card, vramDebtRecord.Unit, GpuInfo.PrimaryDescription, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), num2, num, out owedRaw) : VramDebtVerdict.None);
						int num3;
						if (num2.HasValue)
						{
							int valueOrDefault = num2.GetValueOrDefault();
							AmdGpuService.Range range = AmdGpuService.RangeOf(8);
							num3 = (((object)range != null && Math.Abs(AmdGpuService.LeverIsOffset(8) ? valueOrDefault : (valueOrDefault - range.Default)) > num) ? 1 : 0);
						}
						else
						{
							num3 = 1;
						}
						bool offFactoryOrUnreadable = (byte)num3 != 0;
						if (JudgeAmdMemSweep(vramDebtVerdict, vramDebtRecord != null, debtFileSeen, memAttemptAtDeath, offFactoryOrUnreadable) == AmdMemSweepAct.LeaveAsFound)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(156, 3);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCF());
							defaultInterpolatedStringHandler3.AppendFormatted(vramDebtVerdict);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCf());
							defaultInterpolatedStringHandler3.AppendFormatted(num2?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCG());
							defaultInterpolatedStringHandler3.AppendFormatted(memAttemptAtDeath / 1000);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCg());
							LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
						}
						else
						{
							string text4;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
							switch (vramDebtVerdict)
							{
							default:
							{
								defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(28, 1);
								defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCH());
								defaultInterpolatedStringHandler4.AppendFormatted(memAttemptAtDeath / 1000);
								defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCh());
								string text5 = defaultInterpolatedStringHandler4.ToStringAndClear();
								string text6 = ((vramDebtRecord != null) ? vramDebtVerdict.ToString() : (debtFileSeen ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgs()));
								text4 = text5 + text6;
								break;
							}
							case VramDebtVerdict.Unreadable:
								text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCi();
								break;
							case VramDebtVerdict.Owed:
								text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCJ() + vramDebtRecord.How;
								break;
							}
							string value2 = text4;
							defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(110, 2);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCj());
							defaultInterpolatedStringHandler4.AppendFormatted(num2?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCK());
							defaultInterpolatedStringHandler4.AppendFormatted(value2);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCk());
							LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
							if (LeverIo.AmdResetVramClock())
							{
								if (vramDebtRecord != null)
								{
									VramDebtStore.SettleIfBackAtFactory(isAmd: true, _helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCL());
								}
								else
								{
									LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCl() + (AmdGpuService.CurrentOf(8)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCM());
								}
							}
							else if (vramDebtVerdict == VramDebtVerdict.Owed)
							{
								LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCm() + (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCN());
							}
							else
							{
								string text7 = AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
								_settings.Settings.GpuTuneInProgress = true;
								_settings.Settings.GpuTuneInProgressMem = true;
								_settings.Save();
								int? value3 = num2 ?? ((memAttemptAtDeath > 0) ? VramDebtStore.TargetRaw(isAmd: true, memAttemptAtDeath) : null);
								int num4;
								if (value3.HasValue)
								{
									int valueOrDefault2 = value3.GetValueOrDefault();
									num4 = (VramDebtStore.NoteAttempt(isAmd: true, valueOrDefault2, null) ? 1 : 0);
								}
								else
								{
									num4 = 0;
								}
								bool flag5 = (byte)num4 != 0;
								string[] obj = new string[5]
								{
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCm(),
									text7,
									_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCn(),
									null,
									null
								};
								string text8;
								if (!flag5)
								{
									text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCO();
								}
								else
								{
									defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(46, 1);
									defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCo());
									defaultInterpolatedStringHandler4.AppendFormatted(value3);
									defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCP());
									text8 = defaultInterpolatedStringHandler4.ToStringAndClear();
								}
								obj[3] = text8;
								obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCp();
								LogService.Warn(string.Concat(obj));
							}
						}
						return;
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCQ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCq());
						return;
					}
				}
				if (sweepAmd)
				{
					bool flag6 = false;
					try
					{
						AmdGpuService.Range range2 = AmdGpuService.RangeOf(9);
						int? num5 = AmdLeverLedger.Noted(9);
						int? num6 = AmdGpuService.CurrentOf(9);
						bool flag7 = AmdCrashSweepResetsPower(s, AmdGpuService.IsOverdriveN, range2, num5, num6, AmdGpuService.ProbeToleranceFor(9), AmdCoolLadderMayBeStranded(tuneInProgress: true, memRun));
						if (AmdGpuService.IsOverdriveN && (object)range2 != null)
						{
							string message;
							if (!flag7)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(148, 2);
								defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCR());
								defaultInterpolatedStringHandler5.AppendFormatted(num6?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
								defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCr());
								defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCS());
								defaultInterpolatedStringHandler5.AppendFormatted(num5?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
								defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCs());
								message = defaultInterpolatedStringHandler5.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCT();
							}
							else
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(145, 2);
								defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCR());
								defaultInterpolatedStringHandler6.AppendFormatted(num6?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
								defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCt());
								defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCU());
								defaultInterpolatedStringHandler6.AppendFormatted(num5?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
								defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCu());
								message = defaultInterpolatedStringHandler6.ToStringAndClear();
							}
							LogService.Info(message);
						}
						flag6 = ((!flag7) ? LeverIo.AmdResetTuneExceptPower() : LeverIo.AmdResetAll());
						if (!flag7 && !LeverIo.AmdResetFan())
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCV() + (flag6 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dng()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCv());
						}
					}
					catch
					{
					}
					if (!flag6)
					{
						_settings.Settings.GpuTuneInProgress = true;
						_settings.Save(durable: true);
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCW());
					}
				}
				else
				{
					NvidiaCalibrationRecovery.Current.TryRestorePending();
				}
			});
			s.GpuTuneInProgress = false;
			s.GpuTuneInProgressMem = false;
			s.GpuTunePrevPowerPcm = 0;
			s.GpuTuneSweepDeferred = false;
			if (!flag2)
			{
				s.GpuTuneMemAttemptKhz = 0;
			}
			_settings.Save(durable: true);
		}
	}

	internal static bool SweepVendorIsAmd(bool cardVisible, bool primaryIsAmd, string? attemptSig, bool amdMarkers, bool calibrationVendorIsAmd, bool hasAmd, bool hasNvidia)
	{
		if (cardVisible)
		{
			return primaryIsAmd;
		}
		if (GpuIdentity.Known(attemptSig))
		{
			return GpuInfo.VendorFromName(GpuIdentity.Card(attemptSig)) == GpuVendor.Amd;
		}
		if (!(amdMarkers || calibrationVendorIsAmd))
		{
			if (hasAmd)
			{
				return !hasNvidia;
			}
			return false;
		}
		return true;
	}

	internal static bool SweepCardHalfDefers(bool cardVisible, bool sweepAmd)
	{
		return !cardVisible && sweepAmd;
	}

	internal static CalibJudgement JudgeCalibrationWhy(string? storedSig, string? currentSig, bool currentKnown, string? storedValidatedUtc)
	{
		if (!currentKnown)
		{
			return new CalibJudgement(CalibValidity.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe());
		}
		if (string.IsNullOrEmpty(storedSig))
		{
			return new CalibJudgement(CalibValidity.Valid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS());
		}
		if (string.Equals(storedSig, currentSig, StringComparison.Ordinal))
		{
			return new CalibJudgement(CalibValidity.Valid, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO());
		}
		string[] array = storedSig.Split('|');
		string[] array2 = (currentSig ?? string.Empty).Split('|');
		if (array.Length < 3 || !GpuIdentity.Known(storedSig))
		{
			return new CalibJudgement(CalibValidity.Expired, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn());
		}
		if (GpuIdentity.StandIn(storedSig, currentSig))
		{
			return new CalibJudgement(CalibValidity.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaI());
		}
		if (array2.Length < 3 || array[0] != array2[0])
		{
			return new CalibJudgement(CalibValidity.Expired, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baf());
		}
		bool flag = array[^1] == array2[^1];
		if (!flag && !GpuIdentity.BenchEquivalent(array[^1], array2[^1], storedValidatedUtc))
		{
			return new CalibJudgement(CalibValidity.Expired, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAZ());
		}
		if (array[1] != array2[1])
		{
			return new CalibJudgement(CalibValidity.RescanSuggested, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaD());
		}
		return new CalibJudgement(CalibValidity.Valid, flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAR());
	}

	internal static CalibJudgement JudgeStored(AgentSettings s, string currentSig, bool currentKnown)
	{
		return JudgeCalibrationWhy(s.GpuTuneHwSignature, currentSig, currentKnown, s.GpuTuneValidatedAtUtc);
	}

	internal static CalibJudgement JudgeStored(AgentSettings s)
	{
		return JudgeStored(s, CurrentHwSignature, CurrentIdentityKnown);
	}

	internal static bool CalibrationVendorIsAmd(bool currentKnown, GpuVendor primary, string? storedSig, string? currentSig, bool hasAmd, bool hasNvidia)
	{
		if (GpuIdentity.Known(storedSig) && (!currentKnown || GpuIdentity.StandIn(storedSig, currentSig)))
		{
			return GpuInfo.VendorFromName(GpuIdentity.Card(storedSig)) == GpuVendor.Amd;
		}
		if (currentKnown)
		{
			return primary == GpuVendor.Amd;
		}
		if (primary != GpuVendor.Amd)
		{
			if (hasAmd)
			{
				return !hasNvidia;
			}
			return false;
		}
		return true;
	}

	internal static bool CalibrationVendorIsAmd(AgentSettings s)
	{
		return CalibrationVendorIsAmd(CurrentIdentityKnown, GpuInfo.Primary, s.GpuTuneHwSignature, CurrentHwSignature, GpuInfo.HasAmd, GpuInfo.HasNvidia);
	}

	internal static CalibValidity JudgeCalibration(string? storedSig, string? currentSig)
	{
		return JudgeCalibrationWhy(storedSig, currentSig, GpuIdentity.Known(currentSig), null).Verdict;
	}

	internal static TuneLevel NormalizeLevel(int level)
	{
		if (level != 0)
		{
			if (level >= 1)
			{
				if (level <= 3)
				{
					return (TuneLevel)level;
				}
				return TuneLevel.SiliconLottery;
			}
			return TuneLevel.MaxStability;
		}
		return TuneLevel.SiliconLottery;
	}

	internal static int LevelExtraUnits(int level)
	{
		return (int)(3 - NormalizeLevel(level));
	}

	internal static int LevelExtraClockBins(int level)
	{
		return LevelExtraUnits(level) * 3;
	}

	internal static int EffectiveLevel(int userLevel, int recipeMaxLevel)
	{
		int num = (int)NormalizeLevel(userLevel);
		if (recipeMaxLevel < 1 || recipeMaxLevel > 3)
		{
			return num;
		}
		return Math.Min(num, recipeMaxLevel);
	}

	private void SnapshotRunLevel()
	{
		_runLevel = 3;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKc());
	}

	private static double LevelScale(int level)
	{
		return (int)NormalizeLevel(level) switch
		{
			2 => 0.8, 
			1 => 0.6, 
			_ => 1.0, 
		};
	}

	internal static int LevelClockValueKhz(int level, int l3Khz, int gridKhz = 0)
	{
		int num = ((gridKhz > 0) ? gridKhz : 15000);
		int num2 = LevelExtraUnits(level);
		if (num2 == 0 || l3Khz <= 0)
		{
			return l3Khz;
		}
		if (l3Khz <= num)
		{
			return l3Khz;
		}
		int val = (int)Math.Round((double)l3Khz * LevelScale(level));
		int val2 = l3Khz - num2 * 3 * num;
		return Math.Clamp(Math.Min(val, val2) / num * num, num, l3Khz - num);
	}

	internal static (int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) DeriveLevelValues(int level, int l3CoreKhz, int l3UvOffKhz, int l3AmdUvMv, string? curveNv, bool isOverdriveN, int l3McLockMhz = 0, int l3McOffKhz = 0, int uvMvFloor = 0, int clockGridKhz = 0)
	{
		int num = (int)NormalizeLevel(level);
		if (num >= 3)
		{
			return (CoreKhz: l3CoreKhz, UvOffKhz: l3UvOffKhz, AmdUvMv: l3AmdUvMv, McLockMhz: l3McLockMhz, McOffKhz: l3McOffKhz);
		}
		int num2 = LevelExtraUnits(num);
		if (isOverdriveN)
		{
			if (num != 1)
			{
				return (CoreKhz: LevelClockValueKhz(num, l3CoreKhz, clockGridKhz), UvOffKhz: 0, AmdUvMv: l3AmdUvMv, McLockMhz: 0, McOffKhz: 0);
			}
			return (CoreKhz: 0, UvOffKhz: 0, AmdUvMv: 0, McLockMhz: 0, McOffKhz: 0);
		}
		int num3 = LevelClockValueKhz(num, l3CoreKhz, clockGridKhz);
		int? num4 = ((l3UvOffKhz <= 0) ? null : NvUvOffsetForLevel(curveNv, num, l3UvOffKhz, uvMvFloor));
		int num5 = ((l3UvOffKhz > 0) ? (num4 ?? Math.Max(num3, LevelClockValueKhz(num, l3UvOffKhz, clockGridKhz))) : 0);
		if (l3UvOffKhz > 0 && !num4.HasValue && num < 3)
		{
			int num6 = NvUvOffsetForLevel(curveNv, num + 1, l3UvOffKhz, uvMvFloor) ?? LevelClockValueKhz(num + 1, l3UvOffKhz, clockGridKhz);
			if (num6 > 0 && num5 > num6)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(96, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKD());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKd());
				defaultInterpolatedStringHandler.AppendFormatted(num5 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEG());
				defaultInterpolatedStringHandler.AppendFormatted(num + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKe());
				defaultInterpolatedStringHandler.AppendFormatted(num6 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKF());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKf());
				num5 = num6;
			}
		}
		if (l3UvOffKhz > 0 && !num4.HasValue && num < 3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(16, 5);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKG());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler2.AppendFormatted(num5);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler2.AppendFormatted(l3UvOffKhz);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler2.AppendFormatted(uvMvFloor);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler2.AppendFormatted(curveNv);
			if (SayOnce(defaultInterpolatedStringHandler2.ToStringAndClear()))
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(137, 5);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKD());
				defaultInterpolatedStringHandler2.AppendFormatted(num);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKg());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler2.AppendFormatted(num5 / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKH());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKh());
				defaultInterpolatedStringHandler2.AppendFormatted(curveNv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKI());
				defaultInterpolatedStringHandler2.AppendFormatted(l3UvOffKhz / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKi());
				defaultInterpolatedStringHandler2.AppendFormatted(uvMvFloor);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		int item = ((l3AmdUvMv < 0) ? Math.Min(0, l3AmdUvMv + num2 * 15) : 0);
		int num7 = l3McOffKhz;
		int num8 = l3McLockMhz;
		if (num7 > 0 && num8 > 0)
		{
			num7 = LevelClockValueKhz(num, l3McOffKhz, clockGridKhz);
			int num9 = (l3McOffKhz - num7) / 1000;
			num8 = Math.Max(l3McLockMhz / 2, l3McLockMhz - num9);
		}
		return (CoreKhz: num3, UvOffKhz: num5, AmdUvMv: item, McLockMhz: num8, McOffKhz: num7);
	}

	internal static int? CurveDropAt(string? curve, int offsetKhz)
	{
		if (string.IsNullOrEmpty(curve) || offsetKhz <= 0)
		{
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string[] array = curve.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 2 && int.TryParse(array2[0], NumberStyles.Integer, invariantCulture, out var result) && result == offsetKhz)
			{
				if (!int.TryParse(array2[1], NumberStyles.Integer, invariantCulture, out var result2) || result2 <= 0)
				{
					return null;
				}
				return result2;
			}
		}
		return null;
	}

	private static int AmdClockGridKhz()
	{
		if (!AmdGpuService.IsOverdriveN)
		{
			return 0;
		}
		try
		{
			return Math.Max(1, AmdGpuService.StepOf(0)) * 1000;
		}
		catch
		{
			return 0;
		}
	}

	internal static (int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) DeriveLevelsFromSettings(AgentSettings s, int level, bool isOverdriveN)
	{
		return DeriveLevelValues(level, s.GpuTuneL3CoreKhz, s.GpuTuneL3UvOffKhz, s.GpuTuneL3AmdUvMv, s.GpuTuneUvCurveNv, isOverdriveN, s.GpuTuneL3McLockMhz, s.GpuTuneL3McOffKhz, s.GpuTuneUvMvFloor);
	}

	public bool ApplyLevel(int level)
	{
		return ApplyLevelTo(_settings, level);
	}

	internal static bool ApplyLevelTo(AgentSettingsService settings, int level, bool? overdriveN = null)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneL3CoreKhz <= 0 && settings2.GpuTuneL3UvOffKhz <= 0 && settings2.GpuTuneL3AmdUvMv >= 0)
		{
			return false;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (IdentityHeldNow)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(120, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKJ());
			defaultInterpolatedStringHandler.AppendFormatted((int)NormalizeLevel(level));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKK());
			defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.CurrentIdentity.Signature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKk());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		(int CoreKhz, int UvOffKhz, int AmdUvMv, int McLockMhz, int McOffKhz) tuple = DeriveLevelsFromSettings(settings2, level, overdriveN ?? AmdGpuService.IsOverdriveN);
		int item = tuple.CoreKhz;
		int item2 = tuple.UvOffKhz;
		int item3 = tuple.AmdUvMv;
		int item4 = tuple.McLockMhz;
		int item5 = tuple.McOffKhz;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(126, 11);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKJ());
		defaultInterpolatedStringHandler.AppendFormatted((int)NormalizeLevel(level));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeO());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneOffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEo());
		defaultInterpolatedStringHandler.AppendFormatted(item / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKl());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneEffOffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEo());
		defaultInterpolatedStringHandler.AppendFormatted(item2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKM());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneAmdUvDeltaMv);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(item3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKm());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMaxCoolLockMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKN());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMaxCoolOffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKN());
		defaultInterpolatedStringHandler.AppendFormatted(item5 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		settings2.GpuTuneOffsetKhz = item;
		settings2.GpuTuneEffOffsetKhz = item2;
		settings2.GpuTuneAmdUvDeltaMv = item3;
		if (settings2.GpuTuneL3McLockMhz > 0 && settings2.GpuTuneL3McOffKhz > 0)
		{
			settings2.GpuTuneMaxCoolLockMhz = item4;
			settings2.GpuTuneMaxCoolOffsetKhz = item5;
		}
		settings.Save();
		return true;
	}

	internal static int? NvUvOffsetForLevel(string? curve, int level, int shippedOffKhz = 0, int mvFloor = 0)
	{
		if (string.IsNullOrEmpty(curve))
		{
			return null;
		}
		int num = (int)NormalizeLevel(level);
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		List<(int, int)> list = new List<(int, int)>(16);
		string[] array = curve.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 2 && int.TryParse(array2[0], NumberStyles.Integer, invariantCulture, out var result) && int.TryParse(array2[1], NumberStyles.Integer, invariantCulture, out var result2) && result > 0 && result2 > 0)
			{
				list.Add((result, result2));
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (num == 3)
		{
			return null;
		}
		int num2 = ((shippedOffKhz > 0) ? CurveDropAt(curve, shippedOffKhz) : null) ?? list.Max<(int, int)>(((int Khz, int Drop) s) => s.Drop);
		int num3 = Math.Max(15, mvFloor);
		int target = num2 - num3 * LevelExtraUnits(num);
		List<(int, int)> list2 = list.Where<(int, int)>(((int Khz, int Drop) s) => s.Drop <= target).ToList();
		if (list2.Count == 0)
		{
			return null;
		}
		int num4 = list2.Max<(int, int)>(((int Khz, int Drop) s) => s.Khz);
		return (shippedOffKhz > 0) ? Math.Min(num4, shippedOffKhz) : num4;
	}

	internal static List<TuneViolation> CheckInvariants(TuneSnapshot s)
	{
		List<TuneViolation> list = new List<TuneViolation>(4);
		if (!string.IsNullOrEmpty(s.CurveNv) && s.L3UvOffKhz > 0 && !s.IsOverdriveN)
		{
			(int, int, int, int, int) tuple = DeriveLevelValues(3, s.L3CoreKhz, s.L3UvOffKhz, s.L3AmdUvMv, s.CurveNv, s.IsOverdriveN, 0, 0, s.UvMvFloor, s.ClockGridKhz);
			(int, int, int, int, int) tuple2 = DeriveLevelValues(2, s.L3CoreKhz, s.L3UvOffKhz, s.L3AmdUvMv, s.CurveNv, s.IsOverdriveN, 0, 0, s.UvMvFloor, s.ClockGridKhz);
			(int, int, int, int, int) tuple3 = DeriveLevelValues(1, s.L3CoreKhz, s.L3UvOffKhz, s.L3AmdUvMv, s.CurveNv, s.IsOverdriveN, 0, 0, s.UvMvFloor, s.ClockGridKhz);
			int? num = CurveDropAt(s.CurveNv, tuple.Item2);
			int? num2 = CurveDropAt(s.CurveNv, tuple2.Item2);
			int? num3 = CurveDropAt(s.CurveNv, tuple3.Item2);
			if (!num.HasValue)
			{
				string rule = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aXJ();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKn());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKO());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKo());
				defaultInterpolatedStringHandler.AppendFormatted(s.CurveNv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				list.Add(new TuneViolation(rule, defaultInterpolatedStringHandler.ToStringAndClear()));
			}
			if (!num2.HasValue || !num3.HasValue)
			{
				string rule2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adp();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 6);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aef());
				defaultInterpolatedStringHandler2.AppendFormatted(tuple2.Item2 / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeG());
				string value;
				if (num2.HasValue)
				{
					int valueOrDefault = num2.GetValueOrDefault();
					value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + valueOrDefault + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz();
				}
				else
				{
					value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeg();
				}
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeH());
				defaultInterpolatedStringHandler2.AppendFormatted(tuple3.Item2 / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeG());
				string value2;
				if (num3.HasValue)
				{
					int valueOrDefault2 = num3.GetValueOrDefault();
					value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() + valueOrDefault2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz();
				}
				else
				{
					value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeg();
				}
				defaultInterpolatedStringHandler2.AppendFormatted(value2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKP());
				defaultInterpolatedStringHandler2.AppendFormatted(s.CurveNv);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKp());
				defaultInterpolatedStringHandler2.AppendFormatted(s.UvMvFloor);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
				list.Add(new TuneViolation(rule2, defaultInterpolatedStringHandler2.ToStringAndClear()));
			}
			if (tuple.Item2 < tuple2.Item2 || tuple2.Item2 < tuple3.Item2 || tuple3.Item2 <= 0 || tuple.Item1 < tuple2.Item1 || tuple2.Item1 < tuple3.Item1 || tuple3.Item1 <= 0)
			{
				string rule3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKQ();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(23, 6);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeN());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple.Item2 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple2.Item2 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple3.Item2 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aen());
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeO());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple.Item1 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple2.Item1 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler3.AppendFormatted(tuple3.Item1 / 1000);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				list.Add(new TuneViolation(rule3, defaultInterpolatedStringHandler3.ToStringAndClear()));
			}
		}
		if (!s.FanPinHeld && s.StockFanPct > 0f && s.EffFanPct > 0f && Math.Abs(s.EffFanPct - s.StockFanPct) >= 3f)
		{
			string rule4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adR();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(109, 3);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKq());
			defaultInterpolatedStringHandler4.AppendFormatted(s.StockFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKR());
			defaultInterpolatedStringHandler4.AppendFormatted(s.EffFanPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKr());
			defaultInterpolatedStringHandler4.AppendFormatted(Math.Abs(s.EffFanPct - s.StockFanPct), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKS());
			list.Add(new TuneViolation(rule4, defaultInterpolatedStringHandler4.ToStringAndClear()));
		}
		return list;
	}

	private void RunEndInvariantGuard(string tag)
	{
		AgentSettings settings = _settings.Settings;
		TuneSnapshot s = new TuneSnapshot(IsAmd && AmdGpuService.IsOverdriveN, settings.GpuTuneL3CoreKhz, settings.GpuTuneL3UvOffKhz, settings.GpuTuneL3AmdUvMv, settings.GpuTuneUvCurveNv, settings.GpuTuneUvMvFloor, 0, settings.GpuTuneFanPinHeld, settings.GpuTuneStockFanPct, settings.GpuTuneEffFanPct);
		List<TuneViolation> list;
		try
		{
			list = CheckInvariants(s);
		}
		catch (Exception ex)
		{
			LogService.Warn(tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKs() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUQ());
			return;
		}
		if (list.Count == 0)
		{
			LogService.Info(tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKT());
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (TuneViolation item in list)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
			defaultInterpolatedStringHandler.AppendFormatted(tag);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKt());
			defaultInterpolatedStringHandler.AppendFormatted(item.Rule);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKU());
			defaultInterpolatedStringHandler.AppendFormatted(item.Detail);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 2);
		defaultInterpolatedStringHandler.AppendFormatted(tag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
		defaultInterpolatedStringHandler.AppendFormatted(list.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKu());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKV());
	}

	internal static bool UvWalkDownSatisfied(string? curve, int shippedRefKhz, int mvFloor)
	{
		return NvUvOffsetForLevel(curve, 1, shippedRefKhz, mvFloor).HasValue;
	}

	internal static bool UvWalkDownNeeded(string? curve, int shippedRefKhz, int mvFloor)
	{
		if (shippedRefKhz > 30000)
		{
			return !UvWalkDownSatisfied(curve, shippedRefKhz, mvFloor);
		}
		return false;
	}

	internal static bool AmdEngineTableWriteAllowed(int level, bool isOverdriveN)
	{
		if (isOverdriveN)
		{
			return NormalizeLevel(level) != TuneLevel.MaxStability;
		}
		return true;
	}

	internal static int ApplySafetyMargin(int lastGoodKhz, int failedKhz, bool failedWasHang, int fatalKhz = 0, int level = 0)
	{
		return ApplySafetyMargin(lastGoodKhz, failedKhz, failedWasHang, fatalKhz, level, EngineTuning.Builtin.Margin);
	}

	internal static int ApplySafetyMargin(int lastGoodKhz, int failedKhz, bool failedWasHang, int fatalKhz, int level, EngineTuning.MarginT m)
	{
		if (lastGoodKhz <= 0)
		{
			return lastGoodKhz;
		}
		int num = LevelExtraClockBins(level);
		int num2 = ((failedKhz > 0 && failedWasHang) ? m.BinsHang : m.BinsBase) + num;
		int num3 = Math.Max(0, lastGoodKhz - num2 * 15000);
		if (fatalKhz > 0)
		{
			num3 = Math.Min(num3, Math.Max(0, fatalKhz - (m.BinsFatalCap + num) * 15000));
		}
		return num3;
	}

	internal static int UvDeepeningCeilingKhz(int maxScanKhz, int fatalKhz, int level = 0, int runBoundaryKhz = 0)
	{
		return UvDeepeningCeilingKhz(maxScanKhz, fatalKhz, level, runBoundaryKhz, EngineTuning.Builtin.Margin);
	}

	internal static int UvDeepeningCeilingKhz(int maxScanKhz, int fatalKhz, int level, int runBoundaryKhz, EngineTuning.MarginT m)
	{
		int num = LevelExtraClockBins(level);
		int num2 = maxScanKhz;
		if (fatalKhz > 0)
		{
			num2 = Math.Min(num2, Math.Max(0, fatalKhz - (m.BinsFatalCap + num) * 15000));
		}
		if (runBoundaryKhz > 0)
		{
			num2 = Math.Min(num2, Math.Max(0, runBoundaryKhz - (m.BinsBase + num) * 15000));
		}
		return num2;
	}

	internal static int? ClampedCeilingKhz(bool readOk, int reportedKhz, int askedKhz)
	{
		return ClockScanRules.ReadbackCeiling(readOk, reportedKhz, askedKhz);
	}

	private (bool Ok, int DeltaKhz) ReadCoreOffsetKhz()
	{
		try
		{
			(bool, int, int, int, bool, string) result = _helper.GpuClockGetAsync().GetAwaiter().GetResult();
			return (Ok: result.Item1, DeltaKhz: result.Item2);
		}
		catch
		{
			return (Ok: false, DeltaKhz: 0);
		}
	}

	internal static int UvDeepeningMarginKhz(int effOffsetKhz, int lastGoodKhz, int level = 0)
	{
		return UvDeepeningMarginKhz(effOffsetKhz, lastGoodKhz, level, EngineTuning.Builtin.Margin);
	}

	internal static int UvDeepeningMarginKhz(int effOffsetKhz, int lastGoodKhz, int level, EngineTuning.MarginT m)
	{
		if (effOffsetKhz <= lastGoodKhz)
		{
			return effOffsetKhz;
		}
		return Math.Max(lastGoodKhz, effOffsetKhz - (m.BinsBase + LevelExtraClockBins(level)) * 15000);
	}

	internal static int AmdCoreMarginMhz(int bestDeltaMhz, int fatalMhz = 0, int level = 0)
	{
		return AmdCoreMarginMhz(bestDeltaMhz, fatalMhz, level, EngineTuning.Builtin.Margin);
	}

	internal static int AmdCoreMarginMhz(int bestDeltaMhz, int fatalMhz, int level, EngineTuning.MarginT m)
	{
		if (bestDeltaMhz <= 0)
		{
			return 0;
		}
		int num = LevelExtraClockBins(level);
		int num2 = 15;
		int num3 = Math.Max(0, bestDeltaMhz - (m.BinsBase + num) * num2);
		if (fatalMhz > 0)
		{
			num3 = Math.Min(num3, Math.Max(0, fatalMhz - (m.BinsFatalCap + num) * num2));
		}
		return num3;
	}

	internal static (int CapMv, int MarginMv) AmdUvCapFor(int lastGoodDeltaMv, bool mechanismFloor, int stepMv, int level = 0)
	{
		if (lastGoodDeltaMv >= 0)
		{
			return (CapMv: 0, MarginMv: 0);
		}
		int num = (((!mechanismFloor) ? 2 : 0) + LevelExtraUnits(level)) * stepMv;
		return (CapMv: Math.Min(0, lastGoodDeltaMv + num), MarginMv: num);
	}

	internal static double AmdCoolPerfFloorPct(int coolPowerPct, EngineTuning? tuning = null)
	{
		EngineTuning.AmdT amd = (tuning ?? EngineTuning.Builtin).Amd;
		if (coolPowerPct >= 0)
		{
			return amd.ClockCoolPerfFloorPct;
		}
		return amd.PowerCoolPerfFloorPct;
	}

	internal static bool UvCapAboveAdaptive(float? stockMv, float? capMeasuredMv)
	{
		if (stockMv.HasValue)
		{
			float valueOrDefault = stockMv.GetValueOrDefault();
			if (capMeasuredMv.HasValue)
			{
				return capMeasuredMv.GetValueOrDefault() >= valueOrDefault;
			}
		}
		return false;
	}

	internal static float? UvCurveMeasuredMv(string? curve, int dmv)
	{
		if (string.IsNullOrEmpty(curve))
		{
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string[] array = curve.Split(';', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 6 && int.TryParse(array2[0], NumberStyles.Integer, invariantCulture, out var result) && result == dmv)
			{
				if (!float.TryParse(array2[5], NumberStyles.Float, invariantCulture, out var result2) || result2 <= 0f)
				{
					return null;
				}
				return result2;
			}
		}
		return null;
	}

	private HardVerdict ConfirmHard(string label, double floorScore, string golden, IProgress<string> progress, CancellationToken ct)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (floorScore <= 0.0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKv());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKW());
			defaultInterpolatedStringHandler.AppendFormatted(floorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKw());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKX());
		defaultInterpolatedStringHandler.AppendFormatted(40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKx());
		progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKY() + label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKy());
		defaultInterpolatedStringHandler.AppendFormatted(label);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(40);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKZ());
		defaultInterpolatedStringHandler.AppendFormatted(2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dKz());
		defaultInterpolatedStringHandler.AppendFormatted(12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkA());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (!(floorScore > 0.0))
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dka());
			defaultInterpolatedStringHandler.AppendFormatted(floorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Info(text + text2);
		string journalWhy = _journalWhy;
		JournalPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkB() + label);
		var (num, text3, loadStats) = BenchSampled(40, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		JournalPhase(journalWhy);
		if (ct.IsCancellationRequested)
		{
			return new HardVerdict(Ok: false, Died: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG(), num, text3, loadStats);
		}
		if (num <= 0.0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkC());
			defaultInterpolatedStringHandler.AppendFormatted(40);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkc());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendFormatted(40);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkD());
			return new HardVerdict(Ok: false, Died: true, defaultInterpolatedStringHandler.ToStringAndClear(), 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), loadStats);
		}
		if (golden.Length > 0 && text3.Length > 0 && text3 != golden)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkd());
			defaultInterpolatedStringHandler.AppendFormatted(text3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return new HardVerdict(Ok: false, Died: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkE(), num, text3, loadStats);
		}
		if (floorScore > 0.0 && num < floorScore)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb());
			defaultInterpolatedStringHandler.AppendFormatted(label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dke());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkF());
			defaultInterpolatedStringHandler.AppendFormatted(floorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkf());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgY());
			defaultInterpolatedStringHandler.AppendFormatted(floorScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			return new HardVerdict(Ok: false, Died: false, defaultInterpolatedStringHandler.ToStringAndClear(), num, text3, loadStats);
		}
		for (int i = 1; i <= 2; i++)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkG());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmB());
			defaultInterpolatedStringHandler.AppendFormatted(2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkg());
			progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
			var (num2, text4) = BenchBurst(12, ct);
			if (ct.IsCancellationRequested)
			{
				return new HardVerdict(Ok: false, Died: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG(), num, text3, loadStats);
			}
			if (num2 <= 0.0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb());
				defaultInterpolatedStringHandler.AppendFormatted(label);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkH());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkh());
				return new HardVerdict(Ok: false, Died: true, defaultInterpolatedStringHandler.ToStringAndClear(), num, text3, loadStats);
			}
			if (golden.Length > 0 && text4.Length > 0 && text4 != golden)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkb());
				defaultInterpolatedStringHandler.AppendFormatted(label);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkH());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkI());
				defaultInterpolatedStringHandler.AppendFormatted(text4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cpt());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dki());
				return new HardVerdict(Ok: false, Died: false, defaultInterpolatedStringHandler.ToStringAndClear(), num, text3, loadStats);
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkJ());
		defaultInterpolatedStringHandler.AppendFormatted(label);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkj());
		defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkK());
		defaultInterpolatedStringHandler.AppendFormatted(loadStats.Brief());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return new HardVerdict(Ok: true, Died: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkk(), num, text3, loadStats);
	}

	private int CoreFatalKhz()
	{
		AgentSettings settings = _settings.Settings;
		string currentHwSignature = CurrentHwSignature;
		bool currentIdentityKnown = CurrentIdentityKnown;
		int num = BoundaryMemory.Remembered(settings.GpuTuneCoreFatalKhz, settings.GpuTuneCoreFatalSig, currentHwSignature, currentIdentityKnown);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num > 0)
		{
			if (GpuIdentity.ShouldRekey(settings.GpuTuneCoreFatalSig, currentHwSignature, currentIdentityKnown))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkL());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkl());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCoreFatalSig);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
				defaultInterpolatedStringHandler.AppendFormatted(currentHwSignature);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				settings.GpuTuneCoreFatalSig = currentHwSignature;
				_settings.Save(durable: true);
			}
			return num;
		}
		if (settings.GpuTuneCoreFatalKhz <= 0)
		{
			return 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkM());
		defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCoreFatalKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkm());
		defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCoreFatalSig);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
		defaultInterpolatedStringHandler.AppendFormatted(currentHwSignature);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		settings.GpuTuneCoreFatalKhz = 0;
		settings.GpuTuneCoreFatalSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_settings.Save();
		return 0;
	}

	private string MemoryKeyNow(string fieldSig)
	{
		return GpuIdentity.MemoryKey(CurrentHwSignature, CurrentIdentityKnown, _settings.Settings.GpuTuneAttemptSig, fieldSig, _settings.Settings.GpuTuneHwSignature);
	}

	private int CoreAnchorKhz()
	{
		AgentSettings settings = _settings.Settings;
		string currentHwSignature = CurrentHwSignature;
		bool currentIdentityKnown = CurrentIdentityKnown;
		int num = BoundaryMemory.Remembered(settings.GpuTuneCoreAnchorKhz, settings.GpuTuneCoreAnchorSig, currentHwSignature, currentIdentityKnown);
		if (num > 0)
		{
			if (GpuIdentity.ShouldRekey(settings.GpuTuneCoreAnchorSig, currentHwSignature, currentIdentityKnown))
			{
				settings.GpuTuneCoreAnchorSig = currentHwSignature;
				_settings.Save(durable: true);
			}
			return num;
		}
		if (settings.GpuTuneCoreAnchorKhz != 0 || settings.GpuTuneCoreAnchorSig.Length > 0)
		{
			settings.GpuTuneCoreAnchorKhz = 0;
			settings.GpuTuneCoreAnchorSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			_settings.Save();
		}
		return 0;
	}

	private void RecordCoreAnchor(int khz, string how)
	{
		if (khz > 0)
		{
			int num = CoreAnchorKhz();
			if (BoundaryMemory.MergeAnchor(num, khz) != num || num <= 0)
			{
				_settings.Settings.GpuTuneCoreAnchorKhz = khz;
				_settings.Settings.GpuTuneCoreAnchorSig = MemoryKeyNow(_settings.Settings.GpuTuneCoreAnchorSig);
				_settings.Save();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkN());
				defaultInterpolatedStringHandler.AppendFormatted(khz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
				defaultInterpolatedStringHandler.AppendFormatted(how);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkn());
			}
		}
	}

	private RunEntryLatch EnterRun()
	{
		JudgeAdoptedFileBeforeRun();
		AgentSettings settings = _settings.Settings;
		return new RunEntryLatch(settings.GpuTuneInProgress, settings.GpuTuneInProgressMem, _settings.SwapGeneration);
	}

	private RunEntryLatch JudgeSwapDuringRun(RunEntryLatch entry)
	{
		if (_settings.SwapGeneration == entry.SwapGen)
		{
			return entry;
		}
		JudgeAdoptedFileBeforeRun();
		return LatchTakenAcrossSwap(entry);
	}

	private RunEntryLatch LatchTakenAcrossSwap(RunEntryLatch entry)
	{
		int swapGeneration = _settings.SwapGeneration;
		AgentSettingsService.AdoptedFile fileAtSwap = _settings.FileAtSwap;
		var (core, mem) = RunLatchAcrossSwap(entry.Core, entry.Mem, swapGeneration != entry.SwapGen, fileAtSwap.InProgress, fileAtSwap.InProgressMem);
		return new RunEntryLatch(core, mem, swapGeneration);
	}

	private void WriteMemRunFlags(RunEntryLatch latch)
	{
		_settings.Settings.GpuTuneInProgressMem = MemRunFlag(latch.Core, latch.Mem);
		_settings.Settings.GpuTuneInProgress = true;
		_settings.Settings.GpuTuneAttemptSig = CurrentHwSignature;
		_settings.Settings.GpuTuneSweepDeferred = false;
		_settings.Save();
	}

	private RunEntryLatch EnterMemRun()
	{
		RunEntryLatch runEntryLatch = EnterRun();
		WriteMemRunFlags(runEntryLatch);
		RunEntryLatch runEntryLatch2 = JudgeSwapDuringRun(runEntryLatch);
		if (runEntryLatch2.SwapGen != runEntryLatch.SwapGen)
		{
			WriteMemRunFlags(runEntryLatch2);
		}
		return runEntryLatch2;
	}

	private (bool Core, bool Mem) MemRunExitAcrossSwap(RunEntryLatch entry)
	{
		RunEntryLatch runEntryLatch = LatchTakenAcrossSwap(entry);
		return MemRunExitFlags(runEntryLatch.Core, runEntryLatch.Mem);
	}

	private Dictionary<string, object?> TakeRunSnapshot(bool mem)
	{
		_runSnapshotMem = mem;
		_runSwapGen = _settings.SwapGeneration;
		Dictionary<string, object> dictionary = (_runSnapshot = AgentSettingsProjection.CaptureRunResults(_settings.Settings, mem));
		_settings.Settings.GpuTuneRunSnapshot = AgentSettingsProjection.SerializeSnapshot(dictionary);
		return dictionary;
	}

	private (AdoptedFileVerdict Verdict, string Snapshot) TakeAdoptedVerdict()
	{
		int swapGeneration = _settings.SwapGeneration;
		if (swapGeneration == 0 || swapGeneration == _adoptedJudgedGen)
		{
			return (Verdict: default(AdoptedFileVerdict), Snapshot: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		_adoptedJudgedGen = swapGeneration;
		AgentSettingsService.AdoptedFile fileAtSwap = _settings.FileAtSwap;
		return (Verdict: JudgeAdoptedFile(fileAtSwap.InProgress, fileAtSwap.RunSnapshot, RunMarkerService.Previous, fileAtSwap.CoreAttemptKhz), Snapshot: fileAtSwap.RunSnapshot);
	}

	private void JudgeAdoptedFileBeforeRun()
	{
		var (adoptedFileVerdict, json) = TakeAdoptedVerdict();
		if (adoptedFileVerdict.KeepDiskSnapshot)
		{
			AgentSettings settings = _settings.Settings;
			int value = AgentSettingsProjection.RestoreSnapshotJson(settings, json);
			settings.GpuTuneRunSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			if (adoptedFileVerdict.RecordCoreFatalKhz > 0)
			{
				RecordCoreFatal(adoptedFileVerdict.RecordCoreFatalKhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkO());
			}
			_settings.Save(durable: true);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(193, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dko());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkP());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkp());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkQ());
		}
	}

	private void ReSnapshotOnSwap()
	{
		if (_runSnapshot == null)
		{
			return;
		}
		int swapGeneration = _settings.SwapGeneration;
		if (swapGeneration == _runSwapGen)
		{
			return;
		}
		_runSwapGen = swapGeneration;
		var (adoptedFileVerdict, text) = TakeAdoptedVerdict();
		if (adoptedFileVerdict.KeepDiskSnapshot)
		{
			string[] array = AgentSettingsProjection.RestoreSnapshotOutsideAxis(_settings.Settings, text, _runSnapshotMem);
			_runSnapshot = AgentSettingsProjection.DeserializeRunSnapshot(_settings.Settings, text, _runSnapshotMem);
			_settings.Settings.GpuTuneRunSnapshot = text;
			if (adoptedFileVerdict.RecordCoreFatalKhz > 0)
			{
				RecordCoreFatal(adoptedFileVerdict.RecordCoreFatalKhz, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkq(), clearAttempt: false);
			}
			_settings.Save(durable: true);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkR() + ((array.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkr() + array.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkS() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())));
		}
		else
		{
			Dictionary<string, object?>? obj = _settings.RunResultsAtSwap(_runSnapshotMem) ?? AgentSettingsProjection.CaptureRunResults(_settings.Settings, _runSnapshotMem);
			Dictionary<string, object> dictionary = obj;
			_runSnapshot = obj;
			Dictionary<string, object> snapshot = dictionary;
			_settings.Settings.GpuTuneRunSnapshot = AgentSettingsProjection.SerializeSnapshot(snapshot);
			_settings.Save(durable: true);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dks());
		}
	}

	private void MarkCoreAttempt(int khz)
	{
		_settings.Settings.GpuTuneCoreAttemptKhz = khz;
		_settings.Save(durable: true);
		ReSnapshotOnSwap();
	}

	private void ClearCoreAttempt()
	{
		if (_settings.Settings.GpuTuneCoreAttemptKhz != 0)
		{
			_settings.Settings.GpuTuneCoreAttemptKhz = 0;
			_settings.Save(durable: true);
		}
	}

	private void MarkPowerOpenAttempt()
	{
		if (!_settings.Settings.GpuTunePowerOpenAttempt)
		{
			_settings.Settings.GpuTunePowerOpenAttempt = true;
			_settings.Save(durable: true);
		}
	}

	private void ClearPowerOpenAttempt()
	{
		if (_settings.Settings.GpuTunePowerOpenAttempt)
		{
			_settings.Settings.GpuTunePowerOpenAttempt = false;
			_settings.Save(durable: true);
		}
	}

	internal bool PowerOpenIsFatalHere()
	{
		string gpuTunePowerOpenFatalSig = _settings.Settings.GpuTunePowerOpenFatalSig;
		if (gpuTunePowerOpenFatalSig.Length > 0)
		{
			return GpuIdentity.MemoryApplies(gpuTunePowerOpenFatalSig, CurrentHwSignature, CurrentIdentityKnown);
		}
		return false;
	}

	private void RecordCoreFatal(int khz, string how, bool clearAttempt = true)
	{
		if (khz > 0)
		{
			AgentSettings settings = _settings.Settings;
			string text = MemoryKeyNow(settings.GpuTuneCoreFatalSig);
			int prevKhz = BoundaryMemory.Remembered(settings.GpuTuneCoreFatalKhz, settings.GpuTuneCoreFatalSig, text, GpuIdentity.Known(text));
			settings.GpuTuneCoreFatalKhz = BoundaryMemory.MergeFatal(prevKhz, khz);
			settings.GpuTuneCoreFatalSig = text;
			Volatile.Write(ref _runRemembered, value: true);
			if (clearAttempt)
			{
				settings.GpuTuneCoreAttemptKhz = 0;
			}
			_settings.Save(durable: true);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkT());
			defaultInterpolatedStringHandler.AppendFormatted(khz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
			defaultInterpolatedStringHandler.AppendFormatted(how);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkU());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCoreFatalKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dku());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private int ClampToCoreFatal(int maxScanKhz)
	{
		int num = CoreFatalKhz();
		int num2 = BoundaryMemory.ClampCeiling(maxScanKhz, num, ScanStepKhz);
		if (num2 == maxScanKhz)
		{
			return maxScanKhz;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkV());
		defaultInterpolatedStringHandler.AppendFormatted(maxScanKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkv());
		defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSo());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkW());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return num2;
	}

	private (int Cur, int Min, int Def) ReadPowerRangePcm()
	{
		try
		{
			var (flag, item, item2, num, _) = _helper.GpuPowerGetAsync().GetAwaiter().GetResult();
			if (flag && num > 0)
			{
				return (Cur: item, Min: item2, Def: num);
			}
		}
		catch
		{
		}
		string[] array = WorkerRunner.Run(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkw(), 15000)?.Split(' ');
		if (array != null && array.Length >= 3 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && int.TryParse(array[2], out var result3) && result3 > 0)
		{
			return (Cur: result, Min: result2, Def: result3);
		}
		return (Cur: 0, Min: 0, Def: 0);
	}

	private bool RaiseFanIfNearBrake(float? edgeC, float? hotC)
	{
		GpuFanCurveService.FanHold activeHold = _activeHold;
		if (activeHold == null || !activeHold.Pinned || _pinBroken)
		{
			return false;
		}
		if (!WarmUpRules.NearBrake(edgeC, hotC, ThermalBrakeEdgeC, ThermalBrakeHotspotC, ThermalHeadroomC))
		{
			return false;
		}
		int num = WarmUpRules.NextFanPct(activeHold.Pct, FanEscalationStepPct, 85);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num <= activeHold.Pct)
		{
			if (Interlocked.Exchange(ref _fanCeilingWarned, 1) == 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(108, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkX());
				defaultInterpolatedStringHandler.AppendFormatted(Fx(edgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkx());
				defaultInterpolatedStringHandler.AppendFormatted(Fx(hotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkY());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dky());
				defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkZ());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return false;
		}
		if (!activeHold.RaiseToAsync(num).GetAwaiter().GetResult())
		{
			return false;
		}
		_fanEscalated = true;
		FanCondition = activeHold.Describe();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(121, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkz());
		defaultInterpolatedStringHandler.AppendFormatted(Fx(edgeC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkx());
		defaultInterpolatedStringHandler.AppendFormatted(Fx(hotC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLA());
		defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLa());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return true;
	}

	private bool TryThermalRecovery(IProgress<string> progress, Func<float?>? edge, Func<float?>? hotspot, string why, CancellationToken ct)
	{
		if (_brakeRetried || ct.IsCancellationRequested)
		{
			return false;
		}
		_brakeRetried = true;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLB());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLb());
		defaultInterpolatedStringHandler.AppendFormatted(FanCondition);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLC());
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < TimeSpan.FromSeconds(60.0) && !ct.IsCancellationRequested)
		{
			Thread.Sleep(3000);
			float? num = edge?.Invoke();
			float? num2 = hotspot?.Invoke();
			if (ThermalRules.Recovered(num, num2, EngineTuning.Builtin.Therm))
			{
				_lastBenchStats = null;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLc());
				defaultInterpolatedStringHandler.AppendFormatted(Fx(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dkx());
				defaultInterpolatedStringHandler.AppendFormatted(Fx(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLD());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLd());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLE());
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLe());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		return false;
	}

	private string BrakeStopNote()
	{
		GpuFanCurveService.FanHold activeHold = _activeHold;
		if (activeHold == null || !activeHold.Pinned)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLF();
		}
		if (!_fanEscalated && activeHold.Pct < 85)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLf();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLG();
	}

	internal static (float? BaseP, float? BaseT, string Basis) MaxCoolBasis(float? coolP, float? coolT, float? stockP, float? stockT)
	{
		if (!coolP.HasValue && !coolT.HasValue)
		{
			return (BaseP: stockP, BaseT: stockT, Basis: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayl());
		}
		return (BaseP: coolP, BaseT: coolT, Basis: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHu());
	}

	private static string Fx(float? v, string fmt = "0.#")
	{
		if (!v.HasValue)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
		return v.GetValueOrDefault().ToString(fmt);
	}

	private static string Fx(double? v, string fmt = "0.#")
	{
		if (!v.HasValue)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
		return v.GetValueOrDefault().ToString(fmt);
	}

	internal static int NormalizePowerPct(int driverMax)
	{
		return (int)Math.Round((driverMax > 50) ? ((double)driverMax - 100.0) : ((double)driverMax));
	}

	internal static int DecidePerfPowerPct(PowerCapDecisionInput x)
	{
		int num = NormalizePowerPct(x.DriverMaxPct);
		if (num <= 0)
		{
			return 0;
		}
		if (!x.BenchUsable || x.PlMaxScore <= 0.0)
		{
			return num;
		}
		if (x.StockPowerScore * x.ScoreGainFactor >= x.PlMaxScore || !x.FanAuthority)
		{
			return 0;
		}
		return num;
	}

	internal static (string Outcome, string? Note) JudgeOutcome(TuneJudgeInput x)
	{
		bool flag = x.MeasuredUvMv > 0 || x.AmdUvDeltaMv < 0 || x.EffLockMhz > 0 || x.EffCapPcm > 0 || x.AmdCoolDeltaMhz < 0 || x.AmdCoolPowerPct < 0;
		float? powerStockW = x.PowerStockW;
		float? num;
		float? powerEffW;
		if (powerStockW.HasValue)
		{
			float valueOrDefault = powerStockW.GetValueOrDefault();
			if (valueOrDefault > 0f)
			{
				powerEffW = x.PowerEffW;
				if (powerEffW.HasValue)
				{
					float valueOrDefault2 = powerEffW.GetValueOrDefault();
					if (valueOrDefault2 > 0f)
					{
						num = valueOrDefault2 - valueOrDefault;
						goto IL_00fe;
					}
				}
			}
		}
		num = null;
		goto IL_00fe;
		IL_0165:
		int num2;
		bool flag2 = (byte)num2 != 0;
		float? num3;
		int num4 = ((num3.HasValue && (double)num3.GetValueOrDefault() >= x.PowerFloorW) ? 1 : 0);
		bool flag3 = (byte)num4 != 0;
		float? num5;
		int num6 = ((num5.HasValue && (double)num5.GetValueOrDefault() >= x.TempFloorC) ? 1 : 0);
		bool flag4 = (byte)num6 != 0;
		bool flag5 = x.IsAmd && x.AmdUvDeltaMv < 0 && x.AmdUvGainPct >= 2.0;
		bool flag6 = x.OffsetKhz > 0;
		bool flag7;
		if ((flag && (flag7 || flag2 || flag5)) || x.MaxCoolSaved)
		{
			return (Outcome: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayc(), Note: null);
		}
		if (flag && (flag3 || flag4))
		{
			return (Outcome: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayD(), Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLg());
		}
		if (flag6)
		{
			return (Outcome: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayE(), Note: flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLh() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLH());
		}
		if (flag)
		{
			return (Outcome: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayF(), Note: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLI());
		}
		return (Outcome: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayI(), Note: null);
		IL_00fe:
		num3 = num;
		powerEffW = x.TempStockC;
		float? num7;
		if (powerEffW.HasValue)
		{
			float valueOrDefault3 = powerEffW.GetValueOrDefault();
			if (valueOrDefault3 > 0f)
			{
				powerStockW = x.TempEffC;
				if (powerStockW.HasValue)
				{
					float valueOrDefault4 = powerStockW.GetValueOrDefault();
					if (valueOrDefault4 > 0f)
					{
						num7 = valueOrDefault4 - valueOrDefault3;
						goto IL_0277;
					}
				}
			}
		}
		num7 = null;
		goto IL_0277;
		IL_009e:
		float? num8;
		float? num9 = num8;
		if (num5.HasValue)
		{
			float valueOrDefault5 = num5.GetValueOrDefault();
			if ((double)(0f - valueOrDefault5) >= x.TempFloorC)
			{
				num2 = 1;
				goto IL_0165;
			}
		}
		if (num9.HasValue)
		{
			float valueOrDefault6 = num9.GetValueOrDefault();
			num2 = (((double)(0f - valueOrDefault6) >= x.TempFloorC) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		goto IL_0165;
		IL_0277:
		num5 = num7;
		int num10;
		if (num3.HasValue)
		{
			float valueOrDefault7 = num3.GetValueOrDefault();
			num10 = (((double)(0f - valueOrDefault7) >= x.PowerFloorW) ? 1 : 0);
		}
		else
		{
			num10 = 0;
		}
		flag7 = (byte)num10 != 0;
		powerStockW = x.HotStockC;
		if (powerStockW.HasValue)
		{
			float valueOrDefault8 = powerStockW.GetValueOrDefault();
			if (valueOrDefault8 > 0f)
			{
				powerEffW = x.HotEffC;
				if (powerEffW.HasValue)
				{
					float valueOrDefault9 = powerEffW.GetValueOrDefault();
					if (valueOrDefault9 > 0f)
					{
						num8 = valueOrDefault9 - valueOrDefault8;
						goto IL_009e;
					}
				}
			}
		}
		num8 = null;
		goto IL_009e;
	}

	internal static string? IdentityBlockReason()
	{
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		if (!currentIdentity.Held)
		{
			return null;
		}
		GpuIdentityWatch.WatchView view = GpuIdentityWatch.View;
		string text = GpuIdentityWatch.PhaseNow();
		string[] array = new string[5];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLi());
		defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Signature);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLJ());
		defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		ref string reference = ref array[1];
		object obj = (((object)view != null) ? (view.FreshKnown ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLK() + view.FreshSig + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLj() + view.FreshWhy)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLk());
		reference = (string)obj;
		array[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLL();
		array[3] = text;
		array[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		GpuIdentityWatch.WarnOncePerBoot(string.Concat(array));
		return GpuIdentityWatch.RefusalText(text, currentIdentity.Why, currentIdentity.VendorDriverListed);
	}

	internal static string IdentityEvidence()
	{
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLl());
		defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.State.ToString().ToLowerInvariant());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DiD());
		defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Signature);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
		defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.IdentityEvidence());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public async Task<string?> BlockReasonAsync(bool readOnly = false, bool mem = false)
	{
		LastCorePressRetries = false;
		if (IsRunning || RuntimeStatus.TuneRunning)
		{
			return Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gca(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcB());
		}
		if (RuntimeStatus.BenchmarkRunning)
		{
			return Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcC());
		}
		string text = IdentityBlockReason();
		if (text != null)
		{
			return text;
		}
		if (_gameTracker.IsGameActive)
		{
			return Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcD() + _gameTracker.ActiveGameExeName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
		}
		IReadOnlyList<string> readOnlyList = TuningConflictService.BlockingRunning();
		if (readOnlyList.Count > 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcd() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), readOnlyList));
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), readOnlyList) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcE();
		}
		if (IsAmd)
		{
			bool flag = !AmdGpuService.Available;
			if (flag)
			{
				bool flag2 = readOnly;
				if (!flag2)
				{
					flag2 = !(await Task.Run((Func<bool>)AmdGpuService.TryRecoverAvailability));
				}
				flag = flag2;
			}
			if (flag)
			{
				string text2 = NativeBlock();
				if (text2 != null)
				{
					return text2;
				}
				return AmdGpuService.WasEverReady ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gce();
			}
			if (mem)
			{
				if ((object)AmdGpuService.RangeOf(8) == null)
				{
					return NativeBlock() ?? Refuse(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcG());
				}
				string text3 = await AmdMemPreflightAsync(() => AmdForeignLeverBlock(readOnly, memRun: true), readOnly, async delegate
				{
					string obj = await Task.Run(() => AmdMemPreflightProbe(AmdGpuService.CurrentOf, AmdGpuService.RangeOf, AmdGpuService.LeverIsOffset, AmdGpuService.DriftToleranceOf, AmdGpuService.StepOf, LeverIo.AmdSetVramFmaxDeltaMhz, AmdMemProbeResetClock, () => AmdGpuService.LastWriteError, TuningConflictService.UserHint));
					if (obj != null)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gis() + TuningConflictService.LogSuffix());
					}
					return obj;
				});
				return NativeBlock() ?? text3;
			}
			if (!AmdGpuService.SupportsCoreClock)
			{
				return NativeBlock() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcf();
			}
			string foreignBlock = AmdForeignLeverBlock(readOnly);
			string text4 = NativeBlock();
			if (text4 != null)
			{
				return text4;
			}
			if (foreignBlock != null)
			{
				return foreignBlock;
			}
			bool flag3 = (readOnly ? AmdGpuService.WriteSupported : (await Task.Run(() => AmdGpuService.CanWrite(force: true, userInitiated: true))));
			flag = flag3;
			bool anyWritable = flag;
			int[] array = new int[3] { 0, 37, 9 };
			int[] blocked = array.Where((int id) => !AmdGpuService.LeverWritable(id)).ToArray();
			string text5 = NativeBlock();
			if (text5 != null)
			{
				return text5;
			}
			AmdCoreGateVerdict amdCoreGateVerdict = AmdCoreWriteGate(anyWritable, array, blocked, AmdGpuService.IsRdna1Name(GpuInfo.PrimaryDescription), AmdGpuService.ProbeOutcomeOf, AmdGpuService.LastWriteError, TuningConflictService.UserHint);
			LastCorePressRetries = readOnly && amdCoreGateVerdict.PressRetries;
			if (amdCoreGateVerdict.Evidence.Length > 0)
			{
				CapMatrix.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcg(), (amdCoreGateVerdict.Block == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), amdCoreGateVerdict.Evidence);
				if (amdCoreGateVerdict.Block == null)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gch() + amdCoreGateVerdict.Evidence);
				}
				else
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcI() + amdCoreGateVerdict.Evidence + (amdCoreGateVerdict.DriverRefused ? TuningConflictService.LogSuffix() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gci()));
				}
			}
			string block = amdCoreGateVerdict.Block;
			if (block != null)
			{
				return block;
			}
			return NativeBlock() ?? foreignBlock;
		}
		if (!GpuInfo.HasNvidia)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcJ();
		}
		var (flag4, num, _, _, flag5, text6) = await _helper.GpuClockGetAsync();
		if (!flag4)
		{
			CapMatrix.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), text6 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcK());
			return await ClockQueryBlockReasonAsync(text6);
		}
		LastClockQueryFail = null;
		if (!flag5)
		{
			CapMatrix.Record(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gck());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcL();
		}
		AgentSettings s2 = _settings.Settings;
		if (LeverIsForeign(num, 15000, new int[3] { s2.GpuTuneOffsetKhz, s2.GpuTuneEffOffsetKhz, s2.GpuTuneMaxCoolOffsetKhz }))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcl());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcM());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcm());
			defaultInterpolatedStringHandler.AppendFormatted(s2.GpuTuneOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(s2.GpuTuneEffOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(s2.GpuTuneMaxCoolOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcN());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcn());
			defaultInterpolatedStringHandler.AppendFormatted(15);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + TuningConflictService.LogSuffix());
			return ForeignOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOi(), Math.Abs(num) / 1000, pressAgainResets: false);
		}
		var (flag6, num2, _, _, _, _) = await _helper.GpuMemClockGetAsync();
		if (flag6 && MemDebtSaysOurs(isAmd: false, num2))
		{
			return null;
		}
		if (flag6 && LeverIsForeign(num2, 50000, new int[1] { s2.GpuTuneMemOffsetKhz }))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2;
			if (!readOnly)
			{
				GpuTuneService gpuTuneService = this;
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq());
				defaultInterpolatedStringHandler2.AppendFormatted(num2);
				string key = defaultInterpolatedStringHandler2.ToStringAndClear();
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(num2 / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				if (gpuTuneService.MemPressedAgain(key, defaultInterpolatedStringHandler2.ToStringAndClear()))
				{
					return null;
				}
			}
			defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(85, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcO());
			defaultInterpolatedStringHandler2.AppendFormatted(num2 / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcM());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcm());
			defaultInterpolatedStringHandler2.AppendFormatted(s2.GpuTuneMemOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gco());
			defaultInterpolatedStringHandler2.AppendFormatted(50);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + TuningConflictService.LogSuffix());
			return ForeignOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOR(), Math.Abs(num2) / 1000);
		}
		_memForeignTold = null;
		return null;
		string? NativeBlock()
		{
			MeasurementFailure lastFailure = AmdIoSession.LastFailure;
			if (!lastFailure.Present)
			{
				return null;
			}
			LastMeasurementFailure = lastFailure;
			LastStopNote = MeasurementStopText(lastFailure);
			return LastStopNote;
		}
		static string Refuse(string fa, string evidence)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpX() + evidence);
			return fa;
		}
	}

	private async Task<bool> OpenNvidiaSessionMarkerAsync(IProgress<string> progress)
	{
		bool flag = IsAmd;
		if (!flag)
		{
			flag = await Task.Run((Func<bool>)NvidiaCalibrationRecovery.Current.OpenSessionMarker);
		}
		if (flag)
		{
			return true;
		}
		LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcy();
		progress.Report(LastStopNote);
		Volatile.Write(ref _running, 0);
		return false;
	}

	private void BeginNvidiaCalibration(bool memoryOnly)
	{
		if (!IsAmd)
		{
			NvidiaCalibrationRecovery current = NvidiaCalibrationRecovery.Current;
			if (!current.TryBegin(memoryOnly))
			{
				throw new MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLM()));
			}
			_nvRecovery = current;
		}
	}

	private Task RestoreNvidiaCalibrationAsync()
	{
		return Task.Run(delegate
		{
			NvidiaCalibrationRecovery nvRecovery = _nvRecovery;
			if (nvRecovery == null || nvRecovery.Restore())
			{
				return;
			}
			throw new MeasurementUnavailableException(nvRecovery.LastFailure.Present ? nvRecovery.LastFailure : new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpx()));
		});
	}

	private void EndNvidiaCalibration(bool markerCleared)
	{
		_nvRecovery?.End(markerCleared);
		_nvRecovery = null;
	}

	private async Task<string?> ProbeOffsetRoundTripAsync(bool mem)
	{
		string lever = (mem ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcj());
		var (flag, c0, num, num2, flag2, text) = await Get().ConfigureAwait(continueOnCapturedContext: false);
		if (!flag)
		{
			CapMatrix.Record(lever, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcz());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDA();
		}
		if (!flag2)
		{
			CapMatrix.Record(lever, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gck());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcL();
		}
		int num3 = (mem ? 50000 : 15000);
		int target = ((c0 + num3 > num2) ? ((c0 - num3 >= num) ? (c0 - num3) : c0) : (c0 + num3));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (target == c0)
		{
			GpuCapabilityMatrix capMatrix = CapMatrix;
			string status = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nu();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDa());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDB());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			capMatrix.Record(lever, status, defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDb();
		}
		if (!(await Set(target).ConfigureAwait(continueOnCapturedContext: false)))
		{
			GpuCapabilityMatrix capMatrix2 = CapMatrix;
			string status2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDC());
			defaultInterpolatedStringHandler.AppendFormatted(target);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDc());
			capMatrix2.Record(lever, status2, defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDD();
		}
		var (flag3, c1, _, _, _, _) = await Get().ConfigureAwait(continueOnCapturedContext: false);
		if (!flag3 || !ProbeReadbackAccepted(c0, target, c1))
		{
			await Set(c0).ConfigureAwait(continueOnCapturedContext: false);
			GpuCapabilityMatrix capMatrix3 = CapMatrix;
			string status3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDd());
			defaultInterpolatedStringHandler.AppendFormatted(c1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDE());
			defaultInterpolatedStringHandler.AppendFormatted(target);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDe());
			capMatrix3.Record(lever, status3, defaultInterpolatedStringHandler.ToStringAndClear());
			return GpuInfo.IsLaptop ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDF();
		}
		bool restored = await Set(c0).ConfigureAwait(continueOnCapturedContext: false);
		if (!restored)
		{
			restored = await Set(c0).ConfigureAwait(continueOnCapturedContext: false);
		}
		int item = (await Get().ConfigureAwait(continueOnCapturedContext: false)).Item2;
		if (!restored || !ProbeReadbackAccepted(c1, c0, item))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDG());
			defaultInterpolatedStringHandler.AppendFormatted(c0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDg());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDH());
			defaultInterpolatedStringHandler.AppendFormatted(lever);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			GpuCapabilityMatrix capMatrix4 = CapMatrix;
			string status4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDh());
			defaultInterpolatedStringHandler.AppendFormatted(c0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDg());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			capMatrix4.Record(lever, status4, defaultInterpolatedStringHandler.ToStringAndClear());
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDI();
		}
		string text2 = (mem ? NetworkHelperClient.LastMemVia : NetworkHelperClient.LastCoreVia);
		string value = ((text2 != null && text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDi() + text2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuCapabilityMatrix capMatrix5 = CapMatrix;
		string status5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDJ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDj());
		defaultInterpolatedStringHandler.AppendFormatted(target);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDK());
		defaultInterpolatedStringHandler.AppendFormatted(c1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDk());
		defaultInterpolatedStringHandler.AppendFormatted(c0);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		capMatrix5.Record(lever, status5, defaultInterpolatedStringHandler.ToStringAndClear());
		return null;
		Task<(bool Ok, int DeltaKhz, int MinKhz, int MaxKhz, bool Editable, string? Fail)> Get()
		{
			if (!mem)
			{
				return _helper.GpuClockGetAsync();
			}
			return _helper.GpuMemClockGetAsync();
		}
		Task<bool> Set(int v)
		{
			return Task.Run(delegate
			{
				NvidiaCalibrationRecovery nvRecovery = _nvRecovery;
				if (nvRecovery != null)
				{
					bool result = (mem ? nvRecovery.SetMemory(v) : nvRecovery.SetCore(v).Ok);
					nvRecovery.ThrowIfUnconfirmed();
					return result;
				}
				return false;
			});
		}
	}

	internal static LeverOwnership JudgeAmdLever(int cur, int factory, bool isOffset, int tol, int? notedRaw, int[] oursDeltas)
	{
		int num = (isOffset ? cur : (cur - factory));
		if (Math.Abs(num) <= tol)
		{
			return LeverOwnership.Clean;
		}
		if (notedRaw.HasValue)
		{
			int valueOrDefault = notedRaw.GetValueOrDefault();
			if (Math.Abs(cur - valueOrDefault) <= tol)
			{
				return LeverOwnership.Ours;
			}
		}
		if (!LeverIsForeign(num, tol, oursDeltas))
		{
			return LeverOwnership.Ours;
		}
		return LeverOwnership.Foreign;
	}

	internal static (bool Blocks, bool ResetIfOurs) AmdPreflightLeverRole(int id, bool blocking, bool memRun)
	{
		if (id == 9 && memRun)
		{
			return (Blocks: false, ResetIfOurs: false);
		}
		return (Blocks: blocking && (!memRun || id == 8), ResetIfOurs: blocking);
	}

	internal static bool AmdPreflightResetIsVramOnly(IReadOnlyList<int> oursIds)
	{
		if (oursIds.Count == 1)
		{
			return oursIds[0] == 8;
		}
		return false;
	}

	internal static (int Id, string Fa, bool Blocking, int[] Ours, int? Tol)[] AmdPreflightLevers(AgentSettings s, bool isOverdriveN, bool odnPowerStockKnown)
	{
		List<(int, string, bool, int[], int?)> list = new List<(int, string, bool, int[], int?)>();
		list.Add((0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXI(), true, new int[3]
		{
			s.GpuTuneOffsetKhz / 1000,
			s.GpuTuneAmdMaxCoolDeltaMhz,
			s.GpuTuneAmdCoolDeltaMhz
		}, null));
		list.Add((8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpF(), true, new int[1] { s.GpuTuneMemOffsetKhz / 1000 }, null));
		list.Add((37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLm(), false, new int[2]
		{
			(s.GpuTuneAmdUvDeltaMv < 0) ? (s.GpuTuneAmdUvDeltaMv + AmdGpuService.StoredVoltAnchorMv(s.GpuTuneAmdUvAnchorMv, isOverdriveN)) : s.GpuTuneAmdUvDeltaMv,
			(s.GpuTuneAmdUvDeltaMv < 0) ? (s.GpuTuneAmdUvDeltaMv + Math.Min(0, s.GpuTuneAmdUvAnchorMv)) : s.GpuTuneAmdUvDeltaMv
		}, null));
		List<(int, string, bool, int[], int?)> list2 = list;
		if (isOverdriveN && odnPowerStockKnown)
		{
			list2.Add((9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwN(), true, Array.Empty<int>(), 0));
		}
		return list2.ToArray();
	}

	internal static int[] AmdPowerValuesWeWrite(AgentSettings s, int? powerMaxPct, int? powerFloorPct, bool coolRunWasCutShort)
	{
		return (from v in new int[3]
			{
				powerMaxPct.GetValueOrDefault(),
				s.GpuTuneAmdCoolPowerPct,
				s.GpuTunePerfPlPct
			}.Concat(AmdCoolLadderRungs(coolRunWasCutShort, powerFloorPct))
			where v != 0
			select v).Distinct().ToArray();
	}

	internal static bool AmdCoolLadderMayBeStranded(bool tuneInProgress, bool tuneInProgressMem)
	{
		if (tuneInProgress)
		{
			return !tuneInProgressMem;
		}
		return false;
	}

	internal static int[] AmdCoolLadderRungs(bool coolRunWasCutShort, int? powerFloorPct)
	{
		if (!coolRunWasCutShort)
		{
			return Array.Empty<int>();
		}
		return AmdPowerCoolPhase.Ladder(powerFloorPct.GetValueOrDefault());
	}

	internal static int? AmdPowerLedgerProof(int? notedRaw, bool isOverdriveN, IReadOnlyCollection<int> weWrite)
	{
		if (isOverdriveN && notedRaw.HasValue)
		{
			int valueOrDefault = notedRaw.GetValueOrDefault();
			if (!weWrite.Contains(valueOrDefault))
			{
				return null;
			}
		}
		return notedRaw;
	}

	internal static bool AmdCrashSweepResetsPower(AgentSettings s, bool isOverdriveN, AmdGpuService.Range? powerRange, int? notedRaw, int? curPowerRaw, int tol, bool coolRunWasCutShort)
	{
		if (!isOverdriveN || (object)powerRange == null)
		{
			return true;
		}
		int? num = AmdPowerLedgerProof(notedRaw, isOverdriveN: true, (IReadOnlyCollection<int>)(object)AmdPowerValuesWeWrite(s, powerRange.Max, AmdGpuService.MinDelta(powerRange), coolRunWasCutShort));
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (curPowerRaw.HasValue)
			{
				return Math.Abs(curPowerRaw.GetValueOrDefault() - valueOrDefault) <= tol;
			}
		}
		return false;
	}

	internal static List<AmdPreflightJudged> AmdPreflightJudgeAll(AgentSettings s, bool isOverdriveN, bool odnPowerStockKnown, bool memRun, Func<int, AmdGpuService.Range?> rangeOf, Func<int, int?> currentOf, Func<int, bool> leverIsOffset, Func<int, int> driftTol, Func<int, int?> noted, Func<int, int, bool> memDebtOwed)
	{
		AmdGpuService.Range range = rangeOf(9);
		int? powerMaxPct = range?.Max;
		int? powerFloorPct;
		if ((object)range != null)
		{
			AmdGpuService.Range r = range;
			powerFloorPct = AmdGpuService.MinDelta(r);
		}
		else
		{
			powerFloorPct = null;
		}
		int[] weWrite = AmdPowerValuesWeWrite(s, powerMaxPct, powerFloorPct, AmdCoolLadderMayBeStranded(s.GpuTuneInProgress, s.GpuTuneInProgressMem));
		List<AmdPreflightJudged> list = new List<AmdPreflightJudged>();
		(int, string, bool, int[], int?)[] array = AmdPreflightLevers(s, isOverdriveN, odnPowerStockKnown);
		for (int i = 0; i < array.Length; i++)
		{
			(int, string, bool, int[], int?) tuple = array[i];
			int item = tuple.Item1;
			string item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			int[] item4 = tuple.Item4;
			int? item5 = tuple.Item5;
			(bool Blocks, bool ResetIfOurs) tuple2 = AmdPreflightLeverRole(item, item3, memRun);
			bool item6 = tuple2.Blocks;
			bool item7 = tuple2.ResetIfOurs;
			AmdGpuService.Range range2 = rangeOf(item);
			if ((object)range2 == null)
			{
				continue;
			}
			int num = item5 ?? driftTol(item);
			int? num2 = currentOf(item);
			if (num2.HasValue)
			{
				int valueOrDefault = num2.GetValueOrDefault();
				bool flag = leverIsOffset(item);
				int? num3 = noted(item);
				int? num4 = ((item == 9) ? AmdPowerLedgerProof(num3, isOverdriveN, (IReadOnlyCollection<int>)(object)weWrite) : num3);
				LeverOwnership leverOwnership = JudgeAmdLever(valueOrDefault, range2.Default, flag, num, num4, item4);
				if (item == 8 && leverOwnership == LeverOwnership.Foreign && memDebtOwed(valueOrDefault, num))
				{
					leverOwnership = LeverOwnership.Ours;
				}
				if (leverOwnership != 0)
				{
					list.Add(new AmdPreflightJudged(item, item2, item3, leverOwnership, item6, item7, valueOrDefault, range2.Default, flag ? valueOrDefault : (valueOrDefault - range2.Default), num, num3, num4));
				}
			}
			else if (item == 9 && isOverdriveN)
			{
				list.Add(new AmdPreflightJudged(item, item2, item3, LeverOwnership.Unknown, Blocks: false, ResetIfOurs: false, 0, range2.Default, 0, num, noted(item), null));
			}
		}
		return list;
	}

	internal static AmdPreflightPlan PlanAmdPreflight(IReadOnlyList<AmdPreflightJudged> judged, IReadOnlyCollection<string> armed, bool readOnly, bool memRun)
	{
		List<AmdPreflightJudged> list = judged.Where((AmdPreflightJudged j) => j.Verdict == LeverOwnership.Foreign && j.Blocks).ToList();
		bool consent = !readOnly && list.Count > 0 && list.All((AmdPreflightJudged f) => armed.Contains(f.Key));
		if (list.Count > 0 && !consent)
		{
			int num = list.FindIndex((AmdPreflightJudged f) => !armed.Contains(f.Key));
			string[] armed2 = (readOnly ? armed.ToArray() : armed.Where((string k) => !OwnedHere(k)).Concat(list.Select((AmdPreflightJudged f) => f.Key)).Distinct<string>(StringComparer.Ordinal)
				.ToArray());
			return new AmdPreflightPlan(list[(num >= 0) ? num : 0], Array.Empty<(AmdPreflightJudged, bool)>(), armed2);
		}
		List<(AmdPreflightJudged, bool)> ours = judged.Where(delegate(AmdPreflightJudged j)
		{
			AmdPreflightJudged amdPreflightJudged2 = j;
			if (amdPreflightJudged2.ResetIfOurs)
			{
				amdPreflightJudged2 = j;
				if (amdPreflightJudged2.Verdict != LeverOwnership.Ours)
				{
					if (consent)
					{
						amdPreflightJudged2 = j;
						if (amdPreflightJudged2.Verdict == LeverOwnership.Foreign)
						{
							amdPreflightJudged2 = j;
							return amdPreflightJudged2.Blocks;
						}
					}
					return false;
				}
				return true;
			}
			return false;
		}).Select(delegate(AmdPreflightJudged j)
		{
			AmdPreflightJudged amdPreflightJudged = j;
			return (j: j, amdPreflightJudged.Verdict == LeverOwnership.Foreign);
		}).ToList();
		return new AmdPreflightPlan(null, ours, readOnly ? armed.ToArray() : armed.Where((string k) => !OwnedHere(k)).ToArray());
		bool OwnedHere(string key)
		{
			if (memRun)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				return key.StartsWith(defaultInterpolatedStringHandler.ToStringAndClear(), StringComparison.Ordinal);
			}
			return true;
		}
	}

	internal static AmdPreflightReset AmdPreflightResetScope(IReadOnlyList<int> oursIds, bool memRun, bool odnPowerUnknown)
	{
		if (!AmdPreflightResetIsVramOnly(oursIds))
		{
			if (!odnPowerUnknown && (!memRun || oursIds.Contains(9)))
			{
				return AmdPreflightReset.Tune;
			}
			return AmdPreflightReset.TuneWithoutPower;
		}
		return AmdPreflightReset.VramClockOnly;
	}

	internal static bool AmdOdnPowerUnknown(bool isOverdriveN, bool hasPowerLever, bool powerStockKnown, int? curPowerPct)
	{
		if (isOverdriveN && hasPowerLever && powerStockKnown)
		{
			return !curPowerPct.HasValue;
		}
		return false;
	}

	internal static bool AmdCoreRunBlockedByUnknownPower(bool odnPowerUnknown, bool memRun)
	{
		if (odnPowerUnknown)
		{
			return !memRun;
		}
		return false;
	}

	internal static bool AmdRunResetIncludesPower(bool odnPowerUnknown, int? powerWeWroteThisRun)
	{
		if (odnPowerUnknown)
		{
			if (powerWeWroteThisRun.HasValue)
			{
				return powerWeWroteThisRun.GetValueOrDefault() != 0;
			}
			return false;
		}
		return true;
	}

	internal static bool AmdResetWritesPower(bool isOverdriveN, bool odnPowerStockKnown)
	{
		return !isOverdriveN || odnPowerStockKnown;
	}

	internal static int AmdRunPowerFloorPct(int? driverFloorPct, bool resetWritesPower)
	{
		if (!resetWritesPower)
		{
			return 0;
		}
		return driverFloorPct.GetValueOrDefault();
	}

	internal static int? AmdRunPowerMarkAfterReset(int? powerWrittenPct, bool resetSeated, bool resetWritesPower)
	{
		if (!(resetSeated && resetWritesPower))
		{
			return powerWrittenPct;
		}
		return null;
	}

	internal static AmdRunExitReset AmdRunExitResetPlan(bool cardUntouchedThisRun, bool resetMayWritePower)
	{
		if (!cardUntouchedThisRun)
		{
			return new AmdRunExitReset(CoreClock: true, VoltageCap: true, resetMayWritePower);
		}
		return new AmdRunExitReset(CoreClock: false, VoltageCap: false, Power: false);
	}

	internal static bool AmdOdnPowerUnknown(IReadOnlyList<AmdPreflightJudged> judged)
	{
		return judged.Any((AmdPreflightJudged j) => j.Id == 9 && j.Verdict == LeverOwnership.Unknown);
	}

	internal static string AmdStuckForeignPowerText(int pct)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLN() + SignedPct(pct) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLn();
	}

	internal static bool MemRunFlag(bool inProgressLatched, bool memFlag)
	{
		return !inProgressLatched || memFlag;
	}

	internal static (bool Core, bool Mem) MemRunExitFlags(bool coreLatchedBeforeRun, bool memLatchedBeforeRun)
	{
		return (Core: coreLatchedBeforeRun, Mem: coreLatchedBeforeRun && memLatchedBeforeRun);
	}

	internal static (bool Core, bool Mem) RunLatchAcrossSwap(bool coreBeforeRun, bool memBeforeRun, bool swapped, bool adoptedCore, bool adoptedMem)
	{
		if (!swapped)
		{
			return (Core: coreBeforeRun, Mem: memBeforeRun);
		}
		return (Core: coreBeforeRun || adoptedCore, Mem: memBeforeRun || adoptedMem);
	}

	internal static AmdMemSweepAct JudgeAmdMemSweep(VramDebtVerdict verdict, bool recordReadable, bool debtFileSeen, int markerKhz, bool offFactoryOrUnreadable)
	{
		if (verdict == VramDebtVerdict.Owed || verdict == VramDebtVerdict.Unreadable)
		{
			return AmdMemSweepAct.Reset;
		}
		if (!((markerKhz > 0 || (!recordReadable && debtFileSeen)) && offFactoryOrUnreadable))
		{
			return AmdMemSweepAct.LeaveAsFound;
		}
		return AmdMemSweepAct.Reset;
	}

	internal static AmdCoreGateVerdict AmdCoreWriteGate(bool anyWritable, int[] needed, int[] blocked, bool rdna1, Func<int, AmdGpuService.ProbeOutcome?> outcomeOf, string? lastError, Func<string?> hint)
	{
		if (anyWritable && blocked.Length == 0)
		{
			return new AmdCoreGateVerdict(null, Array.Empty<int>(), DriverRefused: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		int[] array = blocked.Where(delegate(int id)
		{
			AmdGpuService.ProbeOutcome? probeOutcome4 = outcomeOf(id);
			return probeOutcome4.HasValue && AmdGpuService.SilentNoLand(probeOutcome4.GetValueOrDefault());
		}).ToArray();
		int[] silent = (rdna1 ? array : Array.Empty<int>());
		int[] array2 = blocked.Where((int id) => !silent.Contains(id)).ToArray();
		int[] array3 = needed.Where(delegate(int id)
		{
			if (!blocked.Contains(id))
			{
				AmdGpuService.ProbeOutcome? probeOutcome3 = outcomeOf(id);
				if (probeOutcome3.HasValue)
				{
					return AmdGpuService.ProvenWritable(probeOutcome3.GetValueOrDefault());
				}
			}
			return false;
		}).ToArray();
		string[] obj = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLO(),
			string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), blocked),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY(),
			null,
			null,
			null
		};
		string text = ((lastError == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + lastError));
		obj[3] = text;
		obj[4] = ((array.Length != 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLo() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		obj[5] = ((array.Length != 0 && !rdna1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text2 = string.Concat(obj);
		if (silent.Length != 0 && array3.Length != 0 && array2.Length == 0)
		{
			return new AmdCoreGateVerdict(null, silent, DriverRefused: false, text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLp() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLQ());
		}
		bool flag = blocked.Length == 0 || array2.Any(delegate(int id)
		{
			AmdGpuService.ProbeOutcome? probeOutcome2 = outcomeOf(id);
			if (probeOutcome2.HasValue)
			{
				AmdGpuService.ProbeOutcome valueOrDefault2 = probeOutcome2.GetValueOrDefault();
				if (valueOrDefault2.Verdict != AmdGpuService.ProbeVerdict.Refused)
				{
					return valueOrDefault2.RestoreRefused;
				}
			}
			return true;
		});
		bool flag2 = rdna1 && !flag && array3.Length != 0 && array2.Length != 0 && array2.All(delegate(int id)
		{
			AmdGpuService.ProbeOutcome? probeOutcome = outcomeOf(id);
			if (probeOutcome.HasValue)
			{
				AmdGpuService.ProbeOutcome valueOrDefault = probeOutcome.GetValueOrDefault();
				if (valueOrDefault.Verdict == AmdGpuService.ProbeVerdict.NoLand && !valueOrDefault.Asked2.HasValue && !valueOrDefault.RestoreRefused)
				{
					return AmdGpuService.ProbeRetryStepOf(id, overdriveN: false, userInitiated: true) > 0;
				}
			}
			return false;
		});
		if (!flag)
		{
			return new AmdCoreGateVerdict(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw(), silent, DriverRefused: false, text2 + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), flag2);
		}
		string text3 = ((lastError == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + lastError + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
		string text4 = text3;
		return new AmdCoreGateVerdict(hint() ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLR() + text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLr()), silent, DriverRefused: true, text2);
	}

	internal static string? AmdMemLeverProbe(Func<int?> readRaw, int factoryRaw, bool leverIsOffset, int tolMhz, int stepMhz, Func<int, bool> setOffsetKhz, Func<string?> lastError, Func<string?> hint)
	{
		int? num = readRaw();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (Math.Abs(leverIsOffset ? valueOrDefault : (valueOrDefault - factoryRaw)) > tolMhz)
			{
				return null;
			}
			bool flag;
			try
			{
				flag = setOffsetKhz(Math.Max(1, stepMhz) * 1000);
			}
			catch
			{
				flag = true;
			}
			string text = (flag ? null : lastError());
			try
			{
				setOffsetKhz(0);
			}
			catch
			{
			}
			if (flag)
			{
				return null;
			}
			return hint() ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLS() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLs());
		}
		return null;
	}

	internal static async Task<string?> AmdMemPreflightAsync(Func<string?> foreignBlock, bool readOnly, Func<Task<string?>> probe)
	{
		string text = foreignBlock();
		if (text != null)
		{
			return text;
		}
		if (readOnly)
		{
			return null;
		}
		return await probe();
	}

	internal static string? AmdMemPreflightProbe(Func<int, int?> currentOf, Func<int, AmdGpuService.Range?> rangeOf, Func<int, bool> leverIsOffset, Func<int, int> driftTolOf, Func<int, int> stepOf, Func<int, bool> setVramDeltaMhz, Func<bool> resetVramClock, Func<string?> lastError, Func<string?> hint)
	{
		AmdGpuService.Range range = rangeOf(8);
		if ((object)range == null)
		{
			return null;
		}
		return AmdMemLeverProbe(() => currentOf(8), range.Default, leverIsOffset(8), driftTolOf(8), stepOf(8), (int khz) => (khz > 0) ? setVramDeltaMhz(khz / 1000) : resetVramClock(), lastError, hint);
	}

	private static bool AmdMemProbeResetClock()
	{
		if (LeverIo.AmdResetVramClock())
		{
			return true;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLT() + (AmdGpuService.CurrentOf(8)?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLt());
		return false;
	}

	private string? AmdForeignLeverBlock(bool readOnly = false, bool memRun = false)
	{
		AgentSettings settings = _settings.Settings;
		if (AmdGpuService.IsOverdriveN && !AmdGpuService.OdnPowerStockKnown && !memRun)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLU());
		}
		List<AmdPreflightJudged> list = AmdPreflightJudgeAll(settings, AmdGpuService.IsOverdriveN, AmdGpuService.OdnPowerStockKnown, memRun, AmdGpuService.RangeOf, AmdGpuService.CurrentOf, AmdGpuService.LeverIsOffset, AmdGpuService.DriftToleranceOf, AmdLeverLedger.Noted, delegate(int cur, int tol)
		{
			VramDebtRecord vramDebtRecord = VramDebtStore.Read();
			if (vramDebtRecord == null || VramDebt.Judge(vramDebtRecord.ConfirmedRaw, vramDebtRecord.AttemptRaw, vramDebtRecord.Card, vramDebtRecord.Unit, GpuInfo.PrimaryDescription, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr(), cur, tol, out var owedRaw) != VramDebtVerdict.Owed)
			{
				return false;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(97, 3);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCd());
			defaultInterpolatedStringHandler4.AppendFormatted(cur);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCE());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler4.AppendFormatted(owedRaw);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler4.AppendFormatted(vramDebtRecord.How);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCe());
			LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
			return true;
		});
		AmdPreflightPlan amdPreflightPlan = PlanAmdPreflight(list, _amdForeignTold, readOnly, memRun);
		bool flag = AmdOdnPowerUnknown(list);
		foreach (AmdPreflightJudged i in list)
		{
			if (i.Verdict == LeverOwnership.Unknown)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLu());
				defaultInterpolatedStringHandler.AppendFormatted(i.Id);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(i.Fa);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLV());
				defaultInterpolatedStringHandler.AppendFormatted(i.Factory);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLv() + TuningConflictService.LogSuffix());
				continue;
			}
			bool flag2 = amdPreflightPlan.Ours.Any(((AmdPreflightJudged Lever, bool Consented) o) => o.Consented && o.Lever.Id == i.Id);
			if (flag2)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLW() + Evidence(i) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLw());
			}
			if (i.Verdict == LeverOwnership.Ours || flag2)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLW() + Evidence(i) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLX());
			}
			else if (!i.Blocks)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLx() + Evidence(i) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLY() + (i.Blocking ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLy()) + TuningConflictService.LogSuffix());
			}
		}
		AmdPreflightJudged? block = amdPreflightPlan.Block;
		if (block.HasValue)
		{
			AmdPreflightJudged valueOrDefault = block.GetValueOrDefault();
			foreach (AmdPreflightJudged item3 in list.Where((AmdPreflightJudged x) => x.Verdict == LeverOwnership.Foreign && x.Blocks))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dLz() + Evidence(item3) + TuningConflictService.LogSuffix());
			}
			_amdForeignTold = (IReadOnlyCollection<string>)(object)amdPreflightPlan.Armed;
			return ForeignAmdLeverText(valueOrDefault.Fa, valueOrDefault.Delta, valueOrDefault.Id);
		}
		_amdForeignTold = (IReadOnlyCollection<string>)(object)amdPreflightPlan.Armed;
		if (amdPreflightPlan.Ours.Count == 0)
		{
			return null;
		}
		if (readOnly)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlA() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), amdPreflightPlan.Ours.Select(((AmdPreflightJudged Lever, bool Consented) o) => o.Lever.Fa)));
			return null;
		}
		AmdPreflightReset amdPreflightReset = AmdPreflightResetScope(amdPreflightPlan.Ours.Select(((AmdPreflightJudged Lever, bool Consented) o) => o.Lever.Id).ToList(), memRun, flag);
		bool flag3 = amdPreflightReset switch
		{
			AmdPreflightReset.VramClockOnly => LeverIo.AmdResetVramClock(), 
			AmdPreflightReset.TuneWithoutPower => LeverIo.AmdResetTuneExceptPower(), 
			_ => LeverIo.AmdResetTune(), 
		};
		switch (amdPreflightReset)
		{
		case AmdPreflightReset.VramClockOnly:
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dla());
			break;
		case AmdPreflightReset.TuneWithoutPower:
			LogService.Info(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlB());
			break;
		}
		List<string> list2 = new List<string>();
		int? num = null;
		foreach (var our in amdPreflightPlan.Ours)
		{
			AmdPreflightJudged item = our.Lever;
			bool item2 = our.Consented;
			AmdGpuService.Range range = AmdGpuService.RangeOf(item.Id);
			if ((object)range == null)
			{
				continue;
			}
			int? num2 = AmdGpuService.CurrentOf(item.Id);
			if (!num2.HasValue)
			{
				continue;
			}
			int valueOrDefault2 = num2.GetValueOrDefault();
			int value = (AmdGpuService.LeverIsOffset(item.Id) ? valueOrDefault2 : (valueOrDefault2 - range.Default));
			if (Math.Abs(value) > item.Tol)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 3);
				defaultInterpolatedStringHandler2.AppendFormatted(item.Fa);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlC());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnP());
				defaultInterpolatedStringHandler2.AppendFormatted(range.Default);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				list2.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
				if (item.Id == 9 && item2)
				{
					num = value;
				}
			}
		}
		if (flag3 && list2.Count == 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), amdPreflightPlan.Ours.Select(((AmdPreflightJudged Lever, bool Consented) o) => o.Lever.Fa)));
			return null;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlD() + (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlE() : (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dld())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), list2) + TuningConflictService.LogSuffix());
		if (num.HasValue)
		{
			return AmdStuckForeignPowerText(num.GetValueOrDefault());
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dle();
		static string Evidence(AmdPreflightJudged amdPreflightJudged)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(68, 7);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpY());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Id);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Fa);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpy());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Delta, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpZ());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Cur);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnP());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Factory);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpz());
			defaultInterpolatedStringHandler3.AppendFormatted(amdPreflightJudged.Tol);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQA());
			int? ledgerRaw = amdPreflightJudged.LedgerRaw;
			defaultInterpolatedStringHandler3.AppendFormatted((!ledgerRaw.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : (ledgerRaw.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) + ((!amdPreflightJudged.LedgerProof.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
	}

	private static string ForeignAmdLeverText(string fa, int delta, int id)
	{
		return ForeignAmdLeverText(fa, delta, id, TuningConflictService.BlockingRunning());
	}

	internal static string ForeignAmdLeverText(string fa, int delta, int id, IReadOnlyList<string> rivals)
	{
		string text = id switch
		{
			9 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwX(), 
			37 => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlf(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlF(), 
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(delta, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		string value = defaultInterpolatedStringHandler.ToStringAndClear();
		if (id == 9)
		{
			value = SignedPct(delta) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text;
			if (rivals.Count > 0)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), rivals) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlG() + value + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlg();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlH() + value + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlh();
		}
		if (rivals.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 3);
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), rivals));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlI());
			defaultInterpolatedStringHandler.AppendFormatted(fa);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dli());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dns());
			return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlJ();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlj());
		defaultInterpolatedStringHandler.AppendFormatted(fa);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlK());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dns());
		return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlk();
	}

	private async Task<string?> MemForeignBlockAsync(bool armSecondPress = true)
	{
		try
		{
			AgentSettings s = _settings.Settings;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (IsAmd)
			{
				AmdGpuService.Range range = AmdGpuService.RangeOf(8);
				if ((object)range == null)
				{
					return null;
				}
				int? num = AmdGpuService.CurrentOf(8);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					if (MemDebtSaysOurs(isAmd: true, valueOrDefault))
					{
						return null;
					}
					int num2 = (AmdGpuService.LeverIsOffset(8) ? valueOrDefault : (valueOrDefault - range.Default));
					int num3 = AmdGpuService.DriftToleranceOf(8);
					if (!LeverIsForeign(num2, num3, new int[1] { s.GpuTuneMemOffsetKhz / 1000 }))
					{
						_memForeignTold = null;
						return null;
					}
					GpuTuneService gpuTuneService = this;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					string key = defaultInterpolatedStringHandler.ToStringAndClear();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcv());
					defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
					if (gpuTuneService.MemPressedAgain(key, defaultInterpolatedStringHandler.ToStringAndClear(), armSecondPress))
					{
						return null;
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcW());
					defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcw());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DnP());
					defaultInterpolatedStringHandler.AppendFormatted(range.Default);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpz());
					defaultInterpolatedStringHandler.AppendFormatted(num3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + TuningConflictService.LogSuffix());
					return ForeignOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOR(), Math.Abs(num2));
				}
				return null;
			}
			var (flag, num4, _, _, _, _) = await _helper.GpuMemClockGetAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (!flag)
			{
				return null;
			}
			if (MemDebtSaysOurs(isAmd: false, num4))
			{
				return null;
			}
			if (!LeverIsForeign(num4, 50000, new int[1] { s.GpuTuneMemOffsetKhz }))
			{
				_memForeignTold = null;
				return null;
			}
			GpuTuneService gpuTuneService2 = this;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			string key2 = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			if (gpuTuneService2.MemPressedAgain(key2, defaultInterpolatedStringHandler.ToStringAndClear(), armSecondPress))
			{
				return null;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcX());
			defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcM());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcm());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneMemOffsetKhz / 1000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CwJ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gco());
			defaultInterpolatedStringHandler.AppendFormatted(50);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + TuningConflictService.LogSuffix());
			return ForeignOffsetText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOR(), MemOffsetUnits.DisplayMhz(Math.Abs(num4)));
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcx() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcY());
			return null;
		}
	}

	private bool MemDebtSaysOurs(bool isAmd, int cardRaw)
	{
		if (!isAmd)
		{
			return false;
		}
		VramDebtRecord vramDebtRecord = VramDebtStore.Read();
		if (vramDebtRecord == null)
		{
			return false;
		}
		int tol = (isAmd ? AmdGpuService.DriftToleranceOf(8) : 2000);
		if (VramDebt.Judge(vramDebtRecord.ConfirmedRaw, vramDebtRecord.AttemptRaw, vramDebtRecord.Card, vramDebtRecord.Unit, GpuInfo.PrimaryDescription, isAmd ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aTr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atA(), cardRaw, tol, out var owedRaw) != VramDebtVerdict.Owed)
		{
			return false;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlL());
		defaultInterpolatedStringHandler.AppendFormatted(owedRaw);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dll());
		defaultInterpolatedStringHandler.AppendFormatted(vramDebtRecord.How);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlM());
		if (isAmd ? LeverIo.AmdResetVramClock() : LeverIo.SetMemOffset(_helper, 0))
		{
			VramDebtStore.SettleIfBackAtFactory(isAmd, _helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlm());
		}
		else
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlN());
		}
		_memForeignTold = null;
		return true;
	}

	private bool ResetNvidiaMemoryAfterConsent(string key)
	{
		if (!key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq(), StringComparison.Ordinal) || !int.TryParse(key.AsSpan(3), out var result))
		{
			return false;
		}
		NvidiaCalibrationRecovery current = NvidiaCalibrationRecovery.Current;
		if (!current.TryBegin(memoryOnly: true))
		{
			return false;
		}
		try
		{
			return current.ResetMemoryAfterConsent(result) && !current.LastFailure.Present;
		}
		finally
		{
			current.End();
		}
	}

	private bool MemPressedAgain(string key, string amount, bool arm = true)
	{
		if (_memForeignTold != key)
		{
			if (arm)
			{
				_memForeignTold = key;
			}
			return false;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dln() + amount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlO());
		if (!(IsAmd ? LeverIo.AmdResetVramClock() : ResetNvidiaMemoryAfterConsent(key)))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlo());
			return false;
		}
		_memForeignTold = null;
		return true;
	}

	private static string ForeignOffsetText(string what, int mhz, bool pressAgainResets = true)
	{
		return ForeignOffsetText(what, mhz, pressAgainResets, GpuInfo.Primary, TuningConflictService.Running(), TuningConflictService.OemRunning(), GpuInfo.IsLaptop);
	}

	internal static string ForeignOffsetText(string what, int mhz, bool pressAgainResets, GpuVendor primary, IReadOnlyList<string> runningAll, IReadOnlyList<string> oem, bool isLaptop)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlP());
		defaultInterpolatedStringHandler.AppendFormatted(what);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlp());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		if (oem.Count > 0)
		{
			return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlQ() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlq(), oem) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlR();
		}
		IReadOnlyList<string> readOnlyList = TuningConflictService.RelevantTo(primary, runningAll);
		bool flag = readOnlyList.Count > 0 && readOnlyList.All((string r) => (r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOI() || r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOW() || r == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwd()) ? true : false);
		if (isLaptop && (readOnlyList.Count == 0 || flag))
		{
			return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlr();
		}
		if (readOnlyList.Count > 0 && !flag)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(100, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlP());
			defaultInterpolatedStringHandler.AppendFormatted(what);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(mhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlp());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlS());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlq(), readOnlyList));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dls());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (readOnlyList.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlP());
			defaultInterpolatedStringHandler.AppendFormatted(what);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(mhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlp());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFR(), readOnlyList));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlT());
			return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlt();
		}
		if (primary == GpuVendor.Amd)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlP());
			defaultInterpolatedStringHandler.AppendFormatted(what);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(mhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlp());
			return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlU();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlP());
		defaultInterpolatedStringHandler.AppendFormatted(what);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(mhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlu());
		return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlV() + (pressAgainResets ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlv());
	}

	internal static bool ProbeReadbackAccepted(int from, int target, int readback)
	{
		int num = Math.Abs(target - from);
		if (num <= 0)
		{
			return false;
		}
		return Math.Abs(readback - target) <= num / 2;
	}

	internal static (int Khz, string Source) PickStockMemKhz(int? factoryRefKhz, float? liveMhz)
	{
		if (factoryRefKhz.HasValue)
		{
			int valueOrDefault = factoryRefKhz.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				return (Khz: valueOrDefault, Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ath());
			}
		}
		int num = (int)Math.Round(liveMhz.GetValueOrDefault() * 1000f);
		if (num >= 1000000)
		{
			return (Khz: num, Source: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atk());
		}
		return (Khz: 0, Source: (num > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atM());
	}

	internal static bool LeverIsForeign(int delta, int tolerance, int[] oursDeltas)
	{
		if (Math.Abs(delta) <= tolerance)
		{
			return false;
		}
		return !oursDeltas.Any((int o) => o != 0 && Math.Abs(delta - o) <= tolerance);
	}

	private async Task<string> ClockQueryBlockReasonAsync(string? fail = null)
	{
		bool flag = await _helper.IsAvailableAsync(forceRefresh: true).ConfigureAwait(continueOnCapturedContext: false);
		string helperVersion = _helper.HelperVersion;
		LastClockQueryFail = fail;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcP());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcp());
		defaultInterpolatedStringHandler.AppendFormatted(helperVersion);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + ((fail != null && fail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcq() + fail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcQ()));
		if (!flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcR();
		}
		if (Version.TryParse(helperVersion, out Version result) && result < MinTuneHelperVersion)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcr());
			defaultInterpolatedStringHandler.AppendFormatted(helperVersion);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcS());
			defaultInterpolatedStringHandler.AppendFormatted(MinTuneHelperVersion.ToString(2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcs();
		}
		string text = ((fail != null && fail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcT() + ((fail.Length <= 90) ? fail : fail.Substring(0, 90)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (GpuWakeHold.IsNotPowered(fail))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gct() + text;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcU() + text;
	}

	public async Task<TuneResult?> RunAsync(IProgress<string> progress, Func<float?>? gpuTemp = null, CancellationToken ct = default(CancellationToken), Func<float?>? gpuPowerW = null, Func<float?>? gpuClock = null, Func<float?>? gpuHotspot = null)
	{
		Func<float?> gpuTemp2 = gpuTemp;
		Func<float?> gpuPowerW2 = gpuPowerW;
		Func<float?> gpuClock2 = gpuClock;
		Func<float?> gpuHotspot2 = gpuHotspot;
		using (AmdIoSession.PushCancellation(ct))
		{
			LastMeasurementFailure = default(MeasurementFailure);
			string text = IdentityBlockReason();
			if (text != null)
			{
				LastStopNote = text;
				LastStopLeverKey = null;
				progress.Report(text);
				return null;
			}
			if (FanCurve != null && FanCurve.Scanning)
			{
				string fanBusy = "اسکن فن در حال اجراست؛ اول آن را تمام کن.";
				LastStopNote = fanBusy;
				progress.Report(fanBusy);
				return null;
			}
			if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
			{
				return null;
			}
			if (!(await OpenNvidiaSessionMarkerAsync(progress)))
			{
				return null;
			}
			RuntimeStatus.TuneRunning = true;
			GpuLiveJournal.NoteRun(start: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt());
			LastStopNote = null;
			LastStopLeverKey = null;
			SnapshotRunLevel();
			_benchTimeoutsThisRun = 0;
			_brakeRetried = false;
			_fanEscalated = false;
			_fanCeilingWarned = 0;
			RuntimeStatus.BenchmarkRunning = true;
			RunEntryLatch entry = EnterRun();
			_settings.Settings.GpuTuneInProgress = true;
			_settings.Settings.GpuTuneInProgressMem = false;
			_settings.Settings.GpuTuneAttemptSig = CurrentHwSignature;
			_settings.Settings.GpuTuneSweepDeferred = false;
			_settings.Save(durable: true);
			if (JudgeSwapDuringRun(entry).SwapGen != entry.SwapGen)
			{
				_settings.Settings.GpuTuneInProgress = true;
				_settings.Settings.GpuTuneInProgressMem = false;
				_settings.Settings.GpuTuneAttemptSig = CurrentHwSignature;
				_settings.Settings.GpuTuneSweepDeferred = false;
				_settings.Save(durable: true);
			}
			RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDL());
			Dictionary<string, object?> runSnapshot = TakeRunSnapshot(mem: false);
			AgentSettingsProjection.ClearRunResults(_settings.Settings, mem: false);
			_settings.Save();
			bool producedResult2 = false;
			TuneResult runOutcome = null;
			MeasurementFailure cleanupFailure = default(MeasurementFailure);
			ResetRunCrashTally();
			GpuFanCurveService.FanHold fanHold = null;
			try
			{
				_ = 0;
				TuneResult result;
				try
				{
					if (!(await SettleBeforeRunAsync(progress, ct, stabilityWait: true)))
					{
						return null;
					}
					using CancellationTokenSource resetCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
					ct = resetCts.Token;
					using (DriverResetCanary.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDl(), delegate(string why)
					{
						LogService.Warn("GpuTune: driver reset detected during the scan - stopping immediately: " + why);
						try
						{
							resetCts.Cancel();
						}
						catch
						{
						}
					}))
					{
						fanHold = await TakeFanAsync();
						await Task.Run(delegate
						{
							BeginNvidiaCalibration(memoryOnly: false);
						});
						bool flag = !IsAmd;
						string text2 = null;
						if (flag)
						{
							text2 = await ProbeOffsetRoundTripAsync(mem: false).ConfigureAwait(continueOnCapturedContext: false);
							flag = text2 != null;
						}
						if (flag)
						{
							LastStopNote = text2;
							progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDM());
							result = null;
							goto end_IL_0456;
						}
						runOutcome = await Task.Run(() => IsAmd ? RunAmdWithEngine(progress, gpuTemp2, ct, gpuPowerW2, gpuClock2, gpuHotspot2) : RunWithEngine(progress, gpuTemp2, ct, gpuPowerW2, gpuClock2, gpuHotspot2));
						producedResult2 = (object)runOutcome != null;
						goto end_IL_0329;
						end_IL_0456:;
					}
				}
				catch (AmdIoUnavailableException ex)
				{
					LastMeasurementFailure = ex.Failure;
					LastStopNote = MeasurementStopText(ex.Failure);
					progress.Report(LastStopNote);
					result = null;
				}
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doU();
					progress.Report(LastStopNote);
					result = null;
				}
				catch (MeasurementUnavailableException ex3)
				{
					LastMeasurementFailure = ex3.Failure;
					LastStopNote = MeasurementStopText(ex3.Failure);
					progress.Report(LastStopNote);
					result = null;
				}
				catch (BenchTimeoutAbort)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dne();
					progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDm());
					result = null;
				}
				return result;
				end_IL_0329:;
			}
			finally
			{
				MeasurementFailure initialFailure = (IsAmd ? AmdIoSession.LastFailure : (_nvRecovery?.LastFailure ?? default(MeasurementFailure)));
				using (AmdIoSession.PushCancellation(CancellationToken.None, preserveResetDebt: false))
				{
					cleanupFailure = await FinalizeNativeRunAsync(IsAmd, () => ReleaseFanAsync(fanHold), ResetStockAsync, initialFailure, IsAmd ? null : ((Func<MeasurementFailure>)(() => _nvRecovery?.LastFailure ?? default(MeasurementFailure))));
					RecordPublicCleanupFailure(cleanupFailure, progress);
					producedResult2 = PublicRunProducedResult(producedResult2, cleanupFailure);
					RuntimeStatus.BenchmarkRunning = false;
					ReSnapshotOnSwap();
					Dictionary<string, object> snapshot = _runSnapshot ?? runSnapshot;
					_runSnapshot = null;
					_settings.Settings.GpuTuneRunSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					CompleteRunProfile(_settings.Settings, snapshot, producedResult2);
					if (!producedResult2)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDN());
					}
					_amdOdnPowerUnknownRun = false;
					_amdRunPowerWrittenPct = null;
					_amdRunLeftCardUntouched = false;
					_settings.Settings.GpuTuneInProgress = false;
					_settings.Settings.GpuTunePrevPowerPcm = 0;
					ClearRunAttemptMarkers(_settings.Settings);
					WriteRunCrashNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.csE(), producedResult2);
					if (producedResult2)
					{
						_settings.Settings.GpuTuneCrashOffMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
					bool markerCleared = _settings.Save(durable: true);
					RunMarkerService.ClearPhase();
					await Task.Run(delegate
					{
						EndNvidiaCalibration(markerCleared);
					});
					GpuLiveJournal.NoteRun(start: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), producedResult2);
					RuntimeStatus.TuneRunning = false;
					Volatile.Write(ref _running, 0);
				}
			}
			return PublicRunResult(runOutcome, cleanupFailure);
		}
		async Task ResetStockAsync()
		{
			if (IsAmd)
			{
				await Task.Run(delegate
				{
					AmdRunExitReset amdRunExitReset = AmdRunExitResetPlan(_amdRunLeftCardUntouched, AmdRunResetIncludesPowerNow());
					AmdIoSession.ThrowIfUnavailable();
					if (!amdRunExitReset.CoreClock)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCy());
					}
					else if (!amdRunExitReset.Power)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCZ());
					}
					if (amdRunExitReset.CoreClock)
					{
						AmdNativeWrite(LeverIo.AmdResetCoreClock);
					}
					if (amdRunExitReset.VoltageCap)
					{
						AmdNativeWrite(LeverIo.AmdResetVoltageCap);
					}
					if (amdRunExitReset.Power && AmdNativeWrite(LeverIo.AmdResetPower))
					{
						_amdRunPowerWrittenPct = null;
					}
				});
			}
			else
			{
				await RestoreNvidiaCalibrationAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public async Task<int?> RunMemOcAsync(IProgress<string> progress, CancellationToken ct = default(CancellationToken), Func<float?>? memClockMhz = null, Func<float?>? memTempC = null)
	{
		Func<float?> memClockMhz2 = memClockMhz;
		using (AmdIoSession.PushCancellation(ct))
		{
			LastMeasurementFailure = default(MeasurementFailure);
			string text = IdentityBlockReason();
			if (text != null)
			{
				LastStopNote = text;
				progress.Report(text);
				return null;
			}
			LastMemStopLastCleanKhz = 0;
			LastMemStopReason = null;
			if (FanCurve != null && FanCurve.Scanning)
			{
				string fanBusy2 = "اسکن فن در حال اجراست؛ اول آن را تمام کن.";
				LastStopNote = fanBusy2;
				progress.Report(fanBusy2);
				return null;
			}
			if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
			{
				return null;
			}
			string text2 = await MemForeignBlockAsync(!IsAmd).ConfigureAwait(continueOnCapturedContext: false);
			if (text2 != null)
			{
				LastStopNote = text2;
				RecordMemStop(null, 0);
				progress.Report(text2);
				Interlocked.Exchange(ref _running, 0);
				return null;
			}
			if (!(await OpenNvidiaSessionMarkerAsync(progress)))
			{
				return null;
			}
			_benchTimeoutsThisRun = 0;
			_brakeRetried = false;
			_fanEscalated = false;
			_fanCeilingWarned = 0;
			RuntimeStatus.BenchmarkRunning = true;
			RuntimeStatus.TuneRunning = true;
			GpuLiveJournal.NoteRun(start: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa());
			RunEntryLatch memEntry = EnterMemRun();
			_memTempC = memTempC;
			Dictionary<string, object?> memSnapshot = TakeRunSnapshot(mem: true);
			AgentSettingsProjection.ClearRunResults(_settings.Settings, mem: true);
			_settings.Save();
			bool memProducedResult2 = false;
			int? memOutcome = null;
			MeasurementFailure cleanupFailure = default(MeasurementFailure);
			ResetRunCrashTally();
			GpuFanCurveService.FanHold fanHold = null;
			int? result;
			try
			{
				_ = 0;
				try
				{
					if (!(await SettleBeforeRunAsync(progress, ct)))
					{
						return null;
					}
					fanHold = await TakeFanAsync();
					await Task.Run(delegate
					{
						BeginNvidiaCalibration(memoryOnly: true);
					});
					bool flag = !IsAmd;
					string text3 = null;
					if (flag)
					{
						text3 = await ProbeOffsetRoundTripAsync(mem: true).ConfigureAwait(continueOnCapturedContext: false);
						flag = text3 != null;
					}
					if (flag)
					{
						LastStopNote = text3;
						RecordMemStop(null, 0);
						progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDM());
						result = null;
						goto IL_0a9c;
					}
					memOutcome = await Task.Run(() => RunMemWithEngine(progress, ct, memClockMhz2));
					memProducedResult2 = memOutcome.HasValue;
				}
				catch (AmdIoUnavailableException ex)
				{
					LastMeasurementFailure = ex.Failure;
					LastStopNote = MeasurementStopText(ex.Failure);
					progress.Report(LastStopNote);
					result = null;
					goto IL_0a9c;
				}
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doU();
					progress.Report(LastStopNote);
					result = null;
					goto IL_0a9c;
				}
				catch (MeasurementUnavailableException ex3)
				{
					LastMeasurementFailure = ex3.Failure;
					LastStopNote = MeasurementStopText(ex3.Failure);
					progress.Report(LastStopNote);
					result = null;
					goto IL_0a9c;
				}
				catch (BenchTimeoutAbort)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPs();
					RecordMemStop(null, 0);
					progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDm());
					result = null;
					goto IL_0a9c;
				}
			}
			finally
			{
				MeasurementFailure initialFailure = (IsAmd ? AmdIoSession.LastFailure : (_nvRecovery?.LastFailure ?? default(MeasurementFailure)));
				using (AmdIoSession.PushCancellation(CancellationToken.None, preserveResetDebt: false))
				{
					cleanupFailure = await FinalizeNativeRunAsync(IsAmd, () => ReleaseFanAsync(fanHold), ResetMemoryAsync, initialFailure, IsAmd ? null : ((Func<MeasurementFailure>)(() => _nvRecovery?.LastFailure ?? default(MeasurementFailure))));
					RecordPublicCleanupFailure(cleanupFailure, progress);
					RuntimeStatus.BenchmarkRunning = false;
					memProducedResult2 = PublicRunProducedResult(memProducedResult2, cleanupFailure);
					ReSnapshotOnSwap();
					Dictionary<string, object> snapshot = _runSnapshot ?? memSnapshot;
					_runSnapshot = null;
					_settings.Settings.GpuTuneRunSnapshot = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					CompleteRunProfile(_settings.Settings, snapshot, memProducedResult2);
					if (!memProducedResult2)
					{
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDn());
					}
					RunMarkerService.ClearPhase();
					var (gpuTuneInProgress, gpuTuneInProgressMem) = MemRunExitAcrossSwap(memEntry);
					_settings.Settings.GpuTuneInProgress = gpuTuneInProgress;
					_settings.Settings.GpuTuneInProgressMem = gpuTuneInProgressMem;
					_settings.Settings.GpuTuneMemAttemptKhz = 0;
					WriteRunCrashNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), memProducedResult2);
					if (memProducedResult2)
					{
						_settings.Settings.GpuTuneCrashMemFloor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					}
					bool markerCleared = _settings.Save(durable: true);
					await Task.Run(delegate
					{
						EndNvidiaCalibration(markerCleared);
					});
					GpuLiveJournal.NoteRun(start: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), memProducedResult2);
					RuntimeStatus.TuneRunning = false;
					Volatile.Write(ref _running, 0);
				}
			}
			return PublicRunResult(memOutcome, cleanupFailure);
			IL_0a9c:
			return result;
		}
		async Task ResetMemoryAsync()
		{
			if (!IsAmd)
			{
				await RestoreNvidiaCalibrationAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (!(await Task.Run(() => MemClockSet(0))))
			{
				throw new MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giT()));
			}
		}
	}

	public async Task<bool?> RunMemValidateAsync(int minutes, IProgress<string> progress, CancellationToken ct = default(CancellationToken), Func<float?>? memTempC = null)
	{
		using (AmdIoSession.PushCancellation(ct))
		{
			LastMeasurementFailure = default(MeasurementFailure);
			string text = IdentityBlockReason();
			if (text != null)
			{
				LastStopNote = text;
				progress.Report(text);
				return null;
			}
			LastMemValidateStopReason = null;
			if (FanCurve != null && FanCurve.Scanning)
			{
				string fanBusy3 = "اسکن فن در حال اجراست؛ اول آن را تمام کن.";
				LastStopNote = fanBusy3;
				progress.Report(fanBusy3);
				return null;
			}
			if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
			{
				return null;
			}
			if (memTempC != null)
			{
				_memTempC = memTempC;
			}
			_benchTimeoutsThisRun = 0;
			_brakeRetried = false;
			_fanEscalated = false;
			_fanCeilingWarned = 0;
			if (!(await OpenNvidiaSessionMarkerAsync(progress)))
			{
				return null;
			}
			RuntimeStatus.BenchmarkRunning = true;
			RuntimeStatus.TuneRunning = true;
			GpuLiveJournal.NoteRun(start: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW());
			RunEntryLatch soakEntry2 = EnterMemRun();
			bool? validateOutcome = null;
			MeasurementFailure cleanupFailure = default(MeasurementFailure);
			GpuFanCurveService.FanHold fanHold = null;
			bool? result;
			try
			{
				_ = 0;
				try
				{
					fanHold = await TakeFanAsync();
					await Task.Run(delegate
					{
						BeginNvidiaCalibration(memoryOnly: true);
					});
					validateOutcome = await Task.Run(() => RunMemValidateCore(minutes, progress, ct));
				}
				catch (AmdIoUnavailableException ex)
				{
					LastMeasurementFailure = ex.Failure;
					LastStopNote = MeasurementStopText(ex.Failure);
					progress.Report(LastStopNote);
					result = null;
					goto IL_07a6;
				}
				catch (OperationCanceledException) when (ct.IsCancellationRequested)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doU();
					progress.Report(LastStopNote);
					result = null;
					goto IL_07a6;
				}
				catch (MeasurementUnavailableException ex3)
				{
					LastMeasurementFailure = ex3.Failure;
					LastStopNote = MeasurementStopText(ex3.Failure);
					progress.Report(LastStopNote);
					result = null;
					goto IL_07a6;
				}
				catch (BenchTimeoutAbort)
				{
					LastStopNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDO();
					progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDo());
					result = null;
					goto IL_07a6;
				}
			}
			finally
			{
				MeasurementFailure initialFailure = (IsAmd ? AmdIoSession.LastFailure : (_nvRecovery?.LastFailure ?? default(MeasurementFailure)));
				using (AmdIoSession.PushCancellation(CancellationToken.None, preserveResetDebt: false))
				{
					cleanupFailure = await FinalizeNativeRunAsync(IsAmd, () => ReleaseFanAsync(fanHold), ResetMemoryAsync, initialFailure, IsAmd ? null : ((Func<MeasurementFailure>)(() => _nvRecovery?.LastFailure ?? default(MeasurementFailure))));
					RecordPublicCleanupFailure(cleanupFailure, progress, validation: true);
					RuntimeStatus.BenchmarkRunning = false;
					soakEntry2 = JudgeSwapDuringRun(soakEntry2);
					var (gpuTuneInProgress, gpuTuneInProgressMem) = MemRunExitAcrossSwap(soakEntry2);
					_settings.Settings.GpuTuneInProgress = gpuTuneInProgress;
					_settings.Settings.GpuTuneInProgressMem = gpuTuneInProgressMem;
					_settings.Settings.GpuTuneMemAttemptKhz = 0;
					bool markerCleared = _settings.Save(durable: true);
					await Task.Run(delegate
					{
						EndNvidiaCalibration(markerCleared);
					});
					GpuLiveJournal.NoteRun(start: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW());
					RuntimeStatus.TuneRunning = false;
					Volatile.Write(ref _running, 0);
				}
			}
			return PublicRunResult(validateOutcome, cleanupFailure);
			IL_07a6:
			return result;
		}
		async Task ResetMemoryAsync()
		{
			if (!IsAmd)
			{
				await RestoreNvidiaCalibrationAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (!(await Task.Run(() => MemClockSet(0))))
			{
				throw new MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giT()));
			}
		}
	}

	private bool? RunMemValidateCore(int minutes, IProgress<string> progress, CancellationToken ct)
	{
		int gpuTuneMemOffsetKhz = _settings.Settings.GpuTuneMemOffsetKhz;
		int num = MemOffsetUnderCap(gpuTuneMemOffsetKhz, MemCrashCapNow(_settings.Settings));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num != gpuTuneMemOffsetKhz)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlw());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlX());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			_settings.Settings.GpuTuneMemOffsetKhz = num;
			_settings.Settings.GpuTuneMemValidatedMin = 0;
			_settings.Save();
		}
		if (num <= 0)
		{
			if (gpuTuneMemOffsetKhz > 0)
			{
				LastMemValidateStopReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx();
			}
			progress.Report((gpuTuneMemOffsetKhz > 0) ? MemCrashCapZeroUserLine : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlY());
			return null;
		}
		if (!SetMemVerified(num, progress))
		{
			return null;
		}
		EngineTuning.VramT vram = EngineTuningFactory.From(ActiveRecipe).Vram;
		DateTime dateTime = DateTime.UtcNow.AddMinutes(Math.Clamp(minutes, 1, 120));
		long num2 = 0L;
		int num3 = 0;
		while (DateTime.UtcNow < dateTime && !ct.IsCancellationRequested)
		{
			int value = (int)Math.Ceiling((dateTime - DateTime.UtcNow).TotalMinutes);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dly());
			defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(num));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlZ());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz());
			progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
			DateTime utcNow = DateTime.UtcNow;
			if (IsAmd)
			{
				AmdIoSession.ThrowIfUnavailable();
			}
			(double, long, bool) tuple = VramBench(60, ct);
			if (IsAmd)
			{
				AmdIoSession.ThrowIfUnavailable();
			}
			SoakChunkAct soakChunkAct = JudgeSoakChunk(tuple.Item3, tuple.Item2, ct.IsCancellationRequested, !tuple.Item3 && !ct.IsCancellationRequested && SoakChunkHadDriverReset(utcNow));
			if (soakChunkAct == SoakChunkAct.NotDone)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(110, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMA());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMa());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMB());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMb());
				return null;
			}
			if (!tuple.Item3)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMC());
				defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(num));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMc());
				progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMD());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + ((soakChunkAct == SoakChunkAct.StepCap) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dME() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMd()));
				StepDownAndSave(num, progress, soakChunkAct == SoakChunkAct.StepCap);
				return false;
			}
			num2 += tuple.Item2;
			num3++;
			if (soakChunkAct == SoakChunkAct.StepCap)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMe());
				defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(num));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMF());
				progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMf());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMG());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMa());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMg());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				StepDownAndSave(num, progress, recordCap: true);
				return false;
			}
			var (num4, num5) = MemValidateReading();
			if (JudgeMemValidateChunk(tuple.Item3, tuple.Item2, num4, IsAmd, num5, vram) == MemValidateStep.TooHot)
			{
				string text;
				if (!IsAmd)
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMH() + MemTempText(vram.MemTempCeilingC);
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMh());
					defaultInterpolatedStringHandler.AppendFormatted(num5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				string value2 = text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMI());
				defaultInterpolatedStringHandler.AppendFormatted(MemTempText(num4));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMi());
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMJ());
				LastStopNote = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(134, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMj());
				defaultInterpolatedStringHandler.AppendFormatted(MemTempText(num4));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZq());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMa());
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMK());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				string value3;
				if (!IsAmd)
				{
					value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMk() + MemTempText(vram.MemTempCeilingC);
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(28, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMh());
					defaultInterpolatedStringHandler2.AppendFormatted(num5);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
					value3 = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dML());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				LastMemValidateStopReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb();
				progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cte());
				return null;
			}
		}
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMb());
			return null;
		}
		CommitMemValidatedMinutes(_settings.Settings, minutes, IsAmd, delegate
		{
			_settings.Save();
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMl());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMM());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMm());
		defaultInterpolatedStringHandler.AppendFormatted(minutes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMN());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMn());
		defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemValidatedMin);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
		defaultInterpolatedStringHandler.AppendFormatted(minutes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMo());
		defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMP());
		progress.Report(defaultInterpolatedStringHandler.ToStringAndClear());
		return true;
	}

	internal static SoakChunkAct JudgeSoakChunk(bool ok, long errors, bool cancelled, bool driverResetInChunk)
	{
		if (!ok)
		{
			if (!cancelled)
			{
				if (!driverResetInChunk)
				{
					return SoakChunkAct.Step;
				}
				return SoakChunkAct.StepCap;
			}
			return SoakChunkAct.NotDone;
		}
		if (errors <= 0)
		{
			return SoakChunkAct.Clean;
		}
		return SoakChunkAct.StepCap;
	}

	private static bool SoakChunkHadDriverReset(DateTime chunkStartUtc)
	{
		Thread.Sleep(3000);
		TdrWatchService.EvidenceRead evidenceRead = TdrWatchService.ReadEvidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uW(), PathType.LogName, chunkStartUtc.AddSeconds(-5.0), DateTime.UtcNow.AddSeconds(5.0));
		string error = evidenceRead.Error;
		if (error != null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMp() + error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMQ());
			return false;
		}
		string vendor = TunedVendorNow();
		return evidenceRead.Hits.Any((TdrWatchService.TdrHit h) => TdrWatchService.ClassifyEvidence(h, vendor) == TdrWatchService.GpuEvidence.Reset);
	}

	private void StepDownAndSave(int currentKhz, IProgress<string> progress, bool recordCap)
	{
		if (recordCap)
		{
			RecordMemCrash(_settings.Settings, currentKhz, CardKey, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMq() + DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djE(), CultureInfo.InvariantCulture));
		}
		int num = MemOffsetUnderCap(MemValidateLowerKhz(IsAmd, currentKhz), MemCrashCapNow(_settings.Settings));
		_settings.Settings.GpuTuneMemOffsetKhz = num;
		_settings.Settings.GpuTuneMemValidatedMin = 0;
		_settings.Settings.GpuTuneMemGainBand = ((num > 0) ? _settings.Settings.GpuTuneMemGainBand : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		_settings.Save();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMR());
		defaultInterpolatedStringHandler.AppendFormatted(currentKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMr());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		string value;
		if (num <= 0)
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMS();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMs());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMT());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		progress.Report(value);
	}

	internal static int AmdMemStepDownKhz(int currentKhz)
	{
		int num = (currentKhz - 62500) / 1000 * 1000;
		if (num >= 5000)
		{
			return num;
		}
		return 0;
	}

	internal static int MemValidateLowerKhz(bool isAmd, int currentKhz)
	{
		if (!isAmd)
		{
			return Math.Max(0, currentKhz - 125000);
		}
		return AmdMemStepDownKhz(currentKhz);
	}

	internal static (int RelCapKhz, int SweepMaxKhz, int StepKhz) MemSweepPlan(int stockMemKhz, int driverMaxKhz)
	{
		return MemSweepPlan(stockMemKhz, driverMaxKhz, EngineTuning.Builtin.Vram);
	}

	internal static (int RelCapKhz, int SweepMaxKhz, int StepKhz) MemSweepPlan(int stockMemKhz, int driverMaxKhz, EngineTuning.VramT v)
	{
		int num = ((stockMemKhz > 0) ? ((int)((double)stockMemKhz * v.MaxRelative)) : v.UnreadableStockCapKhz);
		int num2 = Math.Min(Math.Min(driverMaxKhz, 1000000), num);
		return (RelCapKhz: num, SweepMaxKhz: num2, StepKhz: Math.Clamp(num2 / v.StepDivisor, v.StepMinKhz, v.StepMaxKhz));
	}

	internal static bool VramRegressed(double gbps, double bestGbps)
	{
		return VramSweepRules.Regressed(gbps, bestGbps, EngineTuning.Builtin.Vram);
	}

	internal static int MemFinalOffsetKhz(int lastCleanKhz, string? profile, int? crashCapKhz)
	{
		return MemOffsetUnderCap((lastCleanKhz > 0) ? ((int)((double)lastCleanKhz * MemFactorFor(profile)) / 1000 * 1000) : 0, crashCapKhz);
	}

	internal static bool MemRunIsNotAResult(int stepsTested)
	{
		return stepsTested == 0;
	}

	internal static bool MemBoundaryUnknown(int lastCleanKhz, int lastTriedKhz, int stepKhz, int sweepMaxKhz)
	{
		return VramSweepRules.BoundaryUnknown(lastCleanKhz, lastTriedKhz, stepKhz, sweepMaxKhz);
	}

	internal static string MemCrashCapUserLine(int appliedMhz, int failedMhz)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!UiLang.IsEn)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMu());
			defaultInterpolatedStringHandler.AppendFormatted(failedMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMV());
			defaultInterpolatedStringHandler.AppendFormatted(appliedMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMv());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMW());
		defaultInterpolatedStringHandler.AppendFormatted(failedMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMw());
		defaultInterpolatedStringHandler.AppendFormatted(appliedMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMX());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static string MemUserLineFor(string? stopReason, int lastCleanKhz, MeasurementFailure failure = default(MeasurementFailure))
	{
		if (failure.IsFailure)
		{
			return MeasurementStopText(failure);
		}
		if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc()))
		{
			if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()))
			{
				if (stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtE();
				}
				if (stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx())
				{
					return MemCrashCapZeroUserLine;
				}
			}
			else if (lastCleanKhz == 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctd();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTy();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctd();
	}

	internal static string MemTempText(float? c)
	{
		if (c.HasValue)
		{
			float valueOrDefault = c.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault))
			{
				return valueOrDefault.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atM();
	}

	internal static float? MemStockC(bool isAmd, float? reading)
	{
		if (!isAmd)
		{
			return reading;
		}
		return null;
	}

	internal static bool MemTempSettled(IReadOnlyList<(float C, long AtMs)> readings, long tickMs, float tolC)
	{
		if (readings.Count < 2)
		{
			return false;
		}
		(float, long) tuple = readings[readings.Count - 1];
		int num = -1;
		for (int num2 = readings.Count - 2; num2 >= 0; num2--)
		{
			if (tuple.Item2 - readings[num2].AtMs >= 2 * tickMs)
			{
				num = num2;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		float num3 = tuple.Item1;
		float num4 = tuple.Item1;
		for (int i = num; i < readings.Count; i++)
		{
			num3 = Math.Min(num3, readings[i].C);
			num4 = Math.Max(num4, readings[i].C);
		}
		return num4 - num3 <= tolC;
	}

	internal static (float? StockC, int Benches, bool Settled, bool BenchDied, bool AtCap, bool AtFloor, bool Exhausted) MemStockPlateau(float? firstC, long firstAtMs, Func<(bool Ok, float? C, long AtMs)> benchThenRead, Func<bool> cancelled, int maxBenches, long tickMs, float tolC, float capC, float floorC, float riseC)
	{
		if (firstC.HasValue)
		{
			float valueOrDefault = firstC.GetValueOrDefault();
			List<(float, long)> list = new List<(float, long)> { (valueOrDefault, firstAtMs) };
			float num = valueOrDefault;
			int num2 = 0;
			float valueOrDefault2;
			do
			{
				if (num >= capC)
				{
					return (StockC: num, Benches: num2, Settled: false, BenchDied: false, AtCap: true, AtFloor: false, Exhausted: false);
				}
				if (!VramSweepRules.SoakCanBuyCeiling(num, floorC, riseC))
				{
					return (StockC: num, Benches: num2, Settled: false, BenchDied: false, AtCap: false, AtFloor: num >= floorC, Exhausted: false);
				}
				if (num2 >= maxBenches)
				{
					return (StockC: num, Benches: num2, Settled: false, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: true);
				}
				if (cancelled())
				{
					return (StockC: num, Benches: num2, Settled: false, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: false);
				}
				(bool, float?, long) tuple = benchThenRead();
				bool item = tuple.Item1;
				float? item2 = tuple.Item2;
				long item3 = tuple.Item3;
				num2++;
				if (!item)
				{
					return (StockC: null, Benches: num2, Settled: false, BenchDied: true, AtCap: false, AtFloor: false, Exhausted: false);
				}
				if (item2.HasValue)
				{
					valueOrDefault2 = item2.GetValueOrDefault();
					list.Add((valueOrDefault2, item3));
					num = valueOrDefault2;
					if (valueOrDefault2 >= capC)
					{
						return (StockC: valueOrDefault2, Benches: num2, Settled: false, BenchDied: false, AtCap: true, AtFloor: false, Exhausted: false);
					}
					if (valueOrDefault2 >= floorC)
					{
						return (StockC: valueOrDefault2, Benches: num2, Settled: false, BenchDied: false, AtCap: false, AtFloor: true, Exhausted: false);
					}
					continue;
				}
				return (StockC: null, Benches: num2, Settled: false, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: false);
			}
			while (!MemTempSettled(list, tickMs, tolC));
			return (StockC: valueOrDefault2, Benches: num2, Settled: true, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: false);
		}
		return (StockC: null, Benches: 0, Settled: false, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: false);
	}

	internal static (float? StockC, int Benches, bool Settled, bool BenchDied, bool AtCap, bool AtFloor, bool Exhausted) MemStockReference(bool isAmd, EngineTuning.VramT v, float? firstC, long firstAtMs, Func<(bool Ok, float? C, long AtMs)> benchThenRead, Func<bool> cancelled, int maxBenches, long tickMs, float tolC)
	{
		if (!VramSweepRules.StockReferenceWanted(isAmd, v))
		{
			return (StockC: null, Benches: 0, Settled: false, BenchDied: false, AtCap: false, AtFloor: false, Exhausted: false);
		}
		return MemStockPlateau(firstC, firstAtMs, benchThenRead, cancelled, maxBenches, tickMs, tolC, v.MemTempCeilingC, VramSweepRules.MemFloorC(v), v.MemTempRiseC);
	}

	internal static string MemBandwidthNote(int lastCleanKhz, VramSweepRules.BandwidthResponse response)
	{
		if (lastCleanKhz > 0)
		{
			return response switch
			{
				VramSweepRules.BandwidthResponse.NotJudgeable => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuC(), 
				VramSweepRules.BandwidthResponse.DidNotRespond => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuD(), 
				_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
			};
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static MemValidateStep JudgeMemValidateChunk(bool ok, long errors, float? memC, bool isAmd, int? amdThrottlePct, EngineTuning.VramT v)
	{
		if (!ok || errors > 0)
		{
			return MemValidateStep.Unstable;
		}
		if (isAmd)
		{
			if (!amdThrottlePct.HasValue || amdThrottlePct.GetValueOrDefault() <= 0)
			{
				return MemValidateStep.Continue;
			}
			return MemValidateStep.TooHot;
		}
		if (memC.HasValue && memC.GetValueOrDefault() >= (float)v.MemTempCeilingC)
		{
			return MemValidateStep.TooHot;
		}
		return MemValidateStep.Continue;
	}

	internal static string? MemValidateStopUserLine(bool? ok, string? stopReason, bool cancelled, MeasurementFailure failure = default(MeasurementFailure))
	{
		if (ok.HasValue || cancelled || !failure.IsFailure)
		{
			if (ok.HasValue || cancelled || !(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()))
			{
				if (ok.HasValue || cancelled || !(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx()))
				{
					return null;
				}
				return MemCrashCapZeroUserLine;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cte();
		}
		if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEA()))
		{
			return MeasurementStopText(failure);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEB();
	}

	internal static string MemNoOffsetText(string stopReason, string refusalWhy, int stepsTested, bool slower, double gainPct, int recordedOffKhz, GpuVendor vendor, float? stockMemC = null, float memCeilingC = 0f)
	{
		string text = (refusalWhy ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim();
		string text2 = ((text.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (slower)
		{
			string value = gainPct.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz(), CultureInfo.InvariantCulture);
			int value2 = MemOffsetUnits.DisplayMhz(recordedOffKhz, vendor);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
			defaultInterpolatedStringHandler.AppendFormatted(GainBandText(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMx());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMY());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (MemRunIsNotAResult(stepsTested))
		{
			if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi()))
			{
				if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB()) && !(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY()))
				{
					if (stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc())
					{
						if (!stockMemC.HasValue || !(memCeilingC > 0f))
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMz();
						}
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(89, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmA());
						defaultInterpolatedStringHandler2.AppendFormatted(MemTempText(stockMemC));
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dma());
						defaultInterpolatedStringHandler2.AppendFormatted(MemTempText(memCeilingC));
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmB());
						return defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmb() + stopReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXW();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMZ();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMy() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();
		}
		if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTr()))
		{
			if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz()))
			{
				if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTb()))
				{
					if (!(stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTJ()))
					{
						if (stopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi())
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmE() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dme() + stopReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXW();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmd();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmD();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmc();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmC();
	}

	internal static string GainBandText(string? band)
	{
		if (!(band == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctn()))
		{
			if (!(band == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN()))
			{
				if (band == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmG();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmg();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmf();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmF();
	}

	internal static double MemFactorFor(string? profile)
	{
		if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp()))
		{
			if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU()))
			{
				if (profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ())
				{
					return 0.0;
				}
				return 0.85;
			}
			return 0.92;
		}
		return 1.0;
	}

	public int ApplyMemProfile(string profile)
	{
		return ApplyMemProfileTo(_settings, profile);
	}

	internal static int ApplyMemProfileTo(AgentSettingsService settings, string profile)
	{
		AgentSettings settings2 = settings.Settings;
		settings2.GpuTuneMemProfile = ((profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp() || profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU() || ((profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) ? true : false)) ? profile : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
		if (settings2.GpuTuneMemLastCleanKhz <= 0 && settings2.GpuTuneMemOffsetKhz > 0)
		{
			settings2.GpuTuneMemLastCleanKhz = (int)((double)settings2.GpuTuneMemOffsetKhz / MemFactorFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ())) / 1000 * 1000;
		}
		int num = settings2.GpuTuneMemLastCleanKhz;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (string.Equals(settings2.GpuTuneMemGainBand, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK(), StringComparison.Ordinal) && num > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmH());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmh());
			num = 0;
		}
		int? crashCapKhz = MemCrashCapNow(settings2);
		int num2 = MemFinalOffsetKhz(num, settings2.GpuTuneMemProfile, crashCapKhz);
		int num3 = MemFinalOffsetKhz(num, settings2.GpuTuneMemProfile, null);
		if (num2 != settings2.GpuTuneMemOffsetKhz)
		{
			settings2.GpuTuneMemOffsetKhz = num2;
			settings2.GpuTuneMemValidatedMin = 0;
		}
		settings.Save();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcB());
		defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemProfile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmI());
		defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmi());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (num2 >= num3)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmJ());
			defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmj());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashWhy);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Info(text + text2);
		return num2;
	}

	private float? MemJunctionTempC()
	{
		return MemJunctionReading().C;
	}

	private (float? C, bool Throttled) MemJunctionReading()
	{
		try
		{
			if (IsAmd)
			{
				AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
				return (C: MemJunctionFrom(isAmd: true, sensors?.MemC, null), Throttled: MemThrottledFrom(isAmd: true, sensors?.MemThrottlePct));
			}
			return (C: MemJunctionFrom(isAmd: false, null, _memTempC?.Invoke()), Throttled: false);
		}
		catch
		{
			return (C: null, Throttled: false);
		}
	}

	internal static AmdGpuService.Sensors? ReadMemValidateSensors(Func<AmdGpuService.Sensors?> read)
	{
		AmdIoSession.ThrowIfUnavailable();
		AmdGpuService.Sensors result = read();
		AmdIoSession.ThrowIfUnavailable();
		return result;
	}

	internal static void CommitMemValidatedMinutes(AgentSettings settings, int minutes, bool isAmd, Action save)
	{
		if (isAmd)
		{
			AmdIoSession.ThrowIfUnavailable();
		}
		settings.GpuTuneMemValidatedMin += minutes;
		save();
	}

	private (float? MemC, int? AmdThrottlePct) MemValidateReading()
	{
		try
		{
			if (IsAmd)
			{
				AmdGpuService.Sensors sensors = ReadMemValidateSensors(AmdGpuService.ReadSensors);
				return (MemC: MemJunctionFrom(isAmd: true, sensors?.MemC, null), AmdThrottlePct: sensors?.MemThrottlePct);
			}
			return (MemC: MemJunctionTempC(), AmdThrottlePct: null);
		}
		catch (AmdIoUnavailableException)
		{
			throw;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return (MemC: null, AmdThrottlePct: null);
		}
	}

	internal static float? MemJunctionFrom(bool isAmd, int? amdMemC, float? nvidiaC)
	{
		if (!isAmd)
		{
			return nvidiaC;
		}
		if (amdMemC.HasValue)
		{
			int valueOrDefault = amdMemC.GetValueOrDefault();
			if (valueOrDefault > 0 && valueOrDefault < 130)
			{
				return valueOrDefault;
			}
		}
		return null;
	}

	internal static bool MemThrottledFrom(bool isAmd, int? amdThrottlePct)
	{
		if (isAmd)
		{
			if (amdThrottlePct.HasValue)
			{
				return amdThrottlePct.GetValueOrDefault() > 0;
			}
			return false;
		}
		return false;
	}

	private static (double Gbps, long Errors, bool Ok) VramBench(int seconds, CancellationToken ct)
	{
		NvidiaCalibrationRecovery.Current.AssertActiveMemoryWorkloadReady();
		VramRunResult vramRunResult = RunVramBench(seconds, ct);
		RequireMeasurement(vramRunResult.Failure);
		return (Gbps: vramRunResult.Gbps, Errors: vramRunResult.Errors, Ok: vramRunResult.Ok);
	}

	private (bool Ok, bool ReadOk, int DeltaKhz, int MaxKhz, bool Editable) MemClockGet()
	{
		if (IsAmd)
		{
			AmdIoSession.ThrowIfUnavailable();
			AmdGpuService.Range range = AmdGpuService.RangeOf(8);
			AmdIoSession.ThrowIfUnavailable();
			if ((object)range == null)
			{
				return (Ok: false, ReadOk: false, DeltaKhz: 0, MaxKhz: 0, Editable: false);
			}
			int? num = AmdGpuService.CurrentOf(8);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				AmdIoSession.ThrowIfUnavailable();
				return (Ok: true, ReadOk: true, DeltaKhz: (valueOrDefault - range.Default) * 1000, MaxKhz: (range.Max - range.Default) * 1000, Editable: true);
			}
			AmdIoSession.ThrowIfUnavailable();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmK());
			return (Ok: true, ReadOk: false, DeltaKhz: 0, MaxKhz: (range.Max - range.Default) * 1000, Editable: true);
		}
		var (flag, item, _, item2, item3, text) = _helper.GpuMemClockGetAsync().GetAwaiter().GetResult();
		if (!flag && text != null && text.Length > 0)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmk() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
		}
		return (Ok: flag, ReadOk: flag, DeltaKhz: item, MaxKhz: item2, Editable: item3);
	}

	private bool MemClockSet(int offsetKhz)
	{
		if (!IsAmd)
		{
			NvidiaCalibrationRecovery nvRecovery = _nvRecovery;
			if (nvRecovery == null)
			{
				return false;
			}
			bool result = nvRecovery.SetMemory(offsetKhz);
			nvRecovery.ThrowIfUnconfirmed();
			return result;
		}
		if (IsAmd)
		{
			AmdIoSession.ThrowIfUnavailable();
		}
		if (offsetKhz > 0)
		{
			int? num = VramDebtStore.TargetRaw(IsAmd, offsetKhz);
			if (!num.HasValue)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmL());
				return false;
			}
			int valueOrDefault = num.GetValueOrDefault();
			if (!VramDebtStore.NoteAttempt(IsAmd, valueOrDefault, null))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dml());
				defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmM());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
		}
		bool flag;
		if (IsAmd)
		{
			if ((object)AmdGpuService.RangeOf(8) == null)
			{
				return false;
			}
			flag = ((offsetKhz <= 0) ? LeverIo.AmdResetVramClock() : LeverIo.AmdSetVramFmaxDeltaMhz(offsetKhz / 1000));
			AmdIoSession.ThrowIfUnavailable();
		}
		else
		{
			flag = LeverIo.SetMemOffset(_helper, offsetKhz);
		}
		if (flag && offsetKhz <= 0)
		{
			VramDebtStore.SettleIfBackAtFactory(IsAmd, _helper, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmm());
		}
		return flag;
	}

	private bool SetMemVerified(int offsetKhz, IProgress<string> progress)
	{
		try
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (!MemClockSet(offsetKhz))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CcQ());
				defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + (IsAmd ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + (AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmN()));
				progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmn());
				return false;
			}
			var (flag, flag2, num, _, _) = MemClockGet();
			if (flag && !flag2)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmO());
				defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmo());
				progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmP());
				return false;
			}
			if (flag && Math.Abs(num - offsetKhz) <= 2000)
			{
				if (offsetKhz > 0)
				{
					int? num2 = VramDebtStore.TargetRaw(IsAmd, num);
					if (num2.HasValue)
					{
						int valueOrDefault = num2.GetValueOrDefault();
						VramDebtStore.NoteConfirmed(IsAmd, valueOrDefault);
					}
				}
				return true;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmp());
			defaultInterpolatedStringHandler.AppendFormatted(offsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmQ());
			defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmq());
			return false;
		}
		catch (AmdIoUnavailableException)
		{
			throw;
		}
		catch (OperationCanceledException) when (IsAmd)
		{
			throw;
		}
		catch (Exception ex3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(89, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmR());
			defaultInterpolatedStringHandler2.AppendFormatted(offsetKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPe());
			defaultInterpolatedStringHandler2.AppendFormatted(ex3.GetType().Name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler2.AppendFormatted(ex3.Message);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmr());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmS());
			return false;
		}
	}

	private bool SoakToPlateau(IProgress<string> progress, CancellationToken ct)
	{
		double num = 0.0;
		for (int i = 0; i < 4; i++)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			(double, long, bool) tuple = VramBench(5, ct);
			if (!tuple.Item3)
			{
				return false;
			}
			if (num > 0.0 && Math.Abs(tuple.Item1 - num) / num < 0.02)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dms());
				defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmT());
				defaultInterpolatedStringHandler.AppendFormatted(i + 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmt());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return true;
			}
			num = tuple.Item1;
		}
		return num > 0.0;
	}

	private double MeasureGainPercent(int offsetKhz, IProgress<string> progress, CancellationToken ct)
	{
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmU());
		double num = 0.0;
		double num2 = 0.0;
		int num3 = 0;
		for (int i = 0; i < 4; i++)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			if (!SetMemVerified(0, progress))
			{
				break;
			}
			(double, long, bool) tuple = VramBench(5, ct);
			if (!SetMemVerified(offsetKhz, progress))
			{
				break;
			}
			(double, long, bool) tuple2 = VramBench(5, ct);
			if (!tuple.Item3 || !tuple2.Item3 || tuple.Item1 <= 0.0)
			{
				break;
			}
			num += tuple.Item1;
			num2 += tuple2.Item1;
			num3++;
		}
		try
		{
			MemClockSet(0);
		}
		catch
		{
		}
		if (num3 <= 0 || !(num > 0.0))
		{
			return 0.0;
		}
		return (num2 / num - 1.0) * 100.0;
	}

	private void InvalidateRunStartMarks()
	{
		_settings.Settings.GpuTuneEffHotC = 0f;
		_settings.Settings.GpuTuneEffFanPct = 0f;
		_settings.Settings.GpuTuneFanPinHeld = false;
	}

	private void MarkMemAttempt(int khz)
	{
		_settings.Settings.GpuTuneMemAttemptKhz = khz;
		_settings.Save();
	}

	private void RememberPrevPowerPcm(int pcm)
	{
		_settings.Settings.GpuTunePrevPowerPcm = pcm;
		_settings.Save();
	}

	private void WarmUp(IProgress<string> progress, CancellationToken ct, Func<float?>? hotspot = null)
	{
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmu());
		double previous = 0.0;
		float? num = null;
		TimeSpan timeSpan = TimeSpan.FromSeconds(EngineTuning.Builtin.Warm.BudgetSeconds);
		Stopwatch stopwatch = Stopwatch.StartNew();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		while (stopwatch.Elapsed < timeSpan && !ct.IsCancellationRequested)
		{
			var (num2, _, loadStats) = BenchSampled(10, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (num2 <= 0.0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmV());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHj());
				defaultInterpolatedStringHandler.AppendFormatted(ct.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmv());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				if (!ct.IsCancellationRequested)
				{
					string lastError = GpuRenderDevice.LastError;
					LastStopNote = ((lastError.Length > 0) ? (lastError + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmw());
				}
				return;
			}
			float? edgeC = loadStats.EdgeC;
			if (RaiseFanIfNearBrake(loadStats.MaxEdgeC ?? edgeC, loadStats.MaxHotC ?? hotspot?.Invoke()))
			{
				num = null;
				previous = 0.0;
				timeSpan += TimeSpan.FromSeconds(EngineTuning.Builtin.Warm.FanEscalationBonusSeconds);
				continue;
			}
			if (edgeC.HasValue)
			{
				float valueOrDefault = edgeC.GetValueOrDefault();
				if (num.HasValue)
				{
					float valueOrDefault2 = num.GetValueOrDefault();
					if (WarmUpRules.TempPlateau(valueOrDefault, valueOrDefault2, EngineTuning.Builtin.Warm))
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmx());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmY());
						defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmy());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmZ());
						defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmz());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNA());
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						return;
					}
					goto IL_0329;
				}
			}
			if (!edgeC.HasValue && WarmUpRules.ScorePlateau(num2, previous, EngineTuning.Builtin.Warm))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNa());
				defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNB());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNb());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNC());
				return;
			}
			goto IL_0329;
			IL_0329:
			num = edgeC;
			previous = num2;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNc());
		defaultInterpolatedStringHandler.AppendFormatted(stopwatch.Elapsed.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dND());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNd());
	}

	internal static int SettleWaitSeconds(double appUptimeS, double? sinceGameEndS)
	{
		double val = 90.0 - appUptimeS;
		double val2;
		if (sinceGameEndS.HasValue)
		{
			double valueOrDefault = sinceGameEndS.GetValueOrDefault();
			val2 = 120.0 - valueOrDefault;
		}
		else
		{
			val2 = 0.0;
		}
		return (int)Math.Ceiling(Math.Max(0.0, Math.Max(val, val2)));
	}

	private async Task<bool> SettleBeforeRunAsync(IProgress<string> progress, CancellationToken ct, bool stabilityWait = false)
	{
		double num;
		try
		{
			using Process process = Process.GetCurrentProcess();
			num = (DateTime.Now - process.StartTime).TotalSeconds;
		}
		catch
		{
			num = double.MaxValue;
		}
		DateTime? lastSessionEndedUtc = _gameTracker.LastSessionEndedUtc;
		double? num2;
		if (lastSessionEndedUtc.HasValue)
		{
			DateTime valueOrDefault = lastSessionEndedUtc.GetValueOrDefault();
			num2 = (DateTime.UtcNow - valueOrDefault).TotalSeconds;
		}
		else
		{
			num2 = null;
		}
		double? sinceGameEndS = num2;
		int num3 = SettleWaitSeconds(num, sinceGameEndS);
		if (num3 <= 0)
		{
			return true;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdr());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdS());
		defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gds());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (sinceGameEndS.HasValue)
		{
			double valueOrDefault2 = sinceGameEndS.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdt());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdT();
		}
		LogService.Info(text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdU());
		if (stabilityWait)
		{
			// Smart Undervolt: the fixed wait is only an upper bound. Start as
			// soon as the card's own readings have been steady for a short
			// continuous window; fall back to the full wait on timeout.
			return await WaitForGpuStabilityAsync(progress, ct, num3).ConfigureAwait(continueOnCapturedContext: false);
		}
		// Keep the safety wait, but show it counting down: a silent 1-2 minute
		// delay looked like "Start does nothing" and users cancelled during it.
		for (int left = num3; left > 0; left -= 5)
		{
			if (ct.IsCancellationRequested)
			{
				return false;
			}
			progress.Report("در حال آماده‌سازی برای اندازه‌گیری… " + left + " ثانیه");
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(Math.Min(5, left)), ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return false;
			}
		}
		return true;
	}

	private async Task<bool> WaitForGpuStabilityAsync(IProgress<string> progress, CancellationToken ct, int maxSeconds)
	{
		List<(long AtMs, GpuStabilitySample Sample)> samples = new List<(long, GpuStabilitySample)>();
		long started = Environment.TickCount64;
		long nextSampleAt = 0L;
		int lastRemaining = -1;
		string lastWhy = "no samples yet";
		while (true)
		{
			if (ct.IsCancellationRequested)
			{
				return false;
			}
			long elapsedMs = Environment.TickCount64 - started;
			int elapsedSec = (int)(elapsedMs / 1000);
			if (elapsedSec >= maxSeconds)
			{
				LogService.Info("GpuTune: stability wait timed out after " + elapsedSec + "s - last: " + (samples.Count > 0 ? samples[samples.Count - 1].Sample.ToString() : "no readings") + "; " + lastWhy + ". Starting anyway.");
				progress.Report("آماده‌سازی به پایان رسید؛ شروع اسکن");
				return true;
			}
			if (Environment.TickCount64 >= nextSampleAt)
			{
				nextSampleAt = Environment.TickCount64 + 1000;
				GpuLive live = ReadLive();
				samples.Add((Environment.TickCount64, new GpuStabilitySample(live.EdgeC, live.ClockMhz, live.MemMhz, live.PowerW)));
				if (samples.Count > 60)
				{
					samples.RemoveAt(0);
				}
				if (GpuStability.IsStable(samples, out string why))
				{
					LogService.Info("GpuTune: preparation stable after " + elapsedSec + "s - " + why + (elapsedSec < maxSeconds ? " (skipped " + (maxSeconds - elapsedSec) + "s of the fixed wait)" : ""));
					progress.Report("کارت گرافیک پایدار شد؛ شروع اسکن");
					return true;
				}
				lastWhy = why;
			}
			int remaining = maxSeconds - elapsedSec;
			if (remaining != lastRemaining)
			{
				lastRemaining = remaining;
				progress.Report("در حال آماده‌سازی برای اندازه‌گیری… " + remaining + " ثانیه");
			}
			try
			{
				await Task.Delay(250, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				return false;
			}
		}
	}

	private void ReassertFanPinAfterDriverReset()
	{
		GpuFanCurveService.FanHold activeHold = _activeHold;
		if (activeHold == null || !activeHold.Pinned || _pinBroken)
		{
			return;
		}
		try
		{
			string text = LeverIo.AmdSnapshotFan();
			if (!FanCurveStillOurs(text, activeHold.Pct))
			{
				bool result = activeHold.ReassertAsync().GetAwaiter().GetResult();
				string text2 = LeverIo.AmdSnapshotFan();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNE());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNe());
				defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNF());
				string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text4;
				if (!result || !FanCurveStillOurs(text2, activeHold.Pct))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNf());
					defaultInterpolatedStringHandler.AppendFormatted(result ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNG());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky();
				}
				LogService.Info(text3 + text4);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNg() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private void TdrCooldown(IProgress<string> progress)
	{
		if (WorkerRunner.LastRunTimedOut)
		{
			_benchTimeoutsThisRun++;
			if (!_engineRun && _benchTimeoutsThisRun >= Math.Min(2, ActiveRecipe.TimeoutStrikes))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNH());
				throw new BenchTimeoutAbort();
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNh());
		}
		progress?.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNI());
		Thread.Sleep(10000);
		if (IsAmd)
		{
			try
			{
				AmdGpuService.CurrentOf(0);
			}
			catch
			{
			}
			ReassertFanPinAfterDriverReset();
			return;
		}
		try
		{
			_helper.GpuClockGetAsync().GetAwaiter().GetResult();
		}
		catch
		{
		}
	}

	private GpuLive ReadLive()
	{
		try
		{
			AmdGpuService.Sensors sensors;
			float? coreMv;
			float? powerW2;
			float? clockMhz;
			float? edgeC;
			int? num;
			int? hotspotC;
			int powerW;
			if (IsAmd)
			{
				sensors = AmdGpuService.ReadSensors();
				if ((object)sensors == null)
				{
					return default(GpuLive);
				}
				coreMv = ((sensors.CoreMv > 0) ? new float?(sensors.CoreMv) : null);
				powerW = sensors.PowerW;
				powerW2 = ((powerW > 0 && powerW < 1000) ? new float?(sensors.PowerW) : null);
				clockMhz = ((sensors.CoreMhz > 0) ? new float?(sensors.CoreMhz) : null);
				powerW = sensors.EdgeC;
				edgeC = ((powerW > 0 && powerW < 130) ? new float?(sensors.EdgeC) : null);
				hotspotC = sensors.HotspotC;
				if (hotspotC.HasValue)
				{
					powerW = hotspotC.GetValueOrDefault();
					if (powerW > 0 && powerW < 130)
					{
						num = sensors.HotspotC;
						goto IL_021b;
					}
				}
				num = null;
				goto IL_021b;
			}
			GpuLive gpuLive = LiveGpuRead?.Invoke() ?? default(GpuLive);
			return gpuLive with
			{
				CoreMv = (GpuVoltage.ReadCoreMv() ?? gpuLive.CoreMv)
			};
			IL_0155:
			int? num2;
			float? memC = num2;
			powerW = sensors.FanPct;
			float? fanPct = ((powerW > 0 && powerW <= 100) ? new float?(sensors.FanPct) : null);
			powerW = sensors.MemMhz;
			float? memMhz = ((powerW > 0 && powerW < 20000) ? new float?(sensors.MemMhz) : null);
			powerW = sensors.UsagePct;
			float? hotspotC2;
			return new GpuLive(coreMv, powerW2, clockMhz, edgeC, hotspotC2, memC, fanPct, memMhz, (powerW >= 0 && powerW <= 100) ? new float?(sensors.UsagePct) : null);
			IL_021b:
			hotspotC2 = num;
			hotspotC = sensors.MemC;
			if (hotspotC.HasValue)
			{
				powerW = hotspotC.GetValueOrDefault();
				if (powerW > 0 && powerW < 130)
				{
					num2 = sensors.MemC;
					goto IL_0155;
				}
			}
			num2 = null;
			goto IL_0155;
		}
		catch
		{
			return default(GpuLive);
		}
	}

	private static float? Median(List<float> v)
	{
		if (v.Count == 0)
		{
			return null;
		}
		v.Sort();
		int num = v.Count / 2;
		return (v.Count % 2 == 1) ? v[num] : ((v[num - 1] + v[num]) / 2f);
	}

	private static float? QuantStep(List<float> v)
	{
		if (v.Count < 2)
		{
			return null;
		}
		v.Sort();
		float num = float.MaxValue;
		for (int i = 1; i < v.Count; i++)
		{
			float num2 = v[i] - v[i - 1];
			if (num2 > 0.01f && num2 < num)
			{
				num = num2;
			}
		}
		if (num >= float.MaxValue)
		{
			return null;
		}
		float num3 = v[v.Count - 1] - v[0];
		if (num3 > 0f && num > num3 * 0.5f)
		{
			return null;
		}
		return num;
	}

	private static float? Iqr(List<float> v)
	{
		if (v.Count < 4)
		{
			return null;
		}
		v.Sort();
		return v[v.Count * 3 / 4] - v[v.Count / 4];
	}

	private static LoadStats Summarize(List<GpuLive> all)
	{
		if (all.Count == 0)
		{
			return LoadStats.Empty;
		}
		int num = all.Count / 2;
		List<GpuLive> range = all.GetRange(num, all.Count - num);
		List<float> v = (from x in Col((GpuLive g) => g.CoreMv, range)
			where x >= 500f
			select x).ToList();
		List<float> list = (from x in Col((GpuLive g) => g.CoreMv, all)
			where x >= 500f
			select x).ToList();
		List<float> v2 = Col((GpuLive g) => g.PowerW, range);
		List<float> list2 = Col((GpuLive g) => g.ClockMhz, range);
		List<float> v3 = Col((GpuLive g) => g.EdgeC, range);
		List<float> list3 = Col((GpuLive g) => g.EdgeC, all);
		List<float> list4 = Col((GpuLive g) => g.HotspotC, all);
		List<float> v4 = Col((GpuLive g) => g.MemC, range);
		float? edgeC = Median(v3);
		float? memC = Median(v4);
		float? num2 = Median(Col((GpuLive g) => g.ClockMhz, range));
		List<GpuLive> list5;
		if (num2.HasValue)
		{
			float mc = num2.GetValueOrDefault();
			if (mc > 0f)
			{
				list5 = range.Where(delegate(GpuLive g)
				{
					float? clockMhz = g.ClockMhz;
					return clockMhz.HasValue && clockMhz.GetValueOrDefault() >= 0.8f * mc;
				}).ToList();
				goto IL_0234;
			}
		}
		list5 = range;
		goto IL_0234;
		IL_0234:
		List<GpuLive> source2 = list5;
		List<float> list6 = Col((GpuLive g) => g.MemMhz, source2);
		List<float> list7 = (from result in list2
			where float.IsFinite(result) && result > 100f
			orderby result
			select result).ToList();
		float? mhzUpper = ((list7.Count >= 4) ? new float?(list7[list7.Count * 3 / 4]) : null);
		float? num3 = ((list7.Count < 4) ? null : ((list7[0] == list7[list7.Count - 1]) ? new float?(0f) : QuantStep(list7)));
		float? mhzStep = num3;
		return new LoadStats(Median(v), Iqr(v), (list.Count > 0) ? new float?(list.Max()) : null, QuantStep(list), Median(v2), Iqr(v2), QuantStep(Col((GpuLive g) => g.PowerW, all)), Median(list2), edgeC, QuantStep(list3), (list3.Count > 0) ? new float?(list3.Max()) : null, (list4.Count > 0) ? new float?(list4.Max()) : null, memC, Median(Col((GpuLive g) => g.FanPct, range)), range.Count, (list6.Count > 0) ? new float?(list6.Min()) : null, (list6.Count > 0) ? new float?(list6.Max()) : null, null, mhzUpper, mhzStep);
		static List<float> Col(Func<GpuLive, float?> pick, List<GpuLive> source)
		{
			return source.Select(pick).Where(delegate(float? x)
			{
				float? num5 = x;
				return num5.HasValue;
			}).Select(delegate(float? x)
			{
				float? num4 = x;
				return num4.Value;
			})
				.ToList();
		}
	}

	internal static LoadStats SummarizeForTest(List<GpuLive> all)
	{
		return Summarize(all);
	}

	internal Dictionary<string, object?> ResolvedMemory()
	{
		AgentSettings settings = _settings.Settings;
		return new Dictionary<string, object>
		{
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYV()] = CoreFatalKhz(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYv()] = CoreAnchorKhz(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNi()] = CurrentHwSignature,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNJ()] = settings.GpuTuneHwSignature ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNj()] = settings.GpuTuneCoreAttemptKhz,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNK()] = settings.GpuTuneUvMvFloor,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNk()] = settings.GpuTuneUvCurveNv ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNL()] = AmdCrashMemory().UvDiedAbsMv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNl()] = AmdCrashMemory().PinDiedAbsMv,
			[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNM()] = (AmdCrashMemory().MaxCoolDied ? (AmdCrashMemory().MaxCoolDiedUvMv.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi())
		};
	}

	private void JournalBench(int seconds, int hz, double score, string hash, bool timedOut, CancellationToken ct, LoadStats st, MeasurementFailure failure = default(MeasurementFailure), int? workerExitCode = null)
	{
		RunJournal journal = Journal;
		if (journal == null || !journal.Alive || _engineRun)
		{
			return;
		}
		try
		{
			int? cardOffsetKhz = null;
			try
			{
				if (!failure.Present)
				{
					(bool, int, int, int, bool, string) result = _helper.GpuClockGetAsync().GetAwaiter().GetResult();
					if (result.Item1)
					{
						cardOffsetKhz = result.Item2;
					}
				}
			}
			catch
			{
			}
			journal.Bench(_journalWhy, seconds, sampled: true, hz, score, hash, cardOffsetKhz, _journalLockMhz, timedOut, !failure.Present && score <= 0.0 && !timedOut, ct.IsCancellationRequested || failure.IsCancelled, new Dictionary<string, object>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX()] = st.Mv,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNm()] = st.MvIqr,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNN()] = st.PeakMv,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNn()] = st.MvStep,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()] = st.W,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNO()] = st.WIqr,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNo()] = st.WStep,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNP()] = st.Mhz,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNp()] = st.MhzUpper,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNQ()] = st.MhzStep,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNq()] = st.EdgeC,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNR()] = st.EdgeStep,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNr()] = st.MaxEdgeC,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNS()] = st.MaxHotC,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXT()] = st.MemC,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNs()] = st.FanPct,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()] = st.N
			}, failure, workerExitCode);
		}
		catch
		{
		}
	}

	private (double Score, string Hash) BenchLogged(string why, CancellationToken ct)
	{
		string journalWhy = _journalWhy;
		JournalPhase(why);
		try
		{
			var (num, text) = Bench(10, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			JournalBenchBare(10, num, text, WorkerRunner.LastRunTimedOut, ct);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
			defaultInterpolatedStringHandler.AppendFormatted(why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNT());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((text.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ded() + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			return (Score: num, Hash: text);
		}
		finally
		{
			JournalPhase(journalWhy);
		}
	}

	private void JournalBenchBare(int seconds, double score, string hash, bool timedOut, CancellationToken ct, MeasurementFailure failure = default(MeasurementFailure), int? workerExitCode = null)
	{
		RunJournal journal = Journal;
		if (journal == null || !journal.Alive || _engineRun)
		{
			return;
		}
		try
		{
			int? cardOffsetKhz = null;
			try
			{
				if (!failure.Present)
				{
					(bool, int, int, int, bool, string) result = _helper.GpuClockGetAsync().GetAwaiter().GetResult();
					if (result.Item1)
					{
						cardOffsetKhz = result.Item2;
					}
				}
			}
			catch
			{
			}
			journal.Bench(_journalWhy, seconds, sampled: false, 0, score, hash, cardOffsetKhz, _journalLockMhz, timedOut, !failure.Present && score <= 0.0 && !timedOut, ct.IsCancellationRequested || failure.IsCancelled, new Dictionary<string, object>(), failure, workerExitCode);
		}
		catch
		{
		}
	}

	private void JournalPhase(string why)
	{
		_journalWhy = why;
	}

	private (double Score, string Hash, LoadStats Stats) BenchSampled(int seconds, CancellationToken ct, string mode = "")
	{
		var (benchRunResult, item) = RunBenchSampled(seconds, ct, mode);
		RequireMeasurement(benchRunResult.Failure);
		return (Score: benchRunResult.Score, Hash: benchRunResult.Hash, Stats: item);
	}

	private (BenchRunResult Result, LoadStats Stats) RunBenchSampled(int seconds, CancellationToken ct, string mode = "", Func<GpuLive, bool>? stopOnSample = null)
	{
		Func<GpuLive, bool> stopOnSample2 = stopOnSample;
		int hz = SampleHz;
		List<GpuLive> samples = new List<GpuLive>(seconds * hz + 8);
		List<LightCoverageSample> coverageSamples = new List<LightCoverageSample>(seconds * hz + 8);
		bool coveredLight = mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vc();
		CancellationTokenSource measurementStop = CancellationTokenSource.CreateLinkedTokenSource(ct);
		try
		{
			int thermalStopped = 0;
			CancellationTokenSource stop = new CancellationTokenSource();
			try
			{
				Task task = Task.Run(delegate
				{
					while (!stop.IsCancellationRequested)
					{
						long tickCount = Environment.TickCount64;
						GpuLive gpuLive = ReadLive();
						long tickCount2 = Environment.TickCount64;
						if (coveredLight)
						{
							Func<GpuLive, bool> func = stopOnSample2;
							if (func != null && func(gpuLive))
							{
								Interlocked.Exchange(ref thermalStopped, 1);
								measurementStop.Cancel();
							}
						}
						if (gpuLive.Any)
						{
							lock (samples)
							{
								samples.Add(gpuLive);
								if (coveredLight && coverageSamples.Count < 4096)
								{
									coverageSamples.Add(new LightCoverageSample(tickCount, tickCount2, gpuLive.ClockMhz, gpuLive.CoreMv, gpuLive.LoadPct, gpuLive.PowerW, gpuLive.EdgeC, gpuLive.HotspotC));
								}
							}
							_lastLive = new LiveStamp(gpuLive, Environment.TickCount64);
						}
						Thread.Sleep(1000 / hz);
					}
				});
				try
				{
					BenchRunResult item = RunBench(seconds, measurementStop.Token, mode);
					if (coveredLight)
					{
						stop.Cancel();
						task.GetAwaiter().GetResult();
					}
					if (thermalStopped != 0)
					{
						item = new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.CoverageUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNt()));
					}
					bool timedOut = item.TimedOut;
					LoadStats loadStats;
					lock (samples)
					{
						loadStats = Summarize(samples);
					}
					if (coveredLight)
					{
						LightWorkTrace lightTrace = item.LightTrace;
						if ((object)lightTrace != null)
						{
							loadStats = loadStats with
							{
								LightCoverage = new LightCoverageEvidence(lightTrace, CurrentHwSignature, coverageSamples.ToArray())
							};
						}
					}
					_lastBenchStats = loadStats;
					if (!item.Failure.Present)
					{
						CheckPinHeld(loadStats);
					}
					JournalBench(seconds, hz, item.Score, item.Hash, timedOut, ct, loadStats, item.Failure, item.WorkerExitCode);
					return (Result: item, Stats: loadStats);
				}
				finally
				{
					stop.Cancel();
					try
					{
						if (coveredLight)
						{
							task.GetAwaiter().GetResult();
						}
						else
						{
							task.Wait(500);
						}
					}
					catch
					{
					}
				}
			}
			finally
			{
				if (stop != null)
				{
					((IDisposable)stop).Dispose();
				}
			}
		}
		finally
		{
			if (measurementStop != null)
			{
				((IDisposable)measurementStop).Dispose();
			}
		}
	}

	private static float? Pick(float? measured, Func<float?>? fallback)
	{
		return measured ?? fallback?.Invoke();
	}

	private static double C4(int n)
	{
		return NoiseRules.C4(n);
	}

	private NoiseFloor StoredNoise()
	{
		AgentSettings settings = _settings.Settings;
		if (settings.GpuNoiseHwSignature != CurrentHwSignature || settings.GpuNoiseScorePct <= 0.0)
		{
			return NoiseFloor.Unknown;
		}
		return new NoiseFloor(settings.GpuNoiseScorePct, settings.GpuNoisePowerW, settings.GpuNoiseTempC, settings.GpuNoiseMvSd, (settings.GpuNoiseMvQuantum > 0.0) ? settings.GpuNoiseMvQuantum : 5.0, (settings.GpuNoiseTempQuantum > 0.0) ? settings.GpuNoiseTempQuantum : 1.0, (settings.GpuNoisePowerQuantum > 0.0) ? settings.GpuNoisePowerQuantum : 1.0, Measured: true, settings.GpuNoisePinned, Math.Max(1, settings.GpuNoiseRuns));
	}

	private bool PersistNoiseIfBetter(NoiseFloor n)
	{
		if (!n.Measured)
		{
			return false;
		}
		NoiseFloor noiseFloor = StoredNoise();
		if (noiseFloor.Measured && noiseFloor.Rank > n.Rank)
		{
			return false;
		}
		AgentSettings settings = _settings.Settings;
		settings.GpuNoiseScorePct = n.ScorePct;
		settings.GpuNoisePowerW = n.PowerW;
		settings.GpuNoiseTempC = n.TempC;
		settings.GpuNoiseMvSd = n.MvSd;
		settings.GpuNoiseMvQuantum = n.MvQuantum;
		settings.GpuNoiseTempQuantum = n.TempQuantum;
		settings.GpuNoisePowerQuantum = n.PowerQuantum;
		settings.GpuNoiseHwSignature = CurrentHwSignature;
		settings.GpuNoiseFanCond = FanCondition;
		settings.GpuNoisePinned = n.Pinned;
		settings.GpuNoiseRuns = n.Runs;
		_settings.Save();
		return true;
	}

	private (double Score, string Hash, LoadStats Stats, NoiseFloor Noise) BenchNoise(int runs, int seconds, CancellationToken ct)
	{
		List<BenchObserved> list = new List<BenchObserved>();
		string item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		LoadStats item2 = LoadStats.Empty;
		for (int i = 0; i < Math.Max(2, runs); i++)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			var (num, text, loadStats) = BenchSampled(seconds, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			if (num <= 0.0)
			{
				return (Score: 0.0, Hash: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Stats: loadStats, Noise: StoredNoise());
			}
			list.Add(ToObserved(num, text, loadStats, timedOut: false, sampled: true));
			item = text;
			item2 = loadStats;
		}
		int count = list.Count;
		double item3 = ((count > 0) ? list.Average((BenchObserved b) => b.Score) : 0.0);
		bool flag = PinnedEffective && FanCondition.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNU(), StringComparison.Ordinal);
		NoiseFloor noiseFloor = NoiseRules.Fresh(list, flag, EngineTuning.Builtin.Noise);
		NoiseFloor noiseFloor2 = StoredNoise();
		NoiseFloor noiseFloor3 = NoiseRules.Winner(noiseFloor, noiseFloor2);
		if (PersistNoiseIfBetter(noiseFloor))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNu() + FanCondition + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH() + noiseFloor.Brief());
		}
		if (count >= 2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 9);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNV());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNv());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(noiseFloor.Brief());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNW());
			defaultInterpolatedStringHandler.AppendFormatted(((object)noiseFloor3 == noiseFloor) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNw() + _settings.Settings.GpuNoiseFanCond + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi() + noiseFloor2.Brief()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNX());
			defaultInterpolatedStringHandler.AppendFormatted((noiseFloor3.ScoreGainFactor - 1.0) * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNx());
			defaultInterpolatedStringHandler.AppendFormatted(noiseFloor3.UnstableRatio, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNY());
			defaultInterpolatedStringHandler.AppendFormatted(noiseFloor3.TempFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNy());
			defaultInterpolatedStringHandler.AppendFormatted(noiseFloor3.PowerFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNZ());
			defaultInterpolatedStringHandler.AppendFormatted(noiseFloor3.MvFloor, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return (Score: item3, Hash: item, Stats: item2, Noise: noiseFloor3);
	}

	private static (double Mean, double Sd, double Min, double Max) Stat(List<double> v)
	{
		return NoiseRules.Stat(v);
	}

	public async Task<string> SelfTestAsync(int runs = 5, CancellationToken ct = default(CancellationToken))
	{
		if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt();
		}
		RuntimeStatus.BenchmarkRunning = true;
		GpuFanCurveService.FanHold hold = await TakeFanAsync();
		StringBuilder stringBuilder = new StringBuilder();
		string result;
		try
		{
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDP());
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDp());
			handler.AppendFormatted(GpuInfo.PrimarySignature);
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(33, 3, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDQ());
			handler.AppendFormatted(FanCondition);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDq());
			handler.AppendFormatted(CurrentHwSignature);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDR());
			handler.AppendFormatted(SampleHz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJg());
			stringBuilder4.AppendLine(ref handler);
			if (IsAmd)
			{
				AmdGpuService.CanWrite(force: true);
				_amdOdnPowerUnknownRun = false;
				_amdRunPowerWrittenPct = null;
				try
				{
					AmdRunResetTune();
				}
				catch
				{
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(15, 2, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDr());
				handler.AppendFormatted(AmdGpuService.WriteSupported ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeX());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				handler.AppendFormatted(AmdGpuService.LastWriteError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				stringBuilder5.AppendLine(ref handler);
			}
			else
			{
				GpuRecoveryClockResult gpuRecoveryClockResult = LeverIo.ReadCoreOffsetForRecovery(_helper);
				if (!gpuRecoveryClockResult.HasResponse || !gpuRecoveryClockResult.Ok || gpuRecoveryClockResult.PhysicalGpuCount.GetValueOrDefault() != 1 || Math.Abs((long)gpuRecoveryClockResult.DeltaKhz) > 1000)
				{
					throw new MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDS()));
				}
			}
			Progress<string> progress = new Progress<string>(delegate
			{
			});
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDs());
			WarmUp(progress, ct);
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			List<double> list4 = new List<double>();
			List<double> list5 = new List<double>();
			List<double> list6 = new List<double>();
			List<double> list7 = new List<double>();
			List<double> list8 = new List<double>();
			List<double> list9 = new List<double>();
			for (int i = 0; i < Math.Clamp(runs, 2, 20); i++)
			{
				if (ct.IsCancellationRequested)
				{
					break;
				}
				var (num, _, loadStats) = BenchSampled(10, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				if (num <= 0.0)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuX());
					handler.AppendFormatted(i + 1, -2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDT());
					stringBuilder6.AppendLine(ref handler);
					continue;
				}
				list.Add(num);
				float? w = loadStats.W;
				if (w.HasValue)
				{
					float valueOrDefault = w.GetValueOrDefault();
					list2.Add(valueOrDefault);
				}
				w = loadStats.Mv;
				if (w.HasValue)
				{
					float valueOrDefault2 = w.GetValueOrDefault();
					list3.Add(valueOrDefault2);
				}
				w = loadStats.PeakMv;
				if (w.HasValue)
				{
					float valueOrDefault3 = w.GetValueOrDefault();
					list4.Add(valueOrDefault3);
				}
				w = loadStats.MvStep;
				if (w.HasValue)
				{
					float valueOrDefault4 = w.GetValueOrDefault();
					list7.Add(valueOrDefault4);
				}
				w = loadStats.WStep;
				if (w.HasValue)
				{
					float valueOrDefault5 = w.GetValueOrDefault();
					list9.Add(valueOrDefault5);
				}
				w = loadStats.Mhz;
				if (w.HasValue)
				{
					float valueOrDefault6 = w.GetValueOrDefault();
					list5.Add(valueOrDefault6);
				}
				w = loadStats.EdgeC;
				if (w.HasValue)
				{
					float valueOrDefault7 = w.GetValueOrDefault();
					list6.Add(valueOrDefault7);
				}
				w = loadStats.EdgeStep;
				if (w.HasValue)
				{
					float valueOrDefault8 = w.GetValueOrDefault();
					list8.Add(valueOrDefault8);
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 3, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DuX());
				handler.AppendFormatted(i + 1, -2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDt());
				handler.AppendFormatted(num, 7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
				handler.AppendFormatted(loadStats.Brief());
				stringBuilder7.AppendLine(ref handler);
			}
			(double, double, double, double) tuple2 = Stat(list);
			(double, double, double, double) tuple3 = Stat(list2);
			(double, double, double, double) tuple4 = Stat(list3);
			(double, double, double, double) tuple5 = Stat(list4);
			(double, double, double, double) tuple6 = Stat(list5);
			(double, double, double, double) tuple7 = Stat(list6);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDU() + list.Count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDu());
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(42, 5, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDV());
			handler.AppendFormatted(tuple2.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDv());
			handler.AppendFormatted(tuple2.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			handler.AppendFormatted((tuple2.Item1 > 0.0) ? (tuple2.Item2 / tuple2.Item1 * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDW());
			handler.AppendFormatted(tuple2.Item4 - tuple2.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			handler.AppendFormatted((tuple2.Item1 > 0.0) ? ((tuple2.Item4 - tuple2.Item3) / tuple2.Item1 * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 3, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDw());
			handler.AppendFormatted(tuple3.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDX());
			handler.AppendFormatted(tuple3.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDx());
			handler.AppendFormatted(tuple3.Item4 - tuple3.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(40, 3, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDY());
			handler.AppendFormatted(tuple4.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDy());
			handler.AppendFormatted(tuple4.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDZ());
			handler.AppendFormatted(tuple4.Item4 - tuple4.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			stringBuilder10.AppendLine(ref handler);
			double num2 = ((list7.Count > 0) ? list7.Min() : 0.0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDz());
			defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDy());
			defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDZ());
			defaultInterpolatedStringHandler.AppendFormatted(tuple5.Item4 - tuple5.Item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdA());
			defaultInterpolatedStringHandler.AppendFormatted((num2 > 0.0) ? (num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			stringBuilder.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gda());
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdB());
			handler.AppendFormatted(tuple6.Item1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdb());
			handler.AppendFormatted(tuple6.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			stringBuilder11.AppendLine(ref handler);
			double num3 = ((list6.Count > 1) ? (list6[list6.Count - 1] - list6[0]) : 0.0);
			double value = num3;
			double num4 = ((list8.Count > 0) ? list8.Min() : 0.0);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(65, 5, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdC());
			handler.AppendFormatted((list6.Count > 0) ? list6[0] : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdc());
			double value2 = ((list6.Count > 0) ? list6[list6.Count - 1] : 0.0);
			handler.AppendFormatted(value2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdD());
			handler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdd());
			handler.AppendFormatted(tuple7.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdA());
			handler.AppendFormatted((num4 > 0.0) ? (num4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdE());
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(66, 3, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gde());
			handler.AppendFormatted((tuple2.Item1 > 0.0) ? (2.0 * tuple2.Item2 / tuple2.Item1 * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdF());
			handler.AppendFormatted(1.01, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dIc());
			handler.AppendFormatted((tuple2.Item2 > 0.0) ? (0.010000000000000009 * tuple2.Item1 / tuple2.Item2) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdf());
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdG());
			handler.AppendFormatted(2.0 * tuple3.Item2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdg());
			handler.AppendFormatted((tuple3.Item2 > 0.0) ? (3.0 / tuple3.Item2) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdf());
			stringBuilder14.AppendLine(ref handler);
			double value3 = Math.Max(2.0 * tuple7.Item2, num4);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdH());
			defaultInterpolatedStringHandler.AppendFormatted(value3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdh());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2;
			if (!(num4 > 0.0))
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdI());
				defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			stringBuilder.AppendLine(text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			double value4 = Math.Max(2.0 * tuple5.Item2, num2);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdi());
			defaultInterpolatedStringHandler.AppendFormatted(value4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text4;
			if (!(num2 > 0.0))
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdJ());
				defaultInterpolatedStringHandler.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEd());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			stringBuilder.AppendLine(text3 + text4);
			stringBuilder.AppendLine();
			bool flag = list6.Count > 1 && Math.Abs(value) <= Math.Max(2.0 * tuple7.Item2, Math.Max(num4, 1.0));
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(35, 3, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdj());
			handler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdK());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZh());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdL());
			handler.AppendFormatted(Math.Abs(value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdl());
			handler.AppendFormatted(Math.Max(2.0 * tuple7.Item2, Math.Max(num4, 1.0)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
			stringBuilder15.AppendLine(ref handler);
			if (!flag)
			{
				stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdM());
				stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdm());
				stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdN());
				stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdn());
			}
			int count = list.Count;
			if (count >= 2)
			{
				double num5 = C4(count);
				NoiseFloor noiseFloor = new NoiseFloor((tuple2.Item1 > 0.0) ? (tuple2.Item2 / num5 / tuple2.Item1 * 100.0) : 0.0, tuple3.Item2 / num5, tuple7.Item2 / num5, tuple5.Item2 / num5, (num2 > 0.0) ? num2 : 5.0, (num4 > 0.0) ? num4 : 1.0, (list9.Count > 0) ? list9.Min() : 1.0, Measured: true, PinnedEffective, count);
				stringBuilder.AppendLine();
				string value5;
				if (!PersistNoiseIfBetter(noiseFloor))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(66, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdO());
					defaultInterpolatedStringHandler.AppendFormatted(StoredNoise().Rank);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdo());
					defaultInterpolatedStringHandler.AppendFormatted(noiseFloor.Rank);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					value5 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdP());
					defaultInterpolatedStringHandler.AppendFormatted(noiseFloor.Rank);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciV());
					defaultInterpolatedStringHandler.AppendFormatted(count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
					defaultInterpolatedStringHandler.AppendFormatted(noiseFloor.Pinned ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdp());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					value5 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				stringBuilder.AppendLine(value5);
				stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gdq() + FanCondition + (_pinBroken ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GdR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			result = stringBuilder.ToString();
		}
		finally
		{
			await ReleaseFanAsync(hold);
			if (IsAmd)
			{
				try
				{
					AmdRunResetTune();
				}
				catch
				{
				}
			}
			RuntimeStatus.BenchmarkRunning = false;
			Volatile.Write(ref _running, 0);
		}
		return result;
	}

	private (double Score, string Hash) BenchBurst(int seconds, CancellationToken ct)
	{
		string journalWhy = _journalWhy;
		_journalWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNz() + journalWhy;
		try
		{
			return BenchBurstCore(seconds, ct);
		}
		finally
		{
			_journalWhy = journalWhy;
		}
	}

	private (double Score, string Hash) BenchBurstCore(int seconds, CancellationToken ct)
	{
		BenchRunResult benchRunResult = RunBenchBurst(seconds, ct);
		RequireMeasurement(benchRunResult.Failure);
		return (Score: benchRunResult.Score, Hash: benchRunResult.Hash);
	}

	private static (double Score, string Hash) Bench(int seconds = 10, CancellationToken ct = default(CancellationToken), string mode = "")
	{
		BenchRunResult benchRunResult = RunBench(seconds, ct, mode);
		RequireMeasurement(benchRunResult.Failure);
		return (Score: benchRunResult.Score, Hash: benchRunResult.Hash);
	}

	internal static BenchObserved ToObserved(double score, string hash, LoadStats st, bool timedOut, bool sampled, Func<float?>? clockBack = null, Func<float?>? hotBack = null, bool pinBroken = false)
	{
		float? edgeC = st.EdgeC;
		float? hotC = ((!sampled) ? null : (st.MaxHotC ?? hotBack?.Invoke()));
		float? w = st.W;
		float? mhz = ((!sampled) ? st.Mhz : (st.Mhz ?? clockBack?.Invoke()));
		float? mv = st.Mv;
		float? peakMv = st.PeakMv;
		float? fanPct = st.FanPct;
		int n = st.N;
		bool timedOut2 = timedOut;
		bool sampled2 = sampled;
		float? maxEdgeC = st.MaxEdgeC;
		float? maxHotC = st.MaxHotC;
		float? mvStep = st.MvStep;
		float? edgeStep = st.EdgeStep;
		float? wStep = st.WStep;
		float? mvIqr = st.MvIqr;
		float? wIqr = st.WIqr;
		float? memC = st.MemC;
		int hz = (sampled ? SampleHz : 0);
		float? inLoadMhz = (sampled ? st.Mhz : null);
		bool pinBroken2 = pinBroken;
		LightCoverageEvidence lightCoverage = st.LightCoverage;
		float? inLoadClockUpperMhz = (sampled ? st.MhzUpper : null);
		float? inLoadClockStepMhz = (sampled ? st.MhzStep : null);
		return new BenchObserved(score, hash, edgeC, hotC, w, mhz, mv, peakMv, fanPct, n, timedOut2, sampled2, maxEdgeC, maxHotC, mvStep, edgeStep, wStep, mvIqr, wIqr, pinBroken2, memC, hz, inLoadMhz, default(MeasurementFailure), null, lightCoverage, inLoadClockUpperMhz, inLoadClockStepMhz);
	}

	internal static BenchObserved ToObserved(BenchRunResult result, LoadStats stats, bool sampled, Func<float?>? clockBack = null, Func<float?>? hotBack = null, bool pinBroken = false)
	{
		if (result.Failure.Present)
		{
			double score = result.Score;
			string hash = result.Hash;
			bool timedOut = result.TimedOut;
			bool sampled2 = sampled;
			MeasurementFailure failure = result.Failure;
			return new BenchObserved(score, hash, null, null, null, null, null, null, null, 0, timedOut, sampled2, null, null, null, null, null, null, null, PinBroken: false, null, 0, null, failure);
		}
		return ToObserved(result.Score, result.Hash, stats, result.TimedOut, sampled, clockBack, hotBack, pinBroken)with
		{
			WorkerExitCode = result.WorkerExitCode
		};
	}

	private NvGpuPort BuildEnginePort(CancellationToken ct, Func<float?>? gpuTemp, Func<float?>? gpuHotspot, Func<float?>? gpuClock, EngineTuning tuning)
	{
		Func<float?> gpuClock2 = gpuClock;
		Func<float?> gpuHotspot2 = gpuHotspot;
		Func<float?> gpuTemp2 = gpuTemp;
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG();
		return new NvGpuPort(_helper, delegate(int seconds, bool sampled)
		{
			(BenchRunResult Result, LoadStats Stats) tuple = ReadBench(seconds, sampled, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			BenchRunResult item = tuple.Result;
			LoadStats item2 = tuple.Stats;
			double score = item.Score;
			string hash = item.Hash;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(18, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
			defaultInterpolatedStringHandler2.AppendFormatted(why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNT());
			defaultInterpolatedStringHandler2.AppendFormatted(score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler2.AppendFormatted((hash.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ded() + hash) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			TallyBench(item, ct.IsCancellationRequested);
			return ToObserved(item, item2, sampled, gpuClock2, gpuHotspot2, _pinBroken);
		}, () => ct.IsCancellationRequested ? AbortReason.Cancelled : (_gameTracker.IsGameActive ? AbortReason.GameStarted : AbortReason.None), () => (gpuTemp2?.Invoke(), gpuHotspot2?.Invoke()), null, delegate(int seconds)
		{
			BenchRunResult result = RunBenchBurst(seconds, ct);
			TallyBench(result, ct.IsCancellationRequested);
			return ToObserved(result, LoadStats.Empty, sampled: false, null, null, _pinBroken);
		}, delegate(string w)
		{
			why = w;
			JournalPhase(w);
		}, delegate(int khz)
		{
			if (khz > 0)
			{
				MarkCoreAttempt(khz);
			}
			else
			{
				ClearCoreAttempt();
			}
		}, delegate(int pct)
		{
			GpuFanCurveService.FanHold activeHold = _activeHold;
			if (activeHold != null && activeHold.Pinned && !_pinBroken && pct > activeHold.Pct && activeHold.RaiseToAsync(pct).GetAwaiter().GetResult())
			{
				FanCondition = activeHold.Describe();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCz());
				defaultInterpolatedStringHandler.AppendFormatted(activeHold.Pct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GCY());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}, delegate
		{
		}, null, null, tuning, null, null, memLeverOnly: false, null, 2000, 2000, _nvRecovery);
	}

	private TuneResult? RunWithEngine(IProgress<string> progress, Func<float?>? gpuTemp, CancellationToken ct, Func<float?>? gpuPowerW, Func<float?>? gpuClock, Func<float?>? gpuHotspot)
	{
		InvalidateRunStartMarks();
		LogConditions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHc());
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHr());
		if (_nvRecovery == null || !_nvRecovery.SetCore(0).Ok)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwp());
			return null;
		}
		EngineTuning.ScanT scan = EngineTuningFactory.From(ActiveRecipe).Scan;
		int num = ClockScanRules.Ceiling(driverAnswered: false, 0, ActiveRecipe.HardCapKhz, scan);
		bool flag = false;
		int num2 = 0;
		try
		{
			(bool Ok, int DeltaKhz, int MinKhz, int MaxKhz, bool Editable, string? Fail) result = _helper.GpuClockGetAsync().GetAwaiter().GetResult();
			bool item = result.Ok;
			int item2 = result.MaxKhz;
			flag = item;
			num2 = item2;
			num = ClockScanRules.Ceiling(item, item2, ActiveRecipe.HardCapKhz, scan);
		}
		catch
		{
		}
		int num3 = CoreFatalKhz();
		int num4 = CoreAnchorKhz();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(94, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnA());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dna());
		defaultInterpolatedStringHandler.AppendFormatted(flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num2 / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHt());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnB());
		defaultInterpolatedStringHandler.AppendFormatted(450);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnb());
		defaultInterpolatedStringHandler.AppendFormatted(ActiveRecipe.HardCapKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnC());
		defaultInterpolatedStringHandler.AppendFormatted((num3 > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num3 / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnc());
		defaultInterpolatedStringHandler.AppendFormatted((num4 > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + num4 / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnD());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		PowerCapPhase.Setup? capSetup = null;
		try
		{
			(int Cur, int Min, int Def) tuple = ReadPowerRangePcm();
			int item3 = tuple.Cur;
			int item4 = tuple.Min;
			int item5 = tuple.Def;
			capSetup = new PowerCapPhase.Setup(0, item5, item4, 0.0, 0.0, 0.0, ActiveRecipe.CapFloorPct, item3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		catch
		{
		}
		EngineTuning engineTuning = EngineTuningFactory.From(ActiveRecipe);
		GpuFanCurveService.FanHold activeHold = _activeHold;
		NvRun.Setup s = new NvRun.Setup(WarmUp: true, (activeHold != null && activeHold.Pinned) ? activeHold.Pct : 0, StoredNoise(), PinnedEffective, engineTuning.Scan.StepKhz, num, num3, num4, _runLevel, gpuTemp != null, capSetup, engineTuning);
		TuneCtx ctx = new TuneCtx
		{
			RecipeTimeoutStrikes = ActiveRecipe.TimeoutStrikes
		};
		NvGpuPort nvGpuPort = BuildEnginePort(ct, gpuTemp, gpuHotspot, gpuClock, engineTuning);
		IGpuPort port = nvGpuPort;
		RunJournal journal = Journal;
		if (journal != null && journal.Alive)
		{
			port = new JournallingPort(nvGpuPort, journal);
		}
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnd());
		_engineRun = true;
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteSetup(journal, s);
		}
		TuneOutcome tuneOutcome;
		try
		{
			tuneOutcome = TunePump.Drive(ctx, NvRun.Run(ctx, s, TuneEngine.Mutation.None), new LiveCardSink(port, writesToRealSettings: true, new RunEffects(this, progress, engineTuning), engineTuning));
		}
		finally
		{
			_engineRun = false;
			JournalPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG());
		}
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteOutcome(journal, ctx, tuneOutcome);
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnE());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Finished ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pX());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Trace.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhN());
		defaultInterpolatedStringHandler.AppendFormatted(tuneOutcome.Shipped);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (!tuneOutcome.Finished)
		{
			LastMeasurementFailure = tuneOutcome.Failure;
			string lastStopNote = (tuneOutcome.Failure.Present ? MeasurementStopText(tuneOutcome.Failure) : ((tuneOutcome.Human.Length > 0) ? tuneOutcome.Human : ((tuneOutcome.Reason != AbortReason.ThermalBrake) ? ((tuneOutcome.Reason == AbortReason.BenchTimedOut) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dne() : null) : BrakeStopNote())));
			LastStopNote = lastStopNote;
			string value = ((tuneOutcome.Reason == AbortReason.Cancelled) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHz() : ((!tuneOutcome.Failure.Present) ? ((tuneOutcome.Human.Length > 0) ? tuneOutcome.Human : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhR()) : MeasurementStopText(tuneOutcome.Failure)));
			progress.Report(value);
			return null;
		}
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhr());
		ResultAssembler.Assembled assembled = ResultAssembler.Assemble(ctx, new ResultAssembler.Inputs(_runLevel, CurrentHwSignature, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), PinnedEffective, gpuTemp?.Invoke(), gpuPowerW?.Invoke()), TuneEngine.Mutation.None);
		if (journal != null && journal.Alive)
		{
			EngineJournal.WriteResult(journal, assembled.Result);
		}
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHz());
			return null;
		}
		AgentSettingsProjection.Commit(_settings.Settings, assembled.Result);
		ApplyLevel(EffectiveLevel(_settings.Settings.GpuTuneLevel, _settings.Settings.GpuTuneRecipeMaxLevel));
		_settings.Save();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(138, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnF());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.OffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnf());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.ColdBaseline, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhU());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.StockHotScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhu());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.TunedScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.deD());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhV());
		defaultInterpolatedStringHandler.AppendFormatted((assembled.ReportBaseline > 0.0) ? ((assembled.TunedScore - assembled.ReportBaseline) / assembled.ReportBaseline * 100.0) : 0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnG());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.TempStock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dng());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.TempEff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnH());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		var (text, text2) = JudgeOutcome(new TuneJudgeInput(IsAmd: false, assembled.OffsetKhz, assembled.UvDeltaMv, 0, assembled.EffLockMhz, 0.0, assembled.PowerStock, assembled.PowerEff, assembled.TempStock, assembled.TempEff, assembled.PowerFloor, assembled.TempFloor, EffCapPcm: assembled.EffCapPcm, MaxCoolSaved: assembled.MaxCoolSaved));
		RunEndInvariantGuard(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHc());
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnh() + text + ((text2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())));
		return new TuneResult(assembled.OffsetKhz, assembled.ReportBaseline, assembled.TunedScore, assembled.TempStock, assembled.TempEff, assembled.PowerStock, assembled.PowerEff, text, text2);
	}

	internal static async Task<MeasurementFailure> FinalizeNativeRunAsync(bool isAmd, Func<Task> releaseFan, Func<Task> resetStock, MeasurementFailure initialFailure = default(MeasurementFailure), Func<MeasurementFailure>? nativeFailure = null, Func<Task<bool>>? recover = null)
	{
		Func<MeasurementFailure> nativeFailure2 = nativeFailure;
		Func<Task<bool>> recover2 = recover;
		bool observeNative = isAmd || nativeFailure2 != null;
		if (nativeFailure2 == null)
		{
			nativeFailure2 = () => AmdIoSession.LastFailure;
		}
		if (recover2 == null)
		{
			recover2 = () => Task.Run((Func<bool>)AmdIoSession.TryRestorePending);
		}
		MeasurementFailure first = initialFailure;
		bool recoveryAttempted = false;
		Observe();
		await RecoverOnce().ConfigureAwait(continueOnCapturedContext: false);
		await Step(releaseFan, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gcu()).ConfigureAwait(continueOnCapturedContext: false);
		await RecoverOnce().ConfigureAwait(continueOnCapturedContext: false);
		if (!isAmd || !first.Present)
		{
			await Step(resetStock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcV()).ConfigureAwait(continueOnCapturedContext: false);
		}
		await RecoverOnce().ConfigureAwait(continueOnCapturedContext: false);
		Observe();
		return first;
		void Capture(MeasurementFailure failure)
		{
			if (!first.Present && failure.Present)
			{
				first = failure;
			}
		}
		void Observe()
		{
			if (observeNative)
			{
				Capture(nativeFailure2());
			}
		}
		async Task RecoverOnce()
		{
			if (!(!isAmd || !first.Present || recoveryAttempted))
			{
				recoveryAttempted = true;
				await Step(async delegate
				{
					await recover2().ConfigureAwait(continueOnCapturedContext: false);
				}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.git()).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		async Task Step(Func<Task> operation, string phase)
		{
			try
			{
				await operation().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (MeasurementUnavailableException ex)
			{
				Capture(ex.Failure);
			}
			catch (AmdIoUnavailableException ex2) when (isAmd)
			{
				Capture(ex2.Failure);
			}
			catch (OperationCanceledException)
			{
				Capture(new MeasurementFailure(MeasurementFailureKind.Cancelled, 0, phase));
			}
			catch (Exception ex4)
			{
				Capture(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, phase + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex4.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex4.Message));
			}
			Observe();
		}
	}

	internal static bool PublicRunProducedResult(bool measuredResult, MeasurementFailure cleanupFailure)
	{
		if (measuredResult)
		{
			return !cleanupFailure.Present;
		}
		return false;
	}

	internal static T PublicRunResult<T>(T result, MeasurementFailure cleanupFailure)
	{
		if (!cleanupFailure.Present)
		{
			return result;
		}
		return default(T);
	}

	private void RecordPublicCleanupFailure(MeasurementFailure cleanupFailure, IProgress<string> progress, bool validation = false)
	{
		if (cleanupFailure.Present)
		{
			bool flag = !LastMeasurementFailure.Present;
			LastMeasurementFailure = cleanupFailure;
			if (validation && flag)
			{
				LastMemValidateStopReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEA();
			}
			LastStopNote = ((validation && flag) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEB() : MeasurementStopText(cleanupFailure));
			progress.Report(LastStopNote);
		}
	}

	internal static StepDown PlanStepDown(bool tuneLive, int effectiveLevel, bool hasLevelBase, bool vramLive, string memProfile, bool leverFollowsLevel = true)
	{
		int num = 0;
		int toLevel = 0;
		if (tuneLive)
		{
			num = (int)NormalizeLevel(effectiveLevel);
			toLevel = ((hasLevelBase && leverFollowsLevel && num > 1) ? (num - 1) : 0);
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string vramTo = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (vramLive)
		{
			text = ((Array.IndexOf(MemProfileLadder, memProfile) >= 0) ? memProfile : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
			int num2 = Array.IndexOf(MemProfileLadder, text);
			vramTo = ((num2 < MemProfileLadder.Length - 1) ? MemProfileLadder[num2 + 1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		return new StepDown(num, toLevel, text, vramTo);
	}

	internal static bool LiveLeverFollowsLevel(AgentSettings s, string mode, bool isAmd)
	{
		mode = (mode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).ToLowerInvariant();
		if (isAmd)
		{
			if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()))
			{
				if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()))
				{
					if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
					{
						if (!s.GpuTuneAmdMaxCoolFactoryVolt)
						{
							return s.GpuTuneAmdUvDeltaMv < 0;
						}
						return false;
					}
					return false;
				}
				if (s.GpuTuneAmdUvDeltaMv < 0)
				{
					return !s.GpuTuneAmdUvBoughtClock;
				}
				return false;
			}
			return true;
		}
		if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()) && !(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()))
		{
			if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
			{
				if (s.GpuTuneL3McLockMhz > 0)
				{
					return s.GpuTuneL3McOffKhz > 0;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	internal static bool StepChangesLiveLever(AgentSettings s, string mode, bool isAmd, bool overdriveN, int from, int to)
	{
		(int, int, int, int, int) tuple = DeriveLevelsFromSettings(s, from, isAmd && overdriveN);
		(int, int, int, int, int) tuple2 = DeriveLevelsFromSettings(s, to, isAmd && overdriveN);
		mode = (mode ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).ToLowerInvariant();
		if (isAmd)
		{
			if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()))
			{
				if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() || mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					if (tuple2.Item3 != tuple.Item3)
					{
						return tuple2.Item3 < 0;
					}
					return false;
				}
				return false;
			}
			if (tuple2.Item1 != tuple.Item1 || tuple2.Item3 != tuple.Item3)
			{
				if (tuple2.Item1 == 0)
				{
					return tuple2.Item3 != 0;
				}
				return true;
			}
			return false;
		}
		if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir()))
		{
			if (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()))
			{
				if (mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg())
				{
					int item = tuple2.Item4;
					int item2 = tuple2.Item5;
					int item3 = tuple.Item4;
					int item4 = tuple.Item5;
					if (item == item3)
					{
						return item2 != item4;
					}
					return true;
				}
				return false;
			}
			return tuple2.Item2 != tuple.Item2;
		}
		if (tuple2.Item1 != tuple.Item1)
		{
			return tuple2.Item1 != 0;
		}
		return false;
	}

	internal static (bool Tune, bool Vram) LiveHalves(string liveProfile)
	{
		if (liveProfile.Length != 0)
		{
			if (!(liveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx()))
			{
				return (Tune: true, Vram: liveProfile.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnI(), StringComparison.Ordinal));
			}
			return (Tune: false, Vram: true);
		}
		return (Tune: false, Vram: false);
	}

	internal static (DateTime Utc, bool Clamped) HandledClamp(long settingsTicks, long mirrorTicks, DateTime nowUtc)
	{
		long ticks = Math.Clamp(Math.Max(settingsTicks, mirrorTicks), 0L, DateTime.MaxValue.Ticks);
		DateTime dateTime = new DateTime(ticks, DateTimeKind.Utc);
		if (!(dateTime > nowUtc.AddMinutes(5.0)))
		{
			return (Utc: dateTime, Clamped: false);
		}
		return (Utc: nowUtc.AddMinutes(-1.0), Clamped: true);
	}

	internal static DateTime EffectiveHandledUtc(AgentSettings s, DateTime nowUtc)
	{
		long handledMirrorTicks = GpuLiveJournal.HandledMirrorTicks;
		(DateTime Utc, bool Clamped) tuple = HandledClamp(s.GpuTuneFailHandledTicks, handledMirrorTicks, nowUtc);
		var (dateTime, _) = tuple;
		if (!tuple.Clamped)
		{
			return dateTime;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(134, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dni());
		defaultInterpolatedStringHandler.AppendFormatted(Z(new DateTime(Math.Clamp(Math.Max(s.GpuTuneFailHandledTicks, handledMirrorTicks), 0L, DateTime.MaxValue.Ticks), DateTimeKind.Utc)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgd());
		defaultInterpolatedStringHandler.AppendFormatted(Z(nowUtc));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnJ());
		defaultInterpolatedStringHandler.AppendFormatted(Z(dateTime));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnj());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		s.GpuTuneFailHandledTicks = dateTime.Ticks;
		GpuLiveJournal.NoteHandled(dateTime);
		return dateTime;
	}

	private static string Z(DateTime utc)
	{
		return utc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnK();
	}

	internal static StepDown? ChargeGpuFailure(AgentSettingsService settings, GpuFailure f, bool? isAmd = null, bool? overdriveN = null, DateTime? nowUtc = null)
	{
		lock (ChargeGate)
		{
			AgentSettings settings2 = settings.Settings;
			DateTime nowUtc2 = nowUtc ?? DateTime.UtcNow;
			DateTime dateTime = EffectiveHandledUtc(settings2, nowUtc2);
			if (!f.SkipHandledCheck && f.AtUtc <= dateTime)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
				defaultInterpolatedStringHandler.AppendFormatted(f.Trigger);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
				defaultInterpolatedStringHandler.AppendFormatted(Z(f.AtUtc));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnk());
				defaultInterpolatedStringHandler.AppendFormatted(Z(dateTime));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnL());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			long ticks = (settings2.GpuTuneFailHandledTicks = Math.Max(dateTime.Ticks, f.HandledThroughUtc.Ticks));
			MarkProfileCleared(settings);
			StepDown value = StepDownAfterCrash(settings, f.LiveProfile, f.Trigger, isAmd, overdriveN, f);
			if (!value.Any)
			{
				settings.Save(durable: true);
			}
			GpuLiveJournal.NoteHandled(new DateTime(ticks, DateTimeKind.Utc));
			return value;
		}
	}

	internal static void RecordEvidenceOnDefaults(AgentSettingsService settings, GpuFailure? f, DateTime nowUtc)
	{
		lock (ChargeGate)
		{
			AgentSettings settings2 = settings.Settings;
			if ((object)f != null && f.GpuSpecific && f.VramKhz > 0 && LiveHalves(f.LiveProfile).Vram)
			{
				RecordMemCrash(settings2, f.VramKhz, f.CardKey, WhyOf(f));
			}
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnl();
			string text2;
			if ((object)f != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnM());
				defaultInterpolatedStringHandler.AppendFormatted(f.Trigger);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
				defaultInterpolatedStringHandler.AppendFormatted(Z(f.AtUtc));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnm());
				defaultInterpolatedStringHandler.AppendFormatted(f.LiveProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnN());
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			LogService.Warn(text + text2);
			settings.Save(durable: true);
		}
	}

	internal static void RecordSupersededCap(AgentSettingsService settings, GpuFailure f)
	{
		lock (ChargeGate)
		{
			(int, int) tuple = (settings.Settings.GpuTuneMemCrashKhz, settings.Settings.GpuTuneMemOffsetKhz);
			RecordMemCrash(settings.Settings, f.VramKhz, f.CardKey, WhyOf(f));
			int gpuTuneMemCrashKhz = settings.Settings.GpuTuneMemCrashKhz;
			int gpuTuneMemOffsetKhz = settings.Settings.GpuTuneMemOffsetKhz;
			(int, int) tuple2 = tuple;
			if (gpuTuneMemCrashKhz != tuple2.Item1 || gpuTuneMemOffsetKhz != tuple2.Item2)
			{
				settings.Save(durable: true);
			}
		}
	}

	internal static string WhyOf(GpuFailure f)
	{
		return f.Trigger + ((f.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH() && f.Evidence.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + f.Evidence) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + f.AtUtc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djE(), CultureInfo.InvariantCulture);
	}

	internal static StepDown StepDownAfterCrash(AgentSettingsService settings, string liveProfile, string trigger, bool? isAmd = null, bool? overdriveN = null, GpuFailure? failure = null)
	{
		AgentSettings settings2 = settings.Settings;
		(bool Tune, bool Vram) tuple = LiveHalves(liveProfile);
		bool item = tuple.Tune;
		bool item2 = tuple.Vram;
		int num = EffectiveLevel(settings2.GpuTuneLevel, settings2.GpuTuneRecipeMaxLevel);
		int num2 = (((object)failure == null || failure.LevelAtFailure <= 0) ? num : EffectiveLevel(failure.LevelAtFailure, settings2.GpuTuneRecipeMaxLevel));
		int effectiveLevel = num2;
		bool hasLevelBase = settings2.GpuTuneL3CoreKhz > 0 || settings2.GpuTuneL3UvOffKhz > 0 || settings2.GpuTuneL3AmdUvMv < 0;
		string text = liveProfile.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		bool flag = isAmd ?? CalibrationVendorIsAmd(settings2);
		bool flag2 = flag && (overdriveN ?? AmdGpuService.IsOverdriveN);
		bool leverFollowsLevel = item && LiveLeverFollowsLevel(settings2, text, flag);
		StepDown stepDown = PlanStepDown(item, effectiveLevel, hasLevelBase, item2, settings2.GpuTuneMemProfile, leverFollowsLevel);
		string text2 = failure?.Trigger ?? trigger;
		string trigger2 = ((text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK() && failure?.Where == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBf() : text2);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (stepDown.ToLevel > 0 && IdentityHeldNow)
		{
			if (settings2.GpuTuneLevelStepHeld.Length == 0)
			{
				settings2.GpuTuneLevelStepHeld = SerializeNotice(new CrashNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), 1, Remembered: true, Finished: true, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()), Retry: true, stepDown.FromLevel, stepDown.ToLevel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), trigger2, 0, 0, text));
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
				defaultInterpolatedStringHandler.AppendFormatted(TriggerLogText(text2, failure));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnm());
				defaultInterpolatedStringHandler.AppendFormatted(liveProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnn());
				defaultInterpolatedStringHandler.AppendFormatted(stepDown.FromLevel);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnO());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dno());
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
				defaultInterpolatedStringHandler.AppendFormatted(TriggerLogText(text2, failure));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnm());
				defaultInterpolatedStringHandler.AppendFormatted(liveProfile);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnP());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnp());
				defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneLevelStepHeld);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnQ());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			stepDown = stepDown with
			{
				FromLevel = 0,
				ToLevel = 0
			};
		}
		if (stepDown.ToLevel > 0 && !StepChangesLiveLever(settings2, text, flag, flag2, stepDown.FromLevel, stepDown.ToLevel))
		{
			stepDown = stepDown with
			{
				ToLevel = 0
			};
		}
		if (stepDown.ToLevel > 0 && num <= stepDown.ToLevel)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(90, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnq());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnR());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnr());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			stepDown = stepDown with
			{
				FromLevel = 0,
				ToLevel = 0
			};
		}
		int gpuTuneMemCrashKhz = settings2.GpuTuneMemCrashKhz;
		if (item2 && (object)failure != null && failure.GpuSpecific && failure.VramKhz > 0)
		{
			RecordMemCrash(settings2, failure.VramKhz, failure.CardKey, WhyOf(failure));
		}
		bool flag3 = settings2.GpuTuneMemCrashKhz != gpuTuneMemCrashKhz;
		if (!stepDown.Any)
		{
			return stepDown;
		}
		if (stepDown.TuneTurnedOff)
		{
			settings2.GpuTuneMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			settings2.GpuTuneCrashOffMode = text;
			settings.Save();
		}
		else if (stepDown.FromLevel > 0)
		{
			settings2.GpuTuneLevel = stepDown.ToLevel;
			settings.Save();
			ApplyLevelTo(settings, stepDown.ToLevel, flag2);
		}
		if (stepDown.VramTo.Length > 0)
		{
			ApplyMemProfileTo(settings, stepDown.VramTo);
			settings2.GpuTuneCrashMemFloor = stepDown.VramTo;
		}
		int? num3 = (flag3 ? MemCrashCapNow(settings2) : null);
		GpuVendor vendor = ((!num3.HasValue || !MemCrashVendorIsAmd(settings2)) ? GpuVendor.Nvidia : GpuVendor.Amd);
		string scan = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO();
		bool system = text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH();
		string utc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy());
		bool tuneTurnedOff = stepDown.TuneTurnedOff;
		int fromLevel = stepDown.FromLevel;
		int toLevel = stepDown.ToLevel;
		string vramTo = stepDown.VramTo;
		int capMhz;
		if (num3.HasValue)
		{
			int valueOrDefault = num3.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				capMhz = MemOffsetUnits.DisplayMhz(valueOrDefault, vendor);
				goto IL_04e8;
			}
		}
		capMhz = 0;
		goto IL_04e8;
		IL_04e8:
		CrashNotice n = new CrashNotice(scan, system, 1, Remembered: true, Finished: true, utc, tuneTurnedOff, fromLevel, toLevel, vramTo, trigger2, capMhz, num3.HasValue ? MemOffsetUnits.DisplayMhz(settings2.GpuTuneMemCrashKhz, vendor) : 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		settings2.GpuTuneCrashNotice = SerializeNotice(n);
		settings.Save(durable: true);
		string[] array = new string[5];
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duw());
		defaultInterpolatedStringHandler.AppendFormatted(TriggerLogText(text2, failure));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnm());
		defaultInterpolatedStringHandler.AppendFormatted(liveProfile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJS());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		object obj;
		if (stepDown.FromLevel == 0)
		{
			obj = ((settings2.GpuTuneLevelStepHeld.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnT());
		}
		else if (!stepDown.TuneTurnedOff)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnS());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.ToLevel);
			obj = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(110, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEG());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dns());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			obj = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[1] = (string)obj;
		string text3;
		if (stepDown.VramTo.Length <= 0)
		{
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnU());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.VramFrom);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.VramTo);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnu());
			text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		array[2] = text3;
		string text4;
		if (num3.HasValue)
		{
			int valueOrDefault2 = num3.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnV());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnv());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		array[3] = text4;
		array[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnW();
		LogService.Warn(string.Concat(array));
		return stepDown;
	}

	internal static StepDown? ResolveHeldLevelStep(AgentSettingsService settings, bool? isAmd = null, bool? overdriveN = null)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneLevelStepHeld.Length == 0)
		{
			return null;
		}
		if (IdentityHeldNow)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnw() + settings2.GpuTuneLevelStepHeld + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnX());
			return null;
		}
		CrashNotice crashNotice = ParseNotice(settings2.GpuTuneLevelStepHeld);
		settings2.GpuTuneLevelStepHeld = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		bool flag = settings2.GpuTuneL3CoreKhz > 0 || settings2.GpuTuneL3UvOffKhz > 0 || settings2.GpuTuneL3AmdUvMv < 0;
		if ((object)crashNotice == null || crashNotice.FromLevel <= 0 || !flag)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnx() + (((object)crashNotice == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dny() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnY()));
			settings.Save(durable: true);
			return null;
		}
		string mode = crashNotice.Mode;
		bool flag2 = isAmd ?? CalibrationVendorIsAmd(settings2);
		bool flag3 = flag2 && (overdriveN ?? AmdGpuService.IsOverdriveN);
		int num = EffectiveLevel(settings2.GpuTuneLevel, settings2.GpuTuneRecipeMaxLevel);
		StepDown stepDown = PlanStepDown(tuneLive: true, crashNotice.FromLevel, flag, vramLive: false, settings2.GpuTuneMemProfile, LiveLeverFollowsLevel(settings2, mode, flag2));
		if (stepDown.ToLevel > 0 && !StepChangesLiveLever(settings2, mode, flag2, flag3, stepDown.FromLevel, stepDown.ToLevel))
		{
			stepDown = stepDown with
			{
				ToLevel = 0
			};
		}
		if (stepDown.ToLevel > 0 && num <= stepDown.ToLevel)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnZ());
			defaultInterpolatedStringHandler.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnz());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			settings.Save(durable: true);
			return stepDown with
			{
				FromLevel = 0,
				ToLevel = 0
			};
		}
		if (stepDown.TuneTurnedOff)
		{
			settings2.GpuTuneMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
			settings2.GpuTuneCrashOffMode = mode;
		}
		else
		{
			settings2.GpuTuneLevel = stepDown.ToLevel;
			ApplyLevelTo(settings, stepDown.ToLevel, flag3);
		}
		CrashNotice crashNotice2 = ParseNotice(settings2.GpuTuneCrashNotice);
		CrashNotice obj = (((object)crashNotice2 != null && crashNotice2.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO() && crashNotice2.FromLevel == 0) ? crashNotice2 : null) ?? crashNotice;
		CrashNotice n = obj with
		{
			Utc = DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy()),
			Retry = stepDown.TuneTurnedOff,
			FromLevel = stepDown.FromLevel,
			ToLevel = stepDown.ToLevel,
			Mode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		};
		settings2.GpuTuneCrashNotice = SerializeNotice(n);
		settings.Save(durable: true);
		string[] obj2 = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOA(),
			(!flag2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL() : (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH(),
			null,
			null
		};
		string text;
		if (!stepDown.TuneTurnedOff)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnS());
			defaultInterpolatedStringHandler2.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler2.AppendFormatted(stepDown.ToLevel);
			text = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(100, 3);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEG());
			defaultInterpolatedStringHandler3.AppendFormatted(stepDown.FromLevel);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOB());
			defaultInterpolatedStringHandler3.AppendFormatted(mode);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOb());
			defaultInterpolatedStringHandler3.AppendFormatted(mode);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			text = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		obj2[3] = text;
		obj2[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnW();
		LogService.Warn(string.Concat(obj2));
		return stepDown;
	}

	private static string TriggerLogText(string trigger, GpuFailure? f)
	{
		string text = (((object)f == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv() + Z(f.AtUtc)));
		string text2 = f?.Where;
		string text3 = ((text2 != null && text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH()))
		{
			if (!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()))
			{
				if (!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb()))
				{
					if (!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT()))
					{
						if (trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOC() || trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOc())
						{
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOf();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOG();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOF() + text;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOE() + text + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOe();
			}
			if ((object)f != null && f.Evidence.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baS(), StringComparison.Ordinal))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOd() + text3;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOE() + text + text3;
		}
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOD();
		string text5 = f?.Evidence;
		return text4 + ((text5 != null && text5.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text5 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	internal static string CardKeyOf(string pciId, GpuVendor v)
	{
		if (v != GpuVendor.Nvidia || !pciId.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGZ(), StringComparison.OrdinalIgnoreCase))
		{
			if (v != GpuVendor.Amd || !pciId.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOR(), StringComparison.OrdinalIgnoreCase))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return pciId;
		}
		return pciId;
	}

	internal static string VendorOfKey(string key)
	{
		if (!key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGZ(), StringComparison.OrdinalIgnoreCase))
		{
			if (!key.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DOR(), StringComparison.OrdinalIgnoreCase))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL();
	}

	internal static string TunedVendorNow()
	{
		return GpuInfo.Primary switch
		{
			GpuVendor.Nvidia => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), 
			GpuVendor.Amd => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 
		};
	}

	internal static string ProfileFromHalves(string tune, int vramKhz)
	{
		if (tune.Length <= 0)
		{
			if (vramKhz <= 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx();
		}
		if (vramKhz <= 0)
		{
			return tune;
		}
		return tune + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnI();
	}

	internal static int? MemCrashCapKhz(int crashKhz, string storedKey, string currentKey, bool isAmd)
	{
		if (crashKhz <= 0)
		{
			return null;
		}
		if (storedKey.Length > 0 && currentKey.Length > 0 && !string.Equals(storedKey, currentKey, StringComparison.Ordinal))
		{
			return null;
		}
		return MemValidateLowerKhz(isAmd, crashKhz);
	}

	internal static bool MemCrashVendorIsAmd(AgentSettings s)
	{
		string text = VendorOfKey(s.GpuTuneMemCrashSig);
		if (text == null || text.Length <= 0)
		{
			return CalibrationVendorIsAmd(s);
		}
		return text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR();
	}

	internal static int? MemCrashCapNow(AgentSettings s)
	{
		if (s.GpuTuneMemCrashKhz > 0)
		{
			return MemCrashCapKhz(s.GpuTuneMemCrashKhz, s.GpuTuneMemCrashSig, CardKey, MemCrashVendorIsAmd(s));
		}
		return null;
	}

	internal static int MemOffsetUnderCap(int offKhz, int? capKhz)
	{
		if (capKhz.HasValue)
		{
			int valueOrDefault = capKhz.GetValueOrDefault();
			if (offKhz > valueOrDefault)
			{
				return Math.Max(0, valueOrDefault);
			}
		}
		return offKhz;
	}

	internal static void RecordMemCrash(AgentSettings s, int failedKhz, string cardKey, string why)
	{
		if (failedKhz <= 0)
		{
			return;
		}
		if (s.GpuTuneMemCrashSig.Length > 0 && cardKey.Length > 0 && !string.Equals(s.GpuTuneMemCrashSig, cardKey, StringComparison.Ordinal))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOg());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOH());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneMemCrashSig);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOh());
			defaultInterpolatedStringHandler.AppendFormatted(cardKey);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOI());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			s.GpuTuneMemCrashKhz = 0;
			s.GpuTuneMemCrashSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			s.GpuTuneMemCrashWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		int gpuTuneMemCrashKhz = s.GpuTuneMemCrashKhz;
		s.GpuTuneMemCrashKhz = BoundaryMemory.MergeFatal(gpuTuneMemCrashKhz, failedKhz);
		if (s.GpuTuneMemCrashSig.Length == 0 && cardKey.Length > 0)
		{
			s.GpuTuneMemCrashSig = cardKey;
		}
		if (s.GpuTuneMemCrashKhz != gpuTuneMemCrashKhz || s.GpuTuneMemCrashWhy.Length == 0)
		{
			s.GpuTuneMemCrashWhy = why;
		}
		int num = MemValidateLowerKhz(MemCrashVendorIsAmd(s), s.GpuTuneMemCrashKhz);
		if (s.GpuTuneMemCrashKhz != gpuTuneMemCrashKhz)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(114, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOi());
			defaultInterpolatedStringHandler2.AppendFormatted(failedKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOJ());
			defaultInterpolatedStringHandler2.AppendFormatted(why);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOj());
			defaultInterpolatedStringHandler2.AppendFormatted((s.GpuTuneMemCrashSig.Length > 0) ? s.GpuTuneMemCrashSig : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOK());
			string text = defaultInterpolatedStringHandler2.ToStringAndClear();
			string text2;
			if (num <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOk();
			}
			else
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOL());
				defaultInterpolatedStringHandler2.AppendFormatted(num / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOl());
				text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			LogService.Warn(text + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOM());
		}
		int num2 = MemOffsetUnderCap(s.GpuTuneMemOffsetKhz, MemCrashCapNow(s));
		if (num2 != s.GpuTuneMemOffsetKhz)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(84, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOm());
			defaultInterpolatedStringHandler3.AppendFormatted(s.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dON());
			defaultInterpolatedStringHandler3.AppendFormatted(num2 / 1000);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
			s.GpuTuneMemOffsetKhz = num2;
			s.GpuTuneMemValidatedMin = 0;
		}
	}

	internal static void ForgetMemCrash(AgentSettingsService settings)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneMemCrashKhz > 0)
		{
			int? num = MemCrashCapNow(settings2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(78, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOn());
			defaultInterpolatedStringHandler.AppendFormatted(num.GetValueOrDefault() / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOO());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashWhy);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOo());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashSig);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			settings2.GpuTuneMemCrashKhz = 0;
			settings2.GpuTuneMemCrashSig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings2.GpuTuneMemCrashWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.Save(durable: true);
			ApplyMemProfileTo(settings, settings2.GpuTuneMemProfile);
		}
	}

	internal static void NoteUserChoseMode(AgentSettingsService settings, string mode)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneCrashOffMode.Length != 0 && string.Equals(settings2.GpuTuneCrashOffMode, mode, StringComparison.Ordinal))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOP() + mode + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOp());
			settings2.GpuTuneCrashOffMode = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.Save();
		}
	}

	internal static void NoteUserChoseMemProfile(AgentSettingsService settings, string profile)
	{
		AgentSettings settings2 = settings.Settings;
		if (settings2.GpuTuneCrashMemFloor.Length != 0 && !(ProfileUnderCrashFloor(profile, settings2.GpuTuneCrashMemFloor) == profile))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOQ());
			defaultInterpolatedStringHandler.AppendFormatted(profile);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOq());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneCrashMemFloor);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOR());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			settings2.GpuTuneCrashMemFloor = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			settings.Save();
		}
	}

	internal static string ProfileUnderCrashFloor(string requested, string floor)
	{
		if (floor.Length == 0 || requested.Length == 0 || requested == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ())
		{
			return requested;
		}
		if (Rank(requested) < Rank(floor))
		{
			return floor;
		}
		return requested;
		static int Rank(string p)
		{
			int num = Array.IndexOf(MemProfileLadder, p);
			if (num < 0)
			{
				return 2;
			}
			return num;
		}
	}

	internal static bool ModeBlockedByCrash(string requested, string offMode)
	{
		if (offMode.Length > 0 && requested != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd())
		{
			return string.Equals(requested, offMode, StringComparison.Ordinal);
		}
		return false;
	}

	internal static string RunMemProfileFor(string profile, string floor)
	{
		if (!(profile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) || !(floor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()))
		{
			return profile;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ();
	}

	internal static string LevelNameFa(int level)
	{
		return NormalizeLevel(level) switch
		{
			TuneLevel.MaxStability => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOr(), 
			TuneLevel.Normal => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOS(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOs(), 
		};
	}

	internal static string LevelNameEn(int level)
	{
		return NormalizeLevel(level) switch
		{
			TuneLevel.MaxStability => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOT(), 
			TuneLevel.Normal => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOt(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOU(), 
		};
	}

	internal static string VramSafetyCapText(CrashNotice n, bool english)
	{
		if (n.FailMhz <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (english)
		{
			if (n.CapMhz <= 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(122, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOu());
				defaultInterpolatedStringHandler.AppendFormatted(n.FailMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOV());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(149, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOu());
			defaultInterpolatedStringHandler.AppendFormatted(n.FailMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOv());
			defaultInterpolatedStringHandler.AppendFormatted(n.CapMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOW());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		if (n.CapMhz <= 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOw());
			defaultInterpolatedStringHandler.AppendFormatted(n.FailMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOX());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(104, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOw());
		defaultInterpolatedStringHandler.AppendFormatted(n.FailMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOx());
		defaultInterpolatedStringHandler.AppendFormatted(n.CapMhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOY());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static (string Title, string Message) GameCrashNoticeText(CrashNotice n)
	{
		string trigger = n.Trigger;
		string text = ((trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOy() : ((trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBf()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOZ() : ((!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb())) ? ((!(trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doA()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOz())));
		string text2 = text;
		bool flag = n.FailMhz > 0 && n.CapMhz <= 0;
		string text3 = ((!(n.VramTo.Length == 0 || flag)) ? ((n.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dob() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doB()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text4 = VramSafetyCapText(n, english: false);
		string text5 = ((n.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (n.FromLevel == 0)
		{
			return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doc(), Message: text2 + (text3 + text4).TrimStart() + text5);
		}
		if (n.ToLevel == 0)
		{
			return (Title: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doc(), Message: text2 + ((n.FromLevel <= 1) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dod() + LevelNameFa(n.FromLevel) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doE()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doD()) + text3 + text4 + ((text5.Length > 0) ? text5 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doe()));
		}
		string item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doc();
		string[] array = new string[6] { text2, null, null, null, null, null };
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doF());
		defaultInterpolatedStringHandler.AppendFormatted(LevelNameFa(n.FromLevel));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dof());
		defaultInterpolatedStringHandler.AppendFormatted(LevelNameFa(n.ToLevel));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doG());
		array[1] = defaultInterpolatedStringHandler.ToStringAndClear();
		array[2] = text3;
		array[3] = text4;
		array[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dog();
		array[5] = text5;
		return (Title: item, Message: string.Concat(array));
	}

	internal static LoggedJudgement JudgeLoggedResets(TdrWatchService.EvidenceRead r, IReadOnlyList<TdrWatchService.AppReset> app, GpuLiveJournal.Timeline tl, DateTime watermarkUtc, DateTime nowUtc, DateTime? deadLastSeenUtc = null, bool liveWitness = false)
	{
		List<DateTime> endMarks = (from result in r.WakesUtc.Concat(r.BootsUtc)
			orderby result
			select result).ToList();
		List<DateTime> source = r.WakesUtc.Concat(tl.Wakes).ToList();
		List<(DateTime, bool, string)> list = new List<(DateTime, bool, string)>();
		int num = 0;
		foreach (TdrWatchService.TdrHit hit in r.Hits)
		{
			if (hit.WhenUtc <= watermarkUtc)
			{
				num++;
				continue;
			}
			GpuLiveJournal.LiveState? liveState = tl.LiveBetween(hit.WhenUtc.AddSeconds(-30.0), hit.WhenUtc.AddSeconds(2.0));
			string text = liveState?.Vendor;
			string tunedVendor = ((text != null && text.Length > 0) ? text : VendorOfKey(liveState?.CardKey ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			TdrWatchService.GpuEvidence gpuEvidence = TdrWatchService.ClassifyEvidence(hit, tunedVendor);
			if (gpuEvidence != 0)
			{
				list.Add((hit.WhenUtc, gpuEvidence == TdrWatchService.GpuEvidence.Reset, (hit.Kind == TdrWatchService.TdrKind.NvidiaError) ? hit.Subject : (hit.Subject + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO() + hit.EventId.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY())));
			}
		}
		foreach (TdrWatchService.AppReset item3 in app)
		{
			if (item3.Where.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doH(), StringComparison.Ordinal))
			{
				if (item3.WhenUtc <= watermarkUtc)
				{
					num++;
				}
				else
				{
					list.Add((item3.WhenUtc, true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doh() + item3.Hr));
				}
			}
		}
		list.Sort(((DateTime At, bool Reset, string What) a, (DateTime At, bool Reset, string What) b) => a.At.CompareTo(b.At));
		List<Incident> incidents = new List<Incident>();
		List<(DateTime At, bool Reset, string What)> cur = new List<(DateTime, bool, string)>();
		foreach (var item4 in list)
		{
			if (cur.Count > 0)
			{
				DateTime item = item4.Item1;
				List<(DateTime, bool, string)> list2 = cur;
				if ((item - list2[list2.Count - 1].Item1).TotalSeconds > 30.0 || (item4.Item1 - cur[0].At).TotalSeconds > 120.0)
				{
					Flush();
				}
			}
			cur.Add(item4);
		}
		Flush();
		List<(Incident, GpuLiveJournal.LiveState, bool, bool)> list3 = new List<(Incident, GpuLiveJournal.LiveState, bool, bool)>();
		List<IncidentSkip> skipped = new List<IncidentSkip>();
		List<Incident> list4 = new List<Incident>();
		List<Incident> list5 = new List<Incident>();
		List<GpuFailure> list6 = new List<GpuFailure>();
		bool anyEvidenceWithVramLive = false;
		foreach (Incident item5 in incidents)
		{
			Incident inc = item5;
			DateTime t = inc.TJudge;
			DateTime from = (inc.Reset ? t.AddSeconds(-30.0) : t.AddSeconds(-10.0));
			GpuLiveJournal.LiveState? liveState2 = tl.LiveBetween(from, t.AddSeconds(2.0));
			GpuLiveJournal.LiveState? liveState3 = tl.LiveBetween(from, t.AddSeconds(2.0), endMarks);
			string facts = tl.FactsAt(t, inc.T1, endMarks);
			string text2 = tl.OwnRunBetween(t.AddSeconds(-10.0), inc.T1);
			if (text2 != null)
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doI() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doi());
				continue;
			}
			if (app.Any((TdrWatchService.AppReset a) => (a.Where.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr(), StringComparison.Ordinal) || a.Where.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GcA(), StringComparison.Ordinal)) && Math.Abs((a.WhenUtc - t).TotalSeconds) <= 30.0))
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doj());
				continue;
			}
			if (inc.Reset)
			{
				list5.Add(inc);
			}
			if (!liveState2.HasValue)
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dok());
			}
			else if (source.Any((DateTime w) => t >= w.AddSeconds(-60.0) && t <= w.AddSeconds(120.0)))
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doL());
			}
			else if (r.DriverInstallsUtc.Any((DateTime i) => t >= i.AddMinutes(-5.0) && t <= i.AddMinutes(2.0)))
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dol(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doM());
			}
			else if (liveState3.HasValue)
			{
				GpuLiveJournal.LiveState valueOrDefault = liveState3.GetValueOrDefault();
				if (!inc.Reset)
				{
					if (!tl.InGameAt(t))
					{
						Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.don(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doO());
						continue;
					}
					(DateTime, string)? tuple = tl.GameEndAfter(inc.T1, FaultGameEndWindow);
					if (!tuple.HasValue)
					{
						if (liveWitness && nowUtc - inc.T1 < FaultGameEndWindow && tl.GameOpenAt(inc.T1))
						{
							list4.Add(inc);
						}
						else
						{
							Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dop());
						}
						continue;
					}
					(DateTime, string) valueOrDefault2 = tuple.GetValueOrDefault();
					if (Array.IndexOf(GameDiedCauses, valueOrDefault2.Item2) < 0)
					{
						Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doP() + valueOrDefault2.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
						continue;
					}
				}
				bool flag = valueOrDefault.Tune.Length > 0 && !tl.FinishedWithResultAfter(inc.T1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt());
				bool flag2 = valueOrDefault.VramKhz > 0 && !tl.FinishedWithResultAfter(inc.T1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa());
				if (!flag && !flag2)
				{
					if (valueOrDefault.VramKhz > 0)
					{
						list6.Add(new GpuFailure(inc.Reset ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT(), ProfileFromHalves(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), valueOrDefault.VramKhz), t, inc.T1.AddSeconds(30.0), valueOrDefault.VramKhz, valueOrDefault.CardKey, GpuSpecific: true, tl.InGameAt(t) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR(), inc.Subjects));
					}
					Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doq());
					continue;
				}
				list3.Add((inc, valueOrDefault, flag, flag2));
				if (!flag2 || !deadLastSeenUtc.HasValue)
				{
					continue;
				}
				DateTime valueOrDefault3 = deadLastSeenUtc.GetValueOrDefault();
				if (!(inc.T1 >= valueOrDefault3.AddMinutes(-5.0)) || !(inc.T1 <= valueOrDefault3.AddSeconds(60.0)))
				{
					continue;
				}
				if (tl.LastBootUtc.HasValue)
				{
					DateTime value = t;
					DateTime? lastBootUtc = tl.LastBootUtc;
					if (!(value >= lastBootUtc))
					{
						continue;
					}
				}
				anyEvidenceWithVramLive = true;
			}
			else
			{
				Skip(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dom(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doN());
			}
			void Skip(string key, string why)
			{
				skipped.Add(new IncidentSkip(inc, key, why, facts));
			}
		}
		GpuFailure charge = null;
		string chargeFacts = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (list3.Count > 0)
		{
			(Incident, GpuLiveJournal.LiveState, bool, bool) tuple2 = list3[0];
			(Incident, GpuLiveJournal.LiveState, bool, bool) tuple3 = list3.FirstOrDefault<(Incident, GpuLiveJournal.LiveState, bool, bool)>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.Tune);
			List<(Incident, GpuLiveJournal.LiveState, bool, bool)> list7 = list3.Where<(Incident, GpuLiveJournal.LiveState, bool, bool)>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.Vram).ToList();
			string tune = (tuple3.Item3 ? tuple3.Item2.Tune : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			int levelAtFailure = (tuple3.Item3 ? tuple3.Item2.Level : 0);
			int vramKhz = ((list7.Count > 0) ? list7.Min<(Incident, GpuLiveJournal.LiveState, bool, bool)>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.St.VramKhz) : 0);
			string cardKey = list3.Select<(Incident, GpuLiveJournal.LiveState, bool, bool), string>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.St.CardKey).LastOrDefault((string k) => k.Length > 0) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			DateTime handledThroughUtc = list3.Max<(Incident, GpuLiveJournal.LiveState, bool, bool), DateTime>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.Inc.T1).AddSeconds(30.0);
			bool num2 = list3.Any<(Incident, GpuLiveJournal.LiveState, bool, bool)>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.Inc.Reset);
			charge = new GpuFailure(Evidence: string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list3.Select<(Incident, GpuLiveJournal.LiveState, bool, bool), string>(delegate((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler2.AppendFormatted(Z(c.Inc.T0));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAE());
				defaultInterpolatedStringHandler2.AppendFormatted(Z(c.Inc.T1));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler2.AppendFormatted(c.Inc.Subjects);
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			})), Trigger: num2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT(), LiveProfile: ProfileFromHalves(tune, vramKhz), AtUtc: tuple2.Item1.TJudge, HandledThroughUtc: handledThroughUtc, VramKhz: vramKhz, CardKey: cardKey, GpuSpecific: true, Where: tl.InGameAt(tuple2.Item1.TJudge) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR(), SkipHandledCheck: false, LevelAtFailure: levelAtFailure);
			chargeFacts = tl.FactsAt(tuple2.Item1.TJudge, tuple2.Item1.T1, endMarks);
		}
		return new LoggedJudgement(charge, list3.Select<(Incident, GpuLiveJournal.LiveState, bool, bool), Incident>(((Incident Inc, GpuLiveJournal.LiveState St, bool Tune, bool Vram) c) => c.Inc).ToList(), skipped, list4, list5, anyEvidenceWithVramLive, list6, num, chargeFacts);
		void Flush()
		{
			if (cur.Count != 0)
			{
				bool flag3 = cur.Any(((DateTime At, bool Reset, string What) x) => x.Reset);
				DateTime tJudge = (flag3 ? cur.First(((DateTime At, bool Reset, string What) x) => x.Reset).At : cur[0].At);
				string subjects = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), (from x in cur
					group x by x.What).Select(delegate(IGrouping<string, (DateTime At, bool Reset, string What)> g)
				{
					if (g.Count() <= 1)
					{
						return g.Key;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
					defaultInterpolatedStringHandler.AppendFormatted(g.Key);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ELB());
					defaultInterpolatedStringHandler.AppendFormatted(g.Count());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}));
				List<Incident> list8 = incidents;
				DateTime item2 = cur[0].At;
				List<(DateTime, bool, string)> list9 = cur;
				list8.Add(new Incident(item2, list9[list9.Count - 1].Item1, tJudge, flag3, cur.Count, subjects));
				cur.Clear();
			}
		}
	}

	internal static string StartupResetTrigger(string trigger, bool died, IReadOnlyList<Incident> charged, DateTime? deadLastSeenUtc)
	{
		if (died && deadLastSeenUtc.HasValue)
		{
			DateTime ls = deadLastSeenUtc.GetValueOrDefault();
			if (charged.Any((Incident i) => i.T1 >= ls.AddSeconds(-90.0) && i.T1 <= ls.AddSeconds(60.0)))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb();
			}
		}
		return trigger;
	}

	internal static bool GpuBugcheck(long code, string driver, string tunedVendor = "")
	{
		string text = (driver ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Trim().ToLowerInvariant();
		string text2 = (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), StringComparison.Ordinal) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL() : ((!text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doR(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dor(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doS(), StringComparison.Ordinal)) ? ((text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dos(), StringComparison.Ordinal) || text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYp(), StringComparison.Ordinal)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()));
		if (tunedVendor.Length > 0 && text2.Length > 0 && text2 != tunedVendor)
		{
			return false;
		}
		long num = (((code & 0xF0000000u) == 268435456) ? (code & 0xFFFFFFF) : code);
		if (num <= 270)
		{
			if (num == 234 || num == 270)
			{
				goto IL_0185;
			}
		}
		else
		{
			long num2 = num - 275;
			if ((ulong)num2 <= 6uL)
			{
				switch ((int)num2)
				{
				case 0:
				case 1:
				case 3:
				case 4:
				case 6:
					goto IL_0185;
				case 2:
				case 5:
					goto IL_0189;
				}
			}
			if ((ulong)(num - 321) <= 1uL)
			{
				goto IL_0185;
			}
		}
		goto IL_0189;
		IL_0185:
		bool flag = true;
		goto IL_012b;
		IL_0189:
		flag = false;
		goto IL_012b;
		IL_012b:
		if (flag)
		{
			return true;
		}
		if (!text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doT(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dot(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doR(), StringComparison.Ordinal) && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dor(), StringComparison.Ordinal))
		{
			return text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doS(), StringComparison.Ordinal);
		}
		return true;
	}

	internal static void CompleteRunProfile(AgentSettings settings, Dictionary<string, object?> snapshot, bool producedResult)
	{
		if (!producedResult)
		{
			AgentSettingsProjection.RestoreRunResults(settings, snapshot);
		}
	}

	internal static bool HasUsableMemOutcome(TuneCtx ctx, TuneOutcome outcome)
	{
		if (ctx.Vram.HasValue && outcome.Reason == AbortReason.None)
		{
			return !outcome.Failure.Present;
		}
		return false;
	}

	internal static string MeasurementStopText(MeasurementFailure failure)
	{
		if (failure.IsCancelled)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doU();
		}
		bool flag = failure.NativeCode == 740;
		if (flag)
		{
			MeasurementFailureKind kind = failure.Kind;
			flag = ((kind == MeasurementFailureKind.LaunchFailed || kind == MeasurementFailureKind.BackendUnavailable) ? true : false);
		}
		if (flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doX();
		}
		if (failure.Kind == MeasurementFailureKind.LaunchFailed)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dow();
		}
		if (failure.Kind != MeasurementFailureKind.CoverageUnavailable)
		{
			return (failure.Kind == MeasurementFailureKind.InvalidOutput) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dou();
		}
		return UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dov();
	}

	internal static BenchRunResult ParseBench(WorkerRunner.WorkerResult worker)
	{
		if (worker.Failure.Present)
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, worker.Failure);
		}
		if (worker.Cancelled)
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.Cancelled));
		}
		if (worker.Output == null)
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), worker.TimedOut, default(MeasurementFailure), worker.TimedOut ? null : new int?(worker.ExitCode));
		}
		if (worker.Output.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vd(), StringComparison.Ordinal))
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.CoverageUnavailable, 0, worker.Output.Trim()));
		}
		int num = worker.Output.IndexOf(';');
		if (num < 0)
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
		}
		string s = ((num >= 0) ? worker.Output.Substring(0, num) : worker.Output);
		string output = worker.Output;
		int num2 = num + 1;
		string text = output.Substring(num2, output.Length - num2).Trim();
		int num3 = text.IndexOf(';');
		string text2 = ((num3 >= 0) ? text.Substring(0, num3) : text);
		LightWorkTrace lightWorkTrace = null;
		if (num3 >= 0)
		{
			try
			{
				output = text;
				num2 = num3 + 1;
				lightWorkTrace = JsonSerializer.Deserialize<LightWorkTrace>(output.Substring(num2, output.Length - num2));
			}
			catch
			{
				return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
			}
			if ((object)lightWorkTrace == null)
			{
				return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
			}
		}
		if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result) || result < 0.0)
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
		}
		if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx())
		{
			return new BenchRunResult(0.0, text2, worker.TimedOut, default(MeasurementFailure));
		}
		bool flag = text2.Length == 16 && text2.All((char c) => char.IsAsciiHexDigit(c));
		if ((result > 0.0 && !flag) || (result == 0.0 && text2.Length > 0 && text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx() && !flag))
		{
			return new BenchRunResult(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
		}
		double score = result;
		bool timedOut = worker.TimedOut;
		LightWorkTrace lightTrace = lightWorkTrace;
		return new BenchRunResult(score, text2, timedOut, default(MeasurementFailure), null, lightTrace);
	}

	internal static VramRunResult ParseVram(WorkerRunner.WorkerResult worker)
	{
		if (worker.Failure.Present)
		{
			return new VramRunResult(0.0, -1L, Ok: false, TimedOut: false, worker.Failure);
		}
		if (worker.Cancelled)
		{
			return new VramRunResult(0.0, -1L, Ok: false, TimedOut: false, new MeasurementFailure(MeasurementFailureKind.Cancelled));
		}
		if (worker.Output == null)
		{
			return new VramRunResult(0.0, -1L, Ok: false, worker.TimedOut, default(MeasurementFailure), worker.TimedOut ? null : new int?(worker.ExitCode));
		}
		string[] array = worker.Output.Split(';');
		if (array.Length < 3 || !double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result) || result < 0.0 || !long.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			return new VramRunResult(0.0, -1L, Ok: false, TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
		}
		string text = array[2].Trim();
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZQ())
		{
			return new VramRunResult(0.0, -1L, Ok: false, worker.TimedOut, default(MeasurementFailure));
		}
		if (text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || result2 < 0)
		{
			return new VramRunResult(0.0, -1L, Ok: false, TimedOut: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput));
		}
		return new VramRunResult(result, result2, Ok: true, worker.TimedOut, default(MeasurementFailure));
	}

	private static void RequireMeasurement(MeasurementFailure failure)
	{
		if (failure.Present)
		{
			throw new MeasurementUnavailableException(failure);
		}
	}

	internal static (BenchRunResult Result, LoadStats Stats) SelectBench(int seconds, bool sampled, Func<int, (BenchRunResult Result, LoadStats Stats)> sample, Func<int, BenchRunResult> bare)
	{
		if (!sampled)
		{
			return (Result: bare(seconds), Stats: LoadStats.Empty);
		}
		return sample(seconds);
	}

	private (BenchRunResult Result, LoadStats Stats) ReadBench(int seconds, bool sampled, CancellationToken ct, string mode = "")
	{
		return SelectBench(seconds, sampled, (int s) => RunBenchSampled(s, ct, mode), (int s) => RunBench(s, ct, mode));
	}

	private static BenchRunResult RunBench(int seconds = 10, CancellationToken ct = default(CancellationToken), string mode = "")
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dox());
		defaultInterpolatedStringHandler.AppendFormatted(seconds);
		defaultInterpolatedStringHandler.AppendFormatted((mode.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + mode) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return ParseBench(WorkerRunner.RunEx(defaultInterpolatedStringHandler.ToStringAndClear(), (seconds + 25) * 1000, ct));
	}

	private static VramRunResult RunVramBench(int seconds, CancellationToken ct)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doY());
		defaultInterpolatedStringHandler.AppendFormatted(seconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doy());
		return ParseVram(WorkerRunner.RunEx(defaultInterpolatedStringHandler.ToStringAndClear(), (seconds + 40) * 1000, ct));
	}

	private BenchRunResult RunBenchBurst(int seconds, CancellationToken ct)
	{
		BenchRunResult result = RunBench(seconds, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vD());
		JournalBenchBare(seconds, result.Score, result.Hash, result.TimedOut, ct, result.Failure, result.WorkerExitCode);
		return result;
	}

	private NvGpuPort BuildMemPort(CancellationToken ct, Func<float?>? memClockMhz, EngineTuning tuning)
	{
		string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doZ();
		int requestedMemKhz = 0;
		int? seatedMemKhz = null;
		int memSeatTolKhz;
		int memFactoryTolKhz;
		if (IsAmd)
		{
			(memSeatTolKhz, memFactoryTolKhz) = AmdMemTolerancesKhz(AmdGpuService.StepOf(8), AmdGpuService.DriftToleranceOf(8));
		}
		else
		{
			memSeatTolKhz = 2000;
			memFactoryTolKhz = 2000;
		}
		return NewMemPort(IsAmd, _helper, delegate(int seconds, bool sampled)
		{
			var (result, stats) = ReadBench(seconds, sampled, ct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return ToObserved(result, stats, sampled);
		}, () => MemRunAbort(ct), delegate(int seconds)
		{
			_nvRecovery?.AssertWorkloadReady();
			var (vramRunResult, memBenchEvidence) = RunVramWithEvidence(seconds, ct, requestedMemKhz, seatedMemKhz, why);
			if (IsAmd && AmdIoSession.LastFailure.Present)
			{
				vramRunResult = vramRunResult with
				{
					Failure = AmdIoSession.LastFailure
				};
			}
			MemBenchEvidence evidence;
			if (vramRunResult.Failure.Present)
			{
				double gbps = vramRunResult.Gbps;
				long errors = vramRunResult.Errors;
				bool ok = vramRunResult.Ok;
				bool timedOut = vramRunResult.TimedOut;
				MeasurementFailure failure = vramRunResult.Failure;
				evidence = memBenchEvidence;
				return new MemObserved(gbps, errors, ok, null, timedOut, MemThrottled: false, failure, null, evidence);
			}
			(float?, bool) tuple4 = MemJunctionReading();
			if (IsAmd && AmdIoSession.LastFailure.Present)
			{
				double gbps2 = vramRunResult.Gbps;
				long errors2 = vramRunResult.Errors;
				bool ok2 = vramRunResult.Ok;
				MeasurementFailure lastFailure = AmdIoSession.LastFailure;
				evidence = memBenchEvidence;
				return new MemObserved(gbps2, errors2, ok2, null, TimedOut: false, MemThrottled: false, lastFailure, null, evidence);
			}
			TallyMemBench(vramRunResult, ct.IsCancellationRequested);
			double gbps3 = vramRunResult.Gbps;
			long errors3 = vramRunResult.Errors;
			bool ok3 = vramRunResult.Ok;
			float? item = tuple4.Item1;
			bool timedOut2 = vramRunResult.TimedOut;
			bool item2 = tuple4.Item2;
			int? workerExitCode = vramRunResult.WorkerExitCode;
			evidence = memBenchEvidence;
			return new MemObserved(gbps3, errors3, ok3, item, timedOut2, item2, default(MeasurementFailure), workerExitCode, evidence);
		}, delegate(int khz)
		{
			requestedMemKhz = khz;
			seatedMemKhz = null;
			return MemClockSet(khz);
		}, delegate
		{
			(bool, bool, int, int, bool) tuple2 = MemClockGet();
			seatedMemKhz = ((tuple2.Item1 && tuple2.Item2) ? new int?(tuple2.Item3) : null);
			return (Ok: tuple2.Item1 && tuple2.Item2, DeltaKhz: tuple2.Item3);
		}, delegate
		{
			AmdGpuService.CurrentOf(8);
		}, memTemp: MemJunctionTempC, memAttempt: MarkMemAttempt, tuning: tuning, memSeatTolKhz: memSeatTolKhz, memFactoryTolKhz: memFactoryTolKhz, label: delegate(string w)
		{
			why = w;
		}, pinFan: delegate(int pct)
		{
			GpuFanCurveService.FanHold activeHold = _activeHold;
			if (activeHold != null && activeHold.Pinned && !_pinBroken && pct > activeHold.Pct && activeHold.RaiseToAsync(pct).GetAwaiter().GetResult())
			{
				FanCondition = activeHold.Describe();
			}
		}, releaseFan: delegate
		{
		}, memoryOnly: !IsAmd);
	}

	private AbortReason MemRunAbort(CancellationToken ct)
	{
		if (!ct.IsCancellationRequested && (!IsAmd || !AmdIoSession.LastFailure.IsCancelled))
		{
			if (!IsAmd || !AmdIoSession.LastFailure.Present)
			{
				if (!_gameTracker.IsGameActive)
				{
					return AbortReason.None;
				}
				return AbortReason.GameStarted;
			}
			return AbortReason.MeasurementUnavailable;
		}
		return AbortReason.Cancelled;
	}

	internal static NvGpuPort NewMemPort(bool isAmd, NetworkHelperClient? helper, Func<int, bool, BenchObserved> bench, Func<AbortReason> abort, Func<int, MemObserved> memBench, Func<int, bool> memWrite, Func<(bool Ok, int DeltaKhz)> memRead, Action? driverWarmUp, int memSeatTolKhz, int memFactoryTolKhz, Func<float?>? memTemp = null, Action<string>? label = null, Action<int>? memAttempt = null, Action<int>? pinFan = null, Action? releaseFan = null, EngineTuning? tuning = null, bool memoryOnly = false)
	{
		if (isAmd && driverWarmUp == null)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doz());
		}
		return new NvGpuPort(isAmd ? null : helper, bench, abort, null, memBench, null, label, null, pinFan, releaseFan, memTemp, memAttempt, tuning, memWrite, memRead, isAmd || memoryOnly, isAmd ? driverWarmUp : null, memSeatTolKhz, memFactoryTolKhz);
	}

	internal static (int SeatKhz, int FactoryKhz) AmdMemTolerancesKhz(int gridMhz, int driftTolMhz)
	{
		return (SeatKhz: Math.Max(2000, gridMhz * 500 + 1000), FactoryKhz: Math.Max(2000, driftTolMhz * 1000));
	}

	internal static int? MemStockRefKhz(bool isAmd, AmdGpuService.Range? memRange, int? helperMaxHwKhz)
	{
		if (!isAmd)
		{
			return helperMaxHwKhz;
		}
		if ((object)memRange == null)
		{
			return null;
		}
		return memRange.Default * 1000;
	}

	private int? RunMemWithEngine(IProgress<string> progress, CancellationToken ct, Func<float?>? memClockMhz)
	{
		LogConditions(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPA());
		EngineTuning engineTuning = EngineTuningFactory.From(ActiveRecipe);
		EngineTuning.VramT vram = engineTuning.Vram;
		var (flag, _, _, num, flag2) = MemClockGet();
		if (!flag || !flag2 || num < vram.MinDriverRangeKhz)
		{
			return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPa());
		}
		try
		{
			if (!MemClockSet(0))
			{
				return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPB());
			}
		}
		catch (AmdIoUnavailableException)
		{
			throw;
		}
		catch
		{
			return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPB());
		}
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPb());
		if (!SoakToPlateau(progress, ct))
		{
			return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPC());
		}
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMb());
			return null;
		}
		(float?, int, bool, bool, bool, bool, bool) tuple2 = MemStockReference(IsAmd, vram, MemJunctionTempC(), Environment.TickCount64, () => (Ok: VramBench(5, ct).Ok, C: MemJunctionTempC(), AtMs: Environment.TickCount64), () => MemRunAbort(ct) != AbortReason.None, 4, 7000L, engineTuning.Warm.TempPlateauC);
		if (tuple2.Item4)
		{
			return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPC());
		}
		if (ct.IsCancellationRequested)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMb());
			return null;
		}
		float? num2 = MemStockC(IsAmd, VramSweepRules.UsableStockC(tuple2.Item1, tuple2.Item3, tuple2.Item5, tuple2.Item6, tuple2.Item7));
		string text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!IsAmd)
		{
			if (VramSweepRules.StockReferenceWanted(IsAmd, vram))
			{
				var (num3, _, _, _, _, _, _) = tuple2;
				if (num3.HasValue)
				{
					if (!tuple2.Item5)
					{
						if (!tuple2.Item6)
						{
							if (!tuple2.Item3)
							{
								if (!tuple2.Item7)
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPc());
									defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPD());
									defaultInterpolatedStringHandler.AppendFormatted(MemTempText(tuple2.Item1));
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPd());
									text = defaultInterpolatedStringHandler.ToStringAndClear();
								}
								else
								{
									defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(112, 1);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPE());
									defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
									defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPe());
									text = defaultInterpolatedStringHandler.ToStringAndClear();
								}
							}
							else
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPF());
								defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cuC());
								text = defaultInterpolatedStringHandler.ToStringAndClear();
							}
						}
						else
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPf());
							defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPG());
							text = defaultInterpolatedStringHandler.ToStringAndClear();
						}
					}
					else
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPg());
						defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPG());
						text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
				else
				{
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPH();
				}
			}
			else
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPh();
			}
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPI();
		}
		string value = text;
		float? liveMhz = memClockMhz?.Invoke();
		(int Khz, string Source) tuple4 = PickStockMemKhz(MemStockRefKhz(IsAmd, IsAmd ? AmdGpuService.RangeOf(8) : null, _helper.LastMemMaxHwKhz), liveMhz);
		int item = tuple4.Khz;
		string item2 = tuple4.Source;
		(int RelCapKhz, int SweepMaxKhz, int StepKhz) tuple5 = MemSweepPlan(item, num, vram);
		int item3 = tuple5.RelCapKhz;
		int item4 = tuple5.SweepMaxKhz;
		int item5 = tuple5.StepKhz;
		int num4 = item4;
		int gpuTuneMemFatalKhz = _settings.Settings.GpuTuneMemFatalKhz;
		if (gpuTuneMemFatalKhz > 0)
		{
			int num5 = VramSweepRules.MemSweepCap(num4, gpuTuneMemFatalKhz);
			if (num5 < num4)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPi());
				defaultInterpolatedStringHandler.AppendFormatted(num5 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZB());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler.AppendFormatted(gpuTuneMemFatalKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPJ());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				num4 = num5;
			}
		}
		if (num4 < vram.MinHeadroomKhz)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPj());
			defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPK());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return Stop(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMZ());
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(141, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPk());
		defaultInterpolatedStringHandler.AppendFormatted(item / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
		defaultInterpolatedStringHandler.AppendFormatted(item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPL());
		defaultInterpolatedStringHandler.AppendFormatted(item3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPl());
		defaultInterpolatedStringHandler.AppendFormatted(num / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPM());
		defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cfl());
		defaultInterpolatedStringHandler.AppendFormatted(item5 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPm());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPN());
		defaultInterpolatedStringHandler.AppendFormatted(MemTempText(num2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPn());
		defaultInterpolatedStringHandler.AppendFormatted(MemTempText(VramSweepRules.MemCeilingC(num2, vram)));
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + (VramSweepRules.StockTooHot(num2, vram) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.anc());
		string text2 = RunMemProfileFor(_settings.Settings.GpuTuneMemProfile, _settings.Settings.GpuTuneCrashMemFloor);
		if (text2 != _settings.Settings.GpuTuneMemProfile)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPo() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPP());
		}
		int? num6 = MemCrashCapNow(_settings.Settings);
		if (num6.HasValue)
		{
			int valueOrDefault = num6.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPp());
			defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.djC());
			defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashWhy);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text4;
			if (valueOrDefault <= 0)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPQ();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPq());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text4 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			LogService.Info(text3 + text4);
		}
		TuneCtx tuneCtx = new TuneCtx
		{
			RecipeTimeoutStrikes = ActiveRecipe.TimeoutStrikes
		};
		NvGpuPort nvGpuPort = BuildMemPort(ct, memClockMhz, engineTuning);
		IGpuPort port = nvGpuPort;
		RunJournal journal = Journal;
		if (journal != null && journal.Alive)
		{
			port = new JournallingPort(nvGpuPort, journal);
		}
		_engineRun = true;
		TuneOutcome outcome;
		try
		{
			outcome = TunePump.Drive(tuneCtx, MemRun(tuneCtx, new VramPhase.Setup(item5, num4, item5, engineTuning, num2), text2, num6), new LiveCardSink(port, writesToRealSettings: true, new RunEffects(this, progress, engineTuning, num2), engineTuning));
		}
		finally
		{
			_engineRun = false;
		}
		outcome = WithNativeCleanupFailure(outcome, IsAmd ? AmdIoSession.LastFailure : default(MeasurementFailure));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPR());
		defaultInterpolatedStringHandler.AppendFormatted((!tuneCtx.Vram.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Note);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(outcome.Trace.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPr());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		LastMeasurementFailure = outcome.Failure;
		if (LastMeasurementFailure.Present)
		{
			return Stop(MeasurementStopText(LastMeasurementFailure));
		}
		try
		{
			MemClockSet(0);
		}
		catch (AmdIoUnavailableException ex2)
		{
			outcome = WithNativeCleanupFailure(outcome, ex2.Failure);
		}
		catch (OperationCanceledException) when (IsAmd)
		{
			outcome = WithNativeCleanupFailure(outcome, new MeasurementFailure(MeasurementFailureKind.Cancelled));
		}
		catch
		{
		}
		outcome = WithNativeCleanupFailure(outcome, IsAmd ? AmdIoSession.LastFailure : default(MeasurementFailure));
		LastMeasurementFailure = outcome.Failure;
		if (LastMeasurementFailure.Present)
		{
			return Stop(MeasurementStopText(LastMeasurementFailure));
		}
		if (ct.IsCancellationRequested || outcome.Reason == AbortReason.Cancelled)
		{
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMb());
			return null;
		}
		if (!HasUsableMemOutcome(tuneCtx, outcome))
		{
			string lastStopNote2;
			if (!outcome.Failure.Present)
			{
				if (outcome.Human.Length <= 0)
				{
					if (outcome.Reason != AbortReason.BenchTimedOut)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPS());
						defaultInterpolatedStringHandler.AppendFormatted(outcome.Reason);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXW());
						lastStopNote2 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						lastStopNote2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPs();
					}
				}
				else
				{
					lastStopNote2 = outcome.Human;
				}
			}
			else
			{
				lastStopNote2 = MeasurementStopText(outcome.Failure);
			}
			return Stop(lastStopNote2);
		}
		VramPhase.Outcome value2 = tuneCtx.Vram.Value;
		if (value2.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && value2.RefusalWhy.Length > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPT());
			defaultInterpolatedStringHandler.AppendFormatted(value2.LastTriedKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZB());
			defaultInterpolatedStringHandler.AppendFormatted(value2.RefusalWhy);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		VramResultAssembler.Assembled assembled = VramResultAssembler.Assemble(value2, tuneCtx.VramGain, text2, num6, num4, item5, TuneEngine.Mutation.None, engineTuning);
		string text5 = MemBandwidthNote(assembled.LastCleanKhz, assembled.Bandwidth);
		if (text5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuD())
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPt());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler.AppendFormatted(value2.FirstGbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(value2.LastGbps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPU());
			defaultInterpolatedStringHandler.AppendFormatted(value2.CleanSteps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPu());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPV());
			defaultInterpolatedStringHandler.AppendFormatted(engineTuning.Vram.MinBandwidthGainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPv());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPW());
		}
		else if (text5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CuC())
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPw());
			defaultInterpolatedStringHandler.AppendFormatted(value2.CleanSteps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPX());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPx());
		}
		ONYX.App.Models.TuneResult result = assembled.Result;
		if ((object)result == null)
		{
			if (VramSweepRules.MemRunMeasuredNothing(value2.StopReason, value2.CleanSteps))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(119, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPY());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				defaultInterpolatedStringHandler.AppendFormatted(value2.StepsTested);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPy());
				defaultInterpolatedStringHandler.AppendFormatted(MemTempText(VramSweepRules.MemCeilingC(num2, vram)));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPZ());
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPz() + value2.StopReason + ((value2.RefusalWhy.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpA() + value2.RefusalWhy) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpa());
			}
			return Stop(MemNoOffsetText(value2.StopReason, value2.RefusalWhy, value2.StepsTested, slower: false, 0.0, 0, GpuInfo.Primary, num2, vram.MemTempCeilingC), value2.StopReason);
		}
		if (assembled.BoundaryUnknown)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpB());
			defaultInterpolatedStringHandler.AppendFormatted(num4 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpb());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpC());
		}
		double num7 = tuneCtx.VramGain?.GainPct ?? 0.0;
		if (assembled.Slower && assembled.LastCleanKhz > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpc());
			defaultInterpolatedStringHandler.AppendFormatted(num7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpd());
			defaultInterpolatedStringHandler.AppendFormatted(MemFinalOffsetKhz(assembled.LastCleanKhz, text2, num6) / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpE());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (value2.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ctc())
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpe());
			defaultInterpolatedStringHandler.AppendFormatted(MemTempText(num2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpF());
			defaultInterpolatedStringHandler.AppendFormatted(MemTempText(vram.MemTempCeilingC));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpf());
		}
		if (IsAmd)
		{
			AmdIoSession.ThrowIfUnavailable();
		}
		AgentSettingsProjection.Commit(_settings.Settings, result);
		_settings.Save();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(116, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CDF());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.LastCleanKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpG());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpg());
		defaultInterpolatedStringHandler.AppendFormatted(text2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpH());
		defaultInterpolatedStringHandler.AppendFormatted(MemFactorFor(text2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dph());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpI());
		defaultInterpolatedStringHandler.AppendFormatted(MemGainLogText(tuneCtx.VramGain, engineTuning.Vram));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpi());
		string text6 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text7;
		if (!assembled.CapBound)
		{
			text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpJ());
			defaultInterpolatedStringHandler.AppendFormatted(num6.GetValueOrDefault() / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmj());
			defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
			defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashWhy);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Info(text6 + text7);
		if (assembled.FinalOffKhz == 0)
		{
			LastStopNote = MemNoOffsetText(value2.StopReason, value2.RefusalWhy, value2.StepsTested, assembled.Slower, num7, MemFinalOffsetKhz(assembled.LastCleanKhz, text2, num6), GpuInfo.Primary, num2, vram.MemTempCeilingC);
			bool flag3 = assembled.CapBound && num6 == 0 && !assembled.Slower;
			if (flag3)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpj());
				defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
				defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GpuTuneMemCrashWhy);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgO());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpK());
				defaultInterpolatedStringHandler.AppendFormatted(assembled.LastCleanKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpk());
				LastStopNote = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string reason3 = ((!flag3) ? (assembled.Slower ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTK() : value2.StopReason) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlx());
			RecordMemStop(reason3, assembled.LastCleanKhz);
			progress.Report(MemUserLineFor(LastMemStopReason, LastMemStopLastCleanKhz, LastMeasurementFailure));
			return 0;
		}
		if (assembled.CapBound)
		{
			bool flag4 = MemCrashVendorIsAmd(_settings.Settings);
			progress.Report(MemCrashCapUserLine(MemOffsetUnits.DisplayMhz(assembled.FinalOffKhz, (!flag4) ? GpuVendor.Nvidia : GpuVendor.Amd), MemOffsetUnits.DisplayMhz(_settings.Settings.GpuTuneMemCrashKhz, (!flag4) ? GpuVendor.Nvidia : GpuVendor.Amd)));
			return assembled.FinalOffKhz;
		}
		IProgress<string> progress2 = progress;
		string value3;
		if (assembled.Band.Length <= 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpL());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpl());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpL());
			defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpM());
			defaultInterpolatedStringHandler.AppendFormatted(GainBandText(assembled.Band));
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		progress2.Report(value3);
		return assembled.FinalOffKhz;
		int? Stop(string lastStopNote, string? reason2 = null)
		{
			LastStopNote = lastStopNote;
			RecordMemStop(reason2, 0);
			progress.Report(MemUserLineFor(LastMemStopReason, LastMemStopLastCleanKhz, LastMeasurementFailure));
			return null;
		}
	}

	internal static string MemGainLogText(VramGainPhase.Outcome? gain, EngineTuning.VramT v)
	{
		int num = gain?.Pairs ?? 0;
		string text = gain?.Why;
		string value = ((text != null && text.Length > 0) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpm());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!VramSweepRules.GainMeasured(num))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpN());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVV());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpn());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		double gainPct = gain.Value.GainPct;
		if (!VramSweepRules.GainComplete(num, v))
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpO());
			defaultInterpolatedStringHandler.AppendFormatted(gainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpo());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
			defaultInterpolatedStringHandler.AppendFormatted(v.GainPairs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpP());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpp());
			return defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpQ();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpO());
		defaultInterpolatedStringHandler.AppendFormatted(gainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayz());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static IEnumerable<TuneIntent> MemRun(TuneCtx ctx, VramPhase.Setup s, string? profile, int? crashCapKhz)
	{
		ctx.Tuning = s.Tuning;
		foreach (TuneIntent item in VramPhase.Run(ctx, s, TuneEngine.Mutation.None))
		{
			yield return item;
		}
		VramPhase.Outcome? vram = ctx.Vram;
		if (!vram.HasValue)
		{
			yield break;
		}
		VramPhase.Outcome valueOrDefault = vram.GetValueOrDefault();
		if (MemRunIsNotAResult(valueOrDefault.StepsTested))
		{
			yield break;
		}
		int num = MemFinalOffsetKhz(valueOrDefault.LastCleanKhz, profile, crashCapKhz);
		if (num <= 0)
		{
			yield break;
		}
		foreach (TuneIntent item2 in VramGainPhase.Run(ctx, new VramGainPhase.Setup(num, 0, s.Tuning, s.StockMemC), TuneEngine.Mutation.None))
		{
			yield return item2;
		}
	}

	private (VramRunResult Result, MemBenchEvidence Evidence) RunVramWithEvidence(int seconds, CancellationToken ct, int requestedKhz, int? seatedKhz, string phase)
	{
		string currentHwSignature = CurrentHwSignature;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		Stopwatch timer = Stopwatch.StartNew();
		List<MemBenchSample> samples = new List<MemBenchSample>();
		bool truncated = false;
		CancellationTokenSource stop = new CancellationTokenSource();
		try
		{
			Task task = Task.Run(delegate
			{
				while (!stop.IsCancellationRequested)
				{
					long elapsedMilliseconds = timer.ElapsedMilliseconds;
					GpuLive gpuLive = ReadLive();
					long elapsedMilliseconds2 = timer.ElapsedMilliseconds;
					if (stop.IsCancellationRequested)
					{
						break;
					}
					if (samples.Count < 1024)
					{
						samples.Add(new MemBenchSample(elapsedMilliseconds2, elapsedMilliseconds2 - elapsedMilliseconds, gpuLive.MemMhz, gpuLive.LoadPct, gpuLive.PowerW, gpuLive.EdgeC, gpuLive.HotspotC, gpuLive.MemC));
					}
					else
					{
						truncated = true;
					}
					if (stop.Token.WaitHandle.WaitOne(1000 / SampleHz))
					{
						break;
					}
				}
			});
			VramRunResult item;
			long endedMs;
			DateTimeOffset utcNow2;
			try
			{
				item = RunVramBench(seconds, ct);
			}
			finally
			{
				endedMs = timer.ElapsedMilliseconds;
				utcNow2 = DateTimeOffset.UtcNow;
				stop.Cancel();
				task.GetAwaiter().GetResult();
			}
			samples.RemoveAll((MemBenchSample s) => s.ElapsedMs > endedMs);
			MemBenchEvidence item2 = new MemBenchEvidence(requestedKhz, seatedKhz, seconds, phase, currentHwSignature, utcNow, utcNow2, samples.ToArray(), truncated);
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(120, 9, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpq());
			handler.AppendFormatted(phase);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpR());
			handler.AppendFormatted(requestedKhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpr());
			handler.AppendFormatted(seatedKhz?.ToString(CultureInfo.InvariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpS());
			handler.AppendFormatted(currentHwSignature);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dps());
			handler.AppendFormatted(utcNow, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dyw());
			handler.AppendFormatted(utcNow2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iL());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYb());
			handler.AppendFormatted(seconds);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpT());
			handler.AppendFormatted(samples.Count);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpt());
			handler.AppendFormatted(truncated);
			string text = string.Create(invariantCulture, ref handler);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpU());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.MemMhz)));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpu());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.GpuLoadPct)));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpV());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.PowerW)));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpv());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.EdgeC)));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpW());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.HotspotC)));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpw());
			defaultInterpolatedStringHandler.AppendFormatted(Range(samples.Select((MemBenchSample x) => x.MemC)));
			LogService.Info(text + defaultInterpolatedStringHandler.ToStringAndClear());
			return (Result: item, Evidence: item2);
		}
		finally
		{
			if (stop != null)
			{
				((IDisposable)stop).Dispose();
			}
		}
		static string Range(IEnumerable<float?> values)
		{
			float[] array = values.Where((float? x) => x.HasValue && float.IsFinite(x.GetValueOrDefault())).Select(delegate(float? x)
			{
				float? num = x;
				return num.Value;
			}).ToArray();
			if (array.Length != 0)
			{
				IFormatProvider invariantCulture2 = CultureInfo.InvariantCulture;
				DefaultInterpolatedStringHandler handler2 = new DefaultInterpolatedStringHandler(2, 2, invariantCulture2);
				handler2.AppendFormatted(array.Min(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				handler2.AppendFormatted(array.Max(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				return string.Create(invariantCulture2, ref handler2);
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km();
		}
	}
}
