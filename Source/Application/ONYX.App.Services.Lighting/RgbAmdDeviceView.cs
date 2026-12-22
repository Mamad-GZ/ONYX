using System.Runtime.CompilerServices;
using System.Text;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed record RgbAmdDeviceView(string Id, string Name, string Brand, RgbFamily Family, string State, string Anim, bool MultiLed, string? YieldSource, int Fps = 0, string? Issue = null, string? ControlSource = null, string? SourceStatus = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWh());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWI());
		builder.Append((object?)Brand);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dI());
		builder.Append(Family.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mn());
		builder.Append((object?)State);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWi());
		builder.Append((object?)Anim);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWJ());
		builder.Append(MultiLed.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWj());
		builder.Append((object?)YieldSource);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EKO());
		builder.Append(Fps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWK());
		builder.Append((object?)Issue);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWk());
		builder.Append((object?)ControlSource);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWL());
		builder.Append((object?)SourceStatus);
		return true;
	}
}
