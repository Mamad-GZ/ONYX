using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

internal static class GcMenu
{
	internal sealed record Palette(Color Surface, Color Hover, Color Border, Color Hairline, Color Text, Color TextMid, Color TextLow, Color Success, Color Danger, Color Warn, Color WarnBg, Color WarnHover, Color Violet, Color SwitchOff)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyJ());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyj());
			builder.Append(Surface.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyK());
			builder.Append(Hover.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyk());
			builder.Append(Border.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyL());
			builder.Append(Hairline.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoW());
			builder.Append(Text.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyl());
			builder.Append(TextMid.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyM());
			builder.Append(TextLow.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gym());
			builder.Append(Success.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyN());
			builder.Append(Danger.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyn());
			builder.Append(Warn.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyO());
			builder.Append(WarnBg.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyo());
			builder.Append(WarnHover.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyP());
			builder.Append(Violet.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyp());
			builder.Append(SwitchOff.ToString());
			return true;
		}
	}

	internal interface IGcDropDown
	{
		bool DwmFrame { get; }

		int Pad { get; set; }
	}

	private sealed class GcContextMenuStrip : ContextMenuStrip, IGcDropDown
	{
		private const int WS_EX_LAYERED = 524288;

		private const int LWA_ALPHA = 2;

		private readonly Timer _fade = new Timer
		{
			Interval = 15
		};

		private int _alpha;

		private bool _keepOpen;

		public bool DwmFrame { get; private set; }

		public int Pad { get; set; } = 5;


		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 524288;
				return createParams;
			}
		}

		public override Size GetPreferredSize(Size proposedSize)
		{
			return StackSize(this, Pad);
		}

		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			Stack(this, Pad, base.SetItemLocation);
		}

		public GcContextMenuStrip()
		{
			_fade.Tick += delegate
			{
				_alpha = Math.Min(255, _alpha + 45);
				try
				{
					SetLayeredWindowAttributes(base.Handle, 0, (byte)_alpha, 2);
				}
				catch
				{
				}
				if (_alpha >= 255)
				{
					_fade.Stop();
				}
			};
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			DwmFrame = TryRoundCorners(base.Handle);
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			_alpha = 0;
			_fade.Stop();
			try
			{
				if (base.IsHandleCreated)
				{
					SetLayeredWindowAttributes(base.Handle, 0, 0, 2);
				}
			}
			catch
			{
			}
			base.OnOpening(e);
			Style(this, GcMenu.Scale((ToolStrip?)this));
			if (base.IsHandleCreated)
			{
				DwmFrame = TryRoundCorners(base.Handle);
			}
		}

		protected override void OnOpened(EventArgs e)
		{
			base.OnOpened(e);
			_alpha = 0;
			_fade.Start();
		}

		protected override void OnItemClicked(ToolStripItemClickedEventArgs e)
		{
			_keepOpen = e.ClickedItem is GcMenuItem { Switch: var @switch } && @switch.HasValue;
			base.OnItemClicked(e);
		}

		protected override void OnClosing(ToolStripDropDownClosingEventArgs e)
		{
			if (_keepOpen && e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
			{
				e.Cancel = true;
			}
			_keepOpen = false;
			base.OnClosing(e);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_fade.Dispose();
			}
			base.Dispose(disposing);
		}
	}

	private sealed class GcDropDown : ToolStripDropDownMenu, IGcDropDown
	{
		public bool DwmFrame { get; private set; }

		public int Pad { get; set; } = 5;


		public override Size GetPreferredSize(Size proposedSize)
		{
			return StackSize(this, Pad);
		}

		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			Stack(this, Pad, base.SetItemLocation);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			DwmFrame = TryRoundCorners(base.Handle);
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			base.OnOpening(e);
			Style(this, GcMenu.Scale((ToolStrip?)this));
		}
	}

	private sealed class GcSeparator : ToolStripSeparator
	{
		public override Size GetPreferredSize(Size constrainingSize)
		{
			float num = Scale(base.Owner);
			return new Size((int)(40f * num), (int)Math.Round(11f * num));
		}
	}

	private sealed class GcMenuRenderer : ToolStripRenderer
	{
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			using SolidBrush brush = new SolidBrush(P.Surface);
			e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.ToolStrip.Size));
		}

		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
			if (e.ToolStrip is IGcDropDown { DwmFrame: not false })
			{
				return;
			}
			Rectangle rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
			using Pen pen = new Pen(P.Border, 1f);
			e.Graphics.DrawRectangle(pen, rect);
		}

		protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
		{
			float num = Scale(e.Item.Owner);
			int num2 = e.Item.Height / 2;
			int num3 = (int)Math.Round(8f * num);
			using Pen pen = new Pen(P.Hairline, Math.Max(1f, (float)Math.Floor(num)));
			e.Graphics.DrawLine(pen, num3, num2, e.Item.Width - num3, num2);
		}
	}

	public static readonly Palette Dark = new Palette(Color.FromArgb(18, 18, 22), Color.FromArgb(27, 27, 33), Color.FromArgb(56, 56, 59), Color.FromArgb(39, 39, 43), Color.White, Color.FromArgb(170, 170, 171), Color.FromArgb(113, 113, 115), GcColors.Success, GcColors.Danger, GcColors.Warning, Color.FromArgb(47, 35, 19), Color.FromArgb(63, 44, 17), GcColors.Violet, Color.FromArgb(12, 12, 15));

	private static readonly Palette Rog = Dark with { Surface = Color.FromArgb(17, 17, 20), Hover = Color.FromArgb(23, 23, 27), Border = Color.FromArgb(55, 55, 58), Hairline = Color.FromArgb(38, 38, 41), TextMid = Color.FromArgb(169, 169, 170), TextLow = Color.FromArgb(112, 112, 114), WarnBg = Color.FromArgb(46, 34, 17), WarnHover = Color.FromArgb(63, 44, 16), Violet = Color.FromArgb(255, 40, 40), SwitchOff = Color.FromArgb(35, 35, 41) };

	private static readonly Palette Aorus = Dark with { Surface = Color.FromArgb(18, 17, 16), Hover = Color.FromArgb(28, 24, 20), Border = Color.FromArgb(56, 55, 54), Hairline = Color.FromArgb(39, 38, 38), TextMid = Color.FromArgb(170, 169, 169), TextLow = Color.FromArgb(113, 112, 112), WarnBg = Color.FromArgb(47, 34, 14), WarnHover = Color.FromArgb(63, 44, 12), Violet = Color.FromArgb(255, 100, 0), SwitchOff = Color.FromArgb(35, 35, 41) };

	private static readonly Palette Msi = Dark with { Surface = Color.FromArgb(17, 20, 25), Hover = Color.FromArgb(23, 26, 32), Border = Color.FromArgb(55, 58, 62), Hairline = Color.FromArgb(38, 41, 46), TextMid = Color.FromArgb(169, 170, 172), TextLow = Color.FromArgb(112, 114, 117), WarnBg = Color.FromArgb(46, 37, 22), WarnHover = Color.FromArgb(63, 46, 20), Violet = Color.FromArgb(196, 207, 223), SwitchOff = Color.FromArgb(38, 42, 50) };

	public static readonly Palette Light = new Palette(Color.FromArgb(255, 255, 255), Color.FromArgb(230, 233, 240), Color.FromArgb(198, 199, 203), Color.FromArgb(227, 227, 229), Color.FromArgb(17, 19, 26), Color.FromArgb(84, 85, 90), Color.FromArgb(124, 125, 129), Color.FromArgb(7, 122, 99), Color.FromArgb(207, 42, 32), Color.FromArgb(156, 92, 0), Color.FromArgb(241, 232, 219), Color.FromArgb(233, 219, 199), GcColors.Violet, Color.FromArgb(195, 202, 217));

	private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

	private const int DWMWA_BORDER_COLOR = 34;

	private const int DWMWCP_ROUND = 2;

	public static Palette P { get; set; } = Dark;

	// The tray menu is the only GcMenu surface. Every palette below maps the
	// current ONYX theme tokens so hover, borders, text and accents follow the
	// active theme (MAIN Dark/Light, ROG, AORUS, MSI).
	internal static Palette TrayPalette(string? normalizedTheme, bool light)
	{
		if (light)
		{
			return Light;
		}
		return normalizedTheme switch
		{
			"rog" => Rog,
			"aorus" => Aorus,
			"msi" => Msi,
			_ => Dark,
		};
	}


	internal static float Scale(ToolStrip? owner)
	{
		return (float)(owner?.DeviceDpi ?? 96) / 96f;
	}

	internal static float MenuPad(ToolStrip? owner)
	{
		if (owner is IGcDropDown gcDropDown)
		{
			return gcDropDown.Pad;
		}
		return (float)Math.Round(5f * Scale(owner));
	}

	public static ContextMenuStrip Create()
	{
		GcContextMenuStrip gcContextMenuStrip = new GcContextMenuStrip();
		Style(gcContextMenuStrip);
		return gcContextMenuStrip;
	}

	internal static void Style(ToolStripDropDownMenu m, float s = 1f)
	{
		m.RightToLeft = UiLang.Rtl;
		m.ShowImageMargin = false;
		m.ShowCheckMargin = false;
		m.Font = GcFonts.Persian(10f, GcWeight.Medium);
		m.BackColor = P.Surface;
		m.ForeColor = P.Text;
		if (m.Renderer == null)
		{
			ToolStripRenderer toolStripRenderer2 = (m.Renderer = new GcMenuRenderer());
		}
		if (!(m.Renderer is GcMenuRenderer))
		{
			m.Renderer = new GcMenuRenderer();
		}
		int num = (int)Math.Round(5f * s);
		m.Padding = new Padding(num, num, num, num);
		m.DropShadowEnabled = true;
		if (m is IGcDropDown gcDropDown)
		{
			gcDropDown.Pad = num;
		}
	}

	internal static Size StackSize(ToolStripDropDownMenu m, int pad)
	{
		List<ToolStripItem> list = (from ToolStripItem i in m.Items
			where i.Available
			select i).ToList();
		if (list.Count == 0)
		{
			return new Size(2 * pad + 1, 2 * pad + 1);
		}
		int num = list.Max((ToolStripItem i) => i.GetPreferredSize(Size.Empty).Width);
		int num2 = list.Sum((ToolStripItem i) => i.GetPreferredSize(Size.Empty).Height);
		return new Size(num + 2 * pad, num2 + 2 * pad);
	}

	internal static void Stack(ToolStripDropDownMenu m, int pad, Action<ToolStripItem, Point> setLocation)
	{
		List<ToolStripItem> list = (from ToolStripItem i in m.Items
			where i.Available
			select i).ToList();
		if (list.Count == 0)
		{
			return;
		}
		int width = list.Max((ToolStripItem i) => i.GetPreferredSize(Size.Empty).Width) + 2 * pad;
		int num = pad;
		foreach (ToolStripItem item in list)
		{
			int height = item.GetPreferredSize(Size.Empty).Height;
			if (item.AutoSize)
			{
				item.AutoSize = false;
			}
			if (item.Size != new Size(width, height))
			{
				item.Size = new Size(width, height);
			}
			setLocation(item, new Point(0, num));
			num += height;
		}
	}

	public static GcMenuItem Item(string text, EventHandler? onClick, GcMenuIcon icon = GcMenuIcon.None, string? hint = null, GcMenuTone tone = GcMenuTone.Normal)
	{
		GcMenuItem gcMenuItem = new GcMenuItem(UiLang.T(text))
		{
			Glyph = icon,
			Hint = hint,
			Tone = tone
		};
		if (onClick != null)
		{
			gcMenuItem.Click += onClick;
		}
		return gcMenuItem;
	}

	public static GcMenuItem Item(string text, EventHandler onClick, bool danger)
	{
		return Item(text, onClick, GcMenuIcon.None, null, danger ? GcMenuTone.Danger : GcMenuTone.Normal);
	}

	public static GcMenuItem Sub(string text, GcMenuIcon icon, params ToolStripItem[] children)
	{
		GcMenuItem obj = new GcMenuItem(UiLang.T(text))
		{
			Glyph = icon
		};
		GcDropDown gcDropDown = new GcDropDown();
		Style(gcDropDown);
		gcDropDown.Items.AddRange(children);
		obj.DropDown = gcDropDown;
		return obj;
	}

	public static ToolStripSeparator Separator()
	{
		return new GcSeparator();
	}

	[DllImport("user32.dll")]
	private static extern bool SetLayeredWindowAttributes(nint hwnd, int crKey, byte alpha, int flags);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int value, int size);

	internal static bool TryRoundCorners(nint hwnd)
	{
		try
		{
			int value = 2;
			if (DwmSetWindowAttribute(hwnd, 33, ref value, 4) != 0)
			{
				return false;
			}
			Color border = P.Border;
			int value2 = border.R | (border.G << 8) | (border.B << 16);
			DwmSetWindowAttribute(hwnd, 34, ref value2, 4);
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void DrawIcon(Graphics g, GcMenuIcon icon, RectangleF box, Color color)
	{
		if (icon == GcMenuIcon.None)
		{
			return;
		}
		float i = box.Width / 24f;
		using (Pen pen = new Pen(color, Math.Max(1.2f, 1.8f * i))
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			using SolidBrush brush = new SolidBrush(color);
			switch (icon)
			{
			case GcMenuIcon.Record:
				g.DrawEllipse(pen, C(12f, 12f, 8.2f));
				g.FillEllipse(brush, C(12f, 12f, 3.6f));
				break;
			case GcMenuIcon.Stop:
			{
				using GraphicsPath path2 = GcDraw.RoundedRectF(R(6f, 6f, 12f, 12f), 2.5f * i);
				g.FillPath(brush, path2);
				break;
			}
			case GcMenuIcon.Overlay:
			{
				using (GraphicsPath path3 = GcDraw.RoundedRectF(R(3f, 4f, 18f, 13f), 2f * i))
				{
					g.DrawPath(pen, path3);
				}
				g.DrawLine(pen, P(8f, 21f), P(16f, 21f));
				g.DrawLine(pen, P(12f, 17f), P(12f, 21f));
				g.DrawLine(pen, P(6.5f, 8f), P(10.5f, 8f));
				g.DrawLine(pen, P(6.5f, 11f), P(9f, 11f));
				break;
			}
			case GcMenuIcon.Folder:
				g.DrawPolygon(pen, new PointF[6]
				{
					P(3f, 5f),
					P(9f, 5f),
					P(11f, 7.5f),
					P(21f, 7.5f),
					P(21f, 19f),
					P(3f, 19f)
				});
				break;
			case GcMenuIcon.Support:
				g.DrawPolygon(pen, new PointF[7]
				{
					P(4f, 4f),
					P(20f, 4f),
					P(20f, 16f),
					P(10f, 16f),
					P(5.5f, 20f),
					P(5.5f, 16f),
					P(4f, 16f)
				});
				g.DrawLine(pen, P(8.5f, 9.5f), P(15.5f, 9.5f));
				g.DrawLine(pen, P(8.5f, 12.5f), P(12.5f, 12.5f));
				break;
			case GcMenuIcon.Tools:
				g.DrawArc(pen, C(15.5f, 8.5f, 5.2f), 0f, 250f);
				g.DrawLine(pen, P(11.8f, 12.2f), P(4.5f, 19.5f));
				break;
			case GcMenuIcon.Copy:
			{
				using (GraphicsPath path = GcDraw.RoundedRectF(R(8.5f, 8.5f, 11.5f, 11.5f), 2f * i))
				{
					g.DrawPath(pen, path);
				}
				g.DrawLines(pen, new PointF[5]
				{
					P(15.5f, 8.5f),
					P(15.5f, 4f),
					P(4f, 4f),
					P(4f, 15.5f),
					P(8.5f, 15.5f)
				});
				break;
			}
			case GcMenuIcon.Pulse:
				g.DrawLines(pen, new PointF[6]
				{
					P(3f, 12f),
					P(7f, 12f),
					P(9.5f, 6f),
					P(14.5f, 18f),
					P(17f, 12f),
					P(21f, 12f)
				});
				break;
			case GcMenuIcon.Globe:
				g.DrawEllipse(pen, C(12f, 12f, 8.5f));
				g.DrawLine(pen, P(3.5f, 12f), P(20.5f, 12f));
				g.DrawEllipse(pen, R(8.6f, 3.5f, 6.8f, 17f));
				break;
			case GcMenuIcon.ShieldCheck:
			{
				using (GraphicsPath graphicsPath = new GraphicsPath())
				{
					graphicsPath.AddLine(P(12f, 3f), P(19.5f, 6f));
					graphicsPath.AddLine(P(19.5f, 6f), P(19.5f, 11.5f));
					graphicsPath.AddBezier(P(19.5f, 11.5f), P(19.5f, 15.9f), P(16.4f, 19.5f), P(12f, 21f));
					graphicsPath.AddBezier(P(12f, 21f), P(7.6f, 19.5f), P(4.5f, 15.9f), P(4.5f, 11.5f));
					graphicsPath.AddLine(P(4.5f, 11.5f), P(4.5f, 6f));
					graphicsPath.CloseFigure();
					g.DrawPath(pen, graphicsPath);
				}
				g.DrawLines(pen, new PointF[3]
				{
					P(9f, 12f),
					P(11f, 14f),
					P(15f, 10f)
				});
				break;
			}
			case GcMenuIcon.Power:
				g.DrawLine(pen, P(12f, 3.5f), P(12f, 11.5f));
				g.DrawArc(pen, C(12f, 13f, 7.5f), -50f, 280f);
				break;
			case GcMenuIcon.Lighting:
				g.DrawEllipse(pen, C(12f, 9.5f, 5f));
				g.DrawLine(pen, P(9.8f, 15.2f), P(14.2f, 15.2f));
				g.DrawLine(pen, P(10.6f, 18.2f), P(13.4f, 18.2f));
				g.DrawLine(pen, P(12f, 2f), P(12f, 3.5f));
				g.DrawLine(pen, P(4.6f, 5.2f), P(5.7f, 6.3f));
				g.DrawLine(pen, P(19.4f, 5.2f), P(18.3f, 6.3f));
				g.DrawLine(pen, P(2.5f, 10.5f), P(4f, 10.5f));
				g.DrawLine(pen, P(20f, 10.5f), P(21.5f, 10.5f));
				break;
			case GcMenuIcon.Settings:
				g.DrawEllipse(pen, C(12f, 12f, 6.4f));
				g.DrawEllipse(pen, C(12f, 12f, 2.6f));
				for (int k = 0; k < 8; k++)
				{
					float angle = k * (MathF.PI / 4f);
					float x = MathF.Cos(angle);
					float y = MathF.Sin(angle);
					g.DrawLine(pen, P(12f + 6.2f * x, 12f + 6.2f * y), P(12f + 9f * x, 12f + 9f * y));
				}
				break;
			}
		}
		RectangleF C(float cx, float cy, float r)
		{
			return R(cx - r, cy - r, r * 2f, r * 2f);
		}
		PointF P(float x, float y)
		{
			return new PointF(box.X + x * i, box.Y + y * i);
		}
		RectangleF R(float x, float y, float w, float h)
		{
			return new RectangleF(box.X + x * i, box.Y + y * i, w * i, h * i);
		}
	}

	internal static void DrawChevron(Graphics g, RectangleF box, Color color, bool pointLeft)
	{
		float i = box.Width / 24f;
		using (Pen pen = new Pen(color, Math.Max(1.2f, 2f * i))
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			g.DrawLines(pen, new PointF[3]
			{
				P(14.5f, 6f),
				P(8.5f, 12f),
				P(14.5f, 18f)
			});
		}
		PointF P(float x, float y)
		{
			return new PointF(box.X + (pointLeft ? x : (24f - x)) * i, box.Y + y * i);
		}
	}
}
