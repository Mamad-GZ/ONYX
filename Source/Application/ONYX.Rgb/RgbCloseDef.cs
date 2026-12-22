using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbCloseDef(int Id, string SourceId, IReadOnlyList<string> Services, IReadOnlyList<string> Processes, IReadOnlyList<string>? ServiceImages = null, string? VendorFolder = null, IReadOnlyList<string>? FlashGuard = null, bool ClientsFirst = false)
{
	public IReadOnlyList<string> AllowedServiceImages => ServiceImages ?? Processes;

	public IReadOnlyList<string> FlashNames => FlashGuard ?? Array.Empty<string>();

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HZ());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append(Id.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hz());
		builder.Append((object?)SourceId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HX());
		builder.Append(Services);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hw());
		builder.Append(Processes);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hA());
		builder.Append(ServiceImages);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ha());
		builder.Append((object?)VendorFolder);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hB());
		builder.Append(FlashGuard);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hb());
		builder.Append(ClientsFirst.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hC());
		builder.Append(AllowedServiceImages);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hc());
		builder.Append(FlashNames);
		return true;
	}
}
