using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class GpuCapabilityMatrix
{
	public sealed record Entry(string Status, string? Evidence, string AtUtc)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etG());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fF());
			builder.Append((object?)Status);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvT());
			builder.Append((object?)AtUtc);
			return true;
		}
	}

	public const string NvCoreOffset = "nv.core.offset";

	public const string NvMemOffset = "nv.mem.offset";

	public const string NvPowerCap = "nv.power.cap";

	public const string AmdCore = "amd.fmax";

	public const string AmdVoltage = "amd.voltage";

	public const string AmdMem = "amd.uclk";

	private readonly AgentSettingsService _settings;

	private readonly object _gate = new object();

	private Dictionary<string, Entry> _map = new Dictionary<string, Entry>();

	private string _sig = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	public GpuCapabilityMatrix(AgentSettingsService settings)
	{
		_settings = settings;
	}

	private static string CurrentSig(string? helperVersion)
	{
		return GpuInfo.PrimarySignature + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFA() + (helperVersion ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
	}

	public void Load(string? helperVersion)
	{
		lock (_gate)
		{
			_sig = CurrentSig(helperVersion);
			_map = new Dictionary<string, Entry>();
			AgentSettings settings = _settings.Settings;
			if (string.IsNullOrEmpty(settings.GpuCapMatrixJson))
			{
				return;
			}
			if (!string.Equals(settings.GpuCapMatrixSig, _sig, StringComparison.Ordinal))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFa());
				defaultInterpolatedStringHandler.AppendFormatted(settings.GpuCapMatrixSig);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFB());
				defaultInterpolatedStringHandler.AppendFormatted(_sig);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			try
			{
				_map = JsonSerializer.Deserialize<Dictionary<string, Entry>>(settings.GpuCapMatrixJson) ?? new Dictionary<string, Entry>();
			}
			catch
			{
				_map = new Dictionary<string, Entry>();
			}
		}
	}

	public void Record(string lever, string status, string? evidence = null)
	{
		lock (_gate)
		{
			_map[lever] = new Entry(status, evidence, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFb(), CultureInfo.InvariantCulture));
			try
			{
				_settings.Settings.GpuCapMatrixJson = JsonSerializer.Serialize(_map);
				_settings.Settings.GpuCapMatrixSig = _sig;
				_settings.Save();
			}
			catch
			{
			}
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFC() + lever + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + status + ((evidence != null && evidence.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFc() + evidence + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
	}

	public Entry? Get(string lever)
	{
		lock (_gate)
		{
			Entry value;
			return _map.TryGetValue(lever, out value) ? value : null;
		}
	}

	public IReadOnlyList<string> Describe()
	{
		lock (_gate)
		{
			if (_map.Count == 0)
			{
				return new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFD() };
			}
			List<string> list = new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFd() };
			foreach (KeyValuePair<string, Entry> item in _map.OrderBy<KeyValuePair<string, Entry>, string>((KeyValuePair<string, Entry> p) => p.Key, StringComparer.Ordinal))
			{
				item.Deconstruct(out var key, out var value);
				string value2 = key;
				Entry entry = value;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
				defaultInterpolatedStringHandler.AppendFormatted<string>(value2, -16);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted<string>(entry.Status, -11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgv());
				defaultInterpolatedStringHandler.AppendFormatted(entry.AtUtc);
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				key = entry.Evidence;
				list.Add(text + ((key != null && key.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + entry.Evidence) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			return list;
		}
	}
}
