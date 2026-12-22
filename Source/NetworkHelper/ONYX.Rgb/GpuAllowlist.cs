using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ONYX.Rgb;

public static class GpuAllowlist
{
	private sealed class Loaded
	{
		public IReadOnlyList<GpuAllowRow> Rows = Array.Empty<GpuAllowRow>();

		public HashSet<GpuAllowRow> Set = new HashSet<GpuAllowRow>();

		public IReadOnlyList<(GpuQuad, GpuBusType, byte, string)> Disabled = Array.Empty<(GpuQuad, GpuBusType, byte, string)>();
	}

	public const string ResourceName = "rgb-gpu-allowlist.json";

	private static readonly Lazy<Loaded> Data = new Lazy<Loaded>(Load);

	public static IReadOnlyList<GpuAllowRow> Rows => Data.Value.Rows;

	public static IReadOnlyList<(GpuQuad Quad, GpuBusType Bus, byte Addr7, string Reason)> Disabled => Data.Value.Disabled;

	public static IReadOnlyList<GpuAllowRow> For(GpuQuad q, GpuBusType bus)
	{
		List<GpuAllowRow> list = new List<GpuAllowRow>();
		foreach (GpuAllowRow row in Data.Value.Rows)
		{
			if (row.Quad == q && row.Bus == bus)
			{
				list.Add(row);
			}
		}
		return (from r in list
			orderby r.Order, r.Addr7
			select r).ToList();
	}

	public static bool Contains(GpuAllowRow row)
	{
		return Data.Value.Set.Contains(row);
	}

	public static bool IsEnabled(GpuQuad q, GpuBusType bus, byte addr7)
	{
		foreach (GpuAllowRow row in Data.Value.Rows)
		{
			if (row.Quad == q && row.Bus == bus && row.Addr7 == addr7)
			{
				return true;
			}
		}
		return false;
	}

	private static Loaded Load()
	{
		Loaded loaded = new Loaded();
		try
		{
			using Stream stream = RgbData.Open("rgb-gpu-allowlist.json");
			if (stream == null)
			{
				RgbLog.Once("gpu:allowlist:missing", "gpu allowlist resource missing, no GPU is eligible");
				return loaded;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(stream);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty("schema", out var value) || value.GetInt32() != 1)
			{
				RgbLog.Once("gpu:allowlist:schema", "gpu allowlist schema mismatch, no GPU is eligible");
				return loaded;
			}
			List<GpuAllowRow> list = new List<GpuAllowRow>();
			List<(GpuQuad, GpuBusType, byte, string)> list2 = new List<(GpuQuad, GpuBusType, byte, string)>();
			HashSet<(GpuQuad, GpuBusType, byte)> hashSet = new HashSet<(GpuQuad, GpuBusType, byte)>();
			foreach (JsonElement item in rootElement.GetProperty("rows").EnumerateArray())
			{
				if (!TryRow(item, out GpuAllowRow row, out string why))
				{
					RgbLog.Once("gpu:allowlist:bad:" + why, "gpu allowlist row ignored: " + why);
				}
				else if (GpuDenylist.Denies(row.Addr7))
				{
					list2.Add((row.Quad, row.Bus, row.Addr7, "invariant1_deny_address"));
				}
				else if (!hashSet.Add((row.Quad, row.Bus, row.Addr7)))
				{
					list2.Add((row.Quad, row.Bus, row.Addr7, "duplicate_enabled_row"));
				}
				else
				{
					list.Add(row);
				}
			}
			if (rootElement.TryGetProperty("disabled", out var value2))
			{
				foreach (JsonElement item2 in value2.EnumerateArray())
				{
					if (GpuQuad.TryParse(item2.GetProperty("pci").GetString() ?? "", out var q) && TryBus(item2.GetProperty("bus").GetString(), out var bus) && TryAddr(item2.GetProperty("addr7").GetString(), out var addr))
					{
						list2.Add((q, bus, addr, item2.TryGetProperty("reason", out var value3) ? (value3.GetString() ?? "") : ""));
					}
				}
			}
			loaded.Rows = list.AsReadOnly();
			loaded.Set = new HashSet<GpuAllowRow>(list);
			loaded.Disabled = list2.AsReadOnly();
			return loaded;
		}
		catch (Exception ex)
		{
			RgbLog.Once("gpu:allowlist:parse", "gpu allowlist unreadable (" + ex.GetType().Name + "), no GPU is eligible");
			return new Loaded();
		}
	}

	private static bool TryRow(JsonElement e, out GpuAllowRow row, out string why)
	{
		row = null;
		why = "";
		if (!GpuQuad.TryParse(e.GetProperty("pci").GetString() ?? "", out var q))
		{
			why = "pci";
			return false;
		}
		if (!TryBus(e.GetProperty("bus").GetString(), out var bus))
		{
			why = "bus";
			return false;
		}
		if (!TryAddr(e.GetProperty("addr7").GetString(), out var addr))
		{
			why = "addr7";
			return false;
		}
		bool flag = !Enum.TryParse<RgbFamily>(e.GetProperty("family").GetString(), ignoreCase: false, out var result);
		if (!flag)
		{
			bool flag2;
			switch (result)
			{
			case RgbFamily.AuraUsb:
			case RgbFamily.Fusion2Usb:
			case RgbFamily.MysticLight:
			case RgbFamily.CorsairDram:
			case RgbFamily.EneDram:
			case RgbFamily.PatriotDram:
			case RgbFamily.MsiEz120:
			case RgbFamily.LianLiWireless:
			case RgbFamily.KingstonFuryDram:
			case RgbFamily.CrucialDram:
			case RgbFamily.AorusDram:
			case RgbFamily.LegacyCorsairDram:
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
			why = "family";
			return false;
		}
		string variant = e.GetProperty("variant").GetString() ?? "";
		string layout = (e.TryGetProperty("layout", out var value) ? (value.GetString() ?? "") : "");
		int writeLen = (e.TryGetProperty("writeLen", out var value2) ? value2.GetInt32() : 0);
		int order = (e.TryGetProperty("order", out var value3) ? value3.GetInt32() : 0);
		string text = (e.TryGetProperty("name", out var value4) ? (value4.GetString() ?? "") : "");
		if (text.Length > 64)
		{
			text = text.Substring(0, 64);
		}
		row = new GpuAllowRow(q, bus, addr, result, variant, layout, writeLen, order, text);
		return true;
	}

	private static bool TryBus(string? s, out GpuBusType bus)
	{
		if (!(s == "nv"))
		{
			if (s == "amd")
			{
				bus = GpuBusType.Amd;
				return true;
			}
			bus = GpuBusType.Nv;
			return false;
		}
		bus = GpuBusType.Nv;
		return true;
	}

	private static bool TryAddr(string? s, out byte addr)
	{
		addr = 0;
		if (s == null || s.Length != 4 || !s.StartsWith("0x", StringComparison.Ordinal))
		{
			return false;
		}
		if (byte.TryParse(s.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out addr))
		{
			return addr <= 127;
		}
		return false;
	}
}
