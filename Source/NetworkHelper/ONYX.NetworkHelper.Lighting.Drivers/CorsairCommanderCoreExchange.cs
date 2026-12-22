using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal static class CorsairCommanderCoreExchange
{
	internal static bool Send(HidPort port, byte[] command, out byte[] payload, out string reason)
	{
		payload = Array.Empty<byte>();
		byte[] array = new byte[port.Info.InputLen];
		for (int i = 0; i < 4; i++)
		{
			TxResult txResult = port.ReadMatching(array, (ReadOnlySpan<byte> _) => true, 0, 1, out var _);
			switch (txResult)
			{
			default:
				reason = "drain_" + txResult;
				return false;
			case TxResult.Ok:
				if (i != 3)
				{
					continue;
				}
				reason = "stale_queue_limit";
				return false;
			case TxResult.Timeout:
				break;
			}
			break;
		}
		TxResult txResult2 = port.Send(HidReportKind.Output, command);
		if (txResult2 != TxResult.Ok)
		{
			reason = "send_" + txResult2;
			return false;
		}
		int seenLength = 0;
		string seenHeader = "none";
		txResult2 = port.ReadMatching(array, (ReadOnlySpan<byte> r) =>
		{
			seenLength = r.Length;
			seenHeader = Convert.ToHexString(r.Slice(0, Math.Min(r.Length, 6)));
			int payloadOffset2;
			byte status2;
			return CorsairCommanderCoreProtocol.TryReply(r, command[2], out payloadOffset2, out status2, command.Length);
		}, 250, 4, out var count2);
		if (txResult2 != TxResult.Ok)
		{
			reason = "reply_" + txResult2.ToString() + "_cmd" + command[2].ToString("X2") + "_len" + seenLength + "_head" + seenHeader;
			return false;
		}
		if (!CorsairCommanderCoreProtocol.TryReply(array.AsSpan(0, count2), command[2], out var payloadOffset, out var status, command.Length) || status != 0)
		{
			reason = "status_" + status.ToString("X2");
			return false;
		}
		payload = array.AsSpan(payloadOffset, count2 - payloadOffset).ToArray();
		reason = "ok";
		return true;
	}
}
