using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class GpuTempAlertSelftest
{
	private static int _fails;

	private const int OldHotspotOverEdgeC = 18;

	private static void C(string name, string got, string want, string why)
	{
		bool flag = got == want;
		if (!flag)
		{
			_fails++;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 5);
		defaultInterpolatedStringHandler.AppendFormatted<string>(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY(), -4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
		defaultInterpolatedStringHandler.AppendFormatted<string>(name, -42);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPQ());
		defaultInterpolatedStringHandler.AppendFormatted(got);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPq());
		defaultInterpolatedStringHandler.AppendFormatted(want);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPR());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static string Fired(GpuTempAlertRules.Input x)
	{
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(), GpuTempAlertRules.Candidates(in x).Where(delegate(GpuTempAlertRules.Candidate c)
		{
			GpuTempAlertRules.Candidate candidate = c;
			double value = candidate.Value;
			candidate = c;
			return value >= (double)candidate.ThresholdC;
		}).Select(delegate(GpuTempAlertRules.Candidate c)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(c.Type);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler.AppendFormatted(c.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	private static GpuTempAlertRules.Input In(float? core, float? hot, float? vram, bool coreOn = false, bool hotOn = false, bool vramOn = false, int coreWarn = 85, int hotWarn = 105, int vramWarn = 100)
	{
		return new GpuTempAlertRules.Input(core, hot, vram, coreOn, hotOn, vramOn, coreWarn, coreWarn + 5, hotWarn, hotWarn + 5, vramWarn, vramWarn + 5);
	}

	private static string OldRule(float? core, float? hot, float? vram, int warnC)
	{
		if (core.HasValue)
		{
			float valueOrDefault = core.GetValueOrDefault();
			if (valueOrDefault >= (float)warnC)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btN());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		float? num = ((!hot.HasValue) ? vram : ((!vram.HasValue) ? hot : new float?(Math.Max(hot.Value, vram.Value))));
		if (num.HasValue)
		{
			float valueOrDefault2 = num.GetValueOrDefault();
			if (valueOrDefault2 >= (float)(warnC + 18))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btN());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
	}

	public static int Run()
	{
		_fails = 0;
		Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btn());
		Console.WriteLine();
		GpuTempAlertRules.Input x = In(60f, null, 102f, coreOn: true, hotOn: false, vramOn: false, 80);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btO(), Fired(x), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bto());
		GpuTempAlertRules.Input x2 = In(60f, null, 102f, coreOn: true, hotOn: false, vramOn: true, 80);
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btP(), Fired(x2), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btQ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btq(), Fired(x2).Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btN()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btr());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btS(), Fired(In(70f, null, null, coreOn: false, hotOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bts());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btT(), Fired(In(70f, 107f, null, coreOn: false, hotOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btU());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btu(), Fired(In(70f, null, null, coreOn: false, hotOn: false, vramOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btV());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btv(), Fired(In(90f, 108f, 103f, coreOn: true, hotOn: true, vramOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btw());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btX(), Fired(In(90f, 80f, null, coreOn: true, hotOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btY());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bty(), Fired(In(60f, null, 98f, coreOn: false, hotOn: false, vramOn: true, 80)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btZ());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btz(), Fired(In(60f, null, 100f, coreOn: false, hotOn: false, vramOn: true, 80)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUa());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUB(), Fired(In(86f, null, null, coreOn: true)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUC());
		GpuTempAlertRules.Input x3 = In(null, 111f, null, coreOn: false, hotOn: true);
		string severity = GpuTempAlertRules.Candidates(in x3).Single().Severity;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUc(), severity, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUD());
		x3 = In(null, 106f, null, coreOn: false, hotOn: true);
		string severity2 = GpuTempAlertRules.Candidates(in x3).Single().Severity;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUd(), severity2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUE());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUe(), Fired(In(99f, 115f, 110f)), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUF());
		x3 = In(null, null, 103f, coreOn: false, hotOn: false, vramOn: true);
		string tested = GpuTempAlertRules.Candidates(in x3).Single().Tested;
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUf(), tested.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUG()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUg() : tested, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUg(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUH());
		Console.WriteLine();
		AgentSettings agentSettings = new AgentSettings
		{
			AlertDefaultsV = 0,
			AlertGpuOn = true,
			AlertCpuOn = true,
			AlertRamOn = true,
			AlertWindowsNotifyOn = true,
			DiskAlerts = 
			{
				new DiskAlertRule
				{
					Drive = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZg(),
					ThresholdPct = 90,
					Enabled = true
				}
			}
		};
		bool value = AlertDefaults.ApplyOnce(agentSettings);
		string name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUh();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 7);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertGpuOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertCpuOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertRamOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertWindowsNotifyOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.DiskAlerts[0].Enabled);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUI());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertDefaultsV);
		C(name, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUi(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUJ());
		agentSettings.AlertGpuOn = true;
		agentSettings.AlertGpuHotspotOn = true;
		bool value2 = AlertDefaults.ApplyOnce(agentSettings);
		string name2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUj();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertGpuOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings.AlertGpuHotspotOn);
		C(name2, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUK(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUk());
		AgentSettings agentSettings2 = new AgentSettings();
		string name3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUL();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertGpuOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertGpuHotspotOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertGpuVramOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertCpuOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertRamOn);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertWindowsNotifyOn);
		C(name3, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUM());
		string name4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUm();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertGpuHotspotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendFormatted(agentSettings2.AlertGpuVramC);
		C(name4, defaultInterpolatedStringHandler.ToStringAndClear(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUN(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUn());
		Console.WriteLine();
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUO(), OldRule(60f, null, 102f, 80), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUP());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUp(), OldRule(60f, null, 98f, 80), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUq());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQu(), (OldRule(60f, null, 102f, 80) == Fired(In(60f, null, 102f, coreOn: true, hotOn: false, vramOn: true, 80))) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.apO() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BuL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUR());
		C(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUr(), OldRule(90f, 108f, 103f, 85), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.btx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUS());
		Console.WriteLine();
		string value3;
		if (_fails != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUs());
			defaultInterpolatedStringHandler.AppendFormatted(_fails);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bUT();
		}
		Console.WriteLine(value3);
		return (_fails != 0) ? 1 : 0;
	}
}
