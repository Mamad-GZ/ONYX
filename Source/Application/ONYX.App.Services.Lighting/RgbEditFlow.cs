using System;
using System.Text.Json;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public static class RgbEditFlow
{
	public static RgbEditOutcome Apply(IRgbSceneSink sink, JsonElement value, out string reason)
	{
		if (!RgbSceneValidator.TryParseWeb(value, out var webRev, out var scene, out reason))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExZ() + reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exz() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			sink.NoteWebRev(webRev);
			return RgbEditOutcome.Rejected;
		}
		sink.Commit(scene, webRev);
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		return RgbEditOutcome.Committed;
	}
}
