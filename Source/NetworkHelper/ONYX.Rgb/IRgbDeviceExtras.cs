using System.Collections.Generic;

namespace ONYX.Rgb;

public interface IRgbDeviceExtras
{
	RgbFanInfo? Fans { get; }

	IReadOnlyList<string> NamedZones { get; }

	IReadOnlyDictionary<string, RgbGroup> NamedZoneGroups => new Dictionary<string, RgbGroup>();
}
