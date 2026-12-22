using System;

namespace ONYX.App.Services;

public sealed class TelegramPairingInfo
{
	public string Token { get; init; } = string.Empty;


	public DateTimeOffset ExpiresUtc { get; init; }

	public string DeepLink { get; init; } = string.Empty;


	public string QrDataUri { get; init; } = string.Empty;


	public string BotUsername { get; init; } = string.Empty;

}
