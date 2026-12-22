using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdCaptureRecording : IDisposable
{
	private readonly Process _process;

	private readonly TlLcdCaptureService.CaptureJob _job;

	private readonly TlLcdCaptureFile _file;

	private readonly SemaphoreSlim _stop = new SemaphoreSlim(1, 1);

	private readonly Stopwatch _elapsed = Stopwatch.StartNew();

	private int _discard;

	private int _disposed;

	public string Path => _file.Path;

	public TimeSpan Elapsed => _elapsed.Elapsed;

	public string? Error { get; private set; }

	public Task<bool> Completion { get; }

	internal TlLcdCaptureRecording(Process process, TlLcdCaptureService.CaptureJob job, TlLcdCaptureFile file)
	{
		_process = process;
		_job = job;
		_file = file;
		Completion = WatchAsync();
	}

	private async Task<bool> WatchAsync()
	{
		Task errorDrain = DrainErrorsAsync();
		try
		{
			await _process.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false);
			await errorDrain.ConfigureAwait(continueOnCapturedContext: false);
			_elapsed.Stop();
			if (Volatile.Read(ref _discard) != 0)
			{
				return false;
			}
			bool flag = _process.ExitCode != 0 || !File.Exists(Path);
			if (!flag)
			{
				long length = new FileInfo(Path).Length;
				flag = ((length <= 0 || length > 1073741824) ? true : false);
			}
			if (flag)
			{
				if (Error == null)
				{
					Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRW();
				}
				return false;
			}
			return true;
		}
		catch
		{
			Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRW();
			return false;
		}
	}

	private async Task DrainErrorsAsync()
	{
		try
		{
			while (true)
			{
				string text = await _process.StandardError.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (text != null)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRV();
					}
					continue;
				}
				break;
			}
		}
		catch
		{
		}
	}

	public async Task<bool> StopAsync(bool keep)
	{
		if (!keep)
		{
			Interlocked.Exchange(ref _discard, 1);
		}
		await _stop.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			if (!Completion.IsCompleted)
			{
				if (!keep)
				{
					_job.Dispose();
				}
				else
				{
					try
					{
						await _process.StandardInput.WriteLineAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA()).ConfigureAwait(continueOnCapturedContext: false);
						await _process.StandardInput.FlushAsync().ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
					}
				}
				try
				{
					await _process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(keep ? 8 : 2)).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (TimeoutException)
				{
					Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRv();
					Interlocked.Exchange(ref _discard, 1);
					_job.Dispose();
					try
					{
						if (!_process.HasExited)
						{
							_process.Kill(entireProcessTree: true);
						}
					}
					catch
					{
					}
					try
					{
						await _process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(2.0)).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
					}
				}
			}
			try
			{
				return await Completion.WaitAsync(TimeSpan.FromSeconds(2.0)).ConfigureAwait(continueOnCapturedContext: false) && keep;
			}
			catch (TimeoutException)
			{
				Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRv();
				return false;
			}
		}
		finally
		{
			_stop.Release();
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}
		Interlocked.Exchange(ref _discard, 1);
		_job.Dispose();
		try
		{
			if (!_process.HasExited)
			{
				_process.Kill(entireProcessTree: true);
			}
		}
		catch
		{
		}
		_process.Dispose();
		_file.Dispose();
	}
}
