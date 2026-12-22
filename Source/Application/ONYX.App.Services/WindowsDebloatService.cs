using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WindowsDebloatService
{
	private sealed record SleepApp(string Key, string Label, string[] Policies, string[] Packages, string[] RunPrefixes)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPu());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwm());
			builder.Append((object?)Label);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPE());
			builder.Append(Policies);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPV());
			builder.Append(Packages);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPv());
			builder.Append(RunPrefixes);
			return true;
		}
	}

	public sealed record ApplyPlan(bool Merge, bool Services, bool KeepPrinter, bool KeepBluetooth, bool KeepXbox, bool Sleep, IReadOnlyList<string> SleepApps, bool Chores = false, bool KeepSearch = true, bool KeepPrefetch = true, IReadOnlyList<string>? ThirdParty = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPW());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPw());
			builder.Append(Merge.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HX());
			builder.Append(Services.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPX());
			builder.Append(KeepPrinter.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPx());
			builder.Append(KeepBluetooth.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPY());
			builder.Append(KeepXbox.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPy());
			builder.Append(Sleep.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPZ());
			builder.Append(SleepApps);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GPz());
			builder.Append(Chores.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpA());
			builder.Append(KeepSearch.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpa());
			builder.Append(KeepPrefetch.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpB());
			builder.Append(ThirdParty);
			return true;
		}
	}

	public sealed record ApplyResult(bool Ok, bool NeedsReboot, string? Failed)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpb());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpC());
			builder.Append(NeedsReboot.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpc());
			builder.Append((object?)Failed);
			return true;
		}
	}

	public sealed record StartupItem(string Id, string Name, bool Enabled)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
			builder.Append((object?)Id);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
			builder.Append((object?)Name);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
			builder.Append(Enabled.ToString());
			return true;
		}
	}

	private struct MemoryStatusEx
	{
		public uint Length;

		public uint MemoryLoad;

		public ulong TotalPhys;

		public ulong AvailPhys;

		public ulong TotalPageFile;

		public ulong AvailPageFile;

		public ulong TotalVirtual;

		public ulong AvailVirtual;

		public ulong AvailExtendedVirtual;
	}

	private readonly AgentSettingsService _settings;

	private readonly NetworkHelperClient _helper = new NetworkHelperClient();

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private static readonly string[] BaseServices = new string[21]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eun(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eum(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVo()
	};

	private static readonly string[] PrinterServices = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVp()
	};

	private static readonly string[] SearchServices = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUf() };

	private static readonly string[] PrefetchServices = new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dUF() };

	private static readonly string[] BluetoothServices = new string[3]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVR()
	};

	private static readonly string[] XboxServices = new string[4]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVT()
	};

	private const string WidgetsPolicy = "wid.nonews";

	private static readonly SleepApp[] SleepApps = new SleepApp[6]
	{
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVU(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cyo() }, new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVu(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVV()
		}, Array.Empty<string>()),
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVW(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVw() }, new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVX() }, Array.Empty<string>()),
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVY(), Array.Empty<string>(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVy(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVZ()
		}, Array.Empty<string>()),
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dBJ(), Array.Empty<string>(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvA(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eva()
		}, Array.Empty<string>()),
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CbY(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvB(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvC()
		}, Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evc() }),
		new SleepApp(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cYU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvD(), Array.Empty<string>(), Array.Empty<string>(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvD() })
	};

	private static readonly string[] ChoreTasks = new string[21]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eve(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evf(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvG(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evg(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvH(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evh(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvI(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evi(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvJ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evj(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvK(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evk(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvL(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evl(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvM(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evn()
	};

	private const double BootWindowFromMin = 3.0;

	private const double BootWindowToMin = 20.0;

	private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string ApprovedRunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";

	private const string PkgRoot = "Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\CurrentVersion\\AppModel\\SystemAppData";

	public static IReadOnlyList<(string Key, string Label)> SleepAppChoices => SleepApps.Select((SleepApp a) => (Key: a.Key, Label: a.Label)).ToArray();

	public static int ChoreCount => ChoreTasks.Length;

	public bool RebootPending
	{
		get
		{
			DebloatState debloat = _settings.Settings.Debloat;
			if (debloat == null)
			{
				return false;
			}
			if (!debloat.MergeLiveBootUtc.HasValue || Math.Abs((BootTimeUtc() - debloat.MergeLiveBootUtc.Value).TotalMinutes) >= 2.0)
			{
				ObserveBoot(debloat);
				_settings.Save();
			}
			return MergeSeated() != debloat.MergeLive;
		}
	}

	public event Action? StateChanged;

	public WindowsDebloatService(AgentSettingsService settings)
	{
		_settings = settings;
	}

	public bool HoldsPolicy(string id)
	{
		return _settings.Settings.Debloat?.AppliedPolicies.Contains(id) ?? false;
	}

	public int ServiceCount(bool keepPrinter = true, bool keepBluetooth = true, bool keepXbox = true, bool keepSearch = true, bool keepPrefetch = true)
	{
		return WantedServices(new ApplyPlan(Merge: false, Services: false, keepPrinter, keepBluetooth, keepXbox, Sleep: false, Array.Empty<string>(), Chores: false, keepSearch, keepPrefetch)).Count;
	}

	private static List<string> WantedServices(ApplyPlan p)
	{
		List<string> list = new List<string>(BaseServices);
		if (!p.KeepPrinter)
		{
			list.AddRange(PrinterServices);
		}
		if (!p.KeepBluetooth)
		{
			list.AddRange(BluetoothServices);
		}
		if (!p.KeepXbox)
		{
			list.AddRange(XboxServices);
		}
		if (!p.KeepSearch)
		{
			list.AddRange(SearchServices);
		}
		if (!p.KeepPrefetch)
		{
			list.AddRange(PrefetchServices);
		}
		return list;
	}

	public async Task<ApplyResult> ApplyAsync(ApplyPlan req, bool makeRestorePoint = true)
	{
		await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			DebloatState st = _settings.Settings.Debloat ?? new DebloatState();
			bool num = !st.AppliedUtc.HasValue;
			List<string> failed = new List<string>();
			int svcA = 0;
			int svcR = 0;
			int polA = 0;
			int polR = 0;
			int tpA = 0;
			int tpR = 0;
			bool choreOk = true;
			Stopwatch sw = Stopwatch.StartNew();
			ObserveBoot(st);
			bool pendingBefore = MergeSeated() != st.MergeLive;
			bool anyOn = req.Merge || req.Services || req.Sleep || req.Chores || (req.ThirdParty?.Count ?? 0) > 0;
			if (num && anyOn && makeRestorePoint)
			{
				try
				{
					await _helper.RestorePointAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
			List<string> wantPol = new List<string>();
			HashSet<string> sleepKeys = (req.Sleep ? req.SleepApps.ToHashSet<string>(StringComparer.Ordinal) : new HashSet<string>());
			SleepApp[] sleepApps = SleepApps;
			foreach (SleepApp sleepApp in sleepApps)
			{
				if (sleepKeys.Contains(sleepApp.Key))
				{
					wantPol.AddRange(sleepApp.Policies);
				}
			}
			List<string> dropPol = st.AppliedPolicies.Except(wantPol).ToList();
			if (dropPol.Count > 0)
			{
				var (flag, _, num2) = await _helper.PolicyRestoreCountAsync(dropPol).ConfigureAwait(continueOnCapturedContext: false);
				if (flag && num2 == 0)
				{
					st.AppliedPolicies = st.AppliedPolicies.Except(dropPol).ToList();
				}
				else
				{
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpE());
				}
			}
			List<string> blocked = new List<string>();
			foreach (string id in wantPol)
			{
				var (flag2, num3, num4) = await _helper.PolicySetCountAsync(new string[1] { id }).ConfigureAwait(continueOnCapturedContext: false);
				if (flag2 && num4 == 0 && num3 == 1)
				{
					polA++;
					if (!st.AppliedPolicies.Contains(id))
					{
						st.AppliedPolicies.Add(id);
					}
					continue;
				}
				if (!flag2)
				{
					polR++;
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpe() + id);
					continue;
				}
				polR++;
				blocked.AddRange(from a in SleepApps
					where a.Policies.Contains(id)
					select a.Key);
			}
			st.SleepBlocked = blocked.Distinct().ToList();
			var (flag3, value) = await _helper.SvcHostMergeAsync(req.Merge).ConfigureAwait(continueOnCapturedContext: false);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (!flag3)
			{
				failed.Add(req.Merge ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpF());
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpG());
				defaultInterpolatedStringHandler.AppendFormatted(req.Merge ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpH() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpg());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gph());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpI());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			bool flag4 = (req.Chores ? (await _helper.TaskDisableAsync(ChoreTasks).ConfigureAwait(continueOnCapturedContext: false)) : (await _helper.TaskRestoreAsync(ChoreTasks).ConfigureAwait(continueOnCapturedContext: false)));
			bool flag5 = flag4;
			bool okT = flag5;
			bool flag6 = await _helper.IfeoBlockAsync(req.Chores).ConfigureAwait(continueOnCapturedContext: false);
			if (!okT || !flag6)
			{
				choreOk = false;
				failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpi());
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpJ());
				defaultInterpolatedStringHandler.AppendFormatted(req.Chores ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(ChoreTasks.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpK());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			List<string> want3p = (req.ThirdParty ?? Array.Empty<string>()).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
			List<string> drop3p = st.ThirdParty.Except<string>(want3p, StringComparer.OrdinalIgnoreCase).ToList();
			if (drop3p.Count > 0)
			{
				var (flag7, _, num5) = await _helper.SvcStartRestoreAsync(drop3p).ConfigureAwait(continueOnCapturedContext: false);
				if (flag7 && num5 == 0)
				{
					st.ThirdParty = st.ThirdParty.Except<string>(drop3p, StringComparer.OrdinalIgnoreCase).ToList();
				}
				else
				{
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpk());
				}
			}
			if (want3p.Count > 0)
			{
				var (flag8, num6, num7) = await _helper.SvcStartDisableAsync(want3p).ConfigureAwait(continueOnCapturedContext: false);
				if (!flag8)
				{
					tpR += want3p.Count;
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpL());
				}
				else
				{
					tpA += num6;
					tpR += num7;
					st.ThirdParty = st.ThirdParty.Union<string>(want3p, StringComparer.OrdinalIgnoreCase).ToList();
					if (num7 > 0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpl());
						defaultInterpolatedStringHandler.AppendFormatted(num6);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpM());
						defaultInterpolatedStringHandler.AppendFormatted(num7);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpm());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			List<string> wantSvc = (req.Services ? WantedServices(req) : new List<string>());
			List<string> dropSvc = st.AppliedServices.Except<string>(wantSvc, StringComparer.OrdinalIgnoreCase).ToList();
			if (dropSvc.Count > 0)
			{
				var (flag9, _, num8) = await _helper.SvcStartRestoreAsync(dropSvc).ConfigureAwait(continueOnCapturedContext: false);
				if (flag9 && num8 == 0)
				{
					st.AppliedServices = st.AppliedServices.Except<string>(dropSvc, StringComparer.OrdinalIgnoreCase).ToList();
				}
				else
				{
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpN());
				}
			}
			if (wantSvc.Count > 0)
			{
				(bool, int, int) obj2 = await _helper.SvcStartDisableAsync(wantSvc).ConfigureAwait(continueOnCapturedContext: false);
				bool item = obj2.Item1;
				int item2 = obj2.Item2;
				int item3 = obj2.Item3;
				svcA += (item ? item2 : 0);
				svcR += (item ? item3 : wantSvc.Count);
				if (item && item3 == 0)
				{
					st.AppliedServices = st.AppliedServices.Union<string>(wantSvc, StringComparer.OrdinalIgnoreCase).ToList();
				}
				else
				{
					failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpn());
				}
			}
			ApplySleepUserSide(st, sleepKeys);
			if (st.DisabledStartup.Any((string text) => text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eux(), StringComparison.Ordinal) && !sleepKeys.Contains(text.Substring(6, text.Length - 6).Split('|')[0])))
			{
				failed.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpO());
			}
			st.Merge = req.Merge;
			st.Services = req.Services;
			st.KeepPrinter = req.KeepPrinter;
			st.KeepBluetooth = req.KeepBluetooth;
			st.KeepXbox = req.KeepXbox;
			st.KeepSearch = req.KeepSearch;
			st.KeepPrefetch = req.KeepPrefetch;
			st.Sleep = req.Sleep;
			st.Chores = req.Chores;
			st.SleepApps = req.SleepApps.Where((string k) => SleepApps.Any((SleepApp a) => a.Key == k)).Distinct().ToList();
			bool flag10 = MergeSeated() != st.MergeLive && !pendingBefore;
			st.RebootPendingSinceBootUtc = null;
			if (anyOn && makeRestorePoint)
			{
				st.AppliedUtc = DateTime.UtcNow;
			}
			if (!anyOn && st.AppliedPolicies.Count == 0 && st.AppliedServices.Count == 0 && st.ThirdParty.Count == 0 && st.DisabledStartup.All((string text) => !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eux(), StringComparison.Ordinal)))
			{
				st.Before = null;
				st.AfterBoot = null;
				st.AppliedUtc = null;
			}
			_settings.Settings.Debloat = st;
			_settings.Save(durable: true);
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpo());
			defaultInterpolatedStringHandler.AppendFormatted(req.Merge);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpP());
			defaultInterpolatedStringHandler.AppendFormatted(req.Services);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler.AppendFormatted(st.AppliedServices.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BRD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpp());
			defaultInterpolatedStringHandler.AppendFormatted(req.Sleep);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
			defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), st.SleepApps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpQ());
			defaultInterpolatedStringHandler.AppendFormatted(flag10);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((failed.Count == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpq() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), failed))));
			LogService.Info(DebloatLog.Apply(failed.Count == 0, flag10, svcA, svcR, polA, polR, choreOk, tpA, tpR, st.DisabledStartup.Count((string text) => text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eux(), StringComparison.Ordinal)), sw.ElapsedMilliseconds, failed));
			LogService.Info(DebloatLog.Plan(st));
			return new ApplyResult(failed.Count == 0, flag10, (failed.Count == 0) ? null : string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), failed));
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpR() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			return new ApplyResult(Ok: false, NeedsReboot: false, ex.GetType().Name);
		}
		finally
		{
			_gate.Release();
			this.StateChanged?.Invoke();
		}
	}

	public async Task<ApplyResult> RestoreAllAsync()
	{
		ApplyResult applyResult = await ApplyAsync(new ApplyPlan(Merge: false, Services: false, KeepPrinter: false, KeepBluetooth: false, KeepXbox: false, Sleep: false, Array.Empty<string>()), makeRestorePoint: false).ConfigureAwait(continueOnCapturedContext: false);
		RestoreUserSide(_settings);
		DebloatState debloat = _settings.Settings.Debloat;
		if ((debloat?.DisabledStartup.Count ?? 0) > 0)
		{
			applyResult = applyResult with
			{
				Ok = false,
				Failed = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), new string[2]
				{
					applyResult.Failed,
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpO()
				}.Where((string x) => !string.IsNullOrEmpty(x)))
			};
		}
		LogService.Info(DebloatLog.Restore(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KE(), applyResult.Ok, (debloat?.AppliedServices.Count ?? 0) + (debloat?.AppliedPolicies.Count ?? 0) + (debloat?.ThirdParty.Count ?? 0)));
		this.StateChanged?.Invoke();
		return applyResult;
	}

	public void CaptureBootSampleIfDue()
	{
		DebloatState debloat = _settings.Settings.Debloat;
		if (debloat == null)
		{
			return;
		}
		DateTime dateTime = BootTimeUtc();
		double totalMinutes = (DateTime.UtcNow - dateTime).TotalMinutes;
		if (totalMinutes < 3.0 || totalMinutes > 20.0)
		{
			return;
		}
		bool flag = debloat.Merge || debloat.Services || debloat.Sleep || debloat.Chores || debloat.ThirdParty.Count > 0;
		DebloatSample debloatSample = (flag ? debloat.AfterBoot : debloat.Before);
		if (debloatSample == null || !debloatSample.AtBoot || !(debloatSample.WhenUtc > dateTime))
		{
			DebloatSample debloatSample2 = Sample();
			debloatSample2.AtBoot = true;
			if (flag)
			{
				debloat.AfterBoot = debloatSample2;
			}
			else
			{
				debloat.Before = debloatSample2;
			}
			_settings.Save();
			LogService.Info(DebloatLog.Sample(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH(), flag, totalMinutes, debloatSample2));
			LogService.Info(DebloatLog.Pair(debloat.Before, debloat.AfterBoot));
		}
	}

	public void LogStartupSnapshot()
	{
		DebloatState debloat = _settings.Settings.Debloat;
		if (debloat != null)
		{
			LogService.Info(DebloatLog.Pair(debloat.Before, debloat.AfterBoot));
			LogService.Info(DebloatLog.Plan(debloat));
		}
	}

	private async Task HealThirdPartyAsync()
	{
		DebloatState st = _settings.Settings.Debloat;
		if (st == null || st.ThirdParty.Count == 0)
		{
			return;
		}
		List<NetworkHelperClient.ThirdPartyDto> list = await _helper.ThirdPartyListAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (list != null && list.Count != 0)
		{
			HashSet<string> offered = new HashSet<string>(from i in list.Where(delegate(NetworkHelperClient.ThirdPartyDto i)
				{
					string risk = i.Risk;
					return (risk == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BwZ() || risk == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpd()) ? true : false;
				})
				select i.Key, StringComparer.OrdinalIgnoreCase);
			List<string> stale = st.ThirdParty.Where((string n) => !offered.Contains(n)).ToList();
			if (stale.Count != 0)
			{
				(bool, int, int) obj = await _helper.SvcStartRestoreAsync(stale).ConfigureAwait(continueOnCapturedContext: false);
				bool item = obj.Item1;
				int item2 = obj.Item3;
				st.ThirdParty = st.ThirdParty.Except<string>(stale, StringComparer.OrdinalIgnoreCase).ToList();
				_settings.Save();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpr());
				defaultInterpolatedStringHandler.AppendFormatted(stale.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpS());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gps());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
				defaultInterpolatedStringHandler.AppendFormatted(item2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW(), stale));
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				LogService.Info(DebloatLog.Heal(stale.Count, item, item2));
			}
		}
	}

	public async Task<bool> ReassertAtStartupAsync()
	{
		try
		{
			await HealThirdPartyAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpT() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		DebloatState debloat = _settings.Settings.Debloat;
		if (debloat == null || (!debloat.Merge && !debloat.Services && !debloat.Sleep && !debloat.Chores && debloat.ThirdParty.Count <= 0))
		{
			return false;
		}
		ObserveBoot(debloat);
		bool wasPending = MergeSeated() != debloat.MergeLive;
		bool hadMerge = debloat.Merge;
		ApplyResult applyResult = await ApplyAsync(new ApplyPlan(debloat.Merge, debloat.Services, debloat.KeepPrinter, debloat.KeepBluetooth, debloat.KeepXbox, debloat.Sleep, debloat.SleepApps.ToArray(), debloat.Chores, debloat.KeepSearch, debloat.KeepPrefetch, debloat.ThirdParty.ToArray()), makeRestorePoint: false).ConfigureAwait(continueOnCapturedContext: false);
		LogService.Info(DebloatLog.Reassert(applyResult.Ok, applyResult.NeedsReboot));
		return applyResult.Ok && applyResult.NeedsReboot && hadMerge && !wasPending;
	}

	private static void ObserveBoot(DebloatState st)
	{
		DateTime dateTime = BootTimeUtc();
		DateTime? mergeLiveBootUtc = st.MergeLiveBootUtc;
		if (mergeLiveBootUtc.HasValue)
		{
			DateTime valueOrDefault = mergeLiveBootUtc.GetValueOrDefault();
			if (Math.Abs((dateTime - valueOrDefault).TotalMinutes) < 2.0)
			{
				return;
			}
		}
		st.MergeLive = MergeSeated();
		st.MergeLiveBootUtc = dateTime;
	}

	private static bool HiddenRun(string name)
	{
		if (!name.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU(), StringComparison.OrdinalIgnoreCase))
		{
			return SleepApps.Any((SleepApp a) => a.RunPrefixes.Any((string p) => name.StartsWith(p, StringComparison.OrdinalIgnoreCase)));
		}
		return true;
	}

	public IReadOnlyList<StartupItem> ListStartup()
	{
		List<StartupItem> list = new List<StartupItem>();
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCz());
			using RegistryKey approved = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI());
			string[] array = registryKey?.GetValueNames() ?? Array.Empty<string>();
			foreach (string text in array)
			{
				if (!string.IsNullOrWhiteSpace(text) && !HiddenRun(text))
				{
					list.Add(new StartupItem(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuW() + text, text, RunEnabled(approved, text)));
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euw() + ex.Message);
		}
		return list.OrderBy<StartupItem, string>((StartupItem startupItem) => startupItem.Name, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static bool RunEnabled(RegistryKey? approved, string name)
	{
		if (approved?.GetValue(name) is byte[] array && array.Length != 0)
		{
			return (array[0] & 1) == 0;
		}
		return true;
	}

	public bool SetStartup(string id, bool enabled)
	{
		if (!id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuW(), StringComparison.Ordinal))
		{
			return false;
		}
		string text = id.Substring(4, id.Length - 4);
		if (HiddenRun(text))
		{
			return false;
		}
		AgentSettings settings = _settings.Settings;
		DebloatState debloatState2 = settings.Debloat ?? (settings.Debloat = new DebloatState());
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCz());
			if (registryKey == null || registryKey.GetValue(text) == null)
			{
				return false;
			}
			if (!WriteRunApproved(text, enabled))
			{
				return false;
			}
			if (enabled)
			{
				debloatState2.DisabledStartup.Remove(id);
			}
			else if (!debloatState2.DisabledStartup.Contains(id))
			{
				debloatState2.DisabledStartup.Add(id);
			}
			_settings.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuX() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DYH() + (enabled ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()));
			return true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuX() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG() + ex.Message);
			return false;
		}
	}

	internal static bool WriteRunApprovedForTest(string name, bool enabled)
	{
		return WriteRunApproved(name, enabled);
	}

	internal static bool RunEnabledForTest(string name)
	{
		using RegistryKey approved = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI());
		return RunEnabled(approved, name);
	}

	private static bool WriteRunApproved(string name, bool enabled)
	{
		using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI(), writable: true);
		if (registryKey == null)
		{
			return false;
		}
		byte[] array = new byte[12]
		{
			(byte)(enabled ? 2u : 3u),
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
		if (!enabled)
		{
			BitConverter.GetBytes(DateTime.UtcNow.ToFileTimeUtc()).CopyTo(array, 4);
		}
		registryKey.SetValue(name, array, RegistryValueKind.Binary);
		return RunEnabled(registryKey, name) == enabled;
	}

	private static void ApplySleepUserSide(DebloatState st, HashSet<string> sleepKeys)
	{
		SleepApp[] sleepApps = SleepApps;
		foreach (SleepApp sleepApp in sleepApps)
		{
			bool num = sleepKeys.Contains(sleepApp.Key);
			string tag = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eux() + sleepApp.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc();
			if (num)
			{
				string[] packages = sleepApp.Packages;
				foreach (string text in packages)
				{
					foreach (string item in EnabledPackageTasks(text))
					{
						if (SetPackageTask(text, item, enable: false))
						{
							AddOnce(st.DisabledStartup, tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuY() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + item);
						}
					}
				}
				foreach (string item2 in RunNamesWithPrefix(sleepApp.RunPrefixes))
				{
					using RegistryKey approved = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI());
					if (!RunEnabled(approved, item2))
					{
						continue;
					}
					try
					{
						if (WriteRunApproved(item2, enabled: false))
						{
							AddOnce(st.DisabledStartup, tag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuW() + item2);
						}
					}
					catch
					{
					}
				}
				continue;
			}
			foreach (string item3 in st.DisabledStartup.Where((string x) => x.StartsWith(tag, StringComparison.Ordinal)).ToList())
			{
				string text2 = item3;
				int length = tag.Length;
				if (RestoreOne(text2.Substring(length, text2.Length - length)))
				{
					st.DisabledStartup.Remove(item3);
				}
			}
		}
	}

	private static void AddOnce(List<string> l, string v)
	{
		if (!l.Contains(v))
		{
			l.Add(v);
		}
	}

	private static IEnumerable<string> RunNamesWithPrefix(string[] prefixes)
	{
		if (prefixes.Length == 0)
		{
			return Array.Empty<string>();
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bCz());
			return (registryKey?.GetValueNames() ?? Array.Empty<string>()).Where((string n) => prefixes.Any((string p) => n.StartsWith(p, StringComparison.OrdinalIgnoreCase))).ToArray();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private static IEnumerable<string> EnabledPackageTasks(string pfn)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euy() + pfn);
			if (registryKey == null)
			{
				return Array.Empty<string>();
			}
			List<string> list = new List<string>();
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
				if (registryKey2?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuZ()) is int num && num == 2)
				{
					list.Add(text);
				}
			}
			return list;
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	private static bool SetPackageTask(string pfn, string task, bool enable)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euy() + pfn + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ESH() + task, writable: true);
			if (enable && registryKey == null)
			{
				return true;
			}
			if (!(registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuZ()) is int num))
			{
				return false;
			}
			if (enable && num == 2)
			{
				return true;
			}
			if (enable ? (num != 1) : (num != 2))
			{
				return false;
			}
			registryKey.SetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuZ(), (!enable) ? 1 : 2, RegistryValueKind.DWord);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool RestoreOne(string id)
	{
		try
		{
			if (id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuW(), StringComparison.Ordinal))
			{
				string name = id.Substring(4, id.Length - 4);
				using RegistryKey approved = Registry.CurrentUser.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bcI());
				return RunEnabled(approved, name) || WriteRunApproved(name, enabled: true);
			}
			if (id.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuY(), StringComparison.Ordinal))
			{
				string[] array = id.Substring(4, id.Length - 4).Split('|');
				if (array.Length == 2)
				{
					return SetPackageTask(array[0], array[1], enable: true);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Euz() + id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG() + ex.Message);
		}
		return false;
	}

	public static int RestoreUserSide(AgentSettingsService settings)
	{
		DebloatState debloat = settings.Settings.Debloat;
		if (debloat == null || debloat.DisabledStartup.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (string item in debloat.DisabledStartup.ToList())
		{
			string id;
			if (!item.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eux(), StringComparison.Ordinal))
			{
				id = item;
			}
			else
			{
				string text = item;
				int num2 = item.IndexOf('|') + 1;
				id = text.Substring(num2, text.Length - num2);
			}
			if (RestoreOne(id))
			{
				debloat.DisabledStartup.Remove(item);
				num++;
			}
			else
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVA() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVa());
			}
		}
		settings.Save(durable: true);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVB());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVb());
		defaultInterpolatedStringHandler.AppendFormatted(debloat.DisabledStartup.Count);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return num;
	}

	public static DebloatSample Sample()
	{
		DebloatSample debloatSample = new DebloatSample
		{
			WhenUtc = DateTime.UtcNow
		};
		HashSet<int> hashSet = new HashSet<int>();
		try
		{
			Process[] processes = Process.GetProcesses();
			debloatSample.Processes = processes.Length;
			Process[] array = processes;
			foreach (Process process in array)
			{
				try
				{
					if (process.SessionId == 0 && process.Id > 4)
					{
						hashSet.Add(process.Id);
					}
				}
				catch
				{
				}
				process.Dispose();
			}
			debloatSample.SysProcesses = hashSet.Count;
		}
		catch
		{
		}
		MemoryStatusEx memoryStatusEx = default(MemoryStatusEx);
		memoryStatusEx.Length = (uint)Marshal.SizeOf<MemoryStatusEx>();
		MemoryStatusEx buffer = memoryStatusEx;
		if (GlobalMemoryStatusEx(ref buffer))
		{
			debloatSample.RamInUseBytes = (long)(buffer.TotalPhys - buffer.AvailPhys);
		}
		try
		{
			InstanceDataCollectionCollection instanceDataCollectionCollection = new PerformanceCounterCategory(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVC()).ReadCategory();
			InstanceDataCollection instanceDataCollection = instanceDataCollectionCollection[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVc()];
			InstanceDataCollection instanceDataCollection2 = instanceDataCollectionCollection[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVD()];
			long num = 0L;
			foreach (DictionaryEntry item in instanceDataCollection)
			{
				string text = (string)item.Key;
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVd()) && !(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvo()) && hashSet.Contains((int)((InstanceData)item.Value).RawValue) && instanceDataCollection2.Contains(text))
				{
					num += instanceDataCollection2[text].RawValue;
				}
			}
			debloatSample.SysRamBytes = num;
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVE() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		return debloatSample;
	}

	private static DateTime BootTimeUtc()
	{
		return DateTime.UtcNow - TimeSpan.FromMilliseconds(Environment.TickCount64);
	}

	private static bool MergeSeated()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVe() + StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVF());
			return registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVf()) is int num && num == 1;
		}
		catch
		{
			return false;
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
