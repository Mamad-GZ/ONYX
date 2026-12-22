using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class GpuHotspotEngine
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumGpusDelegate([Out] nint[] handles, out int count);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int ArchDelegate(nint gpu, ref ArchInfo info);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int RegOpDelegate(nint gpu, nint data);

	private struct ArchInfo
	{
		public uint Version;

		public uint Architecture;

		public uint Implementation;

		public uint Revision;
	}

	private const uint FnInitialize = 22079528u;

	private const uint FnEnumPhysicalGPUs = 3853292063u;

	private const uint FnGetArchInfo = 3626392868u;

	private const uint FnRegisterOp = 783532352u;

	internal const uint RegHotspotAggregated = 11340448u;

	internal const uint ArchBlackwell = 432u;

	private const ushort RegOpRead = 1;

	private const ushort RegOp32Bit = 4;

	private const ushort RegOpGlobal = 16;

	private const int OpSize = 24;

	private const int OpCapacity = 256;

	private const int DataSize = 6152;

	private const int GiveUpAfterFailures = 10;

	private static readonly object _gate = new object();

	private static InitDelegate? _init;

	private static EnumGpusDelegate? _enum;

	private static ArchDelegate? _arch;

	private static RegOpDelegate? _regOp;

	private static string? _unsupported;

	private static bool _everOk;

	private static int _failRun;

	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern nint QueryInterface(uint id);

	public static float? ReadC(out string fail, out bool firstOk)
	{
		firstOk = false;
		lock (_gate)
		{
			string unsupported = _unsupported;
			if (unsupported != null)
			{
				fail = unsupported;
				return null;
			}
			try
			{
				if (!Bind(out fail))
				{
					return null;
				}
				if (_init() != 0)
				{
					fail = "NvAPI_Initialize failed";
					return null;
				}
				nint[] array = new nint[64];
				int num = _enum(array, out var count);
				if (num != 0 || count <= 0)
				{
					fail = $"EnumPhysicalGPUs rc={num} count={count}";
					return null;
				}
				nint gpu = IntPtr.Zero;
				int num2 = 0;
				List<string> list = new List<string>(count);
				for (int i = 0; i < count && i < array.Length; i++)
				{
					ArchInfo info = new ArchInfo
					{
						Version = (uint)(Marshal.SizeOf<ArchInfo>() | 0x20000)
					};
					int num3 = _arch(array[i], ref info);
					if (num3 != 0)
					{
						fail = $"GetArchInfo rc={num3} on gpu {i}";
						return null;
					}
					list.Add($"0x{info.Architecture:X}");
					if (IsBlackwell(info.Architecture))
					{
						num2++;
						gpu = array[i];
					}
				}
				if (num2 == 0)
				{
					return Latch("no Blackwell GPU (arch " + string.Join(",", list) + ")", out fail);
				}
				if (num2 > 1)
				{
					return Latch($"{num2} Blackwell GPUs — cannot tell which one the app shows", out fail);
				}
				int num4 = ReadRegister(gpu, 11340448u, out var value, out var opStatus);
				if (num4 != 0 || opStatus != 0)
				{
					return Failed($"RegisterOp(0x{11340448u:X}) rc={num4} status={opStatus}", out fail);
				}
				float? num5 = Decode(value);
				if (num5.HasValue)
				{
					float valueOrDefault = num5.GetValueOrDefault();
					firstOk = !_everOk;
					_everOk = true;
					_failRun = 0;
					fail = "";
					return valueOrDefault;
				}
				return Failed($"implausible raw 0x{value:X8}", out fail);
			}
			catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is BadImageFormatException) ? true : false)
			{
				return Latch("nvapi64 unavailable (" + ex.GetType().Name + ")", out fail);
			}
			catch (Exception ex2)
			{
				return Failed(ex2.GetType().Name, out fail);
			}
		}
	}

	internal static bool IsBlackwell(uint arch)
	{
		return (arch & 0xFFFFFFF0u) == 432;
	}

	internal static float? Decode(ulong raw)
	{
		if ((raw & 0xFFFF0000u) == 3135176704u)
		{
			return null;
		}
		float num = (float)(raw & 0xFFFF) / 256f;
		if (!(num >= 10f) || !(num < 130f))
		{
			return null;
		}
		return num;
	}

	private static bool Bind(out string fail)
	{
		fail = "";
		if (_regOp != null)
		{
			return true;
		}
		_init = Get<InitDelegate>(22079528u);
		_enum = Get<EnumGpusDelegate>(3853292063u);
		_arch = Get<ArchDelegate>(3626392868u);
		RegOpDelegate regOpDelegate = Get<RegOpDelegate>(783532352u);
		if (_init == null || _enum == null || _arch == null || regOpDelegate == null)
		{
			Latch("QueryInterface returned null (" + ((regOpDelegate == null) ? "RegisterOp" : "core NVAPI") + ")", out fail);
			return false;
		}
		_regOp = regOpDelegate;
		return true;
	}

	private static T? Get<T>(uint id) where T : Delegate
	{
		nint num = QueryInterface(id);
		if (num != IntPtr.Zero)
		{
			return Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		return null;
	}

	private static int ReadRegister(nint gpu, uint offset, out ulong value, out ushort opStatus)
	{
		byte[] array = new byte[6152];
		Span<byte> destination = array.AsSpan();
		BinaryPrimitives.WriteUInt32LittleEndian(destination, 71688u);
		ref Span<byte> reference = ref destination;
		BinaryPrimitives.WriteUInt32LittleEndian(reference.Slice(4, reference.Length - 4), 1u);
		reference = ref destination;
		BinaryPrimitives.WriteUInt16LittleEndian(reference.Slice(8, reference.Length - 8), 21);
		reference = ref destination;
		BinaryPrimitives.WriteUInt32LittleEndian(reference.Slice(12, reference.Length - 12), offset);
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		int result;
		try
		{
			result = _regOp(gpu, gCHandle.AddrOfPinnedObject());
		}
		finally
		{
			gCHandle.Free();
		}
		opStatus = BinaryPrimitives.ReadUInt16LittleEndian(array.AsSpan(10));
		value = BinaryPrimitives.ReadUInt64LittleEndian(array.AsSpan(24));
		return result;
	}

	private static float? Latch(string why, out string fail)
	{
		_unsupported = why;
		fail = why;
		return null;
	}

	private static float? Failed(string why, out string fail)
	{
		fail = why;
		if (!_everOk && ++_failRun >= 10)
		{
			return Latch($"{why} ×{_failRun}, never succeeded", out fail);
		}
		return null;
	}
}
