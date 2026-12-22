using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbCloseResultDto
{
	[JsonPropertyName("found")]
	public List<string>? Found { get; set; }

	[JsonPropertyName("stopped")]
	public List<string>? Stopped { get; set; }

	[JsonPropertyName("terminated")]
	public List<string>? Terminated { get; set; }

	[JsonPropertyName("came_back")]
	public bool CameBack { get; set; }

	[JsonPropertyName("refused")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Refused { get; set; }
}
