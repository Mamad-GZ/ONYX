using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed record RgbConflictSourceDef(string Id, string BannerName, IReadOnlyList<string> Processes, IReadOnlyList<string> Services, IReadOnlyList<RgbFamily> Families, bool OpenRgbPort, int CloseId);
