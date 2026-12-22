using System;
using System.Linq;
using System.Text;
using System.Reflection;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public static class AppInfo
{
	// Update feed identity. Stamped at build time from CI metadata (monotonically
	// increasing build sequence). The public key is injected by the build; an
	// empty key makes every feed fail closed.
	public static long BuildSequence { get; } = long.TryParse(ReadMeta("OnyxBuildSequence"), out long seq) ? seq : 0L;

	private static string? ReadMeta(string key)
	{
		return (typeof(AppInfo).Assembly.GetCustomAttributes<System.Reflection.AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == key))?.Value;
	}


	public const string UpdateManifestPublicKeyXml = "<RSAKeyValue><Modulus>yG71JppaY16aYbp5BL3kmGrBGxrfexx63jJVlmN1sMwZ2KZzp0D/xMFxhBbMd47LfKpHk3bZtG2Fy51r+HfTlIs52uqaglOIKYSS+TK/wjnSyd4whAfRHDUSDFtCYQXLOS6sKqrIqQXIXQw3GQo3UjTGWNhL+XId0cbT7dBYMElEyS0btMt8I0WJ5SU/83m6rLQuk9T+L9Ef07iHRoQlM5Qhx1abH4sZ2qCi0aeOa3OtoB3MxPqQvwqDS4gV3BVRwCY+SP3aJ35KK1S0rzA+MUEF/SnyJUWeQaJaOuHZa4gGbC0fLZM0r3YkpKTvu4Jm3gnv2CDFVXgt/wDONI/s2Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	public static string Version { get; } = ResolveVersion();


	public static string DisplayName
	{
		get
		{
			if (!UiLang.IsEn)
			{
				return "اونیکس";
			}
			return "ONYX";
		}
	}

	public static string? ExactVersion { get; } = ReadAssemblyVersion();


	private static string? ReadAssemblyVersion()
	{
		try
		{
			string text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
			if (!string.IsNullOrWhiteSpace(text))
			{
				int num = text.IndexOf('+');
				return (num > 0) ? text.Substring(0, num) : text;
			}
		}
		catch
		{
		}
		return null;
	}

	private static string ResolveVersion()
	{
		return ReadAssemblyVersion() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rt();
	}
}
