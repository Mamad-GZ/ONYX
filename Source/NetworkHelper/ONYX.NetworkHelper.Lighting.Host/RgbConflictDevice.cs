using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed record RgbConflictDevice(string DeviceId, string Brand, RgbFamily Family, IReadOnlyList<RgbGroup> Groups);
