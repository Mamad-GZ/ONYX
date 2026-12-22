namespace ONYX.NetworkHelper.Lighting.Transports;

public readonly record struct HidPathIds(string Path, ushort Vid, ushort Pid, int Interface);
