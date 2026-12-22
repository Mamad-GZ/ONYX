namespace ONYX.Rgb;

public sealed record RgbLook(FreeFx Fx, Rgb8 Color, int Bright, int Speed, bool Rainbow = false)
{
	internal bool UsesRainbow
	{
		get
		{
			if (!Rainbow)
			{
				return false;
			}
			switch (Fx)
			{
			case FreeFx.Breath:
			case FreeFx.Music:
			case FreeFx.Fill:
			case FreeFx.SoftWave:
			case FreeFx.Comet:
			case FreeFx.Twinkle:
			case FreeFx.Heartbeat:
				return true;
			default:
				return false;
			}
		}
	}
}
