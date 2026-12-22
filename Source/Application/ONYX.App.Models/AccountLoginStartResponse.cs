using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class AccountLoginStartResponse : SimpleResponse
{
	[JsonPropertyName("has_password")]
	public bool HasPassword { get; set; }

	[JsonPropertyName("resend_in")]
	public int ResendIn { get; set; }

	[JsonPropertyName("code_len")]
	public int CodeLen { get; set; }

	[JsonPropertyName("retry_after")]
	public int RetryAfter { get; set; }
}
