namespace ONYX.NetworkHelper.Lighting.Host;

public readonly record struct RgbConflictChange(string DeviceId, bool Yielded, string? SourceId);
