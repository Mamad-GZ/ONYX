using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class TlLcdSourceWin32
{
	private sealed class PreparedWirelessDevice(ITlLcdDevice inner) : ITlLcdDevice
	{
		public TlLcdIdentity? ReadIdentity(out string? error)
		{
			return inner.ReadIdentity(out error);
		}

		private static string? Prepare(Func<bool>? cancelled)
		{
			if (cancelled != null && cancelled())
			{
				return "cancelled";
			}
			RgbHost shared = RgbHost.Shared;
			if (shared != null)
			{
				return shared.EnsureLianLiLcdVideoMode(cancelled);
			}
			return "wireless_rf_unavailable";
		}

		public string? Configure(int brightness, int rotation, Func<bool>? cancelled = null)
		{
			return Prepare(cancelled) ?? inner.Configure(brightness, rotation, cancelled);
		}

		public string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null)
		{
			return Prepare(cancelled) ?? inner.SendFrame(jpeg, streaming, cancelled);
		}
	}

	private static string? _lastInventory;

	internal static IReadOnlyList<TlLcdEndpoint> Discover()
	{
		TlLcdDiscovery tlLcdDiscovery = TlLcdDiscovery.Combine(TlLcdLinkWin32.Discover, TlLcdWirelessWin32.Discover, (string code, string type) =>
		{
			RgbLog.Once("tl-lcd:" + code + ":" + type, "tl-lcd discovery failure " + code + " " + type);
		});
		string text = "wired=" + Enumerable.Count(tlLcdDiscovery, (TlLcdEndpoint e) => e.Transport == "hid") + " wireless=" + Enumerable.Count(tlLcdDiscovery, (TlLcdEndpoint e) => e.Transport == "wireless-usb") + " unsupported=" + Enumerable.Count(tlLcdDiscovery, (TlLcdEndpoint e) => e.State != "ok") + " warning=" + tlLcdDiscovery.Error + " reasons=" + string.Join(",", (from e in tlLcdDiscovery
			select e.Why into e
			where e != null
			select e).Distinct()) + " ids=" + string.Join(",", tlLcdDiscovery.Select((TlLcdEndpoint e) => (e.Id.Length <= 12) ? e.Id : e.Id.Substring(0, 12)));
		if (Interlocked.Exchange(ref _lastInventory, text) != text)
		{
			RgbLog.Once("tl-lcd:discovery:" + text, "tl-lcd discovery " + text + " source=os_descriptors display_writes=0");
		}
		return tlLcdDiscovery;
	}

	internal static TlLcdOpen Open(string id)
	{
		if (id == null || !id.StartsWith("tlw-", StringComparison.Ordinal))
		{
			return TlLcdLinkWin32.Open(id ?? "");
		}
		TlLcdOpen tlLcdOpen = TlLcdWirelessWin32.Open(id);
		if (tlLcdOpen.Link == null)
		{
			return tlLcdOpen;
		}
		if (tlLcdOpen.Device == null)
		{
			tlLcdOpen.Link.Dispose();
			return new TlLcdOpen(null, "error", "wireless_protocol_missing");
		}
		return tlLcdOpen with
		{
			Device = new PreparedWirelessDevice(tlLcdOpen.Device)
		};
	}
}
