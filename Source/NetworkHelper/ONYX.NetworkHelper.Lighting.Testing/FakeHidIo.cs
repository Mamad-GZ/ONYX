using System.Collections.Generic;
using System.Runtime.InteropServices;
using ONYX.NetworkHelper.Lighting.Transports;

namespace ONYX.NetworkHelper.Lighting.Testing;

internal sealed class FakeHidIo : IHidOverlappedIo
{
	private nint _lastBuffer;

	public Queue<HidIoStart> Starts { get; } = new Queue<HidIoStart>();

	public Queue<bool> Waits { get; } = new Queue<bool>();

	public Queue<(bool Ok, int N, byte[]? Data)> Results { get; } = new Queue<(bool, int, byte[])>();

	public bool SetFeatureOk { get; set; } = true;

	public int SetFeatureError { get; set; }

	public List<(HidIoKind Kind, int Length, byte[] Bytes)> Begins { get; } = new List<(HidIoKind, int, byte[])>();

	public List<(int Length, byte[] Bytes)> SetFeatures { get; } = new List<(int, byte[])>();

	public List<int> WaitArgs { get; } = new List<int>();

	public int Cancels { get; private set; }

	public int Closes { get; private set; }

	public bool? ClosedFreeMemory { get; private set; }

	public HidIoStart Begin(HidIoKind kind, nint buffer, int length)
	{
		_lastBuffer = buffer;
		byte[] array = new byte[length];
		Marshal.Copy(buffer, array, 0, length);
		Begins.Add((kind, length, array));
		if (Starts.Count <= 0)
		{
			return HidIoStart.Completed;
		}
		return Starts.Dequeue();
	}

	public bool Wait(int timeoutMs)
	{
		WaitArgs.Add(timeoutMs);
		if (Waits.Count != 0)
		{
			return Waits.Dequeue();
		}
		return true;
	}

	public void Cancel()
	{
		Cancels++;
	}

	public bool Result(out int transferred)
	{
		if (Results.Count == 0)
		{
			int num;
			if (Begins.Count <= 0)
			{
				num = 0;
			}
			else
			{
				List<(HidIoKind Kind, int Length, byte[] Bytes)> begins = Begins;
				num = begins[begins.Count - 1].Length;
			}
			transferred = num;
			return true;
		}
		(bool, int, byte[]) tuple = Results.Dequeue();
		if (tuple.Item3 != null)
		{
			Marshal.Copy(tuple.Item3, 0, _lastBuffer, tuple.Item3.Length);
		}
		transferred = tuple.Item2;
		return tuple.Item1;
	}

	public bool SetFeature(nint buffer, int length, out int win32Error)
	{
		byte[] array = new byte[length];
		Marshal.Copy(buffer, array, 0, length);
		SetFeatures.Add((length, array));
		win32Error = ((!SetFeatureOk) ? SetFeatureError : 0);
		return SetFeatureOk;
	}

	public void Close(bool freeMemory)
	{
		Closes++;
		ClosedFreeMemory = freeMemory;
	}
}
