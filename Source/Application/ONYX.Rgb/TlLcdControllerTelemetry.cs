using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record TlLcdControllerTelemetry([property: JsonPropertyName("id")] string ControllerId, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("fans")] List<TlLcdControllerFanReading> Fans, [property: JsonPropertyName("sample_at_ms")] long SampleAtMs, [property: JsonPropertyName("state")] string State = "ok", [property: JsonPropertyName("error")] string? Error = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ql());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QH());
		builder.Append((object?)ControllerId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iH());
		builder.Append(Fans);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qi());
		builder.Append(SampleAtMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
		builder.Append((object?)State);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
		builder.Append((object?)Error);
		return true;
	}
}
