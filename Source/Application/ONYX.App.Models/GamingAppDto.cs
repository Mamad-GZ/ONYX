using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingAppDto
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("app_key")]
	public string AppKey { get; set; } = string.Empty;


	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;


	[JsonPropertyName("exe")]
	public string Exe { get; set; } = string.Empty;


	[JsonPropertyName("publisher")]
	public string Publisher { get; set; } = string.Empty;


	[JsonPropertyName("blocked")]
	public int Blocked { get; set; }

	[JsonPropertyName("connections")]
	public int Connections { get; set; }

	[JsonPropertyName("kind")]
	public string Kind { get; set; } = string.Empty;

}
