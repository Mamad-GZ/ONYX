using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class AccountTelegramResponse : SimpleResponse
{
	[JsonPropertyName("telegram_status")]
	public string? TelegramStatus { get; set; }
}
