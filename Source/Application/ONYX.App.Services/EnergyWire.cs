using System;
using System.Linq;

namespace ONYX.App.Services;

public static class EnergyWire
{
	public static object Build(EnergyReport rep, int? gpuW, int? cpuW)
	{
		return new
		{
			liveW = rep.LiveW,
			windowDays = rep.WindowDays,
			kwh30 = rep.Kwh30d,
			cost30 = rep.Cost30dToman,
			tariff = rep.Tariff,
			coverPct = rep.CoverPct,
			gamingKwh = rep.GamingKwh,
			idleKwh = rep.IdleKwh,
			activeKwh = rep.ActiveKwh,
			idleShare = Math.Round(rep.IdleShare, 4),
			gpuW = gpuW,
			cpuW = cpuW,
			days = rep.Days.Select((EnergyDay d) => new
			{
				d = d.Day,
				kwh = d.Kwh,
				cov = d.CoveredSec,
				blind = d.BlindSec,
				today = d.Today
			}).ToArray()
		};
	}
}
