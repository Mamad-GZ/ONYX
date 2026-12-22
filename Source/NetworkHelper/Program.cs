using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;
using ONYX.HydroShift2LcdLab;
using ONYX.App;
using ONYX.NetworkHelper;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.NetworkHelper.Testing;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

[CompilerGenerated]
internal class Program
{
	private static async Task<int> Main(string[] args)
	{
		if (args != null && args.Length == 1 && args[0] == "--ping-adapter-diagnostic")
		{
			return await PingAdapterSelfTest.RunAsync();
		}
		if (ServiceRecovery.IsWatchdogCommand(args))
		{
			return ServiceRecovery.RunWatchdog(args);
		}
		if (args.Length != 0 && args[0] == "--hydroshift2-worker")
		{
			return HydroShift2Worker.Run(args);
		}
		if (args.Length == 1 && args[0] == "--system-work-selftest")
		{
			return SystemWorkSelftest.Run();
		}
		if (args.Length == 1 && string.Equals(args[0], "--cleanup", StringComparison.OrdinalIgnoreCase))
		{
			int value = FirewallRuleEngine.RestoreAllHelperRules();
			HelperLog.Info($"--cleanup removed {value} rules (uninstall)");
			if (HelperSelfClient.TryRestoreAll(out string summary))
			{
				Console.WriteLine("restore (via service): " + summary);
				HelperLog.Info("--cleanup restore via service: " + summary);
				return 0;
			}
			if (summary.Length > 0)
			{
				HelperLog.Warn("--cleanup service route unusable: " + summary);
			}
			SysRestoreResult sysRestoreResult = SysRestoreEngine.RestoreAll();
			Console.WriteLine("restore (direct): " + sysRestoreResult);
			Console.WriteLine("rgb block restored (direct): " + RgbConflictBlockRestore.FromDisk());
			return (!sysRestoreResult.Clean) ? 5 : 0;
		}
		if (args.Length == 1 && string.Equals(args[0], "--pipe-probe", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			bool flag = HelperSelfClient.TryProbe(out string summary2);
			Console.WriteLine($"pipe: reached={flag} {summary2}");
			return (!flag) ? 1 : 0;
		}
		if (args.Length == 1 && string.Equals(args[0], "--debloat-selftest", StringComparison.OrdinalIgnoreCase))
		{
			return SysServiceStartEngine.Selftest();
		}
		if (args.Length == 1 && string.Equals(args[0], "--debloat-rules-selftest", StringComparison.OrdinalIgnoreCase))
		{
			return SysServiceStartEngine.RulesSelftest();
		}
		if (args.Length == 1 && string.Equals(args[0], "--ram-release-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			string[] excludeNames = (Environment.GetEnvironmentVariable("ONYX_RAM_SELFTEST_KEEP") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Concat(new string[2] { "powershell.exe", "bash.exe" }).ToArray();
			int[] excludePids = new int[1] { Environment.ProcessId };
			bool flag2 = !RamReleaseEngine.ShouldSkipAuto(17179869184L, 8589934592L) && !RamReleaseEngine.ShouldSkipAuto(17179869184L, 1073741824L) && RamReleaseEngine.ShouldSkipAuto(51539607552L, 16106127360L) && !RamReleaseEngine.ShouldSkipAuto(51539607552L, 42949672960L) && !RamReleaseEngine.ShouldSkipAuto(0L, 0L);
			Console.WriteLine("auto-skip predicate: " + (flag2 ? "PASS" : "FAIL"));
			RamReleaseDto ramReleaseDto = RamReleaseEngine.Release(excludePids, null, excludeNames, manual: false, "selftest#auto");
			Console.WriteLine($"auto pass: note='{ramReleaseDto.Note}' trimmed={ramReleaseDto.Trimmed} (empty note = it really ran)");
			RamReleaseDto ramReleaseDto2 = RamReleaseEngine.Release(excludePids, null, excludeNames, manual: true, "selftest#1");
			Console.WriteLine($"ram-release-selftest: total={ramReleaseDto2.Total >> 20}MB in-use {ramReleaseDto2.Before >> 20}->{ramReleaseDto2.After >> 20}MB standby {ramReleaseDto2.StandbyBefore >> 20}->{ramReleaseDto2.StandbyAfter >> 20}MB free {ramReleaseDto2.FreeBefore >> 20}->{ramReleaseDto2.FreeAfter >> 20}MB trimmed={ramReleaseDto2.Trimmed} skipped={ramReleaseDto2.Skipped} (excluded={ramReleaseDto2.SkippedExcluded} protected={ramReleaseDto2.SkippedProtected} small={ramReleaseDto2.SkippedSmall} active={ramReleaseDto2.SkippedActive} regrow={ramReleaseDto2.SkippedRegrow}) denied={ramReleaseDto2.Denied} failed={ramReleaseDto2.Failed} purged={ramReleaseDto2.Purged} flushed={ramReleaseDto2.Flushed} modified {ramReleaseDto2.ModifiedBefore >> 20}->{ramReleaseDto2.ModifiedAfter >> 20}MB {ramReleaseDto2.Ms}ms");
			foreach (RamAppDto app in ramReleaseDto2.Apps)
			{
				Console.WriteLine($"  {app.Name}: {app.Freed >> 20}MB");
			}
			string text = JsonSerializer.Serialize(new HelperResponse
			{
				Ok = true,
				Op = "hw_ram_release",
				Ram = ramReleaseDto2,
				Applied = ramReleaseDto2.Trimmed,
				HelperVersion = "selftest"
			}, HelperJsonContext.Default.HelperResponse);
			Console.WriteLine("JSON " + text);
			HelperResponse helperResponse = JsonSerializer.Deserialize(text, HelperJsonContext.Default.HelperResponse);
			bool flag3 = RamReleaseEngine.Release(excludePids, null, excludeNames, manual: true, "selftest#1") == ramReleaseDto2;
			Console.WriteLine("dedupe within 5s (same nonce): " + (flag3 ? "same result returned" : "RE-RAN (bug)"));
			bool flag4 = RamReleaseEngine.Release(excludePids, null, excludeNames, manual: true, "selftest#2") != ramReleaseDto2;
			Console.WriteLine("new nonce within 5s: " + (flag4 ? "really re-ran" : "REPLAYED (bug)"));
			bool num = (flag2 & flag3 & flag4) && helperResponse?.Ram != null && helperResponse.Ram.Before == ramReleaseDto2.Before && helperResponse.Ram.Apps.Count == ramReleaseDto2.Apps.Count;
			if (ramReleaseDto2.Trimmed > 0)
			{
				Console.WriteLine("waiting 11s for the +10s follow-up line (see helper log)...");
				Thread.Sleep(11000);
			}
			Console.WriteLine(num ? "ram-release-selftest: ALL PASS" : "ram-release-selftest: JSON ROUND-TRIP FAILED");
			return (!num) ? 1 : 0;
		}
		if (args.Length == 1 && string.Equals(args[0], "--sys-restore-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			return SysRestoreSelfTest.Run();
		}
		if (args.Length >= 1 && string.Equals(args[0], "--cputemp-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			return CpuTempPickSelftest.Run(args.Any((string a) => string.Equals(a, "--live", StringComparison.OrdinalIgnoreCase)));
		}
		if (args.Length == 1 && string.Equals(args[0], "--sensorsnap-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			return SensorSnapshotSelftest.Run();
		}
		if (args.Length >= 1 && string.Equals(args[0], "--gpuhotspot-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			return GpuHotspotSelftest.Run(args.Any((string a) => string.Equals(a, "--live", StringComparison.OrdinalIgnoreCase)));
		}
		int fails;
		if (args.Length == 1 && string.Equals(args[0], "--gpulock-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			fails = 0;
			F("floor-is-not-the-ceiling", (GpuLockEngine.FloorFor(2595) == 2595) ? 2595 : 0, 0, "\ud83d\udd34 min==max بود؛ کف هرگز نباید برابر\u0650 سقف باشد");
			F("5070Ti-maxcool-2595", GpuLockEngine.FloorFor(2595), 1680, "۶۵٪ روی گام\u0650 ۱۵ مگاهرتز");
			F("4090-eff-2100", GpuLockEngine.FloorFor(2100), 1365, "کارت\u0650 شکایت\u0650 ۸");
			F("pascal-1700", GpuLockEngine.FloorFor(1700), 1095, "نسل\u0650 قدیمی\u200cتر، همان قاعده");
			F("laptop-3050-210", GpuLockEngine.FloorFor(210), 135, "کلاک\u0650 پایین\u0650 لپ\u200cتاپ هم باید کف بگیرد");
			F("zero-stays-zero", GpuLockEngine.FloorFor(0), 0, "قفلی نیست ⇒ کفی هم نیست");
			F("negative-stays-zero", GpuLockEngine.FloorFor(-100), 0, "ورودی\u0650 بی\u200cمعنی نباید عدد\u0650 باورپذیر بدهد");
			F("tiny-no-fake-floor", GpuLockEngine.FloorFor(10), 10, "زیر\u0650 دو گام کف\u0650 معنادار وجود ندارد");
			F("two-steps-gets-a-floor", GpuLockEngine.FloorFor(30), 15, "اولین هدفی که کف می\u200cپذیرد");
			F("one-step-no-floor", GpuLockEngine.FloorFor(15), 15, "یک گام ⇒ چیزی زیرش نیست");
			F("step-aligned-15", GpuLockEngine.FloorFor(3000) % 15, 0, "درایور روی گام\u0650 ۱۵ گرد می\u200cکند");
			int num2 = GpuLockEngine.FloorFor(2595);
			F("floor-below-ceiling", (num2 < 2595) ? 1 : 0, 1, "کف باید اکیدا کمتر از سقف باشد");
			F("sanity-accepts-range", (GpuLockEngine.FloorFor(2595) > 0 && num2 <= 2595) ? 1 : 0, 1, "بازه باید از sanity\u0650 SetLocked رد شود (min>0 و max>=min)");
			Console.WriteLine((fails == 0) ? "gpulock-selftest: ALL PASS" : $"gpulock-selftest: {fails} FAILURE(S)");
			return (fails != 0) ? 1 : 0;
		}
		if (args.Length >= 1 && string.Equals(args[0], "--netusage-probe", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			int num3 = ((args.Length >= 2 && int.TryParse(args[1], out var result) && result > 0 && result <= 600) ? result : 20);
			using NetUsageTracker netUsageTracker = new NetUsageTracker();
			netUsageTracker.Start();
			if (!netUsageTracker.Running)
			{
				Console.WriteLine("ETW session FAILED: " + netUsageTracker.LastError);
				Console.WriteLine("(اگر Access Denied است، همین دستور را در PowerShell\u0650 Run as administrator اجرا کن)");
				return 3;
			}
			Console.WriteLine($"listening {num3}s on Microsoft-Windows-Kernel-Network …");
			Thread.Sleep(num3 * 1000);
			Console.WriteLine($"(پروسه\u200cهای ضبط\u200cشده از رویداد\u0650 شروع: {netUsageTracker.TrackedProcesses})");
			if (num3 >= 15)
			{
				Console.WriteLine($"⚠ بازه ≥ {15}s است، پس flush\u0650 خودکار حداقل یک\u200cبار انباشت را در دیتابیس");
				Console.WriteLine("  خالی کرده. دو بخش\u0650 «خام» و «نتیجه\u0654 نهایی» فقط ته\u200cمانده\u0654 بعد از آخرین");
				Console.WriteLine("  flush را نشان می\u200cدهند، نه کل\u0650 ضبط. برای دیدنشان: --netusage-probe 10");
			}
			IReadOnlyList<NetUsageTracker.PeekRow> readOnlyList = netUsageTracker.Peek();
			Console.WriteLine($"--- خام (قبل از نسبت\u200cدادن\u0650 پراکسی): {readOnlyList.Count} برنامه ---");
			foreach (NetUsageTracker.PeekRow item in readOnlyList.OrderByDescending((NetUsageTracker.PeekRow x) => x.Up + x.Down + x.LoUp + x.LoDown))
			{
				string value2 = ((item.Via.Length > 0) ? ("  →via " + item.Via) : "");
				Console.WriteLine($"  ext ↓{(double)item.Down / 1024.0,9:0.0} ↑{(double)item.Up / 1024.0,8:0.0} | loopback ↓{(double)item.LoDown / 1024.0,9:0.0} ↑{(double)item.LoUp / 1024.0,8:0.0} KB  {item.Name}{value2}");
			}
			List<NetUsageLive.Row> list = netUsageTracker.LiveSnapshot();
			Console.WriteLine();
			Console.WriteLine($"--- پنجره\u0654 زنده\u0654 ۶۰ ثانیه: {list.Count} برنامه ---");
			foreach (NetUsageLive.Row item2 in list.OrderByDescending((NetUsageLive.Row x) => x.Down10 + x.Up10))
			{
				string value3 = ((item2.Via.Length > 0) ? ("   ⤷ داخل\u0650 VPN: " + item2.Via) : "");
				double value4 = (double)(item2.Down10 + item2.Up10) * 8.0 / 1000000.0 / 1.0;
				int value5 = item2.Spark.Count((long x) => x > 0);
				Console.WriteLine($"  الان {value4,7:0.00} Mb/s | ۶۰ثانیه ↓{(double)item2.Down60 / 1024.0,9:0.0} ↑{(double)item2.Up60 / 1024.0,8:0.0} KB | خانه\u200cهای فعال {value5,2}/{60}  {item2.Name}{value3}");
			}
			IReadOnlyList<NetUsageStore.Sample> readOnlyList2 = netUsageTracker.Flush();
			Console.WriteLine($"\n--- نتیجه\u0654 نهایی (همان چیزی که ذخیره شد): {readOnlyList2.Count} برنامه ---");
			foreach (NetUsageStore.Sample item3 in readOnlyList2.OrderByDescending((NetUsageStore.Sample x) => x.Up + x.Down))
			{
				string value6 = ((item3.Via.Length > 0) ? ("   ⤷ داخل\u0650 VPN: " + item3.Via) : "");
				Console.WriteLine($"{(double)(item3.Down + item3.Up) / 1024.0,10:0.0} KB  ↓{(double)item3.Down / 1024.0,9:0.0}  ↑{(double)item3.Up / 1024.0,9:0.0}  {item3.Name}{value6}");
			}
			return 0;
		}
		int fails2;
		if (args.Length == 1 && string.Equals(args[0], "--liveattr-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			NetUsageTracker.AppIdentity id = Id("exe:chrome", "chrome");
			NetUsageTracker.AppIdentity id2 = Id("exe:sing-box", "sing-box");
			List<NetUsageStore.Sample> source = NetUsageTracker.Resolve(new List<NetUsageTracker.Acc>
			{
				new NetUsageTracker.Acc
				{
					Id = id,
					Via = "exe:sing-box",
					LoDown = 150000L,
					LoUp = 15000L
				},
				new NetUsageTracker.Acc
				{
					Id = id2,
					Via = "",
					Down = 150000L,
					Up = 15000L
				}
			}, new NetUsageTracker.ResolveMemory());
			long num4 = source.Sum((NetUsageStore.Sample x) => x.Down);
			long num5 = source.Sum((NetUsageStore.Sample x) => x.Up);
			long num6 = source.Where((NetUsageStore.Sample x) => x.AppKey == "exe:chrome").Sum((NetUsageStore.Sample x) => x.Down);
			NetUsageTracker.ResolveMemory memory = new NetUsageTracker.ResolveMemory();
			long num7 = 0L;
			long num8 = 0L;
			long num9 = 0L;
			for (int num10 = 0; num10 < 15; num10++)
			{
				List<NetUsageStore.Sample> source2 = NetUsageTracker.Resolve(new List<NetUsageTracker.Acc>
				{
					new NetUsageTracker.Acc
					{
						Id = id,
						Via = "exe:sing-box",
						LoDown = 10000L,
						LoUp = 1000L
					},
					new NetUsageTracker.Acc
					{
						Id = id2,
						Via = "",
						Down = 10000L,
						Up = 1000L
					}
				}, memory);
				num7 += source2.Sum((NetUsageStore.Sample x) => x.Down);
				num8 += source2.Sum((NetUsageStore.Sample x) => x.Up);
				num9 += source2.Where((NetUsageStore.Sample x) => x.AppKey == "exe:chrome").Sum((NetUsageStore.Sample x) => x.Down);
			}
			fails2 = 0;
			T("جمع\u0650 کل/بدون\u0650 افت", num7 == num4 && num8 == num5, $"۱۵×۱ثانیه ↓{num7} ↑{num8}  در برابر  ۱×۱۵ثانیه ↓{num4} ↑{num5}");
			T("نسبت\u200cدهی\u0650 VPN/دست\u200cنخورده", num9 == num6, $"سهم\u0650 کروم: تکه\u200cتکه {num9} در برابر یک\u200cجا {num6}");
			T("هیچ\u200cچیز پای پراکسی نماند", num9 == num7, $"همه\u0654 {num7} بایت باید پای مشتری بیفتد، نه sing-box");
			Console.WriteLine((fails2 == 0) ? "liveattr-selftest: ALL PASS" : $"liveattr-selftest: {fails2} FAILED");
			return (fails2 != 0) ? 1 : 0;
		}
		if (args.Length == 1 && string.Equals(args[0], "--rtssprofile-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			return RtssProfileSelfTest.Run();
		}
		if (args.Length == 1 && string.Equals(args[0], "--rgb-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			Environment.Exit(RgbSelftestRunner.RunAll(RgbHostKind.Helper, Console.Out));
		}
		if (args.Length == 1 && string.Equals(args[0], "--rgb-ram-probe", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			Environment.Exit(RgbRamProbeCli.Run(Console.Out));
		}
		if (args.Length == 1 && string.Equals(args[0], "--rgb-ram-demo", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			Environment.Exit(RgbRamDemoCli.Run(Console.Out));
		}
		if (args.Length == 1 && string.Equals(args[0], "--ops-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			List<(string, string)> list2 = (from f in typeof(HelperProtocol).GetFields(BindingFlags.Static | BindingFlags.Public)
				where f.IsLiteral && f.FieldType == typeof(string) && f.Name.StartsWith("Op")
				select (Name: f.Name, Value: (string)(f.GetRawConstantValue() ?? "")) into x
				where x.Value.Length > 0
				orderby x.Name
				select x).ToList();
			string text2 = "";
			string[] array = new string[2] { "HelperWorker.cs", "..\\..\\..\\HelperWorker.cs" };
			foreach (string path in array)
			{
				string path2 = Path.Combine(AppContext.BaseDirectory, path);
				if (File.Exists(path2))
				{
					text2 = File.ReadAllText(path2);
					break;
				}
			}
			if (text2.Length == 0)
			{
				string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "HelperWorker.cs"));
				if (File.Exists(fullPath))
				{
					text2 = File.ReadAllText(fullPath);
				}
			}
			if (text2.Length == 0)
			{
				Console.WriteLine("HelperWorker.cs پیدا نشد (این تست از سورس می\u200cخواند؛ از پوشه\u0654 پروژه اجرا کن)");
				return 2;
			}
			int num12 = 0;
			foreach (var (text3, text4) in list2)
			{
				if (text2.Contains("case HelperProtocol." + text3 + ":"))
				{
					bool flag5 = HelperProtocol.IsValidOp(text4);
					if (!flag5)
					{
						num12++;
					}
					Console.WriteLine($"{(flag5 ? "PASS" : "FAIL")}  {text3,-22} {text4,-22} " + (flag5 ? "هندلر دارد و معتبر است" : "\ud83d\udd34 هندلر دارد ولی در IsValidOp نیست ⇒ unknown_op"));
				}
			}
			Console.WriteLine((num12 == 0) ? "ops-selftest: ALL PASS" : $"ops-selftest: {num12} FAILED");
			return (num12 != 0) ? 1 : 0;
		}
		if (args.Length == 1 && string.Equals(args[0], "--netlive-json", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			Console.WriteLine(JsonSerializer.Serialize(new HelperResponse
			{
				Ok = true,
				LiveSlotSec = 1,
				LiveRateSec = 1,
				Live = new List<NetUsageLiveDto>
				{
					new NetUsageLiveDto
					{
						Key = "exe:chrome",
						Name = "Google Chrome",
						Exe = "C:\\chrome.exe",
						Via = "exe:sing-box",
						Up10 = 75000L,
						Down10 = 2300000L,
						Up60 = 430000L,
						Down60 = 13100000L,
						Spark = new long[3] { 10L, 20L, 30L }
					}
				}
			}));
			return 0;
		}
		int fails3;
		if (args.Length == 1 && string.Equals(args[0], "--netusagelive-selftest", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			fails3 = 0;
			NetUsageLive netUsageLive = new NetUsageLive();
			NetUsageTracker.ResolveMemory memory2 = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary = Bag();
			Put(concurrentDictionary, "exe:steam", Id2("exe:steam", "steam"), "", 0L, 1000L, 0L, 0L);
			netUsageLive.Tick(concurrentDictionary, memory2);
			Put(concurrentDictionary, "exe:steam", Id2("exe:steam", "steam"), "", 0L, 3000L, 0L, 0L);
			netUsageLive.Tick(concurrentDictionary, memory2);
			NetUsageLive.Row row = netUsageLive.Snapshot().FirstOrDefault((NetUsageLive.Row x) => x.Key == "exe:steam");
			T2("delta/no-double-count", (object)row != null && row.Down60 == 3000, $"۱۰۰۰ بعد ۳۰۰۰ ⇒ جمع\u0650 پنجره باید ۳۰۰۰ باشد نه ۴۰۰۰ (شد {row?.Down60})");
			NetUsageLive netUsageLive2 = new NetUsageLive();
			NetUsageTracker.ResolveMemory memory3 = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary2 = Bag();
			Put(concurrentDictionary2, "exe:steam", Id2("exe:steam", "steam"), "", 0L, 5000L, 0L, 0L);
			netUsageLive2.Tick(concurrentDictionary2, memory3);
			concurrentDictionary2.TryRemove("exe:steam", out var value7);
			Put(concurrentDictionary2, "exe:steam", Id2("exe:steam", "steam"), "", 0L, 700L, 0L, 0L);
			netUsageLive2.Tick(concurrentDictionary2, memory3);
			NetUsageLive.Row row2 = netUsageLive2.Snapshot().FirstOrDefault((NetUsageLive.Row x) => x.Key == "exe:steam");
			T2("delta/after-flush-reset", (object)row2 != null && row2.Down60 == 5700, $"۵۰۰۰ بعد ریست و ۷۰۰ ⇒ ۵۷۰۰ (شد {row2?.Down60})");
			NetUsageLive netUsageLive3 = new NetUsageLive();
			NetUsageTracker.ResolveMemory memory4 = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary3 = Bag();
			long num13 = 0L;
			for (int num14 = 0; num14 < 10; num14++)
			{
				num13 += 100;
				Put(concurrentDictionary3, "exe:steam", Id2("exe:steam", "steam"), "", 0L, num13, 0L, 0L);
				netUsageLive3.Tick(concurrentDictionary3, memory4);
			}
			NetUsageLive.Row row3 = netUsageLive3.Snapshot().First((NetUsageLive.Row x) => x.Key == "exe:steam");
			long num15 = 100L;
			long num16 = 100L * (long)Math.Min(10, 60);
			T2("rate-window/آخرین خانه\u200cها", row3.Down10 == num15 && row3.Down60 == num16, $"۱۰ تیک\u0650 ۱۰۰بایتی ⇒ نرخ {num15} و پنجره {num16} (شد {row3.Down10}/{row3.Down60})");
			NetUsageLive netUsageLive4 = new NetUsageLive();
			NetUsageTracker.ResolveMemory memory5 = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary4 = Bag();
			Put(concurrentDictionary4, "exe:old", Id2("exe:old", "old"), "", 0L, 9000L, 0L, 0L);
			netUsageLive4.Tick(concurrentDictionary4, memory5);
			concurrentDictionary4.TryRemove("exe:old", out value7);
			for (int num17 = 0; num17 < 60; num17++)
			{
				netUsageLive4.Tick(Bag(), memory5);
			}
			bool ok = netUsageLive4.Snapshot().All((NetUsageLive.Row x) => x.Key != "exe:old");
			T2("ring/expires-after-60s", ok, "بعد از ۳۰ تیک، ردیف\u0650 قدیمی از پنجره بیرون است");
			NetUsageLive netUsageLive5 = new NetUsageLive();
			NetUsageTracker.ResolveMemory memory6 = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary5 = Bag();
			NetUsageTracker.AppIdentity id3 = Id2("exe:chrome", "chrome");
			NetUsageTracker.AppIdentity id4 = Id2("exe:sing-box", "sing-box");
			Put(concurrentDictionary5, "exe:chrome|exe:sing-box", id3, "exe:sing-box", 0L, 0L, 0L, 4000L);
			Put(concurrentDictionary5, "exe:sing-box", id4, "", 0L, 4000L, 0L, 0L);
			netUsageLive5.Tick(concurrentDictionary5, memory6);
			List<NetUsageLive.Row> list3 = (from x in netUsageLive5.Snapshot()
				orderby x.Key
				select x).ToList();
			List<(string, long)> list4 = (from x in NetUsageTracker.Resolve(new List<NetUsageTracker.Acc>
				{
					new NetUsageTracker.Acc
					{
						Id = id3,
						Via = "exe:sing-box",
						LoDown = 4000L
					},
					new NetUsageTracker.Acc
					{
						Id = id4,
						Via = "",
						Down = 4000L
					}
				}, new NetUsageTracker.ResolveMemory())
				where x.Up > 0 || x.Down > 0
				group x by x.AppKey into g
				select (Key: g.Key, Down: g.Sum((NetUsageStore.Sample x) => x.Down)) into x
				orderby x.Key
				select x).ToList();
			bool ok2 = list3.Count == list4.Count && list3.Zip(list4).All(((NetUsageLive.Row First, (string Key, long Down) Second) t) => t.First.Key == t.Second.Key && t.First.Down60 == t.Second.Down);
			T2("vpn/same-as-flush-pipeline", ok2, "زنده: " + string.Join(", ", list3.Select((NetUsageLive.Row x) => $"{x.Key}={x.Down60}")) + "  |  flush: " + string.Join(", ", list4.Select(((string Key, long Down) x) => $"{x.Key}={x.Down}")));
			T2("vpn/credited-to-client", list3.Any((NetUsageLive.Row x) => x.Key == "exe:chrome" && x.Down60 > 0), "ترافیک\u0650 داخل\u0650 VPN باید پای کروم بیفتد، نه sing-box");
			NetUsageLive netUsageLive6 = new NetUsageLive();
			NetUsageTracker.ResolveMemory resolveMemory = new NetUsageTracker.ResolveMemory();
			ConcurrentDictionary<string, NetUsageTracker.Acc> concurrentDictionary6 = Bag();
			Put(concurrentDictionary6, "exe:chrome|exe:sing-box", Id2("exe:chrome", "chrome"), "exe:sing-box", 0L, 0L, 0L, 4000L);
			Put(concurrentDictionary6, "exe:sing-box", Id2("exe:sing-box", "sing-box"), "", 0L, 4000L, 0L, 0L);
			netUsageLive6.Tick(concurrentDictionary6, resolveMemory);
			T2("memory/read-only", resolveMemory.ProxySeenMs.Count == 0 && resolveMemory.Parent.Count == 0 && resolveMemory.TunnelCarrier.Count == 0, $"حافظه\u0654 مشترک باید خالی بماند (proxy={resolveMemory.ProxySeenMs.Count} parent={resolveMemory.Parent.Count} tunnel={resolveMemory.TunnelCarrier.Count})");
			Console.WriteLine((fails3 == 0) ? "netusagelive-selftest: ALL PASS" : $"netusagelive-selftest: {fails3} FAILED");
			return (fails3 != 0) ? 1 : 0;
		}
		if (args.Length >= 2 && string.Equals(args[0], "--wfp-probe", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Console.OutputEncoding = Encoding.UTF8;
			}
			catch
			{
			}
			string text5 = args[1];
			int num18 = ((args.Length >= 3 && int.TryParse(args[2], out var result2) && result2 > 0 && result2 <= 300) ? result2 : 20);
			if (!File.Exists(text5))
			{
				Console.WriteLine("file not found: " + text5);
				return 3;
			}
			Console.WriteLine($"blocking (WFP) «{Path.GetFileName(text5)}» for {num18}s …");
			if (!WfpBlockEngine.Block("ONYX_GM_wfpprobe", text5))
			{
				Console.WriteLine("FAILED: " + WfpBlockEngine.LastError);
				return 4;
			}
			Console.WriteLine($"blocked (filters={WfpBlockEngine.Count * 2}). حالا همان برنامه را تست کن (با VPN و بدون\u0650 VPN). {num18} ثانیه دیگر خودش آزاد می\u200cشود…");
			Thread.Sleep(num18 * 1000);
			WfpBlockEngine.UnblockAll();
			WfpBlockEngine.Close();
			Console.WriteLine("unblocked.");
			return 0;
		}
		if (args.Length != 0)
		{
			HelperLog.Warn("unknown arguments ignored; exiting");
			return 2;
		}
		try
		{
			HostApplicationBuilder hostApplicationBuilder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
			{
				Args = args,
				ContentRootPath = AppContext.BaseDirectory
			});
			hostApplicationBuilder.Services.AddWindowsService((WindowsServiceLifetimeOptions options) =>
			{
				options.ServiceName = InstallationIdentity.Current.ServiceName;
			});
			if (WindowsServiceHelpers.IsWindowsService())
			{
				hostApplicationBuilder.Services.AddSingleton<IHostLifetime, RgbWindowsServiceLifetime>();
			}
			hostApplicationBuilder.Services.AddHostedService<HelperWorker>();
			hostApplicationBuilder.Services.AddHostedService<AppLivenessWatchdog>();
			hostApplicationBuilder.Build().Run();
			return 0;
		}
		catch (Exception ex)
		{
			HelperLog.Error("host fatal error", ex);
			return 1;
		}
		static ConcurrentDictionary<string, NetUsageTracker.Acc> Bag()
		{
			return new ConcurrentDictionary<string, NetUsageTracker.Acc>(StringComparer.Ordinal);
		}
		void F(string name, int got, int want, string why)
		{
			bool flag6 = got == want;
			if (!flag6)
			{
				fails++;
			}
			Console.WriteLine($"{(flag6 ? "PASS" : "FAIL"),-4}  {name,-28} got {got,-6} want {want,-6} {why}");
		}
		static NetUsageTracker.AppIdentity Id(string k, string n)
		{
			return new NetUsageTracker.AppIdentity(k, n, n + ".exe", "");
		}
		static NetUsageTracker.AppIdentity Id2(string key, string name)
		{
			return new NetUsageTracker.AppIdentity(key, name, name + ".exe", "");
		}
		static NetUsageTracker.Acc Put(ConcurrentDictionary<string, NetUsageTracker.Acc> bag, string key, NetUsageTracker.AppIdentity id5, string via, long up, long down, long loUp = 0L, long loDown = 0L)
		{
			NetUsageTracker.Acc orAdd = bag.GetOrAdd(key, (string _) => new NetUsageTracker.Acc
			{
				Id = id5,
				Via = via
			});
			orAdd.Id = id5;
			orAdd.Via = via;
			orAdd.Up = up;
			orAdd.Down = down;
			orAdd.LoUp = loUp;
			orAdd.LoDown = loDown;
			return orAdd;
		}
		void T(string n, bool flag6, string why)
		{
			Console.WriteLine($"{(flag6 ? "PASS" : "FAIL")}  {n,-30}  {why}");
			if (!flag6)
			{
				fails2++;
			}
		}
		void T2(string name, bool flag6, string why)
		{
			Console.WriteLine($"{(flag6 ? "PASS" : "FAIL")}  {name,-34}  {why}");
			if (!flag6)
			{
				fails3++;
			}
		}
	}
}
