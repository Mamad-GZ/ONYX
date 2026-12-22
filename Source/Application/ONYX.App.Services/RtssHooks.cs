using System;
using System.IO;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RtssHooks
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate uint GetFlagsFn();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate uint SetFlagsFn(uint and, uint xor);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void UpdateProfilesFn();

	private const uint OsdVisible = 1u;

	private static GetFlagsFn? _get;

	private static SetFlagsFn? _set;

	private static UpdateProfilesFn? _update;

	private static long _triedAt;

	private static readonly object Gate = new object();

	private static bool Load()
	{
		lock (Gate)
		{
			if (_get != null)
			{
				return true;
			}
			long tickCount = Environment.TickCount64;
			if (_triedAt != 0L && tickCount - _triedAt < 30000)
			{
				return false;
			}
			_triedAt = tickCount;
			try
			{
				string text = RtssInstall.InstallDir();
				if (text == null || !Environment.Is64BitProcess)
				{
					return false;
				}
				if (!NativeLibrary.TryLoad(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJx()), out var handle))
				{
					return false;
				}
				if (!NativeLibrary.TryGetExport(handle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJY(), out var address) || !NativeLibrary.TryGetExport(handle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJy(), out var address2) || !NativeLibrary.TryGetExport(handle, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJZ(), out var address3))
				{
					return false;
				}
				_set = Marshal.GetDelegateForFunctionPointer<SetFlagsFn>(address2);
				_update = Marshal.GetDelegateForFunctionPointer<UpdateProfilesFn>(address3);
				_get = Marshal.GetDelegateForFunctionPointer<GetFlagsFn>(address);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}

	public static bool? OsdOn()
	{
		try
		{
			return Load() ? new bool?((_get() & 1) != 0) : null;
		}
		catch
		{
			return null;
		}
	}

	public static bool TurnOsdOn()
	{
		try
		{
			if (!Load())
			{
				return false;
			}
			_set(4294967294u, 1u);
			return (_get() & 1) != 0;
		}
		catch
		{
			return false;
		}
	}

	public static void UpdateProfiles()
	{
		try
		{
			if (Load())
			{
				_update();
			}
		}
		catch
		{
		}
	}
}
