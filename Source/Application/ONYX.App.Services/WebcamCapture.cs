using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class WebcamCapture : IDisposable
{
	public enum Phase
	{
		Opening,
		Running,
		Failed,
		Lost,
		Stopped
	}

	private readonly FfmpegRunner _runner = new FfmpegRunner();

	private volatile bool _stopping;

	private DateTime _t0 = DateTime.MaxValue;

	private long _lastNotify;

	public bool Preview { get; }

	public string OutPath { get; }

	public WebcamDevices.Choice Mode { get; }

	public string DeviceName { get; }

	public Phase State { get; private set; }

	public WebcamDevices.OpenFailure Failure { get; private set; }

	public double Fps => _runner.LastFps;

	public double Seconds { get; private set; }

	public DateTime? T0Utc
	{
		get
		{
			if (!(_t0 == DateTime.MaxValue))
			{
				return _t0;
			}
			return null;
		}
	}

	public string ErrTail => _runner.ErrTail;

	public event Action? Changed;

	public WebcamCapture(bool preview, string outPath, WebcamDevices.Choice mode, string deviceName)
	{
		Preview = preview;
		OutPath = outPath;
		Mode = mode;
		DeviceName = deviceName;
	}

	public bool Start(string ffmpegExe, WebcamDevices.Device device, string videoArgs)
	{
		string text = WebcamDevices.InputArgs(device, Mode);
		string text2;
		if (!Preview)
		{
			text2 = RecordArgs(text, videoArgs, OutPath);
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(85, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etl());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EtM());
			defaultInterpolatedStringHandler.AppendFormatted(OutPath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string args = text2;
		_runner.Progress += OnProgress;
		_runner.Exited += OnExited;
		if (_runner.Start(ffmpegExe, args))
		{
			return true;
		}
		_runner.Progress -= OnProgress;
		_runner.Exited -= OnExited;
		State = Phase.Failed;
		Failure = WebcamDevices.OpenFailure.Unknown;
		return false;
	}

	private void OnProgress(double sec, double mb)
	{
		Seconds = sec;
		_t0 = WebcamDevices.FirstFrameUtc(DateTime.UtcNow, sec, _t0);
		bool num = State == Phase.Opening;
		if (num)
		{
			State = Phase.Running;
		}
		long tickCount = Environment.TickCount64;
		if (num || tickCount - _lastNotify >= 1000)
		{
			_lastNotify = tickCount;
			try
			{
				this.Changed?.Invoke();
			}
			catch
			{
			}
		}
	}

	private void OnExited(int code)
	{
		if (_stopping)
		{
			if (State != Phase.Failed)
			{
				State = Phase.Stopped;
			}
		}
		else if (State == Phase.Opening)
		{
			State = Phase.Failed;
			WebcamDevices.OpenFailure openFailure = WebcamDevices.ClassifyOpenError(_runner.ErrTail);
			Failure = ((openFailure == WebcamDevices.OpenFailure.None) ? WebcamDevices.OpenFailure.Unknown : openFailure);
		}
		else
		{
			State = Phase.Lost;
		}
		try
		{
			this.Changed?.Invoke();
		}
		catch
		{
		}
	}

	public async Task StopAsync()
	{
		_stopping = true;
		try
		{
			await _runner.StopAsync(Preview ? 1500 : 5000).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
		if ((uint)State <= 1u)
		{
			State = Phase.Stopped;
		}
	}

	public void Dispose()
	{
		_stopping = true;
		_runner.Progress -= OnProgress;
		_runner.Exited -= OnExited;
		_runner.Dispose();
	}

	public static string RecordArgs(string input, string videoArgs, string outPath)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(137, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Etm());
		defaultInterpolatedStringHandler.AppendFormatted(input);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWb());
		defaultInterpolatedStringHandler.AppendFormatted(videoArgs);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsr());
		defaultInterpolatedStringHandler.AppendFormatted(outPath);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static async Task<string> RunCaptureAsync(string ffmpegExe, string args, int timeoutMs = 8000)
	{
		_ = 1;
		try
		{
			using Process p = new Process
			{
				StartInfo = new ProcessStartInfo(ffmpegExe, args)
				{
					UseShellExecute = false,
					RedirectStandardError = true,
					CreateNoWindow = true
				}
			};
			if (!p.Start())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			Task<string> read = p.StandardError.ReadToEndAsync();
			using CancellationTokenSource cts = new CancellationTokenSource(timeoutMs);
			try
			{
				await p.WaitForExitAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GoE() + args);
				try
				{
					p.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			return await read.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Goe() + ex2.GetType().Name);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}
}
