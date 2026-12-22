using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct MemBenchSample([property: JsonPropertyName("ElapsedMs")] long ElapsedMs, [property: JsonPropertyName("ReadMs")] long ReadMs, [property: JsonPropertyName("MemMhz")] float? MemMhz, [property: JsonPropertyName("GpuLoadPct")] float? GpuLoadPct, [property: JsonPropertyName("PowerW")] float? PowerW, [property: JsonPropertyName("EdgeC")] float? EdgeC, [property: JsonPropertyName("HotspotC")] float? HotspotC, [property: JsonPropertyName("MemC")] float? MemC)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erI());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eri());
		builder.Append(ElapsedMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erJ());
		builder.Append(ReadMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erj());
		builder.Append(MemMhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erK());
		builder.Append(GpuLoadPct.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mj());
		builder.Append(PowerW.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRo());
		builder.Append(EdgeC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erk());
		builder.Append(HotspotC.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
		builder.Append(MemC.ToString());
		return true;
	}
}
