namespace ONYX.Rgb.Drivers;

public sealed record BlackwellLayout(string Id, string[] UiZones, int[] HwZones, int[] HwToUi, bool HasWave, bool HasDazzle, bool HasClaws, int ExtraOffset, bool NoDirect);
