using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct HidFeatureBackendTiming(long LockWaitUs, long PreparationUs, long NativeUs, long TotalUs, bool? NativeCalled, int? Win32Error, string IoMode = "unknown", string Completion = "unknown")
{
	public static readonly HidFeatureBackendTiming Unknown = new HidFeatureBackendTiming(-1L, -1L, -1L, -1L, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());

	public static readonly HidFeatureBackendTiming NotCalled = new HidFeatureBackendTiming(-1L, -1L, -1L, -1L, false, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ew());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EX());
		builder.Append(LockWaitUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ex());
		builder.Append(PreparationUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EY());
		builder.Append(NativeUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ey());
		builder.Append(TotalUs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZ());
		builder.Append(NativeCalled.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ez());
		builder.Append(Win32Error.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eA());
		builder.Append((object?)IoMode);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ea());
		builder.Append((object?)Completion);
		return true;
	}
}
