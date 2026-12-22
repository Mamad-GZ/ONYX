namespace ONYX.NetworkHelper.Lighting.Drivers;

internal interface ICorsairCoreCipher
{
	byte[] Protect(byte[] plain);

	byte[] Unprotect(byte[] encrypted);
}
