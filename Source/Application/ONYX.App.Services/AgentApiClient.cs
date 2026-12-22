using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AgentApiClient : ServerApiClient
{
	public AgentApiClient()
		: base(() => ServerEndpointService.CurrentUrl(ApiRole.Agent), ApiRole.Agent, new ApiBreaker(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMu()))
	{
	}

	public AgentApiClient(string url)
		: base(url)
	{
	}
}
