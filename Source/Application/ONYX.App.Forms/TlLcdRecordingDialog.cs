using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

internal sealed class TlLcdRecordingDialog : Form
{
	private readonly Rectangle _region;

	private readonly Label _status;

	private readonly Button _start;

	private readonly Button _cancel;

	private readonly ComboBox _fps;

	private readonly Timer _timer = new Timer
	{
		Interval = 250
	};

	private TlLcdCaptureRecording? _recording;

	private bool _closing;

	public string? OutputPath { get; private set; }

	public string? Failure { get; private set; }

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowDisplayAffinity(nint window, uint affinity);

	public TlLcdRecordingDialog(Rectangle region, Rectangle workingArea)
	{
		_region = region;
		Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOV());
		base.ClientSize = new Size(400, 176);
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.TopMost = true;
		base.StartPosition = FormStartPosition.Manual;
		base.Location = ChooseLocation(region, workingArea, base.Size);
		BackColor = Color.FromArgb(17, 17, 20);
		ForeColor = Color.White;
		RightToLeft = ((!UiLang.IsEn) ? RightToLeft.Yes : RightToLeft.No);
		RightToLeftLayout = !UiLang.IsEn;
		_status = new Label
		{
			AutoSize = false,
			Left = 18,
			Top = 15,
			Width = 364,
			Height = 42,
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOW())
		};
		_fps = new ComboBox
		{
			Left = 18,
			Top = 62,
			Width = 364,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		_fps.Items.AddRange(new object[2]
		{
			UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOX(),
			UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOY()
		});
		_fps.SelectedIndex = 0;
		_start = new Button
		{
			Left = 210,
			Top = 117,
			Width = 172,
			Height = 36,
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOz() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eOZ()),
			FlatStyle = FlatStyle.Flat,
			BackColor = Color.FromArgb(103, 52, 255),
			ForeColor = Color.White
		};
		_cancel = new Button
		{
			Left = 18,
			Top = 117,
			Width = 172,
			Height = 36,
			Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNr()),
			FlatStyle = FlatStyle.Flat
		};
		base.Controls.AddRange(new Control[4] { _status, _fps, _start, _cancel });
		_start.Click += async delegate
		{
			if (_recording == null)
			{
				StartRecording();
			}
			else
			{
				await FinishAsync(keep: true);
			}
		};
		_cancel.Click += async delegate
		{
			await FinishAsync(keep: false);
		};
		_timer.Tick += delegate
		{
			if (_recording != null)
			{
				_status.Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eob() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoB()) + _recording.Elapsed.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLT()) + (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoC());
			}
		};
		base.FormClosing += delegate(object? _, FormClosingEventArgs e)
		{
			if (!_closing && _recording != null)
			{
				e.Cancel = true;
				_ = FinishAsync(keep: false);
			}
		};
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (Environment.OSVersion.Version.Build >= 19041)
		{
			SetWindowDisplayAffinity(base.Handle, 17u);
		}
	}

	private void StartRecording()
	{
		try
		{
			_recording = TlLcdCaptureService.StartRecording(_region, (_fps.SelectedIndex == 1) ? 30 : 15);
			_fps.Enabled = false;
			_start.Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoA());
			_timer.Start();
			_ = ObserveAsync();
		}
		catch (Exception ex)
		{
			Failure = ex.Message;
			_closing = true;
			base.DialogResult = DialogResult.Cancel;
			Close();
		}
	}

	private async Task ObserveAsync()
	{
		bool flag = await _recording.Completion;
		if (!_closing && !base.IsDisposed)
		{
			_closing = true;
			_timer.Stop();
			if (flag)
			{
				OutputPath = _recording.Path;
				base.DialogResult = DialogResult.OK;
			}
			else
			{
				Failure = _recording.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRW();
				base.DialogResult = DialogResult.Cancel;
			}
			Close();
		}
	}

	private async Task FinishAsync(bool keep)
	{
		if (_closing)
		{
			return;
		}
		_closing = true;
		_timer.Stop();
		Button start = _start;
		bool flag2 = (_cancel.Enabled = false);
		bool enabled = flag2;
		start.Enabled = enabled;
		enabled = _recording != null;
		if (enabled)
		{
			enabled = await _recording.StopAsync(keep);
		}
		bool flag3 = enabled;
		if (base.IsDisposed)
		{
			return;
		}
		if (flag3)
		{
			OutputPath = _recording.Path;
			base.DialogResult = DialogResult.OK;
		}
		else
		{
			if (keep)
			{
				Failure = _recording?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRW();
			}
			base.DialogResult = DialogResult.Cancel;
		}
		Close();
	}

	private static Point ChooseLocation(Rectangle region, Rectangle workingArea, Size size)
	{
		foreach (Rectangle item in Screen.AllScreens.Select((Screen s) => s.WorkingArea))
		{
			Point[] array = new Point[2]
			{
				new Point(item.Left + 16, item.Top + 16),
				new Point(item.Right - size.Width - 16, item.Bottom - size.Height - 16)
			};
			foreach (Point point in array)
			{
				if (!region.IntersectsWith(new Rectangle(point, size)))
				{
					return point;
				}
			}
		}
		return new Point(workingArea.Left + 16, workingArea.Top + 16);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_timer.Dispose();
			_recording?.Dispose();
		}
		base.Dispose(disposing);
	}
}
