using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal sealed class UvTape
{
	internal readonly record struct Point(double? Score, int Mv, string Source, float? Watt = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRG());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edo());
			builder.Append((object?)Source);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
			builder.Append(Watt.ToString());
			return true;
		}
	}

	internal sealed class Port : IGpuPort
	{
		private readonly UvTape _t;

		private LeverSet _levers = LeverSet.Stock;

		private int _burstsAtGate;

		internal List<int> Misses { get; } = new List<int>();


		internal int RestoreCalls { get; private set; }

		internal LeverSet Final => _levers;

		internal bool GateWasInferred { get; private set; }

		private bool AtFieldGate
		{
			get
			{
				if (_levers.CoreOffsetKhz == _t.GateAtKhz)
				{
					return _t.GateSoak.HasValue;
				}
				return false;
			}
		}

		internal int BurstsFromVerdict { get; private set; }

		internal Port(UvTape t)
		{
			_t = t;
		}

		public AbortReason ShouldAbort()
		{
			return AbortReason.None;
		}

		public void RestoreStock()
		{
			RestoreCalls++;
			_levers = LeverSet.Stock;
		}

		public void RecoverDriver()
		{
		}

		public void PreCool()
		{
		}

		public MemObserved MemBench(int seconds)
		{
			return new MemObserved(0.0, -1L, Ok: false);
		}

		public void PinFan(int pct)
		{
		}

		public void ReleaseFan()
		{
		}

		public BenchObserved Burst(int seconds)
		{
			BurstsFromVerdict++;
			_burstsAtGate++;
			if (AtFieldGate)
			{
				(int, bool)? gateBurstFailed = _t.GateBurstFailed;
				if (gateBurstFailed.HasValue)
				{
					(int, bool) valueOrDefault = gateBurstFailed.GetValueOrDefault();
					if (valueOrDefault.Item1 == _burstsAtGate)
					{
						if (!valueOrDefault.Item2)
						{
							return new BenchObserved(_t.GateSoak?.Score ?? _t.StockScore, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRg(), null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: false);
						}
						return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: false);
					}
				}
			}
			return Obs(_t.GateSoak?.Score ?? _t.StockScore, _t.GateSoak?.Mv ?? _t.StockMv, 0, sampled: false);
		}

		public BenchObserved Light(int seconds)
		{
			return new BenchObserved(1.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: false);
		}

		public bool CoolDown()
		{
			return true;
		}

		private bool Has(int khz)
		{
			if (khz != 0)
			{
				return _t.Points.ContainsKey(khz);
			}
			return true;
		}

		public LeverWrite Write(LeverSet want)
		{
			if (!Has(want.CoreOffsetKhz))
			{
				Miss(want.CoreOffsetKhz);
				return LeverWrite.Refused(_levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fRH());
			}
			_levers = want;
			_burstsAtGate = 0;
			return new LeverWrite((want.ClockLockMhz > 0) ? LeverSeat.Unverified : LeverSeat.Seated, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZl());
		}

		public BenchObserved Bench(int seconds, bool sampled)
		{
			int coreOffsetKhz = _levers.CoreOffsetKhz;
			bool num = seconds >= 40;
			if (num && !AtFieldGate)
			{
				GateWasInferred = true;
			}
			if (num && AtFieldGate)
			{
				Point? gateSoak = _t.GateSoak;
				if (gateSoak.HasValue)
				{
					Point valueOrDefault = gateSoak.GetValueOrDefault();
					return Obs(valueOrDefault.Score.GetValueOrDefault(), valueOrDefault.Mv, 35, sampled);
				}
			}
			if (coreOffsetKhz == 0)
			{
				return Obs(_t.StockScore, _t.StockMv, sampled ? 9 : 0, sampled);
			}
			Point point = _t.Points[coreOffsetKhz];
			return Obs(point.Score ?? _t.StockScore, point.Mv, sampled ? 9 : 0, sampled, point.Watt);
		}

		private static BenchObserved Obs(double score, int mv, int samples, bool sampled, float? watt = null)
		{
			return new BenchObserved(score, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, watt, null, mv, mv, null, samples, TimedOut: false, sampled);
		}

		private void Miss(int khz)
		{
			if (!Misses.Contains(khz))
			{
				Misses.Add(khz);
			}
		}
	}

	private static readonly RegexOptions O = RegexOptions.CultureInvariant;

	private const string N = "\\d+(?:[.,/]\\d+)?";

	private static readonly Regex ReStock = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHI(), O);

	private static readonly Regex ReProbe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHi(), O);

	private static readonly Regex ReShallow = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHJ(), O);

	private static readonly Regex ReGate = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHj(), O);

	private static readonly Regex ReGateOpen = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHK(), O);

	private static readonly Regex ReGateFail = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHk(), O);

	private static readonly Regex ReGateBurstFail = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHL(), O);

	private static readonly Regex ReApplied = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHl(), O);

	private static readonly Regex ReCurve = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHM(), O);

	private static readonly Regex ReCeiling = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHm(), O);

	private static readonly Regex ReMargin = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHN(), O);

	private static readonly Regex ReMarginWhy = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHn(), O);

	private static readonly Regex ReWhyHang = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adE(), O);

	private static readonly Regex ReWhyArtifact = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ade(), O);

	private static readonly Regex ReWhyFatal = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adF(), O);

	private static readonly Regex RePerfGate = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHO(), O);

	private static readonly Regex ReGainFloor = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHo(), O);

	private static readonly Regex ReCeilLowered = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHP(), O);

	private static readonly Regex ReFatalRec = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHp(), O);

	private static readonly Regex ReAnchorRec = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHQ(), O);

	private static readonly Regex ReScanCeilLine = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHq(), O);

	private static readonly Regex ReUnstable = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHR(), O);

	private static readonly Regex ReKneeTransient = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHr(), O);

	private static readonly Regex ReKnee = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHS(), O);

	private static readonly Regex ReFlat = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHs(), O);

	private static readonly Regex ReBrake = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHT(), O);

	private static readonly Regex ReWarmBase = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHt(), O);

	private static readonly Regex ReScanStep = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHU(), O);

	private static readonly Regex ReFanRaised = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHu(), O);

	private static readonly Regex ReFanCeiling = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHV(), O);

	private static readonly Regex ReWarmStable = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHv(), O);

	private static readonly Regex ReCeilInputs = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHW(), O);

	private static readonly Regex ReWarmPrev = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHw(), O);

	private static readonly Regex ReGolden = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHX(), O);

	private static readonly Regex ReCapProbe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHx(), O);

	private static readonly Regex ReCapChosen = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHY(), O);

	private static readonly Regex ReGatePulses = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHy(), O);

	private static readonly Regex ReMaxCoolVs = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHZ(), O);

	private static readonly Regex ReMaxCoolEffect = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHz(), O);

	private static readonly Regex ReMaxCoolOk = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhA(), O);

	private static readonly Regex ReMaxCoolNo = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dha(), O);

	private static readonly Regex ReLockedRefMv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhB(), O);

	private static readonly Regex ReFreeRefMv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhb(), O);

	private static readonly Regex ReAppliedMv = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhC(), O);

	private static readonly Regex ReRecipeInEffect = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhc(), RegexOptions.Compiled);

	private static readonly Regex ReNoiseSd = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhD(), O);

	private static readonly Regex ReNoiseFull = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhd(), O);

	private static readonly Regex ReGpu = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLh(), O);

	private static readonly Regex ReApp = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLI(), O);

	private static readonly Regex ReScanCeil = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHq(), O);

	private static readonly Regex ReBoundary = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhE(), O);

	private static readonly Regex ReHung = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhe(), O);

	private static readonly Regex ReUnstableStep = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DhF(), O);

	private static readonly Regex ReDiscarded = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dhf(), O);

	private readonly Dictionary<int, Point> _points = new Dictionary<int, Point>();

	internal string Name { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string Gpu { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal double StockScore { get; private set; }

	internal int StockMv { get; private set; }

	internal int LockMhz { get; private set; }

	internal int MvFloor { get; private set; }

	internal int FatalKhz { get; private set; }

	internal int LastGoodKhz { get; private set; }

	internal int FieldShippedKhz { get; private set; } = -1;


	internal string FieldCurve { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal int FieldCeilingKhz { get; private set; } = -1;


	internal string AppVersion { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string RunId { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal bool CurrentRuleGeneration { get; private set; }

	internal bool PerfOffsetDiscarded { get; private set; }

	internal int MaxScanKhz { get; private set; }

	internal int RunBoundaryKhz { get; private set; }

	internal double GateFloor { get; private set; }

	internal int GateAtKhz { get; private set; } = -1;


	internal bool GatePassed { get; private set; }

	internal (int Index, bool Died)? GateBurstFailed { get; private set; }

	internal Point? GateSoak { get; private set; }

	internal float? StockClockMhz { get; private set; }

	internal double PerfGateScore { get; private set; }

	internal float? PerfGateClockMhz { get; private set; }

	internal double GainFloorPct { get; private set; }

	internal bool GateCollapsed { get; private set; }

	internal bool FieldGateFailedTwice { get; private set; }

	internal int MarginBeforeKhz { get; private set; }

	internal int MarginAfterKhz { get; private set; }

	internal int MarginFailedKhz { get; private set; }

	internal bool MarginWasHang { get; private set; }

	internal int MarginFatalKhz { get; private set; }

	internal double WarmBaseline { get; private set; }

	internal int ScanCeilingKhz { get; private set; }

	internal string ScanStopKind { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal double UnstableScore { get; private set; } = -1.0;


	internal string UnstableHash { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal bool UnstableStalled { get; private set; }

	internal int FlatSteps { get; private set; }

	internal List<(int Khz, double Score)> ScanSteps { get; } = new List<(int, double)>();


	internal List<(int Khz, double Score)> ScanConfirms { get; } = new List<(int, double)>();


	internal List<(float EdgeC, float HotC, int Pct, bool Raised)> WarmFan { get; } = new List<(float, float, int, bool)>();


	internal string MaxCoolBasis { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal (double Saves, double Floor)? MaxCoolPower { get; private set; }

	internal (double Saves, double Floor)? MaxCoolTemp { get; private set; }

	internal bool MaxCoolMeasuredBlind { get; private set; }

	internal (double Before, double Measured, int Lock)? MaxCoolClock { get; private set; }

	internal bool? MaxCoolAccepted { get; private set; }

	internal List<(double CapPct, double ScorePct, double IsoPct)> CapRungs { get; } = new List<(double, double, double)>();


	internal double? CapChosenPct { get; private set; }

	internal int WarmSeconds { get; private set; }

	internal (int Final, int Driver, int Hard, int Recipe, int Fatal)? CeilingInputs { get; private set; }

	internal (float Now, float Prev)? WarmPlateau { get; private set; }

	internal string? Golden { get; private set; }

	internal List<double> NoiseSdPct { get; } = new List<double>();


	internal List<GpuTuneService.NoiseFloor> NoiseFloors { get; } = new List<GpuTuneService.NoiseFloor>();


	internal GpuTuneService.NoiseFloor? UvNoise
	{
		get
		{
			if (NoiseFloors.Count <= 0)
			{
				if (NoiseSdPct.Count <= 0)
				{
					return null;
				}
				return new GpuTuneService.NoiseFloor(NoiseSdPct[0], 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, Measured: true, Pinned: false, 1);
			}
			List<GpuTuneService.NoiseFloor> noiseFloors = NoiseFloors;
			return noiseFloors[noiseFloors.Count - 1];
		}
	}

	internal int BurstPulses { get; private set; }

	internal string? RecipeInEffect { get; private set; }

	internal bool? RecipeFromServer { get; private set; }

	internal bool? RecipeTuneOn { get; private set; }

	internal string? RecipeEngine { get; private set; }

	internal List<(int Khz, double First, double Confirm)> KneeTransients { get; } = new List<(int, double, double)>();


	internal float FreeRefMv { get; private set; }

	internal float LockedRefMv { get; private set; }

	internal float AppliedMv { get; private set; }

	internal List<(int Before, int After, int Fatal)> CeilingLowered { get; } = new List<(int, int, int)>();


	internal List<(int Step, string How, int Stored)> FatalRecords { get; } = new List<(int, string, int)>();


	internal List<(int Khz, string How)> AnchorRecords { get; } = new List<(int, string)>();


	internal IReadOnlyDictionary<int, Point> Points => _points;

	internal bool IsReplayable(out string why)
	{
		if (StockScore <= 0.0 || StockMv <= 0)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkr();
			return false;
		}
		if (FieldShippedKhz < 0)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkq();
			return false;
		}
		if (_points.Count == 0)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkR();
			return false;
		}
		if (LastGoodKhz <= 0 && !PerfOffsetDiscarded)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHC();
			return false;
		}
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		return true;
	}

	internal bool FieldKhzMatches(int khz)
	{
		return FieldShippedKhz == khz;
	}

	private static double D(string s)
	{
		return double.Parse(s.Replace('/', '.').Replace(',', '.'), CultureInfo.InvariantCulture);
	}

	private static int I(string s)
	{
		return (int)Math.Round(D(s));
	}

	internal static List<UvTape> ParseAll(string name, IEnumerable<string> lines)
	{
		List<UvTape> outp = new List<UvTape>();
		List<string> cur = new List<string>();
		int i = 0;
		foreach (string line in lines)
		{
			if (ReApp.IsMatch(line))
			{
				Flush();
				i++;
			}
			cur.Add(line);
		}
		Flush();
		return outp;
		void Flush()
		{
			if (cur.Count != 0)
			{
				List<UvTape> list = outp;
				string name2;
				if (outp.Count != 0 || i > 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
					defaultInterpolatedStringHandler.AppendFormatted(i);
					name2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					name2 = name;
				}
				list.Add(Parse(name2, cur));
				cur = new List<string>();
			}
		}
	}

	internal static UvTape Parse(string name, IEnumerable<string> lines)
	{
		UvTape uvTape = new UvTape
		{
			Name = name
		};
		foreach (string line in lines)
		{
			if (!line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHc(), StringComparison.Ordinal) && !line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHD(), StringComparison.Ordinal))
			{
				continue;
			}
			Match match;
			if ((match = ReGpu.Match(line)).Success && uvTape.Gpu.Length == 0)
			{
				uvTape.Gpu = match.Groups[1].Value.Trim();
			}
			if ((match = ReMaxCoolVs.Match(line)).Success)
			{
				uvTape.MaxCoolBasis = match.Groups[1].Value;
				if (match.Groups[4].Success && match.Groups[5].Success)
				{
					uvTape.MaxCoolPower = (D(match.Groups[4].Value), D(match.Groups[5].Value));
				}
				if (match.Groups[8].Success && match.Groups[9].Success)
				{
					uvTape.MaxCoolTemp = (D(match.Groups[8].Value), D(match.Groups[9].Value));
				}
				uvTape.MaxCoolMeasuredBlind = !match.Groups[3].Success && !match.Groups[7].Success;
			}
			if ((match = ReMaxCoolEffect.Match(line)).Success)
			{
				uvTape.MaxCoolClock = (D(match.Groups[1].Value), D(match.Groups[2].Value), I(match.Groups[3].Value));
			}
			if (ReMaxCoolOk.IsMatch(line))
			{
				uvTape.MaxCoolAccepted = true;
			}
			else if (ReMaxCoolNo.IsMatch(line))
			{
				uvTape.MaxCoolAccepted = false;
			}
			if ((match = ReStock.Match(line)).Success)
			{
				uvTape.StockScore = D(match.Groups[1].Value);
				uvTape.LockMhz = I(match.Groups[4].Value);
				uvTape.StockMv = I(match.Groups[5].Value);
				uvTape.StockClockMhz = (float)D(match.Groups[4].Value);
			}
			if ((match = ReGainFloor.Match(line)).Success)
			{
				uvTape.GainFloorPct = D(match.Groups[1].Value);
			}
			if ((match = ReWarmBase.Match(line)).Success)
			{
				uvTape.WarmBaseline = D(match.Groups[1].Value);
			}
			if ((match = ReWarmStable.Match(line)).Success)
			{
				uvTape.WarmSeconds = I(match.Groups[3].Value);
			}
			if ((match = ReCeilInputs.Match(line)).Success)
			{
				uvTape.CeilingInputs = (I(match.Groups[1].Value) * 1000, match.Groups[2].Success ? (I(match.Groups[2].Value) * 1000) : (-1), I(match.Groups[3].Value) * 1000, I(match.Groups[4].Value) * 1000, match.Groups[5].Success ? (I(match.Groups[5].Value) * 1000) : 0);
			}
			if ((match = ReWarmPrev.Match(line)).Success)
			{
				uvTape.WarmPlateau = ((float)D(match.Groups[1].Value), (float)D(match.Groups[2].Value));
			}
			if ((match = ReRecipeInEffect.Match(line)).Success)
			{
				uvTape.RecipeInEffect = match.Groups[1].Value;
				uvTape.RecipeFromServer = match.Groups[2].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQA();
				uvTape.RecipeTuneOn = match.Groups[3].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv();
				uvTape.RecipeEngine = match.Groups[6].Value;
			}
			if ((match = ReCapProbe.Match(line)).Success)
			{
				uvTape.CapRungs.Add((D(match.Groups[2].Value), D(match.Groups[3].Value), D(match.Groups[4].Value)));
			}
			if ((match = ReCapChosen.Match(line)).Success)
			{
				uvTape.CapChosenPct = D(match.Groups[1].Value);
			}
			if ((match = ReGatePulses.Match(line)).Success)
			{
				uvTape.BurstPulses += I(match.Groups[1].Value);
			}
			if ((match = ReNoiseSd.Match(line)).Success)
			{
				uvTape.NoiseSdPct.Add(D(match.Groups[1].Value));
			}
			if ((match = ReNoiseFull.Match(line)).Success)
			{
				uvTape.NoiseFloors.Add(new GpuTuneService.NoiseFloor(D(match.Groups[3].Value), D(match.Groups[4].Value), D(match.Groups[5].Value), D(match.Groups[6].Value), D(match.Groups[7].Value), D(match.Groups[8].Value), D(match.Groups[9].Value), Measured: true, match.Groups[2].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHd(), I(match.Groups[1].Value)));
			}
			if ((match = ReFreeRefMv.Match(line)).Success)
			{
				uvTape.FreeRefMv = (float)D(match.Groups[1].Value);
			}
			if ((match = ReLockedRefMv.Match(line)).Success)
			{
				uvTape.LockedRefMv = (float)D(match.Groups[1].Value);
			}
			if ((match = ReAppliedMv.Match(line)).Success)
			{
				uvTape.AppliedMv = (float)D(match.Groups[1].Value);
			}
			if ((match = ReGolden.Match(line)).Success)
			{
				uvTape.Golden = ((match.Groups[1].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : match.Groups[1].Value);
			}
			if ((match = ReFanRaised.Match(line)).Success)
			{
				uvTape.WarmFan.Add(((float)D(match.Groups[1].Value), (float)D(match.Groups[2].Value), I(match.Groups[3].Value), true));
			}
			if ((match = ReFanCeiling.Match(line)).Success)
			{
				uvTape.WarmFan.Add(((float)D(match.Groups[1].Value), (float)D(match.Groups[2].Value), I(match.Groups[3].Value), false));
			}
			if ((match = ReScanStep.Match(line)).Success)
			{
				(int, double) item = (I(match.Groups[2].Value) * 1000, D(match.Groups[3].Value));
				if (match.Groups[1].Success)
				{
					uvTape.ScanConfirms.Add(item);
				}
				else
				{
					uvTape.ScanSteps.Add(item);
				}
			}
			if ((match = ReScanCeilLine.Match(line)).Success)
			{
				uvTape.ScanCeilingKhz = I(match.Groups[1].Value) * 1000;
			}
			if ((match = ReUnstable.Match(line)).Success)
			{
				uvTape.ScanStopKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czg();
				string value = match.Groups[2].Value;
				uvTape.UnstableStalled = value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHE(), StringComparison.Ordinal);
				uvTape.UnstableHash = (match.Groups[3].Success ? match.Groups[3].Value : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				uvTape.UnstableScore = (match.Groups[4].Success ? D(match.Groups[4].Value) : (-1.0));
			}
			if ((match = ReKneeTransient.Match(line)).Success)
			{
				uvTape.KneeTransients.Add((I(match.Groups[1].Value) * 1000, D(match.Groups[2].Value), D(match.Groups[3].Value)));
			}
			if (ReKnee.IsMatch(line))
			{
				uvTape.ScanStopKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHe();
			}
			if ((match = ReFlat.Match(line)).Success)
			{
				uvTape.ScanStopKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bID();
				uvTape.FlatSteps = I(match.Groups[1].Value);
			}
			if (ReBrake.IsMatch(line))
			{
				uvTape.ScanStopKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHF();
			}
			if ((match = ReCeilLowered.Match(line)).Success)
			{
				uvTape.CeilingLowered.Add((I(match.Groups[1].Value) * 1000, I(match.Groups[2].Value) * 1000, I(match.Groups[3].Value) * 1000));
			}
			if ((match = ReFatalRec.Match(line)).Success)
			{
				uvTape.FatalRecords.Add((I(match.Groups[1].Value) * 1000, match.Groups[2].Value.Trim(), I(match.Groups[3].Value) * 1000));
			}
			if ((match = ReAnchorRec.Match(line)).Success)
			{
				uvTape.AnchorRecords.Add((I(match.Groups[1].Value) * 1000, match.Groups[2].Value.Trim()));
			}
			if ((match = ReGateBurstFail.Match(line)).Success)
			{
				uvTape.GateAtKhz = I(match.Groups[1].Value) * 1000;
				uvTape.GatePassed = false;
				uvTape.GateBurstFailed = (I(match.Groups[2].Value), match.Groups[4].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHf());
			}
			if ((match = ReGateFail.Match(line)).Success)
			{
				uvTape.GateAtKhz = I(match.Groups[1].Value) * 1000;
				uvTape.GatePassed = false;
				if (match.Groups[2].Success)
				{
					uvTape.LockMhz = I(match.Groups[2].Value);
				}
				if (D(match.Groups[3].Value) < D(match.Groups[4].Value) * 0.5)
				{
					uvTape.GateCollapsed = true;
				}
				if (line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHG(), StringComparison.Ordinal))
				{
					uvTape.FieldGateFailedTwice = true;
				}
				int key = I(match.Groups[1].Value) * 1000;
				if (!uvTape._points.TryGetValue(key, out var value2) || value2.Source != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHg())
				{
					uvTape._points[key] = new Point(D(match.Groups[3].Value), uvTape.StockMv, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHg());
				}
			}
			if ((match = RePerfGate.Match(line)).Success)
			{
				uvTape.PerfGateScore = D(match.Groups[2].Value);
				uvTape.PerfGateClockMhz = (float)D(match.Groups[5].Value);
			}
			if ((match = ReApp.Match(line)).Success)
			{
				uvTape.RunId = match.Groups[1].Value;
				uvTape.AppVersion = match.Groups[2].Value;
			}
			if ((match = ReScanCeil.Match(line)).Success)
			{
				uvTape.MaxScanKhz = I(match.Groups[1].Value) * 1000;
			}
			if ((match = ReBoundary.Match(line)).Success && match.Groups[1].Success)
			{
				uvTape.RunBoundaryKhz = I(match.Groups[1].Value) * 1000;
			}
			if ((match = ReHung.Match(line)).Success && uvTape.FatalKhz == 0)
			{
				uvTape.FatalKhz = I(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value) * 1000;
			}
			if ((match = ReUnstableStep.Match(line)).Success && uvTape.RunBoundaryKhz == 0)
			{
				uvTape.RunBoundaryKhz = I(match.Groups[1].Value) * 1000;
			}
			if (ReDiscarded.IsMatch(line))
			{
				uvTape.PerfOffsetDiscarded = true;
				uvTape.LastGoodKhz = 0;
			}
			if ((match = ReMargin.Match(line)).Success && !uvTape.PerfOffsetDiscarded)
			{
				uvTape.LastGoodKhz = I(match.Groups[2].Value) * 1000;
			}
			if ((match = ReMarginWhy.Match(line)).Success)
			{
				uvTape.MarginBeforeKhz = I(match.Groups[1].Value) * 1000;
				uvTape.MarginAfterKhz = I(match.Groups[2].Value) * 1000;
				string value3 = match.Groups[4].Value;
				uvTape.MarginFailedKhz = 0;
				uvTape.MarginWasHang = false;
				uvTape.MarginFatalKhz = 0;
				Match match2 = ReWhyHang.Match(value3);
				if (match2 != null && match2.Success)
				{
					uvTape.MarginFailedKhz = I(match2.Groups[1].Value) * 1000;
					uvTape.MarginWasHang = true;
				}
				else
				{
					Match match3 = ReWhyArtifact.Match(value3);
					if (match3 != null && match3.Success)
					{
						uvTape.MarginFailedKhz = I(match3.Groups[1].Value) * 1000;
					}
					else
					{
						Match match4 = ReWhyFatal.Match(value3);
						if (match4 != null && match4.Success)
						{
							uvTape.MarginFatalKhz = I(match4.Groups[1].Value) * 1000;
						}
					}
				}
			}
			if ((match = ReCeiling.Match(line)).Success)
			{
				uvTape.FieldCeilingKhz = I(match.Groups[1].Value) * 1000;
				string text = ((match.Groups[2].Success && match.Groups[2].Value.Length > 0) ? match.Groups[2].Value : match.Groups[3].Value);
				uvTape.FatalKhz = ((!string.IsNullOrEmpty(text) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())) ? (I(text) * 1000) : 0);
			}
			if ((match = ReProbe.Match(line)).Success)
			{
				uvTape._points[I(match.Groups[1].Value) * 1000] = new Point(D(match.Groups[2].Value), I(match.Groups[7].Value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHH(), match.Groups[5].Success ? new float?((float)D(match.Groups[5].Value)) : null);
			}
			if ((match = ReShallow.Match(line)).Success)
			{
				uvTape._points[I(match.Groups[1].Value) * 1000] = new Point(null, I(match.Groups[2].Value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHh());
			}
			if ((match = ReGateOpen.Match(line)).Success)
			{
				uvTape.GateFloor = D(match.Groups[3].Value);
			}
			if ((match = ReGate.Match(line)).Success)
			{
				uvTape.GateAtKhz = I(match.Groups[2].Value) * 1000;
				uvTape.GatePassed = match.Groups[1].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkt();
				uvTape.LockMhz = I(match.Groups[3].Value);
				uvTape.GateSoak = new Point(D(match.Groups[4].Value), I(match.Groups[8].Value), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHg());
				uvTape._points[uvTape.GateAtKhz] = uvTape.GateSoak.Value;
			}
			if ((match = ReApplied.Match(line)).Success)
			{
				uvTape.FieldShippedKhz = I(match.Groups[1].Value) * 1000;
				uvTape.LockMhz = I(match.Groups[2].Value);
			}
			if ((match = ReCurve.Match(line)).Success)
			{
				uvTape.FieldCurve = match.Groups[2].Value.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PZ());
				uvTape.MvFloor = I(match.Groups[3].Value);
				uvTape.CurrentRuleGeneration = true;
			}
		}
		return uvTape;
	}

	internal TuneEngine.Setup ToSetup()
	{
		int lastGoodKhz = LastGoodKhz;
		int fatalKhz = FatalKhz;
		int lockMhz = LockMhz;
		int mvFloor = MvFloor;
		double stockScore = StockScore;
		double unstableRatio = UvNoise?.UnstableRatio ?? 0.97;
		int maxScanKhz = MaxScanKhz;
		int runBoundaryKhz = RunBoundaryKhz;
		string golden = Golden ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		double num;
		if (NoiseFloors.Count <= 0)
		{
			num = 0.0;
		}
		else
		{
			List<GpuTuneService.NoiseFloor> noiseFloors = NoiseFloors;
			num = noiseFloors[noiseFloors.Count - 1].ScoreGainFactor;
		}
		double scoreGainFactor = num;
		double num2;
		if (NoiseFloors.Count <= 0)
		{
			num2 = 0.0;
		}
		else
		{
			List<GpuTuneService.NoiseFloor> noiseFloors2 = NoiseFloors;
			num2 = noiseFloors2[noiseFloors2.Count - 1].PowerFloor;
		}
		double powerFloor = num2;
		return new TuneEngine.Setup(lastGoodKhz, fatalKhz, lockMhz, mvFloor, stockScore, unstableRatio, maxScanKhz, runBoundaryKhz, 0, null, 3, 0, golden, scoreGainFactor, powerFloor);
	}
}
