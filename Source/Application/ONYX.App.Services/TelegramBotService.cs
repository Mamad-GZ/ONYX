using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using Onyx.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using QRCoder;

namespace ONYX.App.Services;

public static class TelegramBotService
{
	private sealed class ProgressStream : Stream
	{
		private readonly Stream _inner;

		private readonly long _total;

		private readonly Action<double>? _report;

		private long _sent;

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length => _inner.Length;

		public override long Position
		{
			get
			{
				return _inner.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public ProgressStream(Stream inner, Action<double>? report)
		{
			_inner = inner;
			_total = (inner.CanSeek ? inner.Length : 0);
			_report = report;
		}

		public override void Flush()
		{
			_inner.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = _inner.Read(buffer, offset, count);
			Add(num);
			return num;
		}

		public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			int num = await _inner.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			Add(num);
			return num;
		}

		private void Add(int read)
		{
			if (read > 0 && _report != null)
			{
				_sent += read;
				if (_total > 0)
				{
					_report(Math.Min(1.0, (double)_sent / (double)_total));
				}
			}
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}
	}

	public const int PairingTtlSeconds = 600;

	private const string ApiRoot = "https://api.telegram.org/bot";

	private static volatile HttpClient Http = TgProxy.CreateClient(null, TimeSpan.FromSeconds(20.0));

	private static volatile HttpClient PollHttp = TgProxy.CreateClient(null, Timeout.InfiniteTimeSpan);

	static TelegramBotService()
	{
		TelegramProxyTransport.Log = delegate(string msg)
		{
			LogService.Info("telegram-net: " + msg);
		};
	}

	private static readonly object Gate = new object();

	private static readonly object FileGate = new object();

	private static (string Token, string ChatId)? _fileConfig;

	private static AgentSettingsService? _settings;

	private static CancellationTokenSource? _loopCts;

	private static Task? _loop;

	private static string _botUsername = string.Empty;

	private static TelegramPairingInfo? _pairing;

	private static long _offset;

	private static int _backoffMs = 2000;

	private static DateTime _offsetSavedUtc = DateTime.MinValue;

	public const string OfficialBackendDefault = "http://127.0.0.1:8787";

	private static volatile bool _officialUnavailable;

	private static DateTime _officialDownUtc = DateTime.MinValue;

	private static volatile HttpClient DocHttp = TgProxy.CreateClient(null, TimeSpan.FromMinutes(30.0));

	// the proxy every Telegram egress (API requests, QR-pairing polls, documents,
	// and the relay-side connection) is currently routed through
	private static volatile TgProxyConfig _proxy = TgProxyConfig.SystemDefault();

	private static long _pingSeq;

	private static volatile TelegramPingResult? _lastPing;

	public static TgProxyConfig Proxy => _proxy;

	public static TelegramPingResult? LastPing => _lastPing;

	// Rebuilds all Telegram HttpClients for the configured proxy and mirrors the
	// config into the relay service so its Bot API polling/pairing uses the same
	// route. Invalid explicit configs degrade to system detection, never to a
	// broken transport. Fires the relay push and a verification ping.
	public static void ConfigureProxy(AgentSettings? s, bool ping = true)
	{
		TgProxyConfig cfg = ReadProxy(s);
		lock (Gate)
		{
			ApplyProxyLocked(cfg);
		}
		LogService.Info("telegram proxy: " + cfg.Describe() + ((cfg.Validate() != null) ? (" (invalid: " + cfg.Validate() + ")") : string.Empty));
		_ = PushProxyToRelayAsync(s);
		if (ping)
		{
			_ = PingAsync(s);
		}
	}

	private static void ApplyProxyLocked(TgProxyConfig cfg)
	{
		if (cfg.IsExplicit && cfg.Validate() != null)
		{
			cfg = TgProxyConfig.SystemDefault();
		}
		_proxy = cfg;
		Http = TgProxy.CreateClient(cfg, TimeSpan.FromSeconds(20.0));
		PollHttp = TgProxy.CreateClient(cfg, Timeout.InfiniteTimeSpan);
		DocHttp = TgProxy.CreateClient(cfg, TimeSpan.FromMinutes(30.0));
	}

	public static TgProxyConfig ReadProxy(AgentSettings? s)
	{
		return new TgProxyConfig
		{
			Mode = string.IsNullOrWhiteSpace(s?.TelegramProxyMode) ? TgProxyConfig.ModeSystem : s.TelegramProxyMode.Trim().ToLowerInvariant(),
			Host = (s?.TelegramProxyHost ?? string.Empty).Trim(),
			Port = s?.TelegramProxyPort ?? 0,
			User = (s?.TelegramProxyUser ?? string.Empty).Trim(),
			Pass = s?.TelegramProxyPass ?? string.Empty,
			Secret = (s?.TelegramProxySecret ?? string.Empty).Trim()
		};
	}

	// Relay (official-bot) mode: every Telegram call happens inside the relay
	// process, so it must know the proxy too. Best-effort over loopback.
	public static async Task<string?> PushProxyToRelayAsync(AgentSettings? s)
	{
		try
		{
			TgProxyConfig cfg = _proxy;
			string content = JsonSerializer.Serialize(new Dictionary<string, string>
			{
				["mode"] = cfg.Mode,
				["host"] = cfg.Host,
				["port"] = cfg.Port.ToString(CultureInfo.InvariantCulture),
				["user"] = cfg.User,
				["pass"] = cfg.Pass,
				["secret"] = cfg.Secret
			});
			using CancellationTokenSource cts = new CancellationTokenSource(5000);
			using HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(s) + "/api/proxy")
			{
				Content = new StringContent(content, Encoding.UTF8, "application/json")
			};
			using HttpResponseMessage resp = await Http.SendAsync(msg, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			return resp.IsSuccessStatusCode ? null : ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			return ex.GetType().Name;
		}
	}

	// Test Ping: real connectivity to Telegram. In relay/official mode the check
	// runs inside the relay process (that is where the socket lives); otherwise the
	// app probes api.telegram.org itself through the exact proxy route the bot
	// loop will use. Result is published to the UI via the Changed event.
	public static async Task<TelegramPingResult> PingAsync(AgentSettings? s)
	{
		TelegramPingResult result;
		if (OfficialMode(s))
		{
			result = await PingViaRelayAsync(s).ConfigureAwait(continueOnCapturedContext: false);
			if (result.Error == "relay_unreachable")
			{
				result = await TgProxy.PingAsync(_proxy, TgProxy.ApiBaseDefault, TokenOf(s), TimeSpan.FromSeconds(15.0)).ConfigureAwait(continueOnCapturedContext: false);
				result.Via = "direct";
			}
		}
		else
		{
			result = await TgProxy.PingAsync(_proxy, TgProxy.ApiBaseDefault, TokenOf(s), TimeSpan.FromSeconds(15.0)).ConfigureAwait(continueOnCapturedContext: false);
			result.Via = "direct";
		}
		result.Seq = Interlocked.Increment(ref _pingSeq);
		result.AtUtc = DateTimeOffset.UtcNow;
		_lastPing = result;
		LogService.Info("telegram ping: " + (result.Ok ? ("ok " + result.LatencyMs.ToString(CultureInfo.InvariantCulture) + "ms via " + result.Via + " (" + result.Proxy + ")") : ("fail: " + result.Error + " (" + result.Proxy + ")")));
		RaiseChanged();
		return result;
	}

	private static async Task<TelegramPingResult> PingViaRelayAsync(AgentSettings? s)
	{
		TelegramPingResult telegramPingResult = new TelegramPingResult
		{
			Via = "relay"
		};
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(20.0));
			DateTime startUtc = DateTime.UtcNow;
			using HttpResponseMessage resp = await Http.GetAsync(OfficialBackendOf(s) + "/api/ping", cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			long ms = (long)(DateTime.UtcNow - startUtc).TotalMilliseconds;
			string text = await resp.Content.ReadAsStringAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			JsonElement rootElement = jsonDocument.RootElement;
			telegramPingResult.Ok = rootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.True;
			if (rootElement.TryGetProperty("latencyMs", out var value2) && value2.TryGetInt64(out var latencyMs))
			{
				telegramPingResult.LatencyMs = latencyMs;
			}
			else
			{
				telegramPingResult.LatencyMs = ms;
			}
			telegramPingResult.Error = (rootElement.TryGetProperty("error", out var value3) ? (value3.GetString() ?? string.Empty) : string.Empty);
			telegramPingResult.Detail = (rootElement.TryGetProperty("detail", out var value4) ? (value4.GetString() ?? string.Empty) : string.Empty);
			telegramPingResult.Proxy = (rootElement.TryGetProperty("proxy", out var value5) ? (value5.GetString() ?? string.Empty) : string.Empty);
			if (telegramPingResult.Proxy.Length == 0)
			{
				telegramPingResult.Proxy = _proxy.Describe();
			}
			if (!telegramPingResult.Ok && telegramPingResult.Error.Length == 0)
			{
				telegramPingResult.Error = "relay_reported_failure";
			}
		}
		catch (Exception ex2)
		{
			telegramPingResult.Ok = false;
			telegramPingResult.Error = ((ex2 is TaskCanceledException) ? "relay_timeout" : "relay_unreachable");
			telegramPingResult.Detail = ex2.GetType().Name;
			telegramPingResult.Proxy = _proxy.Describe();
		}
		return telegramPingResult;
	}

	private static int _registerInFlight;

	public static Func<TelegramUpdate, Task<string?>>? Dispatcher { get; set; }

	public static string BotUsername
	{
		get
		{
			lock (Gate)
			{
				return _botUsername;
			}
		}
	}

	public static bool LoopRunning
	{
		get
		{
			Task loop = _loop;
			if (loop != null)
			{
				return !loop.IsCompleted;
			}
			return false;
		}
	}

	public static string LastStatus { get; private set; } = "idle";


	public static TelegramPairingInfo? CurrentPairing
	{
		get
		{
			lock (Gate)
			{
				if (_pairing == null || DateTimeOffset.UtcNow >= _pairing.ExpiresUtc)
				{
					_pairing = null;
					return null;
				}
				return _pairing;
			}
		}
	}

	public static event Action? Changed;

	public static string TokenOf(AgentSettings? s)
	{
		return (s?.TelegramBotToken ?? string.Empty).Trim();
	}

	public static string ChatIdOf(AgentSettings? s)
	{
		return (s?.TelegramChatId ?? string.Empty).Trim();
	}

	public static bool HasToken(AgentSettings? s)
	{
		return TokenOf(s).Length > 0;
	}

	public static bool IsConfigured(AgentSettings? s)
	{
		if (OfficialMode(s))
		{
			if (OfficialReady(s))
			{
				return OfficialChatIdOf(s).Length > 0;
			}
			return false;
		}
		if (HasToken(s))
		{
			return ChatIdOf(s).Length > 0;
		}
		return false;
	}

	public static bool IsAuthorized(long chatId, AgentSettings? s)
	{
		if (TryParseChat(OfficialMode(s) ? OfficialChatIdOf(s) : ChatIdOf(s), out var parsed))
		{
			return parsed == chatId;
		}
		return false;
	}

	private static bool TryParseChat(string raw, out long parsed)
	{
		return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed);
	}

	public static bool OfficialMode(AgentSettings? s)
	{
		if (s != null && s.TelegramUseOfficialBot)
		{
			return !_officialUnavailable;
		}
		return false;
	}

	public static bool OfficialReady(AgentSettings? s)
	{
		if (s != null && s.TelegramOfficialInstallId.Length > 0)
		{
			return s.TelegramOfficialSecret.Length > 0;
		}
		return false;
	}

	public static string OfficialBackendOf(AgentSettings? s)
	{
		string text = (s?.TelegramOfficialBackend ?? string.Empty).Trim();
		if (text.Length <= 0)
		{
			return "http://127.0.0.1:8787";
		}
		return text;
	}

	// ---------------- relay self-heal ----------------

	private static readonly object RelayGate = new object();

	private static DateTime _relaySpawnUtc = DateTime.MinValue;

	// The ONYX service (telegram relay) runs as its own process, normally started
	// by the "ONYX Telegram Relay" logon task. After a
	// moved folder or crashed relay nothing starts it
	// for the current session and the settings web reports "Could not reach the
	// ONYX service". Start the relay that ships next to the app instead.
	// ---------------- relay logon-task self-repair ----------------

	private static readonly object RelayTaskGate = new object();

	private static DateTime _relayTaskRepairUtc = DateTime.MinValue;

	// The "ONYX Telegram Relay" logon task hardcodes the absolute vbs path captured at
	// registration time. When the app folder moves (or the app is copied to a new
	// path) logon runs wscript.exe against a missing script and Windows shows a
	// "Can not find script file" dialog at every boot. Re-register the task for the
	// current folder when it is missing or points elsewhere. Register-only (never
	// starts the relay itself; starting/adopting the relay is EnsureRelayRunning's job).
	public static void EnsureRelayTaskRegistered()
	{
		try
		{
			lock (RelayTaskGate)
			{
				// one repair attempt per 60s: a registration that keeps failing must not retry-storm
				if ((DateTime.UtcNow - _relayTaskRepairUtc).TotalSeconds < 60.0)
				{
					return;
				}
				string vbs = Path.Combine(AppContext.BaseDirectory, "tools", "tg-relay", "tg-relay-launch.vbs");
				string ps1 = Path.Combine(AppContext.BaseDirectory, "tools", "tg-relay", "register-relay-task.ps1");
				if (!File.Exists(vbs) || !File.Exists(ps1))
				{
					// layout without a logon task — nothing to keep healthy
					return;
				}
				string taskXmlPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "Tasks", "ONYX Telegram Relay");
				string taskXml = null;
				try
				{
					taskXml = (File.Exists(taskXmlPath) ? File.ReadAllText(taskXmlPath) : null);
				}
				catch
				{
				}
				if (taskXml != null && taskXml.Contains(vbs, StringComparison.OrdinalIgnoreCase))
				{
					// healthy: the task exists and points at this folder's vbs
					return;
				}
				_relayTaskRepairUtc = DateTime.UtcNow;
				using Process? process = Process.Start(new ProcessStartInfo("powershell.exe")
				{
					Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"" + ps1 + "\" -NoStart",
					WorkingDirectory = (Path.GetDirectoryName(ps1) ?? string.Empty),
					UseShellExecute = false,
					CreateNoWindow = true,
					WindowStyle = ProcessWindowStyle.Hidden
				});
				if (process == null || !process.WaitForExit(15000) || process.ExitCode != 0)
				{
					LogService.Info("telegram: relay logon task repair failed (exit " + ((process != null) ? process.ExitCode.ToString() : "none") + ")");
					return;
				}
				LogService.Info("telegram: relay logon task re-registered for " + vbs);
			}
		}
		catch (Exception ex)
		{
			LogService.Info("telegram: relay task repair skipped (" + ex.GetType().Name + ": " + ex.Message + ")");
		}
	}

	public static void EnsureRelayRunning(AgentSettings? s)
	{
		try
		{
			// heal a stale/missing logon task before anything else runs
			EnsureRelayTaskRegistered();
			int port = 8787;
			if (Uri.TryCreate(OfficialBackendOf(s), UriKind.Absolute, out Uri? uri) && uri.Port > 0)
			{
				port = uri.Port;
			}
			if (RelayListening(port))
			{
				// even a relay the app did not start must die with the app
				OnyxBgProcesses.AdoptRunning("OnyxTelegramRelay");
				return;
			}
			lock (RelayGate)
			{
				// one spawn attempt per 15s: a relay that cannot run must not spawn-storm
				if ((DateTime.UtcNow - _relaySpawnUtc).TotalSeconds < 15.0)
				{
					return;
				}
				if (RelayListening(port))
				{
					return;
				}
				string exe = RelayExePath();
				if (exe.Length == 0)
				{
					return;
				}
				_relaySpawnUtc = DateTime.UtcNow;
				using Process? process = Process.Start(new ProcessStartInfo(exe)
				{
					WorkingDirectory = Path.GetDirectoryName(exe) ?? string.Empty,
					UseShellExecute = false,
					CreateNoWindow = true,
					WindowStyle = ProcessWindowStyle.Hidden
				});
				if (process != null)
				{
					// kill-on-close job: the relay dies with the app even on a hard kill
					OnyxBgProcesses.Track(process);
				}
				LogService.Info("telegram: relay auto-started from " + exe);
			}
		}
		catch (Exception ex)
		{
			LogService.Info("telegram: relay auto-start skipped (" + ex.GetType().Name + ": " + ex.Message + ")");
		}
	}

	private static bool RelayListening(int port)
	{
		try
		{
			using TcpClient client = new TcpClient();
			if (!client.ConnectAsync(IPAddress.Loopback, port).Wait(400))
			{
				return false;
			}
			return client.Connected;
		}
		catch
		{
			return false;
		}
	}

	private static string RelayExePath()
	{
		string baseDir = AppContext.BaseDirectory;
		string[] candidates = new string[]
		{
			Path.Combine(baseDir, "tools", "tg-relay", "OnyxTelegramRelay.exe"),
			Path.Combine(baseDir, "tg-relay", "OnyxTelegramRelay.exe"),
			Path.Combine(baseDir, "OnyxTelegramRelay.exe")
		};
		foreach (string candidate in candidates)
		{
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}
		return string.Empty;
	}

	public static string OfficialChatIdOf(AgentSettings? s)
	{
		return (s?.TelegramOfficialChatId ?? string.Empty).Trim();
	}

	public static string ActiveChatIdOf(AgentSettings? s)
	{
		if (!OfficialMode(s))
		{
			return ChatIdOf(s);
		}
		return OfficialChatIdOf(s);
	}

	public static string PairingLinkOf(AgentSettings? s)
	{
		if (s == null)
		{
			return string.Empty;
		}
		if (OfficialMode(s))
		{
			string botUsername = BotUsername;
			if (botUsername.Length == 0 || s.TelegramOfficialStartCode.Length == 0)
			{
				return string.Empty;
			}
			return "https://t.me/" + botUsername + "?start=" + s.TelegramOfficialStartCode;
		}
		return CurrentPairing?.DeepLink ?? string.Empty;
	}

	private static (string Token, string ChatId) Resolve(AgentSettings? s)
	{
		string text = TokenOf(s);
		string text2 = ChatIdOf(s);
		if (text.Length > 0 && text2.Length > 0)
		{
			return (Token: text, ChatId: text2);
		}
		(string, string) tuple = FileConfig();
		if (text.Length == 0)
		{
			(text, _) = tuple;
		}
		if (text2.Length == 0)
		{
			text2 = tuple.Item2;
		}
		return (Token: text, ChatId: text2);
	}

	private static (string, string) FileConfig()
	{
		lock (FileGate)
		{
			if (_fileConfig.HasValue)
			{
				return _fileConfig.Value;
			}
			string item = string.Empty;
			string item2 = string.Empty;
			try
			{
				string path = Path.Combine(AppContext.BaseDirectory, "telegram.json");
				if (File.Exists(path))
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path));
					if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
					{
						if (jsonDocument.RootElement.TryGetProperty("botToken", out var value))
						{
							item = (value.GetString() ?? string.Empty).Trim();
						}
						if (jsonDocument.RootElement.TryGetProperty("chatId", out var value2))
						{
							item2 = (value2.GetString() ?? string.Empty).Trim();
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogService.Warn("telegram config: " + ex.GetType().Name);
			}
			_fileConfig = (item, item2);
			return (item, item2);
		}
	}

	public static void InvalidateFileConfig()
	{
		lock (FileGate)
		{
			_fileConfig = null;
		}
	}

	public static void CancelPairing()
	{
		lock (Gate)
		{
			_pairing = null;
		}
		RaiseChanged();
	}

	public static TelegramPairingInfo BeginPairing(AgentSettings? s)
	{
		string text;
		try
		{
			text = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
		}
		catch
		{
			text = Guid.NewGuid().ToString("N");
		}
		string botUsername;
		lock (Gate)
		{
			botUsername = _botUsername;
		}
		string text2 = ((botUsername.Length > 0) ? ("https://t.me/" + botUsername + "?start=" + text) : string.Empty);
		TelegramPairingInfo telegramPairingInfo = new TelegramPairingInfo
		{
			Token = text,
			ExpiresUtc = DateTimeOffset.UtcNow.AddSeconds(600.0),
			DeepLink = text2,
			QrDataUri = ((text2.Length > 0) ? QrDataUri(text2) : string.Empty),
			BotUsername = botUsername
		};
		lock (Gate)
		{
			_pairing = telegramPairingInfo;
		}
		LogService.Info("telegram: pairing token issued (single use, " + 600 + "s)");
		RaiseChanged();
		return telegramPairingInfo;
	}

	public static bool TryPair(AgentSettingsService? settingsService, long chatId, string argument, out string reply)
	{
		reply = string.Empty;
		if (settingsService == null || chatId <= 0 || string.IsNullOrWhiteSpace(argument))
		{
			return false;
		}
		lock (Gate)
		{
			TelegramPairingInfo telegramPairingInfo = ((_pairing != null && DateTimeOffset.UtcNow < _pairing.ExpiresUtc) ? _pairing : null);
			if (telegramPairingInfo == null)
			{
				reply = "expired";
				return false;
			}
			if (!string.Equals(telegramPairingInfo.Token, argument.Trim(), StringComparison.OrdinalIgnoreCase))
			{
				reply = "mismatch";
				return false;
			}
			_pairing = null;
		}
		settingsService.Settings.TelegramChatId = chatId.ToString(CultureInfo.InvariantCulture);
		settingsService.Save();
		LogService.Info("telegram: chat " + chatId + " paired");
		RaiseChanged();
		reply = "ok";
		return true;
	}

	// Remove-Bot second layer: the settings web also clears the relay's custom-bot
	// override, but that fetch can fail (CORS/relay hiccup). Doing it here makes
	// the revoke authoritative: the relay falls back to the official token from
	// tg-relay.json and stops servicing the removed bot entirely.
	public static async Task ClearRelayBotTokenAsync(AgentSettings? s)
	{
		try
		{
			using CancellationTokenSource cts = new CancellationTokenSource(4000);
			using HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(s) + "/api/bot/config")
			{
				Content = new StringContent("{\"token\":\"\"}", Encoding.UTF8, "application/json")
			};
			using HttpResponseMessage resp = await Http.SendAsync(msg, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			LogService.Info("telegram: relay bot token cleared rc=" + (int)resp.StatusCode);
		}
		catch (Exception ex)
		{
			LogService.Info("telegram: relay bot token clear skipped (" + ex.Message + ")");
		}
	}

	// one compensating menu-rescan per app session (see OfficialTickAsync)
	private static bool _menuOfferRescanTried;

	// best-effort setBotMenuButton once per bot-loop session (see EnsureMenuButtonAsync)
	private static bool _menuButtonAttempted;

	// Installs the persistent Menu button beside the chat input (Bot API
	// setChatMenuButton, type=commands: tapping it opens the bot command list) plus
	// an ordered command list whose first entry is /menu, so the panel is always
	// reachable in one tap. Both calls are bot-scoped and carry no chat_id; the
	// shared transport routes them via the relay rpc or api.telegram.org directly.
	public static async Task EnsureMenuButtonAsync(AgentSettings? s)
	{
		if (_menuButtonAttempted)
		{
			return;
		}
		if (!OfficialMode(s) && TokenOf(s).Length == 0)
		{
			return;
		}
		string token = TokenOf(s);
		// keep the Persian panel label out of code plumbing: single ASCII-safe literal
		Dictionary<string, string?> buttonFields = new Dictionary<string, string?>
		{
			["menu_button"] = "{\"type\":\"commands\",\"text\":\"ONYX Menu\"}"
		};
		string text = await PostFormAsync(token, "setChatMenuButton", buttonFields).ConfigureAwait(continueOnCapturedContext: false);
		if (text != null)
		{
			// failure must not stick: the next menu render retries (Telegram-side
			// command lists can be reset via BotFather or stale caches)
			LogService.Info("telegram: chat menu button not installed (" + text + ")");
			return;
		}
		Dictionary<string, string?> commandFields = new Dictionary<string, string?>
		{
			["commands"] = MenuCommandListJson(),
			// explicit all_private_chats scope: /menu must show up in the command
			// list of Direct Messages even when the default-scope list is empty
			["scope"] = "{\"type\":\"all_private_chats\"}"
		};
		string text2 = await PostFormAsync(token, "setMyCommands", commandFields).ConfigureAwait(continueOnCapturedContext: false);
		if (text2 != null)
		{
			LogService.Info("telegram: command list not installed (" + text2 + ")");
			return;
		}
		_menuButtonAttempted = true;
		LogService.Info("telegram: menu button + /menu command registered");
	}

	// Deletes a panel message; the transport follows the active mode (relay
	// /api/rpc or direct api.telegram.org). Returns null on ok:true, else a short
	// error. Callers treat failure as non-fatal: the message may already be gone.
	public static async Task<string?> TryDeletePanelMessageAsync(AgentSettings? s, int messageId)
	{
		string chat = ActiveChatIdOf(s);
		if (chat.Length == 0 || messageId <= 0)
		{
			return "no chat/message";
		}
		Dictionary<string, string?> fields = new Dictionary<string, string?>
		{
			["chat_id"] = chat,
			["message_id"] = messageId.ToString(CultureInfo.InvariantCulture)
		};
		return await PostFormAsync(TokenOf(s), "deleteMessage", fields).ConfigureAwait(continueOnCapturedContext: false);
	}

	// Private-chat command list (all_private_chats scope): EXACTLY one command, /menu. Everything else is
	// reached through the panel's inline buttons, so the command surface stays a
	// single deterministic entry in both the Menu button list and typed input.
	private static string MenuCommandListJson()
	{
		return "[{\"command\":\"menu\",\"description\":\"Control Panel\"}]";
	}
	public static void Unpair(AgentSettingsService? settingsService)
	{
		if (settingsService != null)
		{
			string chat = settingsService.Settings.TelegramChatId ?? string.Empty;
			settingsService.Settings.TelegramChatId = string.Empty;
			settingsService.Settings.TelegramPanelMessageId = 0;
			settingsService.Settings.TelegramMenuOfferedChat = string.Empty;
			// relay mode keeps its own mirror of the bound chat; clear it too so the
			// settings UI shows disconnected immediately instead of waiting for the
			// next /api/updates long-poll cycle (up to 25 s)
			if (settingsService.Settings.TelegramOfficialChatId.Length > 0)
			{
				if (chat.Length == 0)
				{
					chat = settingsService.Settings.TelegramOfficialChatId;
				}
				settingsService.Settings.TelegramOfficialChatId = string.Empty;
			}
			settingsService.Save();
			LogService.Info("telegram: chat unpaired");
			// The local relay keeps its own pairing record; without this call the
			// bot reports "disconnected" while the relay still routes the chat and
			// the app UI keeps showing it connected. Best-effort, never throws.
			try
			{
				string url = OfficialBackendOf(settingsService.Settings) + "/api/unbind";
				string body = "{\"chat\":\"" + chat + "\"}";
				try
				{
					// synchronous best-effort (local relay answers in ms) so the
					// settings UI shows disconnected on the very next state push
					using CancellationTokenSource cts = new CancellationTokenSource(2500);
					using HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url)
					{
						Content = new StringContent(body, Encoding.UTF8, "application/json")
					};
					using HttpResponseMessage resp = Http.SendAsync(msg, cts.Token).GetAwaiter().GetResult();
					LogService.Info("telegram: relay unbind rc=" + (int)resp.StatusCode);
				}
				catch (Exception ex)
				{
					LogService.Info("telegram: relay unbind skipped: " + ex.Message);
				}
			}
			catch
			{
			}
			RaiseChanged();
		}
	}

	public static string QrDataUri(string link)
	{
		try
		{
			using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
			using QRCodeData data = qRCodeGenerator.CreateQrCode(link, QRCodeGenerator.ECCLevel.M);
			byte[] graphic = new PngByteQRCode(data).GetGraphic(8, new byte[4] { 0, 0, 0, 255 }, new byte[4] { 255, 255, 255, 255 });
			return "data:image/png;base64," + Convert.ToBase64String(graphic);
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram qr: " + ex.GetType().Name);
			return string.Empty;
		}
	}

	public static async Task<string?> SendAsync(AgentSettings? s, string text)
	{
		return await SendInternalAsync(s, text, null, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static void SendNow(AgentSettings? s, string text)
	{
		AgentSettings s2 = s;
		Task.Run(async delegate
		{
			try
			{
				string text2 = await SendAsync(s2, text).ConfigureAwait(continueOnCapturedContext: false);
				if (text2 != null)
				{
					LogService.Warn("telegram: " + text2);
				}
			}
			catch (Exception ex)
			{
				LogService.Warn("telegram: " + ex.GetType().Name);
			}
		});
	}

	private static async Task<string?> SendInternalAsync(AgentSettings? s, string text, string? replyMarkupJson, long? editMessageId)
	{
		var (text2, text3) = Resolve(s);
		if (OfficialMode(s))
		{
			text2 = "official";
			text3 = OfficialChatIdOf(s);
		}
		if (text2.Length == 0)
		{
			return "not configured";
		}
		if (text3.Length == 0)
		{
			return "no chat bound";
		}
		if (string.IsNullOrEmpty(text) && !editMessageId.HasValue)
		{
			return "empty message";
		}
		try
		{
			string method = (editMessageId.HasValue ? "editMessageText" : "sendMessage");
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				["chat_id"] = text3,
				["text"] = text ?? string.Empty
			};
			if (editMessageId.HasValue)
			{
				dictionary["message_id"] = editMessageId.Value.ToString(CultureInfo.InvariantCulture);
			}
			if (replyMarkupJson != null)
			{
				dictionary["reply_markup"] = replyMarkupJson;
			}
			return await PostFormAsync(text2, method, dictionary).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			return ex.GetType().Name;
		}
	}

	public static Task<string?> SendWithKeyboardAsync(AgentSettings? s, string text, string inlineKeyboardJson)
	{
		return SendInternalAsync(s, text, inlineKeyboardJson, null);
	}

	public static Task<string?> EditMessageAsync(AgentSettings? s, long chatId, int messageId, string text, string? replyMarkupJson = null)
	{
		string text2 = TokenOf(s);
		if (text2.Length == 0 && !OfficialMode(s))
		{
			return Task.FromResult("not configured");
		}
		if (string.IsNullOrEmpty(text))
		{
			return Task.FromResult("empty message");
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			["chat_id"] = chatId.ToString(CultureInfo.InvariantCulture),
			["message_id"] = messageId.ToString(CultureInfo.InvariantCulture),
			["text"] = text
		};
		if (replyMarkupJson != null)
		{
			dictionary["reply_markup"] = replyMarkupJson;
		}
		return PostFormAsync(text2, "editMessageText", dictionary);
	}

	public static Task<string?> AnswerCallbackAsync(AgentSettings? s, string callbackQueryId, string? text, bool showAlert)
	{
		string text2 = TokenOf(s);
		if (text2.Length == 0 && !OfficialMode(s))
		{
			return Task.FromResult("not configured");
		}
		return PostFormAsync(text2, "answerCallbackQuery", new Dictionary<string, string>
		{
			["callback_query_id"] = callbackQueryId,
			["text"] = text,
			["show_alert"] = (showAlert ? "true" : "false"),
			// relay /api/rpc requires a chat_id field to route; Telegram itself
			// ignores this extra parameter on answerCallbackQuery
			["chat_id"] = ActiveChatIdOf(s)
		});
	}

	// ---- persistent-panel send helpers ----

	public static async Task<(string? Error, int MessageId)> SendPanelBodyAsync(AgentSettings? s, string text, string keyboard)
	{
		var (text2, text3) = Resolve(s);
		if (OfficialMode(s))
		{
			text2 = "official";
			text3 = OfficialChatIdOf(s);
		}
		if (text2.Length == 0)
		{
			return ("not configured", 0);
		}
		if (text3.Length == 0)
		{
			return ("no chat bound", 0);
		}
		try
		{
			Dictionary<string, string?> dictionary = new Dictionary<string, string?>
			{
				["chat_id"] = text3,
				["text"] = text
			};
			if (!string.IsNullOrEmpty(keyboard))
			{
				dictionary["reply_markup"] = keyboard;
			}
			if (OfficialMode(s))
			{
				return await OnyxRpcBodyAsync("sendMessage", dictionary).ConfigureAwait(continueOnCapturedContext: false);
			}
			return await PostFormBodyAsync(text2, "sendMessage", dictionary).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			return (ex.GetType().Name, 0);
		}
	}

	private static (string?, int) ParseBotResponse(int http, string body, string method)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(body);
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.True && rootElement.TryGetProperty("result", out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty("message_id", out var value3) && value3.TryGetInt32(out var mid))
			{
				return (null, mid);
			}
			if (rootElement.TryGetProperty("description", out var value4))
			{
				return (method + ": " + value4.GetString(), 0);
			}
			if (http >= 400)
			{
				return (method + ": HTTP " + http.ToString(CultureInfo.InvariantCulture), 0);
			}
			return (null, 0);
		}
		catch
		{
			return ((http >= 400) ? (method + ": HTTP " + http.ToString(CultureInfo.InvariantCulture)) : null, 0);
		}
	}

	private static async Task<(string?, int)> PostFormBodyAsync(string token, string method, Dictionary<string, string?> fields)
	{
		try
		{
			List<string> list = new List<string>(fields.Count);
			foreach (KeyValuePair<string, string?> field in fields)
			{
				list.Add(Uri.EscapeDataString(field.Key) + "=" + Uri.EscapeDataString(field.Value ?? string.Empty));
			}
			using StringContent content = new StringContent(string.Join("&", list), Encoding.UTF8, "application/x-www-form-urlencoded");
			using HttpResponseMessage response = await Http.PostAsync("https://api.telegram.org/bot" + token + "/" + method, content).ConfigureAwait(continueOnCapturedContext: false);
			string text = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			return ParseBotResponse((int)response.StatusCode, text, method);
		}
		catch (Exception ex)
		{
			return (ex.GetType().Name, 0);
		}
	}

	private static async Task<(string?, int)> OnyxRpcBodyAsync(string method, Dictionary<string, string?> fields)
	{
		AgentSettings agentSettings = _settings?.Settings ?? new AgentSettings();
		try
		{
			string content = JsonSerializer.Serialize(new Dictionary<string, object>
			{
				["method"] = method,
				["fields"] = fields
			});
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(agentSettings) + "/api/rpc");
			req.Headers.Add("X-Install-Id", agentSettings.TelegramOfficialInstallId);
			req.Headers.Add("X-Install-Secret", agentSettings.TelegramOfficialSecret);
			req.Content = new StringContent(content, Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req).ConfigureAwait(continueOnCapturedContext: false);
			string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			return ParseBotResponse((int)resp.StatusCode, text, method);
		}
		catch (Exception ex)
		{
			return (ex.GetType().Name, 0);
		}
	}

	public static async Task<string?> SendDocumentAsync(AgentSettings? s, string path, string? caption, Action<double>? progress, CancellationToken ct = default(CancellationToken))
	{
		if (OfficialMode(s))
		{
			return await OnyxDocumentAsync(s, path, caption, progress, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		string text = TokenOf(s);
		string text2 = ChatIdOf(s);
		if (text.Length == 0)
		{
			return "not configured";
		}
		if (text2.Length == 0)
		{
			return "no chat bound";
		}
		FileInfo fi;
		try
		{
			fi = new FileInfo(path);
			if (!fi.Exists)
			{
				return "file not found";
			}
		}
		catch (Exception ex)
		{
			return ex.GetType().Name;
		}
		try
		{
			using MultipartFormDataContent form = new MultipartFormDataContent();
			form.Add(new StringContent(text2), "chat_id");
			if (!string.IsNullOrEmpty(caption))
			{
				form.Add(new StringContent(caption), "caption");
			}
			using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, useAsync: true);
			StreamContent streamContent = new StreamContent(fs);
			streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
			form.Add(streamContent, "document", fi.Name);
			using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(ct);
			linked.CancelAfter(TimeSpan.FromMinutes(15.0));
			using HttpResponseMessage resp = await Http.PostAsync("https://api.telegram.org/bot" + text + "/sendDocument", form, linked.Token).ConfigureAwait(continueOnCapturedContext: false);
			long length = fi.Length;
			if (length > 0)
			{
				progress?.Invoke(Math.Min(1.0, (double)fs.Position / (double)length));
			}
			string json = await resp.Content.ReadAsStringAsync(linked.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (!resp.IsSuccessStatusCode)
			{
				return "HTTP " + (int)resp.StatusCode;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			if (jsonDocument.RootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.True)
			{
				return null;
			}
			if (jsonDocument.RootElement.TryGetProperty("description", out var value2))
			{
				return value2.GetString();
			}
			return "telegram rejected the file";
		}
		catch (OperationCanceledException)
		{
			return "cancelled";
		}
		catch (Exception ex3)
		{
			return ex3.GetType().Name;
		}
	}

	private static string DescribeFailure(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			return string.Empty;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(body);
			if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object)
			{
				if (jsonDocument.RootElement.TryGetProperty("description", out var value))
				{
					return (value.GetString() ?? string.Empty).Trim();
				}
				if (jsonDocument.RootElement.TryGetProperty("error", out var value2) && value2.ValueKind == JsonValueKind.String)
				{
					return (value2.GetString() ?? string.Empty).Trim();
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static async Task<string?> PostFormAsync(string token, string method, Dictionary<string, string?> fields)
	{
		if (OfficialMode(_settings?.Settings))
		{
			return await OnyxRpcAsync(method, fields).ConfigureAwait(continueOnCapturedContext: false);
		}
		try
		{
			List<string> list = new List<string>(fields.Count);
			foreach (KeyValuePair<string, string> field in fields)
			{
				list.Add(Uri.EscapeDataString(field.Key) + "=" + Uri.EscapeDataString(field.Value ?? string.Empty));
			}
			using StringContent content = new StringContent(string.Join("&", list), Encoding.UTF8, "application/x-www-form-urlencoded");
			using HttpResponseMessage response = await Http.PostAsync("https://api.telegram.org/bot" + token + "/" + method, content).ConfigureAwait(continueOnCapturedContext: false);
			string text = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (!response.IsSuccessStatusCode)
			{
				int statusCode = (int)response.StatusCode;
				if (statusCode == 409)
				{
					LastStatus = "conflict: another poller is using this bot token";
					RaiseChanged();
				}
				string text2 = DescribeFailure(text);
				string text3 = "HTTP " + statusCode.ToString(CultureInfo.InvariantCulture) + ((text2.Length > 0) ? (": " + text2) : string.Empty);
				LogService.Warn("telegram " + method + ": " + text3);
				return text3;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (jsonDocument.RootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.True)
			{
				return null;
			}
			if (jsonDocument.RootElement.TryGetProperty("description", out var value2))
			{
				return value2.GetString();
			}
			return "telegram rejected the request";
		}
		catch (Exception ex)
		{
			return ex.GetType().Name;
		}
	}

	public static void Start(AgentSettingsService settings)
	{
		// the relay is a separate process (logon task / launcher): make sure it is
		// actually listening before the bot loop and the settings web need it
		EnsureRelayRunning(settings.Settings);
		// boot with the saved proxy route (no verification ping at startup)
		ConfigureProxy(settings.Settings, ping: false);
		lock (Gate)
		{
			_settings = settings;
			_offset = Math.Max(0L, settings.Settings.TelegramUpdateOffset);
			// fresh (re)start = fresh session: allow one compensating menu-rescan
			// (e.g. the user configures the bot token after an already-bound chat)
			_menuOfferRescanTried = false;
			_menuButtonAttempted = false;
			if (_loop != null && !_loop.IsCompleted)
			{
				return;
			}
			_loopCts = new CancellationTokenSource();
			CancellationToken token = _loopCts.Token;
			_loop = Task.Run(() => LoopAsync(token));
		}
		string botUsername = _botUsername;
		LogService.Info("telegram: bot loop started (" + ((botUsername.Length > 0) ? ("@" + botUsername) : "identity pending") + ")");
		_ = RefreshBotIdentityAsync();
		RaiseChanged();
	}

	public static void Stop()
	{
		CancellationTokenSource loopCts;
		lock (Gate)
		{
			loopCts = _loopCts;
			_loopCts = null;
			_loop = null;
		}
		try
		{
			loopCts?.Cancel();
		}
		catch
		{
		}
		// stale proxy stickiness must not survive a stopped session: the next Start
		// re-probes direct first (transport memory exists to survive one live session)
		TelegramProxyTransport.ResetLinkOnStopped();
		LastStatus = "stopped";
		RaiseChanged();
	}

	private static async Task LoopAsync(CancellationToken ct)
	{
		LastStatus = "starting";
		RaiseChanged();
		while (!ct.IsCancellationRequested)
		{
			AgentSettingsService settings;
			lock (Gate)
			{
				settings = _settings;
			}
			AgentSettings s = settings?.Settings;
			if (settings == null)
			{
				LastStatus = "starting";
				if (!SleepQuietly(3000, ct))
				{
					break;
				}
				continue;
			}
			if (_officialUnavailable && (DateTime.UtcNow - _officialDownUtc).TotalMinutes >= 5.0)
			{
				_officialUnavailable = false;
			}
			if (OfficialMode(s))
			{
				if (!(await OfficialTickAsync(settings, s, ct).ConfigureAwait(continueOnCapturedContext: false)))
				{
					break;
				}
				continue;
			}
			if (!HasToken(s))
			{
				LastStatus = "waiting for bot token";
				if (!SleepQuietly(3000, ct))
				{
					break;
				}
				continue;
			}
			try
			{
				using (CancellationTokenSource req = CancellationTokenSource.CreateLinkedTokenSource(ct))
				{
					req.CancelAfter(TimeSpan.FromSeconds(75.0));
					string requestUri = "https://api.telegram.org/bot" + TokenOf(s) + "/getUpdates?offset=" + _offset.ToString(CultureInfo.InvariantCulture) + "&timeout=50&allowed_updates=%5B%22message%22%2C%22callback_query%22%5D";
					using HttpResponseMessage resp = await PollHttp.GetAsync(requestUri, req.Token).ConfigureAwait(continueOnCapturedContext: false);
					string body = await resp.Content.ReadAsStringAsync(req.Token).ConfigureAwait(continueOnCapturedContext: false);
					if (!resp.IsSuccessStatusCode)
					{
						if (resp.StatusCode == HttpStatusCode.Conflict)
						{
							LastStatus = "conflict: another poller is using this bot token";
							RaiseChanged();
							if (!SleepQuietly(30000, ct))
							{
								break;
							}
						}
						else
						{
							LastStatus = "HTTP " + (int)resp.StatusCode;
							RaiseChanged();
							if (!SleepQuietly(Backoff(), ct))
							{
								break;
							}
						}
						continue;
					}
					_backoffMs = 2000;
					await ProcessUpdatesAsync(settings, s, body, ct).ConfigureAwait(continueOnCapturedContext: false);
					LastStatus = TelegramProxyTransport.StatusLabel("listening");
					RaiseChanged();
				}
				goto IL_04f7;
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
				break;
			}
			catch (Exception ex2)
			{
				LastStatus = ex2.GetType().Name;
				LogService.Warn("telegram poll: " + ex2.GetType().Name);
				RaiseChanged();
				if (!SleepQuietly(Backoff(), ct))
				{
					break;
				}
				goto IL_04f7;
			}
			IL_04f7:
			settings = null;
		}
		LastStatus = "stopped";
		RaiseChanged();
	}

	private static int Backoff()
	{
		lock (Gate)
		{
			int backoffMs = _backoffMs;
			_backoffMs = Math.Min(30000, _backoffMs * 2);
			return backoffMs;
		}
	}

	private static bool SleepQuietly(int ms, CancellationToken ct)
	{
		try
		{
			Task.Delay(ms, ct).GetAwaiter().GetResult();
			return !ct.IsCancellationRequested;
		}
		catch
		{
			return false;
		}
	}

	private static async Task ProcessUpdatesAsync(AgentSettingsService settings, AgentSettings s, string body, CancellationToken ct)
	{
		List<TelegramUpdate> list = new List<TelegramUpdate>();
		long num = _offset;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(body);
			if (!jsonDocument.RootElement.TryGetProperty("result", out var value) || value.ValueKind != JsonValueKind.Array)
			{
				return;
			}
			foreach (JsonElement item in value.EnumerateArray())
			{
				JsonElement value2;
				long num2 = (item.TryGetProperty("update_id", out value2) ? value2.GetInt64() : 0);
				if (num2 >= num)
				{
					num = num2 + 1;
				}
				TelegramUpdate telegramUpdate = ParseUpdate(item, num2);
				if (telegramUpdate != null)
				{
					list.Add(telegramUpdate);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram parse: " + ex.GetType().Name);
			return;
		}
		if (num != _offset)
		{
			_offset = num;
			PersistOffset(settings);
		}
		foreach (TelegramUpdate item2 in list)
		{
			ct.ThrowIfCancellationRequested();
			await DispatchAsync(settings, s, item2).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static TelegramUpdate? ParseUpdate(JsonElement u, long updateId)
	{
		if (u.TryGetProperty("callback_query", out var value))
		{
			JsonElement value2;
			string text = (value.TryGetProperty("data", out value2) ? value2.GetString() : null) ?? string.Empty;
			JsonElement value3;
			string callbackQueryId = (value.TryGetProperty("id", out value3) ? value3.GetString() : null) ?? string.Empty;
			long num = 0L;
			string chatTitle = string.Empty;
			string fromName = string.Empty;
			int messageId = 0;
			if (value.TryGetProperty("message", out var value4))
			{
				messageId = (value4.TryGetProperty("message_id", out var value5) ? value5.GetInt32() : 0);
				if (value4.TryGetProperty("chat", out var value6))
				{
					num = (value6.TryGetProperty("id", out var value7) ? value7.GetInt64() : 0);
					chatTitle = (value6.TryGetProperty("title", out var value8) ? value8.GetString() : null) ?? string.Empty;
				}
			}
			if (value.TryGetProperty("from", out var value9))
			{
				fromName = (value9.TryGetProperty("first_name", out var value10) ? value10.GetString() : null) ?? string.Empty;
			}
			if (num == 0L)
			{
				return null;
			}
			return new TelegramUpdate
			{
				UpdateId = updateId,
				ChatId = num,
				ChatTitle = chatTitle,
				FromName = fromName,
				Text = text,
				MessageId = messageId,
				CallbackData = text,
				CallbackQueryId = callbackQueryId
			};
		}
		if (!u.TryGetProperty("message", out var value11))
		{
			return null;
		}
		if (!value11.TryGetProperty("chat", out var value12))
		{
			return null;
		}
		JsonElement value13;
		long num2 = (value12.TryGetProperty("id", out value13) ? value13.GetInt64() : 0);
		if (num2 == 0L)
		{
			return null;
		}
		JsonElement value14;
		string text2 = (value11.TryGetProperty("text", out value14) ? value14.GetString() : null) ?? string.Empty;
		if (text2.Length == 0)
		{
			return null;
		}
		JsonElement value15;
		string chatTitle2 = (value12.TryGetProperty("title", out value15) ? value15.GetString() : null) ?? string.Empty;
		string fromName2 = string.Empty;
		if (value11.TryGetProperty("from", out var value16))
		{
			fromName2 = (value16.TryGetProperty("first_name", out var value17) ? value17.GetString() : null) ?? string.Empty;
		}
		JsonElement value18;
		return new TelegramUpdate
		{
			UpdateId = updateId,
			ChatId = num2,
			ChatTitle = chatTitle2,
			FromName = fromName2,
			Text = text2,
			MessageId = (value11.TryGetProperty("message_id", out value18) ? value18.GetInt32() : 0)
		};
	}

	private static async Task DispatchAsync(AgentSettingsService settings, AgentSettings s, TelegramUpdate update)
	{
		try
		{
			if (!IsAuthorized(update.ChatId, s) && !update.IsCallback)
			{
				if (TryParseStart(update.Text, out var argument))
				{
					if (TryPair(settings, update.ChatId, argument, out var reply))
					{
						await TelegramBotPanel.ShowMainMenuAsync(settings).ConfigureAwait(continueOnCapturedContext: false);
						RaiseChanged();
					}
					else if (reply == "mismatch")
					{
						await SendAsync(s, "توکن نامعتبر است. از تنظیمات یک کد تازه بگیرید.").ConfigureAwait(continueOnCapturedContext: false);
					}
					else if (reply == "expired")
					{
						await SendAsync(s, "این کد منقضی شده است. از تنظیمات یک کد تازه بگیرید.").ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				else
				{
					LogService.Warn("telegram: ignored message from unauthorized chat " + update.ChatId);
				}
				return;
			}
			Func<TelegramUpdate, Task<string>> dispatcher = Dispatcher;
			if (dispatcher == null)
			{
				return;
			}
			string text = await dispatcher(update).ConfigureAwait(continueOnCapturedContext: false);
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = await SendAsync(s, text).ConfigureAwait(continueOnCapturedContext: false);
				if (text2 != null)
				{
					LogService.Warn("telegram reply: " + text2);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram dispatch: " + ex.GetType().Name + " " + ex.Message);
			try
			{
				await SendAsync(s, "خطا در اجرای دستور: " + ex.GetType().Name).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
	}

	private static bool TryParseStart(string text, out string argument)
	{
		argument = string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string[] array = text.Trim().Split(new char[4] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0 || !array[0].StartsWith("/", StringComparison.Ordinal))
		{
			return false;
		}
		string text2 = array[0].Substring(1);
		int num = text2.IndexOf('@');
		if (num >= 0)
		{
			text2 = text2.Substring(0, num);
		}
		if (!string.Equals(text2, "start", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (array.Length < 2)
		{
			return false;
		}
		argument = array[1];
		return true;
	}

	private static string WelcomeText()
	{
		return "✅ اتصال برقرار شد.\n\nاین رایانه به ربات وصل شد و از این پس دستورهای شما را اجرا می\u200cکند.\nبرای دیدن فهرست دستورها: /help";
	}

	public static async Task<string?> EnsureRegisteredAsync(AgentSettingsService settingsService)
	{
		AgentSettings settings = settingsService.Settings;
		if (!OfficialMode(settings))
		{
			return null;
		}
		if (OfficialReady(settings))
		{
			return null;
		}
		if (Interlocked.CompareExchange(ref _registerInFlight, 1, 0) != 0)
		{
			return null;
		}
		try
		{
			return await RegisterCoreAsync(settingsService, settings).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			Interlocked.Exchange(ref _registerInFlight, 0);
		}
	}

	private static async Task<string?> RegisterCoreAsync(AgentSettingsService settingsService, AgentSettings s)
	{
		if (s.TelegramOfficialInstallId.Length == 0)
		{
			s.TelegramOfficialInstallId = Guid.NewGuid().ToString("N");
		}
		for (int attempt = 0; attempt < 2; attempt++)
		{
			try
			{
				string content = JsonSerializer.Serialize(new Dictionary<string, string>
				{
					["installationId"] = s.TelegramOfficialInstallId,
					["secret"] = s.TelegramOfficialSecret
				});
				using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(s) + "/api/register");
				req.Content = new StringContent(content, Encoding.UTF8, "application/json");
				using HttpResponseMessage resp = await Http.SendAsync(req).ConfigureAwait(continueOnCapturedContext: false);
				string json = await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (resp.StatusCode == HttpStatusCode.Conflict)
				{
					s.TelegramOfficialInstallId = Guid.NewGuid().ToString("N");
					s.TelegramOfficialSecret = string.Empty;
					continue;
				}
				if (!resp.IsSuccessStatusCode)
				{
					return "HTTP " + ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture);
				}
				using JsonDocument jsonDocument = JsonDocument.Parse(json);
				JsonElement rootElement = jsonDocument.RootElement;
				s.TelegramOfficialSecret = (rootElement.TryGetProperty("secret", out var value) ? (value.GetString() ?? string.Empty) : string.Empty);
				s.TelegramOfficialStartCode = (rootElement.TryGetProperty("startCode", out var value2) ? (value2.GetString() ?? string.Empty) : string.Empty);
				JsonElement value3;
				string text = (rootElement.TryGetProperty("botUsername", out value3) ? (value3.GetString() ?? string.Empty) : string.Empty);
				if (text.Length > 0)
				{
					lock (Gate)
					{
						_botUsername = text;
					}
				}
				settingsService.Save();
				LogService.Info("telegram: registered with the ONYX backend (installation " + s.TelegramOfficialInstallId + ")");
				RaiseChanged();
				return null;
			}
			catch (Exception ex)
			{
				return ex.GetType().Name + " " + ex.Message;
			}
		}
		return "installation id already registered";
	}

	private static async Task RefreshOfficialIdentityAsync(AgentSettingsService settings)
	{
		AgentSettings settings2 = settings.Settings;
		try
		{
			using HttpResponseMessage resp = await Http.GetAsync(OfficialBackendOf(settings2) + "/api/bot").ConfigureAwait(continueOnCapturedContext: false);
			using JsonDocument jsonDocument = JsonDocument.Parse(await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			JsonElement value;
			string text = (jsonDocument.RootElement.TryGetProperty("username", out value) ? (value.GetString() ?? string.Empty) : string.Empty);
			if (text.Length > 0)
			{
				lock (Gate)
				{
					_botUsername = text;
				}
				RaiseChanged();
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram official identity: " + ex.GetType().Name);
		}
	}

	private static async Task<bool> OfficialTickAsync(AgentSettingsService settings, AgentSettings s, CancellationToken ct)
	{
		_ = 2;
		try
		{
			if (!OfficialReady(s))
			{
				string text = await EnsureRegisteredAsync(settings).ConfigureAwait(continueOnCapturedContext: false);
				if (text != null)
				{
					LastStatus = "backend: " + text;
					RaiseChanged();
					if (HasToken(s) && ChatIdOf(s).Length > 0)
					{
						_officialDownUtc = DateTime.UtcNow;
						_officialUnavailable = true;
						LastStatus = "backend unreachable - using own bot";
						LogService.Warn("telegram: ONYX backend unreachable (" + text + "), falling back to the configured bot (retry in 5 min)");
						RaiseChanged();
					}
					return SleepQuietly(5000, ct);
				}
				if (!OfficialReady(s))
				{
					return SleepQuietly(2000, ct);
				}
			}
			var (text2, body) = await OnyxUpdatesAsync(s, ct).ConfigureAwait(continueOnCapturedContext: false);
			bool num = s.TelegramOfficialChatId.Length == 0;
			if (!string.Equals(text2, s.TelegramOfficialChatId, StringComparison.Ordinal))
			{
				s.TelegramOfficialChatId = text2;
				if (num && text2.Length > 0)
				{
					// the relay consumed its one-time start code when it bound this
					// chat; drop our mirror so the UI never offers a spent QR link
					s.TelegramOfficialStartCode = string.Empty;
				}
				if (text2.Length == 0)
				{
					// relay-side disconnect (Remove Bot / unbind / revoke): mirror it
					// instantly so the settings UI and the panel state agree at once
					s.TelegramPanelMessageId = 0;
					s.TelegramMenuOfferedChat = string.Empty;
				}
				settings.Save();
				RaiseChanged();
			}
			if (text2.Length > 0 && !string.Equals(text2, s.TelegramMenuOfferedChat, StringComparison.Ordinal) && ((num && text2.Length > 0) || !_menuOfferRescanTried))
			{
				// first connection for this chat (fresh QR pairing), or a bind the
				// marker missed while the app was closed: show the button menu once.
				// The rescan flag bounds failed attempts to one per session so a
				// missing-bot-token situation cannot spam the panel every poll tick.
				_menuOfferRescanTried = true;
				_ = TelegramBotPanel.ShowMainMenuAsync(settings);
			}
			LastStatus = ((text2.Length > 0) ? "listening" : "waiting for /start");
			await ProcessUpdatesAsync(settings, s, body, ct).ConfigureAwait(continueOnCapturedContext: false);
			return true;
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			return false;
		}
		catch (Exception ex2)
		{
			LastStatus = "backend: " + ex2.Message;
			LogService.Warn("telegram official: " + ex2.GetType().Name + " " + ex2.Message);
			if (HasToken(s) && ChatIdOf(s).Length > 0)
			{
				_officialDownUtc = DateTime.UtcNow;
				_officialUnavailable = true;
				LastStatus = "backend unreachable - using own bot";
				LogService.Warn("telegram: ONYX backend unreachable, falling back to the configured bot (retry in 5 min)");
				RaiseChanged();
			}
			return SleepQuietly(Backoff(), ct);
		}
	}

	private static async Task<(string ChatId, string Body)> OnyxUpdatesAsync(AgentSettings s, CancellationToken ct)
	{
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, OfficialBackendOf(s) + "/api/updates?wait=25");
		req.Headers.Add("X-Install-Id", s.TelegramOfficialInstallId);
		req.Headers.Add("X-Install-Secret", s.TelegramOfficialSecret);
		using HttpResponseMessage resp = await PollHttp.SendAsync(req, ct).ConfigureAwait(continueOnCapturedContext: false);
		string json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		if (!resp.IsSuccessStatusCode)
		{
			int statusCode = (int)resp.StatusCode;
			if (statusCode == 401)
			{
				s.TelegramOfficialSecret = string.Empty;
				throw new HttpRequestException("not registered (HTTP 401)");
			}
			throw new HttpRequestException("HTTP " + statusCode.ToString(CultureInfo.InvariantCulture));
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(json);
		JsonElement value;
		string item = (jsonDocument.RootElement.TryGetProperty("chatId", out value) ? (value.GetString() ?? string.Empty) : string.Empty);
		JsonElement value2;
		string text = (jsonDocument.RootElement.TryGetProperty("updates", out value2) ? value2.GetRawText() : "[]");
		return (ChatId: item, Body: "{\"ok\":true,\"result\":" + text + "}");
	}

	private static async Task<string?> OnyxRpcAsync(string method, Dictionary<string, string?> fields)
	{
		AgentSettings agentSettings = _settings?.Settings ?? new AgentSettings();
		try
		{
			string content = JsonSerializer.Serialize(new Dictionary<string, object>
			{
				["method"] = method,
				["fields"] = fields
			});
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(agentSettings) + "/api/rpc");
			req.Headers.Add("X-Install-Id", agentSettings.TelegramOfficialInstallId);
			req.Headers.Add("X-Install-Secret", agentSettings.TelegramOfficialSecret);
			req.Content = new StringContent(content, Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req).ConfigureAwait(continueOnCapturedContext: false);
			string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (resp.StatusCode == HttpStatusCode.Unauthorized)
			{
				return "not registered with the ONYX backend";
			}
			if (!resp.IsSuccessStatusCode)
			{
				return "HTTP " + ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture) + " " + DescribeFailure(text);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (jsonDocument.RootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.False)
			{
				return DescribeFailure(text);
			}
			return null;
		}
		catch (Exception ex)
		{
			return ex.GetType().Name;
		}
	}

	private static async Task<string?> OnyxDocumentAsync(AgentSettings s, string path, string? caption, Action<double>? progress, CancellationToken ct)
	{
		_ = 1;
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			if (!fileInfo.Exists)
			{
				return "file not found";
			}
			progress?.Invoke(0.0);
			using FileStream fs = fileInfo.OpenRead();
			using ProgressStream ps = new ProgressStream(fs, progress);
			using MultipartFormDataContent form = new MultipartFormDataContent();
			using StreamContent file = new StreamContent(ps);
			file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
			form.Add(file, "file", fileInfo.Name);
			if (!string.IsNullOrEmpty(caption))
			{
				form.Add(new StringContent(caption), "caption");
			}
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, OfficialBackendOf(s) + "/api/document");
			req.Headers.Add("X-Install-Id", s.TelegramOfficialInstallId);
			req.Headers.Add("X-Install-Secret", s.TelegramOfficialSecret);
			req.Content = form;
			using HttpResponseMessage resp = await DocHttp.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false);
			string text = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
			if (resp.StatusCode == HttpStatusCode.Unauthorized)
			{
				return "not registered with the ONYX backend";
			}
			if (!resp.IsSuccessStatusCode)
			{
				return "HTTP " + ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture) + " " + DescribeFailure(text);
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			if (jsonDocument.RootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.False)
			{
				return DescribeFailure(text);
			}
			progress?.Invoke(1.0);
			return null;
		}
		catch (OperationCanceledException)
		{
			return "cancelled";
		}
		catch (Exception ex2)
		{
			return ex2.GetType().Name;
		}
	}

	public static async Task<string?> UseOfficialBotAsync(AgentSettingsService settingsService)
	{
		try
		{
			AgentSettings settings = settingsService.Settings;
			settings.TelegramUseOfficialBot = true;
			settings.TelegramBotToken = string.Empty;
			settings.TelegramChatId = string.Empty;
			settings.TelegramBotUsername = string.Empty;
			settings.TelegramUpdateOffset = 0L;
			settingsService.Save();
			_officialUnavailable = false;
			Stop();
			Start(settingsService);
			string result = await EnsureRegisteredAsync(settingsService).ConfigureAwait(continueOnCapturedContext: false);
			RaiseChanged();
			return result;
		}
		catch (Exception ex)
		{
			return ex.GetType().Name + " " + ex.Message;
		}
	}

	private static void PersistOffset(AgentSettingsService settings)
	{
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			lock (Gate)
			{
				if ((utcNow - _offsetSavedUtc).TotalMilliseconds < 2000.0)
				{
					return;
				}
				_offsetSavedUtc = utcNow;
			}
			settings.Settings.TelegramUpdateOffset = _offset;
			settings.Save();
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram offset: " + ex.GetType().Name);
		}
	}

	private static void PersistOffsetNow(AgentSettingsService settings)
	{
		try
		{
			settings.Settings.TelegramUpdateOffset = _offset;
			settings.Save();
		}
		catch
		{
		}
	}

	public static async Task RefreshBotIdentityAsync()
	{
		AgentSettingsService settings;
		lock (Gate)
		{
			settings = _settings;
		}
		if (OfficialMode(settings?.Settings) && settings != null)
		{
			await RefreshOfficialIdentityAsync(settings).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		string text = TokenOf(settings?.Settings);
		if (text.Length == 0)
		{
			return;
		}
		try
		{
			using HttpResponseMessage resp = await Http.GetAsync("https://api.telegram.org/bot" + text + "/getMe").ConfigureAwait(continueOnCapturedContext: false);
			using JsonDocument jsonDocument = JsonDocument.Parse(await resp.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			if (!jsonDocument.RootElement.TryGetProperty("result", out var value) || !value.TryGetProperty("username", out var value2))
			{
				return;
			}
			string text2 = value2.GetString() ?? string.Empty;
			lock (Gate)
			{
				if (!string.Equals(_botUsername, text2, StringComparison.Ordinal))
				{
					_botUsername = text2;
				}
			}
			if (settings != null && !string.Equals(settings.Settings.TelegramBotUsername, text2, StringComparison.Ordinal))
			{
				settings.Settings.TelegramBotUsername = text2;
				settings.Save();
			}
			LastStatus = TelegramProxyTransport.StatusLabel("listening");
			RaiseChanged();
		}
		catch (Exception ex)
		{
			LogService.Warn("telegram getMe: " + ex.GetType().Name);
		}
	}

	public static void RaiseChanged()
	{
		try
		{
			TelegramBotService.Changed?.Invoke();
		}
		catch
		{
		}
	}
}
