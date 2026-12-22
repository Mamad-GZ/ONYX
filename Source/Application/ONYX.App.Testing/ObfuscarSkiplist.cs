using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class ObfuscarSkiplist
{
	private static readonly Regex WireSuffix = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chc(), RegexOptions.Compiled);

	private static readonly HashSet<string> DiskSerialized = new HashSet<string>(StringComparer.Ordinal)
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChD(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chd(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChE(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Che()
	};

	private static bool MustPreserve(Type t)
	{
		if (WireSuffix.IsMatch(t.Name))
		{
			return true;
		}
		if (DiskSerialized.Contains(t.Name))
		{
			return true;
		}
		PropertyInfo[] properties = t.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo element in properties)
		{
			if (element.GetCustomAttribute<JsonPropertyNameAttribute>() != null || element.GetCustomAttribute<JsonIgnoreAttribute>() != null)
			{
				return true;
			}
		}
		FieldInfo[] fields = t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo element2 in fields)
		{
			if (element2.GetCustomAttribute<JsonPropertyNameAttribute>() != null || element2.GetCustomAttribute<JsonIgnoreAttribute>() != null)
			{
				return true;
			}
		}
		return false;
	}

	private static string ObfName(Type t)
	{
		return (t.FullName ?? t.Name).Replace('+', '/');
	}

	public static int Run(string[] args)
	{
		Assembly assembly = typeof(Program).Assembly;
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.Ordinal);
		int num = 0;
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			if (!type.IsGenericTypeDefinition && !type.IsEnum && !type.IsInterface)
			{
				num++;
				if (MustPreserve(type))
				{
					sortedSet.Add(ObfName(type));
				}
			}
		}
		if (!args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHz()))
		{
			foreach (string item in sortedSet)
			{
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChA() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cha());
			}
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChB());
			defaultInterpolatedStringHandler.AppendFormatted(sortedSet.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Chb());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ChC());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return 0;
	}
}
