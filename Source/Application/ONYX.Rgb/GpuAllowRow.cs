using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record GpuAllowRow(GpuQuad Quad, GpuBusType Bus, byte Addr7, RgbFamily Family, string Variant, string Layout, int WriteLen, int Order, string Name)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dG());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dg());
		builder.Append(Quad.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dH());
		builder.Append(Bus.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dh());
		builder.Append(Addr7.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dI());
		builder.Append(Family.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.di());
		builder.Append((object?)Variant);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJ());
		builder.Append((object?)Layout);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dj());
		builder.Append(WriteLen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dK());
		builder.Append(Order.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		return true;
	}
}
