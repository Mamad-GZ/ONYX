using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal readonly record struct AudioSnapshot(bool Ok, string Error, List<int> Pids, int FlowFailures, int SessionFailures, int DeadEndpoints, string Diag)
{
	public string BlockingDevice { get; init; } = string.Empty;


	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drq());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
		builder.Append(Ok.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
		builder.Append((object?)Error);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drr());
		builder.Append(Pids);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrS());
		builder.Append(FlowFailures.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drs());
		builder.Append(SessionFailures.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrT());
		builder.Append(DeadEndpoints.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drt());
		builder.Append((object?)Diag);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrU());
		builder.Append((object?)BlockingDevice);
		return true;
	}
}
