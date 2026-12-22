using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdSysWebDto
{
	[JsonPropertyName("on")]
	public bool On { get; set; }

	[JsonPropertyName("theme")]
	public int Theme { get; set; }

	[JsonPropertyName("count")]
	public int Count { get; set; }

	[JsonPropertyName("items")]
	public List<string> Items { get; set; } = new List<string>();


	[JsonPropertyName("active")]
	public bool Active { get; set; }

	[JsonPropertyName("err")]
	public string? Err { get; set; }

	[JsonPropertyName("live")]
	public List<RgbLcdSysLiveDto> Live { get; set; } = new List<RgbLcdSysLiveDto>();


	[JsonPropertyName("frame")]
	public string? Frame { get; set; }
}
