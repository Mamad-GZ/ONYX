using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

public sealed record PartnerSensorSnapshot
{
	[JsonPropertyName("captured_at")]
	public string CapturedAt { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("age_ms")]
	public int AgeMs { get; init; } = -1;


	[JsonPropertyName("cpu_model")]
	public string CpuModel { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("gpu_model")]
	public string GpuModel { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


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
			Sensors = Sensors.Select((PartnerSensorReading s) => (ageMs < 0 || ageMs > 15000) ? s with
			{
				Available = false,
				Value = null
			} : s with { }).ToArray()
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

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.co());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cP());
		builder.Append((object?)CapturedAt);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cp());
		builder.Append(AgeMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQ());
		builder.Append((object?)CpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cq());
		builder.Append((object?)GpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cR());
		builder.Append(Sensors);
		return true;
	}

	[CompilerGenerated]
	private PartnerSensorSnapshot(PartnerSensorSnapshot original)
	{
		CapturedAt = original.CapturedAt;
		AgeMs = original.AgeMs;
		CpuModel = original.CpuModel;
		GpuModel = original.GpuModel;
		Sensors = original.Sensors;
	}

	public PartnerSensorSnapshot()
	{
	}
}
