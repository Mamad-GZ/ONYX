using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class ClaimStatusResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("status")]
	public string? Status { get; set; }

	[JsonPropertyName("account")]
	public ClaimAccount? Account { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }

	[JsonPropertyName("recovery_supported")]
	public bool RecoverySupported { get; set; }

	[JsonPropertyName("recovery_ttl_seconds")]
	public int RecoveryTtlSeconds { get; set; }
}
