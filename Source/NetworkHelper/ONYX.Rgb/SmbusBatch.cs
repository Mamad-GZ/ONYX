using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public sealed class SmbusBatch
{
	private readonly SmbusOp[] _ops;

	public IReadOnlyList<SmbusOp> Ops => _ops;

	public int TotalReadLen
	{
		get
		{
			int num = 0;
			SmbusOp[] ops = _ops;
			for (int i = 0; i < ops.Length; i++)
			{
				SmbusOp smbusOp = ops[i];
				if (!smbusOp.Write)
				{
					num += smbusOp.ReadLen;
				}
			}
			return num;
		}
	}

	public SmbusBatch(params SmbusOp[] ops)
	{
		if (ops == null || ops.Length < 1 || ops.Length > 4)
		{
			throw new ArgumentException("SMBus batch must hold 1.." + 4 + " ops", "ops");
		}
		_ops = (SmbusOp[])ops.Clone();
	}
}
