using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Services;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class CpuCadenceSelftest
{
	private readonly record struct Chain(int DemandMs, int PollMs, int SweepMs, int SeenMs, int GateMs, SensorCadence.Cadence Helper, SensorCadence.Cadence InProc, int Iterations)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAd());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAE());
			builder.Append(DemandMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAe());
			builder.Append(PollMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAF());
			builder.Append(SweepMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAf());
			builder.Append(SeenMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAG());
			builder.Append(GateMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exm());
			builder.Append(Helper.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAg());
			builder.Append(InProc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAH());
			builder.Append(Iterations.ToString());
			return true;
		}
	}

	private static int _fails;

	private static int _passes;

	private const long DemandAtMs = 9800L;

	private const long NowMs = 10000L;

	private const int OldSweepMs = 2000;

	private const int OldInProcGateMs = 2500;

	private static void C(string name, string got, string want, string why)
	{
		if (got == want)
		{
			_passes++;
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qt() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btf() + why);
			return;
		}
		_fails++;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs());
		defaultInterpolatedStringHandler.AppendFormatted(name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtG());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qw());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btg());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static Chain Drive(int overlayRefreshMs, int sweepCostMs, int seenSeedMs = 0)
	{
		int num = OverlayService.SensorGapFor(overlayRefreshMs);
		int num2 = Math.Max(0, seenSeedMs);
		int num3 = 0;
		int num4 = 0;
		int iterations = -1;
		for (int i = 1; i <= 200; i++)
		{
			int num5 = num3;
			int num6 = num4;
			int num7 = num2;
			num3 = HealthMonitorService.HelperPollGapMs(num, 9800L, helperAnswering: true, 10000L, num2);
			num4 = SensorCadence.SweepGapMs(SensorCadence.ParseDemandMs(NetworkHelperClient.SensorDemandArg(num3)), 9800L, 10000L, sweepCostMs);
			num2 = HealthMonitorService.FoldSeenSweep(num2, num4);
			if (i > 1 && num3 == num5 && num4 == num6 && num2 == num7)
			{
				iterations = i;
				break;
			}
		}
		int num8 = HealthMonitorService.CpuHwGateMs(num, sweepCostMs);
		return new Chain(num, num3, num4, num2, num8, SensorCadence.Compose(num2, num3, num8, msrInProcess: false), SensorCadence.Compose(num2, num, num8, msrInProcess: true), iterations);
	}

	private static string Cad(SensorCadence.Cadence c)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(c.PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(c.WorstAgeMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(c.Bind);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string Both(int refreshMs, int costMs)
	{
		Chain chain = Drive(refreshMs, costMs);
		return Cad(chain.Helper) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg() + Cad(chain.InProc);
	}

	private static string N(int v)
	{
		return v.ToString(CultureInfo.InvariantCulture);
	}

	private static int OldDemandMs(int refreshMs)
	{
		return Math.Max(120, (int)((double)Math.Clamp(refreshMs, 100, 10000) * 0.8));
	}

	private static int OldPollGapMs(int demandMs)
	{
		return Math.Clamp(demandMs, 1000, 3000);
	}

	private static SensorCadence.Cadence OldHelper(int refreshMs)
	{
		return SensorCadence.Compose(2000, OldPollGapMs(OldDemandMs(refreshMs)), 2500, msrInProcess: false);
	}

	private static SensorCadence.Cadence OldInProc(int refreshMs)
	{
		return SensorCadence.Compose(2000, OldDemandMs(refreshMs), 2500, msrInProcess: true);
	}

	private static string OldBoth(int refreshMs)
	{
		return Cad(OldHelper(refreshMs)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg() + Cad(OldInProc(refreshMs));
	}

	public static int Run()
	{
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
		}
		catch
		{
		}
		_fails = (_passes = 0);
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtH());
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bth());
		Console.WriteLine();
		Loop();
		Table();
		Regression();
		Freeze();
		Honest();
		Teeth();
		Console.WriteLine();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtI());
		defaultInterpolatedStringHandler.AppendFormatted(_passes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
		defaultInterpolatedStringHandler.AppendFormatted(_fails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fails != 0) ? 1 : 0;
	}

	private static void Loop()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bti());
		Chain chain = Drive(100, 120);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtJ(), N(chain.Iterations), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btj());
		Chain chain2 = Drive(100, 120, 30000);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtK(), Cad(chain2.Helper) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ((chain2.Iterations > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btk()), Cad(chain.Helper) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtM());
		Chain chain3 = Drive(100, 120, 600);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btm(), Cad(chain3.Helper), Cad(chain.Helper), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btn(), N(SensorCadence.ParseDemandMs(NetworkHelperClient.SensorDemandArg(chain.PollMs))), N(chain.PollMs), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtO());
		Console.WriteLine();
	}

	private static void Table()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bto());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtP(), Both(100, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btq(), Both(200, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtS(), Both(500, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bts());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtT(), Both(1000, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btu(), Both(2000, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btv());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtW(), Both(5000, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btx(), Both(10000, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bty());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtZ(), Both(100, 315), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Btz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUa(), Both(500, 315), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUC(), Both(2000, 315), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUd(), Both(10000, 315), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUE());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUe(), Both(100, 40), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUf());
		Console.WriteLine();
	}

	private static void Regression()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUG());
		int[] array = new int[3] { 40, 120, 315 };
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (int num in array)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			for (int j = 100; j <= 10000; j++)
			{
				if (text.Length != 0)
				{
					break;
				}
				Chain chain = Drive(j, num);
				SensorCadence.Cadence c = OldHelper(j);
				SensorCadence.Cadence c2 = OldInProc(j);
				if (chain.Helper.PeriodMs > c.PeriodMs || chain.Helper.WorstAgeMs > c.WorstAgeMs || chain.InProc.PeriodMs > c2.PeriodMs)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUg());
					defaultInterpolatedStringHandler.AppendFormatted(j);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUH());
					defaultInterpolatedStringHandler.AppendFormatted(Cad(chain.Helper));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
					defaultInterpolatedStringHandler.AppendFormatted(Cad(chain.InProc));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUh());
					defaultInterpolatedStringHandler.AppendFormatted(Cad(c));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
					defaultInterpolatedStringHandler.AppendFormatted(Cad(c2));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUI());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUi());
			C(defaultInterpolatedStringHandler.ToStringAndClear(), (text.Length == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw() : text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUJ());
		}
		int num2 = 0;
		int num3 = -1;
		for (int k = 2500; k <= 10000; k++)
		{
			Chain chain2 = Drive(k, 120);
			SensorCadence.Cadence cadence = OldHelper(k);
			if (chain2.Helper == cadence)
			{
				num2++;
			}
			else if (num3 < 0)
			{
				num3 = k;
			}
		}
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUj();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUk());
		Chain chain3 = Drive(2499, 120);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUL(), Cad(chain3.Helper) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Cad(OldHelper(2499)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUM());
		Console.WriteLine();
	}

	private static void Freeze()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUm());
		Chain chain = Drive(100, 5600);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUN(), Cad(chain.Helper), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUo(), Cad(OldHelper(100)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUp());
		int num = HealthMonitorService.CpuHwGateMs(OverlayService.SensorGapFor(100), 5600);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUQ();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler.AppendFormatted(69);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUq());
		defaultInterpolatedStringHandler.AppendFormatted(560000 / (5600 + num));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUS());
		List<int> list = new List<int>();
		int num2 = 5600;
		int wantGapMs = OverlayService.SensorGapFor(100);
		int num3 = 0;
		for (int i = 0; i < 6; i++)
		{
			int num4 = HealthMonitorService.CpuHwGateMs(wantGapMs, num2);
			list.Add(num4);
			num3 += num4;
			num2 = SensorCadence.FoldSweepCost(num2, 120);
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUs(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUU(), N(HealthMonitorService.CpuHwGateMs(wantGapMs, num2)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUv(), N(num3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUX(), N(15000), N(15000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUx());
		Console.WriteLine();
	}

	private static void Honest()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUy(), (Cad(Drive(100, 120).Helper) == Cad(Drive(500, 120).Helper)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BLl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUz());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuA();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Drive(100, 120).Helper.PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Drive(2000, 120).Helper.PeriodMs);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bua(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bub(), Cad(SensorCadence.Compose(SensorCadence.SweepGapMs(SensorCadence.ParseDemandMs(NetworkHelperClient.SensorDemandArg(HealthMonitorService.HelperPollGapMs(-1, -1L, helperAnswering: true, 10000L))), 9800L, 10000L, 120), HealthMonitorService.HelperPollGapMs(-1, -1L, helperAnswering: true, 10000L), HealthMonitorService.CpuHwGateMs(-1, 120), msrInProcess: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buc());
		Chain chain = Drive(100, 120);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuD(), Cad(chain.InProc) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Cad(SensorCadence.Compose(chain.SeenMs, chain.PollMs, chain.GateMs, msrInProcess: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bud(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuE());
		Console.WriteLine();
	}

	private static void Teeth()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bue());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuF();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(OldDemandMs(100));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldDemandMs(500));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldDemandMs(2000));
		string got = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(OverlayService.SensorGapFor(100));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OverlayService.SensorGapFor(500));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OverlayService.SensorGapFor(2000));
		C(name, got, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuG(), OldBoth(100), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bug(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuH());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buh();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 5);
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(100).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(200).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(500).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(1000).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(2000).PeriodMs);
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bui());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuJ();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGapMs(OldDemandMs(100)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGapMs(OldDemandMs(500)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGapMs(OldDemandMs(1000)));
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buk(), (Both(100, 120) == OldBoth(100)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bul());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuM();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Drive(100, 120).Helper.PeriodMs < OldHelper(100).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Drive(100, 120).Helper.WorstAgeMs < OldHelper(100).WorstAgeMs);
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bum(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuN());
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bun();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(100).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldHelper(5000).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldInProc(100).PeriodMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldInProc(2000).PeriodMs);
		C(name5, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuP(), Cad(Drive(10000, 120).Helper) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Cad(OldHelper(10000)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bup(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuQ());
		Console.WriteLine();
	}
}
