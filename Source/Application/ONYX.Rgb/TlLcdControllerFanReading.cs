using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record TlLcdControllerFanReading([property: JsonPropertyName("port")] int Port, [property: JsonPropertyName("index")] int Index, [property: JsonPropertyName("rpm")] int? Rpm, [property: JsonPropertyName("detected")] bool Detected, [property: JsonPropertyName("upgrading")] bool Upgrading)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qj());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QK());
		builder.Append(Port.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eg());
		builder.Append(Index.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QI());
		builder.Append(Rpm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qk());
		builder.Append(Detected.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QL());
		builder.Append(Upgrading.ToString());
		return true;
	}
}
