using System;
using System.IO;
using System.Runtime.InteropServices;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public sealed class NvapiNative : INvapiApi
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate nint QueryInterfaceFn(uint id);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int InitializeFn();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int EnumPhysicalGpusFn([Out] nint[] handles, out int count);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int GetPciIdentifiersFn(nint gpu, out uint deviceId, out uint subSystemId, out uint revisionId, out uint extDeviceId);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int I2cExFn(nint gpu, nint info, nint unknown);

	public const string DllName = "nvapi64.dll";

	private const uint IdInitialize = 22079528u;

	private const uint IdEnumPhysicalGpus = 3853292063u;

	private const uint IdGetPciIdentifiers = 769635950u;

	private const uint IdI2cWriteEx = 674940506u;

	private const uint IdI2cReadEx = 1299908361u;

	private readonly QueryInterfaceFn? _query;

	private InitializeFn? _init;

	private EnumPhysicalGpusFn? _enum;

	private GetPciIdentifiersFn? _ids;

	private I2cExFn? _write;

	private I2cExFn? _read;

	private bool _ready;

	public string? LoadFailure { get; }

	public NvapiNative()
	{
		RgbHardwareGuard.OnConstruct("nvapi");
		string text = LibraryPath(Environment.SystemDirectory);
		if (!Path.IsPathFullyQualified(text))
		{
			LoadFailure = "system directory unavailable";
			return;
		}
		nint handle;
		try
		{
			handle = NativeLibrary.Load(text);
		}
		catch (Exception ex) when ((ex is DllNotFoundException || ex is BadImageFormatException) ? true : false)
		{
			LoadFailure = "library not loadable (" + ex.GetType().Name + ")";
			return;
		}
		if (!NativeLibrary.TryGetExport(handle, "nvapi_QueryInterface", out var address) || address == IntPtr.Zero)
		{
			LoadFailure = "nvapi_QueryInterface export missing";
		}
		else
		{
			_query = Marshal.GetDelegateForFunctionPointer<QueryInterfaceFn>(address);
		}
	}

	public static string LibraryPath(string systemDirectory)
	{
		return Path.Combine(systemDirectory ?? "", "nvapi64.dll");
	}

	public int Initialize()
	{
		if (_query == null)
		{
			return -910006;
		}
		if (_init == null)
		{
			_init = Resolve<InitializeFn>(22079528u);
		}
		if (_init == null)
		{
			return -910007;
		}
		int num = _init();
		if (num != 0)
		{
			return num;
		}
		if (_enum == null)
		{
			_enum = Resolve<EnumPhysicalGpusFn>(3853292063u);
		}
		if (_ids == null)
		{
			_ids = Resolve<GetPciIdentifiersFn>(769635950u);
		}
		if (_write == null)
		{
			_write = Resolve<I2cExFn>(674940506u);
		}
		if (_read == null)
		{
			_read = Resolve<I2cExFn>(1299908361u);
		}
		if (_enum == null || _ids == null || _write == null || _read == null)
		{
			return -910007;
		}
		_ready = true;
		return 0;
	}

	public int EnumPhysicalGpus(nint[] handles, out int count)
	{
		count = 0;
		if (!_ready || _enum == null)
		{
			return -910008;
		}
		if (handles == null || handles.Length != 64)
		{
			return -910002;
		}
		return _enum(handles, out count);
	}

	public int GetPciIdentifiers(nint gpuHandle, out uint deviceId, out uint subSystemId, out uint revisionId, out uint extDeviceId)
	{
		deviceId = (subSystemId = (revisionId = (extDeviceId = 0u)));
		if (!_ready || _ids == null)
		{
			return -910008;
		}
		if (gpuHandle == IntPtr.Zero)
		{
			return -910004;
		}
		return _ids(gpuHandle, out deviceId, out subSystemId, out revisionId, out extDeviceId);
	}

	public int I2CWriteEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data)
	{
		return CallI2c(_write, write: true, gpuHandle, info, reg, data);
	}

	public int I2CReadEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data)
	{
		return CallI2c(_read, write: false, gpuHandle, info, reg, data);
	}

	private int CallI2c(I2cExFn? fn, bool write, nint gpu, byte[] info, byte[]? reg, byte[] data)
	{
		if (!_ready || fn == null)
		{
			return -910008;
		}
		if (gpu == IntPtr.Zero)
		{
			return -910004;
		}
		if (info == null || data == null || !NvI2cInfo.Validate(info, reg, data, write, out string _))
		{
			return -910009;
		}
		uint[] value = new uint[1];
		GCHandle gCHandle = default;
		GCHandle gCHandle2 = default;
		GCHandle gCHandle3 = default;
		GCHandle gCHandle4 = default;
		try
		{
			gCHandle = GCHandle.Alloc(info, GCHandleType.Pinned);
			gCHandle3 = GCHandle.Alloc(data, GCHandleType.Pinned);
			gCHandle4 = GCHandle.Alloc(value, GCHandleType.Pinned);
			if (reg != null)
			{
				gCHandle2 = GCHandle.Alloc(reg, GCHandleType.Pinned);
			}
			NvI2cInfo.SetPointers(info, (reg == null) ? IntPtr.Zero : gCHandle2.AddrOfPinnedObject(), gCHandle3.AddrOfPinnedObject());
			return fn(gpu, gCHandle.AddrOfPinnedObject(), gCHandle4.AddrOfPinnedObject());
		}
		finally
		{
			NvI2cInfo.ClearPointers(info);
			if (gCHandle2.IsAllocated)
			{
				gCHandle2.Free();
			}
			if (gCHandle4.IsAllocated)
			{
				gCHandle4.Free();
			}
			if (gCHandle3.IsAllocated)
			{
				gCHandle3.Free();
			}
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
	}

	private T? Resolve<T>(uint id) where T : Delegate
	{
		if (_query == null)
		{
			return null;
		}
		nint num = _query(id);
		if (num != IntPtr.Zero)
		{
			return Marshal.GetDelegateForFunctionPointer<T>(num);
		}
		return null;
	}
}
