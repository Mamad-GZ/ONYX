using System.Threading;

namespace ONYX.Rgb;

public sealed class BusHealth
{
	public const int MaxDisables = 3;

	private int _disabled;

	private volatile bool _closed;

	public int Disabled => Volatile.Read(in _disabled);

	public bool Closed
	{
		get
		{
			if (!_closed)
			{
				return Disabled >= 3;
			}
			return true;
		}
	}

	public string? CloseReason { get; private set; }

	internal void CountDisable()
	{
		if (Interlocked.Increment(ref _disabled) == 3 && CloseReason == null)
		{
			string text = (CloseReason = "three_disables");
		}
	}

	public void Close(string reason)
	{
		if (CloseReason == null)
		{
			string text = (CloseReason = reason);
		}
		_closed = true;
	}
}
