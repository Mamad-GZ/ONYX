using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed record RyujinModel(ushort Pid, string Name, int Gen)
{
	public int Slots
	{
		get
		{
			if (Gen != 3)
			{
				return 8;
			}
			return 10;
		}
	}

	public int SysMax
	{
		get
		{
			if (Gen != 3)
			{
				return 4;
			}
			return 3;
		}
	}

	public static readonly RyujinModel II = new RyujinModel(6536, "ROG Ryujin II", 2);

	public static readonly IReadOnlyList<RyujinModel> All = new RyujinModel[5]
	{
		II,
		new RyujinModel(6818, "ROG Ryujin III", 3),
		new RyujinModel(6874, "ROG Ryujin III White", 3),
		new RyujinModel(6878, "ROG Ryujin III EVA", 3),
		new RyujinModel(7115, "ROG Ryujin III Extreme", 3)
	};

	public static RyujinModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((RyujinModel m) => m.Pid == pid);
	}
}
