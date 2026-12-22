using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed record PremiumDef(string Id, string Name, string Motion, string[] PaletteHex, string Dirs, FxDir DefaultDir, bool Fresh, string? GradMotion = null, PremStyle DefaultStyle = PremStyle.Star)
{
	public bool HasStyle => GradMotion != null;

	public PremStyle Resolve(PremStyle style)
	{
		if (style != 0)
		{
			return style;
		}
		return DefaultStyle;
	}

	public string MotionFor(PremStyle style)
	{
		if (Resolve(style) == PremStyle.Grad)
		{
			string gradMotion = GradMotion;
			if (gradMotion != null)
			{
				return gradMotion;
			}
		}
		return Motion;
	}

	public bool RamSynced(PremStyle style)
	{
		return !RgbCatalog.RamOwnMotions.Contains(MotionFor(style));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fp());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQ());
		builder.Append((object?)Id);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cK());
		builder.Append((object?)Name);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fq());
		builder.Append((object?)Motion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fR());
		builder.Append(PaletteHex);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fr());
		builder.Append((object?)Dirs);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fS());
		builder.Append(DefaultDir.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fs());
		builder.Append(Fresh.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fT());
		builder.Append((object?)GradMotion);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ft());
		builder.Append(DefaultStyle.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fU());
		builder.Append(HasStyle.ToString());
		return true;
	}
}
