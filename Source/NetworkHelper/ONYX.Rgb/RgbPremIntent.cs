namespace ONYX.Rgb;

public sealed record RgbPremIntent(string Id, string Motion, Rgb8[] Palette, int Speed, FxDir Dir, PremStyle Style, int Bright)
{
	public PremiumDef? Def { get; init; }
}
