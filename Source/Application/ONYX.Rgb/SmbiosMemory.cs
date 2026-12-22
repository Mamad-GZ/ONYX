using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record SmbiosMemory(string Locator, string Manufacturer, string PartNumber, int MemoryType, int FormFactor = 0)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ld());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LE());
		builder.Append((object?)Locator);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Le());
		builder.Append((object?)Manufacturer);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LF());
		builder.Append((object?)PartNumber);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lf());
		builder.Append(MemoryType.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LG());
		builder.Append(FormFactor.ToString());
		return true;
	}
}
