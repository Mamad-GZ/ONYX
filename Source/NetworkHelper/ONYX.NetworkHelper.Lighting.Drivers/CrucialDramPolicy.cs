using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CrucialDramPolicy : SmbusRegisterPolicy
{
	internal static readonly CrucialDramPolicy Identity = new CrucialDramPolicy(direct: false);

	internal static readonly CrucialDramPolicy Direct = new CrucialDramPolicy(direct: true);

	private readonly bool _direct;

	private CrucialDramPolicy(bool direct)
	{
		_direct = direct;
	}

	public override bool AllowsRead(byte reg)
	{
		if (reg != 129)
		{
			if (reg >= 160)
			{
				return reg <= 175;
			}
			return false;
		}
		return true;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol protocol, ReadOnlySpan<byte> data)
	{
		if ((reg != 0 || protocol != SmbusProtocol.WordData || data.Length != 2) && (!_direct || reg != 1 || protocol != SmbusProtocol.ByteData || data.Length != 1))
		{
			if (_direct && reg == 3 && protocol == SmbusProtocol.BlockData)
			{
				return data.Length == 8;
			}
			return false;
		}
		return true;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (ops.Count == 1 && !ops[0].Write && ops[0].Protocol == SmbusProtocol.ByteData)
		{
			byte command = ops[0].Command;
			if (command >= 160 && command <= 175)
			{
				return true;
			}
		}
		if (ops.Count == 0 || ops.Count % 2 != 0)
		{
			return false;
		}
		for (int i = 0; i < ops.Count; i += 2)
		{
			int num = CrucialDram.PointerOf(ops[i]);
			SmbusOp smbusOp = ops[i + 1];
			if (!smbusOp.Write)
			{
				if (!CrucialDram.ReadRegister(num) || smbusOp.Command != 129 || smbusOp.Protocol != SmbusProtocol.ByteData || smbusOp.ReadLen != 1)
				{
					return false;
				}
				continue;
			}
			if (!_direct)
			{
				return false;
			}
			if ((num == 33536 || num == 33600 || num == 33664) ? true : false)
			{
				if (smbusOp.Protocol == SmbusProtocol.BlockData && smbusOp.Command == 3)
				{
					byte[] data = smbusOp.Data;
					if (data != null && data.Length == 8)
					{
						continue;
					}
				}
				return false;
			}
			if (smbusOp.Protocol == SmbusProtocol.ByteData && smbusOp.Command == 1)
			{
				byte[] data2 = smbusOp.Data;
				if (data2 != null && data2.Length == 1)
				{
					if ((num != 33295 || data2[0] != 207) && (num != 33518 || data2[0] != 0) && (num != 33519 || data2[0] != 16) && (num != 33520 || data2[0] != 132))
					{
						return false;
					}
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
