using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WindowsBlockService : IDisposable
{
	private sealed record CardDef(string Key, string[] Services, string[] Policies, string[] Tasks)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPd());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HX());
			builder.Append(Services);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPE());
			builder.Append(Policies);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPe());
			builder.Append(Tasks);
			return true;
		}
	}

	private static readonly CardDef[] Cards = new CardDef[7]
	{
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.afs(), new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eug(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUh()
		}, new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eui()
		}, new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euj(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuK()
		}),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euk(), Array.Empty<string>(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eul()
		}, Array.Empty<string>()),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuM(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUg(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eum(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eun()
		}, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuO() }, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuP()
		}),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eup(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euq()
		}, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuR() }, Array.Empty<string>()),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eur(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuS() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eus() }, Array.Empty<string>()),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuT(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eut() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuU() }, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuV()
		}),
		new CardDef(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euv(), Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyo() }, Array.Empty<string>())
	};

	private readonly AgentSettingsService _settings;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private readonly System.Windows.Forms.Timer _watchdog;

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private List<string> _applied = new List<string>();

	private bool _seeded;

	private bool? _lastGateLogged;

	private readonly Dictionary<string, string> _lastOutcome = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private DateTime _lastLogUtc = DateTime.UtcNow;

	private const int RollupMinutes = 30;

	public static IReadOnlyList<string> CardKeys => Cards.Select((CardDef c) => c.Key).ToArray();

	public Func<string, bool>? PolicyHeldElsewhere { get; set; }

	public Func<bool>? GameActive { get; set; }

	public IReadOnlyList<string> Enabled => ActiveProfileCards();

	public int AppliedCount => _applied.Count;

	public bool GateOpen => ShouldEnforceCards(_settings.Settings.GamingEnabled, GameActive?.Invoke() ?? false, AlwaysOn());

	public event Action? StateChanged;

	public static bool IsCard(string? key)
	{
		string key2 = key;
		if (key2 != null)
		{
			return Cards.Any((CardDef c) => c.Key == key2);
		}
		return false;
	}

	public static string? CardForService(string? serviceName)
	{
		string serviceName2 = serviceName;
		if (string.IsNullOrWhiteSpace(serviceName2))
		{
			return null;
		}
		CardDef[] cards = Cards;
		foreach (CardDef cardDef in cards)
		{
			if (cardDef.Services.Any((string s) => string.Equals(s, serviceName2, StringComparison.OrdinalIgnoreCase)))
			{
				return cardDef.Key;
			}
		}
		return null;
	}

	public static bool ShouldEnforceCards(bool gamingEnabled, bool inGame, bool alwaysOn)
	{
		if (gamingEnabled)
		{
			return inGame || alwaysOn;
		}
		return false;
	}

	public static (IReadOnlyList<string> Apply, IReadOnlyList<string> Restore) PlanCards(bool gateOpen, IReadOnlyList<string> enabled, IReadOnlyList<string> applied, bool reassert)
	{
		List<string> list = (gateOpen ? enabled.Where(IsCard).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList() : new List<string>());
		List<string> list2 = applied.Where(IsCard).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
		HashSet<string> wantSet = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
		HashSet<string> haveSet = new HashSet<string>(list2, StringComparer.OrdinalIgnoreCase);
		List<string> item = list2.Where((string k) => !wantSet.Contains(k)).ToList();
		return (Apply: reassert ? list : list.Where((string k) => !haveSet.Contains(k)).ToList(), Restore: item);
	}

	public WindowsBlockService(AgentSettingsService settings)
	{
		_settings = settings;
		_watchdog = new System.Windows.Forms.Timer
		{
			Interval = 60000
		};
		_watchdog.Tick += async delegate
		{
			await ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPF(), reassert: true, skipIfBusy: true).ConfigureAwait(continueOnCapturedContext: true);
		};
	}

	private List<string> ActiveProfileCards()
	{
		AgentSettings a = _settings.Settings;
		return (a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId)?.NetBlockCards ?? new List<string>()).Where(IsCard).Distinct().ToList();
	}

	public bool IsOn(string key)
	{
		return Enabled.Contains(key);
	}

	private bool AlwaysOn()
	{
		AgentSettings a = _settings.Settings;
		return string.Equals((a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId)?.EnforcementScope ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV()).Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI(), StringComparison.OrdinalIgnoreCase);
	}

	public string CardState(string key)
	{
		if (!IsOn(key))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd();
		}
		if (!_applied.Any((string k) => string.Equals(k, key, StringComparison.OrdinalIgnoreCase)))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euf();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv();
	}

	public void Start()
	{
		_ = ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rz(), reassert: true);
	}

	public async Task<bool> ToggleAsync(string key, bool on)
	{
		if (!IsCard(key))
		{
			return false;
		}
		AgentSettings a = _settings.Settings;
		LocalGamingProfile localGamingProfile = a.GamingProfiles.FirstOrDefault((LocalGamingProfile p) => p.Id == a.ActiveProfileId);
		if (localGamingProfile == null)
		{
			return IsOn(key);
		}
		List<string> list = (localGamingProfile.NetBlockCards ?? new List<string>()).Where(IsCard).Distinct().ToList();
		if (on && !list.Contains(key))
		{
			list.Add(key);
		}
		if (!on)
		{
			list.Remove(key);
		}
		localGamingProfile.NetBlockCards = list;
		_settings.Save();
		await ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPU()).ConfigureAwait(continueOnCapturedContext: true);
		return on;
	}

	private async Task ApplyCardAsync(CardDef card, bool transition, string reason)
	{
		bool applied = await _helper.PolicySetAsync(card.Policies).ConfigureAwait(continueOnCapturedContext: true);
		bool tasksOk = await _helper.TaskDisableAsync(card.Tasks).ConfigureAwait(continueOnCapturedContext: true);
		string text;
		if (card.Services.Length != 0)
		{
			List<string> list = await _helper.StopServicesAsync(card.Services).ConfigureAwait(continueOnCapturedContext: true);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPf());
			defaultInterpolatedStringHandler.AppendFormatted(list?.Count ?? (-1));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPG());
			defaultInterpolatedStringHandler.AppendFormatted(applied);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPg());
			defaultInterpolatedStringHandler.AppendFormatted(card.Policies.Length);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPH());
			defaultInterpolatedStringHandler.AppendFormatted(tasksOk);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPh());
			defaultInterpolatedStringHandler.AppendFormatted(card.Tasks.Length);
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(59, 4);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPI());
			defaultInterpolatedStringHandler2.AppendFormatted(applied);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPg());
			defaultInterpolatedStringHandler2.AppendFormatted(card.Policies.Length);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPH());
			defaultInterpolatedStringHandler2.AppendFormatted(tasksOk);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPh());
			defaultInterpolatedStringHandler2.AppendFormatted(card.Tasks.Length);
			text = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		string value;
		bool flag = _lastOutcome.TryGetValue(card.Key, out value);
		_lastOutcome[card.Key] = text;
		if (!(!transition && flag) || !string.Equals(value, text, StringComparison.Ordinal))
		{
			string value2 = ((!transition && flag) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPi() + value + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : string.Empty);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(33, 4);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPJ());
			defaultInterpolatedStringHandler3.AppendFormatted(card.Key);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPj());
			defaultInterpolatedStringHandler3.AppendFormatted(reason);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			defaultInterpolatedStringHandler3.AppendFormatted(text);
			defaultInterpolatedStringHandler3.AppendFormatted(value2);
			LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
			_lastLogUtc = DateTime.UtcNow;
		}
	}

	private async Task<bool> RestoreCardAsync(CardDef card, string reason)
	{
		bool tasksOk = await _helper.TaskRestoreAsync(card.Tasks).ConfigureAwait(continueOnCapturedContext: true);
		Func<string, bool> held = PolicyHeldElsewhere;
		string[] policies = ((held != null) ? card.Policies.Where((string p) => !held(p)).ToArray() : card.Policies);
		bool policyOk = await _helper.PolicyRestoreAsync(policies).ConfigureAwait(continueOnCapturedContext: true);
		string[] retained = card.Policies.Except(policies).ToArray();
		bool flag = true;
		if (card.Services.Length != 0)
		{
			flag = await _helper.StartServicesAsync(card.Services).ConfigureAwait(continueOnCapturedContext: true);
		}
		_lastOutcome.Remove(card.Key);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(115, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPJ());
		defaultInterpolatedStringHandler.AppendFormatted(card.Key);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPS());
		defaultInterpolatedStringHandler.AppendFormatted(reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPH());
		defaultInterpolatedStringHandler.AppendFormatted(tasksOk);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPG());
		defaultInterpolatedStringHandler.AppendFormatted(policyOk);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPs());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPT());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(',', retained));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPt());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		_lastLogUtc = DateTime.UtcNow;
		return tasksOk && policyOk && flag;
	}

	public Task SyncToActiveProfileAsync()
	{
		return ReconcileAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuG());
	}

	public async Task ReconcileAsync(string reason, bool reassert = false, bool skipIfBusy = false)
	{
		if (!skipIfBusy)
		{
			await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: true);
		}
		else if (!(await _gate.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: true)))
		{
			return;
		}
		try
		{
			List<string> enabled = ActiveProfileCards();
			bool gateOpen = GateOpen;
			if (!_seeded)
			{
				_seeded = true;
				_applied = new List<string>(enabled);
			}
			(IReadOnlyList<string>, IReadOnlyList<string>) tuple = PlanCards(gateOpen, enabled, _applied, reassert);
			IReadOnlyList<string> apply = tuple.Item1;
			IReadOnlyList<string> item = tuple.Item2;
			bool changed = false;
			foreach (string key in item)
			{
				CardDef cardDef = Cards.FirstOrDefault((CardDef c) => c.Key == key);
				bool flag = (object)cardDef == null;
				if (!flag)
				{
					flag = await RestoreCardAsync(cardDef, reason).ConfigureAwait(continueOnCapturedContext: true);
				}
				if (flag)
				{
					_applied.RemoveAll((string k) => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
				}
				changed = true;
			}
			foreach (string key2 in apply)
			{
				CardDef cardDef2 = Cards.FirstOrDefault((CardDef c) => c.Key == key2);
				if ((object)cardDef2 != null)
				{
					bool isNew = !_applied.Any((string k) => string.Equals(k, key2, StringComparison.OrdinalIgnoreCase));
					await ApplyCardAsync(cardDef2, isNew, reason).ConfigureAwait(continueOnCapturedContext: true);
					if (isNew)
					{
						_applied.Add(key2);
						changed = true;
					}
				}
			}
			if (_lastGateLogged != gateOpen)
			{
				_lastGateLogged = gateOpen;
				if (!gateOpen && enabled.Count > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPK());
					defaultInterpolatedStringHandler.AppendFormatted(enabled.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPk());
					defaultInterpolatedStringHandler.AppendFormatted(reason);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPL());
					defaultInterpolatedStringHandler.AppendFormatted(_settings.Settings.GamingEnabled);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIG());
					defaultInterpolatedStringHandler.AppendFormatted(GameActive?.Invoke() ?? false);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBk());
					defaultInterpolatedStringHandler.AppendFormatted(AlwaysOn() ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				else if (gateOpen && enabled.Count > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(50, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPl());
					defaultInterpolatedStringHandler2.AppendFormatted(reason);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPM());
					defaultInterpolatedStringHandler2.AppendFormatted(enabled.Count);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPm());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
			}
			if (enabled.Count > 0 || _applied.Count > 0)
			{
				_watchdog.Start();
			}
			else
			{
				_watchdog.Stop();
			}
			if (reassert && _applied.Count > 0 && (DateTime.UtcNow - _lastLogUtc).TotalMinutes >= 30.0)
			{
				string value2;
				string value = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), _applied.Select((string k) => k + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + (_lastOutcome.TryGetValue(k, out value2) ? value2 : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP())));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(48, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPN());
				defaultInterpolatedStringHandler3.AppendFormatted(_applied.Count);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPn());
				defaultInterpolatedStringHandler3.AppendFormatted(value);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY());
				LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
				_lastLogUtc = DateTime.UtcNow;
			}
			if (changed)
			{
				this.StateChanged?.Invoke();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPO() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPo() + ex.Message);
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task RestoreAllAsync(string reason)
	{
		await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: true);
		try
		{
			CardDef[] cards = Cards;
			CardDef[] array = cards;
			foreach (CardDef card in array)
			{
				if (await RestoreCardAsync(card, reason).ConfigureAwait(continueOnCapturedContext: true))
				{
					_applied.Remove(card.Key);
				}
				else if (!_applied.Contains(card.Key))
				{
					_applied.Add(card.Key);
				}
			}
			int num = 0;
			foreach (LocalGamingProfile gamingProfile in _settings.Settings.GamingProfiles)
			{
				num += gamingProfile.NetBlockCards?.Count ?? 0;
				gamingProfile.NetBlockCards = new List<string>();
			}
			if (num > 0)
			{
				_settings.Save();
			}
			if (_applied.Count > 0)
			{
				_watchdog.Start();
			}
			else
			{
				_watchdog.Stop();
			}
			_lastGateLogged = null;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(139, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPP());
			defaultInterpolatedStringHandler.AppendFormatted(reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPp());
			defaultInterpolatedStringHandler.AppendFormatted(Cards.Length - _applied.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPQ());
			defaultInterpolatedStringHandler.AppendFormatted(_applied.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPq());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPR());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			_lastLogUtc = DateTime.UtcNow;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPr() + reason + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPo() + ex.Message);
		}
		finally
		{
			_gate.Release();
		}
		this.StateChanged?.Invoke();
	}

	public void Dispose()
	{
		try
		{
			_watchdog.Stop();
			_watchdog.Dispose();
		}
		catch
		{
		}
		try
		{
			_gate.Dispose();
		}
		catch
		{
		}
	}
}
