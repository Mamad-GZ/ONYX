using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed record SapphireV3Snapshot(byte External, byte Mode, byte Speed11, byte Speed13, byte Speed15, byte Speed16, byte R, byte G, byte B)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rh());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RI());
		builder.Append(External.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mk());
		builder.Append(Mode.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ri());
		builder.Append(Speed11.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RJ());
		builder.Append(Speed13.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rj());
		builder.Append(Speed15.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RK());
		builder.Append(Speed16.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rk());
		builder.Append(R.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fi());
		builder.Append(G.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJ());
		builder.Append(B.ToString());
		return true;
	}
}
