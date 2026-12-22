using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class AccountStateResponse : SimpleResponse
{
	[JsonPropertyName("next_step")]
	public string? NextStep { get; set; }

	[JsonPropertyName("token")]
	public string? Token { get; set; }

	[JsonPropertyName("expires_at")]
	public long ExpiresAt { get; set; }

	[JsonPropertyName("user")]
	public AccountUser? User { get; set; }

	[JsonPropertyName("attempts_left")]
	public int AttemptsLeft { get; set; }

	[JsonPropertyName("locked")]
	public bool Locked { get; set; }

	[JsonPropertyName("limit")]
	public int Limit { get; set; }

	[JsonPropertyName("active")]
	public int Active { get; set; }
}
