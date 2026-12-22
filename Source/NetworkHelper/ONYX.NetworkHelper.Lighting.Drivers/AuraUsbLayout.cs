using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed record AuraUsbLayout(AuraUsbGen Gen, int Onboard, int Rgb12v, int ArgbHeaders)
{
	public int FixedLeds
	{
		get
		{
			if (Gen != AuraUsbGen.B)
			{
				return 0;
			}
			return Onboard + Rgb12v;
		}
	}

	public IReadOnlyList<int>? HeaderLeds { get; init; }

	internal double? OnboardFreeWaveStepDegrees { get; init; }

	internal bool BoundedDirectRefresh { get; init; }

	internal AsusAuraUsbDarkProfile? DarkProfile { get; init; }

	internal string DarkCompatibility { get; init; } = "identity_unverified";

	public int EntryChannelCount
	{
		get
		{
			if (Gen != AuraUsbGen.B)
			{
				return ArgbHeaders;
			}
			return ArgbHeaders + 1;
		}
	}

	public int SlotCount
	{
		get
		{
			if (Gen != AuraUsbGen.B)
			{
				return 0;
			}
			return FixedLeds + ArgbHeaders;
		}
	}

	public const byte FixedDirectChannel = 4;

	public const int MaxHeaderLeds = 120;

	public int HeaderLedCount(int header)
	{
		IReadOnlyList<int> headerLeds = HeaderLeds;
		if (headerLeds == null || header < 0 || header >= headerLeds.Count)
		{
			return 60;
		}
		return headerLeds[header];
	}

	public int DirectChannelLength(int dirCh)
	{
		if (Gen == AuraUsbGen.B && dirCh == 4)
		{
			if (FixedLeds <= 0)
			{
				return -1;
			}
			return FixedLeds;
		}
		if (dirCh < 0 || dirCh >= ArgbHeaders)
		{
			return -1;
		}
		return HeaderLedCount(dirCh);
	}

	public string Counts()
	{
		if (Gen != AuraUsbGen.B)
		{
			return "argb " + ArgbHeaders;
		}
		return "onboard " + Onboard + " 12v " + Rgb12v + " fixed " + FixedLeds + " argb " + ArgbHeaders;
	}
}
