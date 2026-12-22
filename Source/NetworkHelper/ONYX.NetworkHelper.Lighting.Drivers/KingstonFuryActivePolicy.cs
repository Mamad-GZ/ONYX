using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class KingstonFuryActivePolicy : SmbusRegisterPolicy, ISmbusFrameCallBudget
{
	private readonly int _leds;

	public int AuxiliaryCallsPerSecond => 20;

	public KingstonFuryActivePolicy(int leds)
	{
		if (((leds == 10 || leds == 12) ? 1 : 0) == 0)
		{
			throw new ArgumentOutOfRangeException("leds");
		}
		_leds = leds;
	}

	public override bool AllowsRead(byte reg)
	{
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
	{
		if (protocol != SmbusProtocol.ByteData || data.Length != 1)
		{
			return false;
		}
		if (reg == 8)
		{
			byte b = data[0];
			if (b == 68 || b == 83)
			{
				return true;
			}
			return false;
		}
		if (reg == 9)
		{
			return data[0] == 16;
		}
		if (reg == 11)
		{
			return data[0] == 0;
		}
		if (reg == 12)
		{
			return data[0] == 1;
		}
		if (reg == 32)
		{
			return data[0] == 80;
		}
		if (reg >= 80)
		{
			return reg < 80 + _leds * 3;
		}
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		return ops.All((SmbusOp op) => op.Write && op.Protocol == SmbusProtocol.ByteData);
	}
}
