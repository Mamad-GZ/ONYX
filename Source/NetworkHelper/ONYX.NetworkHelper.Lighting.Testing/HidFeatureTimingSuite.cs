using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class HidFeatureTimingSuite : IRgbSelftestSuite
{
	private sealed class TestPolicy : HidReportPolicy
	{
		public bool Allow = true;

		public bool Save;

		public bool Throw;

		public override int MaxReportLength => 1024;

		public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> report, out HidRateClass rate, out string reason)
		{
			if (Throw)
			{
				throw new InvalidOperationException("timing-policy-exception");
			}
			rate = ((kind != HidReportKind.FeatureGet) ? HidRateClass.Stream : HidRateClass.Identity);
			reason = (Allow ? "" : "timing-test-policy");
			return Allow;
		}

		public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> report)
		{
			return Save;
		}
	}

	private sealed class ScriptClock : IHidTimingClock
	{
		private readonly Queue<long> _values;

		public int Remaining => _values.Count;

		public long NowUs => _values.Dequeue();

		public ScriptClock(params long[] values)
		{
			_values = new Queue<long>(values);
		}
	}

	private sealed class FlatClock : IHidTimingClock
	{
		public long Value;

		public int Reads;

		public long NowUs
		{
			get
			{
				Reads++;
				return Value;
			}
		}
	}

	private sealed class TimingSink : IRgbLogSink
	{
		public readonly List<string> Lines = new List<string>();

		public Action? Observe;

		public List<string> Timing => Lines.Where((string l) => l.Contains("hid msi feature timing revision=1")).ToList();

		public void Line(string text)
		{
			Observe?.Invoke();
			Lines.Add(text);
		}

		public void Clear()
		{
			Lines.Clear();
			Observe = null;
		}
	}

	private class PlainBackend : IHidBackend, IDisposable
	{
		public int Calls;

		public HidCandidate Info { get; }

		public PlainBackend(HidCandidate candidate)
		{
			Info = candidate;
		}

		public virtual bool SetFeature(ReadOnlySpan<byte> report)
		{
			Calls++;
			return true;
		}

		public bool Write(ReadOnlySpan<byte> report)
		{
			Calls++;
			return true;
		}

		public int GetFeature(Span<byte> buffer)
		{
			return 1;
		}

		public int Read(Span<byte> buffer, int timeoutMs)
		{
			return -1;
		}

		public void Dispose()
		{
		}
	}

	private sealed class CoreBackend : PlainBackend, IHidFeatureTimingBackend
	{
		private readonly HidTransferCore _core;

		public CoreBackend(HidCandidate candidate, HidTransferCore core)
			: base(candidate)
		{
			_core = core;
		}

		public override bool SetFeature(ReadOnlySpan<byte> report)
		{
			return _core.SetFeature(report);
		}

		public bool SetFeatureWithTiming(ReadOnlySpan<byte> report, out HidFeatureBackendTiming timing)
		{
			return _core.SetFeatureWithTiming(report, out timing);
		}
	}

	private sealed class TimedIo : IHidOverlappedIo, IHidFeatureTimingIo
	{
		private readonly IHidTimingClock _clock;

		public bool Ok = true;

		public int Error;

		public int Calls;

		public int Begins;

		public int Waits;

		public int Cancels;

		public byte[] LastBytes = Array.Empty<byte>();

		public TimedIo(IHidTimingClock clock)
		{
			_clock = clock;
		}

		public HidIoStart Begin(HidIoKind kind, nint buffer, int length)
		{
			Begins++;
			return HidIoStart.Completed;
		}

		public bool Wait(int timeoutMs)
		{
			Waits++;
			return true;
		}

		public void Cancel()
		{
			Cancels++;
		}

		public bool Result(out int transferred)
		{
			transferred = 0;
			return true;
		}

		public bool SetFeature(nint buffer, int length, out int win32Error)
		{
			Calls++;
			LastBytes = new byte[length];
			Marshal.Copy(buffer, LastBytes, 0, length);
			win32Error = ((!Ok) ? Error : 0);
			return Ok;
		}

		public bool SetFeatureWithTiming(nint buffer, int length, out int win32Error, out long nativeUs, out bool nativeCalled)
		{
			long nowUs = _clock.NowUs;
			bool result = SetFeature(buffer, length, out win32Error);
			nativeUs = _clock.NowUs - nowUs;
			nativeCalled = true;
			return result;
		}

		public void Close(bool freeMemory)
		{
		}
	}

	public string Name => "hid-feature-timing";

	public int Order => 24;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		IRgbLogSink sink = RgbLog.Sink;
		TimingSink timingSink = (TimingSink)(RgbLog.Sink = new TimingSink());
		try
		{
			SeparatedIntervals(t, timingSink);
			Refusals(t, timingSink);
			UnknownBackend(t, timingSink);
			Scope(t, timingSink);
			AggregateWindows(t, timingSink);
			Failure(t, timingSink);
			NoNativeFailure(t, timingSink);
			GateException(t, timingSink);
			FrameCorrelation(t, timingSink);
			BoundedCompletionTiming(t, timingSink);
		}
		finally
		{
			timingSink.Lines.Clear();
			timingSink.Observe = null;
			RgbLog.Sink = sink;
		}
	}

	private static void BoundedCompletionTiming(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock clock = new FlatClock();
		HidWinSuite.BoundedFeatureIo boundedFeatureIo = new HidWinSuite.BoundedFeatureIo
		{
			OnWait = () =>
			{
				clock.Value += 93L;
			}
		};
		boundedFeatureIo.Inner.Starts.Enqueue(HidIoStart.Pending);
		boundedFeatureIo.Inner.Waits.Enqueue(item: true);
		boundedFeatureIo.Inner.Results.Enqueue((true, 0, null));
		using HidTransferCore core = new HidTransferCore(boundedFeatureIo, 1, 761, 761, "timing:bounded", clock);
		TxResult txResult = Port(new CoreBackend(Candidate(3504, 118), core), clock, "timing:bounded").Item1.Send(HidReportKind.FeatureSet, LiteralFrame());
		string text = sink.Timing.Single();
		t.Check("bounded-feature-measures-begin-through-completion-not-only-submission", txResult == TxResult.Ok && text.Contains("feature_io=overlapped_ioctl feature_completion=ok native_duration_scope=begin_to_completion") && text.Contains("native_setfeature_us[n=1,sum=93,max=93]") && text.Contains("win32=0") && boundedFeatureIo.Inner.Begins.Count == 1 && boundedFeatureIo.Inner.Begins[0].Length == 761 && boundedFeatureIo.Inner.SetFeatures.Count == 0);
	}

	private static void SeparatedIntervals(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		ScriptClock scriptClock = new ScriptClock(0L, 2L, 5L, 12L, 15L, 25L, 35L, 38L, 131L, 140L, 145L);
		TimedIo timedIo = new TimedIo(scriptClock);
		using HidTransferCore hidTransferCore = new HidTransferCore(timedIo, 1, 761, 761, "timing:separation", scriptClock);
		HidPort item = Port(new CoreBackend(Candidate(3504, 118), hidTransferCore), scriptClock, "timing:separation").Item1;
		object portLock = Private(item, "_sync");
		object coreLock = Private(hidTransferCore, "_sync");
		object journalLock = Private(Private(item, "_featureTiming"), "_sync");
		bool locksFree = true;
		sink.Observe = () =>
		{
			locksFree &= !Monitor.IsEntered(portLock) && !Monitor.IsEntered(coreLock) && !Monitor.IsEntered(journalLock);
		};
		byte[] array = LiteralFrame();
		TxResult txResult = item.Send(HidReportKind.FeatureSet, array);
		string text = sink.Timing.Single();
		t.Check("separate-port-core-native-total", txResult == TxResult.Ok && scriptClock.Remaining == 0 && text.Contains("port_lock_wait_us[n=1,sum=3,max=3]") && text.Contains("gate_preparation_us[n=1,sum=7,max=7]") && text.Contains("backend_lock_wait_us[n=1,sum=10,max=10]") && text.Contains("backend_preparation_us[n=1,sum=10,max=10]") && text.Contains("native_setfeature_us[n=1,sum=93,max=93]") && text.Contains("backend_total_us[n=1,sum=125,max=125]") && text.Contains("total_us[n=1,sum=145,max=145]"), text);
		t.Check("literal-report-padding-unchanged", timedIo.Calls == 1 && timedIo.LastBytes.Length == 761 && timedIo.LastBytes.AsSpan(0, 727).SequenceEqual(array) && timedIo.LastBytes.AsSpan(727).ToArray().All((byte b) => b == 0) && timedIo.Begins == 0 && timedIo.Cancels == 0 && timedIo.Waits == 0);
		t.Check("telemetry-outside-all-three-locks", locksFree && sink.Timing.Count == 1);
		t.Check("telemetry-has-no-payload-or-physical-fps-claim", !text.Contains("123456", StringComparison.OrdinalIgnoreCase) && !text.Contains("payload", StringComparison.OrdinalIgnoreCase) && text.Contains("physical_fps=unknown"));
		sink.Observe = null;
	}

	private static void Refusals(RgbTest t, TimingSink sink)
	{
		string[] array = new string[5] { "policy", "hold", "save", "shape", "rate" };
		foreach (string text in array)
		{
			sink.Clear();
			FlatClock clock = new FlatClock();
			PlainBackend plainBackend = new PlainBackend(Candidate(3504, 118));
			(HidPort, HoldGate, TestPolicy) tuple = Port(plainBackend, clock, "timing:refuse:" + text, 1);
			HidPort item = tuple.Item1;
			HoldGate item2 = tuple.Item2;
			TestPolicy item3 = tuple.Item3;
			byte[] array2 = LiteralFrame();
			TxResult txResult = TxResult.NotPermitted;
			switch (text)
			{
			case "policy":
				item3.Allow = false;
				break;
			case "hold":
				item2.SetPolicy(RgbPolicy.HoldGame);
				txResult = TxResult.Held;
				break;
			case "save":
				item3.Save = true;
				txResult = TxResult.SaveRefused;
				break;
			case "shape":
				array2 = new byte[762];
				array2[0] = 81;
				txResult = TxResult.ShapeRefused;
				break;
			case "rate":
				item.Send(HidReportKind.FeatureSet, array2);
				txResult = TxResult.RateLimited;
				break;
			}
			int calls = plainBackend.Calls;
			TxResult txResult2 = item.Send(HidReportKind.FeatureSet, array2);
			string text2 = sink.Timing.Single();
			t.Check("refused-" + text + "-no-native", txResult2 == txResult && plainBackend.Calls == calls && text2.Contains("refused=1 no_native=1") && text2.Contains("native_setfeature_us[n=0,sum=unknown,max=unknown]"), text2);
		}
	}

	private static void UnknownBackend(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock flatClock = new FlatClock();
		PlainBackend plainBackend = new PlainBackend(Candidate(3504, 118));
		FakeClock fakeClock = new FakeClock(1000000L);
		HidPort item = Port(plainBackend, flatClock, "timing:unknown", 15, fakeClock).Item1;
		item.Send(HidReportKind.FeatureSet, LiteralFrame());
		flatClock.Value = 60000000L;
		fakeClock.Advance(60000L);
		item.Send(HidReportKind.FeatureSet, LiteralFrame());
		string text = sink.Timing.Single();
		t.Check("legacy-backend-explicit-unknown-not-zero", plainBackend.Calls == 2 && text.Contains("native_unknown=2") && text.Contains("native_called=0") && text.Contains("no_native=0") && text.Contains("backend_lock_wait_us[n=0,sum=unknown,max=unknown]") && text.Contains("native_setfeature_us[n=0,sum=unknown,max=unknown]"), text);
	}

	private static void Scope(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock flatClock = new FlatClock();
		(ushort, ushort, byte, HidReportKind)[] array = new (ushort, ushort, byte, HidReportKind)[4]
		{
			(5218, 118, 81, HidReportKind.FeatureSet),
			(3504, 4660, 81, HidReportKind.FeatureSet),
			(3504, 118, 82, HidReportKind.FeatureSet),
			(3504, 118, 81, HidReportKind.Output)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (vid, pid, b, kind) = array[i];
			Port(new PlainBackend(Candidate(vid, pid)), flatClock, "timing:scope:" + vid + ":" + pid + ":" + b + ":" + kind).Item1.Send(kind, new byte[1] { b });
		}
		t.Check("only-exact-msi-feature50-51-measured", flatClock.Reads == 0 && sink.Timing.Count == 0);
	}

	private static void AggregateWindows(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		HidFeatureTimingJournal hidFeatureTimingJournal = new HidFeatureTimingJournal("timing:windows");
		hidFeatureTimingJournal.Record(Sample(81, 0L, 100L, TxResult.Ok));
		for (int i = 1; i < 100; i++)
		{
			hidFeatureTimingJournal.Record(Sample(81, i * 1000, i * 1000 + 100, TxResult.Ok));
		}
		t.Eq("first-native-only-not-per-frame", 1, sink.Timing.Count);
		hidFeatureTimingJournal.Record(Sample(81, 60000000L, 60000100L, TxResult.Ok));
		string text = sink.Timing.Last();
		t.Check("sixty-second-window-counts-reset", sink.Timing.Count == 2 && text.Contains("reason=periodic") && text.Contains("attempts=100 ok=100") && text.Contains("native_setfeature_us[n=100,sum=9300,max=93]"));
		hidFeatureTimingJournal.Record(Sample(80, 60000200L, 60000300L, TxResult.Ok));
		hidFeatureTimingJournal.Record(Sample(81, 60000400L, 60000500L, TxResult.ShapeRefused, noNative: true));
		for (int j = 0; j < 100; j++)
		{
			hidFeatureTimingJournal.Record(Sample(81, 60000600 + j, 60000700 + j, TxResult.ShapeRefused, noNative: true));
		}
		t.Check("separate-report-buckets-and-first-failure-bounded", sink.Timing.Count == 4 && sink.Timing[2].Contains("report=0x50 reason=first-native") && sink.Timing[3].Contains("report=0x51 reason=first-failure"));
	}

	private static void Failure(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock flatClock = new FlatClock();
		TimedIo timedIo = new TimedIo(flatClock)
		{
			Ok = false,
			Error = 31
		};
		using HidTransferCore hidTransferCore = new HidTransferCore(timedIo, 1, 761, 761, "timing:failure", flatClock);
		FakeClock fakeClock = new FakeClock(1000000L);
		HidPort item = Port(new CoreBackend(Candidate(3504, 118), hidTransferCore), flatClock, "timing:failure", 15, fakeClock).Item1;
		object portLock = Private(item, "_sync");
		object coreLock = Private(hidTransferCore, "_sync");
		bool outside = true;
		sink.Observe = () =>
		{
			outside &= !Monitor.IsEntered(portLock) && !Monitor.IsEntered(coreLock);
		};
		TxResult txResult = item.Send(HidReportKind.FeatureSet, LiteralFrame());
		string text = sink.Timing.Single();
		fakeClock.Advance(100L);
		TxResult txResult2 = item.Send(HidReportKind.FeatureSet, LiteralFrame());
		t.Check("native-failure-status-health-no-retry-preserved", ((txResult == TxResult.BusError && txResult2 == TxResult.DeviceDisabled && item.Health == DeviceHealthState.Disabled && timedIo.Calls == 1 && text.Contains("native_failed=1") && text.Contains("win32=31") && text.Contains("reason=first-native+first-failure")) & outside) && sink.Timing.Count == 1);
		sink.Observe = null;
	}

	private static HidFeatureSendTiming Sample(byte report, long start, long end, TxResult result, bool noNative = false)
	{
		return new HidFeatureSendTiming(report, (report == 80) ? 290 : 727, 761, 5L, 7L, end - start, start, end, result, noNative, !noNative, Exception: false, noNative ? HidFeatureBackendTiming.NotCalled : new HidFeatureBackendTiming(10L, 10L, 93L, 125L, true, 0), 0L, 0L, 0L);
	}

	private static void NoNativeFailure(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock flatClock = new FlatClock();
		TimedIo timedIo = new TimedIo(flatClock);
		using HidTransferCore hidTransferCore = new HidTransferCore(timedIo, 1, 761, 761, "timing:closed", flatClock);
		hidTransferCore.Dispose();
		TxResult txResult = Port(new CoreBackend(Candidate(3504, 118), hidTransferCore), flatClock, "timing:closed").Item1.Send(HidReportKind.FeatureSet, LiteralFrame());
		string text = sink.Timing.Single();
		t.Check("closed-core-is-backend-failure-not-gate-refusal", txResult == TxResult.BusError && timedIo.Calls == 0 && text.Contains("refused=0 no_native=1") && text.Contains("backend_no_native_failed=1") && text.Contains("native_failed=0") && text.Contains("native_setfeature_us[n=0,sum=unknown,max=unknown]"), text);
	}

	private static void GateException(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock clock = new FlatClock();
		PlainBackend plainBackend = new PlainBackend(Candidate(3504, 118));
		(HidPort, HoldGate, TestPolicy) tuple = Port(plainBackend, clock, "timing:gate-exception");
		var (hidPort, _, _) = tuple;
		tuple.Item3.Throw = true;
		bool flag = false;
		try
		{
			hidPort.Send(HidReportKind.FeatureSet, LiteralFrame());
		}
		catch (InvalidOperationException ex)
		{
			flag = ex.Message == "timing-policy-exception";
		}
		string text = sink.Timing.Single();
		t.Check("gate-exception-escapes-duration-unknown", flag && plainBackend.Calls == 0 && text.Contains("exceptions=1") && text.Contains("last=exception") && text.Contains("backend_no_native_failed=0") && text.Contains("gate_preparation_us[n=0,sum=unknown,max=unknown]"), text);
	}

	private static void FrameCorrelation(RgbTest t, TimingSink sink)
	{
		sink.Clear();
		FlatClock flatClock = new FlatClock();
		using HidTransferCore core = new HidTransferCore(new TimedIo(flatClock), 1, 761, 761, "timing:correlation", flatClock);
		HidPort item = Port(new CoreBackend(Candidate(3504, 118), core), flatClock, "timing:correlation").Item1;
		RgbOutput output = new RgbOutput
		{
			Revision = 7L,
			Kind = RgbOutputKind.Frame
		}.Published(41L, 43L, 0L, 0L);
		t.Check("frame-correlation/burst-output-contract", item.BeginBurst(output));
		TxResult txResult = item.Send(HidReportKind.FeatureSet, LiteralFrame());
		item.EndBurst();
		string text = sink.Timing.Single();
		t.Check("frame-correlation/native-row-same-frame-and-publish-sequences", txResult == TxResult.Ok && text.Contains("last_frame_seq=41 last_publish_seq=43 last_feature_operation_seq=1") && text.Contains("last_operation_start_us=0 last_operation_end_us=0 clock_epoch=custom"), text);
		flatClock.Value = 60000001L;
		item.BeginBurst(8L);
		txResult = item.Send(HidReportKind.FeatureSet, LiteralFrame());
		item.EndBurst();
		text = sink.Timing.Last();
		t.Check("frame-correlation/legacy-burst-never-reuses-old-frame-sequence", txResult == TxResult.Ok && text.Contains("last_frame_seq=0 last_publish_seq=0 last_feature_operation_seq=2"), text);
		long nowUs = SystemRgbClock.Instance.NowUs;
		long nowUs2 = SystemHidTimingClock.Instance.NowUs;
		long nowUs3 = SystemRgbClock.Instance.NowUs;
		t.Check("frame-correlation/production-clock-common-stopwatch-epoch", nowUs2 >= nowUs && nowUs2 <= nowUs3);
	}

	private static object Private(object value, string name)
	{
		return value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);
	}

	private static HidCandidate Candidate(ushort vid = 3504, ushort pid = 118)
	{
		return new HidCandidate("selftest-only", vid, pid, 0, 1, 0, 1, 761, 761, "", "");
	}

	private static byte[] LiteralFrame()
	{
		byte[] array = new byte[727];
		new byte[10] { 81, 9, 4, 0, 0, 0, 240, 18, 52, 86 }.CopyTo(array, 0);
		return array;
	}

	private static (HidPort, HoldGate, TestPolicy) Port(IHidBackend backend, IHidTimingClock clock, string id, int fps = 15, FakeClock? rateClock = null)
	{
		HoldGate holdGate = new HoldGate();
		holdGate.SetPolicy(RgbPolicy.Animate);
		TestPolicy testPolicy = new TestPolicy();
		HidPort hidPort = new HidPort(backend, testPolicy, holdGate, rateClock ?? new FakeClock(1000000L), id, null, clock);
		hidPort.GetFeature(new byte[1] { 1 }, out var _);
		hidPort.Promote(testPolicy, new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, fps, HwSpeed: false, HwBrightness: false, PreferHwForFree: false));
		return (hidPort, holdGate, testPolicy);
	}
}
