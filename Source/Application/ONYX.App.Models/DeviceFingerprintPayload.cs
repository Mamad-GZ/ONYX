using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed record DeviceFingerprintPayload([property: JsonPropertyName("fp_version")] int Version, [property: JsonPropertyName("smbios_uuid")] string SmbiosUuid, [property: JsonPropertyName("system_serial")] string SystemSerial, [property: JsonPropertyName("baseboard_serial")] string BaseboardSerial, [property: JsonPropertyName("cpu_id")] string CpuId, [property: JsonPropertyName("disk_serials")] List<string> DiskSerials, [property: JsonPropertyName("mac_addresses")] List<string> MacAddresses)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBH());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBh());
		builder.Append((object?)SmbiosUuid);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBI());
		builder.Append((object?)SystemSerial);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBi());
		builder.Append((object?)BaseboardSerial);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBJ());
		builder.Append((object?)CpuId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBj());
		builder.Append(DiskSerials);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBK());
		builder.Append(MacAddresses);
		return true;
	}
}
