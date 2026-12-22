using System;
using System.Linq;
using System.Net.Mail;
using System.Reflection;

namespace ONYX.App;

public sealed class InstallationIdentity
{
	public static InstallationIdentity Current { get; } = FromAssembly(Assembly.GetExecutingAssembly());

	public string Edition { get; }

	public string StoreId => "";

	public bool IsStore => false;

	public bool IsGlobal => Edition == "global";

	public string FolderName
	{
		get
		{
			if (!IsGlobal)
			{
				return "ONYX";
			}
			return "ONYXGlobal";
		}
	}

	public string DisplayName
	{
		get
		{
			if (!IsGlobal)
			{
				return "ONYX";
			}
			return "ONYX Global";
		}
	}

	public string ServiceName
	{
		get
		{
			if (!IsGlobal)
			{
				return "ONYXNetworkHelper";
			}
			return "ONYXGlobalNetworkHelper";
		}
	}

	public string ServiceDisplayName => DisplayName + " Network Helper";

	public string PipeName => ServiceName;

	public string AppMutex
	{
		get
		{
			if (!IsGlobal)
			{
				return "ONYX.App.SingleInstance";
			}
			return "ONYX.Global.App.SingleInstance";
		}
	}

	public string OwnershipMarker => (IsGlobal ? "global" : "iran");

	public string SetupMutex => "Global\\ONYXSetup";

	public string StartupValue => FolderName;

	public string UserRegistryKey => "Software\\" + FolderName;

	public string FirewallPrefix
	{
		get
		{
			if (!IsGlobal)
			{
				return "ONYX_GM_";
			}
			return "ONYXGlobal_GM_";
		}
	}

	public string DefaultLanguage
	{
		get
		{
			if (!IsGlobal)
			{
				return "fa";
			}
			return "en";
		}
	}

	public string UninstallRegistryKey => "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" + FolderName;

	public bool IsUnavailableAction(string action)
	{
		bool flag = IsGlobal;
		if (flag)
		{
			bool flag2 = action.StartsWith("ref", StringComparison.Ordinal);
			if (!flag2)
			{
				bool flag3;
				switch (action)
				{
				case "shBuy":
				case "shPay":
				case "shCode":
				case "shWq":
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = flag3;
			}
			flag = flag2;
		}
		return flag;
	}

	public string ResolveLanguage(string? requested)
	{
		if (!IsGlobal && !(requested == "en"))
		{
			return "fa";
		}
		return "en";
	}

	public static string? NormalizeEmail(string raw)
	{
		string text = raw.Trim();
		if (text.Length > 254 || text.Any(char.IsControl) || !MailAddress.TryCreate(text, out MailAddress result) || result.Address != text || !text.Contains('@'))
		{
			return null;
		}
		return text;
	}

	public void ValidateOwnershipMarker(string? marker, bool existingInstallation)
	{
		if (marker != null && marker.Trim() != OwnershipMarker)
		{
			throw new InvalidOperationException("This folder belongs to another ONYX edition.");
		}
		if ((marker == null && IsGlobal) & existingInstallation)
		{
			throw new InvalidOperationException("The installation ownership marker is missing. This folder will not be modified.");
		}
	}

	private InstallationIdentity(string edition)
	{
		Edition = edition;
	}

	public static InstallationIdentity Create(string? edition, string? storeId = null)
	{
		if (string.IsNullOrEmpty(edition))
		{
			edition = "legacy";
		}
		bool flag;
		switch (edition)
		{
		case "legacy":
		case "iran":
		case "global":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			throw new InvalidOperationException("Unsupported installation edition.");
		}
		StoreEdition.Create(storeId);
		return new InstallationIdentity(edition);
	}

	private static InstallationIdentity FromAssembly(Assembly assembly)
	{
		AssemblyMetadataAttribute[] array = (from x in assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
			where x.Key == "OnyxEdition"
			select x).ToArray();
		if (array.Length > 1)
		{
			throw new InvalidOperationException("Duplicate installation edition.");
		}
		return Create(array.FirstOrDefault()?.Value, StoreEdition.FromAssembly(assembly).BrandId);
	}
}
