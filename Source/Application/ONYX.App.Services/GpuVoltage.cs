using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuVoltage
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int DInit();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int DEnumGpus([Out] nint[] h, out int n);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int DVoltStatus(nint gpu, ref VoltStatus s);

	private struct VoltStatus
	{
		public uint Version;

		public uint Flags;

		public uint R0;

		public uint R1;

		public uint R2;

		public uint R3;

		public uint R4;

		public uint R5;

		public uint R6;

		public uint R7;

		public uint ValueUv;

		public uint S0;

		public uint S1;

		public uint S2;

		public uint S3;

		public uint S4;

		public uint S5;

		public uint S6;

		public uint S7;
	}

	private static DVoltStatus? _call;

	private static nint _gpu;

	private static bool _tried;

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	public static float? ReadCoreMv()
	{
		if (!_tried)
		{
			_tried = true;
			try
			{
				nint num = QueryInterface(22079528u);
				nint num2 = QueryInterface(3853292063u);
				nint num3 = QueryInterface(1180670927u);
				if (num == IntPtr.Zero || num2 == IntPtr.Zero || num3 == IntPtr.Zero)
				{
					return null;
				}
				((DInit)Marshal.GetDelegateForFunctionPointer(num, typeof(DInit)))();
				nint[] array = new nint[64];
				((DEnumGpus)Marshal.GetDelegateForFunctionPointer(num2, typeof(DEnumGpus)))(array, out var n);
				if (n <= 0)
				{
					return null;
				}
				_gpu = array[0];
				_call = (DVoltStatus)Marshal.GetDelegateForFunctionPointer(num3, typeof(DVoltStatus));
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQB());
			}
			catch
			{
				_call = null;
			}
		}
		if (_call == null)
		{
			return null;
		}
		try
		{
			VoltStatus voltStatus = default(VoltStatus);
			voltStatus.Version = (uint)Marshal.SizeOf<VoltStatus>() | 0x10000u;
			VoltStatus s = voltStatus;
			if (_call(_gpu, ref s) != 0 || s.ValueUv == 0)
			{
				return null;
			}
			return (float)s.ValueUv / 1000f;
		}
		catch
		{
			return null;
		}
	}

	public static float? SampleMedianMv(int samples = 5, int gapMs = 150)
	{
		List<float> list = new List<float>(samples);
		for (int i = 0; i < samples; i++)
		{
			float? num = ReadCoreMv();
			if (num.HasValue)
			{
				float valueOrDefault = num.GetValueOrDefault();
				list.Add(valueOrDefault);
			}
			if (i < samples - 1)
			{
				Thread.Sleep(gapMs);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort();
		return list[list.Count / 2];
	}
}
