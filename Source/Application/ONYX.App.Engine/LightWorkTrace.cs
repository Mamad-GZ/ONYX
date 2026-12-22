using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed record LightWorkTrace([property: JsonPropertyName("Version")] int Version, [property: JsonPropertyName("Workload")] string Workload, [property: JsonPropertyName("Adapter")] string Adapter, [property: JsonPropertyName("VendorId")] uint VendorId, [property: JsonPropertyName("DeviceId")] uint DeviceId, [property: JsonPropertyName("SubSystemId")] uint SubSystemId, [property: JsonPropertyName("AdapterLuid")] long AdapterLuid, [property: JsonPropertyName("StartedTick")] long StartedTick, [property: JsonPropertyName("EndedTick")] long EndedTick, [property: JsonPropertyName("Seconds")] double Seconds)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRX());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKT());
		builder.Append(Version.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRx());
		builder.Append((object?)Workload);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRY());
		builder.Append((object?)Adapter);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dy());
		builder.Append(VendorId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRy());
		builder.Append(DeviceId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRZ());
		builder.Append(SubSystemId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRz());
		builder.Append(AdapterLuid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erA());
		builder.Append(StartedTick.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.era());
		builder.Append(EndedTick.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erB());
		builder.Append(Seconds.ToString());
		return true;
	}
}
