using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class JournalPort : IGpuPort
{
	private readonly List<(string Brief, LeverSeat Seat, string Why, bool AmdShapeReadBack, double? AmdClockCeilingMhz, double AmdClockToleranceMhz, LeverSet? Actual)> _writes = new List<(string, LeverSeat, string, bool, double?, double, LeverSet?)>();

	private readonly List<BenchObserved> _benches = new List<BenchObserved>();

	private readonly Dictionary<(int Khz, int Lock), List<BenchObserved>> _byOffset = new Dictionary<(int, int), List<BenchObserved>>();

	private readonly Dictionary<(int Khz, int Lock), int> _consumed = new Dictionary<(int, int), int>();

	private int _w;

	private int _b;

	private LeverSet _levers = LeverSet.Stock;

	private LeverSet _memoryRequestedLevers = LeverSet.Stock;

	private readonly Queue<MemReplayEntry> _memBenches = new Queue<MemReplayEntry>();

	private string _memoryPhase = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private readonly Queue<bool> _cooldowns = new Queue<bool>();

	private readonly Queue<(string Label, string Levers, int Seconds, BenchObserved Observation)> _lights = new Queue<(string, string, int, BenchObserved)>();

	internal int RestoreCalls { get; private set; }

	internal LeverSet Final => _levers;

	internal List<string> Divergences { get; } = new List<string>();


	internal int RanOutOfTape { get; private set; }

	internal bool OffsetKeyed
	{
		get
		{
			if (_writes.Count == 0)
			{
				return _byOffset.Count > 0;
			}
			return false;
		}
	}

	internal int ReusedBenches { get; private set; }

	internal List<int> NeverMeasured { get; } = new List<int>();


	internal bool LockRecorded { get; private set; }

	internal IEnumerable<int> MeasuredOffsets => _byOffset.Keys.Select(((int Khz, int Lock) k) => k.Khz);

	internal IEnumerable<int> MeasuredLocks => _byOffset.Keys.Select(((int Khz, int Lock) k) => k.Lock).Distinct();

	internal string RunId { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal int WritesInTape => _writes.Count;

	internal int BenchesInTape => _benches.Count;

	internal int MemIdentityMismatches { get; private set; }

	internal int MemBenchesExhausted { get; private set; }

	internal int CoolDownsAssumed { get; private set; }

	internal int BurstsAssumed { get; private set; }

	internal int LightsAssumed { get; private set; }

	internal BenchObserved? BenchAt(int khz, int lockMhz)
	{
		if (!_byOffset.TryGetValue((khz, lockMhz), out var value) || value.Count <= 0)
		{
			return null;
		}
		return value[0];
	}

	internal static JournalPort FromLines(IEnumerable<string> lines)
	{
		JournalPort journalPort = new JournalPort();
		string precedingLevers = null;
		int? precedingSeatedOffsetKhz = null;
		bool result = false;
		bool result2 = false;
		foreach (string line in lines)
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			JsonElement jsonElement;
			try
			{
				jsonElement = JsonDocument.Parse(line).RootElement.Clone();
			}
			catch
			{
				continue;
			}
			if (!jsonElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value))
			{
				continue;
			}
			string @string = value.GetString();
			if (!(@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj()))
			{
				if (!(@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq()))
				{
					if (!(@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CdG()))
					{
						continue;
					}
					BenchObserved benchObserved = Bench(jsonElement);
					if (Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKY()).StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFf(), StringComparison.Ordinal))
					{
						JsonElement value2;
						JsonElement d = (jsonElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS(), out value2) ? value2 : default(JsonElement));
						Queue<(string Label, string Levers, int Seconds, BenchObserved Observation)> lights = journalPort._lights;
						string text = Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKY());
						int length = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFf().Length;
						lights.Enqueue((text.Substring(length, text.Length - length), Str(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSG()), (int)Num(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKy()).GetValueOrDefault(), benchObserved));
						continue;
					}
					journalPort._benches.Add(benchObserved);
					if (!jsonElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byF(), out var value3) || value3.ValueKind != JsonValueKind.Number)
					{
						continue;
					}
					int @int = value3.GetInt32();
					int num;
					if (jsonElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXX(), out var value4))
					{
						num = ((value4.ValueKind == JsonValueKind.Number) ? 1 : 0);
						if (num != 0)
						{
							journalPort.LockRecorded = true;
						}
					}
					else
					{
						num = 0;
					}
					int item = ((num != 0) ? value4.GetInt32() : 0);
					(int, int) key = (@int, item);
					if (!journalPort._byOffset.TryGetValue(key, out var value5))
					{
						List<BenchObserved> list2 = (journalPort._byOffset[key] = new List<BenchObserved>());
						value5 = list2;
					}
					value5.Add(benchObserved);
					continue;
				}
				string text2 = Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc());
				if (text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doZ(), StringComparison.Ordinal))
				{
					string[] array = Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()).Split(';');
					if (array.Length >= 3 && double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && long.TryParse(array[1], out var result4) && bool.TryParse(array[2], out var result5))
					{
						float result6;
						float? memC = ((array.Length >= 4 && float.TryParse(array[3], NumberStyles.Float, CultureInfo.InvariantCulture, out result6)) ? new float?(result6) : null);
						bool timedOut = array.Length >= 5 && bool.TryParse(array[4], out result) && result;
						bool memThrottled = array.Length >= 6 && bool.TryParse(array[5], out result2) && result2;
						MeasurementFailureKind result7;
						int result8;
						MeasurementFailure failure = ((array.Length >= 7 && Enum.TryParse<MeasurementFailureKind>(array[6], out result7)) ? new MeasurementFailure(result7, (array.Length >= 8 && int.TryParse(array[7], out result8)) ? result8 : 0) : default(MeasurementFailure));
						int result9;
						MemObserved observation = new MemObserved(result3, result4, result5, memC, timedOut, memThrottled, failure, (array.Length >= 9 && int.TryParse(array[8], out result9)) ? new int?(result9) : null);
						journalPort._memBenches.Enqueue(MemReplayEntry.Read(jsonElement, text2, observation, precedingLevers, precedingSeatedOffsetKhz));
					}
				}
				else if (text2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CvM())
				{
					journalPort._cooldowns.Enqueue(Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPc());
				}
				else if (text2.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CYN(), StringComparison.Ordinal))
				{
					string text3 = text2;
					string text4 = text3.Substring(7, text3.Length - 1 - 7);
					string text5 = Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD());
					LeverSeat leverSeat = (text5.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdx(), StringComparison.Ordinal) ? LeverSeat.Seated : (text5.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdY(), StringComparison.Ordinal) ? LeverSeat.Unverified : LeverSeat.Refused));
					precedingLevers = ((leverSeat == LeverSeat.Seated) ? text4 : null);
					LeverSet? leverSet = ReadActualLevers(jsonElement);
					precedingSeatedOffsetKhz = ((leverSeat != LeverSeat.Seated) ? null : leverSet?.MemOffsetKhz);
					journalPort._writes.Add((text4, leverSeat, text5, leverSet.HasValue && Bool(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekc()), Num(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkD()), Num(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekd()).GetValueOrDefault(), leverSet));
				}
			}
			else
			{
				journalPort.RunId = Str(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bOH());
			}
		}
		return journalPort;
	}

	private static BenchObserved Bench(JsonElement d)
	{
		JsonElement value;
		JsonElement jsonElement = ((d.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXS(), out value) && value.ValueKind == JsonValueKind.Object) ? value : default(JsonElement));
		double valueOrDefault = Num(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKZ()).GetValueOrDefault();
		string hash = Str(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKz());
		float? edgeC = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNq());
		float? hotC = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdv());
		float? watt = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt());
		float? mhz = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNP());
		float? mv = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX());
		float? peakMv = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNN()) ?? F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYX());
		float? fanPct = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNs());
		int samples = (int)Num(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIY()).GetValueOrDefault();
		bool timedOut = Bool(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byI());
		bool sampled = Bool(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG());
		float? maxEdgeC = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNr());
		float? maxHotC = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNS());
		float? mvStep = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNn());
		float? edgeStep = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNR());
		float? wStep = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNo());
		float? mvIqr = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNm());
		float? wIqr = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNO());
		float? inLoadMhz = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdW()) ?? (Bool(d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byG()) ? F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNP()) : null);
		MeasurementFailure failure = ReadFailure(d);
		JsonElement value2;
		int? workerExitCode = ((d.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkC(), out value2) && value2.ValueKind == JsonValueKind.Number) ? new int?(value2.GetInt32()) : null);
		LightCoverageEvidence lightCoverage = ReadLightCoverage(jsonElement);
		float? inLoadClockUpperMhz = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNp());
		float? inLoadClockStepMhz = F(jsonElement, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dNQ());
		return new BenchObserved(valueOrDefault, hash, edgeC, hotC, watt, mhz, mv, peakMv, fanPct, samples, timedOut, sampled, maxEdgeC, maxHotC, mvStep, edgeStep, wStep, mvIqr, wIqr, PinBroken: false, null, 0, inLoadMhz, failure, workerExitCode, lightCoverage, inLoadClockUpperMhz, inLoadClockStepMhz);
	}

	private static LeverSet? ReadActualLevers(JsonElement row)
	{
		if (!row.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkE(), out var value) || value.ValueKind != JsonValueKind.Array || value.GetArrayLength() != 6)
		{
			return null;
		}
		int[] array = new int[6];
		int num = 0;
		foreach (JsonElement item in value.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Number || !item.TryGetInt32(out array[num++]))
			{
				return null;
			}
		}
		return new LeverSet(array[0], array[1], array[2], array[3], array[4], array[5]);
	}

	private static LightCoverageEvidence? ReadLightCoverage(JsonElement load)
	{
		if (load.ValueKind != JsonValueKind.Object || !load.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSf(), out var value) || value.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		try
		{
			return value.Deserialize<LightCoverageEvidence>();
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static MeasurementFailure ReadFailure(JsonElement d)
	{
		if (!d.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eka(), out var value) || value.ValueKind != JsonValueKind.Object || !Enum.TryParse<MeasurementFailureKind>(Str(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq()), out var result))
		{
			return default(MeasurementFailure);
		}
		return new MeasurementFailure(result, (int)Num(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EkB()).GetValueOrDefault(), Str(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekb()));
	}

	public AbortReason ShouldAbort()
	{
		return AbortReason.None;
	}

	public void RestoreStock()
	{
		RestoreCalls++;
		_levers = LeverSet.Stock;
		_memoryRequestedLevers = LeverSet.Stock;
	}

	public void RecoverDriver()
	{
	}

	public void PreCool()
	{
	}

	public void Label(string why)
	{
		_memoryPhase = why;
	}

	public MemObserved MemBench(int seconds)
	{
		MeasurementFailure failure;
		if (_memBenches.Count > 0)
		{
			if (_memBenches.Peek().Matches(_memoryRequestedLevers, _levers, seconds, _memoryPhase))
			{
				return _memBenches.Dequeue().Observation;
			}
			MemIdentityMismatches++;
			List<string> divergences = Divergences;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdy());
			defaultInterpolatedStringHandler.AppendFormatted(_memoryRequestedLevers.Brief());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdZ());
			defaultInterpolatedStringHandler.AppendFormatted(_levers.Brief());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(seconds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIg());
			defaultInterpolatedStringHandler.AppendFormatted(_memoryPhase);
			divergences.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			long errors = -1L;
			failure = new MeasurementFailure(MeasurementFailureKind.InvalidOutput, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gdz());
			return new MemObserved(0.0, errors, Ok: false, null, TimedOut: false, MemThrottled: false, failure);
		}
		MemBenchesExhausted++;
		long errors2 = -1L;
		failure = new MeasurementFailure(MeasurementFailureKind.InvalidOutput, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEA());
		return new MemObserved(0.0, errors2, Ok: false, null, TimedOut: false, MemThrottled: false, failure);
	}

	public bool CoolDown()
	{
		if (_cooldowns.Count > 0)
		{
			return _cooldowns.Dequeue();
		}
		CoolDownsAssumed++;
		return true;
	}

	public BenchObserved Light(int seconds)
	{
		if (_lights.Count > 0)
		{
			(string, string, int, BenchObserved) tuple = _lights.Peek();
			if (tuple.Item1 == _memoryPhase && tuple.Item2 == _levers.Brief() && tuple.Item3 == seconds)
			{
				_lights.Dequeue();
				return tuple.Item4;
			}
			Divergences.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEa());
		}
		LightsAssumed++;
		string hash = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		MeasurementFailure failure = new MeasurementFailure(MeasurementFailureKind.CoverageUnavailable, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEB());
		return new BenchObserved(0.0, hash, null, null, null, null, null, null, null, 0, TimedOut: false, Sampled: false, null, null, null, null, null, null, null, PinBroken: false, null, 0, null, failure);
	}

	public BenchObserved Burst(int seconds)
	{
		if (OffsetKeyed)
		{
			(int, int) key = Key(_levers);
			if (!_byOffset.TryGetValue(key, out var value) || value.Count == 0)
			{
				RanOutOfTape++;
				return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, Sampled: false);
			}
			int value2;
			int num = (_consumed.TryGetValue(key, out value2) ? value2 : 0);
			if (num >= value.Count)
			{
				BurstsAssumed++;
				List<BenchObserved> list = value;
				return list[list.Count - 1];
			}
			_consumed[key] = num + 1;
			return value[num];
		}
		if (_b >= _benches.Count)
		{
			RanOutOfTape++;
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, Sampled: false);
		}
		return _benches[_b++];
	}

	public void PinFan(int pct)
	{
	}

	public void ReleaseFan()
	{
	}

	private (int, int) Key(LeverSet l)
	{
		if (!LockRecorded)
		{
			return (l.CoreOffsetKhz, 0);
		}
		return (l.CoreOffsetKhz, l.ClockLockMhz);
	}

	public LeverWrite Write(LeverSet want)
	{
		if (OffsetKeyed)
		{
			if (!_byOffset.ContainsKey(Key(want)))
			{
				RanOutOfTape++;
				if (!NeverMeasured.Contains(want.CoreOffsetKhz))
				{
					NeverMeasured.Add(want.CoreOffsetKhz);
				}
				LeverSet levers = _levers;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEb());
				defaultInterpolatedStringHandler.AppendFormatted(want.CoreOffsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				return LeverWrite.Refused(levers, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			_levers = want;
			_memoryRequestedLevers = want;
			return new LeverWrite((want.ClockLockMhz > 0) ? LeverSeat.Unverified : LeverSeat.Seated, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEC());
		}
		if (_w >= _writes.Count)
		{
			RanOutOfTape++;
			return new LeverWrite(LeverSeat.Refused, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEc(), AmdShapeReadBack: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gED()));
		}
		(string, LeverSeat, string, bool, double?, double, LeverSet?) tuple = _writes[_w];
		if (!string.Equals(tuple.Item1, want.Brief(), StringComparison.Ordinal))
		{
			List<string> divergences = Divergences;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEd());
			defaultInterpolatedStringHandler2.AppendFormatted(_w);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEE());
			defaultInterpolatedStringHandler2.AppendFormatted(tuple.Item1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dcx());
			defaultInterpolatedStringHandler2.AppendFormatted(want.Brief());
			divergences.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
			return new LeverWrite(LeverSeat.Refused, _levers, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEe(), AmdShapeReadBack: false, new MeasurementFailure(MeasurementFailureKind.InvalidOutput, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEF()));
		}
		_w++;
		if (tuple.Item2 != 0)
		{
			_memoryRequestedLevers = want;
			_levers = tuple.Item7.GetValueOrDefault(want);
		}
		LeverSeat item = tuple.Item2;
		LeverSet levers2 = _levers;
		string item2 = tuple.Item3;
		bool item3 = tuple.Item4;
		double? item4 = tuple.Item5;
		double item5 = tuple.Item6;
		return new LeverWrite(item, levers2, item2, item3, default(MeasurementFailure), item4, item5);
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		if (OffsetKeyed)
		{
			(int, int) key = Key(_levers);
			if (!_byOffset.TryGetValue(key, out var value) || value.Count == 0)
			{
				RanOutOfTape++;
				return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, sampled);
			}
			int value2;
			int num = (_consumed.TryGetValue(key, out value2) ? value2 : 0);
			if (num >= value.Count)
			{
				ReusedBenches++;
				List<BenchObserved> list = value;
				return list[list.Count - 1];
			}
			_consumed[key] = num + 1;
			return value[num];
		}
		if (_b >= _benches.Count)
		{
			RanOutOfTape++;
			return new BenchObserved(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), null, null, null, null, null, null, null, 0, TimedOut: true, sampled);
		}
		return _benches[_b++];
	}

	private static string Str(JsonElement d, string k)
	{
		if (d.ValueKind != JsonValueKind.Object || !d.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		return value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	private static double? Num(JsonElement d, string k)
	{
		if (d.ValueKind != JsonValueKind.Object || !d.TryGetProperty(k, out var value) || value.ValueKind != JsonValueKind.Number)
		{
			return null;
		}
		return value.GetDouble();
	}

	private static float? F(JsonElement d, string k)
	{
		return (float?)Num(d, k);
	}

	private static bool Bool(JsonElement d, string k)
	{
		if (d.ValueKind == JsonValueKind.Object && d.TryGetProperty(k, out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}
}
