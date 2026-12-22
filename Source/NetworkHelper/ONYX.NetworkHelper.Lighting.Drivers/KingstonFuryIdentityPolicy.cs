using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class KingstonFuryIdentityPolicy : SmbusRegisterPolicy
{
	public override bool AllowsRead(byte reg)
	{
		switch (reg)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 6:
			return true;
		default:
			return false;
		}
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
	{
		bool flag = protocol == SmbusProtocol.ByteData && reg == 8 && data.Length == 1;
		if (flag)
		{
			byte b = data[0];
			bool flag2 = ((b == 68 || b == 83) ? true : false);
			flag = flag2;
		}
		return flag;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (ops.Count == 1)
		{
			if (!ops[0].Write)
			{
				return ops[0].Protocol == SmbusProtocol.WordData;
			}
			return true;
		}
		return false;
	}
}
