using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record HealthEventRequest([property: JsonPropertyName("action")] string Action, [property: JsonPropertyName("device_uuid")] string DeviceUuid, [property: JsonPropertyName("device_token")] string DeviceToken, [property: JsonPropertyName("app_version")] string AppVersion, [property: JsonPropertyName("event_type")] string EventType, [property: JsonPropertyName("severity")] string Severity, [property: JsonPropertyName("local_time")] string LocalTime, [property: JsonPropertyName("value")] double Value, [property: JsonPropertyName("top_cpu_process")] string TopCpuProcess, [property: JsonPropertyName("top_cpu_percent")] int TopCpuPercent, [property: JsonPropertyName("cpu_temp_c")] string CpuTempC, [property: JsonPropertyName("gpu_temp_c")] string GpuTempC, [property: JsonPropertyName("ram_used_gb")] int RamUsedGb, [property: JsonPropertyName("ram_total_gb")] int RamTotalGb, [property: JsonPropertyName("disk_letter")] string DiskLetter, [property: JsonPropertyName("disk_free_gb")] int DiskFreeGb, [property: JsonPropertyName("test")] int Test = 0, [property: JsonPropertyName("cooldown_minutes")] int CooldownMinutes = 0) : IHasAction
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsu());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frU());
		builder.Append((object?)AppVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsV());
		builder.Append((object?)EventType);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsv());
		builder.Append((object?)Severity);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsW());
		builder.Append((object?)LocalTime);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
		builder.Append(Value.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsw());
		builder.Append((object?)TopCpuProcess);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsX());
		builder.Append(TopCpuPercent.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fve());
		builder.Append((object?)CpuTempC);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvF());
		builder.Append((object?)GpuTempC);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXG());
		builder.Append(RamUsedGb.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXg());
		builder.Append(RamTotalGb.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsx());
		builder.Append((object?)DiskLetter);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsY());
		builder.Append(DiskFreeGb.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gsy());
		builder.Append(Test.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GsZ());
		builder.Append(CooldownMinutes.ToString());
		return true;
	}
}
