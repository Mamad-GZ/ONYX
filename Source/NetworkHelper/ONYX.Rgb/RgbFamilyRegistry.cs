using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ONYX.Rgb;

public static class RgbFamilyRegistry
{
	private static readonly bool[] EnabledTable = new bool[22]
	{
		true, true, true, true, true, true, true, true, true, true,
		true, true, true, true, true, true, true, true, true, true,
		true, true
	};

	private static readonly Lazy<(IHidFamily[] Hid, ISmbusFamily[] Smbus, IGpuFamily[] Gpu)> All = new Lazy<(IHidFamily[], ISmbusFamily[], IGpuFamily[])>(Discover);

	public static IReadOnlyList<IHidFamily> Hid => All.Value.Hid;

	public static IReadOnlyList<ISmbusFamily> Smbus => All.Value.Smbus;

	public static IReadOnlyList<IGpuFamily> Gpu => All.Value.Gpu;

	public static bool Enabled(RgbFamily f)
	{
		if (f >= RgbFamily.AuraUsb && (int)f < EnabledTable.Length)
		{
			return EnabledTable[(int)f];
		}
		return false;
	}

	private static (IHidFamily[], ISmbusFamily[], IGpuFamily[]) Discover()
	{
		List<IHidFamily> list = new List<IHidFamily>();
		List<ISmbusFamily> list2 = new List<ISmbusFamily>();
		List<IGpuFamily> list3 = new List<IGpuFamily>();
		foreach (Type item4 in CandidateTypes(typeof(RgbFamilyRegistry).Assembly))
		{
			object obj;
			try
			{
				obj = Activator.CreateInstance(item4);
			}
			catch (Exception ex)
			{
				RgbLog.Once("registry:ctor:" + item4.FullName, "family ctor failed: " + item4.Name + " " + ex.GetType().Name);
				continue;
			}
			if (obj is IRgbFamilyInfo rgbFamilyInfo && Enabled(rgbFamilyInfo.Family))
			{
				if (obj is IHidFamily item)
				{
					list.Add(item);
				}
				if (obj is ISmbusFamily item2)
				{
					list2.Add(item2);
				}
				if (obj is IGpuFamily item3)
				{
					list3.Add(item3);
				}
			}
		}
		return (Order(list), Order(list2), Order(list3));
	}

	private static T[] Order<T>(List<T> list) where T : IRgbFamilyInfo
	{
		return list.OrderBy((T x) => (int)x.Family).ThenBy((T x) => x.GetType().FullName, StringComparer.Ordinal).ToArray();
	}

	internal static IEnumerable<Type> CandidateTypes(Assembly asm)
	{
		Type[] types;
		try
		{
			types = asm.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		Type?[] array = types;
		foreach (Type type in array)
		{
			if ((object)type != null && type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters && (type.Namespace == null || (!type.Namespace.EndsWith(".Testing", StringComparison.Ordinal) && !type.Namespace.Contains(".Testing.", StringComparison.Ordinal))) && (typeof(IHidFamily).IsAssignableFrom(type) || typeof(ISmbusFamily).IsAssignableFrom(type) || typeof(IGpuFamily).IsAssignableFrom(type)))
			{
				ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
				if ((object)constructor != null && constructor.IsPublic)
				{
					yield return type;
				}
			}
		}
	}
}
