using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record TlLcdTelemetry([property: JsonPropertyName("controller_id")] string? ControllerId, [property: JsonPropertyName("controller_name")] string? ControllerName, [property: JsonPropertyName("rpm")] int? Rpm, [property: JsonPropertyName("sample_at_ms")] long SampleAtMs, [property: JsonPropertyName("association")] string? Association)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qg());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qh());
		builder.Append((object?)ControllerName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QI());
		builder.Append(Rpm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qi());
		builder.Append(SampleAtMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QJ());
		builder.Append((object?)Association);
		return true;
	}
}
