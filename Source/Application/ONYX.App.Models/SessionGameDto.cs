using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionGameDto
{
	[JsonPropertyName("game_name")]
	public string GameName { get; set; } = string.Empty;


	[JsonPropertyName("total_seconds")]
	public long TotalSeconds { get; set; }

	[JsonPropertyName("per_device")]
	public List<SessionGameSplitDto>? PerDevice { get; set; }
}
