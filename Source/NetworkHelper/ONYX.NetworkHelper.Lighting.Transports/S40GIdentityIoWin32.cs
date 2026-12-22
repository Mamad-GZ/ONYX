using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class S40GIdentityIoWin32 : IS40GIdentityIo, IDisposable
{
	private sealed class Pending : IDisposable
	{
		internal readonly SafeFileHandle Handle;

		private SafeWaitHandle? _event;

		internal nint Buffer;

		internal nint Overlapped;

		internal Pending(SafeFileHandle handle, byte[] bytes)
		{
			Handle = handle;
			try
			{
				_event = HidNative.CreateEventW(IntPtr.Zero, manualReset: true, initialState: false, null);
				if (_event.IsInvalid)
				{
					throw new InvalidOperationException("storage event unavailable");
				}
				Buffer = Marshal.AllocHGlobal(bytes.Length);
				Marshal.Copy(bytes, 0, Buffer, bytes.Length);
				Overlapped = Marshal.AllocHGlobal(Marshal.SizeOf<NativeOverlapped>());
				Marshal.StructureToPtr(new NativeOverlapped
				{
					EventHandle = _event.DangerousGetHandle()
				}, Overlapped, fDeleteOld: false);
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		internal bool Wait(uint ms)
		{
			if (_event != null)
			{
				return HidNative.WaitForSingleObject(_event, ms) == 0;
			}
			return false;
		}

		internal bool Wait(int ms)
		{
			return Wait((uint)ms);
		}

		public void Dispose()
		{
			if (Buffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(Buffer);
				Buffer = IntPtr.Zero;
			}
			if (Overlapped != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(Overlapped);
				Overlapped = IntPtr.Zero;
			}
			_event?.Dispose();
			_event = null;
		}
	}

	internal const int DeadlineMs = 1500;

	internal const int CancelDrainMs = 100;

	private static readonly object OrphanGate = new object();

	private static readonly List<Pending> Orphans = new List<Pending>();

	private static int _reservedSessions;

	private readonly object _gate = new object();

	private SafeFileHandle? _handle;

	private bool _dead;

	private bool _slotHeld;

	private int _admission;

	private readonly S40GControlAdmission? _rgbAdmission;

	internal string? OpenError { get; }

	internal S40GIdentityIoWin32(string alias, bool rgb = false)
	{
		if (rgb)
		{
			_rgbAdmission = new S40GControlAdmission();
		}
		RgbHardwareGuard.OnConstruct("s40g-storage-io");
		if (!S40GIdentityProtocol.Candidate(alias))
		{
			OpenError = "candidate_refused";
			return;
		}
		lock (OrphanGate)
		{
			if (_reservedSessions >= 2)
			{
				OpenError = "cancel_pending_limit";
				return;
			}
			_reservedSessions++;
			_slotHeld = true;
		}
		try
		{
			_handle = HidNative.CreateFileW("\\\\?\\" + alias, 3221225472u, 3u, IntPtr.Zero, 3u, 1073741824u, IntPtr.Zero);
			if (_handle.IsInvalid)
			{
				OpenError = "open_error_" + Marshal.GetLastWin32Error();
				_handle.Dispose();
				_handle = null;
				ReleaseSlot();
			}
		}
		catch
		{
			ReleaseSlot();
			throw;
		}
	}

	public S40GReply Execute(S40GRequest request)
	{
		lock (_gate)
		{
			if (_dead || _handle == null)
			{
				return Failure("closed_or_policy_refused");
			}
			int num = 0;
			S40GControlAdmission rgbAdmission = _rgbAdmission;
			if (rgbAdmission != null)
			{
				if (!rgbAdmission.Permit(request))
				{
					return Failure("rgb_admission_refused");
				}
			}
			else
			{
				if (!S40GIdentityProtocol.Allowed(request))
				{
					return Failure("policy_refused");
				}
				num = ((request.Ioctl == 3003328) ? 2 : ((S40GIdentityProtocol.U32(request.Buffer, 0) != 0) ? 1 : 0));
				if (num != _admission)
				{
					return Failure("admission_refused");
				}
			}
			Pending pending = null;
			try
			{
				pending = new Pending(_handle, request.Buffer);
				bool flag = HidNative.DeviceIoControl(_handle, request.Ioctl, pending.Buffer, request.InputLength, pending.Buffer, request.Buffer.Length, IntPtr.Zero, pending.Overlapped);
				int num2 = ((!flag) ? Marshal.GetLastWin32Error() : 0);
				if (!flag && num2 != 997)
				{
					_dead = true;
					return Failure("ioctl_failed", num2);
				}
				S40GCompletion s40GCompletion = S40GDeadline.Complete(flag, pending.Wait, () =>
				{
					HidNative.CancelIoEx(_handle, pending.Overlapped);
				}, RgbNativeIoState.Shared);
				if (s40GCompletion != S40GCompletion.Complete)
				{
					_dead = true;
					if (s40GCompletion == S40GCompletion.CancelPending)
					{
						Pending pending2 = pending;
						pending = null;
						_handle = null;
						_slotHeld = false;
						Quarantine(pending2);
						return Failure("timeout_cancel_pending");
					}
					return Failure("timeout_cancelled");
				}
				if (!HidNative.GetOverlappedResult(_handle, pending.Overlapped, out var numberOfBytesTransferred, wait: false))
				{
					_dead = true;
					return Failure("completion_failed", Marshal.GetLastWin32Error());
				}
				if (numberOfBytesTransferred < 0 || numberOfBytesTransferred > request.Buffer.Length)
				{
					_dead = true;
					return Failure("returned_length_invalid");
				}
				byte[] array = new byte[request.Buffer.Length];
				Marshal.Copy(pending.Buffer, array, 0, array.Length);
				S40GReply s40GReply = new S40GReply(Ok: true, array, numberOfBytesTransferred, "ok");
				string why;
				if (!(_rgbAdmission?.Observe(request, s40GReply) ?? (num switch
				{
					0 => S40GIdentityProtocol.Device(s40GReply, out string _, out why), 
					1 => S40GIdentityProtocol.Capability(s40GReply, out uint _, out why), 
					_ => S40GIdentityProtocol.Byte(s40GReply, request, out byte _, out why), 
				})))
				{
					_dead = true;
				}
				else if (_rgbAdmission == null && _admission < 2)
				{
					_admission++;
				}
				return s40GReply;
			}
			finally
			{
				pending?.Dispose();
			}
		}
	}

	private static S40GReply Failure(string reason, int error = 0)
	{
		return new S40GReply(Ok: false, Array.Empty<byte>(), 0, reason, error);
	}

	public void Dispose()
	{
		lock (_gate)
		{
			_dead = true;
			_handle?.Dispose();
			_handle = null;
			ReleaseSlot();
		}
	}

	private void ReleaseSlot()
	{
		if (!_slotHeld)
		{
			return;
		}
		_slotHeld = false;
		lock (OrphanGate)
		{
			_reservedSessions--;
		}
	}

	private static void Quarantine(Pending pending)
	{
		lock (OrphanGate)
		{
			Orphans.Add(pending);
		}
		Thread thread = new Thread(() =>
		{
			if (!pending.Wait(uint.MaxValue))
			{
				return;
			}
			pending.Dispose();
			pending.Handle.Dispose();
			lock (OrphanGate)
			{
				Orphans.Remove(pending);
				_reservedSessions--;
			}
		})
		{
			IsBackground = true,
			Name = "s40g-cancel-drain"
		};
		try
		{
			thread.Start();
		}
		catch
		{
		}
	}
}
