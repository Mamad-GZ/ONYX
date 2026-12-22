using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record HudPreset(string Id, string Name, Color Bg, Color FpsGood, Color Label, Color Value, Color Dim, Color SparkGood, Color SparkMid, Color SparkLow, Color Gpu, Color Cpu, Color Mem, Color Net)
{
	public Color? UnitInk { get; init; }

	public Color? RuleInk { get; set; }

	public Color? TrackInk { get; set; }

	public Color? FrameInk { get; init; }

	public Color? LogoDividerInk { get; set; }

	public Color? StatusInk { get; init; }

	public HudEdition? Edition { get; init; }

	public Color? LogoInk { get; init; }

	public Color? FpsInk { get; init; }

	public Color? SessionInk { get; init; }

	public Color? GpuValue { get; init; }

	public Color? CpuValue { get; init; }

	public Color? MemValue { get; init; }

	public Color? NetValue { get; init; }

	public Color GroupValue(string id)
	{
		if (!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()) && !(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDF()))
		{
			if (!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))
			{
				if (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII())
				{
					return MemValue ?? Value;
				}
				return NetValue ?? Value;
			}
			return CpuValue ?? Value;
		}
		return GpuValue ?? Value;
	}

	public Color GroupColor(string id)
	{
		if (!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDe()))
		{
			if (!(id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDf()))
			{
				if (id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CII())
				{
					return Mem;
				}
				return Net;
			}
			return Cpu;
		}
		return Gpu;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwL());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwl());
		builder.Append(Bg.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwM());
		builder.Append(FpsGood.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
		builder.Append(Label.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
		builder.Append(Value.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwN());
		builder.Append(Dim.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwn());
		builder.Append(SparkGood.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwO());
		builder.Append(SparkMid.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwo());
		builder.Append(SparkLow.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwP());
		builder.Append(Gpu.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwp());
		builder.Append(Cpu.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwQ());
		builder.Append(Mem.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwq());
		builder.Append(Net.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwR());
		builder.Append(UnitInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwr());
		builder.Append(RuleInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwS());
		builder.Append(TrackInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dws());
		builder.Append(FrameInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwT());
		builder.Append(LogoDividerInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwt());
		builder.Append(StatusInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwU());
		builder.Append(Edition);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwu());
		builder.Append(LogoInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwV());
		builder.Append(FpsInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwv());
		builder.Append(SessionInk.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwW());
		builder.Append(GpuValue.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dww());
		builder.Append(CpuValue.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwX());
		builder.Append(MemValue.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwx());
		builder.Append(NetValue.ToString());
		return true;
	}
}
