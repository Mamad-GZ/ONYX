using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class ClaimConfirmResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("status")]
	public string? Status { get; set; }

	[JsonPropertyName("device_token")]
	public string? DeviceToken { get; set; }

	[JsonPropertyName("telegram_id")]
	public long TelegramId { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }
}
