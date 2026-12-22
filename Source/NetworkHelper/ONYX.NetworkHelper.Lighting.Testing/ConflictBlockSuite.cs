using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class ConflictBlockSuite : IRgbSelftestSuite
{
	private sealed class FakeScm : IRgbServiceStartControl
	{
		public readonly Dictionary<string, int> Starts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		public readonly HashSet<string> BadImage = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public readonly List<string> Log = new List<string>();

		public MemFileOps? Files;

		public int JournalCountAtFirstSet = -1;

		public bool FailStart;

		public (string Key, int Start)? Query(string nameOrDisplay)
		{
			if (!Starts.TryGetValue(nameOrDisplay, out var value))
			{
				return null;
			}
			return (nameOrDisplay, value);
		}

		public bool ImageAllowed(string key, RgbCloseDef def)
		{
			return !BadImage.Contains(key);
		}

		public bool SetStart(string key, int start)
		{
			if (JournalCountAtFirstSet < 0 && Files != null)
			{
				RgbConflictBlocker.TryParse(Files.ReadText("rgb\\conflict_block.json"), out RgbBlockJournal j);
				JournalCountAtFirstSet = j.Services.Count;
			}
			Starts[key] = start;
			Log.Add("set " + key + "=" + start);
			return true;
		}

		public bool Start(string key)
		{
			Log.Add("start " + key);
			return !FailStart;
		}
	}

	public string Name => "conflict-block";

	public int Order => 61;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		Respawn(t);
		SdkDependency(t);
		MemFileOps memFileOps = new MemFileOps();
		FakeScm fakeScm = new FakeScm
		{
			Files = memFileOps
		};
		fakeScm.Starts["LightingService"] = 2;
		fakeScm.Starts["CorsairService"] = 2;
		fakeScm.Starts["CorsairLLAService"] = 3;
		fakeScm.Starts["OpenRGB"] = 2;
		fakeScm.Starts["LedKeeper"] = 2;
		fakeScm.BadImage.Add("LedKeeper");
		fakeScm.Starts["SomethingElse"] = 2;
		List<int> closes = new List<int>();
		HashSet<string> procs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "OpenRGB", "iCUE" };
		HashSet<string> svcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		RgbConflictBlocker rgbConflictBlocker = new RgbConflictBlocker(memFileOps, fakeScm, (int id) =>
		{
			closes.Add(id);
			return (RgbCloseResultDto?)null;
		}, Snap);
		rgbConflictBlocker.Load();
		t.Check("off/by-default-nothing", !rgbConflictBlocker.On && fakeScm.Log.Count == 0 && closes.Count == 0);
		rgbConflictBlocker.SetOn(on: true);
		rgbConflictBlocker.Work();
		RgbBlockJournal rgbBlockJournal = RgbConflictBlocker.ReadJournal(memFileOps);
		t.Check("on/journal-before-first-change", fakeScm.JournalCountAtFirstSet >= 1, "journal=" + fakeScm.JournalCountAtFirstSet);
		t.Check("on/originals-recorded", rgbBlockJournal.On && rgbBlockJournal.Services.Count == 4 && rgbBlockJournal.Services.Any((RgbBlockedService s) => s.Key == "LightingService" && s.Start == 2) && rgbBlockJournal.Services.Any((RgbBlockedService s) => s.Key == "CorsairLLAService" && s.Start == 3) && rgbBlockJournal.Services.Any((RgbBlockedService s) => s.Key == "OpenRGB" && s.Start == 2) && rgbBlockJournal.Services.Any((RgbBlockedService s) => s.Key == "CorsairService" && s.Start == 2), string.Join(",", rgbBlockJournal.Services.Select((RgbBlockedService s) => s.Key + "=" + s.Start)));
		t.Check("on/services-disabled", fakeScm.Starts["LightingService"] == 4 && fakeScm.Starts["OpenRGB"] == 4 && fakeScm.Starts["CorsairLLAService"] == 4);
		t.Check("on/bad-image-and-foreign-untouched", fakeScm.Starts["LedKeeper"] == 2 && fakeScm.Starts["SomethingElse"] == 2);
		t.Check("on/running-apps-closed", closes.OrderBy((int x) => x).SequenceEqual(new int[2] { 6, 8 }), string.Join(",", closes));
		procs.Clear();
		closes.Clear();
		rgbConflictBlocker.Work();
		t.Check("tick/nothing-running-nothing-closed", closes.Count == 0);
		procs.Add("OpenRGB");
		rgbConflictBlocker.Work();
		t.Check("tick/reopened-app-closed-again", closes.SequenceEqual(new int[1] { 8 }));
		fakeScm.Starts["LightingService"] = 2;
		rgbConflictBlocker.Work();
		rgbBlockJournal = RgbConflictBlocker.ReadJournal(memFileOps);
		t.Check("tick/re-enabled-service-disabled-again", fakeScm.Starts["LightingService"] == 4 && rgbBlockJournal.Services.Single((RgbBlockedService s) => s.Key == "LightingService").Start == 2);
		RgbConflictBlocker rgbConflictBlocker2 = new RgbConflictBlocker(memFileOps, fakeScm, (int id) =>
		{
			closes.Add(id);
			return (RgbCloseResultDto?)null;
		}, Snap);
		rgbConflictBlocker2.Load();
		t.Check("restart/stays-on", rgbConflictBlocker2.On && rgbConflictBlocker2.Journal.Services.Count == 4);
		fakeScm.Log.Clear();
		rgbConflictBlocker2.SetOn(on: false);
		rgbConflictBlocker2.Work();
		rgbBlockJournal = RgbConflictBlocker.ReadJournal(memFileOps);
		t.Check("off/originals-restored", fakeScm.Starts["LightingService"] == 2 && fakeScm.Starts["OpenRGB"] == 2 && fakeScm.Starts["CorsairLLAService"] == 3);
		t.Check("off/auto-services-started", fakeScm.Log.Contains("start LightingService") && fakeScm.Log.Contains("start OpenRGB") && !fakeScm.Log.Contains("start CorsairLLAService"), string.Join(" | ", fakeScm.Log));
		t.Check("off/journal-empty", !rgbBlockJournal.On && rgbBlockJournal.Services.Count == 0 && !rgbConflictBlocker2.On);
		closes.Clear();
		procs.Add("OpenRGB");
		rgbConflictBlocker2.Work();
		t.Check("off/no-more-closing", closes.Count == 0);
		t.Check("journal/foreign-key-rejected", !RgbConflictBlocker.TryParse("{\"v\":1,\"on\":true,\"services\":[{\"key\":\"WinDefend\",\"start\":4}]}", out RgbBlockJournal j));
		t.Check("journal/boot-start-rejected", !RgbConflictBlocker.TryParse("{\"v\":1,\"on\":true,\"services\":[{\"key\":\"LightingService\",\"start\":0}]}", out j));
		t.Check("journal/dup-rejected", !RgbConflictBlocker.TryParse("{\"v\":1,\"on\":true,\"services\":[{\"key\":\"OpenRGB\",\"start\":2},{\"key\":\"openrgb\",\"start\":3}]}", out j));
		t.Check("journal/roundtrip", RgbConflictBlocker.TryParse(RgbConflictBlocker.Serialize(new RgbBlockJournal(On: true, new RgbBlockedService[2]
		{
			new RgbBlockedService("LightingService", 2),
			new RgbBlockedService("Corsair Device Control Service", 3)
		})), out RgbBlockJournal j2) && j2.On && j2.Services.Count == 2 && j2.Services[1].Start == 3);
		memFileOps.Put("rgb\\conflict_block.json", "{\"v\":1,\"on\":true,\"services\":[{\"key\":\"WinDefend\",\"start\":4}]}");
		RgbConflictBlocker rgbConflictBlocker3 = new RgbConflictBlocker(memFileOps, fakeScm, (int _) => (RgbCloseResultDto?)null, Snap);
		rgbConflictBlocker3.Load();
		t.Check("journal/tampered-file-means-off", !rgbConflictBlocker3.On && rgbConflictBlocker3.Journal.Services.Count == 0);
		RgbConflictSnapshot Snap()
		{
			return new RgbConflictSnapshot(new HashSet<string>(procs, StringComparer.OrdinalIgnoreCase), new HashSet<string>(svcs, StringComparer.OrdinalIgnoreCase), OpenRgbPort: false);
		}
	}

	private static void SdkDependency(RgbTest t)
	{
		MemFileOps files = new MemFileOps();
		FakeScm fakeScm = new FakeScm
		{
			Files = files
		};
		fakeScm.Starts["LightingService"] = 2;
		fakeScm.Starts["OpenRGB"] = 2;
		List<int> closes = new List<int>();
		RgbConflictBlocker rgbConflictBlocker = new RgbConflictBlocker(files, fakeScm, (int id) =>
		{
			closes.Add(id);
			return (RgbCloseResultDto?)null;
		}, Snap, null, (int id) => id == 1);
		rgbConflictBlocker.SetOn(on: true);
		rgbConflictBlocker.Work();
		t.Check("sdk/keeps-lighting-service-and-blocks-other-writers", fakeScm.Starts["LightingService"] == 2 && fakeScm.Starts["OpenRGB"] == 4 && !closes.Contains(1) && closes.Contains(8) && !rgbConflictBlocker.Journal.Services.Any((RgbBlockedService s) => s.Key == "LightingService"));
		string[] array = new string[5] { "owned", "original-disabled", "start-fails", "wrong-image", "no-receipt" };
		foreach (string text in array)
		{
			files = new MemFileOps();
			fakeScm = new FakeScm
			{
				Files = files,
				FailStart = (text == "start-fails")
			};
			fakeScm.Starts["LightingService"] = 4;
			if (text == "wrong-image")
			{
				fakeScm.BadImage.Add("LightingService");
			}
			List<RgbBlockedService> list = new List<RgbBlockedService>
			{
				new RgbBlockedService("OpenRGB", 3)
			};
			if (text != "no-receipt")
			{
				list.Add(new RgbBlockedService("LightingService", (text == "original-disabled") ? 4 : 2));
			}
			files.Put("rgb\\conflict_block.json", RgbConflictBlocker.Serialize(new RgbBlockJournal(On: true, list)));
			rgbConflictBlocker = new RgbConflictBlocker(files, fakeScm, (int _) => (RgbCloseResultDto?)null, () => new RgbConflictSnapshot(new HashSet<string>(), new HashSet<string>(), OpenRgbPort: false), null, (int id) => id == 1);
			rgbConflictBlocker.Load();
			rgbConflictBlocker.Work();
			bool flag = rgbConflictBlocker.Journal.Services.Any((RgbBlockedService s) => s.Key == "LightingService");
			RgbTest rgbTest = t;
			string row = "sdk/" + text + "/owned-receipt-only";
			bool ok;
			if (text == "owned")
			{
				ok = fakeScm.Starts["LightingService"] == 2 && fakeScm.Log.Contains("start LightingService") && !flag;
			}
			else
			{
				ok = ((text == "start-fails") ? (flag && fakeScm.Log.Contains("start LightingService")) : (fakeScm.Log.Count == 0 && fakeScm.Starts["LightingService"] == 4 && flag == (text != "no-receipt")));
			}
			rgbTest.Check(row, ok);
			t.Check("sdk/" + text + "/other-recovery-receipt-preserved", rgbConflictBlocker.Journal.On && rgbConflictBlocker.Journal.Services.Any((RgbBlockedService s) => s.Key == "OpenRGB" && s.Start == 3));
		}
		files = new MemFileOps();
		fakeScm = new FakeScm
		{
			Files = files
		};
		fakeScm.Starts["LightingService"] = 4;
		files.Put("rgb\\conflict_block.json", RgbConflictBlocker.Serialize(new RgbBlockJournal(On: true, new RgbBlockedService[1]
		{
			new RgbBlockedService("LightingService", 2)
		})));
		bool drained = false;
		rgbConflictBlocker = new RgbConflictBlocker(files, fakeScm, (int _) => (RgbCloseResultDto?)null, () => new RgbConflictSnapshot(new HashSet<string>(), new HashSet<string>(), OpenRgbPort: false), null, (int id) => id == 1, (int _) => drained);
		rgbConflictBlocker.Load();
		rgbConflictBlocker.Work();
		t.Check("sdk/no-service-restart-before-native-lanes-drain", fakeScm.Starts["LightingService"] == 4 && fakeScm.Log.Count == 0 && rgbConflictBlocker.Journal.Services.Count == 1);
		drained = true;
		rgbConflictBlocker.Work();
		t.Check("sdk/drained-positive-control-restores-owned-dependency", fakeScm.Starts["LightingService"] == 2 && fakeScm.Log.Contains("start LightingService") && rgbConflictBlocker.Journal.Services.Count == 0);
		static RgbConflictSnapshot Snap()
		{
			return new RgbConflictSnapshot(new HashSet<string> { "LightingService", "OpenRGB" }, new HashSet<string>(), OpenRgbPort: false);
		}
	}

	private static void Respawn(RgbTest t)
	{
		long now = 0L;
		MemFileOps files = new MemFileOps();
		FakeScm fakeScm = new FakeScm
		{
			Files = files
		};
		fakeScm.Starts["L-Connect Service"] = 2;
		HashSet<string> procs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "L-Connect-Service" };
		List<int> calls = new List<int>();
		RgbConflictBlocker rgbConflictBlocker = new RgbConflictBlocker(files, fakeScm, (int id) =>
		{
			calls.Add(id);
			return new RgbCloseResultDto
			{
				CameBack = false
			};
		}, () => new RgbConflictSnapshot(procs, new HashSet<string>(), OpenRgbPort: false), () => now);
		rgbConflictBlocker.SetOn(on: true);
		rgbConflictBlocker.Work();
		procs.Clear();
		now += 5000L;
		rgbConflictBlocker.Work();
		procs.Add("L-Connect-Service");
		now += 10000L;
		rgbConflictBlocker.Work();
		t.Check("respawn/two-delayed-returns-attempted", calls.SequenceEqual(new int[2] { 11, 11 }));
		now += 15000L;
		rgbConflictBlocker.Work();
		t.Check("respawn/third-close-suppressed-even-with-came-back-false", calls.Count == 2);
		fakeScm.Starts["L-Connect Service"] = 2;
		now += 120000L;
		rgbConflictBlocker.Work();
		t.Check("respawn/paused-source-not-disabled-again", fakeScm.Starts["L-Connect Service"] == 2 && calls.Count == 2);
		procs.Clear();
		rgbConflictBlocker.Work();
		procs.Add("L-Connect-Service");
		rgbConflictBlocker.Work();
		t.Check("respawn/empty-snapshot-does-not-unlatch", calls.Count == 2);
		procs.Add("LEDKeeper2");
		rgbConflictBlocker.Work();
		t.Check("respawn/other-source-independent", calls.SequenceEqual(new int[3] { 11, 11, 5 }));
		rgbConflictBlocker.SetOn(on: false);
		rgbConflictBlocker.Work();
		rgbConflictBlocker.SetOn(on: true);
		rgbConflictBlocker.Work();
		t.Check("respawn/explicit-toggle-allows-retry", Enumerable.Count(calls, (int id) => id == 11) == 3);
		int spacedCalls = 0;
		RgbConflictBlocker rgbConflictBlocker2 = new RgbConflictBlocker(new MemFileOps(), new FakeScm(), (int _) =>
		{
			spacedCalls++;
			return (RgbCloseResultDto?)null;
		}, () => new RgbConflictSnapshot(new HashSet<string> { "OpenRGB" }, new HashSet<string>(), OpenRgbPort: false), () => now);
		rgbConflictBlocker2.SetOn(on: true);
		for (int num = 0; num < 4; num++)
		{
			rgbConflictBlocker2.Work();
			now += 60000L;
		}
		t.Check("respawn/infrequent-manual-reopens-still-close", spacedCalls == 4);
		rgbConflictBlocker2.Work();
		rgbConflictBlocker2.Work();
		rgbConflictBlocker2.Work();
		t.Check("respawn/unknown-close-result-also-bounded", spacedCalls == 6);
	}
}
