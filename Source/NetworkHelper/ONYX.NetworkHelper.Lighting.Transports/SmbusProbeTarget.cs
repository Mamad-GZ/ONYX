using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed record SmbusProbeTarget(byte Addr, string Window, byte First, IReadOnlyList<byte> Follow);
