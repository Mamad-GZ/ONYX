using System.Collections.Generic;

namespace ONYX.App.Services;

internal sealed class DiagnosticStateGate<T>
{
	private readonly object _gate = new object();

	private bool _hasValue;

	private T? _last;

	private long _nextAt;

	internal bool Changed(T value, long nowMs, int intervalMs = 60000)
	{
		lock (_gate)
		{
			if (_hasValue && (EqualityComparer<T>.Default.Equals(_last, value) || nowMs < _nextAt))
			{
				return false;
			}
			_hasValue = true;
			_last = value;
			_nextAt = nowMs + intervalMs;
			return true;
		}
	}
}
