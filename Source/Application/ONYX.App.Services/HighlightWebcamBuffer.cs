using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class HighlightWebcamBuffer : IDisposable
{
	public enum Phase
	{
		Opening,
		Running,
		Failed,
		Lost,
		Stopped
	}

	public sealed record Options(WebcamDevices.Device Device, WebcamDevices.Choice Mode, string Encoder, int PreRollSec, int PostRollSec)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGj());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGK());
			builder.Append(Device);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mk());
			builder.Append(Mode);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGk());
			builder.Append((object?)Encoder);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGL());
			builder.Append(PreRollSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGl());
			builder.Append(PostRollSec.ToString());
			return true;
		}
	}

	public sealed record SavedClip(string Path, DateTime CamT0Utc)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FG());
			builder.Append((object?)Path);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGm());
			builder.Append(CamT0Utc.ToString());
			return true;
		}
	}

	private const int PipeBytes = 1048576;

	private const int ReadBytes = 131072;

	private const int GuardSec = 18;

	private readonly object _sync = new object();

	private readonly SemaphoreSlim _saveGate = new SemaphoreSlim(1, 1);

	private readonly FfmpegRunner _runner = new FfmpegRunner();

	private ReplayRingBuffer? _ring;

	private NamedPipeServerStream? _pipe;

	private WebcamPreviewPump? _preview;

	private Task? _reader;

	private CancellationTokenSource? _cts;

	private Task? _stopTask;

	private Timer? _watch;

	private volatile bool _stopping;

	private volatile bool _sourceClockChanged;

	private bool _disposed;

	private long _lastFrameAt;

	private long _lastFrames;

	private long _clockStart;

	private DateTime _utcStart;

	private string _exe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private long _notifyAt;

	private static int _instance;

	public Phase State { get; private set; } = Phase.Stopped;


	public WebcamDevices.OpenFailure Failure { get; private set; }

	public bool Running
	{
		get
		{
			if ((uint)State <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public double Fps => _runner.LastFps;

	public string ErrTail => _runner.ErrTail;

	public string? LastSaveError { get; private set; }

	public bool SourceClockChanged => _sourceClockChanged;

	public DateTime? T0Utc { get; private set; }

	public WebcamDevices.Device? ActiveDevice { get; private set; }

	public WebcamDevices.Choice? ActiveMode { get; private set; }

	public long PreviewGeneration { get; private set; }

	public double HeldSeconds => _ring?.HeldSeconds ?? 0.0;

	public double HeldMb => (double)(_ring?.HeldBytes ?? 0) / 1048576.0;

	public double CapacityMb => (double)(_ring?.CapacityBytes ?? 0) / 1048576.0;

	public bool PagesLocked => _ring?.Locked ?? false;

	public double EngineMb
	{
		get
		{
			try
			{
				Process proc = _runner.Proc;
				if (proc != null)
				{
					proc.Refresh();
					return (double)proc.WorkingSet64 / 1048576.0;
				}
			}
			catch
			{
			}
			return 0.0;
		}
	}

	public event Action? Changed;

	public WebcamPreviewFrame? GetPreviewFrame(int maxAgeMilliseconds = 1500)
	{
		if (_stopping || !Running || SourceClockChanged)
		{
			return null;
		}
		return _preview?.GetFrame(maxAgeMilliseconds);
	}

	public void SetPreviewEnabled(bool enabled)
	{
		_preview?.SetEnabled(enabled);
	}

	public static int EstimateKbps(WebcamDevices.Choice mode)
	{
		if (mode.DeviceDefaults)
		{
			return 6000;
		}
		double x = (double)Math.Max(76800L, (long)mode.W * (long)mode.H) / 921600.0;
		return Math.Clamp((int)Math.Ceiling(2500.0 * Math.Pow(x, 0.75) * Math.Max(1.0, (double)mode.Fps / 30.0)), 1500, 12000);
	}

	private static long RingBytes(WebcamDevices.Choice mode, int pre, int post)
	{
		return (long)Math.Ceiling((double)EstimateKbps(mode) * 125.0 * (double)(Math.Clamp(pre, 10, 600) + Math.Clamp(post, 0, 60) + 18 + 2) * 1.02 + 262144.0);
	}

	public static double EstimateBufferMb(WebcamDevices.Choice mode, int pre, int post)
	{
		return (double)ReplayRingBuffer.CapacityFor(RingBytes(mode, pre, post)) / 1048576.0;
	}

	internal static string WorkDirectoryFor(string camPath)
	{
		return Path.Combine(Path.GetDirectoryName(camPath), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF());
	}

	internal static string EncodeArgs(string input, string enc, int kbps, string pipeName)
	{
		string[] array = new string[5];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWB());
		defaultInterpolatedStringHandler.AppendFormatted(input);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWC());
		defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve().TrimStart(','));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWc());
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		array[1] = HwEncoder.VideoCapped(enc, enc.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE(), StringComparison.OrdinalIgnoreCase) ? 20 : 23, kbps, HwEncoder.Effort.Fast, lowLatency: true, live: true);
		array[2] = IndependentKeyframeArgs(enc);
		array[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWD();
		array[4] = pipeName;
		return string.Concat(array);
	}

	internal static string EncodeArgs(string input, string enc, int kbps, string pipeName, string previewPipeName)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve().TrimStart(',');
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWd() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWE();
		string text3 = EncodeArgs(input, enc, kbps, pipeName).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWC() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWF(), StringComparison.Ordinal);
		Match match = Regex.Match(input, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWf());
		string text4 = (match.Success ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWG() + match.Groups[1].Value) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		return text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWg() + text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWH() + previewPipeName;
	}

	internal static string IndependentKeyframeArgs(string encoder)
	{
		switch (HwEncoder.Of(encoder))
		{
		case HwEncoder.Backend.Nvenc:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWh();
		case HwEncoder.Backend.Amf:
		case HwEncoder.Backend.Qsv:
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWI();
		default:
			if (!(encoder == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWi();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWJ();
		}
	}

	public bool Start(string ffmpegExe, Options options)
	{
		return StartCore(ffmpegExe, options, null);
	}

	internal bool StartTestSource(string ffmpegExe, Options options, string input)
	{
		return StartCore(ffmpegExe, options, input);
	}

	private bool StartCore(string ffmpegExe, Options options, string? testInput)
	{
		lock (_sync)
		{
			if (!_disposed && !Running)
			{
				Task stopTask = _stopTask;
				if ((stopTask == null || stopTask.IsCompleted) && _ring == null)
				{
					Failure = WebcamDevices.OpenFailure.None;
					LastSaveError = null;
					T0Utc = null;
					_stopping = false;
					if (testInput == null && WebcamDevices.PrivacyBlocksNow())
					{
						State = Phase.Failed;
						Failure = WebcamDevices.OpenFailure.Denied;
						Notify();
						return false;
					}
					long num = RingBytes(options.Mode, options.PreRollSec, options.PostRollSec);
					long num2 = ReplayBufferService.AvailablePhysicalBytes();
					if (num2 > 0 && num + 201326592 > num2)
					{
						State = Phase.Failed;
						LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWj();
						Notify();
						return false;
					}
					try
					{
						_exe = ffmpegExe;
						_cts = new CancellationTokenSource();
						_ring = new ReplayRingBuffer(ReplayRingBuffer.CapacityFor(num));
						PreviewGeneration = Interlocked.Increment(ref _instance);
						string pipeName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWK() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + PreviewGeneration;
						string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWk() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + PreviewGeneration;
						_pipe = new NamedPipeServerStream(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 1048576, 1048576);
						_preview = new WebcamPreviewPump(text);
						ActiveDevice = options.Device;
						ActiveMode = options.Mode;
						string input = (testInput ?? WebcamDevices.InputArgs(options.Device, options.Mode)).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWL(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWl(), StringComparison.Ordinal);
						ReplayRingBuffer ring = _ring;
						NamedPipeServerStream pipe = _pipe;
						CancellationToken token = _cts.Token;
						_reader = Task.Run(() => ReadAsync(pipe, ring, token));
						_runner.CaptureEpochUtc += OnEpoch;
						_runner.Progress += OnProgress;
						_runner.Exited += OnExited;
						State = Phase.Opening;
						_utcStart = DateTime.UtcNow;
						_clockStart = Stopwatch.GetTimestamp();
						_lastFrames = 0L;
						_lastFrameAt = Environment.TickCount64;
						string args = EncodeArgs(input, options.Encoder, EstimateKbps(options.Mode), pipeName, text);
						if (!_runner.Start(ffmpegExe, args))
						{
							State = Phase.Failed;
							Failure = WebcamDevices.OpenFailure.Unknown;
							StopAsync();
							return false;
						}
						_sourceClockChanged = false;
						_watch = new Timer(delegate
						{
							Watch();
						}, null, 1000, 1000);
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 3);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWM());
						defaultInterpolatedStringHandler.AppendFormatted(EstimateKbps(options.Mode));
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWm());
						defaultInterpolatedStringHandler.AppendFormatted(CapacityMb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWN());
						defaultInterpolatedStringHandler.AppendFormatted(options.Device.Name);
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						Notify();
						return true;
					}
					catch (Exception ex)
					{
						State = Phase.Failed;
						Failure = WebcamDevices.OpenFailure.Unknown;
						LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWn(), ex);
						StopAsync();
						Notify();
						return false;
					}
				}
			}
			return false;
		}
	}

	private static async Task ReadAsync(NamedPipeServerStream pipe, ReplayRingBuffer ring, CancellationToken token)
	{
		_ = 1;
		try
		{
			await pipe.WaitForConnectionAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			byte[] buf = new byte[131072];
			while (!token.IsCancellationRequested)
			{
				int num = await pipe.ReadAsync(buf.AsMemory(), token).ConfigureAwait(continueOnCapturedContext: false);
				if (num != 0)
				{
					ring.Append(buf, 0, num);
					continue;
				}
				break;
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
		catch (IOException)
		{
		}
		finally
		{
			ring.EndStream();
		}
	}

	private void OnEpoch(DateTime utc)
	{
		_preview?.Clear();
		T0Utc = utc;
		_ring?.SetCaptureEpochUtc(utc);
	}

	private void OnProgress(double sec, double mb)
	{
		if (!_stopping)
		{
			if (State == Phase.Opening && _runner.LastFrames > 0)
			{
				State = Phase.Running;
			}
			long tickCount = Environment.TickCount64;
			if (tickCount - _notifyAt > 1000)
			{
				_notifyAt = tickCount;
				Notify();
			}
		}
	}

	private void OnExited(int code)
	{
		if (!_stopping)
		{
			_preview?.SetEnabled(enabled: false);
			bool flag = State == Phase.Opening;
			State = (flag ? Phase.Failed : Phase.Lost);
			Failure = (flag ? WebcamDevices.ClassifyOpenError(ErrTail) : WebcamDevices.OpenFailure.Missing);
			if (Failure == WebcamDevices.OpenFailure.None)
			{
				Failure = WebcamDevices.OpenFailure.Unknown;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWO());
			defaultInterpolatedStringHandler.AppendFormatted(code);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWo());
			defaultInterpolatedStringHandler.AppendFormatted(Failure);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			Notify();
		}
	}

	internal void TestSourceClockJump()
	{
		Watch(forceClockJump: true);
	}

	internal Task TestDisconnectPreviewAsync()
	{
		return _preview?.StopAsync() ?? Task.CompletedTask;
	}

	private void Watch(bool forceClockJump = false)
	{
		if (_stopping || !Running)
		{
			return;
		}
		long lastFrames = _runner.LastFrames;
		long tickCount = Environment.TickCount64;
		if (lastFrames != _lastFrames)
		{
			_lastFrames = lastFrames;
			_lastFrameAt = tickCount;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)(Stopwatch.GetTimestamp() - _clockStart) / (double)Stopwatch.Frequency);
		bool flag = forceClockJump || Math.Abs((DateTime.UtcNow - _utcStart - timeSpan).TotalSeconds) > 0.5;
		if (tickCount - _lastFrameAt >= ((State == Phase.Opening) ? 20000 : 12000) || flag)
		{
			LastSaveError = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWp() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWP());
			if (flag)
			{
				_sourceClockChanged = true;
			}
			_preview?.SetEnabled(enabled: false);
			State = Phase.Lost;
			Failure = WebcamDevices.OpenFailure.Unknown;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWQ() + LastSaveError + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWq());
			Notify();
			StopAsync();
		}
	}

	public async Task<SavedClip?> SaveAsync(IReadOnlyList<WebcamDevices.Segment> gameTimeline, string camPath)
	{
		ReplayRingBuffer ring;
		CancellationToken token;
		lock (_sync)
		{
			ring = _ring;
			if (ring == null || _cts == null || gameTimeline.Count == 0 || gameTimeline.Any((WebcamDevices.Segment s) => s.T0Utc == default(DateTime) || s.Sec <= 0.0))
			{
				LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWR();
				return null;
			}
			token = _cts.Token;
		}
		try
		{
			await _saveGate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			return null;
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fBb() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());
		string workDir = WorkDirectoryFor(camPath);
		string text2 = Path.Combine(workDir, Path.GetFileName(camPath) + text);
		string raw = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ();
		string output = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
		try
		{
			LastSaveError = null;
			if (File.Exists(camPath))
			{
				LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWT();
				return null;
			}
			DateTime from = gameTimeline.Min((WebcamDevices.Segment s) => s.T0Utc);
			DateTime through = gameTimeline.Max((WebcamDevices.Segment s) => s.T0Utc.AddSeconds(s.Sec));
			DateTime deadline = DateTime.UtcNow.AddSeconds(5.0);
			while (Running && _ring == ring && ring.TimedCompleteThroughTicks < through.Ticks && DateTime.UtcNow < deadline)
			{
				await Task.Delay(50, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			token.ThrowIfCancellationRequested();
			if (_ring != ring)
			{
				LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWS();
				return null;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(camPath));
			Directory.CreateDirectory(workDir);
			try
			{
				File.SetAttributes(workDir, File.GetAttributes(workDir) | FileAttributes.Hidden);
			}
			catch
			{
			}
			IReadOnlyList<WebcamDevices.Segment> timeline;
			(List<long> sizes, IReadOnlyList<WebcamDevices.Segment> cameraTimeline) snapshot = await Task.Run(() => (sizes: ring.WriteWindow(from, through, (int _) => new FileStream(raw, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1048576), out timeline), cameraTimeline: timeline), token).ConfigureAwait(continueOnCapturedContext: false);
			if (snapshot.sizes.Count != 1 || snapshot.cameraTimeline.Count != 1 || !WebcamDevices.FileHasMediaData(raw))
			{
				LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWx();
				return null;
			}
			token.ThrowIfCancellationRequested();
			string exe = _exe;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGN());
			defaultInterpolatedStringHandler.AppendFormatted(raw);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGn());
			defaultInterpolatedStringHandler.AppendFormatted(output);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			int num = await FfmpegRunner.RunAsync(exe, defaultInterpolatedStringHandler.ToStringAndClear(), 60000, null, token).ConfigureAwait(continueOnCapturedContext: false);
			token.ThrowIfCancellationRequested();
			if (num != 0 || !WebcamDevices.FileHasMediaData(output))
			{
				LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dWs();
				return null;
			}
			File.Move(output, camPath, overwrite: false);
			return new SavedClip(camPath, snapshot.cameraTimeline[0].T0Utc);
		}
		catch (OperationCanceledException)
		{
			LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bWh();
			return null;
		}
		catch (Exception ex3)
		{
			LastSaveError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGO() + ex3.GetType().Name;
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGo(), ex3);
			return null;
		}
		finally
		{
			try
			{
				if (File.Exists(raw))
				{
					File.Delete(raw);
				}
			}
			catch
			{
			}
			try
			{
				if (File.Exists(output))
				{
					File.Delete(output);
				}
			}
			catch
			{
			}
			_saveGate.Release();
		}
	}

	public Task StopAsync()
	{
		Task stopTask;
		lock (_sync)
		{
			stopTask = _stopTask;
			if (stopTask != null && !stopTask.IsCompleted)
			{
				stopTask = _stopTask;
			}
			else
			{
				_stopping = true;
				_preview?.SetEnabled(enabled: false);
				_watch?.Dispose();
				_watch = null;
				_cts?.Cancel();
				_stopTask = StopCoreAsync();
				stopTask = _stopTask;
			}
		}
		return stopTask;
	}

	private async Task StopCoreAsync()
	{
		try
		{
			await _runner.StopAsync(2500).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
		}
		_runner.Progress -= OnProgress;
		_runner.Exited -= OnExited;
		_runner.CaptureEpochUtc -= OnEpoch;
		WebcamPreviewPump preview = _preview;
		if (preview != null)
		{
			try
			{
				await preview.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		Task reader = _reader;
		if (reader != null)
		{
			try
			{
				await reader.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
		await _saveGate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			lock (_sync)
			{
				_ring?.Dispose();
				_ring = null;
				_pipe = null;
				_reader = null;
				_preview = null;
				ActiveDevice = null;
				ActiveMode = null;
				_cts?.Dispose();
				_cts = null;
				if ((uint)State <= 1u)
				{
					State = Phase.Stopped;
				}
			}
		}
		finally
		{
			_saveGate.Release();
		}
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

	public void Dispose()
	{
		lock (_sync)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
		}
		try
		{
			StopAsync().GetAwaiter().GetResult();
		}
		catch
		{
		}
		_runner.Dispose();
	}
}
