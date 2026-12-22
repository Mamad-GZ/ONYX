using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class StrimerEffects
{
	public static bool IsPattern(string? pattern)
	{
		if (pattern != null)
		{
			switch (pattern.Length)
			{
			case 6:
			{
				char c3 = pattern[0];
				if (c3 != 'd')
				{
					if (c3 != 'm')
					{
						if (c3 != 'r' || !(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lw()))
						{
							break;
						}
					}
					else if (!(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV()))
					{
						break;
					}
				}
				else if (!(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz()))
				{
					break;
				}
				goto IL_00ec;
			}
			case 9:
			{
				char c2 = pattern[0];
				if (c2 != 'd')
				{
					if (c2 != 'p' || !(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lx()))
					{
						break;
					}
				}
				else if (!(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lX()))
				{
					break;
				}
				goto IL_00ec;
			}
			case 4:
			{
				char c = pattern[0];
				if (c != 't')
				{
					if (c != 'w' || !(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU()))
					{
						break;
					}
				}
				else if (!(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lY()))
				{
					break;
				}
				goto IL_00ec;
			}
			case 7:
				{
					if (!(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ly()))
					{
						break;
					}
					goto IL_00ec;
				}
				IL_00ec:
				return true;
			}
		}
		return false;
	}

	public static double Gain(string? pattern, string? direction, int speed, int brightness, double position, int row, double seconds)
	{
		double num = (double)Math.Clamp(brightness, 0, 100) / 100.0;
		bool flag = num == 0.0;
		if (!flag)
		{
			flag = ((pattern == null || pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz()) ? true : false);
		}
		if (flag)
		{
			return num;
		}
		double seconds2 = (double.IsFinite(seconds) ? Math.Max(0.0, seconds) : 0.0) * (0.12 + 0.88 * (double)Math.Clamp(speed, 0, 100) / 100.0);
		double num2 = (double.IsFinite(position) ? Math.Clamp(position, 0.0, 1.0) : 0.0);
		double position2 = ((direction == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KR()) ? (1.0 - num2) : num2);
		double num3;
		char c;
		if (pattern != null)
		{
			switch (pattern.Length)
			{
			case 9:
				break;
			case 4:
				goto IL_0162;
			case 6:
				goto IL_01b3;
			case 7:
				goto IL_0204;
			default:
				goto IL_0221;
			}
			c = pattern[0];
			if (c != 'd')
			{
				if (c == 'p' && pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lx())
				{
					num3 = PingPong(num2, row, seconds2);
					goto IL_015d;
				}
			}
			else if (pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lX())
			{
				num3 = Drizzling(position2, row, seconds2);
				goto IL_015d;
			}
		}
		goto IL_0221;
		IL_015d:
		return num3 * num;
		IL_0221:
		num3 = 1.0;
		goto IL_015d;
		IL_0204:
		if (pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ly())
		{
			num3 = Twinkle(num2, row, seconds2);
			goto IL_015d;
		}
		goto IL_0221;
		IL_01b3:
		c = pattern[0];
		if (c != 'm')
		{
			if (c == 'r' && pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lw())
			{
				num3 = Runway(position2, row, seconds2);
				goto IL_015d;
			}
		}
		else if (pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KV())
		{
			num3 = Meteor(position2, row, seconds2);
			goto IL_015d;
		}
		goto IL_0221;
		IL_0162:
		c = pattern[0];
		if (c != 't')
		{
			if (c == 'w' && pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HU())
			{
				num3 = Wave(position2, row, seconds2);
				goto IL_015d;
			}
		}
		else if (pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lY())
		{
			num3 = Tide(position2, row, seconds2);
			goto IL_015d;
		}
		goto IL_0221;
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
