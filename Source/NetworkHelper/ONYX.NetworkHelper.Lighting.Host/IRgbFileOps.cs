namespace ONYX.NetworkHelper.Lighting.Host;

public interface IRgbFileOps
{
	bool Exists(string relPath);

	string? ReadText(string relPath);

	void WriteAtomic(string relPath, string text);

	bool EnsureSecureFolder(string relFolder);
}
