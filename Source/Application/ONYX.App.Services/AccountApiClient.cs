using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AccountApiClient : ServerApiClient
{
	private readonly PingControlTransport _pingControl = new PingControlTransport();

	private const int MaxStatRows = 40;

	private const int MaxStatImp = 200;

	private const int MaxStatClk = 20;

	internal string PingControlEvidence
	{
		get
		{
			if (base.Role != ApiRole.Account || !PingControlTransport.LiveIranAccount)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frm();
			}
			return _pingControl.Evidence;
		}
	}

	public Task<ApiResult<AccountHubResponse>> AccountHubAsync(AccountHubRequest request)
	{
		return PostAsync<AccountHubResponse>(request);
	}

	internal Task<bool> PreparePingControlAsync(string peer)
	{
		if (base.Role != ApiRole.Account || !PingControlTransport.LiveIranAccount)
		{
			return Task.FromResult(result: true);
		}
		return _pingControl.PrepareAsync(peer);
	}

	internal bool RememberPingInterface(string? id)
	{
		return _pingControl.RememberOwnedInterface(id);
	}

	public Task<ApiResult<PingApiResponse>> PingAsync(PingApiRequest request)
	{
		if (ReleaseIdentity.Current.Edition != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc())
		{
			return Task.FromResult(ApiResult<PingApiResponse>.Fail(ApiFailKind.NotConfigured));
		}
		if (base.Role != ApiRole.Account || !PingControlTransport.LiveIranAccount || !PingControlTransport.Critical(request.Action))
		{
			return PostAsync<PingApiResponse>(request);
		}
		return _pingControl.SendAsync(request);
	}

	public AccountApiClient()
		: base(() => ServerEndpointService.CurrentUrl(ApiRole.Account), ApiRole.Account, new ApiBreaker(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()))
	{
	}

	public AccountApiClient(string url)
		: base(url)
	{
	}

	public async Task<ApiResult<AccountHeartbeatResponse>> AccountHeartbeatAsync(HeartbeatRequest r, DeviceFingerprintPayload? fingerprint = null, string? recipeSource = null, string? engineGeneration = null, string? shadowVerdict = null)
	{
		BannerStore.PendingStats pending = TrimToServerLimits(BannerStore.Take());
		string primaryPciId = GpuInfo.PrimaryPciId;
		AccountHeartbeatRequest payload = new AccountHeartbeatRequest(r.Action, r.DeviceUuid, r.DeviceToken, r.AppVersion, recipeSource, engineGeneration, shadowVerdict, pending.Stats, pending.Slots, pending.Lost, fingerprint, (primaryPciId.Length > 0) ? primaryPciId : null, string.IsNullOrWhiteSpace(GpuInfo.PrimaryDescription) ? null : GpuInfo.PrimaryDescription, ClientTelemetryCapture.TryCapture(InstallationIdentity.Current.IsGlobal));
		ApiResult<AccountHeartbeatResponse> apiResult = await PostAsync<AccountHeartbeatResponse>(payload);
		if (apiResult != null && apiResult.TransportOk)
		{
			AccountHeartbeatResponse data = apiResult.Data;
			if (data != null && data.Ok && apiResult.Data.BannerStatsOk.GetValueOrDefault(1) != 0)
			{
				BannerStore.Ack(pending);
			}
		}
		return apiResult;
	}

	public Task<ApiResult<SessionReportResponse>> SessionReportAsync(SessionReportRequest request)
	{
		return PostAsync<SessionReportResponse>(request);
	}

	public Task<ApiResult<AccountTelegramResponse>> TelegramLinkAsync(AccountTelegramLinkRequest request)
	{
		return PostAsync<AccountTelegramResponse>(request);
	}

	public Task<ApiResult<AccountTelegramResponse>> TelegramUnlinkAsync(AccountTelegramUnlinkRequest request)
	{
		return PostAsync<AccountTelegramResponse>(request);
	}

	public Task<ApiResult<SessionSummaryResponse>> SessionSummaryAsync(SessionSummaryRequest request)
	{
		return PostAsync<SessionSummaryResponse>(request);
	}

	public Task<ApiResult<SessionListResponse>> SessionListAsync(SessionListRequest request)
	{
		return PostAsync<SessionListResponse>(request);
	}

	public Task<ApiResult<SessionDeleteResponse>> SessionDeleteAsync(SessionDeleteRequest request)
	{
		return PostAsync<SessionDeleteResponse>(request);
	}

	private static BannerStore.PendingStats TrimToServerLimits(BannerStore.PendingStats pending)
	{
		List<BannerStatDto> stats = pending.Stats;
		if (stats.Count == 0)
		{
			return pending;
		}
		List<BannerStatDto> list = new List<BannerStatDto>(Math.Min(stats.Count, 40));
		foreach (BannerStatDto item in stats)
		{
			if (list.Count >= 40)
			{
				break;
			}
			int num = Math.Clamp(item.Imp, 0, 200);
			int num2 = Math.Clamp(item.Clk, 0, 20);
			if (num != 0 || num2 != 0)
			{
				list.Add(new BannerStatDto(item.Id, num, num2));
			}
		}
		return new BannerStore.PendingStats(list, pending.Slots, pending.Lost);
	}

}
