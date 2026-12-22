using System.Collections.Generic;

namespace ONYX.App.Services;

public sealed class EnergyReport
{
	public int? LiveW { get; set; }

	public int WindowDays { get; set; }

	public double Kwh30d { get; set; }

	public double Cost30dToman { get; set; }

	public double Tariff { get; set; }

	public int CoverPct { get; set; }

	public double GamingKwh { get; set; }

	public double IdleKwh { get; set; }

	public double ActiveKwh { get; set; }

	public double IdleShare { get; set; }

	public List<EnergyDay> Days { get; set; } = new List<EnergyDay>();

}
