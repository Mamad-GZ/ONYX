using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public abstract class SmbusRegisterPolicy
{
	public abstract bool AllowsRead(byte reg);

	public abstract bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data);

	public virtual bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
	{
		return false;
	}

	public virtual bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		return true;
	}
}
