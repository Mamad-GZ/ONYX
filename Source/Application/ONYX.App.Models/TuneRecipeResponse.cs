using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class TuneRecipeResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("status")]
	public string? Status { get; set; }

	[JsonPropertyName("recipe")]
	public string? RecipeB64 { get; set; }

	[JsonPropertyName("sig")]
	public string? SigB64 { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }
}
