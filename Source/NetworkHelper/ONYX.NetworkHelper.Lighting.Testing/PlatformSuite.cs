using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class PlatformSuite : IRgbSelftestSuite
{
	private sealed class FakeTimer : IRgbDebounceTimer, IDisposable
	{
		private readonly FakeClock _clock;

		private long? _due;

		private Action? _cb;

		public int Arms { get; private set; }

		public int LastDelayMs { get; private set; }

		public bool Armed
		{
			get
			{
				long? due = _due;
				return due.HasValue;
			}
		}

		public FakeTimer(FakeClock clock)
		{
			_clock = clock;
		}

		public void Arm(int delayMs, Action callback)
		{
			_due = _clock.NowMs + delayMs;
			_cb = callback;
			LastDelayMs = delayMs;
			Arms++;
		}

		public void Cancel()
		{
			_due = null;
			_cb = null;
		}

		public void Tick()
		{
			long? due = _due;
			if (due.HasValue)
			{
				long valueOrDefault = due.GetValueOrDefault();
				if (_clock.NowMs >= valueOrDefault)
				{
					Action? cb = _cb;
					_due = null;
					_cb = null;
					cb?.Invoke();
				}
			}
		}

		public void Dispose()
		{
		}
	}

	private const string Pf = "C:\\Program Files";

	private const string Pf86 = "C:\\Program Files (x86)";

	private static readonly RgbConflictDevice Aura = Dev("aura:1aa6:0", RgbFamily.AuraUsb, RgbGroup.Mb, RgbGroup.Argb);

	private static readonly RgbConflictDevice GigaGpu = Dev("gpu:10de:2c05:1458:4181", RgbFamily.GigabyteGpu, RgbGroup.Gpu);

	private static readonly RgbConflictDevice MsiBoard = Dev("mystic:7d25:0", RgbFamily.MysticLight, RgbGroup.Mb, RgbGroup.Argb);

	private static readonly RgbConflictDevice MsiGpu = Dev("gpu:10de:2684:1462:5103", RgbFamily.MsiGpu, RgbGroup.Gpu);

	private static readonly RgbConflictDevice Ram = Dev("ram:corsair:58", RgbFamily.CorsairDram, RgbGroup.Ram);

	private static readonly RgbConflictDevice SapphireGpu = Dev("gpu:1002:73bf:1da2:e437", RgbFamily.SapphireGpu, RgbGroup.Gpu);

	private static readonly RgbConflictDevice AsusGpu = Dev("gpu:10de:2684:1043:88e2", RgbFamily.AsusEneGpu, RgbGroup.Gpu);

	public string Name => "platform";

	public int Order => 60;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Paths(t);
		Dacl(t);
		MemParity(t);
		StoreRoundTrip(t);
		StoreKingmaxConsent(t);
		StoreTamper(t);
		StoreDebounce(t);
		StoreNonPersistent(t);
		KillSwitch(t);
		Breaker(t);
		ConflictMatrix(t);
		YieldTiming(t);
		Banner(t);
		CloseTable(t);
		PathFilter(t);
		PowerAndDevice(t);
	}

	private static void Paths(RgbTest t)
	{
		t.Check("path/state-ok", RgbFileOpsWin32.IsSafeRelPath("rgb\\state.json"));
		t.Check("path/marker-ok", RgbFileOpsWin32.IsSafeRelPath("rgb_off"));
		List<string> list = new string[14]
		{
			"",
			"..\\x",
			"rgb\\..\\x",
			"C:\\x",
			"\\\\srv\\x",
			"\\rgb",
			"rgb/state.json",
			"rgb\\",
			"rgb\\a\\b",
			"Rgb",
			"rgb\\state.json:ads",
			"rgb.",
			"rgb\\.",
			new string('a', 65)
		}.Where(RgbFileOpsWin32.IsSafeRelPath).ToList();
		t.Check("path/rejects-unsafe", list.Count == 0, "accepted: " + string.Join(" | ", list));
		t.Eq("path/folder-of", "rgb", RgbFileOpsWin32.FolderOf("rgb\\state.json"));
		t.Check("path/folder-of-root-file", RgbFileOpsWin32.FolderOf("rgb_off") == null);
	}

	private static void Dacl(RgbTest t)
	{
		DirectorySecurity directorySecurity = RgbFileOpsWin32.BuildSecureFolderSecurity();
		t.Eq("dacl/owner-system", "S-1-5-18", (directorySecurity.GetOwner(typeof(SecurityIdentifier)) as SecurityIdentifier)?.Value);
		t.Check("dacl/protected-from-parent", directorySecurity.AreAccessRulesProtected);
		IReadOnlyList<string> readOnlyList = RgbFileOpsWin32.DescribeRules(directorySecurity);
		t.Eq("dacl/rules-exact", string.Join(" ; ", RgbFileOpsWin32.ExpectedRules), string.Join(" ; ", readOnlyList));
		t.Check("dacl/users-no-write", readOnlyList.Where((string r) => r.StartsWith("S-1-5-32-545|", StringComparison.Ordinal)).All((string r) => (Convert.ToInt32(r.Split('|')[2], 16) & 0xD0156) == 0), string.Join(" ; ", readOnlyList));
		t.Check("dacl/no-everyone-or-authenticated", !readOnlyList.Any((string r) => r.StartsWith("S-1-1-0|", StringComparison.Ordinal) || r.StartsWith("S-1-5-11|", StringComparison.Ordinal)));
		t.Check("dacl/intent-matches-built", RgbFileOpsWin32.MatchesSecureIntent(directorySecurity));
		DirectorySecurity directorySecurity2 = RgbFileOpsWin32.BuildSecureFolderSecurity();
		directorySecurity2.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		t.Check("dacl/intent-rejects-users-write", !RgbFileOpsWin32.MatchesSecureIntent(directorySecurity2));
		DirectorySecurity directorySecurity3 = RgbFileOpsWin32.BuildSecureFolderSecurity();
		directorySecurity3.SetAccessRuleProtection(isProtected: false, preserveInheritance: false);
		t.Check("dacl/intent-rejects-unprotected", !RgbFileOpsWin32.MatchesSecureIntent(directorySecurity3));
		DirectorySecurity directorySecurity4 = RgbFileOpsWin32.BuildSecureFolderSecurity();
		directorySecurity4.SetOwner(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null));
		t.Check("dacl/intent-rejects-other-owner", !RgbFileOpsWin32.MatchesSecureIntent(directorySecurity4));
		DirectorySecurity directorySecurity5 = RgbFileOpsWin32.BuildSecureFolderSecurity();
		directorySecurity5.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.ReadAndExecute, AccessControlType.Allow));
		t.Check("dacl/intent-rejects-extra-principal", !RgbFileOpsWin32.MatchesSecureIntent(directorySecurity5));
	}

	private static void MemParity(RgbTest t)
	{
		MemFileOps fs = new MemFileOps();
		t.Throws<IOException>("mem/write-before-secure-refused", () =>
		{
			fs.WriteAtomic("rgb\\state.json", "{}");
		});
		t.Check("mem/secure-ok", fs.EnsureSecureFolder("rgb"));
		t.Throws<IOException>("mem/root-write-refused", () =>
		{
			fs.WriteAtomic("rgb_off", "");
		});
		t.Throws<ArgumentException>("mem/unsafe-path-refused", () =>
		{
			fs.WriteAtomic("rgb\\..\\x", "");
		});
		t.Check("mem/nested-folder-refused", !fs.EnsureSecureFolder("rgb\\sub"));
		fs.WriteAtomic("rgb\\state.json", "{}");
		t.Eq("mem/write-after-secure", "{}", fs.ReadText("rgb\\state.json"));
	}

	private static RgbSceneDto Scene(FakeClock clk, long rev, long premUntilOffsetDays = 7L, int bright = 85)
	{
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.Rev = rev;
		rgbSceneDto.Looks["all"].Bright = bright;
		rgbSceneDto.Prem = new RgbPremDto
		{
			Active = "onyx",
			Bright = 60,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["onyx"] = new RgbPremCfgDto
			{
				Speed = 40,
				Dir = "u"
			} }
		};
		rgbSceneDto.PremUntilUnix = new DateTimeOffset(clk.UtcNow).AddDays(premUntilOffsetDays).ToUnixTimeSeconds();
		return rgbSceneDto;
	}

	private static string SceneJson(RgbSceneDto? d)
	{
		if (d != null)
		{
			return JsonSerializer.Serialize(d, HelperJsonContext.Default.RgbSceneDto);
		}
		return "null";
	}

	private static void ResetLog()
	{
		RgbLog.ResetLatchesForTest();
		RgbSelftestRunner.Capture.Clear();
	}

	private static void StoreRoundTrip(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		FakeTimer timer = new FakeTimer(fakeClock);
		RgbStateStore rgbStateStore = new RgbStateStore(memFileOps, fakeClock, timer);
		t.Check("store/persistent-when-secured", rgbStateStore.Persistent && memFileOps.EnsureCalls == 1);
		RgbStoredState rgbStoredState = rgbStateStore.Load();
		t.Check("store/fresh-defaults", rgbStoredState.Scene == null && !rgbStoredState.Configured && !rgbStoredState.RamConsent);
		RgbStoredState rgbStoredState2 = new RgbStoredState(Scene(fakeClock, 7L, 7L), Configured: true, RamConsent: true);
		rgbStateStore.SaveDebounced(rgbStoredState2);
		rgbStateStore.Flush();
		t.Eq("store/flush-writes-once", 1, memFileOps.Writes);
		string text = memFileOps.ReadText("rgb\\state.json") ?? "";
		t.Check("store/file-shape", text.StartsWith("{\"v\":1,\"scene\":{", StringComparison.Ordinal) && text.Contains(",\"configured\":true,\"ram_consent\":true,\"ram_tripped\":false", StringComparison.Ordinal) && text.EndsWith("}", StringComparison.Ordinal) && text.Contains("\"prem_until\":", StringComparison.Ordinal), text);
		RgbStoredState rgbStoredState3 = new RgbStateStore(memFileOps, fakeClock, new FakeTimer(fakeClock)).Load();
		t.Check("store/round-trip-flags", rgbStoredState3.Configured && rgbStoredState3.RamConsent);
		t.Check("store/round-trip-scene", rgbStoredState3.Scene != null && rgbStoredState3.Scene.Rev == 7 && rgbStoredState3.Scene.Prem?.Active == "onyx" && rgbStoredState3.Scene.PremUntilUnix == rgbStoredState2.Scene.PremUntilUnix);
		t.Eq("store/round-trip-json", SceneJson(rgbStoredState2.Scene), SceneJson(rgbStoredState3.Scene));
		bool flag = RgbStateStore.TryParseState("{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":true}", fakeClock.UtcNow, out RgbStoredState state, out string reason);
		t.Check("store/consent-without-scene-accepted", flag && state.RamConsent && state.Scene == null && !state.Configured);
		t.Check("store/tripped-key-optional", flag && !state.RamTripped);
		bool flag2 = RgbStateStore.TryParseState("{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":false,\"ram_tripped\":true}", fakeClock.UtcNow, out RgbStoredState state2, out reason);
		t.Check("store/tripped-round-trip", flag2 && state2.RamTripped && !state2.RamConsent && RgbStateStore.Serialize(state2).Contains("\"ram_tripped\":true", StringComparison.Ordinal));
	}

	private static void StoreKingmaxConsent(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		PropertyInfo flag = typeof(RgbStoredState).GetProperty("KingmaxControlConsent");
		t.Check("store/kingmax-new-control-flag-present", flag?.PropertyType == typeof(bool));
		t.Check("store/kingmax-legacy-file-defaults-to-unconfirmed", RgbStateStore.TryParseState("{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":true}", fakeClock.UtcNow, out RgbStoredState state, out string reason) && state.RamConsent && !Confirmed(state));
		reason = "{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":true}";
		string text = reason.Substring(0, reason.Length - 1) + ",\"kingmax_control_consent\":true}";
		t.Check("store/kingmax-explicit-true-parses", RgbStateStore.TryParseState(text, fakeClock.UtcNow, out RgbStoredState state2, out reason) && Confirmed(state2) && state2.RamConsent);
		string text2 = RgbStateStore.Serialize(state2);
		t.Check("store/kingmax-true-round-trip-preserved", text2.Contains("\"kingmax_control_consent\":true") && RgbStateStore.TryParseState(text2, fakeClock.UtcNow, out RgbStoredState state3, out reason) && Confirmed(state3));
		reason = "{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":true}";
		string text3 = reason.Substring(0, reason.Length - 1) + ",\"kingmax_control_consent\":false}";
		t.Check("store/kingmax-explicit-false-not-promoted", RgbStateStore.TryParseState(text3, fakeClock.UtcNow, out RgbStoredState state4, out reason) && state4.RamConsent && !Confirmed(state4));
		string[] array = new string[4] { "1", "null", "\"true\"", "[]" };
		RgbStoredState state5;
		foreach (string text4 in array)
		{
			string row = "store/kingmax-bad-type-refused-" + text4.Replace('"', '_');
			reason = "{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":true}";
			t.Check(row, !RgbStateStore.TryParseState(reason.Substring(0, reason.Length - 1) + ",\"kingmax_control_consent\":" + text4 + "}", fakeClock.UtcNow, out state5, out string reason2) && reason2 == "bad_type");
		}
		reason = text;
		t.Check("store/kingmax-duplicate-flag-refused", !RgbStateStore.TryParseState(reason.Substring(0, reason.Length - 1) + ",\"kingmax_control_consent\":false}", fakeClock.UtcNow, out state5, out string reason3) && reason3 == "dup_key");
		RgbStoredState rgbStoredState = new RgbStoredState(Scene(fakeClock, 9L, 7L), Configured: true, RamConsent: true);
		t.Check("store/kingmax-normal-consent-does-not-imply-confirmation", !Confirmed(rgbStoredState) && RgbStateStore.TryParseState(RgbStateStore.Serialize(rgbStoredState), fakeClock.UtcNow, out RgbStoredState state6, out reason) && state6.RamConsent && !Confirmed(state6));
		bool Confirmed(RgbStoredState obj2)
		{
			object obj = flag?.GetValue(obj2);
			if (obj is bool)
			{
				return (bool)obj;
			}
			return false;
		}
	}

	private static void StoreTamper(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		string text = RgbStateStore.Serialize(new RgbStoredState(Scene(fakeClock, 3L, 7L), Configured: true, RamConsent: true));
		(string, string, string)[] array = new (string, string, string)[12]
		{
			("store/tamper-not-json", "{not json", "not_json"),
			("store/tamper-not-object", "[1,2]", "not_object"),
			("store/tamper-unknown-key", text.Substring(0, text.Length - 1) + ",\"x\":1}", "bad_key"),
			("store/tamper-duplicate-key", text.Substring(0, text.Length - 1) + ",\"configured\":true}", "dup_key"),
			("store/tamper-missing-key", "{\"v\":1,\"scene\":null,\"configured\":false}", "missing_key"),
			("store/tamper-version", "{\"v\":2,\"scene\":null,\"configured\":false,\"ram_consent\":false}", "version"),
			("store/tamper-bool-type", "{\"v\":1,\"scene\":null,\"configured\":1,\"ram_consent\":false}", "bad_type"),
			("store/tamper-tripped-type", "{\"v\":1,\"scene\":null,\"configured\":false,\"ram_consent\":false,\"ram_tripped\":1}", "bad_type"),
			("store/tamper-bad-range", RgbStateStore.Serialize(new RgbStoredState(Scene(fakeClock, 3L, 7L, 101), Configured: true, RamConsent: true)), "bad_range"),
			("store/tamper-lease-too-far", RgbStateStore.Serialize(new RgbStoredState(Scene(fakeClock, 3L, 30L), Configured: true, RamConsent: true)), "lease_too_far"),
			("store/tamper-configured-without-scene", "{\"v\":1,\"scene\":null,\"configured\":true,\"ram_consent\":true}", "configured_without_scene"),
			("store/tamper-oversized", new string(' ', 65537) + text, "oversized")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string, string) tuple = array[i];
			ResetLog();
			MemFileOps memFileOps = new MemFileOps();
			memFileOps.Put("rgb\\state.json", tuple.Item2);
			RgbStoredState rgbStoredState = new RgbStateStore(memFileOps, fakeClock, new FakeTimer(fakeClock)).Load();
			string contains = "state ignored (" + tuple.Item3 + ")";
			t.Check(tuple.Item1, rgbStoredState.Scene == null && !rgbStoredState.Configured && !rgbStoredState.RamConsent && RgbSelftestRunner.Capture.Count(contains) == 1, "scene=" + (rgbStoredState.Scene != null) + " cfg=" + rgbStoredState.Configured + " consent=" + rgbStoredState.RamConsent + " log=[" + string.Join(" | ", RgbSelftestRunner.Capture.Lines) + "]");
		}
		ResetLog();
		MemFileOps memFileOps2 = new MemFileOps();
		memFileOps2.Put("rgb\\state.json", "{not json");
		new RgbStateStore(memFileOps2, fakeClock, new FakeTimer(fakeClock)).Load();
		new RgbStateStore(memFileOps2, fakeClock, new FakeTimer(fakeClock)).Load();
		t.Eq("store/tamper-logged-once", 1, RgbSelftestRunner.Capture.Count("state ignored"));
		t.Eq("store/valid-control-parses", expected: true, RgbStateStore.TryParseState(text, fakeClock.UtcNow, out RgbStoredState _, out string _));
		ResetLog();
	}

	private static void StoreDebounce(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		FakeTimer fakeTimer = new FakeTimer(fakeClock);
		RgbStateStore rgbStateStore = new RgbStateStore(memFileOps, fakeClock, fakeTimer);
		rgbStateStore.SaveDebounced(new RgbStoredState(Scene(fakeClock, 1L, 7L), Configured: true, RamConsent: false));
		t.Check("store/debounce-armed-1000ms", fakeTimer.Armed && fakeTimer.LastDelayMs == 1000);
		fakeClock.Advance(999L);
		fakeTimer.Tick();
		t.Eq("store/debounce-no-write-at-999ms", 0, memFileOps.Writes);
		RgbStoredState s = new RgbStoredState(Scene(fakeClock, 2L, 7L), Configured: true, RamConsent: false);
		rgbStateStore.SaveDebounced(s);
		t.Eq("store/debounce-not-rearmed", 1, fakeTimer.Arms);
		fakeClock.Advance(1L);
		fakeTimer.Tick();
		t.Eq("store/debounce-write-at-1000ms", 1, memFileOps.Writes);
		t.Check("store/debounce-writes-latest", (memFileOps.ReadText("rgb\\state.json") ?? "").Contains("\"rev\":2,", StringComparison.Ordinal));
		rgbStateStore.SaveDebounced(s);
		fakeClock.Advance(1000L);
		fakeTimer.Tick();
		t.Eq("store/identical-not-rewritten", 1, memFileOps.Writes);
		MemFileOps memFileOps2 = new MemFileOps();
		FakeTimer fakeTimer2 = new FakeTimer(fakeClock);
		RgbStateStore rgbStateStore2 = new RgbStateStore(memFileOps2, fakeClock, fakeTimer2);
		for (int i = 0; i <= 15; i++)
		{
			rgbStateStore2.SaveDebounced(new RgbStoredState(Scene(fakeClock, 100 + i, 7L), Configured: true, RamConsent: false));
			fakeClock.Advance(200L);
			fakeTimer2.Tick();
		}
		t.Eq("store/continuous-edits-write-every-second", 3, memFileOps2.Writes);
		rgbStateStore2.Flush();
		t.Check("store/flush-writes-last-edit", memFileOps2.Writes == 4 && (memFileOps2.ReadText("rgb\\state.json") ?? "").Contains("\"rev\":115,", StringComparison.Ordinal));
		t.Check("store/flush-cancels-timer", !fakeTimer2.Armed);
		fakeClock.Advance(5000L);
		fakeTimer2.Tick();
		t.Eq("store/no-write-after-flush", 4, memFileOps2.Writes);
		ResetLog();
		MemFileOps memFileOps3 = new MemFileOps();
		RgbStateStore rgbStateStore3 = new RgbStateStore(memFileOps3, fakeClock, new FakeTimer(fakeClock));
		memFileOps3.FailWrites = true;
		bool flag = false;
		try
		{
			rgbStateStore3.SaveDebounced(new RgbStoredState(Scene(fakeClock, 9L, 7L), Configured: true, RamConsent: false));
			rgbStateStore3.Flush();
			rgbStateStore3.SaveDebounced(new RgbStoredState(Scene(fakeClock, 10L, 7L), Configured: true, RamConsent: false));
			rgbStateStore3.Flush();
		}
		catch
		{
			flag = true;
		}
		t.Check("store/write-failure-contained", !flag && memFileOps3.Writes == 0 && RgbSelftestRunner.Capture.Count("state write failed") == 1);
		ResetLog();
	}

	private static void StoreNonPersistent(RgbTest t)
	{
		ResetLog();
		FakeClock fakeClock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps
		{
			SecureOk = false
		};
		memFileOps.Put("rgb\\state.json", RgbStateStore.Serialize(new RgbStoredState(Scene(fakeClock, 5L, 7L), Configured: true, RamConsent: true)));
		FakeTimer fakeTimer = new FakeTimer(fakeClock);
		RgbStateStore rgbStateStore = new RgbStateStore(memFileOps, fakeClock, fakeTimer);
		t.Check("store/non-persistent-flag", !rgbStateStore.Persistent);
		RgbStoredState rgbStoredState = rgbStateStore.Load();
		t.Check("store/non-persistent-no-boot-restore", rgbStoredState.Scene == null && !rgbStoredState.Configured && !rgbStoredState.RamConsent);
		rgbStateStore.SaveDebounced(new RgbStoredState(Scene(fakeClock, 6L, 7L), Configured: true, RamConsent: true));
		rgbStateStore.Flush();
		t.Check("store/non-persistent-never-writes", memFileOps.Writes == 0 && !fakeTimer.Armed);
		t.Eq("store/non-persistent-logged-once", 1, RgbSelftestRunner.Capture.Count("state store not persistent"));
		ResetLog();
	}

	private static void KillSwitch(RgbTest t)
	{
		MemFileOps memFileOps = new MemFileOps();
		RgbKillSwitch rgbKillSwitch = new RgbKillSwitch(memFileOps);
		t.Check("kill/none", !rgbKillSwitch.AllOff && !rgbKillSwitch.NoSmbus && !rgbKillSwitch.NoNvapi && !rgbKillSwitch.NoHid);
		t.Eq("kill/marker-names", "rgb_off,rgb_no_smbus,rgb_no_nvapi,rgb_no_hid", string.Join(",", "rgb_off", "rgb_no_smbus", "rgb_no_nvapi", "rgb_no_hid"));
		memFileOps.Put("rgb_no_smbus", "");
		t.Check("kill/no-smbus-only", rgbKillSwitch.NoSmbus && !rgbKillSwitch.AllOff && !rgbKillSwitch.NoNvapi && !rgbKillSwitch.NoHid);
		memFileOps.Delete("rgb_no_smbus");
		memFileOps.Put("rgb_no_nvapi", "");
		t.Check("kill/no-nvapi-only", rgbKillSwitch.NoNvapi && !rgbKillSwitch.AllOff && !rgbKillSwitch.NoSmbus && !rgbKillSwitch.NoHid);
		memFileOps.Delete("rgb_no_nvapi");
		memFileOps.Put("rgb_no_hid", "");
		t.Check("kill/no-hid-only", rgbKillSwitch.NoHid && !rgbKillSwitch.AllOff && !rgbKillSwitch.NoSmbus && !rgbKillSwitch.NoNvapi);
		memFileOps.Delete("rgb_no_hid");
		memFileOps.Put("rgb_off", "");
		t.Check("kill/off-implies-every-lane-off", rgbKillSwitch.AllOff && rgbKillSwitch.NoSmbus && rgbKillSwitch.NoNvapi && rgbKillSwitch.NoHid);
		memFileOps.Delete("rgb_off");
		t.Check("kill/removed-marker-reads-live", !rgbKillSwitch.AllOff && !rgbKillSwitch.NoSmbus);
		memFileOps.Put("rgb\\rgb_off", "");
		t.Check("kill/marker-only-at-root", !rgbKillSwitch.AllOff);
	}

	private static void Breaker(RgbTest t)
	{
		ResetLog();
		FakeClock fakeClock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, fakeClock);
		t.Check("breaker/fresh-not-tripped", !rgbCrashBreaker.Tripped);
		rgbCrashBreaker.MarkIoActive();
		t.Check("breaker/io-active-on-disk-immediately", memFileOps.Writes == 1 && (memFileOps.ReadText("rgb\\breaker.json") ?? "").Contains("\"io_active\":true", StringComparison.Ordinal));
		fakeClock.Advance(120000L);
		RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(memFileOps, fakeClock);
		t.Check("breaker/one-unclean-not-tripped", !rgbCrashBreaker2.Tripped);
		rgbCrashBreaker2.MarkIoActive();
		fakeClock.Advance(180000L);
		RgbCrashBreaker rgbCrashBreaker3 = new RgbCrashBreaker(memFileOps, fakeClock);
		t.Check("breaker/two-unclean-in-10min-trips", rgbCrashBreaker3.Tripped);
		t.Eq("breaker/trip-logged-once", 1, RgbSelftestRunner.Capture.Count("crash_breaker"));
		fakeClock.Advance(86399000L);
		t.Check("breaker/still-tripped-before-24h", new RgbCrashBreaker(memFileOps, fakeClock).Tripped && rgbCrashBreaker3.Tripped);
		fakeClock.Advance(2000L);
		t.Check("breaker/expires-after-24h", !new RgbCrashBreaker(memFileOps, fakeClock).Tripped && !rgbCrashBreaker3.Tripped);
		ResetLog();
		MemFileOps files = new MemFileOps();
		new RgbCrashBreaker(files, fakeClock).MarkIoActive();
		fakeClock.Advance(120000L);
		new RgbCrashBreaker(files, fakeClock).MarkIoActive();
		fakeClock.Advance(660000L);
		t.Check("breaker/two-unclean-11min-apart-not-tripped", !new RgbCrashBreaker(files, fakeClock).Tripped);
		MemFileOps memFileOps2 = new MemFileOps();
		for (int i = 0; i < 3; i++)
		{
			RgbCrashBreaker rgbCrashBreaker4 = new RgbCrashBreaker(memFileOps2, fakeClock);
			rgbCrashBreaker4.MarkIoActive();
			rgbCrashBreaker4.MarkCleanStop();
			fakeClock.Advance(30000L);
		}
		t.Check("breaker/clean-stops-never-trip", !new RgbCrashBreaker(memFileOps2, fakeClock).Tripped && (memFileOps2.ReadText("rgb\\breaker.json") ?? "").Contains("\"io_active\":false", StringComparison.Ordinal));
		MemFileOps memFileOps3 = new MemFileOps();
		long num = new DateTimeOffset(fakeClock.UtcNow).ToUnixTimeMilliseconds();
		memFileOps3.Put("rgb\\breaker.json", RgbCrashBreaker.Serialize(ioActive: false, Array.Empty<long>(), num + 8640000000L));
		RgbCrashBreaker rgbCrashBreaker5 = new RgbCrashBreaker(memFileOps3, fakeClock);
		t.Check("breaker/far-future-clamped-tripped", rgbCrashBreaker5.Tripped);
		fakeClock.Advance(86401000L);
		t.Check("breaker/far-future-clamped-expires", !rgbCrashBreaker5.Tripped && !new RgbCrashBreaker(memFileOps3, fakeClock).Tripped);
		ResetLog();
		MemFileOps memFileOps4 = new MemFileOps();
		memFileOps4.Put("rgb\\breaker.json", "garbage");
		t.Check("breaker/tampered-ignored", !new RgbCrashBreaker(memFileOps4, fakeClock).Tripped && RgbSelftestRunner.Capture.Count("crash breaker state ignored") == 1);
		MemFileOps memFileOps5 = new MemFileOps();
		memFileOps5.Put("rgb\\breaker.json", "{\"v\":1,\"io_active\":false,\"unclean\":[1,2,3,4,5,6,7,8,9],\"tripped_until\":0}");
		t.Check("breaker/too-many-entries-ignored", !RgbCrashBreaker.TryParse(memFileOps5.ReadText("rgb\\breaker.json"), out bool _, out List<long> _, out long _));
		ResetLog();
		MemFileOps memFileOps6 = new MemFileOps
		{
			SecureOk = false
		};
		new RgbCrashBreaker(memFileOps6, fakeClock).MarkIoActive();
		new RgbCrashBreaker(memFileOps6, fakeClock).MarkIoActive();
		t.Check("breaker/unsecured-in-memory-only", !new RgbCrashBreaker(memFileOps6, fakeClock).Tripped && memFileOps6.Writes == 0 && RgbSelftestRunner.Capture.Count("crash breaker not persistent") == 1);
		ResetLog();
	}

	private static RgbConflictDevice Dev(string id, RgbFamily f, params RgbGroup[] groups)
	{
		return new RgbConflictDevice(id, RgbWireNames.BrandOf(f), f, groups);
	}

	private static RgbConflictSnapshot Snap(bool port, params string[] processes)
	{
		return new RgbConflictSnapshot(new HashSet<string>(processes, StringComparer.OrdinalIgnoreCase), new HashSet<string>(StringComparer.OrdinalIgnoreCase), port);
	}

	private static string BannerText(RgbConflictDto? b)
	{
		if (b != null)
		{
			return b.Src + "|" + b.Name + "|" + b.CloseId + "|" + string.Join(",", b.Devices ?? new List<string>());
		}
		return "none";
	}

	private static void ConflictMatrix(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		RgbConflictTracker tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "LightingService"), new RgbConflictDevice[2] { Aura, GigaGpu });
		t.Check("gv8/armoury-yields-asus-board-only", tr.YieldedTo(Aura.DeviceId) == "C1" && !tr.IsYielded(GigaGpu.DeviceId));
		t.Eq("gv8/armoury-banner", "C1|Armoury Crate|1|mb,argb", BannerText(tr.Banner));
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "RGBFusion"), new RgbConflictDevice[1] { GigaGpu });
		t.Eq("gv8/rgbfusion-yields-gigabyte-gpu", "C2|RGB Fusion|2|gpu", tr.YieldedTo(GigaGpu.DeviceId) + "|" + BannerText(tr.Banner).Substring(3));
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "LedKeeper", "LightKeeperService"), new RgbConflictDevice[1] { MsiBoard });
		t.Eq("gv8/msi-center-yields-mystic", "C5|MSI Center|5|mb,argb", BannerText(tr.Banner));
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "iCUE"), new RgbConflictDevice[2] { Ram, Aura });
		t.Check("gv8/icue-yields-ram-only", tr.YieldedTo(Ram.DeviceId) == "C6" && !tr.IsYielded(Aura.DeviceId));
		t.Eq("gv8/icue-banner-with-button", "C6|iCUE|6|ram", BannerText(tr.Banner));
		tr = new RgbConflictTracker(clock);
		RgbConflictDevice[] array = new RgbConflictDevice[7] { Aura, GigaGpu, MsiBoard, MsiGpu, Ram, SapphireGpu, AsusGpu };
		IReadOnlyList<RgbConflictChange> readOnlyList = tr.Update(Snap(true), array);
		t.Check("gv8/openrgb-port-yields-everything", array.All((RgbConflictDevice d) => tr.YieldedTo(d.DeviceId) == "C8") && readOnlyList.Count == array.Length && readOnlyList.All((RgbConflictChange c) => c.Yielded && c.SourceId == "C8"));
		t.Eq("gv8/openrgb-port-banner", "C8|OpenRGB|8|mb,argb,ram,gpu", BannerText(tr.Banner));
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "LightingService"), new RgbConflictDevice[2] { MsiBoard, MsiGpu });
		t.Check("gv8/brand-mismatch-owned-no-banner", !tr.IsYielded(MsiBoard.DeviceId) && !tr.IsYielded(MsiGpu.DeviceId) && tr.Banner == null);
		t.Eq("gv8/brand-mismatch-still-reported-present", "C1", string.Join(",", tr.PresentSources));
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "SignalRgb"), new RgbConflictDevice[1] { SapphireGpu });
		t.Eq("gv8/signalrgb-yields-sapphire", "C7|SignalRGB|0|gpu", BannerText(tr.Banner));
		t.Check("gv8/no-scan-in-game", !RgbConflictTracker.ScanAllowed(RgbPolicy.HoldGame) && RgbConflictTracker.ScanAllowed(RgbPolicy.Animate) && RgbConflictTracker.ScanAllowed(RgbPolicy.HoldNoLease));
		tr = new RgbConflictTracker(clock);
		RgbConflictSnapshot snap = new RgbConflictSnapshot(new HashSet<string>(StringComparer.OrdinalIgnoreCase), new HashSet<string>(new string[1] { "CorsairService" }, StringComparer.OrdinalIgnoreCase), OpenRgbPort: false);
		tr.Update(snap, new RgbConflictDevice[1] { Ram });
		t.Check("gv8/service-alone-detects", tr.YieldedTo(Ram.DeviceId) == "C6");
		tr = new RgbConflictTracker(clock);
		tr.Update(new RgbConflictSnapshot(new HashSet<string>(), new HashSet<string> { "OpenRGB" }, OpenRgbPort: false), new RgbConflictDevice[3] { Aura, Ram, SapphireGpu });
		t.Check("gv8/openrgb-service-alone-yields-all", tr.YieldedTo(Aura.DeviceId) == "C8" && tr.YieldedTo(Ram.DeviceId) == "C8" && tr.YieldedTo(SapphireGpu.DeviceId) == "C8");
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "openrgb"), new RgbConflictDevice[1] { Aura });
		t.Check("gv8/name-case-insensitive", tr.YieldedTo(Aura.DeviceId) == "C8");
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "OpenRGBHelper", "MyLightingService"), new RgbConflictDevice[1] { Aura });
		t.Check("gv8/name-exact-not-substring", !tr.IsYielded(Aura.DeviceId) && tr.PresentSources.Count == 0);
		tr = new RgbConflictTracker(clock);
		tr.Update(Snap(false, "LightingService", "iCUE", "OpenRGB"), Array.Empty<RgbConflictDevice>());
		t.Eq("gv8/present-sources-table-order", "C1,C6,C8", string.Join(",", tr.PresentSources));
	}

	private static void YieldTiming(RgbTest t)
	{
		ResetLog();
		FakeClock fakeClock = new FakeClock(0L);
		RgbConflictTracker rgbConflictTracker = new RgbConflictTracker(fakeClock);
		RgbConflictDevice[] devices = new RgbConflictDevice[1] { Aura };
		RgbConflictSnapshot snap = Snap(false, "OpenRGB");
		RgbConflictSnapshot snap2 = Snap(false);
		IReadOnlyList<RgbConflictChange> readOnlyList = rgbConflictTracker.Update(snap, devices);
		t.Check("gv9/t0-yield", readOnlyList.Count == 1 && readOnlyList[0].Yielded && readOnlyList[0].SourceId == "C8" && rgbConflictTracker.YieldedTo(Aura.DeviceId) == "C8");
		fakeClock.Advance(10000L);
		t.Eq("gv9/t10-still-present-no-change", 0, rgbConflictTracker.Update(snap, devices).Count);
		fakeClock.Advance(35000L);
		t.Eq("gv9/t45-seen-no-change", 0, rgbConflictTracker.Update(snap, devices).Count);
		rgbConflictTracker.Update(snap2, devices);
		fakeClock.Advance(1000L);
		IReadOnlyList<RgbConflictChange> readOnlyList2 = rgbConflictTracker.Update(snap2, devices);
		t.Check("gv9/t46-absent-settling-still-yielded", readOnlyList2.Count == 0 && rgbConflictTracker.YieldedTo(Aura.DeviceId) == "C8" && BannerText(rgbConflictTracker.Banner).StartsWith("C8|", StringComparison.Ordinal));
		fakeClock.Advance(1999L);
		t.Check("gv9/t47.999-still-yielded", rgbConflictTracker.Update(snap2, devices).Count == 0 && rgbConflictTracker.IsYielded(Aura.DeviceId));
		fakeClock.Advance(1L);
		IReadOnlyList<RgbConflictChange> readOnlyList3 = rgbConflictTracker.Update(snap2, devices);
		t.Check("gv9/t48-reown", readOnlyList3.Count == 1 && !readOnlyList3[0].Yielded && readOnlyList3[0].SourceId == "C8" && !rgbConflictTracker.IsYielded(Aura.DeviceId) && rgbConflictTracker.Banner == null, string.Join(";", readOnlyList3));
		t.Check("gv9/logged-once-each", RgbSelftestRunner.Capture.Count("yields to C8") == 1 && RgbSelftestRunner.Capture.Count("re-owned") == 1);
		fakeClock.Advance(30000L);
		t.Eq("gv9/owned-stays-owned", 0, rgbConflictTracker.Update(snap2, devices).Count);
		FakeClock fakeClock2 = new FakeClock(0L);
		RgbConflictTracker rgbConflictTracker2 = new RgbConflictTracker(fakeClock2);
		rgbConflictTracker2.Update(snap, devices);
		fakeClock2.Advance(41000L);
		rgbConflictTracker2.Update(snap, devices);
		rgbConflictTracker2.Update(snap2, devices);
		fakeClock2.Advance(2999L);
		t.Check("gv9/variant-t43.999-yielded", rgbConflictTracker2.Update(snap2, devices).Count == 0 && rgbConflictTracker2.IsYielded(Aura.DeviceId));
		fakeClock2.Advance(1L);
		t.Check("gv9/variant-t44-reown", rgbConflictTracker2.Update(snap2, devices).Count == 1 && !rgbConflictTracker2.IsYielded(Aura.DeviceId));
		RgbConflictTracker rgbConflictTracker3 = new RgbConflictTracker(fakeClock2);
		rgbConflictTracker3.Update(Snap(false, "SignalRgb"), devices);
		RgbConflictDto? banner = rgbConflictTracker3.Banner;
		t.Check("gv9/signalrgb-no-button-and-id-rejected", banner != null && banner.CloseId == 0 && !RgbConflictCloseExecutor.TryResolve(7, out RgbCloseDef _));
		RgbConflictTracker rgbConflictTracker4 = new RgbConflictTracker(fakeClock2);
		rgbConflictTracker4.Update(Snap(false, "iCUE"), new RgbConflictDevice[1] { Ram });
		RgbConflictDto? banner2 = rgbConflictTracker4.Banner;
		t.Check("gv9/icue-has-button-and-id-resolves", banner2 != null && banner2.CloseId == 6 && RgbConflictCloseExecutor.TryResolve(6, out RgbCloseDef def2) && def2.SourceId == "C6");
		FakeClock fakeClock3 = new FakeClock(0L);
		RgbConflictTracker rgbConflictTracker5 = new RgbConflictTracker(fakeClock3);
		RgbConflictSnapshot snap3 = Snap(false, "LEDKeeper2");
		RgbConflictDevice rgbConflictDevice = Dev("ram:e71", RgbFamily.EneDram, RgbGroup.Ram);
		RgbConflictDevice[] devices2 = new RgbConflictDevice[1] { rgbConflictDevice };
		rgbConflictTracker5.Update(snap3, devices2);
		fakeClock3.Advance(30000L);
		t.Check("klevv/first-empty-scan-still-yielded", rgbConflictTracker5.Update(snap2, devices2).Count == 0 && rgbConflictTracker5.IsYielded(rgbConflictDevice.DeviceId));
		t.Check("klevv/settle-deadline", rgbConflictTracker5.NextReownAt == 33000);
		fakeClock3.Advance(2000L);
		rgbConflictTracker5.Update(snap3, devices2);
		t.Check("klevv/msi-respawn-cancels-settle", rgbConflictTracker5.NextReownAt == long.MaxValue && rgbConflictTracker5.IsYielded(rgbConflictDevice.DeviceId));
		fakeClock3.Advance(5000L);
		rgbConflictTracker5.Update(snap2, devices2);
		fakeClock3.Advance(3000L);
		t.Check("klevv/stale-snapshot-cannot-reown", rgbConflictTracker5.Update(snap2, devices2, fresh: false).Count == 0 && rgbConflictTracker5.IsYielded(rgbConflictDevice.DeviceId));
		t.Check("klevv/fresh-confirmation-reowns", rgbConflictTracker5.Update(snap2, devices2).Count == 1 && !rgbConflictTracker5.IsYielded(rgbConflictDevice.DeviceId));
		RgbConflictSnapshot snap4 = new RgbConflictSnapshot(new HashSet<string>(), new HashSet<string> { "Mystic_Light_Service" }, OpenRgbPort: false);
		t.Check("klevv/msi-service-without-ui-still-yields", rgbConflictTracker5.Update(snap4, devices2).Count == 1 && rgbConflictTracker5.IsYielded(rgbConflictDevice.DeviceId));
		ServiceControllerStatus[] values = Enum.GetValues<ServiceControllerStatus>();
		for (int i = 0; i < values.Length; i++)
		{
			ServiceControllerStatus serviceControllerStatus = values[i];
			t.Check("klevv/service-ownership-" + serviceControllerStatus, RgbConflictSourceWin32.ServiceMayOwnLighting(serviceControllerStatus) == (serviceControllerStatus != ServiceControllerStatus.Stopped));
		}
		ResetLog();
	}

	private static void Banner(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		RgbConflictTracker rgbConflictTracker = new RgbConflictTracker(clock);
		rgbConflictTracker.Update(Snap(false, "LightingService", "LedKeeper"), new RgbConflictDevice[3] { Aura, AsusGpu, MsiBoard });
		t.Eq("banner/most-devices-first", "C1|Armoury Crate|1|mb,argb,gpu", BannerText(rgbConflictTracker.Banner));
		rgbConflictTracker = new RgbConflictTracker(clock);
		rgbConflictTracker.Update(Snap(false, "LedKeeper", "LightingService"), new RgbConflictDevice[2] { MsiBoard, Aura });
		t.Eq("banner/tie-uses-table-order", "C1", rgbConflictTracker.Banner?.Src);
		rgbConflictTracker = new RgbConflictTracker(clock);
		rgbConflictTracker.Update(Snap(false, "LightingService", "SignalRgb"), new RgbConflictDevice[1] { Aura });
		t.Eq("banner/c7-before-brand", "C7", rgbConflictTracker.Banner?.Src);
		rgbConflictTracker = new RgbConflictTracker(clock);
		rgbConflictTracker.Update(Snap(false, "SignalRgb", "OpenRGB"), new RgbConflictDevice[1] { Aura });
		t.Eq("banner/c8-before-c7", "C8", rgbConflictTracker.Banner?.Src);
		rgbConflictTracker = new RgbConflictTracker(clock);
		rgbConflictTracker.Update(Snap(false, "LightingService"), new RgbConflictDevice[1] { Aura });
		IReadOnlyList<RgbConflictChange> readOnlyList = rgbConflictTracker.Update(Snap(false, "LightingService", "OpenRGB"), new RgbConflictDevice[1] { Aura });
		t.Check("banner/source-switch-no-change-event", readOnlyList.Count == 0 && rgbConflictTracker.YieldedTo(Aura.DeviceId) == "C8");
		rgbConflictTracker.Update(Snap(false, "LightingService", "OpenRGB"), Array.Empty<RgbConflictDevice>());
		t.Check("banner/removed-device-dropped", !rgbConflictTracker.IsYielded(Aura.DeviceId) && rgbConflictTracker.Banner == null);
		RgbConflictTracker rgbConflictTracker2 = new RgbConflictTracker(clock);
		rgbConflictTracker2.Update(Snap(false, "LightingService"), new RgbConflictDevice[1] { Aura });
		rgbConflictTracker2.Banner.Devices.Clear();
		t.Eq("banner/returned-copy-not-shared", "mb,argb", string.Join(",", rgbConflictTracker2.Banner.Devices));
	}

	private static void CloseTable(RgbTest t)
	{
		t.Eq("close/id1-lightingservice-only", "C1 s=[LightingService] p=[LightingService]", Row(1));
		t.Eq("close/id2-rgbfusion", "C2 s=[] p=[RGBFusion]", Row(2));
		t.Eq("close/id5-mystic-parts-only", "C5 s=[LedKeeper,LightKeeperService,LightKeeperService2,Mystic_Light_Service] p=[LedKeeper,LEDKeeper2,LightKeeperService,LightKeeperService2,Mystic_Light_Service]", Row(5));
		t.Eq("close/id8-openrgb-service-and-process", "C8 s=[OpenRGB] p=[OpenRGB]", Row(8));
		RgbCloseDef def = RgbConflictTable.Close(8);
		t.Check("close/c8-service-image-program-files", RgbConflictCloseExecutor.ServiceImageAllowed("\"C:\\Program Files\\OpenRGB\\OpenRGB.exe\"", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Tools\\OpenRGB\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Program Files\\OpenRGB\\OpenRGBHelper.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c8-renamed-service-exact-image", RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("RgbServerForUser", "\"C:\\Program Files\\OpenRGB\\OpenRGB.exe\" --server", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c8-renamed-service-rejects-wrapper-and-lookalike", !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("OpenRGB", "C:\\Program Files\\NSSM\\nssm.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("OpenRGB", "C:\\Program Files\\OpenRGB\\OpenRGBHelper.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c8-renamed-service-rejects-never-touch-and-unsafe-path", !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("MSI.CentralServer", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("RgbServerForUser", "C:\\Users\\user\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("RgbServerForUser", "C:\\Program Files Evil\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c8-image-discovery-does-not-expand-other-rows", !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("RgbServerForUser", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", RgbConflictTable.Close(1), "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbImageOwnerAllowed("bad\\key", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c8-image-owner-requires-matching-live-host", RgbConflictCloseExecutor.OpenRgbLiveServiceImageAllowed("RgbServerForUser", "\"C:\\Program Files\\OpenRGB\\OpenRGB.exe\" --server", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbLiveServiceImageAllowed("RgbServerForUser", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", "C:\\Program Files\\Other\\OtherService.exe", def, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.OpenRgbLiveServiceImageAllowed("RgbServerForUser", "C:\\Program Files\\OpenRGB\\OpenRGB.exe", null, def, "C:\\Program Files", "C:\\Program Files (x86)"));
		List<string> stopCalls = new List<string>();
		RgbConflictCloseExecutor.CompleteServiceStop(ServiceControllerStatus.StopPending, () =>
		{
			stopCalls.Add("stop");
		}, () =>
		{
			stopCalls.Add("wait-stopped");
		});
		t.Eq("close/pending-stop-waits-without-second-control", "wait-stopped", string.Join(",", stopCalls));
		stopCalls.Clear();
		RgbConflictCloseExecutor.CompleteServiceStop(ServiceControllerStatus.Running, () =>
		{
			stopCalls.Add("stop");
		}, () =>
		{
			stopCalls.Add("wait-stopped");
		});
		t.Eq("close/running-stop-control-before-bounded-wait", "stop,wait-stopped", string.Join(",", stopCalls));
		stopCalls.Clear();
		RgbConflictCloseExecutor.CompleteServiceStop(ServiceControllerStatus.Stopped, () =>
		{
			stopCalls.Add("stop");
		}, () =>
		{
			stopCalls.Add("wait-stopped");
		});
		t.Check("close/already-stopped-does-not-request-or-wait", stopCalls.Count == 0);
		bool flag = false;
		try
		{
			RgbConflictCloseExecutor.CompleteServiceStop(ServiceControllerStatus.StopPending, () =>
			{
				stopCalls.Add("stop");
			}, () =>
			{
				throw new System.TimeoutException();
			});
		}
		catch (System.TimeoutException)
		{
			flag = true;
		}
		t.Check("close/pending-timeout-does-not-report-success", flag && stopCalls.Count == 0);
		t.Check("close/service-wait-respects-per-stop-and-total-budget", RgbConflictCloseExecutor.RemainingServiceWaitMs(0L) == 5000 && RgbConflictCloseExecutor.RemainingServiceWaitMs(11750L) == 250 && RgbConflictCloseExecutor.RemainingServiceWaitMs(12000L) == 0 && RgbConflictCloseExecutor.RemainingServiceWaitMs(long.MaxValue) == 0);
		t.Eq("close/id3-gcc-exe-only", "C3 s=[] p=[GCC]", Row(3));
		t.Eq("close/id6-icue-and-device-services", "C6 s=[iCUEDevicePluginHost,CorsairService,CorsairDeviceControlService,Corsair Device Control Service,CorsairLLAService] p=[iCUE,iCUEDevicePluginHost]", Row(6));
		List<int> list = new int[9] { 0, 4, 7, 9, 10, -1, 99, 2147483647, -2147483648 }.Where((int i) => RgbConflictCloseExecutor.TryResolve(i, out RgbCloseDef _)).ToList();
		t.Check("close/no-button-and-unknown-ids-rejected", list.Count == 0, "accepted: " + string.Join(",", list));
		List<RgbConflictSourceDef> source = RgbConflictTable.Sources.Where((RgbConflictSourceDef s) => s.CloseId != 0).ToList();
		t.Check("close/source-rows-with-button", string.Join(",", source.Select((RgbConflictSourceDef s) => s.Id)) == "C1,C2,C3,C5,C6,C8,C11" && source.All((RgbConflictSourceDef s) => RgbConflictCloseExecutor.TryResolve(s.CloseId, out RgbCloseDef def4) && def4.SourceId == s.Id));
		string[] source2 = new string[19]
		{
			"ArmouryCrate.Service", "ArmouryCrate.UserSessionHelper", "ArmourySwAgent", "DCv2", "Dragon Center", "MSI Center", "MSI.CentralServer", "armourycrate.service", "MSI_Center_Service", "MSI_Central_Service",
			"MSI_Case_Service", "MSI.TerminalServer", "EasyTuneEngineService", "AorusLcdService", "iCUEUpdateService", "FlashBios", "amdvbflash", "CorsairFWUpd", "efm8load"
		};
		t.Check("close/never-touch-list", source2.All(RgbConflictCloseExecutor.IsNeverTouch));
		t.Check("close/flash-names-are-never-touch", RgbConflictTable.CloseTable.All((RgbCloseDef c) => c.FlashNames.All(RgbConflictCloseExecutor.IsNeverTouch)));
		t.Check("close/vendor-folder-gcc-yes", RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\GIGABYTE\\Control Center\\GCC.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/vendor-folder-mingw-gcc-no", !RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\CodeBlocks\\MinGW\\bin\\gcc.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\ControlCenter\\GCC.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/vendor-folder-whole-segment", !RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\GIGABYTEX\\GCC.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\GIGABYTE.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.IsInVendorFolder("C:\\Users\\a\\GIGABYTE\\GCC.exe", "GIGABYTE", "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/vendor-folder-x86-and-case", RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files (x86)\\corsair\\CORSAIR iCUE Software\\iCUE.exe", "Corsair", "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/no-vendor-folder-row-unrestricted", RgbConflictCloseExecutor.IsInVendorFolder("C:\\Program Files\\OpenRGB\\OpenRGB.exe", null, "C:\\Program Files", "C:\\Program Files (x86)"));
		RgbCloseDef def2 = RgbConflictTable.Close(6);
		t.Check("close/c6-service-image-in-vendor-folder", RgbConflictCloseExecutor.ServiceImageAllowed("\"C:\\Program Files\\Corsair\\Corsair iCUE5 Software\\clink\\Corsair.Service.exe\"", def2, "C:\\Program Files", "C:\\Program Files (x86)") && RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Program Files (x86)\\Corsair\\CORSAIR iCUE Software\\CueLLAccessService.exe", def2, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("close/c6-service-image-rejected-outside-vendor-or-unknown-exe", !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Program Files\\Other\\Corsair.Service.exe", def2, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Program Files\\Corsair\\iCUE\\iCUEUpdateService.exe", def2, "C:\\Program Files", "C:\\Program Files (x86)") && !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Windows\\System32\\drivers\\CorsairLLAccess64.sys", def2, "C:\\Program Files", "C:\\Program Files (x86)"));
		string[] source3 = new string[15]
		{
			"LightingService", "RGBFusion", "OpenRGB", "LedKeeper", "LightKeeperService", "LightKeeperService2", "", "MSI", "LEDKeeper2", "Mystic_Light_Service",
			"GCC", "iCUE", "iCUEDevicePluginHost", "CorsairService", "CorsairLLAService"
		};
		t.Check("close/never-touch-not-overbroad", !source3.Any(RgbConflictCloseExecutor.IsNeverTouch));
		t.Check("close/table-has-no-never-touch-name", RgbConflictTable.CloseTable.All((RgbCloseDef c) => !c.Services.Any(RgbConflictCloseExecutor.IsNeverTouch) && !c.Processes.Any(RgbConflictCloseExecutor.IsNeverTouch)));
		bool flag2 = RgbConflictCloseExecutor.TryResolve(5, out RgbCloseDef def3);
		t.Check("close/c5-excludes-suite-processes", flag2 && !def3.Processes.Contains("DCv2") && !def3.Processes.Contains("Dragon Center"));
		string[] allowed = new string[1] { "OpenRGB" };
		t.Eq("close/name-match-case-insensitive", "OpenRGB", RgbConflictCloseExecutor.MatchImageName("openrgb", allowed));
		t.Check("close/name-match-exact-only", RgbConflictCloseExecutor.MatchImageName("OpenRGB2", allowed) == null && RgbConflictCloseExecutor.MatchImageName("OpenRGB.exe", allowed) == null && RgbConflictCloseExecutor.MatchImageName("", allowed) == null && RgbConflictCloseExecutor.MatchImageName(null, allowed) == null);
		static string Row(int id)
		{
			if (!RgbConflictCloseExecutor.TryResolve(id, out RgbCloseDef def4))
			{
				return "rejected";
			}
			return def4.SourceId + " s=[" + string.Join(",", def4.Services) + "] p=[" + string.Join(",", def4.Processes) + "]";
		}
	}

	private static void PathFilter(RgbTest t)
	{
		List<string> list = new string[3] { "C:\\Program Files\\OpenRGB\\OpenRGB.exe", "C:\\Program Files (x86)\\GIGABYTE\\RGBFusion\\RGBFusion.exe", "c:\\program files\\asus\\LightingService\\LightingService.exe" }.Where((string p) => !RgbConflictCloseExecutor.IsUnderProgramFiles(p, "C:\\Program Files", "C:\\Program Files (x86)")).ToList();
		t.Check("pathfilter/positive", list.Count == 0, "rejected: " + string.Join(" | ", list));
		t.Check("pathfilter/root-trailing-slash", RgbConflictCloseExecutor.IsUnderProgramFiles("C:\\Program Files\\OpenRGB\\OpenRGB.exe", "C:\\Program Files\\", null));
		List<string> list2 = new string[15]
		{
			"C:\\Program Files Evil\\OpenRGB.exe", "C:\\Program Files\\..\\Users\\a\\OpenRGB.exe", "C:\\Program Files\\.\\OpenRGB.exe", "C:\\Program Files\\\\OpenRGB.exe", "C:\\Users\\a\\Downloads\\OpenRGB\\OpenRGB.exe", "D:\\Program Files\\OpenRGB\\OpenRGB.exe", "\\\\srv\\c$\\Program Files\\OpenRGB\\OpenRGB.exe", "\\\\?\\C:\\Program Files\\OpenRGB\\OpenRGB.exe", "C:/Program Files/OpenRGB/OpenRGB.exe", "C:\\Program Files\\OpenRGB\\OpenRGB.exe:evil",
			"C:\\Program Files", "C:\\Program Files\\", "Program Files\\OpenRGB\\OpenRGB.exe", "C:\\Program Files\\Open*RGB.exe", ""
		}.Where((string p) => RgbConflictCloseExecutor.IsUnderProgramFiles(p, "C:\\Program Files", "C:\\Program Files (x86)")).ToList();
		t.Check("pathfilter/negative", list2.Count == 0, "accepted: " + string.Join(" | ", list2));
		t.Check("pathfilter/null-image", !RgbConflictCloseExecutor.IsUnderProgramFiles(null, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("pathfilter/no-roots", !RgbConflictCloseExecutor.IsUnderProgramFiles("C:\\Program Files\\OpenRGB\\OpenRGB.exe", null, ""));
		t.Check("pathfilter/drive-root-not-a-root", !RgbConflictCloseExecutor.IsUnderProgramFiles("C:\\Users\\a\\OpenRGB.exe", "C:\\", null));
		t.Eq("svcimage/quoted-with-args", "C:\\Program Files\\ASUS\\LightingService\\LightingService.exe", RgbConflictCloseExecutor.ParseServiceImage("\"C:\\Program Files\\ASUS\\LightingService\\LightingService.exe\" -k run"));
		t.Eq("svcimage/unquoted-with-spaces", "C:\\Program Files (x86)\\LightingService\\LightingService.exe", RgbConflictCloseExecutor.ParseServiceImage("C:\\Program Files (x86)\\LightingService\\LightingService.exe"));
		t.Eq("svcimage/nt-prefix-stripped", "C:\\Program Files\\MSI\\LedKeeper.exe", RgbConflictCloseExecutor.ParseServiceImage("\\??\\C:\\Program Files\\MSI\\LedKeeper.exe"));
		t.Check("svcimage/rejects-junk", RgbConflictCloseExecutor.ParseServiceImage("") == null && RgbConflictCloseExecutor.ParseServiceImage("\"C:\\unterminated") == null && RgbConflictCloseExecutor.ParseServiceImage("C:\\Windows\\System32\\drivers\\x.sys") == null);
		RgbConflictCloseExecutor.TryResolve(1, out RgbCloseDef def);
		t.Check("svcimage/c1-exact-exe-allowed", RgbConflictCloseExecutor.ServiceImageAllowed("\"C:\\Program Files\\ASUS\\ArmouryDevice\\LightingService.exe\"", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("svcimage/svchost-hosted-refused", !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\WINDOWS\\system32\\svchost.exe -k LocalService", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("svcimage/same-exe-outside-pf-refused", !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Users\\a\\LightingService.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
		t.Check("svcimage/other-exe-under-pf-refused", !RgbConflictCloseExecutor.ServiceImageAllowed("C:\\Program Files\\ASUS\\ArmouryCrate.Service.exe", def, "C:\\Program Files", "C:\\Program Files (x86)"));
	}

	private static void PowerAndDevice(RgbTest t)
	{
		t.Check("power/map-suspend", RgbPowerWatchWin32.MapPowerEvent(4u) == RgbPowerEvent.Suspend);
		t.Check("power/map-resume-automatic", RgbPowerWatchWin32.MapPowerEvent(18u) == RgbPowerEvent.Resume);
		t.Check("power/ignores-others", !RgbPowerWatchWin32.MapPowerEvent(7u).HasValue && !RgbPowerWatchWin32.MapPowerEvent(10u).HasValue && !RgbPowerWatchWin32.MapPowerEvent(0u).HasValue);
		t.Eq("devwatch/filter-size", 416, 416);
		t.Eq("devwatch/path-offset", 24, 24);
		t.Eq("devwatch/hid-guid", "4d1e55b2-f16f-11cf-88cb-001111000030", RgbDeviceWatchWin32.GuidDevInterfaceHid.ToString());
		t.Eq("devwatch/parse-terminated", "\\\\?\\HID#VID_0B05&PID_1AA6&MI_02#7&1b2c3d4e&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", RgbDeviceWatchWin32.ParseInterfacePath(EventBuffer(0u, "\\\\?\\HID#VID_0B05&PID_1AA6&MI_02#7&1b2c3d4e&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", terminated: true)));
		t.Eq("devwatch/parse-unterminated", "\\\\?\\HID#VID_0B05&PID_1AA6&MI_02#7&1b2c3d4e&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", RgbDeviceWatchWin32.ParseInterfacePath(EventBuffer(0u, "\\\\?\\HID#VID_0B05&PID_1AA6&MI_02#7&1b2c3d4e&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", terminated: false)));
		t.Check("devwatch/other-filter-type-ignored", RgbDeviceWatchWin32.ParseInterfacePath(EventBuffer(1u, "\\\\?\\HID#VID_0B05&PID_1AA6&MI_02#7&1b2c3d4e&0&0000#{4d1e55b2-f16f-11cf-88cb-001111000030}", terminated: true)) == null);
		t.Check("devwatch/short-buffer-ignored", RgbDeviceWatchWin32.ParseInterfacePath(new byte[20]) == null && RgbDeviceWatchWin32.ParseInterfacePath(EventBuffer(0u, "", terminated: true)) == null);
		t.Eq("devwatch/path-capped", 1024, RgbDeviceWatchWin32.ParseInterfacePath(EventBuffer(0u, new string('x', 3000), terminated: true))?.Length ?? 0);
	}

	private static byte[] EventBuffer(uint filterType, string path, bool terminated)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(path + (terminated ? "\0" : ""));
		byte[] array = new byte[24 + bytes.Length];
		BitConverter.GetBytes(filterType).CopyTo(array, 0);
		RgbDeviceWatchWin32.GuidDevInterfaceHid.ToByteArray().CopyTo(array, 8);
		bytes.CopyTo(array, 24);
		return array;
	}
}
