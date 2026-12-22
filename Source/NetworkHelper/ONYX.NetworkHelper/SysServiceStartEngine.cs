using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;

namespace ONYX.NetworkHelper;

internal static class SysServiceStartEngine
{
	private sealed class Prev
	{
		public int Start { get; set; }

		public bool Delayed { get; set; }

		public bool WasRunning { get; set; }
	}

	private struct DelayedAutoStartInfo
	{
		[MarshalAs(UnmanagedType.Bool)]
		public bool Delayed;
	}

	public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"DiagTrack", "dmwappushservice", "MapsBroker", "lfsvc", "RetailDemo", "Fax", "WMPNetworkSvc", "RemoteRegistry", "PcaSvc", "TrkWks",
		"WalletService", "wisvc", "PhoneSvc", "WpcMonSvc", "Spooler", "PrintNotify", "StiSvc", "bthserv", "BTAGService", "BthAvctpSvc",
		"XblAuthManager", "XblGameSave", "XboxNetApiSvc", "XboxGipSvc", "WerSvc", "wercplsupport", "diagnosticshub.standardcollector.service", "WdiServiceHost", "WdiSystemHost", "GpuEnergyDrv",
		"Telemetry", "WSearch", "SysMain"
	};

	private const int StartAuto = 2;

	private const int StartDisabled = 4;

	private static readonly string BackupPath = Path.Combine(SysBackupIo.Dir, "svcstart_backup.json");

	private static readonly object Gate = new object();

	private const uint ScManagerConnect = 1u;

	private const uint ServiceChangeConfig = 2u;

	private const uint ServiceNoChange = uint.MaxValue;

	private const uint ServiceConfigDelayedAutoStartInfo = 3u;

	internal static bool IsAllowedForTest(string name)
	{
		return IsAllowed(name);
	}

	private static bool IsAllowed(string name)
	{
		if (!Allowed.Contains(name))
		{
			return SysThirdPartyEngine.IsChoosable(name);
		}
		return true;
	}

	internal static bool MayRestore(string name, bool haveEvidence)
	{
		if (!haveEvidence)
		{
			return IsAllowed(name);
		}
		return true;
	}

	private static Dictionary<string, Prev> Load()
	{
		return new Dictionary<string, Prev>(SysBackupIo.LoadOrNew(BackupPath, () => new Dictionary<string, Prev>()), StringComparer.OrdinalIgnoreCase);
	}

	private static void Store(Dictionary<string, Prev> map)
	{
		SysBackupIo.Save(BackupPath, JsonSerializer.Serialize(map));
	}

	public static IReadOnlyList<string> Outstanding()
	{
		lock (Gate)
		{
			return Load().Keys.ToArray();
		}
	}

	private static int? ReadStart(string name, out bool delayed)
	{
		delayed = false;
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + name);
		if (registryKey == null)
		{
			return null;
		}
		if (!(registryKey.GetValue("Start") is int num) || num < 0 || num > 4)
		{
			throw new InvalidDataException("Service " + name + " has an unreadable/invalid Start value; keeping recovery record");
		}
		delayed = registryKey.GetValue("DelayedAutostart") is int num2 && num2 == 1;
		return num;
	}

	public static (int Applied, int Rejected) Disable(IReadOnlyList<string> names)
	{
		lock (Gate)
		{
			Dictionary<string, Prev> dictionary = Load();
			int num = 0;
			int num2 = 0;
			foreach (string name in names)
			{
				string text = (name ?? string.Empty).Trim();
				if (!IsAllowed(text))
				{
					HelperLog.Warn("svcstart rejected (not in list): " + text);
					num2++;
					continue;
				}
				try
				{
					int? num3 = ReadStart(text, out var delayed);
					if (!num3.HasValue)
					{
						HelperLog.Info("svcstart unchanged: name=" + text + " reason=absent");
						num++;
						continue;
					}
					bool flag = false;
					bool delayed2;
					try
					{
						using ServiceController serviceController = new ServiceController(text);
						ServiceControllerStatus status = serviceController.Status;
						delayed2 = ((status == ServiceControllerStatus.StartPending || status == ServiceControllerStatus.Running) ? true : false);
						flag = delayed2;
					}
					catch
					{
					}
					if (num3.Value != 4 && !dictionary.ContainsKey(text))
					{
						dictionary[text] = new Prev
						{
							Start = num3.Value,
							Delayed = delayed,
							WasRunning = flag
						};
						Store(dictionary);
					}
					if (num3.Value != 4)
					{
						ChangeStartType(text, 4, delayed: false);
					}
					if (flag)
					{
						try
						{
							using ServiceController serviceController2 = new ServiceController(text);
							if (serviceController2.CanStop)
							{
								serviceController2.Stop();
								serviceController2.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(1.0));
							}
						}
						catch (Exception ex)
						{
							HelperLog.Info($"svcstart: {text} disabled, stop deferred to reboot ({ex.Message})");
						}
					}
					int? num4 = ReadStart(text, out delayed2);
					if (num4 != 4)
					{
						HelperLog.Warn($"svcstart verify failed {text}: start={num4}");
						num2++;
					}
					else
					{
						int value = (dictionary.TryGetValue(text, out var value2) ? value2.Start : num3.Value);
						HelperLog.Info($"svcstart disabled: {text} (was start={value})");
						num++;
					}
				}
				catch (Exception ex2)
				{
					HelperLog.Warn("svcstart disable failed " + text + ": " + ex2.Message);
					num2++;
				}
			}
			HelperLog.Info($"svcstart disable: applied={num} rejected={num2}");
			return (Applied: num, Rejected: num2);
		}
	}

	public static (int Applied, int Rejected) Restore(IReadOnlyList<string> names)
	{
		return RestoreCore(names, null);
	}

	public static (int Applied, int Rejected) RestoreAll(List<string> failed)
	{
		return RestoreCore(Outstanding(), failed);
	}

	private static (int Applied, int Rejected) RestoreCore(IReadOnlyList<string> names, List<string>? failed)
	{
		lock (Gate)
		{
			Dictionary<string, Prev> dictionary = Load();
			bool flag = false;
			int num = 0;
			int num2 = 0;
			foreach (string name in names)
			{
				string text = (name ?? string.Empty).Trim();
				if (!MayRestore(text, dictionary.ContainsKey(text)))
				{
					num2++;
					failed?.Add("svcstart:" + text);
					continue;
				}
				if (!dictionary.TryGetValue(text, out var value))
				{
					num++;
					continue;
				}
				try
				{
					int? num3 = ReadStart(text, out var delayed);
					if (!num3.HasValue)
					{
						flag |= dictionary.Remove(text);
						num++;
						continue;
					}
					if (num3.Value != 4)
					{
						goto IL_0131;
					}
					ChangeStartType(text, value.Start, value.Delayed);
					if (ReadStart(text, out delayed) == value.Start)
					{
						goto IL_0131;
					}
					num2++;
					failed?.Add("svcstart:" + text);
					HelperLog.Warn("svcstart restore verify failed " + text);
					continue;
					IL_0131:
					if (value.WasRunning && ReadStart(text, out delayed) == value.Start)
					{
						using ServiceController serviceController = new ServiceController(text);
						if (serviceController.Status == ServiceControllerStatus.Stopped)
						{
							serviceController.Start();
						}
						try
						{
							serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(2.0));
						}
						catch (System.ServiceProcess.TimeoutException)
						{
						}
						serviceController.Refresh();
						if (serviceController.Status != ServiceControllerStatus.Running)
						{
							num2++;
							failed?.Add("svcstart:" + text);
							HelperLog.Warn($"svcstart restore pending name={text} status={serviceController.Status} original_start={value.Start}; keeping backup");
							continue;
						}
					}
					flag |= dictionary.Remove(text);
					num++;
				}
				catch (Exception ex2)
				{
					HelperLog.Warn("svcstart restore failed " + text + ": " + ex2.Message);
					num2++;
					failed?.Add("svcstart:" + text);
				}
			}
			if (flag)
			{
				Store(dictionary);
			}
			HelperLog.Info($"svcstart restore: applied={num} rejected={num2}");
			return (Applied: num, Rejected: num2);
		}
	}

	public static bool CreateRestorePoint(out string? error)
	{
		error = null;
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell\\v1.0\\powershell.exe"), "-NoProfile -NonInteractive -Command \"Checkpoint-Computer -Description 'ONYX' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop\"")
			{
				CreateNoWindow = true,
				UseShellExecute = false
			});
			if (process == null)
			{
				error = "spawn_failed";
				return false;
			}
			if (!process.WaitForExit(60000))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				error = "timeout";
				return false;
			}
			HelperLog.Info($"restore point: exit={process.ExitCode}");
			if (process.ExitCode != 0)
			{
				error = "exit_" + process.ExitCode;
			}
			return process.ExitCode == 0;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name;
			HelperLog.Warn("restore point failed: " + ex.Message);
			return false;
		}
	}

	public static int RulesSelftest()
	{
		int fails = 0;
		C($"closed list has {Allowed.Count} services", Allowed.Count == 33);
		string[] array = new string[21]
		{
			"WinDefend", "mpssvc", "wuauserv", "BITS", "UCPD", "DPS", "NetBT", "Dnscache", "Dhcp", "NlaSvc",
			"AudioSrv", "RpcSs", "EventLog", "Themes", "TokenBroker", "AppXSvc", "cbdhsvc", "TextInputManagementService", "vgc", "BEService",
			"EasyAntiCheat"
		};
		foreach (string text in array)
		{
			C("never in the list: " + text, !Allowed.Contains(text));
		}
		(int, int) tuple = Disable(new string[1] { "WinDefend" });
		C("disable rejects a name outside the list", tuple.Item1 == 0 && tuple.Item2 == 1);
		tuple = Restore(new string[1] { "WinDefend" });
		C("restore rejects a name outside the list", tuple.Item1 == 0 && tuple.Item2 == 1);
		C("restore is never blocked for a name we have evidence we changed", MayRestore("GoogleChromeElevationService", haveEvidence: true));
		C("restore of an unknown name without evidence is still refused", !MayRestore("WinDefend", haveEvidence: false));
		C("rejected name left no evidence", !Outstanding().Contains("WinDefend", StringComparer.OrdinalIgnoreCase));
		array = new string[4] { "svc.merge", "edge.nobg", "edge.noboost", "copilot.off" };
		foreach (string text2 in array)
		{
			C("policy id known to protocol and engine: " + text2, HelperProtocol.IsValidPolicyId(text2) && SysPolicyEngine.AllIds.Contains(text2));
		}
		array = new string[3] { "sys_svcstart_disable", "sys_svcstart_restore", "sys_restore_point" };
		foreach (string text3 in array)
		{
			C("op is valid: " + text3, HelperProtocol.IsValidOp(text3));
		}
		byte[] array2 = LocalGpoEngine.Serialize(new List<LocalGpoEngine.Entry>
		{
			new LocalGpoEngine.Entry("SOFTWARE\\Policies\\Microsoft\\Windows\\WindowsUpdate", "NoAutoUpdate", 4, BitConverter.GetBytes(1)),
			new LocalGpoEngine.Entry("Software\\Policies\\Foo", "Text", 1, Encoding.Unicode.GetBytes("a;b]c\0")),
			new LocalGpoEngine.Entry("SOFTWARE\\Policies\\Microsoft\\Dsh", "AllowNewsAndInterests", 4, BitConverter.GetBytes(0))
		});
		List<LocalGpoEngine.Entry> list = LocalGpoEngine.Parse(array2);
		C("registry.pol round-trips byte-exact", list != null && LocalGpoEngine.Serialize(list).AsSpan().SequenceEqual(array2));
		C("registry.pol keeps data that contains ';' and ']'", list != null && list.Count == 3 && list[1].Data.Length == 12);
		C("registry.pol with a wrong header is refused", LocalGpoEngine.Parse(new byte[9] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }) == null);
		C("registry.pol cut mid-entry is refused", LocalGpoEngine.Parse(array2.AsSpan(0, array2.Length - 3).ToArray()) == null);
		List<LocalGpoEngine.Entry> list2 = LocalGpoEngine.Parse(array2.AsSpan(0, 8).ToArray());
		C("registry.pol with only a header is an empty list", list2 != null && list2.Count == 0);
		C("anti-cheat is never touchable", SysThirdPartyEngine.Classify("vgc", null).Risk == SysThirdPartyEngine.Risk.Never);
		C("Defender is never touchable", SysThirdPartyEngine.Classify("WinDefend", null).Risk == SysThirdPartyEngine.Risk.Never);
		C("fan and RGB control is never touchable", SysThirdPartyEngine.Classify("AsusFanControlService", null).Risk == SysThirdPartyEngine.Risk.Never);
		C("the GPU stack is never touchable", SysThirdPartyEngine.Classify("NVDisplay.ContainerLocalSystem", null).Risk == SysThirdPartyEngine.Risk.Never);
		C("our own helper is never touchable", SysThirdPartyEngine.Classify("ONYXNetworkHelper", null).Risk == SysThirdPartyEngine.Risk.Never);
		C("a service under the Windows folder is hidden, not listed", SysThirdPartyEngine.Classify("Whatever", Path.Combine(Environment.SystemDirectory, "x.exe")).Risk == SysThirdPartyEngine.Risk.Hidden);
		C("a versioned updater name still reads as safe", SysThirdPartyEngine.Classify("GoogleUpdaterService152.0.7933.0", "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Safe);
		C("anything else is the user's call", SysThirdPartyEngine.Classify("SomeVendorSvc", "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Choose);
		array = new string[3] { "GoogleChromeElevationService", "MicrosoftEdgeElevationService", "BraveElevationService" };
		foreach (string text4 in array)
		{
			C("browser key service is never touchable: " + text4, SysThirdPartyEngine.Classify(text4, "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Never);
		}
		C("Office Click-to-Run is not labelled harmless", SysThirdPartyEngine.Classify("ClickToRunSvc", "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Choose);
		C("ticket157: Denuvo anti-cheat (name only) is never touchable", SysThirdPartyEngine.Classify("DenuvoAntiCheatUpdate", "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Never);
		C("ticket157: anti-cheat detected via DisplayName is never touchable", SysThirdPartyEngine.Classify("SomeGameSvc", "C:\\\\Program Files\\\\x.exe", "Denuvo Anti-Cheat Update Service").Risk == SysThirdPartyEngine.Risk.Never);
		C("ticket157: 'Anti-Cheat' with hyphen/space in DisplayName is never touchable", SysThirdPartyEngine.Classify("acsvc", "C:\\\\Program Files\\\\x.exe", "Vendor Anti Cheat Service").Risk == SysThirdPartyEngine.Risk.Never);
		C("ticket157: Steam Client Service is never touchable", SysThirdPartyEngine.Classify("Steam Client Service", "C:\\\\Program Files (x86)\\\\Steam\\\\bin\\\\steamservice.exe").Risk == SysThirdPartyEngine.Risk.Never);
		C("ticket157: Riot Vanguard is never touchable", SysThirdPartyEngine.Classify("vgc", "C:\\\\Program Files\\\\x.exe", "Riot Vanguard").Risk == SysThirdPartyEngine.Risk.Never);
		C("ticket157 control: same key without DisplayName is only Choose", SysThirdPartyEngine.Classify("SomeGameSvc", "C:\\\\Program Files\\\\x.exe").Risk == SysThirdPartyEngine.Risk.Choose);
		C("ticket157 control: an ordinary vendor service is still the user's call", SysThirdPartyEngine.Classify("AcmeToolboxSvc", "C:\\\\Program Files\\\\x.exe", "Acme Toolbox").Risk == SysThirdPartyEngine.Risk.Choose);
		tuple = Disable(new string[1] { "Steam Client Service" });
		C("ticket157: disable refuses a Steam service through the run path", tuple.Item1 == 0 && tuple.Item2 == 1);
		tuple = Disable(new string[1] { "vgc" });
		C("a never-touch name is refused even when the client asks for it", tuple.Item1 == 0 && tuple.Item2 == 1);
		tuple = Disable(new string[1] { "GoogleChromeElevationService" });
		C("the browser key service is refused through the run path", tuple.Item1 == 0 && tuple.Item2 == 1);
		C("listing retains an owned disabled service", SysThirdPartyEngine.IncludeServiceStart(4, 16, owned: true));
		C("listing retains an owned disabled shared-process service", SysThirdPartyEngine.IncludeServiceStart(4, 32, owned: true));
		C("listing excludes an unowned disabled service", !SysThirdPartyEngine.IncludeServiceStart(4, 16, owned: false));
		C("listing includes automatic and manual services without ownership", SysThirdPartyEngine.IncludeServiceStart(2, 16, owned: false) && SysThirdPartyEngine.IncludeServiceStart(3, 32, owned: false));
		C("listing excludes drivers even when owned", !SysThirdPartyEngine.IncludeServiceStart(4, 1, owned: true) && !SysThirdPartyEngine.IncludeServiceStart(4, 2, owned: true));
		C("listing excludes boot and system start types", !SysThirdPartyEngine.IncludeServiceStart(0, 16, owned: true) && !SysThirdPartyEngine.IncludeServiceStart(1, 16, owned: true));
		C("21 chore tasks are known to the task engine", Enumerable.Count(SysTaskEngine.AllIds, (string text6) => text6.StartsWith("dbl.", StringComparison.Ordinal)) == 21);
		tuple = SysTaskEngine.Disable(new string[1] { "dbl.nope" });
		C("an unknown chore id is rejected", tuple.Item1 == 0 && tuple.Item2 == 1);
		array = new string[2] { "sys_ifeo_set", "sys_ifeo_restore" };
		foreach (string text5 in array)
		{
			C("op is valid: " + text5, HelperProtocol.IsValidOp(text5));
		}
		Console.WriteLine((fails == 0) ? "debloat-rules-selftest: ALL PASS" : $"debloat-rules-selftest: {fails} FAIL");
		return (fails != 0) ? 1 : 0;
		void C(string what, bool ok)
		{
			Console.WriteLine((ok ? "PASS " : "FAIL ") + what);
			if (!ok)
			{
				fails++;
			}
		}
	}

	private static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	public static int Selftest()
	{
		if (!IsElevated())
		{
			Console.WriteLine("debloat-selftest: NOT RUN (needs an elevated prompt; rules-only half: --debloat-rules-selftest)");
			return 2;
		}
		int fails = 0;
		(int, int) tuple = Disable(new string[1] { "WinDefend" });
		C("name outside the list is rejected", tuple.Item1 == 0 && tuple.Item2 == 1);
		IReadOnlyList<string> readOnlyList = SysThirdPartyEngine.OwnedButUnlisted(Outstanding(), out var checkedCount);
		C((checkedCount == 0) ? "nothing of ours is disabled here, so the listing guard had nothing to check" : "every third-party service we disabled is still listed", readOnlyList.Count == 0);
		if (readOnlyList.Count > 0)
		{
			Console.WriteLine("     missing: " + string.Join(", ", readOnlyList));
		}
		string text = new string[4] { "Fax", "RetailDemo", "WalletService", "MapsBroker" }.FirstOrDefault((string n) =>
		{
			int? num11 = ReadStart(n, out var _);
			if (num11.HasValue)
			{
				int valueOrDefault = num11.GetValueOrDefault();
				if (valueOrDefault != 4)
				{
					return !Load().ContainsKey(n);
				}
			}
			return false;
		});
		bool delayed2;
		if (text == null && Load().Count > 0)
		{
			Console.WriteLine("SKIP service round-trip: candidates already disabled by the app on this machine");
		}
		else if (text == null)
		{
			C("no candidate service on this machine", ok: false);
		}
		else
		{
			int? num = ReadStart(text, out var delayed);
			string what = text + ": disable";
			tuple = Disable(new string[1] { text });
			C(what, tuple.Item1 == 1 && tuple.Item2 == 0);
			C(text + ": start type is Disabled", ReadStart(text, out delayed2) == 4);
			C(text + ": evidence on disk", Outstanding().Contains(text, StringComparer.OrdinalIgnoreCase));
			string what2 = text + ": second disable keeps the ORIGINAL as evidence";
			tuple = Disable(new string[1] { text });
			C(what2, tuple.Item1 == 1 && tuple.Item2 == 0 && Load()[text].Start == num);
			string what3 = text + ": restore";
			tuple = Restore(new string[1] { text });
			C(what3, tuple.Item1 == 1 && tuple.Item2 == 0);
			C($"{text}: start type back to {num}", ReadStart(text, out var delayed3) == num && delayed3 == delayed);
			C(text + ": evidence cleared", !Outstanding().Contains(text, StringComparer.OrdinalIgnoreCase));
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>
		{
			["edge.nobg"] = Live("SOFTWARE\\Policies\\Microsoft\\Edge", "BackgroundModeEnabled", 0),
			["svc.merge"] = Live("SYSTEM\\CurrentControlSet\\Control", "SvcHostSplitThresholdInKB", int.MaxValue)
		};
		string[] array = new string[2] { "edge.nobg", "svc.merge" };
		foreach (string text2 in array)
		{
			if (dictionary[text2])
			{
				Console.WriteLine("SKIP " + text2 + ": already applied on this machine");
				continue;
			}
			string what4 = text2 + ": set";
			tuple = SysPolicyEngine.Set(new string[1] { text2 });
			C(what4, tuple.Item1 == 1 && tuple.Item2 == 0);
			string what5 = text2 + ": restore";
			tuple = SysPolicyEngine.Restore(new string[1] { text2 });
			C(what5, tuple.Item1 == 1 && tuple.Item2 == 0);
		}
		if (!dictionary["svc.merge"])
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control");
			C("svc.merge: threshold is not ours after restore", !(registryKey?.GetValue("SvcHostSplitThresholdInKB") is int num3) || num3 != int.MaxValue);
		}
		string path = Path.Combine(Environment.SystemDirectory, "GroupPolicy", "Machine", "Registry.pol");
		using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Dsh"))
		{
			if (LocalGpoEngine.Holds("wid.nonews") || registryKey2?.GetValue("AllowNewsAndInterests") is int)
			{
				Console.WriteLine("SKIP wid.nonews: already applied on this machine");
			}
			else
			{
				byte[] array2 = (File.Exists(path) ? File.ReadAllBytes(path) : null);
				tuple = SysPolicyEngine.Set(new string[1] { "wid.nonews" });
				C("wid.nonews: set (direct or via Local Group Policy)", tuple.Item1 == 1 && tuple.Item2 == 0);
				bool flag = LocalGpoEngine.Holds("wid.nonews");
				Console.WriteLine("INFO wid.nonews route: " + (flag ? "Local Group Policy" : "direct"));
				tuple = SysPolicyEngine.Restore(new string[1] { "wid.nonews" });
				C("wid.nonews: restore", tuple.Item1 == 1 && tuple.Item2 == 0);
				C("wid.nonews: no evidence left", !LocalGpoEngine.Holds("wid.nonews"));
				byte[] array3 = (File.Exists(path) ? File.ReadAllBytes(path) : null);
				C("wid.nonews: the user's Registry.pol is byte-identical afterwards", (array2 ?? LocalGpoEngine.Serialize(Array.Empty<LocalGpoEngine.Entry>())).AsSpan().SequenceEqual(array3 ?? LocalGpoEngine.Serialize(Array.Empty<LocalGpoEngine.Entry>())));
			}
		}
		if (SvcHostMergeEngine.IsSeated())
		{
			Console.WriteLine("SKIP svchost-merge: already seated on this machine");
		}
		else
		{
			int num4 = CountSplitDisable();
			bool flag2 = HasSplit("XboxGipSvc");
			int num5 = SvcHostMergeEngine.Set();
			C($"svchost-merge: merged many services (got {num5})", num5 > 30);
			C("svchost-merge: count grew by exactly what we merged", CountSplitDisable() == num4 + num5);
			C("svchost-merge: XboxGipSvc left alone", HasSplit("XboxGipSvc") == flag2);
			C("svchost-merge: threshold is no longer the old method's value", !SvcHostMergeEngine.ThresholdIsOldMethodValue());
			var (num6, num7) = SvcHostMergeEngine.Restore();
			C($"svchost-merge: restore ({num6} ok, {num7} failed)", num7 == 0 && num6 == num5);
			C("svchost-merge: back to the factory count", CountSplitDisable() == num4);
			C("svchost-merge: evidence cleared", !SvcHostMergeEngine.IsSeated());
		}
		string[] array4 = SysTaskEngine.AllIds.Where((string i) => i.StartsWith("dbl.", StringComparison.Ordinal)).ToArray();
		string[] array5 = array4.Where((string i) => SysTaskEngine.IsDisabledForTest(i) == true).ToArray();
		Console.WriteLine($"INFO chores: {array4.Length} ids, {array5.Length} already disabled by Windows");
		var (num8, value) = SysTaskEngine.Disable(array4);
		C($"chores: disable ran ({num8} ok, {value} not on this Windows)", num8 > 10);
		C("chores: every existing one is disabled now", array4.All((string i) => SysTaskEngine.IsDisabledForTest(i) != false));
		var (value2, num9) = SysTaskEngine.Restore(array4);
		C($"chores: restore ({value2} ok, {num9} failed)", num9 == 0);
		C("chores: the ones Windows had disabled stayed disabled", array5.All((string i) => SysTaskEngine.IsDisabledForTest(i) == true));
		C("chores: the rest are enabled again", array4.Except(array5).All((string i) => SysTaskEngine.IsDisabledForTest(i) != true));
		if (SysIfeoEngine.IsSeated())
		{
			Console.WriteLine("SKIP ifeo: already seated on this machine");
		}
		else
		{
			(int, int) tuple5 = SysIfeoEngine.Set();
			C("ifeo: set", tuple5.Item1 == 2 && tuple5.Item2 == 0);
			C("ifeo: seated", SysIfeoEngine.IsSeated());
			tuple5 = SysIfeoEngine.Restore();
			C("ifeo: restore", tuple5.Item1 == 2 && tuple5.Item2 == 0);
			C("ifeo: gone", !SysIfeoEngine.IsSeated());
		}
		string text3 = (from i in SysThirdPartyEngine.Services()
			where i.Risk == SysThirdPartyEngine.Risk.Safe && !Load().ContainsKey(i.Key)
			select i.Key).FirstOrDefault((string n) =>
		{
			int? num11 = ReadStart(n, out var delayed6);
			int valueOrDefault = default;
			int num12;
			if (num11.HasValue)
			{
				valueOrDefault = num11.GetValueOrDefault();
				num12 = 1;
			}
			else
			{
				num12 = 0;
			}
			bool flag3 = (byte)num12 != 0;
			if (flag3)
			{
				delayed6 = (uint)(valueOrDefault - 2) <= 1u;
				flag3 = delayed6;
			}
			return flag3;
		});
		if (text3 == null)
		{
			Console.WriteLine("SKIP third-party round-trip: no safe candidate on this machine");
		}
		else
		{
			int? num10 = ReadStart(text3, out var delayed4);
			C("third-party: the helper accepts a choosable name (" + text3 + ")", IsAllowedForTest(text3));
			string what6 = "third-party: disable " + text3;
			tuple = Disable(new string[1] { text3 });
			C(what6, tuple.Item1 == 1 && tuple.Item2 == 0);
			C("third-party: start type is Disabled", ReadStart(text3, out delayed2) == 4);
			C("third-party: evidence on disk", Outstanding().Contains(text3, StringComparer.OrdinalIgnoreCase));
			tuple = Restore(new string[1] { text3 });
			C("third-party: restore", tuple.Item1 == 1 && tuple.Item2 == 0);
			C($"third-party: start type back to {num10}", ReadStart(text3, out var delayed5) == num10 && delayed5 == delayed4);
			C("third-party: evidence cleared", !Outstanding().Contains(text3, StringComparer.OrdinalIgnoreCase));
		}
		Console.WriteLine((fails == 0) ? "debloat-selftest: ALL PASS" : $"debloat-selftest: {fails} FAIL (needs an elevated prompt)");
		return (fails != 0) ? 1 : 0;
		void C(string text4, bool ok)
		{
			Console.WriteLine((ok ? "PASS " : "FAIL ") + text4);
			if (!ok)
			{
				fails++;
			}
		}
		static int CountSplitDisable()
		{
			int num11 = 0;
			using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services");
			string[] array6 = registryKey3?.GetSubKeyNames() ?? Array.Empty<string>();
			foreach (string name in array6)
			{
				using RegistryKey registryKey4 = registryKey3.OpenSubKey(name);
				if (registryKey4?.GetValue("SvcHostSplitDisable") != null)
				{
					num11++;
				}
			}
			return num11;
		}
		static bool HasSplit(string svc)
		{
			using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + svc);
			return registryKey3?.GetValue("SvcHostSplitDisable") != null;
		}
		static bool Live(string sub, string val, int block)
		{
			using RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey(sub);
			return registryKey3?.GetValue(val) is int num11 && num11 == block;
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenSCManagerW(string? machine, string? db, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenServiceW(nint scm, string name, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool ChangeServiceConfigW(nint svc, uint type, uint start, uint error, string? path, string? group, nint tag, string? deps, string? account, string? password, string? display);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool ChangeServiceConfig2W(nint svc, uint level, ref DelayedAutoStartInfo info);

	[DllImport("advapi32.dll")]
	private static extern bool CloseServiceHandle(nint h);

	private static void ChangeStartType(string name, int start, bool delayed)
	{
		nint num = OpenSCManagerW(null, null, 1u);
		if (num == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		try
		{
			nint num2 = OpenServiceW(num, name, 2u);
			if (num2 == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			try
			{
				if (!ChangeServiceConfigW(num2, uint.MaxValue, (uint)start, uint.MaxValue, null, null, IntPtr.Zero, null, null, null, null))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				if (start == 2)
				{
					DelayedAutoStartInfo info = new DelayedAutoStartInfo
					{
						Delayed = delayed
					};
					ChangeServiceConfig2W(num2, 3u, ref info);
				}
			}
			finally
			{
				CloseServiceHandle(num2);
			}
		}
		finally
		{
			CloseServiceHandle(num);
		}
	}
}
