using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal sealed record NvmlSample(int UsageRc, uint UsageMw, int FieldsRc, int InstantRc, ulong InstantValue, int AverageRc, ulong AverageValue, int UtilRc, uint UtilPct, int LimitRc, uint LimitMw, int DefaultRc, uint DefaultMw)
{
	internal bool PowerCallsFailing
	{
		get
		{
			int usageRc = UsageRc;
			if (usageRc != 0 && usageRc != 3)
			{
				if (FieldsRc == 0)
				{
					if (InstantRc != 0)
					{
						return AverageRc != 0;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	internal string ToLine()
	{
		return string.Join('\t', _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecj(), UsageRc.ToString(Inv), UsageMw.ToString(Inv), FieldsRc.ToString(Inv), InstantRc.ToString(Inv), InstantValue.ToString(Inv), AverageRc.ToString(Inv), AverageValue.ToString(Inv), UtilRc.ToString(Inv), UtilPct.ToString(Inv), LimitRc.ToString(Inv), LimitMw.ToString(Inv), DefaultRc.ToString(Inv), DefaultMw.ToString(Inv));
	}

	internal static NvmlSample? Parse(string? line)
	{
		if (line == null)
		{
			return null;
		}
		string[] array = line.Split('\t');
		if (array.Length != 14 || array[0] != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecj())
		{
			return null;
		}
		if (!I(array[1], out var result2) || !U(array[2], out var result3) || !I(array[3], out var result4) || !I(array[4], out var result5) || !L(array[5], out var result6) || !I(array[6], out var result7) || !L(array[7], out var result8) || !I(array[8], out var result9) || !U(array[9], out var result10) || !I(array[10], out var result11) || !U(array[11], out var result12) || !I(array[12], out var result13) || !U(array[13], out var result14))
		{
			return null;
		}
		return new NvmlSample(result2, result3, result4, result5, result6, result7, result8, result9, result10, result11, result12, result13, result14);
		static bool I(string s, out int result)
		{
			return int.TryParse(s, NumberStyles.Integer, Inv, out result);
		}
		static bool L(string s, out ulong result)
		{
			return ulong.TryParse(s, NumberStyles.None, Inv, out result);
		}
		static bool U(string s, out uint result)
		{
			return uint.TryParse(s, NumberStyles.None, Inv, out result);
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcK());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eck());
		builder.Append(UsageRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcL());
		builder.Append(UsageMw.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecl());
		builder.Append(FieldsRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcM());
		builder.Append(InstantRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecm());
		builder.Append(InstantValue.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcN());
		builder.Append(AverageRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecn());
		builder.Append(AverageValue.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcO());
		builder.Append(UtilRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eco());
		builder.Append(UtilPct.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcP());
		builder.Append(LimitRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecp());
		builder.Append(LimitMw.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcQ());
		builder.Append(DefaultRc.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecq());
		builder.Append(DefaultMw.ToString());
		return true;
	}

	[CompilerGenerated]
	private NvmlSample(NvmlSample original)
	{
		UsageRc = original.UsageRc;
		UsageMw = original.UsageMw;
		FieldsRc = original.FieldsRc;
		InstantRc = original.InstantRc;
		InstantValue = original.InstantValue;
		AverageRc = original.AverageRc;
		AverageValue = original.AverageValue;
		UtilRc = original.UtilRc;
		UtilPct = original.UtilPct;
		LimitRc = original.LimitRc;
		LimitMw = original.LimitMw;
		DefaultRc = original.DefaultRc;
		DefaultMw = original.DefaultMw;
	}
}
