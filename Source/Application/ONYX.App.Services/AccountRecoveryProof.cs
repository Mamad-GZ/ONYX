using System;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed class AccountRecoveryProof
{
	private string _value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private DateTime _expires;

	internal void Set(string value, DateTime expires)
	{
		_value = value;
		_expires = expires;
	}

	internal void Clear()
	{
		_value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_expires = default(DateTime);
	}

	internal string? Read(DateTime now)
	{
		if (now >= _expires)
		{
			Clear();
		}
		if (_value.Length != 0)
		{
			return _value;
		}
		return null;
	}

	internal void Apply(SimpleResponse? response)
	{
		bool flag = response?.Ok ?? false;
		if (!flag)
		{
			string text = response?.Error;
			flag = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlU() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP()) ? true : false);
		}
		if (flag)
		{
			Clear();
		}
	}
}
