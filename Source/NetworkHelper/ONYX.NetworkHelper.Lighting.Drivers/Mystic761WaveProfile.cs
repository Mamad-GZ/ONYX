using System;
using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record Mystic761WaveProfile(string DmiName, string MsNumber, string Key, int PhysicalArgbCount, Mystic761FourthHeader FourthHeader, string? PhysicalJafName, string SpecificationUrl, string? ManualUrl = null)
{
	internal IReadOnlyList<string> Keys
	{
		get
		{
			if (FourthHeader != Mystic761FourthHeader.Jaf)
			{
				return JrgbKeys;
			}
			return JafKeys;
		}
	}

	internal int WaveHeaderMask
	{
		get
		{
			if (FourthHeader != Mystic761FourthHeader.Jaf)
			{
				return (1 << PhysicalArgbCount) - 1;
			}
			return 15;
		}
	}

	internal string WireHeaderOrder
	{
		get
		{
			if (FourthHeader != Mystic761FourthHeader.Jaf)
			{
				return "Jargb1,Jargb2,Jargb3,Jrgb1";
			}
			return "Jargb1,Jargb2,Jargb3,Jaf";
		}
	}

	internal string VendorProfile => "MS-" + MsNumber.ToUpperInvariant();

	private static readonly IReadOnlyList<string> JafKeys = Array.AsReadOnly(new string[4] { "jargb1", "jargb2", "jargb3", "jaf" });

	private static readonly IReadOnlyList<string> JrgbKeys = Array.AsReadOnly(new string[4] { "jargb1", "jargb2", "jargb3", "jrgb1" });

	internal bool IsJrgb(int slot)
	{
		if (slot == 3)
		{
			return FourthHeader == Mystic761FourthHeader.Jrgb1;
		}
		return false;
	}

	internal bool IsAddressable(int slot)
	{
		if (slot < 0 || slot >= PhysicalArgbCount)
		{
			if (slot == 3)
			{
				return FourthHeader == Mystic761FourthHeader.Jaf;
			}
			return false;
		}
		return true;
	}

	internal bool SupportsWave(int slot)
	{
		return IsAddressable(slot);
	}

	internal int Row(int slot)
	{
		switch (slot)
		{
		case 0:
		case 1:
		case 2:
			return slot;
		case 3:
			return (FourthHeader == Mystic761FourthHeader.Jaf) ? 3 : 9;
		default:
			throw new ArgumentOutOfRangeException("slot");
		}
	}

	internal string HeaderKey(int slot)
	{
		if (slot < 0 || slot >= 4)
		{
			throw new ArgumentOutOfRangeException("slot");
		}
		return Keys[slot];
	}

	internal MysticZone HeaderZone(int slot)
	{
		return slot switch
		{
			0 => MysticZone.Jargb1, 
			1 => MysticZone.Jargb2, 
			2 => MysticZone.Jargb3, 
			3 => IsJrgb(slot) ? MysticZone.Jrgb1 : MysticZone.Jaf, 
			_ => throw new ArgumentOutOfRangeException("slot"), 
		};
	}

	internal (byte H0, byte H1) FrameHeader(int slot)
	{
		return slot switch
		{
			0 => (H0: (byte)4, H1: (byte)0), 
			1 => (H0: (byte)4, H1: (byte)1), 
			2 => (H0: (byte)4, H1: (byte)2), 
			3 => (H0: (byte)(IsJrgb(slot) ? 2u : 8u), H1: (byte)0), 
			_ => throw new ArgumentOutOfRangeException("slot"), 
		};
	}
}
