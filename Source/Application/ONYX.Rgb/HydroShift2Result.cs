using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record HydroShift2Result(string? Error, string? Firmware, string ServiceState, string? RecoveryError = null, bool PendingRecovery = false, int Backlight = -1)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ma());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mB());
		builder.Append((object?)Error);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mb());
		builder.Append((object?)Firmware);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mC());
		builder.Append((object?)ServiceState);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mc());
		builder.Append((object?)RecoveryError);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mD());
		builder.Append(PendingRecovery.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.md());
		builder.Append(Backlight.ToString());
		return true;
	}
}
