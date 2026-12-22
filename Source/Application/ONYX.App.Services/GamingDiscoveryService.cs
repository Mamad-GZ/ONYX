using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class GamingDiscoveryService : IDisposable
{
	private sealed class TrackedApp
	{
		public string AppKey = string.Empty;

		public string DisplayName = string.Empty;

		public string ExeName = string.Empty;

		public string Publisher = string.Empty;

		public string PathHash = string.Empty;

		public string FullPath = string.Empty;

		public bool IsMicrosoft;

		public int Connections;

		public bool Reported;

		public int LastReportedConnections = -1;
	}

	private sealed class ProcMeta
	{
		public string ExeName = string.Empty;

		public string Publisher = string.Empty;

		public string PathHash = string.Empty;

		public string FullPath = string.Empty;
	}

	private struct MIB_TCPROW_OWNER_PID
	{
		public uint state;

		public uint localAddr;

		public uint localPort;

		public uint remoteAddr;

		public uint remotePort;

		public uint owningPid;
	}

	private struct MIB_TCP6ROW_OWNER_PID
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] localAddr;

		public uint localScopeId;

		public uint localPort;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] remoteAddr;

		public uint remoteScopeId;

		public uint remotePort;

		public uint state;

		public uint owningPid;
	}

	private struct MIB_UDPROW_OWNER_PID
	{
		public uint localAddr;

		public uint localPort;

		public uint owningPid;
	}

	private struct MIB_UDP6ROW_OWNER_PID
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public byte[] localAddr;

		public uint localScopeId;

		public uint localPort;

		public uint owningPid;
	}

	public sealed record ScanHit(string ExeName, string Publisher, string PathHash, string FullPath)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvh());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvI());
			builder.Append((object?)ExeName);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBm());
			builder.Append((object?)Publisher);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eBN());
			builder.Append((object?)PathHash);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvi());
			builder.Append((object?)FullPath);
			return true;
		}
	}

	private const int SampleIntervalMs = 20000;

	private const int ReportMinIntervalSeconds = 60;

	private const int StatePollIntervalSeconds = 20;

	private const int MaxAppsPerReport = 60;

	private const int MaxTrackedApps = 300;

	private readonly AgentSettingsService _settings;

	private readonly ServerApiClient _api;

	private readonly GameTrackerService _gameTracker;

	private readonly NetworkEnforcementService _enforcement;

	private readonly Timer _timer;

	private bool _busy;

	private long _trackedSessionId;

	private DateTime _lastReportUtc = DateTime.MinValue;

	private DateTime _lastStatePollUtc = DateTime.MinValue;

	private bool _dirty;

	private int _discovered;

	private int _discoveredMs;

	private readonly Dictionary<string, TrackedApp> _apps = new Dictionary<string, TrackedApp>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<int, ProcMeta?> _pidCache = new Dictionary<int, ProcMeta>();

	private const int AF_INET = 2;

	private const int AF_INET6 = 23;

	private const int TCP_TABLE_OWNER_PID_CONNECTIONS = 4;

	private const int UDP_TABLE_OWNER_PID = 1;

	public GamingDiscoveryService(AgentSettingsService settings, ServerApiClient api, GameTrackerService gameTracker, NetworkEnforcementService enforcement)
	{
		_settings = settings;
		_api = api;
		_gameTracker = gameTracker;
		_enforcement = enforcement;
		_timer = new Timer
		{
			Interval = 20000
		};
		_timer.Tick += async delegate
		{
			await TickAsync();
		};
	}

	public void Start()
	{
		if (!_timer.Enabled)
		{
			_timer.Start();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddS());
		}
	}

	public void Stop()
	{
		if (_timer.Enabled)
		{
			_timer.Stop();
			ResetSession();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dds());
		}
	}

	private void ResetSession()
	{
		_trackedSessionId = 0L;
		_pidCache.Clear();
	}

	private async Task TickAsync()
	{
		if (_busy)
		{
			return;
		}
		_busy = true;
		try
		{
			_gameTracker.RefreshLocalGamingState();
			await _enforcement.RefreshCapabilityAsync();
			GamingStateDto gamingState = _gameTracker.GamingState;
			string text = (gamingState?.EnforcementScope ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxV()).Trim();
			bool flag = gamingState != null && gamingState.Enabled == 1 && text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI();
			long activeServerSessionId = _gameTracker.ActiveServerSessionId;
			SampleConnections();
			if (_discovered > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvJ());
				defaultInterpolatedStringHandler.AppendFormatted(_discovered);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvj());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
				defaultInterpolatedStringHandler.AppendFormatted(_discoveredMs);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvK());
				defaultInterpolatedStringHandler.AppendFormatted(_apps.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvk());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				_discovered = 0;
				_discoveredMs = 0;
			}
			PersistDiscoveredApps();
			if (activeServerSessionId <= 0 && !flag)
			{
				if (_trackedSessionId != 0L)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvL());
				}
				ResetSession();
				if (_enforcement.AppliedCount > 0)
				{
					await _enforcement.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tK());
				}
				return;
			}
			if (activeServerSessionId > 0 && activeServerSessionId != _trackedSessionId)
			{
				ResetSession();
				_trackedSessionId = activeServerSessionId;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvl());
				defaultInterpolatedStringHandler2.AppendFormatted(activeServerSessionId);
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			if (gamingState == null || gamingState.Enabled != 1)
			{
				if (_enforcement.AppliedCount > 0)
				{
					await _enforcement.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvM());
				}
				return;
			}
			List<(string, string, bool)> list = (from a in _apps.Values
				where a.FullPath.Length > 0
				select (AppKey: a.AppKey, FullPath: a.FullPath, IsMicrosoft: a.IsMicrosoft)).ToList();
			HashSet<string> hashSet = new HashSet<string>(list.Select<(string, string, bool), string>(((string AppKey, string FullPath, bool IsMicrosoft) d) => d.AppKey), StringComparer.OrdinalIgnoreCase);
			foreach (var (text4, text5) in _settings.Settings.KnownAppPaths)
			{
				if (hashSet.Contains(text4) || text5.Length == 0)
				{
					continue;
				}
				try
				{
					if (!File.Exists(text5))
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				list.Add((text4, text5, false));
			}
			await _enforcement.SyncAsync(activeServerSessionId, gamingState, list, _gameTracker.GetNeverBlockExeNames());
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvm(), ex);
		}
		finally
		{
			_busy = false;
		}
	}

	private void RememberPath(string appKey, string fullPath)
	{
		if (appKey.Length == 0 || fullPath.Length == 0)
		{
			return;
		}
		try
		{
			Dictionary<string, string> knownAppPaths = _settings.Settings.KnownAppPaths;
			if ((!knownAppPaths.TryGetValue(appKey, out var value) || !string.Equals(value, fullPath, StringComparison.OrdinalIgnoreCase)) && knownAppPaths.Count < 600)
			{
				knownAppPaths[appKey] = fullPath;
				_settings.Save();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddT() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public async Task<bool> ForceStateSyncAsync()
	{
		_gameTracker.RefreshLocalGamingState();
		await TickAsync();
		return true;
	}

	private void SampleConnections()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in EnumerateConnectionOwnerPids())
		{
			dictionary.TryGetValue(item, out var value);
			dictionary[item] = value + 1;
		}
		int processId = Environment.ProcessId;
		foreach (var (num3, num4) in dictionary)
		{
			if (num3 <= 4 || num3 == processId)
			{
				continue;
			}
			ProcMeta procMeta = GetProcMeta(num3);
			if (procMeta == null || procMeta.ExeName.Length == 0)
			{
				continue;
			}
			bool flag = procMeta.Publisher.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddt(), StringComparison.OrdinalIgnoreCase);
			string text = BuildAppKey(procMeta);
			if (!_apps.TryGetValue(text, out var value2))
			{
				if (_apps.Count >= 300)
				{
					continue;
				}
				value2 = new TrackedApp
				{
					AppKey = text,
					DisplayName = procMeta.ExeName,
					ExeName = procMeta.ExeName,
					Publisher = procMeta.Publisher,
					PathHash = procMeta.PathHash,
					FullPath = procMeta.FullPath,
					IsMicrosoft = flag
				};
				_apps[text] = value2;
				_dirty = true;
				RememberPath(text, procMeta.FullPath);
				_discovered++;
				_discoveredMs += (flag ? 1 : 0);
				AppIconCacheService.Instance.EnsureIcon(text, procMeta.FullPath);
			}
			if (num4 > value2.Connections)
			{
				value2.Connections = num4;
				if (value2.Reported && num4 > value2.LastReportedConnections)
				{
					_dirty = true;
				}
			}
		}
	}

	private static IEnumerable<int> EnumerateConnectionOwnerPids()
	{
		List<int> list = new List<int>(128);
		CollectTable(2, isTcp: true, list);
		CollectTable(23, isTcp: true, list);
		CollectTable(2, isTcp: false, list);
		CollectTable(23, isTcp: false, list);
		return list;
	}

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetExtendedTcpTable(nint pTcpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, uint reserved);

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetExtendedUdpTable(nint pUdpTable, ref int pdwSize, bool bOrder, int ulAf, int tableClass, uint reserved);

	private static void CollectTable(int af, bool isTcp, List<int> into)
	{
		int pdwSize = 0;
		if (!isTcp)
		{
			GetExtendedUdpTable(IntPtr.Zero, ref pdwSize, bOrder: false, af, 1, 0u);
		}
		else
		{
			GetExtendedTcpTable(IntPtr.Zero, ref pdwSize, bOrder: false, af, 4, 0u);
		}
		if (pdwSize <= 0)
		{
			return;
		}
		nint num = Marshal.AllocHGlobal(pdwSize);
		try
		{
			if ((isTcp ? GetExtendedTcpTable(num, ref pdwSize, bOrder: false, af, 4, 0u) : GetExtendedUdpTable(num, ref pdwSize, bOrder: false, af, 1, 0u)) != 0)
			{
				return;
			}
			int num2 = Marshal.ReadInt32(num);
			nint num3 = IntPtr.Add(num, 4);
			for (int i = 0; i < num2; i++)
			{
				if (isTcp && af == 2)
				{
					MIB_TCPROW_OWNER_PID mIB_TCPROW_OWNER_PID = Marshal.PtrToStructure<MIB_TCPROW_OWNER_PID>(num3);
					if (!IsLoopbackV4(mIB_TCPROW_OWNER_PID.remoteAddr))
					{
						into.Add((int)mIB_TCPROW_OWNER_PID.owningPid);
					}
					num3 = IntPtr.Add(num3, Marshal.SizeOf<MIB_TCPROW_OWNER_PID>());
				}
				else if (isTcp)
				{
					MIB_TCP6ROW_OWNER_PID mIB_TCP6ROW_OWNER_PID = Marshal.PtrToStructure<MIB_TCP6ROW_OWNER_PID>(num3);
					if (!IsLoopbackV6(mIB_TCP6ROW_OWNER_PID.remoteAddr))
					{
						into.Add((int)mIB_TCP6ROW_OWNER_PID.owningPid);
					}
					num3 = IntPtr.Add(num3, Marshal.SizeOf<MIB_TCP6ROW_OWNER_PID>());
				}
				else if (af == 2)
				{
					into.Add((int)Marshal.PtrToStructure<MIB_UDPROW_OWNER_PID>(num3).owningPid);
					num3 = IntPtr.Add(num3, Marshal.SizeOf<MIB_UDPROW_OWNER_PID>());
				}
				else
				{
					into.Add((int)Marshal.PtrToStructure<MIB_UDP6ROW_OWNER_PID>(num3).owningPid);
					num3 = IntPtr.Add(num3, Marshal.SizeOf<MIB_UDP6ROW_OWNER_PID>());
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static bool IsLoopbackV4(uint addrNetworkOrder)
	{
		return (addrNetworkOrder & 0xFF) == 127;
	}

	private static bool IsLoopbackV6(byte[] addr)
	{
		try
		{
			return new IPAddress(addr).Equals(IPAddress.IPv6Loopback);
		}
		catch
		{
			return false;
		}
	}

	private ProcMeta? GetProcMeta(int pid)
	{
		if (_pidCache.TryGetValue(pid, out ProcMeta value))
		{
			return value;
		}
		if (_pidCache.Count > 2000)
		{
			_pidCache.Clear();
		}
		ProcMeta procMeta = null;
		try
		{
			using Process process = Process.GetProcessById(pid);
			string text = (process.ProcessName ?? string.Empty).Trim();
			if (text.Length > 0)
			{
				if (!text.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase))
				{
					text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN();
				}
				string text2 = string.Empty;
				string text3 = string.Empty;
				try
				{
					text2 = process.MainModule?.FileName ?? string.Empty;
				}
				catch
				{
				}
				if (text2.Length == 0)
				{
					text2 = TryGetProcessPath(pid);
				}
				if (text2.Length > 0)
				{
					try
					{
						text3 = FileVersionInfo.GetVersionInfo(text2).CompanyName ?? string.Empty;
					}
					catch
					{
					}
				}
				procMeta = new ProcMeta
				{
					ExeName = Clip(text.ToLowerInvariant(), 80),
					Publisher = Clip(text3.Trim(), 120),
					PathHash = ((text2.Length > 0) ? Sha16(text2.ToLowerInvariant()) : string.Empty),
					FullPath = text2
				};
			}
		}
		catch
		{
		}
		_pidCache[pid] = procMeta;
		return procMeta;
	}

	private static string TryGetProcessPath(int pid)
	{
		return ProcessPath.Of(pid);
	}

	private static string BuildAppKey(ProcMeta meta)
	{
		string text = new string((from ch in meta.Publisher.ToLowerInvariant()
			where char.IsLetterOrDigit(ch) || ch == '.'
			select ch).ToArray());
		if (text.Length > 24)
		{
			text = text.Substring(0, 24);
		}
		string text2 = ((meta.PathHash.Length > 0) ? meta.PathHash : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddU());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(meta.ExeName);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted(text2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
		defaultInterpolatedStringHandler.AppendFormatted((text.Length > 0) ? text : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
		string text3 = new string(defaultInterpolatedStringHandler.ToStringAndClear().Where(delegate(char ch)
		{
			bool flag = char.IsAsciiLetterOrDigit(ch);
			if (!flag)
			{
				bool flag2;
				switch (ch)
				{
				case '-':
				case '.':
				case '_':
				case '|':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			return flag;
		}).ToArray());
		if (text3.Length < 4)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddu() + text2;
		}
		return text3;
	}

	private static string Sha16(string value)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).Substring(0, 16).ToLowerInvariant();
	}

	private static string Clip(string value, int max)
	{
		if (value.Length > max)
		{
			return value.Substring(0, max);
		}
		return value;
	}

	private void PersistDiscoveredApps()
	{
		try
		{
			List<NetAppRecord> discoveredNetApps = _settings.Settings.DiscoveredNetApps;
			Dictionary<string, NetAppRecord> dictionary = new Dictionary<string, NetAppRecord>(StringComparer.OrdinalIgnoreCase);
			foreach (NetAppRecord item in discoveredNetApps)
			{
				if (item.AppKey.Length > 0)
				{
					dictionary[item.AppKey] = item;
				}
			}
			bool flag = false;
			foreach (TrackedApp value2 in _apps.Values)
			{
				if (value2.AppKey.Length != 0)
				{
					if (!dictionary.TryGetValue(value2.AppKey, out var value))
					{
						value = new NetAppRecord
						{
							AppKey = value2.AppKey
						};
						discoveredNetApps.Add(value);
						dictionary[value2.AppKey] = value;
						flag = true;
					}
					if (value.DisplayName != value2.DisplayName || value.ExeName != value2.ExeName || value.Publisher != value2.Publisher || value.IsMicrosoft != value2.IsMicrosoft)
					{
						value.DisplayName = value2.DisplayName;
						value.ExeName = value2.ExeName;
						value.Publisher = value2.Publisher;
						value.IsMicrosoft = value2.IsMicrosoft;
						flag = true;
					}
				}
			}
			if (flag)
			{
				_settings.Save();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddV() + ex.Message);
		}
	}

	public static List<ScanHit> CollectVendorCandidates()
	{
		Dictionary<string, ScanHit> hits = new Dictionary<string, ScanHit>(StringComparer.OrdinalIgnoreCase);
		string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			try
			{
				if (process.Id > 4 && process.Id != Environment.ProcessId)
				{
					string text = string.Empty;
					try
					{
						text = process.MainModule?.FileName ?? string.Empty;
					}
					catch
					{
					}
					if (text.Length == 0)
					{
						text = TryGetProcessPath(process.Id);
					}
					TryAdd(text);
				}
			}
			catch
			{
			}
			finally
			{
				process.Dispose();
			}
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddv());
			string[] array = registryKey?.GetSubKeyNames() ?? Array.Empty<string>();
			foreach (string name in array)
			{
				try
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
					if (registryKey2?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddW()) is string { Length: >0 } text2)
					{
						TryAdd(ExtractExePath(text2));
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return hits.Values.ToList();
		void TryAdd(string path)
		{
			try
			{
				if (path.Length != 0 && !hits.ContainsKey(path) && File.Exists(path) && (win.Length <= 0 || !path.StartsWith(win, StringComparison.OrdinalIgnoreCase)))
				{
					string text3 = Path.GetFileName(path).ToLowerInvariant();
					if (text3.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase))
					{
						string text4 = string.Empty;
						try
						{
							text4 = (FileVersionInfo.GetVersionInfo(path).CompanyName ?? string.Empty).Trim();
						}
						catch
						{
						}
						if (text4.Length != 0 && VendorSoftwareService.VendorKeyOf(text4) != null && !text4.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddt(), StringComparison.OrdinalIgnoreCase))
						{
							hits[path] = new ScanHit(Clip(text3, 80), Clip(text4, 120), Sha16(path.ToLowerInvariant()), path);
						}
					}
				}
			}
			catch
			{
			}
		}
	}

	private static string ExtractExePath(string imagePath)
	{
		try
		{
			string text = Environment.ExpandEnvironmentVariables(imagePath.Trim());
			if (text.StartsWith('"'))
			{
				int num = text.IndexOf('"', 1);
				return (num > 1) ? text.Substring(1, num - 1) : string.Empty;
			}
			int num2 = text.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase);
			return (num2 > 0) ? text.Substring(0, num2 + 4) : string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public int ApplyScan(IEnumerable<ScanHit> hits)
	{
		int num = 0;
		List<(string Key, string Path)> newPaths = new List<(string, string)>();
		foreach (ScanHit hit in hits)
		{
			ProcMeta procMeta = new ProcMeta
			{
				ExeName = hit.ExeName,
				Publisher = hit.Publisher,
				PathHash = hit.PathHash,
				FullPath = hit.FullPath
			};
			string text = BuildAppKey(procMeta);
			if (!_apps.ContainsKey(text))
			{
				if (_apps.Count >= 300)
				{
					break;
				}
				_apps[text] = new TrackedApp
				{
					AppKey = text,
					DisplayName = procMeta.ExeName,
					ExeName = procMeta.ExeName,
					Publisher = procMeta.Publisher,
					PathHash = procMeta.PathHash,
					FullPath = procMeta.FullPath,
					IsMicrosoft = false
				};
				num++;
				RememberPath(text, procMeta.FullPath);
				newPaths.Add((text, procMeta.FullPath));
			}
		}
		if (num > 0)
		{
			PersistDiscoveredApps();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddw());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddX());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			Task.Run(delegate
			{
				foreach (var (appKey, fullPath) in newPaths)
				{
					AppIconCacheService.Instance.EnsureIcon(appKey, fullPath);
				}
			});
		}
		MergePoorRecords();
		return num;
	}

	private void MergePoorRecords()
	{
		try
		{
			List<NetAppRecord> discoveredNetApps = _settings.Settings.DiscoveredNetApps;
			Dictionary<string, NetAppRecord> rich = new Dictionary<string, NetAppRecord>(StringComparer.OrdinalIgnoreCase);
			foreach (NetAppRecord item in discoveredNetApps)
			{
				if (item.Publisher.Length > 0 && item.ExeName.Length > 0 && !rich.ContainsKey(item.ExeName))
				{
					rich[item.ExeName] = item;
				}
			}
			bool flag = false;
			foreach (NetAppRecord item2 in discoveredNetApps.Where((NetAppRecord r) => r.Publisher.Length == 0 && r.ExeName.Length > 0 && rich.ContainsKey(r.ExeName)).ToList())
			{
				NetAppRecord netAppRecord = rich[item2.ExeName];
				if (netAppRecord == item2)
				{
					continue;
				}
				foreach (LocalGamingProfile gamingProfile in _settings.Settings.GamingProfiles)
				{
					if (gamingProfile.BlockedKeys.Remove(item2.AppKey) && !gamingProfile.BlockedKeys.Contains(netAppRecord.AppKey))
					{
						gamingProfile.BlockedKeys.Add(netAppRecord.AppKey);
					}
				}
				discoveredNetApps.Remove(item2);
				_apps.Remove(item2.AppKey);
				_settings.Settings.KnownAppPaths.Remove(item2.AppKey);
				flag = true;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddx() + item2.AppKey + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx() + netAppRecord.AppKey);
			}
			if (flag)
			{
				_settings.Save();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddY() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	public void Dispose()
	{
		_timer.Stop();
		_timer.Dispose();
	}
}
