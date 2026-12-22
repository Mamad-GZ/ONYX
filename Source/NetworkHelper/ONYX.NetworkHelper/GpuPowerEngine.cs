using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class GpuPowerEngine
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumGpusDelegate([Out] nint[] handles, out int count);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int PoliciesDelegate(nint gpu, nint data);

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerPolicyInfoEntry
	{
		public uint PolicyId;

		public uint Unused1;

		public uint Unused2;

		public uint MinPowerPcm;

		public uint Unused3;

		public uint Unused4;

		public uint DefaultPowerPcm;

		public uint Unused5;

		public uint Unused6;

		public uint MaxPowerPcm;

		public uint Unused7;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerPoliciesInfoV1
	{
		public uint Version;

		public byte Valid;

		public byte Count;

		public ushort Unused;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public PowerPolicyInfoEntry[] Entries;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerPolicyStatusEntry
	{
		public uint PolicyId;

		public uint Unused1;

		public uint PowerTargetPcm;

		public uint Unused2;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerPoliciesStatusV1
	{
		public uint Version;

		public uint Count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public PowerPolicyStatusEntry[] Entries;
	}

	public sealed record PowerState(int CurrentPcm, int MinPcm, int DefaultPcm, int MaxPcm, uint PolicyId);

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerTopologyEntry
	{
		public uint Domain;

		public uint Unused1;

		public uint PowerPcm;

		public uint Unused2;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerTopologyStatusV1
	{
		public uint Version;

		public uint Count;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public PowerTopologyEntry[] Entries;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct PowerTopologyStatusV1B
	{
		public uint Version;

		public uint Count;

		public uint Unused;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public PowerTopologyEntry[] Entries;
	}

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnPowerPoliciesGetInfo = 874540422u;

	private const uint FnPowerPoliciesGetStatus = 1888575857u;

	private const uint FnPowerPoliciesSetStatus = 2912286189u;

	private const uint FnClientPowerTopologyGetStatus = 3989791310u;

	private const int PcmSanityMin = 20000;

	private const int PcmSanityMax = 250000;

	private static int _topologyLayout = -1;

	internal static int LastGpuCount { get; private set; }

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	private static uint MakeVersion<T>(int ver)
	{
		return (uint)(Marshal.SizeOf<T>() | (ver << 16));
	}

	private static T? GetDelegate<T>(uint id) where T : Delegate
	{
		try
		{
			nint num = QueryInterface(id);
			return (num == IntPtr.Zero) ? null : Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		catch
		{
			return null;
		}
	}

	private static nint FirstGpu()
	{
		InitDelegate initDelegate = GetDelegate<InitDelegate>(22079528u);
		if (initDelegate == null || initDelegate() != 0)
		{
			return IntPtr.Zero;
		}
		EnumGpusDelegate enumGpusDelegate = GetDelegate<EnumGpusDelegate>(3853292063u);
		if (enumGpusDelegate == null)
		{
			return IntPtr.Zero;
		}
		nint[] array = new nint[64];
		if (enumGpusDelegate(array, out var count) != 0 || count <= 0)
		{
			return IntPtr.Zero;
		}
		LastGpuCount = count;
		return array[0];
	}

	private static bool Call<T>(PoliciesDelegate fn, nint gpu, ref T data) where T : struct
	{
		nint num = Marshal.AllocHGlobal(Marshal.SizeOf<T>());
		try
		{
			Marshal.StructureToPtr(data, num, fDeleteOld: false);
			if (fn(gpu, num) != 0)
			{
				return false;
			}
			data = Marshal.PtrToStructure<T>(num);
			return true;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	public static PowerState? Read()
	{
		try
		{
			nint num = FirstGpu();
			if (num == IntPtr.Zero)
			{
				return null;
			}
			PoliciesDelegate policiesDelegate = GetDelegate<PoliciesDelegate>(874540422u);
			PoliciesDelegate policiesDelegate2 = GetDelegate<PoliciesDelegate>(1888575857u);
			if (policiesDelegate == null || policiesDelegate2 == null)
			{
				return null;
			}
			PowerPoliciesInfoV1 data = new PowerPoliciesInfoV1
			{
				Version = MakeVersion<PowerPoliciesInfoV1>(1),
				Entries = new PowerPolicyInfoEntry[4]
			};
			if (!Call(policiesDelegate, num, ref data) || data.Count == 0)
			{
				return null;
			}
			PowerPolicyInfoEntry powerPolicyInfoEntry = data.Entries[0];
			PowerPoliciesStatusV1 data2 = new PowerPoliciesStatusV1
			{
				Version = MakeVersion<PowerPoliciesStatusV1>(1),
				Entries = new PowerPolicyStatusEntry[4]
			};
			if (!Call(policiesDelegate2, num, ref data2) || data2.Count == 0)
			{
				return null;
			}
			int powerTargetPcm = (int)data2.Entries[0].PowerTargetPcm;
			if (!InRange(powerPolicyInfoEntry.MinPowerPcm) || !InRange(powerPolicyInfoEntry.DefaultPowerPcm) || !InRange(powerPolicyInfoEntry.MaxPowerPcm) || !InRange((uint)powerTargetPcm) || powerPolicyInfoEntry.MinPowerPcm > powerPolicyInfoEntry.DefaultPowerPcm || powerPolicyInfoEntry.DefaultPowerPcm > powerPolicyInfoEntry.MaxPowerPcm)
			{
				return null;
			}
			return new PowerState(powerTargetPcm, (int)powerPolicyInfoEntry.MinPowerPcm, (int)powerPolicyInfoEntry.DefaultPowerPcm, (int)powerPolicyInfoEntry.MaxPowerPcm, data2.Entries[0].PolicyId);
		}
		catch
		{
			return null;
		}
	}

	public static bool Set(int targetPcm)
	{
		try
		{
			PowerState powerState = Read();
			if ((object)powerState == null)
			{
				return false;
			}
			int powerTargetPcm = Math.Clamp(targetPcm, powerState.MinPcm, powerState.MaxPcm);
			nint num = FirstGpu();
			PoliciesDelegate policiesDelegate = GetDelegate<PoliciesDelegate>(2912286189u);
			if (num == IntPtr.Zero || policiesDelegate == null)
			{
				return false;
			}
			PowerPoliciesStatusV1 data = new PowerPoliciesStatusV1
			{
				Version = MakeVersion<PowerPoliciesStatusV1>(1),
				Count = 1u,
				Entries = new PowerPolicyStatusEntry[4]
			};
			data.Entries[0].PolicyId = powerState.PolicyId;
			data.Entries[0].PowerTargetPcm = (uint)powerTargetPcm;
			return Call(policiesDelegate, num, ref data);
		}
		catch
		{
			return false;
		}
	}

	private static bool InRange(uint pcm)
	{
		if (pcm >= 20000)
		{
			return pcm <= 250000;
		}
		return false;
	}

	public static int? ReadUsagePcm(out string fail)
	{
		fail = "";
		if (_topologyLayout == 0)
		{
			fail = "unsupported (probed earlier)";
			return null;
		}
		try
		{
			nint num = FirstGpu();
			if (num == IntPtr.Zero)
			{
				fail = "no nvapi gpu";
				return null;
			}
			PoliciesDelegate policiesDelegate = GetDelegate<PoliciesDelegate>(3989791310u);
			if (policiesDelegate == null)
			{
				_topologyLayout = 0;
				fail = "QueryInterface(ClientPowerTopologyGetStatus) = null";
				return null;
			}
			int topologyLayout = _topologyLayout;
			if ((topologyLayout == -1 || topologyLayout == 1) ? true : false)
			{
				PowerTopologyStatusV1 data = new PowerTopologyStatusV1
				{
					Version = MakeVersion<PowerTopologyStatusV1>(1),
					Entries = new PowerTopologyEntry[4]
				};
				if (Call(policiesDelegate, num, ref data))
				{
					int? num2 = PickUsage(data.Count, data.Entries);
					if (num2.HasValue)
					{
						int valueOrDefault = num2.GetValueOrDefault();
						_topologyLayout = 1;
						return valueOrDefault;
					}
				}
			}
			topologyLayout = _topologyLayout;
			if ((topologyLayout == -1 || topologyLayout == 2) ? true : false)
			{
				PowerTopologyStatusV1B data2 = new PowerTopologyStatusV1B
				{
					Version = MakeVersion<PowerTopologyStatusV1B>(1),
					Entries = new PowerTopologyEntry[4]
				};
				if (Call(policiesDelegate, num, ref data2))
				{
					int? num2 = PickUsage(data2.Count, data2.Entries);
					if (num2.HasValue)
					{
						int valueOrDefault2 = num2.GetValueOrDefault();
						_topologyLayout = 2;
						return valueOrDefault2;
					}
				}
			}
			if (_topologyLayout == -1)
			{
				_topologyLayout = 0;
			}
			fail = "no layout accepted by the driver";
			return null;
		}
		catch (Exception ex)
		{
			_topologyLayout = 0;
			fail = ex.GetType().Name;
			return null;
		}
	}

	private static int? PickUsage(uint count, PowerTopologyEntry[] entries)
	{
		if (count == 0 || count > 4)
		{
			return null;
		}
		int? result = null;
		for (int i = 0; i < count; i++)
		{
			PowerTopologyEntry powerTopologyEntry = entries[i];
			if (powerTopologyEntry.Domain <= 1 && powerTopologyEntry.PowerPcm != 0 && powerTopologyEntry.PowerPcm <= 300000)
			{
				if (powerTopologyEntry.Domain == 0)
				{
					return (int)powerTopologyEntry.PowerPcm;
				}
				int valueOrDefault = result.GetValueOrDefault();
				if (!result.HasValue)
				{
					valueOrDefault = (int)powerTopologyEntry.PowerPcm;
					result = valueOrDefault;
				}
			}
		}
		return result;
	}
}
