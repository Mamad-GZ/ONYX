using System;

namespace ONYX.App.Services;

internal static class VramDebt
{
	internal const string UnitAmdRaw = "amd-raw";

	internal const string UnitNvKhz = "nv-khz";

	internal static VramDebtVerdict Judge(int? confirmedRaw, int? attemptRaw, string debtCard, string debtUnit, string nowCard, string nowUnit, int? cardRaw, int tol, out int owedRaw)
	{
		owedRaw = 0;
		if (!confirmedRaw.HasValue && !attemptRaw.HasValue)
		{
			return VramDebtVerdict.None;
		}
		if (!string.Equals(debtUnit, nowUnit, StringComparison.Ordinal))
		{
			return VramDebtVerdict.None;
		}
		if (debtCard.Length > 0 && nowCard.Length > 0 && !string.Equals(debtCard, nowCard, StringComparison.OrdinalIgnoreCase))
		{
			return VramDebtVerdict.None;
		}
		if (cardRaw.HasValue)
		{
			int valueOrDefault = cardRaw.GetValueOrDefault();
			if (confirmedRaw.HasValue)
			{
				int valueOrDefault2 = confirmedRaw.GetValueOrDefault();
				if (Math.Abs(valueOrDefault - valueOrDefault2) <= tol)
				{
					owedRaw = valueOrDefault2;
					return VramDebtVerdict.Owed;
				}
			}
			if (attemptRaw.HasValue)
			{
				int valueOrDefault3 = attemptRaw.GetValueOrDefault();
				if (Math.Abs(valueOrDefault - valueOrDefault3) <= tol)
				{
					owedRaw = valueOrDefault3;
					return VramDebtVerdict.Owed;
				}
			}
			return VramDebtVerdict.Settled;
		}
		return VramDebtVerdict.Unreadable;
	}
}
