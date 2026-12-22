using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ONYX.App.Services;

// Proxy engine for every Telegram egress (Bot API HTTPS): SOCKS5, HTTP CONNECT and
// Telegram MTProto "Secure" proxies (proxy_secret / obfs2 transport obfuscation,
// https://core.telegram.org/mtproto/mtproto-transports#transport-obfuscation).
// Loopback (the local relay on 127.0.0.1) is never proxied. "system" keeps the
// built-in automatic system-proxy detection; "none" is a forced direct line.
// This file is compiled into both the main app and the ONYX Telegram Relay.
public sealed class TgProxyConfig
{
	public const string ModeSystem = "system";

	public const string ModeNone = "none";

	public const string ModeSocks5 = "socks5";

	public const string ModeHttp = "http";

	public const string ModeMtProto = "mtproto";

	public string Mode { get; set; } = ModeSystem;

	public string Host { get; set; } = string.Empty;

	public int Port { get; set; }

	public string User { get; set; } = string.Empty;

	public string Pass { get; set; } = string.Empty;

	// MTProxy 16/17-byte secret (hex or base64url) - the "Secret" of a Secure proxy
	public string Secret { get; set; } = string.Empty;

	public bool IsExplicit => Mode == ModeSocks5 || Mode == ModeHttp || Mode == ModeMtProto;

	public string Endpoint => Host.Length > 0 && Port > 0
		? Host + ":" + Port.ToString(CultureInfo.InvariantCulture)
		: string.Empty;

	// null when the configuration is usable, else a short human-readable problem.
	public string? Validate()
	{
		if (Mode != ModeSystem && Mode != ModeNone && Mode != ModeSocks5 && Mode != ModeHttp && Mode != ModeMtProto)
		{
			return "unknown proxy mode";
		}
		if (!IsExplicit)
		{
			return null;
		}
		if (Host.Length == 0)
		{
			return "proxy host is empty";
		}
		if (Port <= 0 || Port > 65535)
		{
			return "proxy port must be between 1 and 65535";
		}
		if (Mode == ModeMtProto)
		{
			string? error = MtProtoSecret.DecodeError(Secret);
			if (error != null)
			{
				return error;
			}
		}
		return null;
	}

	public string Describe()
	{
		switch (Mode)
		{
		case ModeNone:
			return "direct";
		case ModeSocks5:
			return "SOCKS5 " + Endpoint;
		case ModeHttp:
			return "HTTP " + Endpoint;
		case ModeMtProto:
			return "MTProto " + Endpoint;
		default:
			return "system";
		}
	}

	public TgProxyConfig Clone()
	{
		return new TgProxyConfig
		{
			Mode = Mode ?? ModeSystem,
			Host = Host ?? string.Empty,
			Port = Port,
			User = User ?? string.Empty,
			Pass = Pass ?? string.Empty,
			Secret = Secret ?? string.Empty
		};
	}

	public static TgProxyConfig SystemDefault()
	{
		return new TgProxyConfig();
	}
}

public sealed class TelegramPingResult
{
	public bool Ok { get; set; }

	public long LatencyMs { get; set; }

	public string Error { get; set; } = string.Empty;

	public string Detail { get; set; } = string.Empty;

	// "direct" (the app's own socket) or "relay" (measured by the relay service)
	public string Via { get; set; } = "direct";

	public string Proxy { get; set; } = "system";

	public long Seq { get; set; }

	public DateTimeOffset AtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public static class TgProxy
{
	// The local relay must stay reachable no matter which proxy is configured.
	private static readonly string[] LoopbackBypass = new string[3] { "^127\\.", "^\\[?::1\\]?", "^localhost([:/]|$)" };

	public const string ApiBaseDefault = "https://api.telegram.org";

	// Real, current addresses of api.telegram.org. TUN proxy tools and DNS
	// filters often hand the resolver a fake-IP (10.x / 100.64-127.x / ULA) that
	// then blackholes or MITM-breaks the TLS handshake even though Telegram
	// itself is reachable; when that happens we dial these addresses directly
	// while still running TLS with the original hostname, so certificate
	// validation is never weakened. Telegram Desktop falls back the same way.
	private static readonly IPAddress[] ApiPinnedAddresses = new IPAddress[2]
	{
		IPAddress.Parse("149.154.167.220"),
		IPAddress.Parse("2001:67c:4e28::")
	};

	public static bool IsTelegramApiHost(string host)
	{
		if (host.Length == 0)
		{
			return false;
		}
		string text = host.TrimEnd('.');
		return text.Equals("telegram.org", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".telegram.org", StringComparison.OrdinalIgnoreCase);
	}

	// private/RFC1918, CGNAT, link-local and ULA answers for public hostnames are
	// fake-IP style interceptions, not the real service.
	public static bool IsFakeAddress(IPAddress ip)
	{
		if (ip == null)
		{
			return true;
		}
		if (ip.AddressFamily == AddressFamily.InterNetworkV6)
		{
			if (ip.IsIPv4MappedToIPv6)
			{
				return IsFakeAddress(ip.MapToIPv4());
			}
			if (ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal)
			{
				return true;
			}
			byte[] b = ip.GetAddressBytes();
			return (b[0] & 0xFE) == 0xFC;
		}
		byte[] array = ip.GetAddressBytes();
		if (array[0] == 10 || array[0] == 127)
		{
			return true;
		}
		if (array[0] == 100 && (array[1] & 0xC0) == 64)
		{
			return true;
		}
		if (array[0] == 172 && array[1] >= 16 && array[1] <= 31)
		{
			return true;
		}
		if (array[0] == 192 && array[1] == 168)
		{
			return true;
		}
		return array[0] == 169 && array[1] == 254;
	}

	// SocketsHttpHandler.ConnectCallback used on the direct/system tiers: mirrors
	// the default connect behaviour but re-orders candidates for Telegram hosts
	// when the local resolver returned interception addresses.
	public static async ValueTask<Stream> ConnectTelegramAware(SocketsHttpConnectionContext context, CancellationToken ct)
	{
		string host = context.DnsEndPoint?.Host ?? string.Empty;
		int port = (context.DnsEndPoint?.Port).GetValueOrDefault(443);
		if (IPAddress.TryParse(host, out var literal))
		{
			return await ConnectAddress(literal, port, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		IPAddress[] array;
		try
		{
			array = await Dns.GetHostAddressesAsync(host, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception) when (!ct.IsCancellationRequested)
		{
			array = Array.Empty<IPAddress>();
		}
		bool telegramHost = IsTelegramApiHost(host);
		List<IPAddress> list = new List<IPAddress>(array.Length + 2);
		foreach (IPAddress item in array)
		{
			if (!IsFakeAddress(item))
			{
				list.Add(item);
			}
		}
		if (telegramHost)
		{
			foreach (IPAddress item2 in ApiPinnedAddresses)
			{
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		foreach (IPAddress item3 in array)
		{
			if (IsFakeAddress(item3) && !list.Contains(item3))
			{
				list.Add(item3);
			}
		}
		if (list.Count == 0)
		{
			throw new SocketException((int)SocketError.HostNotFound);
		}
		Exception last = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (ct.IsCancellationRequested)
			{
				break;
			}
			try
			{
				return await ConnectAddress(list[i], port, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception ex)
			{
				last = ex;
			}
		}
		throw last ?? new SocketException((int)SocketError.HostUnreachable);
	}

	private static async ValueTask<Stream> ConnectAddress(IPAddress address, int port, CancellationToken ct)
	{
		Socket socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
		try
		{
			socket.NoDelay = true;
			await socket.ConnectAsync(address, port, ct).ConfigureAwait(continueOnCapturedContext: false);
			return new NetworkStream(socket, ownsSocket: true);
		}
		catch
		{
			socket.Dispose();
			throw;
		}
	}

	public static SocketsHttpHandler CreateHandler(TgProxyConfig? cfg, TimeSpan connectTimeout)
	{
		SocketsHttpHandler handler = new SocketsHttpHandler
		{
			ConnectTimeout = connectTimeout
		};
		string mode = cfg?.Mode ?? TgProxyConfig.ModeSystem;
		if (mode == TgProxyConfig.ModeNone)
		{
			handler.UseProxy = false;
			handler.Proxy = null;
			handler.ConnectCallback = ConnectTelegramAware;
			return handler;
		}
		if (mode == TgProxyConfig.ModeSocks5 || mode == TgProxyConfig.ModeHttp)
		{
			string scheme = (mode != TgProxyConfig.ModeSocks5) ? "http" : "socks5";
			WebProxy proxy = new WebProxy(scheme + "://" + cfg!.Host + ":" + cfg.Port.ToString(CultureInfo.InvariantCulture));
			if (cfg.User.Length > 0 || cfg.Pass.Length > 0)
			{
				proxy.Credentials = new NetworkCredential(cfg.User, cfg.Pass);
				handler.DefaultProxyCredentials = new NetworkCredential(cfg.User, cfg.Pass);
			}
			proxy.BypassProxyOnLocal = true;
			proxy.BypassList = LoopbackBypass;
			handler.UseProxy = true;
			handler.Proxy = proxy;
			return handler;
		}
		if (mode == TgProxyConfig.ModeMtProto)
		{
			handler.UseProxy = false;
			handler.Proxy = null;
			TgProxyConfig captured = cfg.Clone();
			handler.ConnectCallback = async delegate (SocketsHttpConnectionContext context, CancellationToken token)
			{
				return await ConnectMtProtoAsync(captured, context, token).ConfigureAwait(continueOnCapturedContext: false);
			};
			return handler;
		}
		// "system" (default): automatic system-proxy detection - the fallback behavior
		handler.UseProxy = true;
		handler.ConnectCallback = ConnectTelegramAware;
		return handler;
	}

	public static HttpClient CreateClient(TgProxyConfig? cfg, TimeSpan timeout)
	{
		string mode = cfg?.Mode ?? TgProxyConfig.ModeSystem;
		if (mode == TgProxyConfig.ModeSystem)
		{
			// preserved automatic fallback: direct first, then the Windows system
			// proxy (HTTP/HTTPS or SOCKS5) when direct keeps failing - read-only
			// detection, loopback always direct.
			return Onyx.Net.TelegramProxyTransport.CreateClient(timeout);
		}
		return new HttpClient(CreateHandler(cfg, TimeSpan.FromSeconds(20.0)))
		{
			Timeout = timeout
		};
	}

	private static async Task<Stream> ConnectMtProtoAsync(TgProxyConfig cfg, SocketsHttpConnectionContext context, CancellationToken ct)
	{
		string target = context.DnsEndPoint?.Host ?? string.Empty;
		int targetPort = (context.DnsEndPoint?.Port).GetValueOrDefault(443);
		Socket socket = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp);
		try
		{
			socket.DualMode = true;
			if (IsLoopback(target))
			{
				await socket.ConnectAsync(target, targetPort, ct).ConfigureAwait(continueOnCapturedContext: false);
				return new NetworkStream(socket, ownsSocket: true);
			}
			await socket.ConnectAsync(cfg.Host, cfg.Port, ct).ConfigureAwait(continueOnCapturedContext: false);
			NetworkStream stream = new NetworkStream(socket, ownsSocket: true);
			try
			{
				return await MtProtoStream.EstablishAsync(stream, cfg.Secret, targetPort, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				stream.Dispose();
				throw;
			}
		}
		catch
		{
			socket.Dispose();
			throw;
		}
	}

	public static bool IsLoopback(string host)
	{
		if (host.Length == 0)
		{
			return false;
		}
		if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host.StartsWith("127.", StringComparison.Ordinal))
		{
			return true;
		}
		string text = host.TrimStart('[').TrimEnd(']');
		return text == "::1";
	}

	// Real connectivity check against the Telegram Bot API through the given proxy.
	// Any HTTP answer (even "unauthorized" for a dummy token) proves connectivity;
	// only DNS/TCP/TLS/proxy failures mean "not connected".
	public static async Task<TelegramPingResult> PingAsync(TgProxyConfig? cfg, string? apiBase, string? token, TimeSpan timeout)
	{
		TelegramPingResult result = new TelegramPingResult
		{
			Proxy = cfg?.Describe() ?? "system"
		};
		string text = (apiBase ?? string.Empty).TrimEnd('/');
		if (text.Length == 0)
		{
			text = ApiBaseDefault;
		}
		string text2 = TokenProbe(token);
		string requestUri = text + "/bot" + text2 + "/getMe";
		try
		{
			using CancellationTokenSource cancellation = new CancellationTokenSource(timeout);
			using HttpClient client = CreateClient(cfg, timeout);
			DateTime startUtc = DateTime.UtcNow;
			using HttpResponseMessage resp = await client.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
			result.LatencyMs = (long)(DateTime.UtcNow - startUtc).TotalMilliseconds;
			string text3 = string.Empty;
			try
			{
				text3 = await resp.Content.ReadAsStringAsync(cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			bool flag = false;
			string empty = string.Empty;
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(text3);
				if (jsonDocument.RootElement.TryGetProperty("ok", out var value) && value.ValueKind == JsonValueKind.True)
				{
					flag = true;
				}
				if (jsonDocument.RootElement.TryGetProperty("description", out var value2) && value2.ValueKind == JsonValueKind.String)
				{
					empty = value2.GetString() ?? string.Empty;
				}
			}
			catch
			{
			}
			result.Ok = true;
			int num = (int)resp.StatusCode;
			if (flag)
			{
				result.Detail = "getMe ok · HTTP " + num.ToString(CultureInfo.InvariantCulture);
			}
			else if (text2 == "0:probe")
			{
				result.Detail = "telegram answered HTTP " + num.ToString(CultureInfo.InvariantCulture) + " · bot token not configured";
			}
			else
			{
				result.Detail = "telegram answered HTTP " + num.ToString(CultureInfo.InvariantCulture) + ((empty.Length > 0) ? (" · " + empty) : " · token rejected");
			}
			return result;
		}
		catch (Exception ex)
		{
			result.Ok = false;
			result.LatencyMs = 0L;
			result.Error = ClassifyPingError(ex);
			return result;
		}
	}

	// A configured token is probed with getMe (validates the real bot too); with no
	// token a syntactically valid dummy token still round-trips to Telegram.
	public static string TokenProbe(string? token)
	{
		string text = (token ?? string.Empty).Trim();
		if (text.Length > 0 && text.Contains(':'))
		{
			return text;
		}
		return "0:probe";
	}

	public static string ClassifyPingError(Exception ex)
	{
		if (ex is TaskCanceledException || ex is OperationCanceledException)
		{
			return "timeout";
		}
		for (Exception e = ex; e != null; e = e.InnerException)
		{
			if (e is SocketException socketException)
			{
				return ClassifySocketError(socketException);
			}
		}
		for (Exception e = ex; e != null; e = e.InnerException)
		{
			if (e is System.Security.Authentication.AuthenticationException)
			{
				return "tls_blocked";
			}
		}
		string text = ex.Message ?? string.Empty;
		if (text.Contains("proxy", StringComparison.OrdinalIgnoreCase) || text.Contains("tunnel", StringComparison.OrdinalIgnoreCase))
		{
			return "proxy_rejected";
		}
		if (ex.GetType().Name == "HttpRequestError" || ex is HttpRequestException)
		{
			if (text.Contains("name", StringComparison.OrdinalIgnoreCase) && text.Contains("resolve", StringComparison.OrdinalIgnoreCase))
			{
				return "dns_blocked";
			}
			if (text.Contains("timed out", StringComparison.OrdinalIgnoreCase) || text.Contains("timeout", StringComparison.OrdinalIgnoreCase))
			{
				return "timeout";
			}
			if (text.Contains("no such host", StringComparison.OrdinalIgnoreCase) || text.Contains("dontexist", StringComparison.OrdinalIgnoreCase))
			{
				return "dns_blocked";
			}
			return "proxy_unreachable";
		}
		if (ex is IOException)
		{
			return "connection_reset";
		}
		if (ex is NotSupportedException || ex is FormatException)
		{
			return "bad_config";
		}
		return ex.GetType().Name.ToLowerInvariant();
	}

	public static string ClassifySocketError(SocketException ex)
	{
		return ex.SocketErrorCode switch
		{
			SocketError.ConnectionRefused => "refused", 
			SocketError.HostNotFound => "dns_blocked", 
			SocketError.NoData => "dns_blocked", 
			SocketError.HostUnreachable => "unreachable", 
			SocketError.NetworkUnreachable => "unreachable", 
			SocketError.TimedOut => "timeout", 
			_ => "connect_failed", 
		};
	}
}

// MTProxy secret parsing: 32-hex (16-byte "Secure" secret), 34+ hex (dd/ee-tagged)
// or base64url. The ee-tagged fake-TLS variant needs a full ClientHello template
// and is rejected with a clear message; plain and dd secrets use obfs2.
internal static class MtProtoSecret
{
	public static byte[]? Decode(string? raw, out byte tag, out string domain)
	{
		tag = 0;
		domain = string.Empty;
		byte[]? bytes = DecodeBytes(raw);
		if (bytes == null || bytes.Length < 16)
		{
			return null;
		}
		if (bytes.Length == 16)
		{
			return bytes;
		}
		tag = bytes[0];
		byte[] core = new byte[16];
		Array.Copy(bytes, 1, core, 0, 16);
		if (tag == 0xee && bytes.Length > 17)
		{
			domain = Encoding.ASCII.GetString(bytes, 17, bytes.Length - 17);
		}
		return core;
	}

	public static string? DecodeError(string? raw)
	{
		string text = (raw ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return "MTProxy secret is empty";
		}
		byte[]? bytes = Decode(text, out var tag, out var _);
		if (bytes == null)
		{
			return "MTProxy secret must be 32/34+ hex chars or base64url";
		}
		if (tag == 0xee)
		{
			return "fake-TLS (ee) secrets are not supported - use the plain or the dd-prefixed secret";
		}
		if (tag != 0 && tag != 0xdd)
		{
			return "unknown MTProxy secret tag 0x" + tag.ToString("x2", CultureInfo.InvariantCulture);
		}
		return null;
	}

	private static byte[]? DecodeBytes(string? raw)
	{
		string text = (raw ?? string.Empty).Trim();
		if (text.StartsWith("proxy_secret=", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring("proxy_secret=".Length);
		}
		if (text.Length > 0 && text[0] == '#')
		{
			text = text.Substring(1);
		}
		if (IsHex(text) && text.Length >= 32 && text.Length <= 70)
		{
			try
			{
				return Convert.FromHexString(text);
			}
			catch
			{
				return null;
			}
		}
		try
		{
			return Base64UrlDecode(text);
		}
		catch
		{
			return null;
		}
	}

	private static bool IsHex(string s)
	{
		if (s.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if ((c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] Base64UrlDecode(string s)
	{
		string text = s.Replace('-', '+').Replace('_', '/');
		int num = (4 - text.Length % 4) % 4;
		if (num == 3)
		{
			throw new FormatException();
		}
		return Convert.FromBase64String(text.PadRight(text.Length + num, '='));
	}
}

// obfs2 ("proxy_secret") transport stream. Handshake: a constrained 64-byte random
// init, the padded-intermediate tag at [56,60) and the target port as int16-LE at
// [60,62); the first 56 bytes go out raw, the last 8 through the send keystream
// (so payload traffic continues the AES-256-CTR stream 64 bytes in). Receive uses
// the reversed-init keystream from offset 0. The proxy deobfuscates and relays the
// raw TCP to its Telegram endpoint, TLS then runs end-to-end on top of this stream.
internal sealed class MtProtoStream : Stream
{
	private readonly Stream _inner;

	private readonly AesCtr _send;

	private readonly AesCtr _recv;

	private MtProtoStream(Stream inner, byte[] init, string secret)
	{
		_inner = inner;
		byte[] sendKey = new byte[32];
		byte[] sendIv = new byte[16];
		Array.Copy(init, 8, sendKey, 0, 32);
		Array.Copy(init, 40, sendIv, 0, 16);
		FixKey(sendKey, secret);
		_send = new AesCtr(sendKey, sendIv);
		byte[] recvKey = new byte[32];
		byte[] recvIv = new byte[16];
		for (int i = 0; i < 32; i++)
		{
			recvKey[i] = init[55 - i];
		}
		for (int i = 0; i < 16; i++)
		{
			recvIv[i] = init[23 - i];
		}
		FixKey(recvKey, secret);
		_recv = new AesCtr(recvKey, recvIv);
	}

	public static async Task<MtProtoStream> EstablishAsync(Stream inner, string secret, int targetPort, CancellationToken ct)
	{
		byte[] init = GenerateInit(targetPort);
		MtProtoStream stream = new MtProtoStream(inner, init, secret);
		byte[] encrypted = (byte[])init.Clone();
		stream._send.Xor(encrypted);
		byte[] header = new byte[64];
		Array.Copy(init, 0, header, 0, 56);
		Array.Copy(encrypted, 56, header, 56, 8);
		await inner.WriteAsync(header, ct).ConfigureAwait(continueOnCapturedContext: false);
		await inner.FlushAsync(ct).ConfigureAwait(continueOnCapturedContext: false);
		// the send keystream is now exactly 64 bytes in (the raw first 56 bytes
		// of the header were not encrypted, the CTR stream simply consumes the
		// 64-byte block - identical to the reference client/server pairing)
		return stream;
	}

	private static byte[] GenerateInit(int targetPort)
	{
		byte[] init = new byte[64];
		for (int attempt = 0; attempt < 100000; attempt++)
		{
			RandomNumberGenerator.Fill(init);
			if (init[0] == 0xef)
			{
				continue;
			}
			uint first = (uint)(init[0] | (init[1] << 8) | (init[2] << 16) | (init[3] << 24));
			if (first == 0x44414548 || first == 0x54534f50 || first == 0x20544547 || first == 0x4954504f
				|| first == 0xdddddddd || first == 0xeeeeeeee || first == 0x02010316 || first == 0x44433322 || first == 0x00564950)
			{
				continue;
			}
			if (first >= 0xdddddd00 && first <= 0xdddddd20)
			{
				continue;
			}
			uint second = (uint)(init[4] | (init[5] << 8) | (init[6] << 16) | (init[7] << 24));
			if (second == 0)
			{
				continue;
			}
			// padded-intermediate tag + target port (int16 little-endian), the
			// specially encoded destination from the MTProxy transport spec
			init[56] = 0xdd;
			init[57] = 0xdd;
			init[58] = 0xdd;
			init[59] = 0xdd;
			short value = (short)((targetPort >= 1 && targetPort <= 65535) ? targetPort : 443);
			init[60] = (byte)(value & 0xFF);
			init[61] = (byte)((value >> 8) & 0xFF);
			return init;
		}
		throw new InvalidOperationException("mtproxy init");
	}

	private static void FixKey(byte[] keyMaterial, string secret)
	{
		string text = (secret ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return;
		}
		byte[]? core = MtProtoSecret.Decode(text, out var _, out var _);
		if (core == null)
		{
			throw new NotSupportedException("invalid mtproxy secret");
		}
		SHA256.HashData(Concat(keyMaterial, core), keyMaterial);
	}

	private static byte[] Concat(byte[] a, byte[] b)
	{
		byte[] array = new byte[a.Length + b.Length];
		Array.Copy(a, 0, array, 0, a.Length);
		Array.Copy(b, 0, array, a.Length, b.Length);
		return array;
	}

	public override bool CanRead => _inner.CanRead;

	public override bool CanWrite => _inner.CanWrite;

	public override bool CanSeek => false;

	public override bool CanTimeout => _inner.CanTimeout;

	public override long Length => throw new NotSupportedException();

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override void Flush()
	{
		_inner.Flush();
	}

	public override Task FlushAsync(CancellationToken cancellationToken)
	{
		return _inner.FlushAsync(cancellationToken);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = _inner.Read(buffer, offset, count);
		if (num > 0)
		{
			_recv.Xor(buffer.AsSpan(offset, num));
		}
		return num;
	}

	public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		int num = await _inner.ReadAsync(buffer, offset, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (num > 0)
		{
			_recv.Xor(buffer.AsSpan(offset, num));
		}
		return num;
	}

	public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		int num = await _inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (num > 0)
		{
			_recv.Xor(buffer.Span.Slice(0, num));
		}
		return num;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		byte[] array = new byte[count];
		Array.Copy(buffer, offset, array, 0, count);
		_send.Xor(array);
		_inner.Write(array, 0, count);
	}

	public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		byte[] array = new byte[count];
		Array.Copy(buffer, offset, array, 0, count);
		_send.Xor(array);
		await _inner.WriteAsync(array, 0, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
	{
		byte[] array = buffer.ToArray();
		_send.Xor(array);
		await _inner.WriteAsync(array, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_inner.Dispose();
		}
		base.Dispose(disposing);
	}
}

// Minimal AES-256-CTR keystream generator (big-endian 128-bit counter; the BCL
// exposes no CTR mode, so each block is AES-ECB(counter) XORed over the payload).
internal sealed class AesCtr
{
	private readonly Aes _aes;

	private readonly byte[] _counter = new byte[16];

	private readonly byte[] _block = new byte[16];

	private int _pos = 16;

	public AesCtr(byte[] key, byte[] iv)
	{
		_aes = Aes.Create();
		_aes.KeySize = 256;
		_aes.Key = key;
		_aes.Mode = CipherMode.ECB;
		_aes.Padding = PaddingMode.None;
		Array.Copy(iv, 0, _counter, 0, 16);
	}

	public void Xor(Span<byte> data)
	{
		for (int i = 0; i < data.Length; i++)
		{
			if (_pos >= 16)
			{
				_aes.EncryptEcb(_counter, _block, PaddingMode.None);
				Increment();
				_pos = 0;
			}
			data[i] ^= _block[_pos++];
		}
	}

	private void Increment()
	{
		for (int i = 15; i >= 0; i--)
		{
			byte b = (byte)(_counter[i] + 1);
			_counter[i] = b;
			if (b != 0)
			{
				break;
			}
		}
	}
}
