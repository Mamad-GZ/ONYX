using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class RgbTrace
{
	private readonly object _sync = new object();

	private readonly List<string> _events = new List<string>();

	public IReadOnlyList<string> Events
	{
		get
		{
			lock (_sync)
			{
				return _events.ToArray();
			}
		}
	}

	public void Add(string evt)
	{
		lock (_sync)
		{
			_events.Add(evt);
		}
	}

	public void Clear()
	{
		lock (_sync)
		{
			_events.Clear();
		}
	}

	public IReadOnlyList<string> Only(string prefix)
	{
		lock (_sync)
		{
			return _events.Where((string e) => e.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
		}
	}

	public bool LogInsideHold()
	{
		lock (_sync)
		{
			bool flag = false;
			foreach (string @event in _events)
			{
				if (@event == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qF())
				{
					flag = true;
				}
				else if (@event == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qf())
				{
					flag = false;
				}
				else if (flag && @event.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qG(), StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}
	}

	public override string ToString()
	{
		lock (_sync)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), _events);
		}
	}
}
