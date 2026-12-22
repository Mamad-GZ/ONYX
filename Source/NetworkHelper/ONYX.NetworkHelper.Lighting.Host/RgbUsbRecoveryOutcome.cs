namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed record RgbUsbRecoveryOutcome(long Sequence, string State, string? Error = null);
