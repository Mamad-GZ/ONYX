using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.App.Services;

namespace ONYX.App;

public static class TelegramCommands
{
	public sealed class Deps
	{
		public AgentSettingsService Settings { get; init; }

		public HealthMonitorService Health { get; init; }

		public GameTrackerService GameTracker { get; init; }

		public PowerCommandService Power { get; init; }

		public NetworkEnforcementService NetEnforce { get; init; }

		public OverlayService Overlay { get; init; }

		public Func<double?> NetDown { get; init; } = () => (double?)null;


		public Func<double?> NetUp { get; init; } = () => (double?)null;

	}

	private static Deps? _d;

	private static bool _registered;

	private static string T(string fa, string en)
	{
		if (!UiLang.IsEn)
		{
			return fa;
		}
		return en;
	}

	private static string N(double value, int decimals = 1)
	{
		return value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
	}

	private static string C(float? value, string unit, string na = "—")
	{
		if (!value.HasValue)
		{
			return na;
		}
		return N(value.Value) + unit;
	}

	public static void Init(Deps d)
	{
		_d = d;
		if (_registered)
		{
			return;
		}
		_registered = true;
		TelegramCommandRouter.Register("help", T("راهنما و منوی دکمه‌ها", "Help and button menu"), "help", sensitive: false, async delegate
		{
			await TelegramBotPanel.ShowMainMenuAsync(d.Settings).ConfigureAwait(continueOnCapturedContext: false);
			return string.Empty;
		});
		TelegramCommandRouter.Register("menu", T("باز کردن پنل کنترل", "Open the control panel"), "menu", sensitive: false, async delegate
		{
			// manual /menu always yields ONE fresh menu message: the previous menu
			// is deleted first (best effort), the new id becomes the tracked panel
			await TelegramBotPanel.ShowMainMenuAsync(d.Settings, sendNew: true).ConfigureAwait(continueOnCapturedContext: false);
			return string.Empty;
		});
		TelegramCommandRouter.Register("revoke", T("لغو دسترسی این چت", "Revoke this chat"), "revoke", sensitive: true, delegate
		{
			TelegramBotService.Unpair(d.Settings);
			return Task.FromResult(T("دسترسی این چت لغو شد. برای اتصال دوباره از تنظیمات کد تازه بگیرید.", "This chat was revoked. Generate a new code in Settings to reconnect."));
		});
		TelegramCommandRouter.Register("status", T("وضعیت کلی سیستم", "Overall system status"), "status", sensitive: false, delegate
		{
			_ = d.Settings.Settings;
			HealthMonitorService health4 = d.Health;
			StringBuilder stringBuilder5 = new StringBuilder();
			stringBuilder5.AppendLine(T("وضعیت سیستم", "System status"));
			stringBuilder5.AppendLine("• " + T("پردازنده: ", "CPU: ") + C(health4.LastCpuTempC, "°C") + " · " + C(health4.LastCpuLoadPct, "%") + " · " + C(health4.LastCpuClockMhz, "MHz") + " · " + C(health4.LastCpuPowerW, "W"));
			stringBuilder5.AppendLine("• " + T("گرافیک: ", "GPU: ") + C(health4.LastGpuTempC, "°C") + " · " + C(health4.LastGpuLoadPct, "%") + " · " + C(health4.LastGpuClockMhz, "MHz") + " · " + C(health4.LastGpuFanPct, "%"));
			stringBuilder5.AppendLine("• " + T("هات\u200cاسپات: ", "Hotspot: ") + C(health4.LastGpuHotspotC, "°C") + " · " + T("قدرت: ", "Power: ") + C(health4.LastGpuPowerW, "W"));
			double value = ((double?)health4.LastRamUsedGb) ?? 0.0;
			double num5 = health4.RamTotalGb;
			stringBuilder5.AppendLine("• " + T("رم: ", "RAM: ") + ((num5 > 0.0) ? (N(value) + " / " + N(num5, 0) + " GB") : C(health4.LastRamUsedGb, " GB")));
			double? num6 = d.NetDown();
			double? num7 = d.NetUp();
			stringBuilder5.AppendLine("• " + T("شبکه: ", "Network: ") + ((num6.HasValue && num7.HasValue) ? (N(num6.Value) + " ↓ / " + N(num7.Value) + " ↑ Mbps") : "—"));
			stringBuilder5.AppendLine("• " + T("بازی فعال: ", "Active game: ") + (d.GameTracker.IsGameActive ? d.GameTracker.ActiveGameName : T("ندارد", "none")));
			stringBuilder5.AppendLine("• " + T("نمایشگر شناور: ", "Overlay: ") + (d.Overlay.Enabled ? (T("روشن", "on") + " (" + (d.Overlay.Mode switch {
				2 => T("همیشه", "Always"),
				_ => T("گیمینگ", "Gaming")
			}) + ")") : T("خاموش", "off")));
			return Task.FromResult(stringBuilder5.ToString());
		});
		TelegramCommandRouter.Register("cpu", T("دما و وضعیت پردازنده", "CPU temperature and load"), "cpu", sensitive: false, delegate
		{
			HealthMonitorService health3 = d.Health;
			return Task.FromResult(T("پردازنده", "CPU") + "\n• " + T("دما: ", "Temp: ") + C(health3.LastCpuTempC, "°C") + "\n• " + T("بار: ", "Load: ") + C(health3.LastCpuLoadPct, "%") + "\n• " + T("کلاک: ", "Clock: ") + C(health3.LastCpuClockMhz, "MHz") + "\n• " + T("قدرت: ", "Power: ") + C(health3.LastCpuPowerW, "W"));
		});
		TelegramCommandRouter.Register("gpu", T("دما و وضعیت کارت گرافیک", "GPU temperature and load"), "gpu", sensitive: false, delegate
		{
			HealthMonitorService health2 = d.Health;
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.AppendLine(T("گرافیک", "GPU"));
			stringBuilder4.AppendLine("• " + T("دما (لبه): ", "Edge: ") + C(health2.LastGpuTempC, "°C"));
			stringBuilder4.AppendLine("• " + T("هات\u200cاسپات: ", "Hotspot: ") + C(health2.LastGpuHotspotC, "°C"));
			stringBuilder4.AppendLine("• " + T("بار: ", "Load: ") + C(health2.LastGpuLoadPct, "%"));
			stringBuilder4.AppendLine("• " + T("کلاک هسته: ", "Core clock: ") + C(health2.LastGpuClockMhz, "MHz"));
			stringBuilder4.AppendLine("• " + T("کلاک حافظه: ", "Memory clock: ") + C(health2.LastGpuMemClockMhz, "MHz"));
			stringBuilder4.AppendLine("• " + T("فن: ", "Fan: ") + C(health2.LastGpuFanPct, "%") + " / " + C(health2.LastGpuFanRpm, "rpm"));
			stringBuilder4.AppendLine("• " + T("قدرت: ", "Power: ") + C(health2.LastGpuPowerW, "W"));
			stringBuilder4.AppendLine("• " + T("ولتاژ: ", "Voltage: ") + C(health2.LastGpuVoltageV, "V"));
			stringBuilder4.AppendLine("• VRAM: " + C(health2.LastGpuVramMb, " MB"));
			return Task.FromResult(stringBuilder4.ToString());
		});
		TelegramCommandRouter.Register("mem", T("وضعیت حافظه رم", "RAM usage"), "mem", sensitive: false, delegate
		{
			HealthMonitorService health = d.Health;
			double num3 = ((double?)health.LastRamUsedGb) ?? 0.0;
			double num4 = health.RamTotalGb;
			string text2 = ((num4 > 0.0) ? (N(num3) + " / " + N(num4, 0) + " GB  (" + N(num3 * 100.0 / num4, 0) + "%)") : C(health.LastRamUsedGb, " GB"));
			return Task.FromResult(T("رم: ", "RAM: ") + text2);
		});
		TelegramCommandRouter.Register("net", T("سرعت و وضعیت شبکه", "Network throughput and control"), "net", sensitive: false, delegate
		{
			double? num = d.NetDown();
			double? num2 = d.NetUp();
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.AppendLine(T("شبکه", "Network"));
			stringBuilder3.AppendLine("• " + T("دانلود: ", "Down: ") + (num.HasValue ? (N(num.Value) + " Mbps") : "—"));
			stringBuilder3.AppendLine("• " + T("آپلود: ", "Up: ") + (num2.HasValue ? (N(num2.Value) + " Mbps") : "—"));
			stringBuilder3.AppendLine("• " + T("کنترل شبکه: ", "Network control: ") + ((!d.NetEnforce.ResolvedCapability.HasValue) ? T("نامشخص", "unknown") : (d.NetEnforce.ResolvedCapability.Value ? T("در دسترس", "available") : T("در دسترس نیست", "unavailable"))));
			return Task.FromResult(stringBuilder3.ToString());
		});
		TelegramCommandRouter.Register("alerts", T("آخرین هشدارهای سیستم", "Recent system alerts"), "alerts", sensitive: false, delegate
		{
			List<AlertLogItem> alertLog = d.Settings.Settings.AlertLog;
			if (alertLog == null || alertLog.Count == 0)
			{
				return Task.FromResult(T("هشداری ثبت نشده است.", "No alerts recorded."));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(T("آخرین هشدارها", "Recent alerts"));
			foreach (AlertLogItem item in alertLog.Take(8))
			{
				stringBuilder.Append("• ").Append(item.AtUtc).Append(" · ")
					.Append(item.Type)
					.Append(" ")
					.Append(N(item.Value))
					.AppendLine();
			}
			return Task.FromResult(stringBuilder.ToString());
		});
		RegisterPower(d, "sleep", "sleep", T("خوابیدن سیستم", "Put the PC to sleep"));
		RegisterPower(d, "hibernate", "hibernate", T("هایبرنیت سیستم", "Hibernate the PC"));
		RegisterPower(d, "lock", "lock", T("قفل صفحه", "Lock the screen"));
		RegisterPower(d, "shutdown", "shutdown", T("خاموش کردن سیستم", "Shut the PC down"));
		RegisterPower(d, "restart", "restart", T("راه\u200cاندازی مجدد سیستم", "Restart the PC"));
		TelegramCommandRouter.Register("rgb", T("وضعیت RGB", "RGB status"), "rgb [on|off]", sensitive: false, (string[] _003Cp0_003E) => Task.FromResult(string.Empty));
	}

	private static void RegisterPower(Deps d, string name, string type, string summary)
	{
		TelegramCommandRouter.Register(name, summary, name, sensitive: true, (string[] args) => RunPowerAsync(d, type));
	}

	private static async Task<string> RunPowerAsync(Deps d, string type)
	{
		PowerActionResult powerActionResult = await d.Power.RunLocalAsync(type).ConfigureAwait(continueOnCapturedContext: false);
		if (powerActionResult.Ok)
		{
			return "✅ " + type + (powerActionResult.InProgress ? (" (" + T("در حال اجرا", "in progress") + ")") : string.Empty);
		}
		return "❌ " + type + " — " + powerActionResult.ErrorCode + " " + powerActionResult.ErrorMessage;
	}
}
