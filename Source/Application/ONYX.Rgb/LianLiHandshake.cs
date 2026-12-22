using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct LianLiHandshake(int FanRpm, int PumpRpm, bool TempValid, float CoolantC)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ox());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OY());
		builder.Append(FanRpm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oy());
		builder.Append(PumpRpm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OZ());
		builder.Append(TempValid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Oz());
		builder.Append(CoolantC.ToString());
		return true;
	}
}
