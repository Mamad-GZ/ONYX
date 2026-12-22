using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using ONYX.App.Services;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class SensorPathSelftest
{
	private static int _fails;

	private static int _passes;

	private const int HlpStale = 30000;

	private const int Sticky = 20000;

	private const int GapDefault = 3000;

	private const int GapFloor = 500;

	private const int GapUnknownFloor = 1000;

	private const int SweepDefault = 2000;

	private const int DemandWindow = 5000;

	private const int InProcGate = 2500;

	private const int DutyDivisor = 6;

	private const int SweepMax = 30000;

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

	private static string Num(float v)
	{
		return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui(), CultureInfo.InvariantCulture);
	}

	private static float OldPickValue(List<(string Name, float Value)> temps)
	{
		float? num = null;
		float? num2 = null;
		float? num3 = null;
		float? num4 = null;
		foreach (var (text, num5) in temps)
		{
			if (!(num5 <= 0f) && !(num5 >= 130f) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe(), StringComparison.OrdinalIgnoreCase))
			{
				num4 = ((!num4.HasValue) ? num5 : Math.Max(num4.Value, num5));
				if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMF(), StringComparison.OrdinalIgnoreCase) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMf(), StringComparison.OrdinalIgnoreCase) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMG(), StringComparison.OrdinalIgnoreCase))
				{
					num = ((!num.HasValue) ? num5 : Math.Max(num.Value, num5));
				}
				else if (text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMg(), StringComparison.OrdinalIgnoreCase))
				{
					num2 = ((!num2.HasValue) ? num5 : Math.Max(num2.Value, num5));
				}
				else if (!text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMH(), StringComparison.OrdinalIgnoreCase) && (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), StringComparison.OrdinalIgnoreCase) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMI(), StringComparison.OrdinalIgnoreCase)))
				{
					num3 = ((!num3.HasValue) ? num5 : Math.Max(num3.Value, num5));
				}
			}
		}
		return num ?? num2 ?? num3 ?? num4.GetValueOrDefault();
	}

	private static string OldWinnerName(List<(string Name, float Value)> temps)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		float num = float.MinValue;
		foreach (var (text4, num2) in temps)
		{
			if (num2 <= 0f || num2 >= 130f || text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMF(), StringComparison.OrdinalIgnoreCase) || text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMf(), StringComparison.OrdinalIgnoreCase) || text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMG(), StringComparison.OrdinalIgnoreCase))
			{
				if (text == null)
				{
					text = text4;
				}
			}
			else if (text4.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMg(), StringComparison.OrdinalIgnoreCase))
			{
				if (text2 == null)
				{
					text2 = text4;
				}
			}
			else if (!text4.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMH(), StringComparison.OrdinalIgnoreCase) && (text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMh(), StringComparison.OrdinalIgnoreCase) || text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMI(), StringComparison.OrdinalIgnoreCase)) && num2 > num)
			{
				num = num2;
				text3 = text4;
			}
		}
		return text ?? text2 ?? text3 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zP();
	}

	private static int OldPollGap(int demandGapMs)
	{
		return Math.Clamp(demandGapMs, 1000, 3000);
	}

	private static int R2PollGap(int demandGapMs, int seenSweepMs)
	{
		return Math.Clamp(demandGapMs, Math.Clamp(seenSweepMs / 2, 500, 3000), 3000);
	}

	private static int R2FoldSeen(int prevMs, int ageMs)
	{
		int num = Math.Max(0, prevMs);
		return Math.Max(Math.Max(0, ageMs), num - num / 8);
	}

	private static int OldCpuHwGate(int wantMs, int costMs)
	{
		return 2500;
	}

	private static string OldKick(bool running)
	{
		return (running ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMi()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMJ();
	}

	private static string Gate(int wantMs, int costMs)
	{
		return HealthMonitorService.CpuHwGateMs(wantMs, costMs).ToString(CultureInfo.InvariantCulture);
	}

	private static int PollMs(int demandMs, int seenSweepMs)
	{
		return HealthMonitorService.HelperPollGapMs(demandMs, 9800L, helperAnswering: true, 10000L, seenSweepMs);
	}

	private static string Poll(int demandMs, int seenSweepMs)
	{
		return PollMs(demandMs, seenSweepMs).ToString(CultureInfo.InvariantCulture);
	}

	private static int Seen(params int[] ageMs)
	{
		return SeenFrom(-1, ageMs);
	}

	private static int SeenFrom(int startMs, params int[] ageMs)
	{
		int num = startMs;
		foreach (int ageMs2 in ageMs)
		{
			num = HealthMonitorService.FoldSeenSweep(num, ageMs2);
		}
		return num;
	}

	private static (int SeenMs, int Run) Evidence(params int[] ageMs)
	{
		int num = -1;
		int num2 = 0;
		foreach (int ageMs2 in ageMs)
		{
			(int SeenMs, int AgelessRun) tuple = HealthMonitorService.FoldHelperEvidence(num, num2, ageMs2);
			num = tuple.SeenMs;
			num2 = tuple.AgelessRun;
		}
		return (SeenMs: num, Run: num2);
	}

	private static string Traffic(int windowMs, int pollGapMs, int sweepGapMs)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < windowMs; i += pollGapMs)
		{
			num++;
		}
		for (int j = 0; j < windowMs; j += sweepGapMs)
		{
			num2++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMj());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMK());
		defaultInterpolatedStringHandler.AppendFormatted(100 * num / num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMk());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static int SweepMs(int argOnWire, int costMs)
	{
		return SensorCadence.SweepGapMs(argOnWire, (argOnWire < 0) ? (-1) : 10000, 10000L, costMs);
	}

	private static int Wire(int gapMs)
	{
		return SensorCadence.ParseDemandMs(NetworkHelperClient.SensorDemandArg(gapMs));
	}

	private static string Kick(bool running, bool logged)
	{
		var (flag, flag2) = HealthMonitorService.OverlayKickGate(running, logged);
		return (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kV()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cML() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ());
	}

	private static string Pick(List<(string Name, float Value)> t)
	{
		var (v, text) = HealthMonitorService.CpuTempPick(t);
		if (text.Length != 0)
		{
			return text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + Num(v);
		}
		return Num(v);
	}

	private static List<(string Name, float Value)> IntelUltra265K(bool withPackage = true, bool withCoreMax = true)
	{
		List<(string, float)> list = new List<(string, float)>();
		for (int i = 1; i <= 8; i++)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMl());
			defaultInterpolatedStringHandler.AppendFormatted(i);
			list.Add((defaultInterpolatedStringHandler.ToStringAndClear(), 30 + i));
		}
		for (int j = 1; j <= 12; j++)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMM());
			defaultInterpolatedStringHandler2.AppendFormatted(j);
			list.Add((defaultInterpolatedStringHandler2.ToStringAndClear(), 28 + j % 5));
		}
		for (int k = 1; k <= 8; k++)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMl());
			defaultInterpolatedStringHandler3.AppendFormatted(k);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwH());
			list.Add((defaultInterpolatedStringHandler3.ToStringAndClear(), 73 - k));
		}
		for (int l = 1; l <= 12; l++)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(26, 1);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMM());
			defaultInterpolatedStringHandler4.AppendFormatted(l);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwH());
			list.Add((defaultInterpolatedStringHandler4.ToStringAndClear(), 70 - l % 5));
		}
		if (withCoreMax)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMg(), 38f));
		}
		list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMH(), 32f));
		if (withPackage)
		{
			list.Add((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwP(), 35f));
		}
		return list;
	}

	private static string Hud(bool newRule, long okAtMs, int helperAgeMs, long nowMs, int sweepMs = 1000)
	{
		long num = 0L;
		bool flag = false;
		for (long num2 = okAtMs; num2 <= nowMs; num2 += sweepMs)
		{
			bool flag2;
			int num3;
			if (newRule)
			{
				(flag2, num3) = HealthMonitorService.HelperSampleAge(okAtMs, helperAgeMs, num2, 30000);
			}
			else
			{
				flag2 = num2 - okAtMs <= 30000;
				num3 = 0;
			}
			if (flag2)
			{
				long num4 = num2 - num3;
				if (!flag || num4 >= num)
				{
					num = num4;
					flag = true;
				}
			}
		}
		if (!flag || !HealthMonitorService.StickyAlive(num, nowMs))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMm() + (nowMs - (okAtMs - helperAgeMs)).ToString(CultureInfo.InvariantCulture);
	}

	private static int Sweeps(bool newRule, int tickMs, int gapMs, int sweepMs, int sessionMs, int idleFloorMs = 250)
	{
		long num = -1L;
		int num2 = 0;
		for (long num3 = 0L; num3 < sessionMs; num3 += tickMs)
		{
			if (num < 0 || num3 - num >= gapMs)
			{
				num2++;
				long num4 = num3 + sweepMs;
				num = (newRule ? HealthMonitorService.SweepGateStamp(num3, num4, gapMs, idleFloorMs) : num4);
			}
		}
		return num2;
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
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMN());
		Console.WriteLine();
		TempPriority();
		SampleAge();
		Cadence();
		Gates();
		Mismatch();
		LogRate();
		Wire();
		Teeth();
		Console.WriteLine();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMn());
		defaultInterpolatedStringHandler.AppendFormatted(_passes);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHZ());
		defaultInterpolatedStringHandler.AppendFormatted(_fails);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		return (_fails != 0) ? 1 : 0;
	}

	private static void TempPriority()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMo(), Pick(IntelUltra265K()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMp());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMQ(), Pick(IntelUltra265K(withPackage: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMr(), Pick(IntelUltra265K(withPackage: false, withCoreMax: false)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMT(), Pick((from tuple in IntelUltra265K(withPackage: false, withCoreMax: false)
			where tuple.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe())
			select tuple).ToList()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMt());
		List<(string, float)> t = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 58f)
		};
		List<(string, float)> t2 = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 65f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 45f)
		};
		List<(string, float)> t3 = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 72f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 45f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMu(), Pick(t), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMv());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMW(), Pick(t2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMx(), Pick(t3), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMY());
		List<(string, float)> t4 = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(), 62f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 70f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMZ(), Pick(t4), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmA());
		List<(string, float)> list = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwP(), 62f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(), 60f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 58f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cma(), Pick(list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmb(), Pick(list.Where<(string, float)>(((string Name, float Value) tuple) => tuple.Name != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr()).ToList()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmD(), Pick(list.Where<(string, float)>(((string Name, float Value) tuple) => !tuple.Name.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMf())).ToList()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cme(), Pick(new List<(string, float)> { (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f) }), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmf());
		List<(string, float)> t5 = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(), 71f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmG(), 66f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmg(), 75f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmH(), Pick(t5), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmi(), Pick(new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmG(), 66f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmJ(), 68f)
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmk(), Pick(new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 0f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f)
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cml(), Pick(new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), float.NaN),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f)
		}), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmm(), Pick(new List<(string, float)>()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmn(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMg(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmG()
		}.Select(HealthMonitorService.CpuPackageRank)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmp());
		Console.WriteLine();
	}

	private static void SampleAge()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmq(), A(-1L, -1, 5000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmS(), A(10000L, 2000, 11500L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmT());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmt(), A(0L, 2000, 28000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmV(), A(0L, 2000, 28001L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmW());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmw(), A(50000L, 45000, 50000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmx());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmY(), A(0L, -1, 30000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmy());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmZ(), A(0L, -1, 30001L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNA(), A(10000L, 2000, 9000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNB());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNb();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.AgeOrUnknown(null));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.AgeOrUnknown(-1));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.AgeOrUnknown(0));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.AgeOrUnknown(1240));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cND(), HealthMonitorService.StickyAlive(0L, 20000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNe());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNF(), HealthMonitorService.StickyAlive(0L, 20001L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNG(), Hud(newRule: true, 0L, 2000, 5000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNH());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNh(), Hud(newRule: true, 0L, 2000, 18000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNJ(), Hud(newRule: true, 0L, 2000, 19000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNK(), Hud(newRule: true, -1L, -1, 5000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNk());
		Console.WriteLine();
		static string A(long okAt, int reported, long now)
		{
			var (flag, num) = HealthMonitorService.HelperSampleAge(okAt, reported, now, 30000);
			return (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QG()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + num.ToString(CultureInfo.InvariantCulture);
		}
	}

	private static void Cadence()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNl(), HealthMonitorService.SweepGateStamp(1000L, 1040L, 3000, 250).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNm(), HealthMonitorService.SweepGateStamp(0L, 19000L, 3000, 250).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNn());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNO(), HealthMonitorService.SweepGateStamp(0L, 120L, 120, 250).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNP(), (HealthMonitorService.SweepGateStamp(0L, 5600L, 120, 250) + 120 >= 5660) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNq(), Sweeps(newRule: true, 100, 120, 120, 3000).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNS(), HealthMonitorService.HelperPollGapMs(-1, -1L, helperAnswering: true, 10000L).ToString(CultureInfo.InvariantCulture), 3000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNT(), Poll(320, 720), 500.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNU(), HealthMonitorService.HelperPollGapMs(320, 9800L, helperAnswering: true, 10000L).ToString(CultureInfo.InvariantCulture), 1000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNV(), HealthMonitorService.HelperPollGapMs(2000, 9800L, helperAnswering: true, 10000L).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNW());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNw(), HealthMonitorService.HelperPollGapMs(320, 4999L, helperAnswering: true, 10000L).ToString(CultureInfo.InvariantCulture), 3000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNx(), HealthMonitorService.HelperPollGapMs(120, 9900L, helperAnswering: false, 10000L).ToString(CultureInfo.InvariantCulture), 3000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNY());
		int g = -1;
		long at = -1L;
		Fold(1000, 0L);
		Fold(300, 100L);
		Fold(1000, 200L);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNy();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(g);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
		defaultInterpolatedStringHandler.AppendFormatted(at);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNz());
		Fold(300, 4000L);
		Fold(1000, 4100L);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnA();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(g);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
		defaultInterpolatedStringHandler.AppendFormatted(at);
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cna(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnB());
		Fold(1000, 9001L);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnb();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(g);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
		defaultInterpolatedStringHandler.AppendFormatted(at);
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnc());
		Console.WriteLine();
		void Fold(int gap, long now)
		{
			(g, at) = HealthMonitorService.FoldSensorDemand(g, at, gap, now);
		}
	}

	private static void Gates()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnD());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnd();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(3000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2500);
		string got = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(3000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2500);
		C(name, got, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnE());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cne();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(-1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(3);
		string got2 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendFormatted(1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnF());
		C(name2, got2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnf());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnG();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 7);
		defaultInterpolatedStringHandler.AppendFormatted(3000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2000);
		string got3 = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 7);
		defaultInterpolatedStringHandler.AppendFormatted(3000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2500);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(30000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(2000);
		C(name3, got3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cng());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnH(), Gate(-1, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cni(), Gate(-1, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnj(), Gate(9000, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnk(), Gate(120, 120), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnl(), Gate(120, 315), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnm());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnN(), Gate(120, 40), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cno(), Gate(120, 5600), 30000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnP());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnp(), (HealthMonitorService.CpuHwGateMs(120, 315) >= 1890) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnq(), SeenFrom(120, 640, 300, 700).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnr(), (SeenFrom(120, 640, 300, 700) <= 720) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnS());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cns(), (HealthMonitorService.FoldSeenSweep(1890, 400) < 1890) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnU(), Seen(1890, 400, 400, 400, 400, 400, 400, 400, 400).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnv(), HealthMonitorService.FoldSeenSweep(800, -1).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnW());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnw(), Poll(120, 1890), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnx());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnY(), Poll(120, 2000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cny());
		bool flag = true;
		for (int i = 0; i <= 2000; i += 10)
		{
			if (i + PollMs(120, i) > 3000)
			{
				flag = false;
				break;
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnZ(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnz());
		bool flag2 = true;
		for (int j = 0; j <= 30000; j += 10)
		{
			if (PollMs(120, j) > Math.Max(500, j / 2))
			{
				flag2 = false;
				break;
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOA(), flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOa());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOB(), Poll(120, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOC(), Poll(120, -1), 1000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOc());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOD(), Poll(120, 30000), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOe(), Poll(2000, 720), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOF());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOf();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(Poll(OverlayService.SensorGapFor(100), 720));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Poll(OverlayService.SensorGapFor(500), 720));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Poll(OverlayService.SensorGapFor(2000), 720));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Poll(OverlayService.SensorGapFor(5000), 720));
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOg());
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOH();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(Wire(500));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Wire(720));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Wire(1000));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Wire(3000));
		C(name5, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOI());
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOi();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted((NetworkHelperClient.SensorDemandArg(-1) == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOJ());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Wire(-1));
		C(name6, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOK());
		bool flag3 = true;
		for (int k = 500; k <= 3000; k++)
		{
			if (Wire(k) != k)
			{
				flag3 = false;
				break;
			}
		}
		string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOk();
		string got4 = (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOL());
		string want = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bLM());
		defaultInterpolatedStringHandler.AppendFormatted(2501);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOl());
		C(name7, got4, want, defaultInterpolatedStringHandler.ToStringAndClear());
		string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOM();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(SensorCadence.SweepGapMs(Wire(1000), 10000L, 10000L, 120));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(SensorCadence.SweepGapMs(Wire(3000), 10000L, 10000L, 120));
		C(name8, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cON());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOn(), Kick(running: false, logged: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOP(), Kick(running: false, logged: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOq(), Kick(running: true, logged: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOS(), Kick(running: true, logged: true) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Kick(running: false, logged: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOT());
		Console.WriteLine();
	}

	private static void Mismatch()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOt());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOU();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Evidence().SeenMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Evidence().Run);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOV());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOv();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Evidence(-1).SeenMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Evidence(-1, -1).SeenMs);
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOX(), (Evidence(400).SeenMs >= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOy(), (Evidence(400, -1, 400).SeenMs >= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOZ());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOz();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(Evidence(400, -1, -1, -1).SeenMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Evidence(400, -1, -1, -1).Run);
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coa());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coB(), Evidence(400, -1, -1, -1, -1, -1, -1).Run.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cob());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coC(), Poll(120, Evidence(400, -1, -1, -1).SeenMs), 1000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coc());
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		for (int i = 100; i <= 10000; i += 50)
		{
			num++;
			int num6 = OverlayService.SensorGapFor(i);
			int num7 = PollMs(num6, -1);
			int num8 = OldPollGap(num6);
			int num9 = R2PollGap(num6, R2FoldSeen(0, -1));
			if (num7 == num8)
			{
				num2++;
			}
			if (num7 < num8)
			{
				num5++;
			}
			if (num9 < num8)
			{
				num3++;
			}
			if (num9 == 500)
			{
				num4++;
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coD(), num.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cod(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coE());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coe();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coF());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cof(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coG());
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cog();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coH());
		defaultInterpolatedStringHandler.AppendFormatted(num4);
		C(name5, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coI());
		int num10 = SweepMs(SensorCadence.ParseDemandMs(null), 120);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coi(), num10.ToString(CultureInfo.InvariantCulture), 2000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coJ());
		int num11 = OverlayService.SensorGapFor(500);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coj(), num11.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cok(), Traffic(60000, 3000, num10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.col());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coM(), Traffic(60000, R2PollGap(num11, R2FoldSeen(0, -1)), num10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.com(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.con(), Traffic(60000, PollMs(num11, -1), num10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coP(), Traffic(60000, PollMs(120, Seen(default(int), default(int), default(int), default(int), default(int), default(int))), SweepMs(Wire(120), 120)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cop(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coq(), Traffic(60000, PollMs(num11, -1), num10) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + Traffic(60000, 3000, num10), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cor());
		int gate = HealthMonitorService.CpuHwGateMs(120, 120);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coS(), Cad(SweepMs(Wire(120), 120), PollMs(120, Seen(default(int), default(int), default(int), default(int), default(int), default(int)))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cos(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coT());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cot(), Cad(num10, PollMs(120, -1)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cou(), Cad(num10, R2PollGap(num11, R2FoldSeen(0, -1))), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cov());
		List<string> list = new List<string>();
		for (int j = 1; j <= 6; j++)
		{
			int[] ageMs = new int[j];
			list.Add(Poll(120, Seen(ageMs)));
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coW(), string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cow(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coX());
		bool flag = true;
		for (int k = 0; k <= 1000; k++)
		{
			int[] array = new int[6];
			for (int l = 0; l < 6; l++)
			{
				array[l] = k;
			}
			if (PollMs(120, Seen(array)) != 500)
			{
				flag = false;
				break;
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cox(), flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bky(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coY());
		List<string> list2 = new List<string>
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwh()
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coy(), (SensorCadence.InventoryOnWire(list2, asked: false) == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPA(), (SensorCadence.InventoryOnWire(list2, asked: true) == list2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPb());
		ParameterInfo parameterInfo = typeof(NetworkHelperClient).GetMethod(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPC()).GetParameters()[1];
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPc();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(parameterInfo.Name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
		defaultInterpolatedStringHandler.AppendFormatted<object>(parameterInfo.DefaultValue);
		C(name6, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPd());
		Console.WriteLine();
		string Cad(int sweep, int poll)
		{
			SensorCadence.Cadence cadence = SensorCadence.Compose(sweep, poll, gate, msrInProcess: false);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(cadence.PeriodMs);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler2.AppendFormatted(cadence.WorstAgeMs);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler2.AppendFormatted(cadence.Bind);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
	}

	private static void LogRate()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPe(), HealthMonitorService.ShouldWarnGpuTempFailure(null, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 1000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPG());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPg(), HealthMonitorService.ShouldWarnGpuTempFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 1000L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 999000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPH());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPh(), HealthMonitorService.ShouldWarnGpuTempFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 1000L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPI(), 30000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPJ(), HealthMonitorService.ShouldWarnGpuTempFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 1000L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPI(), 61000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPj());
		string[] array2 = Enumerable.Repeat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 150).ToArray();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPK(), Lines(newRule: true, array2).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPk());
		string[] array3 = (from i in Enumerable.Range(0, 150)
			select (i % 2 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPI()).ToArray();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPL(), Lines(newRule: true, array3).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPl());
		Console.WriteLine();
		static int Lines(bool newRule, string[] array)
		{
			string lastFail = null;
			long lastWarnAtMs = 0L;
			int num = 0;
			for (int j = 0; j < array.Length; j++)
			{
				long num2 = (long)j * 200L;
				if (!newRule || HealthMonitorService.ShouldWarnGpuTempFailure(lastFail, lastWarnAtMs, array[j], num2))
				{
					num++;
					lastFail = array[j];
					lastWarnAtMs = num2;
				}
			}
			return num;
		}
	}

	private static void Wire()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPM());
		NetworkHelperClient.HelperResponse helperResponse = JsonSerializer.Deserialize<NetworkHelperClient.HelperResponse>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPm());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPN(), (!helperResponse.CpuAgeMs.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : helperResponse.CpuAgeMs.Value.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPn());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPO(), ((helperResponse.CpuSensors == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPo()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ((helperResponse.CpuTempSrc == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cif(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPP());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPp();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(Num(helperResponse.CpuTemp));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Num(helperResponse.CpuPower));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(Num(helperResponse.CpuClock));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPq());
		NetworkHelperClient.HelperResponse helperResponse2 = JsonSerializer.Deserialize<NetworkHelperClient.HelperResponse>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPR());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPr();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 4);
		defaultInterpolatedStringHandler.AppendFormatted(helperResponse2.CpuAgeMs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(helperResponse2.CpuTempSrc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(helperResponse2.CpuPowerSrc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(helperResponse2.CpuClockSrc);
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPT(), (helperResponse2.CpuSensors?.Count ?? (-1)).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ks(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPt());
		int num = JsonSerializer.Serialize(helperResponse2.CpuSensors).Length / helperResponse2.CpuSensors.Count;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPU(), (200 * num / _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPm().Length >= 20) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPu() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CtN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPV());
		string[] array = helperResponse2.CpuSensors[0].Split('|', 3);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPv();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(array[0]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(array[1]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(array[2]);
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPw());
		string[] array2 = helperResponse2.CpuSensors[5].Split('|', 3);
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPX();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
		defaultInterpolatedStringHandler.AppendFormatted(array2[0]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO());
		defaultInterpolatedStringHandler.AppendFormatted(array2[1]);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
		defaultInterpolatedStringHandler.AppendFormatted(array2[2]);
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPY());
		float result;
		List<(string, float)> t = (from s in helperResponse2.CpuSensors
			select s.Split('|', 3) into p
			where p.Length == 3 && p[0] == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwl() && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result)
			select (Name: p[2], Value: float.Parse(p[1], CultureInfo.InvariantCulture))).ToList();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPy(), Pick(t), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPz());
		Console.WriteLine();
	}

	private static void Teeth()
	{
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpA());
		List<(string, float)> temps = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 68f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 58f)
		};
		List<(string, float)> temps2 = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMU(), 72f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXr(), 45f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpa(), Num(OldPickValue(temps)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpC(), Num(OldPickValue(temps2)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpd(), (Num(OldPickValue(temps)) == Num(HealthMonitorService.CpuTempPick(temps).Value)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpe(), Num(OldPickValue(IntelUltra265K())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpG(), Num(IntelUltra265K().Max(((string Name, float Value) t) => t.Value)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpg());
		List<(string, float)> list = new List<(string, float)>
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMy(), 60f),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwP(), 70f)
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpH(), OldWinnerName(list) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + Num(OldPickValue(list)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cph(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpi(), Pick(list), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cmC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpJ());
		List<(string, float)> list2 = new List<(string, float)> { (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpj(), 44f) };
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpK(), OldWinnerName(list2) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + Pick(list2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpl(), Hud(newRule: false, 0L, 2000, 40000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpm());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpN(), Hud(newRule: true, 0L, 2000, 40000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpn());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpO(), Hud(newRule: false, 0L, 2000, 50000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpP());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpp(), Hud(newRule: false, 0L, 2000, 51000L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpq(), (Hud(newRule: false, 0L, 2000, 5000L) == Hud(newRule: true, 0L, 2000, 5000L)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpr(), Sweeps(newRule: false, 100, 120, 120, 3000).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cps());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpT(), 3000.ToString(CultureInfo.InvariantCulture), HealthMonitorService.HelperPollGapMs(320, -1L, helperAnswering: true, 10000L).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpt());
		int num = Enumerable.Repeat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 150).ToArray().Length;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpU(), num.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpu());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpV(), HealthMonitorService.ShouldWarnGpuTempFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPF(), 30000L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cPf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpv());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpW(), HealthMonitorService.ShouldLogHelperStale(alreadyLogged: false, fresh: false, -1L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bXJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpX());
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpx();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.ShouldLogHelperStale(alreadyLogged: false, fresh: false, 0L));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(HealthMonitorService.ShouldLogHelperStale(alreadyLogged: true, fresh: false, 0L));
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ccC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpY());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpy());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpZ(), OldCpuHwGate(120, 120).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cnh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cpz());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQA(), (OldCpuHwGate(120, 120) == HealthMonitorService.CpuHwGateMs(120, 120)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQa());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQB(), (OldCpuHwGate(120, 5600) * 100 / (OldCpuHwGate(120, 5600) + 5600)).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQb());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQC(), (HealthMonitorService.CpuHwGateMs(120, 5600) * 100 / (HealthMonitorService.CpuHwGateMs(120, 5600) + 5600)).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQD());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQd();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGap(OverlayService.SensorGapFor(100)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGap(OverlayService.SensorGapFor(500)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(OldPollGap(OverlayService.SensorGapFor(1250)));
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Buj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQe(), Poll(OverlayService.SensorGapFor(100), 720) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + Poll(OverlayService.SensorGapFor(1250), 720), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQG(), (OldPollGap(2000) == PollMs(2000, 1000)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQg());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQH(), SensorCadence.ParseDemandMs(null).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQI());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQi(), SensorCadence.SweepGapMs(SensorCadence.ParseDemandMs(null), -1L, 10000L, 120).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cNv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQj(), SensorCadence.SweepGapMs(Wire(1000), 10000L, 10000L, 120).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQk(), OldKick(running: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQL());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQl(), OldKick(running: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cOR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQM());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQm(), (OldKick(running: false) == Kick(running: false, logged: false)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQN());
		Console.WriteLine();
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQn());
		int seenSweepMs = R2FoldSeen(R2FoldSeen(R2FoldSeen(0, -1), -1), -1);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQO(), seenSweepMs.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQP(), R2FoldSeen(0, 400).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Clz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQp());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQQ(), R2FoldSeen(2000, -1).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQR());
		int num2 = R2PollGap(OverlayService.SensorGapFor(500), seenSweepMs);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQr(), num2.ToString(CultureInfo.InvariantCulture), 500.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQS());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQs(), PollMs(OverlayService.SensorGapFor(500), Evidence(-1, -1, -1).SeenMs).ToString(CultureInfo.InvariantCulture), 1000.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQT());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQt(), (num2 == PollMs(OverlayService.SensorGapFor(500), Evidence(-1, -1, -1).SeenMs)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQu(), R2PollGap(OverlayService.SensorGapFor(500), 2000).ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cjU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQv(), Traffic(60000, num2, SweepMs(-1, 120)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BVB() + Traffic(60000, PollMs(OverlayService.SensorGapFor(500), -1), SweepMs(-1, 120)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQX(), ((R2PollGap(OverlayService.SensorGapFor(500), seenSweepMs) <= 500) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + ((SensorCadence.InventoryOnWire(new List<string> { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua() }, asked: true) == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.coZ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cQY());
	}
}
