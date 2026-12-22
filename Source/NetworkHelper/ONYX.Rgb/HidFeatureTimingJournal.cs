using System;
using System.Globalization;

namespace ONYX.Rgb;

internal sealed class HidFeatureTimingJournal
{
	private sealed class Metric
	{
		private long _count;

		private long _sum;

		private long _max;

		public void Add(long value)
		{
			if (value >= 0)
			{
				_count++;
				_sum = ((value > long.MaxValue - _sum) ? long.MaxValue : (_sum + value));
				_max = Math.Max(_max, value);
			}
		}

		public string Fields(string name)
		{
			return " " + name + "[n=" + _count + ",sum=" + ((_count == 0L) ? "unknown" : _sum.ToString(CultureInfo.InvariantCulture)) + ",max=" + ((_count == 0L) ? "unknown" : _max.ToString(CultureInfo.InvariantCulture)) + "]";
		}

		public void Reset()
		{
			_count = (_sum = (_max = 0L));
		}
	}

	private sealed class Bucket
	{
		public bool Started;

		public bool NativeLogged;

		public bool FailureLogged;

		public long WindowStartUs;

		public long LastLogUs;

		public long Attempts;

		public long Ok;

		public long Refused;

		public long NoNative;

		public long NativeCalled;

		public long NativeUnknown;

		public long NativeFailed;

		public long Exceptions;

		public long BackendNoNativeFailed;

		public readonly Metric PortLock = new Metric();

		public readonly Metric Gate = new Metric();

		public readonly Metric BackendLock = new Metric();

		public readonly Metric BackendPreparation = new Metric();

		public readonly Metric Native = new Metric();

		public readonly Metric BackendTotal = new Metric();

		public readonly Metric Total = new Metric();

		public void ResetWindow(long endedUs)
		{
			WindowStartUs = (LastLogUs = endedUs);
			Attempts = (Ok = (Refused = (NoNative = (NativeCalled = (NativeUnknown = (NativeFailed = (Exceptions = 0L)))))));
			BackendNoNativeFailed = 0L;
			PortLock.Reset();
			Gate.Reset();
			BackendLock.Reset();
			BackendPreparation.Reset();
			Native.Reset();
			BackendTotal.Reset();
			Total.Reset();
		}
	}

	private const long WindowUs = 60000000L;

	private readonly object _sync = new object();

	private readonly string _device;

	private readonly Bucket _config = new Bucket();

	private readonly Bucket _frame = new Bucket();

	public HidFeatureTimingJournal(string device)
	{
		_device = device;
	}

	public static bool Eligible(HidCandidate candidate, HidReportKind kind, ReadOnlySpan<byte> report)
	{
		bool flag = candidate.Vid == 3504 && candidate.Pid == 118 && kind == HidReportKind.FeatureSet && report.Length > 0;
		if (flag)
		{
			byte b = report[0];
			bool flag2 = (uint)(b - 80) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	public void Record(in HidFeatureSendTiming sample)
	{
		string text2;
		lock (_sync)
		{
			Bucket bucket = ((sample.ReportId == 80) ? _config : _frame);
			if (!bucket.Started)
			{
				bucket.Started = true;
				bucket.WindowStartUs = sample.StartedUs;
				bucket.LastLogUs = sample.StartedUs;
			}
			bucket.Attempts++;
			if (sample.Result == TxResult.Ok && !sample.Exception)
			{
				bucket.Ok++;
			}
			if (sample.Exception)
			{
				bucket.Exceptions++;
			}
			if (sample.Backend.NativeCalled == false)
			{
				bucket.NoNative++;
			}
			if (!sample.Backend.NativeCalled.HasValue)
			{
				bucket.NativeUnknown++;
			}
			if (sample.Backend.NativeCalled == true)
			{
				bucket.NativeCalled++;
			}
			if (sample.GateRefused)
			{
				bucket.Refused++;
			}
			if (sample.BackendAttempted && (sample.Result != TxResult.Ok || sample.Exception) && sample.Backend.NativeCalled == false)
			{
				bucket.BackendNoNativeFailed++;
			}
			if (sample.Result != TxResult.Ok && sample.Backend.NativeCalled == true)
			{
				bucket.NativeFailed++;
			}
			bucket.PortLock.Add(sample.PortLockWaitUs);
			bucket.Gate.Add(sample.GatePreparationUs);
			bucket.BackendLock.Add(sample.Backend.LockWaitUs);
			bucket.BackendPreparation.Add(sample.Backend.PreparationUs);
			bucket.Native.Add(sample.Backend.NativeUs);
			bucket.BackendTotal.Add(sample.Backend.TotalUs);
			bucket.Total.Add(sample.TotalUs);
			bool flag = !bucket.NativeLogged && sample.Backend.NativeCalled == true && sample.Backend.NativeUs >= 0;
			bool flag2 = !bucket.FailureLogged && (sample.Result != TxResult.Ok || sample.Exception);
			bool flag3 = sample.EndedUs - bucket.LastLogUs >= 60000000;
			if (!flag && !flag2 && !flag3)
			{
				return;
			}
			if (flag)
			{
				bucket.NativeLogged = true;
			}
			if (flag2)
			{
				bucket.FailureLogged = true;
			}
			string text;
			if (flag)
			{
				text = (flag2 ? "first-native+first-failure" : "first-native");
			}
			else
			{
				text = (flag2 ? "first-failure" : "periodic");
			}
			text2 = "hid msi feature timing revision=1 device=" + _device + " report=0x" + sample.ReportId.ToString("X2", CultureInfo.InvariantCulture) + " reason=" + text + " window_us=" + Math.Max(0L, sample.EndedUs - bucket.WindowStartUs) + " attempts=" + bucket.Attempts + " ok=" + bucket.Ok + " refused=" + bucket.Refused + " no_native=" + bucket.NoNative + " native_called=" + bucket.NativeCalled + " native_unknown=" + bucket.NativeUnknown + " native_failed=" + bucket.NativeFailed + " exceptions=" + bucket.Exceptions + " backend_no_native_failed=" + bucket.BackendNoNativeFailed + " logical_len=" + sample.LogicalLength + " hid_len=" + sample.HidLength + " last=" + (sample.Exception ? "exception" : sample.Result.ToString()) + " win32=" + (sample.Backend.Win32Error?.ToString(CultureInfo.InvariantCulture) ?? "unknown") + " feature_io=" + sample.Backend.IoMode + " feature_completion=" + sample.Backend.Completion + " native_duration_scope=" + ((sample.Backend.IoMode == "overlapped_ioctl") ? "begin_to_completion" : "legacy_or_unknown") + " correlation_schema=1 last_frame_seq=" + sample.FrameSequence + " last_publish_seq=" + sample.PublishSequence + " last_feature_operation_seq=" + sample.OperationSequence + " last_operation_start_us=" + sample.StartedUs + " last_operation_end_us=" + sample.EndedUs + " clock_epoch=" + (sample.SystemStopwatchEpoch ? "system_stopwatch" : "custom") + bucket.PortLock.Fields("port_lock_wait_us") + bucket.Gate.Fields("gate_preparation_us") + bucket.BackendLock.Fields("backend_lock_wait_us") + bucket.BackendPreparation.Fields("backend_preparation_us") + bucket.Native.Fields("native_setfeature_us") + bucket.BackendTotal.Fields("backend_total_us") + bucket.Total.Fields("total_us") + " physical_fps=unknown";
			bucket.ResetWindow(sample.EndedUs);
		}
		RgbLog.Info(text2);
	}
}
