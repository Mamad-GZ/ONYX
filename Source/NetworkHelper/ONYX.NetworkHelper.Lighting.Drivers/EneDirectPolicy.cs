using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class EneDirectPolicy : SmbusRegisterPolicy
{
	private readonly ushort _base;

	private readonly int _leds;

	private readonly int _maxBlockLeds;

	private readonly ushort _direct;

	private readonly ushort _apply;

	public EneDirectPolicy(ushort colourBase, int leds, bool xtreem = false, int maxBlockLeds = 1)
	{
		_base = colourBase;
		_leds = leds;
		_maxBlockLeds = Math.Clamp(maxBlockLeds, 1, 5);
		_direct = (ushort)(xtreem ? 57376 : 32800);
		_apply = (ushort)(xtreem ? 57391 : 32928);
	}

	public override bool AllowsRead(byte reg)
	{
		if (reg != 160)
		{
			if (_maxBlockLeds > 1)
			{
				return reg == 129;
			}
			return false;
		}
		return true;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (reg == 0 && p == SmbusProtocol.WordData && data.Length == 2)
		{
			int reg2 = (data[0] << 8) | data[1];
			if (!IsWriteTarget(reg2))
			{
				if (_maxBlockLeds > 1)
				{
					return IsColourByte(reg2);
				}
				return false;
			}
			return true;
		}
		if (reg == 1 && p == SmbusProtocol.ByteData)
		{
			if (data.Length == 1)
			{
				return data[0] <= 1;
			}
			return false;
		}
		if (reg == 3 && p == SmbusProtocol.BlockData && data.Length >= 3 && data.Length % 3 == 0)
		{
			return data.Length <= 3 * _maxBlockLeds;
		}
		return false;
	}

	public override bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
	{
		if (reg == 1 && data.Length == 1)
		{
			return data[0] == 170;
		}
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (ops.Count == 1)
		{
			if (!ops[0].Write && ops[0].Protocol == SmbusProtocol.ByteData)
			{
				return ops[0].Command == 160;
			}
			return false;
		}
		if (ops.Count % 2 != 0)
		{
			return false;
		}
		for (int i = 0; i < ops.Count; i += 2)
		{
			int num = EneDram.PointerOf(ops[i]);
			SmbusOp op = ops[i + 1];
			if (!((num == _direct) ? (EneDram.IsByteWrite(in op, out var v) && v <= 1) : ((num == _apply) ? (EneDram.IsByteWrite(in op, out var v2) && v2 == 1) : ((!EneDram.IsDataRead(in op)) ? (IsColourReg(num) && EneDram.IsColourBlock(in op, _maxBlockLeds) && num - _base + op.Data.Length <= 3 * _leds) : (_maxBlockLeds > 1 && IsColourByte(num))))))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsWriteTarget(int reg)
	{
		if (reg != _direct && reg != _apply)
		{
			return IsColourReg(reg);
		}
		return true;
	}

	private bool IsColourByte(int reg)
	{
		if (reg >= _base)
		{
			return reg < _base + 3 * _leds;
		}
		return false;
	}

	private bool IsColourReg(int reg)
	{
		int num = reg - _base;
		if (num >= 0 && num % 3 == 0)
		{
			return num / 3 < _leds;
		}
		return false;
	}
}
