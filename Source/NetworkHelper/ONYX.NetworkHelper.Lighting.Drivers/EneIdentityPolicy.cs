using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class EneIdentityPolicy : SmbusRegisterPolicy
{
	public static readonly EneIdentityPolicy Instance = new EneIdentityPolicy(xtreem: false);

	public static readonly EneIdentityPolicy Xtreem = new EneIdentityPolicy(xtreem: true);

	public static readonly EneIdentityPolicy Diagnostic = new EneIdentityPolicy(EneDram.InDiagnosticReadSet);

	private readonly Func<int, bool> _readSet;

	private EneIdentityPolicy(Func<int, bool> readSet)
	{
		_readSet = readSet;
	}

	private EneIdentityPolicy(bool xtreem)
	{
		_readSet = (xtreem ? new Func<int, bool>(EneDram.InXtreemReadSet) : new Func<int, bool>(EneDram.InReadSet));
	}

	public override bool AllowsRead(byte reg)
	{
		if (reg != 129)
		{
			if (reg >= 144)
			{
				return reg <= 175;
			}
			return false;
		}
		return true;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (reg == 0 && p == SmbusProtocol.WordData && data.Length == 2)
		{
			return _readSet((data[0] << 8) | data[1]);
		}
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		return EneDram.IsReadPairs(ops, _readSet);
	}
}
