using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct LeverWrite(LeverSeat Seat, LeverSet Actual, string Why, bool AmdShapeReadBack = false, MeasurementFailure Failure = default(MeasurementFailure), double? AmdClockCeilingMhz = null, double AmdClockToleranceMhz = 0.0)
{
	internal static LeverWrite Refused(LeverSet current, string why)
	{
		return new LeverWrite(LeverSeat.Refused, current, why);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRh());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRI());
		builder.Append(Seat.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRi());
		builder.Append(Actual.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
		builder.Append((object?)Why);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRJ());
		builder.Append(AmdShapeReadBack.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
		builder.Append(Failure.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRK());
		builder.Append(AmdClockCeilingMhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRk());
		builder.Append(AmdClockToleranceMhz.ToString());
		return true;
	}
}
