using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed record RgbConflictSnapshot(IReadOnlySet<string> Processes, IReadOnlySet<string> RunningServices, bool OpenRgbPort, bool Complete = true);
