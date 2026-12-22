using System;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public interface IRgbHelperLink
{
	Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease);

	Task<NetworkHelperClient.RgbReply> StatusAsync(RgbLeaseDto? lease, TimeSpan budget)
	{
		return StatusAsync(lease);
	}

	Task<NetworkHelperClient.RgbReply> ApplyAsync(RgbSceneDto scene);

	Task<NetworkHelperClient.RgbReply> RescanAsync();

	Task<NetworkHelperClient.RgbReply> UsbRecoverAsync()
	{
		return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null));
	}

	Task<NetworkHelperClient.RgbReply> RecoverAsync()
	{
		return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null));
	}

	Task<NetworkHelperClient.RgbReply> RamConsentAsync(bool on);

	Task<NetworkHelperClient.RgbReply> RamRouteAsync(bool aura)
	{
		return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null));
	}

	Task<NetworkHelperClient.RgbReply> ConflictCloseAsync(int closeId);

	Task<NetworkHelperClient.RgbReply> LifecycleAsync(int value, RgbLeaseDto? lease, TimeSpan? budget = null)
	{
		return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: true, Ok: false, OldHelper: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), null, null));
	}

	Task<NetworkHelperClient.RgbReply> ConflictBlockAsync(bool on)
	{
		return Task.FromResult(new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null));
	}
}
