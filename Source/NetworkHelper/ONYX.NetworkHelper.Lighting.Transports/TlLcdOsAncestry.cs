using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed record TlLcdOsAncestry(IReadOnlyList<string> Nodes, IReadOnlyList<string> LocationPaths, bool Complete);
