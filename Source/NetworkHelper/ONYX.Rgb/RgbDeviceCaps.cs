namespace ONYX.Rgb;

public sealed record RgbDeviceCaps(RgbClass Class, RgbHwModes HwModes, int StreamMaxFps, bool HwSpeed, bool HwBrightness, bool PreferHwForFree, bool ReadOnly = false, int MinChangeMs = 0, bool StreamKeepAlive = false, int KeepAliveMs = 0, bool PreferHwForStatic = false);
