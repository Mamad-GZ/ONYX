using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record DeepCoolModel(ushort Pid, string Name, DeepCoolKind Kind)
{
	public bool SingleValue
	{
		get
		{
			if ((uint)Kind <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public static readonly IReadOnlyList<DeepCoolModel> All = new DeepCoolModel[17]
	{
		new DeepCoolModel(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ma(), DeepCoolKind.Ak),
		new DeepCoolModel(2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MB(), DeepCoolKind.Ak),
		new DeepCoolModel(3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mb(), DeepCoolKind.Ak),
		new DeepCoolModel(4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MC(), DeepCoolKind.Ak),
		new DeepCoolModel(6, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mc(), DeepCoolKind.Ls),
		new DeepCoolModel(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MD(), DeepCoolKind.Ag),
		new DeepCoolModel(10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Md(), DeepCoolKind.Ld),
		new DeepCoolModel(13, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ME(), DeepCoolKind.Lq),
		new DeepCoolModel(15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Me(), DeepCoolKind.Lq),
		new DeepCoolModel(16, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MF(), DeepCoolKind.AkPro),
		new DeepCoolModel(17, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mf(), DeepCoolKind.AkProF),
		new DeepCoolModel(18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MG(), DeepCoolKind.AkProF),
		new DeepCoolModel(31, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Me(), DeepCoolKind.Lq),
		new DeepCoolModel(41, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mg(), DeepCoolKind.Lq),
		new DeepCoolModel(42, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MH(), DeepCoolKind.Lq),
		new DeepCoolModel(43, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mh(), DeepCoolKind.Lq),
		new DeepCoolModel(44, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MI(), DeepCoolKind.Lq)
	};

	public static DeepCoolModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((DeepCoolModel m) => m.Pid == pid);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lZ());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lz());
		builder.Append(Pid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
		builder.Append(Kind.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MA());
		builder.Append(SingleValue.ToString());
		return true;
	}

	[CompilerGenerated]
	private DeepCoolModel(DeepCoolModel original)
	{
		Pid = original.Pid;
		Name = original.Name;
		Kind = original.Kind;
	}
}
