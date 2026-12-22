using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class WfpBlockEngine
{
	private struct FWP_BYTE_BLOB
	{
		public uint size;

		public nint data;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct FWPM_DISPLAY_DATA0
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string name;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string description;
	}

	private struct FWPM_SESSION0
	{
		public Guid sessionKey;

		public FWPM_DISPLAY_DATA0 displayData;

		public uint flags;

		public uint txnWaitTimeoutInMSec;

		public uint processId;

		public nint sid;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string? username;

		[MarshalAs(UnmanagedType.Bool)]
		public bool kernelMode;
	}

	private struct FWPM_SUBLAYER0
	{
		public Guid subLayerKey;

		public FWPM_DISPLAY_DATA0 displayData;

		public uint flags;

		public nint providerKey;

		public FWP_BYTE_BLOB providerData;

		public ushort weight;
	}

	private struct FWP_VALUE0
	{
		public uint type;

		public nint value;
	}

	private struct FWP_CONDITION_VALUE0
	{
		public uint type;

		public nint value;
	}

	private struct FWPM_FILTER_CONDITION0
	{
		public Guid fieldKey;

		public uint matchType;

		public FWP_CONDITION_VALUE0 conditionValue;
	}

	private struct FWPM_ACTION0
	{
		public uint type;

		public Guid filterTypeOrCallout;
	}

	private struct FWPM_FILTER0
	{
		public Guid filterKey;

		public FWPM_DISPLAY_DATA0 displayData;

		public uint flags;

		public nint providerKey;

		public FWP_BYTE_BLOB providerData;

		public Guid layerKey;

		public Guid subLayerKey;

		public FWP_VALUE0 weight;

		public uint numFilterConditions;

		public nint filterCondition;

		public FWPM_ACTION0 action;

		public Guid providerContextKey;

		public nint reserved;

		public ulong filterId;

		public FWP_VALUE0 effectiveWeight;
	}

	private static readonly Guid ProviderKey = new Guid("7a1f0d1e-9c2b-4c7a-9d51-0f7c1c2b4e10");

	private static readonly Guid SubLayerKey = new Guid("7a1f0d1e-9c2b-4c7a-9d51-0f7c1c2b4e11");

	private static readonly Guid LayerAleAuthConnectV4 = new Guid("c38d57d1-05a7-4c33-904f-7fbceee60e82");

	private static readonly Guid LayerAleAuthConnectV6 = new Guid("4a72393b-319f-44bc-84c3-ba54dcb3b6b4");

	private static readonly Guid ConditionAleAppId = new Guid("d78e1e87-8644-4ea5-9437-d809ecefc971");

	private static readonly object Gate = new object();

	private static nint _engine = IntPtr.Zero;

	private static bool _initFailed;

	private static readonly Dictionary<string, List<ulong>> _filters = new Dictionary<string, List<ulong>>(StringComparer.OrdinalIgnoreCase);

	private const uint RPC_C_AUTHN_WINNT = 10u;

	private const uint FWPM_SESSION_FLAG_DYNAMIC = 1u;

	private const uint FWP_E_ALREADY_EXISTS = 2150760457u;

	private const uint FWP_ACTION_BLOCK = 4097u;

	private const uint FWP_MATCH_EQUAL = 0u;

	private const uint FWP_EMPTY = 0u;

	private const uint FWP_BYTE_BLOB_TYPE = 12u;

	public static string LastError { get; private set; } = "";

	public static bool Available
	{
		get
		{
			lock (Gate)
			{
				return _engine != IntPtr.Zero;
			}
		}
	}

	public static int Count
	{
		get
		{
			lock (Gate)
			{
				return _filters.Count;
			}
		}
	}

	public static bool Block(string ruleName, string exePath)
	{
		lock (Gate)
		{
			if (!EnsureEngine() || _filters.ContainsKey(ruleName))
			{
				return _filters.ContainsKey(ruleName);
			}
			nint appId = IntPtr.Zero;
			try
			{
				uint num = FwpmGetAppIdFromFileName0(exePath, out appId);
				if (num != 0 || appId == IntPtr.Zero)
				{
					LastError = $"app id rc=0x{num:X8}";
					HelperLog.Warn($"wfp: app id failed rc=0x{num:X8} path='{exePath}'");
					return false;
				}
				FWP_BYTE_BLOB appId2 = Marshal.PtrToStructure<FWP_BYTE_BLOB>(appId);
				List<ulong> list = new List<ulong>(2);
				Guid[] array = new Guid[2] { LayerAleAuthConnectV4, LayerAleAuthConnectV6 };
				for (int i = 0; i < array.Length; i++)
				{
					if (AddFilter(array[i], ruleName, appId2, out var filterId))
					{
						list.Add(filterId);
					}
				}
				if (list.Count == 0)
				{
					return false;
				}
				_filters[ruleName] = list;
				LastError = "";
				HelperLog.Info($"wfp: blocked '{ruleName}' filters={list.Count} path='{exePath}'");
				return true;
			}
			catch (Exception ex)
			{
				HelperLog.Error("wfp: block failed", ex);
				return false;
			}
			finally
			{
				if (appId != IntPtr.Zero)
				{
					FwpmFreeMemory0(ref appId);
				}
			}
		}
	}

	public static bool Unblock(string ruleName)
	{
		lock (Gate)
		{
			if (_engine == IntPtr.Zero || !_filters.TryGetValue(ruleName, out List<ulong> value))
			{
				return true;
			}
			bool result = true;
			foreach (ulong item in value)
			{
				uint num = FwpmFilterDeleteById0(_engine, item);
				if (num != 0)
				{
					result = false;
					HelperLog.Warn($"wfp: delete filter {item} failed rc=0x{num:X8}");
				}
			}
			_filters.Remove(ruleName);
			HelperLog.Info("wfp: unblocked '" + ruleName + "'");
			return result;
		}
	}

	public static int UnblockAll()
	{
		lock (Gate)
		{
			List<string> list = _filters.Keys.ToList();
			int num = 0;
			foreach (string item in list)
			{
				if (Unblock(item))
				{
					num++;
				}
			}
			return num;
		}
	}

	public static int SyncFromFirewallRules()
	{
		int num = 0;
		try
		{
			foreach (var (text, text2) in FirewallRuleEngine.ListHelperRules())
			{
				if (HelperProtocol.IsValidRuleName(text) && File.Exists(text2) && Block(text, text2))
				{
					num++;
				}
			}
			if (num > 0)
			{
				HelperLog.Info($"wfp: re-applied {num} filter(s) from existing firewall rules");
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("wfp: sync from firewall rules failed", ex);
		}
		return num;
	}

	public static int SyncFromStore()
	{
		int num = 0;
		try
		{
			foreach (BlockEntry item in BlockStore.Load())
			{
				if (Block(item.Name, item.Path))
				{
					num++;
				}
			}
			if (num > 0)
			{
				HelperLog.Info($"wfp: re-applied {num} filter(s) from block store");
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("wfp: sync from store failed", ex);
		}
		return num;
	}

	public static bool ProbeAvailable()
	{
		lock (Gate)
		{
			return EnsureEngine();
		}
	}

	public static void Close()
	{
		lock (Gate)
		{
			if (_engine != IntPtr.Zero)
			{
				try
				{
					FwpmEngineClose0(_engine);
				}
				catch
				{
				}
				_engine = IntPtr.Zero;
				_filters.Clear();
				HelperLog.Info("wfp: engine closed (all filters gone)");
			}
		}
	}

	private static bool EnsureEngine()
	{
		if (_engine != IntPtr.Zero)
		{
			return true;
		}
		if (_initFailed)
		{
			return false;
		}
		try
		{
			FWPM_SESSION0 session = new FWPM_SESSION0
			{
				flags = 1u
			};
			uint num = FwpmEngineOpen0(null, 10u, IntPtr.Zero, ref session, out _engine);
			if (num != 0)
			{
				_initFailed = true;
				LastError = $"engine open rc=0x{num:X8}" + ((num == 5) ? " (Access Denied — نیازمند\u0650 Administrator)" : "");
				HelperLog.Warn($"wfp: engine open failed rc=0x{num:X8}");
				return false;
			}
			FWPM_SUBLAYER0 subLayer = new FWPM_SUBLAYER0
			{
				subLayerKey = SubLayerKey,
				displayData = new FWPM_DISPLAY_DATA0
				{
					name = "ONYX",
					description = "app block (incl. loopback)"
				},
				flags = 0u,
				providerKey = IntPtr.Zero,
				weight = ushort.MaxValue
			};
			num = FwpmSubLayerAdd0(_engine, ref subLayer, IntPtr.Zero);
			if (num != 0 && num != 2150760457u)
			{
				LastError = $"sublayer rc=0x{num:X8}";
				HelperLog.Warn($"wfp: sublayer add failed rc=0x{num:X8}");
				FwpmEngineClose0(_engine);
				_engine = IntPtr.Zero;
				_initFailed = true;
				return false;
			}
			HelperLog.Info("wfp: engine ready (dynamic session)");
			return true;
		}
		catch (Exception ex)
		{
			_initFailed = true;
			HelperLog.Error("wfp: engine init failed", ex);
			return false;
		}
	}

	private static bool AddFilter(Guid layer, string ruleName, FWP_BYTE_BLOB appId, out ulong filterId)
	{
		filterId = 0uL;
		nint num = Marshal.AllocHGlobal(Marshal.SizeOf<FWP_BYTE_BLOB>());
		nint num2 = Marshal.AllocHGlobal(Marshal.SizeOf<FWPM_FILTER_CONDITION0>());
		try
		{
			Marshal.StructureToPtr(appId, num, fDeleteOld: false);
			Marshal.StructureToPtr(new FWPM_FILTER_CONDITION0
			{
				fieldKey = ConditionAleAppId,
				matchType = 0u,
				conditionValue = new FWP_CONDITION_VALUE0
				{
					type = 12u,
					value = num
				}
			}, num2, fDeleteOld: false);
			FWPM_FILTER0 filter = new FWPM_FILTER0
			{
				filterKey = Guid.NewGuid(),
				displayData = new FWPM_DISPLAY_DATA0
				{
					name = ruleName,
					description = "ONYX block"
				},
				flags = 0u,
				providerKey = IntPtr.Zero,
				providerData = default,
				layerKey = layer,
				subLayerKey = SubLayerKey,
				weight = new FWP_VALUE0
				{
					type = 0u,
					value = IntPtr.Zero
				},
				numFilterConditions = 1u,
				filterCondition = num2,
				action = new FWPM_ACTION0
				{
					type = 4097u,
					filterTypeOrCallout = Guid.Empty
				},
				providerContextKey = Guid.Empty,
				reserved = IntPtr.Zero,
				filterId = 0uL,
				effectiveWeight = new FWP_VALUE0
				{
					type = 0u,
					value = IntPtr.Zero
				}
			};
			uint num3 = FwpmFilterAdd0(_engine, ref filter, IntPtr.Zero, out filterId);
			if (num3 != 0)
			{
				LastError = $"filter add rc=0x{num3:X8}";
				HelperLog.Warn($"wfp: filter add failed rc=0x{num3:X8} rule='{ruleName}'");
				return false;
			}
			return true;
		}
		finally
		{
			Marshal.FreeHGlobal(num2);
			Marshal.FreeHGlobal(num);
		}
	}

	[DllImport("fwpuclnt.dll")]
	private static extern uint FwpmEngineOpen0([MarshalAs(UnmanagedType.LPWStr)] string? serverName, uint authnService, nint authIdentity, ref FWPM_SESSION0 session, out nint engineHandle);

	[DllImport("fwpuclnt.dll")]
	private static extern uint FwpmEngineClose0(nint engineHandle);

	[DllImport("fwpuclnt.dll")]
	private static extern uint FwpmSubLayerAdd0(nint engineHandle, ref FWPM_SUBLAYER0 subLayer, nint sd);

	[DllImport("fwpuclnt.dll")]
	private static extern uint FwpmFilterAdd0(nint engineHandle, ref FWPM_FILTER0 filter, nint sd, out ulong id);

	[DllImport("fwpuclnt.dll")]
	private static extern uint FwpmFilterDeleteById0(nint engineHandle, ulong id);

	[DllImport("fwpuclnt.dll")]
	private static extern void FwpmFreeMemory0(ref nint p);

	[DllImport("fwpuclnt.dll", CharSet = CharSet.Unicode)]
	private static extern uint FwpmGetAppIdFromFileName0([MarshalAs(UnmanagedType.LPWStr)] string fileName, out nint appId);
}
