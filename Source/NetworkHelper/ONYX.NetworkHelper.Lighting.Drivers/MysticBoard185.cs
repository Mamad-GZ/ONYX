using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record MysticBoard185(ushort Pid, string Name, bool OwnPid, int Onboard, int Pipe1, int Pipe2, int Jrgb, IReadOnlyList<MysticZone> Zones, bool PerLed, int MinFirmware, bool Mixed)
{
	public bool Lists(MysticZone z)
	{
		return Zones.Contains(z);
	}
}
