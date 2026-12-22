using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record SubmitSpecsRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("cpu_model")] string CpuModel, [property: JsonPropertyName("gpu_model")] string GpuModel, [property: JsonPropertyName("windows_version")] string WindowsVersion, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("motherboard_summary")] string MotherboardSummary, [property: JsonPropertyName("bios_summary")] string BiosSummary, [property: JsonPropertyName("ram_summary")] string RamSummary, [property: JsonPropertyName("storage_summary")] string StorageSummary, [property: JsonPropertyName("hardware_json")] string HardwareJson) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSV());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fWx());
		builder.Append((object?)Action);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdO());
		builder.Append((object?)DeviceUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSi());
		builder.Append((object?)DeviceToken);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQ());
		builder.Append((object?)CpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cq());
		builder.Append((object?)GpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSv());
		builder.Append((object?)WindowsVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
		builder.Append((object?)AppVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSW());
		builder.Append((object?)MotherboardSummary);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSw());
		builder.Append((object?)BiosSummary);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSX());
		builder.Append((object?)RamSummary);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSx());
		builder.Append((object?)StorageSummary);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSY());
		builder.Append((object?)HardwareJson);
		return true;
	}
}
