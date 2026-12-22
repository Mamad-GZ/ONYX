using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Forms.Theme;
using ONYX.App.Services;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms.Controls;

public sealed class WebView2RepairPanel : UserControl
{
	private readonly Panel _card;

	private readonly Label _title;

	private readonly Label _sub;

	private readonly Label _status;

	private readonly Button _btn;

	private readonly ProgressBar _bar;

	private readonly bool _filesMissing;

	private bool _busy;

	private const string DownloadPage = "https://developer.microsoft.com/en-us/microsoft-edge/webview2/";

	public WebView2RepairPanel(bool appFilesMissing = false)
	{
		GcFonts.EnsureInitialized();
		_filesMissing = appFilesMissing;
		bool flag = WebView2Runtime.Detect().State == WebView2Runtime.RuntimeState.Broken;
		BackColor = GcColors.Base;
		RightToLeft = UiLang.Rtl;
		_card = new Panel
		{
			Width = 520,
			Height = 235,
			BackColor = GcColors.Base
		};
		_title = new Label
		{
			AutoSize = false,
			Width = 520,
			Height = 30,
			Top = 0,
			RightToLeft = UiLang.Rtl,
			TextAlign = ContentAlignment.MiddleCenter,
			ForeColor = GcColors.Text,
			Font = GcFonts.Persian(13f, GcWeight.ExtraBold),
			Text = (appFilesMissing ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epJ() : (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DFa()))
		};
		_sub = new Label
		{
			AutoSize = false,
			Width = 520,
			Height = 56,
			Top = 40,
			RightToLeft = UiLang.Rtl,
			TextAlign = ContentAlignment.TopCenter,
			ForeColor = Color.FromArgb(160, 160, 166),
			Font = GcFonts.Persian(10f),
			Text = (appFilesMissing ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epj())
		};
		_btn = new Button
		{
			Text = (appFilesMissing ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epk()),
			Width = 200,
			Height = 40,
			Top = 110,
			Left = 160,
			FlatStyle = FlatStyle.Flat,
			ForeColor = Color.White,
			BackColor = GcColors.Violet,
			Font = GcFonts.Persian(11f, GcWeight.DemiBold),
			Cursor = Cursors.Hand
		};
		_btn.FlatAppearance.BorderSize = 0;
		_btn.Click += async delegate
		{
			if (_filesMissing)
			{
				OpenDownloadPage();
			}
			else
			{
				await RunSelfHealAsync();
			}
		};
		_bar = new ProgressBar
		{
			Width = 440,
			Height = 8,
			Top = 168,
			Left = 40,
			Style = ProgressBarStyle.Continuous,
			Minimum = 0,
			Maximum = 100,
			MarqueeAnimationSpeed = 30,
			Visible = false
		};
		_status = new Label
		{
			AutoSize = false,
			Width = 520,
			Height = 44,
			Top = 185,
			RightToLeft = UiLang.Rtl,
			TextAlign = ContentAlignment.TopCenter,
			ForeColor = Color.FromArgb(160, 160, 166),
			Font = GcFonts.Persian(9.5f),
			Text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		};
		Control[] array = new Control[3] { _title, _sub, _btn };
		foreach (Control obj in array)
		{
			obj.Text = UiLang.TLines(obj.Text);
		}
		_card.Controls.AddRange(new Control[5] { _title, _sub, _btn, _bar, _status });
		base.Controls.Add(_card);
		base.Resize += delegate
		{
			Relayout();
		};
		Relayout();
	}

	private void Relayout()
	{
		int num = Math.Min(520, Math.Max(260, base.Width - 24));
		_card.Width = num;
		Label[] array = new Label[3] { _title, _sub, _status };
		foreach (Label obj in array)
		{
			obj.Left = 0;
			obj.Width = num;
		}
		_btn.Width = Math.Min(200, Math.Max(140, num - 40));
		_btn.Left = (num - _btn.Width) / 2;
		_bar.Width = Math.Min(440, Math.Max(160, num - 40));
		_bar.Left = (num - _bar.Width) / 2;
		_card.Location = new Point(Math.Max(0, (base.Width - _card.Width) / 2), Math.Max(0, (base.Height - _card.Height) / 2));
	}

	private async Task RunSelfHealAsync()
	{
		if (_busy)
		{
			return;
		}
		_busy = true;
		_btn.Visible = false;
		_btn.Enabled = false;
		_bar.Visible = true;
		_bar.Style = ProgressBarStyle.Marquee;
		SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dez());
		try
		{
			WebView2Runtime.Detection det = WebView2Runtime.Detect();
			if (det.State == WebView2Runtime.RuntimeState.Ok)
			{
				RestartApp();
				return;
			}
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZd());
			string text = await WebView2Runtime.FetchRuntimeUrlAsync(WebView2Runtime.InfoEndpoints(WebView2Runtime.AccountApiUrl, WebView2Runtime.AgentApiUrl), LogService.Info);
			if (string.IsNullOrWhiteSpace(text))
			{
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZE());
				return;
			}
			string text2 = Path.Combine(Path.GetTempPath(), StoreEdition.DataFolder + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoW());
			Directory.CreateDirectory(text2);
			string dest = Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gow());
			_bar.Style = ProgressBarStyle.Continuous;
			Progress<WebView2Runtime.DownloadProgress> progress = new Progress<WebView2Runtime.DownloadProgress>(delegate(WebView2Runtime.DownloadProgress p)
			{
				double? fraction = p.Fraction;
				if (fraction.HasValue)
				{
					double valueOrDefault = fraction.GetValueOrDefault();
					_bar.Value = (int)Math.Clamp(valueOrDefault * 100.0, 0.0, 100.0);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epO());
					defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(valueOrDefault * 100.0));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aaD());
					SetStatus(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			});
			try
			{
				await WebView2Runtime.DownloadAsync(text, dest, progress, CancellationToken.None);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZe() + ex.Message);
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZF());
				return;
			}
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZf());
			if (!WebView2Runtime.VerifyMicrosoftSigned(dest, out var reason))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZG() + reason);
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZg());
				return;
			}
			_bar.Style = ProgressBarStyle.Marquee;
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZH());
			bool flag = det.State == WebView2Runtime.RuntimeState.Broken;
			ProcessStartInfo startInfo = new ProcessStartInfo(Environment.ProcessPath ?? Application.ExecutablePath)
			{
				UseShellExecute = true,
				Verb = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZh(),
				Arguments = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZI() + dest + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZi() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX())
			};
			Process process;
			try
			{
				process = Process.Start(startInfo);
			}
			catch (Win32Exception)
			{
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZJ());
				return;
			}
			await process.WaitForExitAsync();
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZj());
			if (WebView2Runtime.Detect().State == WebView2Runtime.RuntimeState.Ok)
			{
				SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZK());
				await Task.Delay(700);
				RestartApp();
			}
			else
			{
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZk());
			}
		}
		catch (Exception ex3)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZL(), ex3);
			Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GZl());
		}
		finally
		{
			_busy = false;
		}
	}

	private void OpenDownloadPage()
	{
		try
		{
			Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epl())
			{
				UseShellExecute = true
			});
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epM());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epm() + ex.Message);
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epN());
		}
	}

	private void SetStatus(string s)
	{
		_status.Text = UiLang.T(s);
	}

	private void Fail(string msg)
	{
		_bar.Visible = false;
		SetStatus(msg);
		_btn.Text = UiLang.T(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeZ());
		_btn.Visible = true;
		_btn.Enabled = true;
	}

	private static void RestartApp()
	{
		try
		{
			string text = Environment.ProcessPath ?? Application.ExecutablePath;
			Process.Start(new ProcessStartInfo(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.amC(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.epn() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk())
			{
				CreateNoWindow = true,
				UseShellExecute = false,
				WindowStyle = ProcessWindowStyle.Hidden
			});
		}
		catch
		{
		}
		RunMarkerService.NoteIntentionalRestart(AppInfo.Version);
		Environment.Exit(0);
	}
}
