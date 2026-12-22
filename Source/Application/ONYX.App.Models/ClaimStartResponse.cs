using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class ClaimStartResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("code")]
	public string? Code { get; set; }

	[JsonPropertyName("deep_link")]
	public string? DeepLink { get; set; }

	[JsonPropertyName("expires_at")]
	public string? ExpiresAt { get; set; }

	[JsonPropertyName("ttl_seconds")]
	public int TtlSeconds { get; set; }

	[JsonPropertyName("recovery_supported")]
	public bool RecoverySupported { get; set; }

	[JsonPropertyName("recovery_ttl_seconds")]
	public int RecoveryTtlSeconds { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }
}
