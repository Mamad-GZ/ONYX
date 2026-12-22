using System.Threading;
using System.Threading.Tasks;

namespace ONYX.App.Services;

internal interface IPingControlRouteSource
{
	Task<PingControlRoute> ResolveAsync(string peer, string host, CancellationToken cancellation);

	bool IsCurrent(PingControlRoute route);
}
