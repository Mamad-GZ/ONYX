using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal static class EngineJournal
{
	internal sealed record Summary(bool Finished, string Reason, string Note, int ShippedKhz, int PerfOffsetKhz, int LockMhz, string UvSkip, bool UvAccepted, int UvShippedKhz, bool NoLockPath, bool MaxCoolAccepted, int MaxCoolLockMhz, int CapPcm, int Steps)
	{
		internal static Summary Of(TuneCtx ctx, TuneOutcome o)
		{
			bool finished = o.Finished;
			string reason = o.Reason.ToString();
			string note = o.Note;
			int khz = o.Shipped.Khz;
			int perfOffsetKhz = ctx.Perf?.OffsetKhz ?? (-1);
			int lockMhz = ctx.Run?.LockMhz ?? (-1);
			string uvSkip = ctx.Run?.UvSkip ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
			bool uvAccepted = ctx.Uv?.Accepted ?? false;
			int uvShippedKhz = ctx.Uv?.ShippedKhz ?? (-1);
			bool noLockPath = ctx.Uv?.NoLockPath ?? false;
			bool maxCoolAccepted = ctx.MaxCool?.Accepted ?? false;
			int maxCoolLockMhz = ctx.MaxCool?.LockMhz ?? (-1);
			PowerCapPhase.Outcome? powerCap = ctx.PowerCap;
			int capPcm;
			if (powerCap.HasValue)
			{
				PowerCapPhase.Outcome valueOrDefault = powerCap.GetValueOrDefault();
				if (valueOrDefault.Accepted)
				{
					capPcm = valueOrDefault.CapPcm;
					goto IL_019c;
				}
			}
			capPcm = 0;
			goto IL_019c;
			IL_019c:
			return new Summary(finished, reason, note, khz, perfOffsetKhz, lockMhz, uvSkip, uvAccepted, uvShippedKhz, noLockPath, maxCoolAccepted, maxCoolLockMhz, capPcm, o.Trace.Count((string t) => !t.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eSW(), StringComparison.Ordinal)));
		}

		internal string Brief()
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(51, 7, invariantCulture);
			object obj;
			if (!Finished)
			{
				obj = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbs() + Reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + Note;
			}
			else
			{
				string note = Note;
				obj = ((note != null && note.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbT() + Note) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhm());
			}
			handler.AppendFormatted((string)obj);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbt());
			handler.AppendFormatted(PerfOffsetKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbU());
			handler.AppendFormatted(LockMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			handler.AppendFormatted((UvSkip.Length > 0 && UvSkip != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw()) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbu() + UvSkip) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhs());
			string value = ((!UvAccepted) ? (NoLockPath ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbV() + CapPcm + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ() + UvShippedKhz / 1000 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()));
			handler.AppendFormatted(value);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhF());
			handler.AppendFormatted(MaxCoolAccepted ? (MaxCoolLockMhz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			handler.AppendFormatted(Steps);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dPr());
			return string.Create(invariantCulture, ref handler);
		}

		internal string DiffAgainst(Summary other)
		{
			List<string> d = new List<string>();
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbv(), Finished, other.Finished);
			C<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgx(), Reason, other.Reason);
			C<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbW(), Note, other.Note);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbw(), ShippedKhz, other.ShippedKhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbX(), PerfOffsetKhz, other.PerfOffsetKhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbx(), LockMhz, other.LockMhz);
			C<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbY(), UvSkip, other.UvSkip);
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gby(), UvAccepted, other.UvAccepted);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbZ(), UvShippedKhz, other.UvShippedKhz);
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gbz(), NoLockPath, other.NoLockPath);
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCA(), MaxCoolAccepted, other.MaxCoolAccepted);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCa(), MaxCoolLockMhz, other.MaxCoolLockMhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCB(), CapPcm, other.CapPcm);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCb(), Steps, other.Steps);
			if (d.Count <= 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCC();
			}
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), d);
			void C<T>(string name, T a, T b)
			{
				if (!EqualityComparer<T>.Default.Equals(a, b))
				{
					List<string> list = d;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
					defaultInterpolatedStringHandler.AppendFormatted(name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(a);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXS());
					defaultInterpolatedStringHandler.AppendFormatted(b);
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCc());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTA());
			builder.Append(Finished.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EAx());
			builder.Append((object?)Reason);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCD());
			builder.Append(ShippedKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCd());
			builder.Append(PerfOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCE());
			builder.Append(LockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCe());
			builder.Append((object?)UvSkip);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCF());
			builder.Append(UvAccepted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCf());
			builder.Append(UvShippedKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCG());
			builder.Append(NoLockPath.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCg());
			builder.Append(MaxCoolAccepted.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCH());
			builder.Append(MaxCoolLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCh());
			builder.Append(CapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GSH());
			builder.Append(Steps.ToString());
			return true;
		}
	}

	internal sealed record Caps([property: JsonPropertyName("ResultRow")] int ResultRow, [property: JsonPropertyName("CoveredLight")] int CoveredLight = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCI());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCi());
			builder.Append(ResultRow.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCJ());
			builder.Append(CoveredLight.ToString());
			return true;
		}
	}

	internal readonly record struct Verdict(bool Agrees, string Line, Summary? Recorded, Summary? Replayed, JournalPort? Port)
	{
		internal bool Interrupted { get; init; } = false;


		internal bool LegacyEvidenceGap { get; init; } = false;


		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCK());
			builder.Append(Agrees.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etR());
			builder.Append((object?)Line);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCk());
			builder.Append(Recorded);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCL());
			builder.Append(Replayed);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PU());
			builder.Append(Port);
			return true;
		}
	}

	internal sealed record ResultSummary(int V, int OffsetKhz, int PerfPlPct, int TunedMpxs, int BaselineMpxs, int PerfPowerW, int PerfHotC, int AmdUvDeltaMv, bool AmdUvBoughtClock, int AmdUvGainPct10, int AmdCoolDeltaMhz, int AmdCoolPowerPct, int AmdCoolUvMv, int PowerEffW, int TempEffC, int EffHotC, int EffOffsetKhz, int EffLockMhz, int EffCapPcm, int AmdMaxCoolDeltaMhz, int MaxCoolLockMhz, int MaxCoolUvMv, int MaxCoolPerfPct10, int MaxCoolPowerW, int MaxCoolTempC, int MaxCoolHotC, int PowerStockW, int TempStockC, int StockHotC, int StockFanPct, int PerfFanPct, int EffFanPct, int MaxCoolFanPct, int MaxCoolOffsetKhz, bool FanPinHeld, string CoolBlockedReason)
	{
		internal static readonly string[] LeverFields = new string[15]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCa(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCs()
		};

		internal static readonly string[] LiveFields = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCr() };

		internal static readonly string[] VectorFields = new string[15]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gce(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gch(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bni(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gci(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcj(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gck()
		};

		internal const string NoDiff = "(no field differs)";

		internal const string OutOfDate = "no field differs — this comparison is out of date with the record";

		private static int R(float? v)
		{
			return (int)Math.Round(v.GetValueOrDefault());
		}

		private static int R(double? v)
		{
			return (int)Math.Round(v.GetValueOrDefault());
		}

		private static int R10(double? v)
		{
			return (int)Math.Round(v.GetValueOrDefault() * 10.0);
		}

		internal static ResultSummary Of(TuneResult r)
		{
			return new ResultSummary(3, r.OffsetKhz.GetValueOrDefault(), r.PerfPlPct.GetValueOrDefault(), R(r.TunedMpxs), R(r.BaselineMpxs), R(r.PerfPowerW), R(r.PerfHotC), r.AmdUvDeltaMv.GetValueOrDefault(), r.AmdUvBoughtClock.GetValueOrDefault(), R10(r.AmdUvGainPct), r.AmdCoolDeltaMhz.GetValueOrDefault(), r.AmdCoolPowerPct.GetValueOrDefault(), r.AmdCoolUvMv.GetValueOrDefault(), R(r.PowerEffW), R(r.TempEffC), R(r.EffHotC), r.EffOffsetKhz.GetValueOrDefault(), r.EffLockMhz.GetValueOrDefault(), r.EffCapPcm.GetValueOrDefault(), r.AmdMaxCoolDeltaMhz.GetValueOrDefault(), (r.MaxCooling?.LockMhz).GetValueOrDefault(), (r.MaxCooling?.UvMv).GetValueOrDefault(), R10(r.MaxCooling?.PerfPct), R(r.MaxCooling?.PowerW), R(r.MaxCooling?.TempC), R(r.MaxCooling?.HotC), R(r.PowerStockW), R(r.TempStockC), R(r.StockHotC), R(r.StockFanPct), R(r.PerfFanPct), R(r.EffFanPct), R(r.MaxCooling?.FanPct), (r.MaxCooling?.OffsetKhz).GetValueOrDefault(), r.FanPinHeld.GetValueOrDefault(), r.CoolBlockedReason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}

		internal ResultSummary Tamper(string field)
		{
			if (field != null)
			{
				switch (field.Length)
				{
				case 9:
					switch (field[0])
					{
					case 'O':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCl())
						{
							return this with
							{
								OffsetKhz = OffsetKhz + 15000
							};
						}
						break;
					case 'P':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCM())
						{
							return this with
							{
								PerfPlPct = PerfPlPct + 1
							};
						}
						break;
					case 'E':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCm())
						{
							return this with
							{
								EffCapPcm = EffCapPcm + 1
							};
						}
						break;
					}
					break;
				case 12:
					switch (field[0])
					{
					case 'A':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCN())
						{
							return this with
							{
								AmdUvDeltaMv = AmdUvDeltaMv - 15
							};
						}
						break;
					case 'E':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCn())
						{
							return this with
							{
								EffOffsetKhz = EffOffsetKhz + 15000
							};
						}
						break;
					}
					break;
				case 16:
					switch (field[0])
					{
					case 'A':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCO())
						{
							return this with
							{
								AmdUvBoughtClock = !AmdUvBoughtClock
							};
						}
						break;
					case 'M':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCo())
						{
							return this with
							{
								MaxCoolOffsetKhz = MaxCoolOffsetKhz + 15000
							};
						}
						break;
					}
					break;
				case 15:
					switch (field[7])
					{
					case 'D':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCP())
						{
							return this with
							{
								AmdCoolDeltaMhz = AmdCoolDeltaMhz - 30
							};
						}
						break;
					case 'P':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCp())
						{
							return this with
							{
								AmdCoolPowerPct = AmdCoolPowerPct - 1
							};
						}
						break;
					}
					break;
				case 11:
					switch (field[0])
					{
					case 'A':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCQ())
						{
							return this with
							{
								AmdCoolUvMv = AmdCoolUvMv - 15
							};
						}
						break;
					case 'M':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCq())
						{
							return this with
							{
								MaxCoolUvMv = MaxCoolUvMv - 15
							};
						}
						break;
					}
					break;
				case 10:
					switch (field[0])
					{
					case 'E':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCR())
						{
							return this with
							{
								EffLockMhz = EffLockMhz + 15
							};
						}
						break;
					case 'F':
						if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCr())
						{
							return this with
							{
								FanPinHeld = !FanPinHeld
							};
						}
						break;
					}
					break;
				case 18:
					if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCS())
					{
						return this with
						{
							AmdMaxCoolDeltaMhz = AmdMaxCoolDeltaMhz - 30
						};
					}
					break;
				case 14:
					if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCa())
					{
						return this with
						{
							MaxCoolLockMhz = MaxCoolLockMhz + 15
						};
					}
					break;
				case 17:
					if (field == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCs())
					{
						return this with
						{
							CoolBlockedReason = CoolBlockedReason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCT()
						};
					}
					break;
				}
			}
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNE(), field, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCt());
		}

		internal string Brief()
		{
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(189, 35, invariantCulture);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCU());
			handler.AppendFormatted(OffsetKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCu());
			handler.AppendFormatted(PerfPlPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
			handler.AppendFormatted(TunedMpxs);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			handler.AppendFormatted(BaselineMpxs);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendFormatted(PerfPowerW);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
			handler.AppendFormatted(PerfHotC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCV());
			handler.AppendFormatted(AmdUvDeltaMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
			handler.AppendFormatted(AmdUvBoughtClock ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCW());
			handler.AppendFormatted((double)AmdUvGainPct10 / 10.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCw());
			handler.AppendFormatted(AmdCoolDeltaMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCX());
			handler.AppendFormatted(AmdCoolPowerPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCx());
			handler.AppendFormatted(AmdCoolUvMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCY());
			handler.AppendFormatted(PowerEffW);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
			handler.AppendFormatted(TempEffC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCy());
			handler.AppendFormatted(EffHotC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCZ());
			handler.AppendFormatted(EffOffsetKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCz());
			handler.AppendFormatted(EffLockMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEg());
			handler.AppendFormatted(EffCapPcm);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhF());
			handler.AppendFormatted(AmdMaxCoolDeltaMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
			handler.AppendFormatted(MaxCoolLockMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfX());
			handler.AppendFormatted(MaxCoolUvMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DaR());
			handler.AppendFormatted((double)MaxCoolPerfPct10 / 10.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
			handler.AppendFormatted(MaxCoolPowerW);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
			handler.AppendFormatted(MaxCoolTempC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCy());
			handler.AppendFormatted(MaxCoolHotC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcA());
			handler.AppendFormatted(MaxCoolFanPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gca());
			handler.AppendFormatted(MaxCoolOffsetKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.efP());
			handler.AppendFormatted(PowerStockW);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bny());
			handler.AppendFormatted(TempStockC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCy());
			handler.AppendFormatted(StockHotC);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcB());
			handler.AppendFormatted(StockFanPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcb());
			handler.AppendFormatted(PerfFanPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcC());
			handler.AppendFormatted(EffFanPct);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcc());
			handler.AppendFormatted(FanPinHeld ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENd());
			handler.AppendFormatted((CoolBlockedReason.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcD() + CoolBlockedReason) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			return string.Create(invariantCulture, ref handler);
		}

		internal string DiffAgainst(ResultSummary other, IReadOnlySet<string>? ignore = null)
		{
			IReadOnlySet<string> ignore2 = ignore;
			List<string> d = new List<string>();
			int all = 0;
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCl(), OffsetKhz, other.OffsetKhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCM(), PerfPlPct, other.PerfPlPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcd(), TunedMpxs, other.TunedMpxs);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcE(), BaselineMpxs, other.BaselineMpxs);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gce(), PerfPowerW, other.PerfPowerW);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcF(), PerfHotC, other.PerfHotC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCN(), AmdUvDeltaMv, other.AmdUvDeltaMv);
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCO(), AmdUvBoughtClock, other.AmdUvBoughtClock);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcf(), AmdUvGainPct10, other.AmdUvGainPct10);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCP(), AmdCoolDeltaMhz, other.AmdCoolDeltaMhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCp(), AmdCoolPowerPct, other.AmdCoolPowerPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCQ(), AmdCoolUvMv, other.AmdCoolUvMv);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnH(), PowerEffW, other.PowerEffW);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnh(), TempEffC, other.TempEffC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcG(), EffHotC, other.EffHotC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCn(), EffOffsetKhz, other.EffOffsetKhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCR(), EffLockMhz, other.EffLockMhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCm(), EffCapPcm, other.EffCapPcm);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCS(), AmdMaxCoolDeltaMhz, other.AmdMaxCoolDeltaMhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCa(), MaxCoolLockMhz, other.MaxCoolLockMhz);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCq(), MaxCoolUvMv, other.MaxCoolUvMv);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcg(), MaxCoolPerfPct10, other.MaxCoolPerfPct10);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcH(), MaxCoolPowerW, other.MaxCoolPowerW);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gch(), MaxCoolTempC, other.MaxCoolTempC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcI(), MaxCoolHotC, other.MaxCoolHotC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bnI(), PowerStockW, other.PowerStockW);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bni(), TempStockC, other.TempStockC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gci(), StockHotC, other.StockHotC);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcJ(), StockFanPct, other.StockFanPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcj(), PerfFanPct, other.PerfFanPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcK(), EffFanPct, other.EffFanPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gck(), MaxCoolFanPct, other.MaxCoolFanPct);
			C<int>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCo(), MaxCoolOffsetKhz, other.MaxCoolOffsetKhz);
			C<bool>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCr(), FanPinHeld, other.FanPinHeld);
			C<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCs(), CoolBlockedReason, other.CoolBlockedReason);
			if (all == 0 && this != other)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCC();
			}
			if (d.Count != 0)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), d);
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNF();
			void C<T>(string name, T a, T b)
			{
				if (!EqualityComparer<T>.Default.Equals(a, b))
				{
					all++;
					if (ignore2 == null || !ignore2.Contains(name))
					{
						List<string> list = d;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
						defaultInterpolatedStringHandler.AppendFormatted(name);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler.AppendFormatted(a);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXS());
						defaultInterpolatedStringHandler.AppendFormatted(b);
						list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcL());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gth());
			builder.Append(V.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gau());
			builder.Append(OffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gBd());
			builder.Append(PerfPlPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gad());
			builder.Append(TunedMpxs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaD());
			builder.Append(BaselineMpxs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcl());
			builder.Append(PerfPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcM());
			builder.Append(PerfHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gav());
			builder.Append(AmdUvDeltaMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcm());
			builder.Append(AmdUvBoughtClock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcN());
			builder.Append(AmdUvGainPct10.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaZ());
			builder.Append(AmdCoolDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaz());
			builder.Append(AmdCoolPowerPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcn());
			builder.Append(AmdCoolUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gaf());
			builder.Append(PowerEffW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gae());
			builder.Append(TempEffC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZd());
			builder.Append(EffHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcO());
			builder.Append(EffOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaW());
			builder.Append(EffLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gay());
			builder.Append(EffCapPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gco());
			builder.Append(AmdMaxCoolDeltaMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gCH());
			builder.Append(MaxCoolLockMhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAM());
			builder.Append(MaxCoolUvMv.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcP());
			builder.Append(MaxCoolPerfPct10.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcp());
			builder.Append(MaxCoolPowerW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcQ());
			builder.Append(MaxCoolTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcq());
			builder.Append(MaxCoolHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaF());
			builder.Append(PowerStockW.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaE());
			builder.Append(TempStockC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FZD());
			builder.Append(StockHotC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GaL());
			builder.Append(StockFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcR());
			builder.Append(PerfFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gal());
			builder.Append(EffFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcr());
			builder.Append(MaxCoolFanPct.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcS());
			builder.Append(MaxCoolOffsetKhz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gak());
			builder.Append(FanPinHeld.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gcs());
			builder.Append((object?)CoolBlockedReason);
			return true;
		}

		[CompilerGenerated]
		private ResultSummary(ResultSummary original)
		{
			V = original.V;
			OffsetKhz = original.OffsetKhz;
			PerfPlPct = original.PerfPlPct;
			TunedMpxs = original.TunedMpxs;
			BaselineMpxs = original.BaselineMpxs;
			PerfPowerW = original.PerfPowerW;
			PerfHotC = original.PerfHotC;
			AmdUvDeltaMv = original.AmdUvDeltaMv;
			AmdUvBoughtClock = original.AmdUvBoughtClock;
			AmdUvGainPct10 = original.AmdUvGainPct10;
			AmdCoolDeltaMhz = original.AmdCoolDeltaMhz;
			AmdCoolPowerPct = original.AmdCoolPowerPct;
			AmdCoolUvMv = original.AmdCoolUvMv;
			PowerEffW = original.PowerEffW;
			TempEffC = original.TempEffC;
			EffHotC = original.EffHotC;
			EffOffsetKhz = original.EffOffsetKhz;
			EffLockMhz = original.EffLockMhz;
			EffCapPcm = original.EffCapPcm;
			AmdMaxCoolDeltaMhz = original.AmdMaxCoolDeltaMhz;
			MaxCoolLockMhz = original.MaxCoolLockMhz;
			MaxCoolUvMv = original.MaxCoolUvMv;
			MaxCoolPerfPct10 = original.MaxCoolPerfPct10;
			MaxCoolPowerW = original.MaxCoolPowerW;
			MaxCoolTempC = original.MaxCoolTempC;
			MaxCoolHotC = original.MaxCoolHotC;
			PowerStockW = original.PowerStockW;
			TempStockC = original.TempStockC;
			StockHotC = original.StockHotC;
			StockFanPct = original.StockFanPct;
			PerfFanPct = original.PerfFanPct;
			EffFanPct = original.EffFanPct;
			MaxCoolFanPct = original.MaxCoolFanPct;
			MaxCoolOffsetKhz = original.MaxCoolOffsetKhz;
			FanPinHeld = original.FanPinHeld;
			CoolBlockedReason = original.CoolBlockedReason;
		}
	}

	internal const string SetupIntent = "engine-setup";

	internal const string SetupIntentAmd = "engine-setup-amd";

	internal const string OutcomeIntent = "engine-outcome";

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		IncludeFields = false
	};

	internal const string CapsIntent = "engine-caps";

	internal const string ResultIntent = "engine-result";

	internal const int ResultSchema = 3;

	internal static void WriteSetup(RunJournal j, NvRun.Setup s)
	{
		j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA(), JsonSerializer.Serialize(s, Json));
		WriteCaps(j);
	}

	internal static void WriteSetup(RunJournal j, AmdRun.Setup s)
	{
		j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT(), JsonSerializer.Serialize(s, Json));
		WriteCaps(j);
	}

	private static void WriteCaps(RunJournal j)
	{
		j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV(), JsonSerializer.Serialize(new Caps(3, 1), Json));
	}

	internal static Caps? TryReadCaps(IEnumerable<string> lines)
	{
		string text = StepObs(lines, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV());
		if (text == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<Caps>(text, Json);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static void WriteOutcome(RunJournal j, TuneCtx ctx, TuneOutcome o)
	{
		j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSd(), JsonSerializer.Serialize(Summary.Of(ctx, o), Json));
	}

	private static string? StepObs(IEnumerable<string> lines, string intent)
	{
		foreach (string line in lines)
		{
			if (line.Length == 0 || line[0] != '{')
			{
				continue;
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(line);
				JsonElement rootElement = jsonDocument.RootElement;
				if (!rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out var value) || value.GetString() != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq() || !rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc(), out var value2) || value2.GetString() != intent)
				{
					continue;
				}
				JsonElement value3;
				return rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfD(), out value3) ? value3.GetString() : null;
			}
			catch (JsonException)
			{
			}
		}
		return null;
	}

	internal static NvRun.Setup? TryReadSetup(IEnumerable<string> lines)
	{
		string text = StepObs(lines, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA());
		if (text == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<NvRun.Setup>(text, Json);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static AmdRun.Setup? TryReadSetupAmd(IEnumerable<string> lines)
	{
		string text = StepObs(lines, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT());
		if (text == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<AmdRun.Setup>(text, Json);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static bool IsEngineRun(IReadOnlyList<string> lines)
	{
		JsonElement value = default(JsonElement);
		foreach (string line in lines)
		{
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(line);
				JsonElement rootElement = jsonDocument.RootElement;
				JsonElement value2;
				bool flag = rootElement.ValueKind == JsonValueKind.Object && rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CXq(), out value2) && value2.ValueKind == JsonValueKind.String && value2.GetString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq() && rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc(), out value) && value.ValueKind == JsonValueKind.String;
				if (flag)
				{
					string @string = value.GetString();
					flag = ((@string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cFA() || @string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceT() || @string == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ceV()) ? true : false);
				}
				if (flag)
				{
					return true;
				}
			}
			catch (JsonException)
			{
			}
		}
		return false;
	}

	internal static Summary? TryReadOutcome(IEnumerable<string> lines)
	{
		string text = StepObs(lines, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSd());
		if (text == null)
		{
			return null;
		}
		try
		{
			return JsonSerializer.Deserialize<Summary>(text, Json);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal static Verdict SelfCheck(IReadOnlyList<string> lines)
	{
		return Replay(lines).V;
	}

	internal static (Verdict V, TuneCtx? Ctx, TuneOutcome? Out, AmdRun.Setup? Amd, NvRun.Setup? Nv) Replay(IReadOnlyList<string> lines)
	{
		ReplayEvidenceContract.Evidence evidence = ReplayEvidenceContract.Read(lines);
		Summary summary = TryReadOutcome(lines);
		if (evidence.Kind != ReplayEvidenceContract.Kind.Invalid)
		{
			int? coveredLightVersion = evidence.CoveredLightVersion;
			if (!coveredLightVersion.HasValue || coveredLightVersion.GetValueOrDefault() <= 1)
			{
				NvRun.Setup? setup = TryReadSetup(lines);
				AmdRun.Setup? setup2 = ((!setup.HasValue) ? TryReadSetupAmd(lines) : null);
				if (!setup.HasValue && !setup2.HasValue)
				{
					return (V: new Verdict(Agrees: false, (evidence.CoveredLightVersion.GetValueOrDefault() == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQe(), summary, null, null), Ctx: null, Out: null, Amd: null, Nv: null);
				}
				if ((object)summary == null)
				{
					return (V: new Verdict(Agrees: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQf(), null, null, null), Ctx: null, Out: null, Amd: setup2, Nv: setup);
				}
				if ((object)summary != null && !summary.Finished)
				{
					Summary summary2 = summary;
					if (summary2.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CSl() || summary2.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQG())
					{
						Verdict item = new Verdict(Agrees: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQg() + summary2.Reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQH(), summary, null, null)
						{
							Interrupted = true
						};
						return (V: item, Ctx: null, Out: null, Amd: setup2, Nv: setup);
					}
				}
				JournalPort journalPort = JournalPort.FromLines(lines);
				TuneCtx tuneCtx = new TuneCtx();
				EngineTuning? tuning = setup?.Tuning ?? setup2?.Tuning;
				TuneOutcome tuneOutcome;
				if (setup.HasValue)
				{
					NvRun.Setup valueOrDefault = setup.GetValueOrDefault();
					tuneOutcome = TunePump.Drive(tuneCtx, NvRun.Run(tuneCtx, valueOrDefault, TuneEngine.Mutation.None), new LiveCardSink(journalPort, writesToRealSettings: false, null, tuning));
				}
				else
				{
					tuneOutcome = TunePump.Drive(tuneCtx, AmdRun.Run(tuneCtx, setup2.Value, TuneEngine.Mutation.None), new LiveCardSink(journalPort, writesToRealSettings: false, null, tuning));
				}
				TuneOutcome tuneOutcome2 = tuneOutcome;
				Summary summary3 = Summary.Of(tuneCtx, tuneOutcome2);
				if (journalPort.RanOutOfTape > 0 || journalPort.Divergences.Count > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQh());
					defaultInterpolatedStringHandler.AppendFormatted(journalPort.RanOutOfTape);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQI());
					defaultInterpolatedStringHandler.AppendFormatted(journalPort.Divergences.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQi());
					return (V: new Verdict(Agrees: false, defaultInterpolatedStringHandler.ToStringAndClear() + ((journalPort.Divergences.Count > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + journalPort.Divergences[0]) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), summary, summary3, journalPort), Ctx: null, Out: tuneOutcome2, Amd: setup2, Nv: setup);
				}
				bool flag = summary.Finished && !tuneOutcome2.Finished && tuneOutcome2.Reason == AbortReason.MeasurementUnavailable && tuneOutcome2.Failure.Kind == MeasurementFailureKind.CoverageUnavailable;
				if (flag)
				{
					string detail = tuneOutcome2.Failure.Detail;
					flag = ((detail == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQJ() || detail == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQj()) ? true : false);
				}
				if (flag && evidence.IsLegacyHeavyBurst)
				{
					Verdict item = new Verdict(Agrees: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQK() + tuneOutcome2.Failure.Detail, summary, summary3, journalPort)
					{
						LegacyEvidenceGap = true
					};
					return (V: item, Ctx: null, Out: tuneOutcome2, Amd: setup2, Nv: setup);
				}
				bool num = summary == summary3;
				return new ValueTuple<Verdict, TuneCtx, TuneOutcome, AmdRun.Setup?, NvRun.Setup?>(item2: (tuneCtx.Amd.HasValue || tuneCtx.Run.HasValue) ? tuneCtx : null, item1: new Verdict(num, num ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQM() + summary3.Brief()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQk() + summary.DiffAgainst(summary3) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQL() + summary.Brief() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQl() + summary3.Brief()), summary, summary3, journalPort), item3: tuneOutcome2, item4: setup2, item5: setup);
			}
		}
		return (V: new Verdict(Agrees: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eQE() + evidence.Why, summary, null, null), Ctx: null, Out: null, Amd: null, Nv: null);
	}

	internal static void WriteResult(RunJournal j, TuneResult r)
	{
		j.Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNc(), JsonSerializer.Serialize(ResultSummary.Of(r), Json));
	}

	internal static ResultSummary? TryReadResult(IEnumerable<string> lines)
	{
		return ReadResult(lines).Row;
	}

	internal static (ResultSummary? Row, int? Schema) ReadResult(IEnumerable<string> lines)
	{
		string text = StepObs(lines, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bNc());
		if (text == null)
		{
			return (Row: null, Schema: null);
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			JsonElement value;
			int value2;
			int num = ((jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duP(), out value) && value.TryGetInt32(out value2)) ? value2 : (-1));
			if (num != 3)
			{
				return (Row: null, Schema: num);
			}
			return (Row: JsonSerializer.Deserialize<ResultSummary>(text, Json), Schema: num);
		}
		catch (JsonException)
		{
			return (Row: null, Schema: null);
		}
	}
}
