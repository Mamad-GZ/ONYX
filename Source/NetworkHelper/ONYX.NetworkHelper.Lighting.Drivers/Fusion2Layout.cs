using System;
using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class Fusion2Layout
{
	public Fusion2Chip Chip { get; }

	public string Profile { get; }

	public int DeviceNum { get; }

	public IReadOnlyList<int> SingleSlots { get; }

	public IReadOnlyList<Fusion2DirectChannel> Headers { get; }

	public IReadOnlyList<Fusion2DirectChannel> OnboardStrips { get; }

	public int Onboard9Leds { get; }

	public int Onboard10Leds { get; }

	public IReadOnlyList<int> AllSlots { get; }

	public uint FullMask { get; }

	public byte DirectModeBits { get; }

	private Fusion2Layout(Fusion2Chip chip, int deviceNum, int[] singles, Fusion2DirectChannel[] headers, Fusion2DirectChannel[] onboard, int onboard9, int onboard10, int[]? activeSlots = null, string profile = "generic")
	{
		Chip = chip;
		DeviceNum = deviceNum;
		SingleSlots = singles;
		Headers = headers;
		OnboardStrips = onboard;
		Onboard9Leds = onboard9;
		Onboard10Leds = onboard10;
		int count = ((chip == Fusion2Chip.It5711) ? 11 : 8);
		AllSlots = activeSlots ?? Enumerable.Range(0, count).ToArray();
		FullMask = AllSlots.Aggregate(0u, (uint mask, int slot) => mask | (uint)(1 << slot));
		Profile = profile;
		byte b = 0;
		foreach (Fusion2DirectChannel item in headers.Concat(onboard))
		{
			b |= item.ModeBit;
		}
		DirectModeBits = b;
	}

	public bool HasSlot(int index)
	{
		return AllSlots.Contains(index);
	}

	public static int HeaderMax(Fusion2DirectChannel h)
	{
		return Math.Min(h.MaxLeds, 300);
	}

	public Fusion2Layout WithHeaderLeds(Func<int, int, int> countFor)
	{
		Fusion2DirectChannel[] array = new Fusion2DirectChannel[Headers.Count];
		for (int i = 0; i < array.Length; i++)
		{
			Fusion2DirectChannel fusion2DirectChannel = Headers[i];
			array[i] = fusion2DirectChannel with
			{
				StreamLeds = Math.Clamp(countFor(i, HeaderMax(fusion2DirectChannel)), 1, HeaderMax(fusion2DirectChannel))
			};
		}
		return new Fusion2Layout(Chip, DeviceNum, SingleSlots.ToArray(), array, OnboardStrips.ToArray(), Onboard9Leds, Onboard10Leds, AllSlots.ToArray(), Profile);
	}

	public Fusion2DirectChannel? DirectById(byte id)
	{
		foreach (Fusion2DirectChannel header in Headers)
		{
			if (header.DirectId == id)
			{
				return header;
			}
		}
		foreach (Fusion2DirectChannel onboardStrip in OnboardStrips)
		{
			if (onboardStrip.DirectId == id)
			{
				return onboardStrip;
			}
		}
		return null;
	}

	public static Fusion2Layout ForBoard(Fusion2Chip chip, int deviceNum, byte fwId, byte fwRev, string? board)
	{
		if (chip == Fusion2Chip.It5702 && deviceNum == 0 && string.Equals(board?.Trim(), "B760M DS3H AX DDR4", StringComparison.OrdinalIgnoreCase))
		{
			return new Fusion2Layout(chip, 0, new int[2] { 1, 3 }, new Fusion2DirectChannel[1]
			{
				new Fusion2DirectChannel(0, 5, 88, 1, 0, 1024, 60, Onboard: false, "D_LED")
			}, Array.Empty<Fusion2DirectChannel>(), 0, 0, new int[3] { 1, 3, 5 }, "b760m-ds3h-ax-ddr4");
		}
		if (chip == Fusion2Chip.It5711 && deviceNum == 0 && string.Equals(board?.Trim(), "B850M FORCE", StringComparison.OrdinalIgnoreCase))
		{
			return new Fusion2Layout(chip, 0, new int[1] { 4 }, new Fusion2DirectChannel[3]
			{
				new Fusion2DirectChannel(0, 5, 88, 1, 0, 256, 60, Onboard: false, "ARGB_V2_1"),
				new Fusion2DirectChannel(1, 6, 89, 2, 1, 256, 60, Onboard: false, "ARGB_V2_2"),
				new Fusion2DirectChannel(2, 7, 98, 8, 2, 256, 60, Onboard: false, "ARGB_V2_3")
			}, Array.Empty<Fusion2DirectChannel>(), 0, 0, new int[4] { 4, 5, 6, 7 }, "b850m-force");
		}
		return For(chip, deviceNum, fwId, fwRev);
	}

	public static Fusion2Layout For(Fusion2Chip chip, int deviceNum, byte fwId, byte fwRev)
	{
		int streamLeds = 60;
		switch (chip)
		{
		case Fusion2Chip.It8297:
		case Fusion2Chip.It5702:
			if (deviceNum == 0)
			{
				return new Fusion2Layout(chip, 0, new int[6] { 0, 1, 2, 3, 4, 7 }, new Fusion2DirectChannel[2]
				{
					new Fusion2DirectChannel(0, 5, 88, 1, 0, 1024, streamLeds, Onboard: false, "D_LED1"),
					new Fusion2DirectChannel(1, 6, 89, 2, 1, 1024, streamLeds, Onboard: false, "D_LED2")
				}, Array.Empty<Fusion2DirectChannel>(), 0, 0);
			}
			return new Fusion2Layout(chip, deviceNum, new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 }, Array.Empty<Fusion2DirectChannel>(), Array.Empty<Fusion2DirectChannel>(), 0, 0);
		case Fusion2Chip.It82950:
			if (deviceNum == 0)
			{
				return new Fusion2Layout(chip, 0, Array.Empty<int>(), new Fusion2DirectChannel[2]
				{
					new Fusion2DirectChannel(0, 2, 88, 1, 0, 256, streamLeds, Onboard: false, "ARGB_V2_1"),
					new Fusion2DirectChannel(1, 3, 89, 2, 1, 256, streamLeds, Onboard: false, "ARGB_V2_2")
				}, Array.Empty<Fusion2DirectChannel>(), 0, 0);
			}
			return new Fusion2Layout(chip, deviceNum, new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 }, Array.Empty<Fusion2DirectChannel>(), Array.Empty<Fusion2DirectChannel>(), 0, 0);
		default:
		{
			if (deviceNum != 0)
			{
				return new Fusion2Layout(chip, deviceNum, new int[8] { 0, 1, 2, 3, 4, 8, 9, 10 }, Array.Empty<Fusion2DirectChannel>(), Array.Empty<Fusion2DirectChannel>(), 0, 0);
			}
			(int Idx9, int Idx10) tuple = OnboardLengths(fwId, fwRev);
			int item = tuple.Idx9;
			int item2 = tuple.Idx10;
			List<int> list = new List<int> { 0, 1, 2, 3, 4 };
			List<Fusion2DirectChannel> list2 = new List<Fusion2DirectChannel>();
			if (item > 0)
			{
				list2.Add(new Fusion2DirectChannel(4, 9, 100, 32, 4, item, item, Onboard: true, "LED10"));
			}
			else
			{
				list.Add(9);
			}
			if (item2 > 0)
			{
				list2.Add(new Fusion2DirectChannel(5, 10, 101, 64, 5, item2, item2, Onboard: true, "LED11"));
			}
			else
			{
				list.Add(10);
			}
			return new Fusion2Layout(chip, 0, list.ToArray(), new Fusion2DirectChannel[4]
			{
				new Fusion2DirectChannel(0, 5, 88, 1, 0, 256, streamLeds, Onboard: false, "ARGB_V2_1"),
				new Fusion2DirectChannel(1, 6, 89, 2, 1, 256, streamLeds, Onboard: false, "ARGB_V2_2"),
				new Fusion2DirectChannel(2, 7, 98, 8, 2, 256, streamLeds, Onboard: false, "ARGB_V2_3"),
				new Fusion2DirectChannel(3, 8, 99, 16, 3, 256, streamLeds, Onboard: false, "ARGB_V2_4")
			}, list2.ToArray(), item, item2);
		}
		}
	}

	public static (int Idx9, int Idx10) OnboardLengths(byte fwId, byte fwRev)
	{
		switch (fwId)
		{
		case 0:
			return (Idx9: 27, Idx10: 2);
		case 2:
			return (Idx9: 14, Idx10: 6);
		case 3:
		case 8:
			return (Idx9: 13, Idx10: 0);
		case 5:
			return (Idx9: 26, Idx10: 18);
		case 6:
		case 9:
			return (Idx9: 12, Idx10: 0);
		case 12:
			if ((fwRev == 6 || fwRev == 8) ? true : false)
			{
				return (Idx9: 26, Idx10: 18);
			}
			break;
		}
		return (Idx9: 0, Idx10: 0);
	}
}
