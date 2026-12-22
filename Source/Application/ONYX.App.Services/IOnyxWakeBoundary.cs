using System.Threading.Tasks;

namespace ONYX.App.Services;

internal interface IOnyxWakeBoundary
{
	Task<bool> ReadyAsync();

	Task<bool> SetAsync(OnyxWakePlan plan);

	Task<bool> DeleteAsync(string id);
}
