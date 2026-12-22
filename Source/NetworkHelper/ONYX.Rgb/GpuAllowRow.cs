namespace ONYX.Rgb;

public sealed record GpuAllowRow(GpuQuad Quad, GpuBusType Bus, byte Addr7, RgbFamily Family, string Variant, string Layout, int WriteLen, int Order, string Name);
