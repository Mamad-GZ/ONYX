using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingProfileDto
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;


	[JsonPropertyName("active")]
	public int Active { get; set; }

	[JsonPropertyName("apps")]
	public int Apps { get; set; }

	[JsonPropertyName("blocked")]
	public int Blocked { get; set; }

	[JsonPropertyName("is_default")]
	public int IsDefault { get; set; }

	[JsonPropertyName("games")]
	public List<string>? Games { get; set; }
}
