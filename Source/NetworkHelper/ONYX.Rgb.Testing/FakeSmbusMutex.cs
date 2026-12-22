using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Testing;

public sealed class FakeSmbusMutex : ISmbusMutex, IDisposable
{
	private readonly RgbTrace _trace;

	public Queue<SmbusMutexWait> Script { get; } = new Queue<SmbusMutexWait>();

	public int AcquireCalls { get; private set; }

	public int ReleaseCalls { get; private set; }

	public bool Held { get; private set; }

	public int LastTimeoutMs { get; private set; }

	public FakeSmbusMutex(RgbTrace trace)
	{
		_trace = trace;
	}

	public SmbusMutexWait Acquire(int timeoutMs)
	{
		AcquireCalls++;
		LastTimeoutMs = timeoutMs;
		SmbusMutexWait smbusMutexWait = ((Script.Count > 0) ? Script.Dequeue() : SmbusMutexWait.Acquired);
		switch (smbusMutexWait)
		{
		case SmbusMutexWait.Acquired:
		case SmbusMutexWait.Abandoned:
			if (Held)
			{
				_trace.Add("mutex!reentry");
			}
			Held = true;
			_trace.Add("mutex+");
			break;
		case SmbusMutexWait.Timeout:
			_trace.Add("mutex?timeout");
			break;
		default:
			_trace.Add("mutex?unavailable");
			break;
		}
		return smbusMutexWait;
	}

	public void ResetCounters()
	{
		AcquireCalls = 0;
		ReleaseCalls = 0;
	}

	public void Release()
	{
		ReleaseCalls++;
		if (!Held)
		{
			_trace.Add("mutex!unbalanced");
		}
		Held = false;
		_trace.Add("mutex-");
	}

	public void Dispose()
	{
	}
}
