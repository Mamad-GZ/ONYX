using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public static class VendorSoftwareService
{
	public sealed record VendorGroup(string Key, IReadOnlyList<string> AppKeys, IReadOnlyList<string> Items, int Count, bool Blocked)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOx());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
			builder.Append((object?)Key);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOY());
			builder.Append(AppKeys);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GOy());
			builder.Append(Items);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kO());
			builder.Append(Count.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyR());
			builder.Append(Blocked.ToString());
			return true;
		}
	}

	private static readonly (string Key, string[] Patterns)[] Vendors = new(string, string[])[9]
	{
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LA(), new string[4]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esa(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsB(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esb(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsC()
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esc(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsD()
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esd(), new string[3]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsE(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Id(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jO()
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxL() }),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ese(), new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsF(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esf()
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsG(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esg() }),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsH(), new string[1] { _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.IH() }),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dRh(), new string[6]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsI(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esi(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsJ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esj(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsK()
		}),
		(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cO(), new string[20]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsO(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eso(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsP(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esp(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jo(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esq(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsR(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Esr(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsS(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ess(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EsT(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Est()
		})
	};

	public static string? VendorKeyOf(string? publisher)
	{
		if (string.IsNullOrWhiteSpace(publisher))
		{
			return null;
		}
		(string, string[])[] vendors = Vendors;
		for (int i = 0; i < vendors.Length; i++)
		{
			(string, string[]) tuple = vendors[i];
			string item = tuple.Item1;
			string[] item2 = tuple.Item2;
			foreach (string value in item2)
			{
				if (publisher.Contains(value, StringComparison.OrdinalIgnoreCase))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static IReadOnlyList<string> AllKeys()
	{
		return Vendors.Select(((string Key, string[] Patterns) v) => v.Key).ToArray();
	}

	public static IReadOnlyList<VendorGroup> Group(IEnumerable<GamingAppDto> apps)
	{
		Dictionary<string, List<GamingAppDto>> dictionary = new Dictionary<string, List<GamingAppDto>>(StringComparer.Ordinal);
		(string, string[])[] vendors = Vendors;
		for (int i = 0; i < vendors.Length; i++)
		{
			string item = vendors[i].Item1;
			dictionary[item] = new List<GamingAppDto>();
		}
		foreach (GamingAppDto app in apps)
		{
			string text = VendorKeyOf(app.Publisher);
			if (text != null && dictionary.TryGetValue(text, out var value))
			{
				value.Add(app);
			}
		}
		List<VendorGroup> list = new List<VendorGroup>(Vendors.Length);
		vendors = Vendors;
		for (int j = 0; j < vendors.Length; j++)
		{
			string item2 = vendors[j].Item1;
			List<GamingAppDto> list2 = dictionary[item2];
			list.Add(new VendorGroup(item2, list2.Select((GamingAppDto a) => a.AppKey).ToArray(), (from a in list2
				select string.IsNullOrWhiteSpace(a.Name) ? a.Exe : a.Name into n
				where !string.IsNullOrWhiteSpace(n)
				select n).Distinct<string>(StringComparer.OrdinalIgnoreCase).Take(24).ToArray(), list2.Count, list2.Count > 0 && list2.All((GamingAppDto a) => a.Blocked == 1)));
		}
		return list;
	}

	public static IEnumerable<GamingAppDto> NonVendorApps(IEnumerable<GamingAppDto> apps)
	{
		return apps.Where((GamingAppDto a) => VendorKeyOf(a.Publisher) == null);
	}
}
