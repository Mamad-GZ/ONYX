using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbConflictDto
{
	[JsonPropertyName("src")]
	public string? Src { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("close_id")]
	public int CloseId { get; set; }

	[JsonPropertyName("devices")]
	public List<string>? Devices { get; set; }
}
