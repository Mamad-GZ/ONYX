namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed record AuraUsbParse(bool Ok, string Reason, AuraUsbLayout? Layout, string RawTableHex, string ParsedCounts, string? OverrideKey, string? Note);
