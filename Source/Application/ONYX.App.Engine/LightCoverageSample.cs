using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record LightCoverageSample([property: JsonPropertyName("t0")] long ReadStartTick, [property: JsonPropertyName("t1")] long ReadEndTick, [property: JsonPropertyName("mhz")] float? Mhz, [property: JsonPropertyName("mv")] float? Mv, [property: JsonPropertyName("load")] float? LoadPct, [property: JsonPropertyName("w")] float? Watt, [property: JsonPropertyName("edge")] float? EdgeC, [property: JsonPropertyName("hot")] float? HotC)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRL());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRl());
		builder.Append(ReadStartTick.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRM());
		builder.Append(ReadEndTick.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRm());
		builder.Append(Mhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRN());
		builder.Append(Mv.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRn());
		builder.Append(LoadPct.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRO());
		builder.Append(Watt.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
		builder.Append(EdgeC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRP());
		builder.Append(HotC.ToString());
		return true;
	}
}
