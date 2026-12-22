using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fD() + 4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fE());
		}
		_ops = (SmbusOp[])ops.Clone();
	}
}
