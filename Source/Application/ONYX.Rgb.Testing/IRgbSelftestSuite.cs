namespace ONYX.Rgb.Testing;

public interface IRgbSelftestSuite
{
	string Name { get; }

	int Order { get; }

	RgbHostKind Host { get; }

	void Run(RgbTest t);
}
