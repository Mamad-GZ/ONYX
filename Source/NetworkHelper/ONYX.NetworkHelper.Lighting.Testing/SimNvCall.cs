namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed record SimNvCall(bool Write, nint Handle, byte[] Info, byte[]? Reg, byte[] Data, bool ZeroedBeforeRead, int Status);
