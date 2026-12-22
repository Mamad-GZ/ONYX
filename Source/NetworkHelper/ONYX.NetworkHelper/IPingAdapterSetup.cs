using System.Threading.Tasks;

namespace ONYX.NetworkHelper;

internal interface IPingAdapterSetup
{
	Task CleanupAsync();

	Task StageDriverAsync();

	void Record(string name);

	Task CreateAsync(string name);

	string? Find(string name);
}
