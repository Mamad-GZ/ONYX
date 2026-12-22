using System;
using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record Mystic761Profile(bool ProB850P)
{
	internal static Mystic761Profile Legacy { get; } = new Mystic761Profile(ProB850P: false);

	internal static Mystic761Profile ProB850PWifi { get; } = new Mystic761Profile(ProB850P: true)
	{
		WaveProfile = Mystic761WaveProfiles.FindExact("MSI PRO B850-P WIFI (MS-7E56)")
	};

	internal Mystic761WaveProfile? WaveProfile { get; init; }

	internal bool HasJrgb
	{
		get
		{
			if (!ProB850P)
			{
				Mystic761WaveProfile? waveProfile = WaveProfile;
				if ((object)waveProfile == null)
				{
					return false;
				}
				return waveProfile.FourthHeader == Mystic761FourthHeader.Jrgb1;
			}
			return true;
		}
	}

	internal IReadOnlyList<string> Keys
	{
		get
		{
			if (!HasJrgb)
			{
				return LegacyKeys;
			}
			return ProKeys;
		}
	}

	internal string WireHeaderOrder
	{
		get
		{
			if (!HasJrgb)
			{
				return "Jargb1,Jargb2,Jargb3,Jaf";
			}
			return "Jargb1,Jargb2,Jargb3,Jrgb1";
		}
	}

	internal string Field
	{
		get
		{
			if (!ProB850P)
			{
				Mystic761WaveProfile waveProfile = WaveProfile;
				if ((object)waveProfile == null)
				{
					return "legacy_761 physical_topology=unknown jaf=protocol_slot";
				}
				return waveProfile.Key + " physical_argb=" + waveProfile.PhysicalArgbCount + " physical_rgb12v=" + (HasJrgb ? "1 jaf=absent" : "0 jaf=present");
			}
			return "pro_b850_p_wifi physical_argb=3 physical_rgb12v=1 jaf=absent";
		}
	}

	private static readonly IReadOnlyList<string> ProKeys = Array.AsReadOnly(new string[4] { "jargb1", "jargb2", "jargb3", "jrgb1" });

	private static readonly IReadOnlyList<string> LegacyKeys = Array.AsReadOnly(new string[4] { "jargb1", "jargb2", "jargb3", "jaf" });

	internal bool SupportsUserWave(int header)
	{
		return WaveProfile?.SupportsWave(header) ?? false;
	}

	internal static Mystic761Profile ForName(string name)
	{
		if (!string.Equals(name, "MSI PRO B850-P WIFI (MS-7E56)", StringComparison.Ordinal))
		{
			Mystic761WaveProfile mystic761WaveProfile = Mystic761WaveProfiles.FindExact(name);
			if ((object)mystic761WaveProfile == null)
			{
				return Legacy;
			}
			return new Mystic761Profile(ProB850P: false)
			{
				WaveProfile = mystic761WaveProfile
			};
		}
		return ProB850PWifi;
	}

	internal int Row(int slot)
	{
		Mystic761WaveProfile? waveProfile = WaveProfile;
		if ((object)waveProfile == null)
		{
			if (!HasJrgb || slot != 3)
			{
				return slot;
			}
			return 9;
		}
		return waveProfile.Row(slot);
	}
}
