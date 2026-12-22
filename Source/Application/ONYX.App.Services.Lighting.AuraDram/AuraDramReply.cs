using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed record AuraDramReply([property: JsonPropertyName("nonce")] string Nonce, [property: JsonPropertyName("sequence")] long Sequence, [property: JsonPropertyName("kind")] string Kind, [property: JsonPropertyName("devices")] AuraDramInfo[]? Devices = null, [property: JsonPropertyName("stage")] string? Stage = null, [property: JsonPropertyName("error")] string? Error = null, [property: JsonPropertyName("hresult")] int HResult = 0, [property: JsonPropertyName("released")] bool ReleaseConfirmed = false)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZw());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
		builder.Append((object?)Kind);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZX());
		builder.Append(Devices);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
		builder.Append((object?)Stage);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
		builder.Append((object?)Error);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZY());
		builder.Append(HResult.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZy());
		builder.Append(ReleaseConfirmed.ToString());
		return true;
	}
}
