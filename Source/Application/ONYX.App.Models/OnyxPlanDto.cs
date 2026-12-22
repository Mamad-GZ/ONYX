using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class OnyxPlanDto
{
	[JsonPropertyName("key")]
	public string Key { get; set; } = string.Empty;


	[JsonPropertyName("title")]
	public string Title { get; set; } = string.Empty;


	[JsonPropertyName("sub")]
	public string Sub { get; set; } = string.Empty;


	[JsonPropertyName("days")]
	public int Days { get; set; }

	[JsonPropertyName("price")]
	public long Price { get; set; }

	[JsonPropertyName("old_price")]
	public long OldPrice { get; set; }

	[JsonPropertyName("off")]
	public int Off { get; set; }

	[JsonPropertyName("badge")]
	public string Badge { get; set; } = string.Empty;

}
