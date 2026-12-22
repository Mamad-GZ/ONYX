using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class AorusDramIdentityPolicy : SmbusRegisterPolicy
{
	public static readonly AorusDramIdentityPolicy Instance = new AorusDramIdentityPolicy();

	public override bool AllowsRead(byte reg)
	{
		if (reg == 235 || reg == 237)
		{
			return true;
		}
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (reg == 225 && p == SmbusProtocol.ByteData && data.Length == 1)
		{
			return data[0] == 1;
		}
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		int num = ((ops.Count == 3) ? 1 : 0);
		int count = ops.Count;
		bool flag = (uint)(count - 2) <= 1u;
		if (flag && (num == 0 || (ops[0].Write && ops[0].Command == 225)) && !ops[num].Write && ops[num].Command == 237 && ops[num].Protocol == SmbusProtocol.WordData && !ops[num + 1].Write && ops[num + 1].Command == 235)
		{
			return ops[num + 1].Protocol == SmbusProtocol.WordData;
		}
		return false;
	}
}
