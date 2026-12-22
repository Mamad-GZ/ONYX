namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed record S40GRequest(uint Ioctl, byte[] Buffer, int InputLength);
