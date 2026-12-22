namespace ONYX.App.Services;

public sealed class TelegramUpdate
{
	public long UpdateId { get; init; }

	public long ChatId { get; init; }

	public string ChatTitle { get; init; } = string.Empty;


	public string FromName { get; init; } = string.Empty;


	public string Text { get; init; } = string.Empty;


	public int MessageId { get; init; }

	public string? CallbackData { get; init; }

	public string? CallbackQueryId { get; init; }

	public bool IsCallback => CallbackQueryId != null;
}
