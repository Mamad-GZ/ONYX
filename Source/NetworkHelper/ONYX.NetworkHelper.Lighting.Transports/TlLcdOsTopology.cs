using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal static class TlLcdOsTopology
{
	private static readonly HidNative.DevPropKey Parent = new HidNative.DevPropKey(new Guid("4340a6c5-93fa-4706-972c-7b648008a5a7"), 8u);

	private static readonly HidNative.DevPropKey LocationPaths = new HidNative.DevPropKey(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 37u);

	private const uint StringList = 8210u;

	public static TlLcdOsAncestry Read(string interfacePath)
	{
		HidNative.DevPropKey propertyKey = HidNative.DevpkeyDeviceInstanceId;
		int bufferSize = 0;
		HidNative.CM_Get_Device_Interface_PropertyW(interfacePath, ref propertyKey, out var _, null, ref bufferSize, 0);
		if ((bufferSize < 4 || bufferSize > 4096) ? true : false)
		{
			return new TlLcdOsAncestry(Array.Empty<string>(), Array.Empty<string>(), Complete: false);
		}
		byte[] array = new byte[bufferSize];
		if (HidNative.CM_Get_Device_Interface_PropertyW(interfacePath, ref propertyKey, out var propertyType2, array, ref bufferSize, 0) != 0 || propertyType2 != 18 || bufferSize > array.Length || (bufferSize & 1) != 0)
		{
			return new TlLcdOsAncestry(Array.Empty<string>(), Array.Empty<string>(), Complete: false);
		}
		string text = Decode(array.AsSpan(0, bufferSize)).FirstOrDefault();
		if (text == null)
		{
			return new TlLcdOsAncestry(Array.Empty<string>(), Array.Empty<string>(), Complete: false);
		}
		return Walk(text, ReadNode);
	}

	internal static TlLcdOsAncestry Walk(string start, Func<string, (string? Parent, IReadOnlyList<string> Locations, bool Ok)> reader)
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = start;
		for (int i = 0; i < 24; i++)
		{
			if (string.IsNullOrWhiteSpace(text) || text.Length > 1024 || !hashSet2.Add(text))
			{
				return new TlLcdOsAncestry(list, hashSet.ToArray(), Complete: false);
			}
			list.Add(text);
			(string, IReadOnlyList<string>, bool) tuple = reader(text);
			foreach (string item in tuple.Item2.Take(8))
			{
				if (item.Length <= 2048)
				{
					hashSet.Add(item);
				}
			}
			if (!tuple.Item3)
			{
				return new TlLcdOsAncestry(list, hashSet.ToArray(), Complete: false);
			}
			if (string.IsNullOrEmpty(tuple.Item1))
			{
				return new TlLcdOsAncestry(list, hashSet.ToArray(), Complete: true);
			}
			text = tuple.Item1;
		}
		return new TlLcdOsAncestry(list, hashSet.ToArray(), Complete: false);
	}

	private static (string? Parent, IReadOnlyList<string> Locations, bool Ok) ReadNode(string instance)
	{
		if (HidNative.CM_Locate_DevNodeW(out var devInst, instance, 0) != 0)
		{
			return (Parent: null, Locations: Array.Empty<string>(), Ok: false);
		}
		string[] array = Property(devInst, Parent, 18u);
		string[] item = Property(devInst, LocationPaths, 8210u) ?? Array.Empty<string>();
		return (Parent: (array != null) ? array.FirstOrDefault() : null, Locations: item, Ok: array != null || instance.StartsWith("HTREE\\ROOT", StringComparison.OrdinalIgnoreCase));
	}

	private static string[]? Property(uint node, HidNative.DevPropKey key, uint expected)
	{
		int bufferSize = 0;
		HidNative.CM_Get_DevNode_PropertyW(node, ref key, out var _, null, ref bufferSize, 0);
		if ((bufferSize < 2 || bufferSize > 16384) ? true : false)
		{
			return null;
		}
		byte[] array = new byte[bufferSize];
		if (HidNative.CM_Get_DevNode_PropertyW(node, ref key, out var propertyType2, array, ref bufferSize, 0) != 0 || propertyType2 != expected || bufferSize > array.Length || (bufferSize & 1) != 0)
		{
			return null;
		}
		return Decode(array.AsSpan(0, bufferSize));
	}

	internal static string[] Decode(ReadOnlySpan<byte> bytes)
	{
		if ((bytes.Length & 1) == 0)
		{
			return Encoding.Unicode.GetString(bytes).Split('\0', StringSplitOptions.RemoveEmptyEntries);
		}
		return Array.Empty<string>();
	}

	internal static string? ControllerUsbNode(TlLcdOsAncestry ancestry)
	{
		return ancestry.Nodes.FirstOrDefault((string id) => id.StartsWith("USB\\VID_0416&PID_7372\\", StringComparison.OrdinalIgnoreCase) || (id.StartsWith("USB\\VID_0416&PID_7372&REV_", StringComparison.OrdinalIgnoreCase) && !id.Split('\\')[1].Contains("&MI_", StringComparison.OrdinalIgnoreCase)));
	}

	internal static string? Associate(TlLcdOsAncestry lcd, IReadOnlyDictionary<string, TlLcdOsAncestry> controllers)
	{
		string[] array = (from c in controllers.Where((KeyValuePair<string, TlLcdOsAncestry> c) =>
			{
				string text = ControllerUsbNode(c.Value);
				return text != null && lcd.Nodes.Contains(text, StringComparer.OrdinalIgnoreCase);
			})
			select c.Key).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}
}
