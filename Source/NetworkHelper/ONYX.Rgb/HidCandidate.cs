namespace ONYX.Rgb;

public readonly record struct HidCandidate(string Path, ushort Vid, ushort Pid, int Interface, ushort UsagePage, ushort Usage, int InputLen, int OutputLen, int FeatureLen, string ContainerId, string Serial);
