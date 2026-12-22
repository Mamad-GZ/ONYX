using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly record struct RgbStrimerSettings(string? Pattern, string? Direction, int Speed, int Brightness)
{
	public bool Animated
	{
		get
		{
			string pattern = Pattern;
			if (pattern != null)
			{
				return !(pattern == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz());
			}
			return false;
		}
	}

	public bool Adjusted
	{
		get
		{
			if (!Animated)
			{
				return Brightness != 100;
			}
			return true;
		}
	}

	public static RgbStrimerSettings From(RgbScene scene)
	{
		IReadOnlyDictionary<string, string> devOpt = scene.DevOpt;
		devOpt.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lr(), out var value);
		devOpt.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lS(), out var value2);
		devOpt.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ls(), out var value3);
		devOpt.TryGetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lT(), out var value4);
		return new RgbStrimerSettings(value, value2, Percent(value3), Percent(value4));
	}

	private static int Percent(string? value)
	{
		if (!int.TryParse(value, out var result))
		{
			return 100;
		}
		return result;
	}

	public double Gain(double position, int row, double seconds)
	{
		return StrimerEffects.Gain(Pattern, Direction, Speed, Brightness, position, row, seconds);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lt());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lU());
		builder.Append((object?)Pattern);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lu());
		builder.Append((object?)Direction);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
		builder.Append(Speed.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lV());
		builder.Append(Brightness.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lv());
		builder.Append(Animated.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lW());
		builder.Append(Adjusted.ToString());
		return true;
	}
}
