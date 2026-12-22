using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class RamReleaseDto
{
	[JsonPropertyName("total")]
	public long Total { get; set; }

	[JsonPropertyName("before")]
	public long Before { get; set; }

	[JsonPropertyName("after")]
	public long After { get; set; }

	[JsonPropertyName("standby_before")]
	public long StandbyBefore { get; set; } = -1L;

	[JsonPropertyName("standby_after")]
	public long StandbyAfter { get; set; } = -1L;

	[JsonPropertyName("free_before")]
	public long FreeBefore { get; set; } = -1L;

	[JsonPropertyName("free_after")]
	public long FreeAfter { get; set; } = -1L;

	[JsonPropertyName("purged")]
	public bool Purged { get; set; }

	[JsonPropertyName("trimmed")]
	public int Trimmed { get; set; }

	[JsonPropertyName("skipped")]
	public int Skipped { get; set; }

	[JsonPropertyName("failed")]
	public int Failed { get; set; }

	[JsonPropertyName("ms")]
	public int Ms { get; set; }

	[JsonPropertyName("skipped_excluded")]
	public int SkippedExcluded { get; set; }

	[JsonPropertyName("skipped_protected")]
	public int SkippedProtected { get; set; }

	[JsonPropertyName("skipped_small")]
	public int SkippedSmall { get; set; }

	[JsonPropertyName("skipped_active")]
	public int SkippedActive { get; set; }

	[JsonPropertyName("skipped_regrow")]
	public int SkippedRegrow { get; set; }

	[JsonPropertyName("denied")]
	public int Denied { get; set; }

	[JsonPropertyName("flushed")]
	public bool Flushed { get; set; }

	[JsonPropertyName("modified_before")]
	public long ModifiedBefore { get; set; } = -1L;

	[JsonPropertyName("modified_after")]
	public long ModifiedAfter { get; set; } = -1L;

	[JsonPropertyName("note")]
	public string Note { get; set; } = "";

	[JsonPropertyName("nonce")]
	public string Nonce { get; set; } = "";

	[JsonPropertyName("apps")]
	public List<RamAppDto> Apps { get; set; } = new List<RamAppDto>();
}
