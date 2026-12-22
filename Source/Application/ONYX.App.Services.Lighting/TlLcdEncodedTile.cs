using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed record TlLcdEncodedTile(string Id, string Path, string Type, string Thumb, int Frames)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyT());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyt());
		builder.Append((object?)Path);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyU());
		builder.Append((object?)Type);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eyu());
		builder.Append((object?)Thumb);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyV());
		builder.Append(Frames.ToString());
		return true;
	}
}
