using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record AmdLegacyRecoveryProof(string CardKey, string NativeIdentity, string JournalHash, int Core, int Voltage, int Power, int Memory)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoX());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dox());
		builder.Append((object?)CardKey);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoY());
		builder.Append((object?)NativeIdentity);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doy());
		builder.Append((object?)JournalHash);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DoZ());
		builder.Append(Core.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Doz());
		builder.Append(Voltage.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPA());
		builder.Append(Power.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LI());
		builder.Append(Memory.ToString());
		return true;
	}
}
