using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record RgbDeviceCaps(RgbClass Class, RgbHwModes HwModes, int StreamMaxFps, bool HwSpeed, bool HwBrightness, bool PreferHwForFree, bool ReadOnly = false, int MinChangeMs = 0, bool StreamKeepAlive = false, int KeepAliveMs = 0, bool PreferHwForStatic = false)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iq());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IR());
		builder.Append(Class.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ir());
		builder.Append(HwModes.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IS());
		builder.Append(StreamMaxFps.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Is());
		builder.Append(HwSpeed.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IT());
		builder.Append(HwBrightness.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.It());
		builder.Append(PreferHwForFree.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IU());
		builder.Append(ReadOnly.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iu());
		builder.Append(MinChangeMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IV());
		builder.Append(StreamKeepAlive.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Iv());
		builder.Append(KeepAliveMs.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IW());
		builder.Append(PreferHwForStatic.ToString());
		return true;
	}
}
