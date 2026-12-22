using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingProfileSuggestionDto
{
	[JsonPropertyName("game")]
	public string Game { get; set; } = string.Empty;


	[JsonPropertyName("profile_id")]
	public long ProfileId { get; set; }

	[JsonPropertyName("sessions")]
	public int Sessions { get; set; }
}
