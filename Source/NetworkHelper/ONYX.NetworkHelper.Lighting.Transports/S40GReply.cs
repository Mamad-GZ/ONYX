namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed record S40GReply(bool Ok, byte[] Buffer, int Returned, string Result, int Error = 0);
