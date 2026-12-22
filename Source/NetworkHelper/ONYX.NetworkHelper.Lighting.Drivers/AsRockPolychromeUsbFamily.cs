using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsRockPolychromeUsbFamily : IHidFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.AsRockPolychromeUsb;

	public bool MatchesIds(ushort vid, ushort pid)
	{
		if (vid == 9934)
		{
			return pid == 418;
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		bool flag = MatchesIds(c.Vid, c.Pid);
		if (flag)
		{
			int num = c.Interface;
			bool flag2 = (uint)(num - -1) <= 1u;
			flag = flag2;
		}
		bool flag3 = flag && c.UsagePage >= 65280;
		if (flag3)
		{
			int num = c.InputLen;
			bool flag2 = (uint)(num - 64) <= 1u;
			flag3 = flag2;
		}
		if (flag3)
		{
			return c.OutputLen == 65;
		}
		return false;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		return new AsRockPolychromeUsbPolicy();
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		if (!AcceptsCollection(in c) || facts.Smbios.BoardManufacturer.IndexOf("ASRock", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return Reject(port, "collection_or_board");
		}
		int inputLength = c.InputLen;
		byte[] array = Read(2, 8);
		byte[] array2 = Read(3, 1);
		byte[] array3 = Read(1, 1);
		if (array == null || array2 == null || array3 == null)
		{
			return Reject(port, "config_reply");
		}
		byte[] array4 = Read(2, 8);
		byte[] array5 = Read(3, 1);
		byte[] array6 = Read(1, 1);
		if (array4 == null || array5 == null || array6 == null || !array.SequenceEqual(array4) || array2[0] != array5[0] || array3[0] != array6[0])
		{
			return Reject(port, "config_inconsistent");
		}
		if (!TryLayout(array, array2[0], array3[0], out AsRockPolychromeUsbZone[] zones, out string reason))
		{
			return Reject(port, reason + " counts=" + Convert.ToHexString(array) + " present=" + array3[0].ToString("X2") + " rg_swap=" + array2[0].ToString("X2"));
		}
		bool flag = array2[0] == 0;
		if (flag)
		{
			AsRockPolychromeUsbZone[] array7 = zones;
			int offset = default;
			foreach (AsRockPolychromeUsbZone z in array7)
			{
				for (int j = 0; j < 2; j++)
				{
					byte[] array8 = new byte[inputLength];
					if (port.Send(HidReportKind.Output, AsRockPolychromeUsbProtocol.QueryZone(z.Slot)) != TxResult.Ok)
					{
						flag = false;
						break;
					}
					bool flag2 = port.ReadMatching(array8, (ReadOnlySpan<byte> r) => AsRockPolychromeUsbProtocol.TryPayload(r, 17, z.Slot, 6, out var _), 350, 8, out var _) != TxResult.Ok || !AsRockPolychromeUsbProtocol.TryPayload(array8, 17, z.Slot, 6, out offset);
					if (!flag2)
					{
						byte b = array8[offset];
						bool flag3 = ((b == 15 || b == 227) ? true : false);
						flag2 = !flag3;
					}
					if (flag2)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
			}
		}
		if (flag)
		{
			AsRockPolychromeCanvasDevice asRockPolychromeCanvasDevice = new AsRockPolychromeCanvasDevice(port, zones, "ASRock " + facts.Smbios.BoardProduct, ctx.Clock);
			port.Promote(new AsRockPolychromeCanvasPolicy(zones.Sum((AsRockPolychromeUsbZone asRockPolychromeUsbZone) => asRockPolychromeUsbZone.DeviceLedCount)), asRockPolychromeCanvasDevice.Caps);
			return asRockPolychromeCanvasDevice;
		}
		if (port.Health == DeviceHealthState.Lost)
		{
			return Reject(port, "canvas_query_transport_lost");
		}
		string field = "asrock_usb pid=01A2 mode=zone per_led=0 firmware=not_queried counts=" + Convert.ToHexString(array) + " present=" + array3[0].ToString("X2") + " rg_swap=" + array2[0].ToString("X2") + " zones=" + string.Join("/", zones.Select((AsRockPolychromeUsbZone asRockPolychromeUsbZone) => asRockPolychromeUsbZone.Slot)) + " config_writes=0 persistent_writes=0";
		string source = "ASRock " + facts.Smbios.BoardProduct;
		source = new string((from ch in source.Take(64)
			select (ch < ' ' || ch > '~') ? '_' : ch).ToArray());
		AsRockPolychromeUsbDevice asRockPolychromeUsbDevice = new AsRockPolychromeUsbDevice(port, zones, source, field, ctx.Clock);
		port.Promote(new AsRockPolychromeUsbPolicy(zones.Select((AsRockPolychromeUsbZone asRockPolychromeUsbZone) => asRockPolychromeUsbZone.Slot)), asRockPolychromeUsbDevice.Caps);
		return asRockPolychromeUsbDevice;
		byte[]? Read(byte selector, int length)
		{
			byte[] array9 = new byte[inputLength];
			TxResult txResult = port.ReadMatching(array9, (ReadOnlySpan<byte> _) => false, 10, 8, out var _);
			if ((txResult != TxResult.Ok && txResult != TxResult.Timeout) || 1 == 0)
			{
				return null;
			}
			if (port.Send(HidReportKind.Output, AsRockPolychromeUsbProtocol.Query(selector)) != TxResult.Ok)
			{
				return null;
			}
			string sample = "none";
			TxResult txResult2 = port.ReadMatching(array9, (ReadOnlySpan<byte> r) =>
			{
				sample = Convert.ToHexString(r.Slice(0, Math.Min(r.Length, 16)));
				int offset3;
				return AsRockPolychromeUsbProtocol.TryPayload(r, 20, selector, length, out offset3);
			}, 350, 8, out var count3);
			if (txResult2 != TxResult.Ok)
			{
				RgbLog.Once("asrock_usb:reply:" + port.DeviceId + ":" + selector, "asrock_usb config selector=" + selector + " result=" + txResult2.ToString() + " last_reply_prefix=" + sample);
			}
			if (txResult2 != TxResult.Ok || !AsRockPolychromeUsbProtocol.TryPayload(array9.AsSpan(0, count3), 20, selector, length, out var offset2))
			{
				return null;
			}
			return array9.AsSpan(offset2, length).ToArray();
		}
	}

	public static bool TryLayout(ReadOnlySpan<byte> counts, byte swaps, byte present, out AsRockPolychromeUsbZone[] zones, out string reason)
	{
		zones = Array.Empty<AsRockPolychromeUsbZone>();
		reason = "config_invalid";
		if (counts.Length != 8 || present == 0)
		{
			return false;
		}
		List<AsRockPolychromeUsbZone> list = new List<AsRockPolychromeUsbZone>();
		for (byte b = 0; b < 8; b++)
		{
			if ((present & (1 << (int)b)) != 0 && counts[b] != 30)
			{
				byte b2 = counts[b];
				if ((b2 < 1 || b2 > 100) ? true : false)
				{
					return false;
				}
				list.Add(new AsRockPolychromeUsbZone(b, counts[b], (swaps & (1 << (int)b)) != 0));
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		zones = list.ToArray();
		reason = "";
		return true;
	}

	private static IRgbDevice? Reject(HidPort port, string reason)
	{
		RgbLog.Once("asrock_usb:reject:" + port.DeviceId, "asrock_usb " + port.DeviceId + " not identified reason=" + reason);
		return null;
	}

	bool IHidFamily.AcceptsCollection(in HidCandidate c)
	{
		return AcceptsCollection(in c);
	}

	HidReportPolicy IHidFamily.IdentityPolicy(in HidCandidate c)
	{
		return IdentityPolicy(in c);
	}

	IRgbDevice? IHidFamily.Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		return Identify(port, in c, facts, ctx);
	}
}
