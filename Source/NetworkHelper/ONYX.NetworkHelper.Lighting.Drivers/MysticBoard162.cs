using System.Collections.Generic;
using System.Linq;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed record MysticBoard162(ushort Pid, string Name, int Onboard, IReadOnlyList<MysticZone> Zones, MysticSlot141 Slot141)
{
	public bool Lists(MysticZone z)
	{
		return Zones.Contains(z);
	}
}
