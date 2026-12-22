using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ONYX.App.Testing;

internal static class LadderOracle
{
	internal enum TuneLevel
	{
		MaxStability = 1,
		Normal,
		SiliconLottery
	}

	internal const int BoostBinKhz = 15000;

	internal const int LevelClockGapBins = 3;

	internal const TuneLevel LevelDefault = TuneLevel.SiliconLottery;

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

	private static double LevelScale(int level)
	{
		return (int)NormalizeLevel(level) switch
		{
			2 => 0.8, 
			1 => 0.6, 
			_ => 1.0, 
		};
	}

	internal static bool AmdEngineTableWriteAllowed(int level, bool isOverdriveN)
	{
		if (isOverdriveN)
		{
			return NormalizeLevel(level) != TuneLevel.MaxStability;
		}
		return true;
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
		int item = ((l3UvOffKhz > 0) ? (num4 ?? Math.Max(num3, LevelClockValueKhz(num, l3UvOffKhz, clockGridKhz))) : 0);
		int item2 = ((l3AmdUvMv < 0) ? Math.Min(0, l3AmdUvMv + num2 * 15) : 0);
		int num5 = l3McOffKhz;
		int num6 = l3McLockMhz;
		if (num5 > 0 && num6 > 0)
		{
			num5 = LevelClockValueKhz(num, l3McOffKhz, clockGridKhz);
			int num7 = (l3McOffKhz - num5) / 1000;
			num6 = Math.Max(l3McLockMhz / 2, l3McLockMhz - num7);
		}
		return (CoreKhz: num3, UvOffKhz: item, AmdUvMv: item2, McLockMhz: num6, McOffKhz: num5);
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
}
