namespace ONYX.Rgb.Drivers;

internal readonly record struct MsiLook(byte Mode, Rgb8 Colour, byte Bright, byte Speed)
{
	public static MsiLook Off => new MsiLook(1, Rgb8.Black, 0, 0);
}
