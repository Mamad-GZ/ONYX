using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Testing;

internal static class WireKeysSelftest
{
	private static readonly JsonNamingPolicy Policy = JsonNamingPolicy.SnakeCaseLower;

	private static readonly Dictionary<string, string> OtherPolicy = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLw()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLX(),
		[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLx()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLY()
	};

	private static readonly Dictionary<string, (string Key, string Why)> Declared = new Dictionary<string, (string, string)>(StringComparer.Ordinal) { [_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLy()] = (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLZ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLz()) };

	private static IEnumerable<Type> Unwrap(Type t)
	{
		Type underlyingType = Nullable.GetUnderlyingType(t);
		if ((object)underlyingType != null)
		{
			t = underlyingType;
		}
		if (t.IsArray)
		{
			Type elementType = t.GetElementType();
			if ((object)elementType == null)
			{
				yield break;
			}
			foreach (Type item in Unwrap(elementType))
			{
				yield return item;
			}
		}
		else if (t.IsGenericType)
		{
			Type[] genericArguments = t.GetGenericArguments();
			Type[] array = genericArguments;
			foreach (Type t2 in array)
			{
				foreach (Type item2 in Unwrap(t2))
				{
					yield return item2;
				}
			}
		}
		else
		{
			yield return t;
		}
	}

	private static bool IsOurs(Type t)
	{
		if (t.Assembly == typeof(Program).Assembly && !t.IsEnum && !t.IsPrimitive)
		{
			return t != typeof(string);
		}
		return false;
	}

	public static int Run(string[] args)
	{
		bool flag = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLp());
		Type[] types = typeof(Program).Assembly.GetTypes();
		HashSet<Type> hashSet = new HashSet<Type>();
		Queue<Type> queue = new Queue<Type>(types.Where((Type t) => t.Name.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frj(), StringComparison.Ordinal) && !OtherPolicy.ContainsKey(t.Name)));
		while (queue.Count > 0)
		{
			Type type = queue.Dequeue();
			if (!hashSet.Add(type))
			{
				continue;
			}
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < properties.Length; i++)
			{
				foreach (Type item in Unwrap(properties[i].PropertyType))
				{
					if (IsOurs(item) && !OtherPolicy.ContainsKey(item.Name) && !hashSet.Contains(item))
					{
						queue.Enqueue(item);
					}
				}
			}
		}
		List<(string Type, string Prop, string Policy, string? Pinned)> rows = new List<(string, string, string, string)>();
		foreach (Type item2 in hashSet.OrderBy<Type, string>((Type x) => x.Name, StringComparer.Ordinal))
		{
			PropertyInfo[] properties2 = item2.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties2)
			{
				rows.Add((item2.Name, propertyInfo.Name, Policy.ConvertName(propertyInfo.Name), propertyInfo.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name));
			}
		}
		if (args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLQ()))
		{
			JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
			{
				PropertyNamingPolicy = Policy,
				TypeInfoResolver = new DefaultJsonTypeInfoResolver()
			};
			foreach (Type item3 in hashSet.OrderBy<Type, string>((Type x) => x.Name, StringComparer.Ordinal))
			{
				IOrderedEnumerable<string> values = jsonSerializerOptions.GetTypeInfo(item3).Properties.Select((JsonPropertyInfo p) => p.Name).OrderBy<string, string>((string k) => k, StringComparer.Ordinal);
				Console.WriteLine(item3.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), values));
			}
			return 0;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (flag)
		{
			foreach (var item4 in rows)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
				defaultInterpolatedStringHandler.AppendFormatted(item4.Type);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(item4.Prop);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(item4.Policy);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(item4.Pinned ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (var item5 in rows)
		{
			if (item5.Pinned != null)
			{
				string text;
				if (Declared.TryGetValue(item5.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + item5.Prop, out (string, string) value))
				{
					(text, _) = value;
				}
				else
				{
					text = item5.Policy;
				}
				string text2 = text;
				if (value.Item1 != null)
				{
					num2++;
				}
				if (!string.Equals(item5.Pinned, text2, StringComparison.Ordinal))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qs());
					defaultInterpolatedStringHandler.AppendFormatted(item5.Type);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
					defaultInterpolatedStringHandler.AppendFormatted(item5.Prop);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLq());
					defaultInterpolatedStringHandler.AppendFormatted(item5.Pinned);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DfC());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
					Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
					num++;
				}
			}
		}
		foreach (string item6 in Declared.Keys.Where((string k) => !rows.Any<(string, string, string, string)>(((string Type, string Prop, string Policy, string Pinned) r) => r.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd() + r.Prop == k)))
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLR() + item6 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLr());
			num++;
		}
		int num3 = rows.Count<(string, string, string, string)>(((string Type, string Prop, string Policy, string Pinned) r) => r.Pinned != null);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLS());
		defaultInterpolatedStringHandler.AppendFormatted(hashSet.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLs());
		defaultInterpolatedStringHandler.AppendFormatted(rows.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLT());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLt());
		defaultInterpolatedStringHandler.AppendFormatted(rows.Count - num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLU());
		string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text4;
		if (OtherPolicy.Count <= 0)
		{
			text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(OtherPolicy.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLu());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text5;
		if (num2 <= 0)
		{
			text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLV());
			text5 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		Console.WriteLine(text3 + text4 + text5);
		string value2;
		if (num != 0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLv());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaI());
			value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			value2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DLW();
		}
		Console.WriteLine(value2);
		return (num != 0) ? 1 : 0;
	}
}
