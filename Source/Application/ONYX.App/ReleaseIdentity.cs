using System;
using System.Linq;
using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public sealed class ReleaseIdentity
{
	public static ReleaseIdentity Current { get; } = FromAssembly(Assembly.GetExecutingAssembly());


	public string Edition { get; }

	public string StoreId { get; }

	public bool IsRegional => Edition != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq();

	public string UserDataFolder => InstallationIdentity.Create(Edition, StoreId).FolderName;

	public string TokenProtectionPurpose
	{
		get
		{
			if (!(Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD()))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGt();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGU();
		}
	}

	public string? AccountEndpoint
	{
		get
		{
			string edition = Edition;
			if (!(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()))
			{
				if (edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGv();
				}
				return null;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGV();
		}
	}

	public string? AgentEndpoint
	{
		get
		{
			string edition = Edition;
			if (!(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()))
			{
				if (edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ru();
				}
				return null;
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ru();
		}
	}

	public bool AllowsEndpoint(bool accountRole, string url)
	{
		if (IsRegional)
		{
			if (!accountRole)
			{
				return url == AgentEndpoint;
			}
			return url == AccountEndpoint;
		}
		return true;
	}

	public string RequestLanguage(string uiLanguage)
	{
		if (!(Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD()))
		{
			return uiLanguage;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
	}

	public string AccountRequest(string json, string currentVersion)
	{
		if (!IsRegional)
		{
			return json;
		}
		if (StoreId.Length == 0)
		{
			ValidateVersion(currentVersion);
		}
		else
		{
			ValidateStoreVersion(currentVersion);
		}
		JsonObject jsonObject = (JsonNode.Parse(json) as JsonObject) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGW());
		jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGw()] = Edition;
		jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGX()] = currentVersion;
		jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGx()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CC();
		bool flag = Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD();
		if (flag)
		{
			string text = jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGY()]?.GetValue<string>();
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Wi() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGy() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGZ()) ? true : false);
		}
		if (flag && jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA()] != null)
		{
			jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGz()] = jsonObject[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA()].GetValue<string>();
			jsonObject.Remove(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yA());
		}
		return jsonObject.ToJsonString();
	}
	private ReleaseIdentity(string edition, string storeId)
	{
		Edition = edition;
		StoreId = storeId;
	}

	public static ReleaseIdentity Create(string? edition, string? storeId = null)
	{
		if (edition == null || ((edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) ? true : false))
		{
			edition = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq();
		}
		if (!(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq()) && !(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()) && !(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD()))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgb());
		}
		InstallationIdentity installationIdentity = InstallationIdentity.Create(edition, storeId);
		return new ReleaseIdentity(edition, installationIdentity.StoreId);
	}

	internal static ReleaseIdentity FromAssembly(Assembly assembly)
	{
		AssemblyMetadataAttribute[] metadata = assembly.GetCustomAttributes<AssemblyMetadataAttribute>().ToArray();
		return Create(Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgD()), Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgd()));
		string? Read(string name)
		{
			AssemblyMetadataAttribute[] array = metadata.Where((AssemblyMetadataAttribute x) => x.Key == name).ToArray();
			if (array.Length > 1)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgq());
			}
			return array.FirstOrDefault()?.Value;
		}
	}

	// Still used by AccountRequest for regional request stamping; the update
	// channel validation that used these moved to GitHubUpdates/UpdateFeed.
	private static void ValidateVersion(string? version)
	{
		if (version == null || !Regex.IsMatch(version, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgP()) || !Version.TryParse(version, out Version result) || result < new Version(1, 16, 0))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgp());
		}
	}

	private static void ValidateStoreVersion(string? version)
	{
		if (version == null || !Regex.IsMatch(version, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgP()) || !Version.TryParse(version, out Version result) || result.ToString() != version)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgQ());
		}
	}
}
