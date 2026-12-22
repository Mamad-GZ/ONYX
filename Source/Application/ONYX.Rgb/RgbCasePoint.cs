using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbCasePoint(double X, double Y, int K, RgbGroup Group, double U = 0.0)
{
	public RgbFxPoint Fx => new RgbFxPoint(X, Y, K, U);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LO());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lo());
		builder.Append(X.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LP());
		builder.Append(Y.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lp());
		builder.Append(K.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LQ());
		builder.Append(Group.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lq());
		builder.Append(U.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LR());
		builder.Append(Fx.ToString());
		return true;
	}
}
