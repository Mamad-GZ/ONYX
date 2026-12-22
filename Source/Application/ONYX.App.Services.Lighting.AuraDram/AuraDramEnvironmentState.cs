using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed record AuraDramEnvironmentState(string? Error, string? Owner, string SdkVersion = "", string ServiceIdentity = "")
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzD());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mB());
		builder.Append((object?)Error);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ezd());
		builder.Append((object?)Owner);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzE());
		builder.Append((object?)SdkVersion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eze());
		builder.Append((object?)ServiceIdentity);
		return true;
	}
}
