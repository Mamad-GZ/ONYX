using System.Collections.Generic;

namespace ONYX.Rgb.Testing;

public sealed class FakeTimerScope : ISmbusTimerScope
{
	private readonly RgbTrace? _trace;

	private readonly List<bool> _calls = new List<bool>();

	private bool _on;

	public IReadOnlyList<bool> Calls => _calls;

	public FakeTimerScope(RgbTrace? trace = null)
	{
		_trace = trace;
	}

	public void Want(bool on)
	{
		_calls.Add(on);
		if (on != _on)
		{
			_on = on;
			_trace?.Add(on ? "timer+" : "timer-");
		}
	}
}
