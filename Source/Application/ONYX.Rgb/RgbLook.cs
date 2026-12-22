using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbLook(FreeFx Fx, Rgb8 Color, int Bright, int Speed, bool Rainbow = false)
{
	internal bool UsesRainbow
	{
		get
		{
			if (!Rainbow)
			{
				return false;
			}
			switch (Fx)
			{
			case FreeFx.Breath:
			case FreeFx.Music:
			case FreeFx.Fill:
			case FreeFx.SoftWave:
			case FreeFx.Comet:
			case FreeFx.Twinkle:
			case FreeFx.Heartbeat:
				return true;
			default:
				return false;
			}
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ka());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KB());
		builder.Append(Fx.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ib());
		builder.Append(Color.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ic());
		builder.Append(Bright.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
		builder.Append(Speed.ToString());
		if (Rainbow)
		{
			builder.Append(", Rainbow = ");
			builder.Append(Rainbow.ToString());
		}
		return true;
	}
}
