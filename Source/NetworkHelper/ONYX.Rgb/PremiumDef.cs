namespace ONYX.Rgb;

public sealed record PremiumDef(string Id, string Name, string Motion, string[] PaletteHex, string Dirs, FxDir DefaultDir, bool Fresh, string? GradMotion = null, PremStyle DefaultStyle = PremStyle.Star)
{
	public bool HasStyle => GradMotion != null;

	public PremStyle Resolve(PremStyle style)
	{
		if (style != PremStyle.Default)
		{
			return style;
		}
		return DefaultStyle;
	}

	public string MotionFor(PremStyle style)
	{
		if (Resolve(style) == PremStyle.Grad)
		{
			string gradMotion = GradMotion;
			if (gradMotion != null)
			{
				return gradMotion;
			}
		}
		return Motion;
	}

	public bool RamSynced(PremStyle style)
	{
		return !RgbCatalog.RamOwnMotions.Contains(MotionFor(style));
	}
}
