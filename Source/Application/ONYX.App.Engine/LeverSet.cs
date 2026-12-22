using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct LeverSet(int CoreOffsetKhz, int ClockLockMhz, int MemOffsetKhz, int PowerCapPcm, int AmdVoltCapMv, int AmdPowerPct)
{
	internal static readonly LeverSet Stock = new LeverSet(0, 0, 0, 0, 0, 0);

	internal string Brief()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ese());
		defaultInterpolatedStringHandler.AppendFormatted(CoreOffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esF());
		defaultInterpolatedStringHandler.AppendFormatted((ClockLockMhz > 0) ? (ClockLockMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esf());
		defaultInterpolatedStringHandler.AppendFormatted(MemOffsetKhz / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esG());
		defaultInterpolatedStringHandler.AppendFormatted((PowerCapPcm != 0) ? (PowerCapPcm + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esg()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esH());
		defaultInterpolatedStringHandler.AppendFormatted((AmdVoltCapMv != 0) ? (AmdVoltCapMv + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (AmdPowerPct == 0)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esh());
			defaultInterpolatedStringHandler.AppendFormatted(AmdPowerPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text + text2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esI());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esi());
		builder.Append(CoreOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esJ());
		builder.Append(ClockLockMhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esj());
		builder.Append(MemOffsetKhz.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esK());
		builder.Append(PowerCapPcm.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esk());
		builder.Append(AmdVoltCapMv.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esL());
		builder.Append(AmdPowerPct.ToString());
		return true;
	}
}
