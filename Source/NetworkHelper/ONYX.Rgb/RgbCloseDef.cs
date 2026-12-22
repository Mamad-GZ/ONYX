using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed record RgbCloseDef(int Id, string SourceId, IReadOnlyList<string> Services, IReadOnlyList<string> Processes, IReadOnlyList<string>? ServiceImages = null, string? VendorFolder = null, IReadOnlyList<string>? FlashGuard = null, bool ClientsFirst = false)
{
	public IReadOnlyList<string> AllowedServiceImages => ServiceImages ?? Processes;

	public IReadOnlyList<string> FlashNames => FlashGuard ?? Array.Empty<string>();
}
