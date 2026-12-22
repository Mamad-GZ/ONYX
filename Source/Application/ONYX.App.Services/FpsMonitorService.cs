using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Models;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class FpsMonitorService : IDisposable
{
	public sealed class PerfState
	{
		public Dictionary<int, long> Buckets { get; set; } = new Dictionary<int, long>();


		public long Frames { get; set; }

		public double SumMs { get; set; }

		public long Stutters { get; set; }

		public DateTime FirstFrameUtc { get; set; }

		public DateTime LastFrameUtc { get; set; }

		public double WallSeconds
		{
			get
			{
				if (!(FirstFrameUtc == default(DateTime)) && !(LastFrameUtc <= FirstFrameUtc))
				{
					return (LastFrameUtc - FirstFrameUtc).TotalSeconds;
				}
				return 0.0;
			}
		}

		public long Gaps { get; set; }

		public double GapMs { get; set; }

		public string CaptureStatus { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRb();


		public string Metric { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf();

	}

	private sealed record ToolInfo(string Path, string Version, bool ModernCli)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUw());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUk());
			builder.Append((object?)Version);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUX());
			builder.Append(ModernCli.ToString());
			return true;
		}
	}

	private sealed class ChainStat
	{
		public long Rows;

		public double SumMs;

		public long LastTicks;

		public double EventTimeMs;
	}

	public sealed record LiveSample(double? Fps, double? FrameMs, double? Low1Fps, float[] Sparkline, bool Capturing, string? Note = null)
	{
		public string Source { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUx();


		public string Metric { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf();


		public string Quality { get; init; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK();


		public double? DisplayedFps { get; init; }

		public int? SourceProcessId { get; init; }

		private static readonly Random _sampleRnd = new Random(7);

		private static float _sampleFps = 142f;

		private static readonly List<float> _sampleSpark = new List<float>
		{
			120f, 138f, 130f, 150f, 142f, 160f, 135f, 148f, 155f, 140f,
			132f, 158f, 128f, 146f, 152f, 144f, 150f, 143f, 137f, 149f,
			156f, 141f, 133f, 147f
		};

		public static LiveSample Sample()
		{
			_sampleFps = Math.Clamp(_sampleFps + (float)_sampleRnd.Next(-9, 10), 118f, 168f);
			_sampleSpark.RemoveAt(0);
			_sampleSpark.Add(_sampleFps);
			int num = (int)Math.Round(_sampleFps);
			return new LiveSample(num, Math.Round(1000.0 / (double)num, 1), (int)Math.Round((double)num * 0.68), _sampleSpark.ToArray(), Capturing: true);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUY());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUy());
			builder.Append(Fps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUZ());
			builder.Append(FrameMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUz());
			builder.Append(Low1Fps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuA());
			builder.Append(Sparkline);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fua());
			builder.Append(Capturing.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTD());
			builder.Append((object?)Note);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Edo());
			builder.Append((object?)Source);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuB());
			builder.Append((object?)Metric);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fub());
			builder.Append((object?)Quality);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuC());
			builder.Append(DisplayedFps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuc());
			builder.Append(SourceProcessId.ToString());
			return true;
		}

		[CompilerGenerated]
		private LiveSample(LiveSample original)
		{
			Fps = original.Fps;
			FrameMs = original.FrameMs;
			Low1Fps = original.Low1Fps;
			Sparkline = original.Sparkline;
			Capturing = original.Capturing;
			Note = original.Note;
			Source = original.Source;
			Metric = original.Metric;
			Quality = original.Quality;
			DisplayedFps = original.DisplayedFps;
			SourceProcessId = original.SourceProcessId;
		}
	}

	internal enum LiveFreshness
	{
		Fresh,
		Stalled,
		Silent
	}

	private sealed record ProbeResult(bool Healthy, string Version, int ExitCode)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuD());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fud());
			builder.Append(Healthy.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUk());
			builder.Append((object?)Version);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuE());
			builder.Append(ExitCode.ToString());
			return true;
		}
	}

	private sealed record EtwProbeResult(bool Ok, string Evidence)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fue());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrR());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.erM());
			builder.Append((object?)Evidence);
			return true;
		}
	}

	private const double BucketMs = 0.1;

	private const int MaxBucket = 600000;

	private const long MinValidFrames = 1000L;

	private const double MinValidSeconds = 60.0;

	private const double MaxFrameMs = 60000.0;

	private const long StallSilenceMs = 8000L;

	private const long BytesWithoutFramesMs = 15000L;

	private bool _loggedBytesNoFrames;

	private readonly object _gate = new object();

	private PerfState _state = new PerfState();

	private Process? _proc;

	private long _procGen;

	private ToolInfo? _tool;

	private int _frameTimeColumn = -1;

	private bool _sawHeader;

	private bool _loggedBadRow;

	private bool _loggedNoHeaderRow;

	private bool _loggedRangeRow;

	private bool _loggedFirstFrame;

	private long _rejectedParse;

	private long _rejectedRange;

	private long _rejectedShort;

	private long _rejectedNoColumn;

	private long _rejectedOtherChain;

	private long _rejectedAtLastCheck;

	private long _framesAtLastReject;

	private int _colSwapChain = -1;

	private int _colProcessId = -1;

	private int _colEventTime = -1;

	private int _colDisplayTime = -1;

	private int _colDisplayLatency = -1;

	private double _eventTimeScale = 1.0;

	private string _frameMetric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf();

	private readonly FpsChainSelection _chainSelection = new FpsChainSelection();

	private readonly Queue<double> _displayFrames = new Queue<double>();

	private double _displaySumMs;

	private long _lastDisplayTicks;

	private double _lastDisplayEventMs;

	private long _lastDiagnosticTicks;

	private string _lastDiagnosticQuality = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private long _captureSerial;

	private long _slowFrames;

	private double _lastEventTimeMs;

	private double _eventClockOffsetMs = double.PositiveInfinity;

	private long _helperStatusTicks;

	private readonly Dictionary<string, ChainStat> _chains = new Dictionary<string, ChainStat>(StringComparer.Ordinal);

	private string? _primaryChain;

	private readonly List<(string Key, double Ms)> _electionBuffer = new List<(string, double)>();

	private long _electionStartTicks;

	private double _electionSumMs;

	private int _colEtwEventsLost = -1;

	private int _colEtwBuffersLost = -1;

	private int _colOverflowedPresents = -1;

	private long _etwEventsLost;

	private long _etwBuffersLost;

	private long _overflowedPresents;

	private bool _loggedEtwLoss;

	private bool _accessDenied;

	private bool _loggedNoRenderProcess;

	private long _helperRelayedLines;

	private string _helperLastFail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private DateTime _captureStartUtc;

	private readonly List<string> _stderrHead = new List<string>();

	private readonly NetworkHelperClient _fpsHelper = new NetworkHelperClient();

	private CancellationTokenSource? _readerCts;

	private static readonly string RemoteFpsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxp());

	private int _restarts;

	private const int MaxRestarts = 3;

	private int _framesSinceDeath;

	private double _gameMsSinceDeath;

	private const int ReviveFrames = 10;

	private const double ReviveGameMs = 500.0;

	private bool _failReported;

	private volatile bool _localMode;

	private bool _localLean = true;

	private bool _helperDeniedEtw;

	private const long NoRowsMs = 20000L;

	private DateTime _rowsClockUtc;

	private long _noRowsWatchGen = -1L;

	private bool _helperUnreachable;

	private static volatile string? s_captureModeForReport;

	private const long SilenceFloorMs = 5000L;

	private const long SilenceCeilMs = 15000L;

	private const int SilenceGapFactor = 5;

	private const long ProbeIntervalMs = 5000L;

	private const long HealthPollMs = 30000L;

	private readonly Queue<float> _liveSeconds = new Queue<float>();

	private int _liveSecondFrames;

	private double _liveSecondMs;

	private long _lastFrameTicks;

	private const int LiveSparkCap = 60;

	private double[] _liveFrames = new double[4096];

	private int _liveHead;

	private int _liveCount;

	private double _liveFramesMs;

	private const double LiveWindowMs = 10000.0;

	private const int LiveWindowMinFrames = 1;

	private const int LiveFramesHardCap = 20000;

	private const int LiveP99MinFrames = 100;

	private const long LiveStaleMs = 1500L;

	private const int StaleBurstFactor = 3;

	private const long LiveStaleCeilMs = 5000L;

	private double _deliveryGapEmaMs;

	private const long LiveStallCapMs = 10000L;

	private const string EtwProbeTarget = "onyx-etw-probe.exe";

	public FeatureReportService? FeatureReport { get; set; }

	public bool IsCapturing { get; private set; }

	public string CurrentTargetExe { get; private set; } = string.Empty;


	public bool CaptureHasNoRows
	{
		get
		{
			lock (_gate)
			{
				return IsCapturing && _state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD();
			}
		}
	}

	internal static string StripEtwStatus(string line)
	{
		int num = line.IndexOf(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvU(), StringComparison.Ordinal);
		if (num < 0)
		{
			return line;
		}
		return line.Substring(0, num);
	}

	private static IEnumerable<string> CandidatePaths()
	{
		string text = ReadConfiguredPath();
		if (!string.IsNullOrWhiteSpace(text))
		{
			yield return text;
		}
		string baseDir = AppContext.BaseDirectory;
		yield return Path.Combine(baseDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxK());
		yield return Path.Combine(baseDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxK());
		string[] array = new string[2]
		{
			Path.Combine(baseDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb()),
			baseDir
		};
		string[] array2 = array;
		foreach (string path in array2)
		{
			if (!Directory.Exists(path))
			{
				continue;
			}
			string[] files;
			try
			{
				files = Directory.GetFiles(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuf());
			}
			catch
			{
				continue;
			}
			foreach (string item in files.OrderBy<string, string>((string x) => x, StringComparer.OrdinalIgnoreCase))
			{
				yield return item;
			}
		}
	}

	private static string? ReadConfiguredPath()
	{
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqV());
			if (!File.Exists(path))
			{
				return null;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(path));
			if (jsonDocument.RootElement.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvu(), out var value) && value.ValueKind == JsonValueKind.String)
			{
				return value.GetString();
			}
		}
		catch
		{
		}
		return null;
	}

	private ToolInfo? DiscoverTool()
	{
		if ((object)_tool != null && File.Exists(_tool.Path))
		{
			return _tool;
		}
		string text = null;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		foreach (string item in CandidatePaths())
		{
			if (hashSet.Add(item))
			{
				bool flag = File.Exists(item);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvV());
				defaultInterpolatedStringHandler.AppendFormatted(item);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvv());
				defaultInterpolatedStringHandler.AppendFormatted(flag);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				if (flag && text == null)
				{
					text = item;
				}
			}
		}
		if (text == null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvW());
			_tool = null;
			return null;
		}
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
		string text3 = string.Empty;
		try
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
			text3 = (versionInfo.ProductVersion ?? versionInfo.FileVersion ?? string.Empty).Trim();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvw() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			text3 = ExtractVersion(Path.GetFileName(text));
		}
		bool flag2;
		if (!string.IsNullOrWhiteSpace(text3))
		{
			text2 = text3;
			flag2 = !int.TryParse(new string(text3.TakeWhile(char.IsDigit).ToArray()), out var result) || result >= 2;
		}
		else
		{
			flag2 = true;
		}
		_tool = new ToolInfo(text, text2, flag2);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvX());
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvx());
		defaultInterpolatedStringHandler.AppendFormatted(text2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvY());
		defaultInterpolatedStringHandler.AppendFormatted(flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DvZ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvy());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return _tool;
	}

	private static string ExtractVersion(string fileName)
	{
		Match match = Regex.Match(fileName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvz());
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Value;
	}

	private static string BuildCaptureArgs(bool modernCli, string exeName)
	{
		string value = (modernCli ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 5);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWA());
		defaultInterpolatedStringHandler.AppendFormatted(exeName);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWa());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWB());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWb());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public void StartCapture(string exeName)
	{
		StartCaptureCore(exeName, resetAggregate: false);
	}

	private void StartCaptureCore(string exeName, bool resetAggregate)
	{
		try
		{
			long gen;
			CancellationToken ct;
			lock (_gate)
			{
				if (IsCapturing)
				{
					return;
				}
				bool flag = _failReported;
				if (flag)
				{
					string captureStatus = _state.CaptureStatus;
					flag = ((captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt() || captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr() || captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU() || captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRb()) ? true : false);
				}
				if (flag)
				{
					return;
				}
				if (resetAggregate)
				{
					_state = new PerfState();
				}
				ResetParserLocked();
				_restarts = 0;
				CurrentTargetExe = exeName;
				gen = Interlocked.Increment(ref _procGen);
				_readerCts?.Cancel();
				_readerCts = new CancellationTokenSource();
				ct = _readerCts.Token;
				_captureStartUtc = DateTime.UtcNow;
				IsCapturing = true;
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
			}
			if (_localMode)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWC() + exeName);
				Task.Run(delegate
				{
					StartLocalCapture(gen, exeName);
				});
			}
			else
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWc() + exeName);
				Task.Run(() => RunRemoteCaptureAsync(gen, exeName, ct));
			}
		}
		catch (Exception ex)
		{
			lock (_gate)
			{
				IsCapturing = false;
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU();
			}
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWD(), ex);
		}
	}

	private async Task RunRemoteCaptureAsync(long gen, string exeName, CancellationToken ct)
	{
		bool flag;
		try
		{
			flag = await _fpsHelper.FpsStartAsync(exeName).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			flag = false;
		}
		if (!IsCurrentGen(gen) || ct.IsCancellationRequested)
		{
			return;
		}
		if (!flag)
		{
			bool flag2;
			try
			{
				flag2 = await _fpsHelper.IsAvailableAsync(forceRefresh: true).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				flag2 = false;
			}
			lock (_gate)
			{
				if (!IsCurrentGen(gen) || ct.IsCancellationRequested)
				{
					return;
				}
				_localMode = true;
				_helperUnreachable = !flag2;
				ResetParserLocked();
			}
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuo();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuP());
			defaultInterpolatedStringHandler.AppendFormatted(flag2);
			LogService.Warn(text + defaultInterpolatedStringHandler.ToStringAndClear());
			StartLocalCapture(gen, exeName);
		}
		else
		{
			StartRowsClock(gen);
			await TailRemoteFileAsync(gen, ct).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task TailRemoteFileAsync(long gen, CancellationToken ct)
	{
		long pos = 0L;
		StringBuilder sb = new StringBuilder();
		byte[] buf = new byte[16384];
		long lastGrowth = Environment.TickCount64;
		long lastProgress = Environment.TickCount64;
		long lastFrames = -1L;
		long lastProbe = 0L;
		long lastHealth = Environment.TickCount64;
		while (!ct.IsCancellationRequested && IsCurrentGen(gen))
		{
			bool grew = false;
			try
			{
				if (File.Exists(RemoteFpsFile))
				{
					using (FileStream fs = new FileStream(RemoteFpsFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						if (fs.Length < pos)
						{
							pos = 0L;
							sb.Clear();
						}
						if (fs.Length > pos)
						{
							grew = true;
							fs.Seek(pos, SeekOrigin.Begin);
							int num;
							while ((num = await fs.ReadAsync(buf.AsMemory(0, buf.Length), ct).ConfigureAwait(continueOnCapturedContext: false)) > 0)
							{
								pos += num;
								sb.Append(Encoding.UTF8.GetString(buf, 0, num));
							}
						}
					}
					string text = sb.ToString();
					int num2;
					while ((num2 = text.IndexOf('\n')) >= 0)
					{
						string line = text.Substring(0, num2).TrimEnd('\r').TrimStart('\ufeff');
						string text2 = text;
						int num3 = num2 + 1;
						text = text2.Substring(num3, text2.Length - num3);
						if (IsCurrentGen(gen))
						{
							OnOutputLine(gen, line);
						}
					}
					sb.Clear();
					sb.Append(text);
				}
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch
			{
			}
			long now = Environment.TickCount64;
			long frames;
			lock (_gate)
			{
				frames = _state.Frames;
			}
			if (frames != lastFrames)
			{
				lastFrames = frames;
				lastProgress = now;
			}
			if (grew)
			{
				lastGrowth = now;
				long num4 = _rejectedParse + _rejectedRange + _rejectedShort + _rejectedNoColumn + _rejectedOtherChain;
				if (frames == _framesAtLastReject && num4 > _rejectedAtLastCheck && !_loggedBytesNoFrames && now - lastProgress > 15000)
				{
					_loggedBytesNoFrames = true;
					string value = ((_rejectedNoColumn > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVL() : ((_rejectedShort > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVk() : ((_rejectedOtherChain <= 0) ? ((_rejectedRange > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVJ()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVK())));
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(110, 6);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVl());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVM());
					defaultInterpolatedStringHandler.AppendFormatted(_rejectedParse);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWX());
					defaultInterpolatedStringHandler.AppendFormatted(_rejectedRange);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWx());
					defaultInterpolatedStringHandler.AppendFormatted(_rejectedShort);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVm());
					defaultInterpolatedStringHandler.AppendFormatted(_rejectedNoColumn);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWy());
					defaultInterpolatedStringHandler.AppendFormatted(_rejectedOtherChain);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				_rejectedAtLastCheck = num4;
				_framesAtLastReject = frames;
			}
			if (now - lastHealth >= 30000)
			{
				lastHealth = now;
				try
				{
					(bool, long, string)? tuple = await _fpsHelper.FpsStatusAsync().ConfigureAwait(continueOnCapturedContext: false);
					if (tuple.HasValue)
					{
						(bool, long, string) valueOrDefault = tuple.GetValueOrDefault();
						if (IsCurrentGen(gen))
						{
							_helperRelayedLines = valueOrDefault.Item2;
							_helperStatusTicks = Environment.TickCount64;
							string text3 = valueOrDefault.Item3 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
							if (text3.Length > 0 && !string.Equals(text3, _helperLastFail, StringComparison.Ordinal))
							{
								_helperLastFail = text3;
								LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVN() + Head(text3, 300));
							}
						}
					}
				}
				catch
				{
				}
			}
			if (!grew && now - lastProbe >= 5000)
			{
				long num5 = Math.Max(5000L, Math.Min(15000L, 8000L));
				if (now - lastGrowth > num5 && now - lastProgress > num5)
				{
					lastProbe = now;
					if (await WatchdogRestartAsync(gen, ct).ConfigureAwait(continueOnCapturedContext: false))
					{
						pos = 0L;
						sb.Clear();
						lastGrowth = Environment.TickCount64;
					}
				}
			}
			try
			{
				await Task.Delay(200, ct).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
				break;
			}
		}
	}

	private async Task<bool> WatchdogRestartAsync(long gen, CancellationToken ct)
	{
		lock (_gate)
		{
			if (_state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu())
			{
				return false;
			}
		}
		(bool, long, string)? tuple;
		try
		{
			tuple = await _fpsHelper.FpsStatusAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			tuple = null;
		}
		if (!tuple.HasValue || !IsCurrentGen(gen) || ct.IsCancellationRequested)
		{
			return false;
		}
		if (tuple.Value.Item1)
		{
			return false;
		}
		string target = CurrentTargetExe;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (target.Length == 0 || !FindPidByExe(target).HasValue)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVn());
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Value.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVO());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		string item = tuple.Value.Item3;
		if (item != null && EtwDenial.Matches(item))
		{
			long gen2;
			lock (_gate)
			{
				if (!IsCurrentGen(gen) || ct.IsCancellationRequested)
				{
					return false;
				}
				_localMode = true;
				_helperDeniedEtw = true;
				gen2 = Interlocked.Increment(ref _procGen);
				ResetParserLocked();
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVo());
			StartLocalCapture(gen2, target);
			return false;
		}
		long frames;
		lock (_gate)
		{
			frames = _state.Frames;
		}
		if (_restarts >= 3)
		{
			bool flag = false;
			lock (_gate)
			{
				if (IsCurrentGen(gen) && _state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl())
				{
					EnterCaptureDiedLocked();
					flag = true;
				}
			}
			if (flag)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVP());
				defaultInterpolatedStringHandler.AppendFormatted(3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVp());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVQ());
				defaultInterpolatedStringHandler.AppendFormatted(target);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVq());
				defaultInterpolatedStringHandler.AppendFormatted(frames);
				string text = defaultInterpolatedStringHandler.ToStringAndClear();
				string item2 = tuple.Value.Item3;
				LogService.Warn(text + ((item2 != null && item2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVR() + item2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				ReportCaptureFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu(), target);
			}
			return false;
		}
		_restarts++;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVr());
		defaultInterpolatedStringHandler.AppendFormatted(tuple.Value.Item2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVS());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVs());
		defaultInterpolatedStringHandler.AppendFormatted(frames);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		string item3 = tuple.Value.Item3;
		string text3 = ((item3 != null && item3.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + item3) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVT());
		defaultInterpolatedStringHandler.AppendFormatted(_restarts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bqe());
		defaultInterpolatedStringHandler.AppendFormatted(target);
		LogService.Warn(text2 + text3 + defaultInterpolatedStringHandler.ToStringAndClear());
		bool flag2;
		try
		{
			flag2 = await _fpsHelper.FpsStartAsync(target).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			flag2 = false;
		}
		if (!IsCurrentGen(gen) || ct.IsCancellationRequested)
		{
			if (flag2)
			{
				try
				{
					_ = _fpsHelper.FpsStopAsync();
				}
				catch
				{
				}
			}
			return false;
		}
		if (!flag2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVt());
			return false;
		}
		lock (_gate)
		{
			if (!IsCurrentGen(gen))
			{
				return false;
			}
			ResetParserLocked();
			_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVU() + target + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		StartRowsClock(gen);
		return true;
	}

	private void StartLocalCapture(long gen, string exeName)
	{
		ToolInfo toolInfo;
		try
		{
			toolInfo = DiscoverTool();
		}
		catch
		{
			toolInfo = null;
		}
		if ((object)toolInfo == null)
		{
			lock (_gate)
			{
				if (IsCurrentGen(gen))
				{
					IsCapturing = false;
					_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRb();
				}
			}
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWd());
			return;
		}
		string text = (toolInfo.ModernCli ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = toolInfo.Path,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWE());
		processStartInfo.ArgumentList.Add(exeName);
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWe());
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWF());
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWb());
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWf());
		processStartInfo.ArgumentList.Add(StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWG()));
		if (toolInfo.ModernCli)
		{
			processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWg());
			processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWH());
			if (_localLean)
			{
				processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWh());
				processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWI());
			}
		}
		Process p = null;
		try
		{
			p = Process.Start(processStartInfo);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWi() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		if (p == null)
		{
			lock (_gate)
			{
				if (IsCurrentGen(gen))
				{
					IsCapturing = false;
					if (_state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl())
					{
						_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU();
					}
				}
			}
			ReportCaptureFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU(), exeName);
			return;
		}
		lock (_gate)
		{
			if (!IsCurrentGen(gen))
			{
				KillDetached(p);
				return;
			}
			_proc = p;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWJ() + exeName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CIf() + StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWG()));
		StartRowsClock(gen);
		Task.Run(async delegate
		{
			try
			{
				using StreamReader rd = new StreamReader(p.StandardOutput.BaseStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true);
				string line2;
				while ((line2 = await rd.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false)) != null)
				{
					OnOutputLine(gen, line2);
				}
			}
			catch
			{
			}
		});
		Task.Run(async delegate
		{
			try
			{
				using StreamReader er = new StreamReader(p.StandardError.BaseStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true);
				string line;
				while ((line = await er.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false)) != null)
				{
					OnErrorLine(gen, line);
				}
			}
			catch
			{
			}
		});
		Task.Run(async delegate
		{
			try
			{
				await p.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
			OnProcessExited(gen, p);
		});
	}

	public void RetargetCapture(string newExeName)
	{
		lock (_gate)
		{
			if (string.Equals(CurrentTargetExe, newExeName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWj());
			defaultInterpolatedStringHandler.AppendFormatted(CurrentTargetExe);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(newExeName);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWK());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			IsCapturing = false;
			Interlocked.Increment(ref _procGen);
			_readerCts?.Cancel();
			_readerCts = null;
		}
		_fpsHelper.FpsStopAsync();
		DetachAndKill();
		StartCaptureCore(newExeName, resetAggregate: true);
	}

	private void StartRowsClock(long gen)
	{
		bool flag;
		bool localMode;
		bool helperUnreachable;
		lock (_gate)
		{
			if (!IsCurrentGen(gen))
			{
				return;
			}
			_rowsClockUtc = DateTime.UtcNow;
			flag = _noRowsWatchGen != gen;
			_noRowsWatchGen = gen;
			localMode = _localMode;
			helperUnreachable = _helperUnreachable;
		}
		string text;
		if (!localMode)
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWk();
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWL());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.IsPrivilegedProcess);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWl());
			text = defaultInterpolatedStringHandler.ToStringAndClear() + (helperUnreachable ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWM());
		}
		s_captureModeForReport = text;
		if (!flag)
		{
			return;
		}
		Task.Run(async delegate
		{
			string text2;
			bool flag2;
			bool flag3;
			int value;
			while (true)
			{
				try
				{
					await Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
					return;
				}
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				flag2 = false;
				flag3 = false;
				value = 0;
				lock (_gate)
				{
					bool? flag4 = NoRowsTickLocked(gen, DateTime.UtcNow);
					if (flag4 == false)
					{
						return;
					}
					if (flag4.HasValue)
					{
						text2 = CurrentTargetExe;
						flag2 = _localMode;
						flag3 = _helperUnreachable;
						value = (int)(DateTime.UtcNow - _rowsClockUtc).TotalSeconds;
						break;
					}
				}
			}
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYt();
			string text4 = (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giC() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEY());
			string text5 = (flag2 ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gic() + (flag3 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GEq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giD())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gid());
			defaultInterpolatedStringHandler2.AppendFormatted(Environment.IsPrivilegedProcess);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giE());
			defaultInterpolatedStringHandler2.AppendFormatted(ElevationOfExe(text2));
			string text6 = text3 + text4 + text5 + defaultInterpolatedStringHandler2.ToStringAndClear();
			if (flag2)
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(63, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gie());
				defaultInterpolatedStringHandler2.AppendFormatted(text2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHj());
				defaultInterpolatedStringHandler2.AppendFormatted(text6);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giF());
				ReportCaptureFailure(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD(), text2, text6);
			}
			else
			{
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(70, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gif());
				defaultInterpolatedStringHandler2.AppendFormatted(text2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.frB());
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHj());
				defaultInterpolatedStringHandler2.AppendFormatted(text6);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.giG());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
		});
	}

	private bool? NoRowsTickLocked(long gen, DateTime nowUtc)
	{
		if (!IsCurrentGen(gen) || !IsCapturing || _loggedFirstFrame || _state.CaptureStatus != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl())
		{
			return false;
		}
		if ((nowUtc - _rowsClockUtc).TotalMilliseconds < 20000.0)
		{
			return null;
		}
		_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD();
		return true;
	}

	internal void BeginCaptureForTest()
	{
		lock (_gate)
		{
			ResetParserLocked();
			IsCapturing = true;
			_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
		}
	}

	internal bool? NoRowsTickForTest(bool local, bool helperUnreachable, long clockAgeMs)
	{
		lock (_gate)
		{
			_localMode = local;
			_helperUnreachable = helperUnreachable;
			DateTime utcNow = DateTime.UtcNow;
			_rowsClockUtc = utcNow - TimeSpan.FromMilliseconds(clockAgeMs);
			return NoRowsTickLocked(Interlocked.Read(ref _procGen), utcNow);
		}
	}

	internal void AcceptRowForTest(double ms)
	{
		lock (_gate)
		{
			AcceptRowLocked(ms);
		}
	}

	private static string ElevationOfExe(string exe)
	{
		try
		{
			if (exe.Length != 0)
			{
				int? num = FindPidByExe(exe);
				if (num.HasValue)
				{
					int valueOrDefault = num.GetValueOrDefault();
					nint num2 = OpenProcess(4096u, inherit: false, valueOrDefault);
					if (num2 == IntPtr.Zero)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWn());
						defaultInterpolatedStringHandler.AppendFormatted(Marshal.GetLastWin32Error());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
					try
					{
						if (!OpenProcessToken(num2, 8u, out var token))
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(18, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWO());
							defaultInterpolatedStringHandler2.AppendFormatted(Marshal.GetLastWin32Error());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							return defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						try
						{
							int info;
							int returned;
							return (!GetTokenInformation(token, 20, out info, 4, out returned)) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWo() : ((info != 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
						}
						finally
						{
							CloseHandle(token);
						}
					}
					finally
					{
						CloseHandle(num2);
					}
				}
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWN();
		}
		catch (Exception ex)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWP() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern nint OpenProcess(uint access, bool inherit, int pid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(nint process, uint access, out nint token);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool GetTokenInformation(nint token, int infoClass, out int info, int length, out int returned);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint handle);

	public void MarkWaitingForRenderProcess(string? detail = null)
	{
		bool flag;
		lock (_gate)
		{
			flag = false;
			if (!IsCapturing)
			{
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPU();
				if (!_loggedNoRenderProcess)
				{
					_loggedNoRenderProcess = true;
					flag = true;
				}
			}
		}
		if (flag)
		{
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWp();
			string text2 = ((detail == null || detail.Length <= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + detail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
			LogService.Warn(text + text2);
		}
	}

	public void StopCapture()
	{
		lock (_gate)
		{
			if (!IsCapturing && _readerCts == null)
			{
				return;
			}
			IsCapturing = false;
			Interlocked.Increment(ref _procGen);
			_readerCts?.Cancel();
			_readerCts = null;
			bool flag = _state.Frames == 0;
			if (flag)
			{
				string captureStatus = _state.CaptureStatus;
				flag = ((captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl() || captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD()) ? true : false);
			}
			if (flag)
			{
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqs();
			}
			double value = Math.Max(0.0, (DateTime.UtcNow - _captureStartUtc).TotalSeconds);
			double num = (_state.SumMs + _state.GapMs) / 1000.0;
			double wallSeconds = _state.WallSeconds;
			long num2 = _rejectedParse + _rejectedRange + _rejectedShort + _rejectedNoColumn + _rejectedOtherChain;
			double wallSeconds2 = _state.WallSeconds;
			double num3 = ((wallSeconds2 > 0.0) ? ((double)_state.Frames / wallSeconds2) : 0.0);
			string[] array = new string[9];
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWQ());
			defaultInterpolatedStringHandler.AppendFormatted(_state.Frames);
			array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
			string text;
			if (_state.Gaps <= 0)
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWq());
				defaultInterpolatedStringHandler.AppendFormatted(_state.Gaps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler.AppendFormatted(_state.GapMs / 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHF());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			array[1] = text;
			array[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWR();
			array[3] = _state.CaptureStatus;
			string text2;
			if (_state.Frames <= 0)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(115, 7);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWr());
				defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWS());
				defaultInterpolatedStringHandler.AppendFormatted(wallSeconds2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWs());
				defaultInterpolatedStringHandler.AppendFormatted(ComputeMetrics(_state).AvgFps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWT());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWt());
				defaultInterpolatedStringHandler.AppendFormatted(_state.SumMs / (double)_state.Frames, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWU());
				defaultInterpolatedStringHandler.AppendFormatted(_deliveryGapEmaMs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWu());
				defaultInterpolatedStringHandler.AppendFormatted(num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHs());
				defaultInterpolatedStringHandler.AppendFormatted(wallSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWV());
				string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
				string text4;
				if (!(wallSeconds >= 1.0))
				{
					text4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(num / wallSeconds * 100.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZA());
					text4 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWv());
				defaultInterpolatedStringHandler.AppendFormatted(value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				text2 = text3 + text4 + defaultInterpolatedStringHandler.ToStringAndClear();
			}
			array[4] = text2;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWW());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			array[5] = defaultInterpolatedStringHandler.ToStringAndClear();
			string text5;
			if (num2 <= 0)
			{
				text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWw());
				defaultInterpolatedStringHandler.AppendFormatted(_rejectedParse);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWX());
				defaultInterpolatedStringHandler.AppendFormatted(_rejectedRange);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWx());
				defaultInterpolatedStringHandler.AppendFormatted(_rejectedShort);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWY());
				defaultInterpolatedStringHandler.AppendFormatted(_rejectedNoColumn);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWy());
				defaultInterpolatedStringHandler.AppendFormatted(_rejectedOtherChain);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				text5 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			array[6] = text5;
			string text6;
			if (_restarts <= 0)
			{
				text6 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWZ());
				defaultInterpolatedStringHandler.AppendFormatted(_restarts);
				text6 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			array[7] = text6;
			array[8] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			LogService.Info(string.Concat(array));
			if (_state.Frames > 0)
			{
				double num4 = _state.SumMs / (double)_state.Frames;
				double value2 = num3 * num4 / 1000.0;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWz());
				defaultInterpolatedStringHandler.AppendFormatted(value2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwA());
				defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwa());
				defaultInterpolatedStringHandler.AppendFormatted(num4, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwB());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwb());
				if (_chains.Count > 0)
				{
					string value3 = string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qg(), _chains.OrderByDescending((KeyValuePair<string, ChainStat> c) => c.Value.Rows).Take(5).Select(delegate(KeyValuePair<string, ChainStat> c)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 3);
						defaultInterpolatedStringHandler2.AppendFormatted((c.Key == _primaryChain) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxQ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						defaultInterpolatedStringHandler2.AppendFormatted(c.Key);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler2.AppendFormatted(c.Value.Rows);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqm());
						string text7 = defaultInterpolatedStringHandler2.ToStringAndClear();
						string text8;
						if (c.Value.Rows <= 0)
						{
							text8 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
						}
						else
						{
							defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxq());
							defaultInterpolatedStringHandler2.AppendFormatted(c.Value.SumMs / (double)c.Value.Rows, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
							text8 = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
						return text7 + text8;
					}));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwC());
					defaultInterpolatedStringHandler.AppendFormatted(_chains.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler.AppendFormatted(value3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				if (_colOverflowedPresents >= 0 || _colEtwEventsLost >= 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwc());
					defaultInterpolatedStringHandler.AppendFormatted(_etwEventsLost);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwD());
					defaultInterpolatedStringHandler.AppendFormatted(_etwBuffersLost);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwd());
					defaultInterpolatedStringHandler.AppendFormatted(_overflowedPresents);
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((_etwEventsLost + _etwBuffersLost + _overflowedPresents > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
				}
				else
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwe());
				}
				if (_helperRelayedLines > 0)
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(82, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwF());
					defaultInterpolatedStringHandler.AppendFormatted(_helperRelayedLines);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwf());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwG());
					defaultInterpolatedStringHandler.AppendFormatted(_state.Frames);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwg());
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwH());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}
		_fpsHelper.FpsStopAsync();
		DetachAndKill();
		ResetLiveBuffers();
	}

	private void ResetParserLocked()
	{
		_sawHeader = false;
		_frameTimeColumn = -1;
		_colSwapChain = -1;
		_colProcessId = -1;
		_colEtwEventsLost = -1;
		_colEtwBuffersLost = -1;
		_colOverflowedPresents = -1;
		_chains.Clear();
		_chainSelection.Reset();
		_colEventTime = (_colDisplayTime = (_colDisplayLatency = -1));
		_frameMetric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf();
		_eventTimeScale = 1.0;
		_lastEventTimeMs = 0.0;
		_eventClockOffsetMs = double.PositiveInfinity;
		_helperStatusTicks = 0L;
		_slowFrames = 0L;
		_captureSerial++;
		_lastDiagnosticTicks = 0L;
		_lastDiagnosticQuality = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		_displayFrames.Clear();
		_displaySumMs = 0.0;
		_lastDisplayTicks = 0L;
		_primaryChain = null;
		_electionBuffer.Clear();
		_electionSumMs = 0.0;
		_electionStartTicks = 0L;
		_rejectedOtherChain = 0L;
		_etwEventsLost = 0L;
		_etwBuffersLost = 0L;
		_overflowedPresents = 0L;
		_loggedEtwLoss = false;
		_loggedBadRow = false;
		_loggedNoHeaderRow = false;
		_loggedRangeRow = false;
		_loggedFirstFrame = false;
		_loggedBytesNoFrames = false;
		_rejectedParse = 0L;
		_rejectedRange = 0L;
		_rejectedShort = 0L;
		_rejectedNoColumn = 0L;
		_deliveryGapEmaMs = 0.0;
		_accessDenied = false;
		_stderrHead.Clear();
		_liveHead = 0;
		_liveCount = 0;
		_liveFramesMs = 0.0;
		_liveSeconds.Clear();
		_liveSecondFrames = 0;
		_liveSecondMs = 0.0;
		_lastFrameTicks = 0L;
	}

	public void ResetSession()
	{
		lock (_gate)
		{
			_state = new PerfState();
			ResetParserLocked();
			_failReported = false;
			_localMode = false;
			_helperDeniedEtw = false;
			_helperUnreachable = false;
			_loggedNoRenderProcess = false;
		}
	}

	private void ReportCaptureFailure(string status, string target, string? detail = null)
	{
		FeatureReportService featureReport = FeatureReport;
		if (featureReport == null)
		{
			return;
		}
		long frames;
		int restarts;
		DateTime startedUtc;
		lock (_gate)
		{
			if (_failReported)
			{
				return;
			}
			_failReported = true;
			frames = _state.Frames;
			restarts = _restarts;
			startedUtc = ((_captureStartUtc == default(DateTime)) ? DateTime.UtcNow.AddMinutes(-2.0) : _captureStartUtc);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwh());
		defaultInterpolatedStringHandler.AppendFormatted(target);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwI());
		defaultInterpolatedStringHandler.AppendFormatted(frames);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwi());
		defaultInterpolatedStringHandler.AppendFormatted(restarts);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (!(status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU()))
		{
			if (!(status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr()))
			{
				if (!(status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt()))
				{
					if (status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD())
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(103, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwk());
						defaultInterpolatedStringHandler.AppendFormatted(20L);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwL());
						text2 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwl();
					}
				}
				else
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwK();
				}
			}
			else
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwj();
			}
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwJ();
		}
		string summary = text + text2 + ((detail != null && detail.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa() + detail) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		featureReport.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwM(), status, summary, startedUtc);
	}

	private static void KillDetached(Process? proc)
	{
		Process proc2 = proc;
		if (proc2 == null)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				if (!proc2.HasExited)
				{
					proc2.Kill(entireProcessTree: true);
				}
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuF() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ() + ex.Message);
			}
			finally
			{
				try
				{
					proc2.Dispose();
				}
				catch
				{
				}
			}
		});
	}

	private void DetachAndKill()
	{
		Process proc;
		lock (_gate)
		{
			Interlocked.Increment(ref _procGen);
			proc = _proc;
			_proc = null;
		}
		KillDetached(proc);
	}

	private static int? FindPidByExe(string exeName)
	{
		try
		{
			string processName = (exeName.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BgN(), StringComparison.OrdinalIgnoreCase) ? exeName.Substring(0, exeName.Length - 4) : exeName);
			Process[] processesByName = Process.GetProcessesByName(processName);
			int? result = ((processesByName.Length != 0) ? new int?(processesByName[0].Id) : null);
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
			return result;
		}
		catch
		{
		}
		return null;
	}

	private bool IsCurrentGen(long gen)
	{
		return Interlocked.Read(ref _procGen) == gen;
	}

	private static string Head(string s, int max)
	{
		if (s.Length > max)
		{
			string text = s.Substring(0, max);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwm());
			defaultInterpolatedStringHandler.AppendFormatted(s.Length - max);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vu());
			return text + defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return s;
	}

	private static bool IsHeaderLine(string line)
	{
		int num = line.IndexOf(',');
		return MemoryExtensions.Equals(((num < 0) ? line.AsSpan() : line.AsSpan(0, num)).Trim(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwN(), StringComparison.OrdinalIgnoreCase);
	}

	private void OnOutputLine(long gen, string? line)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				return;
			}
			lock (_gate)
			{
				if (!IsCurrentGen(gen))
				{
					return;
				}
				string[] cols;
				if (!_sawHeader || IsHeaderLine(line))
				{
					if (_sawHeader)
					{
						ResetLiveBuffersLocked();
						_chainSelection.Reset();
						_chains.Clear();
						_primaryChain = null;
						_electionBuffer.Clear();
						_electionSumMs = 0.0;
						_electionStartTicks = 0L;
						_eventClockOffsetMs = double.PositiveInfinity;
					}
					cols = line.Split(',');
					_frameTimeColumn = -1;
					_colSwapChain = -1;
					_colProcessId = -1;
					_colEtwEventsLost = -1;
					_colEtwBuffersLost = -1;
					_colOverflowedPresents = -1;
					bool flag = false;
					for (int i = 0; i < cols.Length; i++)
					{
						string text6 = cols[i].Trim().ToLowerInvariant();
						if (text6 == null)
						{
							continue;
						}
						switch (text6.Length)
						{
						case 9:
						{
							char c = text6[0];
							if (c != 'f')
							{
								if (c == 'p' && text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwO())
								{
									_colProcessId = i;
									flag = true;
								}
								continue;
							}
							if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aju()))
							{
								continue;
							}
							break;
						}
						case 17:
							if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwn())
							{
								_frameTimeColumn = i;
								flag = true;
							}
							continue;
						case 22:
							if (!(text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwo()))
							{
								continue;
							}
							break;
						case 16:
							if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwP())
							{
								_colSwapChain = i;
								flag = true;
							}
							continue;
						case 13:
							if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwp())
							{
								_colEtwEventsLost = i;
							}
							continue;
						case 14:
							if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwQ())
							{
								_colEtwBuffersLost = i;
							}
							continue;
						case 18:
							if (text6 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwq())
							{
								_colOverflowedPresents = i;
							}
							continue;
						default:
							continue;
						}
						if (_frameTimeColumn < 0)
						{
							_frameTimeColumn = i;
						}
						flag = true;
					}
					_frameTimeColumn = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwR());
					_frameMetric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPf();
					if (_frameTimeColumn < 0)
					{
						_frameTimeColumn = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwr());
						_frameMetric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boq();
					}
					if (_frameTimeColumn < 0)
					{
						_frameTimeColumn = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwS());
						_frameMetric = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dws();
					}
					_colDisplayTime = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwS());
					if (_colDisplayTime < 0)
					{
						_colDisplayTime = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwT());
					}
					_colDisplayLatency = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwt());
					if (_colDisplayLatency < 0)
					{
						_colDisplayLatency = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwU());
					}
					_colEventTime = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwu());
					_eventTimeScale = 1.0;
					if (_colEventTime < 0)
					{
						_colEventTime = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwV());
						_eventTimeScale = 1000.0;
					}
					if (_colEventTime < 0)
					{
						_colEventTime = Col(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwv());
						_eventTimeScale = 1.0;
					}
					if (!flag)
					{
						_frameTimeColumn = -1;
						_colSwapChain = -1;
						_colProcessId = -1;
						_colEtwEventsLost = -1;
						_colEtwBuffersLost = -1;
						_colOverflowedPresents = -1;
						_rejectedNoColumn++;
						if (!_loggedNoHeaderRow)
						{
							_loggedNoHeaderRow = true;
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwW() + Head(line, 200));
						}
						return;
					}
					_sawHeader = true;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
					if (_frameTimeColumn >= 0 && _state.Metric != _frameMetric)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dww());
						defaultInterpolatedStringHandler.AppendFormatted(_state.Metric);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZB());
						defaultInterpolatedStringHandler.AppendFormatted(_frameMetric);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwX());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						_state = new PerfState
						{
							CaptureStatus = _state.CaptureStatus,
							Metric = _frameMetric
						};
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwx());
					defaultInterpolatedStringHandler.AppendFormatted(cols.Length);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwY());
					defaultInterpolatedStringHandler.AppendFormatted(Head(line, 400));
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(132, 7);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwy());
					defaultInterpolatedStringHandler.AppendFormatted(_frameTimeColumn);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwZ());
					defaultInterpolatedStringHandler.AppendFormatted(_frameMetric);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwz());
					defaultInterpolatedStringHandler.AppendFormatted(_colDisplayTime);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXA());
					defaultInterpolatedStringHandler.AppendFormatted(_colEventTime);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXa());
					defaultInterpolatedStringHandler.AppendFormatted(_colSwapChain);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXB());
					defaultInterpolatedStringHandler.AppendFormatted(_colProcessId);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXb());
					defaultInterpolatedStringHandler.AppendFormatted((_colOverflowedPresents >= 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bfi());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					if (_frameTimeColumn < 0)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXC());
						FallbackLocalWithoutLeanFlagsLocked();
					}
					return;
				}
				if (_frameTimeColumn < 0)
				{
					_rejectedNoColumn++;
					return;
				}
				line = StripEtwStatus(line);
				string[] array = line.Split(',');
				if (array.Length <= _frameTimeColumn)
				{
					_rejectedShort++;
					return;
				}
				NoteEtwStatusLocked(array);
				string text7 = ChainKeyLocked(array);
				double? num = PositiveField(array, _colDisplayTime);
				double? num2 = NonNegativeField(array, _colEventTime) * _eventTimeScale;
				if (num2.HasValue)
				{
					double valueOrDefault = num2.GetValueOrDefault();
					_eventClockOffsetMs = Math.Min(_eventClockOffsetMs, (double)Environment.TickCount64 - valueOrDefault);
				}
				bool? flag2 = ((_colDisplayLatency < 0) ? ((_colDisplayTime >= 0) ? new bool?(num.HasValue) : null) : new bool?(PositiveField(array, _colDisplayLatency).HasValue));
				if (num2.HasValue || _colEventTime < 0)
				{
					_chainSelection.Observe(text7, num2 ?? ((double)Environment.TickCount64), flag2);
				}
				if (_primaryChain != null)
				{
					string text8 = _chainSelection.Choose(_primaryChain);
					if (text8 != null && text8 != _primaryChain)
					{
						SwitchChainLocked(text8);
					}
				}
				if (text7 == _primaryChain && flag2 != false && num.HasValue)
				{
					double valueOrDefault2 = num.GetValueOrDefault();
					AddDisplayLocked(valueOrDefault2, num2);
				}
				string text9 = array[_frameTimeColumn];
				if (!double.TryParse(text9, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					_rejectedParse++;
					bool flag3 = text9.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPP(), StringComparison.OrdinalIgnoreCase);
					if (!_loggedBadRow && !flag3)
					{
						_loggedBadRow = true;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(79, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXc());
						defaultInterpolatedStringHandler2.AppendFormatted(_frameTimeColumn);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXD());
						defaultInterpolatedStringHandler2.AppendFormatted(Head(text9, 40));
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXd());
						defaultInterpolatedStringHandler2.AppendFormatted(Head(line, 200));
						LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
					return;
				}
				if (!(result > 0.0) || !(result < 60000.0))
				{
					_rejectedRange++;
					if (!_loggedRangeRow)
					{
						_loggedRangeRow = true;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(95, 3);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXE());
						defaultInterpolatedStringHandler3.AppendFormatted(_frameTimeColumn);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXe());
						defaultInterpolatedStringHandler3.AppendFormatted(result, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN());
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXF());
						defaultInterpolatedStringHandler3.AppendFormatted(Head(line, 200));
						LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
					}
					return;
				}
				ChainStat chainStat = ChainFor(text7);
				chainStat.Rows++;
				chainStat.SumMs += result;
				chainStat.LastTicks = Environment.TickCount64;
				chainStat.EventTimeMs = num2.GetValueOrDefault();
				if (_primaryChain == null)
				{
					if (_electionStartTicks == 0L)
					{
						_electionStartTicks = Environment.TickCount64;
					}
					_electionBuffer.Add((text7, result));
					_electionSumMs += Math.Min(result, 200.0);
					long num3 = Environment.TickCount64 - _electionStartTicks;
					if (_electionSumMs >= 800.0 || _electionBuffer.Count >= 600 || num3 >= 3000)
					{
						ElectPrimaryChainLocked();
					}
				}
				else if (!string.Equals(text7, _primaryChain, StringComparison.Ordinal))
				{
					_rejectedOtherChain++;
				}
				else
				{
					_lastEventTimeMs = num2.GetValueOrDefault();
					AcceptRowLocked(result);
				}
				int Col(string name)
				{
					return Array.FindIndex(cols, (string text5) => text5.Trim().Equals(name, StringComparison.OrdinalIgnoreCase));
				}
			}
		}
		catch
		{
		}
	}

	private void OnErrorLine(long gen, string? line)
	{
		if (string.IsNullOrWhiteSpace(line))
		{
			return;
		}
		lock (_gate)
		{
			if (!IsCurrentGen(gen))
			{
				return;
			}
			string text = line.ToLowerInvariant();
			if (EtwDenial.Matches(line))
			{
				_accessDenied = true;
			}
			if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXf()) && _localLean)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXG() + Head(line, 120));
				FallbackLocalWithoutLeanFlagsLocked();
				return;
			}
			if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXg()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXH()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXh()))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXI() + Head(line, 200));
			}
			if (_stderrHead.Count < 10)
			{
				_stderrHead.Add(line);
			}
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXi() + line);
	}

	private void OnProcessExited(long gen, Process? proc)
	{
		int num = -1;
		try
		{
			num = proc?.ExitCode ?? (-1);
		}
		catch
		{
		}
		string text = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		lock (_gate)
		{
			if (!IsCurrentGen(gen))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(74, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXJ());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXj());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			if (!IsCapturing)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXK());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			if (_state.Frames == 0L)
			{
				double totalSeconds = (DateTime.UtcNow - _captureStartUtc).TotalSeconds;
				if (_accessDenied && _helperDeniedEtw)
				{
					_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt();
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt();
				}
				else if (_accessDenied)
				{
					_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr();
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr();
				}
				else if (num != 0)
				{
					_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU();
					text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU();
				}
				else
				{
					_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqs();
					if (totalSeconds < 5.0)
					{
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXk());
						defaultInterpolatedStringHandler.AppendFormatted(totalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXL());
						LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
					}
				}
			}
			IsCapturing = false;
		}
		ResetLiveBuffers();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXl());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.np());
		defaultInterpolatedStringHandler.AppendFormatted(_state.Frames);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXM());
		defaultInterpolatedStringHandler.AppendFormatted(_state.CaptureStatus);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		if (text != null)
		{
			ReportCaptureFailure(text, CurrentTargetExe);
		}
	}

	private void AcceptRowLocked(double ms)
	{
		if (!double.IsFinite(ms) || ms <= 0.0 || ms >= 60000.0)
		{
			return;
		}
		if (ms > 200.0)
		{
			_slowFrames++;
		}
		if (!_loggedFirstFrame)
		{
			_loggedFirstFrame = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXm());
			defaultInterpolatedStringHandler.AppendFormatted(ms, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXN());
			defaultInterpolatedStringHandler.AppendFormatted(_frameTimeColumn);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			if (_state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD())
			{
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXn());
				defaultInterpolatedStringHandler.AppendFormatted((int)(DateTime.UtcNow - _rowsClockUtc).TotalSeconds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXO());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXo());
			}
		}
		AddFrameLocked(ms);
	}

	private string ChainKeyLocked(string[] parts)
	{
		if (_colSwapChain < 0 || _colSwapChain >= parts.Length)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
		}
		return ((_colProcessId >= 0 && _colProcessId < parts.Length) ? parts[_colProcessId].Trim() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + parts[_colSwapChain].Trim();
	}

	private ChainStat ChainFor(string key)
	{
		if (!_chains.TryGetValue(key, out var value))
		{
			value = new ChainStat();
			if (_chains.Count < 64)
			{
				_chains[key] = value;
			}
		}
		return value;
	}

	private void ElectPrimaryChainLocked()
	{
		string text = null;
		long num = -1L;
		foreach (KeyValuePair<string, ChainStat> chain in _chains)
		{
			if (chain.Value.Rows > num)
			{
				num = chain.Value.Rows;
				text = chain.Key;
			}
		}
		_primaryChain = _chainSelection.Choose(null) ?? text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw();
		if (_chains.Count > 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXP());
			defaultInterpolatedStringHandler.AppendFormatted(_chains.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXp());
			defaultInterpolatedStringHandler.AppendFormatted(_primaryChain);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BmM());
			defaultInterpolatedStringHandler.AppendFormatted(_chainSelection.Reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXQ());
			defaultInterpolatedStringHandler.AppendFormatted(_chainSelection.Ambiguous);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		foreach (var (a, ms) in _electionBuffer)
		{
			if (string.Equals(a, _primaryChain, StringComparison.Ordinal))
			{
				AcceptRowLocked(ms);
			}
			else
			{
				_rejectedOtherChain++;
			}
		}
		_electionBuffer.Clear();
		_electionSumMs = 0.0;
		if (_chains.TryGetValue(_primaryChain, out var value))
		{
			_lastEventTimeMs = value.EventTimeMs;
		}
	}

	private void SwitchChainLocked(string key)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXq());
		defaultInterpolatedStringHandler.AppendFormatted(_captureSerial);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXR());
		defaultInterpolatedStringHandler.AppendFormatted(_primaryChain);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZB());
		defaultInterpolatedStringHandler.AppendFormatted(key);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em());
		defaultInterpolatedStringHandler.AppendFormatted(_chainSelection.Reason);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		_primaryChain = key;
		ResetLiveBuffersLocked();
	}

	private static double? PositiveField(string[] parts, int column)
	{
		double? num = NonNegativeField(parts, column);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault > 0.0)
			{
				return valueOrDefault;
			}
		}
		return null;
	}

	private static double? NonNegativeField(string[] parts, int column)
	{
		if (column < 0 || column >= parts.Length || !double.TryParse(parts[column], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result) || !(result >= 0.0))
		{
			return null;
		}
		return result;
	}

	private void AddDisplayLocked(double ms, double? eventTime)
	{
		if (!(ms >= 60000.0))
		{
			_displayFrames.Enqueue(ms);
			_displaySumMs += ms;
			while (_displayFrames.Count > 1 && (_displaySumMs - _displayFrames.Peek() >= 1000.0 || _displayFrames.Count > 20000))
			{
				_displaySumMs -= _displayFrames.Dequeue();
			}
			_lastDisplayTicks = Environment.TickCount64;
			_lastDisplayEventMs = eventTime.GetValueOrDefault();
		}
	}

	private void NoteEtwStatusLocked(string[] parts)
	{
		_etwEventsLost = MaxCol(parts, _colEtwEventsLost, _etwEventsLost);
		_etwBuffersLost = MaxCol(parts, _colEtwBuffersLost, _etwBuffersLost);
		_overflowedPresents = MaxCol(parts, _colOverflowedPresents, _overflowedPresents);
		if (!_loggedEtwLoss && (_etwEventsLost > 0 || _etwBuffersLost > 0 || _overflowedPresents > 0))
		{
			_loggedEtwLoss = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(97, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXr());
			defaultInterpolatedStringHandler.AppendFormatted(_etwEventsLost);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DwD());
			defaultInterpolatedStringHandler.AppendFormatted(_etwBuffersLost);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwd());
			defaultInterpolatedStringHandler.AppendFormatted(_overflowedPresents);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXS());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXs());
		}
		static long MaxCol(string[] p, int idx, long cur)
		{
			if (idx < 0 || idx >= p.Length)
			{
				return cur;
			}
			if (!long.TryParse(p[idx].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= cur)
			{
				return cur;
			}
			return result;
		}
	}

	private void FallbackLocalWithoutLeanFlagsLocked()
	{
		if (!_localMode || !_localLean)
		{
			return;
		}
		_localLean = false;
		string target = CurrentTargetExe;
		if (target.Length == 0)
		{
			return;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXT());
		Task.Run(delegate
		{
			DetachAndKill();
			long gen;
			lock (_gate)
			{
				ResetParserLocked();
				_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
				IsCapturing = true;
				gen = Interlocked.Read(ref _procGen);
			}
			StartLocalCapture(gen, target);
		});
	}

	private void AddFrameLocked(double ms)
	{
		if (_state.Frames > 30)
		{
			double num = _state.SumMs / (double)_state.Frames;
			if (ms >= 20.0 && ms >= 4.0 * num)
			{
				_state.Stutters++;
			}
		}
		int num2 = (int)(ms / 0.1);
		if (num2 > 600000)
		{
			num2 = 600000;
		}
		_state.Buckets.TryGetValue(num2, out var value);
		_state.Buckets[num2] = value + 1;
		_state.Frames++;
		_state.SumMs += ms;
		DateTime utcNow = DateTime.UtcNow;
		if (_state.FirstFrameUtc == default(DateTime))
		{
			_state.FirstFrameUtc = utcNow;
		}
		_state.LastFrameUtc = utcNow;
		LivePush(ms);
		long tickCount = Environment.TickCount64;
		if (_lastFrameTicks > 0)
		{
			long num3 = tickCount - _lastFrameTicks;
			if (num3 > 50 && num3 < 30000)
			{
				_deliveryGapEmaMs = ((_deliveryGapEmaMs <= 0.0) ? ((double)num3) : (_deliveryGapEmaMs * 0.8 + (double)num3 * 0.2));
			}
		}
		_lastFrameTicks = tickCount;
		_liveSecondFrames++;
		_liveSecondMs += ms;
		if (_liveSecondMs >= 1000.0)
		{
			_liveSeconds.Enqueue((float)((double)_liveSecondFrames * 1000.0 / _liveSecondMs));
			while (_liveSeconds.Count > 60)
			{
				_liveSeconds.Dequeue();
			}
			_liveSecondFrames = 0;
			_liveSecondMs = 0.0;
		}
		if (_state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu())
		{
			MaybeReviveCaptureLocked(ms);
		}
	}

	private double LiveAt(int i)
	{
		return _liveFrames[(_liveHead + i) % _liveFrames.Length];
	}

	private void LivePush(double ms)
	{
		if (_liveCount == _liveFrames.Length && _liveCount < 20000)
		{
			double[] array = new double[Math.Min(_liveFrames.Length * 2, 20000)];
			for (int i = 0; i < _liveCount; i++)
			{
				array[i] = LiveAt(i);
			}
			_liveFrames = array;
			_liveHead = 0;
		}
		if (_liveCount == _liveFrames.Length)
		{
			LiveDrop();
		}
		_liveFrames[(_liveHead + _liveCount) % _liveFrames.Length] = ms;
		_liveCount++;
		_liveFramesMs += ms;
		while (_liveCount > 1 && _liveFramesMs > 10000.0)
		{
			LiveDrop();
		}
	}

	private void LiveDrop()
	{
		if (_liveCount > 0)
		{
			_liveFramesMs -= _liveFrames[_liveHead];
			_liveHead = (_liveHead + 1) % _liveFrames.Length;
			_liveCount--;
			if (_liveCount == 0)
			{
				_liveFramesMs = 0.0;
			}
		}
	}

	internal void FeedSteadyForTest(double frameMs, int count)
	{
		lock (_gate)
		{
			for (int i = 0; i < count; i++)
			{
				AddFrameLocked(frameMs);
			}
		}
	}

	internal (int Count, double Ms) LiveWindowForTest()
	{
		lock (_gate)
		{
			return (Count: _liveCount, Ms: _liveFramesMs);
		}
	}

	internal void AgeLastFrameForTest(long ms)
	{
		lock (_gate)
		{
			if (_lastFrameTicks > 0)
			{
				_lastFrameTicks -= ms;
			}
		}
	}

	internal void EnterCaptureDiedForTest()
	{
		lock (_gate)
		{
			EnterCaptureDiedLocked();
		}
	}

	internal void ResetLiveBuffers()
	{
		lock (_gate)
		{
			ResetLiveBuffersLocked();
		}
	}

	private void ResetLiveBuffersLocked()
	{
		_displayFrames.Clear();
		_displaySumMs = 0.0;
		_lastDisplayTicks = 0L;
		_lastDisplayEventMs = 0.0;
		_lastEventTimeMs = 0.0;
		_liveHead = 0;
		_liveCount = 0;
		_liveFramesMs = 0.0;
		_liveSeconds.Clear();
		_liveSecondFrames = 0;
		_liveSecondMs = 0.0;
		_lastFrameTicks = 0L;
	}

	private void EnterCaptureDiedLocked()
	{
		_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu();
		ResetLiveBuffersLocked();
		_framesSinceDeath = 0;
		_gameMsSinceDeath = 0.0;
	}

	internal static bool RevivesCapture(string captureStatus, int framesSinceDeath, double gameMsSinceDeath)
	{
		if (captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu() && framesSinceDeath >= 10)
		{
			return gameMsSinceDeath >= 500.0;
		}
		return false;
	}

	private void MaybeReviveCaptureLocked(double ms)
	{
		_framesSinceDeath++;
		_gameMsSinceDeath += ms;
		if (RevivesCapture(_state.CaptureStatus, _framesSinceDeath, _gameMsSinceDeath))
		{
			_state.CaptureStatus = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl();
			string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXt();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aeo());
			defaultInterpolatedStringHandler.AppendFormatted(_framesSinceDeath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXU());
			defaultInterpolatedStringHandler.AppendFormatted(_gameMsSinceDeath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXu());
			string text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXV();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXv());
			defaultInterpolatedStringHandler.AppendFormatted(_restarts);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXW());
			LogService.Warn(text + text2 + text3 + defaultInterpolatedStringHandler.ToStringAndClear());
			_framesSinceDeath = 0;
			_gameMsSinceDeath = 0.0;
		}
	}

	internal static LiveFreshness FreshnessFor(long sinceLastMs, long staleMs)
	{
		if (sinceLastMs > 10000)
		{
			return LiveFreshness.Silent;
		}
		if (sinceLastMs <= staleMs)
		{
			return LiveFreshness.Fresh;
		}
		return LiveFreshness.Stalled;
	}

	internal static bool ReportsCapturing(bool isCapturing, string captureStatus)
	{
		if (isCapturing)
		{
			return captureStatus != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu();
		}
		return false;
	}

	internal static string? NoteFor(string captureStatus, bool haveFps, long frames, bool helperDown = false)
	{
		if (captureStatus != null)
		{
			switch (captureStatus.Length)
			{
			case 12:
				switch (captureStatus[0])
				{
				case 'c':
					if (captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu())
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPV();
					}
					break;
				case 't':
					if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRb()) || haveFps))
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXx();
					}
					break;
				}
				break;
			case 9:
				switch (captureStatus[0])
				{
				case 'n':
					if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqs()) || haveFps))
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brW();
					}
					break;
				case 'c':
					if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bQl()) || haveFps) && frames > 0)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqY();
					}
					break;
				}
				break;
			case 15:
				if (captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKk();
				}
				break;
			case 17:
				if (captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPU())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKj();
				}
				break;
			case 7:
				if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brD()) || haveFps))
				{
					if (!helperDown)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brN();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXw();
				}
				break;
			case 19:
				if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr()) || haveFps))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXX();
				}
				break;
			case 11:
				if (!(!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU()) || haveFps))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bru();
				}
				break;
			}
		}
		if (!haveFps && frames == 0L)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKK();
		}
		return null;
	}

	public LiveSample GetLiveSample()
	{
		lock (_gate)
		{
			double? fps = null;
			double? frameMs = null;
			double? num = null;
			float[] sparkline = _liveSeconds.ToArray();
			if (_liveCount > 0)
			{
				long sinceLastMs = MeasurementAgeMs();
				long staleMs = Math.Clamp((long)(_deliveryGapEmaMs * 3.0), 1500L, 5000L);
				switch ((_lastFrameTicks > 0) ? FreshnessFor(sinceLastMs, staleMs) : LiveFreshness.Fresh)
				{
				case LiveFreshness.Silent:
					sparkline = Array.Empty<float>();
					break;
				case LiveFreshness.Stalled:
					num = Percentile99Fps();
					break;
				default:
				{
					double num2 = 0.0;
					int num3 = 0;
					int num4 = _liveCount - 1;
					while (num4 >= 0 && num2 < 1000.0)
					{
						num2 += LiveAt(num4);
						num3++;
						num4--;
					}
					if (num3 > 0 && num2 > 0.0)
					{
						frameMs = num2 / (double)num3;
						fps = 1000.0 / frameMs.Value;
					}
					num = Percentile99Fps();
					break;
				}
				}
			}
			long age = MeasurementAgeMs();
			string quality = ((!_chainSelection.Ambiguous) ? ((!fps.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BfK()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.boy());
			if (_chainSelection.Ambiguous)
			{
				num = null;
				fps = (frameMs = num);
				sparkline = Array.Empty<float>();
			}
			string note = (_chainSelection.Ambiguous ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXY() : NoteFor(_state.CaptureStatus, fps.HasValue, _state.Frames, _localMode && _helperUnreachable));
			double? displayedFps = ((!_chainSelection.Ambiguous && _displaySumMs > 0.0 && _lastDisplayTicks > 0 && (double)MeasurementAgeMs(_lastDisplayTicks, _lastDisplayEventMs) <= Math.Clamp(_deliveryGapEmaMs * 3.0, 1500.0, 5000.0)) ? new double?((double)_displayFrames.Count * 1000.0 / _displaySumMs) : null);
			LiveSample liveSample = new LiveSample(fps, frameMs, num, sparkline, ReportsCapturing(IsCapturing, _state.CaptureStatus), note)
			{
				Metric = _frameMetric,
				Quality = quality,
				DisplayedFps = displayedFps
			};
			LogLiveLocked(liveSample, age);
			return liveSample;
		}
	}

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint window, out uint pid);

	private static string ForegroundForDiagnostic()
	{
		try
		{
			GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
			if (pid == 0)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
			}
			using Process process = Process.GetProcessById(checked((int)pid));
			return process.ProcessName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + pid.ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
		}
	}

	private void LogLiveLocked(LiveSample sample, long age)
	{
		long tickCount = Environment.TickCount64;
		if (IsCapturing && (tickCount - _lastDiagnosticTicks >= 30000 || (!(sample.Quality == _lastDiagnosticQuality) && tickCount - _lastDiagnosticTicks >= 5000)))
		{
			_lastDiagnosticTicks = tickCount;
			_lastDiagnosticQuality = sample.Quality;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(368, 27);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXy());
			defaultInterpolatedStringHandler.AppendFormatted(_captureSerial);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kK());
			defaultInterpolatedStringHandler.AppendFormatted(sample.Source);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXZ());
			defaultInterpolatedStringHandler.AppendFormatted(sample.Metric);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXz());
			defaultInterpolatedStringHandler.AppendFormatted(sample.Quality);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nQ());
			defaultInterpolatedStringHandler.AppendFormatted(N(sample.Fps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxA());
			defaultInterpolatedStringHandler.AppendFormatted(N(sample.DisplayedFps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxa());
			defaultInterpolatedStringHandler.AppendFormatted(N(sample.FrameMs));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxB());
			defaultInterpolatedStringHandler.AppendFormatted(N(sample.Low1Fps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxb());
			defaultInterpolatedStringHandler.AppendFormatted(CurrentTargetExe);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CVI());
			defaultInterpolatedStringHandler.AppendFormatted(_primaryChain ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxC());
			defaultInterpolatedStringHandler.AppendFormatted(_chainSelection.Reason);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxc());
			defaultInterpolatedStringHandler.AppendFormatted(ForegroundForDiagnostic());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxD());
			defaultInterpolatedStringHandler.AppendFormatted(age);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxd());
			defaultInterpolatedStringHandler.AppendFormatted((_lastFrameTicks > 0) ? (tickCount - _lastFrameTicks) : (-1));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxE());
			defaultInterpolatedStringHandler.AppendFormatted(N(_deliveryGapEmaMs));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxe());
			defaultInterpolatedStringHandler.AppendFormatted(N(_lastEventTimeMs));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxF());
			defaultInterpolatedStringHandler.AppendFormatted(_liveCount);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dm());
			defaultInterpolatedStringHandler.AppendFormatted(N(_liveFramesMs));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxf());
			defaultInterpolatedStringHandler.AppendFormatted(_slowFrames);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxG());
			defaultInterpolatedStringHandler.AppendFormatted(_rejectedParse);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxg());
			defaultInterpolatedStringHandler.AppendFormatted(_rejectedRange);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxH());
			defaultInterpolatedStringHandler.AppendFormatted(_rejectedOtherChain);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxh());
			defaultInterpolatedStringHandler.AppendFormatted((_colEtwEventsLost >= 0) ? _etwEventsLost.ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxI());
			defaultInterpolatedStringHandler.AppendFormatted((_colEtwBuffersLost >= 0) ? _etwBuffersLost.ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxi());
			defaultInterpolatedStringHandler.AppendFormatted((_colOverflowedPresents >= 0) ? _overflowedPresents.ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxJ());
			defaultInterpolatedStringHandler.AppendFormatted((_helperStatusTicks > 0) ? (tickCount - _helperStatusTicks) : (-1));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxj());
			defaultInterpolatedStringHandler.AppendFormatted(_helperRelayedLines);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		static string N(double? v)
		{
			return v?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
		}
	}

	private long MeasurementAgeMs()
	{
		return MeasurementAgeMs(_lastFrameTicks, _lastEventTimeMs);
	}

	private long MeasurementAgeMs(long arrivalTicks, double eventTimeMs)
	{
		if (arrivalTicks <= 0)
		{
			return -1L;
		}
		long tickCount = Environment.TickCount64;
		double val = ((eventTimeMs > 0.0 && double.IsFinite(_eventClockOffsetMs)) ? Math.Max(0.0, (double)tickCount - (eventTimeMs + _eventClockOffsetMs)) : 0.0);
		return (long)Math.Max(tickCount - arrivalTicks, val);
	}

	internal void FeedCsvForTest(string line)
	{
		OnOutputLine(Interlocked.Read(ref _procGen), line);
	}

	internal void AdvanceEventClockForTest(double elapsedMs)
	{
		lock (_gate)
		{
			_eventClockOffsetMs -= elapsedMs;
		}
	}

	private double? Percentile99Fps()
	{
		if (_liveCount < 100)
		{
			return null;
		}
		double[] array = new double[_liveCount];
		int num = Math.Min(_liveCount, _liveFrames.Length - _liveHead);
		Array.Copy(_liveFrames, _liveHead, array, 0, num);
		if (num < _liveCount)
		{
			Array.Copy(_liveFrames, 0, array, num, _liveCount - num);
		}
		Array.Sort(array);
		double num2 = array[(int)Math.Min(array.Length - 1, Math.Floor((double)array.Length * 0.99))];
		if (!(num2 > 0.0))
		{
			return null;
		}
		return 1000.0 / num2;
	}

	internal static string DescribeToolForReport()
	{
		try
		{
			string text = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxK());
			if (!File.Exists(text))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxk() + text;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 4);
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxL());
			defaultInterpolatedStringHandler.AppendFormatted(s_captureModeForReport ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxl());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxM());
			defaultInterpolatedStringHandler.AppendFormatted(RemoteFpsFile);
			defaultInterpolatedStringHandler.AppendFormatted(File.Exists(RemoteFpsFile) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxm());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		catch (Exception ex)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxN() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
		}
	}

	private async Task<ProbeResult?> ProbeToolAsync(ToolInfo tool)
	{
		string probeArgs = (tool.ModernCli ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuk());
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = tool.Path,
			Arguments = probeArgs,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		Process p = Process.Start(startInfo);
		try
		{
			if (p == null)
			{
				return null;
			}
			Task<string> stdoutTask = ReadAllDetectAsync(p.StandardOutput.BaseStream);
			Task<string> stderrTask = ReadAllDetectAsync(p.StandardError.BaseStream);
			bool exited = await Task.Run(() => p.WaitForExit(5000));
			if (!exited)
			{
				try
				{
					p.Kill(entireProcessTree: true);
				}
				catch
				{
				}
			}
			string stdout = await stdoutTask;
			string text = await stderrTask;
			int num = (exited ? p.ExitCode : (-1));
			Match match = Regex.Match(stdout + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cZ() + text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ful());
			string text2 = ((!match.Success) ? ((tool.Version.Length > 0) ? tool.Version : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) : match.Groups[1].Value);
			bool flag = num == 0 || stdout.Length > 0 || text.Length > 0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuM());
			defaultInterpolatedStringHandler.AppendFormatted(tool.Path);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dvx());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fum());
			defaultInterpolatedStringHandler.AppendFormatted(probeArgs);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFc());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuN());
			defaultInterpolatedStringHandler.AppendFormatted(flag);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			LogHead(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fun(), stdout);
			LogHead(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuO(), text);
			return new ProbeResult(flag, text2, num);
		}
		finally
		{
			if (p != null)
			{
				((IDisposable)p).Dispose();
			}
		}
	}

	private static async Task<string> ReadAllDetectAsync(Stream s)
	{
		using StreamReader rd = new StreamReader(s, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true);
		return await rd.ReadToEndAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> SelfTestAsync()
	{
		try
		{
			ToolInfo tool = DiscoverTool();
			if ((object)tool == null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fup() + Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxK());
			}
			ProbeResult probeResult = await ProbeToolAsync(tool);
			if ((object)probeResult == null)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuQ();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(probeResult.Healthy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuR() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuq());
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fur());
			handler.AppendFormatted(tool.Path);
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuS());
			handler.AppendFormatted(probeResult.Version);
			stringBuilder4.Append(ref handler);
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fus(), ex);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuT();
		}
	}

	private async Task<EtwProbeResult> ProbeEtwViaHelperAsync()
	{
		EtwProbeResult etwProbeResult = await ProbeEtwViaHelperOnceAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (etwProbeResult.Ok || etwProbeResult.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuH(), StringComparison.OrdinalIgnoreCase))
		{
			return etwProbeResult;
		}
		await Task.Delay(400).ConfigureAwait(continueOnCapturedContext: false);
		return await ProbeEtwViaHelperOnceAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<EtwProbeResult> ProbeEtwViaHelperOnceAsync()
	{
		EtwProbeResult result;
		try
		{
			_ = 2;
			try
			{
				bool flag;
				try
				{
					flag = await _fpsHelper.FpsStartAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuh()).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
					flag = false;
				}
				if (!flag)
				{
					result = new EtwProbeResult(Ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuJ());
				}
				else
				{
					await Task.Delay(2500).ConfigureAwait(continueOnCapturedContext: false);
					(bool, long, string)? tuple = await _fpsHelper.FpsStatusAsync().ConfigureAwait(continueOnCapturedContext: false);
					if (!tuple.HasValue)
					{
						result = new EtwProbeResult(Ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuj());
					}
					else
					{
						EtwProbeResult etwProbeResult;
						if (!tuple.Value.Item1)
						{
							string item = tuple.Value.Item3;
							etwProbeResult = new EtwProbeResult(Ok: false, (item != null && item.Length > 0) ? item : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuK());
						}
						else
						{
							etwProbeResult = new EtwProbeResult(Ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						}
						result = etwProbeResult;
					}
				}
			}
			catch (Exception ex)
			{
				result = new EtwProbeResult(Ok: false, ex.GetType().Name);
			}
		}
		finally
		{
			try
			{
				await _fpsHelper.FpsStopAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
		return result;
	}

	private async Task<EtwProbeResult> ProbeEtwLocalAsync(ToolInfo tool)
	{
		EtwProbeResult etwProbeResult = await ProbeEtwLocalOnceAsync(tool).ConfigureAwait(continueOnCapturedContext: false);
		if (etwProbeResult.Ok || etwProbeResult.Evidence.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuH(), StringComparison.OrdinalIgnoreCase))
		{
			return etwProbeResult;
		}
		await CleanupLocalProbeSessionAsync(tool).ConfigureAwait(continueOnCapturedContext: false);
		await Task.Delay(400).ConfigureAwait(continueOnCapturedContext: false);
		return await ProbeEtwLocalOnceAsync(tool).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<EtwProbeResult> ProbeEtwLocalOnceAsync(ToolInfo tool)
	{
		string text = (tool.ModernCli ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = tool.Path,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWE());
		processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuh());
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWe());
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWf());
		processStartInfo.ArgumentList.Add(StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuG()));
		processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWF());
		try
		{
			Process p = Process.Start(processStartInfo);
			try
			{
				if (p == null)
				{
					return new EtwProbeResult(Ok: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuI());
				}
				Task<string> stderrTask = ReadAllDetectAsync(p.StandardError.BaseStream);
				_ = ReadAllDetectAsync(p.StandardOutput.BaseStream);
				if (!(await Task.Run(() => p.WaitForExit(2500)).ConfigureAwait(continueOnCapturedContext: false)))
				{
					await CleanupLocalProbeSessionAsync(tool).ConfigureAwait(continueOnCapturedContext: false);
					if (!(await Task.Run(() => p.WaitForExit(1200)).ConfigureAwait(continueOnCapturedContext: false)))
					{
						try
						{
							p.Kill(entireProcessTree: true);
						}
						catch
						{
						}
					}
					return new EtwProbeResult(Ok: true, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				}
				string text2;
				try
				{
					text2 = (await stderrTask.ConfigureAwait(continueOnCapturedContext: false)).Trim();
				}
				catch
				{
					text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				string text3 = ((text2.Length > 0) ? text2.Substring(0, Math.Min(200, text2.Length)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CFc());
				defaultInterpolatedStringHandler.AppendFormatted(p.ExitCode);
				defaultInterpolatedStringHandler.AppendFormatted((text3.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fui() + text3) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				return new EtwProbeResult(Ok: false, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			finally
			{
				if (p != null)
				{
					((IDisposable)p).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			return new EtwProbeResult(Ok: false, ex.GetType().Name);
		}
	}

	private static async Task CleanupLocalProbeSessionAsync(ToolInfo tool)
	{
		try
		{
			string text = (tool.ModernCli ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = tool.Path,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DWf());
			processStartInfo.ArgumentList.Add(StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuG()));
			processStartInfo.ArgumentList.Add(text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fug());
			Process p = Process.Start(processStartInfo);
			try
			{
				if (p == null)
				{
					return;
				}
				if (!(await Task.Run(() => p.WaitForExit(1500)).ConfigureAwait(continueOnCapturedContext: false)))
				{
					try
					{
						p.Kill(entireProcessTree: true);
					}
					catch
					{
					}
				}
			}
			finally
			{
				if (p != null)
				{
					((IDisposable)p).Dispose();
				}
			}
		}
		catch
		{
		}
	}

	internal async Task<ResultReport> SelfTestReportAsync()
	{
		ResultReport rpt = new ResultReport
		{
			Badge = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sH(),
			Title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sh(),
			HasBanner = true
		};
		try
		{
			ToolInfo tool = DiscoverTool();
			if ((object)tool == null)
			{
				rpt.Tone = GcTone.Warning;
				rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fut();
				rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuU();
				rpt.Rows.Add(new ResultRow
				{
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuu(),
					Value = Path.Combine(AppContext.BaseDirectory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJb(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxK()),
					Mono = true
				});
				return rpt;
			}
			ProbeResult probeResult = await ProbeToolAsync(tool);
			bool num = probeResult?.Healthy ?? false;
			rpt.Rows.Add(new ResultRow
			{
				Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuV(),
				Value = "1.0.0"
			});
			if (!num)
			{
				rpt.Rows.Add(new ResultRow
				{
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuu(),
					Value = tool.Path,
					Mono = true
				});
				rpt.Tone = GcTone.Warning;
				rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuv();
				rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuW();
				return rpt;
			}
			bool isCapturing;
			long frames;
			lock (_gate)
			{
				isCapturing = IsCapturing;
				frames = _state.Frames;
			}
			if (isCapturing)
			{
				if (frames > 0)
				{
					rpt.Tone = GcTone.Success;
					rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuw();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuX());
					defaultInterpolatedStringHandler.AppendFormatted(frames);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fux());
					rpt.BannerLine2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					rpt.Tone = GcTone.Warning;
					rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuY();
					rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuy();
				}
				return rpt;
			}
			EtwProbeResult viaHelper = await ProbeEtwViaHelperAsync();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuZ() + (viaHelper.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVA() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuz() + viaHelper.Evidence)));
			EtwProbeResult etwProbeResult = await ProbeEtwLocalAsync(tool);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVa() + (etwProbeResult.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVA() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuz() + etwProbeResult.Evidence)));
			bool flag = !viaHelper.Ok && (viaHelper.Evidence.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVB()) || viaHelper.Evidence.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVb()));
			rpt.Rows.Add(new ResultRow
			{
				Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVC(),
				Value = (viaHelper.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVd() : (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVD() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVc()))
			});
			rpt.Rows.Add(new ResultRow
			{
				Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVE(),
				Value = (etwProbeResult.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVc())
			});
			if (viaHelper.Ok)
			{
				rpt.Tone = GcTone.Neutral;
				rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVe();
				rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVF();
			}
			else if (etwProbeResult.Ok)
			{
				rpt.Tone = GcTone.Warning;
				rpt.BannerLine1 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVf());
				rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVg();
			}
			else
			{
				rpt.Tone = GcTone.Danger;
				rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVH();
				rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVh();
			}
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fus(), ex);
			rpt.Tone = GcTone.Danger;
			rpt.BannerLine1 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVI();
			rpt.BannerLine2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fVi();
		}
		return rpt;
	}

	private static void LogHead(string label, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string[] array = text.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()).Split('\n');
		for (int i = 0; i < Math.Min(6, array.Length); i++)
		{
			if (array[i].Trim().Length > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DXP());
				defaultInterpolatedStringHandler.AppendFormatted(label);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxn());
				defaultInterpolatedStringHandler.AppendFormatted(array[i].Trim());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	public PerfState Snapshot()
	{
		lock (_gate)
		{
			return new PerfState
			{
				Buckets = new Dictionary<int, long>(_state.Buckets),
				Frames = _state.Frames,
				SumMs = _state.SumMs,
				Stutters = _state.Stutters,
				Gaps = _state.Gaps,
				GapMs = _state.GapMs,
				FirstFrameUtc = _state.FirstFrameUtc,
				LastFrameUtc = _state.LastFrameUtc,
				CaptureStatus = _state.CaptureStatus,
				Metric = _state.Metric
			};
		}
	}

	public (long frames, double sumMs)? FrameCounters()
	{
		lock (_gate)
		{
			return (_state.Frames > 0 && _state.SumMs > 0.0) ? new(long, double)?((_state.Frames, _state.SumMs)) : null;
		}
	}

	public double? CurrentAvgFps()
	{
		lock (_gate)
		{
			return (_state.Frames > 0 && _state.SumMs > 0.0) ? new double?(1000.0 / (_state.SumMs / (double)_state.Frames)) : null;
		}
	}

	public static PerformancePayload ComputeMetrics(PerfState state)
	{
		int num = (int)Math.Round((state.SumMs + state.GapMs) / 1000.0);
		string text;
		if (state.Frames == 0L)
		{
			string captureStatus = state.CaptureStatus;
			if (captureStatus != null)
			{
				switch (captureStatus.Length)
				{
				case 12:
				{
					char c = captureStatus[0];
					if (c != 'c')
					{
						if (c != 't' || !(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bRb()))
						{
							break;
						}
					}
					else if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu()))
					{
						break;
					}
					goto IL_0113;
				}
				case 11:
					if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brU()))
					{
						break;
					}
					goto IL_0113;
				case 19:
					if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.brr()))
					{
						break;
					}
					goto IL_0113;
				case 15:
					if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPt()))
					{
						break;
					}
					goto IL_0113;
				case 9:
					if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqs()))
					{
						break;
					}
					goto IL_0113;
				case 17:
					if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPU()))
					{
						break;
					}
					goto IL_0113;
				case 16:
					{
						if (!(captureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxO()))
						{
							break;
						}
						goto IL_0113;
					}
					IL_0113:
					text = state.CaptureStatus;
					goto IL_02e4;
				}
			}
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bqs();
			goto IL_02e4;
		}
		double num2 = state.SumMs / (double)state.Frames;
		double value = Percentile(state, 0.95);
		double num3 = Percentile(state, 0.99);
		double num4 = Percentile(state, 0.999);
		double num5 = (state.SumMs + state.GapMs) / 1000.0;
		double avgFps = ((!(num5 > 0.0)) ? ((num2 > 0.0) ? Math.Round(1000.0 / num2, 1) : 0.0) : Math.Round((double)state.Frames / num5, 1));
		double num6 = ((num5 > 0.0) ? num5 : (state.SumMs / 1000.0));
		bool flag = state.Frames >= 1000 && num6 >= 60.0;
		double onePercentLowFps = ((num3 > 0.0) ? Math.Round(1000.0 / num3, 1) : 0.0);
		double zeroOnePercentLowFps = ((num4 > 0.0) ? Math.Round(1000.0 / num4, 1) : 0.0);
		double avgFrameTimeMs = Math.Round(num2, 1);
		double p95FrameTimeMs = Math.Round(value, 1);
		double p99FrameTimeMs = Math.Round(num3, 1);
		long stutters = state.Stutters;
		long sampleSeconds = num;
		long frames = state.Frames;
		string status = ((!(state.CaptureStatus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu())) ? (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DxP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dxo()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bPu());
		return new PerformancePayload(avgFps, onePercentLowFps, zeroOnePercentLowFps, avgFrameTimeMs, p95FrameTimeMs, p99FrameTimeMs, stutters, sampleSeconds, frames, status);
		IL_02e4:
		string status2 = text;
		return new PerformancePayload(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0L, 0L, 0L, status2);
	}

	private static double Percentile(PerfState state, double q)
	{
		if (state.Frames == 0L)
		{
			return 0.0;
		}
		long num = (long)Math.Ceiling((double)state.Frames * q);
		long num2 = 0L;
		foreach (int item in state.Buckets.Keys.OrderBy((int k) => k))
		{
			num2 += state.Buckets[item];
			if (num2 >= num)
			{
				return ((double)item + 0.5) * 0.1;
			}
		}
		return 60000.0;
	}

	public void Dispose()
	{
		Process proc;
		lock (_gate)
		{
			IsCapturing = false;
			Interlocked.Increment(ref _procGen);
			_readerCts?.Cancel();
			_readerCts = null;
			proc = _proc;
			_proc = null;
		}
		try
		{
			_fpsHelper.FpsStopAsync();
		}
		catch
		{
		}
		if (proc == null)
		{
			return;
		}
		try
		{
			if (!proc.HasExited)
			{
				proc.Kill(entireProcessTree: true);
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				proc.Dispose();
			}
			catch
			{
			}
		}
	}
}
