namespace ONYX.NetworkHelper.Lighting.Transports;

internal readonly record struct RgbHidDescriptor(RgbHidDescriptorStatus Status, ushort Vid = 0, ushort Pid = 0, ushort UsbRelease = 0, ushort UsagePage = 0, ushort Usage = 0, ushort InputLength = 0, ushort OutputLength = 0, ushort FeatureLength = 0, string Product = "", int Error = 0);
