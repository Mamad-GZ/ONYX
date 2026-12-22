namespace ONYX.Rgb;

public interface IRgbFrameDropSource
{
	bool TakeFrameDrop(out long retryAtMs);
}
