using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record RtssInfo(uint Version, int OsdSlots, string[] Owners, RtssApp[] Apps)
{
	public string VersionText
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Version >> 16);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
			defaultInterpolatedStringHandler.AppendFormatted(Version & 0xFFFFu);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKs());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKt());
		builder.Append(OsdSlots.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKU());
		builder.Append(Owners);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKu());
		builder.Append(Apps);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKV());
		builder.Append((object?)VersionText);
		return true;
	}
}
