using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbHwIntent(HwMode Mode, Rgb8 Color, int Speed, int Bright)
{
	public RgbWavePalette? Wave { get; init; } = null;


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ia());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iB());
		builder.Append(Mode.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ib());
		builder.Append(Color.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
		builder.Append(Speed.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ic());
		builder.Append(Bright.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iD());
		builder.Append(Wave.ToString());
		return true;
	}
}
