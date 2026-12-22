using System.Runtime.CompilerServices;
using System.Text;
using ONYX.App.Forms.Controls;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

internal sealed record TrayEntry(string Key, string Text, GcMenuIcon Icon = GcMenuIcon.None, string? Hint = null, GcMenuTone Tone = GcMenuTone.Normal, bool? Switch = null, int Badge = 0, bool Enabled = true, TrayEntry[]? Children = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eov());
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
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.El());
		builder.Append((object?)Key);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
		builder.Append((object?)Text);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eow());
		builder.Append(Icon.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoX());
		builder.Append((object?)Hint);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eox());
		builder.Append(Tone.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoY());
		builder.Append(Switch.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoy());
		builder.Append(Badge.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lJ());
		builder.Append(Enabled.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoZ());
		builder.Append(Children);
		return true;
	}
}
