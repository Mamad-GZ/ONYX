using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class AmdGpuPort : IGpuPort
{
	internal readonly record struct Readback(int? CoreDeltaMhz, int? VoltDeltaMv, int? PowerPct, int? MemDeltaMhz, int? AbsoluteCoreCeilingMhz = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjX());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjx());
			builder.Append(CoreDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjY());
			builder.Append(VoltDeltaMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjy());
			builder.Append(MemDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjZ());
			builder.Append(AbsoluteCoreCeilingMhz.ToString());
			return true;
		}
	}

	internal readonly record struct ReadbackTol(int CoreMhz, int VoltMv, int PowerPct, int MemMhz)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gjz());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsF());
			builder.Append(CoreMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKA());
			builder.Append(VoltMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZP());
			builder.Append(PowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erj());
			builder.Append(MemMhz.ToString());
			return true;
		}
	}

	private readonly Func<int, bool> _setCore;

	private readonly Func<int, bool> _setVolt;

	private readonly Func<int, bool> _setPower;

	private readonly Func<int, bool>? _setMem;

	private readonly Func<bool> _resetTune;

	private readonly Func<Readback> _read;

	private readonly Func<int, bool, BenchObserved> _bench;

	private readonly Func<AbortReason> _abort;

	private readonly Func<(float?, float?)>? _sense;

	private readonly Action<string>? _label;

	private readonly Action<int>? _attempt;

	private readonly Action<bool>? _powerOpen;

	private readonly Action<int, bool>? _voltAttempt;

	private readonly Func<int, bool, bool>? _uvStepAllowed;

	private int _powerProvenPct;

	private readonly Action<int>? _pinFan;

	private readonly Action? _releaseFan;

	private readonly Func<int, BenchObserved>? _burst;

	private readonly Func<int, BenchObserved>? _light;

	private readonly Action? _recover;

	private readonly ReadbackTol _tol;

	private LeverSet _wanted = LeverSet.Stock;

	private readonly Action<EngineTuning.ThermT, ThermalRules.StockPeak?>? _lightThermal;

	internal AmdGpuPort(Func<int, bool> setCoreDeltaMhz, Func<int, bool> setVoltDeltaMv, Func<int, bool> setPowerPct, Func<bool> resetTune, Func<Readback> readBack, Func<int, bool, BenchObserved> bench, Func<AbortReason> abort, Func<int, bool>? setMemDeltaMhz = null, Func<(float?, float?)>? sense = null, Func<int, BenchObserved>? burst = null, Func<int, BenchObserved>? light = null, Action<string>? label = null, Action<int>? attempt = null, Action<bool>? powerOpen = null, Action<int>? pinFan = null, Action<int, bool>? voltAttempt = null, Func<int, bool, bool>? uvStepAllowed = null, Action? releaseFan = null, Action? recoverDriver = null, ReadbackTol readbackTolerance = default(ReadbackTol), Action<EngineTuning.ThermT, ThermalRules.StockPeak?>? lightThermal = null)
	{
		_setCore = setCoreDeltaMhz;
		_setVolt = setVoltDeltaMv;
		_setPower = setPowerPct;
		_setMem = setMemDeltaMhz;
		_resetTune = resetTune;
		_read = readBack;
		_bench = bench;
		_abort = abort;
		_sense = sense;
		_burst = burst;
		_light = light;
		_label = label;
		_attempt = attempt;
		_powerOpen = powerOpen;
		_voltAttempt = voltAttempt;
		_uvStepAllowed = uvStepAllowed;
		_pinFan = pinFan;
		_releaseFan = releaseFan;
		_recover = recoverDriver;
		_tol = readbackTolerance;
		_lightThermal = lightThermal;
	}

	public void LightThermalPolicy(EngineTuning.ThermT thermal, ThermalRules.StockPeak? stock)
	{
		_lightThermal?.Invoke(thermal, stock);
	}

	private LeverSet Read()
	{
		Readback rb = _read();
		return Read(rb);
	}

	private LeverSet Read(Readback rb)
	{
		return new LeverSet((rb.CoreDeltaMhz ?? (_wanted.CoreOffsetKhz / 1000)) * 1000, 0, (rb.MemDeltaMhz ?? (_wanted.MemOffsetKhz / 1000)) * 1000, 0, rb.VoltDeltaMv ?? _wanted.AmdVoltCapMv, rb.PowerPct ?? _wanted.AmdPowerPct);
	}

	internal static bool IsUvStepShape(LeverSet w)
	{
		if (w.AmdVoltCapMv < 0 && w.CoreOffsetKhz == 0 && w.AmdPowerPct <= 0)
		{
			return w.MemOffsetKhz == 0;
		}
		return false;
	}

	internal static bool IsPowerPinShape(LeverSet w)
	{
		if (IsUvStepShape(w))
		{
			return w.AmdPowerPct < 0;
		}
		return false;
	}

	public LeverWrite Write(LeverSet want)
	{
		if (IsUvStepShape(want))
		{
			Func<int, bool, bool> uvStepAllowed = _uvStepAllowed;
			if (uvStepAllowed != null && !uvStepAllowed(want.AmdVoltCapMv, IsPowerPinShape(want)))
			{
				LeverSet current = Read();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzW());
				defaultInterpolatedStringHandler.AppendFormatted(want.AmdVoltCapMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzw());
				return LeverWrite.Refused(current, defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		_wanted = want;
		int num = want.CoreOffsetKhz / 1000;
		int num2 = want.MemOffsetKhz / 1000;
		if ((num == 0 || want.AmdVoltCapMv == 0 || want.AmdPowerPct == 0 || num2 == 0) && !_resetTune())
		{
			return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzX());
		}
		if (num != 0)
		{
			_attempt?.Invoke(want.CoreOffsetKhz);
		}
		_voltAttempt?.Invoke((IsUvStepShape(want) || want.CoreOffsetKhz < 0) ? Math.Min(0, want.AmdVoltCapMv) : 0, IsPowerPinShape(want));
		if (want.AmdVoltCapMv != 0 && !_setVolt(want.AmdVoltCapMv))
		{
			LeverSet current2 = Read();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(39, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzx());
			defaultInterpolatedStringHandler2.AppendFormatted(want.AmdVoltCapMv);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			return LeverWrite.Refused(current2, defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		if (want.AmdPowerPct > 0 && want.AmdPowerPct > _powerProvenPct)
		{
			_powerOpen?.Invoke(obj: true);
		}
		if (want.AmdPowerPct != 0 && !_setPower(want.AmdPowerPct))
		{
			LeverSet current3 = Read();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(36, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzY());
			defaultInterpolatedStringHandler3.AppendFormatted(want.AmdPowerPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			return LeverWrite.Refused(current3, defaultInterpolatedStringHandler3.ToStringAndClear());
		}
		if (num != 0 && !_setCore(num))
		{
			_attempt?.Invoke(0);
			LeverSet current4 = Read();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(37, 1);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzy());
			defaultInterpolatedStringHandler4.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			return LeverWrite.Refused(current4, defaultInterpolatedStringHandler4.ToStringAndClear());
		}
		if (num2 != 0)
		{
			if (_setMem == null)
			{
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GzZ());
			}
			if (!_setMem(num2))
			{
				LeverSet current5 = Read();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(39, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gzz());
				defaultInterpolatedStringHandler5.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				return LeverWrite.Refused(current5, defaultInterpolatedStringHandler5.ToStringAndClear());
			}
		}
		if (num == 0)
		{
			_attempt?.Invoke(0);
		}
		Readback rb = _read();
		LeverSet leverSet = Read(rb);
		bool flag = false;
		int? coreDeltaMhz = rb.CoreDeltaMhz;
		if (coreDeltaMhz.HasValue)
		{
			int valueOrDefault = coreDeltaMhz.GetValueOrDefault();
			if (Math.Abs(valueOrDefault - num) > _tol.CoreMhz)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAA());
				defaultInterpolatedStringHandler6.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAa());
				defaultInterpolatedStringHandler6.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				return LeverWrite.Refused(leverSet, defaultInterpolatedStringHandler6.ToStringAndClear());
			}
		}
		coreDeltaMhz = rb.VoltDeltaMv;
		if (coreDeltaMhz.HasValue)
		{
			int valueOrDefault2 = coreDeltaMhz.GetValueOrDefault();
			if (Math.Abs(valueOrDefault2 - want.AmdVoltCapMv) > _tol.VoltMv)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler7 = new DefaultInterpolatedStringHandler(37, 2);
				defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAB());
				defaultInterpolatedStringHandler7.AppendFormatted(want.AmdVoltCapMv);
				defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAb());
				defaultInterpolatedStringHandler7.AppendFormatted(valueOrDefault2);
				defaultInterpolatedStringHandler7.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				return LeverWrite.Refused(leverSet, defaultInterpolatedStringHandler7.ToStringAndClear());
			}
		}
		coreDeltaMhz = rb.PowerPct;
		if (coreDeltaMhz.HasValue)
		{
			int valueOrDefault3 = coreDeltaMhz.GetValueOrDefault();
			if (Math.Abs(valueOrDefault3 - want.AmdPowerPct) > _tol.PowerPct)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler8 = new DefaultInterpolatedStringHandler(33, 2);
				defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAC());
				defaultInterpolatedStringHandler8.AppendFormatted(want.AmdPowerPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAc());
				defaultInterpolatedStringHandler8.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler8.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				return LeverWrite.Refused(leverSet, defaultInterpolatedStringHandler8.ToStringAndClear());
			}
		}
		coreDeltaMhz = rb.MemDeltaMhz;
		if (coreDeltaMhz.HasValue)
		{
			int valueOrDefault4 = coreDeltaMhz.GetValueOrDefault();
			if (Math.Abs(valueOrDefault4 - num2) > _tol.MemMhz)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler9 = new DefaultInterpolatedStringHandler(38, 2);
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAD());
				defaultInterpolatedStringHandler9.AppendFormatted(num2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAa());
				defaultInterpolatedStringHandler9.AppendFormatted(valueOrDefault4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
				defaultInterpolatedStringHandler9.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				return LeverWrite.Refused(leverSet, defaultInterpolatedStringHandler9.ToStringAndClear());
			}
		}
		if (!rb.CoreDeltaMhz.HasValue && num != 0)
		{
			flag = true;
		}
		if (!rb.VoltDeltaMv.HasValue && want.AmdVoltCapMv != 0)
		{
			flag = true;
		}
		if (!rb.PowerPct.HasValue && want.AmdPowerPct != 0)
		{
			flag = true;
		}
		if (want.AmdPowerPct <= 0)
		{
			coreDeltaMhz = rb.PowerPct;
			if (coreDeltaMhz.HasValue && coreDeltaMhz.GetValueOrDefault() <= 0)
			{
				_powerOpen?.Invoke(obj: false);
			}
		}
		int seat = (flag ? 1 : 2);
		string why = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAd());
		bool amdShapeReadBack = rb.CoreDeltaMhz.HasValue && rb.VoltDeltaMv.HasValue && rb.PowerPct.HasValue && rb.MemDeltaMhz.HasValue;
		double? amdClockCeilingMhz = rb.AbsoluteCoreCeilingMhz;
		double amdClockToleranceMhz = _tol.CoreMhz;
		return new LeverWrite((LeverSeat)seat, leverSet, why, amdShapeReadBack, default(MeasurementFailure), amdClockCeilingMhz, amdClockToleranceMhz);
	}

	internal static string RefusedKind(string why)
	{
		Match match = Regex.Match(why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAe());
		if (match.Success)
		{
			string text = why;
			int length = match.Length;
			why = text.Substring(length, text.Length - length);
		}
		if (why.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAF(), StringComparison.Ordinal))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cwz();
		}
		Match match2 = Regex.Match(why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAf());
		if (match2.Success)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAG() + match2.Groups[1].Value + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + match2.Groups[2].Value;
		}
		match2 = Regex.Match(why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAg());
		if (match2.Success)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAH() + match2.Groups[1].Value;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		return ProvePower(_bench(seconds, sampled));
	}

	public BenchObserved Burst(int seconds)
	{
		return ProvePower(_burst?.Invoke(seconds) ?? _bench(seconds, arg2: false));
	}

	public BenchObserved Light(int seconds)
	{
		return ProvePower(_light?.Invoke(seconds) ?? _bench(seconds, arg2: true));
	}

	private BenchObserved ProvePower(BenchObserved o)
	{
		if (!o.Died && o.Score > 0.0 && _wanted.AmdPowerPct > 0)
		{
			if (_wanted.AmdPowerPct > _powerProvenPct)
			{
				_powerProvenPct = _wanted.AmdPowerPct;
			}
			_powerOpen?.Invoke(obj: false);
		}
		return o;
	}

	public void PinFan(int pct)
	{
		_pinFan?.Invoke(pct);
	}

	public void ReleaseFan()
	{
		_releaseFan?.Invoke();
	}

	public void RestoreStock()
	{
		bool num = _resetTune();
		_wanted = LeverSet.Stock;
		_powerProvenPct = 0;
		_attempt?.Invoke(0);
		_voltAttempt?.Invoke(0, arg2: false);
		if (num)
		{
			int? powerPct = _read().PowerPct;
			if (powerPct.HasValue && powerPct.GetValueOrDefault() == 0)
			{
				_powerOpen?.Invoke(obj: false);
			}
		}
	}

	public AbortReason ShouldAbort()
	{
		return _abort();
	}

	public void RecoverDriver()
	{
		_powerProvenPct = 0;
		_recover?.Invoke();
	}

	public (float? EdgeC, float? HotspotC) Sense()
	{
		return _sense?.Invoke() ?? (null, null);
	}

	public void Label(string why)
	{
		_label?.Invoke(why);
	}

	public void PreCool()
	{
	}

	public MemObserved MemBench(int seconds)
	{
		throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAh());
	}

	public bool CoolDown()
	{
		return true;
	}
}
