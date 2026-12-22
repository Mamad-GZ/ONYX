using System;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbDiscoveryEvidence
{
	internal sealed class Pass
	{
		private readonly string _bus;

		private readonly long _id;

		private readonly long _start;

		private readonly IRgbClock _clock;

		private int _errors;

		private string _phase = "entry";

		internal Pass(string bus, long id, IRgbClock clock, bool allowed, bool killed, bool consent)
		{
			_bus = bus;
			_id = id;
			_clock = clock;
			_start = Now();
			Keep("begin", " allowed=" + (int)(allowed ? 1 : 0) + " killed=" + (int)(killed ? 1 : 0) + " consent=" + (int)(consent ? 1 : 0), failure: false);
		}

		internal void Phase(string phase)
		{
			_phase = phase;
		}

		internal void Failed(Exception error)
		{
			_errors++;
			Keep("error", " error=" + error.GetType().Name + " hr=" + error.HResult.ToString("X8"), failure: true);
		}

		internal void End(string? state, int owned, bool allowed, bool complete = false)
		{
			Keep("end", " state=" + (state ?? "not_recorded") + " tracked_devices=" + owned + " allowed=" + (int)(allowed ? 1 : 0) + " enumeration_complete=" + (int)(complete ? 1 : 0) + " errors=" + _errors + " physical_output=not_verified", failure: false);
		}

		private void Keep(string edge, string detail, bool failure)
		{
			try
			{
				long num = Now();
				string text = "discovery bus=" + _bus + " pass=" + _id + " edge=" + edge + " phase=" + _phase + " elapsed_ms=" + ((_start == long.MinValue || num == long.MinValue) ? "unknown" : Math.Max(0L, num - _start).ToString()) + detail;
				RgbLog.Evidence("support/discovery:" + _bus + ":" + edge, "discovery:" + _bus + ":" + edge, text, failure);
			}
			catch
			{
			}
		}

		private long Now()
		{
			try
			{
				return _clock.NowMs;
			}
			catch
			{
				return long.MinValue;
			}
		}
	}

	private long _sequence;

	internal Pass Begin(string bus, IRgbClock clock, bool allowed, bool killed, bool consent)
	{
		return new Pass(bus, Interlocked.Increment(ref _sequence), clock, allowed, killed, consent);
	}
}
