using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record LightCoverageEvidence([property: JsonPropertyName("Trace")] LightWorkTrace Trace, [property: JsonPropertyName("TargetAdapter")] string TargetAdapter, [property: JsonPropertyName("Samples")] LightCoverageSample[] Samples)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRp());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRQ());
		builder.Append(Trace);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRq());
		builder.Append((object?)TargetAdapter);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRR());
		builder.Append(Samples);
		return true;
	}
}
