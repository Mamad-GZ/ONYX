using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record MysticLegacyGen2Profile(string Name, ushort Pid, int Onboard)
{
	internal int DirectOnboard => 0;

	internal static MysticLegacyGen2Profile TomahawkMax { get; } = new MysticLegacyGen2Profile("MAG Z790 TOMAHAWK MAX WIFI (MS-7E25)", 32293, 0);

	internal static MysticLegacyGen2Profile EdgeTiMax { get; } = new MysticLegacyGen2Profile("MPG Z790 EDGE TI MAX WIFI (MS-7E25)", 32293, 6);

	internal static bool SupportsPid(ushort pid)
	{
		return pid == 32293;
	}

	internal static bool TryModel(RgbPlatformFacts facts, out MysticLegacyGen2Profile? profile)
	{
		profile = null;
		string text = facts.Smbios.BoardManufacturer.Trim();
		if (!text.Equals("Micro-Star International Co., Ltd.", StringComparison.OrdinalIgnoreCase) && !text.Equals("Micro-Star International Co., Ltd", StringComparison.OrdinalIgnoreCase) && !text.Equals("MSI", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string text2 = facts.Smbios.BoardProduct.Trim();
		if (text2.StartsWith("MSI ", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = text2;
			text2 = text3.Substring(4, text3.Length - 4);
		}
		if (text2.Equals(TomahawkMax.Name, StringComparison.OrdinalIgnoreCase))
		{
			profile = TomahawkMax;
		}
		else if (text2.Equals(EdgeTiMax.Name, StringComparison.OrdinalIgnoreCase))
		{
			profile = EdgeTiMax;
		}
		return (object)profile != null;
	}

	internal static bool TryResolve(in HidCandidate candidate, RgbPlatformFacts facts, out MysticLegacyGen2Profile? profile, out string reason)
	{
		profile = null;
		bool flag = candidate.Vid != 3504 || candidate.Pid != 118 || candidate.UsagePage != 1 || candidate.Usage != 0 || candidate.FeatureLen < 725;
		if (!flag)
		{
			int inputLen = candidate.InputLen;
			bool flag2 = (uint)(inputLen - 64) <= 1u;
			flag = !flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			int inputLen = candidate.OutputLen;
			bool flag2 = (uint)(inputLen - 64) <= 1u;
			flag3 = !flag2;
		}
		if (flag3)
		{
			reason = "legacy_gen2_descriptor";
			return false;
		}
		string text = facts.Smbios.BoardManufacturer.Trim();
		if (!text.Equals("Micro-Star International Co., Ltd.", StringComparison.OrdinalIgnoreCase) && !text.Equals("Micro-Star International Co., Ltd", StringComparison.OrdinalIgnoreCase) && !text.Equals("MSI", StringComparison.OrdinalIgnoreCase))
		{
			reason = "legacy_gen2_manufacturer";
			return false;
		}
		if (!TryModel(facts, out profile))
		{
			reason = "legacy_gen2_model";
			return false;
		}
		if (MysticBoardTable.TryParseSerialPid(candidate.Serial, out var pid) && pid != profile.Pid)
		{
			profile = null;
			reason = "legacy_gen2_serial_conflict_" + pid.ToString("x4");
			return false;
		}
		reason = "";
		return true;
	}
}
