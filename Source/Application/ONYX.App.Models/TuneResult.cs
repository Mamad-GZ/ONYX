using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

internal sealed record TuneResult
{
	internal sealed record LadderBase
	{
		internal int? L3CoreKhz { get; init; }

		internal int? L3UvOffKhz { get; init; }

		internal int? L3AmdUvMv { get; init; }

		internal int? L3McLockMhz { get; init; }

		internal int? L3McOffKhz { get; init; }

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChE());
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
			return false;
		}
	}

	internal sealed record MaxCool
	{
		internal int? OffsetKhz { get; init; }

		internal int? LockMhz { get; init; }

		internal int? UvMv { get; init; }

		internal double? PerfPct { get; init; }

		internal float? TempC { get; init; }

		internal float? HotC { get; init; }

		internal float? PowerW { get; init; }

		internal float? FanPct { get; init; }

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Che());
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
			return false;
		}
	}

	internal string HwSignature { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal string ValidatedAtUtc { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal int CalibLevel { get; init; }

	internal double? BaselineMpxs { get; init; }

	internal float? TempStockC { get; init; }

	internal float? StockHotC { get; init; }

	internal float? PowerStockW { get; init; }

	internal float? StockFanPct { get; init; }

	internal int? OffsetKhz { get; init; }

	internal double? TunedMpxs { get; init; }

	internal float? PerfHotC { get; init; }

	internal float? PerfPowerW { get; init; }

	internal float? PerfFanPct { get; init; }

	internal int? PerfPlPct { get; init; }

	internal int? EffOffsetKhz { get; init; }

	internal int? EffLockMhz { get; init; }

	internal int? EffCapPcm { get; init; }

	internal float? TempEffC { get; init; }

	internal float? EffHotC { get; init; }

	internal float? PowerEffW { get; init; }

	internal float? EffFanPct { get; init; }

	internal bool? FanPinHeld { get; init; }

	internal string? UvCurve { get; init; }

	internal string? UvCurveNv { get; init; }

	internal int? UvDeltaMv { get; init; }

	internal int? UvMvFloor { get; init; }

	internal int? UvLastGoodMv { get; init; }

	internal LadderBase? Ladder { get; init; }

	internal int? AmdUvDeltaMv { get; init; }

	internal int? AmdUvAnchorMv { get; init; }

	internal int? AmdUvCapMv { get; init; }

	internal double? AmdUvGainPct { get; init; }

	internal bool? AmdPerfWithUv { get; init; }

	internal bool? AmdUvBoughtClock { get; init; }

	internal bool? AmdMemFloorBound { get; init; }

	internal int? AmdCoolDeltaMhz { get; init; }

	internal int? AmdCoolPowerPct { get; init; }

	internal int? AmdCoolUvMv { get; init; }

	internal int? AmdMaxCoolDeltaMhz { get; set; }

	internal bool? AmdMaxCoolFactoryVolt { get; set; }

	internal string? AmdMaxCoolCrash { get; set; }

	internal MaxCool? MaxCooling { get; set; }

	internal string? CoolBlockedReason { get; set; }

	internal int? MemOffsetKhz { get; init; }

	internal int? MemLastCleanKhz { get; init; }

	internal int? MemValidatedMin { get; init; }

	internal string? MemGainBand { get; init; }

	internal bool? MemBoundaryUnknown { get; init; }

	internal string? MemProfile { get; init; }

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chd());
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
		return false;
	}
}
