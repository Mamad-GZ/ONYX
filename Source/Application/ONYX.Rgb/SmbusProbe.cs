using System;

namespace ONYX.Rgb;

public sealed class SmbusProbe
{
	private readonly GuardedSmbus _bus;

	internal SmbusProbe(GuardedSmbus bus)
	{
		_bus = bus;
	}

	public TxResult ReadByteData(byte addr7, byte reg, out byte value)
	{
		Span<byte> readInto = stackalloc byte[1];
		TxResult txResult = _bus.Run(addr7, new SmbusOp[1] { SmbusOp.ReadByteData(reg) }, readInto, null);
		value = (byte)((txResult == TxResult.Ok) ? readInto[0] : 0);
		return txResult;
	}
}
