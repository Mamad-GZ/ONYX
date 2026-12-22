using System;
using System.Globalization;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbRuntimeEvidence
{
	internal readonly record struct Sample(long Sequence, long AtMs, long Revision, long Frame, long Publish, RgbOutputKind Kind, bool Streaming, RgbRuntimeStage Stage, RgbRuntimeGate Gate, RgbFrameOutcome Outcome, bool ApplyReturned, long ApplyUs, DeviceHealthState Health, int ReinitMask, string? ExceptionType, int ExceptionHResult);

	internal sealed record Snapshot(Sample? First, Sample? Failure, Sample? LatestFailure, Sample? Latest, Sample? LatestStatic, Sample? LatestOff, long Events, long Returned, long Skipped, long Exceptions, long ReinitRequested, long ReinitReturned, int RequestedMask, int ExecutedMask, RgbRuntimeGate HostGate, long GateAt, long[] Outcomes);

	internal const long SnapshotIntervalMs = 5000L;

	internal const long UrgentIntervalMs = 500L;

	private readonly object _gate = new object();

	private readonly long[] _outcomes = new long[7];

	private long _events;

	private long _returned;

	private long _skipped;

	private long _exceptions;

	private long _reinitRequested;

	private long _reinitReturned;

	private int _requestedMask;

	private int _executedMask;

	private RgbRuntimeGate _hostGate;

	private long _gateAt;

	private Sample? _first;

	private Sample? _failure;

	private Sample? _latestFailure;

	private Sample? _latest;

	private Sample? _latestStatic;

	private Sample? _latestOff;

	private bool _dirty;

	private bool _urgent;

	private bool _wakeQueued;

	private bool _firstWritten;

	private bool _failureWritten;

	private long _lastSnapshot = long.MinValue;

	private long _lastFailureWritten;

	internal void HostGate(RgbRuntimeGate gate, long nowMs)
	{
		lock (_gate)
		{
			if (_hostGate != gate)
			{
				_hostGate = gate;
				_gateAt = nowMs;
				_dirty = (_urgent = true);
			}
		}
	}

	internal void ReinitRequested(RgbReinitReason reason)
	{
		lock (_gate)
		{
			_reinitRequested++;
			_requestedMask |= 1 << (int)reason;
			_dirty = (_urgent = true);
		}
	}

	internal void ReinitReturned(RgbReinitReason reason)
	{
		lock (_gate)
		{
			_reinitReturned++;
			_executedMask |= 1 << (int)reason;
			_dirty = (_urgent = true);
		}
	}

	internal bool Complete(RgbOutput output, long nowMs, RgbRuntimeStage stage, RgbRuntimeGate gate, RgbFrameOutcome outcome, bool applyReturned, long applyUs, DeviceHealthState health, int reinitMask = 0, string? exceptionType = null, int exceptionHResult = 0)
	{
		bool flag;
		lock (_gate)
		{
			if ((uint)outcome >= _outcomes.Length)
			{
				outcome = RgbFrameOutcome.Unknown;
			}
			_outcomes[(int)outcome]++;
			if (applyReturned && stage != RgbRuntimeStage.PortEndException)
			{
				_returned++;
			}
			if (stage == RgbRuntimeStage.Skipped)
			{
				_skipped++;
			}
			flag = (uint)(stage - 3) <= 4u;
			if (flag)
			{
				_exceptions++;
			}
			Sample sample = new Sample(++_events, nowMs, output.Revision, output.FrameSequence, output.PublishSequence, output.Kind, output.Streaming, stage, gate, outcome, applyReturned, Math.Max(0L, applyUs), health, reinitMask, exceptionType, exceptionHResult);
			Sample? first = _first;
			int num;
			if (first.HasValue)
			{
				first = _latest;
				if (first.HasValue)
				{
					num = (((!_latest.Value.Streaming || !output.Streaming || output.Kind == RgbOutputKind.Off) && (_latest.Value.Revision != output.Revision || _latest.Value.Kind != output.Kind || _latest.Value.Streaming != output.Streaming || (!output.Streaming && (_latest.Value.Outcome != outcome || _latest.Value.Stage != stage || _latest.Value.Gate != gate)))) ? 1 : 0);
					goto IL_01dc;
				}
			}
			num = 1;
			goto IL_01dc;
			IL_01dc:
			bool flag2 = (byte)num != 0;
			Sample valueOrDefault = _first.GetValueOrDefault();
			if (!_first.HasValue)
			{
				valueOrDefault = sample;
				_first = valueOrDefault;
			}
			flag = ((outcome == RgbFrameOutcome.Partial || outcome == RgbFrameOutcome.Failed) ? true : false);
			if (flag)
			{
				first = _failure;
				if (!first.HasValue)
				{
					_failure = sample;
					flag2 = true;
				}
				_latestFailure = sample;
			}
			_latest = sample;
			if (output.Kind == RgbOutputKind.Off)
			{
				_latestOff = sample;
			}
			else if (!output.Streaming)
			{
				_latestStatic = sample;
			}
			_dirty = true;
			_urgent |= flag2;
			if (!flag2 || _wakeQueued)
			{
				flag = false;
			}
			else
			{
				_wakeQueued = true;
				flag = true;
			}
		}
		return flag;
	}

	internal long Capture(long nowMs, out Snapshot? snapshot, bool force = false)
	{
		lock (_gate)
		{
			snapshot = null;
			if (!_dirty)
			{
				return long.MaxValue;
			}
			long num = ((_lastSnapshot == long.MinValue) ? nowMs : (_lastSnapshot + (_urgent ? 500 : 5000)));
			if (!force && nowMs < num)
			{
				return num;
			}
			Sample? first = (_firstWritten ? ((Sample?)null) : _first);
			Sample? failure = (_failureWritten ? ((Sample?)null) : _failure);
			Sample? latestFailure = _latestFailure;
			Sample? latestFailure2;
			if (latestFailure.HasValue)
			{
				Sample valueOrDefault = latestFailure.GetValueOrDefault();
				if (valueOrDefault.Sequence != _lastFailureWritten)
				{
					latestFailure2 = valueOrDefault;
					goto IL_00dc;
				}
			}
			latestFailure2 = null;
			goto IL_00dc;
			IL_00dc:
			snapshot = new Snapshot(first, failure, latestFailure2, _latest, _latestStatic, _latestOff, _events, _returned, _skipped, _exceptions, _reinitRequested, _reinitReturned, _requestedMask, _executedMask, _hostGate, _gateAt, (long[])_outcomes.Clone());
			_lastSnapshot = nowMs;
			_dirty = (_urgent = (_wakeQueued = false));
			return long.MaxValue;
		}
	}

	internal void Published(Snapshot snapshot)
	{
		lock (_gate)
		{
			_firstWritten |= snapshot.First.HasValue;
			_failureWritten |= snapshot.Failure.HasValue;
			Sample? latestFailure = snapshot.LatestFailure;
			if (latestFailure.HasValue)
			{
				_lastFailureWritten = latestFailure.GetValueOrDefault().Sequence;
			}
		}
	}

	internal void PublishFailed()
	{
		lock (_gate)
		{
			_dirty = true;
		}
	}

	internal static string SampleLine(string id, string label, Sample sample)
	{
		return "runtime " + label + " device=" + id + " seq=" + sample.Sequence + " at_ms=" + sample.AtMs + " output_revision=" + sample.Revision + " frame_seq=" + sample.Frame + " publish_seq=" + sample.Publish + " kind=" + sample.Kind.ToString() + " streaming=" + (sample.Streaming ? 1 : 0) + " stage=" + sample.Stage.ToString() + " gate=" + sample.Gate.ToString() + " apply_returned=" + (sample.ApplyReturned ? 1 : 0) + " driver_outcome=" + sample.Outcome.ToString() + " apply_us=" + sample.ApplyUs + " health=" + sample.Health.ToString() + " reinit_mask=" + sample.ReinitMask.ToString("X", CultureInfo.InvariantCulture) + " exception=" + (sample.ExceptionType ?? "none") + " exception_hr=" + sample.ExceptionHResult.ToString("X8", CultureInfo.InvariantCulture) + " physical_output=not_verified";
	}

	internal static string SummaryLine(string id, Snapshot snapshot)
	{
		StringBuilder stringBuilder = new StringBuilder("runtime summary device=" + id);
		stringBuilder.Append(" observed=").Append(snapshot.Events).Append(" apply_returned=")
			.Append(snapshot.Returned)
			.Append(" skipped=")
			.Append(snapshot.Skipped)
			.Append(" exceptions=")
			.Append(snapshot.Exceptions)
			.Append(" reinit_requested=")
			.Append(snapshot.ReinitRequested)
			.Append(" reinit_returned=")
			.Append(snapshot.ReinitReturned)
			.Append(" requested_mask=")
			.Append(snapshot.RequestedMask.ToString("X", CultureInfo.InvariantCulture))
			.Append(" executed_mask=")
			.Append(snapshot.ExecutedMask.ToString("X", CultureInfo.InvariantCulture))
			.Append(" host_gate=")
			.Append(snapshot.HostGate)
			.Append(" gate_at_ms=")
			.Append(snapshot.GateAt);
		for (int i = 0; i < snapshot.Outcomes.Length; i++)
		{
			stringBuilder.Append(' ').Append((RgbFrameOutcome)i).Append('=')
				.Append(snapshot.Outcomes[i]);
		}
		stringBuilder.Append(" counts=observations_not_frames transport_detail=driver_evidence_required physical_output=not_verified");
		return stringBuilder.ToString();
	}
}
