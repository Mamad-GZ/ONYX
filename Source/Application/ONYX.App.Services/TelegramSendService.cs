using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class TelegramSendService
{
	public enum SendPhase
	{
		Idle,
		Uploading,
		Delivering,
		Done,
		Failed
	}

	private readonly AgentSettingsService _settings;

	private CancellationTokenSource? _cts;

	public SendPhase Phase { get; private set; }

	public double Pct { get; private set; }

	public long SentBytes { get; private set; }

	public long TotalBytes { get; private set; }

	public string? Error { get; private set; }

	public string? FileName { get; private set; }

	public double MbPerSec { get; private set; }

	public bool Busy
	{
		get
		{
			if ((uint)(Phase - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public event Action? Changed;

	public TelegramSendService(ServerApiClient api, AgentSettingsService settings)
	{
		_settings = settings;
	}

	public void Cancel()
	{
		try
		{
			_cts?.Cancel();
		}
		catch
		{
		}
	}

	public void Reset()
	{
		if (!Busy)
		{
			Phase = SendPhase.Idle;
			Pct = 0.0;
			SentBytes = 0L;
			TotalBytes = 0L;
			Error = null;
			FileName = null;
			MbPerSec = 0.0;
			Notify();
		}
	}

	public async Task<bool> SendAsync(string path, int durationSec, int width, int height)
	{
		if (Busy)
		{
			return false;
		}
		Error = null;
		MbPerSec = 0.0;
		FileName = Path.GetFileName(path);
		AgentSettings settings = _settings.Settings;
		FileInfo fileInfo;
		try
		{
			fileInfo = new FileInfo(path);
			if (!fileInfo.Exists)
			{
				Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNn());
				return false;
			}
		}
		catch
		{
			Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GNO());
			return false;
		}
		if (!TelegramBotService.IsConfigured(settings) || TelegramBotService.ActiveChatIdOf(settings).Length <= 0)
		{
			Fail(UiLang.IsEn ? "The bot is not connected yet." : "اتصال به تلگرام تنظیم نشده است.");
			return false;
		}
		TotalBytes = fileInfo.Length;
		SentBytes = 0L;
		Pct = 0.0;
		Phase = SendPhase.Uploading;
		Notify();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			DateTime startedUtc = DateTime.UtcNow;
			string text = await TelegramBotService.SendDocumentAsync(settings, path, null, delegate(double p)
			{
				Pct = Math.Round(p * 100.0, 1);
				SentBytes = (long)Math.Round(p * (double)TotalBytes);
				double totalSeconds = (DateTime.UtcNow - startedUtc).TotalSeconds;
				MbPerSec = ((totalSeconds > 0.25) ? ((double)SentBytes / 1048576.0 / totalSeconds) : 0.0);
				Notify();
			}, token).ConfigureAwait(continueOnCapturedContext: false);
			if (text != null)
			{
				Fail(text);
				return false;
			}
			Phase = SendPhase.Done;
			Pct = 100.0;
			SentBytes = TotalBytes;
			MbPerSec = 0.0;
			Notify();
			return true;
		}
		catch (OperationCanceledException)
		{
			Fail(UiLang.IsEn ? "Cancelled" : "لغو شد");
			return false;
		}
		catch (Exception ex2)
		{
			Fail(ex2.Message);
			return false;
		}
		finally
		{
			try
			{
				_cts?.Dispose();
			}
			catch
			{
			}
			_cts = null;
		}
	}

	private void Fail(string msg)
	{
		Error = msg;
		Phase = SendPhase.Failed;
		Notify();
	}

	private void Notify()
	{
		try
		{
			this.Changed?.Invoke();
		}
		catch
		{
		}
	}
}
