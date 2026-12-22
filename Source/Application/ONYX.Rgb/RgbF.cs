using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbF(double R, double G, double B)
{
	public static RgbF From(Rgb8 c)
	{
		return new RgbF((int)c.R, (int)c.G, (int)c.B);
	}

	public Rgb8 ToRgb8()
	{
		return new Rgb8(RgbMath.ClampByte(R), RgbMath.ClampByte(G), RgbMath.ClampByte(B));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lr());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fI());
		builder.Append(R.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fi());
		builder.Append(G.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fJ());
		builder.Append(B.ToString());
		return true;
	}
}
