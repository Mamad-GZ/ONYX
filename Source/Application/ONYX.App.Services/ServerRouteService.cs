using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class ServerRouteService
{
	public readonly record struct ProbeResult(string Route, bool Ok, long Ms, string Note)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMw());
			builder.Append((object?)Route);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMX());
			builder.Append(Ms.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			return true;
		}
	}

	private static readonly Lazy<RefreshableSystemProxy> SystemResolver = new Lazy<RefreshableSystemProxy>(() => new RefreshableSystemProxy(WebRequest.GetSystemWebProxy()));

	private static readonly ConcurrentDictionary<string, DiagnosticStateGate<string>> FailureSummaries = new ConcurrentDictionary<string, DiagnosticStateGate<string>>(StringComparer.OrdinalIgnoreCase);

	public const string Direct = "direct";

	public const string SystemProxy = "system";

	private static readonly int[] KnownProxyPorts = new int[19]
	{
		1080, 1081, 1087, 2080, 2081, 2801, 7890, 7891, 7897, 8080,
		8086, 8118, 9050, 10808, 10809, 10810, 12334, 12335, 20172
	};

	private static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(6.0);

	private static readonly TimeSpan SearchCooldown = TimeSpan.FromSeconds(20.0);

	private static readonly ConcurrentDictionary<string, HttpClient> Clients = new ConcurrentDictionary<string, HttpClient>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, HttpClient> DownloadClients = new ConcurrentDictionary<string, HttpClient>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, SemaphoreSlim> SearchGates = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, string> Routes = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, DateTime> LastSearchUtc = new ConcurrentDictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, bool> Exhausted = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private static bool _loaded;

	private static readonly IdnMapping Idn = new IdnMapping();

	private static string RouteFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZv());

	internal static void RefreshSystemProxy(string host)
	{
		try
		{
			SystemResolver.Value.Replace(WebRequest.GetSystemWebProxy());
		}
		catch
		{
		}
		LastSearchUtc.TryRemove(NormalizeKey(host), out var _);
	}

	private static SemaphoreSlim GateFor(string host)
	{
		return SearchGates.GetOrAdd(host, (string _) => new SemaphoreSlim(1, 1));
	}

	public static string CurrentFor(string host)
	{
		EnsureLoaded();
		if (!Routes.TryGetValue(NormalizeKey(host), out var value))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu();
		}
		return value;
	}

	public static string CurrentFor(Uri endpoint)
	{
		return CurrentFor(endpoint.Host);
	}

	private static string NormalizeKey(string host)
	{
		string text = (host ?? string.Empty).TrimEnd('.');
		if (text.Length == 0)
		{
			return text;
		}
		try
		{
			return Idn.GetAscii(text);
		}
		catch
		{
			return text;
		}
	}

	private static void EnsureLoaded()
	{
		if (_loaded)
		{
			return;
		}
		_loaded = true;
		foreach (var (text3, text4) in LoadSaved())
		{
			Routes[text3] = text4;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMc() + Describe(text4) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMD() + text3);
		}
	}

	public static HttpClient ClientFor(string route)
	{
		return Clients.GetOrAdd(route, BuildClient);
	}

	public static HttpClient DownloadClientFor(string route)
	{
		return DownloadClients.GetOrAdd(route, BuildDownloadClient);
	}

	public static bool IsProxyRoute(string route)
	{
		return !string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsExplicitProxyRoute(string route)
	{
		if (!string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), StringComparison.OrdinalIgnoreCase))
		{
			return !string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool WasSearchExhausted(string host)
	{
		bool value;
		return Exhausted.TryGetValue(NormalizeKey(host), out value) && value;
	}

	public static string Describe(string route)
	{
		if (!(route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz()))
		{
			if (route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMd();
			}
			if (!Uri.TryCreate(route, UriKind.Absolute, out Uri result))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EME();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
			defaultInterpolatedStringHandler.AppendFormatted(result.Scheme);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMe());
			defaultInterpolatedStringHandler.AppendFormatted(result.Host);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
			defaultInterpolatedStringHandler.AppendFormatted(result.Port);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
	}

	public static async Task<string?> SearchAsync(Uri endpoint, string probeJson)
	{
		string host = NormalizeKey(endpoint.Host);
		SemaphoreSlim gate = GateFor(host);
		if (!(await gate.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return null;
		}
		try
		{
			if (LastSearchUtc.TryGetValue(host, out var value) && DateTime.UtcNow - value < SearchCooldown)
			{
				return null;
			}
			LastSearchUtc[host] = DateTime.UtcNow;
			List<List<string>> list = CandidateTiers(host);
			List<ProbeResult> failures = new List<ProbeResult>();
			string text = null;
			foreach (List<string> item in list)
			{
				text = await RaceAsync(item, endpoint, probeJson, failures).ConfigureAwait(continueOnCapturedContext: false);
				if (text != null)
				{
					break;
				}
			}
			Exhausted[host] = text == null;
			if (text == null)
			{
				string value2 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc(), failures.OrderBy<ProbeResult, string>((ProbeResult f) => f.Route, StringComparer.Ordinal).Select(delegate(ProbeResult f)
				{
					ProbeResult probeResult = f;
					string text3 = Describe(probeResult.Route);
					string text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU();
					probeResult = f;
					return text3 + text4 + probeResult.Note;
				}));
				if (FailureSummaries.GetOrAdd(host, (string _) => new DiagnosticStateGate<string>()).Changed(value2, Environment.TickCount64))
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmD() + host + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmd() + FailureSummary(failures));
				}
				return null;
			}
			FailureSummaries.TryRemove(host, out var _);
			string text2 = CurrentFor(host);
			if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmD());
				defaultInterpolatedStringHandler.AppendFormatted(host);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmE());
				defaultInterpolatedStringHandler.AppendFormatted(Describe(text2));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elv());
				defaultInterpolatedStringHandler.AppendFormatted(Describe(text));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			Routes[host] = text;
			SaveAll();
			return text;
		}
		finally
		{
			gate.Release();
		}
	}

	public static void NoteHostReachable(string host)
	{
		string key = NormalizeKey(host);
		if (!Exhausted.TryGetValue(key, out var value) || value)
		{
			Exhausted[key] = false;
			FailureSummaries.TryRemove(key, out var _);
		}
	}

	private static async Task<string?> RaceAsync(List<string> tier, Uri endpoint, string probeJson, List<ProbeResult> failures)
	{
		CancellationTokenSource cts = new CancellationTokenSource();
		try
		{
			Dictionary<Task<ProbeResult>, string> tasks = tier.ToDictionary((string route) => ProbeAsync(route, endpoint, probeJson, cts.Token), (string route) => route);
			List<Task<ProbeResult>> pending = new List<Task<ProbeResult>>(tasks.Keys);
			string winner = null;
			while (pending.Count > 0)
			{
				Task<ProbeResult> task = await Task.WhenAny(pending).ConfigureAwait(continueOnCapturedContext: false);
				pending.Remove(task);
				if (task.Status == TaskStatus.RanToCompletion && !task.Result.Ok)
				{
					failures.Add(task.Result);
				}
				if (task.Status == TaskStatus.RanToCompletion && task.Result.Ok)
				{
					winner = tasks[task];
					break;
				}
			}
			cts.Cancel();
			return winner;
		}
		finally
		{
			if (cts != null)
			{
				((IDisposable)cts).Dispose();
			}
		}
	}

	private static List<List<string>> CandidateTiers(string host)
	{
		try
		{
			return BuildCandidateTiers(CurrentFor(host), LocalProxyRoutes(IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()));
		}
		catch
		{
			return BuildCandidateTiers(CurrentFor(host), Array.Empty<string>());
		}
	}

	internal static List<List<string>> BuildCandidateTiers(string current, IEnumerable<string> local)
	{
		List<string> list = new string[3]
		{
			current,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu()
		}.Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
		List<string> list2 = local.Except<string>(list, StringComparer.OrdinalIgnoreCase).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToList();
		List<List<string>> list3 = new List<List<string>> { list };
		if (list2.Count > 0)
		{
			list3.Add(list2);
		}
		return list3;
	}

	internal static string[] LocalProxyRoutes(IEnumerable<IPEndPoint> listeners)
	{
		return (from e in listeners
			where KnownProxyPorts.Contains(e.Port) && (IPAddress.IsLoopback(e.Address) || e.Address.Equals(IPAddress.Any) || e.Address.Equals(IPAddress.IPv6Any))
			select new IPEndPoint(e.Address.Equals(IPAddress.Any) ? IPAddress.Loopback : (e.Address.Equals(IPAddress.IPv6Any) ? IPAddress.IPv6Loopback : e.Address), e.Port)).SelectMany(delegate(IPEndPoint e)
		{
			string[] array = new string[2];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMx());
			defaultInterpolatedStringHandler.AppendFormatted(e);
			array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMY());
			defaultInterpolatedStringHandler.AppendFormatted(e);
			array[1] = defaultInterpolatedStringHandler.ToStringAndClear();
			return array;
		}).Distinct<string>(StringComparer.OrdinalIgnoreCase).OrderBy<string, string>((string r) => r, StringComparer.Ordinal)
			.ToArray();
	}

	private static List<string> Candidates(string host)
	{
		return CandidateTiers(host).SelectMany((List<string> t) => t).ToList();
	}

	internal static string FailureSummary(IReadOnlyList<ProbeResult> failures)
	{
		string text = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS(), failures.Take(12).Select(delegate(ProbeResult f)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(Describe(f.Route));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz());
			defaultInterpolatedStringHandler2.AppendFormatted(f.Note);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler2.AppendFormatted(f.Ms);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSG());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}));
		string text2;
		if (failures.Count <= 12)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMF());
			defaultInterpolatedStringHandler.AppendFormatted(failures.Count - 12);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMf());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return text + text2;
	}

	internal static string FailureCategory(Exception error)
	{
		if (error is OperationCanceledException)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bsG();
		}
		for (Exception ex = error; ex != null; ex = ex.InnerException)
		{
			if (ex is SocketException ex2)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMG() + ex2.SocketErrorCode;
			}
			if (ex is AuthenticationException)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMg();
			}
		}
		if (!(error is HttpRequestException))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMH();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMh();
	}

	public static async Task<IReadOnlyList<ProbeResult>> DiagnoseAsync(Uri endpoint, string probeJson)
	{
		return await Task.WhenAll(from r in Candidates(NormalizeKey(endpoint.Host))
			select ProbeAsync(r, endpoint, probeJson, CancellationToken.None)).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task<ProbeResult> ProbeAsync(string route, Uri endpoint, string probeJson, CancellationToken ct)
	{
		long started = Environment.TickCount64;
		try
		{
			using StringContent content = new StringContent(probeJson, Encoding.UTF8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjL());
			using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
			cts.CancelAfter(ProbeTimeout);
			using HttpResponseMessage response = await ClientFor(route).PostAsync(endpoint, content, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			string text = await response.Content.ReadAsStringAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (string.IsNullOrWhiteSpace(text))
			{
				return new ProbeResult(route, Ok: false, Ms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMy());
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			JsonElement value = jsonDocument.RootElement;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (value.ValueKind == JsonValueKind.Object && (jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), out value) || jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My(), out value)))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMZ());
				defaultInterpolatedStringHandler.AppendFormatted(Describe(route));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMz());
				defaultInterpolatedStringHandler.AppendFormatted(endpoint.Host);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmA());
				defaultInterpolatedStringHandler.AppendFormatted((int)response.StatusCode);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				long ms = Ms();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gma());
				defaultInterpolatedStringHandler.AppendFormatted((int)response.StatusCode);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmB());
				return new ProbeResult(route, Ok: true, ms, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			long ms2 = Ms();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gma());
			defaultInterpolatedStringHandler.AppendFormatted((int)response.StatusCode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmb());
			return new ProbeResult(route, Ok: false, ms2, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (JsonException)
		{
			return new ProbeResult(route, Ok: false, Ms(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GmC());
		}
		catch (OperationCanceledException)
		{
			return new ProbeResult(route, Ok: false, Ms(), ct.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gmc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEM());
		}
		catch (Exception error)
		{
			return new ProbeResult(route, Ok: false, Ms(), FailureCategory(error));
		}
		long Ms()
		{
			return Environment.TickCount64 - started;
		}
	}

	public static void ResetClients(string? host = null)
	{
		try
		{
			SystemResolver.Value.Replace(WebRequest.GetSystemWebProxy());
		}
		catch
		{
		}
		ConcurrentDictionary<string, HttpClient>[] array = new ConcurrentDictionary<string, HttpClient>[2] { Clients, DownloadClients };
		foreach (ConcurrentDictionary<string, HttpClient> concurrentDictionary in array)
		{
			foreach (string item in concurrentDictionary.Keys.ToList())
			{
				if (concurrentDictionary.TryRemove(item, out var value))
				{
					value.Dispose();
				}
			}
		}
		if (string.IsNullOrEmpty(host))
		{
			LastSearchUtc.Clear();
		}
		else
		{
			LastSearchUtc.TryRemove(NormalizeKey(host), out var _);
		}
	}

	private static SocketsHttpHandler BuildHandler(string route)
	{
		SocketsHttpHandler socketsHttpHandler = new SocketsHttpHandler
		{
			PooledConnectionLifetime = TimeSpan.FromMinutes(2.0),
			AllowAutoRedirect = !ReleaseIdentity.Current.IsRegional
		};
		if (string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), StringComparison.OrdinalIgnoreCase))
		{
			socketsHttpHandler.UseProxy = false;
			socketsHttpHandler.Proxy = null;
		}
		else if (string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(), StringComparison.OrdinalIgnoreCase))
		{
			socketsHttpHandler.UseProxy = true;
			socketsHttpHandler.Proxy = SystemResolver.Value;
		}
		else
		{
			socketsHttpHandler.UseProxy = true;
			socketsHttpHandler.Proxy = new WebProxy(route);
		}
		return socketsHttpHandler;
	}

	private static HttpClient BuildClient(string route)
	{
		return new HttpClient(BuildHandler(route))
		{
			Timeout = TimeSpan.FromSeconds(20.0),
			DefaultRequestHeaders = { 
			{
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMI(),
				_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMi() + AppInfo.Version
			} }
		};
	}

	private static HttpClient BuildDownloadClient(string route)
	{
		SocketsHttpHandler socketsHttpHandler = BuildHandler(route);
		socketsHttpHandler.AutomaticDecompression = DecompressionMethods.None;
		HttpClient httpClient = new HttpClient(socketsHttpHandler);
		httpClient.Timeout = Timeout.InfiniteTimeSpan;
		httpClient.DefaultRequestHeaders.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMi() + AppInfo.Version);
		httpClient.DefaultRequestHeaders.AcceptEncoding.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIe());
		return httpClient;
	}

	private static IEnumerable<KeyValuePair<string, string>> LoadSaved()
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		try
		{
			if (!File.Exists(RouteFile))
			{
				return list;
			}
			string[] array = File.ReadAllLines(RouteFile);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0)
				{
					continue;
				}
				int num = text.IndexOf('=');
				if (num < 0)
				{
					if (IsValidRoute(text) && Uri.TryCreate(BuildConfig.DefaultAgentApiUrl, UriKind.Absolute, out Uri result))
					{
						list.Add(new KeyValuePair<string, string>(NormalizeKey(result.Host), text));
					}
					continue;
				}
				string text2 = NormalizeKey(text.Substring(0, num).Trim());
				string text3 = text;
				int num2 = num + 1;
				string text4 = text3.Substring(num2, text3.Length - num2).Trim();
				if (text2.Length > 0 && IsValidRoute(text4))
				{
					list.Add(new KeyValuePair<string, string>(text2, text4));
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static void SaveAll()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(RouteFile);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			IOrderedEnumerable<string> contents = Routes.Select((KeyValuePair<string, string> kv) => kv.Key + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + kv.Value).OrderBy<string, string>((string s) => s, StringComparer.Ordinal);
			File.WriteAllLines(RouteFile, contents);
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMJ(), ex);
		}
	}

	private static bool IsValidRoute(string route)
	{
		if (string.IsNullOrWhiteSpace(route))
		{
			return false;
		}
		if (string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(route, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvu(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (!Uri.TryCreate(route, UriKind.Absolute, out Uri result))
		{
			return false;
		}
		string scheme = result.Scheme;
		if (!(scheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMj()) && !(scheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMK()) && !(scheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EMk()) && !(scheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EML()))
		{
			return false;
		}
		if (IPAddress.TryParse(result.Host, out IPAddress address))
		{
			return IPAddress.IsLoopback(address);
		}
		return false;
	}
}
