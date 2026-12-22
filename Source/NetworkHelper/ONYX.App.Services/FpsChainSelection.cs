using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.App.Services;

internal sealed class FpsChainSelection
{
	private sealed class Chain
	{
		public readonly Queue<(double At, bool? Displayed)> Rows = new Queue<(double, bool?)>();

		public double Last;

		public int Visible;

		public int Unknown;
	}

	private readonly Dictionary<string, Chain> _chains = new Dictionary<string, Chain>(StringComparer.Ordinal);

	private double _clock;

	private double _lastEvaluation = double.NegativeInfinity;

	private string? _candidate;

	private double _candidateSince;

	private double _overflowUntil = double.NegativeInfinity;

	public bool Ambiguous { get; private set; }

	public string Reason { get; private set; } = "initial";

	internal bool HasRecentChain(string key)
	{
		if (_chains.TryGetValue(key, out Chain value) && value.Rows.Count > 0)
		{
			return _clock - value.Last <= 2000.0;
		}
		return false;
	}

	internal double? LastEventTime(string key)
	{
		if (!_chains.TryGetValue(key, out Chain value))
		{
			return null;
		}
		return value.Last;
	}

	public void Reset()
	{
		_chains.Clear();
		_clock = 0.0;
		_lastEvaluation = double.NegativeInfinity;
		_candidate = null;
		_candidateSince = 0.0;
		Ambiguous = false;
		Reason = "initial";
		_overflowUntil = double.NegativeInfinity;
	}

	public void Observe(string key, double clockMs, bool? displayed)
	{
		if (!double.IsFinite(clockMs) || clockMs < 0.0)
		{
			return;
		}
		_clock = Math.Max(_clock, clockMs);
		if (!_chains.TryGetValue(key, out Chain value))
		{
			if (_chains.Count >= 64)
			{
				string[] array = (from p in _chains
					where _clock - p.Value.Last > 2000.0
					select p.Key).ToArray();
				foreach (string key2 in array)
				{
					_chains.Remove(key2);
				}
				if (_chains.Count >= 64)
				{
					_overflowUntil = _clock + 2000.0;
					Ambiguous = true;
					Reason = "chain-limit";
					return;
				}
			}
			value = (_chains[key] = new Chain());
			if (_chains.Count > 1)
			{
				Ambiguous = true;
				Reason = "new-chain-awaiting-evaluation";
			}
		}
		if (!(clockMs < value.Last))
		{
			value.Last = clockMs;
			value.Rows.Enqueue((clockMs, displayed));
			if (displayed == true)
			{
				value.Visible++;
			}
			if (!displayed.HasValue)
			{
				value.Unknown++;
			}
			Trim(value);
		}
	}

	private void Trim(Chain chain)
	{
		while (chain.Rows.Count > 0 && (_clock - chain.Rows.Peek().At > 2000.0 || chain.Rows.Count > 8192))
		{
			(double, bool?) tuple = chain.Rows.Dequeue();
			if (tuple.Item2 == true)
			{
				chain.Visible--;
			}
			bool? item = tuple.Item2;
			if (!item.HasValue)
			{
				chain.Unknown--;
			}
		}
	}

	public string? Choose(string? current)
	{
		if (_clock <= _overflowUntil)
		{
			Ambiguous = true;
			Reason = "chain-limit";
			_candidate = null;
			return current;
		}
		if (_clock - _lastEvaluation < 250.0)
		{
			return current;
		}
		_lastEvaluation = _clock;
		foreach (Chain value in _chains.Values)
		{
			Trim(value);
		}
		KeyValuePair<string, Chain>[] array = _chains.Where((KeyValuePair<string, Chain> p) => p.Value.Rows.Count > 0 && _clock - p.Value.Last <= 2000.0).ToArray();
		KeyValuePair<string, Chain>[] array2 = array.Where((KeyValuePair<string, Chain> p) => p.Value.Visible >= 3).ToArray();
		KeyValuePair<string, Chain>[] array3 = array.Where((KeyValuePair<string, Chain> p) => p.Value.Unknown > 0).ToArray();
		string text = null;
		if (array.Length == 1)
		{
			text = array[0].Key;
		}
		else if (array2.Length == 1 && array3.Length == 0)
		{
			text = array2[0].Key;
		}
		if (text == null)
		{
			Ambiguous = array.Length > 1;
			Reason = (Ambiguous ? "multiple-active-chains" : "no-recent-chain");
			_candidate = null;
			return current;
		}
		if (text == current || current == null)
		{
			Ambiguous = false;
			Reason = ((array2.Length == 1) ? "unique-displayed-chain" : "unique-active-chain");
			_candidate = null;
			return text;
		}
		Ambiguous = true;
		Reason = "confirming-chain-change";
		if (_candidate != text)
		{
			_candidate = text;
			_candidateSince = _clock;
		}
		if (_clock - _candidateSince < 1000.0)
		{
			return current;
		}
		Ambiguous = false;
		Reason = ((array2.Length == 1) ? "unique-displayed-chain" : "previous-chain-silent");
		_candidate = null;
		return text;
	}
}
