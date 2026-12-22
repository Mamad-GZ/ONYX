using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

public sealed record PartnerSensorReading
{
	[JsonPropertyName("sensor_id")]
	public string SensorId { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("hardware_id")]
	public string HardwareId { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("name")]
	public string Name { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("kind")]
	public string Kind { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("unit")]
	public string Unit { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("value")]
	public double? Value { get; init; }

	[JsonPropertyName("available")]
	public bool Available { get; init; }

	[JsonPropertyName("physical_core")]
	public int? PhysicalCore { get; init; }

	[JsonPropertyName("core_type")]
	public string? CoreType { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("scope")]
	public string Scope { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO();


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cI());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJ());
		builder.Append((object?)SensorId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cj());
		builder.Append((object?)HardwareId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
		builder.Append((object?)Kind);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cL());
		builder.Append((object?)Unit);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
		builder.Append(Value.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cM());
		builder.Append(Available.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cm());
		builder.Append(PhysicalCore.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cN());
		builder.Append((object?)CoreType);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cn());
		builder.Append((object?)Scope);
		return true;
	}
}
