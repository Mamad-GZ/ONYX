using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class MemPortSelftest
{
	private sealed class FakeCard
	{
		internal int MemKhz;

		internal readonly List<int> Writes = new List<int>();

		internal readonly List<int> BenchAt = new List<int>();

		internal int RefuseAtKhz = int.MaxValue;

		internal int ClampKhz = int.MaxValue;

		internal int QuantizeDownKhz;

		internal int CrashAtKhz = int.MaxValue;

		internal bool ReadbackOk = true;

		internal int CancelAfterBenches = -1;

		internal int WarmUps;

		internal int ResetLandsKhz;

		internal int GridKhz;

		internal int Marker = -1;

		internal readonly List<int> MarkerAtWrite = new List<int>();

		internal int UnreadableAtKhz = -1;

		internal bool RefuseResetOnce;

		internal bool Write(int khz)
		{
			Writes.Add(khz);
			MarkerAtWrite.Add(Marker);
			if (khz == 0 && RefuseResetOnce)
			{
				RefuseResetOnce = false;
				return false;
			}
			if (khz >= RefuseAtKhz)
			{
				return false;
			}
			if (khz == 0)
			{
				MemKhz = ResetLandsKhz;
				return true;
			}
			int num = Math.Min(khz, ClampKhz) - QuantizeDownKhz;
			if (GridKhz > 0)
			{
				num = (int)Math.Round((double)num / (double)GridKhz, MidpointRounding.AwayFromZero) * GridKhz;
			}
			MemKhz = Math.Max(0, num);
			return true;
		}

		internal (bool Ok, int DeltaKhz) Read()
		{
			return (Ok: ReadbackOk && MemKhz != UnreadableAtKhz, DeltaKhz: MemKhz);
		}

		internal static double GbpsAt(int khz)
		{
			return 220.0 * (1.0 + (double)khz / 1000.0 * 0.0002);
		}

		internal MemObserved Bench(int seconds)
		{
			BenchAt.Add(MemKhz);
			if (MemKhz >= CrashAtKhz)
			{
				return new MemObserved(0.0, -1L, Ok: false);
			}
			return new MemObserved(GbpsAt(MemKhz), 0L, Ok: true);
		}

		internal AbortReason Abort()
		{
			if (CancelAfterBenches < 0 || BenchAt.Count < CancelAfterBenches)
			{
				return AbortReason.None;
			}
			return AbortReason.Cancelled;
		}
	}

	private sealed class HelperTape
	{
		internal readonly List<string> Ops = new List<string>();

		internal bool NoNvidiaDriver;

		internal int CoreKhz;

		internal NetworkHelperClient Client()
		{
			return new NetworkHelperClient
			{
				HarnessTransport = Reply
			};
		}

		private NetworkHelperClient.HelperResponse Reply(string op, int? value)
		{
			List<string> ops = Ops;
			string item;
			if (value.HasValue)
			{
				int valueOrDefault = value.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(op);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				item = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				item = op;
			}
			ops.Add(item);
			if (NoNvidiaDriver)
			{
				if (!op.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECC(), StringComparison.Ordinal))
				{
					return new NetworkHelperClient.HelperResponse
					{
						Ok = false,
						Op = op,
						Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBz()
					};
				}
				return new NetworkHelperClient.HelperResponse
				{
					Ok = false,
					Op = op,
					Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbA()
				};
			}
			if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebz())
			{
				CoreKhz = value.GetValueOrDefault();
			}
			if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL()))
			{
				return new NetworkHelperClient.HelperResponse
				{
					Ok = true,
					Op = op
				};
			}
			return new NetworkHelperClient.HelperResponse
			{
				Ok = true,
				Op = op,
				Value = CoreKhz,
				Supported = true
			};
		}
	}

	private static readonly VramPhase.Setup Polaris = new VramPhase.Setup(50000, 150000, 50000);

	private static NvGpuPort Port(FakeCard c, bool isAmd, NetworkHelperClient? helper, int gridMhz = 5)
	{
		var (memSeatTolKhz, memFactoryTolKhz) = GpuTuneService.AmdMemTolerancesKhz(gridMhz, Math.Max(15, gridMhz));
		return GpuTuneService.NewMemPort(isAmd, helper, delegate
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fba());
		}, c.Abort, c.Bench, c.Write, c.Read, delegate
		{
			c.WarmUps++;
		}, memSeatTolKhz, memFactoryTolKhz, null, null, delegate(int k)
		{
			c.Marker = k;
		});
	}

	private static (TuneCtx Ctx, TuneOutcome Out) Drive(FakeCard c, bool isAmd, NetworkHelperClient? helper, int gridMhz = 5)
	{
		TuneCtx tuneCtx = new TuneCtx();
		TuneOutcome item = TunePump.Drive(tuneCtx, GpuTuneService.MemRun(tuneCtx, Polaris, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null), new LiveCardSink(Port(c, isAmd, helper, gridMhz)));
		return (Ctx: tuneCtx, Out: item);
	}

	internal static int Run()
	{
		int pass = 0;
		int fail = 0;
		int off = GpuTuneService.MemFinalOffsetKhz(150000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null);
		int[] obj = new int[12]
		{
			50000, 100000, 150000, 0, 0, 0, 0, 0, 0, 0,
			0, 0
		};
		obj[4] = off;
		obj[6] = off;
		obj[8] = off;
		obj[10] = off;
		int[] second = obj;
		HelperTape helperTape = new HelperTape
		{
			NoNvidiaDriver = true
		};
		FakeCard fakeCard = new FakeCard();
		VramPhase.Outcome? vram = Drive(fakeCard, isAmd: false, helperTape.Client()).Ctx.Vram;
		string text13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEh();
		int num;
		if (vram.HasValue)
		{
			VramPhase.Outcome valueOrDefault = vram.GetValueOrDefault();
			if (valueOrDefault.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && valueOrDefault.StepsTested == 0 && vram.Value.RefusalWhy == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEI())
			{
				num = ((fakeCard.Writes.Count == 0) ? 1 : 0);
				goto IL_1348;
			}
		}
		num = 0;
		goto IL_1348;
		IL_2645:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEN());
		(bool, bool) tuple;
		defaultInterpolatedStringHandler.AppendFormatted(tuple);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
		(bool, bool) tuple2;
		defaultInterpolatedStringHandler.AppendFormatted(tuple2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeK());
		(bool, bool) tuple3;
		defaultInterpolatedStringHandler.AppendFormatted(tuple3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cek());
		(bool, bool) tuple4;
		defaultInterpolatedStringHandler.AppendFormatted(tuple4);
		string text14;
		int num2;
		Chk(text14, (byte)num2 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(bool, bool) tuple5 = GpuTuneService.AmdPreflightLeverRole(9, blocking: true, memRun: true);
		(bool, bool) tuple6 = GpuTuneService.AmdPreflightLeverRole(9, blocking: true, memRun: false);
		bool flag5 = GpuTuneService.AmdPreflightResetIsVramOnly(OursIds(memRun: true));
		bool flag6 = GpuTuneService.AmdPreflightResetIsVramOnly(OursIds(memRun: false));
		string text15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeL();
		(bool, bool) tuple7 = tuple5;
		int num3;
		if (!tuple7.Item1 && !tuple7.Item2)
		{
			tuple7 = tuple6;
			num3 = ((tuple7.Item1 && tuple7.Item2) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		bool flag7 = ((uint)num3 & (flag5 ? 1u : 0u)) != 0 && !flag6;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cel());
		defaultInterpolatedStringHandler.AppendFormatted(tuple5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeM());
		defaultInterpolatedStringHandler.AppendFormatted(tuple6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cem());
		defaultInterpolatedStringHandler.AppendFormatted(flag5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeN());
		defaultInterpolatedStringHandler.AppendFormatted(flag6);
		Chk(text15, flag7, defaultInterpolatedStringHandler.ToStringAndClear());
		List<int> list16 = new List<int>();
		string text16 = Probe(2004, acceptPositive: false, null, list16);
		List<int> list17 = new List<int>();
		string text17 = Probe(2000, acceptPositive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen(), list17);
		List<int> list18 = new List<int>();
		string text18 = Probe(2000, acceptPositive: true, null, list18);
		List<int> list19 = new List<int>();
		string text19 = Probe(null, acceptPositive: false, null, list19);
		List<int> list20 = new List<int>();
		string text20 = Probe(2050, acceptPositive: false, null, list20);
		string text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeO();
		int num4 = ((text16 != null && text16.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjz()) && list16.SequenceEqual(new int[2] { 5000, 0 })) ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceo());
		defaultInterpolatedStringHandler.AppendFormatted(text16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(list16));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text21, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		string text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeP();
		bool flag8 = text17 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen() && list17.SequenceEqual(new int[2] { 5000, 0 });
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceo());
		defaultInterpolatedStringHandler.AppendFormatted(text17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(list17));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text22, flag8, defaultInterpolatedStringHandler.ToStringAndClear());
		string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cep();
		bool flag9 = text18 == null && list18.SequenceEqual(new int[2] { 5000, 0 });
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceo());
		defaultInterpolatedStringHandler.AppendFormatted(text18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(list18));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text23, flag9, defaultInterpolatedStringHandler.ToStringAndClear());
		string text24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeQ();
		bool flag10 = text19 == null && list19.Count == 0 && text20 == null && list20.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceq());
		defaultInterpolatedStringHandler.AppendFormatted(text19);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeR());
		defaultInterpolatedStringHandler.AppendFormatted(L(list19));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cer());
		defaultInterpolatedStringHandler.AppendFormatted(text20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeS());
		defaultInterpolatedStringHandler.AppendFormatted(L(list20));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text24, flag10, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.AmdMemSweepAct item = GpuTuneService.AmdMemSweepAct.Reset;
		GpuTuneService.AmdMemSweepAct item2 = GpuTuneService.AmdMemSweepAct.LeaveAsFound;
		List<string> list21 = (from x in new(string Name, VramDebtVerdict V, bool Readable, bool File, int Marker, bool Off, GpuTuneService.AmdMemSweepAct Want)[7]
			{
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ces(), VramDebtVerdict.Settled, true, true, 100000, true, item),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeT(), VramDebtVerdict.Owed, true, true, 0, true, item),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cet(), VramDebtVerdict.Unreadable, true, true, 0, true, item),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeU(), VramDebtVerdict.None, false, true, 0, true, item),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceu(), VramDebtVerdict.None, false, false, 0, true, item2),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeV(), VramDebtVerdict.Settled, true, true, 100000, false, item2),
				(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cev(), VramDebtVerdict.None, true, true, 0, true, item2)
			}
			where GpuTuneService.JudgeAmdMemSweep(x.V, x.Readable, x.File, x.Marker, x.Off) != x.Want
			select x.Name).ToList();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeW(), list21.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cew() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), list21));
		bool[] array = new bool[3]
		{
			GpuTuneService.MemRunFlag(inProgressLatched: false, memFlag: false),
			GpuTuneService.MemRunFlag(inProgressLatched: true, memFlag: false),
			GpuTuneService.MemRunFlag(inProgressLatched: true, memFlag: true)
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeX(), array.SequenceEqual(new bool[3] { true, false, true }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cex() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		(bool, bool)[] array2 = new(bool, bool)[3]
		{
			(false, false),
			(true, false),
			(true, true)
		};
		(bool, bool)[] array3 = array2.Select(((bool, bool) x) => GpuTuneService.MemRunExitFlags(x.Item1, x.Item2)).ToArray();
		(bool, bool) tuple8 = GpuTuneService.MemRunExitFlags(coreLatchedBeforeRun: false, memLatchedBeforeRun: true);
		bool[] array4 = array2.Select(((bool, bool) x) => GpuTuneService.AmdCoolLadderMayBeStranded(x.Item1, x.Item2)).ToArray();
		bool[] array5 = array3.Select(((bool Core, bool Mem) e) => GpuTuneService.AmdCoolLadderMayBeStranded(e.Core, e.Mem)).ToArray();
		string text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeY();
		int num5;
		(bool, bool) tuple9;
		if (array3.SequenceEqual(new(bool, bool)[3]
		{
			(false, false),
			(true, false),
			(true, true)
		}))
		{
			tuple9 = tuple8;
			if (!tuple9.Item1 && !tuple9.Item2 && array5.SequenceEqual(array4) && array4.SequenceEqual(new bool[3] { false, true, false }))
			{
				num5 = ((!GpuTuneService.AmdCoolLadderMayBeStranded(tuneInProgress: false, tuneInProgressMem: false)) ? 1 : 0);
				goto IL_32b6;
			}
		}
		num5 = 0;
		goto IL_32b6;
		IL_0ade:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		TuneCtx item3;
		defaultInterpolatedStringHandler.AppendFormatted(item3.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(item3.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		FakeCard fakeCard2;
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard2.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cei());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard2.MarkerAtWrite));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeJ());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard2.Marker);
		string text26;
		int num6;
		Chk(text26, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard3 = new FakeCard
		{
			UnreadableAtKhz = 100000,
			RefuseResetOnce = true
		};
		Drive(fakeCard3, isAmd: true, null);
		string text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFg();
		bool flag11 = fakeCard3.Marker == 100000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CET());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard3.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cei());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard3.MarkerAtWrite));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeJ());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard3.Marker);
		Chk(text27, flag11, defaultInterpolatedStringHandler.ToStringAndClear());
		string text28 = null;
		try
		{
			GpuTuneService.NewMemPort(isAmd: true, null, delegate
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbB());
			}, () => AbortReason.None, (int _) => new MemObserved(0.0, 0L, Ok: true), (int _) => true, () => (Ok: true, DeltaKhz: 0), null, 2000, 2000);
		}
		catch (ArgumentException ex)
		{
			text28 = ex.Message;
		}
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFH(), text28 != null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqw());
		int probes = 0;
		string result = GpuTuneService.AmdMemPreflightAsync(() => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFI(), readOnly: false, () => ProbeResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen())).GetAwaiter().GetResult();
		int num7 = probes;
		string result2 = GpuTuneService.AmdMemPreflightAsync(() => (string?)null, readOnly: true, () => ProbeResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen())).GetAwaiter().GetResult();
		int num8 = probes;
		string result3 = GpuTuneService.AmdMemPreflightAsync(() => (string?)null, readOnly: false, () => ProbeResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen())).GetAwaiter().GetResult();
		string result4 = GpuTuneService.AmdMemPreflightAsync(() => (string?)null, readOnly: false, () => ProbeResult(null)).GetAwaiter().GetResult();
		string text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFh();
		bool flag12 = result == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFI() && num7 == 0 && result2 == null && num8 == 0 && result3 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cen() && result4 == null && probes == 2;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFi());
		defaultInterpolatedStringHandler.AppendFormatted(result);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFJ());
		defaultInterpolatedStringHandler.AppendFormatted(num7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFj());
		defaultInterpolatedStringHandler.AppendFormatted(result2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFK());
		defaultInterpolatedStringHandler.AppendFormatted(num8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFk());
		defaultInterpolatedStringHandler.AppendFormatted(result3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFL());
		defaultInterpolatedStringHandler.AppendFormatted(result4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFl());
		defaultInterpolatedStringHandler.AppendFormatted(probes);
		Chk(text29, flag12, defaultInterpolatedStringHandler.ToStringAndClear());
		List<int> list22 = new List<int>();
		List<string> list23 = new List<string>();
		string text30 = RunProbe(acceptStep: false, acceptReset: false, list22, list23);
		List<int> list24 = new List<int>();
		List<string> list25 = new List<string>();
		string text31 = RunProbe(acceptStep: true, acceptReset: true, list24, list25);
		List<int> list26 = new List<int>();
		List<string> list27 = new List<string>();
		string text32 = RunProbe(acceptStep: false, acceptReset: false, list26, list27, hasRange: false);
		string text33 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFM();
		int num9 = ((text30 != null && text30.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjz()) && list22.SequenceEqual(new int[1] { 5 }) && list23.Count == 1 && text31 == null && list24.SequenceEqual(new int[1] { 5 }) && list25.Count == 1 && text32 == null && list26.Count == 0 && list27.Count == 0) ? 1 : 0);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFm());
		defaultInterpolatedStringHandler.AppendFormatted(text30);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFN());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list22));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFn());
		defaultInterpolatedStringHandler.AppendFormatted(list23.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFL());
		defaultInterpolatedStringHandler.AppendFormatted(text31);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFO());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list24));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFo());
		defaultInterpolatedStringHandler.AppendFormatted(list25.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFP());
		defaultInterpolatedStringHandler.AppendFormatted(text32);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFp());
		defaultInterpolatedStringHandler.AppendFormatted(list26.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFQ());
		defaultInterpolatedStringHandler.AppendFormatted(list27.Count);
		Chk(text33, (byte)num9 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard4 = new FakeCard
		{
			ClampKhz = 140000
		};
		TuneCtx item4 = Drive(fakeCard4, isAmd: true, null).Ctx;
		string text34 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFq();
		VramPhase.Outcome? vram2 = item4.Vram;
		int num10;
		if (vram2.HasValue)
		{
			VramPhase.Outcome valueOrDefault2 = vram2.GetValueOrDefault();
			if (valueOrDefault2.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi())
			{
				num10 = ((valueOrDefault2.LastCleanKhz == 100000) ? 1 : 0);
				goto IL_05f2;
			}
		}
		num10 = 0;
		goto IL_05f2;
		IL_1041:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		VramPhase.Outcome? vram3;
		defaultInterpolatedStringHandler.AppendFormatted(vram3?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(vram3?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(vram3?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(vram3?.RefusalWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		FakeCard fakeCard5;
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard5.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		string text35;
		int num11;
		Chk(text35, (byte)num11 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CES());
		defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEs());
		string text36 = defaultInterpolatedStringHandler.ToStringAndClear();
		bool flag13 = fakeCard5.Writes.SequenceEqual(second) && fakeCard5.MemKhz == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CET());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard5.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEt());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard5.MemKhz);
		Chk(text36, flag13, defaultInterpolatedStringHandler.ToStringAndClear());
		List<int> list28 = fakeCard5.BenchAt.Skip(3).ToList();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEU());
		defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
		string text37 = defaultInterpolatedStringHandler.ToStringAndClear();
		TuneCtx item5;
		VramGainPhase.Outcome? vramGain = item5.VramGain;
		int num12;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault3 = vramGain.GetValueOrDefault();
			if (valueOrDefault3.Pairs == 4 && valueOrDefault3.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay() && list28.Count == 8 && list28.Where((int _, int i) => i % 2 == 0).All((int k) => k == 0))
			{
				num12 = (list28.Where((int _, int i) => i % 2 == 1).All((int k) => k == off) ? 1 : 0);
				goto IL_312e;
			}
		}
		num12 = 0;
		goto IL_312e;
		IL_1bed:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
		TuneCtx item6;
		defaultInterpolatedStringHandler.AppendFormatted(item6.VramGain?.Pairs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item6.VramGain?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		FakeCard fakeCard6;
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard6.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		string text38;
		int num13;
		Chk(text38, (byte)num13 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		TuneCtx item7 = Drive(new FakeCard
		{
			ResetLandsKhz = 20000
		}, isAmd: true, null).Ctx;
		string text39 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeF();
		vramGain = item7.VramGain;
		bool flag14 = !vramGain.HasValue || !(vramGain.GetValueOrDefault().Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
		defaultInterpolatedStringHandler.AppendFormatted(item7.VramGain?.Pairs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item7.VramGain?.Why);
		Chk(text39, flag14, defaultInterpolatedStringHandler.ToStringAndClear());
		int[] array6 = new int[2] { 5, 10 };
		FakeCard fakeCard7;
		TuneCtx item8;
		string text40;
		int num15;
		for (int j = 0; j < array6.Length; defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 5), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi()), defaultInterpolatedStringHandler.AppendFormatted(item8.Vram?.StopReason), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceh()), defaultInterpolatedStringHandler.AppendFormatted(item8.VramGain?.Pairs), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp()), defaultInterpolatedStringHandler.AppendFormatted(item8.VramGain?.Why), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj()), defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard7.Writes)), defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEt()), defaultInterpolatedStringHandler.AppendFormatted(fakeCard7.MemKhz), Chk(text40, (byte)num15 != 0, defaultInterpolatedStringHandler.ToStringAndClear()), j++)
		{
			int num14 = array6[j];
			fakeCard7 = new FakeCard
			{
				GridKhz = num14 * 1000
			};
			item8 = Drive(fakeCard7, isAmd: true, null, num14).Ctx;
			int value = (int)Math.Round((double)off / ((double)num14 * 1000.0), MidpointRounding.AwayFromZero) * num14;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cef());
			defaultInterpolatedStringHandler.AppendFormatted(num14);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeG());
			defaultInterpolatedStringHandler.AppendFormatted(off / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceg());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeH());
			text40 = defaultInterpolatedStringHandler.ToStringAndClear();
			vram2 = item8.Vram;
			if (vram2.HasValue)
			{
				VramPhase.Outcome valueOrDefault4 = vram2.GetValueOrDefault();
				if (valueOrDefault4.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault4.LastCleanKhz == 150000)
				{
					vramGain = item8.VramGain;
					if (vramGain.HasValue)
					{
						VramGainPhase.Outcome valueOrDefault5 = vramGain.GetValueOrDefault();
						if (valueOrDefault5.Pairs == 4)
						{
							num15 = ((valueOrDefault5.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()) ? 1 : 0);
							continue;
						}
					}
					num15 = 0;
					continue;
				}
			}
			num15 = 0;
		}
		FakeCard fakeCard8 = new FakeCard
		{
			UnreadableAtKhz = 100000
		};
		TuneCtx item9 = Drive(fakeCard8, isAmd: true, null).Ctx;
		int num16 = fakeCard8.Writes.IndexOf(0);
		string text41 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeI();
		vram2 = item9.Vram;
		int num17;
		if (vram2.HasValue)
		{
			VramPhase.Outcome valueOrDefault6 = vram2.GetValueOrDefault();
			if (valueOrDefault6.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && valueOrDefault6.LastCleanKhz == 50000 && num16 > 0 && fakeCard8.MarkerAtWrite[num16] == 100000)
			{
				num17 = ((fakeCard8.Marker == 0) ? 1 : 0);
				goto IL_29bc;
			}
		}
		num17 = 0;
		goto IL_29bc;
		IL_312e:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEu());
		defaultInterpolatedStringHandler.AppendFormatted(item5.VramGain?.Pairs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(item5.VramGain?.Why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEV());
		defaultInterpolatedStringHandler.AppendFormatted(L(list28));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text37, (byte)num12 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		double num18 = (FakeCard.GbpsAt(off) / FakeCard.GbpsAt(0) - 1.0) * 100.0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEv());
		defaultInterpolatedStringHandler.AppendFormatted(num18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEW());
		string text42 = defaultInterpolatedStringHandler.ToStringAndClear();
		vramGain = item5.VramGain;
		int num19;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault7 = vramGain.GetValueOrDefault();
			if (Math.Abs(valueOrDefault7.GainPct - num18) < 0.01)
			{
				num19 = ((!VramSweepRules.MeasuredSlower(valueOrDefault7.GainPct, valueOrDefault7.Pairs, EngineTuning.Builtin.Vram)) ? 1 : 0);
				goto IL_2879;
			}
		}
		num19 = 0;
		goto IL_2879;
		IL_1348:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(vram?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(vram?.RefusalWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text13, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEK(), helperTape.Ops.SequenceEqual(new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEM() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape.Ops) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		HelperTape helperTape2 = new HelperTape
		{
			CoreKhz = 90000
		};
		Port(new FakeCard(), isAmd: false, helperTape2.Client()).RestoreStock();
		string text43 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEm();
		bool flag15 = helperTape2.CoreKhz == 90000 && helperTape2.Ops.SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEN());
		defaultInterpolatedStringHandler.AppendFormatted(helperTape2.CoreKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEn());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape2.Ops));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text43, flag15, defaultInterpolatedStringHandler.ToStringAndClear());
		HelperTape helperTape3 = new HelperTape();
		NvGpuPort nvGpuPort = Port(new FakeCard(), isAmd: false, helperTape3.Client());
		LeverWrite leverWrite = nvGpuPort.Write(new LeverSet(120000, 1300, 0, 0, 0, 0));
		helperTape3.Ops.Clear();
		nvGpuPort.RestoreStock();
		string text44 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEO();
		bool flag16 = leverWrite.Seat == LeverSeat.Unverified && helperTape3.CoreKhz == 0 && helperTape3.Ops.SequenceEqual(new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEP());
		defaultInterpolatedStringHandler.AppendFormatted(helperTape3.CoreKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEn());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape3.Ops));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text44, flag16, defaultInterpolatedStringHandler.ToStringAndClear());
		HelperTape helperTape4 = new HelperTape();
		NvGpuPort nvGpuPort2 = Port(new FakeCard(), isAmd: false, helperTape4.Client());
		nvGpuPort2.Write(new LeverSet(120000, 1300, 0, 0, 0, 0));
		helperTape4.CoreKhz = 90000;
		helperTape4.Ops.Clear();
		bool flag17 = false;
		try
		{
			nvGpuPort2.RestoreStock();
		}
		catch (GpuTuneService.MeasurementUnavailableException)
		{
			flag17 = true;
		}
		string text45 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEp();
		bool flag18 = flag17 && helperTape4.CoreKhz == 90000 && helperTape4.Ops.SequenceEqual(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEQ());
		defaultInterpolatedStringHandler.AppendFormatted(flag17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEP());
		defaultInterpolatedStringHandler.AppendFormatted(helperTape4.CoreKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEn());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape4.Ops));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text45, flag18, defaultInterpolatedStringHandler.ToStringAndClear());
		helperTape4.CoreKhz = 120000;
		helperTape4.Ops.Clear();
		nvGpuPort2.RestoreStock();
		string text46 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEq();
		bool flag19 = helperTape4.CoreKhz == 0 && helperTape4.Ops.SequenceEqual(new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		});
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEN());
		defaultInterpolatedStringHandler.AppendFormatted(helperTape4.CoreKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEn());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape4.Ops));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text46, flag19, defaultInterpolatedStringHandler.ToStringAndClear());
		fakeCard5 = new FakeCard();
		item5 = Drive(fakeCard5, isAmd: true, null).Ctx;
		vram3 = item5.Vram;
		text35 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CER();
		if (vram3.HasValue)
		{
			VramPhase.Outcome valueOrDefault8 = vram3.GetValueOrDefault();
			if (valueOrDefault8.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault8.StepsTested == 3)
			{
				num11 = ((valueOrDefault8.LastCleanKhz == 150000) ? 1 : 0);
				goto IL_1041;
			}
		}
		num11 = 0;
		goto IL_1041;
		IL_1a4c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFT());
		int? num20;
		defaultInterpolatedStringHandler.AppendFormatted(num20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFt());
		(int, string) tuple10;
		defaultInterpolatedStringHandler.AppendFormatted(tuple10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFU());
		int? value2;
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFu());
		int? num21;
		defaultInterpolatedStringHandler.AppendFormatted(num21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFV());
		(int, string) tuple11;
		defaultInterpolatedStringHandler.AppendFormatted(tuple11);
		string text47;
		int num22;
		Chk(text47, (byte)num22 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		int[] array7 = new int[4]
		{
			GpuTuneService.MemValidateLowerKhz(isAmd: false, 250000),
			GpuTuneService.MemValidateLowerKhz(isAmd: false, 100000),
			GpuTuneService.MemValidateLowerKhz(isAmd: true, 136000),
			GpuTuneService.MemValidateLowerKhz(isAmd: true, 66000)
		};
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFv(), array7.SequenceEqual(new int[4] { 125000, 0, 73000, 0 }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFW() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array7) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		HelperTape helperTape5 = new HelperTape();
		FakeCard fakeCard9 = new FakeCard();
		VramPhase.Outcome? vram4 = Drive(fakeCard9, isAmd: false, helperTape5.Client()).Ctx.Vram;
		string text48 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFw();
		int num23;
		if (vram4.HasValue)
		{
			VramPhase.Outcome valueOrDefault9 = vram4.GetValueOrDefault();
			if (valueOrDefault9.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY() && valueOrDefault9.StepsTested == 3 && valueOrDefault9.LastCleanKhz == 150000 && fakeCard9.Writes.SequenceEqual(second))
			{
				num23 = ((fakeCard9.MemKhz == 0) ? 1 : 0);
				goto IL_2b4c;
			}
		}
		num23 = 0;
		goto IL_2b4c;
		IL_2879:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BQK());
		defaultInterpolatedStringHandler.AppendFormatted(item5.VramGain?.GainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEw());
		defaultInterpolatedStringHandler.AppendFormatted(num18, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpL());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		Chk(text42, (byte)num19 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard10 = new FakeCard
		{
			RefuseAtKhz = 100000
		};
		VramPhase.Outcome? vram5 = Drive(fakeCard10, isAmd: true, null).Ctx.Vram;
		string text49 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEX();
		int num24;
		if (vram5.HasValue)
		{
			VramPhase.Outcome valueOrDefault10 = vram5.GetValueOrDefault();
			if (valueOrDefault10.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && valueOrDefault10.LastCleanKhz == 50000 && vram5.Value.RefusalWhy.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEx()) && !vram5.Value.RefusalWhy.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY()))
			{
				num24 = ((fakeCard10.MemKhz == 0) ? 1 : 0);
				goto IL_0876;
			}
		}
		num24 = 0;
		goto IL_0876;
		IL_20c0:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		VramPhase.Outcome? vram6;
		defaultInterpolatedStringHandler.AppendFormatted(vram6?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(vram6?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeA());
		FakeCard fakeCard11;
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard11.WarmUps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard11.MemKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard11.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		string text50;
		int num25;
		Chk(text50, (byte)num25 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard12 = new FakeCard();
		NvGpuPort nvGpuPort3 = Port(fakeCard12, isAmd: true, null);
		LeverSeat[] array8 = new LeverSeat[6]
		{
			nvGpuPort3.Write(new LeverSet(50000, 0, 0, 0, 0, 0)).Seat,
			nvGpuPort3.Write(new LeverSet(0, 1800, 0, 0, 0, 0)).Seat,
			nvGpuPort3.Write(new LeverSet(0, 0, 0, 5000, 0, 0)).Seat,
			nvGpuPort3.Write(new LeverSet(0, 0, 0, 0, -30, 0)).Seat,
			nvGpuPort3.Write(new LeverSet(0, 0, 0, 0, 0, 20)).Seat,
			nvGpuPort3.Write(new LeverSet(50000, 0, 50000, 0, 0, 0)).Seat
		};
		string text51 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cea();
		bool flag20 = array8.All((LeverSeat s) => s == LeverSeat.Refused) && fakeCard12.Writes.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeB());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array8));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ceb());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard12.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text51, flag20, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard13 = new FakeCard
		{
			ReadbackOk = false
		};
		LeverWrite leverWrite2 = Port(fakeCard13, isAmd: true, null).Write(new LeverSet(0, 0, 50000, 0, 0, 0));
		string text52 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeC();
		bool flag21 = leverWrite2.Seat == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite2.Why);
		Chk(text52, flag21, defaultInterpolatedStringHandler.ToStringAndClear());
		string text53 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cec();
		bool flag22 = fakeCard13.Marker == 50000;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CAJ());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard13.Marker);
		Chk(text53, flag22, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite3 = Port(new FakeCard
		{
			ClampKhz = 100000
		}, isAmd: true, null).Write(new LeverSet(0, 0, 150000, 0, 0, 0));
		string text54 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeD();
		bool flag23 = leverWrite3.Seat == LeverSeat.Refused;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite3.Why);
		Chk(text54, flag23, defaultInterpolatedStringHandler.ToStringAndClear());
		LeverWrite leverWrite4 = Port(new FakeCard
		{
			QuantizeDownKhz = 1000
		}, isAmd: true, null).Write(new LeverSet(0, 0, 150000, 0, 0, 0));
		string text55 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ced();
		bool flag24 = leverWrite4.Seat == LeverSeat.Seated;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite4.Why);
		Chk(text55, flag24, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard14 = new FakeCard();
		LeverWrite leverWrite5 = Port(fakeCard14, isAmd: true, null).Write(LeverSet.Stock);
		string text56 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeE();
		bool flag25 = leverWrite5.Seat != 0 && fakeCard14.Writes.Count == 0;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJP());
		defaultInterpolatedStringHandler.AppendFormatted(leverWrite5.Seat);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard14.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text56, flag25, defaultInterpolatedStringHandler.ToStringAndClear());
		fakeCard6 = new FakeCard
		{
			ResetLandsKhz = 4000
		};
		item6 = Drive(fakeCard6, isAmd: true, null).Ctx;
		text38 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cee();
		vramGain = item6.VramGain;
		if (vramGain.HasValue)
		{
			VramGainPhase.Outcome valueOrDefault11 = vramGain.GetValueOrDefault();
			if (valueOrDefault11.Pairs == 4)
			{
				num13 = ((valueOrDefault11.Why == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()) ? 1 : 0);
				goto IL_1bed;
			}
		}
		num13 = 0;
		goto IL_1bed;
		IL_05f2:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(item4.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(item4.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard4.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEt());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard4.MemKhz);
		Chk(text34, (byte)num10 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		(int, int) tuple12 = GpuTuneService.AmdMemTolerancesKhz(5, 15);
		(int, int) tuple13 = GpuTuneService.AmdMemTolerancesKhz(10, 15);
		string text57 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFR();
		(int, int) tuple14 = tuple12;
		int num26;
		if (tuple14.Item1 == 3500 && tuple14.Item2 == 15000)
		{
			tuple14 = tuple13;
			num26 = ((tuple14.Item1 == 6000 && tuple14.Item2 == 15000) ? 1 : 0);
		}
		else
		{
			num26 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFr());
		defaultInterpolatedStringHandler.AppendFormatted(tuple12);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFS());
		defaultInterpolatedStringHandler.AppendFormatted(tuple13);
		Chk(text57, (byte)num26 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		num20 = GpuTuneService.MemStockRefKhz(isAmd: true, new AmdGpuService.Range(1950, 2250, 2100), 9501000);
		value2 = GpuTuneService.MemStockRefKhz(isAmd: false, null, 9501000);
		num21 = GpuTuneService.MemStockRefKhz(isAmd: true, new AmdGpuService.Range(-100, 200, 0), null);
		tuple10 = GpuTuneService.PickStockMemKhz(num20, 300f);
		tuple11 = GpuTuneService.PickStockMemKhz(num21, 2000f);
		text47 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFs();
		if (num20.GetValueOrDefault() == 2100000)
		{
			(int, string) tuple15 = tuple10;
			if (tuple15.Item1 == 2100000 && tuple15.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ath() && value2.GetValueOrDefault() == 9501000)
			{
				tuple15 = tuple11;
				num22 = ((tuple15.Item1 == 2000000 && tuple15.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.atk()) ? 1 : 0);
				goto IL_1a4c;
			}
		}
		num22 = 0;
		goto IL_1a4c;
		IL_2b4c:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(vram4?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEJ());
		defaultInterpolatedStringHandler.AppendFormatted(vram4?.StepsTested);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(vram4?.RefusalWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard9.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text48, (byte)num23 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		List<int> list29 = fakeCard9.BenchAt.Skip(3).ToList();
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFX(), list29.Count == 8 && list29.Where((int _, int i) => i % 2 == 0).All((int k) => k == 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFx() + L(list29) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		IEnumerable<string> second2 = Enumerable.Repeat(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL()
		}, 11).SelectMany((string[] x) => x).Concat(new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		});
		Chk(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFY(), helperTape5.Ops.SequenceEqual(second2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEM() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), helperTape5.Ops) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		(int, int)[] source = new(int, int)[5]
		{
			(136000, 73000),
			(150000, 87000),
			(67500, 5000),
			(66000, 0),
			(30000, 0)
		};
		int[] array9 = source.Select(((int From, int Want) x) => GpuTuneService.AmdMemStepDownKhz(x.From)).ToArray();
		string text58 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFy();
		bool flag26 = array9.SequenceEqual(source.Select(((int From, int Want) x) => x.Want));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFW());
		defaultInterpolatedStringHandler.AppendFormatted(L(array9));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(L(source.Select(((int From, int Want) x) => x.Want)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text58, flag26, defaultInterpolatedStringHandler.ToStringAndClear());
		string value3;
		if (fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFZ());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJV());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJv());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFz());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value3);
		return (fail != 0) ? 1 : 0;
		IL_2f48:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(190, 10);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFB());
		(bool, bool) tuple16;
		defaultInterpolatedStringHandler.AppendFormatted(tuple16);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFb());
		(bool, bool) tuple17;
		defaultInterpolatedStringHandler.AppendFormatted(tuple17);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFC());
		(bool, bool) tuple18;
		defaultInterpolatedStringHandler.AppendFormatted(tuple18);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFc());
		(bool, bool) tuple19;
		defaultInterpolatedStringHandler.AppendFormatted(tuple19);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFD());
		(bool, bool) tuple20;
		defaultInterpolatedStringHandler.AppendFormatted(tuple20);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFb());
		(bool, bool) tuple21;
		defaultInterpolatedStringHandler.AppendFormatted(tuple21);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFd());
		(bool, bool) tuple22;
		defaultInterpolatedStringHandler.AppendFormatted(tuple22);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFE());
		(bool, bool)[] array10;
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array10));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFe());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array2));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFF());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFf());
		(bool, bool) tuple23;
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemRunExitFlags(tuple23.Item1, tuple23.Item2));
		string text59;
		int num27;
		Chk(text59, (byte)num27 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		fakeCard2 = new FakeCard
		{
			ClampKhz = 100000
		};
		item3 = Drive(fakeCard2, isAmd: true, null).Ctx;
		int num28 = fakeCard2.Writes.IndexOf(0);
		text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFG();
		vram2 = item3.Vram;
		if (vram2.HasValue)
		{
			VramPhase.Outcome valueOrDefault12 = vram2.GetValueOrDefault();
			if (valueOrDefault12.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CBi() && valueOrDefault12.LastCleanKhz == 100000 && num28 > 0 && fakeCard2.MarkerAtWrite[num28] == 100000)
			{
				num6 = ((fakeCard2.Marker == 0) ? 1 : 0);
				goto IL_0ade;
			}
		}
		num6 = 0;
		goto IL_0ade;
		IL_29bc:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Vram?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(item9.Vram?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard8.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cei());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard8.MarkerAtWrite));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeJ());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard8.Marker);
		Chk(text41, (byte)num17 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		tuple = GpuTuneService.AmdPreflightLeverRole(0, blocking: true, memRun: true);
		tuple2 = GpuTuneService.AmdPreflightLeverRole(8, blocking: true, memRun: true);
		tuple3 = GpuTuneService.AmdPreflightLeverRole(37, blocking: false, memRun: true);
		tuple4 = GpuTuneService.AmdPreflightLeverRole(0, blocking: true, memRun: false);
		text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cej();
		tuple7 = tuple;
		if (!tuple7.Item1 && tuple7.Item2)
		{
			tuple7 = tuple2;
			if (tuple7.Item1 && tuple7.Item2)
			{
				tuple7 = tuple3;
				if (!tuple7.Item1 && !tuple7.Item2)
				{
					tuple7 = tuple4;
					num2 = ((tuple7.Item1 && tuple7.Item2) ? 1 : 0);
					goto IL_2645;
				}
			}
		}
		num2 = 0;
		goto IL_2645;
		IL_0876:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEi());
		defaultInterpolatedStringHandler.AppendFormatted(vram5?.StopReason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEr());
		defaultInterpolatedStringHandler.AppendFormatted(vram5?.LastCleanKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJp());
		defaultInterpolatedStringHandler.AppendFormatted(vram5?.RefusalWhy);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard10.MemKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard10.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text49, (byte)num24 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		FakeCard fakeCard15 = new FakeCard
		{
			CancelAfterBenches = 2
		};
		TuneOutcome item10 = Drive(fakeCard15, isAmd: true, null).Out;
		string text60 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEy();
		int num29;
		if (item10.Reason == AbortReason.Cancelled && fakeCard15.MemKhz == 0 && fakeCard15.Writes.Count >= 2)
		{
			List<int> writes = fakeCard15.Writes;
			num29 = ((writes[writes.Count - 1] == 0) ? 1 : 0);
		}
		else
		{
			num29 = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
		defaultInterpolatedStringHandler.AppendFormatted(item10.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
		defaultInterpolatedStringHandler.AppendFormatted(fakeCard15.MemKhz);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEj());
		defaultInterpolatedStringHandler.AppendFormatted(L(fakeCard15.Writes));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text60, (byte)num29 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		fakeCard11 = new FakeCard
		{
			CrashAtKhz = 100000
		};
		vram6 = Drive(fakeCard11, isAmd: true, null).Ctx.Vram;
		text50 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEZ();
		if (vram6.HasValue)
		{
			VramPhase.Outcome valueOrDefault13 = vram6.GetValueOrDefault();
			if (valueOrDefault13.StopReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEz() && valueOrDefault13.LastCleanKhz == 50000 && fakeCard11.WarmUps == 1)
			{
				num25 = ((fakeCard11.MemKhz == 0) ? 1 : 0);
				goto IL_20c0;
			}
		}
		num25 = 0;
		goto IL_20c0;
		IL_32b6:
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cey());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array3));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CeZ());
		defaultInterpolatedStringHandler.AppendFormatted(tuple8);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cez());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array4));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFA());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), array5));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
		Chk(text25, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		tuple23 = (false, false);
		tuple16 = GpuTuneService.RunLatchAcrossSwap(tuple23.Item1, tuple23.Item2, swapped: true, adoptedCore: true, adoptedMem: false);
		tuple18 = GpuTuneService.RunLatchAcrossSwap(tuple23.Item1, tuple23.Item2, swapped: true, adoptedCore: true, adoptedMem: true);
		tuple20 = GpuTuneService.RunLatchAcrossSwap(tuple23.Item1, tuple23.Item2, swapped: true, adoptedCore: false, adoptedMem: true);
		array10 = array2.Select(((bool, bool) x) => GpuTuneService.RunLatchAcrossSwap(x.Item1, x.Item2, swapped: false, adoptedCore: true, adoptedMem: true)).ToArray();
		tuple22 = GpuTuneService.RunLatchAcrossSwap(tuple23.Item1, tuple23.Item2, swapped: true, adoptedCore: false, adoptedMem: false);
		tuple17 = GpuTuneService.MemRunExitFlags(tuple16.Item1, tuple16.Item2);
		tuple19 = GpuTuneService.MemRunExitFlags(tuple18.Item1, tuple18.Item2);
		tuple21 = GpuTuneService.MemRunExitFlags(tuple20.Item1, tuple20.Item2);
		text59 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFa();
		tuple9 = tuple16;
		if (tuple9.Item1 && !tuple9.Item2)
		{
			tuple9 = tuple17;
			if (tuple9.Item1 && !tuple9.Item2)
			{
				tuple9 = tuple18;
				if (tuple9.Item1 && tuple9.Item2)
				{
					tuple9 = tuple19;
					if (tuple9.Item1 && tuple9.Item2)
					{
						tuple9 = tuple20;
						if (!tuple9.Item1 && tuple9.Item2)
						{
							tuple9 = tuple21;
							if (!tuple9.Item1 && !tuple9.Item2)
							{
								tuple9 = tuple22;
								if (!tuple9.Item1 && !tuple9.Item2 && array10.SequenceEqual(array2))
								{
									tuple9 = GpuTuneService.MemRunExitFlags(tuple23.Item1, tuple23.Item2);
									if (!tuple9.Item1 && !tuple9.Item2 && GpuTuneService.AmdCoolLadderMayBeStranded(tuple17.Item1, tuple17.Item2))
									{
										num27 = ((!GpuTuneService.AmdCoolLadderMayBeStranded(tuneInProgress: false, tuneInProgressMem: false)) ? 1 : 0);
										goto IL_2f48;
									}
								}
							}
						}
					}
				}
			}
		}
		num27 = 0;
		goto IL_2f48;
		void Chk(string text12, bool flag4, string detail = "")
		{
			if (flag4)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + text12);
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + text12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + detail);
			}
		}
		static string L(IEnumerable<int> xs)
		{
			return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), xs.Select((int k) => k / 1000));
		}
		static List<int> OursIds(bool memRun)
		{
			return new int[2] { 8, 9 }.Where((int id) => GpuTuneService.AmdPreflightLeverRole(id, blocking: true, memRun).ResetIfOurs).ToList();
		}
		static string? Probe(int? raw, bool acceptPositive, string? hint, List<int> list15)
		{
			string hint2 = hint;
			return GpuTuneService.AmdMemLeverProbe(() => raw, 2000, leverIsOffset: false, 15, 5, delegate(int k)
			{
				list15.Add(k);
				return k == 0 || acceptPositive;
			}, () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjz(), () => hint2);
		}
		Task<string?> ProbeResult(string? why)
		{
			probes++;
			return Task.FromResult(why);
		}
		static string? RunProbe(bool acceptStep, bool acceptReset, List<int> steps, List<string> resets, bool hasRange = true)
		{
			return GpuTuneService.AmdMemPreflightProbe((int id) => (id == 8) ? 2522 : 0, delegate(int id)
			{
				if (!hasRange)
				{
					return (AmdGpuService.Range?)null;
				}
				return (id == 8) ? new AmdGpuService.Range(2518, 3000, 2518) : new AmdGpuService.Range(-200, 300, 0);
			}, (int id) => id != 8, (int id) => (id != 8) ? 1 : 15, (int id) => (id != 8) ? 1 : 5, delegate(int mhz)
			{
				steps.Add(mhz);
				return acceptStep;
			}, delegate
			{
				resets.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fbb());
				return acceptReset;
			}, () => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bjz(), () => (string?)null);
		}
	}
}
