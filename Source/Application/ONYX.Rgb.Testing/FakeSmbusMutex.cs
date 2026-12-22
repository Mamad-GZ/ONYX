using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
				_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUx());
			}
			Held = true;
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qF());
			break;
		case SmbusMutexWait.Timeout:
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUY());
			break;
		default:
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUy());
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
			_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUZ());
		}
		Held = false;
		_trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qf());
	}

	public void Dispose()
	{
	}
}
