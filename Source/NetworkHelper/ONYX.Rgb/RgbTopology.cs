using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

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
				if (!(device.Id == "lianli-wired:a100"))
				{
					return !device.Id.StartsWith("lianli-wired:a100:", StringComparison.Ordinal);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool AppliesTo(RgbScene scene, IRgbDevice device)
	{
		if (device.Caps.Class != RgbClass.UsbDirect || device.Caps.StreamMaxFps <= 0)
		{
			return false;
		}
		bool result = false;
		foreach (RgbZone zone in device.Zones)
		{
			if (SupportsSegments(device, zone) && scene.ArgbSegments.TryGetValue(RgbScene.ArgbKey(device.Id, zone.Index), out IReadOnlyList<RgbArgbSegment> value))
			{
				if (Fits(value, Math.Max(0, zone.LedCount)))
				{
					result = true;
					continue;
				}
				RgbLog.Once("rgb:layout-length:" + device.Id + ":" + zone.Index, "rgb layout ignored device=" + device.Id + " header=" + zone.Index + " actual_leds=" + zone.LedCount + " reason=layout_out_of_bounds");
			}
		}
		return result;
	}
}
