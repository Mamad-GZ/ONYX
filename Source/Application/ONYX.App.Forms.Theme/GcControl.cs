using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ONYX.App.Forms.Theme;

[DesignerCategory("Code")]
internal abstract class GcControl : Control
{
	protected GcControl()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = Color.Transparent;
		DoubleBuffered = true;
	}
}
