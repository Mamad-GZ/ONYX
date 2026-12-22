using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace ONYX.HydroShift2LcdLab;

public sealed class WinUsbTransport : IHardwareTransport, IDisposable
{
	internal sealed class PendingIo : IDisposable
	{
		internal nint Buffer;

		internal nint Overlapped;

		internal readonly EventWaitHandle Event;

		internal bool IsDisposed { get; private set; }

		internal PendingIo(int capacity)
		{
			Event = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);
			try
			{
				Buffer = Marshal.AllocHGlobal(capacity);
				Overlapped = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Native.OverlappedData)));
				Marshal.StructureToPtr(new Native.OverlappedData
				{
					Event = Event.SafeWaitHandle.DangerousGetHandle()
				}, Overlapped, fDeleteOld: false);
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		public void Dispose()
		{
			IsDisposed = true;
			if (Overlapped != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(Overlapped);
				Overlapped = IntPtr.Zero;
			}
			if (Buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(Buffer);
				Buffer = IntPtr.Zero;
			}
			Event.Dispose();
		}
	}

	internal interface IWinUsbIoBackend : IDisposable
	{
		PendingIo CreateOperation(int capacity);

		bool SetTimeout(byte pipe, int milliseconds, out int nativeError);

		bool Submit(byte pipe, bool write, nint buffer, uint length, nint overlapped, out int nativeError);

		bool Wait(EventWaitHandle signal, int milliseconds);

		bool Complete(nint overlapped, out uint transferred, out int nativeError);

		void Cancel(nint overlapped);
	}

	private sealed class NativeIoBackend : IWinUsbIoBackend, IDisposable
	{
		private readonly SafeFileHandle file;

		private readonly nint usb;

		internal NativeIoBackend(SafeFileHandle file, nint usb)
		{
			this.file = file;
			this.usb = usb;
		}

		public PendingIo CreateOperation(int capacity)
		{
			return new PendingIo(capacity);
		}

		public bool SetTimeout(byte pipe, int milliseconds, out int nativeError)
		{
			uint value = (uint)milliseconds;
			bool flag = Native.WinUsb_SetPipePolicy(usb, pipe, 3u, 4u, ref value);
			nativeError = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public bool Submit(byte pipe, bool write, nint buffer, uint length, nint overlapped, out int nativeError)
		{
			bool flag = (write ? Native.WinUsb_WritePipe(usb, pipe, buffer, length, IntPtr.Zero, overlapped) : Native.WinUsb_ReadPipe(usb, pipe, buffer, length, IntPtr.Zero, overlapped));
			nativeError = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public bool Wait(EventWaitHandle signal, int milliseconds)
		{
			return signal.WaitOne(milliseconds);
		}

		public bool Complete(nint overlapped, out uint transferred, out int nativeError)
		{
			bool flag = Native.WinUsb_GetOverlappedResult(usb, overlapped, out transferred, wait: false);
			nativeError = ((!flag) ? Marshal.GetLastWin32Error() : 0);
			return flag;
		}

		public void Cancel(nint overlapped)
		{
			Native.CancelIoEx(file, overlapped);
		}

		public void Dispose()
		{
			Native.WinUsb_Free(usb);
			file.Dispose();
		}
	}

	private static class Native
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		internal struct InterfaceDescriptor
		{
			internal byte Length;

			internal byte DescriptorType;

			internal byte Number;

			internal byte Alternate;

			internal byte Endpoints;

			internal byte Class;

			internal byte SubClass;

			internal byte Protocol;

			internal byte StringIndex;
		}

		internal struct PipeInfo
		{
			internal int Type;

			internal byte Id;

			internal ushort PacketSize;

			internal byte Interval;
		}

		internal struct OverlappedData
		{
			internal nint Internal;

			internal nint InternalHigh;

			internal uint Offset;

			internal uint OffsetHigh;

			internal nint Event;
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern SafeFileHandle CreateFileW(string path, uint access, uint share, nint security, uint disposition, uint flags, nint template);

		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CancelIoEx(SafeFileHandle file, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_Initialize(SafeFileHandle file, out nint usb);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_Free(nint usb);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_GetDescriptor(nint usb, byte type, byte index, ushort language, byte[] buffer, uint capacity, out uint transferred);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_GetCurrentAlternateSetting(nint usb, out byte alternate);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_QueryInterfaceSettings(nint usb, byte alternate, out InterfaceDescriptor descriptor);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_QueryPipe(nint usb, byte alternate, byte index, out PipeInfo pipe);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_SetPipePolicy(nint usb, byte pipe, uint policy, uint length, ref uint value);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_WritePipe(nint usb, byte pipe, nint buffer, uint length, nint transferred, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_ReadPipe(nint usb, byte pipe, nint buffer, uint length, nint transferred, nint overlapped);

		[DllImport("winusb.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool WinUsb_GetOverlappedResult(nint usb, nint overlapped, out uint transferred, [MarshalAs(UnmanagedType.Bool)] bool wait);
	}

	private const byte OutPipe = 1;

	private const byte InPipe = 129;

	private const int IoPending = 997;

	private const int IoIncomplete = 996;

	private const int SemaphoreTimeout = 121;

	private const int MaximumWriteLength = 2097152;

	private const int MaximumReadLength = 4096;

	private readonly object sync = new object();

	private readonly IWinUsbIoBackend backend;

	private readonly int timeoutMs;

	private nint usb;

	private bool faulted;

	private bool quarantined;

	private static int nativeCompletionUnconfirmed;

	private static readonly List<object> quarantine = new List<object>();

	public string Detail { get; private set; } = "";

	private WinUsbTransport(SafeFileHandle file, nint usb, int timeoutMs)
	{
		backend = new NativeIoBackend(file, usb);
		this.usb = usb;
		this.timeoutMs = timeoutMs;
	}

	internal WinUsbTransport(IWinUsbIoBackend backend, int timeoutMs = 2000)
	{
		this.backend = backend ?? throw new ArgumentNullException("backend");
		if (timeoutMs < 1 || timeoutMs > 2000)
		{
			throw new ArgumentOutOfRangeException("timeoutMs");
		}
		this.timeoutMs = timeoutMs;
		usb = new IntPtr(1);
		Detail = "offline injected WinUSB I/O backend";
	}

	public static WinUsbTransport Open(CandidateDevice selected, int timeoutMs = 2000, Action<InventoryReport> inventoryObserved = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (selected == null)
		{
			throw new ArgumentNullException("selected");
		}
		if (timeoutMs < 1 || timeoutMs > 2000)
		{
			throw new ArgumentOutOfRangeException("timeoutMs", "Use a finite timeout from 1 through 2000 ms.");
		}
		cancellationToken.ThrowIfCancellationRequested();
		RequireNativeCompletionConfirmed();
		InventoryReport report = InventoryScanner.Scan();
		CandidateDevice candidateDevice = ObserveAdmissionInventory(selected, report, inventoryObserved, cancellationToken);
		ResolvedInterface resolvedInterface = RequireSameInstalledInterface(selected, candidateDevice);
		cancellationToken.ThrowIfCancellationRequested();
		SafeFileHandle safeFileHandle = Native.CreateFileW(resolvedInterface.Path, 3221225472u, 0u, IntPtr.Zero, 3u, 1073741952u, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			throw new LabTransportException("exclusive_open_failed", "Selected interface could not be opened exclusively (native " + lastWin32Error + "). Check installed driver and manually closed writers; no driver replacement is attempted.", lastWin32Error);
		}
		if (cancellationToken.IsCancellationRequested)
		{
			safeFileHandle.Dispose();
			cancellationToken.ThrowIfCancellationRequested();
		}
		if (!Native.WinUsb_Initialize(safeFileHandle, out var num))
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			safeFileHandle.Dispose();
			throw new LabTransportException("winusb_initialize_failed", "Installed WinUSB interface initialization failed (native " + lastWin32Error2 + "). No protocol data sent.", lastWin32Error2);
		}
		WinUsbTransport winUsbTransport = new WinUsbTransport(safeFileHandle, num, timeoutMs);
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			winUsbTransport.ValidateDescriptors(candidateDevice.Selector, cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			winUsbTransport.SetTimeout(1, timeoutMs);
			cancellationToken.ThrowIfCancellationRequested();
			winUsbTransport.SetTimeout(129, timeoutMs);
			cancellationToken.ThrowIfCancellationRequested();
			return winUsbTransport;
		}
		catch
		{
			winUsbTransport.Dispose();
			throw;
		}
	}

	internal static CandidateDevice ObserveAdmissionInventory(CandidateDevice selected, InventoryReport report, Action<InventoryReport> inventoryObserved, CancellationToken cancellationToken = default(CancellationToken))
	{
		inventoryObserved?.Invoke(report);
		cancellationToken.ThrowIfCancellationRequested();
		CandidateDevice result = DeviceSelector.Select(report, selected.Selector);
		DeviceSelector.RequireNoWriters(report);
		cancellationToken.ThrowIfCancellationRequested();
		return result;
	}

	internal static ResolvedInterface RequireSameInstalledInterface(CandidateDevice selected, CandidateDevice fresh)
	{
		if (selected == null || fresh == null || string.IsNullOrEmpty(selected.PhysicalInstanceId) || !string.Equals(selected.PhysicalInstanceId, fresh.PhysicalInstanceId, StringComparison.OrdinalIgnoreCase))
		{
			throw new LabTransportException("device_changed", "The selected physical instance changed after discovery; rescan and select it again.");
		}
		ResolvedInterface[] interfaces = fresh.ResolvedPaths.Where((ResolvedInterface x) => x != null && string.Equals(x.DriverService, "WinUSB", StringComparison.OrdinalIgnoreCase) && (!x.InterfaceNumber.HasValue || x.InterfaceNumber == 0)).ToArray();
		if (interfaces.Length != 1 || string.IsNullOrEmpty(interfaces[0].Path) || string.IsNullOrEmpty(interfaces[0].InstanceId) || !selected.ResolvedPaths.Any((ResolvedInterface x) => x != null && string.Equals(x.Path, interfaces[0].Path, StringComparison.OrdinalIgnoreCase) && string.Equals(x.InstanceId, interfaces[0].InstanceId, StringComparison.OrdinalIgnoreCase)))
		{
			throw new LabTransportException("interface_changed", "The installed interface changed after discovery; rescan and select it again.");
		}
		return interfaces[0];
	}

	private void ValidateDescriptors(string selector, CancellationToken cancellationToken)
	{
		byte[] array = new byte[18];
		if (!Native.WinUsb_GetDescriptor(usb, 1, 0, 0, array, (uint)array.Length, out var transferred))
		{
			throw NativeFailure("device_descriptor_failed", "Complete USB device descriptor is unavailable");
		}
		RequireCompleteDeviceDescriptor(transferred, array.Length);
		cancellationToken.ThrowIfCancellationRequested();
		if (!Native.WinUsb_GetCurrentAlternateSetting(usb, out var alternate))
		{
			throw NativeFailure("current_alt_failed", "Current alternate setting is unavailable");
		}
		cancellationToken.ThrowIfCancellationRequested();
		if (!Native.WinUsb_QueryInterfaceSettings(usb, alternate, out var descriptor))
		{
			throw NativeFailure("interface_descriptor_failed", "Current interface descriptor is unavailable");
		}
		cancellationToken.ThrowIfCancellationRequested();
		if (descriptor.Length != 9 || descriptor.DescriptorType != 4)
		{
			throw new LabTransportException("interface_descriptor_invalid", "USB interface descriptor has an unexpected size or type. No protocol data sent.");
		}
		List<UsbPipeDescriptor> list = new List<UsbPipeDescriptor>();
		for (byte b = 0; b < descriptor.Endpoints; b++)
		{
			if (!Native.WinUsb_QueryPipe(usb, alternate, b, out var pipe))
			{
				throw NativeFailure("pipe_descriptor_failed", "USB pipe descriptor is unavailable");
			}
			cancellationToken.ThrowIfCancellationRequested();
			list.Add(new UsbPipeDescriptor
			{
				Address = pipe.Id,
				Type = pipe.Type,
				MaximumPacketSize = pipe.PacketSize
			});
		}
		DescriptorValidator.Validate(array, descriptor.Number, descriptor.Alternate, list);
		Detail = "selector=" + selector + " usb=1CBE:A021 bcdDevice=" + (array[12] | (array[13] << 8)).ToString("X4") + " interface=0 alternate=0 " + string.Join(" ", list.Select((UsbPipeDescriptor x) => "bulk_" + x.Address.ToString("X2") + "_mps=" + x.MaximumPacketSize)) + " exclusive=true native_timeout_ms=" + timeoutMs;
	}

	private void SetTimeout(byte pipe, int milliseconds)
	{
		if (!backend.SetTimeout(pipe, milliseconds, out var nativeError))
		{
			faulted = true;
			throw new LabTransportException("native_timeout_policy_failed", "Finite WinUSB timeout could not be set", nativeError);
		}
	}

	internal static void RequireCompleteDeviceDescriptor(uint actualLength, int expectedLength)
	{
		if (actualLength != expectedLength)
		{
			throw new LabTransportException("device_descriptor_incomplete", "The USB descriptor call completed with an incomplete descriptor. No protocol data sent.");
		}
	}

	internal static void RequireNativeCompletionConfirmed()
	{
		if (Volatile.Read(in nativeCompletionUnconfirmed) != 0)
		{
			throw new LabTransportException("native_completion_unconfirmed", "A previous native cancellation was not confirmed. Close this lab process before trying again.");
		}
	}

	public static void ValidateTransferLength(int length, bool write)
	{
		if (length < 1 || length > (write ? 2097152 : 4096))
		{
			throw new ArgumentOutOfRangeException("length", write ? "Write length must be 1..2097152 bytes." : "Read capacity must be 1..4096 bytes.");
		}
	}

	public void WriteExact(byte[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (!HydroShift2Protocol.Allowed(data))
		{
			throw new LabTransportException("forbidden_packet", "The LCD-only guard refused the packet before native USB I/O.");
		}
		ValidateTransferLength(data.Length, write: true);
		lock (sync)
		{
			RequireHealthy();
			int num = Transfer(1, data, write: true, timeoutMs);
			if (num != data.Length)
			{
				faulted = true;
				throw new LabTransportException("short_usb_write", "Partial USB write: " + num + "/" + data.Length + " bytes. Session stopped; no automatic retry.");
			}
		}
	}

	public byte[] ReadBounded(int maximumLength, int timeoutMs = 2000)
	{
		ValidateTransferLength(maximumLength, write: false);
		if (timeoutMs < 1 || timeoutMs > 2000)
		{
			throw new ArgumentOutOfRangeException("timeoutMs", "Use a finite timeout from 1 through 2000 ms.");
		}
		lock (sync)
		{
			RequireHealthy();
			SetTimeout(129, timeoutMs);
			byte[] array = new byte[maximumLength];
			int num = Transfer(129, array, write: false, timeoutMs);
			if (num == maximumLength)
			{
				return array;
			}
			byte[] array2 = new byte[num];
			Buffer.BlockCopy(array, 0, array2, 0, num);
			return array2;
		}
	}

	private int Transfer(byte pipe, byte[] bytes, bool write, int operationTimeoutMs)
	{
		PendingIo pendingIo = backend.CreateOperation(bytes.Length);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			if (write)
			{
				Marshal.Copy(bytes, 0, pendingIo.Buffer, bytes.Length);
			}
			flag2 = true;
			bool flag4 = backend.Submit(pipe, write, pendingIo.Buffer, (uint)bytes.Length, pendingIo.Overlapped, out var nativeError);
			flag2 = flag4 || nativeError == 997;
			if (!flag4 && nativeError != 997)
			{
				if (!write && nativeError == 121)
				{
					return 0;
				}
				faulted = true;
				throw new LabTransportException("usb_transfer_failed", "USB " + (write ? "write" : "read") + " failed (native " + nativeError + "). No automatic retry.", nativeError);
			}
			if (!flag4 && !backend.Wait(pendingIo.Event, operationTimeoutMs + 250))
			{
				if (!CancelAndConfirmTerminal(pendingIo))
				{
					faulted = (quarantined = (flag = true));
					Interlocked.Exchange(ref nativeCompletionUnconfirmed, 1);
					lock (quarantine)
					{
						quarantine.Add(this);
						quarantine.Add(pendingIo);
					}
					throw new LabTransportException("native_completion_unconfirmed", "Native I/O exceeded its deadline and cancellation completion was not confirmed. Session stopped; close this lab process before trying again.");
				}
				flag3 = true;
				faulted = true;
				throw new LabTransportException("usb_transfer_deadline", "USB transfer exceeded its deadline. Cancellation completed; session stopped without retry.");
			}
			if (!backend.Complete(pendingIo.Overlapped, out var transferred, out nativeError))
			{
				if (!CompletionIsTerminal(success: false, nativeError) && !CancelAndConfirmTerminal(pendingIo))
				{
					faulted = (quarantined = (flag = true));
					Interlocked.Exchange(ref nativeCompletionUnconfirmed, 1);
					lock (quarantine)
					{
						quarantine.Add(this);
						quarantine.Add(pendingIo);
					}
					throw new LabTransportException("native_completion_unconfirmed", "Native completion remained pending after cancellation. Close this lab process before trying again.");
				}
				flag3 = true;
				if (!write && nativeError == 121)
				{
					return 0;
				}
				faulted = true;
				throw new LabTransportException("usb_completion_failed", "USB transfer completion failed (native " + nativeError + "). No automatic retry.", nativeError);
			}
			flag3 = true;
			if (transferred > bytes.Length)
			{
				faulted = true;
				throw new LabTransportException("usb_length_invalid", "Native USB completion reported more bytes than the supplied buffer.");
			}
			if (!write && transferred != 0)
			{
				Marshal.Copy(pendingIo.Buffer, bytes, 0, (int)transferred);
			}
			return (int)transferred;
		}
		catch (Exception)
		{
			faulted = true;
			if (flag2 && !flag3 && !flag && !CancelAndConfirmTerminal(pendingIo))
			{
				flag = (quarantined = true);
				Interlocked.Exchange(ref nativeCompletionUnconfirmed, 1);
				lock (quarantine)
				{
					quarantine.Add(this);
					quarantine.Add(pendingIo);
				}
				throw new LabTransportException("native_completion_unconfirmed", "A host I/O exception interrupted completion and cancellation could not be confirmed. Close this lab process before trying again.");
			}
			throw;
		}
		finally
		{
			if (!flag)
			{
				pendingIo.Dispose();
			}
		}
	}

	private bool CancelAndConfirmTerminal(PendingIo operation)
	{
		try
		{
			backend.Cancel(operation.Overlapped);
			if (!backend.Wait(operation.Event, 1000))
			{
				return false;
			}
			if (backend.Complete(operation.Overlapped, out var _, out var nativeError))
			{
				return true;
			}
			return CompletionIsTerminal(success: false, nativeError);
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool CompletionIsTerminal(bool success, int nativeError)
	{
		if (!success)
		{
			if (nativeError != 0 && nativeError != 6 && nativeError != 87 && nativeError != 996)
			{
				return nativeError != 997;
			}
			return false;
		}
		return true;
	}

	private void RequireHealthy()
	{
		if (usb == IntPtr.Zero)
		{
			throw new ObjectDisposedException("WinUsbTransport");
		}
		if (faulted)
		{
			throw new LabTransportException("transport_faulted", "This USB session already failed; no further I/O is permitted.");
		}
	}

	private static LabTransportException NativeFailure(string code, string message)
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		return new LabTransportException(code, message + " (native " + lastWin32Error + "). No protocol data sent.", lastWin32Error);
	}

	public void Dispose()
	{
		lock (sync)
		{
			if (!quarantined && usb != IntPtr.Zero)
			{
				backend.Dispose();
				usb = IntPtr.Zero;
			}
		}
	}
}
