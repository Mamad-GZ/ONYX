using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class OnyxRenewalDto
{
	[JsonPropertyName("active")]
	public int Active { get; set; }

	[JsonPropertyName("ends_at_utc")]
	public string EndsAtUtc { get; set; } = string.Empty;

}
