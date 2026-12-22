using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

	public static readonly RyujinModel II = new RyujinModel(6536, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pc(), 2);

	public static readonly IReadOnlyList<RyujinModel> All = new RyujinModel[5]
	{
		II,
		new RyujinModel(6818, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PD(), 3),
		new RyujinModel(6874, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pd(), 3),
		new RyujinModel(6878, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PE(), 3),
		new RyujinModel(7115, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pe(), 3)
	};

	public static RyujinModel? ByPid(ushort pid)
	{
		return All.FirstOrDefault((RyujinModel m) => m.Pid == pid);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pa());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PB());
		builder.Append(Gen.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pb());
		builder.Append(Slots.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PC());
		builder.Append(SysMax.ToString());
		return true;
	}

	[CompilerGenerated]
	private RyujinModel(RyujinModel original)
	{
		Pid = original.Pid;
		Name = original.Name;
		Gen = original.Gen;
	}
}
