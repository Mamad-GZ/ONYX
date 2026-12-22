using System;
using System.Threading.Tasks;
using ONYX.Rgb;

namespace ONYX.App.Services.Lighting;

public sealed class NetworkHelperRgbLink : IRgbHelperLink
{
	private readonly NetworkHelperClient _client = new NetworkHelperClient();

	public Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease)
	{
		return _client.RgbStatusAsync(lease);
	}

	public Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease, TimeSpan budget)
	{
		return _client.RgbStatusAsync(lease, budget);
	}

	public Task<NetworkHelperClient.RgbReply> ApplyAsync(RgbSceneDto scene)
	{
		return _client.RgbApplyAsync(scene);
	}

	public Task<NetworkHelperClient.RgbReply> RescanAsync()
	{
		return _client.RgbRescanAsync();
	}

	public Task<NetworkHelperClient.RgbReply> RecoverAsync()
	{
		return _client.RgbRecoverAsync();
	}

	public Task<NetworkHelperClient.RgbReply> UsbRecoverAsync()
	{
		return _client.RgbUsbRecoverAsync();
	}

	public Task<NetworkHelperClient.RgbReply> RamRouteAsync(bool aura)
	{
		return _client.RgbRamRouteAsync(aura);
	}

	public Task<NetworkHelperClient.RgbReply> RamConsentAsync(bool on)
	{
		return _client.RgbRamConsentAsync(on);
	}

	public Task<NetworkHelperClient.RgbReply> ConflictCloseAsync(int closeId)
	{
		return _client.RgbConflictCloseAsync(closeId);
	}

	public Task<NetworkHelperClient.RgbReply> LifecycleAsync(int value, RgbLeaseDto? lease, TimeSpan? budget = null)
	{
		return _client.RgbLifecycleAsync(value, lease, budget);
	}

	public Task<NetworkHelperClient.RgbReply> ConflictBlockAsync(bool on)
	{
		return _client.RgbConflictBlockAsync(on);
	}
}
