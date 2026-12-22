namespace ONYX.Rgb;

public interface IRgbPortControl
{
	DeviceHealthState Health { get; }

	bool BeginBurst(long revision);

	bool BeginBurst(RgbOutput output)
	{
		return BeginBurst(output.Revision);
	}

	void EndBurst();
}
