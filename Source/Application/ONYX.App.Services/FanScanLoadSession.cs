using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;

namespace ONYX.App.Services;

internal sealed class FanScanLoadSession : IAsyncDisposable
{
	private readonly CancellationTokenSource _stop;

	private readonly Func<Task> _restoreFan;

	private int _disposed;

	internal Task<WorkerRunner.WorkerResult> Graphics { get; }

	internal Task<WorkerRunner.WorkerResult> Memory { get; }

	internal MeasurementFailure StartupFailure
	{
		get
		{
			if (!Graphics.IsCompletedSuccessfully || !Graphics.Result.Failure.Present)
			{
				if (!Memory.IsCompletedSuccessfully || !Memory.Result.Failure.Present)
				{
					return default(MeasurementFailure);
				}
				return Memory.Result.Failure;
			}
			return Graphics.Result.Failure;
		}
	}

	internal FanScanLoadSession(CancellationToken token, Func<CancellationToken, Task<WorkerRunner.WorkerResult>> graphics, Func<CancellationToken, Task<WorkerRunner.WorkerResult>> memory, Func<Task> restoreFan)
	{
		_stop = CancellationTokenSource.CreateLinkedTokenSource(token);
		_restoreFan = restoreFan;
		Graphics = Start(graphics);
		Memory = Start(memory);
	}

	private Task<WorkerRunner.WorkerResult> Start(Func<CancellationToken, Task<WorkerRunner.WorkerResult>> start)
	{
		try
		{
			return start(_stop.Token);
		}
		catch (Exception ex)
		{
			return Task.FromResult(new WorkerRunner.WorkerResult(null, TimedOut: false, Cancelled: false, -1, new MeasurementFailure(MeasurementFailureKind.LaunchFailed, (ex is Win32Exception ex2) ? ex2.NativeErrorCode : 0, ex.GetType().Name)));
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}
		try
		{
			try
			{
				_stop.Cancel();
			}
			catch
			{
			}
			try
			{
				await Graphics.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			try
			{
				await Memory.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			try
			{
				await _restoreFan().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
		finally
		{
			_stop.Dispose();
		}
	}
}
