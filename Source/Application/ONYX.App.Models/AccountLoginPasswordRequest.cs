using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record AccountLoginPasswordRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("phone")] string Phone, [property: JsonPropertyName("password")] string Password, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_name")] string DeviceName, [property: JsonPropertyName("cpu_model")] string CpuModel, [property: JsonPropertyName("gpu_model")] string GpuModel, [property: JsonPropertyName("os_version")] string OsVersion, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("steps")] string Steps) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSF());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ftx());
		builder.Append((object?)Phone);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSf());
		builder.Append((object?)Password);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EdO());
		builder.Append((object?)DeviceUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSG());
		builder.Append((object?)DeviceName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQ());
		builder.Append((object?)CpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cq());
		builder.Append((object?)GpuModel);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSg());
		builder.Append((object?)OsVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
		builder.Append((object?)AppVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSH());
		builder.Append((object?)Steps);
		return true;
	}
}
