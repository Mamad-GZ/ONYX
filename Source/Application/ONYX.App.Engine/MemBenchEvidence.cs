using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record MemBenchEvidence([property: JsonPropertyName("RequestedOffsetKhz")] int RequestedOffsetKhz, [property: JsonPropertyName("SeatedOffsetKhz")] int? SeatedOffsetKhz, [property: JsonPropertyName("Seconds")] int Seconds, [property: JsonPropertyName("Phase")] string Phase, [property: JsonPropertyName("TargetAdapter")] string TargetAdapter, [property: JsonPropertyName("StartedUtc")] DateTimeOffset StartedUtc, [property: JsonPropertyName("EndedUtc")] DateTimeOffset EndedUtc, [property: JsonPropertyName("Samples")] MemBenchSample[] Samples, [property: JsonPropertyName("Truncated")] bool Truncated = false)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ere());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRq());
		builder.Append((object?)TargetAdapter);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erg());
		builder.Append(StartedUtc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erH());
		builder.Append(EndedUtc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRR());
		builder.Append(Samples);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erh());
		builder.Append(Truncated.ToString());
		return true;
	}
}
