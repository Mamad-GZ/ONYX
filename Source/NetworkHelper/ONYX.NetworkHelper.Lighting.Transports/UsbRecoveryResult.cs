namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed record UsbRecoveryResult(bool Attempted, bool Completed, string? Error = null, int Win32 = 0);
