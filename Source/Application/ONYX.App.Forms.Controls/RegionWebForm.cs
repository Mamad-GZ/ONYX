using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class RegionWebForm : Form
{
	private static readonly Point OffScreen = new Point(-40000, -40000);

	private Rectangle _monBounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);

	private static RegionWebForm? _instance;

	private readonly WebView2 _web = new WebView2
	{
		Dock = DockStyle.Fill,
		DefaultBackgroundColor = Color.Transparent
	};

	private Bitmap? _shotBmp;

	private bool _coreReady;

	private bool _busy;

	private bool _revealed;

	private Action<bool, Rectangle, Rectangle>? _done;

	private string? _pendingNav;

	private Timer? _watchdog;

	private static Task<CoreWebView2Environment>? _envTask;

	public bool Ok { get; private set; }

	public Rectangle Selection { get; private set; }

	public Rectangle LastRect { get; private set; }

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 128;
			return createParams;
		}
	}

	private static string ShotDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName);

	public static void Open(Rectangle monitorBounds, Rectangle? initial, Action<bool, Rectangle, Rectangle> done)
	{
		RegionWebForm regionWebForm = _instance ?? (_instance = Create());
		if (!regionWebForm._busy)
		{
			if (monitorBounds.Width >= 2 && monitorBounds.Height >= 2)
			{
				regionWebForm._monBounds = monitorBounds;
			}
			regionWebForm._busy = true;
			regionWebForm._done = done;
			regionWebForm.BeginOpen(initial);
		}
	}

	public static void Prewarm()
	{
		try
		{
			EnvAsync();
			if (_instance == null)
			{
				_instance = Create();
			}
		}
		catch
		{
		}
	}

	private static RegionWebForm Create()
	{
		RegionWebForm regionWebForm = new RegionWebForm();
		try
		{
			regionWebForm._web.Visible = true;
			regionWebForm._pendingNav = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epf();
			regionWebForm.Show();
		}
		catch
		{
		}
		return regionWebForm;
	}

	private static Task<CoreWebView2Environment> EnvAsync()
	{
		Task<CoreWebView2Environment> envTask = _envTask;
		if ((envTask != null && (envTask.IsFaulted || envTask.IsCanceled)) ? true : false)
		{
			_envTask = null;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epG());
		defaultInterpolatedStringHandler.AppendFormatted(LogService.SinceStartMs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return _envTask ?? (_envTask = CoreWebView2Environment.CreateAsync(null, Path.Combine(ShotDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epg()), new CoreWebView2EnvironmentOptions()));
	}

	private RegionWebForm()
	{
		Rectangle monBounds = _monBounds;
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.Manual;
		base.Bounds = new Rectangle(OffScreen, monBounds.Size);
		base.TopMost = true;
		base.ShowInTaskbar = false;
		BackColor = Color.Black;
		BackgroundImageLayout = ImageLayout.Stretch;
		base.KeyPreview = true;
		base.Controls.Add(_web);
	}

	private void BeginOpen(Rectangle? initial)
	{
		Ok = false;
		_revealed = false;
		LastRect = initial ?? Rectangle.Empty;
		Rectangle real = _monBounds;
		base.Bounds = new Rectangle(OffScreen, real.Size);
		long ver = DateTime.UtcNow.Ticks;
		Rectangle? init = initial;
		Task.Run(delegate
		{
			Bitmap bitmap = null;
			try
			{
				bitmap = new Bitmap(real.Width, real.Height);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.CopyFromScreen(real.Location, Point.Empty, real.Size);
				}
				Directory.CreateDirectory(ShotDir);
				bitmap.Save(Path.Combine(ShotDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyQ()), ImageFormat.Jpeg);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyq() + ex.GetType().Name);
				bitmap?.Dispose();
				bitmap = null;
			}
			Bitmap pic = bitmap;
			try
			{
				if (base.IsDisposed)
				{
					pic?.Dispose();
				}
				else
				{
					BeginInvoke(delegate
					{
						if (pic != null)
						{
							BackgroundImage = null;
							_shotBmp?.Dispose();
							_shotBmp = pic;
							BackgroundImage = _shotBmp;
						}
						string text;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
						if (init.HasValue)
						{
							Rectangle valueOrDefault = init.GetValueOrDefault();
							if (valueOrDefault.Width >= 2)
							{
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 5);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKc());
								defaultInterpolatedStringHandler.AppendFormatted(ver);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyR());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.X - real.X);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyr());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Y - real.Y);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyS());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Width);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gys());
								defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Height);
								text = defaultInterpolatedStringHandler.ToStringAndClear();
								goto IL_0188;
							}
						}
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKc());
						defaultInterpolatedStringHandler.AppendFormatted(ver);
						text = defaultInterpolatedStringHandler.ToStringAndClear();
						goto IL_0188;
						IL_0188:
						string text2 = text;
						_pendingNav = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyT() + text2 + (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						TryNavigate();
						StartWatchdog();
					});
				}
			}
			catch
			{
				pic?.Dispose();
			}
		});
	}

	private void Reveal()
	{
		if (_revealed)
		{
			return;
		}
		_revealed = true;
		Rectangle monBounds = _monBounds;
		base.Bounds = monBounds;
		try
		{
			BringToFront();
			Activate();
			_web.Focus();
		}
		catch
		{
		}
	}

	private void Park()
	{
		try
		{
			base.Location = OffScreen;
		}
		catch
		{
		}
	}

	private void StartWatchdog()
	{
		if (_watchdog == null)
		{
			_watchdog = new Timer
			{
				Interval = 6000
			};
		}
		_watchdog.Stop();
		_watchdog.Tick -= WatchdogTick;
		_watchdog.Tick += WatchdogTick;
		_watchdog.Start();
	}

	private void WatchdogTick(object? s, EventArgs e)
	{
		_watchdog.Stop();
		if (_revealed || _web.CoreWebView2 == null)
		{
			if (_web.CoreWebView2 == null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epH());
				Finish(ok: false);
			}
		}
		else
		{
			Reveal();
		}
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (keyData == Keys.Escape && _busy)
		{
			Finish(ok: false);
			return true;
		}
		return base.ProcessCmdKey(ref msg, keyData);
	}

	protected override async void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (_coreReady)
		{
			return;
		}
		try
		{
			CoreWebView2Environment environment = await EnvAsync();
			await _web.EnsureCoreWebView2Async(environment);
			CoreWebView2 coreWebView = _web.CoreWebView2;
			coreWebView.Settings.AreDefaultContextMenusEnabled = false;
			coreWebView.Settings.IsZoomControlEnabled = false;
			coreWebView.SetVirtualHostNameToFolderMapping(folderPath: AppWebHost.WebRootOverride ?? Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW()), hostName: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePl(), accessKind: CoreWebView2HostResourceAccessKind.Allow);
			coreWebView.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyU(), ShotDir, CoreWebView2HostResourceAccessKind.Allow);
			coreWebView.WebMessageReceived += OnMsg;
			_coreReady = true;
			TryNavigate();
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyu());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJc());
			defaultInterpolatedStringHandler.AppendFormatted(ex.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			if (_busy)
			{
				Finish(ok: false);
			}
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		TryNavigate();
	}

	private void TryNavigate()
	{
		string pendingNav = _pendingNav;
		if (pendingNav == null || !_coreReady || _web.CoreWebView2 == null || !base.IsHandleCreated)
		{
			return;
		}
		_pendingNav = null;
		try
		{
			_web.CoreWebView2.Navigate(pendingNav);
		}
		catch
		{
		}
	}

	private void OnMsg(object? s, CoreWebView2WebMessageReceivedEventArgs e)
	{
		bool flag = false;
		bool flag2 = false;
		Rectangle rectangle = Rectangle.Empty;
		try
		{
			JsonElement rootElement = JsonDocument.Parse(e.TryGetWebMessageAsString()).RootElement;
			if (rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGY()).GetString() != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ejI())
			{
				return;
			}
			Rectangle monBounds = _monBounds;
			if (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk(), out var value) && value.GetBoolean())
			{
				if (_busy)
				{
					try
					{
						BeginInvoke(Reveal);
						return;
					}
					catch
					{
						return;
					}
				}
				return;
			}
			if (rootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eHX(), out var value2) && value2.GetBoolean())
			{
				LastRect = new Rectangle(monBounds.X + rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).GetInt32(), monBounds.Y + rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL()).GetInt32(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()).GetInt32(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()).GetInt32());
				return;
			}
			flag = true;
			flag2 = rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()).GetBoolean();
			if (flag2)
			{
				Rectangle rectangle3 = (LastRect = new Rectangle(monBounds.X + rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()).GetInt32(), monBounds.Y + rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.byL()).GetInt32(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt()).GetInt32(), rootElement.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bT()).GetInt32()));
				rectangle = rectangle3;
			}
		}
		catch
		{
		}
		if (!flag)
		{
			return;
		}
		bool fOk = flag2;
		Rectangle fSel = rectangle;
		try
		{
			BeginInvoke(delegate
			{
				Selection = fSel;
				Finish(fOk);
			});
		}
		catch
		{
		}
	}

	private void Finish(bool ok)
	{
		if (!_busy)
		{
			return;
		}
		_watchdog?.Stop();
		Ok = ok;
		Park();
		try
		{
			BackgroundImage = null;
			_shotBmp?.Dispose();
			_shotBmp = null;
			_web.CoreWebView2?.ExecuteScriptAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eph());
		}
		catch
		{
		}
		Action<bool, Rectangle, Rectangle> done = _done;
		_done = null;
		_busy = false;
		try
		{
			done?.Invoke(ok, Selection, LastRect);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epI() + ex.GetType().Name);
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
			if (_busy)
			{
				Finish(ok: false);
			}
		}
		else
		{
			base.OnFormClosing(e);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_watchdog?.Dispose();
			_shotBmp?.Dispose();
		}
		base.Dispose(disposing);
	}
}
