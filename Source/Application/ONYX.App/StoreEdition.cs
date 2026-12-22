using System;
using System.Linq;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public sealed class StoreEdition
{
	public static StoreEdition Current { get; } = FromAssembly(Assembly.GetExecutingAssembly());


	public static string Id => Current.BrandId;

	public static string DataFolder => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tU();

	public string BrandId { get; }

	public bool IsStore => false;

	public string DefaultUiTheme => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE();


	public static string RuntimeName(string mainName)
	{
		return mainName;
	}

	public bool AllowsBrand(string? brand)
	{
		if (!(brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) && !(brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP()) && !(brand == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()))
		{
			return false;
		}
		return true;
	}

	public bool AllowsUiTheme(string? theme)
	{
		if (!(theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HE()) && !(theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI()) && !(theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHo()) && !(theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHP()) && !(theme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La()))
		{
			return false;
		}
		return true;
	}

	private StoreEdition(string id)
	{
		BrandId = id;
	}

	public static StoreEdition Create(string? id)
	{
		if (id == null || id == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
		{
			return new StoreEdition(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHp());
	}

	internal static StoreEdition FromAssembly(Assembly assembly)
	{
		AssemblyMetadataAttribute[] array = (from x in assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
			where x.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bgd()
			select x).ToArray();
		if (array.Length > 1)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHQ());
		}
		return Create(array.FirstOrDefault()?.Value);
	}
}
