using System;

namespace ONYX.Rgb.Drivers;

internal sealed class AsusEneGpuPolicy : GpuRegisterPolicy
{
	public const int RegVersion = 4096;

	public const int RegMicron = 4144;

	public const int RegTable = 7168;

	public const int RegDirectSel = 32800;

	public const int RegMode = 32801;

	public const int RegSpeed = 32802;

	public const int RegDir = 32803;

	public const int RegApply = 32928;

	public const int RegDirectColours = 33024;

	public const int RegEffectColours = 33120;

	public const int MaxLeds = 30;

	private int _pending = -1;

	public int LedCount { get; set; }

	public override bool Allows(in GpuOp op)
	{
		if (op.Kind == GpuOpKind.WriteWordData && op.Reg == 0)
		{
			int num = GpuFamilyShapes.EneRegister(in op);
			_pending = (PointerAllowed(num) ? num : (-1));
			return _pending >= 0;
		}
		int pending = _pending;
		_pending = -1;
		if (pending >= 0)
		{
			return AllowsPair(pending, in op);
		}
		return false;
	}

	public bool PointerAllowed(int reg)
	{
		bool flag = InReadSet(reg);
		if (!flag)
		{
			bool flag2 = (((uint)(reg - 32800) <= 3u || reg == 32928) ? true : false);
			flag = flag2;
		}
		if (!flag && !BlockStart(reg, 33024))
		{
			return BlockStart(reg, 33120);
		}
		return true;
	}

	public bool AllowsPair(int reg, in GpuOp data)
	{
		ReadOnlyMemory<byte> data2;
		switch (data.Kind)
		{
		case GpuOpKind.ReadByteData:
			if (data.Reg == 129)
			{
				return InReadSet(reg);
			}
			break;
		case GpuOpKind.WriteByteData:
			if (data.Reg == 1)
			{
				data2 = data.Data;
				if (data2.Length == 1)
				{
					data2 = data.Data;
					byte b = data2.Span[0];
					return reg switch
					{
						32800 => b <= 1, 
						32801 => ((uint)b <= 2u || (uint)(b - 4) <= 1u) ? true : false, 
						32802 => b <= 4, 
						32803 => b <= 1, 
						32928 => b == 1, 
						_ => false, 
					};
				}
			}
			break;
		case GpuOpKind.WriteSmbusBlock:
			if (data.Reg != 3)
			{
				break;
			}
			data2 = data.Data;
			if (data2.Length == 3)
			{
				if (!BlockStart(reg, 33024))
				{
					return BlockStart(reg, 33120);
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool InReadSet(int reg)
	{
		if ((reg < 4096 || reg > 4111) && (reg < 4144 || reg > 4159) && (reg < 7168 || reg > 7231))
		{
			if (reg >= 32800)
			{
				return reg <= 32803;
			}
			return false;
		}
		return true;
	}

	private bool BlockStart(int reg, int area)
	{
		int ledCount = LedCount;
		if (ledCount <= 0 || ledCount > 30)
		{
			return false;
		}
		int num = reg - area;
		if (num >= 0 && num < 3 * ledCount)
		{
			return num % 3 == 0;
		}
		return false;
	}
}
