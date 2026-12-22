using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class RecorderService : IDisposable
{
	public enum RecState
	{
		Idle,
		Recording,
		Finalizing
	}

	public enum RecordingOutcome
	{
		None,
		Complete,
		Recovered,
		Failed
	}

	public enum CaptureBackend
	{
		Ddagrab,
		Wgc
	}

	public sealed record RecOptions(int Fps, int Cq, string Encoder, bool SysAudio, bool Mic, bool SepTrack, string ACodec, int Abr, Rectangle? Region = null, int? ScaleH = null, bool Intermediate = false, string? MicDevId = null, int? Kbps = null, int AdapterIdx = 0, int OutputIdx = 0, bool LightIntermediate = false, bool CaptureOnEncGpu = false, int CapH = 0, bool LowImpact = false, CaptureBackend Backend = CaptureBackend.Ddagrab, bool AllowWgcFallback = true, int RefreshHz = 0, long WindowHandle = 0L, bool Cursor = true)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkM());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkm());
			builder.Append(Cq.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGk());
			builder.Append((object?)Encoder);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkN());
			builder.Append(SysAudio.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkn());
			builder.Append(Mic.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkO());
			builder.Append(SepTrack.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gko());
			builder.Append((object?)ACodec);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkP());
			builder.Append(Abr.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkp());
			builder.Append(Region.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkQ());
			builder.Append(ScaleH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkq());
			builder.Append(Intermediate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkR());
			builder.Append((object?)MicDevId);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkr());
			builder.Append(Kbps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkS());
			builder.Append(AdapterIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gks());
			builder.Append(OutputIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkT());
			builder.Append(LightIntermediate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkt());
			builder.Append(CaptureOnEncGpu.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkU());
			builder.Append(CapH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gku());
			builder.Append(LowImpact.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eH());
			builder.Append(Backend.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkV());
			builder.Append(AllowWgcFallback.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GHJ());
			builder.Append(RefreshHz.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkv());
			builder.Append(WindowHandle.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkW());
			builder.Append(Cursor.ToString());
			return true;
		}
	}

	private struct POINT
	{
		public int X;

		public int Y;
	}

	internal sealed class CaptureFrameWatch
	{
		private long _frames;

		private double _advancedAt;

		internal bool Stalled(double seconds, long frames)
		{
			if (frames > _frames)
			{
				_frames = frames;
				_advancedAt = seconds;
			}
			return seconds - _advancedAt >= 12.0;
		}
	}

	private readonly Stopwatch _displayClock = new Stopwatch();

	private bool _captureIncomplete;

	private bool _wasIntermediate;

	private readonly FfmpegRunner _runner = new FfmpegRunner();

	private AudioCaptureService? _audio;

	private WgcCaptureService? _wgc;

	private bool _wgcTried;

	private string _ffmpegExe = string.Empty;

	private string _tmpPath = string.Empty;

	private string _finalPath = string.Empty;

	private bool _stopping;

	private int _startSeq;

	private bool _stalled;

	private bool _stallFellBack;

	private bool _stallForceLoss;

	private bool _segZeroCopy;

	private bool _segRatePadded = true;

	private int _encRetry;

	private RecOptions? _opt;

	private readonly List<string> _segments = new List<string>();

	private string _namePrefix = string.Empty;

	private double _baseElapsed;

	private double _baseMb;

	private double _segSec;

	private DateTime _segStartUtc;

	private DateTime _segT0 = DateTime.MaxValue;

	private readonly List<(string Path, DateTime T0, double Sec)> _timeline = new List<(string, DateTime, double)>();

	private int _resume;

	private CancellationTokenSource? _resumeCts;

	private (bool Sys, bool Mic) _audio0;

	private bool _audioDrift;

	private string? _lossCause;

	private static readonly int[] ResumeDelaysMs = new int[5] { 600, 1200, 2500, 4000, 6000 };

	internal const int SegHealthySec = 30;

	private double _progSec;

	private long _progTicks;

	private int _progSamples;

	private readonly List<string> _inFlight = new List<string>();

	private static string? _dirOverride;

	private static string? _fallbackDir;

	public const string RecordFolder = "Record";

	public const string HighlightFolder = "Highlight";

	public const string ScreenshotFolder = "Screenshot";

	private const uint MONITOR_DEFAULTTOPRIMARY = 1u;

	private static readonly string[] NoiseLines = new string[10]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eho(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhP(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehp(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhQ(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehq(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhR(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehr(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhS(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehs(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhT()
	};

	public RecState State { get; private set; }

	public double ElapsedSec { get; private set; }

	public double DisplayElapsedSec => _displayClock.Elapsed.TotalSeconds;

	public RecordingOutcome LastOutcome { get; private set; }

	public double LiveSizeMb { get; private set; }

	public string? LastFile { get; private set; }

	public string? LastError { get; private set; }

	public bool LastPathZeroCopy => _segZeroCopy;

	public bool LastSrcRatePadded => _segRatePadded;

	public bool Recovering { get; private set; }

	public string NamePrefix => _namePrefix;

	public IReadOnlyList<(DateTime T0Utc, double Sec)> LastTimeline { get; private set; } = Array.Empty<(DateTime, double)>();


	public bool SlowEncode { get; private set; }

	public double LastRealFps { get; private set; }

	public double WorstRealtimeRatio { get; private set; } = 1.0;


	public int DipCount { get; private set; }

	public IReadOnlyList<string> InFlightPaths
	{
		get
		{
			lock (_inFlight)
			{
				return _inFlight.ToArray();
			}
		}
	}

	public static string DefaultOutputDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), InstallationIdentity.Current.FolderName);

	public static string FallbackOutputDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGa());

	private static string IntendedDir
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_dirOverride))
			{
				return _dirOverride;
			}
			return DefaultOutputDir;
		}
	}

	public static string OutputDir => _fallbackDir ?? IntendedDir;

	public static string? DirFallbackNote { get; private set; }

	public static string RecordDir => Path.Combine(OutputDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr());

	public static string HighlightDir => Path.Combine(OutputDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SS());

	public static string ScreenshotDir => Path.Combine(OutputDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGB());

	public static string ThumbDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGr());

	public event Action? Changed;

	public event Action<string, bool>? Completed;

	public event Action? ResumeRequested;

	public static event Action? OutputDirChanged;

	private void ClearInFlight()
	{
		lock (_inFlight)
		{
			_inFlight.Clear();
		}
	}

	private void MarkInFlight(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return;
		}
		lock (_inFlight)
		{
			if (!_inFlight.Contains<string>(path, StringComparer.OrdinalIgnoreCase))
			{
				_inFlight.Add(path);
			}
		}
	}

	public static void SetOutputDir(string? dir)
	{
		_dirOverride = (string.IsNullOrWhiteSpace(dir) ? null : dir.TrimEnd('\\', '/'));
		_fallbackDir = null;
		DirFallbackNote = null;
	}

	public static bool EnsureOutputDirUsable()
	{
		string intendedDir = IntendedDir;
		string text = ProbeDir(intendedDir);
		if (text == null)
		{
			if (_fallbackDir != null)
			{
				_fallbackDir = null;
				DirFallbackNote = null;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGb() + intendedDir);
				RecorderService.OutputDirChanged?.Invoke();
			}
			return true;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGC() + intendedDir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGc() + text);
		string fallbackOutputDir = FallbackOutputDir;
		string text2 = ProbeDir(fallbackOutputDir);
		if (text2 != null)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGD() + fallbackOutputDir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGc() + text2);
			return false;
		}
		if (!string.Equals(_fallbackDir, fallbackOutputDir, StringComparison.OrdinalIgnoreCase))
		{
			_fallbackDir = fallbackOutputDir;
			DirFallbackNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGd();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGE() + fallbackOutputDir + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			RecorderService.OutputDirChanged?.Invoke();
		}
		return true;
	}

	private static string? ProbeDir(string root)
	{
		try
		{
			Directory.CreateDirectory(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr()));
			Directory.CreateDirectory(Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SS()));
			string path = Path.Combine(root, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGe());
			File.WriteAllBytes(path, Array.Empty<byte>());
			File.Delete(path);
			return null;
		}
		catch (Exception ex)
		{
			return Describe(ex);
		}
	}

	internal static string Describe(Exception ex)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 3);
		defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eU());
		defaultInterpolatedStringHandler.AppendFormatted(ex.HResult & 0xFFFF);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
		defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static string BuildNamePrefix(DateTime now)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGF() + now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGf(), CultureInfo.InvariantCulture);
	}

	internal static int GrabRate(int fps)
	{
		return Math.Clamp(fps, 1, 240);
	}

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(POINT pt, uint flags);

	internal static bool DirProbe()
	{
		int pass = 0;
		int fail = 0;
		string dirOverride = _dirOverride;
		string text = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGG() + Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co()).Substring(0, 8));
		int changed = 0;
		OutputDirChanged += OnChanged;
		try
		{
			Directory.CreateDirectory(text);
			SetOutputDir(text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGg(), EnsureOutputDirUsable());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGH(), OutputDir == text && DirFallbackNote == null);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGh(), Directory.Exists(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr())) && Directory.Exists(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SS())));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGI(), !File.Exists(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGe())));
			string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGi());
			File.WriteAllText(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			changed = 0;
			SetOutputDir(Path.Combine(text2, InstallationIdentity.Current.FolderName));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGJ(), EnsureOutputDirUsable());
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGj(), OutputDir == FallbackOutputDir);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGK(), !string.IsNullOrEmpty(DirFallbackNote));
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGk(), changed == 1);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGL(), ProbeDir(FallbackOutputDir) == null);
			SetOutputDir(text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGl(), EnsureOutputDirUsable() && OutputDir == text);
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGM(), DirFallbackNote == null);
			string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			try
			{
				Directory.CreateDirectory(Path.Combine(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua()));
			}
			catch (Exception ex)
			{
				text3 = Describe(ex);
			}
			Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGm() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG(), text3.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGN()) && !text3.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGn()) && text3.Length > 25);
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			try
			{
				string[] array = new string[3]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aOC(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGO(),
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGo()
				};
				foreach (string text4 in array)
				{
					CultureInfo.CurrentCulture = new CultureInfo(text4);
					string text5 = BuildNamePrefix(new DateTime(2026, 8, 5, 13, 18, 16));
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGP());
					defaultInterpolatedStringHandler.AppendFormatted(text4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGp());
					defaultInterpolatedStringHandler.AppendFormatted(text5);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKG());
					Check(defaultInterpolatedStringHandler.ToStringAndClear(), text5 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGQ());
				}
			}
			finally
			{
				CultureInfo.CurrentCulture = currentCulture;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGq());
			defaultInterpolatedStringHandler.AppendFormatted(pass);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ddy());
			defaultInterpolatedStringHandler.AppendFormatted(fail);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPf());
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			return fail == 0;
		}
		catch (Exception ex2)
		{
			Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGR() + ex2);
			return false;
		}
		finally
		{
			OutputDirChanged -= OnChanged;
			SetOutputDir(dirOverride);
			try
			{
				Directory.Delete(text, recursive: true);
			}
			catch
			{
			}
		}
		void Check(string what, bool ok)
		{
			if (ok)
			{
				pass++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyj() + what);
			}
			else
			{
				fail++;
				Console.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BtF() + what);
			}
		}
		void OnChanged()
		{
			changed++;
		}
	}

	public bool Start(string ffmpegExe, RecOptions opt)
	{
		if (State != 0)
		{
			return false;
		}
		LastError = null;
		_displayClock.Reset();
		LastOutcome = RecordingOutcome.None;
		_captureIncomplete = false;
		if (!EnsureOutputDirUsable())
		{
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGS();
			ReportFailure();
			Notify();
			return false;
		}
		try
		{
			if (new DriveInfo(Path.GetPathRoot(OutputDir)).AvailableFreeSpace < 2147483648u)
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGs();
				ReportFailure();
				Notify();
				return false;
			}
		}
		catch
		{
		}
		_namePrefix = BuildNamePrefix(DateTime.Now);
		_wasIntermediate = opt.Intermediate;
		_finalPath = Path.Combine(RecordDir, _namePrefix + (opt.Intermediate ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGT() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV()));
		_ffmpegExe = ffmpegExe;
		_opt = opt;
		_segments.Clear();
		ClearInFlight();
		_baseElapsed = 0.0;
		_baseMb = 0.0;
		_segSec = 0.0;
		_timeline.Clear();
		_segT0 = DateTime.MaxValue;
		LastTimeline = Array.Empty<(DateTime, double)>();
		_resume = 0;
		Recovering = false;
		_audioDrift = false;
		_audio0 = default((bool, bool));
		_lossCause = null;
		ElapsedSec = 0.0;
		LiveSizeMb = 0.0;
		_stopping = false;
		_stalled = false;
		_encRetry = 0;
		SlowEncode = false;
		LastRealFps = 0.0;
		_wgcTried = false;
		_stallFellBack = false;
		_stallForceLoss = false;
		WorstRealtimeRatio = 1.0;
		DipCount = 0;
		if (!StartSegment())
		{
			ReportFailure();
			return false;
		}
		_displayClock.Start();
		State = RecState.Recording;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGt() + _tmpPath);
		Notify();
		return true;
	}

	private void OnFirstVideoFrame()
	{
		_audio?.ReleaseForVideo();
	}

	private void ReportFailure()
	{
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGU() + (LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()));
	}

	internal static (string Args, bool ZeroCopy, bool RatePadded, string SrcName, string HwDev) SegmentArgs(RecOptions opt, string encoder, int fps, int cq, string aIn, string aGraph, string aMap, string aEnc, bool sysOn, bool micOn, WgcCaptureService? wgcSvc, string outPath, bool gateAudio = false)
	{
		bool flag = wgcSvc != null;
		bool flag2 = false;
		bool flag3 = true;
		if (opt.Intermediate)
		{
			cq = (opt.LightIntermediate ? 22 : 17);
		}
		bool flag4 = encoder.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE(), StringComparison.OrdinalIgnoreCase);
		int num = GrabRate(fps);
		string text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGY());
			defaultInterpolatedStringHandler.AppendFormatted(opt.OutputIdx);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGy());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGZ());
			defaultInterpolatedStringHandler.AppendFormatted(opt.Cursor ? 1 : 0);
			text = defaultInterpolatedStringHandler.ToStringAndClear();
			Rectangle? region2 = opt.Region;
			if (region2.HasValue)
			{
				Rectangle valueOrDefault2 = region2.GetValueOrDefault();
				if (valueOrDefault2.Width >= 2 && valueOrDefault2.Height >= 2)
				{
					string text3 = text;
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGz());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Width & -2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Height & -2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgA());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.X);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ega());
					defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.Y);
					text = text3 + defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
		int? num3;
		if (!opt.Intermediate)
		{
			int? scaleH = opt.ScaleH;
			if (scaleH.HasValue && scaleH.GetValueOrDefault() > 0)
			{
				num3 = opt.ScaleH;
				goto IL_0474;
			}
		}
		num3 = null;
		goto IL_0474;
		IL_0474:
		int? num4 = num3;
		string text4 = HwEncoder.FrameChain(encoder, num4, opt.CaptureOnEncGpu, opt.AdapterIdx);
		flag2 = !flag && text4.Length == 0;
		flag3 = true;
		if (gateAudio && !flag)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBf();
		}
		if (flag2)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsc();
		}
		string vGraph = ((text4.Length > 0) ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsd() + text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()) : (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()));
		int num6 = opt.ScaleH ?? ((opt.CapH > 0) ? opt.CapH : int.MaxValue);
		HwEncoder.Effort e = ((!opt.Intermediate) ? (flag4 ? HwEncoder.Effort.Turbo : ((HwEncoder.Of(encoder) != HwEncoder.Backend.Amf || num6 > 1088 || fps > 60) ? HwEncoder.Effort.Balanced : HwEncoder.Effort.Quality)) : HwEncoder.Effort.Fast);
		int? num5 = (opt.Intermediate ? null : opt.Kbps);
		string text6;
		if (num5.HasValue)
		{
			text6 = HwEncoder.VideoCapped(encoder, cq, num5.GetValueOrDefault(), e, lowLatency: false, !opt.Intermediate, opt.AdapterIdx, opt.LowImpact);
		}
		else
		{
			text6 = HwEncoder.VideoCq(encoder, cq, e, !opt.Intermediate, opt.AdapterIdx, opt.LowImpact);
		}
		string text7;
		if (opt.AdapterIdx <= 0)
		{
			text7 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cbq();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYA());
			defaultInterpolatedStringHandler.AppendFormatted(opt.AdapterIdx);
			text7 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string devLabel = text7;
		string text8 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : HwEncoder.HwDeviceArgs(encoder, opt.AdapterIdx, flag2, out devLabel));
		string value3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		if (flag && wgcSvc != null)
		{
			int value4 = (sysOn ? 1 : 0) + (micOn ? 1 : 0);
			string value5 = (flag4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ve());
			string text9;
			if (!num4.HasValue || num4.GetValueOrDefault() <= 0)
			{
				text9 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egc());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
				text9 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string value6 = text9;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgD());
			defaultInterpolatedStringHandler.AppendFormatted(value6);
			defaultInterpolatedStringHandler.AppendFormatted(value5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG());
			defaultInterpolatedStringHandler.AppendFormatted(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VI());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD());
			vGraph = defaultInterpolatedStringHandler.ToStringAndClear();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VG());
			defaultInterpolatedStringHandler.AppendFormatted(wgcSvc.Width);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(wgcSvc.Height);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egd());
			defaultInterpolatedStringHandler.AppendFormatted(fps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTP());
			defaultInterpolatedStringHandler.AppendFormatted(wgcSvc.PipePath);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
			value3 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string[] obj = new string[7]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf(),
			text8,
			null,
			null,
			null,
			null,
			null
		};
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 4);
		defaultInterpolatedStringHandler.AppendFormatted(aIn);
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		defaultInterpolatedStringHandler.AppendFormatted(AudioCaptureService.FilterArgs(vGraph, aGraph, gateAudio && !flag));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgE());
		defaultInterpolatedStringHandler.AppendFormatted(aMap);
		obj[2] = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
		defaultInterpolatedStringHandler.AppendFormatted(text6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsF());
		defaultInterpolatedStringHandler.AppendFormatted(aEnc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsf());
		defaultInterpolatedStringHandler.AppendFormatted(fps * 4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		obj[3] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsG();
		obj[5] = outPath;
		obj[6] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
		string item = string.Concat(obj);
		string item2 = (flag ? ((opt.WindowHandle != 0L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ug()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR());
		return (Args: item, ZeroCopy: flag2, RatePadded: flag3, SrcName: item2, HwDev: devLabel);
	}

	private bool StartSegment()
	{
		RecOptions opt = _opt;
		if ((object)opt == null || _ffmpegExe.Length == 0)
		{
			return false;
		}
		int num = _segments.Count + 1;
		_tmpPath = Path.Combine(RecordDir, _namePrefix + ((num == 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egg() + num)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DeJ());
		MarkInFlight(_tmpPath);
		int fps = opt.Fps;
		int cq = opt.Cq;
		string encoder = opt.Encoder;
		_wgc?.Dispose();
		_wgc = null;
		bool flag = opt.Backend == CaptureBackend.Wgc && opt.WindowHandle != 0;
		bool flag2 = opt.Backend == CaptureBackend.Wgc && (!opt.Region.HasValue || flag) && WgcCaptureService.Supported;
		if (flag && !flag2)
		{
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgH();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egh());
			Notify();
			return false;
		}
		if (flag2)
		{
			WgcCaptureService wgcCaptureService = new WgcCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgI() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + num);
			MonitorEnum.MonInfo monInfo = MonitorEnum.List().FirstOrDefault((MonitorEnum.MonInfo m) => m.Adapter == opt.AdapterIdx && m.Output == opt.OutputIdx);
			int cx = (((object)monInfo == null) ? 100 : (monInfo.X + monInfo.Width / 2));
			int cy = (((object)monInfo == null) ? 100 : (monInfo.Y + monInfo.Height / 2));
			if (flag ? wgcCaptureService.StartWindow((nint)opt.WindowHandle, fps, opt.Cursor) : wgcCaptureService.Start(cx, cy, fps, opt.Cursor))
			{
				_wgc = wgcCaptureService;
			}
			else
			{
				string text = wgcCaptureService.LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
				wgcCaptureService.Dispose();
				if (flag)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egi() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgJ();
					Notify();
					return false;
				}
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egj() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				flag2 = false;
			}
		}
		string text2 = _ffmpegExe;
		if (opt.WindowHandle != 0L && !flag2)
		{
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgJ();
			LogService.Warn("recorder: window capture requested but WGC did not start; refusing desktop fallback (" + (WgcCaptureService.Supported ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgH()) + ")");
			Notify();
			return false;
		}
		try
		{
			string exe = text2;
			string videoEncoder = encoder;
			string audioEncoder = ((opt.SysAudio || opt.Mic) ? ((opt.ACodec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRR()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrO()) : null);
			EncoderPreflight.RequireEncoders(exe, videoEncoder, audioEncoder);
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egl() + ex2.Message);
			LastError = ((ex2 is NotSupportedException) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgM());
			_wgc?.Dispose();
			_wgc = null;
			ClearInFlight();
			Notify();
			return false;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgN() + text2);
		_audio?.Dispose();
		_audio = null;
		bool flag4 = false;
		bool flag5 = false;
		if (opt.SysAudio || opt.Mic)
		{
			_audio = new AudioCaptureService(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egn() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + num)
			{
				HoldForVideo = !flag2
			};
			(flag4, flag5) = _audio.Start(opt.SysAudio, opt.Mic, opt.MicDevId);
			if (!flag4 && !flag5)
			{
				_audio.Dispose();
				_audio = null;
			}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (num == 1)
		{
			_audio0 = (Sys: flag4, Mic: flag5);
		}
		else
		{
			bool num2 = flag4;
			bool flag6 = flag5;
			(bool, bool) audio = _audio0;
			if (num2 != audio.Item1 || flag6 != audio.Item2)
			{
				_audioDrift = true;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgO());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ego());
				defaultInterpolatedStringHandler.AppendFormatted(flag4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgP());
				defaultInterpolatedStringHandler.AppendFormatted(flag5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egp());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgQ());
				defaultInterpolatedStringHandler.AppendFormatted(_audio0.Sys);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgP());
				defaultInterpolatedStringHandler.AppendFormatted(_audio0.Mic);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egq());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		(string In, string Graph, string Map, string Enc) obj = _audio?.BuildArgs(flag4, flag5, opt.SepTrack, opt.ACodec, opt.Abr) ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string item = obj.In;
		string item2 = obj.Graph;
		string item3 = obj.Map;
		string item4 = obj.Enc;
		(string, bool, bool, string, string) tuple2 = SegmentArgs(opt, encoder, fps, cq, item, item2, item3, item4, flag4, flag5, _wgc, _tmpPath, _audio?.HoldForVideo ?? false);
		_segZeroCopy = tuple2.Item2;
		_segRatePadded = tuple2.Item3;
		var (text3, _, _, _, _) = tuple2;
		_audio?.ArmGate(text3);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgR());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egr());
		defaultInterpolatedStringHandler.AppendFormatted(encoder);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgS());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item4);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYt());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egs());
		defaultInterpolatedStringHandler.AppendFormatted(tuple2.Item5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgT());
		defaultInterpolatedStringHandler.AppendFormatted(text3);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		_runner.Progress -= OnProgress;
		_runner.Progress += OnProgress;
		_runner.Exited -= OnExited;
		_runner.Exited += OnExited;
		_runner.FirstVideoFrame -= OnFirstVideoFrame;
		_runner.FirstVideoFrame += OnFirstVideoFrame;
		if (!_runner.Start(text2, text3, gpuBoost: true))
		{
			_runner.Progress -= OnProgress;
			_runner.Exited -= OnExited;
			_runner.FirstVideoFrame -= OnFirstVideoFrame;
			_audio?.Dispose();
			_audio = null;
			_wgc?.Dispose();
			_wgc = null;
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUb();
			Notify();
			return false;
		}
		_segments.Add(_tmpPath);
		_segSec = 0.0;
		_segStartUtc = DateTime.UtcNow;
		_segT0 = DateTime.MaxValue;
		_progSec = 0.0;
		_progTicks = 0L;
		_progSamples = 0;
		int seq = ++_startSeq;
		Task.Run(async delegate
		{
			Stopwatch clock = Stopwatch.StartNew();
			CaptureFrameWatch watch = new CaptureFrameWatch();
			bool windowWatch = false;
			do
			{
				await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
				if (seq != _startSeq || _stopping || State != RecState.Recording || Recovering || (!windowWatch && _segSec > 0.1))
				{
					return;
				}
			}
			while (!watch.Stalled(clock.Elapsed.TotalSeconds, windowWatch ? _runner.LastFrames : 0));
			if (_segZeroCopy)
			{
				RecOptions opt2 = _opt;
				if ((object)opt2 != null && HwEncoder.Of(opt2.Encoder) == HwEncoder.Backend.Amf)
				{
					HwEncoder.DenyZeroCopy(opt2.AdapterIdx);
				}
			}
			RecOptions opt3 = _opt;
			if ((object)opt3 != null && StallHasLowerRung(opt3.Backend, opt3.AllowWgcFallback, !opt3.Region.HasValue, opt3.WindowHandle, _wgcTried, WgcCaptureService.Supported))
			{
				_stallFellBack = true;
				_stallForceLoss = true;
				_resume = ResumeDelaysMs.Length;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(63, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
				defaultInterpolatedStringHandler2.AppendFormatted(opt3.Backend);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJm());
				defaultInterpolatedStringHandler2.AppendFormatted(_runner.LastFrames);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dwh());
				defaultInterpolatedStringHandler2.AppendFormatted((opt3.WindowHandle != 0L) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EuB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eLk());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJN());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
				try
				{
					await _runner.StopAsync(500).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				catch
				{
					return;
				}
			}
			_stalled = true;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJn());
			await StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		});
		return true;
	}

	public bool ResumeSegment()
	{
		if (_stopping || State != RecState.Recording)
		{
			return false;
		}
		if (StartSegment())
		{
			Recovering = false;
			LastError = null;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egt() + _tmpPath);
			Notify();
			return true;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgU());
		BeginFinalize(_lossCause);
		return false;
	}

	public async Task StopAsync()
	{
		if (State != RecState.Recording || _stopping)
		{
			return;
		}
		_stopping = true;
		_displayClock.Stop();
		_resumeCts?.Cancel();
		Recovering = false;
		State = RecState.Finalizing;
		Notify();
		FfmpegRunner.StopResult stopResult = await _runner.StopWithResultAsync().ConfigureAwait(continueOnCapturedContext: false);
		if (!stopResult.Clean)
		{
			_captureIncomplete = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLI());
			defaultInterpolatedStringHandler.AppendFormatted(stopResult.ExitCode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLi());
			defaultInterpolatedStringHandler.AppendFormatted(stopResult.TimedOut);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eAf());
			defaultInterpolatedStringHandler.AppendFormatted(stopResult.ForcedStop);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DL());
			defaultInterpolatedStringHandler.AppendFormatted(stopResult.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLJ());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		_runner.Progress -= OnProgress;
		_runner.Exited -= OnExited;
		CloseSegmentTimeline();
		AudioCaptureService audio = _audio;
		if (audio != null)
		{
			double num = audio.SecondsSinceSignal();
			double segSec = _segSec;
			if (segSec >= 5.0 && num >= segSec)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLj());
				defaultInterpolatedStringHandler2.AppendFormatted(segSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + (audio.LoopbackDown ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			}
		}
		_audio?.Dispose();
		_audio = null;
		_wgc?.Dispose();
		_wgc = null;
		await FinalizeAsync(null).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void BeginFinalize(string? lostCause)
	{
		string lostCause2 = lostCause;
		_stopping = true;
		_displayClock.Stop();
		_resumeCts?.Cancel();
		Recovering = false;
		State = RecState.Finalizing;
		Notify();
		Task.Run(() => FinalizeAsync(lostCause2));
	}

	private async Task FinalizeAsync(string? lostCause)
	{
		List<(string Path, bool? HasMedia)> source = _segments.Select((string path) => (Path: path, HasMedia: RecordedMediaState(path))).ToList();
		List<string> parts = (from part in source
			where part.HasMedia != false
			select part.Path).ToList();
		bool unreadablePart = source.Any<(string Path, bool? HasMedia)>(delegate((string Path, bool? HasMedia) part)
		{
			bool? item = part.HasMedia;
			return !item.HasValue;
		});
		MarkInFlight(_finalPath);
		bool flag = false;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (parts.Count == 1)
		{
			flag = await RemuxAsync(parts[0]).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (parts.Count > 1)
		{
			flag = await ConcatAsync(parts).ConfigureAwait(continueOnCapturedContext: false);
			if (!flag)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkZ());
				defaultInterpolatedStringHandler.AppendFormatted(parts.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkz());
				defaultInterpolatedStringHandler.AppendFormatted(_audioDrift);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (flag && unreadablePart)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLA());
			flag = false;
		}
		string errTail = _runner.ErrTail;
		object obj;
		if (lostCause != null)
		{
			string text = CaptureLossHint(errTail);
			obj = ((text != null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + text) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		else
		{
			obj = null;
		}
		string text2 = (string)obj;
		if (parts.Count == 0 && !WebcamDevices.FileHasMediaData(_finalPath))
		{
			string text3 = BestErrorLine(errTail, _stalled);
			TryDeleteEmpty(_finalPath);
			foreach (string segment in _segments)
			{
				TryDeleteEmpty(segment);
			}
			LastFile = null;
			LastError = ((lostCause != null) ? (lostCause + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLB() + text2) : (NvDriverMsg(errTail) ?? FileErrMsg(errTail) ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLa() + ((text3.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + text3 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()))));
			LogService.Block(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLb(), new string[1] { errTail }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
			flag = false;
		}
		else if (flag)
		{
			if (!_captureIncomplete && lostCause == null)
			{
				foreach (string item2 in parts)
				{
					try
					{
						File.Delete(item2);
					}
					catch
					{
					}
				}
			}
			foreach (string segment2 in _segments)
			{
				if (!parts.Contains(segment2))
				{
					TryDeleteEmpty(segment2);
				}
			}
			LastFile = _finalPath;
			RecorderService recorderService = this;
			string lastError = (_captureIncomplete ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLd() : ((lostCause != null) ? (lostCause + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLD() + text2) : ((parts.Count > 1) ? ((parts.Count == 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLC()) : null)));
			recorderService.LastError = lastError;
		}
		else
		{
			foreach (string segment3 in _segments)
			{
				if (!parts.Contains(segment3))
				{
					TryDeleteEmpty(segment3);
				}
			}
			if (parts.Count > 0 && !parts.Contains(_finalPath))
			{
				try
				{
					File.Delete(_finalPath);
				}
				catch
				{
				}
			}
			if (parts.Count > 0)
			{
				LastFile = parts[0];
				LastError = ((parts.Count > 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLe() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLE());
			}
			else
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLF();
			}
		}
		LastOutcome = ((!flag) ? RecordingOutcome.Failed : ((!_captureIncomplete && lostCause == null) ? RecordingOutcome.Complete : RecordingOutcome.Recovered));
		if (!flag || _captureIncomplete)
		{
			ReportFailure();
		}
		LastTimeline = (from t in _timeline
			where parts.Contains(t.Path)
			select (T0: t.T0, Sec: t.Sec)).ToList();
		ClearInFlight();
		State = RecState.Idle;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLf());
		defaultInterpolatedStringHandler.AppendFormatted(_segments.Count);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VM());
		defaultInterpolatedStringHandler.AppendFormatted(LastFile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.WS());
		defaultInterpolatedStringHandler.AppendFormatted(LastError ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		LogSmoothness();
		Notify();
		if (!flag)
		{
			return;
		}
		string lastFile = LastFile;
		if (lastFile == null)
		{
			return;
		}
		try
		{
			this.Completed?.Invoke(lastFile, _wasIntermediate);
		}
		catch
		{
		}
	}

	private void LogSmoothness()
	{
		RecOptions opt = _opt;
		if ((object)opt != null)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			double num = (double)SizeOf(LastFile ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) / 1048576.0;
			if (num <= 0.0)
			{
				num = LiveSizeMb;
			}
			double elapsedSec = ElapsedSec;
			string text;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (!(elapsedSec > 1.0) || !(num > 0.0))
			{
				text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egu();
			}
			else
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
				defaultInterpolatedStringHandler.AppendFormatted(num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgV());
				defaultInterpolatedStringHandler.AppendFormatted(elapsedSec.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHq());
				defaultInterpolatedStringHandler.AppendFormatted((num * 60.0 / elapsedSec).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egv());
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			string text2 = text;
			int num2 = ((opt.SysAudio || opt.Mic) ? (1 + (opt.SepTrack ? ((opt.SysAudio ? 1 : 0) + (opt.Mic ? 1 : 0)) : 0)) : 0);
			int? kbps = opt.Kbps;
			string text3;
			if (kbps.HasValue)
			{
				int valueOrDefault = kbps.GetValueOrDefault();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egw());
				defaultInterpolatedStringHandler.AppendFormatted(((double)((valueOrDefault + opt.Abr * num2) * 60) / 8192.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egv());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgX());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egx());
				defaultInterpolatedStringHandler.AppendFormatted(opt.Abr * num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgY());
				text3 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgW();
			}
			string text4 = text3;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 8);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egy());
			defaultInterpolatedStringHandler.AppendFormatted(_segRatePadded ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aHJ() + WorstRealtimeRatio.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DH(), invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgZ());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(DipCount);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHA());
			defaultInterpolatedStringHandler.AppendFormatted(SlowEncode);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHa());
			defaultInterpolatedStringHandler.AppendFormatted(opt.Encoder);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHB());
			defaultInterpolatedStringHandler.AppendFormatted(opt.Fps);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHb());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHC());
			defaultInterpolatedStringHandler.AppendFormatted(GrabRate(opt.Fps));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHc());
			defaultInterpolatedStringHandler.AppendFormatted((opt.RefreshHz > 0) ? (opt.RefreshHz + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dJg()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHD());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bYt());
			defaultInterpolatedStringHandler.AppendFormatted(_segZeroCopy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + text2 + text4);
		}
	}

	private async Task<bool> RemuxAsync(string src)
	{
		long bytes = SizeOf(src);
		int timeoutMs = FinalizeTimeoutMs(bytes);
		int num = await FfmpegRunner.RunAsync(_ffmpegExe, FinalizeCopyArgs(src, _finalPath), timeoutMs).ConfigureAwait(continueOnCapturedContext: false);
		if (num != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLG());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLg());
			defaultInterpolatedStringHandler.AppendFormatted(bytes / 1048576);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLH());
			defaultInterpolatedStringHandler.AppendFormatted(timeoutMs / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return num == 0 && FinalizedCopyComplete(new string[1] { src }, _finalPath, bytes, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLh());
	}

	internal static int FinalizeTimeoutMs(long bytes)
	{
		return (int)Math.Min(2147483647L, 60000 + Math.Max(0L, bytes) / 20000);
	}

	internal static string FinalizeCopyArgs(string input, string output, bool concat = false)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsE();
		string text2 = (concat ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VH());
		defaultInterpolatedStringHandler.AppendFormatted(input);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHE());
		defaultInterpolatedStringHandler.AppendFormatted(output);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return text + text2 + defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private async Task<bool> ConcatAsync(List<string> parts)
	{
		string list = Path.Combine(Path.GetTempPath(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkx() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmg());
		try
		{
			await File.WriteAllLinesAsync(list, parts.Select((string p) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQf() + p.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkY() + ex.GetType().Name);
			return false;
		}
		long want = ((IEnumerable<string>)parts).Sum((Func<string, long>)SizeOf);
		int num = await FfmpegRunner.RunAsync(_ffmpegExe, FinalizeCopyArgs(list, _finalPath, concat: true), Math.Max(300000, FinalizeTimeoutMs(want))).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			File.Delete(list);
		}
		catch
		{
		}
		return num == 0 && FinalizedCopyComplete(parts, _finalPath, want, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gky());
	}

	internal static bool FinalizedCopyComplete(IReadOnlyList<string> parts, string finalPath, long expectedInputBytes, string operation)
	{
		if (parts.Count == 0 || expectedInputBytes <= 0)
		{
			return false;
		}
		long num = SizeOf(finalPath);
		if (expectedInputBytes > 0 && num < (long)((double)expectedInputBytes * 0.9))
		{
			long num2 = 0L;
			foreach (string part in parts)
			{
				long num3 = MediaDataBytes(part);
				if (num3 < 0)
				{
					num2 = -1L;
					break;
				}
				num2 += num3;
			}
			long num4 = MediaDataBytes(finalPath);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (num2 <= 0 || num4 < (long)((double)num2 * 0.9))
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 5);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
				defaultInterpolatedStringHandler.AppendFormatted(operation);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHF());
				defaultInterpolatedStringHandler.AppendFormatted(num / 1024);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHf());
				defaultInterpolatedStringHandler.AppendFormatted(expectedInputBytes / 1024);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHG());
				defaultInterpolatedStringHandler.AppendFormatted(num4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHg());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
			defaultInterpolatedStringHandler.AppendFormatted(operation);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHH());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(expectedInputBytes);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHh());
			defaultInterpolatedStringHandler.AppendFormatted(num4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHI());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (WebcamDevices.FileHasMediaData(finalPath))
		{
			return Mp4AudioPlaybackPreference.Apply(finalPath);
		}
		return false;
	}

	private static long MediaDataBytes(string path)
	{
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			Span<byte> span = stackalloc byte[16];
			long num = 0L;
			long num2 = 0L;
			ulong num3;
			for (long length = fileStream.Length; num + 8 <= length; num += (long)num3)
			{
				fileStream.Position = num;
				fileStream.ReadExactly(span.Slice(0, 8));
				num3 = BinaryPrimitives.ReadUInt32BigEndian(span.Slice(0, 4));
				int num4 = 8;
				switch (num3)
				{
				case 1uL:
				{
					ref Span<byte> reference = ref span;
					fileStream.ReadExactly(reference.Slice(8, reference.Length - 8));
					reference = ref span;
					num3 = BinaryPrimitives.ReadUInt64BigEndian(reference.Slice(8, reference.Length - 8));
					num4 = 16;
					break;
				}
				case 0uL:
					num3 = (ulong)(length - num);
					break;
				}
				if (num3 < (ulong)num4)
				{
					return -1L;
				}
				bool flag = span[4] == 109 && span[5] == 100 && span[6] == 97 && span[7] == 116;
				long num5 = (long)Math.Min(num3, (ulong)(length - num)) - (long)num4;
				if (flag)
				{
					num2 += num5;
				}
				if (num3 > (ulong)(length - num))
				{
					return flag ? num2 : (-1);
				}
			}
			return num2;
		}
		catch
		{
			return -1L;
		}
	}

	private static long SizeOf(string p)
	{
		try
		{
			return File.Exists(p) ? new FileInfo(p).Length : 0;
		}
		catch
		{
			return 0L;
		}
	}

	private static bool? RecordedMediaState(string path)
	{
		try
		{
			using FileStream s = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			return WebcamDevices.HasMediaData(s);
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			return false;
		}
		catch (IOException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
		catch (SecurityException)
		{
			return null;
		}
	}

	private static void TryDeleteEmpty(string p)
	{
		try
		{
			bool flag;
			using (FileStream s = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				flag = WebcamDevices.HasMediaData(s);
			}
			if (!flag)
			{
				File.Delete(p);
			}
		}
		catch
		{
		}
	}

	private void TrackDip(double sec)
	{
		if (!_segRatePadded)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		double progSec = _progSec;
		long progTicks = _progTicks;
		_progSec = sec;
		_progTicks = tickCount;
		if (progTicks == 0L)
		{
			return;
		}
		double num = (double)(tickCount - progTicks) / 1000.0;
		double num2 = sec - progSec;
		if (!(num < 0.3) && !(num2 < 0.0) && ++_progSamples > 4)
		{
			double num3 = num2 / num;
			if (num3 < WorstRealtimeRatio)
			{
				WorstRealtimeRatio = num3;
			}
			if (num3 < 0.9)
			{
				DipCount++;
			}
		}
	}

	private void CloseSegmentTimeline()
	{
		if (_segments.Count > 0 && _segT0 != DateTime.MaxValue && _segSec > 0.0)
		{
			List<(string Path, DateTime T0, double Sec)> timeline = _timeline;
			List<string> segments = _segments;
			timeline.Add((segments[segments.Count - 1], _segT0, _segSec));
		}
		_segT0 = DateTime.MaxValue;
	}

	private void OnProgress(double sec, double mb)
	{
		_segSec = sec;
		_segT0 = WebcamDevices.FirstFrameUtc(DateTime.UtcNow, sec, _segT0);
		ElapsedSec = _baseElapsed + sec;
		if (mb > 0.0)
		{
			LiveSizeMb = _baseMb + mb;
		}
		TrackDip(sec);
		if (!SlowEncode && sec > 5.0)
		{
			RecOptions opt = _opt;
			if ((object)opt != null && DipCount >= 2 && WorstRealtimeRatio < 0.75)
			{
				SlowEncode = true;
				LastRealFps = _runner.LastFps;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(111, 6);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHi());
				defaultInterpolatedStringHandler.AppendFormatted(WorstRealtimeRatio, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHJ());
				defaultInterpolatedStringHandler.AppendFormatted(DipCount);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHj());
				defaultInterpolatedStringHandler.AppendFormatted(_runner.LastFps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHK());
				defaultInterpolatedStringHandler.AppendFormatted(opt.Fps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHk());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHL());
				defaultInterpolatedStringHandler.AppendFormatted(opt.Encoder);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHl());
				defaultInterpolatedStringHandler.AppendFormatted(opt.LowImpact);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		Notify();
	}

	private void OnExited(int code)
	{
		if (_stopping || State != RecState.Recording)
		{
			return;
		}
		string errTail = _runner.ErrTail;
		_runner.Progress -= OnProgress;
		_runner.Exited -= OnExited;
		_audio?.Dispose();
		_audio = null;
		string text = _wgc?.LastError;
		_wgc?.Dispose();
		_wgc = null;
		CloseSegmentTimeline();
		_baseElapsed += _segSec;
		_baseMb = LiveSizeMb;
		_segSec = 0.0;
		if (!_stallForceLoss && (DateTime.UtcNow - _segStartUtc).TotalSeconds >= 30.0)
		{
			_resume = 0;
		}
		string text2 = CaptureLossCause(errTail);
		if (text2 == null)
		{
			RecOptions opt = _opt;
			if ((object)opt != null && opt.Backend == CaptureBackend.Wgc && text != null)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHM();
			}
		}
		if (_stallForceLoss)
		{
			_stallForceLoss = false;
			if (text2 == null)
			{
				text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHm();
			}
		}
		if (text2 == null && !_stalled && (DateTime.UtcNow - _segStartUtc).TotalSeconds < 5.0)
		{
			RecOptions opt2 = _opt;
			if ((object)opt2 != null && _encRetry < 3)
			{
				string text3 = null;
				if (!opt2.Intermediate && HwEncoder.Of(opt2.Encoder) == HwEncoder.Backend.Nvenc && !HwEncoder.QualityFlagsDenied(opt2.AdapterIdx))
				{
					HwEncoder.DenyQualityFlags(opt2.AdapterIdx);
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHN();
				}
				else if (_segZeroCopy && HwEncoder.Of(opt2.Encoder) == HwEncoder.Backend.Amf)
				{
					HwEncoder.DenyZeroCopy(opt2.AdapterIdx);
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHn();
				}
				else if (HwEncoder.EncoderOpenFailed(errTail))
				{
					if (_segZeroCopy)
					{
						HwEncoder.DenyZeroCopy(opt2.AdapterIdx);
						text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHO();
					}
					else if (!opt2.Encoder.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VE(), StringComparison.OrdinalIgnoreCase))
					{
						_opt = opt2 with
						{
							Encoder = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vd()
						};
						text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHo();
						if (_segments.Count > 1)
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHP());
						}
					}
				}
				if (text3 != null)
				{
					_encRetry++;
					string level = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHp());
					defaultInterpolatedStringHandler.AppendFormatted(code);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHQ());
					defaultInterpolatedStringHandler.AppendFormatted(text3);
					LogService.Block(level, defaultInterpolatedStringHandler.ToStringAndClear(), new string[1] { errTail }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
					Recovering = true;
					LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHq();
					Notify();
					_resumeCts?.Cancel();
					_resumeCts = new CancellationTokenSource();
					CancellationToken token = _resumeCts.Token;
					Task.Delay(300, token).ContinueWith(delegate(Task t)
					{
						if (t.IsCanceled || _stopping || State != RecState.Recording)
						{
							return;
						}
						try
						{
							this.ResumeRequested?.Invoke();
						}
						catch
						{
						}
					}, TaskScheduler.Default);
					return;
				}
			}
		}
		if (text2 != null && !_stalled && _resume < ResumeDelaysMs.Length)
		{
			_lossCause = text2;
			int num = ResumeDelaysMs[_resume++];
			Recovering = true;
			LastError = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHR();
			string level2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(56, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHr());
			defaultInterpolatedStringHandler2.AppendFormatted(code);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHS());
			defaultInterpolatedStringHandler2.AppendFormatted(_resume);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHs());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			LogService.Block(level2, defaultInterpolatedStringHandler2.ToStringAndClear(), new string[1] { errTail }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
			Notify();
			_resumeCts?.Cancel();
			_resumeCts = new CancellationTokenSource();
			CancellationToken token2 = _resumeCts.Token;
			Task.Delay(num, token2).ContinueWith(delegate(Task t)
			{
				if (t.IsCanceled || _stopping || State != RecState.Recording)
				{
					return;
				}
				try
				{
					this.ResumeRequested?.Invoke();
				}
				catch
				{
				}
			}, TaskScheduler.Default);
			return;
		}
		if (text2 != null && !_stalled)
		{
			RecOptions opt3 = _opt;
			if ((object)opt3 != null && opt3.AllowWgcFallback)
			{
				CaptureBackend? captureBackend = NextCaptureBackend(opt3.Backend, opt3.AllowWgcFallback, !opt3.Region.HasValue, opt3.WindowHandle, _wgcTried, WgcCaptureService.Supported);
				if (captureBackend.HasValue)
				{
					CaptureBackend valueOrDefault = captureBackend.GetValueOrDefault();
					if (valueOrDefault == CaptureBackend.Wgc)
					{
						_wgcTried = true;
					}
					_opt = opt3 with
					{
						Backend = valueOrDefault
					};
					_resume = 0;
					Recovering = true;
					LastError = text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHT();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(42, 2);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHe());
					defaultInterpolatedStringHandler3.AppendFormatted(opt3.Backend);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHt());
					defaultInterpolatedStringHandler3.AppendFormatted(valueOrDefault);
					LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
					Notify();
					_resumeCts?.Cancel();
					_resumeCts = new CancellationTokenSource();
					CancellationToken token3 = _resumeCts.Token;
					Task.Delay(600, token3).ContinueWith(delegate(Task t)
					{
						if (t.IsCanceled || _stopping || State != RecState.Recording)
						{
							return;
						}
						try
						{
							this.ResumeRequested?.Invoke();
						}
						catch
						{
						}
					}, TaskScheduler.Default);
					return;
				}
			}
		}
		LogService.Block(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHU() + code + ((errTail.Length > 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHu()), new string[1] { errTail }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
		string text4 = BestErrorLine(errTail);
		BeginFinalize(text2 ?? NvDriverMsg(errTail) ?? FileErrMsg(errTail) ?? ((text4.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHv() + text4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHV()));
	}

	private static string? NvDriverMsg(string tail)
	{
		if (!HwEncoder.NvDriverTooOldError(tail))
		{
			return null;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHW();
	}

	private static string? FileErrMsg(string tail)
	{
		if (tail.Length == 0)
		{
			return null;
		}
		string text = tail.ToLowerInvariant();
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHw()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHX()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Egm();
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYc()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHx()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dYD()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHY()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHy();
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHZ()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHz();
		}
		if (!text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhA()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eha()) && !text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhB()))
		{
			return null;
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehb()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhC()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehc();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhD();
	}

	public static string? CaptureLossCause(string tail)
	{
		string text = tail.ToLowerInvariant();
		if (IsAccessLost(text))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehd();
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhE()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehe()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhF()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehf()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhG()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehg()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cCv();
		}
		if (text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhH()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehh()) || text.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhI()))
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHM();
		}
		return null;
	}

	private static bool IsAccessLost(string lowerTail)
	{
		if (!lowerTail.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehi()))
		{
			return lowerTail.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhJ());
		}
		return true;
	}

	private static string? CaptureLossHint(string tail)
	{
		if (!IsAccessLost(tail.ToLowerInvariant()))
		{
			return null;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehj();
	}

	internal static string BestErrorLine(string tail, bool captureFirst = false)
	{
		List<string> list = (from l in tail.Split('\n')
			select l.Trim() into l
			where l.Length > 0 && !l.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DKb(), StringComparison.OrdinalIgnoreCase) && !NoiseLines.Any((string n) => l.Contains(n, StringComparison.OrdinalIgnoreCase))
			select l).ToList();
		if (list.Count == 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		if (captureFirst)
		{
			string text = list.FirstOrDefault((string l) => l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VR(), StringComparison.OrdinalIgnoreCase) || l.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VS(), StringComparison.OrdinalIgnoreCase) || Regex.IsMatch(l, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkX(), RegexOptions.IgnoreCase));
			if (text != null)
			{
				return text;
			}
		}
		string[] array = new string[11]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhK(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhH(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehh(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehk(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhL(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehl(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhM(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehm(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhN(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehn(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhO()
		};
		foreach (string key in array)
		{
			string text2 = list.FirstOrDefault((string l) => l.Contains(key, StringComparison.OrdinalIgnoreCase));
			if (text2 != null)
			{
				return text2;
			}
		}
		return list[list.Count - 1];
	}

	internal static bool StallHasLowerRung(CaptureBackend backend, bool allowFallback, bool fullScreen, long windowHandle, bool wgcTried, bool wgcSupported)
	{
		if (fullScreen || windowHandle != 0L)
		{
			return NextCaptureBackend(backend, allowFallback, fullScreen, windowHandle, wgcTried, wgcSupported).HasValue;
		}
		return false;
	}

	internal static CaptureBackend? NextCaptureBackend(CaptureBackend backend, bool allowFallback, bool fullScreen, long windowHandle, bool wgcTried, bool wgcSupported)
	{
		if (!allowFallback)
		{
			return null;
		}
		if (windowHandle != 0L)
		{
			if (!(backend != CaptureBackend.Wgc && !wgcTried && wgcSupported))
			{
				return null;
			}
			return CaptureBackend.Wgc;
		}
		if (backend == CaptureBackend.Ddagrab && fullScreen && !wgcTried && wgcSupported)
		{
			return CaptureBackend.Wgc;
		}
		return null;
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
		_resumeCts?.Cancel();
		_runner.Dispose();
		_audio?.Dispose();
		_wgc?.Dispose();
	}
}
