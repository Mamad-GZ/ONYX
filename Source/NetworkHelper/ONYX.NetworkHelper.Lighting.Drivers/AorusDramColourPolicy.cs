using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class AorusDramColourPolicy : SmbusRegisterPolicy
{
	public static readonly AorusDramColourPolicy Instance = new AorusDramColourPolicy();

	public override bool AllowsRead(byte reg)
	{
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
	{
		int num;
		switch (reg)
		{
		case 40:
			if (protocol == SmbusProtocol.ByteData && data.Length == 1)
			{
				return data[0] == 15;
			}
			return false;
		case 32:
			num = ((protocol != SmbusProtocol.BlockData) ? 1 : 0);
			break;
		default:
			num = 1;
			break;
		}
		bool flag = (byte)num != 0;
		if (!flag)
		{
			int length = data.Length;
			bool flag2 = ((length == 15 || length == 32) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		if (data[0] == 0 || (data[0] & -64) != 0 || data[9] > 2 || data[10] != 100)
		{
			return false;
		}
		if ((data[9] != 2 && data[0] != 63) || (data[9] == 2 && (data[0] & (data[0] - 1)) != 0))
		{
			return false;
		}
		for (int i = 1; i < data.Length; i++)
		{
			if (((uint)(i - 9) > 1u && (uint)(i - 12) > 2u) || 1 == 0)
			{
				int length = ((data[9] == 2) ? (i switch
				{
					16 => 1, 
					22 => 2, 
					29 => 1, 
					30 => 1, 
					_ => 0, 
				}) : 0);
				int num2 = length;
				if (data[i] != num2)
				{
					return false;
				}
			}
		}
		if (data.Length != 32)
		{
			return data[9] == 2;
		}
		return true;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (ops.Count == 2 && ops[0].Write && ops[0].Command == 32 && ops[0].Protocol == SmbusProtocol.BlockData && ops[1].Write && ops[1].Command == 40)
		{
			return ops[1].Protocol == SmbusProtocol.ByteData;
		}
		return false;
	}
}
