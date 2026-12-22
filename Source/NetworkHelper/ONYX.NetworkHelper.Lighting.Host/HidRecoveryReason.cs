using System;

namespace ONYX.NetworkHelper.Lighting.Host;

[Flags]
internal enum HidRecoveryReason
{
	None = 0,
	ExplicitRescan = 1,
	Resume = 2,
	OwnerReturn = 4
}
