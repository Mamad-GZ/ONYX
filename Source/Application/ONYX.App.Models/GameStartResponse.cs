using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GameStartResponse : SimpleResponse
{
	[JsonPropertyName("session_id")]
	public long SessionId { get; set; }

	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }
}
