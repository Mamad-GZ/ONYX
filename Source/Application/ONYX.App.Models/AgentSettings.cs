using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Models;

public sealed class AgentSettings
{
	public const long DefaultProfileId = 1L;

	public long TelegramId { get; set; }

	public string TelegramBotToken { get; set; } = string.Empty;


	public string TelegramChatId { get; set; } = string.Empty;


	public string TelegramBotUsername { get; set; } = string.Empty;


	public long TelegramUpdateOffset { get; set; }

	public bool TelegramUseOfficialBot { get; set; } = true;


	public string TelegramOfficialBackend { get; set; } = string.Empty;


	public string TelegramOfficialInstallId { get; set; } = string.Empty;


	public string TelegramOfficialSecret { get; set; } = string.Empty;


	public string TelegramOfficialChatId { get; set; } = string.Empty;


	public string TelegramOfficialStartCode { get; set; } = string.Empty;

	// message_id of the single persistent bot panel message (0 = none)
	public int TelegramPanelMessageId { get; set; }

	// chat id the button menu was already offered to (auto-welcome after pairing)
	public string TelegramMenuOfferedChat { get; set; } = string.Empty;

	// Telegram proxy: "system" (automatic system-proxy detection, default fallback),
	// "none" (forced direct), "socks5", "http" or "mtproto" (Secure / proxy_secret)
	public string TelegramProxyMode { get; set; } = "system";

	public string TelegramProxyHost { get; set; } = string.Empty;

	public int TelegramProxyPort { get; set; }

	public string TelegramProxyUser { get; set; } = string.Empty;

	public string TelegramProxyPass { get; set; } = string.Empty;

	// MTProxy 16/17-byte secret, hex or base64url (the "Secret" of a Secure proxy)
	public string TelegramProxySecret { get; set; } = string.Empty;


	public string DeviceUuid { get; set; } = string.Empty;


	public string DeviceTokenProtected { get; set; } = string.Empty;


	public bool IsPaired { get; set; }

	public bool SpecsSubmitted { get; set; }

	public string LastRunVersion { get; set; } = string.Empty;


	public bool AccountEverLoggedIn { get; set; }

	public string LastSuccessfulConnectionUtc { get; set; } = string.Empty;


	public bool AutoStartEnabled { get; set; } = true;


	public bool TrayNotificationsEnabled { get; set; } = true;


	public string HwOptScope { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV();


	public bool HwOptRamPurge { get; set; } = true;


	public bool HwOptRamTrim { get; set; }

	public bool HwOptStopServices { get; set; } = true;


	public bool HwOptGpuMaxPerf { get; set; } = true;


	public bool HwOptGpuPowerMax { get; set; }

	public bool HwOptCcdLock { get; set; } = true;


	public bool HwOptCpuPriority { get; set; } = true;


	public bool HwOptCpuThrottle { get; set; } = true;


	public bool HwOptGameDvr { get; set; } = true;


	public bool HwOptGameMode { get; set; } = true;


	public bool HwOptMmProfile { get; set; } = true;


	public bool HwOptPowerPlan { get; set; } = true;


	public bool HwOptBgApps { get; set; }

	public bool HwOptDoUpload { get; set; }

	public DebloatState? Debloat { get; set; }

	public RamReleaseRecord? RamReleaseLast { get; set; }

	public string GpuTuneMode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();


	public int GpuTuneOffsetKhz { get; set; }

	public string GpuTuneValidatedAtUtc { get; set; } = string.Empty;


	public string GpuTuneHwSignature { get; set; } = string.Empty;


	public string GpuTuneRescanHintSig { get; set; } = string.Empty;


	public string GpuTuneRunSnapshot { get; set; } = string.Empty;


	public bool GpuTuneRecipeDisabled { get; set; }

	public bool GpuTuneRecipeMemDisabled { get; set; }

	public bool GpuTuneInProgress { get; set; }

	public bool GpuTuneInProgressMem { get; set; }

	public string GpuTuneAttemptSig { get; set; } = string.Empty;


	public bool GpuTuneSweepDeferred { get; set; }

	public string GpuTuneExpiredWhy { get; set; } = string.Empty;


	public long GpuIdentityRestartBootSec { get; set; }

	public long GpuIdentityRestartTick { get; set; }

	public long GpuIdentityWarnBootSec { get; set; }

	public int GpuTunePrevPowerPcm { get; set; }

	public int GpuTuneEffCapPcm { get; set; }

	public int GpuTuneEffLockMhz { get; set; }

	public int GpuTuneEffOffsetKhz { get; set; }

	public string GpuTuneCoolBlockedReason { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public List<string> NetBlockCards { get; set; } = new List<string>();





	public bool AccountFingerprintOk { get; set; }

	public bool AccountSpecsSubmitted { get; set; }

	public string GpuBoardName { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuBoardIdentity { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public long AccountTelegramId { get; set; }

	public string RecorderPrefsJson { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public long RecPixelBudget { get; set; }

	public int RecBudgetGen { get; set; }

	public long RecPixelBudgetBridge { get; set; }

	public int RecBudgetFailedFps { get; set; }

	public string FanCurveProfile { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();


	public string FanCurveRec { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool FanScanDone { get; set; }

	public double FanIdleTempC { get; set; }

	public double FanLoadTempC { get; set; }

	public double FanDefaultPctAtLoad { get; set; }

	public double FanCardAloneTempC { get; set; }

	public double FanCardAlonePct { get; set; }

	public bool FanCardAloneSettled { get; set; }

	public string FanPinSensorMap { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string FanProbePoints { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public double FanCoolSlopeCPerPct { get; set; }

	public int FanScanBasisV { get; set; }

	public string FanScanGpuSignature { get; set; } = string.Empty;


	public double FanIdleMaxTempC { get; set; }

	public double FanTempAt30C { get; set; }

	public double FanTempAt100C { get; set; }

	public double FanTargetMinC { get; set; }

	public double FanTargetMaxC { get; set; }

	public double FanTargetTempC { get; set; }

	public int FanMinDutyLearned { get; set; }

	public int FanScanMinSpinPct { get; set; }

	public long FanControlTakenBootSec { get; set; }

	public string AmdFanSnapshot { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public double FanBurnWatts { get; set; }

	public double FanBurnPowerPct { get; set; }

	public bool FanBurnSaturated { get; set; }

	public bool FanSlopeTrusted { get; set; } = true;


	public bool GpuSuiteOn { get; set; } = true;


	public bool AutoLogReportOn { get; set; } = true;


	public string LogReportDayUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int LogReportCountToday { get; set; }

	public int LogReportsLostCount { get; set; }

	public int FeatureReportsLostCount { get; set; }

	public bool SessionBackfillDone { get; set; }

	public Dictionary<string, string>? BannerStatsPending { get; set; }

	public int BannerStatsLostCount { get; set; }

	public string GpuCapMatrixJson { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuCapMatrixSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuRecipeB64 { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuRecipeSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuRecipeVersion { get; set; }

	public string GpuRecipeAtUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool GpuRecipeEnforce { get; set; }

	public string GpuShadowVerdict { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuShadowMaxCoolVerdict { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string LogReportCrashDayUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int LogReportCrashCountToday { get; set; }

	public Dictionary<string, string>? LogReportSeen { get; set; }

	public int GpuTuneMaxCoolLockMhz { get; set; }

	public int GpuTuneMaxCoolOffsetKhz { get; set; }

	public float GpuTuneMaxCoolTempC { get; set; }

	public float GpuTuneMaxCoolPowerW { get; set; }

	public int GpuTuneMaxCoolUvMv { get; set; }

	public double GpuTuneMaxCoolPerfPct { get; set; }

	public int GpuTuneUvDeltaMv { get; set; }

	public int GpuTuneAmdUvCapMv { get; set; }

	public int GpuTuneAmdUvDeltaMv { get; set; }

	public int GpuTuneAmdUvAnchorMv { get; set; }

	public string UvPanelEmptyRunUtc { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool GpuTuneAmdPerfWithUv { get; set; }

	public bool GpuTuneAmdUvBoughtClock { get; set; }

	public bool GpuTuneAmdMemFloorBound { get; set; }

	public double GpuTuneAmdUvGainPct { get; set; }

	public float GpuTuneStockHotC { get; set; }

	public float GpuTuneStockFanPct { get; set; }

	public float GpuTuneEffHotC { get; set; }

	public float GpuTuneEffFanPct { get; set; }

	public float GpuTunePerfPowerW { get; set; }

	public float GpuTunePerfHotC { get; set; }

	public float GpuTunePerfFanPct { get; set; }

	public int GpuTunePerfPlPct { get; set; }

	public float GpuTuneMaxCoolHotC { get; set; }

	public float GpuTuneMaxCoolFanPct { get; set; }

	public bool GpuTuneFanPinHeld { get; set; }

	public int GpuTuneAmdMaxCoolDeltaMhz { get; set; }

	public int GpuTuneAmdCoolDeltaMhz { get; set; }

	public int GpuTuneAmdCoolPowerPct { get; set; }

	public int GpuTuneAmdCoolUvMv { get; set; }

	public int GpuTuneCoreAttemptKhz { get; set; }

	public bool GpuTunePowerOpenAttempt { get; set; }

	public string GpuTunePowerOpenFatalSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneCoreFatalKhz { get; set; }

	public int GpuTuneCoreAnchorKhz { get; set; }

	public string GpuTuneCoreAnchorSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneCoreFatalSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneAmdUvDiedAbsMv { get; set; }

	public string GpuTuneAmdUvDiedSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneAmdPinDiedAbsMv { get; set; }

	public string GpuTuneAmdPinDiedSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneAmdMaxCoolDiedSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneAmdMaxCoolDiedUvMv { get; set; }

	public int GpuTuneAmdUvAttemptMv { get; set; }

	public int GpuTuneAmdUvAttemptAnchorMv { get; set; }

	public bool GpuTuneAmdUvAttemptPin { get; set; }

	public int GpuTuneAmdUvStepMv { get; set; }

	public bool GpuTuneAmdMaxCoolAttempt { get; set; }

	public bool GpuTuneAmdMaxCoolFactoryVolt { get; set; }

	public string GpuTuneAmdMaxCoolCrash { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneCrashNotice { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneMemOffsetKhz { get; set; }

	public int GpuTuneMemAttemptKhz { get; set; }

	public int GpuTuneMemFatalKhz { get; set; }

	public string GpuTuneMemGainBand { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneMemLastCleanKhz { get; set; }

	public string GpuTuneMemProfile { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ();


	public int GpuTuneMemCrashKhz { get; set; }

	public string GpuTuneMemCrashSig { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneMemCrashWhy { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public long GpuTuneFailHandledTicks { get; set; }

	public string GpuTuneCrashOffMode { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneCrashMemFloor { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneLevelStepHeld { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneLiveProfile { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneLiveDetail { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneCrashStrikes { get; set; }

	public bool GpuTuneMemBoundaryUnknown { get; set; }

	public int GpuTuneUvLastGoodMv { get; set; }

	public string GpuTuneUvCurve { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneUvCurveNv { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneLevel { get; set; }

	public int GpuTuneCalibLevel { get; set; }

	public string GpuTunePerfMeasurementBinding { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneCoolMeasurementBinding { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public string GpuTuneMaxCoolMeasurementBinding { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public int GpuTuneL3CoreKhz { get; set; }

	public int GpuTuneL3UvOffKhz { get; set; }

	public int GpuTuneL3AmdUvMv { get; set; }

	public int GpuTuneL3McLockMhz { get; set; }

	public int GpuTuneL3McOffKhz { get; set; }

	public int GpuTuneUvMvFloor { get; set; }

	public int GpuTuneRecipeMaxLevel { get; set; }

	public int GpuTuneMemValidatedMin { get; set; }

	public double GpuNoiseScorePct { get; set; }

	public double GpuNoisePowerW { get; set; }

	public double GpuNoiseTempC { get; set; }

	public double GpuNoiseMvQuantum { get; set; }

	public double GpuNoiseTempQuantum { get; set; }

	public double GpuNoiseMvSd { get; set; }

	public double GpuNoisePowerQuantum { get; set; }

	public int GpuNoiseRuns { get; set; }

	public bool GpuNoisePinned { get; set; }

	public string GpuNoiseHwSignature { get; set; } = string.Empty;


	public string GpuNoiseFanCond { get; set; } = string.Empty;


	public double GpuTuneBaselineMpxs { get; set; }

	public double GpuTuneTunedMpxs { get; set; }

	public float GpuTuneTempStockC { get; set; }

	public float GpuTuneTempEffC { get; set; }

	public float GpuTunePowerStockW { get; set; }

	public float GpuTunePowerEffW { get; set; }

	public string HagsChangedAtUtc { get; set; } = string.Empty;


	public string MsiChangedAtUtc { get; set; } = string.Empty;


	public bool OverlayEnabled { get; set; }

	public int OverlayCorner { get; set; } = 1;


	public int OverlaySize { get; set; } = 1;


	public int OverlayOpacity { get; set; } = 90;


	public bool OverlayOpacityWholeWindow { get; set; }

	public bool OverlayShowFrameTime { get; set; } = true;


	public bool OverlayShowLow1 { get; set; } = true;


	public bool OverlayShowGpuTemp { get; set; } = true;


	public bool OverlayShowCpuTemp { get; set; }

	public bool OverlayShowSparkline { get; set; } = true;


	public bool OverlayShowGpuClock { get; set; }

	public bool OverlayShowGpuLoad { get; set; }

	public bool OverlayShowGpuFan { get; set; }

	public bool OverlayShowVram { get; set; }

	public bool OverlayShowCpuLoad { get; set; }

	public bool OverlayShowGpuMemClock { get; set; }

	public bool OverlayShowGpuHotspot { get; set; }

	public bool OverlayShowGpuFanRpm { get; set; }

	public bool OverlayShowVramTemp { get; set; }

	public bool OverlayShowGpuPower { get; set; }

	public bool OverlayShowGpuVolt { get; set; }

	public bool OverlayShowCpuPower { get; set; }

	public bool OverlayShowCpuClock { get; set; }

	public bool OverlayShowRam { get; set; }

	public bool OverlayShowFps { get; set; } = true;


	public bool OverlayShowNetDown { get; set; }

	public bool OverlayShowNetUp { get; set; }

	public bool OverlayGraphLine { get; set; } = true;


	public bool OverlayGraphLineMigrated { get; set; }

	public int OverlayRefreshMs { get; set; } = 500;


	public int OverlayLayoutStyle { get; set; }

	public int OverlayContentOpacity { get; set; } = 100;


	public bool OverlayOpacitySplitMigrated { get; set; }

	public string OverlayPreset { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ajU();


	public Dictionary<string, Dictionary<string, string>> OverlayColors { get; set; } = new Dictionary<string, Dictionary<string, string>>();


	public bool OverlayShowClock { get; set; }

	public bool OverlayShowSession { get; set; }

	public bool OverlayShowGroupNames { get; set; } = true;


	public bool OverlayTempAlarm { get; set; }

	public bool OverlayTextShadow { get; set; } = true;


	public bool OverlayRtss { get; set; }

	public List<List<string>>? OverlayColumns { get; set; }

	public List<string>? OverlayRowOrder { get; set; }

	public bool OverlayCustomMode { get; set; }

	public int OverlayCustomX { get; set; } = -1;


	public int OverlayCustomY { get; set; } = -1;


	public bool OverlayCustomSet { get; set; }

	public double OverlayHudScale { get; set; } = 1.0;


	public int OverlayMode { get; set; } = -1;

	// last non-off overlay mode (1 = in-game, 2 = always); remembered so the
	// Show/Hide toggle and hotkey restore the user's preferred mode across restarts
	public int OverlayLastOnMode { get; set; } = 1;


	public bool OverlayIntroSeen { get; set; }

	[JsonPropertyName("Rgb")]
	public RgbSettings Rgb { get; set; } = new RgbSettings();


	public uint OverlayHotkeyMod { get; set; } = 1u;


	public uint OverlayHotkeyVk { get; set; } = 79u;


	public int HotkeyDefaultsRev { get; set; }

	public uint OverlayEditHotkeyMod { get; set; } = 1u;


	public uint OverlayEditHotkeyVk { get; set; } = 80u;


	public uint ScreenshotHotkeyMod { get; set; } = 1u;


	public uint ScreenshotHotkeyVk { get; set; } = 74u;


	public bool AutoUpdateEnabled { get; set; } = true;


	public string LastNotifiedUpdateVersion { get; set; } = string.Empty;


	public string UpdateSeenVersion { get; set; } = string.Empty;


	public int UiWidth { get; set; }

	public int UiHeight { get; set; }

	public int? UiLeft { get; set; }

	public int? UiTop { get; set; }

	public int UiZoomPct { get; set; } = 100;


	public List<string> HiddenMenuItems { get; set; } = new List<string>();


	public string UiTheme { get; set; } = StoreEdition.Current.DefaultUiTheme;


	public string UiLanguage { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public bool UiLanguageAsked { get; set; }

	public bool UiLanguageStepShown { get; set; }

	public int PowerTariffToman { get; set; }

	public double PowerTariffRate { get; set; }

	[JsonIgnore]
	public double PowerTariffEffective
	{
		get
		{
			if (!(PowerTariffRate > 0.0))
			{
				return PowerTariffToman;
			}
			return PowerTariffRate;
		}
	}

	public List<WakeSchedule> WakeSchedules { get; set; } = new List<WakeSchedule>();


	public DateTime? WakeTestAtUtc { get; set; }

	public Dictionary<long, ProfileHwConfig> ProfileHwConfigs { get; set; } = new Dictionary<long, ProfileHwConfig>();


	public bool PingStabEnabled { get; set; }

	public double PingStabManualUpMbps { get; set; } = 3.0;


	public int AlertSustainSec { get; set; } = 10;


	public bool AlertGpuOn { get; set; }

	public bool AlertCpuOn { get; set; }

	public bool AlertRamOn { get; set; }

	public bool AlertGpuHotspotOn { get; set; }

	public bool AlertGpuVramOn { get; set; }

	public int AlertGpuHotspotC { get; set; } = 105;


	public int AlertGpuVramC { get; set; } = 100;


	public bool AlertWindowsNotifyOn { get; set; }

	public int AlertDefaultsV { get; set; }

	public List<DiskAlertRule> DiskAlerts { get; set; } = new List<DiskAlertRule>();


	public List<AlertLogItem> AlertLog { get; set; } = new List<AlertLogItem>();


	public Dictionary<string, string> AlertCooldownAt { get; set; } = new Dictionary<string, string>();


	public bool AlertsEnabled { get; set; } = true;


	public int AlertCpuWarnC { get; set; } = 90;


	public int AlertCpuCritC { get; set; } = 95;


	public int AlertGpuWarnC { get; set; } = 85;


	public int AlertGpuCritC { get; set; } = 90;


	public int AlertRamWarnPct { get; set; } = 90;


	public int AlertCooldownMin { get; set; } = 30;


	public int AlertDiskFreePct { get; set; } = 5;


	public bool FpsEnabled { get; set; }

	public bool GamingEnabled { get; set; }

	public long ActiveProfileId { get; set; }

	public bool GamingAutoSwitch { get; set; } = true;


	public List<LocalGamingProfile> GamingProfiles { get; set; } = new List<LocalGamingProfile>();


	public Dictionary<string, string> KnownAppPaths { get; set; } = new Dictionary<string, string>();


	public List<NetAppRecord> DiscoveredNetApps { get; set; } = new List<NetAppRecord>();


	public bool GameDetectManual { get; set; }

	public List<UserGameFolder> UserGames { get; set; } = new List<UserGameFolder>();


	internal static int MigratedContentOpacity(bool wholeWindow, int opacity, int current)
	{
		if (!wholeWindow)
		{
			return Math.Clamp(current, 0, 100);
		}
		return Math.Clamp(opacity, 0, 100);
	}

	public bool OverlayCustomPlaced()
	{
		return OverlayCustomPlacedFor(OverlayCustomSet, OverlayCustomX, OverlayCustomY);
	}

	internal static bool OverlayCustomPlacedFor(bool set, int x, int y)
	{
		if (!set && x == -1)
		{
			return y != -1;
		}
		return true;
	}

	public string OverlayEditHotkeyText()
	{
		List<string> list = new List<string>();
		if ((OverlayEditHotkeyMod & 2u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwB());
		}
		if ((OverlayEditHotkeyMod & (true ? 1u : 0u)) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwb());
		}
		if ((OverlayEditHotkeyMod & 4u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwC());
		}
		if ((OverlayEditHotkeyMod & 8u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwc());
		}
		list.Add(((Keys)OverlayEditHotkeyVk).ToString());
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), list);
	}

	public string OverlayHotkeyText()
	{
		List<string> list = new List<string>();
		if ((OverlayHotkeyMod & 2u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwB());
		}
		if ((OverlayHotkeyMod & (true ? 1u : 0u)) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwb());
		}
		if ((OverlayHotkeyMod & 4u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwC());
		}
		if ((OverlayHotkeyMod & 8u) != 0)
		{
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwc());
		}
		list.Add(((Keys)OverlayHotkeyVk).ToString());
		return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dep(), list);
	}
}
