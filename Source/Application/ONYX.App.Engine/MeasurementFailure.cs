using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Engine;

internal readonly record struct MeasurementFailure(MeasurementFailureKind Kind, int NativeCode = 0, string? Detail = null)
{
	internal bool IsFailure
	{
		get
		{
			MeasurementFailureKind kind = Kind;
			if (kind != 0)
			{
				return kind != MeasurementFailureKind.Cancelled;
			}
			return false;
		}
	}

	internal bool IsCancelled => Kind == MeasurementFailureKind.Cancelled;

	internal bool Present => Kind != MeasurementFailureKind.None;

	internal string Key
	{
		get
		{
			string text = Kind.ToString();
			string text2;
			if (NativeCode == 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU());
				defaultInterpolatedStringHandler.AppendFormatted(NativeCode);
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return text + text2;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erd());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ll());
		builder.Append(Kind.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erE());
		builder.Append(NativeCode.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ff());
		builder.Append((object?)Detail);
		return true;
	}
}
