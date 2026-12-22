using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class ShutdownBreakerSuite : IRgbSelftestSuite
{
	private sealed class DropRecoveryWrite(MemFileOps inner) : IRgbFileOps
	{
		public bool Exists(string path)
		{
			return inner.Exists(path);
		}

		public string? ReadText(string path)
		{
			return inner.ReadText(path);
		}

		public bool EnsureSecureFolder(string path)
		{
			return inner.EnsureSecureFolder(path);
		}

		public void WriteAtomic(string path, string text)
		{
			if (path != "rgb\\breaker-recovery.json")
			{
				inner.WriteAtomic(path, text);
			}
		}
	}

	private sealed class Store : IRgbStateStore
	{
		public bool Persistent => true;

		public RgbStoredState Load()
		{
			return new RgbStoredState(null, Configured: false, RamConsent: false);
		}

		public void SaveDebounced(RgbStoredState state)
		{
		}

		public void Flush()
		{
		}
	}

	public string Name => "shutdown-breaker";

	public int Order => 72;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		IncompleteHostStop(t);
		CleanHostStop(t);
		BreakerHistory(t);
		StateValidation(t);
		Recovery(t);
	}

	private static void IncompleteHostStop(RgbTest t)
	{
		RgbLog.ResetLatchesForTest();
		FakeClock clock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, clock);
		RgbHost rgbHost = RgbHost.CreateForTest(new RgbHostDeps
		{
			Clock = clock,
			Store = new Store(),
			Breaker = rgbCrashBreaker,
			Every = (Action _) => (IDisposable?)null
		});
		ManualResetEventSlim entered = new ManualResetEventSlim();
		try
		{
			ManualResetEventSlim release = new ManualResetEventSlim();
			try
			{
				int completed = 0;
				rgbCrashBreaker.MarkIoActive();
				rgbHost.SmbusLane.Post(() =>
				{
					entered.Set();
					release.Wait(10000);
					Interlocked.Increment(ref completed);
				});
				Task<int> task = Task.Run((Func<int>)rgbHost.SmbusLane.PumpOnce);
				try
				{
					t.Check("fixture/one-lane-in-flight", entered.Wait(2000));
					long tickCount = Environment.TickCount64;
					rgbHost.Stop();
					t.Check("incomplete/stop-is-bounded-and-owner-is-not-abandoned", Environment.TickCount64 - tickCount < 3000 && !task.IsCompleted && completed == 0);
					using JsonDocument jsonDocument = JsonDocument.Parse(memFileOps.ReadText("rgb\\breaker.json"));
					t.Check("incomplete/active-io-evidence-is-not-marked-clean", jsonDocument.RootElement.GetProperty("io_active").GetBoolean());
					t.Check("incomplete/explicit-outcome-survives-process-exit", jsonDocument.RootElement.TryGetProperty("stop_incomplete", out var value) && value.ValueKind == JsonValueKind.True);
				}
				finally
				{
					release.Set();
					task.Wait(2000);
					rgbHost.Stop();
				}
				t.Check("incomplete/lane-owner-finishes-without-replaying-work", completed == 1 && rgbHost.SmbusLane.PumpOnce() == -1);
				int writes = memFileOps.Writes;
				rgbHost.Stop();
				t.Check("incomplete/repeated-stop-keeps-original-verdict", memFileOps.Writes == writes);
				RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(memFileOps, clock);
				t.Check("restart/incomplete-is-distinguishable-without-a-false-crash", rgbCrashBreaker2.PreviousStopIncomplete && !rgbCrashBreaker2.Tripped && Read(memFileOps, out bool active, out List<long> unclean, out bool incomplete) && !active && !incomplete && unclean.Count == 0);
				t.Check("restart/incomplete-evidence-is-explicit", RgbSelftestRunner.Capture.Count("previous rgb shutdown result=stop_incomplete") == 1);
				rgbCrashBreaker2.MarkIoActive();
				string text = memFileOps.ReadText("rgb\\breaker.json");
				rgbCrashBreaker.MarkCleanStop();
				rgbCrashBreaker.MarkIoActive();
				rgbHost.Stop();
				t.Check("restart/retired-host-cannot-clear-or-rearm-new-session", text == memFileOps.ReadText("rgb\\breaker.json"));
				rgbCrashBreaker2.MarkCleanStop();
			}
			finally
			{
				if (release != null)
				{
					((IDisposable)release).Dispose();
				}
			}
		}
		finally
		{
			if (entered != null)
			{
				((IDisposable)entered).Dispose();
			}
		}
	}

	private static void CleanHostStop(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, clock);
		RgbHost rgbHost = RgbHost.CreateForTest(new RgbHostDeps
		{
			Clock = clock,
			Store = new Store(),
			Breaker = rgbCrashBreaker,
			Every = (Action _) => (IDisposable?)null
		});
		rgbCrashBreaker.MarkIoActive();
		rgbHost.Stop();
		t.Check("clean/all-owners-stopped-clears-active-marker", Read(memFileOps, out bool active, out List<long> unclean, out bool incomplete) && !active && !incomplete && unclean.Count == 0);
		string text = memFileOps.ReadText("rgb\\breaker.json");
		rgbCrashBreaker.MarkIoActive();
		rgbCrashBreaker.MarkIncompleteStop();
		rgbHost.Stop();
		t.Check("clean/late-callbacks-cannot-change-terminal-verdict", text == memFileOps.ReadText("rgb\\breaker.json"));
		RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(memFileOps, clock);
		t.Check("clean/legitimate-restart-is-neither-incomplete-nor-tripped", !rgbCrashBreaker2.PreviousStopIncomplete && !rgbCrashBreaker2.Tripped);
	}

	private static void BreakerHistory(RgbTest t)
	{
		FakeClock fakeClock = new FakeClock(1000000L);
		MemFileOps files = new MemFileOps();
		for (int i = 0; i < 3; i++)
		{
			RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(files, fakeClock);
			rgbCrashBreaker.MarkIoActive();
			rgbCrashBreaker.MarkIncompleteStop();
			fakeClock.Advance(1000L);
		}
		RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(files, fakeClock);
		t.Check("history/repeated-requested-timeouts-do-not-invent-crash-loop", rgbCrashBreaker2.PreviousStopIncomplete && !rgbCrashBreaker2.Tripped && Read(files, out bool incomplete, out List<long> unclean, out bool active) && unclean.Count == 0);
		rgbCrashBreaker2.MarkIoActive();
		fakeClock.Advance(1000L);
		RgbCrashBreaker rgbCrashBreaker3 = new RgbCrashBreaker(files, fakeClock);
		t.Check("history/real-crash-after-incomplete-still-counts", !rgbCrashBreaker3.PreviousStopIncomplete && !rgbCrashBreaker3.Tripped && Read(files, out active, out List<long> unclean2, out incomplete) && unclean2.Count == 1);
		rgbCrashBreaker3.MarkIoActive();
		rgbCrashBreaker3.MarkIncompleteStop();
		fakeClock.Advance(1000L);
		RgbCrashBreaker rgbCrashBreaker4 = new RgbCrashBreaker(files, fakeClock);
		t.Check("history/incomplete-stop-does-not-erase-real-crash-history", rgbCrashBreaker4.PreviousStopIncomplete && !rgbCrashBreaker4.Tripped && Read(files, out incomplete, out List<long> unclean3, out active) && unclean3.Count == 1);
		rgbCrashBreaker4.MarkIoActive();
		fakeClock.Advance(1000L);
		t.Check("history/two-actual-crashes-still-trip-with-incomplete-between", new RgbCrashBreaker(files, fakeClock).Tripped);
		MemFileOps files2 = new MemFileOps();
		new RgbCrashBreaker(files2, fakeClock).MarkIncompleteStop();
		t.Check("history/incomplete-engine-without-io-does-not-fabricate-activity", ((Read(files2, out bool active2, out List<long> _, out bool incomplete2) && !active2) & incomplete2) && new RgbCrashBreaker(files2, fakeClock).PreviousStopIncomplete);
		MemFileOps memFileOps = new MemFileOps
		{
			SecureOk = false
		};
		RgbCrashBreaker rgbCrashBreaker5 = new RgbCrashBreaker(memFileOps, fakeClock);
		rgbCrashBreaker5.MarkIoActive();
		rgbCrashBreaker5.MarkIncompleteStop();
		t.Check("history/unsecured-folder-still-performs-no-file-writes", memFileOps.Writes == 0);
	}

	private static void StateValidation(RgbTest t)
	{
		t.Check("state/v1-is-readable-without-invented-stop-request", (RgbCrashBreaker.TryParse("{\"v\":1,\"io_active\":true,\"unclean\":[],\"tripped_until\":0}", out bool ioActive, out List<long> unclean, out long _, out bool stopIncomplete) & ioActive) && !stopIncomplete);
		FakeClock clock = new FakeClock(1000000L);
		MemFileOps memFileOps = new MemFileOps();
		memFileOps.Put("rgb\\breaker.json", "{\"v\":1,\"io_active\":true,\"unclean\":[],\"tripped_until\":0}");
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, clock);
		t.Check("state/v1-unclean-still-counts-and-migrates", !rgbCrashBreaker.PreviousStopIncomplete && !rgbCrashBreaker.Tripped && Read(memFileOps, out bool _, out List<long> unclean2, out bool _) && unclean2.Count == 1 && memFileOps.ReadText("rgb\\breaker.json").Contains("\"v\":2", StringComparison.Ordinal));
		string text = RgbCrashBreaker.Serialize(ioActive: true, new long[1] { 1L }, 2L, stopIncomplete: true);
		t.Check("state/v2-roundtrip-preserves-incomplete-and-history", (RgbCrashBreaker.TryParse(text, out ioActive, out unclean2, out long trippedUntil2, out stopIncomplete) & ioActive & stopIncomplete) && unclean2.SequenceEqual(new long[1] { 1L }) && trippedUntil2 == 2);
		string[] source = new string[6]
		{
			text.Replace("\"stop_incomplete\":true", "\"stop_incomplete\":\"true\""),
			text.Replace("\"stop_incomplete\":true,", ""),
			text.Replace("\"stop_incomplete\":true", "\"stop_incomplete\":true,\"stop_incomplete\":false"),
			text.Replace("\"v\":2", "\"v\":1"),
			text.Replace("\"v\":2", "\"v\":3"),
			text.Replace("\"tripped_until\":2", "\"unknown\":2")
		};
		t.Check("state/invalid-type-missing-duplicate-version-and-key-rejected", source.All((string s) => !RgbCrashBreaker.TryParse(s, out bool _, out List<long> _, out long _, out bool _)));
		MemFileOps memFileOps2 = new MemFileOps();
		RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(memFileOps2, clock);
		rgbCrashBreaker2.MarkIoActive();
		memFileOps2.FailWrites = true;
		rgbCrashBreaker2.MarkIncompleteStop();
		t.Check("state/persistence-failure-never-pretends-the-io-marker-was-cleared", (Read(memFileOps2, out ioActive, out unclean, out stopIncomplete) & ioActive) && !stopIncomplete && RgbSelftestRunner.Capture.Count("crash breaker write failed") >= 1);
	}

	private static void Recovery(RgbTest t)
	{
		FakeClock clock = new FakeClock(1000000L);
		MemFileOps memFileOps = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker = new RgbCrashBreaker(memFileOps, clock);
		string text = memFileOps.ReadText("rgb\\breaker.json");
		t.Check("recovery/blocked-session-advertises-explicit-retry", rgbCrashBreaker.Tripped && rgbCrashBreaker.RecoveryAvailable);
		t.Check("recovery/grant-is-durable-before-release-and-retains-trip", rgbCrashBreaker.TryRecover(out string error) && !rgbCrashBreaker.Tripped && !rgbCrashBreaker.RecoveryAvailable && memFileOps.ReadText("rgb\\breaker.json") == text && memFileOps.Exists("rgb\\breaker-recovery.json"));
		string text2 = memFileOps.ReadText("rgb\\breaker-recovery.json");
		t.Check("recovery/repeated-click-does-not-reset-evidence", !rgbCrashBreaker.TryRecover(out string error2) && error2 == "recovery_exhausted" && text2 == memFileOps.ReadText("rgb\\breaker-recovery.json"));
		rgbCrashBreaker.MarkIoActive();
		clock.Advance(1000L);
		RgbCrashBreaker rgbCrashBreaker2 = new RgbCrashBreaker(memFileOps, clock);
		t.Check("recovery/one-failed-trial-relocks-without-auto-replay", rgbCrashBreaker2.Tripped && !rgbCrashBreaker2.RecoveryAvailable && !rgbCrashBreaker2.TryRecover(out string error3) && error3 == "recovery_exhausted" && Read(memFileOps, out bool active, out List<long> unclean, out bool active2) && !active && unclean.Count == 2);
		RgbCrashBreaker rgbCrashBreaker3 = new RgbCrashBreaker(memFileOps, clock);
		t.Check("recovery/restarts-cannot-renew-retry-budget", rgbCrashBreaker3.Tripped && !rgbCrashBreaker3.RecoveryAvailable && text2 == memFileOps.ReadText("rgb\\breaker-recovery.json"));
		MemFileOps files = TrippedFiles();
		new RgbCrashBreaker(files, clock).TryRecover(out error);
		RgbCrashBreaker rgbCrashBreaker4 = new RgbCrashBreaker(files, clock);
		t.Check("recovery/exit-before-first-io-cannot-replay-the-grant", rgbCrashBreaker4.Tripped && !rgbCrashBreaker4.RecoveryAvailable);
		MemFileOps files2 = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker5 = new RgbCrashBreaker(files2, clock);
		rgbCrashBreaker5.TryRecover(out error);
		rgbCrashBreaker5.MarkCleanStop();
		RgbCrashBreaker rgbCrashBreaker6 = new RgbCrashBreaker(files2, clock);
		t.Check("recovery/clean-cancel-before-first-io-cannot-authorize-next-boot", rgbCrashBreaker6.Tripped && !rgbCrashBreaker6.RecoveryAvailable);
		MemFileOps memFileOps2 = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker7 = new RgbCrashBreaker(memFileOps2, clock);
		rgbCrashBreaker7.TryRecover(out error);
		rgbCrashBreaker7.MarkIoActive();
		rgbCrashBreaker7.MarkCleanStop();
		RgbCrashBreaker rgbCrashBreaker8 = new RgbCrashBreaker(memFileOps2, clock);
		t.Check("recovery/clean-quiescent-stop-allows-normal-next-boot", !rgbCrashBreaker8.Tripped && !rgbCrashBreaker8.RecoveryAvailable && memFileOps2.Exists("rgb\\breaker-recovery.json"));
		clock.Advance(601000L);
		rgbCrashBreaker8.MarkIoActive();
		clock.Advance(1000L);
		RgbCrashBreaker rgbCrashBreaker9 = new RgbCrashBreaker(memFileOps2, clock);
		t.Check("recovery/crash-after-clean-restart-still-cannot-loop", rgbCrashBreaker9.Tripped && !rgbCrashBreaker9.RecoveryAvailable);
		MemFileOps files3 = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker10 = new RgbCrashBreaker(files3, clock);
		rgbCrashBreaker10.TryRecover(out error);
		rgbCrashBreaker10.MarkIoActive();
		rgbCrashBreaker10.MarkIncompleteStop();
		RgbCrashBreaker rgbCrashBreaker11 = new RgbCrashBreaker(files3, clock);
		t.Check("recovery/incomplete-trial-keeps-lock-without-fabricated-crash", rgbCrashBreaker11.Tripped && !rgbCrashBreaker11.RecoveryAvailable && rgbCrashBreaker11.PreviousStopIncomplete && Read(files3, out active2, out List<long> unclean2, out bool active3) && unclean2.Count == 1);
		MemFileOps files4 = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker12 = new RgbCrashBreaker(files4, clock);
		clock.Advance(86399000L);
		rgbCrashBreaker12.TryRecover(out error);
		rgbCrashBreaker12.MarkIoActive();
		clock.Advance(2000L);
		rgbCrashBreaker12.MarkIncompleteStop();
		RgbCrashBreaker rgbCrashBreaker13 = new RgbCrashBreaker(files4, clock);
		t.Check("recovery/incomplete-trial-crossing-original-deadline-stays-locked", rgbCrashBreaker13.Tripped && !rgbCrashBreaker13.RecoveryAvailable && rgbCrashBreaker13.PreviousStopIncomplete && Read(files4, out active3, out List<long> unclean3, out active2) && unclean3.Count == 0);
		MemFileOps memFileOps3 = TrippedFiles();
		RgbCrashBreaker rgbCrashBreaker14 = new RgbCrashBreaker(memFileOps3, clock);
		memFileOps3.FailWrites = true;
		t.Check("recovery/persistence-failure-cannot-authorize-hardware", !rgbCrashBreaker14.TryRecover(out string error4) && error4 == "recovery_persist_failed" && rgbCrashBreaker14.Tripped && !rgbCrashBreaker14.RecoveryAvailable);
		RgbCrashBreaker rgbCrashBreaker15 = new RgbCrashBreaker(new DropRecoveryWrite(TrippedFiles()), clock);
		t.Check("recovery/unverified-write-cannot-authorize-hardware", !rgbCrashBreaker15.TryRecover(out string error5) && error5 == "recovery_persist_failed" && rgbCrashBreaker15.Tripped);
		MemFileOps memFileOps4 = new MemFileOps
		{
			SecureOk = false
		};
		RgbCrashBreaker rgbCrashBreaker16 = new RgbCrashBreaker(memFileOps4, clock);
		t.Check("recovery/unsecured-state-cannot-grant-retry", !rgbCrashBreaker16.RecoveryAvailable && !rgbCrashBreaker16.TryRecover(out error) && memFileOps4.Writes == 0);
		string[] array = new string[4]
		{
			"garbage",
			"{}",
			"{\"v\":1,\"v\":1}",
			new string('x', 4097)
		};
		foreach (string text3 in array)
		{
			MemFileOps memFileOps5 = TrippedFiles();
			memFileOps5.Put("rgb\\breaker-recovery.json", text3);
			RgbCrashBreaker rgbCrashBreaker17 = new RgbCrashBreaker(memFileOps5, clock);
			t.Check("recovery/invalid-receipt-refused-" + text3.Length, rgbCrashBreaker17.Tripped && !rgbCrashBreaker17.RecoveryAvailable && !rgbCrashBreaker17.TryRecover(out error));
		}
		RgbCrashBreaker rgbCrashBreaker18 = new RgbCrashBreaker(TrippedFiles(), clock);
		rgbCrashBreaker18.MarkCleanStop();
		t.Check("recovery/retired-owner-cannot-authorize-a-retry", !rgbCrashBreaker18.TryRecover(out error) && rgbCrashBreaker18.Tripped);
		clock.Advance(86401000L);
		t.Check("recovery/normal-cooldown-still-expires", !rgbCrashBreaker3.Tripped && !new RgbCrashBreaker(memFileOps, clock).Tripped);
		MemFileOps TrippedFiles()
		{
			long num = new DateTimeOffset(clock.UtcNow).ToUnixTimeMilliseconds();
			MemFileOps memFileOps6 = new MemFileOps();
			memFileOps6.Put("rgb\\breaker.json", RgbCrashBreaker.Serialize(ioActive: false, new long[1] { num - 1000 }, num + 86400000));
			return memFileOps6;
		}
	}

	private static bool Read(MemFileOps files, out bool active, out List<long> unclean, out bool incomplete)
	{
		long trippedUntil;
		return RgbCrashBreaker.TryParse(files.ReadText("rgb\\breaker.json") ?? "", out active, out unclean, out trippedUntil, out incomplete);
	}
}
