using System.Collections.Generic;

namespace ONYX.Rgb;

public interface ISmbusFamily : IRgbFamilyInfo
{
	bool PreGate(RgbPlatformFacts facts, out string reason);

	IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx);
}
