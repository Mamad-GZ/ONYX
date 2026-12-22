using System.Collections.Generic;

namespace ONYX.Rgb;

public readonly record struct RgbStrimerSettings(string? Pattern, string? Direction, int Speed, int Brightness)
{
	public bool Animated
	{
		get
		{
			string pattern = Pattern;
			if (pattern != null)
			{
				return !(pattern == "direct");
			}
			return false;
		}
	}

	public bool Adjusted
	{
		get
		{
			if (!Animated)
			{
				return Brightness != 100;
			}
			return true;
		}
	}

	public static RgbStrimerSettings From(RgbScene scene)
	{
		IReadOnlyDictionary<string, string> devOpt = scene.DevOpt;
		devOpt.TryGetValue("strimer|pattern", out string value);
		devOpt.TryGetValue("strimer|direction", out string value2);
		devOpt.TryGetValue("strimer|speed", out string value3);
		devOpt.TryGetValue("strimer|brightness", out string value4);
		return new RgbStrimerSettings(value, value2, Percent(value3), Percent(value4));
	}

	private static int Percent(string? value)
	{
		if (!int.TryParse(value, out var result))
		{
			return 100;
		}
		return result;
	}

	public double Gain(double position, int row, double seconds)
	{
		return StrimerEffects.Gain(Pattern, Direction, Speed, Brightness, position, row, seconds);
	}
}
