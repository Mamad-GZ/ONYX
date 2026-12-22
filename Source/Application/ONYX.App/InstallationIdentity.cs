using System;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public sealed class InstallationIdentity
{
	public static InstallationIdentity Current { get; } = FromAssembly(Assembly.GetExecutingAssembly());


	public string Edition { get; }

	public string StoreId => "";

	public bool IsStore => false;

	public bool IsGlobal => Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD();

	public string FolderName
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tu();
		}
	}

	public string DisplayName
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.RT();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tv();
		}
	}

	public string ServiceName
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tw();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tX();
		}
	}

	public string ServiceDisplayName => DisplayName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tY();

	public string PipeName => ServiceName;

	public string AppMutex
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ty();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tZ();
		}
	}

	public string OwnershipMarker => (IsGlobal ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	public string SetupMutex => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UA();

	public string StartupValue => FolderName;

	public string UserRegistryKey => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ua() + FolderName;

	public string FirewallPrefix
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UB();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ub();
		}
	}

	public string DefaultLanguage
	{
		get
		{
			if (!IsGlobal)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
		}
	}

	public string UninstallRegistryKey => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UF() + FolderName;

	public bool IsUnavailableAction(string action)
	{
		bool flag = IsGlobal;
		if (flag)
		{
			bool flag2 = action.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uc(), StringComparison.Ordinal);
			if (!flag2)
			{
				flag2 = ((action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UD() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ud() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UE() || action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ue()) ? true : false);
			}
			flag = flag2;
		}
		return flag;
	}

	public string ResolveLanguage(string? requested)
	{
		if (!IsGlobal && !(requested == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN();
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
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uf());
		}
		if (marker == null && IsGlobal && existingInstallation)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UG());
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
			edition = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq();
		}
		if (!(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kq()) && !(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()) && !(edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CD()))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ug());
		}
		StoreEdition.Create(storeId);
		return new InstallationIdentity(edition);
	}

	private static InstallationIdentity FromAssembly(Assembly assembly)
	{
		AssemblyMetadataAttribute[] array = (from x in assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
			where x.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgD()
			select x).ToArray();
		if (array.Length > 1)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Uh());
		}
		return Create(array.FirstOrDefault()?.Value, StoreEdition.FromAssembly(assembly).BrandId);
	}
}
