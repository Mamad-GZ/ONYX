using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class NvGpuPort : IGpuPort
{
	private readonly NetworkHelperClient _helper;

	private readonly NvidiaCalibrationRecovery? _recovery;

	private readonly Func<int, bool, BenchObserved> _bench;

	private readonly Func<AbortReason> _abort;

	private readonly Func<(float?, float?)> _sense;

	private readonly Func<int, MemObserved> _memBench;

	private readonly Func<float?>? _memTemp;

	private readonly Action<int>? _memAttempt;

	private readonly Func<int, BenchObserved> _burst;

	private readonly Action<string>? _label;

	private readonly Action<int>? _attempt;

	private readonly Action<int>? _pinFan;

	private readonly Action? _releaseFan;

	private LeverSet _wanted = LeverSet.Stock;

	private int? _capBeforeUs;

	private bool _touchedMem;

	private bool _touchedCore;

	private bool _lockedByUs;

	private int _ownedLockMhz;

	private int? _confirmedCoreKhz;

	private int? _attemptedCoreKhz;

	private int? _confirmedMemKhz;

	private int? _attemptedMemKhz;

	private int? _confirmedPowerPcm;

	private int? _attemptedPowerPcm;

	private readonly EngineTuning.ThermT _therm;

	private readonly Func<int, bool>? _memWrite;

	private readonly Func<(bool Ok, int DeltaKhz)>? _memRead;

	private readonly bool _memLeverOnly;

	private readonly Action? _driverWarmUp;

	private readonly int _memSeatTolKhz;

	private readonly int _memFactoryTolKhz;

	private int _unprovenKhz;

	internal LeverSet Wanted => _wanted;

	internal NvGpuPort(NetworkHelperClient? helper, Func<int, bool, BenchObserved> bench, Func<AbortReason> abort, Func<(float?, float?)>? sense = null, Func<int, MemObserved>? memBench = null, Func<int, BenchObserved>? burst = null, Action<string>? label = null, Action<int>? attempt = null, Action<int>? pinFan = null, Action? releaseFan = null, Func<float?>? memTemp = null, Action<int>? memAttempt = null, EngineTuning? tuning = null, Func<int, bool>? memWrite = null, Func<(bool Ok, int DeltaKhz)>? memRead = null, bool memLeverOnly = false, Action? driverWarmUp = null, int memSeatTolKhz = 2000, int memFactoryTolKhz = 2000, NvidiaCalibrationRecovery? recovery = null)
	{
		if (memLeverOnly && (memWrite == null || memRead == null))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEh());
		}
		if (memLeverOnly && recovery != null)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEI());
		}
		_recovery = recovery;
		_memLeverOnly = memLeverOnly;
		_driverWarmUp = driverWarmUp;
		_memSeatTolKhz = memSeatTolKhz;
		_memFactoryTolKhz = memFactoryTolKhz;
		_memWrite = memWrite;
		_memRead = memRead;
		_therm = (tuning ?? EngineTuning.Builtin).Therm;
		_memTemp = memTemp;
		_memAttempt = memAttempt;
		_helper = helper;
		_bench = bench;
		_abort = abort;
		_label = label;
		_attempt = attempt;
		_pinFan = pinFan;
		_releaseFan = releaseFan;
		_burst = burst ?? ((Func<int, BenchObserved>)delegate
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKS());
		});
		_sense = sense ?? ((Func<(float?, float?)>)(() => ((float?, float?))(null, null)));
		_memBench = memBench ?? ((Func<int, MemObserved>)((int _) => new MemObserved(0.0, -1L, Ok: false)));
	}

	public AbortReason ShouldAbort()
	{
		return _abort();
	}

	public void Label(string why)
	{
		_label?.Invoke(why);
	}

	public BenchObserved Bench(int seconds, bool sampled)
	{
		BenchObserved result = _bench(seconds, sampled);
		Action<int> attempt = _attempt;
		if (attempt != null)
		{
			attempt(0);
			return result;
		}
		return result;
	}

	public BenchObserved Burst(int seconds)
	{
		BenchObserved result = _burst(seconds);
		Action<int> attempt = _attempt;
		if (attempt != null)
		{
			attempt(0);
			return result;
		}
		return result;
	}

	public BenchObserved Light(int seconds)
	{
		throw new NotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEi());
	}

	public bool CoolDown()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < TimeSpan.FromSeconds(60.0))
		{
			if (_abort() != 0)
			{
				return false;
			}
			Thread.Sleep(3000);
			var (edgeC, hotC) = _sense();
			if (ThermalRules.Recovered(edgeC, hotC, _therm))
			{
				return true;
			}
		}
		return false;
	}

	public MemObserved MemBench(int seconds)
	{
		MemObserved memObserved = _memBench(seconds);
		_memAttempt?.Invoke(_memLeverOnly ? _unprovenKhz : 0);
		if (!memObserved.MemC.HasValue)
		{
			Func<float?> memTemp = _memTemp;
			if (memTemp != null)
			{
				memObserved = memObserved with
				{
					MemC = memTemp()
				};
			}
		}
		return memObserved;
	}

	public void PinFan(int pct)
	{
		Action<int> pinFan = _pinFan;
		if (pinFan != null)
		{
			pinFan(pct);
		}
		else if (!_memLeverOnly)
		{
			Try(() => LeverIo.PinFanAsync(_helper, pct));
		}
	}

	public void ReleaseFan()
	{
		Action releaseFan = _releaseFan;
		if (releaseFan != null)
		{
			releaseFan();
		}
		else if (!_memLeverOnly)
		{
			Try(() => LeverIo.ReleaseFanAsync(_helper));
		}
	}

	public void PreCool()
	{
		var (edgeC, hotC) = _sense();
		if (ThermalRules.StartCoolEnough(edgeC, hotC, _therm))
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (stopwatch.Elapsed < TimeSpan.FromSeconds(90.0) && _abort() == AbortReason.None)
		{
			Thread.Sleep(3000);
			var (edgeC2, hotC2) = _sense();
			if (ThermalRules.StartCoolEnough(edgeC2, hotC2, _therm))
			{
				break;
			}
		}
	}

	public void RecoverDriver()
	{
		Thread.Sleep(10000);
		if (_memLeverOnly)
		{
			try
			{
				_driverWarmUp?.Invoke();
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			_helper.GpuClockGetAsync().GetAwaiter().GetResult();
		}
		catch
		{
		}
		if (_lockedByUs && _ownedLockMhz > 0)
		{
			_recovery?.ThrowIfUnconfirmed();
			if (!SetLock(_ownedLockMhz))
			{
				ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEJ());
			}
		}
	}

	public void RestoreStock()
	{
		NvidiaCalibrationRecovery recovery = _recovery;
		if (recovery != null)
		{
			if (!recovery.Restore() || recovery.HasPending)
			{
				recovery.ThrowIfUnconfirmed();
				ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEj());
			}
			ClearLocalOwnership();
			return;
		}
		bool flag = true;
		if (!_memLeverOnly)
		{
			(bool, int) tuple = ReadCore();
			if (_touchedCore)
			{
				if (tuple.Item1 && Math.Abs((long)tuple.Item2) <= 1000)
				{
					_touchedCore = false;
				}
				else if (tuple.Item1 && OwnsValue(tuple.Item2, _confirmedCoreKhz, _attemptedCoreKhz, 1000))
				{
					Ok(() => LeverIo.ClearCoreOffsetAsync(_helper));
					tuple = ReadCore();
					if (tuple.Item1 && Math.Abs((long)tuple.Item2) <= 1000)
					{
						_touchedCore = false;
					}
				}
				flag &= !_touchedCore;
			}
			if (_lockedByUs)
			{
				if (tuple.Item1 && Math.Abs((long)tuple.Item2) <= 1000 && Ok(() => LeverIo.UnlockCoreClockAsync(_helper)))
				{
					_lockedByUs = false;
				}
				flag &= !_lockedByUs;
			}
			Try(() => LeverIo.ReleaseFanAsync(_helper));
		}
		int? capBeforeUs = _capBeforeUs;
		if (capBeforeUs.HasValue)
		{
			int prevPcm = capBeforeUs.GetValueOrDefault();
			int? num = LeverIo.ReadPowerCapPcm(_helper);
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (Math.Abs((long)valueOrDefault - (long)prevPcm) > 1000 && OwnsValue(valueOrDefault, _confirmedPowerPcm, _attemptedPowerPcm, 1000))
				{
					Ok(() => LeverIo.SetPowerCapAsync(_helper, prevPcm));
					num = LeverIo.ReadPowerCapPcm(_helper);
				}
			}
			if (num.HasValue && Math.Abs((long)num.GetValueOrDefault() - (long)prevPcm) <= 1000)
			{
				_capBeforeUs = null;
			}
			bool num2 = flag;
			capBeforeUs = _capBeforeUs;
			flag = num2 & !capBeforeUs.HasValue;
		}
		if (_touchedMem)
		{
			(bool, int) tuple2 = ReadMemoryForCleanup();
			if (tuple2.Item1 && Math.Abs((long)tuple2.Item2) > _memFactoryTolKhz && OwnsValue(tuple2.Item2, _confirmedMemKhz, _attemptedMemKhz, _memSeatTolKhz))
			{
				Func<int, bool> mz = _memWrite;
				if (mz != null)
				{
					Try2(() => mz(0));
				}
				else
				{
					Ok(() => LeverIo.SetMemOffsetAsync(_helper, 0));
				}
				tuple2 = ReadMemoryForCleanup();
			}
			if (tuple2.Item1 && Math.Abs((long)tuple2.Item2) <= _memFactoryTolKhz)
			{
				_touchedMem = false;
			}
			flag &= !_touchedMem;
		}
		if (!flag)
		{
			ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEK());
		}
		ClearLocalOwnership();
	}

	private static bool OwnsValue(int raw, int? confirmed, int? attempted, int tolerance)
	{
		if (confirmed.HasValue)
		{
			int valueOrDefault = confirmed.GetValueOrDefault();
			if (Math.Abs((long)raw - (long)valueOrDefault) <= tolerance)
			{
				return true;
			}
		}
		if (attempted.HasValue)
		{
			int valueOrDefault2 = attempted.GetValueOrDefault();
			return Math.Abs((long)raw - (long)valueOrDefault2) <= tolerance;
		}
		return false;
	}

	private (bool Ok, int DeltaKhz) ReadMemoryForCleanup()
	{
		try
		{
			return _memRead?.Invoke() ?? ReadHelperMem();
		}
		catch
		{
			return (Ok: false, DeltaKhz: 0);
		}
	}

	private void ClearLocalOwnership()
	{
		_touchedCore = (_touchedMem = (_lockedByUs = false));
		_capBeforeUs = null;
		_confirmedCoreKhz = (_attemptedCoreKhz = null);
		_confirmedMemKhz = (_attemptedMemKhz = null);
		_confirmedPowerPcm = (_attemptedPowerPcm = null);
		_ownedLockMhz = (_unprovenKhz = 0);
		_wanted = LeverSet.Stock;
	}

	private static void ThrowCleanupUnconfirmed(string phase)
	{
		throw new GpuTuneService.MeasurementUnavailableException(new MeasurementFailure(MeasurementFailureKind.BackendUnavailable, 0, phase + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEk()));
	}

	public LeverWrite Write(LeverSet want)
	{
		if (_memLeverOnly)
		{
			LeverWrite result = WriteMemLeverOnly(want);
			if (result.Seat != 0)
			{
				_wanted = want;
			}
			return result;
		}
		if (want.ClockLockMhz > 0 && !SetLock(want.ClockLockMhz))
		{
			return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEL());
		}
		if (want.ClockLockMhz == 0 && _lockedByUs)
		{
			(bool, string) tuple = SetCore(0);
			if (!tuple.Item1)
			{
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEl() + tuple.Item2);
			}
			(bool, int) tuple2 = ReadCore();
			if (!tuple2.Item1 || Math.Abs((long)tuple2.Item2) > 1000)
			{
				ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEM());
			}
			if (!Unlock())
			{
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEm());
			}
		}
		if (want.CoreOffsetKhz > 0)
		{
			_attempt?.Invoke(want.CoreOffsetKhz);
		}
		var (flag, text) = SetCore(want.CoreOffsetKhz);
		if (!flag)
		{
			_attempt?.Invoke(0);
			return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEN() + text);
		}
		if (want.CoreOffsetKhz == 0)
		{
			_attempt?.Invoke(0);
		}
		bool flag2 = false;
		if (want.MemOffsetKhz != 0 || _touchedMem)
		{
			_memAttempt?.Invoke(want.MemOffsetKhz);
			bool touchedMem = _touchedMem;
			int? attemptedMemKhz = _attemptedMemKhz;
			_attemptedMemKhz = want.MemOffsetKhz;
			if (!WriteMemory(want.MemOffsetKhz))
			{
				_recovery?.ThrowIfUnconfirmed();
				_touchedMem = touchedMem;
				_attemptedMemKhz = attemptedMemKhz;
				_memAttempt?.Invoke(0);
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEn());
			}
			_touchedMem = true;
			try
			{
				(bool, int) tuple4 = _memRead?.Invoke() ?? ReadHelperMem();
				if (!tuple4.Item1)
				{
					flag2 = true;
				}
				else
				{
					if (Math.Abs(tuple4.Item2 - want.MemOffsetKhz) > 2000)
					{
						_memAttempt?.Invoke(0);
						LeverSet current = Read();
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEO());
						defaultInterpolatedStringHandler.AppendFormatted(want.MemOffsetKhz / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmQ());
						defaultInterpolatedStringHandler.AppendFormatted(tuple4.Item2 / 1000);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
						return LeverWrite.Refused(current, defaultInterpolatedStringHandler.ToStringAndClear());
					}
					_confirmedMemKhz = want.MemOffsetKhz;
					if (Math.Abs((long)tuple4.Item2) <= _memFactoryTolKhz)
					{
						_touchedMem = false;
					}
				}
			}
			catch
			{
				flag2 = true;
			}
		}
		if (want.PowerCapPcm != 0)
		{
			int? capBeforeUs = _capBeforeUs;
			if (!capBeforeUs.HasValue)
			{
				_capBeforeUs = LeverIo.ReadPowerCapPcm(_helper);
			}
			_attemptedPowerPcm = want.PowerCapPcm;
			NvidiaCalibrationRecovery recovery = _recovery;
			bool flag3;
			string via;
			string fail;
			if (recovery == null)
			{
				(flag3, via, _, fail) = LeverIo.SetPowerCapVerified(_helper, want.PowerCapPcm);
			}
			else
			{
				flag3 = recovery.SetPowerVerified(want.PowerCapPcm, out via, out fail);
			}
			if (!flag3)
			{
				_recovery?.ThrowIfUnconfirmed();
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEo() + ((fail != null && fail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + fail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			if (via == null || via.Length <= 0)
			{
				return LeverWrite.Refused(Read(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEP());
			}
			_confirmedPowerPcm = want.PowerCapPcm;
		}
		var (flag4, num) = ReadCore();
		if (flag4 && num != want.CoreOffsetKhz)
		{
			LeverSet current2 = new LeverSet(num, 0, 0, 0, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cAm());
			defaultInterpolatedStringHandler2.AppendFormatted(want.CoreOffsetKhz / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEp());
			defaultInterpolatedStringHandler2.AppendFormatted(num / 1000);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			return LeverWrite.Refused(current2, defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		if (flag4)
		{
			_confirmedCoreKhz = want.CoreOffsetKhz;
			if (Math.Abs((long)num) <= 1000)
			{
				_touchedCore = false;
			}
		}
		_wanted = want;
		if (want.ClockLockMhz > 0)
		{
			return new LeverWrite(LeverSeat.Unverified, new LeverSet(flag4 ? num : want.CoreOffsetKhz, want.ClockLockMhz, want.MemOffsetKhz, want.PowerCapPcm, want.AmdVoltCapMv, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEQ());
		}
		if (flag2)
		{
			return new LeverWrite(LeverSeat.Unverified, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEq());
		}
		if (!flag4)
		{
			return new LeverWrite(LeverSeat.Unverified, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gER());
		}
		return new LeverWrite(LeverSeat.Seated, new LeverSet(num, 0, want.MemOffsetKhz, want.PowerCapPcm, want.AmdVoltCapMv, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAd());
	}

	private LeverWrite WriteMemLeverOnly(LeverSet want)
	{
		if (want.CoreOffsetKhz != 0 || want.ClockLockMhz != 0 || want.PowerCapPcm != 0 || want.AmdVoltCapMv != 0 || want.AmdPowerPct != 0)
		{
			return LeverWrite.Refused(MemLeverOnlyActual(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEr());
		}
		if (want.MemOffsetKhz == 0 && !_touchedMem)
		{
			return new LeverWrite(LeverSeat.Seated, LeverSet.Stock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gES());
		}
		_memAttempt?.Invoke(Math.Max(want.MemOffsetKhz, _unprovenKhz));
		int? attemptedMemKhz = _attemptedMemKhz;
		_attemptedMemKhz = want.MemOffsetKhz;
		if (!Try2(() => _memWrite(want.MemOffsetKhz)))
		{
			_attemptedMemKhz = attemptedMemKhz;
			_memAttempt?.Invoke(_unprovenKhz);
			return LeverWrite.Refused(MemLeverOnlyActual(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEs());
		}
		_touchedMem = true;
		(bool, int) tuple;
		try
		{
			tuple = _memRead();
		}
		catch
		{
			tuple = (false, 0);
		}
		if (!tuple.Item1)
		{
			_unprovenKhz = Math.Max(_unprovenKhz, want.MemOffsetKhz);
			return LeverWrite.Refused(LeverSet.Stock, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gET());
		}
		int num = ((want.MemOffsetKhz == 0) ? _memFactoryTolKhz : _memSeatTolKhz);
		if (Math.Abs(tuple.Item2 - want.MemOffsetKhz) > num)
		{
			_unprovenKhz = Math.Max(0, tuple.Item2);
			_memAttempt?.Invoke(_unprovenKhz);
			LeverSet current = new LeverSet(0, 0, tuple.Item2, 0, 0, 0);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEO());
			defaultInterpolatedStringHandler.AppendFormatted(want.MemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dmQ());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CfO());
			return LeverWrite.Refused(current, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_unprovenKhz = 0;
		_confirmedMemKhz = want.MemOffsetKhz;
		if (Math.Abs((long)tuple.Item2) <= _memFactoryTolKhz)
		{
			_touchedMem = false;
		}
		return new LeverWrite(LeverSeat.Seated, new LeverSet(0, 0, tuple.Item2, 0, 0, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEt());
	}

	private LeverSet MemLeverOnlyActual()
	{
		try
		{
			(bool, int) tuple = _memRead();
			return tuple.Item1 ? new LeverSet(0, 0, tuple.Item2, 0, 0, 0) : LeverSet.Stock;
		}
		catch
		{
			return LeverSet.Stock;
		}
	}

	internal (bool Ok, int DeltaKhz) ReadCore()
	{
		if (_memLeverOnly)
		{
			return (Ok: false, DeltaKhz: 0);
		}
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

	private LeverSet Read()
	{
		var (flag, coreOffsetKhz) = ReadCore();
		if (!flag)
		{
			return LeverSet.Stock;
		}
		return new LeverSet(coreOffsetKhz, 0, 0, 0, 0, 0);
	}

	private (bool Ok, string? Error) SetCore(int khz)
	{
		bool touchedCore = _touchedCore;
		int? attemptedCoreKhz = _attemptedCoreKhz;
		_attemptedCoreKhz = khz;
		_touchedCore |= khz != 0;
		try
		{
			NvidiaCalibrationRecovery recovery = _recovery;
			if (recovery != null)
			{
				GpuRecoveryMutationResult gpuRecoveryMutationResult = recovery.SetCore(khz);
				if (gpuRecoveryMutationResult.OutcomeUnknown)
				{
					recovery.ThrowIfUnconfirmed();
					ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEU());
				}
				if (!gpuRecoveryMutationResult.Ok)
				{
					_touchedCore = touchedCore;
					_attemptedCoreKhz = attemptedCoreKhz;
				}
				return (Ok: gpuRecoveryMutationResult.Ok, Error: gpuRecoveryMutationResult.Ok ? null : gpuRecoveryMutationResult.Evidence);
			}
			(bool Ok, string? Error) result = _helper.GpuClockSetExAsync(khz).GetAwaiter().GetResult();
			if (!result.Ok)
			{
				_touchedCore = touchedCore;
				_attemptedCoreKhz = attemptedCoreKhz;
			}
			return result;
		}
		catch (GpuTuneService.MeasurementUnavailableException)
		{
			throw;
		}
		catch
		{
			ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEU());
			return (Ok: false, Error: null);
		}
	}

	private bool SetLock(int mhz)
	{
		bool lockedByUs = _lockedByUs;
		int ownedLockMhz = _ownedLockMhz;
		_lockedByUs = true;
		_ownedLockMhz = mhz;
		try
		{
			NvidiaCalibrationRecovery recovery = _recovery;
			bool flag;
			if (recovery != null)
			{
				GpuRecoveryMutationResult gpuRecoveryMutationResult = recovery.Lock(mhz);
				if (gpuRecoveryMutationResult.OutcomeUnknown)
				{
					recovery.ThrowIfUnconfirmed();
					ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEu());
				}
				flag = gpuRecoveryMutationResult.Ok;
			}
			else
			{
				flag = LeverIo.LockCoreClockAsync(_helper, mhz).GetAwaiter().GetResult();
			}
			if (!flag)
			{
				_lockedByUs = lockedByUs;
				_ownedLockMhz = ownedLockMhz;
			}
			return flag;
		}
		catch (GpuTuneService.MeasurementUnavailableException)
		{
			throw;
		}
		catch
		{
			ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEu());
			return false;
		}
	}

	private bool Unlock()
	{
		if (!_lockedByUs)
		{
			return true;
		}
		try
		{
			NvidiaCalibrationRecovery recovery = _recovery;
			bool flag;
			if (recovery != null)
			{
				GpuRecoveryMutationResult gpuRecoveryMutationResult = recovery.Unlock();
				if (gpuRecoveryMutationResult.OutcomeUnknown)
				{
					recovery.ThrowIfUnconfirmed();
					ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEV());
				}
				flag = gpuRecoveryMutationResult.Ok;
			}
			else
			{
				flag = LeverIo.UnlockCoreClockAsync(_helper).GetAwaiter().GetResult();
			}
			if (flag)
			{
				_lockedByUs = false;
				_ownedLockMhz = 0;
			}
			return flag;
		}
		catch (GpuTuneService.MeasurementUnavailableException)
		{
			throw;
		}
		catch
		{
			ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEV());
			return false;
		}
	}

	private bool WriteMemory(int khz)
	{
		NvidiaCalibrationRecovery recovery = _recovery;
		if (recovery != null)
		{
			bool num = recovery.SetMemory(khz);
			if (!num)
			{
				recovery.ThrowIfUnconfirmed();
			}
			return num;
		}
		try
		{
			return _memWrite?.Invoke(khz) ?? LeverIo.SetMemOffsetAsync(_helper, khz).GetAwaiter().GetResult();
		}
		catch
		{
			_touchedMem = true;
			ThrowCleanupUnconfirmed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gEv());
			return false;
		}
	}

	private static bool Ok(Func<Task<bool>> call)
	{
		try
		{
			return call().GetAwaiter().GetResult();
		}
		catch
		{
			return false;
		}
	}

	private static void Try(Func<Task<bool>> call)
	{
		try
		{
			call().GetAwaiter().GetResult();
		}
		catch
		{
		}
	}

	private static bool Try2(Func<bool> call)
	{
		try
		{
			return call();
		}
		catch
		{
			return false;
		}
	}

	private (bool Ok, int DeltaKhz) ReadHelperMem()
	{
		(bool, int, int, int, bool, string) result = _helper.GpuMemClockGetAsync().GetAwaiter().GetResult();
		return (Ok: result.Item1, DeltaKhz: result.Item2);
	}
}
