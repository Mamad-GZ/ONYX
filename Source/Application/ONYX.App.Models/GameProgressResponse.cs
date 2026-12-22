using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GameProgressResponse : SimpleResponse
{
	[JsonPropertyName("fps_enabled")]
	public int? FpsEnabled { get; set; }

	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }
}
