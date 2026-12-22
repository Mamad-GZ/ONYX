using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record LianLiModel(ushort Pid, string Name)
{
	public static readonly IReadOnlyList<LianLiModel> All = new LianLiModel[5]
	{
		new LianLiModel(29585, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OV()),
		new LianLiModel(29589, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ov()),
		new LianLiModel(29592, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OW()),
		new LianLiModel(29593, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ow()),
		new LianLiModel(29594, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.OX())
	};

	public static LianLiModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((LianLiModel m) => m.Pid == pid);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ou());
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
		return true;
	}

	[CompilerGenerated]
	private LianLiModel(LianLiModel original)
	{
		Pid = original.Pid;
		Name = original.Name;
	}
}
