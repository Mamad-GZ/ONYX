using System;

namespace ONYX.Rgb;

public sealed class RgbDriverContext
{
	public IRgbClock Clock { get; init; } = SystemRgbClock.Instance;


	public RgbHostKind Host { get; init; }

	public HoldGate Hold { get; init; }

	public Func<bool>? GpuDeferred { get; init; }

	public Func<bool>? RamDetectionAllowed { get; init; }

	public Func<string, bool, bool>? CorsairOwnershipAllowed { get; init; }

	public Func<string, int, int>? ArgbLeds { get; init; }

	public Func<string, string, string?>? DevOpt { get; init; }

	public bool CanDetectRam()
	{
		try
		{
			return RamDetectionAllowed?.Invoke() ?? true;
		}
		catch
		{
			return false;
		}
	}

	public string? OptFor(string deviceId, string opt)
	{
		try
		{
			return DevOpt?.Invoke(deviceId, opt);
		}
		catch
		{
			return null;
		}
	}

	public int ArgbLedsFor(string deviceId, int header, int max)
	{
		int num = 0;
		try
		{
			num = ArgbLeds?.Invoke(deviceId, header) ?? 0;
		}
		catch
		{
			num = 0;
		}
		return Math.Clamp((num > 0) ? num : 60, 1, Math.Max(1, max));
	}
}
