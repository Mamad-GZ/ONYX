namespace ONYX.Rgb;

public static class RgbRamRoute
{
	public const string Direct = "direct";

	public const string Aura = "aura";

	public const string Transport = "aura_sdk_app";

	public const int MaxModules = 16;

	public const int MaxLeds = 300;

	public static bool Valid(string? value)
	{
		if (value == "direct" || value == "aura")
		{
			return true;
		}
		return false;
	}

	public static bool IsRamFamily(RgbFamily family)
	{
		if (family == RgbFamily.CorsairDram || (uint)(family - 9) <= 1u || (uint)(family - 18) <= 3u)
		{
			return true;
		}
		return false;
	}

	public static bool IsOtherAsusFamily(RgbFamily family)
	{
		if (family == RgbFamily.AuraUsb || (uint)(family - 4) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool Available(SmbiosInfo? info)
	{
		return false;
	}
}
