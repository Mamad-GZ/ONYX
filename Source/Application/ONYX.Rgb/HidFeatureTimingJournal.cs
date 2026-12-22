using System;
using System.Globalization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTX() + _count + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTx() + ((_count == 0L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : _sum.ToString(CultureInfo.InvariantCulture)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTY() + ((_count == 0L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : _max.ToString(CultureInfo.InvariantCulture)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY();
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
			flag = (uint)(report[0] - 80) <= 1u;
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
			if (sample.Backend.NativeCalled.GetValueOrDefault())
			{
				bucket.NativeCalled++;
			}
			if (sample.GateRefused)
			{
				bucket.Refused++;
			}
			if (sample.BackendAttempted && (sample.Result != 0 || sample.Exception) && sample.Backend.NativeCalled == false)
			{
				bucket.BackendNoNativeFailed++;
			}
			if (sample.Result != 0 && sample.Backend.NativeCalled.GetValueOrDefault())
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
			bool flag = !bucket.NativeLogged && sample.Backend.NativeCalled.GetValueOrDefault() && sample.Backend.NativeUs >= 0;
			bool flag2 = !bucket.FailureLogged && (sample.Result != 0 || sample.Exception);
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
			string text = ((!flag) ? (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ej()) : (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ek()));
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.el() + _device + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eM() + sample.ReportId.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eN() + Math.Max(0L, sample.EndedUs - bucket.WindowStartUs) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en() + bucket.Attempts + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO() + bucket.Ok + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eo() + bucket.Refused + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eP() + bucket.NoNative + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ep() + bucket.NativeCalled + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQ() + bucket.NativeUnknown + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eq() + bucket.NativeFailed + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eR() + bucket.Exceptions + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.er() + bucket.BackendNoNativeFailed + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eS() + sample.LogicalLength + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.es() + sample.HidLength + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eT() + (sample.Exception ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.et() : sample.Result.ToString()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eU() + (sample.Backend.Win32Error?.ToString(CultureInfo.InvariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eu() + sample.Backend.IoMode + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eV() + sample.Backend.Completion + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ev() + ((sample.Backend.IoMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eW()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ew()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ex() + sample.FrameSequence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eY() + sample.PublishSequence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ey() + sample.OperationSequence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eZ() + sample.StartedUs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ez() + sample.EndedUs + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FA() + (sample.SystemStopwatchEpoch ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fa()) + bucket.PortLock.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fb()) + bucket.Gate.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FC()) + bucket.BackendLock.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fc()) + bucket.BackendPreparation.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FD()) + bucket.Native.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fd()) + bucket.BackendTotal.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FE()) + bucket.Total.Fields(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fe()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FF();
			bucket.ResetWindow(sample.EndedUs);
		}
		RgbLog.Info(text2);
	}
}
