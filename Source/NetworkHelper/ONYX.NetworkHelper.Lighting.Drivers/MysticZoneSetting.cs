using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal readonly record struct MysticZoneSetting(byte Effect, Rgb8 Color, int Speed, int Bright, bool Custom)
{
	public Rgb8 WireColor
	{
		get
		{
			if (!Custom)
			{
				return Rgb8.Black;
			}
			return Color;
		}
	}
}
