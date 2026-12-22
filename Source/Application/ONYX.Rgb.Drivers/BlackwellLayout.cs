using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed record BlackwellLayout(string Id, string[] UiZones, int[] HwZones, int[] HwToUi, bool HasWave, bool HasDazzle, bool HasClaws, int ExtraOffset, bool NoDirect)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ql());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qM());
		builder.Append(UiZones);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qm());
		builder.Append(HwZones);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qN());
		builder.Append(HwToUi);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qn());
		builder.Append(HasWave.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qO());
		builder.Append(HasDazzle.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qo());
		builder.Append(HasClaws.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qP());
		builder.Append(ExtraOffset.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qp());
		builder.Append(NoDirect.ToString());
		return true;
	}
}
