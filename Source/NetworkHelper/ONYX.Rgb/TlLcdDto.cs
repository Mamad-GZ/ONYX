using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdDto
{
	[JsonPropertyName("state")]
	public string State { get; set; } = "unknown";

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("fans")]
	public List<TlLcdFanDto> Fans { get; set; } = new List<TlLcdFanDto>();

	[JsonPropertyName("groups")]
	public List<TlLcdGroupDto> Groups { get; set; } = new List<TlLcdGroupDto>();

	[JsonPropertyName("controllers")]
	public List<TlLcdControllerDto> Controllers { get; set; } = new List<TlLcdControllerDto>();
}
