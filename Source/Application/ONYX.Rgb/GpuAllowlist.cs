using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			using Stream stream = RgbData.Open(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dk());
			if (stream == null)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dl());
				return loaded;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(stream);
			JsonElement rootElement = jsonDocument.RootElement;
			if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dM(), out var value) || value.GetInt32() != 1)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dN());
				return loaded;
			}
			List<GpuAllowRow> list = new List<GpuAllowRow>();
			List<(GpuQuad, GpuBusType, byte, string)> list2 = new List<(GpuQuad, GpuBusType, byte, string)>();
			HashSet<(GpuQuad, GpuBusType, byte)> hashSet = new HashSet<(GpuQuad, GpuBusType, byte)>();
			foreach (JsonElement item in rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dn()).EnumerateArray())
			{
				if (!TryRow(item, out var row, out var why))
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dO() + why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@do() + why);
				}
				else if (GpuDenylist.Denies(row.Addr7))
				{
					list2.Add((row.Quad, row.Bus, row.Addr7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dP()));
				}
				else if (!hashSet.Add((row.Quad, row.Bus, row.Addr7)))
				{
					list2.Add((row.Quad, row.Bus, row.Addr7, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dp()));
				}
				else
				{
					list.Add(row);
				}
			}
			if (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), out var value2))
			{
				foreach (JsonElement item2 in value2.EnumerateArray())
				{
					if (GpuQuad.TryParse(item2.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dq()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), out var q) && TryBus(item2.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dR()).GetString(), out var bus) && TryAddr(item2.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dr()).GetString(), out var addr))
					{
						list2.Add((q, bus, addr, item2.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dS(), out var value3) ? (value3.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ds(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dT() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dt());
			return new Loaded();
		}
	}

	private static bool TryRow(JsonElement e, out GpuAllowRow row, out string why)
	{
		row = null;
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (!GpuQuad.TryParse(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dq()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), out var q))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dq();
			return false;
		}
		if (!TryBus(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dR()).GetString(), out var bus))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dR();
			return false;
		}
		if (!TryAddr(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dr()).GetString(), out var addr))
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dr();
			return false;
		}
		RgbFamily result;
		bool flag = !Enum.TryParse<RgbFamily>(e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dU()).GetString(), ignoreCase: false, out result);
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
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dU();
			return false;
		}
		string variant = e.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.du()).GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		JsonElement value;
		string layout = (e.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dV(), out value) ? (value.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		JsonElement value2;
		int writeLen = (e.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dv(), out value2) ? value2.GetInt32() : 0);
		JsonElement value3;
		int order = (e.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dW(), out value3) ? value3.GetInt32() : 0);
		JsonElement value4;
		string text = (e.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw(), out value4) ? (value4.GetString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (text.Length > 64)
		{
			text = text.Substring(0, 64);
		}
		row = new GpuAllowRow(q, bus, addr, result, variant, layout, writeLen, order, text);
		return true;
	}

	private static bool TryBus(string? s, out GpuBusType bus)
	{
		if (!(s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX()))
		{
			if (s == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx())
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
		if (s == null || s.Length != 4 || !s.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY(), StringComparison.Ordinal))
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
