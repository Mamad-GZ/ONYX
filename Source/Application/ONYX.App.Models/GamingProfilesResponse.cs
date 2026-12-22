using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingProfilesResponse : SimpleResponse
{
	[JsonPropertyName("profiles")]
	public List<GamingProfileDto>? Profiles { get; set; }

	[JsonPropertyName("max")]
	public int Max { get; set; }

	[JsonPropertyName("auto")]
	public int Auto { get; set; }

	[JsonPropertyName("catalog")]
	public List<string>? Catalog { get; set; }

	[JsonPropertyName("suggestions")]
	public List<GamingProfileSuggestionDto>? Suggestions { get; set; }

	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }
}
