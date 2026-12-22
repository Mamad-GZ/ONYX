using System;
using System.Linq;
using System.Text.Json.Serialization;

namespace ONYX.Shared;

public sealed record PartnerSensorSnapshot
{
	[JsonPropertyName("captured_at")]
	public string CapturedAt { get; init; } = "";

	[JsonPropertyName("age_ms")]
	public int AgeMs { get; init; } = -1;

	[JsonPropertyName("cpu_model")]
	public string CpuModel { get; init; } = "";

	[JsonPropertyName("gpu_model")]
	public string GpuModel { get; init; } = "";

	[JsonPropertyName("sensors")]
	public PartnerSensorReading[] Sensors { get; init; } = Array.Empty<PartnerSensorReading>();

	public const int MaxSensors = 128;

	public const int MaxFreshAgeMs = 15000;

	public const int DemandWindowMs = 15000;

	public PartnerSensorSnapshot AtAge(int ageMs)
	{
		return this with
		{
			AgeMs = ageMs,
			Sensors = Sensors.Select((PartnerSensorReading s) => (ageMs >= 0 && ageMs <= 15000) ? s with { } : s with
			{
				Available = false,
				Value = null
			}).ToArray()
		};
	}

	public static bool DemandActive(long requestedAt, long now)
	{
		if (requestedAt >= 0 && now >= requestedAt)
		{
			return now - requestedAt <= 15000;
		}
		return false;
	}
}
