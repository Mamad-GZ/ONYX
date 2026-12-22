using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct HidCandidate(string Path, ushort Vid, ushort Pid, int Interface, ushort UsagePage, ushort Usage, int InputLen, int OutputLen, int FeatureLen, string ContainerId, string Serial)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ff());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FG());
		builder.Append((object?)Path);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fg());
		builder.Append(Vid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FH());
		builder.Append(Pid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fh());
		builder.Append(Interface.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FI());
		builder.Append(UsagePage.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fi());
		builder.Append(Usage.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FJ());
		builder.Append(InputLen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fj());
		builder.Append(OutputLen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FK());
		builder.Append(FeatureLen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fk());
		builder.Append((object?)ContainerId);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FL());
		builder.Append((object?)Serial);
		return true;
	}
}
