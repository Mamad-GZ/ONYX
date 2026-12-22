using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record ClientTelemetryPayload([property: JsonPropertyName("timezone")] string? Timezone, [property: JsonPropertyName("timezone_windows")] string? TimezoneWindows, [property: JsonPropertyName("utc_offset_minutes")] int UtcOffsetMinutes, [property: JsonPropertyName("clock_unix_ms")] long ClockUnixMs, [property: JsonPropertyName("language")] string? Language)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaw());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaX());
		builder.Append((object?)Timezone);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eax());
		builder.Append((object?)TimezoneWindows);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaY());
		builder.Append(UtcOffsetMinutes.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eay());
		builder.Append(ClockUnixMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaZ());
		builder.Append((object?)Language);
		return true;
	}
}
