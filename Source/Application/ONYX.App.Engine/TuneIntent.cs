using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal abstract record TuneIntent
{
	internal sealed record SetLevers(LeverSet Want, string Why) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFI());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFi());
			builder.Append(Want.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal sealed record Bench(int Seconds, bool Sampled, string Why) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFJ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFj());
			builder.Append(Seconds.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esr());
			builder.Append(Sampled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal sealed record HardGate(LeverSet Levers, double FloorScore, string Golden, string Label, ThermalRules.StockPeak? StockPeak = null) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFK());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBs());
			builder.Append(Levers.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.geG());
			builder.Append(FloorScore.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZp());
			builder.Append((object?)Golden);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFk());
			builder.Append(StockPeak.ToString());
			return true;
		}
	}

	internal sealed record PinFan(int Pct) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFL());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gag());
			builder.Append(Pct.ToString());
			return true;
		}
	}

	internal sealed record ReleaseFan : TuneIntent
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFl());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}
	}

	internal sealed record Say(string Text, int Stage = 0) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFM());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFm());
			builder.Append((object?)Text);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EZx());
			builder.Append(Stage.ToString());
			return true;
		}
	}

	internal sealed record RememberFatal(int Khz, string Evidence) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFN());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esl());
			builder.Append(Khz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			return true;
		}
	}

	internal sealed record RememberAnchor(int Khz, string Evidence) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFn());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esl());
			builder.Append(Khz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			return true;
		}
	}

	internal sealed record RememberCrash(string Phase, int UvMv, int FmaxDeltaMhz, string Evidence) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFO());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOB());
			builder.Append((object?)Phase);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAk());
			builder.Append(UvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gAK());
			builder.Append(FmaxDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			return true;
		}
	}

	internal sealed record RememberPrevCap(int Pcm) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFo());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFP());
			builder.Append(Pcm.ToString());
			return true;
		}
	}

	internal sealed record RememberNoise(GpuTuneService.NoiseFloor Floor) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFp());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFQ());
			builder.Append(Floor);
			return true;
		}
	}

	internal sealed record MemBench(int Seconds) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFq());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFj());
			builder.Append(Seconds.ToString());
			return true;
		}
	}

	internal sealed record MemStep(int OffKhz, string Verdict, double Gbps, double BestGbps, long Errors, float? MemC) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFR());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFr());
			builder.Append(OffKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZs());
			builder.Append((object?)Verdict);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFS());
			builder.Append(Gbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFs());
			builder.Append(BestGbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esN());
			builder.Append(Errors.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erL());
			builder.Append(MemC.ToString());
			return true;
		}
	}

	internal sealed record PlanSweep(string Axis, int StartKhz, int CeilingKhz, int StepKhz) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFT());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFt());
			builder.Append((object?)Axis);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFU());
			builder.Append(StartKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbG());
			builder.Append(CeilingKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GnK());
			builder.Append(StepKhz.ToString());
			return true;
		}
	}

	internal sealed record ClosePhase(string Axis, int Steps, bool Degenerate, string Why) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFu());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFt());
			builder.Append((object?)Axis);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSH());
			builder.Append(Steps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFV());
			builder.Append(Degenerate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MO());
			builder.Append((object?)Why);
			return true;
		}
	}

	internal sealed record Finish(ShippedOffsetKhz Shipped, string CurveNv, int MvFloor, int LadderRungs, bool LockUnverified, string Note) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFv());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFW());
			builder.Append(Shipped.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTB());
			builder.Append((object?)CurveNv);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTb());
			builder.Append(MvFloor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTC());
			builder.Append(LadderRungs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTc());
			builder.Append(LockUnverified.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			return true;
		}
	}

	internal sealed record DeclareStop(AbortReason Reason, string NoteKey, string Human) : TuneIntent()
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFw());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			if (base.PrintMembers(builder))
			{
				builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			}
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RF());
			builder.Append(Reason.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gFX());
			builder.Append((object?)NoteKey);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTe());
			builder.Append((object?)Human);
			return true;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esy());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}
}
