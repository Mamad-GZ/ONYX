using System;
using System.Drawing;
using System.Windows.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Forms.Theme;

namespace ONYX.App.Forms;

public sealed class RuntimeGateForm : Form
{
	private const int DesignW = 470;

	private const int DesignH = 346;

	private readonly TitleBarControl _titleBar = new TitleBarControl();

	public RuntimeGateForm()
	{
		Text = AppInfo.DisplayName;
		base.FormBorderStyle = FormBorderStyle.None;
		base.MaximizeBox = false;
		base.MinimizeBox = true;
		base.StartPosition = FormStartPosition.CenterScreen;
		RightToLeft = RightToLeft.Yes;
		RightToLeftLayout = false;
		BackColor = GcColors.Base;
		base.ShowInTaskbar = true;
		DoubleBuffered = true;
		base.Controls.Add(new WebView2RepairPanel
		{
			Dock = DockStyle.Fill
		});
		_titleBar.BrandIcon = GcAssets.BrandMark;
		_titleBar.TitleText = AppInfo.DisplayName;
		base.Controls.Add(_titleBar);
		try
		{
			base.Icon = AppIconProvider.Load();
		}
		catch
		{
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		double num = (double)base.DeviceDpi / 96.0;
		base.ClientSize = new Size((int)Math.Round(470.0 * num), (int)Math.Round(346.0 * num));
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		base.Location = new Point(workingArea.X + (workingArea.Width - base.Width) / 2, workingArea.Y + (workingArea.Height - base.Height) / 2);
	}
}
