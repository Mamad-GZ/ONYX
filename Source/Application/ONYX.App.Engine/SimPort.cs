using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class SimPort : IGpuPort
{
	internal sealed record Spec(string Name, int StockMv, double StockScore, int UnstableAtKhz, int HangAtKhz, int ArtifactAtKhz, double MvPerKhz, int MvQuantum, bool VoltReadable, int FanPinDecayPerBench, bool PowerLimited, int SoakUnstableAtKhz = 0, bool RefuseWritesAfterInstability = false, bool LockNotReadable = false, bool RefuseLock = false, bool RefuseAllWrites = false, double MemBaseGbps = 0.0, int MemKneeKhz = 0, int MemErrorsAtKhz = 0, int MemCrashAtKhz = 0, int AmdBoostCeilingMhz = 0, int SoakCeilingCreepMhz = 0, int SoakPowerCreepW = 0, double PowerCutPerfSlope = 0.32, float EdgeBaseC = 55f, float MaxOverMeanEdgeC = 1.26f, float MaxOverMeanHotC = 4f, float HotBaseC = 81f, float HotPerUvMvC = 0f, int BurstUnstableAtKhz = 0, double ScoreJitterPct = 0.0, int KneeAtKhz = 0, bool KneeIsTransient = false, int FlatFromKhz = 0, int StallAtKhz = 0, int ClampAtKhz = 0, double SoakScoreFactor = 0.8, int MvFloorMv = 0, int DieOnBench = 0, bool CoolsDownUnloaded = true, int StuckClockMhz = 0, int DieFromStockBench = 0, bool LockSavesPower = false, double WarmDropPct = 0.0, float ClockFloorMhz = 0f, float SoakPowerReboundW = 0f, double NegDeltaScorePenalty = 0.0, int AmdUvUnstableAtMv = 0, int AmdUvSoakUnstableAtMv = 0, bool AmdUvInverted = false, int AmdMvReadSkewMv = 0, int AmdMvReadSkewFromMv = -30, int MemHotAtKhz = 0, int MemTimeoutAtKhz = 0, int MemSlowerAboveKhz = 0, float MemStockC = 0f, float MemCPer100Mhz = 0f, float MemCPerBench = 0f, int MemThrottleFromBench = 0, float AmdFactoryPowerClockCapMhz = 0f, double AmdCappedNoiseDriftPctPerStep = 0.0, float AmdFactoryPowerCapLiftMhzPerMv = 0f, int HangAtUvMv = 0, int HangCappedAtUvMv = int.MinValue, int RefuseUvAtOrBelowMv = 0, int RefusePinAtOrBelowMv = 0, int AmdUvLightDiesAtMv = 0)
	{
		internal static Spec Rtx3070Ti => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKs(), 1075, 1604.0, 270000, 270000, 0, 0.0008333333333333334, 6, VoltReadable: true, 0, PowerLimited: false);

		internal static Spec Rtx3080Short => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKT(), 1019, 2302.0, 330000, 0, 330000, 0.0006666666666666666, 12, VoltReadable: true, 0, PowerLimited: false);

		internal static Spec PascalNoVolt => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKt(), 0, 900.0, 150000, 150000, 0, 0.0, 0, VoltReadable: false, 0, PowerLimited: false);

		internal static Spec SoakBreaker => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKU(), 1050, 1200.0, 120000, 0, 0, 0.0008333333333333334, 6, VoltReadable: true, 0, PowerLimited: false, 60000);

		internal static Spec SoakBreakerNoRoom => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKu(), 1050, 1200.0, 75000, 0, 0, 0.0008333333333333334, 6, VoltReadable: true, 0, PowerLimited: false, 15000);

		internal static Spec ThermalBrakeCard => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKV(), 1075, 1604.0, 270000, 0, 0, 0.0008333333333333334, 6, VoltReadable: true, 0, PowerLimited: false, 0, RefuseWritesAfterInstability: false, LockNotReadable: false, RefuseLock: false, RefuseAllWrites: false, 0.0, 0, 0, 0, 0, 0, 0, 0.32, 88.5f);

		internal static Spec GateWriteRefused => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKv(), 1010, 1800.0, 150000, 0, 0, 0.0008, 6, VoltReadable: true, 0, PowerLimited: false, 0, RefuseWritesAfterInstability: true);

		internal static Spec LockUnreadable => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKW(), 1050, 1500.0, 210000, 0, 0, 0.0007142857142857143, 6, VoltReadable: true, 0, PowerLimited: false, 0, RefuseWritesAfterInstability: false, LockNotReadable: true);

		internal static Spec BurstBreaker => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKw(), 1000, 900.0, 150000, 0, 0, 0.0008, 6, VoltReadable: true, 0, PowerLimited: false, 0, RefuseWritesAfterInstability: false, LockNotReadable: false, RefuseLock: false, RefuseAllWrites: false, 0.0, 0, 0, 0, 0, 0, 0, 0.32, 55f, 1.26f, 4f, 81f, 0f, 90000);

		internal static Spec ThermalBrakeStuck => ThermalBrakeCard with
		{
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKX(),
			CoolsDownUnloaded = false
		};

		internal static Spec Rx9070XtFanDecay => new Spec(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKx(), 924, 5325.0, 90000, 0, 0, 0.0002777777777777778, 1, VoltReadable: true, 4, PowerLimited: true);

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKY());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZn());
			builder.Append(StockScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKy());
			builder.Append(UnstableAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKZ());
			builder.Append(HangAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKz());
			builder.Append(ArtifactAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkA());
			builder.Append(MvPerKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gbb());
			builder.Append(MvQuantum.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gka());
			builder.Append(VoltReadable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkB());
			builder.Append(FanPinDecayPerBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkb());
			builder.Append(PowerLimited.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkC());
			builder.Append(SoakUnstableAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkc());
			builder.Append(RefuseWritesAfterInstability.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkD());
			builder.Append(LockNotReadable.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkd());
			builder.Append(RefuseLock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkE());
			builder.Append(RefuseAllWrites.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gke());
			builder.Append(MemBaseGbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkF());
			builder.Append(MemKneeKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkf());
			builder.Append(MemErrorsAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkG());
			builder.Append(MemCrashAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkg());
			builder.Append(AmdBoostCeilingMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkH());
			builder.Append(SoakCeilingCreepMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkh());
			builder.Append(SoakPowerCreepW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkI());
			builder.Append(PowerCutPerfSlope.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gki());
			builder.Append(EdgeBaseC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkJ());
			builder.Append(MaxOverMeanEdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkj());
			builder.Append(MaxOverMeanHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkK());
			builder.Append(HotBaseC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkk());
			builder.Append(HotPerUvMvC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkL());
			builder.Append(BurstUnstableAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkl());
			builder.Append(ScoreJitterPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkM());
			builder.Append(KneeAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkm());
			builder.Append(KneeIsTransient.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkN());
			builder.Append(FlatFromKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkn());
			builder.Append(StallAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkO());
			builder.Append(ClampAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gko());
			builder.Append(SoakScoreFactor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkP());
			builder.Append(MvFloorMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkp());
			builder.Append(DieOnBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkQ());
			builder.Append(CoolsDownUnloaded.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkq());
			builder.Append(StuckClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkR());
			builder.Append(DieFromStockBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkr());
			builder.Append(LockSavesPower.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkS());
			builder.Append(WarmDropPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gks());
			builder.Append(ClockFloorMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkT());
			builder.Append(SoakPowerReboundW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkt());
			builder.Append(NegDeltaScorePenalty.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkU());
			builder.Append(AmdUvUnstableAtMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gku());
			builder.Append(AmdUvSoakUnstableAtMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkV());
			builder.Append(AmdUvInverted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkv());
			builder.Append(AmdMvReadSkewMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkW());
			builder.Append(AmdMvReadSkewFromMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkw());
			builder.Append(MemHotAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkX());
			builder.Append(MemTimeoutAtKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkx());
			builder.Append(MemSlowerAboveKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkY());
			builder.Append(MemStockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gky());
			builder.Append(MemCPer100Mhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkZ());
			builder.Append(MemCPerBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gkz());
			builder.Append(MemThrottleFromBench.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLA());
			builder.Append(AmdFactoryPowerClockCapMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLa());
			builder.Append(AmdCappedNoiseDriftPctPerStep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLB());
			builder.Append(AmdFactoryPowerCapLiftMhzPerMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLb());
			builder.Append(HangAtUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLC());
			builder.Append(HangCappedAtUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLc());
			builder.Append(RefuseUvAtOrBelowMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLD());
			builder.Append(RefusePinAtOrBelowMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gLd());
			builder.Append(AmdUvLightDiesAtMv.ToString());
			return true;
		}
	}

	private readonly Spec _s;

	private LeverSet _levers = LeverSet.Stock;

	private bool _kneeDipped;

	private int _fanPin;

	private int _benchCount;

	private int _stockBenchCount;

	private bool _pinBroken;

	private AbortReason _pending;

	private bool _wedged;

	private long _lightTick = 1000L;

	private string GoldenHash
	{
		get
		{
			uint num = 2166136261u;
			string name = _s.Name;
			foreach (char c in name)
			{
				num ^= c;
				num *= 16777619;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC());
			defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	internal int RestoreCalls { get; private set; }

	internal LeverSet Final => _levers;

	internal List<string> Applied { get; } = new List<string>();


	internal int Recoveries { get; private set; }

	internal int MemBenches { get; private set; }

	internal int PreCools { get; private set; }

	internal List<int> BenchSeconds { get; } = new List<int>();


	internal int Bursts { get; private set; }

	internal int CoolDowns { get; private set; }

	internal int Lights { get; private set; }

	private float LightCeiling => (float)((_s.AmdBoostCeilingMhz > 0) ? _s.AmdBoostCeilingMhz : 2100) + (float)_levers.CoreOffsetKhz / 1000f;

	internal void ArmAbort(AbortReason reason)
	{
		_pending = reason;
	}

	internal SimPort(Spec s)
	{
		_s = s;
	}

	public AbortReason ShouldAbort()
	{
		if (_pending == AbortReason.None)
		{
			return AbortReason.None;
		}
		AbortReason pending = _pending;
		_pending = AbortReason.None;
		return pending;
	}

	public void RestoreStock()
	{
		RestoreCalls++;
		_levers = LeverSet.Stock;
		_fanPin = 0;
		_wedged = false;
	}

	public void RecoverDriver()
	{
		Recoveries++;
	}

	public void PreCool()
	{
		PreCools++;
	}

	public MemObserved MemBench(int seconds)
	{
		MemBenches++;
		int memOffsetKhz = _levers.MemOffsetKhz;
		float? memC = ((!(_s.MemStockC > 0f)) ? ((_s.MemHotAtKhz > 0) ? new float?((memOffsetKhz >= _s.MemHotAtKhz) ? 95f : 70f) : null) : new float?(_s.MemStockC + (float)memOffsetKhz / 100000f * _s.MemCPer100Mhz + (float)MemBenches * _s.MemCPerBench));
		bool memThrottled = _s.MemThrottleFromBench > 0 && MemBenches >= _s.MemThrottleFromBench;
		if (_s.MemTimeoutAtKhz > 0 && memOffsetKhz >= _s.MemTimeoutAtKhz)
		{
			return new MemObserved(0.0, -1L, Ok: false, memC, TimedOut: true, memThrottled);
		}
		if (_s.MemCrashAtKhz > 0 && memOffsetKhz >= _s.MemCrashAtKhz)
		{
			return new MemObserved(0.0, -1L, Ok: false, memC, TimedOut: false, memThrottled);
		}
		long errors = ((_s.MemErrorsAtKhz > 0 && memOffsetKhz >= _s.MemErrorsAtKhz) ? 32 : 0);
		double num = ((_s.MemKneeKhz > 0 && memOffsetKhz > _s.MemKneeKhz) ? (_s.MemBaseGbps * 0.9) : (_s.MemBaseGbps + (double)memOffsetKhz / 100000.0));
		if (_s.MemSlowerAboveKhz > 0 && memOffsetKhz >= _s.MemSlowerAboveKhz)
		{
			num *= 0.98;
		}
		return new MemObserved(num, errors, Ok: true, memC, TimedOut: false, memThrottled);
	}

	public void PinFan(int pct)
	{
		_fanPin = pct;
	}

	public void ReleaseFan()
	{
		_fanPin = 0;
	}

	public LeverWrite Write(LeverSet want)
	{
		if (_wedged)
		{
			return LeverWrite.Refused(_levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gen());
		}
		if (_s.HangAtKhz > 0 && want.CoreOffsetKhz >= _s.HangAtKhz)
		{
			return LeverWrite.Refused(_levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geO());
		}
		if (_s.RefuseAllWrites)
		{
			return LeverWrite.Refused(_levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geo());
		}
		if (AmdGpuPort.IsUvStepShape(want))
		{
			int num = (AmdGpuPort.IsPowerPinShape(want) ? BoundaryMemory.MergeUvDeath(_s.RefuseUvAtOrBelowMv, _s.RefusePinAtOrBelowMv) : _s.RefuseUvAtOrBelowMv);
			if (num < 0 && want.AmdVoltCapMv <= num)
			{
				LeverSet levers = _levers;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzW());
				defaultInterpolatedStringHandler.AppendFormatted(want.AmdVoltCapMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzw());
				return LeverWrite.Refused(levers, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (_s.RefuseLock && want.ClockLockMhz != 0)
		{
			return LeverWrite.Refused(_levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geP());
		}
		if (_s.ClampAtKhz > 0 && want.CoreOffsetKhz > _s.ClampAtKhz)
		{
			_levers = want with
			{
				CoreOffsetKhz = _s.ClampAtKhz
			};
			Applied.Add(_levers.Brief());
			LeverSet levers2 = _levers;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAm());
			defaultInterpolatedStringHandler2.AppendFormatted(want.CoreOffsetKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEp());
			defaultInterpolatedStringHandler2.AppendFormatted(_s.ClampAtKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			return LeverWrite.Refused(levers2, defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		_levers = want;
		Applied.Add(want.Brief());
		if (!_s.LockNotReadable || want.ClockLockMhz <= 0)
		{
			LeverSet levers3 = _levers;
			string why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbI();
			double? amdClockCeilingMhz = LightCeiling;
			return new LeverWrite(LeverSeat.Seated, levers3, why, AmdShapeReadBack: true, default(MeasurementFailure), amdClockCeilingMhz);
		}
		return new LeverWrite(LeverSeat.Unverified, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gep());
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		BenchSeconds.Add(seconds);
		return RunBench(seconds, sampled);
	}

	public BenchObserved Burst(int seconds)
	{
		Bursts++;
		int coreOffsetKhz = _levers.CoreOffsetKhz;
		if (_s.BurstUnstableAtKhz > 0 && coreOffsetKhz >= _s.BurstUnstableAtKhz)
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: false);
		}
		return RunBench(seconds, sampled: false);
	}

	public BenchObserved Light(int seconds)
	{
		Lights++;
		if (_s.AmdUvLightDiesAtMv < 0 && _levers.AmdVoltCapMv < 0 && _levers.AmdVoltCapMv <= _s.AmdUvLightDiesAtMv)
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: true);
		}
		BenchObserved observed = RunBench(seconds, sampled: true);
		if (observed.Died || observed.Failure.Present)
		{
			return observed;
		}
		long start = _lightTick;
		_lightTick += (long)seconds * 1000L + 1000;
		LightCoverageSample[] samples = (from i in Enumerable.Range(0, seconds * 4)
			select new LightCoverageSample(start + (long)i * 250L, start + (long)i * 250L + 1, LightCeiling, observed.Mv.GetValueOrDefault(1000f), 40f, observed.Watt, observed.EdgeC, observed.HotC)).ToArray();
		return observed with
		{
			LightCoverage = new LightCoverageEvidence(new LightWorkTrace(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fua(), 4098u, 1u, 1u, 1L, start, start + (long)seconds * 1000L, seconds), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fua(), samples)
		};
	}

	public bool CoolDown()
	{
		CoolDowns++;
		return _s.CoolsDownUnloaded;
	}

	private BenchObserved RunBench(int seconds, bool sampled)
	{
		_benchCount++;
		int coreOffsetKhz = _levers.CoreOffsetKhz;
		if (coreOffsetKhz == 0 && _levers.ClockLockMhz == 0)
		{
			_stockBenchCount++;
			if (_s.DieFromStockBench > 0 && _stockBenchCount >= _s.DieFromStockBench)
			{
				return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
			}
		}
		if (_s.DieOnBench > 0 && _benchCount == _s.DieOnBench)
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
		}
		if (_s.HangAtKhz > 0 && coreOffsetKhz >= _s.HangAtKhz)
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, sampled);
		}
		if ((_s.HangAtUvMv < 0 && coreOffsetKhz == 0 && _levers.AmdVoltCapMv < 0 && _levers.AmdVoltCapMv <= _s.HangAtUvMv) || (coreOffsetKhz < 0 && _levers.AmdVoltCapMv <= _s.HangCappedAtUvMv))
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, sampled);
		}
		if (seconds >= 40 && _s.SoakUnstableAtKhz > 0 && coreOffsetKhz >= _s.SoakUnstableAtKhz)
		{
			double score = _s.StockScore * _s.SoakScoreFactor;
			string goldenHash = GoldenHash;
			float? edgeC = 60f;
			float? hotC = 84f;
			float? watt = 190f;
			float? mhz = 1900f;
			float? mv = (_s.VoltReadable ? new float?(_s.StockMv - 10) : null);
			float? peakMv = (_s.VoltReadable ? new float?(_s.StockMv - 10) : null);
			bool sampled2 = sampled;
			float? inLoadMhz = (sampled ? new float?(1900f) : null);
			return new BenchObserved(score, goldenHash, edgeC, hotC, watt, mhz, mv, peakMv, null, 35, TimedOut: false, sampled2, null, null, null, null, null, null, null, PinBroken: false, null, 0, inLoadMhz);
		}
		if (_s.StallAtKhz > 0 && coreOffsetKhz >= _s.StallAtKhz)
		{
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZx(), null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
		}
		if (coreOffsetKhz >= _s.UnstableAtKhz && _s.RefuseWritesAfterInstability)
		{
			_wedged = true;
		}
		if (coreOffsetKhz >= _s.UnstableAtKhz)
		{
			return new BenchObserved(0.0, GoldenHash, null, null, null, null, null, null, null, 0, TimedOut: false, sampled);
		}
		bool flag = _s.ArtifactAtKhz > 0 && coreOffsetKhz >= _s.ArtifactAtKhz;
		float? num = null;
		if (_s.VoltReadable)
		{
			double num2 = (double)_s.StockMv - (double)coreOffsetKhz * _s.MvPerKhz;
			if (_s.MvFloorMv > 0 && num2 < (double)_s.MvFloorMv)
			{
				num2 = _s.MvFloorMv;
			}
			num = ((_s.MvQuantum > 0) ? ((float)(Math.Round(num2 / (double)_s.MvQuantum) * (double)_s.MvQuantum)) : ((float)num2));
		}
		float? num3 = ((_fanPin > 0) ? new float?(Math.Max(30, _fanPin - _s.FanPinDecayPerBench * (_benchCount - 1))) : null);
		if (_fanPin > 0 && num3.HasValue && Math.Abs(num3.GetValueOrDefault() - (float)_fanPin) > 4f)
		{
			_pinBroken = true;
		}
		float num4 = _s.HotBaseC + ((_s.FanPinDecayPerBench > 0) ? ((float)_benchCount * 0.7f) : 0f);
		if (_s.HotPerUvMvC != 0f && _levers.AmdVoltCapMv < 0)
		{
			num4 += (float)_levers.AmdVoltCapMv * _s.HotPerUvMvC;
		}
		int num5 = ((_s.FlatFromKhz > 0 && coreOffsetKhz > _s.FlatFromKhz) ? _s.FlatFromKhz : coreOffsetKhz);
		double num6 = 1.0 + (double)num5 / 1000000.0 * (_s.PowerLimited ? 8.0 : 5.0);
		if (_s.KneeAtKhz > 0 && coreOffsetKhz >= _s.KneeAtKhz && (!_s.KneeIsTransient || !_kneeDipped))
		{
			double num7 = (_s.PowerLimited ? 8.0 : 5.0);
			num6 = (1.0 + (double)(_s.KneeAtKhz - 30000) / 1000000.0 * num7) * 0.97;
			_kneeDipped = true;
		}
		if (_s.WarmDropPct > 0.0 && _benchCount > 2)
		{
			num6 *= 1.0 - _s.WarmDropPct / 100.0;
		}
		if (_s.ScoreJitterPct > 0.0)
		{
			num6 *= 1.0 + (double)((_benchCount % 2 == 1) ? 1 : (-1)) * _s.ScoreJitterPct / 100.0;
		}
		float num8 = ((_s.AmdBoostCeilingMhz > 0 && coreOffsetKhz < 0) ? 1950f : (1950f + (float)coreOffsetKhz / 1000f));
		if (coreOffsetKhz < 0 && _s.ClockFloorMhz > 0f)
		{
			num8 = Math.Max(num8, _s.ClockFloorMhz);
		}
		float num9 = ((_s.StuckClockMhz <= 0) ? ((_levers.ClockLockMhz > 0) ? Math.Min(num8, _levers.ClockLockMhz) : num8) : ((float)_s.StuckClockMhz));
		float num10 = ((_s.AmdFactoryPowerClockCapMhz > 0f && _levers.AmdVoltCapMv < 0) ? (_s.AmdFactoryPowerClockCapMhz + (float)(-_levers.AmdVoltCapMv) * _s.AmdFactoryPowerCapLiftMhzPerMv) : _s.AmdFactoryPowerClockCapMhz);
		if (_s.AmdFactoryPowerClockCapMhz > 0f && _levers.AmdPowerPct <= 0 && num9 > num10)
		{
			double num11 = (_s.PowerLimited ? 8.0 : 5.0);
			double num12 = 1.0 + (double)num5 / 1000000.0 * num11;
			double num13 = 1.0 + (double)(num10 - 1950f) / 1000.0 * num11;
			num6 *= num13 / num12 * (1.0 + _s.AmdCappedNoiseDriftPctPerStep / 100.0 * (double)Math.Max(0, coreOffsetKhz) / 30000.0);
			num9 = num10;
		}
		if (_s.AmdBoostCeilingMhz > 0)
		{
			float num14 = (float)_s.AmdBoostCeilingMhz + (float)_levers.CoreOffsetKhz / 1000f + (float)((seconds >= 40) ? _s.SoakCeilingCreepMhz : 0);
			if (num9 > num14)
			{
				num9 = num14;
			}
			num6 = (double)num9 / 1950.0;
		}
		float num15 = ((_s.LockSavesPower && num9 < num8) ? (num9 / num8) : 1f);
		float num16 = (_s.PowerLimited ? 304f : ((_s.AmdBoostCeilingMhz > 0) ? 200f : ((float)(200.0 - (double)coreOffsetKhz / 1000000.0 * 60.0)))) * num15;
		if (coreOffsetKhz < 0 && _s.AmdBoostCeilingMhz <= 0)
		{
			num6 = (double)num9 / 1950.0 * (1.0 - _s.NegDeltaScorePenalty);
			num16 = Math.Max(30f, (float)(200.0 * (1.0 + (double)coreOffsetKhz / 1000000.0 * 2.0)));
			if (seconds >= 40)
			{
				num16 += _s.SoakPowerReboundW;
			}
			if (_s.VoltReadable)
			{
				double num17 = (double)_s.StockMv * ((double)num9 / 1950.0);
				if (_s.MvFloorMv > 0 && num17 < (double)_s.MvFloorMv)
				{
					num17 = _s.MvFloorMv;
				}
				num = ((_s.MvQuantum > 0) ? ((float)(Math.Round(num17 / (double)_s.MvQuantum) * (double)_s.MvQuantum)) : ((float)num17));
			}
		}
		float num18 = 0f;
		int amdVoltCapMv = _levers.AmdVoltCapMv;
		if (amdVoltCapMv != 0)
		{
			if (_s.VoltReadable)
			{
				double num19 = _s.StockMv + (_s.AmdUvInverted ? (-amdVoltCapMv) : amdVoltCapMv);
				if (_s.MvFloorMv > 0 && num19 < (double)_s.MvFloorMv)
				{
					num19 = _s.MvFloorMv;
				}
				num = ((_s.MvQuantum > 0) ? ((float)(Math.Round(num19 / (double)_s.MvQuantum) * (double)_s.MvQuantum)) : ((float)num19));
			}
			if (_s.AmdUvUnstableAtMv != 0 && amdVoltCapMv <= _s.AmdUvUnstableAtMv)
			{
				num6 *= 0.9;
			}
			if (seconds >= 40 && _s.AmdUvSoakUnstableAtMv != 0 && amdVoltCapMv <= _s.AmdUvSoakUnstableAtMv)
			{
				num6 *= 0.8;
			}
			if (_s.AmdBoostCeilingMhz > 0 && amdVoltCapMv < 0)
			{
				float num20 = num9 + (float)(-amdVoltCapMv) * 1.8f;
				float val = (float)_s.AmdBoostCeilingMhz + (float)_levers.CoreOffsetKhz / 1000f + (float)((seconds >= 40) ? _s.SoakCeilingCreepMhz : 0);
				float num21 = Math.Min(num20, val);
				if (num21 < num20 - 1f)
				{
					float num22 = (float)amdVoltCapMv * 0.82f;
					if (_s.VoltReadable)
					{
						double num23 = (float)_s.StockMv + num22;
						if (_s.MvFloorMv > 0 && num23 < (double)_s.MvFloorMv)
						{
							num23 = _s.MvFloorMv;
						}
						num = ((_s.MvQuantum > 0) ? ((float)(Math.Round(num23 / (double)_s.MvQuantum) * (double)_s.MvQuantum)) : ((float)num23));
					}
					num9 = Math.Min(num9, num21);
					num16 *= (float)(1.0 + (double)(num22 / (float)_s.StockMv) * 2.6);
					num18 = num22 / 18f;
				}
				else
				{
					num6 *= (double)(num21 / num9);
					num9 = num21;
					if (_s.VoltReadable)
					{
						double num24 = (double)_s.StockMv + (double)amdVoltCapMv * 0.2;
						num = ((_s.MvQuantum > 0) ? ((float)(Math.Round(num24 / (double)_s.MvQuantum) * (double)_s.MvQuantum)) : ((float)num24));
					}
					num18 = 0.5f;
				}
			}
			else
			{
				num16 *= (float)(1.0 + (double)amdVoltCapMv / 1000.0 * 0.5);
				num18 = (float)amdVoltCapMv / 30f;
			}
		}
		if (_s.AmdMvReadSkewMv != 0 && num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			num = valueOrDefault + (float)((amdVoltCapMv == 0) ? (-_s.AmdMvReadSkewMv) : ((amdVoltCapMv <= _s.AmdMvReadSkewFromMv) ? _s.AmdMvReadSkewMv : 0));
		}
		int amdPowerPct = _levers.AmdPowerPct;
		if (amdPowerPct < 0)
		{
			num6 *= 1.0 + (double)amdPowerPct / 100.0 * _s.PowerCutPerfSlope;
			num16 *= (float)(1.0 + (double)amdPowerPct / 100.0);
			if (seconds >= 40)
			{
				num16 += (float)_s.SoakPowerCreepW;
			}
			num9 *= (float)(1.0 + (double)amdPowerPct / 100.0 * 0.38);
			if (num.HasValue)
			{
				float valueOrDefault2 = num.GetValueOrDefault();
				num = (float)((double)valueOrDefault2 * (1.0 + (double)amdPowerPct / 100.0 * 0.25));
			}
			num4 += (float)amdPowerPct / 3f;
			num18 += (float)amdPowerPct / 100f;
		}
		double score2 = _s.StockScore * num6;
		string hash = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRg() : GoldenHash);
		float? edgeC2 = _s.EdgeBaseC + ((coreOffsetKhz < 0) ? ((float)coreOffsetKhz / 100000f * 3f) : ((float)coreOffsetKhz / 100000f)) - (1f - num15) * 30f + num18;
		return new BenchObserved(HotC: num4, Watt: num16, Mhz: num9, Mv: num, PeakMv: num, FanPct: num3, Samples: sampled ? ((seconds >= 40) ? 35 : 9) : 0, Sampled: sampled, PinBroken: _pinBroken, MaxEdgeC: sampled ? new float?(_s.EdgeBaseC + (float)coreOffsetKhz / 100000f + _s.MaxOverMeanEdgeC) : null, MaxHotC: sampled ? new float?(num4 + _s.MaxOverMeanHotC) : null, MvStep: (sampled && _s.VoltReadable) ? new float?(_s.MvQuantum) : null, EdgeStep: sampled ? new float?(0.02734375f) : null, WStep: sampled ? new float?(0.02f) : null, InLoadMhz: sampled ? new float?(num9) : null, Score: score2, Hash: hash, EdgeC: edgeC2, TimedOut: false);
	}
}
