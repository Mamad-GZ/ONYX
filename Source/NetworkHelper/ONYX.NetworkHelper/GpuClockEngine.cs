using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class GpuClockEngine
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumGpusDelegate([Out] nint[] handles, out int count);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int Pstates20Delegate(nint gpu, nint data);

	public sealed record ClockState(int DeltaKhz, int MinKhz, int MaxKhz, bool Editable);

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnGetPstates20 = 1878528531u;

	private const uint FnSetPstates20 = 256749163u;

	private const int HeaderSize = 20;

	private const int ClockEntrySize = 44;

	private const int VoltEntrySize = 24;

	private const int PstateStride = 456;

	private const int V1Size = 7316;

	private const int V2OvSize = 84;

	private const int V2Size = 7400;

	private const int GpuDomainId = 0;

	private const int MemDomainId = 4;

	public const int SafetyCapKhz = 300000;

	public const int MemSafetyCapKhz = 3000000;

	private static int _coreProvider;

	private static int _memProvider;

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	private static nint QueryInterfaceSafe(uint id, out string? loadFail)
	{
		loadFail = null;
		try
		{
			return QueryInterface(id);
		}
		catch (DllNotFoundException)
		{
			loadFail = "nvapi64.dll not loadable (no NVIDIA driver?)";
		}
		catch (EntryPointNotFoundException)
		{
			loadFail = "nvapi_QueryInterface export missing";
		}
		catch (Exception ex3)
		{
			loadFail = "QueryInterface threw " + ex3.GetType().Name;
		}
		return IntPtr.Zero;
	}

	private static T? GetDelegateEx<T>(uint id, string name, out string fail) where T : Delegate
	{
		fail = "";
		nint num = QueryInterfaceSafe(id, out string loadFail);
		if (loadFail != null)
		{
			fail = name + ": " + loadFail;
			return null;
		}
		if (num == IntPtr.Zero)
		{
			fail = name + ": interface not exposed by this driver (QueryInterface=NULL)";
			return null;
		}
		try
		{
			return Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		catch (Exception ex)
		{
			fail = name + ": delegate bind failed (" + ex.GetType().Name + ")";
			return null;
		}
	}

	private static T? GetDelegate<T>(uint id) where T : Delegate
	{
		string fail;
		return GetDelegateEx<T>(id, "fn", out fail);
	}

	private static nint FirstGpuEx(out string fail)
	{
		int? physicalGpuCount;
		return FirstGpuEx(out fail, out physicalGpuCount);
	}

	private static nint FirstGpuEx(out string fail, out int? physicalGpuCount)
	{
		physicalGpuCount = null;
		InitDelegate delegateEx = GetDelegateEx<InitDelegate>(22079528u, "NvAPI_Initialize", out fail);
		if (delegateEx == null)
		{
			return IntPtr.Zero;
		}
		int num = delegateEx();
		if (num != 0)
		{
			fail = $"NvAPI_Initialize rc={num}";
			return IntPtr.Zero;
		}
		EnumGpusDelegate delegateEx2 = GetDelegateEx<EnumGpusDelegate>(3853292063u, "EnumPhysicalGPUs", out fail);
		if (delegateEx2 == null)
		{
			return IntPtr.Zero;
		}
		nint[] array = new nint[64];
		int num2 = delegateEx2(array, out var count);
		if (num2 != 0)
		{
			fail = $"EnumPhysicalGPUs rc={num2}";
			return IntPtr.Zero;
		}
		if (count <= 0)
		{
			fail = "EnumPhysicalGPUs returned 0 GPUs";
			return IntPtr.Zero;
		}
		if (count <= array.Length)
		{
			physicalGpuCount = count;
		}
		if (count > 1)
		{
			fail = $"⚠ NVAPI sees {count} GPUs and this path still writes to index 0 — " + "if the benchmarked card is not index 0, the write lands on the wrong GPU";
		}
		return array[0];
	}

	private static nint FirstGpu()
	{
		string fail;
		return FirstGpuEx(out fail);
	}

	internal static int? PhysicalGpuCountForRecovery(out string fail)
	{
		FirstGpuEx(out fail, out var physicalGpuCount);
		return physicalGpuCount;
	}

	private static ref int ProviderOf(int domain)
	{
		if (domain != 4)
		{
			return ref _coreProvider;
		}
		return ref _memProvider;
	}

	public static string ProviderName(int domain)
	{
		return ProviderOf(domain) switch
		{
			1 => "nvml-offsets", 
			2 => "pstates20", 
			_ => "unset", 
		};
	}

	public static ClockState? ReadBestEx(int domain, out string via, out string fail)
	{
		ref int reference = ref ProviderOf(domain);
		if (reference == 1)
		{
			via = "nvml-offsets";
			return NvmlClockEngine.Read(domain, out fail);
		}
		if (reference == 2)
		{
			via = "pstates20";
			return ReadEx(domain, out fail);
		}
		ClockState clockState = NvmlClockEngine.Read(domain, out string fail2);
		if ((object)clockState != null)
		{
			reference = 1;
			via = "nvml-offsets";
			fail = "";
			HelperLog.Info($"hwopt: clock provider pinned for domain {domain}: nvml-offsets");
			return clockState;
		}
		ClockState clockState2 = ReadEx(domain, out string fail3);
		if ((object)clockState2 != null)
		{
			reference = 2;
			via = "pstates20";
			fail = "";
			HelperLog.Info($"hwopt: clock provider pinned for domain {domain}: pstates20 (nvml: {fail2})");
			return clockState2;
		}
		via = "none";
		fail = "nvml-offsets: " + fail2 + " · pstates20: " + fail3;
		return null;
	}

	public static bool SetBest(int deltaKhz, int domain, out string via, out string fail)
	{
		if (ProviderOf(domain) == 0)
		{
			ReadBestEx(domain, out string _, out string _);
		}
		if (ProviderOf(domain) == 1)
		{
			via = "nvml-offsets";
			ClockState clockState = NvmlClockEngine.Read(domain, out string fail3);
			if ((object)clockState == null || !clockState.Editable)
			{
				fail = "pre-write read failed (" + fail3 + ")";
				return false;
			}
			int num = ((domain == 4) ? 3000000 : 300000);
			return NvmlClockEngine.Set(Math.Clamp(deltaKhz, Math.Max(clockState.MinKhz, -num), Math.Min(clockState.MaxKhz, num)), domain, out fail);
		}
		via = "pstates20";
		fail = "";
		bool flag = Set(deltaKhz, domain);
		if (!flag)
		{
			fail = "pstates20 set failed";
		}
		return flag;
	}

	public static ClockState? Read(int domain = 0)
	{
		string fail;
		return ReadEx(domain, out fail);
	}

	public static ClockState? ReadEx(int domain, out string fail)
	{
		fail = "";
		try
		{
			nint num = FirstGpuEx(out fail);
			if (num == IntPtr.Zero)
			{
				if (fail.Length == 0)
				{
					fail = "no GPU handle";
				}
				return null;
			}
			Pstates20Delegate delegateEx = GetDelegateEx<Pstates20Delegate>(1878528531u, "pstates20 get(0x6FF81213)", out fail);
			if (delegateEx == null)
			{
				return null;
			}
			List<string> list = new List<string>(2);
			(int, uint)[] array = new (int, uint)[2]
			{
				(7400, 2u),
				(7316, 1u)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, uint) tuple = array[i];
				int item = tuple.Item1;
				uint item2 = tuple.Item2;
				nint num2 = Marshal.AllocHGlobal(item);
				try
				{
					for (int j = 0; j < item; j += 8)
					{
						Marshal.WriteInt64(num2, Math.Min(j, item - 8), 0L);
					}
					Marshal.WriteInt32(num2, 0, (int)(item | (item2 << 16)));
					int num3 = delegateEx(num, num2);
					if (num3 != 0)
					{
						list.Add($"v{item2} rc={num3}");
						continue;
					}
					return ParseStateEx(num2, domain, out fail);
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
				}
			}
			fail = "pstates20 get rejected both layouts: " + string.Join(", ", list);
			return null;
		}
		catch (Exception ex)
		{
			fail = "exception " + ex.GetType().Name + ": " + ex.Message;
			return null;
		}
	}

	public static void LogPstateSurvey()
	{
		try
		{
			nint num = FirstGpuEx(out string fail);
			if (num == IntPtr.Zero)
			{
				HelperLog.Info("nvapi probe: pstate survey skipped — " + ((fail.Length > 0) ? fail : "no GPU handle"));
				return;
			}
			Pstates20Delegate delegateEx = GetDelegateEx<Pstates20Delegate>(1878528531u, "pstates20 get(0x6FF81213)", out string fail2);
			if (delegateEx == null)
			{
				HelperLog.Info("nvapi probe: pstate survey skipped — " + fail2);
				return;
			}
			(int, uint)[] array = new (int, uint)[2]
			{
				(7400, 2u),
				(7316, 1u)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, uint) tuple = array[i];
				int item = tuple.Item1;
				uint item2 = tuple.Item2;
				nint num2 = Marshal.AllocHGlobal(item);
				try
				{
					for (int j = 0; j < item; j += 8)
					{
						Marshal.WriteInt64(num2, Math.Min(j, item - 8), 0L);
					}
					Marshal.WriteInt32(num2, 0, (int)(item | (item2 << 16)));
					if (delegateEx(num, num2) != 0)
					{
						continue;
					}
					int num3 = Marshal.ReadInt32(num2, 8);
					int num4 = Marshal.ReadInt32(num2, 12);
					bool flag = ((num3 < 1 || num3 > 16) ? true : false);
					bool flag2 = flag;
					if (!flag2)
					{
						bool flag3 = ((num4 < 1 || num4 > 8) ? true : false);
						flag2 = flag3;
					}
					if (flag2)
					{
						HelperLog.Info($"nvapi probe: pstate survey — header sanity failed (numPstates={num3}, numClocks={num4})");
						return;
					}
					List<string> list = new List<string>();
					for (int k = 0; k < num3; k++)
					{
						int num5 = 20 + k * 456;
						int value = Marshal.ReadInt32(num2, num5);
						for (int l = 0; l < num4; l++)
						{
							int num6 = num5 + 8 + l * 44;
							int value2 = Marshal.ReadInt32(num2, num6);
							int num7 = Marshal.ReadInt32(num2, num6 + 12);
							if (num7 != 0)
							{
								list.Add($"P{value}/domain{value2}={num7 / 1000:+#;-#;0}MHz");
							}
						}
					}
					HelperLog.Info($"nvapi probe: pstate survey (v{item2}, {num3} pstates × {num4} clocks) — " + ((list.Count == 0) ? "every offset on every pstate is zero" : (string.Join(" · ", list) + "  ⚠ read-only, nothing is cleared")));
					return;
				}
				finally
				{
					Marshal.FreeHGlobal(num2);
				}
			}
			HelperLog.Info("nvapi probe: pstate survey — pstates20 get rejected both layouts");
		}
		catch (Exception ex)
		{
			HelperLog.Info("nvapi probe: pstate survey threw " + ex.GetType().Name);
		}
	}

	private static ClockState? ParseStateEx(nint buffer, int wantDomain, out string fail)
	{
		fail = "";
		int num = Marshal.ReadInt32(buffer, 8);
		int num2 = Marshal.ReadInt32(buffer, 12);
		bool flag = ((num < 1 || num > 16) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3 = ((num2 < 1 || num2 > 8) ? true : false);
			flag2 = flag3;
		}
		if (flag2)
		{
			fail = $"header sanity failed (numPstates={num}, numClocks={num2})";
			return null;
		}
		bool flag4 = false;
		List<int> list = new List<int>(8);
		for (int i = 0; i < num; i++)
		{
			int num3 = 20 + i * 456;
			if (Marshal.ReadInt32(buffer, num3) != 0)
			{
				continue;
			}
			flag4 = true;
			for (int j = 0; j < num2; j++)
			{
				int num4 = num3 + 8 + j * 44;
				int num5 = Marshal.ReadInt32(buffer, num4);
				if (num5 != wantDomain)
				{
					list.Add(num5);
					continue;
				}
				bool editable = (Marshal.ReadInt32(buffer, num4 + 8) & 1) != 0;
				int num6 = Marshal.ReadInt32(buffer, num4 + 12);
				int num7 = Marshal.ReadInt32(buffer, num4 + 16);
				int num8 = Marshal.ReadInt32(buffer, num4 + 20);
				int num9 = 6000000;
				if (num7 > 0 || num8 < 0 || num8 > num9 || num7 < -num9 || num6 < num7 || num6 > num8)
				{
					fail = $"range sanity failed (domain={wantDomain}, delta={num6}, min={num7}, max={num8})";
					return null;
				}
				return new ClockState(num6, num7, num8, editable);
			}
		}
		fail = (flag4 ? $"clock domain {wantDomain} not in P0 (saw: {string.Join(",", list)})" : "P0 pstate not found");
		return null;
	}

	public static bool Set(int deltaKhz, int domain = 0)
	{
		try
		{
			ClockState clockState = Read(domain);
			if ((object)clockState == null || !clockState.Editable)
			{
				return false;
			}
			int num = ((domain == 4) ? 3000000 : 300000);
			int val = Math.Clamp(deltaKhz, Math.Max(clockState.MinKhz, -num), Math.Min(clockState.MaxKhz, num));
			nint num2 = FirstGpu();
			Pstates20Delegate pstates20Delegate = GetDelegate<Pstates20Delegate>(256749163u);
			if (num2 == IntPtr.Zero || pstates20Delegate == null)
			{
				return false;
			}
			(int, uint)[] array = new (int, uint)[2]
			{
				(7400, 2u),
				(7316, 1u)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, uint) tuple = array[i];
				int item = tuple.Item1;
				uint item2 = tuple.Item2;
				nint num3 = Marshal.AllocHGlobal(item);
				try
				{
					for (int j = 0; j < item; j += 8)
					{
						Marshal.WriteInt64(num3, Math.Min(j, item - 8), 0L);
					}
					Marshal.WriteInt32(num3, 0, (int)(item | (item2 << 16)));
					Marshal.WriteInt32(num3, 8, 1);
					Marshal.WriteInt32(num3, 12, 1);
					int num4 = 20;
					Marshal.WriteInt32(num3, num4, 0);
					int num5 = num4 + 8;
					Marshal.WriteInt32(num3, num5, domain);
					Marshal.WriteInt32(num3, num5 + 12, val);
					if (pstates20Delegate(num2, num3) == 0)
					{
						return true;
					}
				}
				finally
				{
					Marshal.FreeHGlobal(num3);
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}
}
