using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using ONYX.App.Engine;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AgentSettingsService
{
	internal readonly record struct AdoptedFile(bool InProgress, bool InProgressMem, string RunSnapshot, int CoreAttemptKhz)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSy());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSZ());
			builder.Append(InProgress.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fSz());
			builder.Append(InProgressMem.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsA());
			builder.Append((object?)RunSnapshot);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsa());
			builder.Append(CoreAttemptKhz.ToString());
			return true;
		}
	}

	private readonly ISecretProtector _protector;

	private readonly string _dir;

	private readonly string _file;

	private volatile bool _writesHeldByLock;

	private bool _firstReadDone;

	private string? _rgbAtLockStart;

	private Dictionary<string, object?>? _tuneAtLockStart;

	private int _swapGeneration;

	private Dictionary<string, object?>? _runResultsAtSwapCore;

	private Dictionary<string, object?>? _runResultsAtSwapMem;

	private AdoptedFile _fileAtSwap = new AdoptedFile(InProgress: false, InProgressMem: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 0);

	private static DateTime _markerHeldLoggedUtc;

	private static readonly object _ioGate = new object();

	private static string _saveErrKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private static DateTime _saveErrLoggedUtc;

	public AgentSettings Settings { get; private set; } = new AgentSettings();


	internal bool WritesHeldByLock => _writesHeldByLock;

	public bool HadFileAtLoad { get; private set; }

	internal bool StartedFromDefaults { get; private set; }

	internal int SwapGeneration => Volatile.Read(ref _swapGeneration);

	internal AdoptedFile FileAtSwap => _fileAtSwap;

	public AgentSettingsService(ISecretProtector protector)
		: this(protector, MachineProfilePaths.Current.RoamingDirectory)
	{
	}

	internal AgentSettingsService(ISecretProtector protector, string dir)
	{
		_protector = protector;
		_dir = dir;
		_file = Path.Combine(_dir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwJ());
	}

	public void Load()
	{
		ReadIntoSession();
		bool flag = UiThemes.Sanitize(Settings);
		if (string.IsNullOrWhiteSpace(Settings.DeviceUuid))
		{
			Settings.DeviceUuid = StableDeviceUuid();
			if (!Save())
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMQ());
			}
		}
		EnsureDefaultProfile();
		if (!Settings.OverlayGraphLineMigrated)
		{
			Settings.OverlayGraphLineMigrated = true;
			Settings.OverlayGraphLine = true;
			flag = true;
		}
		if (!Settings.OverlayOpacitySplitMigrated)
		{
			Settings.OverlayOpacitySplitMigrated = true;
			Settings.OverlayContentOpacity = AgentSettings.MigratedContentOpacity(Settings.OverlayOpacityWholeWindow, Settings.OverlayOpacity, Settings.OverlayContentOpacity);
			flag = true;
		}
		flag |= AlertDefaults.ApplyOnce(Settings);
		if (flag)
		{
			Save();
		}
	}

	private void EnsureDefaultProfile()
	{
		List<LocalGamingProfile> gamingProfiles = Settings.GamingProfiles;
		bool flag = false;
		if (!gamingProfiles.Any((LocalGamingProfile p) => p.IsDefault))
		{
			gamingProfiles.Insert(0, new LocalGamingProfile
			{
				Id = 1L,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMq(),
				IsDefault = true
			});
			flag = true;
		}
		if (Settings.NetBlockCards.Count > 0)
		{
			LocalGamingProfile localGamingProfile = gamingProfiles.First((LocalGamingProfile p) => p.IsDefault);
			foreach (string netBlockCard in Settings.NetBlockCards)
			{
				if (!localGamingProfile.NetBlockCards.Contains(netBlockCard))
				{
					localGamingProfile.NetBlockCards.Add(netBlockCard);
				}
			}
			Settings.NetBlockCards = new List<string>();
			flag = true;
		}
		HashSet<long> hashSet = new HashSet<long>(gamingProfiles.Select((LocalGamingProfile p) => p.Id));
		long num = 2L;
		foreach (LocalGamingProfile item in gamingProfiles)
		{
			if (!item.IsDefault && item.Id > 9007199254740991L)
			{
				long id = item.Id;
				hashSet.Remove(id);
				for (; hashSet.Contains(num); num++)
				{
				}
				item.Id = num;
				hashSet.Add(num);
				if (Settings.ActiveProfileId == id)
				{
					Settings.ActiveProfileId = num;
				}
				flag = true;
			}
		}
		if (Settings.ActiveProfileId <= 0 || gamingProfiles.All((LocalGamingProfile p) => p.Id != Settings.ActiveProfileId))
		{
			Settings.ActiveProfileId = gamingProfiles.First((LocalGamingProfile p) => p.IsDefault).Id;
			flag = true;
		}
		if (flag)
		{
			Save();
		}
	}

	internal static AgentSettings? ReadFile(string file)
	{
		bool lockedRead;
		return ReadFile(file, out lockedRead);
	}

	internal static AgentSettings? ReadFile(string file, out bool lockedRead, bool logLock = true)
	{
		bool defaulted;
		return ReadFile(file, out lockedRead, out defaulted, logLock);
	}

	internal static AgentSettings? ReadFile(string file, out bool lockedRead, out bool defaulted, bool logLock = true)
	{
		lockedRead = false;
		defaulted = false;
		string text = null;
		try
		{
			if (!File.Exists(file))
			{
				return null;
			}
			text = File.ReadAllText(file);
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
			return JsonSerializer.Deserialize<AgentSettings>(text, options) ?? new AgentSettings();
		}
		catch (Exception ex) when (ex is JsonException || DurableFile.IsContentCorruption(ex, text))
		{
			string value;
			try
			{
				string text2 = DurableFile.SetAside(file);
				value = ((text2 != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMr() + Path.GetFileName(text2)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMR());
			}
			catch (Exception ex2)
			{
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMS() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMs();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMT());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMt());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMU());
			defaulted = true;
			return new AgentSettings();
		}
		catch (Exception ex3)
		{
			bool flag = ((ex3 is IOException || ex3 is UnauthorizedAccessException) ? true : false);
			lockedRead = flag;
			defaulted = true;
			if (logLock)
			{
				LogService.Warn(lockedRead ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMu() + ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMv()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMu() + ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMV()));
			}
			return new AgentSettings();
		}
	}

	internal void ReadIntoSession()
	{
		if (!_firstReadDone)
		{
			HadFileAtLoad = File.Exists(_file);
			_firstReadDone = true;
		}
		bool lockedRead;
		bool defaulted;
		AgentSettings agentSettings = ReadFile(_file, out lockedRead, out defaulted);
		_writesHeldByLock = lockedRead;
		StartedFromDefaults = defaulted;
		if (agentSettings != null)
		{
			AgentSettings settings = agentSettings;
			Settings = settings;
		}
		_tuneAtLockStart = (lockedRead ? AgentSettingsProjection.CaptureTuneState(Settings) : null);
		_rgbAtLockStart = (lockedRead ? RgbFingerprint(Settings.Rgb) : null);
	}

	internal static string RgbFingerprint(RgbSettings? rgb)
	{
		return JsonSerializer.Serialize(rgb ?? new RgbSettings());
	}

	internal static bool CarryRgbState(AgentSettings session, AgentSettings adopted, string? rgbAtLock)
	{
		if (rgbAtLock == null)
		{
			return false;
		}
		if (string.Equals(RgbFingerprint(session.Rgb), rgbAtLock, StringComparison.Ordinal))
		{
			return false;
		}
		adopted.Rgb = session.Rgb ?? new RgbSettings();
		return true;
	}

	internal Dictionary<string, object?>? RunResultsAtSwap(bool mem)
	{
		if (!mem)
		{
			return _runResultsAtSwapCore;
		}
		return _runResultsAtSwapMem;
	}

	private bool LockHoldReleased()
	{
		bool lockedRead;
		AgentSettings agentSettings = ReadFile(_file, out lockedRead, logLock: false);
		if (lockedRead)
		{
			return false;
		}
		string[] array = Array.Empty<string>();
		if (agentSettings != null)
		{
			AgentSettings agentSettings2 = agentSettings;
			if (string.IsNullOrWhiteSpace(agentSettings2.DeviceUuid))
			{
				agentSettings2.DeviceUuid = Settings.DeviceUuid;
			}
			string uiLanguage = agentSettings2.UiLanguage;
			if (!(uiLanguage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm()) && !(uiLanguage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()))
			{
				agentSettings2.UiLanguage = Settings.UiLanguage;
				agentSettings2.UiLanguageAsked = Settings.UiLanguageAsked;
				agentSettings2.UiLanguageStepShown = Settings.UiLanguageStepShown;
			}
			bool num = CarryRgbState(Settings, agentSettings2, _rgbAtLockStart);
			_fileAtSwap = new AdoptedFile(agentSettings2.GpuTuneInProgress, agentSettings2.GpuTuneInProgressMem, agentSettings2.GpuTuneRunSnapshot, agentSettings2.GpuTuneCoreAttemptKhz);
			_runResultsAtSwapCore = AgentSettingsProjection.CaptureRunResults(agentSettings2, mem: false);
			_runResultsAtSwapMem = AgentSettingsProjection.CaptureRunResults(agentSettings2, mem: true);
			Dictionary<string, object> tuneAtLockStart = _tuneAtLockStart;
			array = ((tuneAtLockStart != null) ? AgentSettingsProjection.CarryChangedTuneState(Settings, agentSettings2, tuneAtLockStart) : Array.Empty<string>());
			Settings = agentSettings2;
			Interlocked.Increment(ref _swapGeneration);
			if (num)
			{
				array = array.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMW()).ToArray();
			}
		}
		_tuneAtLockStart = null;
		_rgbAtLockStart = null;
		_writesHeldByLock = false;
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMw();
		string text2;
		if (array.Length == 0)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMX();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMx());
			defaultInterpolatedStringHandler.AppendFormatted(array.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMY());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), array));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Info(text + text2);
		return true;
	}

	private void ReclaimForDurableWrite()
	{
		for (int i = 0; i < 3; i++)
		{
			if (LockHoldReleased())
			{
				return;
			}
			Thread.Sleep(40 * (i + 1));
		}
		if (!LockHoldReleased())
		{
			DateTime utcNow = DateTime.UtcNow;
			if (!((utcNow - _markerHeldLoggedUtc).TotalMinutes < 5.0))
			{
				_markerHeldLoggedUtc = utcNow;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMy());
			}
		}
	}

	public bool Save(bool durable = false)
	{
		bool durable2 = durable || RuntimeStatus.TuneRunning;
		lock (_ioGate)
		{
			if (_writesHeldByLock && durable)
			{
				ReclaimForDurableWrite();
			}
			if (_writesHeldByLock && !LockHoldReleased())
			{
				return false;
			}
			try
			{
				Directory.CreateDirectory(_dir);
				JsonSerializerOptions options = new JsonSerializerOptions
				{
					WriteIndented = true
				};
				string json = JsonSerializer.Serialize(Settings, options);
				WriteAtomicWithRepair(_file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iU(), json, _file, durable2);
				return true;
			}
			catch (Exception ex)
			{
				string name = ex.GetType().Name;
				DateTime utcNow = DateTime.UtcNow;
				if (name != _saveErrKind || (utcNow - _saveErrLoggedUtc).TotalMinutes >= 5.0)
				{
					_saveErrKind = name;
					_saveErrLoggedUtc = utcNow;
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMz(), ex);
				}
				return false;
			}
		}
	}

	private static void WriteAtomicWithRepair(string tmp, string json, string file, bool durable)
	{
		Exception ex = null;
		for (int i = 0; i < 3; i++)
		{
			try
			{
				ClearReadOnly(tmp);
				ClearReadOnly(file);
				DurableFile.WriteAllText(file, json, durable);
				return;
			}
			catch (Exception ex2)
			{
				ex = ex2;
				Thread.Sleep(40 * (i + 1));
			}
		}
		try
		{
			ClearReadOnly(file);
			using (FileStream fileStream = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(json);
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmA() + ex?.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dma());
			try
			{
				if (File.Exists(tmp))
				{
					File.Delete(tmp);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmB());
			defaultInterpolatedStringHandler.AppendFormatted(ex?.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmC());
			defaultInterpolatedStringHandler.AppendFormatted(ex3.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			throw new IOException(defaultInterpolatedStringHandler.ToStringAndClear(), ex3);
		}
	}

	public bool ResetToDefaults()
	{
		string deviceUuid = Settings.DeviceUuid;
		string uiLanguage = Settings.UiLanguage;
		bool uiLanguageAsked = Settings.UiLanguageAsked;
		bool uiLanguageStepShown = Settings.UiLanguageStepShown;
		bool flag = uiLanguageAsked;
		string text = uiLanguage;
		try
		{
			string path = _file + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmc();
			File.WriteAllBytes(path, new byte[1] { 80 });
			File.Delete(path);
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmD(), ex);
			return false;
		}
		try
		{
			ClearReadOnly(_file);
			if (File.Exists(_file))
			{
				File.Delete(_file);
			}
		}
		catch (Exception ex2)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmd(), ex2);
			return false;
		}
		Settings = new AgentSettings();
		_rgbAtLockStart = null;
		if (!string.IsNullOrWhiteSpace(deviceUuid))
		{
			Settings.DeviceUuid = deviceUuid;
		}
		AgentSettings settings = Settings;
		AgentSettings settings2 = Settings;
		AgentSettings settings3 = Settings;
		string uiLanguage2 = text;
		bool uiLanguageAsked2 = flag;
		bool uiLanguageStepShown2 = uiLanguageStepShown;
		settings.UiLanguage = uiLanguage2;
		settings2.UiLanguageAsked = uiLanguageAsked2;
		settings3.UiLanguageStepShown = uiLanguageStepShown2;
		Load();
		return Save();
	}

	private static string StableDeviceUuid()
	{
		return PhysicalMachineIdentity.Current.DeviceUuid;
	}

	private static void ClearReadOnly(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				FileAttributes attributes = File.GetAttributes(path);
				if ((attributes & FileAttributes.ReadOnly) != 0)
				{
					File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
				}
			}
		}
		catch
		{
		}
	}

	public void SetPaired(long telegramId, string rawDeviceToken)
	{
		Settings.TelegramId = telegramId;
		Settings.DeviceTokenProtected = _protector.Protect(rawDeviceToken);
		Settings.IsPaired = true;
		Settings.SpecsSubmitted = false;
		Save();
	}

	public void SetSpecsSubmitted(bool submitted)
	{
		Settings.SpecsSubmitted = submitted;
		Save();
	}

	public string GetDeviceToken()
	{
		if (!_protector.TryUnprotect(Settings.DeviceTokenProtected, out var plainText))
		{
			return string.Empty;
		}
		return plainText;
	}

	public void MarkConnected()
	{
		Settings.LastSuccessfulConnectionUtc = UtcStamp.Format(DateTime.UtcNow);
		Save();
	}

	public void MarkTelegramContact()
	{
		LegState.MarkTelegramContact();
	}

	public void ClearPairing()
	{
		Settings.TelegramId = 0L;
		Settings.DeviceTokenProtected = string.Empty;
		Settings.IsPaired = false;
		Settings.SpecsSubmitted = false;
		LegState.ClearTelegramContact();
		Save();
	}

	public void ClearAccount()
	{
		Settings.LastSuccessfulConnectionUtc = string.Empty;
		LegState.ClearAccount();
		Save();
	}
}
