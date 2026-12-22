using System;
using System.Runtime.InteropServices;
using System.Threading;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

internal sealed class AdlNativeApi : IAdlApi, IDisposable
{
	private static class Native
	{
		internal delegate nint AllocCallback(int size);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Main_ControlX2_Create(AllocCallback callback, int enumConnectedAdapters, out nint context, int threadingModel);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Main_Control_Destroy(nint context);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Adapter_NumberOfAdapters_Get(nint context, out int count);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Adapter_AdapterInfo_Get(nint context, nint info, int inputSize);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Adapter_AdapterInfoX4_Get(nint context, int adapterIndex, out int count, out nint infoX2);

		[DllImport("atiadlxx.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
		[DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
		internal static extern int ADL2_Display_WriteAndReadI2C(nint context, int adapterIndex, ref AdlI2cRecord request);
	}

	public const string LibraryName = "atiadlxx.dll";

	public const int RequiredThreadingModel = 1;

	private const int AdlErrInvalidParam = -3;

	private const int AdlErrNullPointer = -9;

	private static readonly Native.AllocCallback Alloc = AllocCoTask;

	private readonly object _sync;

	private nint _ctx;

	private int _ownerThread;

	private bool _destroyed;

	public AdlNativeApi()
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUs());
		_sync = new object();
	}

	public int CreateContext(int enumConnectedAdapters, int threadingModel)
	{
		if (enumConnectedAdapters != 1 || threadingModel != 1)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpv() + enumConnectedAdapters + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + threadingModel);
			return -3;
		}
		if (!Environment.Is64BitProcess)
		{
			throw new PlatformNotSupportedException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpW());
		}
		if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpw(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpX());
			return -3;
		}
		lock (_sync)
		{
			if (_destroyed || _ctx != IntPtr.Zero)
			{
				return -3;
			}
			nint context;
			int num = Native.ADL2_Main_ControlX2_Create(Alloc, 1, out context, 1);
			if (num != 0)
			{
				return num;
			}
			if (context == IntPtr.Zero)
			{
				return -9;
			}
			_ctx = context;
			_ownerThread = Environment.CurrentManagedThreadId;
			return 0;
		}
	}

	public int AdapterCount(out int count)
	{
		count = 0;
		lock (_sync)
		{
			if (!ReadyLocked())
			{
				return -920003;
			}
			return Native.ADL2_Adapter_NumberOfAdapters_Get(_ctx, out count);
		}
	}

	public unsafe int AdapterInfo(int count, out byte[] records, out int stride)
	{
		records = Array.Empty<byte>();
		stride = 0;
		if (count <= 0 || count > 64)
		{
			return -3;
		}
		lock (_sync)
		{
			if (!ReadyLocked())
			{
				return -920003;
			}
			byte[] array = new byte[count * 1572];
			for (int i = 0; i < count; i++)
			{
				BitConverter.TryWriteBytes(array.AsSpan(i * 1572), 1572);
			}
			int num;
			fixed (byte* info = array)
			{
				num = Native.ADL2_Adapter_AdapterInfo_Get(_ctx, (nint)info, array.Length);
			}
			if (num == 0)
			{
				records = array;
				stride = 1572;
				return 0;
			}
			nint infoX = IntPtr.Zero;
			try
			{
				int count2;
				int num2 = Native.ADL2_Adapter_AdapterInfoX4_Get(_ctx, -1, out count2, out infoX);
				if (num2 != 0)
				{
					return num2;
				}
				if (infoX == IntPtr.Zero || count2 <= 0 || count2 > 64)
				{
					return -9;
				}
				byte[] array2 = new byte[count2 * 1580];
				Marshal.Copy(infoX, array2, 0, array2.Length);
				records = array2;
				stride = 1580;
				return 0;
			}
			catch (EntryPointNotFoundException)
			{
				return num;
			}
			finally
			{
				if (infoX != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(infoX);
				}
			}
		}
	}

	public unsafe int WriteAndReadI2C(int adapterIndex, in AdlI2cRecord request, Span<byte> buffer)
	{
		if (adapterIndex < 0 || buffer.Length != request.DataSize || !AdlLayout.IsWellFormed(in request, buffer.Length))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpY() + request.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			return -920002;
		}
		lock (_sync)
		{
			if (!ReadyLocked())
			{
				return -920003;
			}
			fixed (byte* data = buffer)
			{
				AdlI2cRecord request2 = request;
				request2.Data = (nint)data;
				return Native.ADL2_Display_WriteAndReadI2C(_ctx, adapterIndex, ref request2);
			}
		}
	}

	public void Destroy()
	{
		lock (_sync)
		{
			if (_destroyed)
			{
				return;
			}
			_destroyed = true;
			if (_ctx != IntPtr.Zero)
			{
				try
				{
					Native.ADL2_Main_Control_Destroy(_ctx);
				}
				catch
				{
				}
				_ctx = IntPtr.Zero;
			}
		}
	}

	public void Dispose()
	{
		Destroy();
	}

	private bool ReadyLocked()
	{
		if (_destroyed || _ctx == IntPtr.Zero)
		{
			return false;
		}
		if (Environment.CurrentManagedThreadId != _ownerThread)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpZ());
			return false;
		}
		return true;
	}

	private static nint AllocCoTask(int size)
	{
		if (size <= 0 || size > 16777216)
		{
			return IntPtr.Zero;
		}
		return Marshal.AllocCoTaskMem(size);
	}

	int IAdlApi.WriteAndReadI2C(int adapterIndex, in AdlI2cRecord request, Span<byte> buffer)
	{
		return WriteAndReadI2C(adapterIndex, in request, buffer);
	}
}
