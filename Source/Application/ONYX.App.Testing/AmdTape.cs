using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal sealed class AmdTape
{
	internal readonly record struct Step(int Mv, double Score, double PctOfStock, float TempC, float PowerW, float ClockMhz, float MeasuredMv)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyU());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyu());
			builder.Append(Mv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyV());
			builder.Append(Score.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyv());
			builder.Append(PctOfStock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyW());
			builder.Append(TempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
			builder.Append(PowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyw());
			builder.Append(ClockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyX());
			builder.Append(MeasuredMv.ToString());
			return true;
		}
	}

	internal readonly record struct Gate(string Label, double Floor, bool Passed, double SoakScore, float? EdgeC, float? Watt, float? Mhz, float? Mv)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSA());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyx());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyY());
			builder.Append(Floor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyy());
			builder.Append(Passed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyZ());
			builder.Append(SoakScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
			builder.Append(EdgeC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
			builder.Append(Watt.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
			builder.Append(Mhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
			builder.Append(Mv.ToString());
			return true;
		}
	}

	internal readonly record struct CoolObs(float? StockW, float? EffW, double PowerFloor, float? StockC, float? EffC, double TempFloor, float? StockHotC, float? EffHotC, float? StockMv, float? EffMv, double PerfPct, int AppliedFmaxMhz, int AppliedPowerPct, bool FromSoak)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyz());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZA());
			builder.Append(StockW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZa());
			builder.Append(EffW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZb());
			builder.Append(StockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZC());
			builder.Append(EffC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZD());
			builder.Append(StockHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZd());
			builder.Append(EffHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZE());
			builder.Append(StockMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZe());
			builder.Append(EffMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZF());
			builder.Append(PerfPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZf());
			builder.Append(AppliedFmaxMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZG());
			builder.Append(AppliedPowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZg());
			builder.Append(FromSoak.ToString());
			return true;
		}
	}

	internal readonly record struct MaxCoolObs(float? BaseW, float? EffW, double PowerFloor, float? BaseC, float? EffC, double TempFloor, float? VsStockW, string Basis, int AppliedFmaxMhz, bool VoltageCooling, float? StockW)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZH());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZh());
			builder.Append(BaseW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZa());
			builder.Append(EffW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZB());
			builder.Append(PowerFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZI());
			builder.Append(BaseC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZC());
			builder.Append(EffC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZc());
			builder.Append(TempFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZi());
			builder.Append(VsStockW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZJ());
			builder.Append((object?)Basis);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZf());
			builder.Append(AppliedFmaxMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZj());
			builder.Append(VoltageCooling.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZK());
			builder.Append(StockW.ToString());
			return true;
		}
	}

	private const string N = "-?\\d+(?:[.,/]\\d+)?";

	private static readonly RegexOptions O = RegexOptions.CultureInvariant;

	private static readonly Regex ReStock = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkv(), O);

	private static readonly Regex ReStep = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkW(), O);

	private static readonly Regex ReSweep = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkw(), O);

	private static readonly Regex ReMargin = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkX(), O);

	private static readonly Regex ReApplied = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkx(), O);

	private static readonly Regex ReGateOpen = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkY(), O);

	private static readonly Regex ReGateDone = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bky(), O);

	private static readonly Regex ReGateFail = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkZ(), O);

	private static readonly Regex ReMaxCoolTarget = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkz(), O);

	private static readonly Regex ReCombBase = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLA(), O);

	private static readonly Regex ReCombPlan = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLa(), O);

	private static readonly Regex ReCombStep = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLB(), O);

	private static readonly Regex ReMaxCoolTry = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLb(), O);

	private static readonly Regex ReMaxCoolDone = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLC(), O);

	private const string Nn = "(?:[+]?-?\\d+(?:[.,/]\\d+)?|—)";

	private static readonly Regex ReCoolVsStock = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLc(), O);

	private static readonly Regex ReCoolSoak = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLD(), O);

	private static readonly Regex ReMaxCoolVs = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLd(), O);

	private static readonly Regex ReMaxCoolAccepted = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLE(), O);

	private static readonly Regex ReMaxCoolRejected = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLe(), O);

	private static readonly Regex ReMaxCoolRejPerf = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLF(), O);

	private static readonly Regex ReCoolSaved = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLf(), O);

	private static readonly Regex ReCoolNotOffered = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLG(), O);

	private static readonly Regex ReNoise = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLg(), O);

	private static readonly Regex ReNoiseFull = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLH(), O);

	private static readonly Regex ReGpu = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLh(), O);

	private static readonly Regex ReRun = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLI(), O);

	private readonly List<Gate> _gates = new List<Gate>();

	private static readonly Regex ReDone = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLi(), O);

	internal string Name { get; private init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string RunId { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string App { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string Gpu { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal double StockScore { get; private set; }

	internal IReadOnlyList<Gate> Gates => _gates;

	internal float StockTempC { get; private set; }

	internal float StockPowerW { get; private set; }

	internal float StockMv { get; private set; }

	internal float StockClockMhz { get; private set; }

	internal double NoiseScorePct { get; private set; }

	internal double NoisePowerW { get; private set; }

	internal double NoiseTempC { get; private set; }

	internal double NoiseMvSd { get; private set; }

	internal double NoiseMvQuantum { get; private set; }

	internal double NoiseTempQuantum { get; private set; }

	internal double NoisePowerQuantum { get; private set; }

	internal int SweepFloorMv { get; private set; }

	internal int StepMv { get; private set; }

	internal List<Step> Steps { get; } = new List<Step>();


	internal int LastGoodMv { get; private set; }

	internal string StopReason { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal int MarginMv { get; private set; }

	internal int FieldCapMv { get; private set; }

	internal double AppliedScore { get; private set; }

	internal double CombBaseScore { get; private set; }

	internal int CombCeilingMhz { get; private set; }

	internal int CombStepMhz { get; private set; }

	internal List<(int Mhz, double Score, double PctOfBase)> CombSteps { get; } = new List<(int, double, double)>();


	internal int FieldCombMhz { get; private set; }

	internal CoolObs? Cool { get; private set; }

	internal int CoolSavedPowerPct { get; private set; }

	internal bool? CoolFieldAccepted { get; private set; }

	internal string CoolFieldWhy { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal MaxCoolObs? MaxCoolVs { get; private set; }

	internal bool? MaxCoolFieldAccepted { get; private set; }

	internal string MaxCoolFieldWhy { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal double MaxCoolPerfPct { get; private set; }

	internal string? MaxCoolSkipReason
	{
		get
		{
			if (MaxCoolVs.HasValue)
			{
				if (MaxCoolFieldAccepted.HasValue)
				{
					return null;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkp();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkQ();
		}
	}

	internal float MaxCoolLoadClockMhz { get; private set; }

	internal int MaxCoolFirstDeltaMhz { get; private set; }

	internal int MaxCoolDriverFloorMhz { get; private set; }

	internal List<(int Attempt, int Delta, float ResultMhz)> MaxCoolTries { get; } = new List<(int, int, float)>();


	internal int MaxCoolFmaxMhz { get; private set; }

	internal float MaxCoolPowerW { get; private set; }

	internal float MaxCoolTempC { get; private set; }

	internal double MaxCoolWinsW { get; private set; }

	internal string? SkipReason
	{
		get
		{
			if (!(StockScore <= 0.0))
			{
				if (Steps.Count != 0)
				{
					if (FieldCapMv != 0)
					{
						return null;
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkq();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkR();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkr();
		}
	}

	internal string? CoolSkipReason
	{
		get
		{
			if (Cool.HasValue)
			{
				if (CoolFieldAccepted.HasValue)
				{
					return null;
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkS();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bks();
		}
	}

	private static double D(string s)
	{
		return double.Parse(s.Replace('/', '.').Replace(',', '.'), CultureInfo.InvariantCulture);
	}

	private static float? Fo(string s)
	{
		if (s.Length != 0 && !(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()))
		{
			return (float)D(s);
		}
		return null;
	}

	internal static List<AmdTape> ParseAll(string name, IEnumerable<string> lines)
	{
		List<AmdTape> outp = new List<AmdTape>();
		List<string> cur = new List<string>();
		int i = 0;
		foreach (string line in lines)
		{
			if (line.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkT(), StringComparison.Ordinal))
			{
				Flush();
			}
			cur.Add(line);
		}
		Flush();
		return outp;
		void Flush()
		{
			if (cur.Count != 0)
			{
				List<AmdTape> list = outp;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH());
				defaultInterpolatedStringHandler.AppendFormatted(++i);
				list.Add(Parse(defaultInterpolatedStringHandler.ToStringAndClear(), cur));
				cur = new List<string>();
			}
		}
	}

	internal static AmdTape Parse(string name, IEnumerable<string> lines)
	{
		AmdTape amdTape = new AmdTape
		{
			Name = name
		};
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		double num = 0.0;
		foreach (string line in lines)
		{
			if (amdTape.RunId.Length == 0)
			{
				Match match = ReRun.Match(line);
				if (match != null && match.Success)
				{
					amdTape.RunId = match.Groups[1].Value;
					amdTape.App = match.Groups[2].Value;
				}
			}
			if (amdTape.Gpu.Length == 0)
			{
				Match match2 = ReGpu.Match(line);
				if (match2 != null && match2.Success)
				{
					amdTape.Gpu = match2.Groups[1].Value;
				}
			}
			Match match3 = ReStock.Match(line);
			if (match3 != null && match3.Success)
			{
				if (amdTape.StockScore <= 0.0)
				{
					amdTape.StockScore = D(match3.Groups[1].Value);
					amdTape.StockTempC = (float)D(match3.Groups[2].Value);
					amdTape.StockPowerW = (float)D(match3.Groups[3].Value);
					amdTape.StockClockMhz = (float)D(match3.Groups[4].Value);
					amdTape.StockMv = (float)D(match3.Groups[5].Value);
				}
				continue;
			}
			Match match4 = ReSweep.Match(line);
			if (match4 != null && match4.Success)
			{
				amdTape.SweepFloorMv = int.Parse(match4.Groups[1].Value, CultureInfo.InvariantCulture);
				amdTape.StepMv = int.Parse(match4.Groups[2].Value, CultureInfo.InvariantCulture);
				Match match5 = ReNoise.Match(line);
				if (match5 != null && match5.Success)
				{
					amdTape.NoiseScorePct = D(match5.Groups[1].Value);
				}
				Match match6 = ReNoiseFull.Match(line);
				if (match6 != null && match6.Success)
				{
					amdTape.NoisePowerW = D(match6.Groups[2].Value);
					amdTape.NoiseTempC = D(match6.Groups[3].Value);
					amdTape.NoiseMvSd = D(match6.Groups[4].Value);
					amdTape.NoiseMvQuantum = D(match6.Groups[5].Value);
					amdTape.NoiseTempQuantum = D(match6.Groups[6].Value);
					amdTape.NoisePowerQuantum = D(match6.Groups[7].Value);
				}
				continue;
			}
			Match match7 = ReStep.Match(line);
			if (match7 != null && match7.Success)
			{
				amdTape.Steps.Add(new Step(int.Parse(match7.Groups[1].Value, CultureInfo.InvariantCulture), D(match7.Groups[2].Value), D(match7.Groups[3].Value), (float)D(match7.Groups[4].Value), (float)D(match7.Groups[5].Value), (float)D(match7.Groups[6].Value), (float)D(match7.Groups[7].Value)));
				continue;
			}
			Match match8 = ReMargin.Match(line);
			if (match8 != null && match8.Success)
			{
				amdTape.LastGoodMv = int.Parse(match8.Groups[1].Value, CultureInfo.InvariantCulture);
				amdTape.StopReason = match8.Groups[2].Value;
				amdTape.MarginMv = int.Parse(match8.Groups[3].Value, CultureInfo.InvariantCulture);
				amdTape.FieldCapMv = int.Parse(match8.Groups[4].Value, CultureInfo.InvariantCulture);
				continue;
			}
			Match match9 = ReGateOpen.Match(line);
			if (match9 != null && match9.Success)
			{
				text = match9.Groups[1].Value.Trim();
				num = D(match9.Groups[5].Value);
				continue;
			}
			Match match10 = ReGateDone.Match(line);
			if (match10 != null && match10.Success)
			{
				string text2 = match10.Groups[2].Value.Trim();
				amdTape._gates.Add(new Gate(text2, (text2 == text) ? num : 0.0, match10.Groups[1].Value == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkt(), D(match10.Groups[3].Value), (float)D(match10.Groups[4].Value), match10.Groups[5].Success ? new float?((float)D(match10.Groups[5].Value)) : null, (float)D(match10.Groups[6].Value), (float)D(match10.Groups[7].Value)));
				continue;
			}
			Match match11 = ReGateFail.Match(line);
			if (match11 != null && match11.Success)
			{
				string label = match11.Groups[1].Value.Trim();
				amdTape._gates.Add(new Gate(label, D(match11.Groups[3].Value), Passed: false, D(match11.Groups[2].Value), null, null, null, null));
				continue;
			}
			Match match12 = ReApplied.Match(line);
			if (match12 != null && match12.Success)
			{
				amdTape.FieldCapMv = int.Parse(match12.Groups[1].Value, CultureInfo.InvariantCulture);
				amdTape.AppliedScore = D(match12.Groups[2].Value);
				continue;
			}
			Match match13 = ReDone.Match(line);
			if (match13 != null && match13.Success)
			{
				amdTape.FieldCombMhz = int.Parse(match13.Groups[2].Value, CultureInfo.InvariantCulture);
				continue;
			}
			Match match14 = ReCoolVsStock.Match(line);
			if (match14 != null && match14.Success)
			{
				amdTape.Cool = new CoolObs(Fo(match14.Groups[1].Value), Fo(match14.Groups[2].Value), D(match14.Groups[4].Value), Fo(match14.Groups[5].Value), Fo(match14.Groups[6].Value), D(match14.Groups[8].Value), Fo(match14.Groups[9].Value), Fo(match14.Groups[10].Value), Fo(match14.Groups[12].Value), Fo(match14.Groups[13].Value), D(match14.Groups[14].Value), match14.Groups[16].Success ? int.Parse(match14.Groups[16].Value, CultureInfo.InvariantCulture) : 0, match14.Groups[15].Success ? int.Parse(match14.Groups[15].Value, CultureInfo.InvariantCulture) : 0, FromSoak: false);
				continue;
			}
			Match match15 = ReCoolSoak.Match(line);
			if (match15 != null && match15.Success)
			{
				CoolObs? cool = amdTape.Cool;
				if (cool.HasValue)
				{
					CoolObs valueOrDefault = cool.GetValueOrDefault();
					amdTape.Cool = valueOrDefault with
					{
						StockW = Fo(match15.Groups[1].Value),
						EffW = Fo(match15.Groups[2].Value),
						StockC = Fo(match15.Groups[4].Value),
						EffC = Fo(match15.Groups[5].Value),
						StockHotC = (match15.Groups[7].Success ? Fo(match15.Groups[7].Value) : valueOrDefault.StockHotC),
						EffHotC = (match15.Groups[8].Success ? Fo(match15.Groups[8].Value) : valueOrDefault.EffHotC),
						StockMv = Fo(match15.Groups[11].Value),
						EffMv = Fo(match15.Groups[12].Value),
						PerfPct = D(match15.Groups[13].Value),
						FromSoak = true
					};
					continue;
				}
			}
			Match match16 = ReCoolSaved.Match(line);
			if (match16 != null && match16.Success)
			{
				amdTape.CoolFieldAccepted = true;
				amdTape.CoolFieldWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkU();
				if (match16.Groups[1].Success)
				{
					amdTape.CoolSavedPowerPct = int.Parse(match16.Groups[1].Value, CultureInfo.InvariantCulture);
				}
				continue;
			}
			Match match17 = ReCoolNotOffered.Match(line);
			if (match17 != null && match17.Success)
			{
				amdTape.CoolFieldAccepted = false;
				amdTape.CoolFieldWhy = match17.Groups[1].Value.Trim();
				continue;
			}
			Match match18 = ReMaxCoolVs.Match(line);
			float? baseW;
			float? effW;
			double powerFloor;
			float? baseC;
			float? effC;
			double tempFloor;
			float? vsStockW;
			string value;
			int appliedFmaxMhz;
			bool success;
			float? stockW;
			if (match18 != null && match18.Success)
			{
				baseW = Fo(match18.Groups[2].Value);
				effW = Fo(match18.Groups[3].Value);
				powerFloor = D(match18.Groups[5].Value);
				baseC = Fo(match18.Groups[6].Value);
				effC = Fo(match18.Groups[7].Value);
				tempFloor = D(match18.Groups[9].Value);
				vsStockW = (match18.Groups[10].Success ? Fo(match18.Groups[10].Value) : null);
				value = match18.Groups[1].Value;
				appliedFmaxMhz = int.Parse(match18.Groups[11].Value, CultureInfo.InvariantCulture);
				success = match18.Groups[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bku()].Success;
				if (match18.Groups[10].Success)
				{
					float? num2 = Fo(match18.Groups[10].Value);
					if (num2.HasValue)
					{
						float valueOrDefault2 = num2.GetValueOrDefault();
						num2 = Fo(match18.Groups[3].Value);
						if (num2.HasValue)
						{
							float valueOrDefault3 = num2.GetValueOrDefault();
							stockW = valueOrDefault3 + valueOrDefault2;
							goto IL_10de;
						}
					}
				}
				stockW = null;
				goto IL_10de;
			}
			Match match19 = ReMaxCoolAccepted.Match(line);
			if (match19 != null && match19.Success)
			{
				amdTape.MaxCoolFieldAccepted = true;
				amdTape.MaxCoolFieldWhy = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkV();
				amdTape.MaxCoolPerfPct = D(match19.Groups[3].Value);
			}
			Match match20 = ReMaxCoolRejected.Match(line);
			if (match20 != null && match20.Success)
			{
				amdTape.MaxCoolFieldAccepted = false;
				amdTape.MaxCoolFieldWhy = match20.Groups[1].Value.Trim();
				Match match21 = ReMaxCoolRejPerf.Match(line);
				if (match21 != null && match21.Success)
				{
					amdTape.MaxCoolPerfPct = D(match21.Groups[1].Success ? match21.Groups[1].Value : match21.Groups[2].Value);
				}
				continue;
			}
			Match match22 = ReMaxCoolTry.Match(line);
			if (match22 != null && match22.Success)
			{
				amdTape.MaxCoolTries.Add((int.Parse(match22.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(match22.Groups[2].Value, CultureInfo.InvariantCulture), (float)D(match22.Groups[4].Value)));
				continue;
			}
			Match match23 = ReMaxCoolTarget.Match(line);
			if (match23 != null && match23.Success)
			{
				amdTape.MaxCoolLoadClockMhz = (float)D(match23.Groups[1].Value);
				amdTape.MaxCoolFirstDeltaMhz = int.Parse(match23.Groups[3].Value, CultureInfo.InvariantCulture);
				amdTape.MaxCoolDriverFloorMhz = int.Parse(match23.Groups[4].Value, CultureInfo.InvariantCulture);
				continue;
			}
			Match match24 = ReCombBase.Match(line);
			if (match24 != null && match24.Success)
			{
				amdTape.CombBaseScore = D(match24.Groups[2].Value);
				continue;
			}
			Match match25 = ReCombPlan.Match(line);
			if (match25 != null && match25.Success)
			{
				amdTape.CombCeilingMhz = int.Parse(match25.Groups[1].Value, CultureInfo.InvariantCulture);
				amdTape.CombStepMhz = int.Parse(match25.Groups[2].Value, CultureInfo.InvariantCulture);
				continue;
			}
			Match match26 = ReCombStep.Match(line);
			if (match26 != null && match26.Success)
			{
				amdTape.CombSteps.Add((int.Parse(match26.Groups[1].Value, CultureInfo.InvariantCulture), D(match26.Groups[2].Value), D(match26.Groups[3].Value)));
				continue;
			}
			Match match27 = ReMaxCoolDone.Match(line);
			if (match27 != null && match27.Success)
			{
				amdTape.MaxCoolFmaxMhz = int.Parse(match27.Groups[1].Value, CultureInfo.InvariantCulture);
				amdTape.MaxCoolTempC = (float)D(match27.Groups[3].Value);
				amdTape.MaxCoolPowerW = (float)D(match27.Groups[4].Value);
				amdTape.MaxCoolWinsW = D(match27.Groups[6].Value);
			}
			continue;
			IL_10de:
			amdTape.MaxCoolVs = new MaxCoolObs(baseW, effW, powerFloor, baseC, effC, tempFloor, vsStockW, value, appliedFmaxMhz, success, stockW);
		}
		return amdTape;
	}
}
