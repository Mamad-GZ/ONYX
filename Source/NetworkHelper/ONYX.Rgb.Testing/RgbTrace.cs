using System;
using System.Collections.Generic;
using System.Linq;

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
				if (@event == "mutex+")
				{
					flag = true;
				}
				else if (@event == "mutex-")
				{
					flag = false;
				}
				else if (flag && @event.StartsWith("log:", StringComparison.Ordinal))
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
			return string.Join(" | ", _events);
		}
	}
}
