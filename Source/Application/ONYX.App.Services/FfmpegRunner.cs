using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class FfmpegRunner : IDisposable
{
	public sealed record StopResult(int? ExitCode, bool TimedOut, bool ForcedStop, string? Error)
	{
		public bool Clean
		{
			get
			{
				if (ExitCode == 0 && !TimedOut && !ForcedStop)
				{
					return Error == null;
				}
				return false;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUR());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUr());
			builder.Append(ExitCode.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
			builder.Append(TimedOut.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUS());
			builder.Append(ForcedStop.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUs());
			builder.Append(Clean.ToString());
			return true;
		}
	}

	private Process? _p;

	private readonly object _callbackLock = new object();

	private int _startGeneration;

	internal Action? TestBeforeStderr;

	internal bool TestAcceptStaleStderr;

	private readonly object _errLock = new object();

	private readonly Queue<string> _errTail = new Queue<string>();

	public const int ErrTailMax = 25;

	private static readonly Regex TimeRe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvo(), RegexOptions.Compiled);

	private static readonly Regex SizeRe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvP(), RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex FpsRe = new Regex(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvp(), RegexOptions.Compiled);

	private long _lastFrames;

	public bool IsRunning
	{
		get
		{
			Process p = _p;
			if (p != null)
			{
				return !p.HasExited;
			}
			return false;
		}
	}

	public string ErrTail
	{
		get
		{
			lock (_errLock)
			{
				return string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ(), _errTail);
			}
		}
	}

	public Process? Proc
	{
		get
		{
			Process p = _p;
			if (p == null || p.HasExited)
			{
				return null;
			}
			return _p;
		}
	}

	public double LastFps { get; private set; }

	public long LastFrames => Interlocked.Read(ref _lastFrames);

	public event Action<double, double>? Progress;

	public event Action<int>? Exited;

	public event Action? FirstVideoFrame;

	public event Action<DateTime>? CaptureEpochUtc;

	internal static long? ReadFrameCount(string line)
	{
		ReadOnlySpan<char> span = line.AsSpan().TrimStart();
		if (!span.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb(), StringComparison.Ordinal))
		{
			return null;
		}
		span = span.Slice(6, span.Length - 6).TrimStart();
		int i;
		for (i = 0; i < span.Length; i++)
		{
			char c = span[i];
			if (c < '0' || c > '9')
			{
				break;
			}
		}
		if (!long.TryParse(span.Slice(0, i), out var result))
		{
			return null;
		}
		return result;
	}

	public bool Start(string ffmpegExe, string args, bool gpuBoost = false)
	{
		lock (_callbackLock)
		{
			return StartLocked(ffmpegExe, args, gpuBoost);
		}
	}

	private bool StartLocked(string ffmpegExe, string args, bool gpuBoost)
	{
		if (IsRunning)
		{
			return false;
		}
		int generation = Interlocked.Increment(ref _startGeneration);
		lock (_errLock)
		{
			_errTail.Clear();
		}
		Interlocked.Exchange(ref _lastFrames, 0L);
		LastFps = 0.0;
		Process p3 = _p;
		if (p3 != null)
		{
			try
			{
				p3.Dispose();
			}
			catch
			{
			}
			_p = null;
		}
		try
		{
			Process p2 = new Process
			{
				StartInfo = new ProcessStartInfo(ffmpegExe, args)
				{
					UseShellExecute = false,
					RedirectStandardInput = true,
					RedirectStandardError = true,
					RedirectStandardOutput = true,
					CreateNoWindow = true
				},
				EnableRaisingEvents = true
			};
			int firstFrame = 0;
			int clockRead = 0;
			bool clockTap = args.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve().TrimStart(','), StringComparison.Ordinal);
			p2.OutputDataReceived += delegate(object _, DataReceivedEventArgs e)
			{
				lock (_callbackLock)
				{
					if (generation != Volatile.Read(ref _startGeneration) || e.Data == null || !e.Data.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fAC(), StringComparison.Ordinal) || Interlocked.Exchange(ref firstFrame, 1) != 0)
					{
						return;
					}
					try
					{
						this.FirstVideoFrame?.Invoke();
					}
					catch
					{
					}
				}
			};
			p2.ErrorDataReceived += delegate(object _, DataReceivedEventArgs e)
			{
				if (e.Data == null)
				{
					return;
				}
				TestBeforeStderr?.Invoke();
				lock (_callbackLock)
				{
					if (TestAcceptStaleStderr || generation == Volatile.Read(ref _startGeneration))
					{
						if (clockTap && Volatile.Read(ref clockRead) == 0)
						{
							DateTime? dateTime = CaptureClock.Read(e.Data);
							if (dateTime.HasValue)
							{
								DateTime valueOrDefault = dateTime.GetValueOrDefault();
								if (Interlocked.Exchange(ref clockRead, 1) == 0)
								{
									try
									{
										this.CaptureEpochUtc?.Invoke(valueOrDefault);
										return;
									}
									catch
									{
										return;
									}
								}
								return;
							}
						}
						long? num = ReadFrameCount(e.Data);
						if (num.HasValue)
						{
							long valueOrDefault2 = num.GetValueOrDefault();
							Interlocked.Exchange(ref _lastFrames, valueOrDefault2);
						}
						Match match = TimeRe.Match(e.Data);
						if (!match.Success)
						{
							string text = e.Data.Trim();
							if (text.Length > 0 && !text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb(), StringComparison.OrdinalIgnoreCase))
							{
								lock (_errLock)
								{
									_errTail.Enqueue(text);
									while (_errTail.Count > 25)
									{
										_errTail.Dequeue();
									}
									return;
								}
							}
						}
						else
						{
							double arg = (double)(int.Parse(match.Groups[1].Value) * 3600 + int.Parse(match.Groups[2].Value) * 60) + double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
							Match match2 = FpsRe.Match(e.Data);
							if (match2.Success && double.TryParse(match2.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
							{
								LastFps = result;
							}
							double arg2 = 0.0;
							Match match3 = SizeRe.Match(e.Data);
							if (match3.Success)
							{
								arg2 = double.Parse(match3.Groups[1].Value, CultureInfo.InvariantCulture);
								arg2 = (match3.Groups[2].Value.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUT(), StringComparison.OrdinalIgnoreCase) ? arg2 : (arg2 / 1024.0));
							}
							this.Progress?.Invoke(arg, arg2);
						}
					}
				}
			};
			p2.Exited += delegate
			{
				lock (_callbackLock)
				{
					if (generation != Volatile.Read(ref _startGeneration))
					{
						return;
					}
					try
					{
						this.Exited?.Invoke(p2.ExitCode);
					}
					catch
					{
					}
				}
			};
			if (!p2.Start())
			{
				return false;
			}
			p2.BeginErrorReadLine();
			p2.BeginOutputReadLine();
			if (gpuBoost)
			{
				GpuPriority.BoostCapture(p2);
			}
			_p = p2;
			return true;
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvO(), ex);
			return false;
		}
	}

	public static async Task<int> RunAsync(string ffmpegExe, string args, int timeoutMs = 120000, Action<double>? onOutTime = null, CancellationToken cancellationToken = default(CancellationToken))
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
				return -1;
			}
			Task<string> drain = (Task<string>)((onOutTime == null) ? ((Task)p.StandardError.ReadToEndAsync()) : ((Task)DrainAsync(p, onOutTime)));
			using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cts.CancelAfter(timeoutMs);
			try
			{
				await p.WaitForExitAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				LogService.Warn(cancellationToken.IsCancellationRequested ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUU() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUt());
				try
				{
					p.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				return -1;
			}
			string text = await drain.ConfigureAwait(continueOnCapturedContext: false);
			if (p.ExitCode != 0 && !string.IsNullOrWhiteSpace(text))
			{
				LogService.Block(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUu(), new string[1] { text }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC());
			}
			return p.ExitCode;
		}
		catch (Exception ex2)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUV(), ex2);
			return -1;
		}
	}

	private static async Task<string> DrainAsync(Process p, Action<double> onOutTime)
	{
		StringBuilder sb = new StringBuilder();
		while (true)
		{
			string text = await p.StandardError.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (text == null)
			{
				break;
			}
			Match match = TimeRe.Match(text);
			if (match.Success)
			{
				double obj = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) * 3600.0 + double.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture) * 60.0 + double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
				try
				{
					onOutTime(obj);
				}
				catch
				{
				}
			}
			else if (sb.Length < 4000)
			{
				sb.AppendLine(text);
			}
		}
		return sb.ToString();
	}

	public async Task<int?> StopAsync(int graceMs = 8000)
	{
		return (await StopWithResultAsync(graceMs).ConfigureAwait(continueOnCapturedContext: false)).ExitCode;
	}

	public async Task<StopResult> StopWithResultAsync(int graceMs = 8000)
	{
		Process p = _p;
		if (p == null)
		{
			return new StopResult(null, TimedOut: false, ForcedStop: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUv());
		}
		bool timedOut = false;
		bool forced = false;
		try
		{
			if (!p.HasExited)
			{
				try
				{
					await p.StandardInput.WriteAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSA());
					await p.StandardInput.FlushAsync();
				}
				catch
				{
				}
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(graceMs);
				try
				{
					await p.WaitForExitAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					timedOut = true;
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUW());
					try
					{
						p.Kill(entireProcessTree: true);
						forced = true;
					}
					catch
					{
					}
					using CancellationTokenSource killLimit = new CancellationTokenSource(2000);
					_ = 3;
					try
					{
						await p.WaitForExitAsync(killLimit.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
					}
				}
			}
			return new StopResult(p.HasExited ? new int?(p.ExitCode) : null, timedOut, forced, null);
		}
		catch (Exception ex2)
		{
			try
			{
				if (!p.HasExited)
				{
					p.Kill(entireProcessTree: true);
					forced = true;
				}
			}
			catch
			{
			}
			if (forced)
			{
				using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(2000);
				_ = 4;
				try
				{
					await p.WaitForExitAsync(cancellationTokenSource.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
				}
			}
			return new StopResult(null, timedOut, forced, ex2.GetType().Name);
		}
		finally
		{
			lock (_callbackLock)
			{
				if (_p == p)
				{
					_p = null;
				}
				try
				{
					p.Dispose();
				}
				catch
				{
				}
			}
		}
	}

	public void Dispose()
	{
		lock (_callbackLock)
		{
			Interlocked.Increment(ref _startGeneration);
			try
			{
				Process p = _p;
				if (p != null && !p.HasExited)
				{
					_p.Kill(entireProcessTree: true);
				}
			}
			catch
			{
			}
			_p?.Dispose();
			_p = null;
		}
	}
}
