using System.Text.Json.Serialization;

namespace ONYX.App.Services;

public sealed class BannerEntry
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("slot")]
	public string Slot { get; set; } = string.Empty;


	[JsonPropertyName("file")]
	public string FileName { get; set; } = string.Empty;


	[JsonPropertyName("sha")]
	public string Sha { get; set; } = string.Empty;


	[JsonPropertyName("href")]
	public string? Href { get; set; }

	[JsonPropertyName("w")]
	public int W { get; set; }

	[JsonPropertyName("h")]
	public int H { get; set; }

	[JsonPropertyName("weight")]
	public int Weight { get; set; }
}
