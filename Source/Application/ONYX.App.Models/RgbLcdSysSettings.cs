using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class RgbLcdSysSettings
{
	[JsonPropertyName("on")]
	public bool On { get; set; }

	[JsonPropertyName("theme")]
	public int Theme { get; set; } = 1;


	[JsonPropertyName("count")]
	public int Count { get; set; } = 1;


	[JsonPropertyName("items")]
	public List<string>? Items { get; set; }
}
