using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbZone(RgbGroup Group, RgbZoneKind Kind, int Index, int LedCount)
{
	public int MaxLeds { get; init; } = 0;


	internal double? FreeWaveStepDegrees { get; init; } = null;


	internal bool PreserveFreeWaveHue { get; init; } = false;


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Io());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IP());
		builder.Append(Group.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
		builder.Append(Kind.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eg());
		builder.Append(Index.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ip());
		builder.Append(LedCount.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IQ());
		builder.Append(MaxLeds.ToString());
		return true;
	}
}
