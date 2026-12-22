using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class EneRemapPolicy : SmbusRegisterPolicy
{
	public static readonly EneRemapPolicy Instance = new EneRemapPolicy(xtreem: false);

	public static readonly EneRemapPolicy Xtreem = new EneRemapPolicy(xtreem: true);

	private readonly Func<int, bool> _readSet;

	private readonly ushort _slot;

	private readonly ushort _addr;

	private EneRemapPolicy(bool xtreem)
	{
		_readSet = (xtreem ? new Func<int, bool>(EneDram.InXtreemReadSet) : new Func<int, bool>(EneDram.InReadSet));
		_slot = (ushort)(xtreem ? 57592 : 33016);
		_addr = (ushort)(xtreem ? 57593 : 33017);
	}

	public override bool AllowsRead(byte reg)
	{
		return EneIdentityPolicy.Instance.AllowsRead(reg);
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (reg == 0 && p == SmbusProtocol.WordData && data.Length == 2)
		{
			int num = (data[0] << 8) | data[1];
			if (!_readSet(num) && num != _slot)
			{
				return num == _addr;
			}
			return true;
		}
		bool flag = reg == 1 && p == SmbusProtocol.ByteData && data.Length == 1;
		bool flag2;
		if (flag)
		{
			byte b = data[0];
			if (b > 3)
			{
				switch (b)
				{
				case 224:
				case 226:
				case 228:
				case 230:
					break;
				default:
					goto IL_009f;
				}
			}
			flag2 = true;
			goto IL_00a1;
		}
		goto IL_00a3;
		IL_00a1:
		flag = flag2;
		goto IL_00a3;
		IL_009f:
		flag2 = false;
		goto IL_00a1;
		IL_00a3:
		return flag;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (EneDram.IsReadPairs(ops, _readSet))
		{
			return true;
		}
		if (ops.Count == 4 && EneDram.PointerOf(ops[0]) == _slot && EneDram.IsByteWrite(ops[1], out var v) && v <= 3 && EneDram.PointerOf(ops[2]) == _addr && EneDram.IsByteWrite(ops[3], out var v2))
		{
			return v2 == (byte)(112 + v << 1);
		}
		return false;
	}
}
