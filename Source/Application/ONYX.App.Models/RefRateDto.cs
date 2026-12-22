using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class RefRateDto
{
	[JsonPropertyName("key")]
	public string? Key { get; set; }

	[JsonPropertyName("title")]
	public string? Title { get; set; }

	[JsonPropertyName("amount")]
	public long Amount { get; set; }
}
