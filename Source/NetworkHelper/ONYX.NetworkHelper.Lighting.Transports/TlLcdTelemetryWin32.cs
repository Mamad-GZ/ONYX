using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class TlLcdTelemetryWin32
{
	private static readonly object Gate = new object();

	private static readonly Dictionary<string, HidCandidate> Controllers = new Dictionary<string, HidCandidate>(StringComparer.Ordinal);

	private static readonly Dictionary<string, TlLcdOsAncestry> ControllerTopology = new Dictionary<string, TlLcdOsAncestry>(StringComparer.Ordinal);

	private static readonly Dictionary<string, TlLcdOsAncestry> LcdTopology = new Dictionary<string, TlLcdOsAncestry>(StringComparer.Ordinal);

	private static readonly Dictionary<string, TlLcdControllerTelemetry> Samples = new Dictionary<string, TlLcdControllerTelemetry>(StringComparer.Ordinal);

	private static readonly Dictionary<string, long> Attempts = new Dictionary<string, long>(StringComparer.Ordinal);

	private static long _discovered = -4611686018427387904L;

	private const int MaxAgeMs = 15000;

	public static IReadOnlyDictionary<string, TlLcdTelemetry> Snapshot()
	{
		lock (Gate)
		{
			long tickCount = Environment.TickCount64;
			if (tickCount - _discovered >= 5000)
			{
				Discover(tickCount);
			}
			KeyValuePair<string, HidCandidate> keyValuePair = Controllers.OrderBy((KeyValuePair<string, HidCandidate> c) => Attempts.GetValueOrDefault(c.Key, long.MinValue)).FirstOrDefault();
			if (!string.IsNullOrEmpty(keyValuePair.Key))
			{
				Attempts[keyValuePair.Key] = tickCount;
				Samples[keyValuePair.Key] = Query(keyValuePair.Key, keyValuePair.Value);
			}
			return LcdTopology.ToDictionary((KeyValuePair<string, TlLcdOsAncestry> k) => k.Key, (KeyValuePair<string, TlLcdOsAncestry> k) =>
			{
				string text = TlLcdOsTopology.Associate(k.Value, ControllerTopology);
				TlLcdControllerTelemetry tlLcdControllerTelemetry = ((text == null) ? null : Samples.GetValueOrDefault(text));
				return new TlLcdTelemetry(text, tlLcdControllerTelemetry?.Name, null, tlLcdControllerTelemetry?.SampleAtMs ?? 0, (text == null) ? "unverified" : "usb-ancestor");
			}, StringComparer.Ordinal);
		}
	}

	public static IReadOnlyList<TlLcdControllerTelemetry> SnapshotControllers()
	{
		lock (Gate)
		{
			long now = Environment.TickCount64;
			return (from id in Controllers.Keys
				select Samples.GetValueOrDefault(id) ?? new TlLcdControllerTelemetry(id, Name(id), new List<TlLcdControllerFanReading>(), 0L, "pending") into s
				select s with
				{
					Fans = s.Fans.Select((TlLcdControllerFanReading f) => (now - s.SampleAtMs > 15000) ? f with
					{
						Rpm = null
					} : f).ToList(),
					State = ((s.State == "ok" && now - s.SampleAtMs > 15000) ? "stale" : s.State)
				}).ToArray();
		}
	}

	private static void Discover(long now)
	{
		_discovered = now;
		Controllers.Clear();
		ControllerTopology.Clear();
		LcdTopology.Clear();
		foreach (HidCandidate item in new WinHidEnumerator().Enumerate().DistinctBy((HidCandidate c) => c.Path, StringComparer.OrdinalIgnoreCase))
		{
			HidCandidate candidate = item;
			if (IsController(in candidate))
			{
				string key = ControllerId(candidate.Path);
				Controllers[key] = candidate;
				ControllerTopology[key] = TlLcdOsTopology.Read(candidate.Path);
			}
			else if (TlLcdLinkWin32.IsCollection(in candidate))
			{
				LcdTopology[TlLcdLinkWin32.EndpointId(candidate.Path)] = TlLcdOsTopology.Read(candidate.Path);
			}
		}
		string[] array = Samples.Keys.Where((string id) => !Controllers.ContainsKey(id)).ToArray();
		foreach (string key2 in array)
		{
			Samples.Remove(key2);
		}
		array = Attempts.Keys.Where((string id) => !Controllers.ContainsKey(id)).ToArray();
		foreach (string key3 in array)
		{
			Attempts.Remove(key3);
		}
	}

	private static TlLcdControllerTelemetry Query(string id, HidCandidate candidate)
	{
		string name = Name(id);
		if (!IsController(in candidate))
		{
			return new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "hid_layout");
		}
		try
		{
			using WinHidBackend winHidBackend = new WinHidBackend(candidate);
			if (!winHidBackend.IsOpen)
			{
				return new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "hid_open");
			}
			lock (TlLcdDevice.ChainGate)
			{
				byte[] array = new byte[64];
				for (int i = 0; i < 8; i++)
				{
					if (winHidBackend.Read(array, 1) <= 0)
					{
						break;
					}
					if (i == 7)
					{
						return new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "input_busy");
					}
				}
				byte[] array2 = TlLcdControllerProtocol.Query();
				if (!TlLcdControllerProtocol.Allowed(array2) || !winHidBackend.Write(array2))
				{
					return new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "write_failed");
				}
				int num = winHidBackend.Read(array, 1000);
				List<TlLcdControllerFanReading> fans;
				return TlLcdControllerProtocol.TryParse((num > 0) ? array.AsSpan(0, Math.Min(num, array.Length)).ToArray() : null, out fans) ? new TlLcdControllerTelemetry(id, name, fans, Environment.TickCount64) : new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "bad_response");
			}
		}
		catch
		{
			return new TlLcdControllerTelemetry(id, name, new List<TlLcdControllerFanReading>(), 0L, "error", "telemetry_failed");
		}
	}

	internal static bool IsController(in HidCandidate candidate)
	{
		if (candidate.Vid == 1046 && candidate.Pid == 29554 && candidate.UsagePage == 65307 && candidate.InputLen == 64)
		{
			return candidate.OutputLen == 64;
		}
		return false;
	}

	internal static string ControllerId(string path)
	{
		return "tl-controller-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant()))).ToLowerInvariant();
	}

	private static string Name(string id)
	{
		int length = id.Length;
		int num = length - 6;
		return "Lian Li TL " + id.Substring(num, length - num);
	}
}
