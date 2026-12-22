using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public sealed class NetUsageTracker : IDisposable
{
	internal sealed class Acc
	{
		public long Up;

		public long Down;

		public long LoUp;

		public long LoDown;

		public string Via = "";

		public AppIdentity Id = AppIdentity.Unknown;
	}

	public sealed record AppIdentity(string Key, string Name, string Exe, string Publisher)
	{
		public static readonly AppIdentity Unknown = new AppIdentity("unknown", "نامشخص", "", "");
	}

	private sealed class CachedIdentity
	{
		public AppIdentity Id = AppIdentity.Unknown;

		public long StartTicks;

		public bool Valid;
	}

	private static class RouteMap
	{
		private const int RefreshMs = 10000;

		private static readonly object Gate = new object();

		private static Dictionary<int, string> _tunnelIfs = new Dictionary<int, string>();

		private static ConcurrentDictionary<uint, int> _v4 = new ConcurrentDictionary<uint, int>();

		private static ConcurrentDictionary<(ulong Hi, ulong Lo), int> _v6 = new ConcurrentDictionary<(ulong, ulong), int>();

		private static long _atMs = -60000L;

		private static readonly string[] TunnelSubstrings = new string[63]
		{
			"wintun", "tap-windows", "tapwindows", "tap adapter", "openvpn", "ovpn", "dco", "wireguard", "sing-tun", "utun",
			"sing-box", "singbox", "hiddify", "nekoray", "nekobox", "matsuri", "exclave", "clash", "v2ray", "xray",
			"hysteria", "netch", "shadowsocks", "trojan", "psiphon", "outline", "lantern", "freegate", "oblivion", "warp",
			"cloudflare", "proton", "nordlynx", "nordvpn", "mullvad", "expressvpn", "surfshark", "windscribe", "cyberghost", "purevpn",
			"torguard", "astrill", "ivpn", "tunnelbear", "betternet", "hotspot shield", "anchorfree", "urban", "zenmate", "browsec",
			"hola ", "anyconnect", "globalprotect", "forticlient", "pulse secure", "sonicwall", "zscaler", "checkpoint", "kerio", "softether",
			"hamachi", "tailscale", "zerotier"
		};

		private static readonly string[] TunnelWords = new string[6] { "tun", "tap", "vpn", "wg", "tunnel", "tunneling" };

		public static bool AnyTunnel
		{
			get
			{
				EnsureFresh();
				return _tunnelIfs.Count > 0;
			}
		}

		public static string TunnelForV4(uint dest)
		{
			EnsureFresh();
			if (_tunnelIfs.Count == 0 || dest == 0)
			{
				return "";
			}
			int orAdd = _v4.GetOrAdd(dest, (uint d) => BestInterfaceV4(d));
			if (orAdd <= 0 || !_tunnelIfs.TryGetValue(orAdd, out string value))
			{
				return "";
			}
			return value;
		}

		public static string TunnelForV6(byte[] dest)
		{
			EnsureFresh();
			if (_tunnelIfs.Count == 0 || dest.Length != 16)
			{
				return "";
			}
			(ulong, ulong) key = (BitConverter.ToUInt64(dest, 0), BitConverter.ToUInt64(dest, 8));
			int orAdd = _v6.GetOrAdd(key, ((ulong Hi, ulong Lo) _) => BestInterfaceV6(dest));
			if (orAdd <= 0 || !_tunnelIfs.TryGetValue(orAdd, out string value))
			{
				return "";
			}
			return value;
		}

		private static void EnsureFresh()
		{
			if (Environment.TickCount64 - _atMs < 10000)
			{
				return;
			}
			lock (Gate)
			{
				if (Environment.TickCount64 - _atMs < 10000)
				{
					return;
				}
				try
				{
					Dictionary<int, string> dictionary = ScanTunnels();
					if (dictionary.Count != _tunnelIfs.Count || dictionary.Any((KeyValuePair<int, string> kv) => !_tunnelIfs.ContainsKey(kv.Key)))
					{
						_v4 = new ConcurrentDictionary<uint, int>();
						_v6 = new ConcurrentDictionary<(ulong, ulong), int>();
						HelperLog.Info("net usage: tunnel adapters = " + ((dictionary.Count == 0) ? "none" : string.Join(", ", dictionary.Values)));
					}
					_tunnelIfs = dictionary;
				}
				catch
				{
				}
				_atMs = Environment.TickCount64;
			}
		}

		private static bool LooksLikeTunnel(string text)
		{
			if (TunnelSubstrings.Any((string t) => text.Contains(t, StringComparison.Ordinal)))
			{
				return true;
			}
			string[] array = text.Split(new char[12]
			{
				' ', '-', '_', '.', '(', ')', '#', '/', '\\', '*',
				',', ':'
			}, StringSplitOptions.RemoveEmptyEntries);
			foreach (string value in array)
			{
				if (TunnelWords.Contains(value, StringComparer.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		private static Dictionary<int, string> ScanTunnels()
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces)
			{
				if (networkInterface.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				string text = (networkInterface.Description + " " + networkInterface.Name).ToLowerInvariant();
				NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
				bool flag = ((networkInterfaceType == NetworkInterfaceType.Ppp || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false);
				if (!flag && !LooksLikeTunnel(text))
				{
					continue;
				}
				try
				{
					IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
					int num = 0;
					int num2 = 0;
					try
					{
						num = iPProperties.GetIPv4Properties()?.Index ?? 0;
					}
					catch
					{
					}
					try
					{
						num2 = iPProperties.GetIPv6Properties()?.Index ?? 0;
					}
					catch
					{
					}
					string value = (string.IsNullOrWhiteSpace(networkInterface.Name) ? (networkInterface.Description ?? "VPN") : networkInterface.Name);
					if (num > 0)
					{
						dictionary[num] = value;
					}
					if (num2 > 0)
					{
						dictionary[num2] = value;
					}
				}
				catch
				{
				}
			}
			return dictionary;
		}

		[DllImport("iphlpapi.dll")]
		private static extern int GetBestInterfaceEx(byte[] sockaddr, out int ifIndex);

		private static int BestInterfaceV4(uint dest)
		{
			byte[] array = new byte[16]
			{
				2, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0
			};
			BitConverter.GetBytes(dest).CopyTo(array, 4);
			if (GetBestInterfaceEx(array, out var ifIndex) != 0)
			{
				return 0;
			}
			return ifIndex;
		}

		private static int BestInterfaceV6(byte[] dest)
		{
			byte[] array = new byte[28];
			array[0] = 23;
			dest.CopyTo(array, 8);
			if (GetBestInterfaceEx(array, out var ifIndex) != 0)
			{
				return 0;
			}
			return ifIndex;
		}
	}

	private static class PortOwners
	{
		private const int RefreshMs = 5000;

		private static readonly object Gate = new object();

		private static Dictionary<int, int> _tcpListen = new Dictionary<int, int>();

		private static Dictionary<int, int> _udpBound = new Dictionary<int, int>();

		private static Dictionary<(int Local, int Remote), int> _loopConn = new Dictionary<(int, int), int>();

		private static long _atMs = -60000L;

		private const int AF_INET = 2;

		private const int AF_INET6 = 23;

		private const int TCP_TABLE_OWNER_PID_LISTENER = 3;

		private const int TCP_TABLE_OWNER_PID_ALL = 5;

		private const int UDP_TABLE_OWNER_PID = 1;

		private static void EnsureFresh()
		{
			if (Environment.TickCount64 - _atMs < 5000)
			{
				return;
			}
			lock (Gate)
			{
				if (Environment.TickCount64 - _atMs >= 5000)
				{
					try
					{
						_tcpListen = ReadPorts(tcp: true, listenersOnly: true);
						_udpBound = ReadPorts(tcp: false, listenersOnly: false);
						_loopConn = ReadLoopbackConnections();
					}
					catch
					{
					}
					_atMs = Environment.TickCount64;
				}
			}
		}

		public static Dictionary<int, int> AllTcpOwners()
		{
			Dictionary<int, int> map = new Dictionary<int, int>();
			int[] array = new int[2] { 2, 23 };
			foreach (int af in array)
			{
				Walk(tcp: true, af, 5, (int lport, int _, int pid, bool _) =>
				{
					if (lport > 0 && pid > 0)
					{
						map[lport] = pid;
					}
				});
			}
			return map;
		}

		public static (string Ip, int Port)? RemoteForLocal(int localPort)
		{
			int size = 0;
			GetExtendedTcpTable(IntPtr.Zero, ref size, order: false, 2, 5, 0);
			if (size <= 0)
			{
				return null;
			}
			nint num = Marshal.AllocHGlobal(size);
			try
			{
				if (GetExtendedTcpTable(num, ref size, order: false, 2, 5, 0) != 0)
				{
					return null;
				}
				int num2 = Marshal.ReadInt32(num);
				for (int i = 0; i < num2; i++)
				{
					nint num3 = num + 4 + i * 24;
					if (Swap(Marshal.ReadInt32(num3 + 8) & 0xFFFF) == localPort)
					{
						int num4 = Swap(Marshal.ReadInt32(num3 + 16) & 0xFFFF);
						if (num4 > 0)
						{
							byte[] bytes = BitConverter.GetBytes(Marshal.ReadInt32(num3 + 12));
							return ($"{bytes[0]}.{bytes[1]}.{bytes[2]}.{bytes[3]}", num4);
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
			return null;
		}

		public static int OwnerOf(int port, bool tcp)
		{
			EnsureFresh();
			Dictionary<int, int> dictionary = (tcp ? _tcpListen : _udpBound);
			if (dictionary.TryGetValue(port, out var value))
			{
				return value;
			}
			if (!dictionary.TryGetValue(Swap(port), out value))
			{
				return 0;
			}
			return value;
		}

		public static bool IsListener(int port, int pid, bool tcp)
		{
			EnsureFresh();
			Dictionary<int, int> dictionary = (tcp ? _tcpListen : _udpBound);
			if (!dictionary.TryGetValue(port, out var value) || value != pid)
			{
				if (dictionary.TryGetValue(Swap(port), out value))
				{
					return value == pid;
				}
				return false;
			}
			return true;
		}

		public static int LoopbackPeer(int localPort, int remotePort)
		{
			EnsureFresh();
			if (_loopConn.TryGetValue((localPort, remotePort), out var value))
			{
				return value;
			}
			if (!_loopConn.TryGetValue((Swap(localPort), Swap(remotePort)), out value))
			{
				return 0;
			}
			return value;
		}

		private static int Swap(int p)
		{
			return ((p & 0xFF) << 8) | ((p >> 8) & 0xFF);
		}

		[DllImport("iphlpapi.dll", SetLastError = true)]
		private static extern uint GetExtendedTcpTable(nint table, ref int size, bool order, int af, int cls, int reserved);

		[DllImport("iphlpapi.dll", SetLastError = true)]
		private static extern uint GetExtendedUdpTable(nint table, ref int size, bool order, int af, int cls, int reserved);

		private static (int Row, int LPort, int RPort, int Pid) Layout(bool tcp, int af)
		{
			if (!tcp)
			{
				if (af != 2)
				{
					return (Row: 28, LPort: 20, RPort: -1, Pid: 24);
				}
				return (Row: 12, LPort: 4, RPort: -1, Pid: 8);
			}
			if (af != 2)
			{
				return (Row: 56, LPort: 20, RPort: 44, Pid: 52);
			}
			return (Row: 24, LPort: 8, RPort: 16, Pid: 20);
		}

		private static Dictionary<int, int> ReadPorts(bool tcp, bool listenersOnly)
		{
			Dictionary<int, int> map = new Dictionary<int, int>();
			int[] array = new int[2] { 2, 23 };
			foreach (int af in array)
			{
				int cls = ((!tcp) ? 1 : (listenersOnly ? 3 : 5));
				Walk(tcp, af, cls, (int lport, int rport, int pid, bool _) =>
				{
					if (lport > 0 && pid > 0)
					{
						map.TryAdd(lport, pid);
					}
				});
			}
			return map;
		}

		private static Dictionary<(int, int), int> ReadLoopbackConnections()
		{
			Dictionary<(int, int), int> map = new Dictionary<(int, int), int>();
			int[] array = new int[2] { 2, 23 };
			foreach (int af in array)
			{
				Walk(tcp: true, af, 5, (int lport, int rport, int pid, bool loopback) =>
				{
					if (loopback && lport > 0 && rport > 0 && pid > 0)
					{
						map.TryAdd((lport, rport), pid);
					}
				});
			}
			return map;
		}

		private static void Walk(bool tcp, int af, int cls, Action<int, int, int, bool> onRow)
		{
			int size = 0;
			if (!tcp)
			{
				GetExtendedUdpTable(IntPtr.Zero, ref size, order: false, af, cls, 0);
			}
			else
			{
				GetExtendedTcpTable(IntPtr.Zero, ref size, order: false, af, cls, 0);
			}
			if (size <= 0)
			{
				return;
			}
			nint num = Marshal.AllocHGlobal(size);
			try
			{
				if ((tcp ? GetExtendedTcpTable(num, ref size, order: false, af, cls, 0) : GetExtendedUdpTable(num, ref size, order: false, af, cls, 0)) == 0)
				{
					int num2 = Marshal.ReadInt32(num);
					(int Row, int LPort, int RPort, int Pid) tuple = Layout(tcp, af);
					int item = tuple.Row;
					int item2 = tuple.LPort;
					int item3 = tuple.RPort;
					int item4 = tuple.Pid;
					for (int i = 0; i < num2; i++)
					{
						nint num3 = num + 4 + i * item;
						int arg = Swap(Marshal.ReadInt32(num3 + item2) & 0xFFFF);
						int arg2 = ((item3 >= 0) ? Swap(Marshal.ReadInt32(num3 + item3) & 0xFFFF) : 0);
						int arg3 = Marshal.ReadInt32(num3 + item4);
						bool arg4 = tcp && IsLoopbackRow(num3, af);
						onRow(arg, arg2, arg3, arg4);
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}

		private static bool IsLoopbackRow(nint row, int af)
		{
			if (af == 2)
			{
				int num = Marshal.ReadInt32(row + 4);
				uint num2 = (uint)Marshal.ReadInt32(row + 12);
				if ((num & 0xFF) == 127)
				{
					return (num2 & 0xFF) == 127;
				}
				return false;
			}
			for (int i = 0; i <= 24; i += 24)
			{
				for (int j = 0; j < 15; j++)
				{
					if (Marshal.ReadByte(row + i + j) != 0)
					{
						return false;
					}
				}
				if (Marshal.ReadByte(row + i + 15) != 1)
				{
					return false;
				}
			}
			return true;
		}
	}

	private struct ENUM_SERVICE_STATUS_PROCESS
	{
		public nint lpServiceName;

		public nint lpDisplayName;

		public int dwServiceType;

		public int dwCurrentState;

		public int dwControlsAccepted;

		public int dwWin32ExitCode;

		public int dwServiceSpecificExitCode;

		public int dwCheckPoint;

		public int dwWaitHint;

		public int dwProcessId;

		public int dwServiceFlags;
	}

	internal sealed class ResolveMemory
	{
		public const long TtlMs = 1800000L;

		public readonly Dictionary<string, long> ProxySeenMs = new Dictionary<string, long>(StringComparer.Ordinal);

		public readonly Dictionary<string, string> Parent = new Dictionary<string, string>(StringComparer.Ordinal);

		public readonly Dictionary<string, (string Key, long At)> TunnelCarrier = new Dictionary<string, (string, long)>(StringComparer.Ordinal);

		public long NowMs;

		public long Now
		{
			get
			{
				if (NowMs == 0L)
				{
					return Environment.TickCount64;
				}
				return NowMs;
			}
		}

		public bool Fresh(long at)
		{
			return Now - at <= 1800000;
		}

		public void Prune()
		{
			foreach (string item in (from kv in ProxySeenMs
				where !Fresh(kv.Value)
				select kv.Key).ToList())
			{
				ProxySeenMs.Remove(item);
				Parent.Remove(item);
			}
			foreach (string item2 in (from kv in TunnelCarrier
				where !Fresh(kv.Value.At)
				select kv.Key).ToList())
			{
				TunnelCarrier.Remove(item2);
			}
		}
	}

	public sealed record PeekRow(string Key, string Name, long Up, long Down, long LoUp, long LoDown, string Via);

	private static readonly Guid KernelNetworkProvider = new Guid("7dd42a49-5329-4832-8dfd-43d979153a88");

	private static readonly Guid KernelProcessProvider = new Guid("22fb2cd6-0e7b-422b-a0c7-2fad1fd0e716");

	private static readonly int[] DataEventIds = new int[8] { 10, 11, 26, 27, 42, 43, 58, 59 };

	private static readonly HashSet<int> DataIds = new HashSet<int>(DataEventIds);

	private static readonly HashSet<int> RecvIds = new HashSet<int> { 11, 27, 43, 59 };

	private static readonly HashSet<int> V6Ids = new HashSet<int> { 42, 43, 58, 59 };

	private static readonly HashSet<int> UdpIds = new HashSet<int> { 26, 27, 58, 59 };

	private const int FlushSeconds = 15;

	private const int LiveTickSeconds = 1;

	private const int MaintainMinutes = 30;

	private TraceEventSession? _session;

	private Thread? _pump;

	private Timer? _flushTimer;

	private Timer? _liveTimer;

	private readonly NetUsageLive _live = new NetUsageLive();

	private volatile bool _running;

	private DateTimeOffset _lastMaintain = DateTimeOffset.MinValue;

	private readonly ConcurrentDictionary<string, Acc> _acc = new ConcurrentDictionary<string, Acc>(StringComparer.Ordinal);

	private readonly ConcurrentDictionary<int, int[]> _fieldIdx = new ConcurrentDictionary<int, int[]>();

	private static readonly HashSet<string> ProxyExeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"sing-box", "singbox", "xray", "v2ray", "v2ray-core", "mihomo", "clash", "clash-meta", "clashmeta", "clash-verge",
		"clash-verge-service", "clashn", "cfw", "hysteria", "hysteria2", "tuic", "tuic-client", "trojan", "trojan-go", "shadowsocks",
		"ss-local", "sslocal", "ssr-local", "naive", "naiveproxy", "brook", "gost", "tun2socks", "hev-socks5-tunnel", "wireproxy",
		"juicity", "juicity-client", "snell", "snell-client", "nekoray", "nekobox", "nekoray_core", "hiddify", "hiddifycli", "netch",
		"qv2ray", "v2rayn", "v2rayng", "flclash", "furious", "karing", "throne", "sagernet", "matsuri"
	};

	private static readonly string[] ProxyNameFragments = new string[12]
	{
		"sing-box", "singbox", "v2ray", "xray", "mihomo", "shadowsocks", "hysteria", "nekoray", "nekobox", "hiddify",
		"tun2socks", "naiveproxy"
	};

	private readonly ConcurrentDictionary<int, CachedIdentity> _idCache = new ConcurrentDictionary<int, CachedIdentity>();

	private const int PROCESS_QUERY_LIMITED_INFORMATION = 4096;

	private readonly ConcurrentDictionary<int, (string Exe, long StartTicks, long StoppedMs)> _procStart = new ConcurrentDictionary<int, (string, long, long)>();

	private static readonly object DosMapGate = new object();

	private static Dictionary<string, string>? _dosMap;

	private static readonly object SvcGate = new object();

	private static Dictionary<int, string> _svcByPid = new Dictionary<int, string>();

	private static DateTime _svcAtUtc = DateTime.MinValue;

	private const int SC_MANAGER_ENUMERATE_SERVICE = 4;

	private const int SC_ENUM_PROCESS_INFO = 0;

	private const int SERVICE_WIN32 = 48;

	private const int SERVICE_ACTIVE = 1;

	private readonly ResolveMemory _memory = new ResolveMemory();

	private static string SessionName => StoreEdition.DataFolder + "NetUsage";

	public string LastError { get; private set; } = "";

	public bool Running => _running;

	public static NetUsageTracker? Instance { get; private set; }

	public int TrackedProcesses => _procStart.Count;

	private static string AccKey(string appKey, string via)
	{
		if (via.Length != 0)
		{
			return appKey + "\u0001" + via;
		}
		return appKey;
	}

	private Acc GetAcc(AppIdentity id, string via)
	{
		Acc orAdd = _acc.GetOrAdd(AccKey(id.Key, via), (string _) => new Acc
		{
			Id = id,
			Via = via
		});
		orAdd.Id = id;
		return orAdd;
	}

	private static string TunnelKey(string adapterName)
	{
		return "vpn:" + adapterName.ToLowerInvariant();
	}

	private static AppIdentity TunnelIdentity(string key)
	{
		return new AppIdentity(key, "VPN · " + key.Substring(4, key.Length - 4), "", "");
	}

	public static NetUsageTracker StartShared()
	{
		NetUsageTracker? netUsageTracker = (Instance = new NetUsageTracker());
		netUsageTracker.Start();
		return netUsageTracker;
	}

	public void Start()
	{
		if (_running)
		{
			return;
		}
		try
		{
			StopOrphanSession();
			_session = new TraceEventSession(SessionName)
			{
				StopOnDispose = true,
				BufferSizeMB = 16
			};
			TraceEventProviderOptions options = new TraceEventProviderOptions
			{
				EventIDsToEnable = DataEventIds.ToList()
			};
			_session.EnableProvider(KernelNetworkProvider, TraceEventLevel.Informational, ulong.MaxValue, options);
			_session.EnableProvider(KernelProcessProvider, TraceEventLevel.Informational, 16uL, new TraceEventProviderOptions
			{
				EventIDsToEnable = new List<int> { 1, 2 }
			});
			new RegisteredTraceEventParser(_session.Source).All += OnEvent;
			_running = true;
			_pump = new Thread(PumpLoop)
			{
				IsBackground = true,
				Name = "OnyxNetUsage"
			};
			_pump.Start();
			_flushTimer = new Timer((object? _) =>
			{
				FlushSafe();
			}, null, 15000, 15000);
			_liveTimer = new Timer((object? _) =>
			{
				LiveTickSafe();
			}, null, 1000, 1000);
			HelperLog.Info("net usage: ETW session started");
		}
		catch (Exception ex)
		{
			_running = false;
			LastError = ex.GetType().Name + ": " + ex.Message;
			HelperLog.Error("net usage: ETW session failed to start", ex);
			try
			{
				_session?.Dispose();
			}
			catch
			{
			}
			_session = null;
		}
	}

	private static void StopOrphanSession()
	{
		try
		{
			if (!TraceEventSession.GetActiveSessionNames().Contains(SessionName, StringComparer.OrdinalIgnoreCase))
			{
				return;
			}
			using TraceEventSession traceEventSession = new TraceEventSession(SessionName, TraceEventSessionOptions.Attach);
			traceEventSession.Stop();
			HelperLog.Warn("net usage: stopped orphan ETW session from a previous run");
		}
		catch (Exception ex)
		{
			HelperLog.Warn("net usage: orphan session cleanup failed (" + ex.GetType().Name + ")");
		}
	}

	private void PumpLoop()
	{
		try
		{
			_session?.Source.Process();
		}
		catch (Exception ex)
		{
			if (_running)
			{
				HelperLog.Error("net usage: ETW pump stopped", ex);
			}
		}
	}

	private void OnEvent(TraceEvent data)
	{
		try
		{
			int iD = (int)data.ID;
			if (data.ProviderGuid == KernelProcessProvider)
			{
				OnProcessEvent(data, iD);
			}
			else
			{
				if (data.ProviderGuid != KernelNetworkProvider || !DataIds.Contains(iD))
				{
					return;
				}
				int[] orAdd = _fieldIdx.GetOrAdd(iD, (int _) => ResolveFields(data));
				if (orAdd[0] < 0 || orAdd[1] < 0)
				{
					return;
				}
				int num = ToInt(data.PayloadValue(orAdd[0]));
				int num2 = ToInt(data.PayloadValue(orAdd[1]));
				if (num <= 0 || num2 <= 0)
				{
					return;
				}
				bool flag = RecvIds.Contains(iD);
				bool flag2 = V6Ids.Contains(iD);
				object obj = ((orAdd[2] >= 0) ? data.PayloadValue(orAdd[2]) : null);
				object obj2 = ((orAdd[3] >= 0) ? data.PayloadValue(orAdd[3]) : null);
				bool num3 = obj != null && obj2 != null && IsLoopback(obj, obj2, flag2);
				AppIdentity appIdentity = IdentityFor(num);
				if (!num3)
				{
					string via = "";
					if (RouteMap.AnyTunnel)
					{
						object obj3 = (flag ? obj2 : obj);
						string text;
						if (flag2)
						{
							text = ((obj3 is byte[] dest) ? RouteMap.TunnelForV6(dest) : "");
						}
						else
						{
							text = RouteMap.TunnelForV4((obj3 is uint num4) ? num4 : ((obj3 is int num5) ? ((uint)num5) : 0u));
						}
						if (text.Length > 0)
						{
							via = TunnelKey(text);
						}
					}
					Acc acc = GetAcc(appIdentity, via);
					if (flag)
					{
						Interlocked.Add(ref acc.Down, num2);
					}
					else
					{
						Interlocked.Add(ref acc.Up, num2);
					}
				}
				else
				{
					if (flag || UdpIds.Contains(iD) || orAdd[4] < 0 || orAdd[5] < 0)
					{
						return;
					}
					int num6 = ToInt(data.PayloadValue(orAdd[4]));
					int num7 = PortOwners.LoopbackPeer(ToInt(data.PayloadValue(orAdd[5])), num6);
					if (num7 <= 0 || num7 == num)
					{
						return;
					}
					if (PortOwners.IsListener(num6, num, tcp: true))
					{
						if (LooksLikeLocalProxy(appIdentity))
						{
							AppIdentity id = IdentityFor(num7);
							Interlocked.Add(ref GetAcc(id, appIdentity.Key).LoDown, num2);
						}
					}
					else
					{
						AppIdentity appIdentity2 = IdentityFor(num7);
						if (LooksLikeLocalProxy(appIdentity2))
						{
							Interlocked.Add(ref GetAcc(appIdentity, appIdentity2.Key).LoUp, num2);
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private static bool LooksLikeLocalProxy(AppIdentity id)
	{
		string text = ((id.Exe.Length > 0) ? Path.GetFileNameWithoutExtension(id.Exe) : id.Name);
		if (!string.IsNullOrEmpty(text) && ProxyExeNames.Contains(text))
		{
			return true;
		}
		if (id.Name.Length > 0)
		{
			string text2 = id.Name.ToLowerInvariant();
			string[] proxyNameFragments = ProxyNameFragments;
			foreach (string value in proxyNameFragments)
			{
				if (text2.Contains(value, StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static int[] ResolveFields(TraceEvent data)
	{
		string[] names = data.PayloadNames;
		return new int[6]
		{
			Find("PID"),
			Find("size"),
			Find("daddr"),
			Find("saddr"),
			Find("sport"),
			Find("dport")
		};
		int Find(string n)
		{
			for (int i = 0; i < names.Length; i++)
			{
				if (string.Equals(names[i], n, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
			return -1;
		}
	}

	private static int ToInt(object? v)
	{
		if (!(v is int result))
		{
			if (!(v is uint val))
			{
				if (!(v is long val2))
				{
					if (!(v is ulong val3))
					{
						if (!(v is short result2))
						{
							if (v is ushort result3)
							{
								return result3;
							}
							return 0;
						}
						return result2;
					}
					return (int)Math.Min(val3, 2147483647uL);
				}
				return (int)Math.Min(val2, 2147483647L);
			}
			return (int)Math.Min(val, 2147483647u);
		}
		return result;
	}

	private static bool IsLoopback(object? dst, object? src, bool v6)
	{
		if (!v6)
		{
			uint num = ((dst is uint num2) ? num2 : ((dst is int num3) ? ((uint)num3) : 0u));
			uint num4 = ((src is uint num5) ? num5 : ((src is int num6) ? ((uint)num6) : 0u));
			if (num == 0 && num4 == 0)
			{
				return false;
			}
			if ((num & 0xFF) != 127 && (num4 & 0xFF) != 127)
			{
				return num == num4;
			}
			return true;
		}
		if (dst is byte[] array && src is byte[] array2 && array.Length == 16 && array2.Length == 16)
		{
			if (IsV6Loopback(array) || IsV6Loopback(array2))
			{
				return true;
			}
			for (int i = 0; i < 16; i++)
			{
				if (array[i] != array2[i])
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static bool IsV6Loopback(byte[] a)
	{
		for (int i = 0; i < 15; i++)
		{
			if (a[i] != 0)
			{
				return false;
			}
		}
		return a[15] == 1;
	}

	private AppIdentity IdentityFor(int pid)
	{
		if (_idCache.TryGetValue(pid, out CachedIdentity value) && value.Valid)
		{
			return value.Id;
		}
		CachedIdentity cachedIdentity = Resolve(pid);
		_idCache[pid] = cachedIdentity;
		return cachedIdentity.Id;
	}

	private CachedIdentity Resolve(int pid)
	{
		try
		{
			using Process process = Process.GetProcessById(pid);
			string text = ProcessPath(pid);
			long startTicks = 0L;
			try
			{
				startTicks = process.StartTime.Ticks;
			}
			catch
			{
			}
			if (text.Length == 0 && _procStart.TryGetValue(pid, out (string, long, long) value))
			{
				(text, _, _) = value;
			}
			string processName = process.ProcessName;
			if (processName.Equals("svchost", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = ServiceNameFor(pid);
				string name = ((text2.Length > 0) ? ("سرویس ویندوز · " + text2) : "سرویس\u200cهای ویندوز");
				string key = ((text2.Length > 0) ? ("svc:" + text2.ToLowerInvariant()) : "svc:windows");
				return new CachedIdentity
				{
					Id = new AppIdentity(key, name, text, "Microsoft"),
					StartTicks = startTicks,
					Valid = true
				};
			}
			if (text.Length == 0)
			{
				return new CachedIdentity
				{
					Id = new AppIdentity("proc:" + processName.ToLowerInvariant(), processName, "", ""),
					StartTicks = startTicks,
					Valid = true
				};
			}
			(string desc, string company) tuple2 = FileInfoOf(text);
			string item = tuple2.desc;
			string item2 = tuple2.company;
			string name2 = ((item.Length > 0) ? item : Path.GetFileNameWithoutExtension(text));
			return new CachedIdentity
			{
				Id = new AppIdentity("exe:" + text.ToLowerInvariant(), name2, text, item2),
				StartTicks = startTicks,
				Valid = true
			};
		}
		catch
		{
			if (_procStart.TryGetValue(pid, out (string, long, long) value2) && value2.Item1.Length > 0)
			{
				(string desc, string company) tuple3 = FileInfoOf(value2.Item1);
				string item3 = tuple3.desc;
				string item4 = tuple3.company;
				string name3 = ((item3.Length > 0) ? item3 : Path.GetFileNameWithoutExtension(value2.Item1));
				return new CachedIdentity
				{
					Id = new AppIdentity("exe:" + value2.Item1.ToLowerInvariant(), name3, value2.Item1, item4),
					StartTicks = value2.Item2,
					Valid = true
				};
			}
			return new CachedIdentity
			{
				Id = AppIdentity.Unknown,
				StartTicks = 0L,
				Valid = true
			};
		}
	}

	private void RevalidateIdentities()
	{
		foreach (KeyValuePair<int, CachedIdentity> item in _idCache)
		{
			int key = item.Key;
			CachedIdentity value = item.Value;
			CachedIdentity value2;
			try
			{
				using Process process = Process.GetProcessById(key);
				long ticks = process.StartTime.Ticks;
				if (value.StartTicks != 0L && ticks != value.StartTicks)
				{
					_idCache.TryRemove(key, out value2);
				}
			}
			catch
			{
				_idCache.TryRemove(key, out value2);
			}
		}
	}

	private static (string desc, string company) FileInfoOf(string exe)
	{
		try
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(exe);
			return (desc: versionInfo.FileDescription?.Trim() ?? "", company: versionInfo.CompanyName?.Trim() ?? "");
		}
		catch
		{
			return (desc: "", company: "");
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(int access, bool inherit, int pid);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint h);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool QueryFullProcessImageNameW(nint h, int flags, StringBuilder buf, ref int size);

	private static string ProcessPath(int pid)
	{
		nint num = OpenProcess(4096, inherit: false, pid);
		if (num == IntPtr.Zero)
		{
			return "";
		}
		try
		{
			int size = 1024;
			StringBuilder stringBuilder = new StringBuilder(size);
			return QueryFullProcessImageNameW(num, 0, stringBuilder, ref size) ? stringBuilder.ToString() : "";
		}
		catch
		{
			return "";
		}
		finally
		{
			CloseHandle(num);
		}
	}

	public static Dictionary<int, int> TcpPortOwnersAll()
	{
		return PortOwners.AllTcpOwners();
	}

	public static (string Ip, int Port)? TcpRemoteForLocalPort(int localPort)
	{
		return PortOwners.RemoteForLocal(localPort);
	}

	public static string PidExeLeaf(int pid)
	{
		if (pid <= 0)
		{
			return "";
		}
		string text = ProcessPath(pid);
		if (text.Length == 0)
		{
			return "";
		}
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		string text2;
		if (num < 0)
		{
			text2 = text;
		}
		else
		{
			string text3 = text;
			int num2 = num + 1;
			text2 = text3.Substring(num2, text3.Length - num2);
		}
		return text2.Trim();
	}

	private void OnProcessEvent(TraceEvent data, int id)
	{
		switch (id)
		{
		case 2:
		{
			int num2 = ToInt(data.PayloadByName("ProcessID"));
			if (num2 > 0 && _procStart.TryGetValue(num2, out (string, long, long) value))
			{
				_procStart[num2] = (value.Item1, value.Item2, Environment.TickCount64);
			}
			break;
		}
		case 1:
		{
			int num = ToInt(data.PayloadByName("ProcessID"));
			if (num <= 0)
			{
				break;
			}
			string text = NtPathToDos((data.PayloadByName("ImageName") as string) ?? "");
			if (text.Length != 0)
			{
				_procStart[num] = (text, DateTime.Now.Ticks, 0L);
				if (_procStart.Count > 4096)
				{
					PruneProcStart();
				}
			}
			break;
		}
		}
	}

	private void PruneProcStart()
	{
		long tickCount = Environment.TickCount64;
		foreach (KeyValuePair<int, (string, long, long)> item in _procStart)
		{
			if (item.Value.Item3 != 0L && tickCount - item.Value.Item3 > 600000)
			{
				_procStart.TryRemove(item.Key, out (string, long, long) _);
			}
		}
	}

	private static string NtPathToDos(string ntPath)
	{
		if (ntPath.Length == 0)
		{
			return "";
		}
		if (ntPath.Length > 1 && ntPath[1] == ':')
		{
			return ntPath;
		}
		try
		{
			lock (DosMapGate)
			{
				if (_dosMap == null)
				{
					_dosMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					StringBuilder stringBuilder = new StringBuilder(512);
					DriveInfo[] drives = DriveInfo.GetDrives();
					for (int i = 0; i < drives.Length; i++)
					{
						string text = drives[i].Name.TrimEnd('\\', '/');
						if (QueryDosDeviceW(text, stringBuilder, stringBuilder.Capacity) != 0)
						{
							_dosMap[stringBuilder.ToString()] = text;
						}
					}
				}
				foreach (var (text4, text5) in _dosMap)
				{
					if (ntPath.StartsWith(text4, StringComparison.OrdinalIgnoreCase))
					{
						int i = text4.Length;
						return text5 + ntPath.Substring(i, ntPath.Length - i);
					}
				}
			}
		}
		catch
		{
		}
		return "";
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint QueryDosDeviceW(string deviceName, StringBuilder target, int max);

	private static string ServiceNameFor(int pid)
	{
		lock (SvcGate)
		{
			if ((DateTime.UtcNow - _svcAtUtc).TotalSeconds > 60.0)
			{
				_svcByPid = EnumServicePids();
				_svcAtUtc = DateTime.UtcNow;
			}
			string value;
			return _svcByPid.TryGetValue(pid, out value) ? value : "";
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint OpenSCManagerW(string? machine, string? database, int access);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CloseServiceHandle(nint h);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool EnumServicesStatusExW(nint scm, int infoLevel, int serviceType, int serviceState, nint buffer, int bufSize, out int bytesNeeded, out int servicesReturned, ref int resumeHandle, string? groupName);

	private static Dictionary<int, string> EnumServicePids()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		nint num = OpenSCManagerW(null, null, 4);
		if (num == IntPtr.Zero)
		{
			return dictionary;
		}
		nint num2 = IntPtr.Zero;
		try
		{
			int resumeHandle = 0;
			EnumServicesStatusExW(num, 0, 48, 1, IntPtr.Zero, 0, out var bytesNeeded, out var servicesReturned, ref resumeHandle, null);
			if (bytesNeeded <= 0)
			{
				return dictionary;
			}
			num2 = Marshal.AllocHGlobal(bytesNeeded);
			resumeHandle = 0;
			if (!EnumServicesStatusExW(num, 0, 48, 1, num2, bytesNeeded, out servicesReturned, out var servicesReturned2, ref resumeHandle, null))
			{
				return dictionary;
			}
			int num3 = Marshal.SizeOf<ENUM_SERVICE_STATUS_PROCESS>();
			for (int i = 0; i < servicesReturned2; i++)
			{
				ENUM_SERVICE_STATUS_PROCESS eNUM_SERVICE_STATUS_PROCESS = Marshal.PtrToStructure<ENUM_SERVICE_STATUS_PROCESS>(num2 + i * num3);
				if (eNUM_SERVICE_STATUS_PROCESS.dwProcessId > 0)
				{
					string text = ((eNUM_SERVICE_STATUS_PROCESS.lpServiceName != IntPtr.Zero) ? (Marshal.PtrToStringUni(eNUM_SERVICE_STATUS_PROCESS.lpServiceName) ?? "") : "");
					if (text.Length != 0)
					{
						dictionary.TryAdd(eNUM_SERVICE_STATUS_PROCESS.dwProcessId, text);
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (num2 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(num2);
			}
			CloseServiceHandle(num);
		}
		return dictionary;
	}

	private void LiveTickSafe()
	{
		try
		{
			_live.Tick(_acc, _memory);
		}
		catch (Exception ex)
		{
			HelperLog.Error("net usage: live tick failed", ex);
		}
	}

	internal List<NetUsageLive.Row> LiveSnapshot()
	{
		return _live.Snapshot();
	}

	private void FlushSafe()
	{
		try
		{
			Flush();
		}
		catch (Exception ex)
		{
			HelperLog.Error("net usage: flush failed", ex);
		}
	}

	public IReadOnlyList<NetUsageStore.Sample> Flush()
	{
		DateTimeOffset now = DateTimeOffset.Now;
		List<Acc> list = new List<Acc>();
		string[] array = _acc.Keys.ToArray();
		foreach (string key in array)
		{
			if (_acc.TryRemove(key, out Acc value))
			{
				list.Add(value);
			}
		}
		List<NetUsageStore.Sample> list2 = Resolve(list, _memory);
		_memory.Prune();
		if (list2.Count > 0)
		{
			NetUsageStore.Write(list2, now);
		}
		RevalidateIdentities();
		PruneProcStart();
		if ((now - _lastMaintain).TotalMinutes >= 30.0)
		{
			_lastMaintain = now;
			try
			{
				NetUsageStore.Maintain(now);
			}
			catch (Exception ex)
			{
				HelperLog.Error("net usage: maintain failed", ex);
			}
		}
		return list2;
	}

	internal static List<NetUsageStore.Sample> Resolve(List<Acc> taken, ResolveMemory? memory = null)
	{
		ResolveMemory resolveMemory = memory ?? new ResolveMemory();
		List<NetUsageStore.Sample> list = new List<NetUsageStore.Sample>();
		List<Acc> list2 = new List<Acc>();
		foreach (Acc item3 in taken)
		{
			if (item3.Via.Length > 0 && item3.Via != item3.Id.Key && (item3.LoUp > 0 || item3.LoDown > 0))
			{
				list2.Add(item3);
			}
		}
		HashSet<string> hashSet = new HashSet<string>(list2.Select((Acc l) => l.Via), StringComparer.Ordinal);
		foreach (Acc item4 in list2)
		{
			resolveMemory.ProxySeenMs[item4.Via] = resolveMemory.Now;
		}
		foreach (KeyValuePair<string, long> proxySeenM in resolveMemory.ProxySeenMs)
		{
			if (resolveMemory.Fresh(proxySeenM.Value))
			{
				hashSet.Add(proxySeenM.Key);
			}
		}
		Dictionary<string, string> parent = resolveMemory.Parent;
		foreach (Acc item5 in list2)
		{
			if (hashSet.Contains(item5.Id.Key))
			{
				Union(item5.Id.Key, item5.Via);
			}
		}
		HashSet<Acc> hashSet2 = new HashSet<Acc>();
		List<Acc> list3 = new List<Acc>();
		foreach (Acc item6 in list2)
		{
			if (hashSet.Contains(item6.Id.Key))
			{
				hashSet2.Add(item6);
			}
			else
			{
				list3.Add(item6);
			}
		}
		Dictionary<string, List<Acc>> dictionary = new Dictionary<string, List<Acc>>(StringComparer.Ordinal);
		foreach (Acc item7 in taken)
		{
			if (item7.Via.StartsWith("vpn:", StringComparison.Ordinal))
			{
				if (!dictionary.TryGetValue(item7.Via, out var value))
				{
					value = (dictionary[item7.Via] = new List<Acc>());
				}
				value.Add(item7);
			}
		}
		HashSet<Acc> hashSet3 = new HashSet<Acc>();
		string key;
		List<Acc> value2;
		foreach (KeyValuePair<string, List<Acc>> item8 in dictionary)
		{
			item8.Deconstruct(out key, out value2);
			string tunKey = key;
			List<Acc> list5 = value2;
			string[] tokens = AdapterTokens(tunKey);
			foreach (Acc item9 in list5)
			{
				if (NameMatches(item9.Id, tokens) || hashSet.Contains(item9.Id.Key))
				{
					hashSet3.Add(item9);
				}
			}
		}
		Dictionary<string, List<Acc>> external = new Dictionary<string, List<Acc>>(StringComparer.Ordinal);
		foreach (Acc item10 in taken)
		{
			if (item10.Via.Length == 0 || hashSet3.Contains(item10))
			{
				if (!external.TryGetValue(item10.Id.Key, out List<Acc> value3))
				{
					value3 = (external[item10.Id.Key] = new List<Acc>());
				}
				value3.Add(item10);
			}
		}
		Dictionary<string, (long Up, long Down)> cut = new Dictionary<string, (long, long)>(StringComparer.Ordinal);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.Ordinal);
		Dictionary<string, List<string>> dictionary3 = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (string item11 in hashSet)
		{
			string key2 = Find(item11);
			if (!dictionary2.TryGetValue(key2, out var value4) || ExternalBytes(item11) > ExternalBytes(value4))
			{
				dictionary2[key2] = item11;
			}
			if (!dictionary3.TryGetValue(key2, out var value5))
			{
				value5 = (dictionary3[key2] = new List<string>());
			}
			value5.Add(item11);
		}
		Dictionary<Acc, string> dictionary4 = new Dictionary<Acc, string>();
		foreach (IGrouping<string, Acc> item12 in from l in list3
			group l by Find(l.Via))
		{
			string key3 = item12.Key;
			List<string> list8 = dictionary3.GetValueOrDefault(key3) ?? new List<string> { key3 };
			long num = 0L;
			long num2 = 0L;
			foreach (string item13 in list8)
			{
				(long Up, long Down) tuple = ExternalOf(item13);
				long item = tuple.Up;
				long item2 = tuple.Down;
				num += item;
				num2 += item2;
			}
			if (num <= 0 && num2 <= 0)
			{
				continue;
			}
			long num3 = 0L;
			long num4 = 0L;
			foreach (Acc item14 in item12)
			{
				num3 += Interlocked.Read(in item14.LoUp);
				num4 += Interlocked.Read(in item14.LoDown);
			}
			double num5 = ((num3 > 0) ? Math.Min(1.0, (double)num / (double)num3) : 0.0);
			double num6 = ((num4 > 0) ? Math.Min(1.0, (double)num2 / (double)num4) : 0.0);
			long num7 = 0L;
			long num8 = 0L;
			string valueOrDefault = dictionary2.GetValueOrDefault(key3, key3);
			foreach (Acc item15 in item12)
			{
				long num9 = (long)((double)Interlocked.Read(in item15.LoUp) * num5);
				long num10 = (long)((double)Interlocked.Read(in item15.LoDown) * num6);
				item15.Up += num9;
				item15.Down += num10;
				dictionary4[item15] = valueOrDefault;
				num7 += num9;
				num8 += num10;
			}
			double num11 = ((IEnumerable<string>)list8).Sum((Func<string, long>)ExternalBytes);
			foreach (string item16 in list8)
			{
				double num12 = ((num11 > 0.0) ? ((double)ExternalBytes(item16) / num11) : 0.0);
				Cut(item16, (long)((double)num7 * num12), (long)((double)num8 * num12));
			}
		}
		Dictionary<string, string> dictionary5 = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, List<Acc>> item17 in dictionary)
		{
			item17.Deconstruct(out key, out value2);
			string text = key;
			List<Acc> list9 = value2;
			string[] tokens2 = AdapterTokens(text);
			long num13 = 0L;
			long num14 = 0L;
			HashSet<string> hashSet4 = new HashSet<string>(StringComparer.Ordinal);
			foreach (Acc item18 in list9)
			{
				if (!hashSet3.Contains(item18))
				{
					num13 += Interlocked.Read(in item18.Up);
					num14 += Interlocked.Read(in item18.Down);
					hashSet4.Add(item18.Id.Key);
				}
			}
			if (num13 > 0 || num14 > 0)
			{
				string text2 = FindTunnelCarrier(tokens2, num13 + num14, external, hashSet4, hashSet, ExternalBytes);
				if (text2 == null && resolveMemory.TunnelCarrier.TryGetValue(text, out (string, long) value6) && resolveMemory.Fresh(value6.Item2))
				{
					(text2, _) = value6;
				}
				if (text2 != null)
				{
					resolveMemory.TunnelCarrier[text] = (text2, resolveMemory.Now);
					string key4 = Find(text2);
					dictionary5[text] = dictionary2.GetValueOrDefault(key4, text2);
					Cut(text2, num13, num14);
				}
			}
		}
		Dictionary<string, (long, long)> dictionary6 = new Dictionary<string, (long, long)>(cut, StringComparer.Ordinal);
		Dictionary<string, AppIdentity> dictionary7 = new Dictionary<string, AppIdentity>(StringComparer.Ordinal);
		foreach (Acc acc in taken)
		{
			if (hashSet2.Contains(acc))
			{
				continue;
			}
			long num15 = Interlocked.Read(in acc.Up);
			long num16 = Interlocked.Read(in acc.Down);
			bool flag = acc.Via.Length == 0 || hashSet3.Contains(acc);
			string text3 = acc.Via;
			string value7;
			if (hashSet3.Contains(acc))
			{
				text3 = "";
			}
			else if (dictionary4.TryGetValue(acc, out value7))
			{
				text3 = ((value7 == acc.Id.Key) ? "" : value7);
			}
			else if (text3.Length > 0)
			{
				if (dictionary5.TryGetValue(text3, out var value8))
				{
					text3 = ((value8 == acc.Id.Key) ? "" : value8);
				}
				else
				{
					if (!text3.StartsWith("vpn:", StringComparison.Ordinal))
					{
						continue;
					}
					dictionary7[text3] = TunnelIdentity(text3);
				}
			}
			if (flag && dictionary6.TryGetValue(acc.Id.Key, out var value9) && (value9.Item1 > 0 || value9.Item2 > 0))
			{
				long num17 = Math.Min(num15, value9.Item1);
				long num18 = Math.Min(num16, value9.Item2);
				num15 -= num17;
				num16 -= num18;
				dictionary6[acc.Id.Key] = (value9.Item1 - num17, value9.Item2 - num18);
			}
			if (num15 <= 0 && num16 <= 0)
			{
				if (flag && (cut.ContainsKey(acc.Id.Key) || hashSet.Contains(acc.Id.Key)) && !list.Any((NetUsageStore.Sample x) => x.AppKey == acc.Id.Key && x.Via.Length == 0))
				{
					list.Add(new NetUsageStore.Sample(acc.Id.Key, acc.Id.Name, acc.Id.Exe, acc.Id.Publisher, 0L, 0L));
				}
			}
			else
			{
				list.Add(new NetUsageStore.Sample(acc.Id.Key, acc.Id.Name, acc.Id.Exe, acc.Id.Publisher, num15, num16, text3));
			}
		}
		foreach (KeyValuePair<string, AppIdentity> item19 in dictionary7)
		{
			item19.Deconstruct(out key, out var value10);
			string appKey = key;
			AppIdentity appIdentity = value10;
			list.Add(new NetUsageStore.Sample(appKey, appIdentity.Name, "", "", 0L, 0L));
		}
		return Merge(list);
		void Cut(string key5, long up, long down)
		{
			(long, long) valueOrDefault2 = cut.GetValueOrDefault(key5);
			cut[key5] = (valueOrDefault2.Item1 + up, valueOrDefault2.Item2 + down);
		}
		long ExternalBytes(string key5)
		{
			var (num19, num20) = ExternalOf(key5);
			return num19 + num20;
		}
		(long Up, long Down) ExternalOf(string key5)
		{
			long num19 = 0L;
			long num20 = 0L;
			if (external.TryGetValue(key5, out List<Acc> value11))
			{
				foreach (Acc item20 in value11)
				{
					num19 += Interlocked.Read(in item20.Up);
					num20 += Interlocked.Read(in item20.Down);
				}
			}
			return (Up: num19, Down: num20);
		}
		string Find(string k)
		{
			parent.TryAdd(k, k);
			while (parent[k] != k)
			{
				parent[k] = parent[parent[k]];
				k = parent[k];
			}
			return k;
		}
		void Union(string a, string b)
		{
			string text4 = Find(a);
			string text5 = Find(b);
			if (text4 != text5)
			{
				parent[text4] = text5;
			}
		}
	}

	private static List<NetUsageStore.Sample> Merge(List<NetUsageStore.Sample> rows)
	{
		Dictionary<(string App, string Via), NetUsageStore.Sample> byKey = new Dictionary<(string, string), NetUsageStore.Sample>();
		List<(string, string)> list = new List<(string, string)>();
		foreach (NetUsageStore.Sample row in rows)
		{
			(string, string) tuple = (row.AppKey, row.Via);
			if (byKey.TryGetValue(tuple, out NetUsageStore.Sample value))
			{
				byKey[tuple] = value with
				{
					Up = value.Up + row.Up,
					Down = value.Down + row.Down,
					Name = ((value.Name.Length > 0) ? value.Name : row.Name),
					Exe = ((value.Exe.Length > 0) ? value.Exe : row.Exe),
					Publisher = ((value.Publisher.Length > 0) ? value.Publisher : row.Publisher)
				};
			}
			else
			{
				byKey[tuple] = row;
				list.Add(tuple);
			}
		}
		return list.Select(((string App, string Via) k) => byKey[k]).ToList();
	}

	private static string[] AdapterTokens(string tunKey)
	{
		string text;
		if (!tunKey.StartsWith("vpn:", StringComparison.Ordinal))
		{
			text = tunKey;
		}
		else
		{
			text = tunKey.Substring(4, tunKey.Length - 4);
		}
		string text2 = text;
		string[] source = text2.Split(new char[9] { ' ', '-', '_', '.', '(', ')', '#', '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>();
		foreach (string item in source.Append(text2))
		{
			string text3 = Normalize(item);
			bool flag = text3.Length >= 4;
			if (flag)
			{
				bool flag2;
				switch (text3)
				{
				case "tunnel":
				case "adapter":
				case "wintun":
				case "ethernet":
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = !flag2;
			}
			if (flag)
			{
				list.Add(text3);
			}
		}
		return list.Distinct().ToArray();
	}

	private static string Normalize(string s)
	{
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			if (char.IsAsciiLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
		}
		return stringBuilder.ToString();
	}

	private static bool NameMatches(AppIdentity id, string[] tokens)
	{
		if (tokens.Length == 0)
		{
			return false;
		}
		string hay = Normalize(id.Name + id.Exe);
		return tokens.Any((string t) => hay.Contains(t, StringComparison.Ordinal));
	}

	private static string? FindTunnelCarrier(string[] tokens, long tunneledTotal, Dictionary<string, List<Acc>> external, HashSet<string> clientKeys, HashSet<string> proxyKeys, Func<string, long> externalBytes)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		double num = double.MaxValue;
		foreach (var (text5, source) in external)
		{
			long num2 = externalBytes(text5);
			if (num2 <= 0)
			{
				continue;
			}
			if (source.Any((Acc r) => NameMatches(r.Id, tokens)))
			{
				if (text == null)
				{
					text = text5;
				}
			}
			else
			{
				if (clientKeys.Contains(text5))
				{
					continue;
				}
				if (proxyKeys.Contains(text5))
				{
					if (text2 == null || num2 > externalBytes(text2))
					{
						text2 = text5;
					}
					continue;
				}
				double num3 = (double)num2 / (double)tunneledTotal;
				if ((!(num3 < 0.7) && !(num3 > 2.0)) || 1 == 0)
				{
					double num4 = Math.Abs(1.0 - num3);
					if (num4 < num)
					{
						num = num4;
						text3 = text5;
					}
				}
			}
		}
		return text ?? text2 ?? text3;
	}

	public IReadOnlyList<PeekRow> Peek()
	{
		return _acc.Select((KeyValuePair<string, Acc> kv) => new PeekRow(kv.Value.Id.Key, kv.Value.Id.Name, kv.Value.Up, kv.Value.Down, kv.Value.LoUp, kv.Value.LoDown, kv.Value.Via)).ToList();
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_flushTimer?.Dispose();
		}
		catch
		{
		}
		_flushTimer = null;
		try
		{
			_liveTimer?.Dispose();
		}
		catch
		{
		}
		_liveTimer = null;
		try
		{
			FlushSafe();
		}
		catch
		{
		}
		try
		{
			_session?.Dispose();
		}
		catch
		{
		}
		_session = null;
		try
		{
			_pump?.Join(2000);
		}
		catch
		{
		}
		NetUsageStore.Close();
	}
}
