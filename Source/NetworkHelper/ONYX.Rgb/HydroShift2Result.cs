using System.Reflection;

namespace ONYX.Rgb;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public sealed record HydroShift2Result(string? Error, string? Firmware, string ServiceState, string? RecoveryError = null, bool PendingRecovery = false, int Backlight = -1);
