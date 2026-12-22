using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuPowerLimit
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

	public sealed record PowerState(int CurrentPcm, int MinPcm, int DefaultPcm, int MaxPcm, uint PolicyId)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAf());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAG());
			builder.Append(CurrentPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAg());
			builder.Append(MinPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAH());
			builder.Append(DefaultPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAh());
			builder.Append(MaxPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GAI());
			builder.Append(PolicyId.ToString());
			return true;
		}
	}

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnPowerPoliciesGetInfo = 874540422u;

	private const uint FnPowerPoliciesGetStatus = 1888575857u;

	private const uint FnPowerPoliciesSetStatus = 2912286189u;

	private const int PcmSanityMin = 20000;

	private const int PcmSanityMax = 250000;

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
		InitDelegate @delegate = GetDelegate<InitDelegate>(22079528u);
		if (@delegate == null || @delegate() != 0)
		{
			return IntPtr.Zero;
		}
		EnumGpusDelegate delegate2 = GetDelegate<EnumGpusDelegate>(3853292063u);
		if (delegate2 == null)
		{
			return IntPtr.Zero;
		}
		nint[] array = new nint[64];
		if (delegate2(array, out var count) != 0 || count <= 0)
		{
			return IntPtr.Zero;
		}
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
			PoliciesDelegate @delegate = GetDelegate<PoliciesDelegate>(874540422u);
			PoliciesDelegate delegate2 = GetDelegate<PoliciesDelegate>(1888575857u);
			if (@delegate == null || delegate2 == null)
			{
				return null;
			}
			PowerPoliciesInfoV1 powerPoliciesInfoV = default(PowerPoliciesInfoV1);
			powerPoliciesInfoV.Version = MakeVersion<PowerPoliciesInfoV1>(1);
			powerPoliciesInfoV.Entries = new PowerPolicyInfoEntry[4];
			PowerPoliciesInfoV1 data = powerPoliciesInfoV;
			if (!Call(@delegate, num, ref data) || data.Count == 0)
			{
				return null;
			}
			PowerPolicyInfoEntry powerPolicyInfoEntry = data.Entries[0];
			PowerPoliciesStatusV1 powerPoliciesStatusV = default(PowerPoliciesStatusV1);
			powerPoliciesStatusV.Version = MakeVersion<PowerPoliciesStatusV1>(1);
			powerPoliciesStatusV.Entries = new PowerPolicyStatusEntry[4];
			PowerPoliciesStatusV1 data2 = powerPoliciesStatusV;
			if (!Call(delegate2, num, ref data2) || data2.Count == 0)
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
			PoliciesDelegate @delegate = GetDelegate<PoliciesDelegate>(2912286189u);
			if (num == IntPtr.Zero || @delegate == null)
			{
				return false;
			}
			PowerPoliciesStatusV1 powerPoliciesStatusV = default(PowerPoliciesStatusV1);
			powerPoliciesStatusV.Version = MakeVersion<PowerPoliciesStatusV1>(1);
			powerPoliciesStatusV.Count = 1u;
			powerPoliciesStatusV.Entries = new PowerPolicyStatusEntry[4];
			PowerPoliciesStatusV1 data = powerPoliciesStatusV;
			data.Entries[0].PolicyId = powerState.PolicyId;
			data.Entries[0].PowerTargetPcm = (uint)powerTargetPcm;
			return Call(@delegate, num, ref data);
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
}
