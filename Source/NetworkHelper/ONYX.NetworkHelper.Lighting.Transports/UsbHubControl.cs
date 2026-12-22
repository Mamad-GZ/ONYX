using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper.Lighting.Transports;

internal sealed class UsbHubControl(IUsbHubIo io, RgbNativeIoState nativeState) : IDisposable
{
	internal const uint QueryConnection = 2229320u;

	internal const uint CyclePort = 2229316u;

	private static readonly List<(IUsbHubIo Io, byte[] Buffer)> Retained = new List<(IUsbHubIo, byte[])>();

	private readonly byte[] _buffer = GC.AllocateArray<byte>(1024, pinned: true);

	private bool _stuck;

	internal bool Execute(uint code, Span<byte> data, int input, out int returned, out int win32)
	{
		returned = 0;
		win32 = 87;
		if (_stuck || ((code != 2229320 || input != 1024 || data.Length != 1024) && (code != 2229316 || input != 8 || data.Length != 8)))
		{
			return false;
		}
		data.CopyTo(_buffer);
		nint buffer = Marshal.UnsafeAddrOfPinnedArrayElement(_buffer, 0);
		bool flag = false;
		try
		{
			flag = true;
			if (!io.Begin(code, buffer, input, data.Length, out var pending, out win32))
			{
				flag = false;
				return false;
			}
			if (pending && !io.Wait(2000))
			{
				io.Cancel();
				if (!io.Wait(1000))
				{
					Retain();
					win32 = 1460;
					return false;
				}
			}
			bool flag2 = io.Result(out returned, out win32);
			bool flag3 = !flag2;
			if (flag3)
			{
				int num = win32;
				bool flag4 = (uint)(num - 996) <= 1u;
				flag3 = flag4;
			}
			if (flag3)
			{
				Retain();
			}
			flag = false;
			if (!flag2 || returned < 0 || returned > data.Length)
			{
				return false;
			}
			_buffer.AsSpan(0, data.Length).CopyTo(data);
			return true;
		}
		catch
		{
			if (flag)
			{
				Retain();
			}
			throw;
		}
	}

	private void Retain()
	{
		if (_stuck)
		{
			return;
		}
		_stuck = true;
		nativeState.MarkUnsettled();
		lock (Retained)
		{
			Retained.Add((io, _buffer));
		}
	}

	public void Dispose()
	{
		if (!_stuck)
		{
			io.Dispose();
		}
	}

	internal static bool ConnectedTarget(ReadOnlySpan<byte> b, int count, uint port)
	{
		if (count >= 35 && count <= b.Length && BinaryPrimitives.ReadUInt32LittleEndian(b) == port && b[4] == 18 && b[5] == 1)
		{
			ref ReadOnlySpan<byte> reference = ref b;
			if (BinaryPrimitives.ReadUInt16LittleEndian(reference.Slice(12, reference.Length - 12)) == 2821)
			{
				reference = ref b;
				if (BinaryPrimitives.ReadUInt16LittleEndian(reference.Slice(14, reference.Length - 14)) == 6575 && b[24] == 0)
				{
					reference = ref b;
					return BinaryPrimitives.ReadUInt32LittleEndian(reference.Slice(31, reference.Length - 31)) == 1;
				}
			}
		}
		return false;
	}
}
