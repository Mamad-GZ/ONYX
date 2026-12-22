using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal interface IRgbUsbRecoveryBackend
{
	UsbRecoveryResult Recover(HidCandidate target, Func<bool> permitted, Func<string?> beforeCycle);
}
