using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class SupportTicketDiagnostics
{
	internal static string? EmptyAmdNote(bool empty, string? clockReason, bool rememberedUvLimit)
	{
		if (!empty)
		{
			return null;
		}
		string text = ((clockReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aSI()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOr());
		if (rememberedUvLimit)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EOs();
		}
		return text;
	}

	internal static string NetworkBlockReason(bool enabled, bool available, bool inGame, bool alwaysOn)
	{
		if (enabled)
		{
			if (available)
			{
				if (inGame || alwaysOn)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kH();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyG();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyh();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ();
	}
}
