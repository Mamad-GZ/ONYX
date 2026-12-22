using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed record SmbiosInfo(string BoardManufacturer, string BoardProduct, IReadOnlyList<SmbiosMemory> Memory)
{
	public static SmbiosInfo Empty { get; } = new SmbiosInfo("", "", Array.Empty<SmbiosMemory>());

	public string BiosVendor { get; init; } = "";

	public string BiosVersion { get; init; } = "";

	public string BiosReleaseDate { get; init; } = "";

	public string BoardRevision { get; init; } = "";
}
