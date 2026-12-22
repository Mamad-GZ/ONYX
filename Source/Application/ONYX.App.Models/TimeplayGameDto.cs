using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class TimeplayGameDto
{
	[JsonPropertyName("game_name")]
	public string GameName { get; set; } = string.Empty;


	[JsonPropertyName("total_seconds")]
	public long TotalSeconds { get; set; }
}
