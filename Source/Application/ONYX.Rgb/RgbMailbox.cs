using System;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public class RgbMailbox<T> where T : class
{
	private T? _slot;

	private long _posted;

	private long _superseded;

	private long _taken;

	public bool HasValue => Volatile.Read(ref _slot) != null;

	public long Posted => Interlocked.Read(ref _posted);

	public long Superseded => Interlocked.Read(ref _superseded);

	public long Taken => Interlocked.Read(ref _taken);

	public T? Post(T value)
	{
		ArgumentNullException.ThrowIfNull(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk());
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
