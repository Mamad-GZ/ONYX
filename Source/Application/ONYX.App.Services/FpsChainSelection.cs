using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

	public string Reason { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvQ();


	internal bool HasRecentChain(string key)
	{
		if (_chains.TryGetValue(key, out var value) && value.Rows.Count > 0)
		{
			return _clock - value.Last <= 2000.0;
		}
		return false;
	}

	internal double? LastEventTime(string key)
	{
		if (!_chains.TryGetValue(key, out var value))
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
		Reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvQ();
		_overflowUntil = double.NegativeInfinity;
	}

	public void Observe(string key, double clockMs, bool? displayed)
	{
		if (!double.IsFinite(clockMs) || clockMs < 0.0)
		{
			return;
		}
		_clock = Math.Max(_clock, clockMs);
		if (!_chains.TryGetValue(key, out var value))
		{
			if (_chains.Count >= 64)
			{
				string[] array = _chains.Where(delegate(KeyValuePair<string, Chain> p)
				{
					double clock = _clock;
					KeyValuePair<string, Chain> keyValuePair2 = p;
					return clock - keyValuePair2.Value.Last > 2000.0;
				}).Select(delegate(KeyValuePair<string, Chain> p)
				{
					KeyValuePair<string, Chain> keyValuePair = p;
					return keyValuePair.Key;
				}).ToArray();
				foreach (string key2 in array)
				{
					_chains.Remove(key2);
				}
				if (_chains.Count >= 64)
				{
					_overflowUntil = _clock + 2000.0;
					Ambiguous = true;
					Reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPC();
					return;
				}
			}
			Chain chain2 = (_chains[key] = new Chain());
			value = chain2;
			if (_chains.Count > 1)
			{
				Ambiguous = true;
				Reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvq();
			}
		}
		if (!(clockMs < value.Last))
		{
			value.Last = clockMs;
			value.Rows.Enqueue((clockMs, displayed));
			if (displayed.GetValueOrDefault())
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
			if (tuple.Item2.GetValueOrDefault())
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
			Reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPC();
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
			Reason = (Ambiguous ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvR());
			_candidate = null;
			return current;
		}
		if (text == current || current == null)
		{
			Ambiguous = false;
			Reason = ((array2.Length == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvS());
			_candidate = null;
			return text;
		}
		Ambiguous = true;
		Reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvT();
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
		Reason = ((array2.Length == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvs() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvt());
		_candidate = null;
		return text;
	}
}
