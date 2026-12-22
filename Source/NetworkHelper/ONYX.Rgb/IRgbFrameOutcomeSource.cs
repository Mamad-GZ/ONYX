namespace ONYX.Rgb;

public interface IRgbFrameOutcomeSource
{
	RgbFrameOutcome TakeFrameOutcome()
	{
		return RgbFrameOutcome.Unknown;
	}
}
