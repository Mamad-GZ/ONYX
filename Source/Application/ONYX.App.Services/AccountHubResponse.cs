using System.Text.Json;
using System.Text.Json.Serialization;
using ONYX.App.Models;

namespace ONYX.App.Services;

public sealed class AccountHubResponse : SimpleResponse
{
	[JsonPropertyName("reason")]
	public string? Reason { get; set; }

	[JsonPropertyName("profile")]
	public JsonElement Profile { get; set; }

	[JsonPropertyName("devices")]
	public JsonElement Devices { get; set; }

	[JsonPropertyName("capabilities")]
	public JsonElement Capabilities { get; set; }

	[JsonPropertyName("reset_proof")]
	public string? ResetProof { get; set; }

	[JsonPropertyName("reauth_required")]
	public int ReauthRequired { get; set; }

	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; set; }

	[JsonPropertyName("resend_in")]
	public int ResendIn { get; set; }

	[JsonPropertyName("code_len")]
	public int CodeLength { get; set; }

	[JsonPropertyName("channel")]
	public string? Channel { get; set; }
}
