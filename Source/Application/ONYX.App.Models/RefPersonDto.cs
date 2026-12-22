using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class RefPersonDto
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("when_fa")]
	public string? WhenFa { get; set; }

	[JsonPropertyName("bought")]
	public string? Bought { get; set; }

	[JsonPropertyName("amount")]
	public long Amount { get; set; }
}
