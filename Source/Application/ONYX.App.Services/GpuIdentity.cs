using System;
using System.Globalization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuIdentity
{
	internal enum FanScanAct
	{
		Keep,
		Rekey,
		Invalidate
	}

	internal static readonly DateTime PinnedBenchSinceUtc = new DateTime(2026, 8, 19, 0, 0, 0, DateTimeKind.Utc);

	internal const string BenchV10 = "bench-2048mix-v10";

	internal const string BenchV11 = "bench-2048mix-v11";

	private static string[] Parts(string? sig)
	{
		return (sig ?? string.Empty).Split('|');
	}

	internal static string Card(string? sig)
	{
		return Parts(sig)[0].Trim();
	}

	internal static bool CardKnown(string? card)
	{
		bool flag = !string.IsNullOrWhiteSpace(card);
		if (flag)
		{
			flag = (uint)(GpuInfo.VendorFromName(card) - 1) <= 1u;
		}
		return flag;
	}

	internal static bool DriverKnown(string? driver)
	{
		if (!string.IsNullOrWhiteSpace(driver))
		{
			return !driver.Trim().StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfb(), StringComparison.Ordinal);
		}
		return false;
	}

	internal static bool Known(string? sig)
	{
		string[] array = Parts(sig);
		if (array.Length >= 2 && CardKnown(array[0].Trim()))
		{
			return DriverKnown(array[1].Trim());
		}
		return false;
	}

	internal static bool SameCard(string? a, string? b)
	{
		if (Known(a) && Known(b))
		{
			return string.Equals(Card(a), Card(b), StringComparison.Ordinal);
		}
		return false;
	}

	internal static bool StandIn(string? stored, string? current)
	{
		if (Known(stored) && Known(current) && !SameCard(stored, current) && GpuInfo.LooksDiscreteName(Card(stored)))
		{
			return !GpuInfo.LooksDiscreteName(Card(current));
		}
		return false;
	}

	internal static bool MemoryApplies(string? stored, string? current, bool currentKnown)
	{
		if (currentKnown && Known(stored) && !SameCard(stored, current))
		{
			return StandIn(stored, current);
		}
		return true;
	}

	internal static bool ShouldRekey(string? stored, string? current, bool currentKnown)
	{
		if (currentKnown && !string.Equals(stored, current, StringComparison.Ordinal))
		{
			if (Known(stored))
			{
				return SameCard(stored, current);
			}
			return true;
		}
		return false;
	}

	internal static string MemoryKey(string current, bool currentKnown, string? attemptSig, params string?[] fallbacks)
	{
		if (Known(attemptSig))
		{
			return attemptSig;
		}
		if (currentKnown)
		{
			return current;
		}
		foreach (string text in fallbacks)
		{
			if (Known(text))
			{
				return text;
			}
		}
		return current;
	}

	internal static bool BenchEquivalent(string storedBench, string currentBench, string? validatedUtc)
	{
		if (storedBench == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfC() && currentBench == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfc())
		{
			return true;
		}
		if (storedBench != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfc() || currentBench != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfC())
		{
			return false;
		}
		DateTime? dateTime = ParseUtc(validatedUtc);
		if (dateTime.HasValue)
		{
			return dateTime.GetValueOrDefault() >= PinnedBenchSinceUtc;
		}
		return false;
	}

	internal static DateTime? ParseUtc(string? iso)
	{
		if (string.IsNullOrWhiteSpace(iso) || !DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return null;
		}
		return result;
	}

	internal static (FanScanAct Act, string Why) JudgeFanScan(string? stored, string? current, bool currentKnown)
	{
		if (string.IsNullOrEmpty(stored))
		{
			return (Act: FanScanAct.Keep, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDS());
		}
		if (!currentKnown)
		{
			return (Act: FanScanAct.Keep, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAe());
		}
		if (!Known(stored))
		{
			return (Act: FanScanAct.Invalidate, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAn());
		}
		if (StandIn(stored, current))
		{
			return (Act: FanScanAct.Keep, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaI());
		}
		if (!SameCard(stored, current))
		{
			return (Act: FanScanAct.Invalidate, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Baf());
		}
		if (!string.Equals(stored, current, StringComparison.Ordinal))
		{
			return (Act: FanScanAct.Rekey, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BaD());
		}
		return (Act: FanScanAct.Keep, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO());
	}
}
