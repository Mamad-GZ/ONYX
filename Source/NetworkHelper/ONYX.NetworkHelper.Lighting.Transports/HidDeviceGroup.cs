using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed record HidDeviceGroup(string ContainerId, ushort Vid, ushort Pid, IReadOnlyList<HidCandidate> Collections);
