namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbStateStore
{
	bool Persistent { get; }

	RgbStoredState Load();

	void SaveDebounced(RgbStoredState s);

	void Flush();
}
