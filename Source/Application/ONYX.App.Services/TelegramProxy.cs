using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

// Windows system-proxy aware transport for the Telegram Bot API (Direct mode in
// the app, and the relay's api.telegram.org bridge). Read-only: it never writes
// registry or WinINET/WinHTTP settings, and it is installed ONLY on the
// Telegram HttpClient instances (Http / PollHttp / DocHttp in TelegramBotService,
// Tg in the relay), so no other app traffic is affected.
//
// Behaviour: every request first uses the plain direct path. Connection-level
// failures (socket errors, timeouts, hangs that hit the caller's request window,
// proxy refusal) are counted in a shared process-wide state machine; because
// censored networks often BLACKHOLE Telegram instead of refusing it, a single
// direct failure is enough to adopt the proxy configured in Windows Settings
// ("System proxy" / LAN settings -> manual proxy): HTTP/HTTPS proxies first,
// SOCKS5 second (v2rayN, Clash and Nekoray all expose these ports in their
// System Proxy mode; a WinHTTP/PAC-resolved proxy is used when the manual
// registry entries are absent). While a system proxy is configured, failed
// proxy tiers rotate only between proxy tiers and never silently fall back to
// "direct": TUN/fake-IP VPNs make real direct connections blackhole even when
// the OS reports internet, so recovery is driven exclusively by the scheduled
// direct re-probe (every few minutes), which restores the direct path on
// success. When no Windows proxy is enabled this is exactly a direct client
// (same behaviour as before this layer existed). TCP connects are hard-bounded
// to 10 s so silent hangs escalate fast instead of parking on a long-poll window.
//
// Loopback hosts and the Windows proxy bypass list (<loopback>, <local>,
// domain/IP patterns, "*") are always contacted directly, so the app<->local
// relay RPC on 127.0.0.1 never detours through a proxy.
//
// Single-source file: this exact copy also lives in the relay project
// (TgRelay/TelegramProxy.cs). Keep both in sync.

namespace Onyx.Net
{
	/// <summary>Parsed, read-only snapshot of the Windows (WinINET) system proxy configuration.</summary>
	internal sealed class WindowsProxyConfig
	{
		/// <summary>HTTP proxy endpoint (scheme http://, may carry credentials), or null.</summary>
		public Uri? Http;

		/// <summary>SOCKS5 endpoint (scheme socks5://, may carry credentials), or null.</summary>
		public Uri? Socks;

		/// <summary>Raw ProxyOverride entries from Windows (bypass list).</summary>
		public string[] Bypass = Array.Empty<string>();

		/// <summary>True when the Windows system proxy is enabled in the registry (ProxyEnable=1) even
		/// if no usable endpoint could be parsed. Kept for diagnostics; the direct tier of
		/// ProxyFallbackHandler is pinned UseProxy=false unconditionally, because .NET's
		/// SocketsHttpHandler otherwise honours the system proxy implicitly.</summary>
		public bool ExplicitlyEnabled;

		/// <summary>True when at least one usable proxy endpoint exists.</summary>
		public bool HasAny => Http != null || Socks != null;

		/// <summary>Value-equality token: changes only when the effective configuration actually
		/// changed, so cached per-handler invokers are not rebuilt (and in-flight long-polls are
		/// not killed) on every periodic registry refresh.</summary>
		public string Signature =>
			(Http?.ToString() ?? "-") + "|" + (Socks?.ToString() ?? "-") + "|" + string.Join(";", Bypass) + "|" + (ExplicitlyEnabled ? "e" : "-");

		/// <summary>True when the proxy configuration actually exposes one or more endpoints.</summary>
		public bool HasUsableEndpoints => HasAny;

		/// <summary>Extracts optional user/password embedded in a proxy Uri's UserInfo ("user:pass").</summary>
		public static bool TryGetCredentials(Uri proxy, out string user, out string pass)
		{
			user = string.Empty;
			pass = string.Empty;
			string info = proxy.UserInfo;
			if (string.IsNullOrEmpty(info))
			{
				return false;
			}
			int colon = info.IndexOf(':');
			if (colon >= 0)
			{
				user = Uri.UnescapeDataString(info.Substring(0, colon));
				pass = Uri.UnescapeDataString(info.Substring(colon + 1));
			}
			else
			{
				user = Uri.UnescapeDataString(info);
			}
			return user.Length > 0;
		}

		public static bool IsLoopbackHost(string? host)
		{
			if (string.IsNullOrEmpty(host))
			{
				return true;
			}
			if (string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (IPAddress.TryParse(host, out IPAddress? ip))
			{
				return IPAddress.IsLoopback(ip);
			}
			return false;
		}

		public bool IsBypassed(string? host)
		{
			if (IsLoopbackHost(host))
			{
				return true;
			}
			string h = (host ?? string.Empty).TrimEnd('.');
			if (h.Length == 0)
			{
				return true;
			}
			foreach (string raw in Bypass)
			{
				string p = raw.Trim();
				if (p.Length == 0)
				{
					continue;
				}
				if (p == "*")
				{
					return true;
				}
				if (string.Equals(p, "<loopback>", StringComparison.OrdinalIgnoreCase))
				{
					continue; // already covered by IsLoopbackHost
				}
				if (string.Equals(p, "<proxy>", StringComparison.OrdinalIgnoreCase))
				{
					continue; // "bypass proxy for local addresses" marker
				}
				if (string.Equals(p, "<local>", StringComparison.OrdinalIgnoreCase))
				{
					if (h.IndexOf('.') < 0)
					{
						return true;
					}
					continue;
				}
				if (MatchGlob(h, p))
				{
					return true;
				}
			}
			return false;
		}

		// WinINET-style matching: "*.dom", ".dom", "dom", "10.0.*" and exact strings.
		private static bool MatchGlob(string host, string pattern)
		{
			if (pattern.IndexOf('*') >= 0)
			{
				string[] parts = pattern.Split('*');
				int idx = 0;
				for (int i = 0; i < parts.Length; i++)
				{
					string part = parts[i];
					if (part.Length == 0)
					{
						continue;
					}
					int found = host.IndexOf(part, idx, StringComparison.OrdinalIgnoreCase);
					if (found < 0)
					{
						return false;
					}
					if (i == 0 && found != 0)
					{
						return false; // leading text must anchor at the start
					}
					idx = found + part.Length;
				}
				if (parts[parts.Length - 1].Length > 0)
				{
					return host.EndsWith(parts[parts.Length - 1], StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			if (pattern[0] == '.')
			{
				return host.EndsWith(pattern, StringComparison.OrdinalIgnoreCase)
					|| string.Equals(host, pattern.Substring(1), StringComparison.OrdinalIgnoreCase);
			}
			return string.Equals(host, pattern, StringComparison.OrdinalIgnoreCase);
		}

		// ---------------- registry read (advapi32 P/Invoke: no extra packages,
		// works from the plain net8.0 relay project too) ----------------

		private const string InternetSettingsKey = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
		private static readonly IntPtr HKEY_CURRENT_USER = new IntPtr(0x80000001);
		private const int RRF_RT_REG_SZ = 0x0002;
		private const int RRF_RT_REG_EXPAND_SZ = 0x0004;
		private const int ERROR_SUCCESS = 0;

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern int RegGetValueW(IntPtr hkey, string subKey, string value, int flags, out int regType, IntPtr data, ref int dataSize);

		// NOTE: RegGetValueW with RRF_RT_REG_DWORD has failed here in practice (ERROR_INVALID_PARAMETER
		// on live machines), silently killing the whole registry branch. DWORD reads therefore use
		// RRF_RT_ANY and verify the returned type explicitly.
		private const int RRF_RT_ANY = 0x0000FFFF;
		private const int REG_DWORD = 4;
		private const int REG_NONE = 0;

			/// <summary>Reads HKCU Internet Settings (ProxyEnable/ProxyServer/ProxyOverride). Never writes
		/// anything. Returns null when no proxy is configured anywhere.</summary>
		public static WindowsProxyConfig? Read()
		{
			try
			{
				if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
				{
					return null;
				}
				bool enabled = TryReadDword("ProxyEnable", out int flag) && flag == 1;
				WindowsProxyConfig? cfg = null;
				if (enabled)
				{
					string? server = ReadString("ProxyServer");
					if (!string.IsNullOrWhiteSpace(server))
					{
						cfg = Parse(server!, ReadString("ProxyOverride"));
					}
					cfg ??= new WindowsProxyConfig();
					cfg.ExplicitlyEnabled = true;
					if (cfg.HasAny)
					{
						return cfg;
					}
					// manual proxy enabled but no parseable endpoint: keep re-checking via
					// WinHTTP every refresh cycle in case the client configures it late
					WindowsProxyConfig? live = ProbeWinHttp();
					return live ?? cfg;
				}
				// no manual proxy: the WinHTTP/PAC surface changes rarely and a miss can mean
				// repeated WPAD timeouts, so it is probed once per process and cached
				if (!_winHttpTried)
				{
					_winHttpTried = true;
					_winHttpCache = ProbeWinHttp();
				}
				return _winHttpCache;
			}
			catch
			{
				return null; // detection must never break the caller
			}
		}

		private static bool _winHttpTried;
		private static WindowsProxyConfig? _winHttpCache;

		// Covers the remaining "system proxy" surfaces (Clash WinHTTP mode, PAC/WPAD, proxies
		// imported via `netsh winhttp import`). GetSystemWebProxy may start a WPAD query, so the
		// resolution runs time-boxed on a background task.
		private static WindowsProxyConfig? ProbeWinHttp()
		{
			try
			{
				Uri target = new Uri("https://api.telegram.org/bot0/getMe");
				Task<Uri?> resolve = Task.Run<Uri?>(() =>
				{
					try
					{
						IWebProxy p = WebRequest.GetSystemWebProxy();
						if (p.IsBypassed(target))
						{
							return null;
						}
						Uri? u = p.GetProxy(target);
						if (u == null || !u.IsAbsoluteUri || string.IsNullOrEmpty(u.Host))
						{
							return null;
						}
						if (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps)
						{
							return null;
						}
						if (string.Equals(u.Host, target.Host, StringComparison.OrdinalIgnoreCase) && u.Port == target.Port)
						{
							return null; // no proxy: the resolver echoed the destination
						}
						return u;
					}
					catch
					{
						return null;
					}
				});
				if (!resolve.Wait(2500))
				{
					return null;
				}
				Uri? proxy = resolve.Result;
				if (proxy == null)
				{
					return null;
				}
				return new WindowsProxyConfig { Http = proxy };
			}
			catch
			{
				return null;
			}
		}

		/// <summary>Parses WinINET ProxyServer/ProxyOverride strings. Exposed for tests.</summary>
		public static WindowsProxyConfig? Parse(string proxyServer, string? proxyOverride)
		{
			WindowsProxyConfig? cfg = null;
			foreach (string raw in proxyServer.Split(';'))
			{
				string entry = raw.Trim();
				if (entry.Length == 0)
				{
					continue;
				}
				string scheme;
				string value;
				int eq = entry.IndexOf('=');
				if (eq >= 0)
				{
					scheme = entry.Substring(0, eq).Trim().ToLowerInvariant();
					value = entry.Substring(eq + 1).Trim();
				}
				else
				{
					scheme = "http"; // bare "host:port" is the generic proxy
					value = entry;
				}
				if (value.Length == 0)
				{
					continue;
				}
				switch (scheme)
				{
					case "http":
					case "https":
						cfg ??= new WindowsProxyConfig();
						cfg.Http ??= NormalizeProxyUri(value, "http");
						break;
					case "socks":
						cfg ??= new WindowsProxyConfig();
						cfg.Socks ??= NormalizeProxyUri(value, "socks5");
						break;
					case "sockss":
						// SOCKS-over-TLS is not modelled by HttpClient tunnels; ignore so
						// the HTTP/HTTPS or plain SOCKS entries are used instead.
						break;
				}
			}
			if (cfg == null || !cfg.HasAny)
			{
				return null;
			}
			if (!string.IsNullOrWhiteSpace(proxyOverride))
			{
				// WinINET separates ProxyOverride entries with ';'; tolerate ',' too.
				cfg.Bypass = proxyOverride!.Split(new[] { ';', ',' });
			}
			return cfg;
		}

		private static Uri? NormalizeProxyUri(string value, string scheme)
		{
			try
			{
				if (value.IndexOf("://", StringComparison.Ordinal) < 0)
				{
					value = scheme + "://" + value;
				}
				Uri uri = new Uri(value);
				if (!uri.IsAbsoluteUri || uri.Host.Length == 0 || uri.Port <= 0)
				{
					return null;
				}
				// keep scheme only as http/socks5 marker
				return new UriBuilder(uri) { Scheme = scheme }.Uri;
			}
			catch
			{
				return null;
			}
		}

		private static string? ReadString(string name)
		{
			int size = 0;
			int rc = RegGetValueW(HKEY_CURRENT_USER, InternetSettingsKey, name, RRF_RT_REG_SZ | RRF_RT_REG_EXPAND_SZ, out int regType, IntPtr.Zero, ref size);
			if (rc != ERROR_SUCCESS || size <= 0)
			{
				return null;
			}
			IntPtr buf = Marshal.AllocHGlobal(size);
			try
			{
				rc = RegGetValueW(HKEY_CURRENT_USER, InternetSettingsKey, name, RRF_RT_REG_SZ | RRF_RT_REG_EXPAND_SZ, out regType, buf, ref size);
				if (rc != ERROR_SUCCESS)
				{
					return null;
				}
				return Marshal.PtrToStringUni(buf);
			}
			finally
			{
				Marshal.FreeHGlobal(buf);
			}
		}

		private static bool TryReadDword(string name, out int value)
		{
			value = 0;
			int size = 4;
			int rc = RegGetValueW(HKEY_CURRENT_USER, InternetSettingsKey, name, RRF_RT_ANY, out int regType, IntPtr.Zero, ref size);
			if (rc != ERROR_SUCCESS || size < 4 || (regType != REG_DWORD && regType != REG_NONE))
			{
				return false;
			}
			IntPtr buf = Marshal.AllocHGlobal(size);
			try
			{
				rc = RegGetValueW(HKEY_CURRENT_USER, InternetSettingsKey, name, RRF_RT_ANY, out regType, buf, ref size);
				if (rc != ERROR_SUCCESS || (regType != REG_DWORD && regType != REG_NONE))
				{
					return false;
				}
				value = Marshal.ReadInt32(buf);
				return true;
			}
			finally
			{
				Marshal.FreeHGlobal(buf);
			}
		}
	}

	/// <summary>Process-wide failover state shared by every Telegram HttpClient in this process.</summary>
	internal static class ProxyLink
	{
		public const int Direct = 0;
		public const int HttpProxy = 1;
		public const int SocksProxy = 2;

		private const int FailThreshold = 2;         // consecutive connect failures before proxy-to-proxy rotation
		private const int DirectAdoptThreshold = 1;  // a single direct failure adopts a configured system proxy
		private const double ProbeMinutes = 10.0;    // direct re-probe cadence while on a proxy
		private const double ConfigRefreshMinutes = 1.0;

		private static readonly object Lk = new object();
		private static WindowsProxyConfig? _cfg;
		private static bool _cfgLoaded;
		private static DateTime _cfgReadUtc = DateTime.MinValue;
		private static int _current = Direct;
		private static int _fails;
		private static DateTime _lastProbeUtc = DateTime.MinValue;
		private static bool _probeInFlight;

		/// <summary>Optional diagnostic sink (LogService on the app, tg-relay.log in the relay).</summary>
		public static Action<string>? Log;

		/// <summary>Test seam: replaces the registry-derived configuration (never mutates Windows settings).</summary>
		internal static WindowsProxyConfig? ConfigOverride;

		internal static int CurrentTransport
		{
			get
			{
				lock (Lk)
				{
					return _current;
				}
			}
		}

		public static string TransportName(int transport)
		{
			return transport switch
			{
				HttpProxy => "system HTTP proxy",
				SocksProxy => "system SOCKS5 proxy",
				_ => "direct",
			};
		}

		/// <summary>Cached read of the Windows proxy configuration (refreshed once a minute).</summary>
		public static WindowsProxyConfig? GetConfig()
		{
			lock (Lk)
			{
				return GetConfigLocked(true);
			}
		}

		private static WindowsProxyConfig? GetConfigLocked(bool refresh)
		{
			ConfigRefresh(refresh);
			return _cfg;
		}

		private static void ConfigRefresh(bool refresh)
		{
			DateTime now = DateTime.UtcNow;
			if (!_cfgLoaded || (refresh && (now - _cfgReadUtc).TotalMinutes >= ConfigRefreshMinutes))
			{
				_cfg = ConfigOverride ?? WindowsProxyConfig.Read();
				_cfgReadUtc = now;
				_cfgLoaded = true;
			}
		}

		/// <summary>Picks the transport for the next request and reports whether it is a scheduled direct re-probe.</summary>
		public static int AcquireTransport(out bool probing)
		{
			probing = false;
			lock (Lk)
			{
				WindowsProxyConfig? cfg = GetConfigLocked(true);
				if (cfg == null)
				{
					_current = Direct;
					return Direct;
				}
				// configuration may have changed under the active transport
				if (_current == HttpProxy && cfg.Http == null)
				{
					_current = cfg.Socks != null ? SocksProxy : Direct;
				}
				else if (_current == SocksProxy && cfg.Socks == null)
				{
					_current = cfg.Http != null ? HttpProxy : Direct;
				}
				if (_current == Direct)
				{
					return Direct;
				}
				if (!_probeInFlight && (DateTime.UtcNow - _lastProbeUtc).TotalMinutes >= ProbeMinutes)
				{
					_probeInFlight = true;
					_lastProbeUtc = DateTime.UtcNow;
					probing = true;
				}
				return _current;
			}
		}

		/// <summary>Feeds one request outcome into the state machine. Note: a "Direct" result can be
		/// reported by an out-of-band probe while _current is already a proxy tier (the direct tier
		/// itself is not selected while a system proxy is configured); only results for the ACTIVE
		/// transport drive rotation, and they use a stricter threshold so one dead proxy endpoint
		/// can never masquerade as "direct works".</summary>
		public static void OnResult(int transport, bool ok, bool probing)
		{
			lock (Lk)
			{
				if (probing)
				{
					_probeInFlight = false;
					if (ok && _current != Direct)
					{
						Log?.Invoke("direct connectivity restored; leaving " + TransportName(_current) + " mode");
						_current = Direct;
						_fails = 0;
					}
					return;
				}
				if (transport != _current)
				{
					return; // out-of-band observation; not the active path
				}
				if (ok)
				{
					if (_fails != 0)
					{
						_fails = 0;
					}
					return;
				}
				WindowsProxyConfig? cfg = GetConfigLocked(false);
				if (cfg == null)
				{
					return; // no proxy configured: pure direct, nothing to escalate
				}
				bool hasHttp = cfg.Http != null;
				bool hasSocks = cfg.Socks != null;
				if (!hasHttp && !hasSocks)
				{
					return;
				}
				int from = _current;
				int threshold = from == Direct ? DirectAdoptThreshold : FailThreshold;
				if (++_fails < threshold)
				{
					return;
				}
				_fails = 0;
				int next;
				if (from == Direct)
				{
					// proxy preference order: HTTP/HTTPS first, SOCKS5 second
					next = hasHttp ? HttpProxy : SocksProxy;
				}
				else
				{
					// an active proxy tier never falls back to "direct" while a system proxy is
					// configured (fake-IP/TUN networks make real direct connections blackhole);
					// recovery happens via the scheduled direct re-probe instead
					if (from == HttpProxy && hasSocks)
					{
						next = SocksProxy;
					}
					else if (from == SocksProxy && hasHttp)
					{
						next = HttpProxy;
					}
					else
					{
						return; // only one endpoint kind: keep retrying it, probes will fix drift
					}
				}
				_current = next;
				_probeInFlight = false;
				_lastProbeUtc = DateTime.UtcNow; // first direct re-probe only after the full interval
				Log?.Invoke("Telegram connection failing via " + TransportName(from) + "; routing Telegram traffic through " + TransportName(next));
			}
		}

		/// <summary>Forgets transport stickiness when the bot loop stops (next Start begins direct-first again).</summary>
		public static void ResetForRestart()
		{
			lock (Lk)
			{
				_current = Direct;
				_fails = 0;
				_probeInFlight = false;
				_lastProbeUtc = DateTime.MinValue;
			}
		}

		/// <summary>Resets the state machine (tests only).</summary>
		internal static void ResetForTests()
		{
			lock (Lk)
			{
				_current = Direct;
				_fails = 0;
				_probeInFlight = false;
				_lastProbeUtc = DateTime.MinValue;
				_cfgLoaded = false;
				_cfgReadUtc = DateTime.MinValue;
				_cfg = null;
			}
		}
	}

	/// <summary>
	/// HttpMessageHandler that routes Telegram Bot API requests direct by default and
	/// falls back to the Windows system proxy (HTTP/HTTPS first, then SOCKS5) when the
	/// direct path keeps failing. Only ever consults the shared ProxyLink state for
	/// non-loopback, non-bypassed hosts.
	/// </summary>
	public sealed class ProxyFallbackHandler : HttpMessageHandler
	{
		private readonly HttpMessageInvoker _directInvoker;

	private readonly object _buildLk = new object();

		private HttpMessageInvoker? _httpProxyInvoker;
		private string? _httpProxySig;
		private HttpMessageInvoker? _socksInvoker;
		private string? _socksSig;

		public ProxyFallbackHandler()
		{
			// The direct tier must be truly direct: .NET's SocketsHttpHandler honours the
			// Windows system proxy implicitly, so UseProxy=false is pinned here. Otherwise a
			// stale or dead system proxy would break Telegram even when direct works, and the
			// direct-vs-proxy escalation would compare the same path against itself.
			_directInvoker = new HttpMessageInvoker(new SocketsHttpHandler
			{
				UseProxy = false,
				Proxy = null,
				PooledConnectionLifetime = TimeSpan.FromMinutes(10.0),
				// Telegram hosts get the fake-IP aware connector: when the local
				// resolver returned interception addresses (TUN/DNS-filter fake-IPs
				// that blackhole or TLS-break Bot API traffic while Telegram itself
				// is reachable), dial the known real api.telegram.org addresses
				// instead - TLS still validates against the original hostname.
				ConnectCallback = ONYX.App.Services.TgProxy.ConnectTelegramAware,
				// hard-bounce blocked/blackholed TCP connects so they surface as counted
				// HttpRequestExceptions instead of open-ended caller cancellations
				ConnectTimeout = TimeSpan.FromSeconds(10.0)
			});
		}

		protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Uri? uri = request.RequestUri;
			WindowsProxyConfig? cfg = ProxyLink.GetConfig();
			if (uri == null || cfg == null || WindowsProxyConfig.IsLoopbackHost(uri.Host) || cfg.IsBypassed(uri.Host))
			{
				return await _directInvoker.SendAsync(request, cancellationToken).ConfigureAwait(false);
			}
			bool probing;
			int transport = ProxyLink.AcquireTransport(out probing);
			HttpMessageInvoker invoker = transport switch
			{
				ProxyLink.HttpProxy => GetHttpProxyInvoker(cfg),
				ProxyLink.SocksProxy => GetSocksInvoker(cfg),
				_ => _directInvoker,
			};
			bool ok = false;
			try
			{
				HttpResponseMessage resp = await invoker.SendAsync(request, cancellationToken).ConfigureAwait(false);
				// 407 = the proxy itself rejected the request: connectivity worked but the
				// transport is unusable, so count it as a transport failure.
				ok = (int)resp.StatusCode != 407;
				return resp;
			}
			finally
			{
				// A caller-side cancellation (loop stop, request window) also counts: a
				// connected-but-silent Telegram/proxy is exactly the hang that must escalate.
				// TelegramBotService.Stop() clears any resulting stickiness on restart.
				ProxyLink.OnResult(transport, ok, probing);
			}
		}

		private HttpMessageInvoker GetHttpProxyInvoker(WindowsProxyConfig cfg)
		{
			string sig = cfg.Signature;
			HttpMessageInvoker? existing = _httpProxyInvoker;
			if (existing != null && _httpProxySig == sig && cfg.Http != null)
			{
				return existing;
			}
			lock (_buildLk)
			{
				if (_httpProxyInvoker != null && _httpProxySig == sig && cfg.Http != null)
				{
					return _httpProxyInvoker;
				}
				Uri proxyUri = cfg.Http!;
				BypassAwareProxy proxy = new BypassAwareProxy(proxyUri, cfg);
				SocketsHttpHandler handler = new SocketsHttpHandler
				{
					Proxy = proxy,
					UseProxy = true,
					PooledConnectionLifetime = TimeSpan.FromMinutes(10.0),
					ConnectTimeout = TimeSpan.FromSeconds(10.0)
				};
				HttpMessageInvoker invoker = new HttpMessageInvoker(handler);
				HttpMessageInvoker? old = _httpProxyInvoker;
				_httpProxyInvoker = invoker;
				_httpProxySig = sig;
				try { old?.Dispose(); } catch { }
				return invoker;
			}
		}

		private HttpMessageInvoker GetSocksInvoker(WindowsProxyConfig cfg)
		{
			string sig = cfg.Signature;
			HttpMessageInvoker? existing = _socksInvoker;
			if (existing != null && _socksSig == sig && cfg.Socks != null)
			{
				return existing;
			}
			lock (_buildLk)
			{
				if (_socksInvoker != null && _socksSig == sig && cfg.Socks != null)
				{
					return _socksInvoker;
				}
				Uri socks = cfg.Socks!;
				SocketsHttpHandler handler = new SocketsHttpHandler
				{
					UseProxy = false,
					PooledConnectionLifetime = TimeSpan.FromMinutes(10.0),
					ConnectTimeout = TimeSpan.FromSeconds(10.0),
					ConnectCallback = async (ctx, ct) =>
					{
						DnsEndPoint endpoint = ctx.DnsEndPoint;
						if (cfg.IsBypassed(endpoint.Host))
						{
							TcpClient plain = new TcpClient();
							try
							{
								await plain.ConnectAsync(endpoint.Host, endpoint.Port, ct).ConfigureAwait(false);
								return plain.GetStream();
							}
							catch
							{
								plain.Dispose();
								throw;
							}
						}
						return await Socks5Tunnel.ConnectAsync(socks, endpoint, ct).ConfigureAwait(false);
					}
				};
				HttpMessageInvoker invoker = new HttpMessageInvoker(handler);
				HttpMessageInvoker? old = _socksInvoker;
				_socksInvoker = invoker;
				_socksSig = sig;
				try { old?.Dispose(); } catch { }
				return invoker;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
					_directInvoker.Dispose();
				_httpProxyInvoker?.Dispose();
				_socksInvoker?.Dispose();
			}
			base.Dispose(disposing);
		}

		private sealed class BypassAwareProxy : IWebProxy
		{
			private readonly Uri _proxy;
			private readonly WindowsProxyConfig _cfg;

			public BypassAwareProxy(Uri proxy, WindowsProxyConfig cfg)
			{
				_proxy = proxy;
				_cfg = cfg;
			}

				public ICredentials? Credentials
				{
					get
					{
						if (WindowsProxyConfig.TryGetCredentials(_proxy, out string user, out string pass))
						{
							return new NetworkCredential(user, pass);
						}
						return null;
					}
					set { }
				}

			public Uri GetProxy(Uri destination)
			{
				if (_cfg.IsBypassed(destination.Host))
				{
					return destination; // direct
				}
				return _proxy;
			}

			public bool IsBypassed(Uri uri)
			{
				return _cfg.IsBypassed(uri.Host);
			}
		}
	}

	/// <summary>Minimal SOCKS5 client (RFC 1928 + username/password, RFC 1929) used to tunnel TLS connections to Telegram.</summary>
	internal static class Socks5Tunnel
	{
		public static async ValueTask<Stream> ConnectAsync(Uri socks, DnsEndPoint target, CancellationToken ct)
		{
			TcpClient tcp = new TcpClient { NoDelay = true };
			using CancellationTokenSource handshake = CancellationTokenSource.CreateLinkedTokenSource(ct);
			handshake.CancelAfter(TimeSpan.FromSeconds(15.0));
			CancellationToken t = handshake.Token;
			bool established = false;
			try
			{
				await tcp.ConnectAsync(socks.Host, socks.Port, t).ConfigureAwait(false);
				Stream s = tcp.GetStream();
				bool hasAuth = WindowsProxyConfig.TryGetCredentials(socks, out string proxyUser, out string proxyPass);
				byte[] greeting = hasAuth ? new byte[] { 5, 2, 0, 2 } : new byte[] { 5, 1, 0 };
				await s.WriteAsync(greeting, 0, greeting.Length, t).ConfigureAwait(false);
				byte[] sel = await ReadExactAsync(s, 2, t).ConfigureAwait(false);
				if (sel[0] != 5)
				{
					throw new IOException("proxy is not a SOCKS5 server");
				}
				if (sel[1] == 0xFF)
				{
					throw new IOException("SOCKS5: no acceptable auth method");
				}
				if (sel[1] == 2)
				{
					byte[] u = Encoding.UTF8.GetBytes(proxyUser);
					byte[] p = Encoding.UTF8.GetBytes(proxyPass);
					byte[] auth = new byte[3 + u.Length + p.Length];
					auth[0] = 1;
					auth[1] = (byte)u.Length;
					Buffer.BlockCopy(u, 0, auth, 2, u.Length);
					auth[2 + u.Length] = (byte)p.Length;
					Buffer.BlockCopy(p, 0, auth, 3 + u.Length, p.Length);
					await s.WriteAsync(auth, 0, auth.Length, t).ConfigureAwait(false);
					byte[] st = await ReadExactAsync(s, 2, t).ConfigureAwait(false);
					if (st[0] != 1 || st[1] != 0)
					{
						throw new IOException("SOCKS5 auth rejected");
					}
				}
				else if (sel[1] != 0)
				{
					throw new IOException("SOCKS5: unexpected method " + sel[1].ToString(CultureInfo.InvariantCulture));
				}
				byte[] head;
				string host = target.Host;
				if (IPAddress.TryParse(host, out IPAddress? ip))
				{
					byte[] addr = ip.GetAddressBytes();
					head = new byte[4 + addr.Length + 2];
					head[0] = 5;
					head[1] = 1; // CONNECT
					head[2] = 0;
					head[3] = (byte)(addr.Length == 4 ? 1 : 4);
					Buffer.BlockCopy(addr, 0, head, 4, addr.Length);
				}
				else
				{
					if (host.Length > 255)
					{
						host = host.Substring(0, 255);
					}
					byte[] dom = Encoding.ASCII.GetBytes(host);
					head = new byte[5 + dom.Length + 2];
					head[0] = 5;
					head[1] = 1;
					head[2] = 0;
					head[3] = 3; // DOMAIN name
					head[4] = (byte)dom.Length;
					Buffer.BlockCopy(dom, 0, head, 5, dom.Length);
				}
				int port = target.Port;
				head[head.Length - 2] = (byte)((port >> 8) & 0xFF);
				head[head.Length - 1] = (byte)(port & 0xFF);
				await s.WriteAsync(head, 0, head.Length, t).ConfigureAwait(false);
				byte[] rep = await ReadExactAsync(s, 4, t).ConfigureAwait(false);
				if (rep[0] != 5)
				{
					throw new IOException("SOCKS5: bad reply version " + rep[0].ToString(CultureInfo.InvariantCulture));
				}
				switch (rep[3])
				{
					case 1:
						await ReadExactAsync(s, 4 + 2, t).ConfigureAwait(false);
						break;
					case 4:
						await ReadExactAsync(s, 16 + 2, t).ConfigureAwait(false);
						break;
					case 3:
					{
						byte[] lenByte = await ReadExactAsync(s, 1, t).ConfigureAwait(false);
						await ReadExactAsync(s, lenByte[0] + 2, t).ConfigureAwait(false);
						break;
					}
					default:
						throw new IOException("SOCKS5: bad address type " + rep[3].ToString(CultureInfo.InvariantCulture));
				}
				if (rep[1] != 0)
				{
					throw new IOException("SOCKS5 CONNECT refused by proxy (reply " + rep[1].ToString(CultureInfo.InvariantCulture) + ")");
				}
				established = true;
				return s;
			}
			finally
			{
				if (!established)
				{
					try { tcp.Dispose(); } catch { }
				}
			}
		}

		private static async ValueTask<byte[]> ReadExactAsync(Stream s, int count, CancellationToken ct)
		{
			byte[] buf = new byte[count];
			int read = 0;
			while (read < count)
			{
				int n = await s.ReadAsync(buf, read, count - read, ct).ConfigureAwait(false);
				if (n <= 0)
				{
					throw new IOException("SOCKS5: connection closed during handshake");
				}
				read += n;
			}
			return buf;
		}
	}

	/// <summary>Factory for Telegram-only HttpClients with system-proxy failover.</summary>
	public static class TelegramProxyTransport
	{
		/// <summary>Diagnostic log hook (set once at startup by the host process).</summary>
		public static Action<string>? Log
		{
			get => ProxyLink.Log;
			set => ProxyLink.Log = value;
		}

		/// <summary>Creates an HttpClient that goes direct first and uses the Windows system proxy only when direct Telegram connectivity keeps failing.</summary>
		public static HttpClient CreateClient(TimeSpan timeout)
		{
			return new HttpClient(new ProxyFallbackHandler()) { Timeout = timeout };
		}

		/// <summary>True while Telegram traffic is currently routed through a system proxy.</summary>
		public static bool UsingSystemProxy => ProxyLink.CurrentTransport != ProxyLink.Direct;

		/// <summary>Forgets proxy stickiness when the Telegram loop stops; the next start begins direct-first.</summary>
		public static void ResetLinkOnStopped()
		{
			ProxyLink.ResetForRestart();
		}

		/// <summary>Decorates a status label for the UI, e.g. "listening (via system HTTP proxy)".</summary>
		public static string StatusLabel(string baseLabel)
		{
			int t = ProxyLink.CurrentTransport;
			if (t == ProxyLink.Direct)
			{
				return baseLabel;
			}
			return baseLabel + " via " + ProxyLink.TransportName(t);
		}
	}
}
