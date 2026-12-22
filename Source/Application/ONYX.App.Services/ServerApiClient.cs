using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public class ServerApiClient
{
	private static readonly JsonSerializerOptions SerializeOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		DefaultIgnoreCondition = JsonIgnoreCondition.Never
	};

	private static readonly JsonSerializerOptions DeserializeOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true
	};

	private readonly Func<string> _url;

	private readonly LocalRouteRecovery _localRouteRecovery = new LocalRouteRecovery(LocalRouteRecovery.ReadFingerprint);

	private static readonly ConcurrentDictionary<string, int> HostFailures = new ConcurrentDictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private const int ProxyRefreshAfterFailures = 4;

	private static readonly bool VendorBackendsEnabled = false;

	private string RouteProbeJson
	{
		get
		{
			if (Role != ApiRole.Account)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZT();
			}
			return ReleaseIdentity.Current.AccountRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZT(), AppInfo.Version);
		}
	}

	public ApiRole Role { get; }

	public ApiBreaker? Breaker { get; }

	public event Action? LocalRouteChanged;

	public ServerApiClient(string url)
	{
		string fixedUrl = url ?? string.Empty;
		_url = () => fixedUrl;
		Role = ApiRole.None;
	}

	protected ServerApiClient(Func<string> urlProvider, ApiRole role, ApiBreaker? breaker = null)
	{
		_url = urlProvider;
		Role = role;
		Breaker = breaker;
	}

	private static void NoteFailureAndMaybeRefreshProxy(Uri uri)
	{
		string text = uri.IdnHost.TrimEnd('.');
		int num = HostFailures.AddOrUpdate(text, 1, (string _, int old) => old + 1);
		if (num != 4)
		{
			return;
		}
		try
		{
			ServerRouteService.ResetClients(text);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(72, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eld());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElE());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ele());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElF());
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elf(), ex);
		}
	}

	private static void NoteHostSuccess(Uri uri)
	{
		HostFailures[uri.IdnHost.TrimEnd('.')] = 0;
		ServerRouteService.NoteHostReachable(uri.IdnHost.TrimEnd('.'));
	}

	private static string ActionOf(object payload)
	{
		if (payload is IHasAction { Action: { Length: >0 } } hasAction)
		{
			return hasAction.Action;
		}
		return payload.GetType().Name;
	}

	private static string? ProxyEndpointFor(Uri uri)
	{
		try
		{
			Uri proxy = WebRequest.GetSystemWebProxy().GetProxy(uri);
			object obj;
			if ((object)proxy == null || !(proxy.AbsoluteUri != uri.AbsoluteUri))
			{
				obj = null;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(proxy.Host);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(proxy.Port);
				obj = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return (string)obj;
		}
		catch
		{
			return null;
		}
	}

	public Task<ApiResult<PairResponse>> PairAsync(PairRequest request)
	{
		return PostAsync<PairResponse>(request);
	}

	public Task<ApiResult<AccountLoginStartResponse>> AccountLoginStartAsync(AccountLoginStartRequest r)
	{
		return PostAsync<AccountLoginStartResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountLoginPasswordAsync(AccountLoginPasswordRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountLoginVerifyAsync(AccountLoginVerifyRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountSignupNameAsync(AccountSignupNameRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountSignupMethodAsync(AccountSignupMethodRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountSignupPasswordAsync(AccountSignupPasswordRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<AccountStateResponse>> AccountTokenRefreshAsync(AccountTokenRefreshRequest r)
	{
		return PostAsync<AccountStateResponse>(r);
	}

	public Task<ApiResult<ClaimStartResponse>> ClaimStartAsync(ClaimStartRequest request)
	{
		return PostAsync<ClaimStartResponse>(request);
	}

	public Task<ApiResult<ClaimStatusResponse>> ClaimStatusAsync(ClaimCodeRequest request)
	{
		return PostAsync<ClaimStatusResponse>(request);
	}

	public Task<ApiResult<ClaimConfirmResponse>> ClaimConfirmAsync(ClaimCodeRequest request)
	{
		return PostAsync<ClaimConfirmResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> ClaimRejectAsync(ClaimCodeRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> SubmitSpecsAsync(SubmitSpecsRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<HeartbeatResponse>> HeartbeatAsync(HeartbeatRequest request)
	{
		return PostAsync<HeartbeatResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> HealthEventAsync(HealthEventRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> RevokeAsync(RevokeRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> BugReportAsync(BugReportRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> LogReportAsync(LogReportRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> FeatureReportAsync(FeatureReportRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<TuneRecipeResponse>> TuneRecipeAsync(TuneRecipeRequest request)
	{
		return PostAsync<TuneRecipeResponse>(request);
	}

	public Task<ApiResult<ReplayInitResponse>> ReplayInitAsync(ReplayInitRequest request)
	{
		return PostAsync<ReplayInitResponse>(request);
	}

	public Task<ApiResult<ReplayChunkResponse>> ReplayChunkAsync(ReplayChunkRequest request)
	{
		return PostAsync<ReplayChunkResponse>(request);
	}

	public Task<ApiResult<ReplayChunkResponse>> ReplayStatusAsync(ReplayStatusRequest request)
	{
		return PostAsync<ReplayChunkResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> ReplayFinishAsync(ReplayFinishRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	public Task<ApiResult<AgentTickResponse>> AgentTickAsync(AgentTickRequest request)
	{
		return PostAsync<AgentTickResponse>(request);
	}

	public Task<ApiResult<PowerPollResponse>> PowerPollAsync(PowerPollRequest request)
	{
		return PostAsync<PowerPollResponse>(request);
	}

	public Task<ApiResult<SimpleResponse>> PowerAckAsync(PowerAckRequest request)
	{
		return PostAsync<SimpleResponse>(request);
	}

	protected async Task<ApiResult<T>> PostAsync<T>(object payload) where T : class
	{
		if (!VendorBackendsEnabled)
		{
			return ApiResult<T>.Fail(ApiFailKind.NotConfigured);
		}
		string action = ActionOf(payload);
		string text = _url();
		if (ReleaseIdentity.Current.IsRegional && Role != 0 && !ReleaseIdentity.Current.AllowsEndpoint(Role == ApiRole.Account, text))
		{
			return ApiResult<T>.Fail(ApiFailKind.NotConfigured);
		}
		if (string.IsNullOrWhiteSpace(text) || !Uri.TryCreate(text, UriKind.Absolute, out Uri uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			return ApiResult<T>.Fail(ApiFailKind.NotConfigured);
		}
		bool flag = Role == ApiRole.Agent && action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsB();
		if (flag)
		{
			LocalRouteRecovery localRouteRecovery = _localRouteRecovery;
			ApiBreaker breaker = Breaker;
			flag = await localRouteRecovery.CheckAsync(breaker != null && breaker.Failures > 0).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (flag)
		{
			ServerRouteService.RefreshSystemProxy(uri.Host);
			Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sR());
			try
			{
				this.LocalRouteChanged?.Invoke();
			}
			catch
			{
			}
		}
		if (Breaker != null && !Breaker.Allow(action))
		{
			return ApiResult<T>.Fail(ApiFailKind.NoRoute, uri.Host);
		}
		string json = JsonSerializer.Serialize(payload, payload.GetType(), SerializeOptions);
		if (Role == ApiRole.Account)
		{
			if (!InstallationIdentity.Current.IsGlobal && JsonNode.Parse(json) is JsonObject jsonObject)
			{
				jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENT()] = 3;
				json = jsonObject.ToJsonString();
			}
			json = ReleaseIdentity.Current.AccountRequest(json, AppInfo.Version);
		}
		string proxyEp = ProxyEndpointFor(uri);
		string hostKey = uri.IdnHost.TrimEnd('.');
		string text2 = ServerRouteService.CurrentFor(uri);
		var (r, flag2) = await SendOnceAsync<T>(SendClient(text2, action), uri, json, action, ServerRouteService.IsProxyRoute(text2), text2, proxyEp).ConfigureAwait(continueOnCapturedContext: false);
		if (r.TransportOk)
		{
			NoteHostSuccess(uri);
			Breaker?.NoteSuccess();
			ServerEndpointService.NoteReachedOurServer(Role);
			return r;
		}
		Breaker?.NoteFailure();
		if ((uint)r.FailKind <= 1u)
		{
			NoteFailureAndMaybeRefreshProxy(uri);
			return r;
		}
		if (flag2)
		{
			NoteFailureAndMaybeRefreshProxy(uri);
			ServerEndpointService.NoteNotOurServer(Role, hostKey);
			await ServerRouteService.SearchAsync(uri, RouteProbeJson).ConfigureAwait(continueOnCapturedContext: false);
			return r;
		}
		string text3 = await ServerRouteService.SearchAsync(uri, RouteProbeJson).ConfigureAwait(continueOnCapturedContext: false);
		if (text3 == null)
		{
			NoteFailureAndMaybeRefreshProxy(uri);
			ServerEndpointService.NoteTransportFailure(Role, hostKey, r.FailKind);
			return ServerRouteService.WasSearchExhausted(hostKey) ? ApiResult<T>.Fail(ApiFailKind.NoRoute) : r;
		}
		if (r.FailKind == ApiFailKind.Timeout)
		{
			NoteFailureAndMaybeRefreshProxy(uri);
			return r;
		}
		var (apiResult, flag3) = await SendOnceAsync<T>(SendClient(text3, action), uri, json, action, ServerRouteService.IsProxyRoute(text3), text3, proxyEp).ConfigureAwait(continueOnCapturedContext: false);
		if (apiResult.TransportOk)
		{
			NoteHostSuccess(uri);
			Breaker?.NoteSuccess();
			ServerEndpointService.NoteReachedOurServer(Role);
			return apiResult;
		}
		Breaker?.NoteFailure();
		NoteFailureAndMaybeRefreshProxy(uri);
		if (flag3)
		{
			ServerEndpointService.NoteNotOurServer(Role, hostKey);
		}
		else
		{
			ServerEndpointService.NoteTransportFailure(Role, hostKey, apiResult.FailKind);
		}
		return apiResult;
	}

	internal static string FailureHeadline(string action, ApiFailKind kind, string host, string route)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
		defaultInterpolatedStringHandler.AppendFormatted(action);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElG());
		defaultInterpolatedStringHandler.AppendFormatted(kind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Elg());
		defaultInterpolatedStringHandler.AppendFormatted(host);
		defaultInterpolatedStringHandler.AppendFormatted(route);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static HttpClient SendClient(string route, string action)
	{
		if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eli()) && !(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ElJ()))
		{
			return ServerRouteService.ClientFor(route);
		}
		return ServerRouteService.DownloadClientFor(route);
	}

	private static async Task<(ApiResult<T> Result, bool NotOurEnvelope)> SendOnceAsync<T>(HttpClient client, Uri uri, string json, string action, bool viaProxy, string routeId, string? proxyEp) where T : class
	{
		bool sensitive = action.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMN(), StringComparison.Ordinal) || action.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMn(), StringComparison.Ordinal) || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm();
		string route = (sensitive ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMO() + (viaProxy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Enq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz())) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMO() + ServerRouteService.Describe(routeId)));
		try
		{
			using StringContent content = new StringContent(json, Encoding.UTF8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GjL());
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, uri)
			{
				Content = content
			};
			if (ReleaseIdentity.Current.RequestLanguage(UiLang.Code) == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN())
			{
				request.Headers.AcceptLanguage.ParseAdd(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
			}
			using CancellationTokenSource deadline = new CancellationTokenSource(TimeSpan.FromMinutes(5.0));
			using HttpResponseMessage response = await client.SendAsync(request, deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
			int status = (int)response.StatusCode;
			string text = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (string.IsNullOrWhiteSpace(text))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
				defaultInterpolatedStringHandler.AppendFormatted(action);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMo());
				defaultInterpolatedStringHandler.AppendFormatted(status);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMP());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMp());
				defaultInterpolatedStringHandler.AppendFormatted(uri.Host);
				defaultInterpolatedStringHandler.AppendFormatted(route);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Error(defaultInterpolatedStringHandler.ToStringAndClear());
				return (Result: ApiResult<T>.Fail(ApiFailKind.BadResponse, status.ToString(), status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPE()), NotOurEnvelope: true);
			}
			bool flag = false;
			T val;
			try
			{
				if (sensitive)
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(text);
					flag = true;
					JsonElement value = default(JsonElement);
					bool flag2 = jsonDocument.RootElement.ValueKind != JsonValueKind.Object || !jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), out value);
					if (!flag2)
					{
						flag2 = (int)(value.ValueKind - 5) > 1;
					}
					if (flag2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(44, 4);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
						defaultInterpolatedStringHandler2.AppendFormatted(action);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMQ());
						defaultInterpolatedStringHandler2.AppendFormatted(status);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMq());
						defaultInterpolatedStringHandler2.AppendFormatted(uri.Host);
						defaultInterpolatedStringHandler2.AppendFormatted(route);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						LogService.Error(defaultInterpolatedStringHandler2.ToStringAndClear());
						return (Result: ApiResult<T>.Fail(ApiFailKind.BadResponse, status.ToString(), status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF()), NotOurEnvelope: true);
					}
				}
				val = JsonSerializer.Deserialize<T>(text, DeserializeOptions);
			}
			catch (JsonException ex)
			{
				string text2 = ((sensitive && flag) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPe());
				if (sensitive)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(42, 6);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
					defaultInterpolatedStringHandler3.AppendFormatted(action);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMQ());
					defaultInterpolatedStringHandler3.AppendFormatted(status);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
					defaultInterpolatedStringHandler3.AppendFormatted(text2);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMR());
					defaultInterpolatedStringHandler3.AppendFormatted(text.Length);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMr());
					defaultInterpolatedStringHandler3.AppendFormatted(uri.Host);
					defaultInterpolatedStringHandler3.AppendFormatted(route);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Error(defaultInterpolatedStringHandler3.ToStringAndClear());
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(84, 6);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
					defaultInterpolatedStringHandler4.AppendFormatted(action);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMo());
					defaultInterpolatedStringHandler4.AppendFormatted(status);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMS());
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMp());
					defaultInterpolatedStringHandler4.AppendFormatted(uri.Host);
					defaultInterpolatedStringHandler4.AppendFormatted(route);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMs());
					defaultInterpolatedStringHandler4.AppendFormatted(Head(text));
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg());
					defaultInterpolatedStringHandler4.AppendFormatted(ex.Message);
					LogService.Error(defaultInterpolatedStringHandler4.ToStringAndClear());
				}
				return (Result: ApiResult<T>.Fail(ApiFailKind.BadResponse, status.ToString(), status, text2), NotOurEnvelope: true);
			}
			if (val == null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(77, 5);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dzE());
				defaultInterpolatedStringHandler5.AppendFormatted(action);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMo());
				defaultInterpolatedStringHandler5.AppendFormatted(status);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMT());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMt());
				defaultInterpolatedStringHandler5.AppendFormatted(typeof(T).Name);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMr());
				defaultInterpolatedStringHandler5.AppendFormatted(uri.Host);
				defaultInterpolatedStringHandler5.AppendFormatted(route);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Error(defaultInterpolatedStringHandler5.ToStringAndClear());
				return (Result: ApiResult<T>.Fail(ApiFailKind.BadResponse, status.ToString(), status, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPF()), NotOurEnvelope: true);
			}
			return (Result: ApiResult<T>.Success(val, status), NotOurEnvelope: false);
		}
		catch (Exception ex2)
		{
			ApiFailKind apiFailKind = Classify(ex2, viaProxy);
			if (sensitive)
			{
				LogService.Error(FailureHeadline(action, apiFailKind, uri.Host, route) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMU() + ex2.GetType().Name);
			}
			else
			{
				LogService.Error(FailureHeadline(action, apiFailKind, uri.Host, route), ex2);
			}
			string detail = ((apiFailKind == ApiFailKind.Proxy) ? (ServerRouteService.IsExplicitProxyRoute(routeId) ? routeId : proxyEp) : uri.Host);
			return (Result: ApiResult<T>.Fail(apiFailKind, detail), NotOurEnvelope: apiFailKind == ApiFailKind.BadResponse);
		}
	}

	private static string Head(string body)
	{
		string text = body.Trim().Replace('\r', ' ').Replace('\n', ' ');
		if (text.Length > 120)
		{
			return text.Substring(0, 120) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BDv();
		}
		return text;
	}

	private static ApiFailKind Classify(Exception ex, bool viaProxy)
	{
		Exception ex2 = ex;
		while (ex2 != null)
		{
			if (!(ex2 is TaskCanceledException) && !(ex2 is TimeoutException))
			{
				if (!(ex2 is AuthenticationException))
				{
					if (!(ex2 is JsonException))
					{
						if (ex2 is SocketException { SocketErrorCode: var socketErrorCode })
						{
							if ((uint)(socketErrorCode - 11001) <= 1u || socketErrorCode == SocketError.NoData)
							{
								return ApiFailKind.Dns;
							}
							if (!viaProxy)
							{
								return ApiFailKind.Network;
							}
							return ApiFailKind.Proxy;
						}
						if (ex2 is HttpRequestException { HttpRequestError: var httpRequestError })
						{
							switch (httpRequestError)
							{
							case HttpRequestError.NameResolutionError:
								return ApiFailKind.Dns;
							case HttpRequestError.ProxyTunnelError:
								return ApiFailKind.Proxy;
							case HttpRequestError.ConnectionError:
								if (!viaProxy)
								{
									return ApiFailKind.Network;
								}
								return ApiFailKind.Proxy;
							case HttpRequestError.SecureConnectionError:
								if (!HasInner<AuthenticationException>(ex2))
								{
									return ApiFailKind.TlsBlocked;
								}
								return ApiFailKind.Tls;
							}
						}
						ex2 = ex2.InnerException;
						continue;
					}
					return ApiFailKind.BadResponse;
				}
				return ApiFailKind.Tls;
			}
			return ApiFailKind.Timeout;
		}
		return ApiFailKind.Unknown;
	}

	private static bool HasInner<TEx>(Exception ex) where TEx : Exception
	{
		for (Exception ex2 = ex; ex2 != null; ex2 = ex2.InnerException)
		{
			if (ex2 is TEx)
			{
				return true;
			}
		}
		return false;
	}
}
