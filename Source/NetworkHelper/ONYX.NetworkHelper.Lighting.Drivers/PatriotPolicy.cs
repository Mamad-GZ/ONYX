using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class PatriotPolicy : SmbusRegisterPolicy
{
	private readonly PatriotKind _kind;

	public PatriotPolicy(PatriotKind kind)
	{
		_kind = kind;
	}

	public override bool AllowsRead(byte reg)
	{
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (p == SmbusProtocol.ByteData)
		{
			return data.Length == 1;
		}
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		if (ops.Count == 0 || ops.Count % 2 != 0)
		{
			return false;
		}
		int num = 0;
		while (num < ops.Count)
		{
			SmbusOp smbusOp = ops[num];
			SmbusOp smbusOp2 = ops[num + 1];
			if (smbusOp.Write && smbusOp2.Write && smbusOp.Protocol == SmbusProtocol.ByteData && smbusOp2.Protocol == SmbusProtocol.ByteData)
			{
				byte[] data = smbusOp.Data;
				if (data != null && data.Length == 1)
				{
					byte[] data2 = smbusOp2.Data;
					if (data2 != null && data2.Length == 1)
					{
						if (!FrameAllowed(smbusOp.Command, data[0], smbusOp2.Command, data2[0]))
						{
							return false;
						}
						num += 2;
						continue;
					}
				}
			}
			return false;
		}
		return true;
	}

	private bool FrameAllowed(byte a, byte b, byte c, byte d)
	{
		if (_kind == PatriotKind.Steel)
		{
			if (a >= 23)
			{
				return a < 28;
			}
			return false;
		}
		if (a >= 59 && a < 64)
		{
			return true;
		}
		byte[][] viperEnter = PatriotDram.ViperEnter;
		foreach (byte[] array in viperEnter)
		{
			if (a == array[0] && b == array[1] && c == array[2] && d == array[3])
			{
				return true;
			}
		}
		return false;
	}
}
