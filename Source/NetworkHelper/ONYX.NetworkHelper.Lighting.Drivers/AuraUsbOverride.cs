namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed record AuraUsbOverride(bool IsFirmwareKey, string Key, int Onboard, int Rgb12v, int FixedLeds, int ArgbHeaders);
