using System;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public static class Fusion2CalBlock2
{
	public static bool TryParse(ReadOnlySpan<byte> reply, int count, out uint[]? words, out string reason)
	{
		words = null;
		if (count < 64 || reply.Length < 64)
		{
			reason = "short";
			return false;
		}
		if (reply[0] != 204)
		{
			reason = "report_id";
			return false;
		}
		words = new uint[4]
		{
			Fusion2ConfigTable.U32(reply, 4),
			Fusion2ConfigTable.U32(reply, 8),
			Fusion2ConfigTable.U32(reply, 12),
			Fusion2ConfigTable.U32(reply, 16)
		};
		reason = "";
		return true;
	}
}
