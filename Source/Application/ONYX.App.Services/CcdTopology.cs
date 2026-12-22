using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class CcdTopology
{
	private struct GROUP_AFFINITY
	{
		public nuint Mask;

		public ushort Group;

		public ushort Reserved0;

		public ushort Reserved1;

		public ushort Reserved2;
	}

	private const int RelationCache = 2;

	private static readonly Lazy<(nuint Mask, long CacheBytes)> _preferred = new Lazy<(nuint, long)>(Detect);

	private static readonly Lazy<string> _kind = new Lazy<string>(DetectKind);

	public static nuint PreferredMask => _preferred.Value.Mask;

	public static bool Applicable => PreferredMask != 0;

	public static string Kind => _kind.Value;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetLogicalProcessorInformationEx(int relationshipType, nint buffer, ref int returnedLength);

	private static string DetectKind()
	{
		if (Applicable)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSq();
		}
		string text = ProcessorName();
		string text2 = ((!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSR(), StringComparison.OrdinalIgnoreCase)) ? (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSr(), StringComparison.OrdinalIgnoreCase) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Czm());
		if (text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSS());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bIJ());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caa());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return text2;
	}

	private static string ProcessorName()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSs());
			return (registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DST()) as string)?.Trim() ?? string.Empty;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSt() + ex.Message);
			return string.Empty;
		}
	}

	private static (nuint, long) Detect()
	{
		try
		{
			int returnedLength = 0;
			GetLogicalProcessorInformationEx(2, IntPtr.Zero, ref returnedLength);
			if (returnedLength <= 0)
			{
				return (0u, 0L);
			}
			nint num = Marshal.AllocHGlobal(returnedLength);
			try
			{
				if (!GetLogicalProcessorInformationEx(2, num, ref returnedLength))
				{
					return (0u, 0L);
				}
				Dictionary<nuint, long> dictionary = new Dictionary<nuint, long>();
				int num4;
				for (int i = 0; i < returnedLength; i += num4)
				{
					nint num2 = num + i;
					int num3 = Marshal.ReadInt32(num2);
					num4 = Marshal.ReadInt32(num2 + 4);
					if (num4 <= 0)
					{
						break;
					}
					if (num3 != 2)
					{
						continue;
					}
					nint num5 = num2 + 8;
					if (Marshal.ReadByte(num5) == 3)
					{
						long val = Marshal.ReadInt32(num5 + 4);
						GROUP_AFFINITY gROUP_AFFINITY = Marshal.PtrToStructure<GROUP_AFFINITY>(num5 + 32);
						if (gROUP_AFFINITY.Group == 0 && gROUP_AFFINITY.Mask != 0)
						{
							dictionary[gROUP_AFFINITY.Mask] = Math.Max(dictionary.GetValueOrDefault(gROUP_AFFINITY.Mask), val);
						}
					}
				}
				if (dictionary.Count < 2)
				{
					return (0u, 0L);
				}
				KeyValuePair<nuint, long> max = dictionary.MaxBy((KeyValuePair<nuint, long> kv) => kv.Value);
				long num6 = dictionary.Where((KeyValuePair<nuint, long> kv) => kv.Key != max.Key).Max((KeyValuePair<nuint, long> kv) => kv.Value);
				if (max.Value < num6 * 3 / 2)
				{
					return (0u, 0L);
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSU());
				defaultInterpolatedStringHandler.AppendFormatted(max.Key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKM());
				defaultInterpolatedStringHandler.AppendFormatted(max.Value / 1048576);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSu());
				defaultInterpolatedStringHandler.AppendFormatted(dictionary.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSV());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return (max.Key, max.Value);
			}
			finally
			{
				Marshal.FreeHGlobal(num);
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSv() + ex.Message);
			return (0u, 0L);
		}
	}
}
