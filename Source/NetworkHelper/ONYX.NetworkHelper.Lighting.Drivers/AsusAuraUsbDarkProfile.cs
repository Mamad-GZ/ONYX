using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class AsusAuraUsbDarkProfile
{
	internal const string ProfileKey = "19af-ar32-0309-table60-v1";

	private const string Table = "101F03010000783C00010000783C00010000783C0000000000000003060301F400000000000000000000000000000000000000000000000000000000";

	private static readonly AsusAuraUsbDarkProfile Verified = new AsusAuraUsbDarkProfile();

	private AsusAuraUsbDarkProfile()
	{
	}

	internal static AsusAuraUsbDarkProfile? Select(in HidCandidate c, string firmware, AuraUsbParse parse, out string reason)
	{
		reason = "controller_unverified";
		if (c.Vid != 2821 || c.Pid != 6575)
		{
			return null;
		}
		reason = "descriptor_unverified";
		if (c.Interface != 2 || c.UsagePage != 65394 || c.Usage != 161 || c.InputLen != 65 || c.OutputLen != 65 || c.FeatureLen != 0)
		{
			return null;
		}
		reason = "firmware_unverified";
		if (!string.Equals(AsusAuraUsbConfig.NormFirmware(firmware), "AULA3-AR32-0309", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		reason = "table_unverified";
		if (!parse.Ok || parse.OverrideKey != null || (object)parse.Layout == null || !LayoutOk(parse.Layout) || !string.Equals(parse.RawTableHex, "101F03010000783C00010000783C00010000783C0000000000000003060301F400000000000000000000000000000000000000000000000000000000", StringComparison.Ordinal))
		{
			return null;
		}
		reason = "verified_pair";
		return Verified;
	}

	internal bool Allows(AuraUsbLayout layout, int outputLen)
	{
		if (this == Verified && outputLen == 65)
		{
			return LayoutOk(layout);
		}
		return false;
	}

	private static bool LayoutOk(AuraUsbLayout layout)
	{
		if (layout.Gen == AuraUsbGen.B && layout.Onboard == 2 && layout.Rgb12v == 1)
		{
			return layout.ArgbHeaders == 3;
		}
		return false;
	}
}
