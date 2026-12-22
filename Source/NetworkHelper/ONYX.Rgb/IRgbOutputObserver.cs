namespace ONYX.Rgb;

public interface IRgbOutputObserver
{
	void OutputDequeued(RgbOutput output, long nowUs);

	void OutputSkipped(RgbOutput output, RgbFrameOutcome outcome);
}
