using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class RgbTopology
{
	internal static readonly IReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>> Empty = new ReadOnlyDictionary<string, IReadOnlyList<RgbArgbSegment>>(new Dictionary<string, IReadOnlyList<RgbArgbSegment>>(StringComparer.Ordinal));

	internal static bool TryRead(List<RgbArgbSegmentDto>? source, int leds, out IReadOnlyList<RgbArgbSegment> segments)
	{
		segments = Array.Empty<RgbArgbSegment>();
		if (source == null || source.Count < 1 || source.Count > 16 || leds < 1 || leds > 300)
		{
			return false;
		}
		bool[] array = new bool[leds];
		bool[] array2 = new bool[source.Count];
		List<RgbArgbSegment> list = new List<RgbArgbSegment>(source.Count);
		foreach (RgbArgbSegmentDto item in source)
		{
			if (item == null || item.Offset < 0 || item.Count < 1 || item.Count > leds || item.Offset > leds - item.Count || item.Order < 0 || item.Order >= source.Count || array2[item.Order])
			{
				return false;
			}
			array2[item.Order] = true;
			for (int i = item.Offset; i < item.Offset + item.Count; i++)
			{
				if (array[i])
				{
					return false;
				}
				array[i] = true;
			}
			list.Add(new RgbArgbSegment(item.Offset, item.Count, item.Order, item.Reverse));
		}
		segments = list.AsReadOnly();
		return true;
	}

	internal static bool Equal(IReadOnlyList<RgbArgbSegment>? a, IReadOnlyList<RgbArgbSegment>? b)
	{
		if (a != b)
		{
			if (a != null && b != null && a.Count == b.Count)
			{
				return a.OrderBy((RgbArgbSegment s) => s.Order).SequenceEqual(b.OrderBy((RgbArgbSegment s) => s.Order));
			}
			return false;
		}
		return true;
	}

	internal static bool Fits(IReadOnlyList<RgbArgbSegment> parts, int leds)
	{
		if (parts.Count > 0)
		{
			return parts.All((RgbArgbSegment s) => s.Count >= 1 && s.Offset >= 0 && s.Count <= leds && s.Offset <= leds - s.Count);
		}
		return false;
	}

	public static bool SupportsSegments(IRgbDevice device, RgbZone zone)
	{
		if (device.Caps.Class == RgbClass.UsbDirect && device.Caps.StreamMaxFps > 0 && zone.Kind == RgbZoneKind.ArgbHeader && zone.MaxLeds > 0)
		{
			if (device.Family == RgbFamily.LianLiWired)
			{
				if (!(device.Id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ko()))
				{
					return !device.Id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kP(), StringComparison.Ordinal);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool AppliesTo(RgbScene scene, IRgbDevice device)
	{
		if (device.Caps.Class != 0 || device.Caps.StreamMaxFps <= 0)
		{
			return false;
		}
		bool result = false;
		foreach (RgbZone zone in device.Zones)
		{
			if (SupportsSegments(device, zone) && scene.ArgbSegments.TryGetValue(RgbScene.ArgbKey(device.Id, zone.Index), out var value))
			{
				if (Fits(value, Math.Max(0, zone.LedCount)))
				{
					result = true;
					continue;
				}
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kp() + device.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + zone.Index, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kQ() + device.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kq() + zone.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kR() + zone.LedCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kr());
			}
		}
		return result;
	}
}
