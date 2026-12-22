using System;
using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed record RgbBlockJournal(bool On, IReadOnlyList<RgbBlockedService> Services)
{
	public static RgbBlockJournal Empty { get; } = new RgbBlockJournal(On: false, Array.Empty<RgbBlockedService>());
}
