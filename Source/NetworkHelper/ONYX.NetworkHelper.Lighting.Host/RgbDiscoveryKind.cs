using System;

namespace ONYX.NetworkHelper.Lighting.Host;

[Flags]
internal enum RgbDiscoveryKind
{
	None = 0,
	Hid = 1,
	Nv = 2,
	Smbus = 4,
	All = Hid | Nv | Smbus
}
