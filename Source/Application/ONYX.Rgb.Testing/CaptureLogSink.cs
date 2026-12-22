using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		Trace?.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRK() + text);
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
			return _lines.Count((string l) => l.Contains(contains, StringComparison.Ordinal));
		}
	}
}
