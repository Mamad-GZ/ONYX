using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			_trace?.Add(on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUz());
		}
	}
}
