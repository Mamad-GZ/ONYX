using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class RefTxDto
{
	[JsonPropertyName("kind")]
	public string? Kind { get; set; }

	[JsonPropertyName("title")]
	public string? Title { get; set; }

	[JsonPropertyName("when_fa")]
	public string? WhenFa { get; set; }

	[JsonPropertyName("amount")]
	public long Amount { get; set; }

	[JsonPropertyName("status")]
	public string? Status { get; set; }
}
