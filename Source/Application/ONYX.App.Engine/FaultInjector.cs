using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal sealed class FaultInjector : TunePump.ISink
{
	private readonly TunePump.ISink _inner;

	private int _seen;

	internal int ThrowAtIntent { get; set; } = -1;


	internal int AbortAtIntent { get; set; } = -1;


	internal int Seen => _seen;

	internal FaultInjector(TunePump.ISink inner)
	{
		_inner = inner;
	}

	public AbortReason ShouldAbort()
	{
		return _inner.ShouldAbort();
	}

	public void RestoreStock()
	{
		_inner.RestoreStock();
	}

	public void RecoverDriver()
	{
		_inner.RecoverDriver();
	}

	public void PreCool()
	{
		_inner.PreCool();
	}

	public bool CoolDown()
	{
		return _inner.CoolDown();
	}

	public TuneObs Execute(TuneIntent intent)
	{
		_seen++;
		if (_seen == ThrowAtIntent)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gKr());
			defaultInterpolatedStringHandler.AppendFormatted(_seen);
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (_seen == AbortAtIntent)
		{
			return new TuneObs.Abort(AbortReason.Cancelled);
		}
		return _inner.Execute(intent);
	}
}
