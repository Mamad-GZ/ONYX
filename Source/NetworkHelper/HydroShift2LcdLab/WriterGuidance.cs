using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.HydroShift2LcdLab;

public static class WriterGuidance
{
	internal static readonly string[] LConnectServices = new string[2] { "LConnectServiceWatcher", "LConnectService" };

	internal static readonly string[] ManagedServiceNames = new string[3] { "LConnectService", "LConnectServiceWatcher", "SignalRgb.Service" };

	public static string CoolingServiceNotice => "سرویس\u200cهای فن و پمپ (از جمله ASUS) را متوقف نکنید. اگر برای خنک\u200cکاری به این برنامه\u200cها نیاز دارید، فقط گزارش را بفرستید.";

	public static List<WriterGuidanceItem> Build(InventoryReport report)
	{
		List<WriterGuidanceItem> list = new List<WriterGuidanceItem>();
		if (report == null || !report.ConflictScanComplete)
		{
			list.Add(Item("scan_incomplete", "بررسی برنامه\u200cها کامل نشد", "روی «بررسی دوباره» بزنید؛ اگر پیام باقی ماند، گزارش را بفرستید. تا کامل\u200cشدن بررسی، عکس ارسال نمی\u200cشود.", ""));
		}
		if (report == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (ProcessRecord item in report.Processes.Where((ProcessRecord x) => x.BlocksUpload))
		{
			hashSet.Add(Group(item.Name));
		}
		foreach (ServiceRecord item2 in report.Services.Where((ServiceRecord x) => x.BlocksUpload))
		{
			string text = Group(item2.Name);
			if (text == "unknown")
			{
				text = Group(item2.DisplayName);
			}
			hashSet.Add(text);
		}
		if (hashSet.Contains("lconnect"))
		{
			bool flag = report.Processes.Any((ProcessRecord x) => x.BlocksUpload && (Normalize(x.Name) == "lconnect" || Normalize(x.Name) == "lconnect3"));
			bool flag2 = report.Services.Any((ServiceRecord x) => x.BlocksUpload && !LConnectServices.Contains(x.Name, StringComparer.OrdinalIgnoreCase) && (Group(x.Name) == "lconnect" || Group(x.DisplayName) == "lconnect"));
			string[] array = LConnectServices.Where((string name) => report.Services.Any((ServiceRecord x) => x.BlocksUpload && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase))).ToArray();
			string text2 = (flag ? "از آیکن کنار ساعت، Quit را بزنید تا برنامه کامل بسته شود." : "پنجره\u0654 L-Connect بسته است؛ سرویس پس\u200cزمینه هنوز فعال است.");
			if (array.Length != 0)
			{
				text2 = text2 + "\r\nابزار با تأیید شما توقف موقت و بازگرداندن خودکار این سرویس\u200cها را انجام می\u200cدهد: «" + string.Join("»، «", array) + "».";
			}
			else if (!flag)
			{
				text2 += "\r\nسرویس مربوط به این فرایند پیدا نشد؛ دوباره بررسی کنید و اگر پیام باقی ماند، گزارش را بفرستید.";
			}
			if (flag2)
			{
				text2 = "نام سرویس پس\u200cزمینه\u0654 L-Connect قابل تأیید نیست؛ گزارش را بفرستید و سرویس ناشناس را متوقف نکنید.";
			}
			list.Add(Item("lconnect", "L-Connect", text2, "سرویس\u200cهایی که ابزار متوقف کند، پس از ثبت نتیجه یا انصراف خودکار بازگردانده می\u200cشوند.", flag2));
		}
		if (hashSet.Contains("onyx"))
		{
			bool flag3 = report.Processes.Any((ProcessRecord x) => x.BlocksUpload && Normalize(x.Name) == "onyx");
			bool flag4 = report.Services.Any((ServiceRecord x) => x.BlocksUpload && IsLegacyHelperName(x.Name)) || report.Processes.Any((ProcessRecord x) => x.BlocksUpload && IsLegacyHelperName(x.Name));
			string text3 = (flag3 ? "از آیکنش کنار ساعت، خروج کامل را بزنید." : "");
			if (flag4 || !flag3)
			{
				text3 = text3 + ((text3.Length == 0) ? "" : "\r\n") + "سرویس پس\u200cزمینه\u0654 اونیکس قابل تأیید نیست؛ همین گزارش را بفرستید. این سرویس را متوقف نکنید.";
			}
			list.Add(Item("onyx", "اونیکس", text3, flag3 ? "پس از آزمون، اونیکس را باز کنید." : "سرویس پس\u200cزمینه\u0654 اونیکس را روشن نگه دارید.", flag4 || !flag3));
		}
		if (hashSet.Contains("signalrgb"))
		{
			bool flag5 = report.Processes.Any((ProcessRecord x) => x.BlocksUpload && Normalize(x.Name) == "signalrgb");
			string text4 = (flag5 ? "روی آیکنش کنار ساعت راست\u200cکلیک و Quit را بزنید." : "سرویس پس\u200cزمینه هنوز فعال است.");
			bool flag6 = report.Services.Any((ServiceRecord x) => x.BlocksUpload && string.Equals(x.Name, "SignalRgb.Service", StringComparison.OrdinalIgnoreCase));
			string restart = "پس از آزمون، SignalRGB را باز کنید.";
			if (flag6)
			{
				text4 += "\r\nابزار با تأیید شما سرویس «SignalRgb.Service» را موقتا\u064b متوقف می\u200cکند و پس از ثبت نتیجه یا انصراف دوباره روشن می\u200cکند.";
				restart = "سرویس SignalRGB که ابزار متوقف کند خودکار بازگردانده می\u200cشود.";
			}
			else if (report.Services.Any((ServiceRecord x) => x.BlocksUpload && (Group(x.Name) == "signalrgb" || Group(x.DisplayName) == "signalrgb")))
			{
				text4 += "\r\nنام سرویس پس\u200cزمینه قابل تأیید نیست؛ همین گزارش را بفرستید و سرویس دیگری را متوقف نکنید.";
			}
			else if (!flag5)
			{
				text4 += "\r\nسرویس مربوط به این فرایند پیدا نشد؛ دوباره بررسی کنید و اگر پیام باقی ماند، گزارش را بفرستید.";
			}
			bool requiresSupport = report.Services.Any((ServiceRecord x) => x.BlocksUpload && !string.Equals(x.Name, "SignalRgb.Service", StringComparison.OrdinalIgnoreCase) && (Group(x.Name) == "signalrgb" || Group(x.DisplayName) == "signalrgb"));
			list.Add(Item("signalrgb", "SignalRGB", text4, restart, requiresSupport));
		}
		if (hashSet.Contains("openrgb"))
		{
			list.Add(Item("openrgb", "OpenRGB", "از OpenRGB کامل خارج شوید؛ اگر سرویس آن باقی ماند، گزارش را بفرستید. سپس «بررسی دوباره» را بزنید.", "پس از آزمون، OpenRGB را باز کنید."));
		}
		if (hashSet.Contains("fancontrol"))
		{
			list.Add(Item("fancontrol", "FanControl", "اگر کنترل فن\u200cها به FanControl وابسته است، آزمون را انجام ندهید. پس از انتقال کنترل به مادربرد، از خود FanControl خارج شوید و «بررسی دوباره» را بزنید.", "پس از آزمون، FanControl را باز کنید و کارکرد فن\u200cها را بررسی کنید."));
		}
		if (hashSet.Contains("lab"))
		{
			list.Add(Item("lab", "نسخه\u0654 دیگر ابزار آزمون", "پنجره\u0654 دیگر ابزار آزمون را ببندید و «بررسی دوباره» را بزنید.", ""));
		}
		if (hashSet.Contains("unknown"))
		{
			list.Add(Item("unknown", "برنامه یا سرویس دیگری فعال است", "نام آن برای تشخیص مالک نمایشگر کافی نیست؛ گزارش را بفرستید و سرویس\u200cهای ناشناس یا خنک\u200cکاری را متوقف نکنید.", "", requiresSupport: true));
		}
		return list;
	}

	public static IEnumerable<string> BuildLines(InventoryReport report)
	{
		return from x in Build(report)
			select x.Title + ": " + x.Instruction;
	}

	internal static bool HasKnownServices(InventoryReport report)
	{
		return report?.Services.Any((ServiceRecord x) => ManagedServiceNames.Contains(x.Name, StringComparer.OrdinalIgnoreCase)) ?? false;
	}

	private static WriterGuidanceItem Item(string key, string title, string instruction, string restart, bool requiresSupport = false)
	{
		return new WriterGuidanceItem
		{
			Key = key,
			Title = title,
			Instruction = instruction,
			RestartInstruction = restart,
			RequiresSupport = requiresSupport
		};
	}

	private static bool IsLegacyHelperName(string name)
	{
		string text = Normalize(name);
		if (!(text == "onyxnetworkhelper"))
		{
			return text == "onyxglobalnetworkhelper";
		}
		return true;
	}

	private static string Group(string name)
	{
		string text = Normalize(name);
		switch (text)
		{
		case "lconnect":
		case "lconnect3":
		case "lconnectservice":
		case "lconnectservicewatcher":
			return "lconnect";
		case "hydroshift2lcdlab":
		default:
			if (!IsLegacyHelperName(name))
			{
				switch (text)
				{
				case "signalrgb":
				case "signalrgbservice":
					return "signalrgb";
				case "openrgb":
					return "openrgb";
				default:
					if (DeviceIdentity.IsFanControlExecutable(name))
					{
						return "fancontrol";
					}
					return "unknown";
				}
			}
			goto case "onyx";
		case "onyx":
			return "onyx";
		}
	}

	private static string Normalize(string name)
	{
		return new string((name ?? "").Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
	}
}
