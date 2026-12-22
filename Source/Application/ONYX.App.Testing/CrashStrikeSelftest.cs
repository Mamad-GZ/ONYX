using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using ONYX.App.Engine;
using ONYX.App.Forms;
using ONYX.App.Models;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class CrashStrikeSelftest
{
	private static int _pass;

	private static int _fail;

	private static readonly string Owner5070Ti = GpuInfo.PciIdOf(new GpuInfo.AdapterCandidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aoy(), 4318u, 17179869184uL, 17179869184uL, IsSoftware: false, 11269u, 1098978392u, 0L));

	private static readonly string OwnerIgpu = GpuInfo.PciIdOf(new GpuInfo.AdapterCandidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPw(), 32902u, 134217728uL, 17179869184uL, IsSoftware: false, 32103u, 2297368643u, 0L));

	private static readonly string OtherNv = GpuInfo.PciIdOf(new GpuInfo.AdapterCandidate(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDz(), 4318u, 10737418240uL, 17179869184uL, IsSoftware: false, 8710u, 1081152600u, 0L));

	private static readonly Regex RxLog = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCU(), RegexOptions.Compiled);

	private static readonly Regex RxHit = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCu(), RegexOptions.Compiled);

	private const string TicketSeed = "{\"GpuTuneCalibLevel\":3,\"GpuTuneHwSignature\":\"NVIDIA GeForce RTX 3080|32.0.15.9186|bench-2048mix-v11\",\"GpuTuneLevel\":3,\"GpuTuneL3UvOffKhz\":180000,\"GpuTuneEffOffsetKhz\":180000,\"GpuTuneEffLockMhz\":1950,\"GpuTuneMode\":\"efficiency\",\"GpuTuneMemProfile\":\"safe\",\"GpuTuneMemLastCleanKhz\":760000,\"GpuTuneMemOffsetKhz\":646000,\"GpuTuneMemGainBand\":\"noise\"";

	private static void C(string name, bool ok, string detail)
	{
		if (ok)
		{
			_pass++;
		}
		else
		{
			_fail++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -46);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static AgentSettingsService Open(string dir)
	{
		AgentSettingsService agentSettingsService = new AgentSettingsService(new DpapiSecretProtector(), dir);
		agentSettingsService.ReadIntoSession();
		return agentSettingsService;
	}

	private static GpuTuneService.PreviousDeath D(RunMarkerService.PreviousOutcome o, RunMarkerService.MachineDeath m)
	{
		return new GpuTuneService.PreviousDeath(o, m, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
	}

	private static DateTime U(int y, int mo, int d, int h, int mi, int s)
	{
		return new DateTime(y, mo, d, h, mi, s, DateTimeKind.Utc);
	}

	private static string X(string provider, int id, DateTime utc, int rid, int level = 1, params (string K, string V)[] data)
	{
		return string.Concat(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvw(), provider, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvX(), id.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvx(), level.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvY(), utc.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvy(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BvZ(), rid.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bvz(), string.Concat(data.Select(((string K, string V) d) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAh() + d.K + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAI() + d.V + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAi())), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWA());
	}

	private static string Kp41(DateTime utc, int rid, long bug = 0L, long sleep = 0L, long press = 0L)
	{
		return X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWa(), 41, utc, rid, 1, (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWB(), bug.ToString(CultureInfo.InvariantCulture)), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWb(), sleep.ToString(CultureInfo.InvariantCulture)), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWC(), press.ToString(CultureInfo.InvariantCulture)), (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs()));
	}

	public static int Run()
	{
		_pass = (_fail = 0);
		GpuTuneService.IdentityHeldOverride = false;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWD());
		Console.WriteLine();
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen), GpuTuneService.StrikeVerdict.Strike, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWE());
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.PowerButton), GpuTuneService.StrikeVerdict.Strike, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWF());
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None), GpuTuneService.StrikeVerdict.AppOnly, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWG());
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous), GpuTuneService.StrikeVerdict.Strike, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWH());
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Unknown), GpuTuneService.StrikeVerdict.Strike, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWI());
		RunMarkerService.PreviousOutcome[] array = new RunMarkerService.PreviousOutcome[5]
		{
			RunMarkerService.PreviousOutcome.Clean,
			RunMarkerService.PreviousOutcome.WindowsShutdown,
			RunMarkerService.PreviousOutcome.IntentionalRestart,
			RunMarkerService.PreviousOutcome.Upgraded,
			RunMarkerService.PreviousOutcome.Unknown
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (RunMarkerService.PreviousOutcome previousOutcome in array)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWi());
			defaultInterpolatedStringHandler.AppendFormatted(previousOutcome);
			V(defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), D(previousOutcome, RunMarkerService.MachineDeath.BlueScreen), GpuTuneService.StrikeVerdict.NotACrash, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWJ());
		}
		V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen), GpuTuneService.StrikeVerdict.NothingLive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWK());
		DateTime seen = U(2026, 9, 20, 12, 0, 0);
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWk(), new string[1] { X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL(), 1001, seen.AddMinutes(3.0), 10, 2) }, truncated: false, RunMarkerService.MachineDeath.BlueScreen, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWl());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWM(), new string[1] { Kp41(seen.AddMinutes(3.0), 11, 278L, 0L, 0L) }, truncated: false, RunMarkerService.MachineDeath.BlueScreen, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWm());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWN(), new string[1] { Kp41(seen.AddMinutes(3.0), 12, 0L, 0L, seen.AddMinutes(1.0).ToFileTimeUtc()) }, truncated: false, RunMarkerService.MachineDeath.PowerButton, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWn());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWO(), new string[1] { Kp41(seen.AddMinutes(3.0), 13, 0L, 0L, 0L) }, truncated: false, RunMarkerService.MachineDeath.Ambiguous, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWo());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWP(), new string[1] { Kp41(seen.AddMinutes(3.0), 30, 0L, 0L, seen.AddMinutes(-1.0).ToFileTimeUtc()) }, truncated: false, RunMarkerService.MachineDeath.Ambiguous, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWp());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWQ(), new string[1] { Kp41(seen.AddMinutes(3.0), 14, 0L, 4L, seen.AddMinutes(1.0).ToFileTimeUtc()) }, truncated: false, RunMarkerService.MachineDeath.Ambiguous, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWq());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWR(), new string[1] { X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr(), 6008, seen.AddMinutes(3.0), 15, 2) }, truncated: false, RunMarkerService.MachineDeath.Ambiguous, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWS());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWs(), new string[2]
		{
			Kp41(seen.AddMinutes(-4.0), 16, 278L, 0L, 0L),
			X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL(), 1001, seen.AddMinutes(-4.0), 17, 2)
		}, truncated: false, RunMarkerService.MachineDeath.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWT());
		List<string> list = (from num in Enumerable.Range(0, 200)
			select X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ekr(), 17, seen.AddMinutes(-9.0).AddSeconds(num), 100 + num, 3)).ToList();
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWt(), list, truncated: true, RunMarkerService.MachineDeath.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWU());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWu(), list.Take(199).Append(Kp41(seen.AddMinutes(3.0), 999, 279L, 0L, 0L)), truncated: true, RunMarkerService.MachineDeath.BlueScreen, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWV());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWv(), list.Take(5), truncated: false, RunMarkerService.MachineDeath.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWW());
		M(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWw(), new string[2]
		{
			X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWr(), 6008, seen.AddMinutes(3.0), 20, 2),
			Kp41(seen.AddMinutes(3.0), 21, 281L, 0L, 0L)
		}, truncated: false, RunMarkerService.MachineDeath.BlueScreen, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWX());
		string fx = TdrWatchSelftest.FindFixture();
		if (fx == null)
		{
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWx(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWY());
		}
		else
		{
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWy(), U(2026, 9, 9, 20, 4, 10), U(2026, 9, 9, 20, 11, 30), RunMarkerService.MachineDeath.Ambiguous, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWZ());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWz(), U(2026, 9, 9, 20, 15, 0), U(2026, 9, 9, 20, 30, 0), RunMarkerService.MachineDeath.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwA());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwa(), U(2026, 9, 12, 14, 17, 0), U(2026, 9, 12, 17, 0, 0), RunMarkerService.MachineDeath.PowerButton, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwB());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwb(), U(2026, 9, 19, 6, 27, 20), U(2026, 9, 19, 20, 31, 0), RunMarkerService.MachineDeath.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwC());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwc(), U(2026, 8, 9, 21, 54, 48), U(2026, 8, 9, 22, 0, 0), RunMarkerService.MachineDeath.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwD());
			E(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwd(), U(2026, 9, 9, 20, 4, 10), U(2026, 9, 9, 20, 11, 30), RunMarkerService.MachineDeath.Unknown, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwE(), Path.Combine(Path.GetDirectoryName(fx), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwe()));
			(RunMarkerService.PreviousOutcome Outcome, string? Detail, RunMarkerService.MachineDeath Machine) tuple = RunMarkerService.JudgeMarkerEvidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), (fx, PathType.FilePath));
			RunMarkerService.PreviousOutcome item = tuple.Outcome;
			RunMarkerService.MachineDeath item2 = tuple.Machine;
			string name14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwf();
			bool ok = item == RunMarkerService.PreviousOutcome.Died && item2 == RunMarkerService.MachineDeath.PowerButton;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwG());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwg());
			defaultInterpolatedStringHandler.AppendFormatted(item2);
			C(name14, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			(RunMarkerService.PreviousOutcome Outcome, string? Detail, RunMarkerService.MachineDeath Machine) tuple2 = RunMarkerService.JudgeMarkerEvidence(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNz(), (fx, PathType.FilePath));
			RunMarkerService.PreviousOutcome item3 = tuple2.Outcome;
			RunMarkerService.MachineDeath item4 = tuple2.Machine;
			string name15 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwh();
			bool ok2 = item3 == RunMarkerService.PreviousOutcome.WindowsShutdown && item4 == RunMarkerService.MachineDeath.Unknown;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwI());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwg());
			defaultInterpolatedStringHandler.AppendFormatted(item4);
			C(name15, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwi() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(text);
		try
		{
			File.WriteAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwj());
			AgentSettingsService svc = Open(text);
			AgentSettings s = svc.Settings;
			string name16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwK();
			bool ok3 = s.GpuTuneCalibLevel == 3 && s.GpuTuneCrashStrikes == 0 && s.GpuTuneLevel == 3 && s.GpuTuneL3AmdUvMv == -90;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwk());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneCalibLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwL());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwl());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneCrashStrikes);
			C(name16, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			NoStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwM(), D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None), GpuTuneService.StrikeVerdict.AppOnly, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwm());
			NoStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwN(), D(RunMarkerService.PreviousOutcome.WindowsShutdown, RunMarkerService.MachineDeath.Unknown), GpuTuneService.StrikeVerdict.NotACrash, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwn());
			GpuTuneService.MarkProfileLive(svc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwO());
			GpuTuneService.StrikeVerdict num2 = GpuTuneService.NoteCrashIfProfileWasLive(svc, D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), true, false);
			GpuTuneService.CrashNotice crashNotice = GpuTuneService.ParseNotice(s.GpuTuneCrashNotice);
			string name17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwP();
			bool ok4 = num2 == GpuTuneService.StrikeVerdict.Strike && s.GpuTuneLevel == 2 && s.GpuTuneAmdUvDeltaMv == -75 && s.GpuTuneCalibLevel == 3 && s.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && s.GpuTuneLiveProfile.Length == 0 && (object)crashNotice != null && crashNotice.Scan == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO() && crashNotice.System && crashNotice.FromLevel == 3 && crashNotice.ToLevel == 2 && crashNotice.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && s.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(104, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwQ());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwR());
			defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneCrashNotice.Length > 0);
			C(name17, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
			AgentSettingsService agentSettingsService = Open(text);
			AgentSettings settings = agentSettingsService.Settings;
			string name18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwr();
			int num3;
			if (settings.GpuTuneLevel == 2 && settings.GpuTuneAmdUvDeltaMv == -75)
			{
				GpuTuneService.CrashNotice crashNotice2 = GpuTuneService.ParseNotice(settings.GpuTuneCrashNotice);
				num3 = (((object)crashNotice2 != null && crashNotice2.ToLevel == 2) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwS());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bws());
			C(name18, (byte)num3 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.MarkProfileLive(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwO());
			GpuTuneService.StrikeVerdict num4 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService, D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), true, false);
			string name19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwt();
			bool ok5 = num4 == GpuTuneService.StrikeVerdict.Strike && settings.GpuTuneLevel == 1 && settings.GpuTuneAmdUvDeltaMv == -60 && settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU() && settings.GpuTuneMemOffsetKhz == 138000 && settings.GpuTuneCalibLevel == 3;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwu());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwq());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemProfile);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwv());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
			C(name19, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.MarkProfileLive(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwO());
			GpuTuneService.StrikeVerdict num5 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService, D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), true, false);
			GpuTuneService.CrashNotice crashNotice3 = GpuTuneService.ParseNotice(settings.GpuTuneCrashNotice);
			string name20 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwW();
			bool ok6 = num5 == GpuTuneService.StrikeVerdict.Strike && settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && settings.GpuTuneLevel == 1 && settings.GpuTuneCalibLevel == 3 && settings.GpuTuneHwSignature.Length > 0 && (object)crashNotice3 != null && crashNotice3.FromLevel == 1 && crashNotice3.ToLevel == 0 && GpuTuneService.CrashNoticeOffersRescan(crashNotice3, Owner5070Ti, identityKnown: true);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(150, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bww());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwX());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCalibLevel);
			C(name20, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.MarkProfileLive(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwY());
			GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService, D(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), true, false);
			string name21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwy();
			int num6;
			if (settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && settings.GpuTuneLevel == 1)
			{
				GpuTuneService.CrashNotice crashNotice4 = GpuTuneService.ParseNotice(settings.GpuTuneCrashNotice);
				num6 = (((object)crashNotice4 != null && crashNotice4.FromLevel == 0 && crashNotice4.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ()) ? 1 : 0);
			}
			else
			{
				num6 = 0;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwz());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemProfile);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXA());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneLevel);
			C(name21, (byte)num6 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
			void NoStrike(string name13, GpuTuneService.PreviousDeath d, GpuTuneService.StrikeVerdict want, string why)
			{
				GpuTuneService.MarkProfileLive(svc, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwO());
				GpuTuneService.StrikeVerdict strikeVerdict = GpuTuneService.NoteCrashIfProfileWasLive(svc, d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), true, false);
				bool ok8 = strikeVerdict == want && s.GpuTuneCrashStrikes == 0 && s.GpuTuneLiveProfile.Length == 0 && s.GpuTuneCalibLevel == 3 && s.GpuTuneLevel == 3 && s.GpuTuneCrashNotice.Length == 0;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(31, 6);
				defaultInterpolatedStringHandler2.AppendFormatted(why);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
				defaultInterpolatedStringHandler2.AppendFormatted(strikeVerdict);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCv());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneCrashStrikes);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXA());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneCalibLevel);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneLevel);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCW());
				defaultInterpolatedStringHandler2.AppendFormatted(s.GpuTuneLiveProfile);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				C(name13, ok8, defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		}
		finally
		{
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
		GpuTuneService.StepDown value = GpuTuneService.PlanStepDown(tuneLive: true, 3, hasLevelBase: true, vramLive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXa(), value.FromLevel == 3 && value.ToLevel == 2 && value.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), $"{value}");
		value = GpuTuneService.PlanStepDown(tuneLive: true, 1, hasLevelBase: true, vramLive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXB(), value.TuneTurnedOff, $"{value}");
		value = GpuTuneService.PlanStepDown(tuneLive: true, 3, hasLevelBase: false, vramLive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
		string name22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXb();
		bool tuneTurnedOff = value.TuneTurnedOff;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXC());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		C(name22, tuneTurnedOff, defaultInterpolatedStringHandler.ToStringAndClear());
		value = GpuTuneService.PlanStepDown(tuneLive: true, GpuTuneService.EffectiveLevel(3, 2), hasLevelBase: true, vramLive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
		string name23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXc();
		bool ok7 = value.FromLevel == 2 && value.ToLevel == 1;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXD());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		C(name23, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
		value = GpuTuneService.PlanStepDown(tuneLive: false, 3, hasLevelBase: true, vramLive: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXd(), !value.Any, $"{value}");
		value = GpuTuneService.PlanStepDown(tuneLive: false, 3, hasLevelBase: true, vramLive: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXe(), value.VramFrom == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && value.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), $"{value}");
		AgentSettings s2 = new AgentSettings
		{
			GpuTuneAmdUvDeltaMv = -60,
			GpuTuneAmdUvBoughtClock = true,
			GpuTuneAmdCoolUvMv = -60,
			GpuTuneAmdCoolPowerPct = -10
		};
		AgentSettings s3 = new AgentSettings
		{
			GpuTuneAmdUvDeltaMv = -60
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXF(), !GpuTuneService.LiveLeverFollowsLevel(s2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true) && GpuTuneService.PlanStepDown(tuneLive: true, 3, hasLevelBase: true, vramLive: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), GpuTuneService.LiveLeverFollowsLevel(s2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true)).TuneTurnedOff, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXf());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXG(), GpuTuneService.LiveLeverFollowsLevel(s3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true) && GpuTuneService.LiveLeverFollowsLevel(s3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(), isAmd: true) && GpuTuneService.LiveLeverFollowsLevel(s3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), isAmd: true) && !GpuTuneService.LiveLeverFollowsLevel(new AgentSettings
		{
			GpuTuneAmdUvDeltaMv = -60,
			GpuTuneAmdMaxCoolFactoryVolt = true
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), isAmd: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXH());
		AgentSettings s4 = new AgentSettings
		{
			GpuTuneL3AmdUvMv = -60,
			GpuTuneL3CoreKhz = 30000,
			GpuTuneAmdUvDeltaMv = -60
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXh(), !GpuTuneService.StepChangesLiveLever(s4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true, overdriveN: true, 3, 2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXI());
		AgentSettings s5 = new AgentSettings
		{
			GpuTuneL3AmdUvMv = -30,
			GpuTuneL3CoreKhz = 210000
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXi(), GpuTuneService.StepChangesLiveLever(s5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true, overdriveN: false, 3, 2) && !GpuTuneService.StepChangesLiveLever(s5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), isAmd: true, overdriveN: false, 2, 1) && GpuTuneService.StepChangesLiveLever(s5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(), isAmd: true, overdriveN: false, 2, 1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXJ());
		string text2 = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwi() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		Directory.CreateDirectory(text2);
		try
		{
			File.WriteAllText(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXj());
			AgentSettingsService agentSettingsService2 = Open(text2);
			GpuTuneService.StepDown value2 = GpuTuneService.StepDownAfterCrash(agentSettingsService2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), true, false);
			string name24 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXk();
			int num7;
			if (value2.TuneTurnedOff && agentSettingsService2.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd())
			{
				GpuTuneService.CrashNotice crashNotice5 = GpuTuneService.ParseNotice(agentSettingsService2.Settings.GpuTuneCrashNotice);
				if ((object)crashNotice5 != null && crashNotice5.FromLevel == 3 && crashNotice5.ToLevel == 0)
				{
					num7 = (GpuTuneService.GameCrashNoticeText(GpuTuneService.ParseNotice(agentSettingsService2.Settings.GpuTuneCrashNotice)).Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXL()) ? 1 : 0);
					goto IL_12ab;
				}
			}
			num7 = 0;
			goto IL_12ab;
			IL_12ab:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(134, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXl());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			C(name24, (byte)num7 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		finally
		{
			try
			{
				Directory.Delete(text2, recursive: true);
			}
			catch
			{
			}
		}
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXM(), GpuTuneService.LiveLeverFollowsLevel(new AgentSettings
		{
			GpuTuneL3McLockMhz = 2400,
			GpuTuneL3McOffKhz = 90000
		}, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), isAmd: false) && !GpuTuneService.LiveLeverFollowsLevel(new AgentSettings(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg(), isAmd: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXm());
		string name25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXN();
		(bool, bool) tuple3 = GpuTuneService.LiveHalves(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT());
		int num8;
		if (tuple3.Item1 && tuple3.Item2)
		{
			tuple3 = GpuTuneService.LiveHalves(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx());
			if (!tuple3.Item1 && tuple3.Item2)
			{
				tuple3 = GpuTuneService.LiveHalves(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXg());
				if (tuple3.Item1 && !tuple3.Item2)
				{
					tuple3 = GpuTuneService.LiveHalves(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					num8 = ((!tuple3.Item1 && !tuple3.Item2) ? 1 : 0);
					goto IL_13c4;
				}
			}
		}
		num8 = 0;
		goto IL_13c4;
		IL_13c4:
		C(name25, (byte)num8 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXn());
		var (text3, text4) = GpuTuneService.GameCrashNoticeText(new GpuTuneService.CrashNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), System: false, 1, Remembered: true, Finished: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Retry: false, 3, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXO(), text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXo()) && text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXP()) && !text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr()) && text3.Length > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXp());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXQ(), GpuTuneService.CalibrationVendorIsAmd(currentKnown: false, GpuVendor.Intel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), hasAmd: true, hasNvidia: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXq());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXR(), !GpuTuneService.CalibrationVendorIsAmd(currentKnown: false, GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAi(), hasAmd: true, hasNvidia: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXS(), GpuTuneService.CalibrationVendorIsAmd(currentKnown: true, GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BBd(), hasAmd: true, hasNvidia: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXs());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXT(), !GpuTuneService.CalibrationVendorIsAmd(currentKnown: true, GpuVendor.Amd, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXt(), hasAmd: true, hasNvidia: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXu(), GpuTuneService.CalibrationVendorIsAmd(currentKnown: false, GpuVendor.Intel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), hasAmd: true, hasNvidia: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXv(), GpuTuneService.SweepVendorIsAmd(cardVisible: false, primaryIsAmd: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), amdMarkers: true, calibrationVendorIsAmd: false, hasAmd: false, hasNvidia: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXW());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXw(), !GpuTuneService.SweepVendorIsAmd(cardVisible: false, primaryIsAmd: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), amdMarkers: false, calibrationVendorIsAmd: false, hasAmd: false, hasNvidia: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXx(), GpuTuneService.SweepVendorIsAmd(cardVisible: false, primaryIsAmd: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAI(), amdMarkers: false, calibrationVendorIsAmd: false, hasAmd: true, hasNvidia: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXy(), !GpuTuneService.SweepVendorIsAmd(cardVisible: true, primaryIsAmd: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAI(), amdMarkers: true, calibrationVendorIsAmd: true, hasAmd: true, hasNvidia: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXz(), GpuTuneService.SweepCardHalfDefers(cardVisible: false, sweepAmd: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxA());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxa(), !GpuTuneService.SweepCardHalfDefers(cardVisible: false, sweepAmd: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxb(), !GpuTuneService.SweepCardHalfDefers(cardVisible: true, sweepAmd: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxc(), GpuIdentity.MemoryKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxd(), GpuIdentity.MemoryKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxe(), GpuIdentity.MemoryKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BAc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxf(), GpuIdentity.MemoryKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXt(), true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BEj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxG());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxg(), DriverResetCanary.Classify(0, 2000L) == DriverResetCanary.Kind.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxH(), DriverResetCanary.Classify(-2005270522, 2000L) == DriverResetCanary.Kind.Reset && DriverResetCanary.Classify(-2005270521, 2000L) == DriverResetCanary.Kind.Reset && DriverResetCanary.Classify(-2005270496, 2000L) == DriverResetCanary.Kind.Reset, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxh());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxI(), DriverResetCanary.Classify(-2005270523, 2000L) == DriverResetCanary.Kind.DriverReplaced, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxi());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxJ(), DriverResetCanary.Classify(-2005270521, 60000L) == DriverResetCanary.Kind.Slept, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxj());
		T146Evidence();
		GpuTuneService.IdentityHeldOverride = null;
		Console.WriteLine();
		string value3;
		if (_fail != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxK());
			defaultInterpolatedStringHandler.AppendFormatted(_fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxk());
			defaultInterpolatedStringHandler.AppendFormatted(_pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BJw());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(value3);
		return (_fail != 0) ? 1 : 0;
		void E(string name13, DateTime lastSeen, DateTime now, RunMarkerService.MachineDeath want, string why, string? path = null)
		{
			RunMarkerService.ReadSystemCrashRecordFor(lastSeen, now, out var death, path ?? fx, PathType.FilePath);
			bool ok9 = death == want;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler3.AppendFormatted(why);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCV());
			defaultInterpolatedStringHandler3.AppendFormatted(death);
			C(name13, ok9, defaultInterpolatedStringHandler3.ToStringAndClear());
		}
		void M(string name13, IEnumerable<string> xmls, bool truncated, RunMarkerService.MachineDeath want, string why)
		{
			RunMarkerService.MachineDeath machineDeath = RunMarkerService.ClassifyMachineDeath(xmls, seen, truncated);
			bool ok10 = machineDeath == want;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler4.AppendFormatted(why);
			defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCV());
			defaultInterpolatedStringHandler4.AppendFormatted(machineDeath);
			C(name13, ok10, defaultInterpolatedStringHandler4.ToStringAndClear());
		}
		static void V(string name13, string live, GpuTuneService.PreviousDeath d, GpuTuneService.StrikeVerdict want, string why)
		{
			GpuTuneService.StrikeVerdict strikeVerdict2 = GpuTuneService.JudgeCrashStrike(live, d);
			bool ok11 = strikeVerdict2 == want;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler5.AppendFormatted(why);
			defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCV());
			defaultInterpolatedStringHandler5.AppendFormatted(strikeVerdict2);
			C(name13, ok11, defaultInterpolatedStringHandler5.ToStringAndClear());
		}
	}

	private static DateTime Iso(string s)
	{
		return DateTime.SpecifyKind(DateTime.Parse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal), DateTimeKind.Utc);
	}

	private static TdrWatchService.TdrHit NvHit(string isoZ, string subject)
	{
		return new TdrWatchService.TdrHit(Iso(isoZ), TdrWatchService.TdrKind.NvidiaError, 153, subject, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL());
	}

	private static string JL(string isoZ, string kind, params string[] f)
	{
		return GpuLiveJournal.FormatLine(Iso(isoZ), kind, f);
	}

	private static string Live(string isoZ, string tune, int level, int khz, string key, string vendor = "NVIDIA")
	{
		return JL(isoZ, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(), GpuLiveJournal.TuneField(tune, level), khz.ToString(CultureInfo.InvariantCulture), key, vendor);
	}

	private static GpuLiveJournal.Timeline TL(params string[] lines)
	{
		return GpuLiveJournal.Timeline.Parse(lines);
	}

	private static (List<string> Journal, List<TdrWatchService.TdrHit> Hits, List<TdrWatchService.AppReset> App) ConvertTicketLog(IEnumerable<string> lines)
	{
		List<string> i = new List<string>();
		List<TdrWatchService.TdrHit> list = new List<TdrWatchService.TdrHit>();
		List<TdrWatchService.AppReset> list2 = new List<TdrWatchService.AppReset>();
		string tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		string last = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int level = 0;
		int vram = 0;
		foreach (string line in lines)
		{
			Match match = RxLog.Match(line);
			if (!match.Success)
			{
				continue;
			}
			DateTime dateTime = DateTime.SpecifyKind(DateTime.ParseExact(match.Groups[1].Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture).AddHours(-3.0).AddMinutes(-30.0), DateTimeKind.Utc);
			string value = match.Groups[2].Value;
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rI(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxl()));
				tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				level = 0;
				vram = 0;
				last = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxM(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()));
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxn(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo()));
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxP(), StringComparison.Ordinal) && value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxp(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()));
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxP(), StringComparison.Ordinal) && value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxQ(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo()));
				continue;
			}
			if (value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxq(), StringComparison.Ordinal))
			{
				list2.Add(new TdrWatchService.AppReset(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxr()));
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxS(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), Regex.Match(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxs()).Groups[1].Value));
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxT(), StringComparison.Ordinal) && value.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxt(), StringComparison.Ordinal))
			{
				i.Add(GpuLiveJournal.FormatLine(dateTime, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), Regex.Match(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxU()).Groups[1].Value));
				continue;
			}
			Match match2 = Regex.Match(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxu());
			if (match2 != null && match2.Success)
			{
				vram = int.Parse(match2.Groups[1].Value, CultureInfo.InvariantCulture) * 1000;
				Emit(dateTime);
				continue;
			}
			if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxV(), StringComparison.Ordinal))
			{
				vram = 0;
				Emit(dateTime);
				continue;
			}
			Match match3 = Regex.Match(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxv());
			if (match3 != null && match3.Success)
			{
				tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
				string value2 = match3.Groups[1].Value;
				int num = ((!(value2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxW())) ? ((value2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxw()) ? 2 : ((value2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxX()) ? 1 : 0)) : 3);
				level = num;
				Emit(dateTime);
			}
			else if (value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxx(), StringComparison.Ordinal))
			{
				tune = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				level = 0;
				Emit(dateTime);
			}
			else
			{
				if (!value.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxY(), StringComparison.Ordinal))
				{
					continue;
				}
				DateTime dateTime2 = ((list.Count > 0) ? list.Max((TdrWatchService.TdrHit h) => h.WhenUtc) : DateTime.MinValue);
				foreach (Match item in RxHit.Matches(value))
				{
					TdrWatchService.TdrHit tdrHit = new TdrWatchService.TdrHit(DateTime.SpecifyKind(DateTime.ParseExact(item.Groups[1].Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture), DateTimeKind.Utc), TdrWatchService.TdrKind.NvidiaError, int.Parse(item.Groups[2].Value, CultureInfo.InvariantCulture), item.Groups[3].Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL());
					if (tdrHit.WhenUtc > dateTime2)
					{
						list.Add(tdrHit);
					}
				}
			}
		}
		list.Sort((TdrWatchService.TdrHit a, TdrWatchService.TdrHit c) => a.WhenUtc.CompareTo(c.WhenUtc));
		return (Journal: i, Hits: list, App: list2);
		void Emit(DateTime t)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(tune);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(level);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
			defaultInterpolatedStringHandler.AppendFormatted(vram);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (!(text == last))
			{
				last = text;
				i.Add(GpuLiveJournal.FormatLine(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oe(), GpuLiveJournal.TuneField(tune, level), vram.ToString(CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
			}
		}
	}

	private static string? FindT146Fixture()
	{
		string[] array = new string[2]
		{
			AppContext.BaseDirectory,
			Environment.CurrentDirectory
		};
		for (int i = 0; i < array.Length; i++)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(array[i]);
			int num = 0;
			while (directoryInfo != null && num < 12)
			{
				string text = Path.Combine(directoryInfo.FullName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYA());
				if (File.Exists(text))
				{
					return text;
				}
				num++;
				directoryInfo = directoryInfo.Parent;
			}
		}
		return null;
	}

	private static string Keys(IEnumerable<GpuTuneService.Incident> xs)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), xs.Select((GpuTuneService.Incident i) => i.T0.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAJ(), CultureInfo.InvariantCulture)));
	}

	private static void T146Evidence()
	{
		GpuLiveJournal.ResetForTest();
		string cardKeyOverride = GpuTuneService.CardKeyOverride;
		try
		{
			T146Rules();
			T146Journal();
			T146Ticket();
			T146Disk();
			T146Pure();
			T146Round3();
		}
		finally
		{
			GpuTuneService.CardKeyOverride = cardKeyOverride;
			GpuTuneService.IdentityHeldOverride = false;
			GpuLiveJournal.ResetForTest();
		}
	}

	private static void T146Rules()
	{
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYa(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), PD(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), resetEvidence: true) == GpuTuneService.StrikeVerdict.DriverReset, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYB());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYb(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), PD(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), resetEvidence: true) == GpuTuneService.StrikeVerdict.Strike, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYc(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), PD(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), resetEvidence: true, diedInOwnRun: true) == GpuTuneService.StrikeVerdict.OwnRun, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYd(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), PD(RunMarkerService.PreviousOutcome.WindowsShutdown, RunMarkerService.MachineDeath.Unknown, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), resetEvidence: true) == GpuTuneService.StrikeVerdict.DriverReset, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYe(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), PD(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == GpuTuneService.StrikeVerdict.NothingLive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYF());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYf(), GpuTuneService.JudgeCrashStrike(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), PD(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) == GpuTuneService.StrikeVerdict.AppOnly, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYG());
		string t = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYH(), new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYi()
		}.All((string s) => Cl(NvHit(t, s), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Reset), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYj(), Cl(NvHit(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Fault && Cl(NvHit(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYk()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Fault && Cl(NvHit(t, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Fault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYl());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYM(), Cl(new TdrWatchService.TdrHit(Iso(t), TdrWatchService.TdrKind.NvidiaError, 14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYn(), Cl(new TdrWatchService.TdrHit(Iso(t), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.Reset, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYo());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYP(), Cl(new TdrWatchService.TdrHit(Iso(t), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYQ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.None && Cl(new TdrWatchService.TdrHit(Iso(t), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYS(), (object)GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1]
		{
			new TdrWatchService.TdrHit(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg()), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYq(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR())
		}), Array.Empty<TdrWatchService.AppReset>(), TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())), DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYT())).Charge == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYt());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYU(), Cl(new TdrWatchService.TdrHit(Iso(t), TdrWatchService.TdrKind.AppBlocked, 4109, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYu(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) == TdrWatchService.GpuEvidence.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYv(), GpuTuneService.GpuBugcheck(281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && GpuTuneService.GpuBugcheck(278L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && GpuTuneService.GpuBugcheck(268435690L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYW());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYw(), !GpuTuneService.GpuBugcheck(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && !GpuTuneService.GpuBugcheck(10L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && !GpuTuneService.GpuBugcheck(292L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYx());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYY(), GpuTuneService.GpuBugcheck(126L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYZ());
		DateTime lastSeenUtc = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYz());
		string[] xmls = new string[2]
		{
			Kp41(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByA()), 50, 281L, 0L, 0L),
			X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL(), 1001, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bya()), 51, 2, (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byb()))
		};
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByC();
		(long, string) tuple = RunMarkerService.BugcheckAfter(xmls, lastSeenUtc);
		bool ok = tuple.Item1 == 281 && tuple.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aAJ());
		defaultInterpolatedStringHandler.AppendFormatted(RunMarkerService.BugcheckAfter(xmls, lastSeenUtc));
		C(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byc(), RunMarkerService.BugcheckAfter(new string[1] { Kp41(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByA()), 52, 268435582L, 0L, 0L) }, lastSeenUtc).Code == 126, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByD());
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byd();
		tuple = RunMarkerService.BugcheckAfter(new string[2]
		{
			X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL(), 1001, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bya()), 53, 2, (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byb())),
			X(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BWL(), 1019, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByE()), 54, 2, (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bye(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYy()))
		}, lastSeenUtc);
		C(name2, tuple.Item1 == 281 && tuple.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByF());
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byf();
		tuple = RunMarkerService.BugcheckAfter(new string[1] { Kp41(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByG()), 55, 281L, 0L, 0L) }, lastSeenUtc);
		C(name3, tuple.Item1 == 0L && tuple.Item2 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byg());
		static TdrWatchService.GpuEvidence Cl(TdrWatchService.TdrHit h, string v)
		{
			return TdrWatchService.ClassifyEvidence(h, v);
		}
		static GpuTuneService.PreviousDeath PD(RunMarkerService.PreviousOutcome o, RunMarkerService.MachineDeath m, long bug = 0L, string drv = "")
		{
			return new GpuTuneService.PreviousDeath(o, m, bug, drv);
		}
	}

	private static void T146Journal()
	{
		DateTime dateTime = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByH());
		DateTime nowUtc = dateTime.AddMinutes(3.0);
		GpuLiveJournal.Timeline tl = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		string[] source2 = new string[2]
		{
			JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()),
			Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByJ(), DriverResetWitness.ShouldRead(tl, dateTime, nowUtc, tuneRunning: false) && !FirstLineAfter(source2, dateTime), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byj());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByK(), !DriverResetWitness.ShouldRead(TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 0, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())), dateTime, nowUtc, tuneRunning: false), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byk());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByL(), !DriverResetWitness.ShouldRead(tl, dateTime, nowUtc, tuneRunning: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byl());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByM(), DriverResetWitness.TickGapIsSleep(0L, 120001L) && !DriverResetWitness.TickGapIsSleep(0L, 60500L) && !DriverResetWitness.TickGapIsSleep(-1L, 999999L), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bym());
		GpuLiveJournal.Timeline timeline = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxl()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByO()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 1, 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byo();
		GpuLiveJournal.LiveState? lastStateOfDeadProcess = timeline.LastStateOfDeadProcess;
		int num;
		if (lastStateOfDeadProcess.HasValue)
		{
			GpuLiveJournal.LiveState valueOrDefault = lastStateOfDeadProcess.GetValueOrDefault();
			if (valueOrDefault.Tune == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && valueOrDefault.Level == 1 && valueOrDefault.VramKhz == 646000 && valueOrDefault.Vendor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL() && timeline.HasDeadProcessLines)
			{
				num = (timeline.InGameAt(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByP())) ? 1 : 0);
				goto IL_0289;
			}
		}
		num = 0;
		goto IL_0289;
		IL_0289:
		C(name, (byte)num != 0, timeline.LastStateOfDeadProcess?.Text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		GpuLiveJournal.Timeline timeline2 = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 1, 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByQ(), !timeline2.LastStateOfDeadProcess.HasValue && !timeline2.LiveBetween(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byq()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByR())).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byr());
		GpuLiveJournal.Timeline timeline3 = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 1, 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb()));
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByT();
		lastStateOfDeadProcess = timeline3.LastStateOfDeadProcess;
		C(name2, lastStateOfDeadProcess.HasValue && !lastStateOfDeadProcess.GetValueOrDefault().Any && !timeline3.LiveBetween(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byt()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByU())).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byu());
		GpuLiveJournal.Timeline timeline4 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byw(), timeline4.OwnRunOpenAtEnd == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW() && TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo())).OwnRunOpenAtEnd == null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byx());
		List<string> list = new List<string>();
		list.Add(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()));
		list.Add(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		List<string> list2 = list;
		for (int i = 0; i < 1500; i++)
		{
			list2.Add(JL(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byy()).AddSeconds(i).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), (i % 2 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), (i % 2 == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByZ()));
		}
		List<string> list3 = GpuLiveJournal.TrimKeep(list2, 1000);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZA();
		bool ok = list3.Count <= 1006 && TL(list3.ToArray()).AnyLiveIn(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZa()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZB()));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZb());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZC());
		C(name3, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZc(), TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byh(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZd()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZD(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZE())).HandledTicks == 700, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZe());
		static bool FirstLineAfter(IEnumerable<string> source, DateTime f)
		{
			return source.Any((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGQ(), StringComparison.Ordinal) && Iso(l.Split('|')[0]) > f && !l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAR(), StringComparison.Ordinal));
		}
	}

	private static void T146Ticket()
	{
		string text = FindT146Fixture();
		if (text == null)
		{
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZF(), ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZf());
			return;
		}
		var (list, list2, list3) = ConvertTicketLog(File.ReadAllLines(text));
		if (list.Count > 0 && list[list.Count - 1].Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZG(), StringComparison.Ordinal))
		{
			list.RemoveAt(list.Count - 1);
		}
		GpuLiveJournal.Timeline timeline = GpuLiveJournal.Timeline.Parse(list);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZg();
		bool ok = list2.Count == 22 && list3.Count == 1 && timeline.Boots.Count == 3 && timeline.Runs.Count == 2 && timeline.Games.Count == 6;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 5);
		defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZH());
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZh());
		defaultInterpolatedStringHandler.AppendFormatted(timeline.Boots.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZI());
		defaultInterpolatedStringHandler.AppendFormatted(timeline.Runs.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZi());
		defaultInterpolatedStringHandler.AppendFormatted(timeline.Games.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZJ());
		C(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		TdrWatchService.EvidenceRead r = TdrWatchService.EvidenceRead.Of(list2);
		DateTime nowUtc = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byp());
		DateTime value = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZj());
		GpuTuneService.LoggedJudgement loggedJudgement = GpuTuneService.JudgeLoggedResets(r, list3, timeline, DateTime.MinValue, nowUtc, value);
		DateTime[] second = new DateTime[3]
		{
			Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZK()),
			Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZk()),
			Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZL())
		};
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZl();
		int num;
		GpuTuneService.GpuFailure charge;
		if (loggedJudgement.Charged.Select((GpuTuneService.Incident i) => i.T0).SequenceEqual(second) && loggedJudgement.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Inc.T0 == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAj()) && s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx()))
		{
			charge = loggedJudgement.Charge;
			num = (((object)charge != null && charge.LiveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT() && charge.VramKhz == 646000 && charge.LevelAtFailure == 3 && charge.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZM());
		defaultInterpolatedStringHandler.AppendFormatted(Keys(loggedJudgement.Charged));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZm());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), loggedJudgement.Skipped.Select((GpuTuneService.IncidentSkip s) => s.Inc.T0.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR(), CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + s.Key)));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZN());
		defaultInterpolatedStringHandler.AppendFormatted(loggedJudgement.Charge?.LiveProfile);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn());
		defaultInterpolatedStringHandler.AppendFormatted(loggedJudgement.Charge?.LevelAtFailure);
		C(name2, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		List<TdrWatchService.TdrHit> hits = list2.Where((TdrWatchService.TdrHit h) => h.WhenUtc >= Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAK()) && h.WhenUtc <= Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAk())).ToList();
		DateTime nowUtc2 = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZO());
		GpuTuneService.LoggedJudgement loggedJudgement2 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo()), nowUtc2, null, liveWitness: true);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZP();
		int num2;
		if (loggedJudgement2.Charged.Count == 1)
		{
			GpuTuneService.Incident incident = loggedJudgement2.Charged[0];
			if (incident.Records == 8 && incident.Reset && incident.T0 == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZK()) && incident.T1 == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg()) && incident.TJudge == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZp()))
			{
				charge = loggedJudgement2.Charge;
				num2 = (((object)charge != null && charge.LiveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT() && charge.VramKhz == 646000 && charge.LevelAtFailure == 3 && charge.Where == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO()) ? 1 : 0);
				goto IL_085e;
			}
		}
		num2 = 0;
		goto IL_085e;
		IL_085e:
		C(name3, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZQ() + loggedJudgement2.Charge?.LiveProfile);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZq(), !timeline.LiveBetween(nowUtc2.AddSeconds(-10.0), nowUtc2.AddSeconds(2.0)).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZR());
		List<TdrWatchService.TdrHit> hits2 = list2.Where((TdrWatchService.TdrHit h) => h.WhenUtc >= Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAL()) && h.WhenUtc <= Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAl())).ToList();
		GpuTuneService.LoggedJudgement loggedJudgement3 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits2), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZr()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZS()), null, liveWitness: true);
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZs();
		charge = loggedJudgement3.Charge;
		C(name4, (object)charge != null && charge.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT() && charge.LiveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT() && charge.LevelAtFailure == 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZt() + loggedJudgement3.Charge?.Trigger);
		GpuTuneService.LoggedJudgement loggedJudgement4 = GpuTuneService.JudgeLoggedResets(tl: GpuLiveJournal.Timeline.Parse(list.Select((string l) => (l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAM(), StringComparison.Ordinal) && l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAm(), StringComparison.Ordinal)) ? GpuLiveJournal.FormatLine(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAN()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByZ()) : l).ToList()), r: TdrWatchService.EvidenceRead.Of(hits2), app: list3, watermarkUtc: Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZr()), nowUtc: Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZU()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZu(), (object)loggedJudgement4.Charge == null && loggedJudgement4.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doo()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZV());
		DateTime nowC = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZv());
		GpuTuneService.LoggedJudgement loggedJudgement5 = GpuTuneService.JudgeLoggedResets(tl: GpuLiveJournal.Timeline.Parse(list.Where((string l) => Iso(l.Split('|')[0]) <= nowC)), r: TdrWatchService.EvidenceRead.Of(hits2), app: list3, watermarkUtc: Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZr()), nowUtc: nowC, deadLastSeenUtc: null, liveWitness: true);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZW(), (object)loggedJudgement5.Charge == null && loggedJudgement5.Pending.Count == 1 && loggedJudgement5.Skipped.Count == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZw());
		GpuTuneService.LoggedJudgement loggedJudgement6 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(list2.Where((TdrWatchService.TdrHit h) => h.WhenUtc == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAj())).ToList()), list3, timeline, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByG()));
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZX();
		int num3;
		if ((object)loggedJudgement6.Charge == null && loggedJudgement6.Skipped.Count == 1)
		{
			GpuTuneService.IncidentSkip incidentSkip = loggedJudgement6.Skipped[0];
			num3 = ((incidentSkip.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx() && incidentSkip.Reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZY()) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		C(name5, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZy());
		GpuTuneService.LoggedJudgement loggedJudgement7 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(list2.Where((TdrWatchService.TdrHit h) => h.WhenUtc >= Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAn())).ToList()), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZZ()), nowUtc, value);
		string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZz();
		int num4;
		if (loggedJudgement7.Charged.Count == 1 && loggedJudgement7.Charged[0].T0 == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZL()) && loggedJudgement7.Charged[0].T1 == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzA()))
		{
			charge = loggedJudgement7.Charge;
			if ((object)charge != null && charge.LiveProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT() && charge.LevelAtFailure == 1)
			{
				num4 = (loggedJudgement7.AnyEvidenceWithVramLive ? 1 : 0);
				goto IL_04cd;
			}
		}
		num4 = 0;
		goto IL_04cd;
		IL_04cd:
		C(name6, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bza() + Keys(loggedJudgement7.Charged));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzB(), GpuTuneService.StartupResetTrigger(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), died: true, loggedJudgement7.Charged, value) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb() && GpuTuneService.StartupResetTrigger(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), died: true, loggedJudgement7.Charged, value.AddHours(2.0)) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzC());
		GpuTuneService.LoggedJudgement loggedJudgement8 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZr()), nowUtc2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzc(), (object)loggedJudgement8.Charge == null && loggedJudgement8.DroppedHandled == 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzD());
		GpuTuneService.LoggedJudgement loggedJudgement9 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits, new DateTime[1] { Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzd()) }), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo()), nowUtc2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzE(), (object)loggedJudgement9.Charge == null && loggedJudgement9.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bze());
		GpuTuneService.LoggedJudgement loggedJudgement10 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits, null, null, new DateTime[1] { Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzF()) }), list3, timeline, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo()), nowUtc2);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzf(), (object)loggedJudgement10.Charge == null && loggedJudgement10.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dol()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzG());
		GpuLiveJournal.Timeline tl3 = GpuLiveJournal.Timeline.Parse(list.Concat(new string[4]
		{
			GpuLiveJournal.FormatLine(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()),
			GpuLiveJournal.FormatLine(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzg()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo()),
			GpuLiveJournal.FormatLine(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzH()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()),
			GpuLiveJournal.FormatLine(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzh()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxo())
		}).OrderBy<string, string>((string l) => l, StringComparer.Ordinal));
		GpuTuneService.LoggedJudgement loggedJudgement11 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits), list3, tl3, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZS()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzI(), (object)loggedJudgement11.Charge == null && loggedJudgement11.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doQ()) && loggedJudgement11.SupersededCaps.Count == 1 && loggedJudgement11.SupersededCaps[0].VramKhz == 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzi());
	}

	private static void T146Shapes()
	{
		GpuLiveJournal.Timeline tl = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0, 400000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()));
		GpuTuneService.LoggedJudgement loggedJudgement = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1]
		{
			new TdrWatchService.TdrHit(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzk()), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())
		}), Array.Empty<TdrWatchService.AppReset>(), tl, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzL()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzl(), (object)loggedJudgement.Charge == null && loggedJudgement.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzM());
		GpuLiveJournal.Timeline tl2 = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 0, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm()));
		GpuTuneService.LoggedJudgement loggedJudgement2 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1]
		{
			new TdrWatchService.TdrHit(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzN()), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())
		}), Array.Empty<TdrWatchService.AppReset>(), tl2, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzL()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzn(), (object)loggedJudgement2.Charge == null && loggedJudgement2.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZx() && s.Reason.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzO());
		GpuLiveJournal.Timeline tl3 = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		GpuTuneService.LoggedJudgement loggedJudgement3 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1] { NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()) }), Array.Empty<TdrWatchService.AppReset>(), tl3, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzP()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzp(), (object)loggedJudgement3.Charge == null && loggedJudgement3.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.don()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzQ());
		GpuTuneService.LoggedJudgement loggedJudgement4 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1] { NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()) }), Array.Empty<TdrWatchService.AppReset>(), tl3, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzP()));
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzq();
		GpuTuneService.GpuFailure charge = loggedJudgement4.Charge;
		C(name, (object)charge != null && charge.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK() && charge.Where == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzr());
		GpuLiveJournal.Timeline tl4 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		DateTime watermarkUtc = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZa());
		GpuTuneService.LoggedJudgement loggedJudgement5 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1] { NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()) }), Array.Empty<TdrWatchService.AppReset>(), tl4, watermarkUtc, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzt()), null, liveWitness: true);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzU();
		int num;
		if (DriverResetWitness.ShouldRead(tl4, watermarkUtc.AddMinutes(-2.0), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzt()), tuneRunning: false))
		{
			charge = loggedJudgement5.Charge;
			num = (((object)charge != null && charge.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		C(name2, (byte)num != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzu());
		GpuLiveJournal.Timeline timeline = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		GpuTuneService.StrikeVerdict strikeVerdict = GpuTuneService.JudgeCrashStrike(GpuTuneService.ProfileFromHalves(timeline.LastStateOfDeadProcess.Value.Tune, timeline.LastStateOfDeadProcess.Value.VramKhz), new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), (object)loggedJudgement5.Charge != null);
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzV();
		bool ok = strikeVerdict == GpuTuneService.StrikeVerdict.DriverReset;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzv());
		defaultInterpolatedStringHandler.AppendFormatted(strikeVerdict);
		C(name3, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		GpuTuneService.LoggedJudgement loggedJudgement6 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1]
		{
			new TdrWatchService.TdrHit(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZa()), TdrWatchService.TdrKind.Reset, 4101, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())
		}, new DateTime[1] { Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzW()) }), Array.Empty<TdrWatchService.AppReset>(), TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL())), DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzw()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzX(), (object)loggedJudgement6.Charge == null && loggedJudgement6.Skipped.Any((GpuTuneService.IncidentSkip s) => s.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dom()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzx());
		List<TdrWatchService.TdrHit> hits = (from h in (from i in Enumerable.Range(0, 105)
				select NvHit(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAO()).AddSeconds(20 * i).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNy(), CultureInfo.InvariantCulture), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK())).Append(NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()))
			orderby h.WhenUtc
			select h).ToList();
		GpuLiveJournal.Timeline tl5 = TL(Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
		GpuTuneService.LoggedJudgement loggedJudgement7 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(hits), Array.Empty<TdrWatchService.AppReset>(), tl5, DateTime.MinValue, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzy()));
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzZ();
		charge = loggedJudgement7.Charge;
		C(name4, (object)charge != null && charge.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK() && loggedJudgement7.Charged.Count == 1 && loggedJudgement7.Charged[0].TJudge == Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzY()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzz() + Keys(loggedJudgement7.Charged));
		GpuTuneService.LoggedJudgement loggedJudgement8 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1] { NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()) }), Array.Empty<TdrWatchService.AppReset>(), tl5, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAa()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAB()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAb()));
		GpuTuneService.LoggedJudgement loggedJudgement9 = GpuTuneService.JudgeLoggedResets(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[1] { NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()) }), Array.Empty<TdrWatchService.AppReset>(), tl5, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAa()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAB()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAb()));
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAc(), !loggedJudgement8.AnyEvidenceWithVramLive && loggedJudgement9.AnyEvidenceWithVramLive, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAD());
	}

	private static AgentSettingsService Seed(string dir, string json)
	{
		Directory.CreateDirectory(dir);
		File.WriteAllText(Path.Combine(dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ()), json);
		return Open(dir);
	}

	private static void T146Disk()
	{
		T146Shapes();
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAd() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		GpuTuneService.CardKeyOverride = Owner5070Ti;
		try
		{
			GpuLiveJournal.Timeline tl = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxl()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByO()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
			DateTime value = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo());
			DateTime value2 = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYz());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJv()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
			GpuTuneService.MarkProfileLive(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAG());
			GpuTuneService.StrikeVerdict num = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService, new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, null, tl, value, value2);
			AgentSettings settings = agentSettingsService.Settings;
			GpuTuneService.CrashNotice crashNotice = GpuTuneService.ParseNotice(settings.GpuTuneCrashNotice);
			string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAg();
			bool ok = num == GpuTuneService.StrikeVerdict.Strike && settings.GpuTuneLevel == 2 && settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && settings.GpuTuneMemOffsetKhz == 0 && settings.GpuTuneMemLastCleanKhz == 760000 && settings.GpuTuneMemCrashKhz == 646000 && GpuTuneService.MemCrashCapNow(settings).GetValueOrDefault() == 521000 && settings.GpuTuneCrashMemFloor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && settings.GpuTuneFailHandledTicks >= value.Ticks && settings.GpuTuneLiveProfile.Length == 0 && (object)crashNotice != null && crashNotice.FromLevel == 3 && crashNotice.ToLevel == 2 && crashNotice.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && crashNotice.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH() && crashNotice.CapMhz == 261 && crashNotice.FailMhz == 323;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 12);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwS());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwV());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemProfile);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwv());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAh());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
			defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemCrashCapNow(settings));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneCrashMemFloor);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAJ());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.ToLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.VramTo);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.Trigger);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAj());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.CapMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAK());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.FailMhz);
			C(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			var (text2, text3) = GpuTuneService.GameCrashNoticeText(crashNotice);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAk(), text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAL(), StringComparison.Ordinal) && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAl(), StringComparison.Ordinal) && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXo(), StringComparison.Ordinal) && (text2 + text3).IndexOfAny(new char[4] { '—', '–', '\u0654', '\u064b' }) < 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAM());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService2 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aJw()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
			GpuTuneService.MarkProfileLive(agentSettingsService2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAG());
			GpuTuneService.StrikeVerdict strikeVerdict = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService2, new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, null, tl, value, value2);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAm(), strikeVerdict == GpuTuneService.StrikeVerdict.Strike && agentSettingsService2.Settings.GpuTuneLevel == 2 && agentSettingsService2.Settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && agentSettingsService2.Settings.GpuTuneMemCrashKhz == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAN());
			int num2 = GpuTuneService.ApplyMemProfileTo(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
			int num3 = GpuTuneService.ApplyMemProfileTo(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp());
			int num4 = GpuTuneService.ApplyMemProfileTo(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ());
			GpuTuneService.CardKeyOverride = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			int? value3 = GpuTuneService.MemCrashCapNow(settings);
			GpuTuneService.CardKeyOverride = OtherNv;
			int? num5 = GpuTuneService.MemCrashCapNow(settings);
			GpuTuneService.CardKeyOverride = Owner5070Ti;
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAn();
			bool ok2 = num2 == 521000 && num3 == 521000 && num4 == 0 && value3.GetValueOrDefault() == 521000 && !num5.HasValue;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAO());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAo());
			defaultInterpolatedStringHandler.AppendFormatted(num3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAP());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAp());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAQ());
			defaultInterpolatedStringHandler.AppendFormatted((!num5.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : num5.ToString());
			C(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
			AgentSettings agentSettings = new AgentSettings();
			AgentSettingsProjection.RestoreSnapshotJson(agentSettings, JsonSerializer.Serialize(new Dictionary<string, object>
			{
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq()] = 646000,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAR()] = Owner5070Ti,
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAr()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(),
				[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAS()] = 760000
			}));
			AgentSettingsProjection.ClearTuneResults(agentSettings);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAs(), agentSettings.GpuTuneMemCrashKhz == 646000 && agentSettings.GpuTuneCrashMemFloor == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && agentSettings.GpuTuneMemLastCleanKhz == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAT());
			GpuTuneService.ApplyMemProfileTo(agentSettingsService, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ());
			GpuTuneService.ForgetMemCrash(agentSettingsService);
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAt();
			bool ok3 = settings.GpuTuneMemCrashKhz == 0 && settings.GpuTuneMemOffsetKhz == 646000 && !GpuTuneService.MemCrashCapNow(settings).HasValue;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAU());
			defaultInterpolatedStringHandler.AppendFormatted(settings.GpuTuneMemOffsetKhz / 1000);
			C(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService3 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAu().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAv()).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAX() + Owner5070Ti + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAx() + Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZZ()).Ticks.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAY());
			GpuLiveJournal.Timeline tl2 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxl()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByO()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byn(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 1, 521000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
			GpuTuneService.StartupEvidence ev = new GpuTuneService.StartupEvidence(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[7]
			{
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYh()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYi())
			}), Array.Empty<TdrWatchService.AppReset>(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baA()), null);
			GpuTuneService.PreviousDeath death = new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			DateTime value4 = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Byp());
			DateTime value5 = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZj());
			GpuTuneService.StrikeVerdict strikeVerdict2 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService3, death, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, ev, tl2, value4, value5);
			AgentSettings settings2 = agentSettingsService3.Settings;
			GpuTuneService.CrashNotice crashNotice2 = GpuTuneService.ParseNotice(settings2.GpuTuneCrashNotice);
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baa();
			bool ok4 = strikeVerdict2 == GpuTuneService.StrikeVerdict.DriverReset && settings2.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && settings2.GpuTuneCrashOffMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && settings2.GpuTuneMemCrashKhz == 521000 && GpuTuneService.MemCrashCapNow(settings2).GetValueOrDefault() == 396000 && settings2.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && (object)crashNotice2 != null && crashNotice2.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb() && crashNotice2.FromLevel == 1 && crashNotice2.ToLevel == 0 && !GpuTuneService.CrashNoticeOffersRescan(crashNotice2, Owner5070Ti, identityKnown: true);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baB());
			defaultInterpolatedStringHandler.AppendFormatted(strikeVerdict2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bab());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAi());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneCrashOffMode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAh());
			defaultInterpolatedStringHandler.AppendFormatted(settings2.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAI());
			defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.MemCrashCapNow(settings2));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwR());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice2?.Trigger);
			C(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
			string text4 = File.ReadAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ()));
			GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService3, death, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, ev, tl2, value4, value5);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baC(), File.ReadAllText(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ())) == text4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bac());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService4 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baD()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bad());
			GpuTuneService.MarkProfileLive(agentSettingsService4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAG());
			GpuTuneService.StrikeVerdict strikeVerdict3 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService4, new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, null, null, value, value2);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baE(), strikeVerdict3 == GpuTuneService.StrikeVerdict.OwnRun && agentSettingsService4.Settings.GpuTuneLevel == 3 && agentSettingsService4.Settings.GpuTuneMemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && agentSettingsService4.Settings.GpuTuneMemCrashKhz == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bae());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService5 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lQ()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
			GpuLiveJournal.Timeline tl3 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW()));
			GpuTuneService.StrikeVerdict num6 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService5, new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, null, tl3, value, value2);
			string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baf();
			bool ok5 = num6 == GpuTuneService.StrikeVerdict.OwnRun && agentSettingsService5.Settings.GpuTuneMemCrashKhz == 646000 && agentSettingsService5.Settings.GpuTuneMemOffsetKhz == 521000 && agentSettingsService5.Settings.GpuTuneLevel == 3;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baG());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService5.Settings.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bag());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService5.Settings.GpuTuneMemCrashKhz);
			C(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService6 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baH()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bah());
			TdrWatchService.TdrHit[] hits = new TdrWatchService.TdrHit[3]
			{
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYK()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYh()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI())
			};
			GpuLiveJournal.Timeline tl4 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxl()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByO()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bai(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()));
			GpuTuneService.StartupEvidence ev2 = new GpuTuneService.StartupEvidence(TdrWatchService.EvidenceRead.Of(hits), Array.Empty<TdrWatchService.AppReset>(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baJ()), null);
			GpuTuneService.PreviousDeath death2 = new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService6, death2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, ev2, tl4, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzg()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYT()), GpuTuneService.SettingsRead.Defaults);
			AgentSettings settings3 = agentSettingsService6.Settings;
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService7 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baj()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bah());
			GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService7, death2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, ev2, tl4, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzg()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYT()));
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baK();
			bool ok6 = settings3.GpuTuneCrashNotice.Length == 0 && settings3.GpuTuneCrashMemFloor.Length == 0 && settings3.GpuTuneCrashOffMode.Length == 0 && settings3.GpuTuneMode == new AgentSettings().GpuTuneMode && settings3.GpuTuneMemCrashKhz == 646000 && agentSettingsService7.Settings.GpuTuneCrashNotice.Length > 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bak());
			defaultInterpolatedStringHandler.AppendFormatted(settings3.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baL());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService7.Settings.GpuTuneCrashNotice.Length > 0);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService8 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAu().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bal()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAY());
			GpuTuneService.GpuFailure f = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZp()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baM()), 646000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bam(), SkipHandledCheck: false, 3);
			GpuTuneService.ChargeGpuFailure(agentSettingsService8, f, false, false, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZO()));
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baN();
			bool ok7 = agentSettingsService8.Settings.GpuTuneLevel == 2 && agentSettingsService8.Settings.GpuTuneMemCrashKhz == 646000 && agentSettingsService8.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwS());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService8.Settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAh());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService8.Settings.GpuTuneMemCrashKhz);
			C(name7, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			DateTime dateTime = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ban());
			AgentSettingsService agentSettingsService9 = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baO()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bao() + dateTime.AddHours(2.0).Ticks.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAY());
			GpuTuneService.GpuFailure f2 = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), dateTime, dateTime.AddSeconds(60.0), 0, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baP(), SkipHandledCheck: false, 3);
			GpuTuneService.StepDown? stepDown = GpuTuneService.ChargeGpuFailure(agentSettingsService9, f2, false, false, dateTime);
			GpuTuneService.StepDown? stepDown2 = GpuTuneService.ChargeGpuFailure(agentSettingsService9, f2, false, false, dateTime);
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bap();
			bool ok8 = stepDown.HasValue && !stepDown2.HasValue && agentSettingsService9.Settings.GpuTuneLevel == 2 && agentSettingsService9.Settings.GpuTuneFailHandledTicks == dateTime.AddSeconds(60.0).Ticks;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baQ());
			defaultInterpolatedStringHandler.AppendFormatted((!stepDown.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baR());
			defaultInterpolatedStringHandler.AppendFormatted((!stepDown2.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ke() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baq());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXA());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService9.Settings.GpuTuneLevel);
			C(name8, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService cc = Seed(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bar()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
			GpuTuneService.GpuFailure fCan = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ban()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZr()), 646000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baS(), SkipHandledCheck: false, 3);
			GpuTuneService.GpuFailure fWit = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZK()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baM()), 646000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bas(), SkipHandledCheck: false, 3);
			GpuTuneService.StepDown? r1 = null;
			GpuTuneService.StepDown? r2 = null;
			ManualResetEventSlim go = new ManualResetEventSlim(initialState: false);
			try
			{
				Thread thread = new Thread((ThreadStart)delegate
				{
					go.Wait();
					r1 = GpuTuneService.ChargeGpuFailure(cc, fCan, false, false, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAr()));
				});
				Thread thread2 = new Thread((ThreadStart)delegate
				{
					go.Wait();
					r2 = GpuTuneService.ChargeGpuFailure(cc, fWit, false, false, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAr()));
				});
				thread.Start();
				thread2.Start();
				go.Set();
				thread.Join();
				thread2.Join();
			}
			finally
			{
				if (go != null)
				{
					((IDisposable)go).Dispose();
				}
			}
			string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baT();
			bool ok9 = !r1.HasValue != !r2.HasValue && cc.Settings.GpuTuneLevel == 2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bat());
			defaultInterpolatedStringHandler.AppendFormatted((r1.HasValue ? 1 : 0) + (r2.HasValue ? 1 : 0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXA());
			defaultInterpolatedStringHandler.AppendFormatted(cc.Settings.GpuTuneLevel);
			C(name9, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		finally
		{
			GpuTuneService.CardKeyOverride = null;
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
	}

	private static void T146Pure()
	{
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baU(), GpuTuneService.MemCrashCapKhz(646000, Owner5070Ti, Owner5070Ti, isAmd: false).GetValueOrDefault() == 521000 && GpuTuneService.MemCrashCapKhz(646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Owner5070Ti, isAmd: false).GetValueOrDefault() == 521000 && GpuTuneService.MemCrashCapKhz(646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isAmd: false).GetValueOrDefault() == 521000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bau());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baV(), !GpuTuneService.MemCrashCapKhz(646000, Owner5070Ti, OtherNv, isAmd: false).HasValue && !GpuTuneService.MemCrashCapKhz(0, Owner5070Ti, Owner5070Ti, isAmd: false).HasValue, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bav());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baW(), GpuTuneService.MemCrashCapKhz(136000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isAmd: true).GetValueOrDefault() == 73000 && GpuTuneService.MemCrashCapKhz(60000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), isAmd: true) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baX(), GpuTuneService.MemFinalOffsetKhz(760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null) == 646000 && GpuTuneService.MemFinalOffsetKhz(760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), 521000) == 521000 && GpuTuneService.MemFinalOffsetKhz(760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp(), 521000) == 521000 && GpuTuneService.MemFinalOffsetKhz(760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), 521000) == 0 && GpuTuneService.MemFinalOffsetKhz(760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), 0) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bax());
		VramPhase.Outcome o = new VramPhase.Outcome(760000, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baY(), 712.0, 729.0, 729.0, 760000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 8);
		VramResultAssembler.Assembled assembled = VramResultAssembler.Assemble(o, new VramGainPhase.Outcome(3.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), 521000, 760000, 95000, TuneEngine.Mutation.None);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baZ();
		int num;
		if (assembled.FinalOffKhz == 521000 && assembled.LastCleanKhz == 760000 && assembled.CapBound)
		{
			TuneResult result = assembled.Result;
			if ((object)result != null)
			{
				int? memOffsetKhz = result.MemOffsetKhz;
				if (memOffsetKhz.HasValue && memOffsetKhz.GetValueOrDefault() == 521000)
				{
					int? memLastCleanKhz = result.MemLastCleanKhz;
					if (memLastCleanKhz.HasValue)
					{
						num = ((memLastCleanKhz.GetValueOrDefault() == 760000) ? 1 : 0);
						goto IL_02da;
					}
				}
			}
			num = 0;
		}
		else
		{
			num = 0;
		}
		goto IL_02da;
		IL_02da:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baz());
		defaultInterpolatedStringHandler.AppendFormatted(assembled.FinalOffKhz);
		C(name, (byte)num != 0, defaultInterpolatedStringHandler.ToStringAndClear());
		VramResultAssembler.Assembled assembled2 = VramResultAssembler.Assemble(o, new VramGainPhase.Outcome(3.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), null, 760000, 95000, TuneEngine.Mutation.None);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBA(), assembled2.FinalOffKhz == 646000 && !assembled2.CapBound, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBa());
		string text = GpuTuneService.RunMemProfileFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ());
		VramResultAssembler.Assembled assembled3 = VramResultAssembler.Assemble(new VramPhase.Outcome(0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBB(), 0.0, 0.0, 0.0, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), null, text, null, 760000, 95000, TuneEngine.Mutation.None);
		VramResultAssembler.Assembled assembled4 = VramResultAssembler.Assemble(o, new VramGainPhase.Outcome(3.0, 4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bay()), text, null, 760000, 95000, TuneEngine.Mutation.None);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBb();
		int num2;
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && (object)assembled3.Result == null)
		{
			TuneResult result2 = assembled4.Result;
			if ((object)result2 != null && result2.MemProfile == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && GpuTuneService.RunMemProfileFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ())
			{
				num2 = ((GpuTuneService.RunMemProfileFor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU()) ? 1 : 0);
				goto IL_0b51;
			}
		}
		num2 = 0;
		goto IL_0b51;
		IL_09c2:
		object name3;
		int num3;
		C((string)name3, (byte)num3 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBr());
		HashSet<string> runProps = (from pp in AgentSettingsProjection.RunResultProps(mem: false).Concat(AgentSettingsProjection.RunResultProps(mem: true))
			select pp.Name).ToHashSet();
		string[] source = new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBs(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAr()
		};
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBt(), source.All((string n) => !runProps.Contains(n)) && AgentSettingsProjection.BoundaryFieldsMissingFromCarryMap().Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBu(), AgentSettingsProjection.CarryBoundary(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq(), 646000, Owner5070Ti, 521000, Owner5070Ti) == 521000 && AgentSettingsProjection.CarryBoundary(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq(), 646000, Owner5070Ti, 521000, OtherNv) == 521000 && AgentSettingsProjection.CarryBoundary(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAq(), 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 700000, Owner5070Ti) == 646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBV());
		AgentSettings agentSettings = new AgentSettings();
		AgentSettings agentSettings2 = new AgentSettings();
		Dictionary<string, object> baseline = AgentSettingsProjection.CaptureTuneState(agentSettings);
		AgentSettingsProjection.RestoreSnapshotJson(agentSettings, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBv());
		AgentSettingsProjection.RestoreSnapshotJson(agentSettings2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBW());
		AgentSettingsProjection.CarryChangedTuneState(agentSettings, agentSettings2, baseline);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBw(), agentSettings2.GpuTuneFailHandledTicks == 900, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBX());
		return;
		IL_04b7:
		string name4;
		int num4;
		C(name4, (byte)num4 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBF());
		List<(string, (string, string), (string, string))> source2 = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBf(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZT()
		}.Select((string tr) => (tr: tr, GpuTuneService.GameCrashNoticeText(N(tr, 1, 0, 261, 323)), MainWindow.CrashNoticeTextEn(N(tr, 1, 0, 261, 323)))).ToList();
		int num5 = source2.Select<(string, (string, string), (string, string)), string>(((string tr, (string Title, string Message), (string Title, string Message)) x) => x.Item2.Message.Split('\n')[0]).Distinct().Count();
		string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBG();
		bool ok = num5 == 5 && source2.All<(string, (string, string), (string, string))>(((string tr, (string Title, string Message), (string Title, string Message)) x) => (x.Item2.Title + x.Item2.Message).IndexOfAny(new char[4] { '—', '–', '\u0654', '\u064b' }) < 0) && source2.All<(string, (string, string), (string, string))>(((string tr, (string Title, string Message), (string Title, string Message)) x) => x.Item2.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAl(), StringComparison.Ordinal) && x.Item3.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAo(), StringComparison.Ordinal)) && source2.Single<(string, (string, string), (string, string))>(((string tr, (string Title, string Message), (string Title, string Message)) x) => x.tr == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb()).Item2.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBg(), StringComparison.Ordinal) && !source2.Single<(string, (string, string), (string, string))>(((string tr, (string Title, string Message), (string Title, string Message)) x) => x.tr == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK()).Item2.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBH(), StringComparison.Ordinal);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBh());
		defaultInterpolatedStringHandler.AppendFormatted(num5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBI());
		C(name5, ok, defaultInterpolatedStringHandler.ToStringAndClear());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBi(), !GpuTuneService.GameCrashNoticeText(N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), 3, 2)).Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBJ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBj(), source2.All<(string, (string, string), (string, string))>(((string tr, (string Title, string Message), (string Title, string Message)) x) => x.Item2.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBL(), StringComparison.Ordinal) && x.Item2.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAP(), StringComparison.Ordinal) && !x.Item2.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAp(), StringComparison.Ordinal) && x.Item3.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAQ(), StringComparison.Ordinal) && !x.Item3.Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAq(), StringComparison.Ordinal)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBK());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBk(), GpuTuneService.MemCrashCapZeroUserLine.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBL(), StringComparison.Ordinal) && GpuTuneService.MemCrashCapUserLine(107, 170).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBl(), StringComparison.Ordinal) && GpuTuneService.MemCrashCapUserLine(107, 170).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBM(), StringComparison.Ordinal) && !GpuTuneService.MemCrashCapUserLine(107, 170).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBm(), StringComparison.Ordinal), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBN());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBn(), !GpuTuneService.CrashNoticeOffersRescan(N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzb(), 1, 0), Owner5070Ti, identityKnown: true) && !GpuTuneService.CrashNoticeOffersRescan(N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), 1, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), identityKnown: false) && GpuTuneService.CrashNoticeOffersRescan(N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), 1, 0), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), identityKnown: true) && GpuTuneService.CrashNoticeOffersRescan(N(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), 1, 0), Owner5070Ti, identityKnown: true), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBO());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBo(), GpuTuneService.CardKeyOf(Owner5070Ti, GpuVendor.Nvidia) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx() && GpuTuneService.CardKeyOf(OwnerIgpu, GpuVendor.Intel) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && GpuTuneService.CardKeyOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), GpuVendor.Nvidia) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && GpuTuneService.CardKeyOf(Owner5070Ti, GpuVendor.Amd) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && GpuTuneService.VendorOfKey(Owner5070Ti) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBP() + Owner5070Ti + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBp());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBQ(), BoundaryMemory.RememberedByCard(646000, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == 646000 && BoundaryMemory.RememberedByCard(646000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), OtherNv) == 646000 && BoundaryMemory.RememberedByCard(646000, Owner5070Ti, OtherNv) == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBq());
		DateTime nowUtc = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ban());
		name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBR();
		(DateTime, bool) tuple = GpuTuneService.HandledClamp(nowUtc.AddHours(2.0).Ticks, 0L, nowUtc);
		DateTime dateTime = nowUtc.AddMinutes(-1.0);
		if (tuple.Item1 == dateTime && tuple.Item2)
		{
			tuple = GpuTuneService.HandledClamp(nowUtc.AddMinutes(-3.0).Ticks, 0L, nowUtc);
			dateTime = nowUtc.AddMinutes(-3.0);
			if (tuple.Item1 == dateTime && !tuple.Item2)
			{
				tuple = GpuTuneService.HandledClamp(0L, nowUtc.AddMinutes(-2.0).Ticks, nowUtc);
				dateTime = nowUtc.AddMinutes(-2.0);
				num3 = ((tuple.Item1 == dateTime && !tuple.Item2) ? 1 : 0);
				goto IL_09c2;
			}
		}
		num3 = 0;
		goto IL_09c2;
		IL_0b51:
		C(name2, (byte)num2 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBC());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBc(), GpuTuneService.ProfileUnderCrashFloor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && GpuTuneService.ProfileUnderCrashFloor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && GpuTuneService.ProfileUnderCrashFloor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() && GpuTuneService.ProfileUnderCrashFloor(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBD());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBd(), GpuTuneService.ModeBlockedByCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()) && !GpuTuneService.ModeBlockedByCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()) && !GpuTuneService.ModeBlockedByCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ir(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()) && !GpuTuneService.ModeBlockedByCrash(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBE());
		name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBe();
		(bool, long) tuple2 = MainWindow.ProfileReconcile(-1L, null);
		if (!tuple2.Item1 && tuple2.Item2 == -1)
		{
			tuple2 = MainWindow.ProfileReconcile(-1L, 5L);
			if (!tuple2.Item1 && tuple2.Item2 == 5)
			{
				tuple2 = MainWindow.ProfileReconcile(0L, 5L);
				if (tuple2.Item1 && tuple2.Item2 == 5)
				{
					tuple2 = MainWindow.ProfileReconcile(5L, 7L);
					if (tuple2.Item1 && tuple2.Item2 == 7)
					{
						tuple2 = MainWindow.ProfileReconcile(5L, null);
						num4 = ((!tuple2.Item1 && tuple2.Item2 == 5) ? 1 : 0);
						goto IL_04b7;
					}
				}
			}
		}
		num4 = 0;
		goto IL_04b7;
		static GpuTuneService.CrashNotice N(string trig, int from, int to, int cap = 0, int fail = 0)
		{
			return new GpuTuneService.CrashNotice(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), trig == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), 1, Remembered: true, Finished: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), to == 0, from, to, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ(), trig, cap, fail, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
	}

	private static void T146Round3()
	{
		string root = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBx() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()));
		GpuTuneService.CardKeyOverride = Owner5070Ti;
		GpuTuneService.IdentityHeldOverride = false;
		try
		{
			DateTime bootNow = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZo());
			DateTime lastSeen = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYz());
			string[] array = new string[2]
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBY()
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			foreach (string text in array)
			{
				AgentSettings reference3;
				GpuTuneService.CrashNotice reference4;
				GpuTuneService.StrikeVerdict strikeVerdict = RunDeath(text, out reference3, out reference4);
				string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBy() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBZ();
				bool ok = strikeVerdict == GpuTuneService.StrikeVerdict.Strike && reference3.GpuTuneLevel == 2 && (object)reference4 != null && reference4.FromLevel == 3 && reference4.ToLevel == 2 && reference4.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(112, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBz());
				defaultInterpolatedStringHandler.AppendFormatted(strikeVerdict);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbA());
				defaultInterpolatedStringHandler.AppendFormatted(reference3.GpuTuneLevel);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bba());
				defaultInterpolatedStringHandler.AppendFormatted(reference4?.FromLevel);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
				defaultInterpolatedStringHandler.AppendFormatted(reference4?.ToLevel);
				C(name, ok, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			AgentSettings reference5;
			GpuTuneService.CrashNotice reference6;
			GpuTuneService.StrikeVerdict strikeVerdict2 = RunDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt(), out reference5, out reference6);
			string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbB();
			bool ok2 = strikeVerdict2 == GpuTuneService.StrikeVerdict.OwnRun && reference5.GpuTuneLevel == 3 && (object)reference6 == null;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbb());
			defaultInterpolatedStringHandler.AppendFormatted(strikeVerdict2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbA());
			defaultInterpolatedStringHandler.AppendFormatted(reference5.GpuTuneLevel);
			C(name2, ok2, defaultInterpolatedStringHandler.ToStringAndClear());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbC(), GpuTuneService.OwnRunOwnsDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kt()) && GpuTuneService.OwnRunOwnsDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKa()) && GpuTuneService.OwnRunOwnsDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW()) && !GpuTuneService.OwnRunOwnsDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bzm()) && !GpuTuneService.OwnRunOwnsDeath(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bBY()) && !GpuTuneService.OwnRunOwnsDeath(null), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbc());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbD(), GpuTuneService.JudgeSoakChunk(ok: false, -1L, cancelled: true, driverResetInChunk: false) == GpuTuneService.SoakChunkAct.NotDone, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbd());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbE(), GpuTuneService.JudgeSoakChunk(ok: true, 4L, cancelled: false, driverResetInChunk: false) == GpuTuneService.SoakChunkAct.StepCap && GpuTuneService.JudgeSoakChunk(ok: true, 4L, cancelled: true, driverResetInChunk: false) == GpuTuneService.SoakChunkAct.StepCap, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbe());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbF(), GpuTuneService.JudgeSoakChunk(ok: false, -1L, cancelled: false, driverResetInChunk: true) == GpuTuneService.SoakChunkAct.StepCap, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbf());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbG(), GpuTuneService.JudgeSoakChunk(ok: false, -1L, cancelled: false, driverResetInChunk: false) == GpuTuneService.SoakChunkAct.Step && GpuTuneService.JudgeSoakChunk(ok: true, 0L, cancelled: false, driverResetInChunk: false) == GpuTuneService.SoakChunkAct.Clean, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbg());
			AgentSettings reference7;
			GpuTuneService.StrikeVerdict num = Soak(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbH(), new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), null, out reference7);
			string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbh();
			bool ok3 = num == GpuTuneService.StrikeVerdict.OwnRun && reference7.GpuTuneMemCrashKhz == 0 && reference7.GpuTuneMemOffsetKhz == 646000 && reference7.GpuTuneMemValidatedMin == 20;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(106, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbI());
			defaultInterpolatedStringHandler.AppendFormatted(reference7.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bag());
			defaultInterpolatedStringHandler.AppendFormatted(reference7.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name3, ok3, defaultInterpolatedStringHandler.ToStringAndClear());
			AgentSettings reference8;
			GpuTuneService.StrikeVerdict num2 = Soak(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbi(), new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.Ambiguous, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), null, out reference8);
			string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbJ();
			bool ok4 = num2 == GpuTuneService.StrikeVerdict.OwnRun && reference8.GpuTuneMemCrashKhz == 0 && reference8.GpuTuneMemOffsetKhz == 521000 && reference8.GpuTuneMemValidatedMin == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbj());
			defaultInterpolatedStringHandler.AppendFormatted(reference8.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bag());
			defaultInterpolatedStringHandler.AppendFormatted(reference8.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name4, ok4, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.StartupEvidence ev3 = new GpuTuneService.StartupEvidence(TdrWatchService.EvidenceRead.Of(new TdrWatchService.TdrHit[2]
			{
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYh()),
				NvHit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYI())
			}), Array.Empty<TdrWatchService.AppReset>(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbL()), null);
			AgentSettings reference9;
			GpuTuneService.StrikeVerdict num3 = Soak(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbl(), new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.None, 0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), ev3, out reference9);
			string name5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbM();
			bool ok5 = num3 == GpuTuneService.StrikeVerdict.OwnRun && reference9.GpuTuneMemCrashKhz == 646000 && reference9.GpuTuneMemOffsetKhz == 521000;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbm());
			defaultInterpolatedStringHandler.AppendFormatted(reference9.GpuTuneMemCrashKhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbN());
			defaultInterpolatedStringHandler.AppendFormatted(reference9.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name5, ok5, defaultInterpolatedStringHandler.ToStringAndClear());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbn(), GpuTuneService.SoakDeathFor(RunMarkerService.MachineDeath.None, gpuSpecific: false) == GpuTuneService.SoakDeathAct.Nothing && GpuTuneService.SoakDeathFor(RunMarkerService.MachineDeath.Ambiguous, gpuSpecific: false) == GpuTuneService.SoakDeathAct.Step && GpuTuneService.SoakDeathFor(RunMarkerService.MachineDeath.BlueScreen, gpuSpecific: true) == GpuTuneService.SoakDeathAct.Cap && GpuTuneService.SoakDeathFor(RunMarkerService.MachineDeath.None, gpuSpecific: true) == GpuTuneService.SoakDeathAct.Cap, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbO());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbo(), !GpuTuneService.GpuBugcheck(278L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) && !GpuTuneService.GpuBugcheck(281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) && GpuTuneService.GpuBugcheck(278L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) && GpuTuneService.GpuBugcheck(278L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()) && GpuTuneService.GpuBugcheck(278L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) && GpuTuneService.GpuBugcheck(126L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYR()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbq());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbR()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbr() + Owner5070Ti + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbS());
			GpuTuneService.ChargeGpuFailure(agentSettingsService, new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbs()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbT()), 0, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bam(), SkipHandledCheck: false, 3), false, false, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbt()));
			GpuTuneService.CrashNotice crashNotice = GpuTuneService.ParseNotice(agentSettingsService.Settings.GpuTuneCrashNotice);
			string name6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbU();
			bool ok6 = (object)crashNotice != null && crashNotice.FromLevel == 3 && crashNotice.ToLevel == 2 && crashNotice.CapMhz == 0 && crashNotice.FailMhz == 0 && !GpuTuneService.GameCrashNoticeText(crashNotice).Message.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb(), StringComparison.Ordinal);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbu());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.CapMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbV());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice?.FailMhz);
			C(name6, ok6, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService2 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbv()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAu().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbW()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAY());
			GpuTuneService.ChargeGpuFailure(agentSettingsService2, new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbs()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbT()), 100000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bam(), SkipHandledCheck: false, 3), false, false, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbt()));
			GpuTuneService.CrashNotice crashNotice2 = GpuTuneService.ParseNotice(agentSettingsService2.Settings.GpuTuneCrashNotice);
			string text2 = (((object)crashNotice2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : GpuTuneService.GameCrashNoticeText(crashNotice2).Message);
			string text3 = (((object)crashNotice2 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : MainWindow.CrashNoticeTextEn(crashNotice2).Message);
			string name7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbw();
			bool ok7 = (object)crashNotice2 != null && crashNotice2.CapMhz == 0 && crashNotice2.FailMhz == 50 && crashNotice2.VramTo == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQ() && GpuTuneService.MemCrashCapNow(agentSettingsService2.Settings) == 0 && text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbX(), StringComparison.Ordinal) && !text2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbx(), StringComparison.Ordinal) && text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbY(), StringComparison.Ordinal) && !text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bby(), StringComparison.Ordinal);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbZ());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice2?.CapMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAK());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice2?.FailMhz);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice2?.VramTo);
			C(name7, ok7, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService3 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bpg()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbz());
			GpuTuneService.GpuFailure f = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwx(), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbs()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbT()), 646000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BzR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bam());
			GpuTuneService.RecordSupersededCap(agentSettingsService3, f);
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService4 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCA()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbz());
			GpuTuneService.CardKeyOverride = OtherNv;
			GpuTuneService.RecordSupersededCap(agentSettingsService4, f);
			GpuTuneService.CardKeyOverride = Owner5070Ti;
			string name8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCa();
			bool ok8 = agentSettingsService3.Settings.GpuTuneMemCrashKhz == 646000 && agentSettingsService3.Settings.GpuTuneMemOffsetKhz == 521000 && agentSettingsService3.Settings.GpuTuneMemValidatedMin == 0 && agentSettingsService4.Settings.GpuTuneMemOffsetKhz == 646000 && agentSettingsService4.Settings.GpuTuneMemValidatedMin == 40;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(128, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCB());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService3.Settings.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCb());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService4.Settings.GpuTuneMemOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name8, ok8, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.Incident incident = new GpuTuneService.Incident(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZK()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZp()), Reset: true, 8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCC());
			GpuTuneService.Incident incident2 = new GpuTuneService.Incident(Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCc()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCD()), Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCc()), Reset: true, 2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCC());
			GpuTuneService.LoggedJudgement jA = GpuTuneService.LoggedJudgement.Nothing with
			{
				Charge = new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BXK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwT(), incident.TJudge, incident.T1.AddSeconds(30.0), 646000, Owner5070Ti, GpuSpecific: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bam(), SkipHandledCheck: false, 3),
				Charged = new GpuTuneService.Incident[1] { incident },
				ResetsNotOurs = new GpuTuneService.Incident[2] { incident, incident2 }
			};
			string text4 = Dispatched(handled: true);
			string text5 = Dispatched(handled: false);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCd(), text4 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCe() + text4);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCF(), text5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCf(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCG() + text5);
			DateTime resetEndUtc = Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYg());
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCg(), HardwareOptimizationService.RecoveryDelayMs(resetEndUtc, resetEndUtc.AddSeconds(2.0)) == 8000 && HardwareOptimizationService.RecoveryDelayMs(resetEndUtc, resetEndUtc.AddHours(1.0)) == 0 && HardwareOptimizationService.RecoveryDelayMs(resetEndUtc, resetEndUtc.AddHours(-1.0)) == 10000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCH());
			AgentSettingsService agentSettingsService5 = HeldStep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCh(), 3);
			GpuTuneService.CrashNotice crashNotice3 = GpuTuneService.ParseNotice(agentSettingsService5.Settings.GpuTuneLevelStepHeld);
			string name9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCI();
			bool ok9 = agentSettingsService5.Settings.GpuTuneLevel == 3 && agentSettingsService5.Settings.GpuTuneAmdUvDeltaMv == -60 && agentSettingsService5.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && (object)crashNotice3 != null && crashNotice3.FromLevel == 3 && crashNotice3.Mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && crashNotice3.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH() && agentSettingsService5.Settings.GpuTuneCrashNotice.Length == 0;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCi());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService5.Settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCJ());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService5.Settings.GpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCj());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice3?.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice3?.Mode);
			C(name9, ok9, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuTuneService.IdentityHeldOverride = true;
			GpuTuneService.StepDown? stepDown = GpuTuneService.ResolveHeldLevelStep(agentSettingsService5, true, true);
			GpuTuneService.IdentityHeldOverride = false;
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCK(), !stepDown.HasValue && agentSettingsService5.Settings.GpuTuneLevelStepHeld.Length > 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCk());
			GpuTuneService.StepDown? stepDown2 = GpuTuneService.ResolveHeldLevelStep(agentSettingsService5, true, true);
			GpuTuneService.CrashNotice crashNotice4 = GpuTuneService.ParseNotice(agentSettingsService5.Settings.GpuTuneCrashNotice);
			string name10 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCL();
			int num4;
			if (stepDown2.HasValue)
			{
				GpuTuneService.StepDown valueOrDefault = stepDown2.GetValueOrDefault();
				if (valueOrDefault.FromLevel == 3 && valueOrDefault.ToLevel == 0 && agentSettingsService5.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && agentSettingsService5.Settings.GpuTuneCrashOffMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && agentSettingsService5.Settings.GpuTuneLevelStepHeld.Length == 0)
				{
					num4 = (((object)crashNotice4 != null && crashNotice4.FromLevel == 3 && crashNotice4.ToLevel == 0 && crashNotice4.Trigger == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH() && crashNotice4.Retry) ? 1 : 0);
					goto IL_1153;
				}
			}
			num4 = 0;
			goto IL_1153;
			IL_1153:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(118, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCl());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService5.Settings.GpuTuneMode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bba());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice4?.FromLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
			defaultInterpolatedStringHandler.AppendFormatted(crashNotice4?.ToLevel);
			C(name10, (byte)num4 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService6 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCM()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCm());
			GpuTuneService.ChargeGpuFailure(agentSettingsService6, new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), lastSeen, bootNow, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), GpuSpecific: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCN(), SkipHandledCheck: true, 3), true, true, bootNow);
			C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCn(), agentSettingsService6.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && agentSettingsService6.Settings.GpuTuneLevelStepHeld.Length == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCO());
			AgentSettingsService agentSettingsService7 = HeldStep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCo(), 3);
			GpuTuneService.StepDown? stepDown3 = GpuTuneService.ResolveHeldLevelStep(agentSettingsService7, true, false);
			string name11 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCP();
			int num5;
			if (stepDown3.HasValue)
			{
				GpuTuneService.StepDown valueOrDefault2 = stepDown3.GetValueOrDefault();
				if (valueOrDefault2.FromLevel == 3 && valueOrDefault2.ToLevel == 2 && agentSettingsService7.Settings.GpuTuneLevel == 2 && agentSettingsService7.Settings.GpuTuneAmdUvDeltaMv == -45)
				{
					num5 = ((agentSettingsService7.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO()) ? 1 : 0);
					goto IL_0f52;
				}
			}
			num5 = 0;
			goto IL_0f52;
			IL_0f52:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCp());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService7.Settings.GpuTuneAmdUvDeltaMv);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCQ());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService7.Settings.GpuTuneLevel);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			C(name11, (byte)num5 != 0, defaultInterpolatedStringHandler.ToStringAndClear());
			AgentSettingsService agentSettingsService8 = HeldStep(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCq(), 1);
			string name12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCR();
			int num6;
			if (agentSettingsService8.Settings.GpuTuneMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && agentSettingsService8.Settings.GpuTuneCrashOffMode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO() && agentSettingsService8.Settings.GpuTuneLevelStepHeld.Length == 0)
			{
				GpuTuneService.CrashNotice crashNotice5 = GpuTuneService.ParseNotice(agentSettingsService8.Settings.GpuTuneCrashNotice);
				num6 = (((object)crashNotice5 != null && crashNotice5.FromLevel == 1 && crashNotice5.ToLevel == 0) ? 1 : 0);
			}
			else
			{
				num6 = 0;
			}
			C(name12, (byte)num6 != 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCr());
			GpuLiveJournal.ResetForTest();
			AgentSettingsService agentSettingsService9 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCS()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
			GpuTuneService.IdentityHeldOverride = true;
			bool num7 = GpuTuneService.ApplyLevelTo(agentSettingsService9, 2);
			int gpuTuneEffOffsetKhz = agentSettingsService9.Settings.GpuTuneEffOffsetKhz;
			GpuTuneService.IdentityHeldOverride = false;
			bool flag = GpuTuneService.ApplyLevelTo(agentSettingsService9, 2, false);
			string name13 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCs();
			bool ok10 = !num7 && gpuTuneEffOffsetKhz == 180000 && flag && agentSettingsService9.Settings.GpuTuneEffOffsetKhz != 180000;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCT());
			defaultInterpolatedStringHandler.AppendFormatted(gpuTuneEffOffsetKhz / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCt());
			defaultInterpolatedStringHandler.AppendFormatted(agentSettingsService9.Settings.GpuTuneEffOffsetKhz / 1000);
			C(name13, ok10, defaultInterpolatedStringHandler.ToStringAndClear());
			string Dispatched(bool handled)
			{
				List<string> calls = new List<string>();
				DriverResetWitness.Dispatch(jA, Iso(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bbL()), new HashSet<DateTime>(), new HashSet<DateTime>(), delegate
				{
					calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAS());
					return handled;
				}, delegate(DateTime t)
				{
					calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAs() + t.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtR(), CultureInfo.InvariantCulture));
				}, delegate
				{
					calls.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.doQ());
				});
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), calls);
			}
			AgentSettingsService HeldStep(string tag, int level)
			{
				GpuLiveJournal.ResetForTest();
				AgentSettingsService agentSettingsService10 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCy() + tag), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCm().Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCZ() + level.ToString(CultureInfo.InvariantCulture)));
				GpuTuneService.IdentityHeldOverride = true;
				try
				{
					GpuTuneService.ChargeGpuFailure(agentSettingsService10, new GpuTuneService.GpuFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), lastSeen, bootNow, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), GpuSpecific: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCN(), SkipHandledCheck: true, level), true, false, bootNow);
					return agentSettingsService10;
				}
				finally
				{
					GpuTuneService.IdentityHeldOverride = false;
				}
			}
			GpuTuneService.StrikeVerdict RunDeath(string kind, out AgentSettings reference, out GpuTuneService.CrashNotice? reference2)
			{
				GpuLiveJournal.ResetForTest();
				AgentSettingsService agentSettingsService12 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCw() + kind), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAf());
				GpuLiveJournal.Timeline tl2 = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), Live(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGO(), 3, 0, Owner5070Ti, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), kind));
				GpuTuneService.StrikeVerdict result2 = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService12, new GpuTuneService.PreviousDeath(RunMarkerService.PreviousOutcome.Died, RunMarkerService.MachineDeath.BlueScreen, 281L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, null, tl2, bootNow, lastSeen);
				reference = agentSettingsService12.Settings;
				reference2 = GpuTuneService.ParseNotice(reference.GpuTuneCrashNotice);
				return result2;
			}
			GpuTuneService.StrikeVerdict Soak(string tag, GpuTuneService.PreviousDeath d, GpuTuneService.StartupEvidence? ev2, out AgentSettings reference)
			{
				GpuLiveJournal.ResetForTest();
				AgentSettingsService agentSettingsService11 = Seed(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCx() + tag), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCY());
				GpuLiveJournal.Timeline tl = TL(JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bAE(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uk(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByI()), JL(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.baF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bxm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ByW()));
				GpuTuneService.StrikeVerdict result = GpuTuneService.NoteCrashIfProfileWasLive(agentSettingsService11, d, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwo(), false, false, ev2, tl, bootNow, lastSeen);
				reference = agentSettingsService11.Settings;
				return result;
			}
		}
		finally
		{
			GpuTuneService.CardKeyOverride = null;
			GpuTuneService.IdentityHeldOverride = false;
			try
			{
				Directory.Delete(root, recursive: true);
			}
			catch
			{
			}
		}
	}
}
