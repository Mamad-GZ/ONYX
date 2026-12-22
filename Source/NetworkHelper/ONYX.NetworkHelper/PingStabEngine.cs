using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Threading;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public sealed class PingStabEngine : IDisposable
{
	internal sealed class HogSnap
	{
		public string Exe = "";

		public string Path = "";

		public string Name = "";

		public double UpMbps;

		public double DownMbps;

		public double UpWireMbps;

		public string State = "free";

		public double CapMbps;
	}

	private sealed class TcpView
	{
		public readonly Dictionary<uint, int> Listeners = new Dictionary<uint, int>();

		public readonly Dictionary<uint, HashSet<int>> LoopClients = new Dictionary<uint, HashSet<int>>();

		public readonly List<(int Pid, uint RemotePort)> LoopConns = new List<(int, uint)>();

		private readonly Dictionary<(int, uint, uint), int> _fan = new Dictionary<(int, uint, uint), int>();

		public void NoteEstab(int pid, uint remoteAddr, uint remotePort)
		{
			if ((remoteAddr & 0xFF) == 127)
			{
				if (!LoopClients.TryGetValue(remotePort, out HashSet<int> value))
				{
					value = (LoopClients[remotePort] = new HashSet<int>());
				}
				value.Add(pid);
				LoopConns.Add((pid, remotePort));
			}
			else
			{
				(int, uint, uint) key = (pid, remoteAddr, remotePort);
				_fan.TryGetValue(key, out var value2);
				_fan[key] = value2 + 1;
			}
		}

		public List<int> FanOut(int min)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<(int, uint, uint), int> item in _fan)
			{
				if (item.Value >= min && !list.Contains(item.Key.Item1))
				{
					list.Add(item.Key.Item1);
				}
			}
			return list;
		}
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

	private sealed class TargetStat
	{
		public readonly Queue<(long At, double Ms)> Win = new Queue<(long, double)>();

		public readonly List<double> Hist = new List<double>();

		public double Base;

		public double Now;

		public long LastAtMs;
	}

	private const int LoopMs = 500;

	private const long DeadmanMs = 15000L;

	private const double ManualJoinMbps = 0.05;

	private const int ManualMaxTargets = 8;

	private readonly object _gate = new object();

	private volatile bool _running;

	private Thread? _loop;

	private Thread? _rttThread;

	private bool _enabled;

	private bool _gameActive;

	private string _gameExe = "";

	private string _gameName = "";

	private HashSet<string> _protectedExes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private long _lastConfigMs = Environment.TickCount64;

	private double _manualUpMbps = 3.0;

	private readonly Dictionary<string, long> _manualSeen = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private string _phase = "idle";

	private long _protectSinceMs;

	private bool _vpnDetected;

	private List<HogSnap> _hogs = new List<HogSnap>();

	private List<HogSnap> _hogsUi = new List<HogSnap>();

	private readonly Dictionary<string, (HogSnap Snap, long AtMs)> _hogHold = new Dictionary<string, (HogSnap, long)>(StringComparer.OrdinalIgnoreCase);

	private const long HogHoldMs = 4000L;

	private readonly ConcurrentQueue<(string Target, int Ms, long At)> _rttInbox = new ConcurrentQueue<(string, int, long)>();

	private double _rttNowMs;

	private double _rttBaseMs;

	private long _lastRttAtMs;

	private bool _fakeRttLogged;

	private string _blockReason = "";

	private int _noEffectTicks;

	private long _noEffectUntilMs;

	private const int NoEffectTicks = 10;

	private Dictionary<string, (long Up, long Down, long LoUp)> _lastPeek = new Dictionary<string, (long, long, long)>(StringComparer.Ordinal);

	private long _lastPeekMs;

	private long _lastDiagMs;

	private bool _sessInGame;

	private long _sessStartMs;

	private string _sessGameName = "";

	private readonly Dictionary<string, long[]> _sessAgg = new Dictionary<string, long[]>(StringComparer.OrdinalIgnoreCase);

	private readonly List<PingStabSessionDto> _history = new List<PingStabSessionDto>();

	private const int HistoryMax = 20;

	private bool _historyLoaded;

	private long _carrierAtMs;

	private HashSet<string> _carrierCache = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private bool _gameInTunnel;

	private bool _carrierShapable;

	private bool _lastCarrierShapable;

	private const int AF_INET = 2;

	private const int TCP_TABLE_OWNER_PID_ALL = 5;

	private static readonly string[] RttTargets = new string[3] { "1.1.1.1", "8.8.8.8", "9.9.9.9" };

	private readonly Dictionary<string, TargetStat> _perTarget = new Dictionary<string, TargetStat>(StringComparer.Ordinal);

	private string _physIp = "";

	private long _physAtMs;

	public static PingStabEngine? Instance { get; private set; }

	public bool Running => _running;

	private bool CarrierShapable => _carrierShapable;

	private static string HistoryPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "pingstab-history.json");

	public static PingStabEngine StartShared()
	{
		PingStabEngine? pingStabEngine = (Instance = new PingStabEngine());
		pingStabEngine.Start();
		return pingStabEngine;
	}

	public void Start()
	{
		if (!_running)
		{
			_running = true;
			PingStabQos.Start();
			LoadHistory();
			_loop = new Thread(LoopBody)
			{
				IsBackground = true,
				Name = "PingStabEngine"
			};
			_loop.Start();
			_rttThread = new Thread(RttLoop)
			{
				IsBackground = true,
				Name = "PingStabRtt"
			};
			_rttThread.Start();
			HelperLog.Info("pingstab engine started (per-exe QoS actuator, no packet driver)");
		}
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_loop?.Join(1500);
		}
		catch
		{
		}
		try
		{
			_rttThread?.Join(1500);
		}
		catch
		{
		}
		try
		{
			PingStabQos.ClearAll();
		}
		catch
		{
		}
		try
		{
			PingStabQos.Stop();
		}
		catch
		{
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void Configure(bool enabled, bool gameActive, string? gameName, string? gameExe, IEnumerable<string>? protectedExes, double manualUpMbps = 3.0)
	{
		lock (_gate)
		{
			bool enabled2 = _enabled;
			_enabled = enabled;
			_manualUpMbps = Math.Clamp(double.IsFinite(manualUpMbps) ? manualUpMbps : 3.0, 0.512, 50.0);
			_gameActive = gameActive;
			_gameName = gameName ?? "";
			_gameExe = gameExe ?? "";
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in protectedExes ?? Enumerable.Empty<string>())
			{
				if (!string.IsNullOrWhiteSpace(item))
				{
					string text = item.Trim();
					hashSet.Add(text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? text : (text + ".exe"));
				}
			}
			if (_gameExe.Length > 0)
			{
				hashSet.Add(_gameExe);
			}
			_protectedExes = hashSet;
			_lastConfigMs = Environment.TickCount64;
			if (enabled2 && !enabled)
			{
				ResetProtection();
			}
		}
	}

	public PingStabStatusDto ToDto()
	{
		lock (_gate)
		{
			string note = "";
			if (_enabled && _gameActive && _phase == "blocked")
			{
				note = ((_blockReason.Length > 0) ? _blockReason : PingStabQos.LastError);
			}
			return new PingStabStatusDto
			{
				Enabled = _enabled,
				Phase = _phase,
				Note = note,
				Vpn = _vpnDetected,
				GameActive = _gameActive,
				GameName = _gameName,
				GameExe = _gameExe,
				RttBaseMs = (int)Math.Round(_rttBaseMs),
				RttNowMs = (int)Math.Round(_rttNowMs),
				AddedMs = ((_rttBaseMs > 0.0) ? ((int)Math.Round(Math.Max(0.0, _rttNowMs - _rttBaseMs))) : 0),
				ManualUpMbps = Math.Round(_manualUpMbps, 2),
				ManualLocked = _manualSeen.Count,
				ProtectedSec = (int)((_protectSinceMs > 0) ? ((Environment.TickCount64 - _protectSinceMs) / 1000) : 0),
				Hogs = _hogsUi.Select((HogSnap h) => new PingStabHogDto
				{
					Name = h.Name,
					Exe = h.Exe,
					UpMbps = Math.Round(h.UpMbps, 2),
					DownMbps = Math.Round(h.DownMbps, 2),
					State = h.State,
					CapMbps = Math.Round(h.CapMbps, 2)
				}).ToList(),
				History = _history.Select((PingStabSessionDto s) => new PingStabSessionDto
				{
					Game = s.Game,
					EndedTs = s.EndedTs,
					DurationSec = s.DurationSec,
					Apps = s.Apps
				}).ToList()
			};
		}
	}

	private void LoopBody()
	{
		while (_running)
		{
			long tickCount = Environment.TickCount64;
			try
			{
				Tick();
			}
			catch (Exception ex)
			{
				HelperLog.Warn("pingstab tick: " + ex.GetType().Name + " " + ex.Message);
			}
			int millisecondsTimeout = Math.Max(50, 500 - (int)(Environment.TickCount64 - tickCount));
			try
			{
				Thread.Sleep(millisecondsTimeout);
			}
			catch
			{
			}
		}
	}

	private void Tick()
	{
		bool enabled;
		bool gameActive;
		HashSet<string> protectedExes;
		lock (_gate)
		{
			if (_enabled && Environment.TickCount64 - _lastConfigMs > 15000)
			{
				HelperLog.Warn("pingstab deadman: no config from app; disabling + clearing policies");
				_enabled = false;
				ResetProtection();
			}
			enabled = _enabled;
			gameActive = _gameActive;
			protectedExes = _protectedExes;
		}
		if (!enabled)
		{
			lock (_gate)
			{
				_phase = "idle";
				TrackSession(inGame: false);
				return;
			}
		}
		bool vpnDetected = VpnActive();
		List<HogSnap> hogs = SampleHogs();
		lock (_gate)
		{
			_vpnDetected = vpnDetected;
			_hogs = hogs;
			ConsumeRttSamples();
			Control(gameActive, protectedExes);
			BuildUiHogs();
			TrackSession(gameActive);
		}
	}

	private void Control(bool gameActive, HashSet<string> protectedExes)
	{
		if (!gameActive)
		{
			_phase = "watching";
			_protectSinceMs = 0L;
			CarrierPids(protectedExes);
			_manualSeen.Clear();
			if (PingStabQos.HasAny)
			{
				PingStabQos.ClearAll();
			}
			return;
		}
		if (_protectSinceMs == 0L)
		{
			_protectSinceMs = Environment.TickCount64;
		}
		if (Environment.TickCount64 < _noEffectUntilMs)
		{
			_phase = "blocked";
			_blockReason = "policy_no_effect";
			if (PingStabQos.HasAny)
			{
				PingStabQos.ClearAll();
			}
			LabelHogs(null);
		}
		else if (protectedExes.Count == 0)
		{
			if (PingStabQos.HasAny)
			{
				PingStabQos.ClearAll();
			}
			_phase = "blocked";
			_blockReason = "no_protected_set";
			LabelHogs(null);
		}
		else
		{
			ControlManual(protectedExes);
		}
	}

	private void ControlManual(HashSet<string> protectedExes)
	{
		long tickCount = Environment.TickCount64;
		HashSet<string> hashSet = CarrierPids(protectedExes);
		long num = (long)Math.Max(512000.0, _manualUpMbps * 1000000.0);
		foreach (HogSnap hog in _hogs)
		{
			if (hog.Path.Length != 0 && !protectedExes.Contains(hog.Exe) && (!hashSet.Contains(hog.Exe) || CarrierShapable) && !(hog.UpWireMbps < 0.05))
			{
				_manualSeen[hog.Path] = tickCount;
			}
		}
		foreach (string item2 in _manualSeen.Keys.ToList())
		{
			string item = LeafOf(item2);
			if (protectedExes.Contains(item) || (hashSet.Contains(item) && !CarrierShapable))
			{
				_manualSeen.Remove(item2);
			}
		}
		if (_manualSeen.Count > 8)
		{
			Dictionary<string, double> rate = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			foreach (HogSnap hog2 in _hogs)
			{
				if (hog2.Path.Length != 0)
				{
					rate[hog2.Path] = Math.Max(rate.TryGetValue(hog2.Path, out var value) ? value : 0.0, hog2.UpWireMbps);
				}
			}
			foreach (string item3 in (from kv in (from kv in _manualSeen
					orderby (!rate.TryGetValue(kv.Key, out var value3)) ? 0.0 : value3 descending, kv.Value descending
					select kv).Skip(8)
				select kv.Key).ToList())
			{
				_manualSeen.Remove(item3);
			}
		}
		if (_manualSeen.Count == 0)
		{
			if (PingStabQos.HasAny)
			{
				PingStabQos.ClearAll();
			}
			_phase = "watching";
			_blockReason = "";
			LabelHogs(null);
			MaybeLogManual(0, num);
			return;
		}
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		foreach (string key in _manualSeen.Keys)
		{
			dictionary[key] = num;
		}
		PingStabQos.Sync(dictionary);
		IReadOnlyDictionary<string, long> readOnlyDictionary = PingStabQos.VerifiedSnapshot();
		_phase = (PingStabQos.Verified ? "holding" : "blocked");
		_blockReason = ((_phase == "blocked") ? PingStabQos.LastError : "");
		LabelHogs(readOnlyDictionary);
		if (readOnlyDictionary.Count > 0)
		{
			bool flag = false;
			foreach (HogSnap hog3 in _hogs)
			{
				if (hog3.Path.Length != 0 && readOnlyDictionary.TryGetValue(hog3.Path, out var value2) && value2 > 0 && hog3.UpWireMbps * 1000000.0 > (double)value2 * 1.5)
				{
					flag = true;
					break;
				}
			}
			_noEffectTicks = (flag ? (_noEffectTicks + 1) : 0);
			if (_noEffectTicks >= 10)
			{
				_noEffectTicks = 0;
				_noEffectUntilMs = tickCount + 60000;
				_phase = "blocked";
				_blockReason = "policy_no_effect";
				_manualSeen.Clear();
				PingStabQos.ClearAll();
				LabelHogs(null);
				HelperLog.Warn("pingstab manual: policy exists but the app's wire rate is still far above the cap — not enforcing; standing down and saying so");
				return;
			}
		}
		MaybeLogManual(dictionary.Count, num);
	}

	private void MaybeLogManual(int count, long capBits)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _lastDiagMs > 2000)
		{
			_lastDiagMs = tickCount;
			HelperLog.Info($"pingstab: mode=manual phase={_phase} lockMbps={(double)capBits / 1000000.0:F2} targets={count} carrierShapable={CarrierShapable} verified={PingStabQos.VerifiedSnapshot().Count} rtt={_rttNowMs:F0}/{_rttBaseMs:F0}ms vpn={_vpnDetected}");
		}
	}

	private void BuildUiHogs()
	{
		long now = Environment.TickCount64;
		foreach (HogSnap hog in _hogs)
		{
			if (hog.Exe.Length != 0)
			{
				string key = ((hog.Path.Length > 0) ? hog.Path : hog.Exe);
				_hogHold[key] = (hog, now);
			}
		}
		foreach (string item in (from x in _hogHold
			where now - x.Value.AtMs > 4000
			select x.Key).ToList())
		{
			_hogHold.Remove(item);
		}
		_hogsUi = (from x in _hogHold.Values
			orderby x.Snap.UpWireMbps + x.Snap.DownMbps descending
			select x.Snap).Take(12).ToList();
	}

	private void LabelHogs(IReadOnlyDictionary<string, long>? verified)
	{
		foreach (HogSnap hog in _hogs)
		{
			if (verified != null && hog.Path.Length > 0 && verified.TryGetValue(hog.Path, out var value) && value > 0)
			{
				hog.State = "held";
				hog.CapMbps = (double)value / 1000000.0;
			}
			else
			{
				hog.State = "free";
				hog.CapMbps = 0.0;
			}
		}
	}

	private void ResetProtection()
	{
		_phase = "idle";
		_protectSinceMs = 0L;
		_blockReason = "";
		_perTarget.Clear();
		_noEffectTicks = 0;
		_noEffectUntilMs = 0L;
		_hogHold.Clear();
		_hogsUi = new List<HogSnap>();
		_manualSeen.Clear();
		try
		{
			PingStabQos.ClearAll();
		}
		catch
		{
		}
	}

	private List<HogSnap> SampleHogs()
	{
		List<HogSnap> list = new List<HogSnap>();
		NetUsageTracker instance = NetUsageTracker.Instance;
		if (instance == null || !instance.Running)
		{
			return list;
		}
		long tickCount = Environment.TickCount64;
		IReadOnlyList<NetUsageTracker.PeekRow> readOnlyList = instance.Peek();
		Dictionary<string, (long, long, long)> dictionary = new Dictionary<string, (long, long, long)>(StringComparer.Ordinal);
		foreach (NetUsageTracker.PeekRow item in readOnlyList)
		{
			dictionary[item.Key] = (item.Up + item.LoUp, item.Down + item.LoDown, item.Up);
		}
		long num = Math.Max(1L, tickCount - _lastPeekMs);
		if (_lastPeekMs == 0L || num > 10000)
		{
			_lastPeek = dictionary;
			_lastPeekMs = tickCount;
			return list;
		}
		foreach (NetUsageTracker.PeekRow item2 in readOnlyList)
		{
			if (!_lastPeek.TryGetValue(item2.Key, out (long, long, long) value))
			{
				value = (0L, 0L, 0L);
			}
			long num2 = Math.Max(0L, item2.Up + item2.LoUp - value.Item1);
			long num3 = Math.Max(0L, item2.Down + item2.LoDown - value.Item2);
			long num4 = Math.Max(0L, item2.Up - value.Item3);
			if (num2 + num3 <= 0)
			{
				continue;
			}
			string text = ExePathFromKey(item2.Key);
			string text2 = ((text.Length > 0) ? LeafOf(text) : "");
			if (text2.Length == 0)
			{
				continue;
			}
			list.Add(new HogSnap
			{
				Exe = text2,
				Path = text,
				Name = (string.IsNullOrWhiteSpace(item2.Name) ? text2 : item2.Name),
				UpMbps = (double)num2 * 8.0 * 1000.0 / (double)num / 1000000.0,
				DownMbps = (double)num3 * 8.0 * 1000.0 / (double)num / 1000000.0,
				UpWireMbps = (double)num4 * 8.0 * 1000.0 / (double)num / 1000000.0
			});
			if (_sessInGame)
			{
				if (!_sessAgg.TryGetValue(text2, out long[] value2))
				{
					value2 = (_sessAgg[text2] = new long[2]);
				}
				value2[0] += num2;
				value2[1] += num3;
			}
		}
		_lastPeek = dictionary;
		_lastPeekMs = tickCount;
		return list.OrderByDescending((HogSnap h) => h.UpWireMbps).Take(12).ToList();
	}

	private static string ExePathFromKey(string key)
	{
		if (!key.StartsWith("exe:", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		string text = key.Substring(4, key.Length - 4).Trim();
		if (!text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return "";
		}
		return text;
	}

	private static string LeafOf(string path)
	{
		int num = path.LastIndexOfAny(new char[2] { '\\', '/' });
		string text;
		if (num < 0)
		{
			text = path;
		}
		else
		{
			int num2 = num + 1;
			text = path.Substring(num2, path.Length - num2);
		}
		return text.Trim();
	}

	private HashSet<string> CarrierPids(HashSet<string> protectedExes)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _carrierAtMs < 3000)
		{
			return _carrierCache;
		}
		_carrierAtMs = tickCount;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<uint> hashSet2 = new HashSet<uint>();
		bool flag = false;
		try
		{
			TcpView tcpView = ReadTcpTable();
			foreach (KeyValuePair<uint, int> kv in tcpView.Listeners)
			{
				if (tcpView.LoopClients.TryGetValue(kv.Key, out HashSet<int> value) && Enumerable.Count(value, (int x) => x != kv.Value) >= 2)
				{
					string text = NetUsageTracker.PidExeLeaf(kv.Value);
					if (text.Length != 0 && !protectedExes.Contains(text))
					{
						hashSet.Add(text);
						hashSet2.Add(kv.Key);
					}
				}
			}
			foreach (int item in tcpView.FanOut(8))
			{
				string text2 = NetUsageTracker.PidExeLeaf(item);
				if (text2.Length > 0)
				{
					hashSet.Add(text2);
				}
			}
			foreach (var loopConn in tcpView.LoopConns)
			{
				if (hashSet2.Contains(loopConn.RemotePort))
				{
					string text3 = NetUsageTracker.PidExeLeaf(loopConn.Pid);
					if (text3.Length > 0 && protectedExes.Contains(text3))
					{
						flag = true;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("pingstab: carrier probe failed: " + ex.GetType().Name);
		}
		if (!hashSet.SetEquals(_carrierCache))
		{
			HelperLog.Info("pingstab: relays/carriers = [" + string.Join(", ", hashSet.OrderBy((string x) => x)) + "]");
		}
		_carrierCache = hashSet;
		_gameInTunnel = flag;
		bool flag2 = RouteIsPhysical();
		_carrierShapable = !flag & flag2;
		if (_carrierShapable != _lastCarrierShapable)
		{
			_lastCarrierShapable = _carrierShapable;
			HelperLog.Info(_carrierShapable ? "pingstab: carrier IS shapable (proxy mode, no protected process on a carrier port)" : $"pingstab: carrier stays exempt (gameInTunnel={flag} routePhysical={flag2})");
		}
		return hashSet;
	}

	private bool RouteIsPhysical()
	{
		try
		{
			int num = BestIfIndexFor("1.1.1.1");
			if (num <= 0)
			{
				return false;
			}
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				int num2;
				try
				{
					num2 = networkInterface.GetIPProperties().GetIPv4Properties()?.Index ?? (-1);
				}
				catch
				{
					continue;
				}
				if (num2 == num)
				{
					return !LooksVpn(networkInterface);
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static TcpView ReadTcpTable()
	{
		TcpView tcpView = new TcpView();
		int size = 0;
		GetExtendedTcpTable(IntPtr.Zero, ref size, order: false, 2, 5, 0);
		if (size <= 0)
		{
			return tcpView;
		}
		nint num = Marshal.AllocHGlobal(size);
		try
		{
			if (GetExtendedTcpTable(num, ref size, order: false, 2, 5, 0) != 0)
			{
				return tcpView;
			}
			int num2 = Marshal.ReadInt32(num);
			int num3 = Marshal.SizeOf<MIB_TCPROW_OWNER_PID>();
			nint pointer = IntPtr.Add(num, 4);
			for (int i = 0; i < num2; i++)
			{
				MIB_TCPROW_OWNER_PID mIB_TCPROW_OWNER_PID = Marshal.PtrToStructure<MIB_TCPROW_OWNER_PID>(IntPtr.Add(pointer, i * num3));
				int owningPid = (int)mIB_TCPROW_OWNER_PID.owningPid;
				if (owningPid > 4)
				{
					if (mIB_TCPROW_OWNER_PID.state == 2 && (mIB_TCPROW_OWNER_PID.localAddr & 0xFF) == 127)
					{
						tcpView.Listeners[mIB_TCPROW_OWNER_PID.localPort] = owningPid;
					}
					else if (mIB_TCPROW_OWNER_PID.state == 5)
					{
						tcpView.NoteEstab(owningPid, mIB_TCPROW_OWNER_PID.remoteAddr, mIB_TCPROW_OWNER_PID.remotePort);
					}
				}
			}
			return tcpView;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern uint GetExtendedTcpTable(nint pTable, ref int size, bool order, int af, int cls, int reserved);

	private void RttLoop()
	{
		int num = 0;
		while (_running)
		{
			try
			{
				bool enabled;
				lock (_gate)
				{
					enabled = _enabled;
				}
				if (enabled)
				{
					string text = PhysicalIPv4();
					if (text.Length > 0)
					{
						string text2 = RttTargets[num++ % RttTargets.Length];
						int num2 = TcpRttOnce(text, text2, 443, 1500);
						if (num2 > 0)
						{
							_rttInbox.Enqueue((text2, num2, Environment.TickCount64));
							while (_rttInbox.Count > 64)
							{
								_rttInbox.TryDequeue(out (string, int, long) _);
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Thread.Sleep(240);
			}
			catch
			{
			}
		}
	}

	private void ConsumeRttSamples()
	{
		long now = Environment.TickCount64;
		bool flag = false;
		(string, int, long) result;
		while (_rttInbox.TryDequeue(out result))
		{
			var (text, num, num2) = result;
			if (num < 1)
			{
				if (!_fakeRttLogged)
				{
					_fakeRttLogged = true;
					HelperLog.Warn($"pingstab: probe answered locally ({num} ms to {text}) — sample rejected");
				}
				continue;
			}
			if (!_perTarget.TryGetValue(text, out TargetStat value))
			{
				value = (_perTarget[text] = new TargetStat());
			}
			value.Win.Enqueue((num2, num));
			while (value.Win.Count > 0 && num2 - value.Win.Peek().At > 1200)
			{
				value.Win.Dequeue();
			}
			value.Now = ((value.Win.Count > 0) ? value.Win.Max(((long At, double Ms) x) => x.Ms) : ((double)num));
			value.Hist.Add(value.Now);
			if (value.Hist.Count > 60)
			{
				value.Hist.RemoveAt(0);
			}
			List<double> list = value.Hist.OrderBy((double x) => x).ToList();
			value.Base = list[Math.Clamp((int)((double)list.Count * 0.25), 0, list.Count - 1)];
			value.LastAtMs = num2;
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		_lastRttAtMs = now;
		List<TargetStat> list2 = _perTarget.Values.Where((TargetStat x) => now - x.LastAtMs < 4000 && x.Hist.Count >= 4).ToList();
		if (list2.Count != 0)
		{
			TargetStat targetStat2 = list2.OrderByDescending((TargetStat x) => x.LastAtMs).First();
			_rttNowMs = targetStat2.Now;
			_rttBaseMs = targetStat2.Base;
		}
	}

	private static int TcpRttOnce(string localIp, string remoteIp, int port, int timeoutMs)
	{
		Socket socket = null;
		try
		{
			socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket.Bind(new IPEndPoint(IPAddress.Parse(localIp), 0));
			Stopwatch stopwatch = Stopwatch.StartNew();
			IAsyncResult asyncResult = socket.BeginConnect(remoteIp, port, null, null);
			if (!asyncResult.AsyncWaitHandle.WaitOne(timeoutMs, exitContext: false))
			{
				return -1;
			}
			socket.EndConnect(asyncResult);
			stopwatch.Stop();
			return (int)Math.Round(stopwatch.Elapsed.TotalMilliseconds);
		}
		catch
		{
			return -1;
		}
		finally
		{
			try
			{
				socket?.Dispose();
			}
			catch
			{
			}
		}
	}

	private string PhysicalIPv4()
	{
		long tickCount = Environment.TickCount64;
		if (_physIp.Length > 0 && tickCount - _physAtMs < 15000)
		{
			return _physIp;
		}
		_physAtMs = tickCount;
		try
		{
			int num = BestIfIndexFor("1.1.1.1");
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
				int num2;
				try
				{
					num2 = iPProperties.GetIPv4Properties()?.Index ?? (-1);
				}
				catch
				{
					continue;
				}
				if (num2 != num)
				{
					continue;
				}
				if (LooksVpn(networkInterface))
				{
					break;
				}
				foreach (UnicastIPAddressInformation unicastAddress in iPProperties.UnicastAddresses)
				{
					if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
					{
						string text = unicastAddress.Address.ToString();
						if (!text.StartsWith("169.254.", StringComparison.Ordinal))
						{
							_physIp = text;
							return _physIp;
						}
					}
				}
			}
			allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface2 in allNetworkInterfaces)
			{
				if (networkInterface2.OperationalStatus != OperationalStatus.Up || LooksVpn(networkInterface2))
				{
					continue;
				}
				IPInterfaceProperties iPProperties2 = networkInterface2.GetIPProperties();
				if (!iPProperties2.GatewayAddresses.Any((GatewayIPAddressInformation g) => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)))
				{
					continue;
				}
				foreach (UnicastIPAddressInformation unicastAddress2 in iPProperties2.UnicastAddresses)
				{
					if (unicastAddress2.Address.AddressFamily == AddressFamily.InterNetwork)
					{
						string text2 = unicastAddress2.Address.ToString();
						if (!text2.StartsWith("169.254.", StringComparison.Ordinal))
						{
							_physIp = text2;
							return _physIp;
						}
					}
				}
			}
		}
		catch
		{
		}
		_physIp = "";
		return "";
	}

	[DllImport("iphlpapi.dll", SetLastError = true)]
	private static extern int GetBestInterfaceEx(byte[] sockaddr, out int bestIfIndex);

	private static int BestIfIndexFor(string ipv4)
	{
		try
		{
			byte[] addressBytes = IPAddress.Parse(ipv4).GetAddressBytes();
			byte[] array = new byte[16]
			{
				2, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0
			};
			Buffer.BlockCopy(addressBytes, 0, array, 4, 4);
			int bestIfIndex;
			return (GetBestInterfaceEx(array, out bestIfIndex) == 0) ? bestIfIndex : (-1);
		}
		catch
		{
			return -1;
		}
	}

	private static bool LooksVpn(NetworkInterface ni)
	{
		NetworkInterfaceType networkInterfaceType = ni.NetworkInterfaceType;
		if ((networkInterfaceType == NetworkInterfaceType.Ppp || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false)
		{
			return true;
		}
		string text = (ni.Description + " " + ni.Name).ToLowerInvariant();
		if (!text.Contains("tun") && !text.Contains("tap") && !text.Contains("vpn") && !text.Contains("wintun") && !text.Contains("wireguard") && !text.Contains("openvpn") && !text.Contains("sing-box") && !text.Contains("singbox") && !text.Contains("virtual") && !text.Contains("hyper-v") && !text.Contains("vmware") && !text.Contains("virtualbox") && !text.Contains("loopback") && !text.Contains("bluetooth"))
		{
			return text.Contains("pseudo");
		}
		return true;
	}

	private bool VpnActive()
	{
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus == OperationalStatus.Up && LooksVpn(networkInterface) && networkInterface.GetIPProperties().UnicastAddresses.Any((UnicastIPAddressInformation a) => a.Address.AddressFamily == AddressFamily.InterNetwork))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void TrackSession(bool inGame)
	{
		if (inGame && !_sessInGame)
		{
			_sessInGame = true;
			_sessStartMs = Environment.TickCount64;
			_sessGameName = ((_gameName.Length > 0) ? _gameName : _gameExe);
			_sessAgg.Clear();
		}
		else
		{
			if (inGame || !_sessInGame)
			{
				return;
			}
			_sessInGame = false;
			int num = (int)((Environment.TickCount64 - _sessStartMs) / 1000);
			if (num >= 30 && _sessAgg.Count > 0)
			{
				_history.Insert(0, new PingStabSessionDto
				{
					Game = _sessGameName,
					EndedTs = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
					DurationSec = num,
					Apps = (from k in _sessAgg.OrderByDescending((KeyValuePair<string, long[]> k) => k.Value[0] + k.Value[1]).Take(8)
						select new PingStabSessionAppDto
						{
							Exe = k.Key,
							UpBytes = k.Value[0],
							DownBytes = k.Value[1]
						}).ToList()
				});
				while (_history.Count > 20)
				{
					_history.RemoveAt(_history.Count - 1);
				}
				SaveHistory();
			}
			_sessAgg.Clear();
		}
	}

	private void LoadHistory()
	{
		if (_historyLoaded)
		{
			return;
		}
		_historyLoaded = true;
		try
		{
			if (File.Exists(HistoryPath))
			{
				List<PingStabSessionDto> list = JsonSerializer.Deserialize<List<PingStabSessionDto>>(File.ReadAllText(HistoryPath));
				if (list != null)
				{
					_history.Clear();
					_history.AddRange(list.Take(20));
				}
			}
		}
		catch
		{
		}
	}

	private void SaveHistory()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(HistoryPath);
			if (directoryName != null)
			{
				Directory.CreateDirectory(directoryName);
			}
			File.WriteAllText(HistoryPath, JsonSerializer.Serialize(_history));
		}
		catch
		{
		}
	}
}
