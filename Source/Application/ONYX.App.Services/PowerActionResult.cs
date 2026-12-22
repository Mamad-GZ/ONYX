using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed record PowerActionResult(bool Ok, bool InProgress, string ErrorCode, string ErrorMessage)
{
	public static PowerActionResult Success()
	{
		return new PowerActionResult(Ok: true, InProgress: false, string.Empty, string.Empty);
	}

	public static PowerActionResult Progressing()
	{
		return new PowerActionResult(Ok: true, InProgress: true, string.Empty, string.Empty);
	}

	public static PowerActionResult Fail(string code, string message)
	{
		return new PowerActionResult(Ok: false, InProgress: false, code, message);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFK());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
		builder.Append(Ok.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFk());
		builder.Append(InProgress.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFL());
		builder.Append((object?)ErrorCode);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EFl());
		builder.Append((object?)ErrorMessage);
		return true;
	}
}
