using System;

namespace ONYX.Rgb.Drivers;

internal static class AsusGpu
{
	public const long DetectionRevision = long.MinValue;

	public static RgbClass ClassOf(GpuAllowRow row)
	{
		if (row.Bus != GpuBusType.Amd)
		{
			return RgbClass.GpuNv;
		}
		return RgbClass.GpuAmd;
	}

	public static RgbBusKind BusOf(GpuAllowRow row)
	{
		if (row.Bus != GpuBusType.Amd)
		{
			return RgbBusKind.NvI2c;
		}
		return RgbBusKind.AdlI2c;
	}

	public static int BrightByte(int pct)
	{
		return RgbMath.RoundHalfUp((double)(Math.Clamp(pct, 0, 100) * 255) / 100.0);
	}

	public static Rgb8 Scale(Rgb8 c, int pct)
	{
		int num = BrightByte(pct);
		return new Rgb8((byte)((c.R * num + 127) / 255), (byte)((c.G * num + 127) / 255), (byte)((c.B * num + 127) / 255));
	}

	public static string SafeName(string? name, string fallback)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return fallback;
		}
		char[] array = new char[Math.Min(name.Length, 64)];
		for (int i = 0; i < array.Length; i++)
		{
			char c = name[i];
			array[i] = ((c >= ' ' && c <= '~') ? c : '?');
		}
		string text = new string(array).Trim();
		if (text.Length != 0)
		{
			return text;
		}
		return fallback;
	}

	public static bool Usable(IRgbPortControl port)
	{
		DeviceHealthState health = port.Health;
		if ((uint)(health - 1) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static bool BoundWithPolicy(GpuI2cTarget target, GpuRegisterPolicy expected)
	{
		return target.Endpoint.Policy == expected;
	}

	public static void FailClosed(GpuI2cTarget target, TxResult reason, string detail)
	{
		target.Endpoint.Health.Fail(reason, detail);
	}

	public static bool TryLeading(RgbHwIntent[] hw, out RgbHwIntent lead)
	{
		for (int i = 0; i < hw.Length; i++)
		{
			RgbHwIntent rgbHwIntent = hw[i];
			if (rgbHwIntent.Mode != HwMode.Off)
			{
				lead = rgbHwIntent;
				return true;
			}
		}
		lead = default;
		return false;
	}
}
