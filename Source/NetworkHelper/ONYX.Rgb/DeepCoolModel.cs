using System.Collections.Generic;
using System.Linq;

namespace ONYX.Rgb;

public sealed record DeepCoolModel(ushort Pid, string Name, DeepCoolKind Kind)
{
	public bool SingleValue
	{
		get
		{
			DeepCoolKind kind = Kind;
			if ((uint)kind <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public static readonly IReadOnlyList<DeepCoolModel> All = new DeepCoolModel[17]
	{
		new DeepCoolModel(1, "DeepCool AK400 DIGITAL", DeepCoolKind.Ak),
		new DeepCoolModel(2, "DeepCool AK620 DIGITAL", DeepCoolKind.Ak),
		new DeepCoolModel(3, "DeepCool AK500 DIGITAL", DeepCoolKind.Ak),
		new DeepCoolModel(4, "DeepCool AK500S DIGITAL", DeepCoolKind.Ak),
		new DeepCoolModel(6, "DeepCool LS SE DIGITAL", DeepCoolKind.Ls),
		new DeepCoolModel(8, "DeepCool AG DIGITAL", DeepCoolKind.Ag),
		new DeepCoolModel(10, "DeepCool LD", DeepCoolKind.Ld),
		new DeepCoolModel(13, "DeepCool LQ", DeepCoolKind.Lq),
		new DeepCoolModel(15, "DeepCool ASSASSIN IV VC VISION", DeepCoolKind.Lq),
		new DeepCoolModel(16, "DeepCool AK400 DIGITAL PRO", DeepCoolKind.AkPro),
		new DeepCoolModel(17, "DeepCool AK500 DIGITAL PRO", DeepCoolKind.AkProF),
		new DeepCoolModel(18, "DeepCool AK620 DIGITAL PRO", DeepCoolKind.AkProF),
		new DeepCoolModel(31, "DeepCool ASSASSIN IV VC VISION", DeepCoolKind.Lq),
		new DeepCoolModel(41, "DeepCool AK620 G2 DIGITAL NYX", DeepCoolKind.Lq),
		new DeepCoolModel(42, "DeepCool AK700 DIGITAL NYX", DeepCoolKind.Lq),
		new DeepCoolModel(43, "DeepCool AK400 G2 DIGITAL NYX", DeepCoolKind.Lq),
		new DeepCoolModel(44, "DeepCool AK500 G2 DIGITAL NYX", DeepCoolKind.Lq)
	};

	public static DeepCoolModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((DeepCoolModel m) => m.Pid == pid);
	}
}
