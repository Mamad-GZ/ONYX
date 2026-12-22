using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb.Testing;

public sealed class SimHidEnumerator : IHidEnumerator
{
	private readonly List<(HidCandidate Candidate, SimHidBackend Backend)> _devices = new List<(HidCandidate, SimHidBackend)>();

	public int OpenCount { get; private set; }

	public SimHidBackend Add(RgbTrace trace, HidCandidate c)
	{
		SimHidBackend simHidBackend = new SimHidBackend(trace, c);
		_devices.Add((c, simHidBackend));
		return simHidBackend;
	}

	public IReadOnlyList<HidCandidate> Enumerate()
	{
		return _devices.Select(((HidCandidate Candidate, SimHidBackend Backend) d) => d.Candidate).ToArray();
	}

	public IHidBackend Open(in HidCandidate c)
	{
		OpenCount++;
		foreach (var device in _devices)
		{
			if (string.Equals(device.Candidate.Path, c.Path, StringComparison.OrdinalIgnoreCase))
			{
				return device.Backend;
			}
		}
		throw new InvalidOperationException("sim: no such HID path");
	}

	IHidBackend IHidEnumerator.Open(in HidCandidate c)
	{
		return Open(in c);
	}
}
