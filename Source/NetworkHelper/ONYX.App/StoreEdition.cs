using System;
using System.Linq;
using System.Reflection;

namespace ONYX.App;

public sealed class StoreEdition
{
	public static StoreEdition Current { get; } = FromAssembly(Assembly.GetExecutingAssembly());

	public static string Id => Current.BrandId;

	public static string DataFolder => "ONYX";

	public string BrandId { get; }

	public bool IsStore => false;

	public string DefaultUiTheme => "dark";


	public static string RuntimeName(string mainName)
	{
		return mainName;
	}

	public bool AllowsBrand(string? brand)
	{
		bool result;
		switch (brand)
		{
		case "rog":
		case "aorus":
		case "msi":
			result = true;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	public bool AllowsUiTheme(string? theme)
	{
		bool result;
		switch (theme)
		{
		case "dark":
		case "light":
		case "rog":
		case "aorus":
		case "msi":
			result = true;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	private StoreEdition(string id)
	{
		BrandId = id;
	}

	public static StoreEdition Create(string? id)
	{
		if (id == null || id == "")
		{
			return new StoreEdition("");
		}
		throw new InvalidOperationException("Unsupported store edition.");
	}

	internal static StoreEdition FromAssembly(Assembly assembly)
	{
		AssemblyMetadataAttribute[] array = (from x in assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
			where x.Key == "OnyxStoreEdition"
			select x).ToArray();
		if (array.Length > 1)
		{
			throw new InvalidOperationException("Duplicate store edition metadata.");
		}
		return Create(array.FirstOrDefault()?.Value);
	}
}
