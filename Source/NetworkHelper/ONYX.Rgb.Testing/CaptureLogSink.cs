using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb.Testing;

public sealed class CaptureLogSink : IRgbLogSink
{
	private readonly object _sync = new object();

	private readonly List<string> _lines = new List<string>();

	public RgbTrace? Trace { get; set; }

	public IReadOnlyList<string> Lines
	{
		get
		{
			lock (_sync)
			{
				return _lines.ToArray();
			}
		}
	}

	public void Line(string text)
	{
		lock (_sync)
		{
			_lines.Add(text);
		}
		Trace?.Add("log: " + text);
	}

	public void Clear()
	{
		lock (_sync)
		{
			_lines.Clear();
		}
	}

	public int Count(string contains)
	{
		lock (_sync)
		{
			return Enumerable.Count(_lines, (string l) => l.Contains(contains, StringComparison.Ordinal));
		}
	}
}
