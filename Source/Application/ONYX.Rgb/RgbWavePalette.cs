using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbWavePalette(int Count, Rgb8 C0, Rgb8 C1, Rgb8 C2, Rgb8 C3, bool Reverse)
{
	public Rgb8 At(int index)
	{
		return index switch
		{
			0 => C0, 
			1 => C1, 
			2 => C2, 
			3 => C3, 
			_ => throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iw()), 
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IX());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ix());
		builder.Append(Count.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IY());
		builder.Append(C0.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iy());
		builder.Append(C1.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IZ());
		builder.Append(C2.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iz());
		builder.Append(C3.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iA());
		builder.Append(Reverse.ToString());
		return true;
	}
}
