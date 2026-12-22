using System;
using System.Drawing;

namespace ONYX.App.Forms.Theme;

internal static class GcColors
{
	public static readonly Color Base = Color.FromArgb(8, 8, 10);

	public static readonly Color Surface = Color.FromArgb(18, 18, 22);

	public static readonly Color Elevated = Color.FromArgb(27, 27, 33);

	public static readonly Color Hairline = Color.FromArgb(35, 35, 41);

	public static readonly Color HairlineStrong = Color.FromArgb(52, 52, 60);

	public static readonly Color Text = Color.FromArgb(255, 255, 255);

	public static readonly Color TextMid = Color.FromArgb(163, 163, 170);

	public static readonly Color TextLow = Color.FromArgb(102, 102, 110);

	public static readonly Color Violet = Color.FromArgb(103, 52, 255);

	public static readonly Color VioletDeep = Color.FromArgb(58, 0, 191);

	public static readonly Color Gold = Color.FromArgb(254, 219, 41);

	public static readonly Color Amber = Color.FromArgb(191, 112, 0);

	public static readonly Color Success = Color.FromArgb(31, 191, 156);

	public static readonly Color Warning = Color.FromArgb(224, 138, 0);

	public static readonly Color Danger = Color.FromArgb(232, 53, 44);

	public static readonly Color SuccessDim = Color.FromArgb(18, 37, 32);

	public static readonly Color WarningDim = Color.FromArgb(38, 26, 6);

	public static readonly Color DangerDim = Color.FromArgb(40, 17, 15);

	public static readonly Color VioletDim = Color.FromArgb(24, 17, 46);

	public static readonly Color NeutralPill = Color.FromArgb(16, 16, 20);

	public static Color BlendOnBase(Color c, double alpha)
	{
		alpha = Math.Clamp(alpha, 0.0, 1.0);
		return Color.FromArgb(Mix(c.R, Base.R), Mix(c.G, Base.G), Mix(c.B, Base.B));
		int Mix(int channel, int baseChannel)
		{
			return (int)Math.Round((double)channel * alpha + (double)baseChannel * (1.0 - alpha));
		}
	}
}
