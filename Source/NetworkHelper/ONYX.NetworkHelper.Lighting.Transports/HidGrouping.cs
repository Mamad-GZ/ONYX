using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed record HidGrouping(IReadOnlyList<HidDeviceGroup> Groups, IReadOnlyList<string> Ambiguous);
