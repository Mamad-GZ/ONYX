using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed record AuraDramRequest([property: JsonPropertyName("nonce")] string Nonce, [property: JsonPropertyName("sequence")] long Sequence, [property: JsonPropertyName("operation")] string Operation, [property: JsonPropertyName("frames")] byte[][]? Frames = null, [property: JsonPropertyName("frame_sequence")] long FrameSequence = 0L)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZV());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZv());
		builder.Append((object?)Nonce);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EUm());
		builder.Append(Sequence.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZW());
		builder.Append((object?)Operation);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EyV());
		builder.Append(Frames);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eh());
		builder.Append(FrameSequence.ToString());
		return true;
	}
}
