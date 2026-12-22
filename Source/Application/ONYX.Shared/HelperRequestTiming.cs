using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

internal static class HelperRequestTiming
{
	internal static int IoBudgetMs(string op, int services, int tasks)
	{
		if (op != null)
		{
			switch (op.Length)
			{
			case 16:
			{
				char c3 = op[9];
				if (c3 != 'd')
				{
					if (c3 == 'e')
					{
						if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cD()))
						{
							break;
						}
						goto IL_0143;
					}
					if (c3 != 'r' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cE()))
					{
						break;
					}
				}
				else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cd()))
				{
					break;
				}
				return 10000 + Math.Clamp(tasks, 0, 64) * 10000;
			}
			case 17:
			{
				char c = op[4];
				if (c != 'e')
				{
					if (c != 'r')
					{
						if (c != 's' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cf()))
						{
							break;
						}
						goto IL_013d;
					}
					if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cF())
					{
						return 65000;
					}
					break;
				}
				if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ce()))
				{
					break;
				}
				goto IL_0143;
			}
			case 20:
			{
				char c2 = op[13];
				if (c2 != 'd')
				{
					if (c2 != 'r' || !(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cg()))
					{
						break;
					}
				}
				else if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cG()))
				{
					break;
				}
				goto IL_0143;
			}
			case 15:
				if (op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cH())
				{
					return 300000;
				}
				break;
			case 19:
				{
					if (!(op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ch()))
					{
						break;
					}
					goto IL_013d;
				}
				IL_013d:
				return 30000;
				IL_0143:
				return 10000 + Math.Clamp(services, 0, 64) * 3000;
			}
		}
		return 8000;
	}

	internal static bool MayRetry(bool dispatched, int attempt)
	{
		if (!dispatched)
		{
			return attempt < 2;
		}
		return false;
	}
}
