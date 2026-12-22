using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed record RgbStoredState(RgbSceneDto? Scene, bool Configured, bool RamConsent, bool RamTripped = false, bool KingmaxControlConsent = false, string RamRoute = "direct");
