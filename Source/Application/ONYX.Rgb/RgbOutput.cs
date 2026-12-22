using System;

namespace ONYX.Rgb;

public sealed class RgbOutput
{
	public RgbOutputKind Kind { get; init; }

	public Rgb8[] Frame { get; init; } = Array.Empty<Rgb8>();


	public bool Streaming { get; init; }

	public RgbHwIntent[] Hw { get; init; } = Array.Empty<RgbHwIntent>();


	public RgbPremIntent? Prem { get; init; }

	public RgbStrimerSettings? Strimer { get; init; }

	public long Revision { get; init; }

	public long FrameSequence { get; init; }

	public long PublishSequence { get; init; }

	public long PublishedAtUs { get; init; } = -1L;


	public long RenderUs { get; init; }

	public RgbOutput Published(long frameSequence, long publishSequence, long publishedAtUs, long renderUs)
	{
		return new RgbOutput
		{
			Kind = Kind,
			Frame = Frame,
			Streaming = Streaming,
			Hw = Hw,
			Prem = Prem,
			Strimer = Strimer,
			Revision = Revision,
			FrameSequence = frameSequence,
			PublishSequence = publishSequence,
			PublishedAtUs = publishedAtUs,
			RenderUs = renderUs
		};
	}
}
