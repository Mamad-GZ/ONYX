using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbPremIntent(string Id, string Motion, Rgb8[] Palette, int Speed, FxDir Dir, PremStyle Style, int Bright)
{
	public PremiumDef? Def { get; init; }

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.id());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fq());
		builder.Append((object?)Motion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iE());
		builder.Append(Palette);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
		builder.Append(Speed.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ie());
		builder.Append(Dir.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iF());
		builder.Append(Style.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ic());
		builder.Append(Bright.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.@if());
		builder.Append(Def);
		return true;
	}
}
