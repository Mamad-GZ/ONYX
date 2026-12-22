using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ONYX.App.Models;

namespace ONYX.App.Services;

public static class TelegramCommandRouter
{
	private sealed class Pending
	{
		public string Id = string.Empty;

		public long ChatId;

		public int MessageId;

		public string Name = string.Empty;

		public string[] Args = Array.Empty<string>();

		public string Summary = string.Empty;

		public string Ctx = "main";

		public DateTime ExpiresUtc;
	}

	private static readonly object Gate = new object();

	private static readonly Dictionary<string, TelegramCommandSpec> _byName = new Dictionary<string, TelegramCommandSpec>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, Pending> _pending = new Dictionary<string, Pending>(StringComparer.Ordinal);

	private static AgentSettingsService? _settings;

	// Telegram RGB panel: action is "status" | "on" | "off"; the sink
	// applies it and returns the refreshed panel text plus an inline keyboard
	// (empty keyboard = plain reply). Wired by MainWindow to RgbPanelAsync.
	public static Func<string, Task<(string Text, string Keyboard)>>? RgbPanelSink { get; set; }

	public static void Bind(AgentSettingsService settings)
	{
		lock (Gate)
		{
			_settings = settings;
		}
		TelegramBotService.Dispatcher = HandleAsync;
	}

	public static void Register(TelegramCommandSpec spec)
	{
		if (string.IsNullOrWhiteSpace(spec.Name))
		{
			return;
		}
		lock (Gate)
		{
			_byName[spec.Name.Trim().TrimStart('/')] = spec;
		}
	}

	public static void Register(string name, string summary, string usage, bool sensitive, Func<string[], Task<string>> handler)
	{
		Register(new TelegramCommandSpec
		{
			Name = name,
			Summary = summary,
			Usage = usage,
			Sensitive = sensitive,
			Handler = handler
		});
	}

	private static string T(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	private static AgentSettings? CurrentSettings()
	{
		lock (Gate)
		{
			return _settings?.Settings;
		}
	}

	public static async Task<string?> HandleAsync(TelegramUpdate update)
	{
		AgentSettingsService settings;
		lock (Gate)
		{
			settings = _settings;
		}
		AgentSettings s = settings?.Settings ?? new AgentSettings();
		if (update.IsCallback)
		{
			return await HandleCallbackAsync(settings, s, update).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!TelegramBotService.IsAuthorized(update.ChatId, s))
		{
			return null;
		}
		if (!TryParse(update.Text, out var name, out var args))
		{
			await PanelShowAsync(settings, s, TelegramBotMenu.MainMenuText(), TelegramBotMenu.MainMenuJson(), 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		TelegramCommandSpec value;
		lock (Gate)
		{
			_byName.TryGetValue(name, out value);
		}
		if (value == null)
		{
			await PanelShowAsync(settings, s, "❓ " + T("دستور ناشناخته.", "Unknown command.") + "\n\n" + TelegramBotMenu.MainMenuText(), TelegramBotMenu.MainMenuJson(), 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		LogService.Info("telegram: /" + name + ((args.Length != 0) ? (" " + string.Join(" ", args)) : string.Empty) + " chat=" + update.ChatId);
		if (value.Sensitive)
		{
			await AskConfirmationAsync(settings, s, update, value, args, "main").ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		if (string.Equals(value.Name, "rgb", StringComparison.OrdinalIgnoreCase))
		{
			await ShowRgbPanelAsync(settings, s, args, null).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		string text = await ExecuteAsync(value, args).ConfigureAwait(continueOnCapturedContext: false);
		if (text.Length != 0)
		{
			await PanelShowAsync(settings, s, text, TelegramBotMenu.ResultJson("main"), 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
		}
		return null;
	}

	private static async Task<string> ExecuteAsync(TelegramCommandSpec spec, string[] args)
	{
		try
		{
			LogService.Info("telegram: exec /" + spec.Name + ((args.Length != 0) ? (" " + string.Join(" ", args)) : string.Empty));
			return (await spec.Handler(args).ConfigureAwait(continueOnCapturedContext: false)) ?? string.Empty;
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram cmd /" + spec.Name + ": " + ex.GetType().Name + " " + ex.Message);
			return "خطا در اجرای /" + spec.Name + " (" + ex.GetType().Name + ")";
		}
	}

	// Renders text+keyboard onto the single persistent panel message. tapped is
	// only set for callback-originated updates (the tapped message IS the panel);
	// text-command flows pass 0 and reuse the tracked panel. forceSend shows a
	// result as a fresh message ONLY when editing is impossible (no panel yet or
	// the edit itself failed) - handled inside TelegramBotPanel.
	private static async Task PanelShowAsync(AgentSettingsService? svc, AgentSettings s, string text, string keyboard, int tapped, bool forceSend, string? answerCb = null)
	{
		if (svc != null)
		{
			await TelegramBotPanel.ShowAsync(svc, text, keyboard, tapped, forceSend).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			string text2 = await TelegramBotService.SendWithKeyboardAsync(s, text, keyboard).ConfigureAwait(continueOnCapturedContext: false);
			if (text2 != null)
			{
				LogService.Warn("telegram panel: " + text2);
			}
		}
		if (answerCb != null)
		{
			try
			{
				await TelegramBotService.AnswerCallbackAsync(s, answerCb, "OK", showAlert: false).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
	}

	private static async Task ShowRgbPanelAsync(AgentSettingsService? svc, AgentSettings s, string[] args, TelegramUpdate? u)
	{
		string action = "status";
		if (args.Length != 0)
		{
			string text = args[0].ToLowerInvariant();
			if (text == "on" || text == "off")
			{
				action = text;
			}
		}
		Func<string, Task<(string Text, string Keyboard)>> rgbPanelSink = RgbPanelSink;
		if (rgbPanelSink == null)
		{
			await PanelShowAsync(svc, s, T("ماژول RGB در دسترس نیست.", "The RGB module is not available."), TelegramBotMenu.MainMenuJson(), (u != null && u.IsCallback) ? u.MessageId : 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		(string text2, string keyboard) = await rgbPanelSink(action).ConfigureAwait(continueOnCapturedContext: false);
		if (keyboard.Length <= 0)
		{
			await PanelShowAsync(svc, s, text2, TelegramBotMenu.MainMenuJson(), (u != null && u.IsCallback) ? u.MessageId : 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		await PanelShowAsync(svc, s, text2, keyboard, (u != null && u.IsCallback) ? u.MessageId : 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<string> AskConfirmationAsync(AgentSettingsService? settingsService, AgentSettings s, TelegramUpdate update, TelegramCommandSpec spec, string[] args, string ctx)
	{
		Pending pending = new Pending
		{
			ChatId = update.ChatId,
			MessageId = (update.IsCallback ? update.MessageId : 0),
			Name = spec.Name,
			Args = args,
			Summary = spec.Usage,
			Ctx = ctx,
			ExpiresUtc = DateTime.UtcNow.AddSeconds(120.0)
		};
		string text;
		lock (Gate)
		{
			text = (pending.Id = Guid.NewGuid().ToString("N").Substring(0, 8));
			_pending[text] = pending;
			foreach (KeyValuePair<string, Pending> item in _pending.Where((KeyValuePair<string, Pending> kv) => kv.Value.ExpiresUtc < DateTime.UtcNow).ToList())
			{
				_pending.Remove(item.Key);
			}
		}
		string inlineKeyboardJson = "{\"inline_keyboard\":[[{\"text\":\"✅ " + T("تأیید", "Confirm") + "\",\"callback_data\":\"tgc:" + text + ":y\"},{\"text\":\"❌ " + T("انصراف", "Cancel") + "\",\"callback_data\":\"tgc:" + text + ":n\"}],[{\"text\":\"🏠 " + T("منوی اصلی", "Main menu") + "\",\"callback_data\":\"m:main\"}]]}";
		string text2 = "⚠\ufe0f " + T("اجرای دستور حساس:", "Sensitive command:") + "\n\n/" + spec.Usage + "\n\n" + spec.Summary + "\n\n" + T("۱۲۰ ثانیه فرصت دارید.", "You have 120 seconds to confirm.");
		await PanelShowAsync(settingsService, s, text2, inlineKeyboardJson, update.IsCallback ? update.MessageId : 0, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
		return string.Empty;
	}

	private static async Task<string?> HandleCallbackAsync(AgentSettingsService? settingsService, AgentSettings s, TelegramUpdate update)
	{
		string text = update.CallbackData ?? string.Empty;
		if (text.StartsWith("m:", StringComparison.Ordinal))
		{
			return await HandleMenuCallbackAsync(settingsService, s, update, text).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (text.StartsWith("rgbm:", StringComparison.Ordinal))
		{
			return await HandleRgbCallbackAsync(settingsService, s, update, text.Substring(5)).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!text.StartsWith("tgc:", StringComparison.Ordinal))
		{
			return null;
		}
		if (!TelegramBotService.IsAuthorized(update.ChatId, s))
		{
			return null;
		}
		string[] array = text.Split(':');
		if (array.Length < 3)
		{
			return null;
		}
		Pending pending;
		lock (Gate)
		{
			if (!_pending.TryGetValue(array[1], out pending))
			{
				pending = null;
			}
			else
			{
				_pending.Remove(array[1]);
			}
		}
		bool accepted = string.Equals(array[2], "y", StringComparison.OrdinalIgnoreCase);
		string answer = (accepted ? "✅ " + T("تأیید شد", "Confirmed") : "❌ " + T("لغو شد", "Cancelled"));
		try
		{
			string text2 = await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, answer, showAlert: false).ConfigureAwait(continueOnCapturedContext: false);
			if (text2 != null)
			{
				LogService.Warn("telegram answer callback: " + text2);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram answer callback: " + ex.GetType().Name + " " + ex.Message);
		}
		string ctx = ((pending?.Ctx?.Length > 0) ? pending.Ctx : "main");
		if (pending == null)
		{
			return null;
		}
		if (!accepted)
		{
			await PanelShowAsync(settingsService, s, TelegramBotMenu.CategoryText(ctx), TelegramBotMenu.CategoryJson(ctx), update.MessageId, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		TelegramCommandSpec value;
		lock (Gate)
		{
			_byName.TryGetValue(pending.Name, out value);
		}
		if (value == null)
		{
			return null;
		}
		if (pending.ExpiresUtc < DateTime.UtcNow)
		{
			await PanelShowAsync(settingsService, s, "⌛ " + T("این درخواست تأیید منقضی شده بود.", "This confirmation had expired."), TelegramBotMenu.MainMenuJson(), update.MessageId, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		string text3 = await ExecuteAsync(value, pending.Args).ConfigureAwait(continueOnCapturedContext: false);
		if (text3.Length > 0)
		{
			await PanelShowAsync(settingsService, s, text3, TelegramBotMenu.ResultJson(ctx), update.MessageId, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
		}
		return null;
	}

	private static async Task<string?> HandleMenuCallbackAsync(AgentSettingsService? settingsService, AgentSettings s, TelegramUpdate update, string data)
	{
		if (!TelegramBotService.IsAuthorized(update.ChatId, s))
		{
			await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, "⛔", showAlert: true).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		string[] array = data.Split(':');
		string kind = (array.Length > 1) ? array[1] : string.Empty;
		switch (kind)
		{
		case "main":
			await PanelShowAsync(settingsService, s, TelegramBotMenu.MainMenuText(), TelegramBotMenu.MainMenuJson(), update.MessageId, forceSend: false, answerCb: update.CallbackQueryId ?? string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		case "cat":
		{
			string id = (array.Length > 2) ? array[2] : string.Empty;
			await PanelShowAsync(settingsService, s, TelegramBotMenu.CategoryText(id), TelegramBotMenu.CategoryJson(id), update.MessageId, forceSend: false, answerCb: update.CallbackQueryId ?? string.Empty).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		case "run":
		{
			string ctx = (array.Length > 2) ? array[2] : "main";
			string name = (array.Length > 3) ? array[3] : string.Empty;
			TelegramCommandSpec value;
			lock (Gate)
			{
				_byName.TryGetValue(name, out value);
			}
			if (value == null)
			{
				await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, "❓", showAlert: true).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
			await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, "⏳", showAlert: false).ConfigureAwait(continueOnCapturedContext: false);
			if (string.Equals(value.Name, "rgb", StringComparison.OrdinalIgnoreCase))
			{
				await ShowRgbPanelAsync(settingsService, s, Array.Empty<string>(), update).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
			if (value.Sensitive)
			{
				await AskConfirmationAsync(settingsService, s, update, value, Array.Empty<string>(), ctx).ConfigureAwait(continueOnCapturedContext: false);
				return null;
			}
			string text = await ExecuteAsync(value, Array.Empty<string>()).ConfigureAwait(continueOnCapturedContext: false);
			if (text.Length != 0)
			{
				await PanelShowAsync(settingsService, s, text, TelegramBotMenu.ResultJson(ctx), update.MessageId, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
			}
			return null;
		}
		default:
			return null;
		}
	}

	private static async Task<string?> HandleRgbCallbackAsync(AgentSettingsService? settingsService, AgentSettings s, TelegramUpdate update, string action)
	{
		if (!TelegramBotService.IsAuthorized(update.ChatId, s))
		{
			await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, "⛔ " + T("این چت مجاز نیست.", "This chat is not authorized."), showAlert: true).ConfigureAwait(continueOnCapturedContext: false);
			return null;
		}
		Func<string, Task<(string Text, string Keyboard)>> rgbPanelSink = RgbPanelSink;
		if (rgbPanelSink == null)
		{
			return T("ماژول RGB در دسترس نیست.", "The RGB module is not available.");
		}
		if (!string.Equals(action, "on", StringComparison.OrdinalIgnoreCase) && !string.Equals(action, "off", StringComparison.OrdinalIgnoreCase))
		{
			action = "status";
		}
		(string text, string keyboard) = await rgbPanelSink(action).ConfigureAwait(continueOnCapturedContext: false);
		string answer = action switch { "on" => "💡 " + T("نورپردازی روشن", "RGB on"), "off" => "🌙 " + T("نورپردازی خاموش", "RGB off"), _ => "OK" };
		await TelegramBotService.AnswerCallbackAsync(s, update.CallbackQueryId ?? string.Empty, answer, showAlert: false).ConfigureAwait(continueOnCapturedContext: false);
		if (keyboard.Length <= 0)
		{
			return text;
		}
		await PanelShowAsync(settingsService, s, text, keyboard, update.MessageId, forceSend: false).ConfigureAwait(continueOnCapturedContext: false);
		return null;
	}

	private static bool TryParse(string text, out string name, out string[] args)
	{
		name = string.Empty;
		args = Array.Empty<string>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string[] array = text.Trim().Split(new char[4] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0 || !array[0].StartsWith("/", StringComparison.Ordinal))
		{
			return false;
		}
		string text2 = array[0].Substring(1);
		int num = text2.IndexOf('@');
		if (num >= 0)
		{
			text2 = text2.Substring(0, num);
		}
		if (text2.Length == 0)
		{
			return false;
		}
		name = text2.ToLowerInvariant();
		args = array.Skip(1).ToArray();
		return true;
	}

	public static string FormatNum(double value, int decimals = 1)
	{
		return value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
	}
}
