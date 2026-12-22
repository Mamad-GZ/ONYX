using System.Text;

namespace ONYX.App.Services;

// Telegram button interface: category menus rendered as inline keyboards.
// All navigation callbacks use the "m:" callback-data namespace and are
// dispatched by TelegramCommandRouter.HandleCallbackAsync. Command handlers
// themselves are untouched: buttons execute the very same registered specs
// (feature gates + sensitive-confirmation flows included).
public static class TelegramBotMenu
{
	public const string CallbackPrefix = "m:";

	private static string T(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	// ----- keyboard builders -----

	private static string Esc(string value)
	{
		return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string Btn(string text, string data)
	{
		return "{\"text\":\"" + Esc(text) + "\",\"callback_data\":\"" + Esc(data) + "\"}";
	}

	private static string Row(params string[] buttons)
	{
		return "[" + string.Join(",", buttons) + "]";
	}

	private static string Kb(params string[] rows)
	{
		return "{\"inline_keyboard\":[" + string.Join(",", rows) + "]}";
	}

	private static string HomeBtn()
	{
		return Btn(T("🏠 منوی اصلی", "🏠 Main menu"), "m:main");
	}

	// ----- text -----

	public static string MainMenuText()
	{
		return "ONYX Control Panel";
	}

	public static string CategoryText(string id)
	{
		switch (id)
		{
		case "mon":
			return T("📊 مانیتورینگ", "📊 Monitoring") + "\n" + T("نمایش زنده را انتخاب کنید:", "Pick a live view:");
		case "pwr":
			return T("⚡ برق", "⚡ Power") + "\n" + T("هر عملیات حساس نیاز به تأیید دارد.", "Every sensitive action asks for confirmation first.");
		case "set":
			return T("⚙️ تنظیمات", "⚙️ Settings") + "\n" + T("قطع اتصال نیاز به تأیید دارد.", "Disconnect asks for confirmation first.");
		default:
			return MainMenuText();
		}
	}

	// ----- keyboards -----

	public static string MainMenuJson()
	{
		return Kb(
			Row(Btn(T("🖥 وضعیت سیستم", "🖥 System overview"), "m:run:main:status")),
			Row(
				Btn(T("📊 مانیتورینگ", "📊 Monitoring"), "m:cat:mon"),
				Btn(T("💡 نورپردازی", "💡 RGB"), "m:run:main:rgb")
			),
			Row(Btn(T("⚡ برق", "⚡ Power"), "m:cat:pwr")),
			Row(
				Btn(T("🔔 هشدارها", "🔔 Alerts"), "m:run:main:alerts"),
				Btn(T("⚙️ تنظیمات", "⚙️ Settings"), "m:cat:set")
			)
		);
	}

	public static string CategoryJson(string id)
	{
		switch (id)
		{
		case "mon":
			return Kb(
				Row(
					Btn(T("🧠 پردازنده CPU", "🧠 CPU"), "m:run:mon:cpu"),
					Btn(T("🎮 کارت گرافیک", "🎮 GPU"), "m:run:mon:gpu")
				),
				Row(
					Btn(T("💾 حافظه رم", "💾 RAM"), "m:run:mon:mem"),
					Btn(T("🌐 شبکه", "🌐 Network"), "m:run:mon:net")
				),
				Row(HomeBtn())
			);
		case "pwr":
			return Kb(
				Row(
					Btn(T("🔒 قفل صفحه", "🔒 Lock"), "m:run:pwr:lock"),
					Btn(T("😴 خواب", "😴 Sleep"), "m:run:pwr:sleep")
				),
				Row(
					Btn(T("💤 هایبرنیت", "💤 Hibernate"), "m:run:pwr:hibernate"),
					Btn(T("🔄 راه\u200cاندازی مجدد", "🔄 Restart"), "m:run:pwr:restart")
				),
				Row(Btn(T("⏻ خاموش کردن", "⏻ Shut down"), "m:run:pwr:shutdown")),
				Row(HomeBtn())
			);
		case "set":
			return Kb(
				Row(Btn(T("🔌 قطع اتصال تلگرام", "🔌 Disconnect Telegram"), "m:run:set:revoke")),
				Row(HomeBtn())
			);
		default:
			return MainMenuJson();
		}
	}

	// Attached under a fresh command result sent from a menu page so the user
	// can navigate back without typing anything.
	public static string ResultJson(string ctx)
	{
		if (ctx != "mon" && ctx != "pwr" && ctx != "set")
		{
			return Kb(Row(HomeBtn()));
		}
		return Kb(Row(
			Btn(T("↩ بازگشت", "↩ Back"), "m:cat:" + ctx),
			HomeBtn()
		));
	}

	// Plain-text fallback used when a keyboard message cannot be delivered.
	public static string PlainList()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(T("دسته\u200cها: ", "Categories: "));
		stringBuilder.AppendLine("• " + T("وضعیت سیستم: /status", "System overview: /status"));
		stringBuilder.AppendLine("• " + T("مانیتورینگ: /cpu /gpu /mem /net", "Monitoring: /cpu /gpu /mem /net"));
		stringBuilder.AppendLine("• RGB: /rgb");
		stringBuilder.AppendLine("• " + T("برق: /lock /sleep /hibernate /restart /shutdown", "Power: /lock /sleep /hibernate /restart /shutdown"));
		stringBuilder.AppendLine("• " + T("هشدارها: /alerts", "Alerts: /alerts"));
		stringBuilder.AppendLine("• " + T("تنظیمات: /revoke", "Settings: /revoke"));
		return stringBuilder.ToString();
	}

	// ----- delivery helpers -----
}
