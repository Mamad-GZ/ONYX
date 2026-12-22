using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class BannerCreativeDto
{
	[JsonPropertyName("id")]
	public int Id { get; set; }

	[JsonPropertyName("img")]
	public string Img { get; set; } = string.Empty;


	[JsonPropertyName("sha256")]
	public string Sha256 { get; set; } = string.Empty;


	[JsonPropertyName("href")]
	public string? Href { get; set; }

	[JsonPropertyName("w")]
	public int W { get; set; }

	[JsonPropertyName("h")]
	public int H { get; set; }

	[JsonPropertyName("weight")]
	public int Weight { get; set; } = 1;

}
