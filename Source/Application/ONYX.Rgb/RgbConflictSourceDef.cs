using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbConflictSourceDef(string Id, string BannerName, IReadOnlyList<string> Processes, IReadOnlyList<string> Services, IReadOnlyList<RgbFamily> Families, bool OpenRgbPort, int CloseId)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hv());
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
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HW());
		builder.Append((object?)BannerName);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hw());
		builder.Append(Processes);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HX());
		builder.Append(Services);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hx());
		builder.Append(Families);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HY());
		builder.Append(OpenRgbPort.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Hy());
		builder.Append(CloseId.ToString());
		return true;
	}
}
