using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed record RgbCloseOutcome(long Seq, int Id, bool Done, RgbCloseResultDto? Result, string? Error);
