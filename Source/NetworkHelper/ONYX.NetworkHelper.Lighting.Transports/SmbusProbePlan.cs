using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class SmbusProbePlan
{
	private readonly Dictionary<byte, HashSet<byte>> _regs = new Dictionary<byte, HashSet<byte>>();

	public bool Ddr5 { get; }

	public IReadOnlyList<SmbusProbeTarget> Targets { get; }

	public IReadOnlyList<string> Notes { get; }

	public SmbusProbePlan(bool ddr5, IEnumerable<SmbusProbeTarget> targets, IEnumerable<string> notes)
	{
		Ddr5 = ddr5;
		List<SmbusProbeTarget> list = new List<SmbusProbeTarget>();
		foreach (SmbusProbeTarget target in targets)
		{
			if (SmbusProbeHardDeny.Denies(target.Addr) || _regs.ContainsKey(target.Addr))
			{
				throw new ArgumentException("probe plan: address 0x" + target.Addr.ToString("X2") + " refused");
			}
			byte addr = target.Addr;
			if (addr >= 24 && addr <= 31 && !ddr5)
			{
				throw new ArgumentException("probe plan: 0x18-0x1F only on an all-DDR5 system");
			}
			_regs[target.Addr] = new HashSet<byte>(target.Follow.Prepend(target.First));
			list.Add(target);
		}
		Targets = list.AsReadOnly();
		Notes = notes.ToList().AsReadOnly();
	}

	public bool Allows(byte addr7, byte reg)
	{
		if (_regs.TryGetValue(addr7, out HashSet<byte> value))
		{
			return value.Contains(reg);
		}
		return false;
	}
}
