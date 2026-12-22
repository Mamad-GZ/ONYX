using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class BusHealth
{
	public const int MaxDisables = 3;

	private int _disabled;

	private volatile bool _closed;

	public int Disabled => Volatile.Read(ref _disabled);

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
			string text2 = (CloseReason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QP());
		}
	}

	public void Close(string reason)
	{
		if (CloseReason == null)
		{
			string text2 = (CloseReason = reason);
		}
		_closed = true;
	}
}
