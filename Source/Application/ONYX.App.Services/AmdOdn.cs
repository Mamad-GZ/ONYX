using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class AmdOdn
{
	private readonly record struct Rng(int Min, int Max, int Step, int Default)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTC());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsD());
			builder.Append(Min.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsd());
			builder.Append(Max.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTc());
			builder.Append(Step.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsE());
			builder.Append(Default.ToString());
			return true;
		}
	}

	private static nint _ctx;

	private static int _adapter = -1;

	private static int _maxLevels;

	private static Rng _rEngine;

	private static Rng _rMemory;

	private static Rng _rVddc;

	private static Rng _rPower;

	private static int[]? _stockEngine;

	private static int[]? _stockMemory;

	private static int? _stockPowerTdp;

	private static int _stockPowerMaxTemp;

	private static int _engineTop = -1;

	private static int _memTop = -1;

	public const string FanBlockedReason = "روی کارت\u200cهای پولاریس/وگا کنترل\u0650 فن امن نیست: فرمان\u0650 OverdriveN بی\u200cصدا بی\u200cاثر است و مسیر\u0650 Overdrive5 گرچه فن را قفل می\u200cکند، با هیچ فرمانی به حالت\u0650 خودکار برنمی\u200cگردد (فقط ریست\u0650 سیستم آزادش می\u200cکند)";

	private const int RecoverGapSec = 5;

	private static DateTime _lastRecoverUtc = DateTime.MinValue;

	private static bool _collateralCheckedEngine;

	private static bool _collateralCheckedMemory;

	private static int _vddcRungsWritten;

	private static int _memResets;

	private static int _memWrites;

	private static int _writesThisRun;

	internal static bool PowerStockKnown
	{
		get
		{
			int? stockPowerTdp = _stockPowerTdp;
			return stockPowerTdp.HasValue;
		}
	}

	public static bool Ready { get; private set; }

	public static int Flags { get; private set; }

	internal static int WritesThisRun => Volatile.Read(ref _writesThisRun);

	public static bool Init(nint ctx, int adapter)
	{
		_ctx = ctx;
		_adapter = adapter;
		Ready = false;
		try
		{
			nint num = AmdAdlOdn.AllocZeroed(4096);
			int num2;
			int[] ci;
			try
			{
				num2 = AmdAdlOdn.ADL2_OverdriveN_CapabilitiesX2_Get(_ctx, _adapter, num);
				ci = AmdAdlOdn.ReadInts(num, 52);
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
			Rng R(int which)
			{
				int num3 = 2 + 5 * which;
				return new Rng(ci[num3 + 1], ci[num3 + 2], ci[num3 + 3], ci[num3 + 4]);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (num2 != 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPJ());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPj());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			_maxLevels = Math.Clamp(ci[0], 1, 32);
			Flags = ci[1];
			_rEngine = R(0);
			_rMemory = R(1);
			_rVddc = R(2);
			_rPower = R(3);
			_stockEngine = ReadTable(engine: true, 1);
			_stockMemory = ReadTable(engine: false, 1);
			if (_stockEngine == null)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPK());
				return false;
			}
			_engineTop = TopPopulatedLevel(_stockEngine);
			_memTop = ((_stockMemory == null) ? (-1) : TopPopulatedLevel(_stockMemory));
			(int, int)? tuple = ReadPower(1);
			(int, int)? tuple2 = ReadPower(0);
			(_stockPowerTdp, _stockPowerMaxTemp) = PowerStock((Min: _rPower.Min, Max: _rPower.Max, Default: _rPower.Default), tuple);
			if (tuple?.Item1 != _rPower.Default || tuple2?.Item1 != _rPower.Default || _stockPowerTdp != _rPower.Default)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPk());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Min);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Max);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Default);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjl());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPL());
				defaultInterpolatedStringHandler.AppendFormatted(Pct(tuple?.Item1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPl());
				defaultInterpolatedStringHandler.AppendFormatted(Pct(tuple2?.Item1));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPM());
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				int? stockPowerTdp = _stockPowerTdp;
				string text2;
				if (stockPowerTdp.HasValue)
				{
					int valueOrDefault = stockPowerTdp.GetValueOrDefault();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPN());
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPm();
				}
				LogService.Info(text + text2 + TuningConflictService.LogSuffix());
			}
			Ready = true;
			int value = ((_engineTop >= 0) ? RawToMhz(_stockEngine[AmdAdlOdn.LevelField(_engineTop, 0)]) : 0);
			int value2 = ((_engineTop >= 0) ? _stockEngine[AmdAdlOdn.LevelField(_engineTop, 1)] : 0);
			int value3 = ((_memTop >= 0 && _stockMemory != null) ? RawToMhz(_stockMemory[AmdAdlOdn.LevelField(_memTop, 0)]) : 0);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 10);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPn());
			defaultInterpolatedStringHandler.AppendFormatted(_adapter);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPO());
			defaultInterpolatedStringHandler.AppendFormatted(Flags, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPo());
			defaultInterpolatedStringHandler.AppendFormatted(_maxLevels);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPP());
			defaultInterpolatedStringHandler.AppendFormatted(_engineTop);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPp());
			defaultInterpolatedStringHandler.AppendFormatted(_memTop);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPQ());
			defaultInterpolatedStringHandler.AppendFormatted(Pct(_stockPowerTdp));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPq());
			defaultInterpolatedStringHandler.AppendFormatted(Pct(tuple2?.Item1));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPR() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return false;
		}
	}

	private static string Pct(int? v)
	{
		if (v.HasValue)
		{
			int valueOrDefault = v.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
	}

	internal static (int? Tdp, int MaxTemp) PowerStock((int Min, int Max, int Default) caps, (int Tdp, int MaxTemp)? modeDefault)
	{
		return (Tdp: (AmdGpuService.RangeIsOffset(new AmdGpuService.Range(caps.Min, caps.Max, caps.Default)) && caps.Min <= 0 && caps.Max >= 0) ? new int?(caps.Default) : null, MaxTemp: modeDefault?.MaxTemp ?? 0);
	}

	internal static int ClampLadderToTop(int[] table, int engineTop)
	{
		if (engineTop <= 0)
		{
			return 0;
		}
		int num = AmdAdlOdn.LevelField(engineTop, 0);
		int num2 = table[num];
		if (num2 <= 0)
		{
			return 0;
		}
		int num3 = 0;
		for (int i = 0; i < engineTop; i++)
		{
			int num4 = AmdAdlOdn.LevelField(i, 0);
			if (table[num4] > num2)
			{
				table[num4] = num2;
				num3++;
			}
		}
		return num3;
	}

	internal static int ClampVoltagePlateau(int[] table, int engineTop, int targetRaw)
	{
		if (engineTop < 0)
		{
			return 0;
		}
		int num = AmdAdlOdn.LevelField(engineTop, 1);
		if (targetRaw >= table[num])
		{
			table[num] = targetRaw;
			return 1;
		}
		int num2 = 0;
		for (int num3 = engineTop; num3 >= 0; num3--)
		{
			int num4 = AmdAdlOdn.LevelField(num3, 1);
			if (table[num4] <= targetRaw)
			{
				break;
			}
			table[num4] = targetRaw;
			num2++;
		}
		return num2;
	}

	private static int TopPopulatedLevel(int[] t)
	{
		return TopPopulatedLevel(t, _maxLevels);
	}

	internal static int TopPopulatedLevel(int[] t, int maxLevels)
	{
		for (int num = maxLevels - 1; num >= 0; num--)
		{
			if (t[AmdAdlOdn.LevelField(num, 0)] > 0)
			{
				return num;
			}
		}
		return -1;
	}

	private static int[]? ReadTable(bool engine, int mode)
	{
		int[] array = ReadTableOnce(engine, mode);
		if (array != null)
		{
			return array;
		}
		if (!Recover(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPr() + (engine ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byd()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPs()))
		{
			return null;
		}
		return ReadTableOnce(engine, mode);
	}

	private static bool Recover(string what)
	{
		if ((DateTime.UtcNow - _lastRecoverUtc).TotalSeconds < 5.0)
		{
			return false;
		}
		_lastRecoverUtc = DateTime.UtcNow;
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPT() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPt());
		if (AmdGpuService.ReinitAdl())
		{
			return Ready;
		}
		return false;
	}

	private static int[]? ReadTableOnce(bool engine, int mode)
	{
		nint num = AmdAdlOdn.AllocZeroed(8192);
		try
		{
			AmdAdlOdn.PutInt(num, 0, 12 + 16 * _maxLevels);
			AmdAdlOdn.PutInt(num, 1, mode);
			AmdAdlOdn.PutInt(num, 2, _maxLevels);
			if ((engine ? AmdAdlOdn.ADL2_OverdriveN_SystemClocksX2_Get(_ctx, _adapter, num) : AmdAdlOdn.ADL2_OverdriveN_MemoryClocksX2_Get(_ctx, _adapter, num)) != 0)
			{
				return null;
			}
			return AmdAdlOdn.ReadInts(num, 3 + 4 * _maxLevels);
		}
		catch
		{
			return null;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static int WriteTable(bool engine, int mode, int[] values)
	{
		int num = WriteTableOnce(engine, mode, values);
		if (num == 0)
		{
			return num;
		}
		if (!Recover(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPU() + (engine ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byd()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPs()))
		{
			return num;
		}
		return WriteTableOnce(engine, mode, values);
	}

	private static int WriteTableOnce(bool engine, int mode, int[] values)
	{
		int[] array = (engine ? _stockEngine : _stockMemory);
		if (array == null)
		{
			return 0;
		}
		nint num = AmdAdlOdn.AllocZeroed(8192);
		try
		{
			AmdAdlOdn.PutInt(num, 0, 12 + 16 * _maxLevels);
			AmdAdlOdn.PutInt(num, 1, mode);
			AmdAdlOdn.PutInt(num, 2, _maxLevels);
			for (int i = 0; i < _maxLevels; i++)
			{
				int num2 = AmdAdlOdn.LevelField(i, 0);
				AmdAdlOdn.PutInt(num, num2, values[num2]);
				AmdAdlOdn.PutInt(num, num2 + 1, values[num2 + 1]);
				AmdAdlOdn.PutInt(num, num2 + 2, array[num2 + 2]);
				AmdAdlOdn.PutInt(num, num2 + 3, values[num2 + 3]);
			}
			AmdGpuService.ConfigureNativeDebt();
			string name = (engine ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu());
			AmdRestoreDebt.Before(name, ReadDebtDomain(name), CanonicalTable(values, array));
			int num3 = (engine ? AmdAdlOdn.ADL2_OverdriveN_SystemClocksX2_Set(_ctx, _adapter, num) : AmdAdlOdn.ADL2_OverdriveN_MemoryClocksX2_Set(_ctx, _adapter, num));
			if (num3 == 0)
			{
				Interlocked.Increment(ref _writesThisRun);
			}
			AmdRestoreDebt.After(name);
			return num3;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static (int Tdp, int MaxTemp)? ReadPower(int mode)
	{
		nint num = AmdAdlOdn.AllocZeroed(64);
		try
		{
			AmdAdlOdn.PutInt(num, 0, mode);
			if (AmdAdlOdn.ADL2_OverdriveN_PowerLimit_Get(_ctx, _adapter, num) != 0)
			{
				return null;
			}
			return (AmdAdlOdn.GetInt(num, 1), AmdAdlOdn.GetInt(num, 2));
		}
		catch
		{
			return null;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static int WritePower(int mode, int tdp, int maxTemp)
	{
		int num = WritePowerOnce(mode, tdp, maxTemp);
		if (num == 0)
		{
			return num;
		}
		if (!Recover(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPv()))
		{
			return num;
		}
		return WritePowerOnce(mode, tdp, maxTemp);
	}

	private static int WritePowerOnce(int mode, int tdp, int maxTemp)
	{
		nint num = AmdAdlOdn.AllocZeroed(64);
		try
		{
			AmdAdlOdn.PutInt(num, 0, mode);
			AmdAdlOdn.PutInt(num, 1, tdp);
			AmdAdlOdn.PutInt(num, 2, maxTemp);
			AmdGpuService.ConfigureNativeDebt();
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW();
			AmdRestoreDebt.Before(name, ReadDebtDomain(name), new int[2] { tdp, maxTemp });
			int num2 = AmdAdlOdn.ADL2_OverdriveN_PowerLimit_Set(_ctx, _adapter, num);
			if (num2 == 0)
			{
				Interlocked.Increment(ref _writesThisRun);
			}
			AmdRestoreDebt.After(name);
			return num2;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static int RawToMhz(int raw)
	{
		return (raw + 50) / 100;
	}

	private static int MhzToRaw(int mhz)
	{
		return mhz * 100;
	}

	private static int SnapRaw(int raw, Rng r)
	{
		return SnapRaw(raw, r.Min, r.Max, r.Step);
	}

	internal static int SnapRaw(int raw, int min, int max, int step)
	{
		if (step <= 0)
		{
			step = 1;
		}
		return Math.Clamp((int)(Math.Round((double)raw / (double)step) * (double)step), min, max);
	}

	internal static AmdGpuService.Range ClockRange(int rawMin, int rawMax, int stockRaw)
	{
		return new AmdGpuService.Range((rawMin + 99) / 100, rawMax / 100, RawToMhz(stockRaw));
	}

	public static bool Supports(int id)
	{
		return (object)RangeOf(id) != null;
	}

	public static AmdGpuService.Range? RangeOf(int id)
	{
		if (!Ready)
		{
			return null;
		}
		switch (id)
		{
		case 0:
			if (_engineTop < 0 || _rEngine.Max <= _rEngine.Min)
			{
				return null;
			}
			return ClockRange(_rEngine.Min, _rEngine.Max, _stockEngine[AmdAdlOdn.LevelField(_engineTop, 0)]);
		case 37:
			if (_engineTop < 0 || _rVddc.Max <= _rVddc.Min)
			{
				return null;
			}
			return new AmdGpuService.Range(_rVddc.Min, _rVddc.Max, _stockEngine[AmdAdlOdn.LevelField(_engineTop, 1)]);
		case 8:
			if (_memTop < 0 || _stockMemory == null || _rMemory.Max <= _rMemory.Min)
			{
				return null;
			}
			return ClockRange(_rMemory.Min, _rMemory.Max, _stockMemory[AmdAdlOdn.LevelField(_memTop, 0)]);
		case 9:
			if (_rPower.Max <= _rPower.Min)
			{
				return null;
			}
			return new AmdGpuService.Range(_rPower.Min, _rPower.Max, _rPower.Default);
		default:
			return null;
		}
	}

	public static int StepOf(int id)
	{
		return id switch
		{
			0 => Math.Max(1, _rEngine.Step / 100), 
			8 => Math.Max(1, _rMemory.Step / 100), 
			37 => Math.Max(1, _rVddc.Step), 
			9 => Math.Max(1, _rPower.Step), 
			_ => 1, 
		};
	}

	public static int? CurrentOf(int id)
	{
		if (!Ready)
		{
			return null;
		}
		switch (id)
		{
		case 0:
		case 37:
		{
			if (_engineTop < 0)
			{
				return null;
			}
			int[] array2 = ReadTable(engine: true, 0);
			if (array2 == null)
			{
				return null;
			}
			return (id == 0) ? RawToMhz(array2[AmdAdlOdn.LevelField(_engineTop, 0)]) : array2[AmdAdlOdn.LevelField(_engineTop, 1)];
		}
		case 8:
		{
			if (_memTop < 0)
			{
				return null;
			}
			int[] array = ReadTable(engine: false, 0);
			if (array != null)
			{
				return RawToMhz(array[AmdAdlOdn.LevelField(_memTop, 0)]);
			}
			return null;
		}
		case 9:
			return ReadPower(0)?.Tdp;
		default:
			return null;
		}
	}

	public static (bool Ok, string? Error) Set((int id, int val)[] changes)
	{
		if (!Ready)
		{
			return (Ok: false, Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPw());
		}
		(int, int)[] array = changes.Where(delegate((int id, int val) c)
		{
			var (num7, _) = c;
			return (num7 == 0 || num7 == 37) ? true : false;
		}).ToArray();
		(int, int)[] array2 = changes.Where(((int id, int val) c) => c.id == 8).ToArray();
		(int, int)[] array3 = changes.Where(((int id, int val) c) => c.id == 9).ToArray();
		(int, int)[] array4 = changes.Where(((int id, int val) c) => (object)RangeOf(c.id) == null).ToArray();
		if (array4.Length != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNm());
			defaultInterpolatedStringHandler.AppendFormatted(array4[0].Item1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNN());
			return (Ok: false, Error: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (array.Length != 0)
		{
			int[] array5 = ReadTable(engine: true, 0);
			if (array5 == null)
			{
				return (Ok: false, Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPX());
			}
			(int, int)[] array6 = array;
			for (int i = 0; i < array6.Length; i++)
			{
				(int, int) tuple = array6[i];
				int item = tuple.Item1;
				int item2 = tuple.Item2;
				AmdGpuService.Range range = RangeOf(item);
				int num = Math.Clamp(item2, range.Min, range.Max);
				if (item == 0)
				{
					array5[AmdAdlOdn.LevelField(_engineTop, 0)] = SnapRaw(MhzToRaw(num), _rEngine);
					continue;
				}
				int num2 = SnapRaw(num, _rVddc);
				_vddcRungsWritten = ClampVoltagePlateau(array5, _engineTop, num2);
				if (_vddcRungsWritten > 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(87, 4);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPT());
					defaultInterpolatedStringHandler2.AppendFormatted(num2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPx());
					defaultInterpolatedStringHandler2.AppendFormatted(_vddcRungsWritten);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPY());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPy());
					defaultInterpolatedStringHandler2.AppendFormatted(_engineTop - _vddcRungsWritten + 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPZ());
					defaultInterpolatedStringHandler2.AppendFormatted(_engineTop);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPz());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpA());
				}
			}
			int num3 = ClampLadderToTop(array5, _engineTop);
			if (num3 > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(66, 1);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPT());
				defaultInterpolatedStringHandler3.AppendFormatted(num3);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpa());
				LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpB());
			}
			int num4 = WriteTable(engine: true, 3, array5);
			if (num4 != 0)
			{
				return (Ok: false, Error: RcText(num4));
			}
			VerifyCollateralOnce(engine: true);
		}
		if (array2.Length != 0)
		{
			int[] array7 = ReadTable(engine: false, 0);
			if (array7 == null)
			{
				return (Ok: false, Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpb());
			}
			AmdGpuService.Range range2 = RangeOf(8);
			int mhz = Math.Clamp(array2[^1].Item2, range2.Min, range2.Max);
			array7[AmdAdlOdn.LevelField(_memTop, 0)] = SnapRaw(MhzToRaw(mhz), _rMemory);
			int num5 = WriteTable(engine: false, 3, array7);
			if (num5 != 0)
			{
				return (Ok: false, Error: RcText(num5));
			}
			_memWrites++;
			VerifyCollateralOnce(engine: false);
		}
		if (array3.Length != 0)
		{
			AmdGpuService.Range range3 = RangeOf(9);
			int tdp = Math.Clamp(array3[^1].Item2, range3.Min, range3.Max);
			int num6 = WritePower(3, tdp, _stockPowerMaxTemp);
			if (num6 != 0)
			{
				return (Ok: false, Error: RcText(num6));
			}
		}
		return (Ok: true, Error: null);
	}

	public static (bool Ok, string? Error) Reset(int[] ids)
	{
		if (!Ready)
		{
			return (Ok: false, Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPw());
		}
		bool flag = ids.Any((int i) => (uint)i <= 1u);
		bool flag2 = ids.Contains(37);
		bool flag3 = ids.Any((int i) => (i == 8 || i == 14) ? true : false) && _stockMemory != null;
		bool flag4 = ids.Contains(9);
		if ((flag || flag2) && _stockEngine != null)
		{
			int num;
			if (flag && flag2)
			{
				num = WriteTable(engine: true, 2, _stockEngine);
			}
			else
			{
				int[] array = ReadTable(engine: true, 0);
				if (array == null)
				{
					return (Ok: false, Error: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPX());
				}
				int field = ((!flag) ? 1 : 0);
				for (int j = 0; j < _maxLevels; j++)
				{
					int num2 = AmdAdlOdn.LevelField(j, field);
					array[num2] = _stockEngine[num2];
				}
				num = WriteTable(engine: true, 3, array);
			}
			if (num != 0)
			{
				return (Ok: false, Error: RcText(num));
			}
		}
		if (flag3)
		{
			int num3 = WriteTable(engine: false, 2, _stockMemory);
			if (num3 != 0)
			{
				return (Ok: false, Error: RcText(num3));
			}
			_memResets++;
		}
		if (flag4)
		{
			int? stockPowerTdp = _stockPowerTdp;
			if (stockPowerTdp.HasValue)
			{
				int valueOrDefault = stockPowerTdp.GetValueOrDefault();
				int num4 = WritePower(2, valueOrDefault, _stockPowerMaxTemp);
				if (num4 != 0)
				{
					return (Ok: false, Error: RcText(num4));
				}
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(168, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpC());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Min);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Max);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
				defaultInterpolatedStringHandler.AppendFormatted(_rPower.Default);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpc());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpD());
				defaultInterpolatedStringHandler.AppendFormatted(Pct(ReadPower(1)?.Tdp));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpd());
				defaultInterpolatedStringHandler.AppendFormatted(Pct(ReadPower(0)?.Tdp));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpE());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		return (Ok: true, Error: null);
	}

	private static string RcText(int rc)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNo() + AmdGpuService.AdlErrText(rc) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
	}

	private static void VerifyCollateralOnce(bool engine)
	{
		if (engine ? _collateralCheckedEngine : _collateralCheckedMemory)
		{
			return;
		}
		if (engine)
		{
			_collateralCheckedEngine = true;
		}
		else
		{
			_collateralCheckedMemory = true;
		}
		int[] array = (engine ? _stockEngine : _stockMemory);
		int[] array2 = ReadTable(engine, 0);
		if (array != null && array2 != null)
		{
			int top = (engine ? _engineTop : _memTop);
			List<string> list = CollateralDiff(array2, array, _maxLevels, top, engine ? _vddcRungsWritten : 0);
			if (list.Count > 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpe() + (engine ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpF()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpG() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list.Take(6)));
			}
			else
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpe() + (engine ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpF()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpg());
			}
		}
	}

	internal static List<string> CollateralDiff(int[] now, int[] stock, int maxLevels, int top, int vddcRungs)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < maxLevels; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				bool flag = i == top;
				if (flag)
				{
					flag = (uint)j <= 1u;
				}
				if (!flag && (j != 1 || i > top || i <= top - vddcRungs) && j != 2)
				{
					int num = AmdAdlOdn.LevelField(i, j);
					if (now[num] != stock[num])
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJC());
						defaultInterpolatedStringHandler.AppendFormatted(i);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpH());
						defaultInterpolatedStringHandler.AppendFormatted(j);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dph());
						defaultInterpolatedStringHandler.AppendFormatted(now[num]);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CoS());
						defaultInterpolatedStringHandler.AppendFormatted(stock[num]);
						list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
		}
		return list;
	}

	public static AmdGpuService.Sensors? ReadSensors()
	{
		if (!Ready)
		{
			return null;
		}
		try
		{
			int coreMhz = 0;
			int memMhz = 0;
			int coreMv = 0;
			int usagePct = 0;
			nint num = AmdAdlOdn.AllocZeroed(256);
			try
			{
				if (AmdAdlOdn.ADL2_OverdriveN_PerformanceStatus_Get(_ctx, _adapter, num) == 0)
				{
					int[] array = AmdAdlOdn.ReadInts(num, 18);
					coreMhz = RawToMhz(array[0]);
					memMhz = RawToMhz(array[1]);
					usagePct = array[6];
					coreMv = array[16];
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
			int edgeC = 0;
			if (AmdAdlOdn.ADL2_OverdriveN_Temperature_Get(_ctx, _adapter, 0, out var temperature) == 0)
			{
				edgeC = (temperature + 500) / 1000;
			}
			int fanPct = ReadOd5Fan(1);
			int fanRpm = ReadOd5Fan(2);
			int powerW = 0;
			if (AmdAdlOdn.ADL2_Overdrive6_CurrentPower_Get(_ctx, _adapter, 0, out var power) == 0)
			{
				powerW = Q8ToWatt(power);
			}
			return new AmdGpuService.Sensors(coreMhz, memMhz, edgeC, null, fanRpm, fanPct, coreMv, powerW, usagePct);
		}
		catch
		{
			return null;
		}
	}

	private static int ReadOd5Fan(int speedType)
	{
		nint num = AmdAdlOdn.AllocZeroed(64);
		try
		{
			AmdAdlOdn.PutInt(num, 0, 20);
			AmdAdlOdn.PutInt(num, 1, speedType);
			return (AmdAdlOdn.ADL2_Overdrive5_FanSpeed_Get(_ctx, _adapter, 0, num) == 0) ? AmdAdlOdn.GetInt(num, 2) : 0;
		}
		catch
		{
			return 0;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static int Q8ToWatt(int raw)
	{
		if (raw <= 0)
		{
			return 0;
		}
		return (raw + 128) / 256;
	}

	public static (bool Ok, List<string> Lines) SelfTest()
	{
		List<string> lines = new List<string>();
		bool ok = true;
		(int, int)[] array17 = new(int, int)[8]
		{
			(30000, 750),
			(60000, 769),
			(90000, 918),
			(102000, 1012),
			(104000, 1031),
			(106000, 1050),
			(108000, 1068),
			(112500, 1118)
		};
		int[] array18 = Table(array17);
		int[] array19 = Table(new(int, int)[3]
		{
			(40000, 750),
			(100000, 900),
			(210000, 950)
		});
		lines.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpI());
		lines.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpi(), TopPopulatedLevel(array18, 8), 7);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpJ(), TopPopulatedLevel(array19, 8), 2);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpj(), FormatMemTable(array19, 8), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpK());
		int[] array20 = Table(new(int, int)[8]
		{
			(30000, 750),
			(60000, 769),
			(90000, 918),
			(116700, 1012),
			(123900, 1031),
			(128200, 1050),
			(132600, 1068),
			(136600, 1118)
		});
		array20[AmdAdlOdn.LevelField(7, 0)] = 123700;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpk(), ClampLadderToTop(array20, 7), 3);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpL(), array20[AmdAdlOdn.LevelField(4, 0)], 123700);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpl(), array20[AmdAdlOdn.LevelField(3, 0)], 116700);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpM(), array20[AmdAdlOdn.LevelField(6, 1)], 1068);
		int[] array21 = Table(new(int, int)[8]
		{
			(30000, 750),
			(60000, 769),
			(90000, 918),
			(116700, 1012),
			(123900, 1031),
			(128200, 1050),
			(132600, 1068),
			(121500, 1118)
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpm(), ClampLadderToTop(array21, 7), 3);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpN(), array21[AmdAdlOdn.LevelField(7, 0)], 121500);
		int[] table = Table(new(int, int)[8]
		{
			(30000, 750),
			(60000, 769),
			(90000, 918),
			(102000, 1012),
			(104000, 1031),
			(106000, 1050),
			(108000, 1068),
			(117500, 1118)
		});
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpn(), ClampLadderToTop(table, 7), 0);
		AmdGpuService.Range range = ClockRange(30000, 200000, array18[AmdAdlOdn.LevelField(7, 0)]);
		AmdGpuService.Range range2 = ClockRange(195000, 225000, array19[AmdAdlOdn.LevelField(2, 0)]);
		AmdGpuService.Range range3 = new AmdGpuService.Range(750, 1200, array18[AmdAdlOdn.LevelField(7, 1)]);
		AmdGpuService.Range rPow = new AmdGpuService.Range(-50, 50, 0);
		string value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpO();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
		defaultInterpolatedStringHandler.AppendFormatted(range.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(range.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
		defaultInterpolatedStringHandler.AppendFormatted(range.Default);
		Check(value2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpo());
		string value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpP();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
		defaultInterpolatedStringHandler.AppendFormatted(range2.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(range2.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
		defaultInterpolatedStringHandler.AppendFormatted(range2.Default);
		Check(value3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpp());
		string value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpQ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
		defaultInterpolatedStringHandler.AppendFormatted(range3.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(range3.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
		defaultInterpolatedStringHandler.AppendFormatted(range3.Default);
		Check(value4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpq());
		string value5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpR();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
		defaultInterpolatedStringHandler.AppendFormatted(rPow.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(rPow.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgu());
		defaultInterpolatedStringHandler.AppendFormatted(rPow.Default);
		Check(value5, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpr());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpS(), range2.Default >= range2.Min && range2.Default <= range2.Max, true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dps(), 400 >= range2.Min && 400 <= range2.Max, false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpT(), AmdGpuService.RangeIsOffset(range), false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpt(), AmdGpuService.RangeIsOffset(range2), false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpU(), AmdGpuService.RangeIsOffset(range3), false);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpu(), AmdGpuService.RangeIsOffset(rPow), true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpV(), AmdGpuService.MinDelta(range3), -368);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpv(), AmdGpuService.MaxDelta(range3), 82);
		string value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpW();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.MinDelta(rPow));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.MaxDelta(rPow));
		Check(value6, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpw());
		int num = SnapRaw(MhzToRaw(AmdGpuService.RawFromDelta(range, -50)), 30000, 200000, 500);
		int num2 = SnapRaw(MhzToRaw(AmdGpuService.RawFromDelta(range2, -50)), 195000, 225000, 500);
		int num3 = SnapRaw(AmdGpuService.RawFromDelta(range3, -10), 750, 1200, 1);
		int num4 = AmdGpuService.RawFromDelta(rPow, -5);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpX(), num, 107500);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpx(), num2, 205000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpY(), num3, 1108);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpy(), num4, -5);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DpZ(), SnapRaw(107300, 30000, 200000, 500), 107500);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dpz(), SnapRaw(999999, 30000, 200000, 500), 200000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQA(), SnapRaw(1, 30000, 200000, 500), 30000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQa(), Math.Max(0, 4) < 5, true);
		(int powMin, int powMax, int powDef) capsPow = (powMin: -50, powMax: 50, powDef: 0);
		int[] array22 = new int[7] { 10, 20, 50, -20, -25, -32, -39 };
		foreach (int num5 in array22)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQB());
			defaultInterpolatedStringHandler.AppendFormatted(num5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQb());
			Check(defaultInterpolatedStringHandler.ToStringAndClear(), PowerStock(capsPow, (num5, 90)).Tdp, 0);
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQC(), PowerStock(capsPow, (20, 90)).MaxTemp, 90);
		string value7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQc();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(PowerStock(capsPow, null).Tdp);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(PowerStock(capsPow, null).MaxTemp);
		Check(value7, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQD());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQd(), PowerStock(capsPow, (50, 90)).Tdp == rPow.Default && AmdGpuService.RangeIsOffset(rPow), true);
		string value8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQE();
		int? item = PowerStock((Min: -50, Max: 50, Default: 40000), (0, 90)).Tdp;
		Check(value8, !item.HasValue, true);
		string value9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQe();
		item = PowerStock((Min: 0, Max: 100, Default: 0), (0, 90)).Tdp;
		Check(value9, !item.HasValue, true);
		string value10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQF();
		item = PowerStock((Min: -50, Max: -10, Default: 0), (0, 90)).Tdp;
		Check(value10, !item.HasValue, true);
		string text = ResetLine(((int Min, int Max, int Default) caps, (int Tdp, int MaxTemp)? md) => md?.Tdp ?? caps.Default);
		string obj2 = ResetLine(((int Min, int Max, int Default) caps, (int Tdp, int MaxTemp)? md) => PowerStock(caps, md).Tdp);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQf(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQG()), true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQg(), obj2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		(int, int)[] fieldRows = new(int, int)[8]
		{
			(30000, 750),
			(60000, 769),
			(90000, 868),
			(114500, 1075),
			(121500, 1150),
			(125700, 1150),
			(130000, 1150),
			(136600, 1150)
		};
		int[] array23 = Field();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQH(), ClampVoltagePlateau(array23, 7, 1120), 4);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQh(), Col(array23), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQI());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQi(), Mv(array23, 3), 1075);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQJ(), Col(TopOnly(1120)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQj());
		int[] array24 = Field();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQK(), ClampVoltagePlateau(array24, 7, 1030), 5);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQk(), Mv(array24, 3), 1030);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQL(), Mv(array24, 2), 868);
		int[] array25 = Field();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQl(), ClampVoltagePlateau(array25, 7, 860), 6);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQM(), Mv(array25, 2), 860);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQm(), Mv(array25, 1), 769);
		int[] array26 = Field();
		array26[AmdAdlOdn.LevelField(5, 1)] = 1000;
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQN(), ClampVoltagePlateau(array26, 7, 1120), 2);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQn(), Mv(array26, 5), 1000);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQO(), ClampVoltagePlateau(Field(), 7, 1120), 4);
		int[] array27 = Field();
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQo(), ClampVoltagePlateau(array27, 7, 1180), 1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQP(), Col(array27), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQp());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQQ(), ClampVoltagePlateau(Field(), 7, 1120), 4);
		bool flag = true;
		bool flag2 = true;
		for (int j = 15; j <= 120; j += 15)
		{
			int[] array28 = Field();
			ClampVoltagePlateau(array28, 7, 1150 - j);
			if (!NonDecreasing(array28))
			{
				flag = false;
			}
			if (!NonDecreasing(TopOnly(1150 - j)))
			{
				flag2 = false;
			}
		}
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQq(), flag, true);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQR(), flag2, false);
		string value11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQr();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Mv(TopOnly(1135), 7));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQS());
		defaultInterpolatedStringHandler.AppendFormatted(Mv(TopOnly(1135), 6));
		Check(value11, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQs());
		int[] stock = Field();
		int[] array29 = Field();
		int vddcRungs = ClampVoltagePlateau(array29, 7, 1120);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQT(), CollateralDiff(array29, stock, 8, 7, vddcRungs).Count, 0);
		int[] array30 = Field();
		ClampVoltagePlateau(array30, 7, 1120);
		array30[AmdAdlOdn.LevelField(3, 1)] = 1030;
		List<string> list = CollateralDiff(array30, stock, 8, 7, vddcRungs);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQt(), list.Count, 1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQU(), (list.Count == 1) ? list[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQu());
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQV(), CollateralDiff(array29, stock, 8, 7, 0).Count, 3);
		int[] array31 = Table(array17);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQv(), ClampVoltagePlateau(array31, 7, 1088), 1);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQW(), Mv(array31, 6), 1068);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQw(), ClampVoltagePlateau(Table(array17), 7, 1058), 2);
		Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQX(), ClampVoltagePlateau(Field(), 7, 1120), 4);
		lines.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		lines.Add(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQY() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQx());
		return (Ok: ok, Lines: lines);
		void Check(string value, object obj, object want)
		{
			bool flag3 = object.Equals(obj?.ToString(), want?.ToString());
			if (!flag3)
			{
				ok = false;
			}
			List<string> list2 = lines;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(13, 4);
			defaultInterpolatedStringHandler2.AppendFormatted(flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler2.AppendFormatted<string>(value, -46);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayV());
			defaultInterpolatedStringHandler2.AppendFormatted<object>(obj);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayv());
			defaultInterpolatedStringHandler2.AppendFormatted<object>(want);
			list2.Add(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		static string Col(int[] t)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL(), new int[4] { 4, 5, 6, 7 }.Select((int level) => Mv(t, level)));
		}
		int[] Field()
		{
			return Table(fieldRows);
		}
		static int Mv(int[] t, int level)
		{
			return t[AmdAdlOdn.LevelField(level, 1)];
		}
		static bool NonDecreasing(int[] t)
		{
			for (int k = 1; k <= 7; k++)
			{
				if (Mv(t, k) < Mv(t, k - 1))
				{
					return false;
				}
			}
			return true;
		}
		string ResetLine(Func<(int Min, int Max, int Default), (int Tdp, int MaxTemp)?, int?> rule)
		{
			int item2 = 0;
			rule(capsPow, (item2, 90));
			item2 = 50;
			int? num6 = rule(capsPow, (item2, 90));
			if (num6.HasValue)
			{
				item2 = num6.GetValueOrDefault();
			}
			if (!AmdGpuService.Landed(rPow.Default, item2, 0))
			{
				return AmdGpuService.NotLandedLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQZ(), 9, rPow.Default, item2, 0);
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		static int[] Table((int clk, int mv)[] array16)
		{
			int[] array33 = new int[35];
			for (int l = 0; l < array16.Length; l++)
			{
				array33[AmdAdlOdn.LevelField(l, 0)] = array16[l].clk;
				array33[AmdAdlOdn.LevelField(l, 1)] = array16[l].mv;
				array33[AmdAdlOdn.LevelField(l, 2)] = 1;
			}
			return array33;
		}
		int[] TopOnly(int targetRaw)
		{
			int[] array32 = Field();
			array32[AmdAdlOdn.LevelField(7, 1)] = targetRaw;
			return array32;
		}
	}

	internal static (int TopMv, int TopMhz, int PrevMhz)? MemTopState()
	{
		if (!Ready || _stockMemory == null || _memTop < 0)
		{
			return null;
		}
		int num = _stockMemory[AmdAdlOdn.LevelField(_memTop, 1)];
		int num2 = RawToMhz(_stockMemory[AmdAdlOdn.LevelField(_memTop, 0)]);
		int item = ((_memTop >= 1) ? RawToMhz(_stockMemory[AmdAdlOdn.LevelField(_memTop - 1, 0)]) : 0);
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		return (num, num2, item);
	}

	internal static string FormatMemTable(int[] t, int maxLevels)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < maxLevels; i++)
		{
			int num = AmdAdlOdn.LevelField(i, 0);
			if (num + 1 < t.Length && t[num] > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJC());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(RawToMhz(t[num]));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
				defaultInterpolatedStringHandler.AppendFormatted(t[num + 1]);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
				list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (list.Count != 0)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), list);
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CJe();
	}

	private static bool SameMemTable(int[] a, int[] b, int maxLevels)
	{
		for (int i = 0; i < maxLevels; i++)
		{
			int num = AmdAdlOdn.LevelField(i, 0);
			if (num + 1 >= a.Length || num + 1 >= b.Length)
			{
				return false;
			}
			if (a[num] != b[num] || a[num + 1] != b[num + 1])
			{
				return false;
			}
		}
		return true;
	}

	internal static string? MemoryTableText(int mode)
	{
		if (Ready)
		{
			int[] array = ReadTableOnce(engine: false, mode);
			if (array != null)
			{
				return FormatMemTable(array, _maxLevels);
			}
		}
		return null;
	}

	internal static (int Resets, int Writes) MemoryWriteCounts()
	{
		return (Resets: _memResets, Writes: _memWrites);
	}

	public static IEnumerable<string> Dump()
	{
		if (!Ready)
		{
			yield break;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTD());
		defaultInterpolatedStringHandler.AppendFormatted(Flags, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPo());
		defaultInterpolatedStringHandler.AppendFormatted(_maxLevels);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTd());
		defaultInterpolatedStringHandler.AppendFormatted(_engineTop);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTE());
		defaultInterpolatedStringHandler.AppendFormatted(_memTop);
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTe());
		defaultInterpolatedStringHandler.AppendFormatted(_rEngine.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(_rEngine.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyW());
		defaultInterpolatedStringHandler.AppendFormatted(_rEngine.Step);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTf());
		defaultInterpolatedStringHandler.AppendFormatted(_rMemory.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(_rMemory.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CyW());
		defaultInterpolatedStringHandler.AppendFormatted(_rMemory.Step);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTG());
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTg());
		defaultInterpolatedStringHandler.AppendFormatted(_rVddc.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(_rVddc.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTH());
		defaultInterpolatedStringHandler.AppendFormatted(_rPower.Min);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
		defaultInterpolatedStringHandler.AppendFormatted(_rPower.Max);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTh());
		defaultInterpolatedStringHandler.AppendFormatted(_rPower.Default);
		yield return defaultInterpolatedStringHandler.ToStringAndClear();
		if (_stockEngine != null)
		{
			for (int j = 0; j < _maxLevels; j++)
			{
				int num = AmdAdlOdn.LevelField(j, 0);
				if (_stockEngine[num] > 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTI());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpH());
					defaultInterpolatedStringHandler.AppendFormatted(RawToMhz(_stockEngine[num]));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendFormatted(_stockEngine[num + 1]);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTi());
					yield return defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
		}
		if (_stockMemory != null)
		{
			for (int j = 0; j < _maxLevels; j++)
			{
				int num2 = AmdAdlOdn.LevelField(j, 0);
				if (_stockMemory[num2] > 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTJ());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpH());
					defaultInterpolatedStringHandler.AppendFormatted(RawToMhz(_stockMemory[num2]));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WE());
					defaultInterpolatedStringHandler.AppendFormatted(_stockMemory[num2 + 1]);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTi());
					yield return defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
		}
		if (_stockMemory != null)
		{
			int[] array = ReadTableOnce(engine: false, 0);
			int[] defNow = ReadTableOnce(engine: false, 1);
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTj() + ((array == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT() : (FormatMemTable(array, _maxLevels) + (SameMemTable(array, _stockMemory, _maxLevels) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTk() + ((defNow == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dHT() : (FormatMemTable(defNow, _maxLevels) + (SameMemTable(defNow, _stockMemory, _maxLevels) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTL());
			defaultInterpolatedStringHandler.AppendFormatted(_memResets);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTl());
			defaultInterpolatedStringHandler.AppendFormatted(_memWrites);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTM());
			yield return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTm();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTN();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTn();
	}

	private static int[] CanonicalTable(int[] values, int[] stock)
	{
		if (values.Length != 3 + 4 * _maxLevels || stock.Length != values.Length)
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DQy());
		}
		int[] array = (int[])values.Clone();
		array[0] = (array[1] = 0);
		array[2] = _maxLevels;
		for (int i = 0; i < _maxLevels; i++)
		{
			array[AmdAdlOdn.LevelField(i, 2)] = stock[AmdAdlOdn.LevelField(i, 2)];
		}
		return array;
	}

	internal static string DebtCapabilities(string name)
	{
		object obj;
		if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV())
		{
			int[] stockEngine = _stockEngine;
			if (stockEngine != null)
			{
				obj = new
				{
					_maxLevels = _maxLevels,
					Stock = stockEngine,
					_rEngine = _rEngine,
					_rVddc = _rVddc
				};
				goto IL_0081;
			}
		}
		if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu())
		{
			int[] stockMemory = _stockMemory;
			if (stockMemory != null)
			{
				obj = new
				{
					_maxLevels = _maxLevels,
					Stock = stockMemory,
					_rMemory = _rMemory,
					_rVddc = _rVddc
				};
				goto IL_0081;
			}
		}
		obj = ((name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW()) ? new { _rPower, _stockPowerTdp, _stockPowerMaxTemp } : null);
		goto IL_0081;
		IL_0081:
		object obj2 = obj;
		if (obj2 != null)
		{
			return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(obj2, AmdIoSession.Json))));
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	internal static int[]? ReadDebtDomain(string name)
	{
		if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW())
		{
			(int, int)? tuple = ReadPower(0);
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				return new int[2] { valueOrDefault.Item1, valueOrDefault.Item2 };
			}
			return null;
		}
		bool flag = name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV();
		if (!flag && name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu())
		{
			return null;
		}
		int[] array = (flag ? _stockEngine : _stockMemory);
		int[] array2 = ReadTableOnce(flag, 0);
		if (array2 == null || array == null)
		{
			return null;
		}
		return CanonicalTable(array2, array);
	}

	internal static AmdRestoreDebt.ResetSettlement? ProjectResetSettlement(AmdRestoreDebt.Domain domain, int[] now, int[] ids)
	{
		if (domain.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW())
		{
			if (ids.Contains(9))
			{
				int? stockPowerTdp = _stockPowerTdp;
				if (stockPowerTdp.HasValue)
				{
					int valueOrDefault = stockPowerTdp.GetValueOrDefault();
					if (now.Length == 2 && now[0] == valueOrDefault && now[1] == _stockPowerMaxTemp)
					{
						return new AmdRestoreDebt.ResetSettlement((int[])now.Clone(), new int[1] { 9 });
					}
				}
			}
			return null;
		}
		if (domain.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu())
		{
			if (ids.Contains(8) || ids.Contains(14))
			{
				int[] stockMemory = _stockMemory;
				if (stockMemory != null && now.AsSpan().SequenceEqual(CanonicalTable(stockMemory, stockMemory)))
				{
					return new AmdRestoreDebt.ResetSettlement((int[])now.Clone(), new int[1] { 8 });
				}
			}
			return null;
		}
		if (!(domain.Name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV()))
		{
			int[] stockEngine = _stockEngine;
			if (stockEngine != null && domain.Original.Length == now.Length && domain.BeforeCurrent.Length == now.Length && now.Length == stockEngine.Length)
			{
				bool flag = ids.Contains(0) || ids.Contains(1);
				bool flag2 = ids.Contains(37);
				if (!flag && !flag2)
				{
					return null;
				}
				int[] array = (int[])domain.Original.Clone();
				for (int i = 0; i < _maxLevels; i++)
				{
					int num;
					int num2 = (num = AmdAdlOdn.LevelField(i, 0));
					int num3 = num2 + 1;
					int num4 = num2 + 3;
					if (now[num] != (flag ? stockEngine[num] : domain.BeforeCurrent[num]) || now[num3] != (flag2 ? stockEngine[num3] : domain.BeforeCurrent[num3]) || now[num4] != ((flag && flag2) ? stockEngine[num4] : domain.BeforeCurrent[num4]))
					{
						return null;
					}
					if (flag)
					{
						array[num] = now[num];
					}
					if (flag2)
					{
						array[num3] = now[num3];
					}
					if (flag && flag2)
					{
						array[num4] = now[num4];
					}
				}
				int[] ledgerIds = ids.Where((int x) => x == 0 || x == 1 || x == 37).ToArray();
				return new AmdRestoreDebt.ResetSettlement(array, ledgerIds);
			}
		}
		return null;
	}

	internal static bool RestoreDebtDomain(string name, int[] values)
	{
		if (name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPW())
		{
			if (values.Length == 2 && values[0] >= _rPower.Min && values[0] <= _rPower.Max)
			{
				return WritePowerOnce(3, values[0], values[1]) == 0;
			}
			return false;
		}
		bool flag = name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPV();
		if ((!flag && name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPu()) || values.Length != 3 + 4 * _maxLevels)
		{
			return false;
		}
		int[] array = (flag ? _stockEngine : _stockMemory);
		bool flag2 = array != null && values.AsSpan().SequenceEqual(CanonicalTable(array, array));
		return WriteTableOnce(flag, flag2 ? 2 : 3, values) == 0;
	}
}
