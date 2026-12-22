using System;
using System.Threading;

namespace ONYX.Rgb;

public class RgbMailbox<T> where T : class
{
	private T? _slot;

	private long _posted;

	private long _superseded;

	private long _taken;

	public bool HasValue => Volatile.Read(in _slot) != null;

	public long Posted => Interlocked.Read(in _posted);

	public long Superseded => Interlocked.Read(in _superseded);

	public long Taken => Interlocked.Read(in _taken);

	public T? Post(T value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		T? val = Interlocked.Exchange(ref _slot, value);
		Interlocked.Increment(ref _posted);
		if (val != null)
		{
			Interlocked.Increment(ref _superseded);
		}
		return val;
	}

	public bool TryTake(out T value)
	{
		T val = Interlocked.Exchange(ref _slot, null);
		if (val == null)
		{
			value = null;
			return false;
		}
		Interlocked.Increment(ref _taken);
		value = val;
		return true;
	}

	public void Clear()
	{
		Interlocked.Exchange(ref _slot, null);
	}
}
public sealed class RgbMailbox : RgbMailbox<RgbOutput>
{
}
