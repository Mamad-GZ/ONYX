using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed record LianLiModel(ushort Pid, string Name)
{
	public static readonly IReadOnlyList<LianLiModel> All = new LianLiModel[5]
	{
		new LianLiModel(29585, "Lian Li Galahad II LCD"),
		new LianLiModel(29589, "Lian Li Galahad II Vision"),
		new LianLiModel(29592, "Lian Li HydroShift LCD"),
		new LianLiModel(29593, "Lian Li HydroShift LCD RGB"),
		new LianLiModel(29594, "Lian Li HydroShift LCD TL")
	};

	public static LianLiModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((LianLiModel m) => m.Pid == pid);
	}
}
