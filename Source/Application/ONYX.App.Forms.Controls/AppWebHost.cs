using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class AppWebHost : UserControl
{
	private const string VirtualHost = "onyx.app";

	private const string IconHost = "onyx.icons";

	private const string BannerHost = "onyx.banners";

	public static string? WebRootOverride;

	public static string? UserDataOverride;

	private WebView2 _web;

	private bool _coreReady;

	private object? _pendingState;

	private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private double? _pendingZoom;

	private WebView2RepairPanel? _fb;

	private const string PageErrorScript = "window.addEventListener('error', function (e) {\n  try {\n    var source = e.filename || (e.target && (e.target.src || e.target.href)) || '';\n    window.chrome.webview.postMessage(JSON.stringify({action:'pageError', value:{\n      name:e.error && e.error.name || 'ResourceError',\n      source:source.split('?')[0].split('#')[0], line:e.lineno || 0}}));\n  } catch (_) {}\n}, true);";

	private Timer? _pageWatchdog;

	private bool _pageReady;

	private bool _initializing;

	private bool _recoveryQueued;

	private bool _recreateRequested;

	private int _webGeneration;

	private int _unresponsiveReports;

	private int _failedLoadAttempts;

	private long _loadDeadline;

	private long _lastUnresponsiveReport;

	private ulong _navigationId;

	private double? _requestedZoom;

	private readonly Queue<long> _recoveryTimes = new Queue<long>();

	private Panel? _recoveryFallback;

	public string StartPage { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePK();


	public Func<string, byte[]?>? WebcamPreviewProvider { get; init; }

	public Color StartBackColor { get; init; } = Color.FromArgb(8, 8, 10);


	public event Action<GamingWebAction>? ActionReceived;

	public event Action? Ready;

	public event Action? Loading;

	public event Action? Initialized;

	public event Action<string>? InitError;

	public AppWebHost()
	{
		BackColor = Color.FromArgb(8, 8, 10);
		_web = CreateWebView();
		base.Controls.Add(_web);
	}

	public void SetThemeBackColor(Color c)
	{
		BackColor = c;
		try
		{
			_web.DefaultBackgroundColor = c;
		}
		catch
		{
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		SetThemeBackColor(StartBackColor);
		if (!_coreReady && !_initializing)
		{
			_ = InitializeWebAsync();
		}
	}

	private async Task InitAsync(WebView2 web, int generation)
	{
		string text = UserDataOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoW());
		Directory.CreateDirectory(text);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYY());
		defaultInterpolatedStringHandler.AppendFormatted(LogService.SinceStartMs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, text, new CoreWebView2EnvironmentOptions());
		if (!IsCurrentWeb(web, generation))
		{
			return;
		}
		await web.EnsureCoreWebView2Async(env);
		if (!IsCurrentWeb(web, generation))
		{
			return;
		}
		CoreWebView2 core = web.CoreWebView2 ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYy());
		await core.AddScriptToExecuteOnDocumentCreatedAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYZ() + InstallationIdentity.Current.Edition + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYz());
		await core.AddScriptToExecuteOnDocumentCreatedAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyA() + StoreEdition.Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYz());
		await core.AddScriptToExecuteOnDocumentCreatedAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gya() + ((InstallationIdentity.Current.Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ne()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyB());
		await core.AddScriptToExecuteOnDocumentCreatedAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyb());
		if (!IsCurrentWeb(web, generation))
		{
			return;
		}
		CoreWebView2Settings settings = core.Settings;
		settings.AreDefaultContextMenusEnabled = false;
		settings.IsZoomControlEnabled = false;
		settings.IsStatusBarEnabled = false;
		settings.AreBrowserAcceleratorKeysEnabled = false;
		settings.IsSwipeNavigationEnabled = false;
		settings.AreDevToolsEnabled = false;
		core.WebMessageReceived += delegate(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
		{
			if (IsCurrentWeb(web, generation))
			{
				OnWebMessage(sender, args);
			}
		};
		WatchWebCore(web, core, generation);
		try
		{
			web.AllowExternalDrop = false;
		}
		catch
		{
		}
		core.NavigationStarting += delegate(object? _, CoreWebView2NavigationStartingEventArgs a)
		{
			if (!IsCurrentWeb(web, generation))
			{
				a.Cancel = true;
			}
			else if (!IsTrustedUri(a.Uri))
			{
				a.Cancel = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYr() + a.Uri);
			}
			else
			{
				_navigationId = a.NavigationId;
				BeginPageLoad();
			}
		};
		core.NewWindowRequested += delegate(object? _, CoreWebView2NewWindowRequestedEventArgs a)
		{
			a.Handled = true;
		};
		core.AddWebResourceRequestedFilter(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyC(), CoreWebView2WebResourceContext.Image);
		core.WebResourceRequested += delegate(object? _, CoreWebView2WebResourceRequestedEventArgs a)
		{
			if (Uri.TryCreate(a.Request.Uri, UriKind.Absolute, out Uri result) && !(result.Scheme != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gju()) && !(result.Host != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYS()))
			{
				byte[] array = null;
				try
				{
					if (a.Request.Method == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYs())
					{
						array = WebcamPreviewProvider?.Invoke(a.Request.Uri);
					}
				}
				catch
				{
				}
				a.Response = env.CreateWebResourceResponse((array == null) ? null : new MemoryStream(array, writable: false), (array == null) ? 404 : 200, (array == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYt());
			}
		};
		string text2 = WebRootOverride ?? Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ERM(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azW());
		if (!Directory.Exists(text2) || !File.Exists(Path.Combine(text2, StartPage)))
		{
			throw new AppFilesMissingException(text2);
		}
		core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePl(), text2, CoreWebView2HostResourceAccessKind.Allow);
		try
		{
			string defaultSourceDirectory = TlLcdMediaLibrary.DefaultSourceDirectory;
			Directory.CreateDirectory(defaultSourceDirectory);
			core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyc(), defaultSourceDirectory, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyD() + ex.GetType().Name);
		}
		try
		{
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRE());
			Directory.CreateDirectory(text3);
			core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyd(), text3, CoreWebView2HostResourceAccessKind.Allow);
			core.SetVirtualHostNameToFolderMapping(IconHost, text3, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch
		{
		}
		try
		{
			string folderPath = BannerCacheService.FolderPath;
			Directory.CreateDirectory(folderPath);
			core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyE(), folderPath, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch
		{
		}
		try
		{
			string text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNy());
			Directory.CreateDirectory(text4);
			core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gye(), text4, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch
		{
		}
		try
		{
			string text5 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elH());
			Directory.CreateDirectory(text5);
			core.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyF(), text5, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch
		{
		}
		MapClipHosts();
		_coreReady = true;
		this.Initialized?.Invoke();
		web.Source = new Uri(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyf() + StartPage);
		double? pendingZoom = _pendingZoom;
		if (pendingZoom.HasValue)
		{
			double valueOrDefault = pendingZoom.GetValueOrDefault();
			_pendingZoom = null;
			SetZoom(valueOrDefault);
		}
	}

	public void MapClipHosts()
	{
		CoreWebView2 coreWebView = _web.CoreWebView2;
		if (coreWebView == null)
		{
			return;
		}
		try
		{
			string outputDir = RecorderService.OutputDir;
			Directory.CreateDirectory(outputDir);
			coreWebView.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePk(), outputDir, CoreWebView2HostResourceAccessKind.Allow);
			coreWebView.SetVirtualHostNameToFolderMapping("onyx.clips", outputDir, CoreWebView2HostResourceAccessKind.Allow);
			string thumbDir = RecorderService.ThumbDir;
			Directory.CreateDirectory(thumbDir);
			coreWebView.SetVirtualHostNameToFolderMapping(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePL(), thumbDir, CoreWebView2HostResourceAccessKind.Allow);
			coreWebView.SetVirtualHostNameToFolderMapping("onyx.thumbs", thumbDir, CoreWebView2HostResourceAccessKind.Allow);
		}
		catch
		{
		}
	}

	public void SetZoom(double zoom)
	{
		if (zoom <= 0.0 || double.IsNaN(zoom))
		{
			return;
		}
		_requestedZoom = zoom;
		if (!_coreReady || _web.CoreWebView2 == null)
		{
			_pendingZoom = zoom;
			return;
		}
		try
		{
			if (Math.Abs(_web.ZoomFactor - zoom) > 0.0005)
			{
				_web.ZoomFactor = zoom;
			}
		}
		catch
		{
		}
	}

	private static bool IsTrustedUri(string? uri)
	{
		if (Uri.TryCreate(uri, UriKind.Absolute, out Uri result) && string.Equals(result.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(result.Host, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePl(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void OnWebMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
	{
		if (base.IsDisposed || sender != _web.CoreWebView2)
		{
			return;
		}
		try
		{
			if (!IsTrustedUri(e.Source))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePM() + e.Source);
				return;
			}
		}
		catch
		{
			return;
		}
		string text;
		try
		{
			text = e.TryGetWebMessageAsString();
		}
		catch
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		GamingWebAction gamingWebAction;
		try
		{
			gamingWebAction = JsonSerializer.Deserialize<GamingWebAction>(text, JsonOpts);
		}
		catch
		{
			return;
		}
		if (gamingWebAction == null || string.IsNullOrEmpty(gamingWebAction.Action))
		{
			return;
		}
		if (gamingWebAction.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BFk())
		{
			MarkPageReady();
			return;
		}
		if (gamingWebAction.Action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePm())
		{
			LogPageError(gamingWebAction.Value);
			return;
		}
		try
		{
			this.ActionReceived?.Invoke(gamingWebAction);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePN() + gamingWebAction.Action + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), ex);
		}
	}

	public void PushState(object state)
	{
		if (!_coreReady || !_pageReady || _web.CoreWebView2 == null)
		{
			_pendingState = state;
			return;
		}
		try
		{
			string webMessageAsJson = JsonSerializer.Serialize(new
			{
				type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iv(),
				state = state
			}, JsonOpts);
			_web.CoreWebView2.PostWebMessageAsJson(webMessageAsJson);
		}
		catch (Exception ex) when (((ex is InvalidOperationException || ex is COMException) ? 1 : 0) != 0)
		{
			QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePn() + ex.GetType().Name, recreate: true);
		}
		catch (Exception ex2)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePO(), ex2);
		}
	}

	public void PushFan(string stateJson)
	{
		if (!_coreReady || !_pageReady || _web.CoreWebView2 == null)
		{
			return;
		}
		try
		{
			_web.CoreWebView2.PostWebMessageAsJson("{\"type\":\"fanc\",\"data\":" + stateJson + "}");
		}
		catch
		{
		}
	}

	public void PushFrameLock(string stateJson)
	{
		if (!_coreReady || !_pageReady || _web.CoreWebView2 == null)
		{
			return;
		}
		try
		{
			_web.CoreWebView2.PostWebMessageAsJson("{\"type\":\"flc\",\"data\":" + stateJson + "}");
		}
		catch
		{
		}
	}

	public void PostAudio(double level, double bass, double mid, double treble, double beat)
	{
		if (!_coreReady || !_pageReady || _web.CoreWebView2 == null)
		{
			return;
		}
		try
		{
			_web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new
			{
				type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePo(),
				a = new double[5]
				{
					R(level),
					R(bass),
					R(mid),
					R(treble),
					R(beat)
				}
			}, JsonOpts));
		}
		catch
		{
		}
		static double R(double v)
		{
			return Math.Round(Math.Clamp(v, 0.0, 1.0), 3);
		}
	}

	public bool PostNav(string tab)
	{
		if (!_coreReady || !_pageReady || _web.CoreWebView2 == null)
		{
			return false;
		}
		try
		{
			_web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new
			{
				type = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePP(),
				tab = tab
			}, JsonOpts));
			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task<string> EvalAsync(string js)
	{
		if (_web.CoreWebView2 == null)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYx());
		}
		return await _web.CoreWebView2.ExecuteScriptAsync(js);
	}

	public async Task CaptureAsync(Stream target)
	{
		if (_web.CoreWebView2 == null)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYx());
		}
		await _web.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, target);
	}

	private void ShowRuntimeFallback(string? detail = null, bool appFilesMissing = false)
	{
		string detail2 = detail;
		if (base.InvokeRequired)
		{
			try
			{
				BeginInvoke(delegate
				{
					ShowRuntimeFallback(detail2, appFilesMissing);
				});
				return;
			}
			catch
			{
				return;
			}
		}
		if (_fb == null)
		{
			if (detail2 != null)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePp() + detail2);
			}
			_fb = new WebView2RepairPanel(appFilesMissing)
			{
				Dock = DockStyle.Fill
			};
			base.Controls.Add(_fb);
			_fb.BringToFront();
		}
	}

	private static void LogPageError(JsonElement value)
	{
		if (value.ValueKind == JsonValueKind.Object)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePQ());
			defaultInterpolatedStringHandler.AppendFormatted(Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dw()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kK());
			defaultInterpolatedStringHandler.AppendFormatted(Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bwS()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ds());
			defaultInterpolatedStringHandler.AppendFormatted(Read(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ciR()));
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		string Read(string key)
		{
			if (!value.TryGetProperty(key, out var value2))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return value2.ToString();
		}
	}

	private WebView2 CreateWebView()
	{
		return new WebView2
		{
			Dock = DockStyle.Fill,
			DefaultBackgroundColor = BackColor
		};
	}

	private bool IsCurrentWeb(WebView2 web, int generation)
	{
		if (!base.IsDisposed && !base.Disposing && generation == _webGeneration)
		{
			return web == _web;
		}
		return false;
	}

	private async Task InitializeWebAsync()
	{
		WebView2 web = _web;
		int generation = _webGeneration;
		_initializing = true;
		BeginPageLoad(initializing: true);
		try
		{
			await InitAsync(web, generation);
		}
		catch (Exception ex)
		{
			if (IsCurrentWeb(web, generation))
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GyG(), ex);
				this.InitError?.Invoke(ex.Message);
				if (ex is AppFilesMissingException || WebView2Runtime.Detect().State != WebView2Runtime.RuntimeState.Ok)
				{
					_pageWatchdog?.Stop();
					ShowRuntimeFallback(ex.Message, ex is AppFilesMissingException);
				}
				else
				{
					QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gyg(), recreate: true);
				}
			}
		}
		finally
		{
			if (IsCurrentWeb(web, generation))
			{
				_initializing = false;
			}
		}
	}

	private void BeginPageLoad(bool initializing = false)
	{
		_pageReady = false;
		_loadDeadline = Environment.TickCount64 + (initializing ? 30000 : 20000);
		if (_pageWatchdog == null)
		{
			_pageWatchdog = new Timer
			{
				Interval = 1000
			};
		}
		_pageWatchdog.Tick -= CheckPageReadiness;
		_pageWatchdog.Tick += CheckPageReadiness;
		_pageWatchdog.Start();
		try
		{
			this.Loading?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePq(), ex);
		}
	}

	private void CheckPageReadiness(object? sender, EventArgs e)
	{
		if (!base.IsDisposed && !base.Disposing && !_pageReady && !_recoveryQueued && _recoveryFallback == null && Environment.TickCount64 >= _loadDeadline)
		{
			QueueRecovery(_coreReady ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePR(), recreate: true);
		}
	}

	private void WatchWebCore(WebView2 web, CoreWebView2 core, int generation)
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePS() + StartPage + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePs() + core.Environment.BrowserVersionString);
		core.NavigationCompleted += delegate(object? _, CoreWebView2NavigationCompletedEventArgs e)
		{
			if (IsCurrentWeb(web, generation) && e.NavigationId == _navigationId)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(51, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYU());
				defaultInterpolatedStringHandler2.AppendFormatted(StartPage);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYu());
				defaultInterpolatedStringHandler2.AppendFormatted(e.IsSuccess);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXM());
				defaultInterpolatedStringHandler2.AppendFormatted(e.WebErrorStatus);
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				if (!e.IsSuccess && e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled)
				{
					QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYV() + e.WebErrorStatus);
				}
			}
		};
		core.ProcessFailed += delegate(object? _, CoreWebView2ProcessFailedEventArgs e)
		{
			if (IsCurrentWeb(web, generation))
			{
				string value;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
				try
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
					defaultInterpolatedStringHandler.AppendFormatted(e.Reason);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFb());
					defaultInterpolatedStringHandler.AppendFormatted(e.ExitCode);
					value = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				catch
				{
					value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYv());
				defaultInterpolatedStringHandler.AppendFormatted(e.ProcessFailedKind);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				switch (e.ProcessFailedKind)
				{
				case CoreWebView2ProcessFailedKind.BrowserProcessExited:
					QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYW(), recreate: true);
					break;
				case CoreWebView2ProcessFailedKind.RenderProcessExited:
					QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYw());
					break;
				case CoreWebView2ProcessFailedKind.RenderProcessUnresponsive:
				{
					long tickCount = Environment.TickCount64;
					if (tickCount - _lastUnresponsiveReport > 30000)
					{
						_unresponsiveReports = 0;
					}
					_lastUnresponsiveReport = tickCount;
					if (++_unresponsiveReports >= 2)
					{
						QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYX(), recreate: true);
					}
					break;
				}
				}
			}
		};
	}

	private void MarkPageReady()
	{
		_pageReady = true;
		_unresponsiveReports = 0;
		_failedLoadAttempts = 0;
		_pageWatchdog?.Stop();
		ClearRecoveryFallback();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePT() + StartPage);
		if (_pendingState != null)
		{
			object pendingState = _pendingState;
			_pendingState = null;
			PushState(pendingState);
		}
		try
		{
			this.Ready?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePt(), ex);
		}
	}

	private void QueueRecovery(string reason, bool recreate = false, bool automatic = true)
	{
		if (base.IsDisposed || base.Disposing || !base.IsHandleCreated)
		{
			return;
		}
		if (base.InvokeRequired)
		{
			try
			{
				BeginInvoke(delegate
				{
					QueueRecovery(reason, recreate, automatic);
				});
				return;
			}
			catch (InvalidOperationException)
			{
				return;
			}
		}
		if (_recoveryQueued)
		{
			_recreateRequested |= recreate;
		}
		else
		{
			if (automatic && _recoveryFallback != null)
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			long result;
			while (_recoveryTimes.TryPeek(out result) && tickCount - result >= 60000)
			{
				_recoveryTimes.Dequeue();
			}
			if (!automatic || (_failedLoadAttempts < 2 && _recoveryTimes.Count < 2))
			{
				if (!automatic)
				{
					_recoveryTimes.Clear();
					_failedLoadAttempts = 0;
					ClearRecoveryFallback();
				}
				_failedLoadAttempts++;
				_recoveryTimes.Enqueue(tickCount);
				_recoveryQueued = true;
				_recreateRequested = recreate;
				BeginPageLoad();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePU());
				defaultInterpolatedStringHandler.AppendFormatted(StartPage);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cUd());
				defaultInterpolatedStringHandler.AppendFormatted(_recoveryTimes.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
				defaultInterpolatedStringHandler.AppendFormatted(reason);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				try
				{
					BeginInvoke(RecoverPage);
					return;
				}
				catch (InvalidOperationException)
				{
					_recoveryQueued = false;
					return;
				}
			}
			ShowPageRecoveryFallback(reason);
		}
	}

	private void RecoverPage()
	{
		try
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			_unresponsiveReports = 0;
			if (!_recreateRequested && _coreReady)
			{
				CoreWebView2 coreWebView = _web.CoreWebView2;
				if (coreWebView != null)
				{
					try
					{
						coreWebView.Reload();
						return;
					}
					catch (Exception ex)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePu() + ex.GetType().Name);
					}
				}
			}
			WebView2 web = _web;
			_webGeneration++;
			_coreReady = false;
			_initializing = false;
			_pendingZoom = _requestedZoom;
			_web = CreateWebView();
			base.Controls.Remove(web);
			web.Dispose();
			base.Controls.Add(_web);
			_web.BringToFront();
			_ = InitializeWebAsync();
		}
		catch (Exception ex2)
		{
			if (!base.IsDisposed && !base.Disposing)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePV(), ex2);
				ShowPageRecoveryFallback(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePv());
			}
		}
		finally
		{
			_recoveryQueued = false;
		}
	}

	private void ShowPageRecoveryFallback(string reason)
	{
		_pageReady = false;
		_pageWatchdog?.Stop();
		if (_recoveryFallback == null && !base.IsDisposed && !base.Disposing)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePW() + reason);
			try
			{
				this.Loading?.Invoke();
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePq(), ex);
			}
			_web.Visible = false;
			_recoveryFallback = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = BackColor
			};
			Label value = new Label
			{
				AutoSize = false,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleCenter,
				ForeColor = Color.FromArgb(220, 220, 224),
				Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePw())
			};
			Button button = new Button
			{
				Dock = DockStyle.Bottom,
				Height = 48,
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.FromArgb(92, 59, 180),
				ForeColor = Color.White,
				Text = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePx() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeZ())
			};
			button.Click += delegate
			{
				QueueRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ePY(), recreate: true, automatic: false);
			};
			_recoveryFallback.Controls.Add(value);
			_recoveryFallback.Controls.Add(button);
			base.Controls.Add(_recoveryFallback);
			_recoveryFallback.BringToFront();
		}
	}

	private void ClearRecoveryFallback()
	{
		Panel recoveryFallback = _recoveryFallback;
		if (recoveryFallback != null)
		{
			_recoveryFallback = null;
			base.Controls.Remove(recoveryFallback);
			recoveryFallback.Dispose();
			_web.Visible = true;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_webGeneration++;
			_pageWatchdog?.Stop();
			_pageWatchdog?.Dispose();
			_pageWatchdog = null;
		}
		base.Dispose(disposing);
	}
}
