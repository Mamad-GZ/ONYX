namespace ONYX.App.Engine;

internal sealed class TuneCtx
{
	internal TuneObs Last { get; set; } = new TuneObs.Ack();


	internal EngineTuning? Tuning { get; set; }

	internal EngineTuning.ThermT Therm => (Tuning ?? EngineTuning.Builtin).Therm;

	internal int RecipeTimeoutStrikes { get; set; }

	internal int BenchTimeouts { get; set; }

	internal bool BrakeRecoveryUsed { get; set; }

	internal string? Braked { get; set; }

	internal string? StockLimited { get; set; }

	internal ThermalRules.StockPeak? StockPeak { get; set; }

	internal bool LeversAtStock { get; set; } = true;


	internal BenchObserved Bench
	{
		get
		{
			if (!(Last is TuneObs.Bench bench))
			{
				return default(BenchObserved);
			}
			return bench.Result;
		}
	}

	internal TuneObs.Mem Mem
	{
		get
		{
			if (!(Last is TuneObs.Mem result))
			{
				return new TuneObs.Mem(0.0, -1L, Ok: false, null);
			}
			return result;
		}
	}

	internal TuneObs.Gate? Gate => Last as TuneObs.Gate;

	internal bool LeversSeated
	{
		get
		{
			if (Last is TuneObs.Levers levers)
			{
				return levers.Seat != LeverSeat.Refused;
			}
			return true;
		}
	}

	internal bool LeversUnverified
	{
		get
		{
			if (Last is TuneObs.Levers levers)
			{
				return levers.Seat == LeverSeat.Unverified;
			}
			return false;
		}
	}

	internal ClockScanPhase.Outcome? Scan { get; set; }

	internal PerfGatePhase.Outcome? Perf { get; set; }

	internal TuneEngine.UvOutcome? Uv { get; set; }

	internal NvRun.Outcome? Run { get; set; }

	internal MaxCoolPhase.Outcome? MaxCool { get; set; }

	internal PowerCapPhase.Outcome? PowerCap { get; set; }

	internal VramPhase.Outcome? Vram { get; set; }

	internal VramGainPhase.Outcome? VramGain { get; set; }

	internal AmdUvPhase.Outcome? AmdUv { get; set; }

	internal AmdMaxCoolPhase.Outcome? AmdMaxCool { get; set; }

	internal AmdClockCoolPhase.Outcome? AmdClockCool { get; set; }

	internal AmdPowerCoolPhase.Outcome? AmdPowerCool { get; set; }

	internal AmdPairedPhase.Outcome? AmdPaired { get; set; }

	internal AmdRun.Outcome? Amd { get; set; }

	internal AmdCombinedPhase.Outcome? AmdCombined { get; set; }
}
