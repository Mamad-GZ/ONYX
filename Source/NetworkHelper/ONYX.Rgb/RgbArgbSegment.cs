namespace ONYX.Rgb;

public sealed record RgbArgbSegment(int Offset, int Count, int Order, bool Reverse)
{
	public RgbArgbSegmentDto ToDto()
	{
		return new RgbArgbSegmentDto
		{
			Offset = Offset,
			Count = Count,
			Order = Order,
			Reverse = Reverse
		};
	}
}
