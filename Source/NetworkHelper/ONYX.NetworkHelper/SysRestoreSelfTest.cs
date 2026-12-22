using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class SysRestoreSelfTest
{
	private sealed record Target(string Id, string SubKey, string ValueName, int BlockValue, string Label);

	private static readonly Target[] Candidates = new Target[3]
	{
		new Target("store.noauto", "SOFTWARE\\Policies\\Microsoft\\WindowsStore", "AutoDownload", 2, "آپدیت\u0650 خودکار\u0650 اپ\u200cهای استور"),
		new Target("drv.searchorder", "SOFTWARE\\Policies\\Microsoft\\Windows\\DriverSearching", "SearchOrderConfig", 0, "آپدیت\u0650 خودکار\u0650 درایور"),
		new Target("push.notoast", "SOFTWARE\\Policies\\Microsoft\\Windows\\CurrentVersion\\PushNotifications", "NoCloudApplicationNotification", 1, "اعلان\u200cهای پوش")
	};

	private const int Seeded = 7;

	private static readonly string PolicyBackupPath = Path.Combine(SysBackupIo.Dir, "policy_backup.json");

	public static int Run()
	{
		Console.WriteLine("── تست\u0650 بازگردانی\u0650 سیاست\u200cهای ویندوز ──");
		Target target = PickWritableTarget();
		if ((object)target == null)
		{
			Console.WriteLine("هیچ\u200cکدام از کلیدهای نامزد قابل\u0650 نوشتن نبود.");
			Console.WriteLine("(اگر Access Denied است، همین دستور را در PowerShell\u0650 Run as administrator اجرا کن)");
			return 3;
		}
		Console.WriteLine($"هدف: HKLM\\{target.SubKey}\\{target.ValueName}   (شناسه: {target.Id} — {target.Label})");
		int? v;
		try
		{
			v = Read(target);
		}
		catch (Exception ex)
		{
			Console.WriteLine("خواندن\u0650 اولیه نشد: " + ex.Message);
			return 3;
		}
		Console.WriteLine("۱) مقدار\u0650 واقعی\u0650 فعلی روی این سیستم: " + Show(v) + "   ← آخر\u0650 تست عینا\u064b برمی\u200cگردد");
		bool flag = false;
		try
		{
			Write(target, 7);
			Console.WriteLine($"۲) مقدار\u0650 ساختگی\u0650 کاربر نوشته شد: {7}");
			ForgetBackup(target.Id);
			(int Applied, int Rejected) tuple = SysPolicyEngine.Set(new string[1] { target.Id });
			int item = tuple.Applied;
			int item2 = tuple.Rejected;
			int? num = Read(target);
			Console.WriteLine($"۳) سیاست اعمال شد (applied={item} rejected={item2}) → مقدار\u0650 کلید: {Show(num)}   (انتظار: {target.BlockValue})");
			if (item != 1 || num != target.BlockValue)
			{
				Console.WriteLine("   ✗ اعمال\u0650 سیاست انجام نشد؛ تست بی\u200cمعنی است.");
				return 4;
			}
			int? num2 = ReadBackup(target.Id);
			Console.WriteLine("۴) مقدار\u0650 قبلی روی دیسک ذخیره شد: " + PolicyBackupPath);
			Console.WriteLine("   → " + target.Id + " = " + Show(num2));
			if (num2 != 7)
			{
				Console.WriteLine("   ✗ پشتیبان مقدار\u0650 درست را نگه نداشت.");
				return 4;
			}
			SysRestoreResult value = SysRestoreEngine.RestoreAll();
			Console.WriteLine($"۵) بازگردانی\u0650 کامل اجرا شد → {value}");
			int? num3 = Read(target);
			Console.WriteLine($"۶) مقدار\u0650 کلید بعد از بازگردانی: {Show(num3)}   (انتظار: {7})");
			flag = num3 == 7;
			Console.WriteLine(flag ? "\n✓ قبول — کلید دقیقا\u064b به مقدار\u0650 قبلی\u200cاش برگشت، نه اینکه فقط پاک شود." : "\n✗ رد — کلید به مقدار\u0650 قبلی\u200cاش برنگشت.");
		}
		catch (Exception ex2)
		{
			Console.WriteLine("خطا: " + ex2);
		}
		finally
		{
			try
			{
				Write(target, v);
				ForgetBackup(target.Id);
				Console.WriteLine("۷) وضعیت\u0650 اولیه\u0654 سیستم برگردانده شد: " + Show(Read(target)));
			}
			catch (Exception ex3)
			{
				Console.WriteLine("بازگرداندن\u0650 وضعیت\u0650 اولیه نشد: " + ex3.Message);
			}
		}
		return (!flag) ? 1 : 0;
	}

	private static Target? PickWritableTarget()
	{
		Target[] candidates = Candidates;
		foreach (Target target in candidates)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(target.SubKey, writable: true);
				if (registryKey == null)
				{
					Console.WriteLine("  رد شد " + target.Id + ": کلید باز نشد");
					continue;
				}
				registryKey.SetValue(target.ValueName + "_ZzProbe", 1, RegistryValueKind.DWord);
				registryKey.DeleteValue(target.ValueName + "_ZzProbe", throwOnMissingValue: false);
				return target;
			}
			catch (Exception ex)
			{
				Console.WriteLine("  رد شد " + target.Id + ": " + ex.GetType().Name);
			}
		}
		return null;
	}

	private static string Show(int? v)
	{
		if (v.HasValue)
		{
			return v.Value.ToString();
		}
		return "«نبود»";
	}

	private static int? Read(Target t)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(t.SubKey);
		return registryKey?.GetValue(t.ValueName) as int?;
	}

	private static void Write(Target t, int? v)
	{
		using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(t.SubKey, writable: true) ?? throw new InvalidOperationException("cannot open " + t.SubKey);
		if (v.HasValue)
		{
			int valueOrDefault = v.GetValueOrDefault();
			registryKey.SetValue(t.ValueName, valueOrDefault, RegistryValueKind.DWord);
		}
		else
		{
			registryKey.DeleteValue(t.ValueName, throwOnMissingValue: false);
		}
	}

	private static Dictionary<string, int?> LoadBackupFile()
	{
		try
		{
			if (!File.Exists(PolicyBackupPath))
			{
				return new Dictionary<string, int?>(StringComparer.Ordinal);
			}
			return JsonSerializer.Deserialize<Dictionary<string, int?>>(File.ReadAllText(PolicyBackupPath)) ?? new Dictionary<string, int?>(StringComparer.Ordinal);
		}
		catch
		{
			return new Dictionary<string, int?>(StringComparer.Ordinal);
		}
	}

	private static int? ReadBackup(string id)
	{
		if (!LoadBackupFile().TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	private static void ForgetBackup(string id)
	{
		Dictionary<string, int?> dictionary = LoadBackupFile();
		if (!dictionary.Remove(id))
		{
			return;
		}
		try
		{
			SysBackupIo.Save(PolicyBackupPath, JsonSerializer.Serialize(dictionary));
		}
		catch
		{
		}
	}
}
