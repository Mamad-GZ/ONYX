using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class TlLcdLinkWin32 : ITlLcdLink, IDisposable
{
	private static readonly object DiscoveryGate = new object();

	private static Dictionary<string, HidCandidate> _candidates = new Dictionary<string, HidCandidate>(StringComparer.Ordinal);

	private readonly WinHidBackend _backend;

	private readonly byte[] _input;

	private bool _disposed;

	private TlLcdLinkWin32(WinHidBackend backend)
	{
		_backend = backend;
		_input = new byte[backend.Info.InputLen];
	}

	public static IReadOnlyList<TlLcdEndpoint> Discover()
	{
		List<TlLcdEndpoint> list = new List<TlLcdEndpoint>();
		Dictionary<string, HidCandidate> dictionary = new Dictionary<string, HidCandidate>(StringComparer.Ordinal);
		foreach (HidCandidate item in (from c in new WinHidEnumerator().Enumerate()
			where c.Vid == 1276 && c.Pid == 29587
			select c).DistinctBy((HidCandidate c) => c.Path, StringComparer.OrdinalIgnoreCase).OrderBy((HidCandidate c) => c.Path, StringComparer.OrdinalIgnoreCase))
		{
			HidCandidate candidate = item;
			string text = EndpointId(candidate.Path);
			bool flag = IsCollection(in candidate);
			if (flag)
			{
				dictionary.Add(text, candidate);
			}
			string serial = candidate.Serial;
			string state = (flag ? "ok" : "unsupported");
			string why = (flag ? null : "hid_layout");
			list.Add(new TlLcdEndpoint(text, serial, null, null, state, why));
		}
		lock (DiscoveryGate)
		{
			_candidates = dictionary;
			return list;
		}
	}

	public static TlLcdOpen Open(string id)
	{
		if (string.IsNullOrEmpty(id) || id.Length != 67 || !id.StartsWith("tl-", StringComparison.Ordinal))
		{
			return new TlLcdOpen(null, "error", "unknown_endpoint");
		}
		HidCandidate value;
		lock (DiscoveryGate)
		{
			if (!_candidates.TryGetValue(id, out value))
			{
				return new TlLcdOpen(null, "gone", "unknown_endpoint");
			}
		}
		if (!IsCollection(in value) || !HidPathParse.OpenAllowed(in value, out string _))
		{
			return new TlLcdOpen(null, "error", "hid_layout");
		}
		WinHidBackend winHidBackend = null;
		try
		{
			winHidBackend = new WinHidBackend(value);
			if (!winHidBackend.IsOpen)
			{
				winHidBackend.Dispose();
				return new TlLcdOpen(null, "error", "hid_open");
			}
			return new TlLcdOpen(new TlLcdLinkWin32(winHidBackend), "ok");
		}
		catch
		{
			winHidBackend?.Dispose();
			return new TlLcdOpen(null, "error", "hid_open");
		}
	}

	internal static bool IsCollection(in HidCandidate candidate)
	{
		if (candidate.Vid == 1276 && candidate.Pid == 29587 && candidate.UsagePage == 65286 && candidate.OutputLen == 512)
		{
			return candidate.InputLen == 64;
		}
		return false;
	}

	internal static string EndpointId(string path)
	{
		return "tl-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant()))).ToLowerInvariant();
	}

	public bool Write(byte[] report)
	{
		if (_disposed || !TlLcdProtocol.Allowed(report))
		{
			return false;
		}
		try
		{
			return _backend.Write(report);
		}
		catch
		{
			return false;
		}
	}

	public byte[]? Read(int timeoutMs)
	{
		if (_disposed)
		{
			return null;
		}
		try
		{
			int num = _backend.Read(_input, Math.Clamp(timeoutMs, 1, 3000));
			return (num > 0) ? _input.AsSpan(0, Math.Min(num, _input.Length)).ToArray() : null;
		}
		catch
		{
			return null;
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_backend.Dispose();
		}
	}
}
