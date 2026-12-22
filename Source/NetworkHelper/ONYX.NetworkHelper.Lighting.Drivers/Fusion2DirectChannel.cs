namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed record Fusion2DirectChannel(int CountChannel, int Index, byte DirectId, byte ModeBit, int CalSlot, int MaxLeds, int StreamLeds, bool Onboard, string Name);
