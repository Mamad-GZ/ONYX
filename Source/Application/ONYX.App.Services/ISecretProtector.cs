namespace ONYX.App.Services;

public interface ISecretProtector
{
	string Protect(string plainText);

	bool TryUnprotect(string protectedValue, out string plainText);
}
