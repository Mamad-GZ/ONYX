using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class AmdPortSelftest
{
	private sealed class Fake
	{
		internal AmdGpuPort.Readback Rb;

		internal bool ResetOk = true;

		internal bool CoreOk = true;

		internal bool VoltOk = true;

		internal bool PowerOk = true;

		internal bool MemOk = true;

		internal AmdGpuPort Build(AmdGpuPort.ReadbackTol tol)
		{
			return new AmdGpuPort((int _) => CoreOk, (int _) => VoltOk, (int _) => PowerOk, () => ResetOk, () => Rb, (int _, bool _) => default(BenchObserved), () => AbortReason.None, (int _) => MemOk, null, null, null, null, null, null, null, null, null, null, null, tol);
		}
	}

	private sealed class ProbeCard
	{
		internal int Value;

		internal int Grid = 1;

		internal bool Stale;

		internal Func<int, bool>? RefuseWrite;

		internal Func<int, bool>? RefuseRestore;

		internal Func<int, bool>? RestoreSticks;

		internal Func<int, int?>? ReadOverride;

		internal Func<int, int, int?>? ReadAt;

		internal readonly List<int> Writes = new List<int>();

		private int _restores;

		private int _reads;

		internal bool Write(int v)
		{
			Writes.Add(v);
			Func<int, bool> refuseWrite = RefuseWrite;
			if (refuseWrite != null && refuseWrite(v))
			{
				return false;
			}
			if (!Stale)
			{
				Value = Snap(v);
			}
			return true;
		}

		internal bool Restore(int v)
		{
			Writes.Add(v);
			_restores++;
			Func<int, bool> refuseRestore = RefuseRestore;
			if (refuseRestore != null && refuseRestore(_restores))
			{
				return false;
			}
			if (!Stale)
			{
				Func<int, bool> restoreSticks = RestoreSticks;
				if (restoreSticks == null || !restoreSticks(_restores))
				{
					Value = Snap(v);
				}
			}
			return true;
		}

		internal int? Read()
		{
			_reads++;
			Func<int, int, int?> readAt = ReadAt;
			if (readAt == null)
			{
				Func<int, int?> readOverride = ReadOverride;
				if (readOverride == null)
				{
					return Value;
				}
				return readOverride(Value);
			}
			return readAt(_reads, Value);
		}

		private int Snap(int v)
		{
			if (Grid > 1)
			{
				return (int)Math.Round((double)v / (double)Grid, MidpointRounding.AwayFromZero) * Grid;
			}
			return v;
		}
	}

	private sealed class OdnPowerCard
	{
		internal int Power;

		internal bool UnknownSticky;

		internal int? WeWrote;

		internal bool HeadRule;

		internal bool ResetWritesPower = true;

		internal readonly List<string> Trace = new List<string>();

		private bool SetPower(int pct)
		{
			Power = pct;
			WeWrote = ((pct == 0) ? null : new int?(pct));
			List<string> trace = Trace;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNY());
			defaultInterpolatedStringHandler.AppendFormatted(pct);
			trace.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}

		private bool Reset()
		{
			bool flag = (HeadRule ? (!UnknownSticky) : GpuTuneService.AmdRunResetIncludesPower(UnknownSticky, WeWrote));
			if (flag)
			{
				if (ResetWritesPower)
				{
					Power = 0;
				}
				WeWrote = GpuTuneService.AmdRunPowerMarkAfterReset(WeWrote, resetSeated: true, ResetWritesPower);
			}
			List<string> trace = Trace;
			string item = ((!flag) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkc() : (ResetWritesPower ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fyt()));
			trace.Add(item);
			return true;
		}

		internal AmdGpuPort Build()
		{
			return new AmdGpuPort((int _) => true, (int _) => true, SetPower, Reset, () => new AmdGpuPort.Readback(0, 0, Power, 0), (int _, bool _) => default(BenchObserved), () => AbortReason.None, (int _) => true, null, null, null, null, null, null, null, null, null, null, null, new AmdGpuPort.ReadbackTol(1, 1, 0, 5));
		}
	}

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		AmdGpuPort.ReadbackTol tol = new AmdGpuPort.ReadbackTol(1, 1, 0, 5);
		LeverWrite leverWrite = new Fake
		{
			Rb = new AmdGpuPort.Readback(29, 0, 0, 0)
		}.Build(tol).Write(new LeverSet(30000, 0, 0, 0, 0, 0));
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJo();
		bool flag2 = leverWrite.Seat != LeverSeat.Refused;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Why);
		Chk(text2, flag2, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite2 = new Fake
		{
			Rb = new AmdGpuPort.Readback(29, 0, 0, 0)
		}.Build(default(AmdGpuPort.ReadbackTol)).Write(new LeverSet(30000, 0, 0, 0, 0, 0));
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJQ();
		bool flag3 = leverWrite2.Seat == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Seat);
		Chk(text3, flag3, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite3 = new Fake
		{
			Rb = new AmdGpuPort.Readback(29, 0, 0, 0)
		}.Build(tol).Write(new LeverSet(200000, 0, 0, 0, 0, 0));
		string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJq();
		bool flag4 = leverWrite3.Seat == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Seat);
		Chk(text4, flag4, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite4 = new Fake
		{
			Rb = new AmdGpuPort.Readback(0, -29, 0, 0)
		}.Build(tol).Write(new LeverSet(0, 0, 0, 0, -30, 0));
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJR();
		bool flag5 = leverWrite4.Seat != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Why);
		Chk(text5, flag5, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite5 = new Fake
		{
			Rb = new AmdGpuPort.Readback(0, 0, 49, 0)
		}.Build(tol).Write(new LeverSet(0, 0, 0, 0, 0, 50));
		string text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJr();
		bool flag6 = leverWrite5.Seat == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite5.Seat);
		Chk(text6, flag6, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite6 = new Fake
		{
			Rb = new AmdGpuPort.Readback(30, 0, 0, 0)
		}.Build(tol).Write(new LeverSet(30000, 0, 0, 0, 0, 0));
		string text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJS();
		bool flag7 = leverWrite6.Seat != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite6.Seat);
		Chk(text7, flag7, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite7 = new Fake
		{
			Rb = new AmdGpuPort.Readback(null, 0, 0, 0)
		}.Build(tol).Write(new LeverSet(30000, 0, 0, 0, 0, 0));
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJs();
		bool flag8 = leverWrite7.Seat == LeverSeat.Unverified;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite7.Seat);
		Chk(text8, flag8, defaultInterpolatedStringHandler.ToStringAndClear());
		string text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJT();
		bool flag9 = AmdGpuService.StepOf(0) >= 1 && AmdGpuService.StepOf(8) >= 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJt());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.StepOf(0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJU());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.StepOf(8));
		Chk(text9, flag9, defaultInterpolatedStringHandler.ToStringAndClear());
		Rdna1ProbeRows(Chk);
		OdnPowerResetRows(Chk);
		string value;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJu());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJV());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJv());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJW());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value);
		return (fail != 0) ? 1 : 0;
		void Chk(string text, bool flag, string detail = "")
		{
			if (flag)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + text);
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
	}

	private static void Rdna1ProbeRows(Action<string, bool, string> chk)
	{
		AmdGpuService.Range rdna1 = new AmdGpuService.Range(1500, 2000, 1780);
		int num = AmdGpuService.ProbeRetryStepOf(0, overdriveN: false, userInitiated: true);
		int num2 = AmdGpuService.ProbeRetryStepOf(0, overdriveN: false, userInitiated: false);
		ProbeCard probeCard4 = new ProbeCard
		{
			Value = 1780,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome probeOutcome = Judge(probeCard4, 1780, 1, 0);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJX();
		bool arg2 = probeOutcome.Verdict == AmdGpuService.ProbeVerdict.NoLand && probeOutcome.Asked1 == 1779 && probeOutcome.Read1.GetValueOrDefault() == 1780 && !probeOutcome.Asked2.HasValue && W(probeCard4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJx() && !AmdGpuService.ProbeWritable(probeOutcome);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard4));
		chk(arg, arg2, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard5 = new ProbeCard
		{
			Value = 1780,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome probeOutcome2 = Judge(probeCard5, 1780, 1, num);
		string arg3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJy();
		bool arg4 = num == 10 && probeOutcome2.Verdict == AmdGpuService.ProbeVerdict.LandedOnRetry && W(probeCard5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJZ() && probeOutcome2.Read1.GetValueOrDefault() == 1780 && probeOutcome2.Read2.GetValueOrDefault() == 1770 && probeOutcome2.Grid == 5 && probeOutcome2.RestoreLanded && !probeOutcome2.LeftAt.HasValue && AmdGpuService.ProbeWritable(probeOutcome2);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJz());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard5));
		chk(arg3, arg4, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard6 = new ProbeCard
		{
			Value = 1820,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome value = Judge(probeCard6, 1820, 1, num);
		string arg5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjA();
		bool arg6 = value.Verdict == AmdGpuService.ProbeVerdict.LandedOnRetry && W(probeCard6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bja() && value.Grid == 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard6));
		chk(arg5, arg6, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard7 = new ProbeCard
		{
			Value = 1785,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome value2 = Judge(probeCard7, 1785, 1, num);
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjB(), value2.Verdict == AmdGpuService.ProbeVerdict.LandedOnRetry && value2.Read2.GetValueOrDefault() == 1775 && value2.Grid == 5, $"{value2}");
		ProbeCard probeCard8 = new ProbeCard
		{
			Value = 1780,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome probeOutcome3 = Judge(probeCard8, 1780, 1, num2);
		string arg7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjb();
		bool arg8 = num2 == 0 && probeCard8.Writes.Count == 2 && probeOutcome3.Verdict == AmdGpuService.ProbeVerdict.NoLand && !probeOutcome3.Asked2.HasValue && !AmdGpuService.SilentNoLand(probeOutcome3);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rs());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard8));
		chk(arg7, arg8, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard9 = new ProbeCard
		{
			Value = 1780,
			Stale = true
		};
		AmdGpuService.ProbeOutcome probeOutcome4 = Judge(probeCard9, 1780, 1, num);
		string arg9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjC();
		bool arg10 = probeOutcome4.Verdict == AmdGpuService.ProbeVerdict.NoLand && W(probeCard9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJZ() && probeOutcome4.Read2.GetValueOrDefault() == 1780 && probeOutcome4.RestoreLanded && AmdGpuService.SilentNoLand(probeOutcome4) && !AmdGpuService.ProbeWritable(probeOutcome4);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard9));
		chk(arg9, arg10, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard10 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			ReadOverride = (int v) => (v == 1770) ? 1779 : v
		};
		AmdGpuService.ProbeOutcome value3 = Judge(probeCard10, 1780, 1, num);
		ProbeCard probeCard11 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			ReadOverride = (int v) => (v == 1770) ? 1775 : v
		};
		AmdGpuService.ProbeOutcome value4 = Judge(probeCard11, 1780, 1, num);
		string arg11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjc();
		bool arg12 = value3.Verdict == AmdGpuService.ProbeVerdict.NoLand && value4.Verdict == AmdGpuService.ProbeVerdict.LandedOnRetry;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value4);
		chk(arg11, arg12, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard12 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			RefuseWrite = (int v) => v == 1779
		};
		AmdGpuService.ProbeOutcome value5 = Judge(probeCard12, 1780, 1, num);
		string arg13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjD();
		bool arg14 = value5.Verdict == AmdGpuService.ProbeVerdict.Refused && W(probeCard12) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjd() && !value5.Asked2.HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard12));
		chk(arg13, arg14, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard13 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			RefuseWrite = (int v) => v == 1770
		};
		AmdGpuService.ProbeOutcome value6 = Judge(probeCard13, 1780, 1, num);
		string arg15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjE();
		bool arg16 = value6.Verdict == AmdGpuService.ProbeVerdict.Refused && W(probeCard13) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bje() && value6.Asked2.GetValueOrDefault() == 1770;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard13));
		chk(arg15, arg16, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard14 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			RefuseRestore = (int n) => n == 1
		};
		AmdGpuService.ProbeOutcome probeOutcome5 = Judge(probeCard14, 1780, 1, num);
		string arg17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjF();
		bool arg18 = W(probeCard14) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJx() && probeOutcome5.Verdict == AmdGpuService.ProbeVerdict.NoLand && probeOutcome5.RestoreRefused && !probeOutcome5.RestoreLanded && !probeOutcome5.LeftAt.HasValue && !AmdGpuService.SilentNoLand(probeOutcome5);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard14));
		chk(arg17, arg18, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdGpuService.Range range2 = new AmdGpuService.Range(500, 3000, 2509);
		ProbeCard probeCard15 = new ProbeCard
		{
			Value = 2509,
			RefuseRestore = (int n) => n == 1
		};
		AmdGpuService.ProbeOutcome value7 = Judge(probeCard15, 2509, 1, num, range2);
		string arg19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjf();
		bool arg20 = value7.Verdict == AmdGpuService.ProbeVerdict.Landed && value7.LeftAt.GetValueOrDefault() == 2508 && W(probeCard15) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjG();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard15));
		chk(arg19, arg20, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard16 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			RestoreSticks = (int n) => n >= 2
		};
		AmdGpuService.ProbeOutcome probeOutcome6 = Judge(probeCard16, 1780, 1, num);
		string arg21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjg();
		bool arg22 = probeOutcome6.Verdict == AmdGpuService.ProbeVerdict.NoLand && W(probeCard16) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjH() && !probeOutcome6.RestoreLanded && !probeOutcome6.RestoreRefused && probeOutcome6.LeftAt.GetValueOrDefault() == 1770 && !AmdGpuService.ProbeWritable(probeOutcome6);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard16));
		chk(arg21, arg22, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard17 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			RefuseRestore = (int n) => n >= 2
		};
		AmdGpuService.ProbeOutcome probeOutcome7 = Judge(probeCard17, 1780, 1, num);
		string arg23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjh();
		bool arg24 = probeOutcome7.Verdict == AmdGpuService.ProbeVerdict.NoLand && probeOutcome7.LeftAt.GetValueOrDefault() == 1770 && probeOutcome7.RestoreRefused && W(probeCard17) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjH() && !AmdGpuService.SilentNoLand(probeOutcome7);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard17));
		chk(arg23, arg24, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjI(), !AmdGpuService.SilentNoLand(probeOutcome6) && AmdGpuService.RetryMovedNotReturned(probeOutcome6) && probeOutcome6.RetryStep == num, $"{probeOutcome6}");
		string arg25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bji();
		bool arg26 = AmdGpuService.SilentNoLand(probeOutcome4) && !AmdGpuService.SilentNoLand(probeOutcome4 with
		{
			RestoreLanded = false
		}) && !AmdGpuService.SilentNoLand(probeOutcome6 with
		{
			RestoreLanded = true
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.SilentNoLand(probeOutcome4));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.SilentNoLand(probeOutcome4 with
		{
			RestoreLanded = false
		}));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.SilentNoLand(probeOutcome6 with
		{
			RestoreLanded = true
		}));
		chk(arg25, arg26, defaultInterpolatedStringHandler.ToStringAndClear());
		string text = AmdGpuService.ProbeLogLine(0, 1780, 1, num, probeOutcome6);
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjJ(), text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjj()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjK()) && text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjk()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjL()) && AmdGpuService.ProbeLogLine(0, 1780, 1, num, probeOutcome4).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjL()), text);
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjl(), AmdGpuService.ProbeFailLabel(probeOutcome6) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjM() && AmdGpuService.ProbeFailLabel(probeOutcome7) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjm(), AmdGpuService.ProbeFailLabel(probeOutcome6) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg() + AmdGpuService.ProbeFailLabel(probeOutcome7));
		ProbeCard probeCard18 = new ProbeCard
		{
			Value = 1830,
			Grid = 5,
			RestoreSticks = (int n) => n >= 2
		};
		AmdGpuService.ProbeOutcome probeOutcome8 = Judge(probeCard18, 1830, 1, num);
		string arg27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjN();
		bool arg28 = AmdGpuService.ProbeNotesLeftAt(probeOutcome6, 1780, rdna1, 15).GetValueOrDefault() == 1770 && probeOutcome8.LeftAt.GetValueOrDefault() == 1820 && !AmdGpuService.ProbeNotesLeftAt(probeOutcome8, 1830, rdna1, 15).HasValue;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeNotesLeftAt(probeOutcome6, 1780, rdna1, 15));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeNotesLeftAt(probeOutcome8, 1830, rdna1, 15));
		chk(arg27, arg28, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjn(), !AmdGpuService.ProbeNotesLeftAt(probeOutcome4, 1780, rdna1, 15).HasValue && !AmdGpuService.ProbeNotesLeftAt(probeOutcome7, 1780, rdna1, 15).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		ProbeCard probeCard19 = new ProbeCard
		{
			Value = 2509
		};
		AmdGpuService.ProbeOutcome value8 = Judge(probeCard19, 2509, 1, num, range2);
		string arg29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjO();
		bool arg30 = value8.Verdict == AmdGpuService.ProbeVerdict.Landed && W(probeCard19) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjG() && !value8.Asked2.HasValue && value8.Grid == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard19));
		chk(arg29, arg30, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard20 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			ReadOverride = (int _) => (int?)null
		};
		AmdGpuService.ProbeOutcome value9 = Judge(probeCard20, 1780, 1, num);
		string arg31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjo();
		bool arg32 = value9.Verdict == AmdGpuService.ProbeVerdict.Unreadable && W(probeCard20) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJx();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJY());
		defaultInterpolatedStringHandler.AppendFormatted(W(probeCard20));
		chk(arg31, arg32, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjP(), AmdGpuService.ProbeRetryStepOf(0, overdriveN: true, userInitiated: true) == 0 && AmdGpuService.ProbeRetryStepOf(37, overdriveN: false, userInitiated: true) == 0 && AmdGpuService.ProbeRetryStepOf(9, overdriveN: false, userInitiated: true) == 0 && num2 == 0 && num == 10, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string arg33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjp();
		bool arg34 = AmdGpuService.ProbeFailLabel(probeOutcome4) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjQ() && AmdGpuService.ProbeFailLabel(probeOutcome3) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjq() && AmdGpuService.ProbeFailLabel(value5) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjR() && AmdGpuService.ProbeFailLabel(value9) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjr();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 4);
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeFailLabel(probeOutcome4));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeFailLabel(probeOutcome3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeFailLabel(value5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.ProbeFailLabel(value9));
		chk(arg33, arg34, defaultInterpolatedStringHandler.ToStringAndClear());
		string text2 = AmdGpuService.ProbeLogLine(0, 1780, 1, 10, probeOutcome2);
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjS(), text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjs()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjT()) && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjt()), text2);
		int hintCalls = 0;
		int[] needed = new int[3] { 0, 37, 9 };
		bool nirvana = AmdGpuService.IsRdna1Name(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjU());
		AmdGpuService.ProbeOutcome value10 = new AmdGpuService.ProbeOutcome(AmdGpuService.ProbeVerdict.Landed, 99, 99, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		hintCalls = 0;
		GpuTuneService.AmdCoreGateVerdict value11 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = value10
		});
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bju(), value11.Block == null && hintCalls == 0 && value11.SilentIds.Length == 1 && value11.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjV()), $"{value11}");
		hintCalls = 0;
		GpuTuneService.AmdCoreGateVerdict value12 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome3 });
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjv(), value12.Block != null && !Blames(value12.Block) && hintCalls == 0, $"{value12}");
		GpuTuneService.AmdCoreGateVerdict value13 = Gate(any: false, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome4 });
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjW(), value13.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && !Blames(value13.Block), $"{value13}");
		ProbeCard probeCard21 = new ProbeCard
		{
			Value = 1125,
			Stale = true
		};
		AmdGpuService.ProbeOutcome value14 = Judge(probeCard21, 1125, 5, AmdGpuService.ProbeRetryStepOf(0, overdriveN: true, userInitiated: true), new AmdGpuService.Range(1000, 1500, 1125));
		hintCalls = 0;
		GpuTuneService.AmdCoreGateVerdict value15 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value14 });
		string arg35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjX();
		bool arg36 = !value14.Asked2.HasValue && value15.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && hintCalls == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value14);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value15);
		chk(arg35, arg36, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard22 = new ProbeCard
		{
			Value = 1175,
			Stale = true
		};
		AmdGpuService.ProbeOutcome value16 = Judge(probeCard22, 1175, 1, AmdGpuService.ProbeRetryStepOf(37, overdriveN: false, userInitiated: true), new AmdGpuService.Range(825, 1175, 1175), 37);
		GpuTuneService.AmdCoreGateVerdict value17 = Gate(any: true, new int[1] { 37 }, new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = value10,
			[37] = value16
		});
		string arg37 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjx();
		bool arg38 = value16.Verdict == AmdGpuService.ProbeVerdict.NoLand && !value16.Asked2.HasValue && value17.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value17);
		chk(arg37, arg38, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value5 }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjY());
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict2 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value5 }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjY(), () => (string?)null);
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict3 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value5 }, null, () => (string?)null);
		string arg39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjy();
		int num3;
		if (amdCoreGateVerdict.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ() && amdCoreGateVerdict.DriverRefused)
		{
			string block = amdCoreGateVerdict2.Block;
			if (block != null && block.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjz()) && !block.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKA()))
			{
				string block2 = amdCoreGateVerdict3.Block;
				if (block2 != null && !block2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKA()))
				{
					num3 = ((!block2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKa())) ? 1 : 0);
					goto IL_15e2;
				}
			}
		}
		num3 = 0;
		goto IL_15e2;
		IL_15e2:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict.Block);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict2.Block);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict3.Block);
		chk(arg39, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.AmdCoreGateVerdict value18 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome5 });
		GpuTuneService.AmdCoreGateVerdict value19 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome7 });
		string arg40 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKB();
		bool arg41 = value18.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ() && value19.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value19);
		chk(arg40, arg41, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.AmdCoreGateVerdict value20 = Gate(any: false, Array.Empty<int>(), new Dictionary<int, AmdGpuService.ProbeOutcome>());
		GpuTuneService.AmdCoreGateVerdict value21 = Gate(any: true, Array.Empty<int>(), new Dictionary<int, AmdGpuService.ProbeOutcome>());
		string arg42 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKb();
		bool arg43 = value20.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ() && value20.Evidence.Length > 0 && value21.Block == null && value21.Evidence.Length == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value21);
		chk(arg42, arg43, defaultInterpolatedStringHandler.ToStringAndClear());
		AmdGpuService.ProbeOutcome value22 = new AmdGpuService.ProbeOutcome(AmdGpuService.ProbeVerdict.Refused, 98, null, null, null, null, RestoreLanded: true, RestoreRefused: false, 1);
		GpuTuneService.AmdCoreGateVerdict value23 = Gate(any: true, new int[2] { 0, 9 }, new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = value22
		});
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKC(), value23.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ() && value23.SilentIds.Length == 1, $"{value23}");
		GpuTuneService.AmdCoreGateVerdict value24 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value9 });
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKc(), value24.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw(), $"{value24}");
		hintCalls = 0;
		GpuTuneService.AmdCoreGateVerdict value25 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome6,
			[9] = value10
		});
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKD(), value25.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && hintCalls == 0 && !value25.DriverRefused && value25.SilentIds.Length == 0, $"{value25}");
		string[] array = new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKd(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKe(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKf(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKG(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKg()
		};
		string[] array2 = new string[10]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKj(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			null
		};
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKk(), Array.TrueForAll(array, (string n) => AmdGpuService.IsRdna1Name(n)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), Array.FindAll(array, (string n) => !AmdGpuService.IsRdna1Name(n))));
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKL(), Array.TrueForAll(array2, (string n) => !AmdGpuService.IsRdna1Name(n)), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), Array.FindAll(array2, (string n) => AmdGpuService.IsRdna1Name(n))));
		hintCalls = 0;
		GpuTuneService.AmdCoreGateVerdict value26 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = value10
		}, null, null, AmdGpuService.IsRdna1Name(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjU()));
		GpuTuneService.AmdCoreGateVerdict value27 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = value10
		}, null, null, AmdGpuService.IsRdna1Name(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKH()));
		GpuTuneService.AmdCoreGateVerdict value28 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = value10
		}, null, null, AmdGpuService.IsRdna1Name(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoU()));
		string arg44 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKl();
		bool arg45 = value26.Block == null && value27.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && value28.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && hintCalls == 0 && !value27.DriverRefused && value27.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKM()) && value27.SilentIds.Length == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
		defaultInterpolatedStringHandler.AppendFormatted(value26);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value27);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value28);
		chk(arg44, arg45, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard23 = new ProbeCard
		{
			Value = 50
		};
		AmdGpuService.ProbeOutcome probeOutcome9 = Judge(probeCard23, 50, 1, 0, new AmdGpuService.Range(50, 50, 50), 9);
		GpuTuneService.AmdCoreGateVerdict value29 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome4,
			[9] = probeOutcome9
		});
		GpuTuneService.AmdCoreGateVerdict value30 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome4 });
		string arg46 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKm();
		bool arg47 = probeOutcome9.Verdict == AmdGpuService.ProbeVerdict.Untestable && AmdGpuService.ProbeWritable(probeOutcome9) && !AmdGpuService.ProvenWritable(probeOutcome9) && probeCard23.Writes.Count == 0 && value29.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && value30.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value29);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(value30);
		chk(arg46, arg47, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKN(), value11.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKn()) && value11.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKO()) && !value11.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKo()), value11.Evidence);
		GpuTuneService.AmdCoreGateVerdict value31 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome3,
			[9] = value10
		});
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict4 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome3,
			[9] = value10
		}, null, null, false);
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict5 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = value5,
			[9] = value10
		});
		GpuTuneService.AmdCoreGateVerdict amdCoreGateVerdict6 = Gate(any: true, new int[1], new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome3 });
		string arg48 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKP();
		bool arg49 = value31.Block == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjw() && value31.PressRetries && value31.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKp()) && !amdCoreGateVerdict4.PressRetries && !amdCoreGateVerdict5.PressRetries && !amdCoreGateVerdict6.PressRetries && !value12.PressRetries;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 4);
		defaultInterpolatedStringHandler.AppendFormatted(value31);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict4.PressRetries);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict5.PressRetries);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(amdCoreGateVerdict6.PressRetries);
		chk(arg48, arg49, defaultInterpolatedStringHandler.ToStringAndClear());
		string text3 = HardwareReport.TuneReadinessLine(value31.Block, value31.PressRetries);
		string text4 = HardwareReport.TuneReadinessLine(amdCoreGateVerdict4.Block, amdCoreGateVerdict4.PressRetries);
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKQ(), text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKq()) && !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKR()) && text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKr()) && HardwareReport.TuneReadinessLine(null, pressRetries: false).EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKS()), text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKs() + text4);
		int num4 = AmdGpuService.CoreSeatToleranceMhz(overdriveN: false, 1, 5);
		int num5 = AmdGpuService.CoreSeatToleranceMhz(overdriveN: false, 1, 1);
		int num6 = AmdGpuService.CoreSeatToleranceMhz(overdriveN: true, 5, 5);
		string arg50 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKT();
		bool arg51 = num4 == 4 && num5 == 1 && num6 == 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num6);
		chk(arg50, arg51, defaultInterpolatedStringHandler.ToStringAndClear());
		string arg52 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKt();
		bool arg53 = Seat(5, 30, num4, dead: false) != 0 && Seat(5, -7, num4, dead: false) != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, 30, num4, dead: false));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, -7, num4, dead: false));
		chk(arg52, arg53, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKU(), Seat(5, -7, num5, dead: false) == LeverSeat.Refused, $"{Seat(5, -7, num5, dead: false)}");
		string arg54 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKu();
		bool arg55 = Seat(5, 30, num4, dead: true) == LeverSeat.Refused && Seat(5, -5, num4, dead: true) == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, 30, num4, dead: true));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, -5, num4, dead: true));
		chk(arg54, arg55, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKV(), Seat(5, -5, 5, dead: true) != LeverSeat.Refused, $"{Seat(5, -5, 5, dead: true)}");
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKv(), Seat(1, 30, num5, dead: false) != 0 && Seat(1, 30, num5, dead: true) == LeverSeat.Refused, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string arg56 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKW();
		bool arg57 = Seat(5, 7, num4, dead: false) != 0 && Seat(5, 7, num4, dead: false, roundUp: true) != 0 && Seat(5, -7, num4, dead: false, roundUp: true) != 0 && Seat(5, 30, num4, dead: false, roundUp: true) != LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, 7, num4, dead: false));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, 7, num4, dead: false, roundUp: true));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, -7, num4, dead: false, roundUp: true));
		chk(arg56, arg57, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKw(), Seat(5, 7, 2, dead: false, roundUp: true) == LeverSeat.Refused, $"{Seat(5, 7, 2, dead: false, roundUp: true)}");
		string arg58 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKX();
		bool arg59 = Seat(5, 5, num4, dead: true) == LeverSeat.Refused && Seat(5, -5, num4, dead: true) == LeverSeat.Refused && Seat(5, 5, num4, dead: true, roundUp: true) == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, 5, num4, dead: true));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Seat(5, -5, num4, dead: true));
		chk(arg58, arg59, defaultInterpolatedStringHandler.ToStringAndClear());
		int num7 = (int)(EngineTuningEnvelope.Keys.First((EngineTuningEnvelope.Key k) => k.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVs()).Min / 1000.0);
		string arg60 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKx();
		bool arg61 = num7 == 15 && num4 * 2 < num7 && Seat(5, 15, num4, dead: true) == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKY());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKy());
		defaultInterpolatedStringHandler.AppendFormatted(num7);
		chk(arg60, arg61, defaultInterpolatedStringHandler.ToStringAndClear());
		chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKZ(), AmdGpuService.StepOfOd8(0, 5) == 5 && AmdGpuService.StepOfOd8(0, 1) == 1 && AmdGpuService.StepOfOd8(8, 1) == 5 && AmdGpuService.StepOfOd8(37, 5) == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		Dictionary<int, int> dictionary = AmdGpuService.LearnGrids(new Dictionary<int, AmdGpuService.ProbeOutcome>
		{
			[0] = probeOutcome2,
			[9] = value10
		});
		Dictionary<int, int> dictionary2 = AmdGpuService.LearnGrids(new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome4 });
		string arg62 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKz();
		bool arg63 = dictionary.Count == 1 && dictionary[0] == 5 && dictionary2.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(dictionary.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(dictionary2.Count);
		chk(arg62, arg63, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard24 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			ReadAt = (int n, int v) => (n == 3) ? 1778 : v
		};
		AmdGpuService.ProbeOutcome probeOutcome10 = Judge(probeCard24, 1780, 1, num);
		Dictionary<int, int> dictionary3 = AmdGpuService.LearnGrids(new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = probeOutcome10 });
		string arg64 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkA();
		bool arg65 = probeOutcome10.Verdict == AmdGpuService.ProbeVerdict.LandedOnRetry && probeOutcome10.Grid == 1 && AmdGpuService.ProbeWritable(probeOutcome10) && dictionary3.Count == 0 && probeOutcome2.Grid == 5;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendFormatted(probeOutcome10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bka());
		defaultInterpolatedStringHandler.AppendFormatted(dictionary3.Count);
		chk(arg64, arg65, defaultInterpolatedStringHandler.ToStringAndClear());
		ProbeCard probeCard25 = new ProbeCard
		{
			Value = 1780,
			Grid = 5
		};
		AmdGpuService.ProbeOutcome value32 = Judge(probeCard25, 1780, 5, num);
		ProbeCard probeCard26 = new ProbeCard
		{
			Value = 1780,
			Grid = 5,
			ReadAt = (int n, int v) => (n == 1) ? 1777 : v
		};
		AmdGpuService.ProbeOutcome value33 = Judge(probeCard26, 1780, 5, num);
		Dictionary<int, int> dictionary4 = AmdGpuService.LearnGrids(new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value32 });
		Dictionary<int, int> dictionary5 = AmdGpuService.LearnGrids(new Dictionary<int, AmdGpuService.ProbeOutcome> { [0] = value33 });
		string arg66 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkB();
		bool arg67 = value32.Verdict == AmdGpuService.ProbeVerdict.Landed && W(probeCard25) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkb() && dictionary4.Count == 1 && dictionary4[0] == 5 && value33.Verdict == AmdGpuService.ProbeVerdict.Landed && value33.Grid == 1 && dictionary5.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(value32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(value33);
		chk(arg66, arg67, defaultInterpolatedStringHandler.ToStringAndClear());
		static bool Blames(string? s)
		{
			if (s != null)
			{
				if (!s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bko()))
				{
					return s.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkP());
				}
				return true;
			}
			return false;
		}
		GpuTuneService.AmdCoreGateVerdict Gate(bool any, int[] blocked, Dictionary<int, AmdGpuService.ProbeOutcome> m, string? err = null, Func<string?>? hint = null, bool? flag = null)
		{
			AmdGpuService.ProbeOutcome value34;
			return GpuTuneService.AmdCoreWriteGate(any, needed, blocked, flag.GetValueOrDefault(nirvana), (int id) => m.TryGetValue(id, out value34) ? new AmdGpuService.ProbeOutcome?(value34) : null, err, hint ?? new Func<string>(Hint));
		}
		string? Hint()
		{
			hintCalls++;
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BjZ();
		}
		AmdGpuService.ProbeOutcome Judge(ProbeCard probeCard3, int cur, int step, int retry, AmdGpuService.Range? range = null, int id = 0)
		{
			return AmdGpuService.JudgeWriteProbe(id, range ?? rdna1, cur, step, retry, probeCard3.Write, probeCard3.Read, probeCard3.Restore);
		}
		static LeverSeat Seat(int grid, int askMhz, int coreTol, bool dead, bool roundUp = false)
		{
			int? core = 0;
			return new AmdGpuPort(delegate(int mhz)
			{
				if (!dead)
				{
					core = (roundUp ? ((int)Math.Ceiling((double)mhz / (double)grid)) : ((int)Math.Round((double)mhz / (double)grid, MidpointRounding.AwayFromZero))) * grid;
				}
				return true;
			}, (int _) => true, (int _) => true, delegate
			{
				core = 0;
				return true;
			}, () => new AmdGpuPort.Readback(core, 0, 0, 0), (int _, bool _) => default(BenchObserved), () => AbortReason.None, (int _) => true, null, null, null, null, null, null, null, null, null, null, null, new AmdGpuPort.ReadbackTol(coreTol, 1, 0, 5)).Write(new LeverSet(askMhz * 1000, 0, 0, 0, 0, 0)).Seat;
		}
		static string W(ProbeCard probeCard3)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), probeCard3.Writes);
		}
	}

	private static void OdnPowerResetRows(Action<string, bool, string> chk)
	{
		OdnPowerCard odnPowerCard = new OdnPowerCard
		{
			UnknownSticky = true
		};
		LeverWrite leverWrite = odnPowerCard.Build().Write(new LeverSet(0, 0, 0, 0, 0, -50));
		LeverWrite leverWrite2 = odnPowerCard.Build().Write(LeverSet.Stock);
		string arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkC();
		bool arg2 = leverWrite.Seat != 0 && leverWrite2.Seat != 0 && odnPowerCard.Power == 0 && odnPowerCard.Trace.SequenceEqual(new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkD(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkd()
		});
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(odnPowerCard.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), odnPowerCard.Trace));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		chk(arg, arg2, defaultInterpolatedStringHandler.ToStringAndClear());
		OdnPowerCard odnPowerCard2 = new OdnPowerCard
		{
			UnknownSticky = true,
			HeadRule = true
		};
		LeverWrite leverWrite3 = odnPowerCard2.Build().Write(new LeverSet(0, 0, 0, 0, 0, -50));
		LeverWrite leverWrite4 = odnPowerCard2.Build().Write(LeverSet.Stock);
		string arg3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkG();
		bool arg4 = leverWrite3.Seat != 0 && leverWrite4.Seat == LeverSeat.Refused && odnPowerCard2.Power == -50 && AmdGpuPort.RefusedKind(leverWrite4.Why) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkg();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(leverWrite4.Why));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(odnPowerCard2.Power);
		chk(arg3, arg4, defaultInterpolatedStringHandler.ToStringAndClear());
		OdnPowerCard odnPowerCard3 = new OdnPowerCard
		{
			UnknownSticky = true,
			Power = -50
		};
		LeverWrite leverWrite5 = odnPowerCard3.Build().Write(LeverSet.Stock);
		string arg5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkH();
		bool arg6 = odnPowerCard3.Power == -50 && leverWrite5.Seat == LeverSeat.Refused && odnPowerCard3.Trace.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkc() });
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite5.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(odnPowerCard3.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), odnPowerCard3.Trace));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		chk(arg5, arg6, defaultInterpolatedStringHandler.ToStringAndClear());
		(OdnPowerCard, LeverSeat?, LeverWrite, int, int[], int) tuple = OdnRun(powerStockKnown: false, floorIgnoresTheReset: false);
		(OdnPowerCard, LeverSeat?, LeverWrite, int, int[], int) tuple2 = OdnRun(powerStockKnown: true, floorIgnoresTheReset: false);
		(OdnPowerCard, LeverSeat?, LeverWrite, int, int[], int) tuple3 = OdnRun(powerStockKnown: false, floorIgnoresTheReset: true);
		string arg7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkI();
		int num;
		if (tuple.Item4 == 0 && tuple.Item5.Length == 0 && tuple.Item6 == 0)
		{
			LeverSeat? item = tuple.Item2;
			if (!item.HasValue && tuple.Item3.Seat != 0 && tuple.Item1.Power == 0)
			{
				int? weWrote = tuple.Item1.WeWrote;
				if (!weWrote.HasValue && tuple2.Item4 == -50 && tuple2.Item5.SequenceEqual(new int[3] { -50, -25, -12 }) && tuple2.Item6 == -10 && tuple2.Item2.GetValueOrDefault() == LeverSeat.Seated && tuple2.Item3.Seat != 0 && tuple2.Item1.Power == 0)
				{
					weWrote = tuple2.Item1.WeWrote;
					if (!weWrote.HasValue && tuple3.Item2.GetValueOrDefault() == LeverSeat.Seated && tuple3.Item3.Seat == LeverSeat.Refused && AmdGpuPort.RefusedKind(tuple3.Item3.Why) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkg() && tuple3.Item1.Power == -50)
					{
						num = ((tuple3.Item1.WeWrote.GetValueOrDefault() == -50) ? 1 : 0);
						goto IL_0489;
					}
				}
			}
		}
		num = 0;
		goto IL_0489;
		IL_0489:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(202, 16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bki());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkJ());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), tuple.Item5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkj());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkE());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item2?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bke());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkk());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), tuple.Item1.Trace));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkL());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkl());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), tuple2.Item5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkM());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkm());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1.WeWrote?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkN());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(AmdGpuPort.RefusedKind(tuple3.Item3.Why));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item1.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkn());
		defaultInterpolatedStringHandler.AppendFormatted(tuple3.Item1.WeWrote?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw());
		chk(arg7, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		OdnPowerCard odnPowerCard4 = new OdnPowerCard
		{
			UnknownSticky = false,
			Power = -50
		};
		LeverWrite leverWrite6 = odnPowerCard4.Build().Write(LeverSet.Stock);
		string arg8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkO();
		bool arg9 = odnPowerCard4.Power == 0 && leverWrite6.Seat != 0 && odnPowerCard4.Trace.SequenceEqual(new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkd() });
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkh());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite6.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BkF());
		defaultInterpolatedStringHandler.AppendFormatted(odnPowerCard4.Power);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bkf());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa(), odnPowerCard4.Trace));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		chk(arg8, arg9, defaultInterpolatedStringHandler.ToStringAndClear());
		static (OdnPowerCard Card, LeverSeat? Pin, LeverWrite Base, int Floor, int[] Ladder, int SoftPower) OdnRun(bool powerStockKnown, bool floorIgnoresTheReset)
		{
			OdnPowerCard odnPowerCard5 = new OdnPowerCard
			{
				ResetWritesPower = powerStockKnown
			};
			int num2 = (floorIgnoresTheReset ? (-50) : GpuTuneService.AmdRunPowerFloorPct(-50, GpuTuneService.AmdResetWritesPower(isOverdriveN: true, powerStockKnown)));
			int[] array = AmdPowerCoolPhase.Ladder(num2);
			LeverSeat? item2 = null;
			if (array.Length != 0)
			{
				item2 = odnPowerCard5.Build().Write(new LeverSet(0, 0, 0, 0, 0, array[0])).Seat;
			}
			return (Card: odnPowerCard5, Pin: item2, Base: odnPowerCard5.Build().Write(LeverSet.Stock), Floor: num2, Ladder: array, SoftPower: AmdPairedPhase.SoftPowerPin(num2));
		}
	}
}
