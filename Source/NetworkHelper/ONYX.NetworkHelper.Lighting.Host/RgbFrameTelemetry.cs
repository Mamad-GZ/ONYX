using System;
using System.Linq;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbFrameTelemetry
{
	private readonly record struct Sample(long Revision, long Frame, long Publish, long PublishedUs, long TakenUs, long QueueUs, long RenderUs, long ApplyUs, RgbFrameOutcome Outcome);

	internal const int Capacity = 128;

	private readonly object _gate = new object();

	private readonly Sample[] _samples = new Sample[128];

	private readonly long[] _outcomes = new long[7];

	private int _count;

	private int _at;

	private long _taken;

	private long _returned;

	private Sample _pending;

	private Sample? _firstFailure;

	private bool _traceNeeded;

	internal long Returned
	{
		get
		{
			lock (_gate)
			{
				return _returned;
			}
		}
	}

	public void Dequeued(RgbOutput output, long nowUs)
	{
		lock (_gate)
		{
			_taken++;
			_pending = new Sample(output.Revision, output.FrameSequence, output.PublishSequence, output.PublishedAtUs, nowUs, (output.PublishedAtUs < 0) ? (-1) : Math.Max(0L, nowUs - output.PublishedAtUs), output.RenderUs, 0L, RgbFrameOutcome.Unknown);
		}
	}

	public void Completed(RgbFrameOutcome outcome, long applyUs, bool applyReturned)
	{
		lock (_gate)
		{
			if ((uint)outcome >= _outcomes.Length)
			{
				outcome = RgbFrameOutcome.Unknown;
			}
			_outcomes[(int)outcome]++;
			if (applyReturned)
			{
				_returned++;
			}
			Sample sample = _pending with
			{
				ApplyUs = Math.Max(0L, applyUs),
				Outcome = outcome
			};
			if (_count == 0)
			{
				_traceNeeded = true;
			}
			_samples[_at] = sample;
			_at = (_at + 1) % 128;
			if (_count < 128)
			{
				_count++;
			}
			Sample? firstFailure = _firstFailure;
			bool flag = !firstFailure.HasValue;
			if (flag)
			{
				bool flag2 = ((outcome == RgbFrameOutcome.Partial || outcome == RgbFrameOutcome.Failed) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				_firstFailure = sample;
				_traceNeeded = true;
			}
		}
	}

	internal long Count(RgbFrameOutcome outcome)
	{
		lock (_gate)
		{
			return _outcomes[(int)outcome];
		}
	}

	public bool TakeTrace(string deviceId, out string trace)
	{
		lock (_gate)
		{
			if (!_traceNeeded)
			{
				trace = "";
				return false;
			}
			_traceNeeded = false;
			trace = Trace(deviceId);
			return true;
		}
	}

	public string Summary()
	{
		lock (_gate)
		{
			Sample sample = ((_count == 0) ? default(Sample) : _samples[(_at + 128 - 1) % 128]);
			long[] array = (from s in _samples.Take(_count)
				where s.QueueUs >= 0
				select s.QueueUs).Order().ToArray();
			long[] values = (from s in _samples.Take(_count)
				select s.ApplyUs).Order().ToArray();
			return " taken=" + _taken + " apply_returned=" + _returned + " accepted_changed=" + _outcomes[1] + " accepted_unchanged=" + _outcomes[2] + " partial=" + _outcomes[3] + " tx_deferred=" + _outcomes[4] + " tx_held=" + _outcomes[5] + " tx_failed=" + _outcomes[6] + " tx_unknown=" + _outcomes[0] + " frame_seq=" + sample.Frame + " publish_seq=" + sample.Publish + " scene_revision=" + sample.Revision + " render_us=" + sample.RenderUs + " publish_age_us=" + sample.QueueUs + " queue_p50_us=" + P(array, 50) + " queue_p99_us=" + P(array, 99) + " queue_n=" + array.Length + " apply_p50_us=" + P(values, 50) + " apply_p99_us=" + P(values, 99) + " sample_n=" + _count + " tx_outcome=" + sample.Outcome.ToString() + " physical_fps=unknown";
		}
		static long P(long[] array2, int pct)
		{
			if (array2.Length != 0)
			{
				return array2[(array2.Length - 1) * pct / 100];
			}
			return 0L;
		}
	}

	public string Trace(string deviceId)
	{
		lock (_gate)
		{
			StringBuilder sb = new StringBuilder("frame_trace " + deviceId + " clock=monotonic_us");
			Sample? firstFailure = _firstFailure;
			if (firstFailure.HasValue)
			{
				Sample valueOrDefault = firstFailure.GetValueOrDefault();
				Append(valueOrDefault, "first_failure");
			}
			for (int num = Math.Min(4, _count); num > 0; num--)
			{
				Append(_samples[(_at + 128 - num) % 128], "recent");
			}
			return sb.ToString();
			void Append(Sample s, string label)
			{
				sb.Append(" | ").Append(label).Append(" rev=")
					.Append(s.Revision)
					.Append(" frame=")
					.Append(s.Frame)
					.Append(" publish=")
					.Append(s.Publish)
					.Append(" published_us=")
					.Append(s.PublishedUs)
					.Append(" taken_us=")
					.Append(s.TakenUs)
					.Append(" queue_us=")
					.Append(s.QueueUs)
					.Append(" render_us=")
					.Append(s.RenderUs)
					.Append(" apply_us=")
					.Append(s.ApplyUs)
					.Append(" outcome=")
					.Append(s.Outcome);
			}
		}
	}
}
