using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class HardwareReport
{
	private static int _logged;

	public static void LogOnce(HealthMonitorService health, GameTrackerService tracker, GpuFanCurveService? fan)
	{
		GpuFanCurveService fan2 = fan;
		if (Interlocked.Exchange(ref _logged, 1) != 0)
		{
			return;
		}
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				await Task.Delay(6000).ConfigureAwait(continueOnCapturedContext: false);
				string[] array = (await BuildAsync(health, tracker, fan2).ConfigureAwait(continueOnCapturedContext: false)).Split('\n');
				foreach (string text in array)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zv() + text.TrimEnd('\r'));
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giv());
				defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		});
	}

	public static async Task<string> BuildAsync(HealthMonitorService health, GameTrackerService tracker, GpuFanCurveService? fan, bool withGpuJournal = false)
	{
		NetworkHelperClient helper = new NetworkHelperClient();
		AgentSettingsService agentSettingsService = new AgentSettingsService(new DpapiSecretProtector());
		try
		{
			agentSettingsService.Load();
		}
		catch
		{
		}
		AgentSettings cfg = agentSettingsService.Settings;
		GpuTuneService tune = new GpuTuneService(agentSettingsService, tracker);
		TdrWatchService.LogRecent(agentSettingsService, TimeSpan.FromHours(24.0));
		StringBuilder sb = new StringBuilder();
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEF() + AppInfo.Version + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zM());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEf());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.OSVersion.Version);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		defaultInterpolatedStringHandler.AppendFormatted(Environment.Is64BitOperatingSystem ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEG());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEH());
		defaultInterpolatedStringHandler.AppendFormatted(IsElevated());
		L(defaultInterpolatedStringHandler.ToStringAndClear());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEh() + SafeWmi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX()));
		string[] array = GpuInfo.PrimarySignature.Split('|');
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GDp() + ((array.Length != 0 && array[0].Length > 0) ? array[0] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEi()));
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEJ() + ((array.Length > 1 && array[1].Length > 0) ? array[1] : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEi()));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEj());
		defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.Primary);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvE());
		defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.HasNvidia);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CZk());
		defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.HasAmd);
		L(defaultInterpolatedStringHandler.ToStringAndClear());
		foreach (string item16 in IdentityLines(GpuInfo.CurrentIdentity, GpuIdentityWatch.View))
		{
			L(item16);
		}
		IReadOnlyList<(string, string, GpuVendor)> readOnlyList = GpuInfo.AllAdapters();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEK());
		defaultInterpolatedStringHandler.AppendFormatted(readOnlyList.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEk());
		L(defaultInterpolatedStringHandler.ToStringAndClear() + ((readOnlyList.Count > 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		foreach (var item17 in readOnlyList)
		{
			string item = item17.Item1;
			string item2 = item17.Item2;
			GpuVendor item3 = item17.Item3;
			bool flag = item3 == GpuInfo.Primary && array.Length != 0 && item == array[0];
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEl());
			defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(item);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEm());
			defaultInterpolatedStringHandler.AppendFormatted((item2.Length > 0) ? item2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEN());
			defaultInterpolatedStringHandler.AppendFormatted(item3);
			L(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		try
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEn());
			defaultInterpolatedStringHandler.AppendFormatted(currentCulture.Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEO());
			defaultInterpolatedStringHandler.AppendFormatted(currentCulture.DateTimeFormat.Calendar.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEo());
			defaultInterpolatedStringHandler.AppendFormatted(currentCulture.NumberFormat.NumberDecimalSeparator);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEP());
			defaultInterpolatedStringHandler.AppendFormatted(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEp());
			defaultInterpolatedStringHandler.AppendFormatted(CultureInfo.CurrentUICulture.Name);
			L(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEQ());
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string hv = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEq();
		try
		{
			bool probeOk = await helper.IsAvailableAsync(forceRefresh: true).ConfigureAwait(continueOnCapturedContext: false);
			string ver = helper.HelperVersion;
			if (((await helper.GetStatusAsync().ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false) || probeOk)
			{
				hv = (string.IsNullOrEmpty(ver) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEr() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GER() + ver));
			}
		}
		catch
		{
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GES() + hv);
		if (hv == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEq())
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEs() + HelperServiceDiag.DescribeConfig());
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEl();
			NetworkHelperClient.StartFailureRecord lastStartFailure = NetworkHelperClient.LastStartFailure;
			string text2;
			if ((object)lastStartFailure == null)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GET();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEt());
				defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Win32);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEU());
				defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
				defaultInterpolatedStringHandler.AppendFormatted((int)(DateTime.UtcNow - lastStartFailure.Utc).TotalSeconds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEu());
				defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Message);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			L(text + text2);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEV() + health.SensorPathSummary());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEv());
		foreach (string item18 in health.DescribeCpuTempSensors())
		{
			L(item18);
		}
		(IReadOnlyList<string>? Sensors, string? TempSrc, string? PowerSrc, string? ClockSrc, int? AgeMs)? hs = null;
		try
		{
			NetworkHelperClient.CpuSensorReading cpuSensorReading = await helper.GetCpuSensorsAsync(-1, wantInventory: true).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)cpuSensorReading != null)
			{
				hs = (cpuSensorReading.Sensors ?? Array.Empty<string>(), cpuSensorReading.TempSrc, cpuSensorReading.PowerSrc, cpuSensorReading.ClockSrc, cpuSensorReading.AgeMs);
			}
		}
		catch
		{
		}
		(IReadOnlyList<string>, string, string, string, int?)? tuple = hs;
		if (!tuple.HasValue)
		{
			hs = health.HelperCpuSensors();
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEW());
		foreach (string item19 in DescribeHelperCpuSensors(hs?.Sensors, hs?.TempSrc, hs?.PowerSrc, hs?.ClockSrc, hs?.AgeMs))
		{
			L(item19);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (GpuInfo.HasAmd)
		{
			(int Version, int Caps) overdriveInfo = AmdGpuService.OverdriveInfo;
			int item4 = overdriveInfo.Version;
			int item5 = overdriveInfo.Caps;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEw());
			defaultInterpolatedStringHandler.AppendFormatted(item4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmP());
			defaultInterpolatedStringHandler.AppendFormatted(item5, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEX());
			defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.Available);
			L(defaultInterpolatedStringHandler.ToStringAndClear());
			if (item4 == 7)
			{
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEx());
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEY());
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEy());
			}
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEZ();
			string text4 = ((!AmdGpuService.WriteProbed) ? (AmdGpuService.IsOverdriveN ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeA() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEz()) : (AmdGpuService.WriteSupported ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gea()));
			string lastWriteError = AmdGpuService.LastWriteError;
			L(text3 + text4 + ((lastWriteError != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geb() + lastWriteError) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeC());
			foreach (string item20 in AmdGpuService.DescribeLevers())
			{
				L(item20);
			}
			AmdGpuService.ReadSensors();
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gec() + AmdGpuService.PowerSensorInfo);
			L((item4 == 7) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ged() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeD());
			foreach (string item21 in AmdGpuService.DumpPmLog())
			{
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM() + item21);
			}
		}
		if (GpuInfo.HasNvidia)
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeE());
			try
			{
				(bool, int, int, int, bool, string) obj5 = await helper.GpuClockGetAsync().ConfigureAwait(continueOnCapturedContext: false);
				bool item6 = obj5.Item1;
				int item7 = obj5.Item2;
				int item8 = obj5.Item4;
				bool item9 = obj5.Item5;
				string item10 = obj5.Item6;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gee());
				defaultInterpolatedStringHandler.AppendFormatted(item6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeF());
				defaultInterpolatedStringHandler.AppendFormatted(item9);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gef());
				defaultInterpolatedStringHandler.AppendFormatted(item7 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeG());
				defaultInterpolatedStringHandler.AppendFormatted(item8 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				L(defaultInterpolatedStringHandler.ToStringAndClear() + ((item10 != null && item10.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geg() + item10 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
				(bool, int, int, int, bool, string) obj6 = await helper.GpuMemClockGetAsync().ConfigureAwait(continueOnCapturedContext: false);
				bool item11 = obj6.Item1;
				int item12 = obj6.Item2;
				int item13 = obj6.Item4;
				bool item14 = obj6.Item5;
				string item15 = obj6.Item6;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeH());
				defaultInterpolatedStringHandler.AppendFormatted(item11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeF());
				defaultInterpolatedStringHandler.AppendFormatted(item14);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gef());
				defaultInterpolatedStringHandler.AppendFormatted(item12 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeG());
				defaultInterpolatedStringHandler.AppendFormatted(item13 / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				L(defaultInterpolatedStringHandler.ToStringAndClear() + ((item15 != null && item15.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geg() + item15 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
			catch
			{
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geh());
			}
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeI());
		defaultInterpolatedStringHandler.AppendFormatted(GpuFanCurveService.ControlSupported);
		L(defaultInterpolatedStringHandler.ToStringAndClear() + (GpuFanCurveService.AmdWriteBlocked ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gei() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + (GpuFanCurveService.AmdFanUnsafe ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		(float?, float?, float?) tuple2 = health?.GpuFanPowerEvidence() ?? (null, null, null);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gej());
		float? num;
		(num, _, _) = tuple2;
		string value;
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
			value = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeK();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gek());
		num = tuple2.Item2;
		string value2;
		if (num.HasValue)
		{
			float valueOrDefault2 = num.GetValueOrDefault();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			value2 = defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeL());
		defaultInterpolatedStringHandler.AppendFormatted(GpuFanCurveService.ControlSupported ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeM() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gel());
		L(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gem());
		string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeN();
		num = tuple2.Item3;
		string text6;
		if (num.HasValue)
		{
			float valueOrDefault3 = num.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC());
			text6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeK();
		}
		L(text5 + text6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gen());
		foreach (string item22 in tune.CapMatrix.Describe())
		{
			L(item22);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeO() + TuningConflictService.ReportLine());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geo() + LiveGpuLine(health));
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeP());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gep());
		defaultInterpolatedStringHandler.AppendFormatted(cfg.GpuSuiteOn);
		L(defaultInterpolatedStringHandler.ToStringAndClear());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeQ() + (string.IsNullOrEmpty(cfg.GpuTuneMode) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() : cfg.GpuTuneMode));
		bool isAmd = GpuTuneService.CalibrationVendorIsAmd(cfg);
		int num2 = GpuTuneService.EffectiveLevel(cfg.GpuTuneLevel, cfg.GpuTuneRecipeMaxLevel);
		string[] obj8 = new string[8]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geq(),
			(cfg.GpuTuneCalibLevel > 0) ? cfg.GpuTuneCalibLevel.ToString() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeR(),
			null,
			null,
			null,
			null,
			null,
			null
		};
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ger());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		obj8[2] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj8[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeS();
		obj8[4] = ((cfg.GpuTuneLevel == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ges() : cfg.GpuTuneLevel.ToString());
		int gpuTuneRecipeMaxLevel = cfg.GpuTuneRecipeMaxLevel;
		string text7;
		if (gpuTuneRecipeMaxLevel < 1 || gpuTuneRecipeMaxLevel > 3)
		{
			text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeT());
			defaultInterpolatedStringHandler.AppendFormatted(cfg.GpuTuneRecipeMaxLevel);
			text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		obj8[5] = text7;
		obj8[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		obj8[7] = ((cfg.GpuTuneCalibLevel > 0 && num2 != cfg.GpuTuneCalibLevel) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Get() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(string.Concat(obj8));
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeU() + CalibStamp(cfg.GpuTuneValidatedAtUtc, DateTime.UtcNow, AnyProfileStored(cfg, isAmd)));
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Geu());
		foreach (string item23 in Readiness(cfg, tune, fan))
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + item23);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeV());
		foreach (string item24 in Calibration(cfg))
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + item24);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gev());
		foreach (string item25 in AppliedOnCard())
		{
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + item25);
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeW());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.ThermalBrakeEdgeC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gew());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFt());
		defaultInterpolatedStringHandler.AppendFormatted(GpuTuneService.ThermalBrakeHotspotC);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl());
		L(defaultInterpolatedStringHandler.ToStringAndClear());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeX() + ConflictingTuners());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gex() + FpsMonitorService.DescribeToolForReport());
		string text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeY();
		string text9;
		if (!FfmpegProvisioner.HwEncodersProbed)
		{
			text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gey();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GeZ());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), FfmpegProvisioner.HwEncodersUsable));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gez());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), FfmpegProvisioner.HwEncodersRejected));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
			text9 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		L(text8 + text9);
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvc() + FfmpegProvisioner.AmfZeroCopySummary);
		if (withGpuJournal)
		{
			IReadOnlyList<string> readOnlyList2 = GpuLiveJournal.Tail(200);
			L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFA());
			defaultInterpolatedStringHandler.AppendFormatted(readOnlyList2.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFa());
			L(defaultInterpolatedStringHandler.ToStringAndClear());
			foreach (string item26 in readOnlyList2)
			{
				L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk() + item26);
			}
		}
		L(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFB());
		return sb.ToString();
		void L(string s = "")
		{
			sb.Append(s).Append('\n');
		}
	}

	internal static List<string> DescribeHelperCpuSensors(IReadOnlyList<string>? rows, string? tempSrc, string? powerSrc, string? clockSrc, int? ageMs)
	{
		List<string> list = new List<string>();
		if (rows == null)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUp());
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUQ());
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUq());
			return list;
		}
		if (rows.Count == 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUR());
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUr());
			return list;
		}
		string text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUS());
		defaultInterpolatedStringHandler.AppendFormatted(rows.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUs());
		string text20 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text21;
		if (ageMs.HasValue)
		{
			int valueOrDefault = ageMs.GetValueOrDefault();
			if (valueOrDefault >= 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				text21 = defaultInterpolatedStringHandler.ToStringAndClear();
				goto IL_00d0;
			}
		}
		text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
		goto IL_00d0;
		IL_00d0:
		list.Add(text19 + text20 + text21);
		List<(string, string, float?)> list2 = new List<(string, string, float?)>();
		foreach (string row in rows)
		{
			string[] array = row.Split('|', 3);
			if (array.Length < 3)
			{
				list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUT() + row + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			else
			{
				list2.Add((array[0], array[2], float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? new float?(result) : null));
			}
		}
		List<(string, string)> list3 = new List<(string, string)>();
		Dictionary<(string, string), (int, float?, float?, int)> dictionary = new Dictionary<(string, string), (int, float?, float?, int)>();
		foreach (var item14 in list2)
		{
			string item = item14.Item1;
			string item2 = item14.Item2;
			float? item3 = item14.Item3;
			(string, string) tuple = (item, Norm(item2));
			if (!dictionary.TryGetValue(tuple, out var value))
			{
				list3.Add(tuple);
				value = (0, null, null, 0);
			}
			int item4 = value.Item1 + 1;
			float? item6;
			if (item3.HasValue)
			{
				float valueOrDefault2 = item3.GetValueOrDefault();
				float? item5 = value.Item2;
				float value2 = ((!item5.HasValue) ? valueOrDefault2 : Math.Min(item5.GetValueOrDefault(), valueOrDefault2));
				item6 = value2;
			}
			else
			{
				item6 = value.Item2;
			}
			float? item8;
			if (item3.HasValue)
			{
				float valueOrDefault3 = item3.GetValueOrDefault();
				float? item7 = value.Item3;
				float value3 = ((!item7.HasValue) ? valueOrDefault3 : Math.Max(item7.GetValueOrDefault(), valueOrDefault3));
				item8 = value3;
			}
			else
			{
				item8 = value.Item3;
			}
			dictionary[tuple] = (item4, item6, item8, value.Item4 + (item3.HasValue ? 1 : 0));
		}
		(string, string)[] array2 = new(string, string)[3]
		{
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML(), tempSrc),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM(), powerSrc),
			(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKe(), clockSrc)
		};
		(string, string)[] array3;
		foreach (var key in list3.OrderBy<(string, string), int>(delegate((string Type, string Key) k)
		{
			var (text36, _) = k;
			if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwl())
			{
				return 0;
			}
			if (text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dum())
			{
				return 1;
			}
			return (!(text36 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duN())) ? 3 : 2;
		}))
		{
			(int, float?, float?, int) tuple2 = dictionary[key];
			string text22;
			if (tuple2.Item4 != 0)
			{
				float? item9 = tuple2.Item2;
				if (item9.HasValue)
				{
					float valueOrDefault4 = item9.GetValueOrDefault();
					item9 = tuple2.Item3;
					if (item9.HasValue)
					{
						float valueOrDefault5 = item9.GetValueOrDefault();
						if (valueOrDefault4 < valueOrDefault5)
						{
							text22 = Fmt(valueOrDefault4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH() + Fmt(valueOrDefault5);
							goto IL_03f3;
						}
					}
				}
				text22 = Fmt(tuple2.Item3.GetValueOrDefault());
			}
			else
			{
				text22 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUt();
			}
			goto IL_03f3;
			IL_03f3:
			string value4 = text22;
			string text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted<string>(key.Item1, -11);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted<string>(key.Item2, -30);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted<string>(value4, 10);
			string text24 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text25;
			if (tuple2.Item1 <= 1)
			{
				text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUU());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
				text25 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text26;
			if (tuple2.Item4 <= 0 || tuple2.Item4 >= tuple2.Item1)
			{
				text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1 - tuple2.Item4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUu());
				text26 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text27 = text23 + text24 + text25 + text26;
			if (key.Item1 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwl() && key.Item2.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cMe(), StringComparison.OrdinalIgnoreCase))
			{
				text27 += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUV();
			}
			array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				var (text28, src) = array3[i];
				if (string.IsNullOrEmpty(src) || TypeOf(text28) != key.Item1 || Norm(src) != key.Item2)
				{
					continue;
				}
				float? item10 = list2.FirstOrDefault<(string, string, float?)>(((string Type, string Name, float? Value) p) => p.Type == key.Item1 && string.Equals(p.Name, src, StringComparison.OrdinalIgnoreCase)).Item3;
				string text29;
				if (tuple2.Item1 != 1)
				{
					if (item10.HasValue)
					{
						float valueOrDefault6 = item10.GetValueOrDefault();
						float? item11 = tuple2.Item3;
						if (item11.HasValue)
						{
							float valueOrDefault7 = item11.GetValueOrDefault();
							if (valueOrDefault6 >= valueOrDefault7)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUw());
								defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
								text29 = defaultInterpolatedStringHandler.ToStringAndClear();
								goto IL_0701;
							}
						}
					}
					if (item10.HasValue)
					{
						float valueOrDefault8 = item10.GetValueOrDefault();
						float? item12 = tuple2.Item2;
						if (item12.HasValue)
						{
							float valueOrDefault9 = item12.GetValueOrDefault();
							if (valueOrDefault8 <= valueOrDefault9)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUW());
								defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
								text29 = defaultInterpolatedStringHandler.ToStringAndClear();
								goto IL_0701;
							}
						}
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUv());
					defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item1);
					text29 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text29 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				goto IL_0701;
				IL_0701:
				string value5 = text29;
				string text30 = text27;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUX());
				defaultInterpolatedStringHandler.AppendFormatted(text28);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
				string value6 = ((!item10.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj() : (Fmt(item10.GetValueOrDefault()) + Unit(key.Item1)));
				defaultInterpolatedStringHandler.AppendFormatted(value6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIJ());
				defaultInterpolatedStringHandler.AppendFormatted(src);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				defaultInterpolatedStringHandler.AppendFormatted(value5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				text27 = text30 + defaultInterpolatedStringHandler.ToStringAndClear();
			}
			list.Add(text27);
		}
		array3 = array2;
		for (int j = 0; j < array3.Length; j++)
		{
			(string, string) tuple4 = array3[j];
			string item13 = tuple4.Item1;
			string src2 = tuple4.Item2;
			string type = TypeOf(item13);
			if (!string.IsNullOrEmpty(src2))
			{
				if (!list2.Any<(string, string, float?)>(((string Type, string Name, float? Value) p) => string.Equals(p.Name, src2, StringComparison.OrdinalIgnoreCase)))
				{
					string text31 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM();
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(65, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUx());
					defaultInterpolatedStringHandler.AppendFormatted<string>(item13, -6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUY());
					defaultInterpolatedStringHandler.AppendFormatted(src2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUy());
					list.Add(text31 + defaultInterpolatedStringHandler.ToStringAndClear());
				}
				continue;
			}
			string text32 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUx());
			defaultInterpolatedStringHandler.AppendFormatted<string>(item13, -6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			List<string> list4 = list;
			string text33 = text32;
			string text34 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text35 = ((src2 != null) ? (dictionary.Keys.Any<(string, string)>(((string Type, string Key) k) => k.Type == type) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duA() + type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dua()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUZ() + type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUz())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duB());
			list4.Add(text33 + text34 + text35);
		}
		return list;
		static string Fmt(float v)
		{
			return v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture);
		}
		static string Norm(string n)
		{
			return Regex.Replace(n, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dul(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duM());
		}
		static string TypeOf(string kind)
		{
			if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwl();
			}
			if (kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dum();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duN();
		}
		static string Unit(string text18)
		{
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwl())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl();
			}
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dum())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZC();
			}
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duN())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb();
			}
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dun())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duP();
			}
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duO())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBp();
			}
			if (text18 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duo())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static string LiveGpuLine(HealthMonitorService health)
	{
		if (GpuInfo.HasAmd)
		{
			AmdGpuService.Sensors sensors = AmdGpuService.ReadSensors();
			if ((object)sensors != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 11);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEN());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.CoreMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dub());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.MemMhz);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duC());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.EdgeC);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duc());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.HotspotC?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duD());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dud());
				int? memC = sensors.MemC;
				defaultInterpolatedStringHandler.AppendFormatted((!memC.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duE() : (memC.GetValueOrDefault() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dFl()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.due());
				memC = sensors.MemThrottlePct;
				defaultInterpolatedStringHandler.AppendFormatted((!memC.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cq() : (memC.GetValueOrDefault() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR()));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cqZ());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.FanRpm);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duF());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.FanPct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duf());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.CoreMv);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duG());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.PowerW);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dug());
				defaultInterpolatedStringHandler.AppendFormatted(sensors.UsagePct);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				return defaultInterpolatedStringHandler.ToStringAndClear() + ((sensors.PowerW <= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
		}
		return health.GpuLiveSnapshot();
	}

	internal static string TuneReadinessLine(string? blockedWhy, bool pressRetries)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!pressRetries || blockedWhy == null)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duh(), -22);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted((blockedWhy == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKS() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKr() + blockedWhy));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(206, 2);
		defaultInterpolatedStringHandler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duh(), -22);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duI());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dui());
		defaultInterpolatedStringHandler.AppendFormatted(blockedWhy);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static IEnumerable<string> IdentityLines(GpuInfo.Identity id, GpuIdentityWatch.WatchView? view)
	{
		string text = id.State switch
		{
			GpuInfo.IdentityState.Known => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfH(), 
			GpuInfo.IdentityState.Pending => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfh() + id.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfI(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfi() + id.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), 
		};
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfJ() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfj() + id.Signature + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj();
		if (id.Held)
		{
			string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfK();
			string text3 = (((object)view != null) ? (view.FreshKnown ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfL() + view.FreshSig + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfl() + ((view.DeferWhy.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfM() + view.DeferWhy + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfk() + view.FreshWhy)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfm());
			yield return text2 + text3;
		}
	}

	private static IEnumerable<string> Readiness(AgentSettings s, GpuTuneService tune, GpuFanCurveService? fan)
	{
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		string idHold = (currentIdentity.Held ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfN() + currentIdentity.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : null);
		string blockedWhy;
		try
		{
			blockedWhy = tune.BlockReasonAsync(readOnly: true).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			blockedWhy = ex.GetType().Name;
		}
		yield return TuneReadinessLine(blockedWhy, tune.LastCorePressRetries);
		if (GpuInfo.Primary == GpuVendor.Amd && !AmdGpuService.WriteProbed)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 2);
			defaultInterpolatedStringHandler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfn(), -22);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfO());
			defaultInterpolatedStringHandler.AppendFormatted(AmdGpuService.OverdriveWritesThisRun);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfo());
			yield return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text4 = null;
		if (GpuInfo.Primary == GpuVendor.Amd)
		{
			if (!AmdGpuService.Available)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfP();
			}
			else if ((object)AmdGpuService.RangeOf(8) == null)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfp();
			}
		}
		else if (!GpuInfo.HasNvidia)
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfQ();
		}
		yield return V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFP(), idHold ?? text4);
		string text5 = null;
		if (!GpuFanCurveService.ControlSupported)
		{
			text5 = (GpuFanCurveService.AmdWriteBlocked ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfq());
		}
		yield return V(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfr(), idHold ?? text5);
		if (fan != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(39, 5);
			defaultInterpolatedStringHandler2.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfS(), -22);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfs());
			defaultInterpolatedStringHandler2.AppendFormatted(s.FanScanDone);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfT());
			defaultInterpolatedStringHandler2.AppendFormatted(s.FanScanBasisV);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NS());
			defaultInterpolatedStringHandler2.AppendFormatted(s.FanCurveProfile);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gft());
			defaultInterpolatedStringHandler2.AppendFormatted(fan.HoldingControl);
			yield return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		static string V(string name, string? text3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler3.AppendFormatted<string>(name, -22);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler3.AppendFormatted((text3 == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKS() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BKr() + text3));
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
	}

	internal static string CalibStamp(string iso, DateTime nowUtc, bool anyStored)
	{
		if (!DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aQu();
		}
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(35, 2, invariantCulture);
		handler.AppendFormatted(result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aBk());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duJ());
		handler.AppendFormatted((nowUtc - result).TotalDays, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duj());
		return string.Create(invariantCulture, ref handler) + (anyStored ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duK());
	}

	internal static bool OnlyOverclockStored(AgentSettings s, bool isAmd)
	{
		if (s.GpuTuneOffsetKhz > 0 && s.GpuTuneUvDeltaMv <= 0)
		{
			return !AnyProfileStored(s, isAmd, countCoreOc: false);
		}
		return false;
	}

	internal static bool AnyProfileStored(AgentSettings s, bool isAmd, bool countCoreOc = true)
	{
		if (!isAmd)
		{
			if ((!countCoreOc || s.GpuTuneOffsetKhz <= 0) && s.GpuTuneEffLockMhz <= 0 && s.GpuTuneEffCapPcm <= 0)
			{
				return s.GpuTuneMaxCoolLockMhz > 0;
			}
			return true;
		}
		if (!s.GpuTuneAmdPerfWithUv && (!countCoreOc || s.GpuTuneOffsetKhz <= 0) && s.GpuTuneAmdUvDeltaMv >= 0 && s.GpuTuneAmdMaxCoolDeltaMhz >= 0 && s.GpuTuneAmdCoolDeltaMhz >= 0 && s.GpuTuneAmdCoolPowerPct >= 0)
		{
			return s.GpuTuneAmdCoolUvMv < 0;
		}
		return true;
	}

	internal static bool LotteryBaseStored(AgentSettings s)
	{
		if (s.GpuTuneL3CoreKhz <= 0 && s.GpuTuneL3UvOffKhz <= 0)
		{
			return s.GpuTuneL3AmdUvMv < 0;
		}
		return true;
	}

	internal static bool LevelDerivedToNothing(AgentSettings s, bool isAmd)
	{
		if (s.GpuTuneCalibLevel > 0 && GpuTuneService.EffectiveLevel(s.GpuTuneLevel, s.GpuTuneRecipeMaxLevel) < 3 && LotteryBaseStored(s))
		{
			return !AnyProfileStored(s, isAmd);
		}
		return false;
	}

	internal static bool LevelNilOcOnly(AgentSettings s, bool isAmd)
	{
		if (LevelDerivedToNothing(s, isAmd) && s.GpuTuneL3CoreKhz > 0 && s.GpuTuneL3AmdUvMv >= 0)
		{
			return s.GpuTuneL3UvOffKhz <= 0;
		}
		return false;
	}

	private static IEnumerable<string> Calibration(AgentSettings s)
	{
		bool isAmd = GpuTuneService.CalibrationVendorIsAmd(s);
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(1, 1);
		handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFb(), -22);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		string text = handler.ToStringAndClear();
		string text2;
		if (!isAmd || !s.GpuTuneAmdPerfWithUv)
		{
			if (s.GpuTuneOffsetKhz <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFC();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(4, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				handler.AppendFormatted(s.GpuTuneOffsetKhz / 1000);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text2 = handler.ToStringAndClear();
			}
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(36, 2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dhy());
			handler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFc());
			handler.AppendFormatted(s.GpuTuneOffsetKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFD());
			text2 = handler.ToStringAndClear();
		}
		yield return text + text2;
		handler = new DefaultInterpolatedStringHandler(1, 1);
		handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFd(), -22);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		string text3 = handler.ToStringAndClear();
		string text7;
		if (isAmd)
		{
			string text4;
			if (s.GpuTuneAmdUvDeltaMv >= 0)
			{
				text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFE();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(8, 1);
				handler.AppendFormatted(s.GpuTuneAmdUvDeltaMv);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFe());
				string text5 = handler.ToStringAndClear();
				string text6;
				if (s.GpuTuneAmdUvGainPct == 0.0)
				{
					text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(26, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFF());
					handler.AppendFormatted(s.GpuTuneAmdUvGainPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fZf());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFf());
					text6 = handler.ToStringAndClear();
				}
				text4 = text5 + text6;
			}
			text7 = text4;
		}
		else
		{
			string text8;
			if (s.GpuTuneEffLockMhz > 0)
			{
				handler = new DefaultInterpolatedStringHandler(21, 2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFG());
				handler.AppendFormatted(s.GpuTuneEffLockMhz);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFg());
				handler.AppendFormatted(s.GpuTuneEffOffsetKhz / 1000);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text8 = handler.ToStringAndClear();
			}
			else
			{
				string text9;
				if (s.GpuTuneEffCapPcm > 0)
				{
					handler = new DefaultInterpolatedStringHandler(59, 2);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFH());
					handler.AppendFormatted((double)s.GpuTuneEffCapPcm / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFh());
					handler.AppendFormatted(s.GpuTuneEffOffsetKhz / 1000);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFI());
					text9 = handler.ToStringAndClear();
				}
				else
				{
					string gpuTuneCoolBlockedReason = s.GpuTuneCoolBlockedReason;
					string text10 = ((gpuTuneCoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egb()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFi() : ((!(gpuTuneCoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.egC())) ? ((!(gpuTuneCoolBlockedReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CQj())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFJ()));
					text9 = text10;
				}
				text8 = text9;
			}
			text7 = text8;
		}
		yield return text3 + text7;
		if (isAmd)
		{
			handler = new DefaultInterpolatedStringHandler(1, 1);
			handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFk(), -22);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			string text11 = handler.ToStringAndClear();
			string text12;
			if (s.GpuTuneAmdCoolPowerPct >= 0)
			{
				text12 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFL();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(13, 1);
				handler.AppendFormatted(s.GpuTuneAmdCoolPowerPct);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFl());
				text12 = handler.ToStringAndClear();
			}
			yield return text11 + text12;
		}
		handler = new DefaultInterpolatedStringHandler(1, 1);
		handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFM(), -22);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		string text13 = handler.ToStringAndClear();
		string text14;
		if (!isAmd)
		{
			if (s.GpuTuneMaxCoolLockMhz <= 0)
			{
				text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFK();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(8, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFG());
				handler.AppendFormatted(s.GpuTuneMaxCoolLockMhz);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				text14 = handler.ToStringAndClear();
			}
		}
		else if (s.GpuTuneAmdMaxCoolDeltaMhz >= 0)
		{
			text14 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFK();
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(9, 1);
			handler.AppendFormatted(s.GpuTuneAmdMaxCoolDeltaMhz);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFm());
			string text15 = handler.ToStringAndClear();
			string text16;
			if (!s.GpuTuneAmdMaxCoolFactoryVolt)
			{
				int num = HardwareOptimizationService.AmdMaxCoolUvToApply(factoryVolt: false, s.GpuTuneAmdUvDeltaMv);
				if (num >= 0)
				{
					text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFN();
				}
				else
				{
					handler = new DefaultInterpolatedStringHandler(8, 1);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFn());
					handler.AppendFormatted(num);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.adz());
					text16 = handler.ToStringAndClear();
				}
			}
			else
			{
				text16 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFO();
			}
			text14 = text15 + text16;
		}
		string text17;
		if (!(s.GpuTuneMaxCoolPerfPct > 0.0))
		{
			text17 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(18, 1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFo());
			handler.AppendFormatted(s.GpuTuneMaxCoolPerfPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFf());
			text17 = handler.ToStringAndClear();
		}
		yield return text13 + text14 + text17;
		string[] array = new string[5];
		handler = new DefaultInterpolatedStringHandler(1, 1);
		handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFP(), -22);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		array[0] = handler.ToStringAndClear();
		string text18;
		if (s.GpuTuneMemLastCleanKhz <= 0)
		{
			if (s.GpuTuneMemOffsetKhz <= 0)
			{
				text18 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFp();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(74, 1);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				handler.AppendFormatted(s.GpuTuneMemOffsetKhz / 1000);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFQ());
				text18 = handler.ToStringAndClear();
			}
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(72, 4);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFq());
			handler.AppendFormatted(s.GpuTuneMemLastCleanKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aen());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFR());
			string value;
			if (s.GpuTuneMemOffsetKhz <= 0)
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFr();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler.AppendFormatted(s.GpuTuneMemOffsetKhz / 1000);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFS());
				defaultInterpolatedStringHandler.AppendFormatted(MemOffsetUnits.DisplayMhz(s.GpuTuneMemOffsetKhz));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFs());
				value = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			handler.AppendFormatted(value);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFT());
			handler.AppendFormatted(s.GpuTuneMemGainBand);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFt());
			handler.AppendFormatted(s.GpuTuneMemValidatedMin);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO());
			text18 = handler.ToStringAndClear();
		}
		array[1] = text18;
		string text19;
		if (s.GpuTuneMemCrashKhz <= 0)
		{
			text19 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(51, 5);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFU());
			int? num2 = GpuTuneService.MemCrashCapNow(s);
			string value2;
			if (num2.HasValue)
			{
				int valueOrDefault = num2.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
				defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault / 1000);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeb());
				value2 = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			else
			{
				value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFu();
			}
			handler.AppendFormatted(value2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsr());
			handler.AppendFormatted(s.GpuTuneMemCrashKhz / 1000);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aEP());
			handler.AppendFormatted(s.GpuTuneMemCrashWhy);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dOo());
			handler.AppendFormatted((s.GpuTuneMemCrashSig.Length > 0) ? s.GpuTuneMemCrashSig : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFV());
			handler.AppendFormatted(GpuTuneService.CardKey);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			text19 = handler.ToStringAndClear();
		}
		array[2] = text19;
		array[3] = ((s.GpuTuneCrashMemFloor.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFv() + s.GpuTuneCrashMemFloor + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		array[4] = ((s.GpuTuneCrashOffMode.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFW() + s.GpuTuneCrashOffMode + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFw()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		yield return string.Concat(array);
		handler = new DefaultInterpolatedStringHandler(1, 1);
		handler.AppendFormatted<string>(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFX(), -22);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		string text20 = handler.ToStringAndClear();
		string text21;
		if (!s.FanScanDone)
		{
			text21 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFx();
		}
		else
		{
			handler = new DefaultInterpolatedStringHandler(81, 8);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJx());
			handler.AppendFormatted(s.FanIdleTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFY());
			handler.AppendFormatted(s.FanLoadTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFy());
			handler.AppendFormatted(s.FanCoolSlopeCPerPct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFZ());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GFz());
			handler.AppendFormatted(s.FanTargetMinC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CH());
			handler.AppendFormatted(s.FanTargetMaxC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfA());
			handler.AppendFormatted(s.FanBurnWatts, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPr());
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfa());
			handler.AppendFormatted(s.FanBurnSaturated);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfB());
			handler.AppendFormatted(s.FanSlopeTrusted);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			string text22 = handler.ToStringAndClear();
			string text23;
			if (!(s.FanCardAloneTempC > 0.0))
			{
				text23 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfb();
			}
			else
			{
				handler = new DefaultInterpolatedStringHandler(35, 3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfC());
				handler.AppendFormatted(s.FanCardAloneTempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.czv());
				handler.AppendFormatted(s.FanCardAlonePct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfc());
				string value3 = ((!GpuFanCurveService.AnchorsFrom(s).Knee.HasValue) ? ((GpuFanCurveService.AnchorsFrom(s).DefPct > 0.0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DHe());
				handler.AppendFormatted(value3);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				text23 = handler.ToStringAndClear();
			}
			string text24 = ((s.FanPinSensorMap.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfD() + s.FanPinSensorMap) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			string text25;
			if (s.FanProbePoints.Length <= 0)
			{
				text25 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfd();
			}
			else
			{
				string text26 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfE();
				string fanProbePoints = s.FanProbePoints;
				FanKnee.Set? knee = GpuFanCurveService.AnchorsFrom(s).Knee;
				string text27;
				if (knee.HasValue)
				{
					FanKnee.Set valueOrDefault2 = knee.GetValueOrDefault();
					IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
					handler = new DefaultInterpolatedStringHandler(40, 7, invariantCulture);
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfF());
					handler.AppendFormatted(valueOrDefault2.Silent.Pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
					handler.AppendFormatted(valueOrDefault2.Silent.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gff());
					handler.AppendFormatted(valueOrDefault2.Balanced.Pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
					handler.AppendFormatted(valueOrDefault2.Balanced.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfG());
					handler.AppendFormatted(valueOrDefault2.Cool.Pct, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bjK());
					handler.AppendFormatted(valueOrDefault2.Cool.TempC, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
					handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bgW());
					handler.AppendFormatted(valueOrDefault2.Flat ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfg() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
					text27 = string.Create(invariantCulture, ref handler);
				}
				else
				{
					text27 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfe();
				}
				text25 = text26 + fanProbePoints + text27;
			}
			text21 = text22 + text23 + text24 + text25;
		}
		yield return text20 + text21;
	}

	private static IEnumerable<string> AppliedOnCard()
	{
		if (GpuInfo.Primary != GpuVendor.Amd)
		{
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEb();
			yield break;
		}
		if (!AmdGpuService.Available)
		{
			yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEC();
			yield break;
		}
		(int, string)[] array = new(int, string)[9]
		{
			(0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsP()),
			(1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsp()),
			(8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsQ()),
			(37, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drB()),
			(9, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drb()),
			(14, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsq()),
			(15, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drC()),
			(20, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drc()),
			(19, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drD())
		};
		for (int i = 0; i < array.Length; i++)
		{
			(int, string) tuple = array[i];
			int item = tuple.Item1;
			string item2 = tuple.Item2;
			AmdGpuService.Range range = AmdGpuService.RangeOf(item);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if ((object)range == null)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
				defaultInterpolatedStringHandler.AppendFormatted<string>(item2, -18);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEc());
				yield return defaultInterpolatedStringHandler.ToStringAndClear();
				continue;
			}
			int? num = AmdGpuService.CurrentOf(item);
			int? num2;
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				num2 = valueOrDefault - ((!AmdGpuService.LeverIsOffset(item)) ? range.Default : 0);
			}
			else
			{
				num2 = null;
			}
			int? num3 = num2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
			defaultInterpolatedStringHandler.AppendFormatted<string>(item2, -18);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GED());
			defaultInterpolatedStringHandler.AppendFormatted(num3?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DNW()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEd());
			defaultInterpolatedStringHandler.AppendFormatted(num?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			yield return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEE();
		yield return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEe();
	}

	private static string ConflictingTuners()
	{
		return TuningConflictService.ReportLine();
	}

	private static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private static string SafeWmi(string cls, string prop)
	{
		try
		{
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duk() + prop + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duL() + cls);
			foreach (ManagementBaseObject item in managementObjectSearcher.Get())
			{
				string text = item[prop]?.ToString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text.Trim();
				}
			}
		}
		catch
		{
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
	}
}
