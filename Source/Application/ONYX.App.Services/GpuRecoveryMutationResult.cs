using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal readonly record struct GpuRecoveryMutationResult(bool HasResponse, bool Ok, string? Via, string? Fail, string? Error, int? Value)
{
	internal bool OutcomeUnknown
	{
		get
		{
			if (HasResponse)
			{
				return Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgA();
			}
			return true;
		}
	}

	internal bool Rejected
	{
		get
		{
			if (HasResponse && !Ok)
			{
				return !OutcomeUnknown;
			}
			return false;
		}
	}

	internal string Evidence
	{
		get
		{
			string text = Fail;
			if (text == null)
			{
				text = Error;
				if (text == null)
				{
					if (!HasResponse)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dga();
					}
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgB();
				}
			}
			return text;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgb());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgC());
		builder.Append(HasResponse.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
		builder.Append(Ok.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgD());
		builder.Append((object?)Via);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgd());
		builder.Append((object?)Fail);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
		builder.Append((object?)Error);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cl());
		builder.Append(Value.ToString());
		return true;
	}
}
