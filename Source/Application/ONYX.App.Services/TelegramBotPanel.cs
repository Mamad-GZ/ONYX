using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;

namespace ONYX.App.Services;

// Single persistent bot panel: the bot keeps exactly one message per bound chat.
// Menu pages, command results and confirmation prompts all edit that message via
// editMessageText; a new message is sent only when there is no tracked panel yet
// or the tracked message no longer exists (edit failed -> resend + re-track).
public static class TelegramBotPanel
{
	public static async Task<bool> ShowAsync(AgentSettingsService svc, string text, string keyboard, int tappedMessageId = 0, bool forceSend = false)
	{
		AgentSettings s = svc.Settings;
		if (text.Length > 3800)
		{
			text = text.Substring(0, 3800) + "\n\u2026";
		}
		int num = (tappedMessageId > 0) ? tappedMessageId : s.TelegramPanelMessageId;
		if (!forceSend && num > 0 && long.TryParse(TelegramBotService.ActiveChatIdOf(s), NumberStyles.Integer, CultureInfo.InvariantCulture, out var chat))
		{
			string text2 = await TelegramBotService.EditMessageAsync(s, chat, num, text, keyboard).ConfigureAwait(continueOnCapturedContext: false);
			if (text2 == null || text2.Contains("not modified", StringComparison.OrdinalIgnoreCase))
			{
				if (num != s.TelegramPanelMessageId)
				{
					s.TelegramPanelMessageId = num;
					svc.Save();
				}
				return true;
			}
			LogService.Info("telegram panel edit failed (" + text2 + "); re-sending");
		}
		(string error, int messageId) = await TelegramBotService.SendPanelBodyAsync(s, text, keyboard).ConfigureAwait(continueOnCapturedContext: false);
		if (error != null)
		{
			LogService.Warn("telegram panel: " + error);
			return false;
		}
		if (messageId > 0 && messageId != s.TelegramPanelMessageId)
		{
			s.TelegramPanelMessageId = messageId;
			svc.Save();
		}
		return true;
	}

	// Sends/edits the button menu and records that it was offered to the active
	// chat, so the post-pairing auto-welcome fires exactly once per connection.
	// Serialized against repeated /menu taps so a slow delete+send can never
	// interleave with a second one and leave two menus standing.
	private static readonly SemaphoreSlim MenuGate = new SemaphoreSlim(1, 1);

	// sendNew=true implements the manual /menu lifecycle: delete the current menu
	// message (if one exists), send a completely fresh one, track its id. Deletion
	// failures (already gone / no longer accessible) are logged and ignored: the
	// new menu is sent regardless. Default (false) keeps the edit-in-place flow
	// used by pairing welcome and the in-panel home button.
	public static async Task<bool> ShowMainMenuAsync(AgentSettingsService svc, bool sendNew = false)
	{
		if (!sendNew)
		{
			if (!await ShowAsync(svc, TelegramBotMenu.MainMenuText(), TelegramBotMenu.MainMenuJson()).ConfigureAwait(continueOnCapturedContext: false))
			{
				return false;
			}
			return await FinalizeMainMenuAsync(svc).ConfigureAwait(continueOnCapturedContext: false);
		}
		await MenuGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			AgentSettings s0 = svc.Settings;
			int panelId = s0.TelegramPanelMessageId;
			if (panelId > 0)
			{
				string derr = await TelegramBotService.TryDeletePanelMessageAsync(s0, panelId).ConfigureAwait(continueOnCapturedContext: false);
				if (derr != null)
				{
					LogService.Info("telegram: old menu delete skipped (" + derr + "); sending fresh menu anyway");
				}
				s0.TelegramPanelMessageId = 0;
				svc.Save();
			}
			if (!await ShowAsync(svc, TelegramBotMenu.MainMenuText(), TelegramBotMenu.MainMenuJson()).ConfigureAwait(continueOnCapturedContext: false))
			{
				return false;
			}
			return await FinalizeMainMenuAsync(svc).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			MenuGate.Release();
		}
	}

	private static async Task<bool> FinalizeMainMenuAsync(AgentSettingsService svc)
	{
		AgentSettings s = svc.Settings;
		// the panel is reachable now that the bot talks to this chat: pin the
		// persistent Menu button so the user can reopen it without typing
		await TelegramBotService.EnsureMenuButtonAsync(svc.Settings).ConfigureAwait(continueOnCapturedContext: false);
		AgentSettings s2 = svc.Settings;
		string chatId = TelegramBotService.ActiveChatIdOf(s2);
		if (chatId.Length > 0 && !string.Equals(chatId, s2.TelegramMenuOfferedChat, StringComparison.Ordinal))
		{
			s2.TelegramMenuOfferedChat = chatId;
			svc.Save();
		}
		return true;
	}
}
