using System.Collections.Generic;

namespace ONYX.App.Services;

internal sealed class RtssNeeds
{
	public readonly HashSet<RtssGlyph> Glyphs = new HashSet<RtssGlyph>();

	public readonly HashSet<RtssPiece> Pieces = new HashSet<RtssPiece>();

	public readonly HashSet<RtssStrip> Strips = new HashSet<RtssStrip>();

	public readonly HashSet<RtssDot> Dots = new HashSet<RtssDot>();

	public readonly HashSet<string> Decos = new HashSet<string>();

	public readonly HashSet<RtssGlyph> UsedGlyphs = new HashSet<RtssGlyph>();

	public readonly HashSet<RtssPiece> UsedPieces = new HashSet<RtssPiece>();

	public readonly HashSet<RtssStrip> UsedStrips = new HashSet<RtssStrip>();

	public readonly HashSet<RtssDot> UsedDots = new HashSet<RtssDot>();

	public readonly HashSet<string> UsedDecos = new HashSet<string>();

	public bool CoveredBy(RtssAtlas a)
	{
		if (UsedGlyphs.IsSubsetOf(a.Glyphs.Keys) && UsedPieces.IsSubsetOf(a.Pieces.Keys) && UsedStrips.IsSubsetOf(a.Strips.Keys) && UsedDots.IsSubsetOf(a.Dots.Keys))
		{
			return UsedDecos.IsSubsetOf(a.Decos.Keys);
		}
		return false;
	}
}
