using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

public sealed class RgbDeviceWatchWin32 : IRgbDeviceArrival, IDisposable
{
	[StructLayout(LayoutKind.Explicit, Size = 416)]
	private struct CmNotifyFilter
	{
		[FieldOffset(0)]
		public uint CbSize;

		[FieldOffset(4)]
		public uint Flags;

		[FieldOffset(8)]
		public uint FilterType;

		[FieldOffset(12)]
		public uint Reserved;

		[FieldOffset(16)]
		public Guid ClassGuid;
	}

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint CmNotifyCallback(nint hNotify, nint context, uint action, nint eventData, uint eventDataSize);

	public static readonly Guid GuidDevInterfaceHid = new Guid("4D1E55B2-F16F-11CF-88CB-001111000030");

	public const int FilterSize = 416;

	public const int EventPathOffset = 24;

	public const int MaxEventBytes = 4096;

	public const int MaxPathChars = 1024;

	private const uint ActionInterfaceArrival = 0u;

	private const uint ActionInterfaceRemoval = 1u;

	private const uint FilterTypeDeviceInterface = 0u;

	private readonly object _gate = new object();

	private readonly CmNotifyCallback _callback;

	private nint _notify;

	private bool _disposed;

	public event Action<string, bool>? Changed;

	public RgbDeviceWatchWin32()
	{
		RgbHardwareGuard.OnConstruct("devwatch");
		_callback = OnNotify;
	}

	public void Start()
	{
		lock (_gate)
		{
			if (!_disposed && _notify == IntPtr.Zero)
			{
				CmNotifyFilter filter = new CmNotifyFilter
				{
					CbSize = 416u,
					Flags = 0u,
					FilterType = 0u,
					Reserved = 0u,
					ClassGuid = GuidDevInterfaceHid
				};
				uint num = CM_Register_Notification(ref filter, IntPtr.Zero, _callback, out var notifyContext);
				if (num != 0 || notifyContext == IntPtr.Zero)
				{
					RgbLog.Once("devwatch-register", "device notifications unavailable (cr " + num + ")");
				}
				else
				{
					_notify = notifyContext;
				}
			}
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			if (_notify != IntPtr.Zero)
			{
				CM_Unregister_Notification(_notify);
				_notify = IntPtr.Zero;
			}
		}
		GC.KeepAlive(_callback);
	}

	public static string? ParseInterfacePath(ReadOnlySpan<byte> data)
	{
		if (data.Length < 26)
		{
			return null;
		}
		if (BinaryPrimitives.ReadUInt32LittleEndian(data) != 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 24; i + 1 < data.Length; i += 2)
		{
			if (stringBuilder.Length >= 1024)
			{
				break;
			}
			char c = (char)BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(i, 2));
			if (c == '\0')
			{
				break;
			}
			stringBuilder.Append(c);
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return null;
	}

	private uint OnNotify(nint hNotify, nint context, uint action, nint eventData, uint eventDataSize)
	{
		try
		{
			if ((action != 0 && action != 1) || eventData == IntPtr.Zero)
			{
				return 0u;
			}
			int num = (int)Math.Min(eventDataSize, 4096u);
			byte[] array = new byte[num];
			Marshal.Copy(eventData, array, 0, num);
			string text = ParseInterfacePath(array);
			if (text != null)
			{
				Changed?.Invoke(text, action == 0);
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once("devwatch-handler-fault", "device handler fault: " + ex.GetType().Name);
		}
		return 0u;
	}

	[DllImport("cfgmgr32.dll")]
	private static extern uint CM_Register_Notification(ref CmNotifyFilter filter, nint context, CmNotifyCallback callback, out nint notifyContext);

	[DllImport("cfgmgr32.dll")]
	private static extern uint CM_Unregister_Notification(nint notifyContext);
}
