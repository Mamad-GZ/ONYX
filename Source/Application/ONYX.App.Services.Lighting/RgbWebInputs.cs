using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed record RgbWebInputs(RgbScene Scene, long WebRev, string Helper, RgbStatusDto? Status, IReadOnlyList<RgbAmdDeviceView> Amd, bool AmdScanning, bool AmdScanned, bool InGame, bool RamConsent, string LastSub, bool FirstContactPending, int CameBackCloseId = 0, bool ConflictBlock = false, bool BlockUnsupported = false, bool PauseInGame = false, string SapphireSource = "preserve", bool OffOnExit = true)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExL());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exl());
		builder.Append(Scene);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExM());
		builder.Append(WebRev.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exm());
		builder.Append((object?)Helper);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExN());
		builder.Append(Status);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exn());
		builder.Append(Amd);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExO());
		builder.Append(AmdScanning.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exo());
		builder.Append(AmdScanned.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExP());
		builder.Append(InGame.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exp());
		builder.Append(RamConsent.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExQ());
		builder.Append((object?)LastSub);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exq());
		builder.Append(FirstContactPending.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExR());
		builder.Append(CameBackCloseId.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exr());
		builder.Append(ConflictBlock.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExS());
		builder.Append(BlockUnsupported.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exs());
		builder.Append(PauseInGame.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExT());
		builder.Append((object?)SapphireSource);
		return true;
	}
}
