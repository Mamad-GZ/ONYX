using System;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbPowerTrans(RgbPowerFx Kind, double StartT, double Dur, bool On)
{
	public double Progress(double t)
	{
		if (!(Dur <= 0.0))
		{
			return Math.Clamp((t - StartT) / Dur, 0.0, 1.0);
		}
		return 1.0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lL());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
		builder.Append(Kind.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lM());
		builder.Append(StartT.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lm());
		builder.Append(Dur.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lN());
		builder.Append(On.ToString());
		return true;
	}
}
