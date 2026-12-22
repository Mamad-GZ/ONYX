using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ONYX.App.Services;

namespace ONYX.NetworkHelper;

internal sealed class FpsRelaySourceSelection
{
	private sealed record Schema(int Count, int Pid, int Chain, int Event, double Scale, int DisplayLatency, int DisplayInterval)
	{
		internal static readonly Schema Empty = new Schema(0, -1, -1, -1, 1.0, -1, -1);

		internal static Schema Parse(string header)
		{
			string[] fields = header.Split(',');
			int num = Col("TimeInMs");
			double scale = 1.0;
			if (num < 0)
			{
				num = Col("TimeInSeconds");
				scale = 1000.0;
			}
			if (num < 0)
			{
				num = Col("CPUStartTimeInMs");
				scale = 1.0;
			}
			int num2 = Col("MsUntilDisplayed");
			if (num2 < 0)
			{
				num2 = Col("DisplayLatency");
			}
			int num3 = Col("MsBetweenDisplayChange");
			if (num3 < 0)
			{
				num3 = Col("DisplayedTime");
			}
			return new Schema(fields.Length, Col("ProcessID"), Col("SwapChainAddress"), num, scale, num2, num3);
			int Col(string name)
			{
				return Array.FindIndex(fields, (string f) => f.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
			}
		}

		internal bool TryRead(string[] fields, out string key, out double eventMs, out bool? displayed)
		{
			key = "";
			eventMs = 0.0;
			displayed = null;
			if (fields.Length != Count || Pid < 0 || Chain < 0 || Event < 0 || !uint.TryParse(fields[Pid].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result == 0 || !double.TryParse(fields[Event], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) || !double.IsFinite(result2) || result2 < 0.0)
			{
				return false;
			}
			string text = fields[Chain].Trim();
			bool flag = text.Length == 0 || text.Length > 128;
			if (!flag)
			{
				bool flag2;
				switch (text)
				{
				case "0":
				case "0x0":
				case "NA":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				return false;
			}
			eventMs = result2 * Scale;
			if (!double.IsFinite(eventMs))
			{
				return false;
			}
			key = result.ToString(CultureInfo.InvariantCulture) + "|" + text;
			int num = ((DisplayLatency >= 0) ? DisplayLatency : DisplayInterval);
			if (num >= 0)
			{
				string text2 = fields[num].Trim();
				if (double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && double.IsFinite(result3) && result3 >= 0.0)
				{
					displayed = result3 > 0.0;
				}
				else if (text2.Equals("NA", StringComparison.OrdinalIgnoreCase))
				{
					displayed = false;
				}
			}
			return true;
		}
	}

	internal const long DisplayFreshMs = 1500L;

	private readonly FpsChainSelection _display = new FpsChainSelection();

	private readonly FpsChainSelection _runtime = new FpsChainSelection();

	private Schema _displaySchema = Schema.Empty;

	private Schema _runtimeSchema = Schema.Empty;

	private string? _displayChain;

	private string? _runtimeChain;

	private readonly Dictionary<string, (long ArrivedAt, double EventMs)> _displayProof = new Dictionary<string, (long, double)>(StringComparer.Ordinal);

	private double _displayClockOffset = double.PositiveInfinity;

	private bool _retainingDisplay;

	internal string DisplayReason => _display.Reason;

	internal bool RuntimeAmbiguous => _runtime.Ambiguous;

	internal bool NeedsDisplayEvidence
	{
		get
		{
			if (!_runtime.Ambiguous)
			{
				return _retainingDisplay;
			}
			return true;
		}
	}

	internal void Reset()
	{
		_display.Reset();
		_runtime.Reset();
		_displayChain = (_runtimeChain = null);
		_displayProof.Clear();
		_displayClockOffset = double.PositiveInfinity;
		_retainingDisplay = false;
	}

	internal void Header(bool runtime, string header)
	{
		if (runtime)
		{
			_runtimeSchema = Schema.Parse(header);
			_runtime.Reset();
			_runtimeChain = null;
		}
		else
		{
			_displaySchema = Schema.Parse(header);
			_display.Reset();
			_displayChain = null;
			_displayProof.Clear();
			_displayClockOffset = double.PositiveInfinity;
		}
		_retainingDisplay = false;
	}

	internal void Observe(bool runtime, string[] fields, long arrivedAtMs)
	{
		if (!(runtime ? _runtimeSchema : _displaySchema).TryRead(fields, out string key, out double eventMs, out bool? displayed))
		{
			return;
		}
		double? num = (runtime ? _runtime : _display).LastEventTime(key);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (eventMs <= valueOrDefault)
			{
				return;
			}
		}
		if (runtime)
		{
			_runtime.Observe(key, eventMs, null);
			_runtimeChain = _runtime.Choose(_runtimeChain);
			return;
		}
		_displayClockOffset = Math.Min(_displayClockOffset, (double)arrivedAtMs - eventMs);
		_display.Observe(key, eventMs, displayed);
		_displayChain = _display.Choose(_displayChain);
		if (displayed != true || !_display.HasRecentChain(key))
		{
			return;
		}
		if (_displayProof.Count >= 64 && !_displayProof.ContainsKey(key))
		{
			string[] array = _displayProof.Keys.Where((string k) => !_display.HasRecentChain(k)).ToArray();
			foreach (string key2 in array)
			{
				_displayProof.Remove(key2);
			}
		}
		if (_displayProof.Count < 64 || _displayProof.ContainsKey(key))
		{
			_displayProof[key] = (arrivedAtMs, eventMs);
		}
	}

	internal bool PreferDisplay(long nowMs)
	{
		if (_displayChain == null || !_displayProof.TryGetValue(_displayChain, out (long, double) value) || nowMs < value.Item1 || nowMs - value.Item1 > 1500 || (double)nowMs - (_displayClockOffset + value.Item2) > 1500.0 || _display.Ambiguous || _runtime.Reason == "chain-limit" || _display.Reason != "unique-displayed-chain" || !_runtime.HasRecentChain(_displayChain))
		{
			return _retainingDisplay = false;
		}
		return _retainingDisplay = _retainingDisplay || _runtime.Ambiguous;
	}
}
