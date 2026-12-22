namespace ONYX.Rgb;

public sealed record SmbiosMemory(string Locator, string Manufacturer, string PartNumber, int MemoryType, int FormFactor = 0);
