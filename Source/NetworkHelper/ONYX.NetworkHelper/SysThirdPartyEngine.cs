using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Text;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class SysThirdPartyEngine
{
	public enum Risk
	{
		Hidden,
		Never,
		Safe,
		Choose
	}

	public sealed record Item(string Key, string Name, string Publisher, long RamBytes, bool Running, Risk Risk, string Why);

	private static readonly string[] AntiCheat = new string[14]
	{
		"vgc", "vgk", "EasyAntiCheat", "BEService", "BattlEye", "BEDaisy", "FACEIT", "PnkBstr", "SGuard", "xigncode",
		"GameGuard", "nProtect", "AntiCheat", "EAAntiCheat"
	};

	private static readonly string[] NeverContains = new string[12]
	{
		"anticheat", "denuvo", "battleye", "easyanti", "punkbuster", "gameguard", "vanguard", "faceit", "ricochet", "xigncode",
		"nprotect", "steam"
	};

	private static readonly string[] Realtime = new string[23]
	{
		"NVDisplay", "nvcontainer", "NVIDIA", "AMD", "Radeon", "ati", "Intel", "igfx", "Nahimic", "Sonar",
		"SteelSeries", "Voicemeeter", "Waves", "Razer", "Rz", "Logi", "LGHUB", "Corsair", "iCUE", "Elgato",
		"Synapse", "Audio", "Realtek"
	};

	private static readonly string[] Vendor = new string[23]
	{
		"Asus", "asus", "ROG", "Armoury", "Aura", "Lighting", "GameSDK", "asComSvc", "MSI", "Gigabyte",
		"AORUS", "Dragon", "NZXT", "Cooler", "OpenRGB", "Lian", "Thermaltake", "DeepCool", "SteelSeries", "HP",
		"Dell", "Lenovo", "Killer"
	};

	private static readonly HashSet<string> Security = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"WinDefend", "WdNisSvc", "WdNisDrv", "WdFilter", "WdBoot", "Sense", "MDCoreSvc", "wscsvc", "SecurityHealthService", "SgrmBroker",
		"SgrmAgent", "webthreatdefsvc", "MsSecCore", "MsSecFlt", "MsSecWfp"
	};

	private static readonly string[] Ours = new string[5] { "ONYX", "AnyDesk", "TeamViewer", "RustDesk", "parsec" };

	private static readonly HashSet<string> KnownSafe = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"edgeupdate", "edgeupdatem", "gupdate", "gupdatem", "GoogleUpdaterService", "GoogleUpdaterInternalService", "brave", "AdobeARMservice", "AdobeUpdateService", "AGSService",
		"AGMService", "NvTelemetryContainer", "NvContainerTelemetry", "dbupdate", "dbupdatem", "SunJavaUpdateSched", "jucheck", "VSStandardCollectorService150", "VSStandardCollectorService160", "CCXProcess",
		"AdobeIPCBroker", "MMSSHOST"
	};

	private static readonly string[] UpdaterPrefixes = new string[18]
	{
		"GoogleUpdater", "gupdate", "edgeupdate", "AdobeARM", "AdobeUpdate", "AGSService", "AGMService", "CCXProcess", "SunJavaUpdate", "jucheck",
		"NvTelemetry", "dbupdate", "VSStandardCollectorService", "OverwolfUpdater", "EpicGamesUpdater", "AsusUpdateCheck", "LGHUBUpdaterService", "SQLTELEMETRY"
	};

	private const string ServicesRoot = "SYSTEM\\CurrentControlSet\\Services";

	private static string Norm(string? s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			bool flag;
			switch (c)
			{
			case ' ':
			case '-':
			case '.':
			case '_':
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
		}
		return stringBuilder.ToString();
	}

	private static bool NeverByName(string serviceName, string? displayName)
	{
		string text = Norm(serviceName);
		string text2 = Norm(displayName);
		string[] neverContains = NeverContains;
		foreach (string value in neverContains)
		{
			if (text.Contains(value, StringComparison.Ordinal) || text2.Contains(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsBrowserElevation(string name)
	{
		return name.EndsWith("ElevationService", StringComparison.OrdinalIgnoreCase);
	}

	private static bool Match(string name, string[] prefixes)
	{
		foreach (string value in prefixes)
		{
			if (name.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static (Risk Risk, string Why) Classify(string serviceName, string? imagePath, string? displayName = null)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (!string.IsNullOrEmpty(imagePath) && imagePath.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
		{
			return (Risk: Risk.Hidden, Why: "مال خود ویندوزه؛ از ردیف\u200cهای بالا مدیریتش کن.");
		}
		if (Security.Contains(serviceName))
		{
			return (Risk: Risk.Never, Why: "آنتی\u200cویروس ویندوزه و بهش دست نمی\u200cزنیم.");
		}
		if (NeverByName(serviceName, displayName))
		{
			return (Risk: Risk.Never, Why: "ضدتقلب یا سرویس\u0650 بازیه؛ بدون اون بازی بالا نمیاد یا بن می\u200cشی.");
		}
		if (Match(serviceName, AntiCheat))
		{
			return (Risk: Risk.Never, Why: "ضدتقلب بازی\u200cهاست؛ بدون اون بازی بالا نمیاد.");
		}
		if (Match(serviceName, Ours))
		{
			return (Risk: Risk.Never, Why: "برای کار خود برنامه یا اتصال از راه دور لازمه.");
		}
		if (Match(serviceName, Realtime))
		{
			return (Risk: Risk.Never, Why: "به صدا، تصویر یا درایور سخت\u200cافزارت وصله.");
		}
		if (Match(serviceName, Vendor))
		{
			return (Risk: Risk.Never, Why: "فن، نور و سخت\u200cافزار مادربردت رو کنترل می\u200cکنه.");
		}
		if (IsBrowserElevation(serviceName))
		{
			return (Risk: Risk.Never, Why: "مرورگرت کلید رمز کوکی\u200cهاش رو از این می\u200cگیره؛ بدون اون از حساب\u200cهات بیرون میای.");
		}
		if (Match(serviceName, UpdaterPrefixes) || KnownSafe.Contains(serviceName))
		{
			return (Risk: Risk.Safe, Why: "فقط دنبال آپدیت یا آمار می\u200cگرده.");
		}
		return (Risk: Risk.Choose, Why: "خودت بهتر می\u200cدونی لازمش داری یا نه.");
	}

	public static IReadOnlyList<Item> Services()
	{
		List<Item> list = new List<Item>();
		Dictionary<int, long> dictionary = RamByPid();
		HashSet<string> hashSet = new HashSet<string>(SysServiceStartEngine.Outstanding(), StringComparer.OrdinalIgnoreCase);
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
			string[] array = registryKey?.GetSubKeyNames() ?? Array.Empty<string>();
			foreach (string text in array)
			{
				try
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
					if (!(registryKey2?.GetValue("Start") is int num) || !(registryKey2.GetValue("Type") is int type) || !IncludeServiceStart(num, type, hashSet.Contains(text)))
					{
						continue;
					}
					string img = ((registryKey2.GetValue("ImagePath") as string) ?? string.Empty).Trim('"');
					string text2 = (registryKey2.GetValue("DisplayName") as string) ?? text;
					var (risk, why) = Classify(text, ExpandImage(img), text2);
					switch (risk)
					{
					case Risk.Hidden:
						goto end_IL_005c;
					case Risk.Never:
					{
						if (num == 2 || IsRunning(text, out var _))
						{
							break;
						}
						goto end_IL_005c;
					}
					}
					bool flag = IsRunning(text, out var pid2);
					list.Add(new Item(text, text2, PublisherOf(ExpandImage(img)), (flag && dictionary.TryGetValue(pid2, out var value)) ? value : 0, flag, risk, why));
					end_IL_005c:;
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Info("3p: services failed (" + ex.GetType().Name + ")");
		}
		return list.OrderByDescending((Item item) => item.RamBytes).ThenBy((Item item) => item.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	internal static bool IncludeServiceStart(int start, int type, bool owned)
	{
		bool flag = (type & 0x30) != 0;
		if (flag)
		{
			bool flag2 = (uint)(start - 2) <= 1u;
			flag = flag2 || ((start == 4) & owned);
		}
		return flag;
	}

	public static IReadOnlyList<string> OwnedButUnlisted(IReadOnlyList<string> owned, out int checkedCount)
	{
		checkedCount = 0;
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(from i in Services()
			select i.Key, StringComparer.OrdinalIgnoreCase);
		foreach (string item2 in owned)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + item2);
				if (registryKey == null || !(registryKey.GetValue("Type") is int num) || (num & 0x30) == 0)
				{
					continue;
				}
				string imagePath = ExpandImage(((registryKey.GetValue("ImagePath") as string) ?? string.Empty).Trim('"'));
				string displayName = (registryKey.GetValue("DisplayName") as string) ?? item2;
				Risk item = Classify(item2, imagePath, displayName).Risk;
				if ((uint)item > 1u)
				{
					checkedCount++;
					if (!hashSet.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private static string ExpandImage(string img)
	{
		if (string.IsNullOrEmpty(img))
		{
			return string.Empty;
		}
		try
		{
			string text = Environment.ExpandEnvironmentVariables(img);
			if (text.StartsWith("\\??\\", StringComparison.Ordinal))
			{
				string text2 = text;
				text = text2.Substring(4, text2.Length - 4);
			}
			int num = text.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
			return (num > 0) ? text.Substring(0, num + 4) : text;
		}
		catch
		{
			return img;
		}
	}

	private static string PublisherOf(string path)
	{
		try
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return string.Empty;
			}
			return FileVersionInfo.GetVersionInfo(path).CompanyName ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static bool IsRunning(string name, out int pid)
	{
		pid = 0;
		bool flag;
		try
		{
			using ServiceController serviceController = new ServiceController(name);
			ServiceControllerStatus status = serviceController.Status;
			flag = ((status == ServiceControllerStatus.StartPending || status == ServiceControllerStatus.Running) ? true : false);
			if (!flag)
			{
				flag = false;
			}
			else
			{
				pid = QueryPid(name);
				flag = true;
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	private static int QueryPid(string name)
	{
		try
		{
			using ManagementObject managementObject = new ManagementObject("Win32_Service.Name='" + name + "'");
			managementObject.Get();
			return Convert.ToInt32(managementObject["ProcessId"]);
		}
		catch
		{
			return 0;
		}
	}

	private static Dictionary<int, long> RamByPid()
	{
		Dictionary<int, long> dictionary = new Dictionary<int, long>();
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				dictionary[process.Id] = process.PrivateMemorySize64;
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		return dictionary;
	}

	public static bool IsChoosable(string name)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + name);
			if (registryKey == null)
			{
				return false;
			}
			string imagePath = ExpandImage(((registryKey.GetValue("ImagePath") as string) ?? string.Empty).Trim('"'));
			string displayName = (registryKey.GetValue("DisplayName") as string) ?? name;
			Risk item = Classify(name, imagePath, displayName).Risk;
			return (uint)(item - 2) <= 1u;
		}
		catch
		{
			return false;
		}
	}
}
