using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record MemBenchContext([property: JsonPropertyName("RequestedOffsetKhz")] int RequestedOffsetKhz, [property: JsonPropertyName("SeatedOffsetKhz")] int? SeatedOffsetKhz, [property: JsonPropertyName("Seconds")] int Seconds, [property: JsonPropertyName("Phase")] string Phase, [property: JsonPropertyName("Evidence")] MemBenchEvidence? Evidence = null, [property: JsonPropertyName("RequestedLevers")] string RequestedLevers = "")
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erl());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erF());
		builder.Append(RequestedOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erf());
		builder.Append(SeatedOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
		builder.Append(Seconds.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erG());
		builder.Append((object?)Phase);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
		builder.Append(Evidence);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erm());
		builder.Append((object?)RequestedLevers);
		return true;
	}
}
