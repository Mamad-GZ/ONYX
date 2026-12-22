using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CSharp.RuntimeBinder;
using ONYX.App.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class NetworkEnforcementService : IDisposable
{
	private sealed record FwRuleInfo(string Name, string AppPath, int Action, int Direction, bool Enabled)
	{
		public bool IsOurs => Name.StartsWith(RulePrefix, StringComparison.OrdinalIgnoreCase);

		public bool IsBlock => Action == 0;

		public string DirText
		{
			get
			{
				if (Direction != 2)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eeC();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddz();
			}
		}

		public string ActionText
		{
			get
			{
				if (Action != 0)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHl();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHM();
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHm());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBa());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHN());
			builder.Append((object?)AppPath);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.faH());
			builder.Append(Action.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lu());
			builder.Append(Direction.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
			builder.Append(Enabled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHn());
			builder.Append(IsOurs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHO());
			builder.Append(IsBlock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHo());
			builder.Append((object?)DirText);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHP());
			builder.Append((object?)ActionText);
			return true;
		}
	}

	[CompilerGenerated]
	private static class _003C_003Eo__69
	{
		public static CallSite<Func<CallSite, object, string, object>> _003C_003Ep__0;

		public static CallSite<Func<CallSite, object, string, object>> _003C_003Ep__1;

		public static CallSite<Func<CallSite, object, string, object>> _003C_003Ep__2;

		public static CallSite<Func<CallSite, object, int, object>> _003C_003Ep__3;

		public static CallSite<Func<CallSite, object, int, object>> _003C_003Ep__4;

		public static CallSite<Func<CallSite, object, bool, object>> _003C_003Ep__5;

		public static CallSite<Func<CallSite, object, int, object>> _003C_003Ep__6;

		public static CallSite<Func<CallSite, object, string, object>> _003C_003Ep__7;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__8;

		public static CallSite<Action<CallSite, object, object>> _003C_003Ep__9;
	}

	[CompilerGenerated]
	private static class _003C_003Eo__70
	{
		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__0;

		public static CallSite<Action<CallSite, object, string>> _003C_003Ep__1;
	}

	[CompilerGenerated]
	private static class _003C_003Eo__71
	{
		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__0;

		public static CallSite<Func<CallSite, object, string>> _003C_003Ep__1;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__2;

		public static CallSite<Func<CallSite, object, IEnumerable>> _003C_003Ep__3;
	}

	[CompilerGenerated]
	private static class _003C_003Eo__74
	{
		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__0;

		public static CallSite<Func<CallSite, object, string>> _003C_003Ep__1;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__2;

		public static CallSite<Func<CallSite, object, string>> _003C_003Ep__3;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__4;

		public static CallSite<Func<CallSite, object, int>> _003C_003Ep__5;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__6;

		public static CallSite<Func<CallSite, object, int>> _003C_003Ep__7;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__8;

		public static CallSite<Func<CallSite, object, bool>> _003C_003Ep__9;

		public static CallSite<Func<CallSite, object, object>> _003C_003Ep__10;

		public static CallSite<Func<CallSite, object, IEnumerable>> _003C_003Ep__11;
	}

	private const int MaxRules = 200;

	private const int NET_FW_ACTION_BLOCK = 0;

	private const int NET_FW_RULE_DIR_OUT = 2;

	private readonly AgentSettingsService _settings;

	private readonly ServerApiClient _api;

	private readonly object _lock = new object();

	private string _lastPendingSig = string.Empty;

	private readonly DiagnosticStateGate<string> _supportStateLog = new DiagnosticStateGate<string>();

	private readonly DiagnosticStateGate<string> _supportResolutionLog = new DiagnosticStateGate<string>();

	private readonly Dictionary<string, string> _applied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, (int Fails, int Skip)> _addFail = new Dictionary<string, (int, int)>(StringComparer.OrdinalIgnoreCase);

	private const int MaxFailSkip = 15;

	private bool? _capability;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private EnforcementMode? _lastMode;

	private bool _helperAvailableCached;

	private string _lastError = string.Empty;

	private int _lastReportedCapability = -1;

	private long _lastReportedSessionId;

	private int _lastReportedCount = -1;


	private static readonly TimeSpan ShutdownHelperBudget = TimeSpan.FromSeconds(3.0);

	private bool _shutdownRestoreDone;

	private static readonly HashSet<string> CriticalNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebe(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BYX(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cW(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebm()
	};

	private static string RulePrefix => InstallationIdentity.Current.FirewallPrefix;

	private static string ProbeRuleName => RulePrefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU();


	public bool CapabilityAvailable
	{
		get
		{
			EnforcementMode? lastMode = _lastMode;
			if (lastMode.HasValue)
			{
				return lastMode.GetValueOrDefault() != EnforcementMode.Unavailable;
			}
			bool? capability = _capability;
			if (capability.HasValue)
			{
				return capability.GetValueOrDefault();
			}
			_capability = ProbeCapability();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaO());
			defaultInterpolatedStringHandler.AppendFormatted(_capability);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return _capability.Value;
		}
	}

	public bool HelperAvailableCached => _helperAvailableCached;

	public bool? ResolvedCapability
	{
		get
		{
			EnforcementMode? lastMode = _lastMode;
			if (lastMode.HasValue)
			{
				return lastMode.GetValueOrDefault() != EnforcementMode.Unavailable;
			}
			return null;
		}
	}

	public int AppliedCount
	{
		get
		{
			lock (_lock)
			{
				return _applied.Count;
			}
		}
	}

	public event Action<string>? Notify;

	private static string KeyExeOf(string appKey)
	{
		int num = appKey.IndexOf('|');
		if (num <= 0)
		{
			return appKey;
		}
		return appKey.Substring(0, num);
	}

	public NetworkEnforcementService(AgentSettingsService settings, ServerApiClient api)
	{
		_settings = settings;
		_api = api;
	}

	public static bool IsAppElevated()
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

	private async Task<EnforcementMode> ResolveModeAsync(bool forceRefresh = false)
	{
		await _helper.EnsureServiceRunningAsync();
		EnforcementMode mode;
		if (_helperAvailableCached = await _helper.IsAvailableAsync(forceRefresh))
		{
			mode = EnforcementMode.Helper;
		}
		else
		{
			_capability.GetValueOrDefault();
			if (!_capability.HasValue)
			{
				bool value = ProbeCapability();
				_capability = value;
			}
			mode = (_capability.GetValueOrDefault() ? EnforcementMode.Direct : EnforcementMode.Unavailable);
			if (mode == EnforcementMode.Unavailable)
			{
				_lastError = _helper.LastError;
			}
		}
		if (_lastMode != mode)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHv());
			defaultInterpolatedStringHandler.AppendFormatted(mode);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((mode == EnforcementMode.Helper) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHW() + _helper.HelperVersion + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : string.Empty));
		}
		_lastMode = mode;
		int capNow = ((mode != EnforcementMode.Unavailable) ? 1 : 0);
		bool flag = capNow != _lastReportedCapability;
		if (flag)
		{
			flag = await ReportAsync(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHw(), (capNow == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cdy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), AppliedCount, 0);
		}
		if (flag)
		{
			_lastReportedCapability = capNow;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(51, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHX());
			defaultInterpolatedStringHandler2.AppendFormatted(capNow);
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		return mode;
	}

	public Task RefreshCapabilityAsync()
	{
		return ResolveModeAsync();
	}

	public static bool ShouldEnforce(bool gamingEnabled, bool capable, bool inGame, bool alwaysOn)
	{
		if (gamingEnabled && capable)
		{
			return inGame || alwaysOn;
		}
		return false;
	}

	public static bool ShouldBlock(string appKey, ICollection<string> blockedKeys, bool isMicrosoft, bool msAuto)
	{
		if (!blockedKeys.Contains(appKey))
		{
			return msAuto && isMicrosoft;
		}
		return true;
	}

	public async Task SyncAsync(long sessionId, GamingStateDto? gaming, IReadOnlyList<(string AppKey, string Path, bool IsMicrosoft)> discoveredApps, IReadOnlyCollection<string> gameExeNames)
	{
		if (RuntimeStatus.BenchmarkRunning)
		{
			return;
		}
		bool enabled = gaming != null && gaming.Enabled == 1;
		string scope = (gaming?.EnforcementScope ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV()).Trim();
		bool alwaysOn = enabled && scope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI();
		bool inGame = sessionId > 0;
		EnforcementMode mode = await ResolveModeAsync();
		bool num = ShouldEnforce(enabled, mode != EnforcementMode.Unavailable, inGame, alwaysOn);
		int valueOrDefault = (gaming?.BlockedKeys?.Count).GetValueOrDefault();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (valueOrDefault > 0)
		{
			string value = SupportTicketDiagnostics.NetworkBlockReason(enabled, mode != EnforcementMode.Unavailable, inGame, alwaysOn);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uK());
			defaultInterpolatedStringHandler.AppendFormatted(mode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhW());
			defaultInterpolatedStringHandler.AppendFormatted(scope);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpR());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghw());
			defaultInterpolatedStringHandler.AppendFormatted(AppliedCount);
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (_supportStateLog.Changed(text, Environment.TickCount64))
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhX() + text);
			}
		}
		if (!num)
		{
			if (AppliedCount > 0)
			{
				await RestoreAllAsync(inGame ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghx());
			}
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(gaming.BlockedKeys ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
		bool msAuto = gaming.MsAutoBlock == 1;
		Dictionary<string, string> desired = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int num2 = 0;
		foreach (var (text2, text3, isMicrosoft) in discoveredApps)
		{
			if (!ShouldBlock(text2, hashSet, isMicrosoft, msAuto))
			{
				continue;
			}
			if (string.IsNullOrEmpty(text3))
			{
				num2++;
				continue;
			}
			if (IsNeverBlock(text3, gameExeNames))
			{
				hashSet3.Add(text2);
				continue;
			}
			hashSet2.Add(text2);
			if (desired.Count < 200)
			{
				desired[RuleNameFor(text2)] = text3;
			}
		}
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in hashSet)
		{
			if (!hashSet2.Contains(item) && !hashSet3.Contains(item))
			{
				sortedSet.Add(item);
			}
		}
		string text4 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), sortedSet);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhY());
		defaultInterpolatedStringHandler.AppendFormatted(hashSet.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxI());
		defaultInterpolatedStringHandler.AppendFormatted(hashSet2.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghy());
		defaultInterpolatedStringHandler.AppendFormatted(hashSet3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhZ());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVb());
		defaultInterpolatedStringHandler.AppendFormatted(sortedSet.Count);
		string text5 = defaultInterpolatedStringHandler.ToStringAndClear();
		if (hashSet.Count > 0 && _supportResolutionLog.Changed(text5, Environment.TickCount64))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghz() + text5);
		}
		if (!string.Equals(text4, _lastPendingSig, StringComparison.Ordinal))
		{
			_lastPendingSig = text4;
			if (sortedSet.Count > 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIA());
				defaultInterpolatedStringHandler.AppendFormatted(sortedSet.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIa());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIB() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), sortedSet.Select(KeyExeOf)));
			}
		}
		List<string> toRemove;
		List<KeyValuePair<string, string>> toAdd;
		lock (_lock)
		{
			toRemove = _applied.Keys.Where((string k) => !desired.ContainsKey(k)).ToList();
			toAdd = desired.Where((KeyValuePair<string, string> kv) => !_applied.ContainsKey(kv.Key)).ToList();
		}
		foreach (string name2 in toRemove)
		{
			if (await RemoveRuleViaModeAsync(mode, name2))
			{
				lock (_lock)
				{
					_applied.Remove(name2);
				}
			}
		}
		lock (_lock)
		{
			foreach (string item2 in _addFail.Keys.Where((string k) => !desired.ContainsKey(k)).ToList())
			{
				_addFail.Remove(item2);
			}
		}
		int addedOk = 0;
		int addedFail = 0;
		int addedSkipped = 0;
		foreach (var (name2, path) in toAdd)
		{
			lock (_lock)
			{
				if (_addFail.TryGetValue(name2, out (int, int) value2) && value2.Item2 > 0)
				{
					_addFail[name2] = (value2.Item1, value2.Item2 - 1);
					addedSkipped++;
					continue;
				}
			}
			if (path.Length > 0 && !File.Exists(path))
			{
				bool flag2 = false;
				lock (_lock)
				{
					flag2 = !_addFail.ContainsKey(name2);
					_addFail[name2] = (15, 15);
				}
				if (flag2)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIb() + Path.GetFileName(path) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIC());
				}
				addedSkipped++;
				continue;
			}
			if (await AddRuleViaModeAsync(mode, name2, path))
			{
				lock (_lock)
				{
					_applied[name2] = path;
					_addFail.Remove(name2);
				}
				addedOk++;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIc() + Path.GetFileName(path));
				continue;
			}
			addedFail++;
			lock (_lock)
			{
				int num3;
				if (_addFail.TryGetValue(name2, out (int, int) value3))
				{
					(num3, _) = value3;
				}
				else
				{
					num3 = 0;
				}
				int num4 = num3 + 1;
				int num5 = Math.Min(15, 1 << Math.Min(num4 - 1, 10));
				_addFail[name2] = (num4, num5);
				if (num4 == 1)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(103, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GID());
					defaultInterpolatedStringHandler.AppendFormatted(name2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GId());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIE());
					defaultInterpolatedStringHandler.AppendFormatted(num5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIe());
					defaultInterpolatedStringHandler.AppendFormatted(15);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIF());
					defaultInterpolatedStringHandler.AppendFormatted(300);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		if (addedOk > 0 || addedFail > 0 || toRemove.Count > 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIf());
			defaultInterpolatedStringHandler.AppendFormatted(mode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhW());
			defaultInterpolatedStringHandler.AppendFormatted(scope);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIG());
			defaultInterpolatedStringHandler.AppendFormatted(inGame);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIg());
			defaultInterpolatedStringHandler.AppendFormatted(addedOk);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPO());
			defaultInterpolatedStringHandler.AppendFormatted(addedFail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIH());
			defaultInterpolatedStringHandler.AppendFormatted(addedSkipped);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cJR());
			defaultInterpolatedStringHandler.AppendFormatted(toRemove.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghw());
			defaultInterpolatedStringHandler.AppendFormatted(AppliedCount);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		int msBlockedCount = CountMicrosoftBlocked(discoveredApps);
		if (sessionId != _lastReportedSessionId || AppliedCount != _lastReportedCount)
		{
			_lastReportedSessionId = sessionId;
			_lastReportedCount = AppliedCount;
			await ReportAsync(sessionId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dsy(), string.Empty, AppliedCount, msBlockedCount);
		}
	}

	private int CountMicrosoftBlocked(IReadOnlyList<(string AppKey, string Path, bool IsMicrosoft)> apps)
	{
		lock (_lock)
		{
			HashSet<string> appliedPaths = new HashSet<string>(_applied.Values, StringComparer.OrdinalIgnoreCase);
			return apps.Count(((string AppKey, string Path, bool IsMicrosoft) a) => a.IsMicrosoft && a.Path.Length > 0 && appliedPaths.Contains(a.Path));
		}
	}

	private async Task<bool> AddRuleViaModeAsync(EnforcementMode mode, string name, string path)
	{
		switch (mode)
		{
		case EnforcementMode.Helper:
		{
			bool num = await _helper.AddBlockRuleAsync(name, path);
			if (num)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHp() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			}
			return num;
		}
		case EnforcementMode.Direct:
			return TryAddBlockRule(name, path);
		default:
			return false;
		}
	}

	private async Task<bool> RemoveRuleViaModeAsync(EnforcementMode mode, string name)
	{
		return mode switch
		{
			EnforcementMode.Helper => await _helper.RemoveRuleAsync(name), 
			EnforcementMode.Direct => TryRemoveRule(name), 
			_ => false, 
		};
	}

	private async Task<int> RemoveAllViaModeAsync(bool enumerateSystem)
	{
		EnforcementMode enforcementMode = await ResolveModeAsync();
		if (enforcementMode == EnforcementMode.Unavailable)
		{
			int count;
			lock (_lock)
			{
				count = _applied.Count;
			}
			if (count > 0 || enumerateSystem)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(103, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHT());
				defaultInterpolatedStringHandler.AppendFormatted(count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHt());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return 0;
		}
		int removed = 0;
		bool allGone = false;
		try
		{
			if (enforcementMode != 0)
			{
				removed = RemoveAllInternal(enumerateSystem);
				return removed;
			}
			if (enumerateSystem)
			{
				int num = await _helper.RestoreAllAsync();
				removed = Math.Max(0, num);
				allGone = num >= 0;
			}
			else
			{
				List<string> list;
				lock (_lock)
				{
					list = _applied.Keys.ToList();
				}
				int failed = 0;
				foreach (string item in list)
				{
					if (await _helper.RemoveRuleAsync(item))
					{
						removed++;
					}
					else
					{
						failed++;
					}
				}
				allGone = failed == 0;
			}
		}
		finally
		{
			if (allGone)
			{
				lock (_lock)
				{
					_applied.Clear();
				}
			}
			else
			{
				int count2;
				lock (_lock)
				{
					count2 = _applied.Count;
				}
				if (count2 > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(73, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHU());
					defaultInterpolatedStringHandler2.AppendFormatted(count2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHu());
					LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHV());
				}
			}
		}
		return removed;
	}

	public async Task RestoreAllAsync(string reason)
	{
		int tracked;
		lock (_lock)
		{
			tracked = _applied.Count;
		}
		int val = await RemoveAllViaModeAsync(enumerateSystem: false);
		_lastReportedCount = 0;
		if (tracked > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHx());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Max(val, 0));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(tracked);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHY());
			defaultInterpolatedStringHandler.AppendFormatted(reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			await ReportAsync(_lastReportedSessionId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHR(), reason, 0, 0);
		}
	}

	public async Task<PowerActionResult> EmergencyRestoreAsync(string reason)
	{
		_ = 1;
		try
		{
			int value = await RemoveAllViaModeAsync(enumerateSystem: true);
			_lastReportedCount = 0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHQ());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHq());
			defaultInterpolatedStringHandler.AppendFormatted(reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			await ReportAsync(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHR(), reason, 0, 0);
			return new PowerActionResult(Ok: true, InProgress: false, string.Empty, string.Empty);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHr(), ex);
			return new PowerActionResult(Ok: false, InProgress: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHS(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHs());
		}
	}

	public async Task StartupSweepAsync()
	{
		_ = 1;
		try
		{
			int num = await RemoveAllViaModeAsync(enumerateSystem: true);
			if (num > 0)
			{
				string value = RunMarkerService.Previous switch
				{
					RunMarkerService.PreviousOutcome.Died => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUj(), 
					RunMarkerService.PreviousOutcome.WindowsShutdown => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUK(), 
					RunMarkerService.PreviousOutcome.Upgraded => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUk(), 
					RunMarkerService.PreviousOutcome.IntentionalRestart => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUL(), 
					_ => string.Empty, 
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ght());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhU());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				await ReportAsync(0L, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghu(), 0, 0);
				this.Notify?.Invoke(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhV());
			}
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghv(), ex);
		}
	}

	public void ShutdownRestore()
	{
		if (_lastMode != EnforcementMode.Helper)
		{
			lock (_lock)
			{
				if (_applied.Count == 0)
				{
					_shutdownRestoreDone = true;
					return;
				}
			}
		}
		int num = 0;
		bool flag = false;
		try
		{
			if (_lastMode == EnforcementMode.Helper || _helperAvailableCached)
			{
				Task<int> task = _helper.RestoreAllAsync();
				if (task.Wait(ShutdownHelperBudget))
				{
					flag = task.Result >= 0;
					num = Math.Max(0, task.Result);
					if (flag)
					{
						lock (_lock)
						{
							_applied.Clear();
						}
					}
				}
				else
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eao());
				}
			}
		}
		catch
		{
		}
		if (!flag)
		{
			try
			{
				num += RemoveAllInternal(enumerateSystem: false);
			}
			catch
			{
			}
		}
		_shutdownRestoreDone = true;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaP());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eap());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
		defaultInterpolatedStringHandler.AppendFormatted(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dTX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaQ());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private int RemoveAllInternal(bool enumerateSystem)
	{
		int num = 0;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		try
		{
			if (enumerateSystem)
			{
				list = ListRuleNamesByPrefix();
			}
			else
			{
				lock (_lock)
				{
					list = _applied.Keys.ToList();
				}
			}
			foreach (string item in list)
			{
				if (TryRemoveRule(item))
				{
					num++;
					list2.Add(item);
				}
			}
			return num;
		}
		finally
		{
			lock (_lock)
			{
				if (enumerateSystem)
				{
					HashSet<string> seen = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
					foreach (string item2 in _applied.Keys.Where((string k) => !seen.Contains(k)).ToList())
					{
						_applied.Remove(item2);
					}
				}
				foreach (string item3 in list2)
				{
					_applied.Remove(item3);
				}
			}
		}
	}

	public bool IsNeverBlock(string path, IReadOnlyCollection<string> gameExeNames)
	{
		try
		{
			string fileName = Path.GetFileName(path);
			if (string.IsNullOrEmpty(fileName))
			{
				return true;
			}
			string a = GameTrackerService.NormalizeExe(fileName);
			foreach (string gameExeName in gameExeNames)
			{
				if (string.Equals(a, GameTrackerService.NormalizeExe(gameExeName), StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			if (GameTrackerService.IsAntiCheatExe(fileName))
			{
				return true;
			}
			string processPath = Environment.ProcessPath;
			if (!string.IsNullOrEmpty(processPath) && string.Equals(Path.GetFullPath(path), Path.GetFullPath(processPath), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (fileName.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (CriticalNames.Contains(fileName))
			{
				return true;
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
			if (folderPath.Length > 0)
			{
				string fullPath = Path.GetFullPath(path);
				if (fullPath.StartsWith(Path.Combine(folderPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaq()), StringComparison.OrdinalIgnoreCase) || fullPath.StartsWith(Path.Combine(folderPath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaR()), StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			if (fileName.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ear(), StringComparison.OrdinalIgnoreCase) || fileName.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaS(), StringComparison.OrdinalIgnoreCase) || fileName.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eas(), StringComparison.OrdinalIgnoreCase) || fileName.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaT(), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static string RuleNameFor(string appKey)
	{
		StringBuilder stringBuilder = new StringBuilder(appKey.Length);
		foreach (char c in appKey)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				flag = ((c == '-' || c == '.' || c == '_') ? true : false);
			}
			stringBuilder.Append(flag ? c : '_');
		}
		string text = stringBuilder.ToString();
		if (text.Length > 80)
		{
			text = text.Substring(0, 80);
		}
		string text2 = ShortHash(appKey);
		return RulePrefix + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + text2;
	}

	private static string ShortHash(string value)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).Substring(0, 8).ToLowerInvariant();
	}

	private bool ProbeCapability()
	{
		try
		{
			string text = Environment.ProcessPath ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eat();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaU() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			if (!TryAddBlockRule(ProbeRuleName, text, enabled: false))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eau());
				return false;
			}
			TryRemoveRule(ProbeRuleName);
			return true;
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaV());
			defaultInterpolatedStringHandler.AppendFormatted((uint)ex.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
	}

	public async Task<(bool Ok, string Report)> SelfTestAsync()
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHy());
		sb.AppendLine();
		await _helper.EnsureServiceRunningAsync(force: true);
		HelperServiceState svcState = _helper.GetServiceState();
		NetworkHelperClient.HelperResponse helperResponse = await _helper.GetStatusAsync(verbose: true);
		bool pipeAvailable = helperResponse != null;
		bool helperFirewall = (_helperAvailableCached = helperResponse != null && helperResponse.Ok && helperResponse.FirewallAccess);
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHZ());
		if (helperFirewall)
		{
			StringBuilder stringBuilder = sb;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHz());
			handler.AppendFormatted(helperResponse.HelperVersion);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			stringBuilder.AppendLine(ref handler);
		}
		else if (pipeAvailable)
		{
			sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhA() + (string.IsNullOrEmpty(helperResponse.Error) ? string.Empty : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + helperResponse.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())));
		}
		else
		{
			switch (svcState)
			{
			case HelperServiceState.Running:
			{
				sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gha());
				StringBuilder stringBuilder2 = sb;
				StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(51, 1, stringBuilder2);
				handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhB());
				handler2.AppendFormatted(StoreEdition.DataFolder);
				handler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghb());
				stringBuilder2.AppendLine(ref handler2);
				break;
			}
			case HelperServiceState.NotRunning:
				sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhC());
				break;
			default:
				sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghc());
				break;
			}
		}
		sb.AppendLine();
		bool elevated = IsAppElevated();
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhD());
		sb.AppendLine(elevated ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghd());
		sb.AppendLine();
		EnforcementMode mode = await ResolveModeAsync(forceRefresh: true);
		bool flag = mode switch
		{
			EnforcementMode.Helper => helperFirewall, 
			EnforcementMode.Direct => await Task.Run(() => ProbeCapability()), 
			_ => false, 
		};
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghe());
		sb.AppendLine(flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePA());
		sb.AppendLine();
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghf());
		sb.AppendLine(mode switch
		{
			EnforcementMode.Helper => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhG(), 
			EnforcementMode.Direct => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghg(), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), 
		});
		sb.AppendLine();
		bool flag2 = flag && mode != EnforcementMode.Unavailable;
		sb.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhH());
		if (flag2)
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghh());
		}
		else if (svcState == HelperServiceState.Running && !pipeAvailable)
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhI());
		}
		else if (svcState == HelperServiceState.NotRunning)
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghi());
		}
		else
		{
			sb.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhJ());
		}
		string item = sb.ToString();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 7);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghj());
		defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhK());
		defaultInterpolatedStringHandler.AppendFormatted(mode);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghk());
		defaultInterpolatedStringHandler.AppendFormatted(svcState != HelperServiceState.NotInstalled);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhL());
		defaultInterpolatedStringHandler.AppendFormatted(svcState == HelperServiceState.Running);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghl());
		defaultInterpolatedStringHandler.AppendFormatted(pipeAvailable);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhM());
		defaultInterpolatedStringHandler.AppendFormatted(helperFirewall);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBJ());
		defaultInterpolatedStringHandler.AppendFormatted(elevated);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return (Ok: flag2, Report: item);
	}

	internal async Task<ResultReport> SelfTestReportAsync()
	{
		await _helper.EnsureServiceRunningAsync(force: true);
		HelperServiceState svcState = _helper.GetServiceState();
		NetworkHelperClient.HelperResponse helperStatus = await _helper.GetStatusAsync(verbose: true);
		bool pipeAvailable = helperStatus != null;
		bool helperFirewall = (_helperAvailableCached = helperStatus != null && helperStatus.Ok && helperStatus.FirewallAccess);
		IsAppElevated();
		EnforcementMode mode = await ResolveModeAsync(forceRefresh: true);
		bool flag;
		if (mode == EnforcementMode.Helper)
		{
			flag = helperFirewall;
		}
		else
		{
			bool flag2 = mode == EnforcementMode.Direct;
			if (flag2)
			{
				flag2 = await Task.Run(() => ProbeCapability());
			}
			flag = flag2;
		}
		bool flag3 = flag;
		bool flag4 = flag3 && mode != EnforcementMode.Unavailable;
		string value;
		bool? ok;
		if (helperFirewall)
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghm() + "1.0.0";
			ok = true;
		}
		else if (svcState == HelperServiceState.Running && !pipeAvailable)
		{
			value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhN();
			ok = false;
		}
		else
		{
			switch (svcState)
			{
			case HelperServiceState.NotRunning:
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghn();
				ok = false;
				break;
			case HelperServiceState.NotInstalled:
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhO();
				ok = false;
				break;
			default:
				value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGM();
				ok = null;
				break;
			}
		}
		ResultReport resultReport = new ResultReport
		{
			Badge = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeX(),
			Title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gho(),
			Tone = ((!flag4) ? GcTone.Warning : GcTone.Success),
			HasBanner = true,
			BannerAtBottom = true
		};
		resultReport.Rows.Add(new ResultRow
		{
			Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhP(),
			Value = value,
			Ok = ok
		});
		resultReport.Rows.Add(new ResultRow
		{
			Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghp(),
			Value = (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePA()),
			Ok = flag3
		});
		if (flag4)
		{
			resultReport.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghq();
			resultReport.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhR();
		}
		else if (svcState == HelperServiceState.NotRunning)
		{
			resultReport.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghr();
			resultReport.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhS();
		}
		else
		{
			resultReport.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ghs();
			resultReport.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GhT();
		}
		return resultReport;
	}

	private static dynamic? CreatePolicy()
	{
		Type typeFromProgID = Type.GetTypeFromProgID(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eav());
		if ((object)typeFromProgID != null)
		{
			return Activator.CreateInstance(typeFromProgID);
		}
		return null;
	}

	private bool TryAddBlockRule(string name, string applicationPath, bool enabled = true)
	{
		try
		{
			object obj = CreatePolicy();
			if (obj == null)
			{
				return false;
			}
			Type typeFromProgID = Type.GetTypeFromProgID(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaW());
			if ((object)typeFromProgID == null)
			{
				return false;
			}
			object obj2 = Activator.CreateInstance(typeFromProgID);
			if (_003C_003Eo__69._003C_003Ep__0 == null)
			{
				_003C_003Eo__69._003C_003Ep__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__0.Target(_003C_003Eo__69._003C_003Ep__0, obj2, name);
			if (_003C_003Eo__69._003C_003Ep__1 == null)
			{
				_003C_003Eo__69._003C_003Ep__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaw(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__1.Target(_003C_003Eo__69._003C_003Ep__1, obj2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaX());
			if (_003C_003Eo__69._003C_003Ep__2 == null)
			{
				_003C_003Eo__69._003C_003Ep__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eax(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__2.Target(_003C_003Eo__69._003C_003Ep__2, obj2, applicationPath);
			if (_003C_003Eo__69._003C_003Ep__3 == null)
			{
				_003C_003Eo__69._003C_003Ep__3 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaY(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__3.Target(_003C_003Eo__69._003C_003Ep__3, obj2, 0);
			if (_003C_003Eo__69._003C_003Ep__4 == null)
			{
				_003C_003Eo__69._003C_003Ep__4 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eay(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__4.Target(_003C_003Eo__69._003C_003Ep__4, obj2, 2);
			if (_003C_003Eo__69._003C_003Ep__5 == null)
			{
				_003C_003Eo__69._003C_003Ep__5 = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaZ(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__5.Target(_003C_003Eo__69._003C_003Ep__5, obj2, enabled);
			if (_003C_003Eo__69._003C_003Ep__6 == null)
			{
				_003C_003Eo__69._003C_003Ep__6 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chr(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__6.Target(_003C_003Eo__69._003C_003Ep__6, obj2, int.MaxValue);
			if (_003C_003Eo__69._003C_003Ep__7 == null)
			{
				_003C_003Eo__69._003C_003Ep__7 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eaz(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			_003C_003Eo__69._003C_003Ep__7.Target(_003C_003Eo__69._003C_003Ep__7, obj2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RT());
			if (_003C_003Eo__69._003C_003Ep__9 == null)
			{
				_003C_003Eo__69._003C_003Ep__9 = CallSite<Action<CallSite, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBA(), null, typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Action<CallSite, object, object> target = _003C_003Eo__69._003C_003Ep__9.Target;
			CallSite<Action<CallSite, object, object>> _003C_003Ep__ = _003C_003Eo__69._003C_003Ep__9;
			if (_003C_003Eo__69._003C_003Ep__8 == null)
			{
				_003C_003Eo__69._003C_003Ep__8 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBa(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			target(_003C_003Ep__, _003C_003Eo__69._003C_003Ep__8.Target(_003C_003Eo__69._003C_003Ep__8, obj), obj2);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(81, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBB());
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBb());
			defaultInterpolatedStringHandler.AppendFormatted(applicationPath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBC());
			defaultInterpolatedStringHandler.AppendFormatted(enabled);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBc());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			_capability = false;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(59, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBD());
			defaultInterpolatedStringHandler2.AppendFormatted(name);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBb());
			defaultInterpolatedStringHandler2.AppendFormatted(applicationPath);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			return false;
		}
		catch (Exception ex2)
		{
			if (ex2.HResult == -2147024891)
			{
				_capability = false;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(81, 5);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBd());
			defaultInterpolatedStringHandler3.AppendFormatted((uint)ex2.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBE());
			defaultInterpolatedStringHandler3.AppendFormatted(name);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBb());
			defaultInterpolatedStringHandler3.AppendFormatted(applicationPath);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBe());
			defaultInterpolatedStringHandler3.AppendFormatted(enabled);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
			return false;
		}
	}

	private bool TryRemoveRule(string name)
	{
		try
		{
			object obj = CreatePolicy();
			if (obj == null)
			{
				return false;
			}
			if (_003C_003Eo__70._003C_003Ep__1 == null)
			{
				_003C_003Eo__70._003C_003Ep__1 = CallSite<Action<CallSite, object, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBF(), null, typeof(NetworkEnforcementService), new CSharpArgumentInfo[2]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Action<CallSite, object, string> target = _003C_003Eo__70._003C_003Ep__1.Target;
			CallSite<Action<CallSite, object, string>> _003C_003Ep__ = _003C_003Eo__70._003C_003Ep__1;
			if (_003C_003Eo__70._003C_003Ep__0 == null)
			{
				_003C_003Eo__70._003C_003Ep__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBa(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			target(_003C_003Ep__, _003C_003Eo__70._003C_003Ep__0.Target(_003C_003Eo__70._003C_003Ep__0, obj), name);
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBf() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG() + ex.Message);
			return false;
		}
	}

	private static List<string> ListRuleNamesByPrefix()
	{
		List<string> list = new List<string>();
		try
		{
			object obj = CreatePolicy();
			if (obj == null)
			{
				return list;
			}
			if (_003C_003Eo__71._003C_003Ep__2 == null)
			{
				_003C_003Eo__71._003C_003Ep__2 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBa(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			foreach (object item in (dynamic)_003C_003Eo__71._003C_003Ep__2.Target(_003C_003Eo__71._003C_003Ep__2, obj))
			{
				try
				{
					if (_003C_003Eo__71._003C_003Ep__0 == null)
					{
						_003C_003Eo__71._003C_003Ep__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					string text = (string)(dynamic)_003C_003Eo__71._003C_003Ep__0.Target(_003C_003Eo__71._003C_003Ep__0, item);
					if (text.StartsWith(RulePrefix, StringComparison.OrdinalIgnoreCase) && !text.Equals(ProbeRuleName, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBg() + ex.Message);
		}
		return list;
	}

	private static bool IsProcessRunning(string exeName)
	{
		try
		{
			string text = GameTrackerService.NormalizeExe(exeName);
			if (text.Length == 0)
			{
				return false;
			}
			Process[] processesByName = Process.GetProcessesByName(text);
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
			return processesByName.Length != 0;
		}
		catch
		{
			return false;
		}
	}

	private static List<FwRuleInfo> ListAllRules(out string error)
	{
		error = string.Empty;
		List<FwRuleInfo> list = new List<FwRuleInfo>();
		try
		{
			object obj = CreatePolicy();
			if (obj == null)
			{
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBH();
				return list;
			}
			if (_003C_003Eo__74._003C_003Ep__10 == null)
			{
				_003C_003Eo__74._003C_003Ep__10 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBa(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
			}
			foreach (object item in (dynamic)_003C_003Eo__74._003C_003Ep__10.Target(_003C_003Eo__74._003C_003Ep__10, obj))
			{
				try
				{
					if (_003C_003Eo__74._003C_003Ep__0 == null)
					{
						_003C_003Eo__74._003C_003Ep__0 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dfX(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					string name = ((string)(dynamic)_003C_003Eo__74._003C_003Ep__0.Target(_003C_003Eo__74._003C_003Ep__0, item)) ?? string.Empty;
					if (_003C_003Eo__74._003C_003Ep__2 == null)
					{
						_003C_003Eo__74._003C_003Ep__2 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eax(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					string appPath = ((string)(dynamic)_003C_003Eo__74._003C_003Ep__2.Target(_003C_003Eo__74._003C_003Ep__2, item)) ?? string.Empty;
					if (_003C_003Eo__74._003C_003Ep__4 == null)
					{
						_003C_003Eo__74._003C_003Ep__4 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaY(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					int action = (int)(dynamic)_003C_003Eo__74._003C_003Ep__4.Target(_003C_003Eo__74._003C_003Ep__4, item);
					if (_003C_003Eo__74._003C_003Ep__6 == null)
					{
						_003C_003Eo__74._003C_003Ep__6 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eay(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					int direction = (int)(dynamic)_003C_003Eo__74._003C_003Ep__6.Target(_003C_003Eo__74._003C_003Ep__6, item);
					if (_003C_003Eo__74._003C_003Ep__8 == null)
					{
						_003C_003Eo__74._003C_003Ep__8 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EaZ(), typeof(NetworkEnforcementService), new CSharpArgumentInfo[1] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					list.Add(new FwRuleInfo(name, appPath, action, direction, (bool)(dynamic)_003C_003Eo__74._003C_003Ep__8.Target(_003C_003Eo__74._003C_003Ep__8, item)));
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBh());
			defaultInterpolatedStringHandler.AppendFormatted((uint)ex.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			error = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return list;
	}

	public string BuildBlockRuleReport(IReadOnlyCollection<string> neverBlockExes, IReadOnlyList<string> watchExes, (string Game, string Exe)? session)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBI());
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(23, 3, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBi());
		handler.AppendFormatted(AppInfo.Version);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bwg());
		handler.AppendFormatted(Environment.MachineName);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBJ());
		handler.AppendFormatted(IsAppElevated());
		stringBuilder3.AppendLine(ref handler);
		AgentSettings a = _settings.Settings;
		LocalGamingProfile localGamingProfile = a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId);
		HashSet<string> hashSet = new HashSet<string>(localGamingProfile?.BlockedKeys ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBj());
		handler.AppendFormatted(localGamingProfile?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBK());
		handler.AppendFormatted(a.GamingEnabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBk());
		handler.AppendFormatted(localGamingProfile?.EnforcementScope ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBL());
		handler.AppendFormatted(hashSet.Count);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBl());
		handler.AppendFormatted((localGamingProfile != null && localGamingProfile.MsAutoBlock) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		stringBuilder4.AppendLine(ref handler);
		if (session.HasValue)
		{
			(string, string) valueOrDefault = session.GetValueOrDefault();
			bool flag = IsProcessRunning(valueOrDefault.Item2);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBM());
			handler.AppendFormatted(valueOrDefault.Item1);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBm());
			handler.AppendFormatted(valueOrDefault.Item2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			stringBuilder5.AppendLine(ref handler);
			stringBuilder.AppendLine(flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSV() + valueOrDefault.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBO()) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBN() + valueOrDefault.Item2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBn()));
		}
		else
		{
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBo());
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBP());
		defaultInterpolatedStringHandler.AppendFormatted(neverBlockExes.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
		stringBuilder.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((neverBlockExes.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), neverBlockExes)));
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBp());
		defaultInterpolatedStringHandler.AppendFormatted(AppliedCount);
		stringBuilder.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear() + ((AppliedCount == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBQ() : string.Empty));
		stringBuilder.AppendLine();
		string error;
		List<FwRuleInfo> list = ListAllRules(out error);
		if (error.Length > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBq());
			handler.AppendFormatted(error);
			stringBuilder6.AppendLine(ref handler);
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBR());
			stringBuilder.AppendLine();
		}
		List<FwRuleInfo> list2 = list.Where((FwRuleInfo r) => r.IsOurs && !r.Name.Equals(ProbeRuleName, StringComparison.OrdinalIgnoreCase)).ToList();
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBr());
		handler.AppendFormatted(RulePrefix);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
		handler.AppendFormatted(list2.Count);
		stringBuilder7.AppendLine(ref handler);
		foreach (FwRuleInfo item in list2.OrderBy<FwRuleInfo, string>((FwRuleInfo r) => r.Name, StringComparer.OrdinalIgnoreCase))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 4, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwM());
			handler.AppendFormatted(item.ActionText);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			handler.AppendFormatted(item.DirText);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmm());
			handler.AppendFormatted(item.Enabled);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			handler.AppendFormatted(item.Name);
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBS());
			handler.AppendFormatted((item.AppPath.Length > 0) ? item.AppPath : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBs());
			stringBuilder9.AppendLine(ref handler);
		}
		if (list2.Count > 0)
		{
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBT());
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBt());
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBU());
		Dictionary<string, List<FwRuleInfo>> dictionary = new Dictionary<string, List<FwRuleInfo>>(StringComparer.OrdinalIgnoreCase);
		foreach (FwRuleInfo item2 in list)
		{
			if (item2.AppPath.Length == 0)
			{
				continue;
			}
			string text;
			try
			{
				text = GameTrackerService.NormalizeExe(Path.GetFileName(item2.AppPath));
			}
			catch
			{
				continue;
			}
			if (text.Length != 0)
			{
				if (!dictionary.TryGetValue(text, out var value))
				{
					List<FwRuleInfo> list4 = (dictionary[text] = new List<FwRuleInfo>());
					value = list4;
				}
				value.Add(item2);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (NetAppRecord discoveredNetApp in a.DiscoveredNetApps)
		{
			if (hashSet.Contains(discoveredNetApp.AppKey) && !string.IsNullOrEmpty(discoveredNetApp.ExeName))
			{
				hashSet2.Add(GameTrackerService.NormalizeExe(discoveredNetApp.ExeName));
			}
		}
		int num = 0;
		foreach (string watchEx in watchExes)
		{
			string key = GameTrackerService.NormalizeExe(watchEx);
			List<FwRuleInfo> value2;
			List<FwRuleInfo> list5 = (dictionary.TryGetValue(key, out value2) ? value2.Where((FwRuleInfo r) => r.IsBlock).ToList() : new List<FwRuleInfo>());
			bool flag2 = hashSet2.Contains(key);
			bool flag3 = GameTrackerService.IsAntiCheatExe(key);
			bool flag4 = neverBlockExes.Any((string n) => string.Equals(GameTrackerService.NormalizeExe(n), key, StringComparison.OrdinalIgnoreCase));
			string value3 = ((!flag3) ? (flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBu()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBv());
			if (list5.Count == 0 && !flag2)
			{
				continue;
			}
			num++;
			string text2 = GameTrackerService.FamilyOfCompanion(key);
			string value4 = ((!flag3) ? ((text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBW() + text2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dAr());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qk());
			defaultInterpolatedStringHandler.AppendFormatted(watchEx);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.YX());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBw());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBX());
			defaultInterpolatedStringHandler.AppendFormatted(list5.Count);
			stringBuilder.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear() + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBx() : string.Empty));
			foreach (FwRuleInfo item3 in list5)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder10 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 5, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBY());
				handler.AppendFormatted(item3.ActionText);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendFormatted(item3.DirText);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmm());
				handler.AppendFormatted(item3.Enabled);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
				handler.AppendFormatted(item3.IsOurs ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pD());
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aFi());
				handler.AppendFormatted(item3.Name);
				stringBuilder10.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder11 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBZ());
				handler.AppendFormatted(item3.AppPath);
				stringBuilder11.AppendLine(ref handler);
			}
		}
		if (num == 0)
		{
			stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBz());
		}
		stringBuilder.AppendLine();
		int num2 = 0;
		foreach (string watchEx2 in watchExes)
		{
			string key2 = GameTrackerService.NormalizeExe(watchEx2);
			if (dictionary.TryGetValue(key2, out var value5) && value5.Any((FwRuleInfo r) => r.IsBlock && r.Enabled))
			{
				num2++;
			}
		}
		stringBuilder.AppendLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbA());
		string value6;
		if (num2 != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(116, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eba());
			value6 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbB();
		}
		stringBuilder.Append(value6);
		string result = stringBuilder.ToString();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebb());
		defaultInterpolatedStringHandler.AppendFormatted(list2.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbC());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebc());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return result;
	}

	private Task<bool> ReportAsync(long sessionId, string status, string reason, int blockedCount, int msBlockedCount)
	{
		return Task.FromResult(result: true);
	}

	public void Dispose()
	{
		lock (_lock)
		{
			if (_shutdownRestoreDone && _applied.Count == 0)
			{
				return;
			}
		}
		try
		{
			if ((_lastMode == EnforcementMode.Helper || _helperAvailableCached) && !_helper.RestoreAllAsync().Wait(TimeSpan.FromSeconds(8.0)))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbD());
			}
		}
		catch
		{
		}
		try
		{
			RemoveAllInternal(enumerateSystem: false);
		}
		catch
		{
		}
	}
}
