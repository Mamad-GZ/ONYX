using System;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class DpapiSecretProtector : ISecretProtector
{
	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes(StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GMm());

	public string Protect(string plainText)
	{
		return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(plainText ?? string.Empty), Entropy, DataProtectionScope.CurrentUser));
	}

	public bool TryUnprotect(string protectedValue, out string plainText)
	{
		plainText = string.Empty;
		if (string.IsNullOrEmpty(protectedValue))
		{
			return false;
		}
		try
		{
			byte[] bytes = ProtectedData.Unprotect(Convert.FromBase64String(protectedValue), Entropy, DataProtectionScope.CurrentUser);
			plainText = Encoding.UTF8.GetString(bytes);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
