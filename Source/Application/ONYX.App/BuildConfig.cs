using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public static class BuildConfig
{
	private const string Fallback = "";

	private const string AccountFallback = "";

	private const string AgentAltFallback = "";

	private const string AccountAltFallback = "";

	public const string HostListPublicKeyXml = "";

	public const string PlaceholderUrl = "https://your-domain.com/agent_api.php";

	public static string DefaultAgentApiUrl { get; } = ReleaseIdentity.Current.AgentEndpoint ?? ResolveDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ru());


	public static string DefaultAccountApiUrl { get; } = ReleaseIdentity.Current.AccountEndpoint ?? ResolveDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rv());


	public static IReadOnlyList<string> DefaultAgentApiUrls { get; } = BuildList(DefaultAgentApiUrl, ReleaseIdentity.Current.IsRegional ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ResolveDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RW(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));


	public static IReadOnlyList<string> DefaultAccountApiUrls { get; } = BuildList(DefaultAccountApiUrl, ReleaseIdentity.Current.IsRegional ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : ResolveDefault(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));


	private static IReadOnlyList<string> BuildList(string primary, string? alts)
	{
		List<string> list = new List<string>();
		Add(primary);
		string[] array = (alts ?? string.Empty).Split(new char[4] { ';', ',', '،', '؛' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		for (int i = 0; i < array.Length; i++)
		{
			Add(array[i]);
		}
		return list;
		void Add(string? s)
		{
			string text = (s ?? string.Empty).Trim();
			if (text.Length != 0 && !list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
	}

	private static string ResolveDefault(string metadataKey, string fallback)
	{
		try
		{
			foreach (AssemblyMetadataAttribute customAttribute in Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>())
			{
				if (string.Equals(customAttribute.Key, metadataKey, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(customAttribute.Value))
				{
					return customAttribute.Value.Trim();
				}
			}
		}
		catch
		{
		}
		return fallback;
	}
}
