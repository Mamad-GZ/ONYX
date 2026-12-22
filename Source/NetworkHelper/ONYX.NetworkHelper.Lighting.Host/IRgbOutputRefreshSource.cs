namespace ONYX.NetworkHelper.Lighting.Host;

internal interface IRgbOutputRefreshSource
{
	long NextRefreshAtMs { get; }
}
