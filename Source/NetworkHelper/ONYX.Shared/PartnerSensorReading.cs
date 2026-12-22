using System.Text.Json.Serialization;

namespace ONYX.Shared;

public sealed record PartnerSensorReading
{
	[JsonPropertyName("sensor_id")]
	public string SensorId { get; init; } = "";

	[JsonPropertyName("hardware_id")]
	public string HardwareId { get; init; } = "";

	[JsonPropertyName("name")]
	public string Name { get; init; } = "";

	[JsonPropertyName("kind")]
	public string Kind { get; init; } = "";

	[JsonPropertyName("unit")]
	public string Unit { get; init; } = "";

	[JsonPropertyName("value")]
	public double? Value { get; init; }

	[JsonPropertyName("available")]
	public bool Available { get; init; }

	[JsonPropertyName("physical_core")]
	public int? PhysicalCore { get; init; }

	[JsonPropertyName("core_type")]
	public string? CoreType { get; init; } = "unknown";

	[JsonPropertyName("scope")]
	public string Scope { get; init; } = "other";
}
