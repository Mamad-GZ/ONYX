using System;

namespace ONYX.Rgb;

public static class StrimerEffects
{
	public static bool IsPattern(string? pattern)
	{
		switch (pattern)
		{
		case "direct":
		case "meteor":
		case "runway":
		case "drizzling":
		case "ping-pong":
		case "tide":
		case "wave":
		case "twinkle":
			return true;
		default:
			return false;
		}
	}

	public static double Gain(string? pattern, string? direction, int speed, int brightness, double position, int row, double seconds)
	{
		double num = (double)Math.Clamp(brightness, 0, 100) / 100.0;
		bool flag = num == 0.0;
		if (!flag)
		{
			bool flag2 = ((pattern == null || pattern == "direct") ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return num;
		}
		double seconds2 = (double.IsFinite(seconds) ? Math.Max(0.0, seconds) : 0.0) * (0.12 + 0.88 * (double)Math.Clamp(speed, 0, 100) / 100.0);
		double num2 = (double.IsFinite(position) ? Math.Clamp(position, 0.0, 1.0) : 0.0);
		double position2 = ((direction == "left") ? (1.0 - num2) : num2);
		return pattern switch
		{
			"drizzling" => Drizzling(position2, row, seconds2), 
			"runway" => Runway(position2, row, seconds2), 
			"meteor" => Meteor(position2, row, seconds2), 
			"wave" => Wave(position2, row, seconds2), 
			"tide" => Tide(position2, row, seconds2), 
			"ping-pong" => PingPong(num2, row, seconds2), 
			"twinkle" => Twinkle(num2, row, seconds2), 
			_ => 1.0, 
		} * num;
	}

	private static double Drizzling(double position, int row, double seconds)
	{
		double num = RgbFxMath.Frac(seconds / (3.5 + (double)(row % 3) * 0.45) + (double)row * 0.37) * 1.28 - 0.08 - position;
		double num2 = ((num < 0.0) ? ((0.0 - num) / 0.06) : (num / 0.19));
		return 0.24 + 0.76 * Math.Max(0.0, 1.0 - num2);
	}

	private static double Runway(double position, int row, double seconds)
	{
		double num = RgbFxMath.Frac(position * 4.0 - seconds * 0.9 + (double)(row % 2) * 0.5);
		return 0.16 + 0.84 * Math.Max(0.0, 1.0 - Math.Abs(num - 0.5) / 0.22);
	}

	private static double Meteor(double position, int row, double seconds)
	{
		double num = RgbFxMath.Frac(seconds / 3.2 + (double)row * 0.11) * 1.7 - 0.1 - position;
		double num2 = ((num < 0.0) ? Math.Max(0.0, 1.0 + num / 0.07) : Math.Pow(Math.Max(0.0, 1.0 - num / 0.55), 2.0));
		return 0.12 + 0.88 * num2;
	}

	private static double Wave(double position, int row, double seconds)
	{
		double num = (1.0 + Math.Cos(Math.PI * 2.0 * (position * 1.4 - seconds / 2.7 + (double)row * 0.1))) / 2.0;
		return 0.22 + 0.78 * num * num;
	}

	private static double Tide(double position, int row, double seconds)
	{
		double num = Math.Clamp(((1.0 - Math.Cos(Math.PI * 2.0 * (seconds / 4.0 - (double)row * 0.05))) / 2.0 - position + 0.05) / 0.1, 0.0, 1.0);
		return 0.16 + 0.84 * num;
	}

	private static double PingPong(double position, int row, double seconds)
	{
		double num = RgbFxMath.Frac(seconds / 2.8 + (double)row * 0.06);
		double num2 = 1.0 - Math.Abs(num * 2.0 - 1.0);
		return 0.18 + 0.82 * Math.Max(0.0, 1.0 - Math.Abs(position - num2) / 0.14);
	}

	private static double Twinkle(double position, int row, double seconds)
	{
		double num = RgbFxMath.Frac(Math.Sin((Math.Floor(position * 22.0) + 1.0) * 12.9898 + (double)row * 78.233) * 43758.5453);
		double num2 = RgbFxMath.Frac(seconds * (0.45 + num * 0.85) + num * 7.0);
		double num3 = Math.Max(0.0, 1.0 - Math.Abs(num2 - 0.5) / 0.15);
		return 0.18 + 0.82 * num3 * num3;
	}
}
