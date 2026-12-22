using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class ReplayBufferService : IDisposable
{
	internal readonly record struct RingPlan(string Args, bool ZeroCopy, int GrabRate, int? ScaleH, string HwDev, int Kbps)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLL());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUa());
			builder.Append((object?)Args);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLl());
			builder.Append(ZeroCopy.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLM());
			builder.Append(GrabRate.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkQ());
			builder.Append(ScaleH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLm());
			builder.Append((object?)HwDev);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkr());
			builder.Append(Kbps.ToString());
			return true;
		}
	}

	public sealed record BufOptions(int Fps, int MbPerMin, int PreRollSec, int PostRollSec, string Encoder, bool SysAudio, bool Mic, bool SepTrack, string ACodec, int Abr, Rectangle? Region = null, string? MicDevId = null, bool LowRam = false, int? ScaleH = null, bool CaptureOnEncGpu = false, int Cq = 28, int AdapterIdx = 0, int OutputIdx = 0, bool Cursor = true, bool TrackSourceClock = false)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLN());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLn());
			builder.Append(MbPerMin.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGL());
			builder.Append(PreRollSec.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GGl());
			builder.Append(PostRollSec.ToString());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkR());
			builder.Append((object?)MicDevId);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLO());
			builder.Append(LowRam.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkQ());
			builder.Append(ScaleH.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkt());
			builder.Append(CaptureOnEncGpu.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkm());
			builder.Append(Cq.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkS());
			builder.Append(AdapterIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gks());
			builder.Append(OutputIdx.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkW());
			builder.Append(Cursor.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLo());
			builder.Append(TrackSourceClock.ToString());
			return true;
		}
	}

	private struct MEMORYSTATUSEX
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;
	}

	private const int PipeBufBytes = 8388608;

	private const int ReadChunk = 262144;

	private const int RingMarginSec = 2;

	private const double TailWaitMaxSec = 5.0;

	private const double EstTailSec = 3.0;

	private const double PhaseWaitEnd = 0.55;

	private const double PhaseWriteEnd = 0.8;

	private const string StepWait = "در حال ذخیره\u0654 هایلایت";

	private const string StepWrite = "در حال نوشتن روی دیسک";

	private const string StepFinal = "آماده\u200cسازی فایل";

	private double _lastPct = -1.0;

	internal static bool TestOmitTap;

	internal static bool TestNoGateGuard;

	private static readonly int[] RetryDelaysMs = new int[4] { 1500, 3000, 6000, 12000 };

	private int _knownCauseRestarts;

	private const int MaxKnownCauseRestarts = 40;

	private const int HealthySec = 30;

	private const int ResumeDelayMs = 4000;

	public const int EngineMbEstimate = 350;

	public const int EngineMbLowRam = 290;

	private const long MinFreeRamBytes = 268435456L;

	private readonly FfmpegRunner _runner = new FfmpegRunner();

	private ReplayRingBuffer? _ring;

	private NamedPipeServerStream? _pipe;

	private AudioCaptureService? _audio;

	private Thread? _reader;

	private volatile bool _stopping;

	private string _ffmpegExe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private BufOptions? _opt;

	private string _pipeName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private static int _instance;

	private int _retry;

	private bool _zeroCopy;

	private DateTime _startedUtc;

	private CancellationTokenSource? _retryCts;

	private bool _userStopped = true;

	private bool _sysEventsHooked;

	private static int _sweeping;

	private long _prevSignalTicks;

	private const double ReviveWaitMaxSec = 6.0;

	public bool Running { get; private set; }

	public bool Saving { get; private set; }

	public string? LastError { get; private set; }

	public string? LastFile { get; private set; }

	public bool PagesLocked => _ring?.Locked ?? false;

	public bool Recovering { get; private set; }

	public double HeldSeconds => _ring?.HeldSeconds ?? 0.0;

	public double LiveFps
	{
		get
		{
			if (!Running)
			{
				return 0.0;
			}
			return _runner.LastFps;
		}
	}

	public double HeldMb => (double)(_ring?.HeldBytes ?? 0) / 1048576.0;

	public double CapacityMb => (double)(_ring?.CapacityBytes ?? 0) / 1048576.0;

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

	public double TotalMb => CapacityMb + EngineMb;

	public IReadOnlyList<WebcamDevices.Segment> LastClipTimeline { get; private set; } = Array.Empty<WebcamDevices.Segment>();


	public bool LastClipSilent { get; private set; }

	public string? ResetNotice { get; private set; }

	public bool GaveUp { get; private set; }

	public Func<BufOptions?>? OptionsProvider { get; set; }

	public bool CanSave
	{
		get
		{
			if (!Saving && (object)_opt != null)
			{
				ReplayRingBuffer ring = _ring;
				if (ring != null)
				{
					if (!Running)
					{
						if (Recovering && !_userStopped)
						{
							return ring.HasContent;
						}
						return false;
					}
					return true;
				}
			}
			return false;
		}
	}

	public event Action<double, string>? SaveProgress;

	public event Action? RestartRequested;

	public event Action? Changed;

	public event Action<string, IReadOnlyList<WebcamDevices.Segment>>? ClipCaptured;

	private void Report(double pct, string text)
	{
		double num = Math.Clamp(pct, 0.0, 1.0);
		if (num < _lastPct || (num - _lastPct < 0.01 && num < 1.0))
		{
			return;
		}
		_lastPct = num;
		try
		{
			this.SaveProgress?.Invoke(num, text);
		}
		catch
		{
		}
	}

	public static double Headroom(int preRoll)
	{
		return Math.Clamp(1.02 + 2.0 / (double)Math.Max(1, preRoll), 1.05, 1.15);
	}

	public static double FpsFactor(int fps)
	{
		if (fps > 30)
		{
			if (fps > 48)
			{
				return 1.0;
			}
			return 0.8;
		}
		return 0.6;
	}

	public static double ResFactor(int outH, int srcH)
	{
		if (outH > 0 && srcH > 0 && outH < srcH)
		{
			return Math.Pow((double)outH / (double)srcH, 1.7);
		}
		return 1.0;
	}

	public static int EffectiveKbps(int mbMin, int fps, double resFactor)
	{
		return Math.Max(1000, (int)((double)mbMin * 8192.0 / 60.0 * FpsFactor(fps) * resFactor));
	}

	public static long RingBytes(int mbMin, int preRoll, int fps, double resFactor)
	{
		return (long)((double)EffectiveKbps(mbMin, fps, resFactor) * 125.0 * (double)(preRoll + 2) * Headroom(preRoll));
	}

	public static long RingBytesForSave(int mbMin, int preRoll, int fps, double resFactor, int postRollSec)
	{
		return (long)Math.Ceiling((double)EffectiveKbps(mbMin, fps, resFactor) * 125.0 * (double)(Math.Clamp(preRoll, 10, 600) + Math.Clamp(postRollSec, 0, 60) + 11 + 2) * Headroom(Math.Clamp(preRoll, 10, 600) + Math.Clamp(postRollSec, 0, 60)));
	}

	internal static bool CapacityMeetsWindow(long requiredBytes)
	{
		if (requiredBytes > 0)
		{
			return ReplayRingBuffer.CapacityFor(requiredBytes) >= requiredBytes;
		}
		return false;
	}

	internal static string UniqueClipStem(string directory, string baseName)
	{
		if (!Occupied(baseName))
		{
			return baseName;
		}
		for (int i = 2; i < int.MaxValue; i++)
		{
			string text = baseName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + i.ToString(CultureInfo.InvariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh();
			if (!Occupied(text))
			{
				return text;
			}
		}
		throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhW());
		bool Occupied(string stem)
		{
			if (File.Exists(Path.Combine(directory, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV())) || File.Exists(Path.Combine(directory, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ())) || File.Exists(Path.Combine(directory, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIz())))
			{
				return true;
			}
			string path = Path.Combine(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bVF());
			if (Directory.Exists(path))
			{
				if (!Directory.EnumerateFiles(path, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EiA(), SearchOption.TopDirectoryOnly).Any())
				{
					return Directory.EnumerateFiles(path, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eia(), SearchOption.TopDirectoryOnly).Any();
				}
				return true;
			}
			return false;
		}
	}

	internal static int GrabRate(int fps)
	{
		return RecorderService.GrabRate(fps);
	}

	internal static string GrabArgs(BufOptions opt, int grabRate)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGY());
		defaultInterpolatedStringHandler.AppendFormatted(opt.OutputIdx);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGy());
		defaultInterpolatedStringHandler.AppendFormatted(grabRate);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGZ());
		defaultInterpolatedStringHandler.AppendFormatted(opt.Cursor ? 1 : 0);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		Rectangle? region = opt.Region;
		if (region.HasValue)
		{
			Rectangle valueOrDefault = region.GetValueOrDefault();
			if (valueOrDefault.Width >= 2 && valueOrDefault.Height >= 2)
			{
				string text2 = text;
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGz());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Width & -2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Height & -2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgA());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.X);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ega());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Y);
				text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		return text;
	}

	internal static RingPlan RingArgs(BufOptions opt, int srcH, string aIn, string aGraph, string aMap, string aEnc, bool gated, string pipeName, bool omitTap = false)
	{
		int kbps = EffectiveKbps(opt.MbPerMin, opt.Fps, ResFactor(opt.ScaleH.GetValueOrDefault(), srcH));
		int grabRate = GrabRate(opt.Fps);
		string text = GrabArgs(opt, grabRate);
		if (opt.TrackSourceClock)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bve();
		}
		if (gated && !omitTap)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBf();
		}
		int? scaleH = opt.ScaleH;
		int? scaleH2 = ((scaleH.HasValue && scaleH.GetValueOrDefault() > 0 && opt.ScaleH < srcH) ? opt.ScaleH : null);
		string value = HwEncoder.VideoCapped(opt.Encoder, opt.Cq, kbps, HwEncoder.Effort.Balanced, lowLatency: true, live: true, opt.AdapterIdx) + (opt.LowRam ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + HwEncoder.LowRamFlags(opt.Encoder)) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string text2 = HwEncoder.FrameChain(opt.Encoder, scaleH2, opt.CaptureOnEncGpu, opt.AdapterIdx);
		bool flag = text2.Length == 0;
		if (flag)
		{
			text += _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsc();
		}
		string vGraph = ((text2.Length > 0) ? (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsd() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()) : (text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsD()));
		string devLabel;
		string value2 = HwEncoder.HwDeviceArgs(opt.Encoder, opt.AdapterIdx, flag, out devLabel);
		string[] obj = new string[5]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vf(),
			null,
			null,
			null,
			null
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 4);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendFormatted(aIn);
		defaultInterpolatedStringHandler.AppendFormatted(AudioCaptureService.FilterArgs(vGraph, aGraph, gated));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EgE());
		defaultInterpolatedStringHandler.AppendFormatted(aMap);
		obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BsF());
		defaultInterpolatedStringHandler.AppendFormatted(aEnc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsf());
		defaultInterpolatedStringHandler.AppendFormatted(opt.Fps * 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		obj[2] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[3] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehw();
		obj[4] = pipeName;
		return new RingPlan(string.Concat(obj), flag, grabRate, scaleH2, devLabel, kbps);
	}

	public static double EstimateRamMb(int mbPerMin, int preRollSec, int fps, double resFactor, int? postRollSec = null)
	{
		long num;
		if (postRollSec.HasValue)
		{
			int valueOrDefault = postRollSec.GetValueOrDefault();
			num = RingBytesForSave(mbPerMin, preRollSec, fps, resFactor, valueOrDefault);
		}
		else
		{
			num = RingBytes(mbPerMin, preRollSec, fps, resFactor);
		}
		return (double)num / 1048576.0;
	}

	public static int EngineMbFor(bool lowRam)
	{
		if (!lowRam)
		{
			return 350;
		}
		return 290;
	}

	public static double EstimateTotalMb(int mbPerMin, int preRollSec, int fps, double resFactor, bool lowRam, int? postRollSec = null)
	{
		return EstimateRamMb(mbPerMin, preRollSec, fps, resFactor, postRollSec) + (double)EngineMbFor(lowRam);
	}

	internal static bool RamGateBlocks(long capBytes, int engineMb, long availBytes)
	{
		if (availBytes > 0)
		{
			if (capBytes <= availBytes / 4)
			{
				return capBytes + (long)engineMb * 1024L * 1024 + 268435456 > availBytes;
			}
			return true;
		}
		return false;
	}

	public bool Start(string ffmpegExe, BufOptions opt, bool userInitiated = true)
	{
		if (Running)
		{
			return false;
		}
		if (userInitiated)
		{
			_userStopped = false;
			_retry = 0;
			_knownCauseRestarts = 0;
		}
		Recovering = false;
		GaveUp = false;
		_stopping = true;
		ReplayRingBuffer ring = _ring;
		_ring = null;
		Cleanup();
		_ring = ring;
		LastError = null;
		int num = Math.Clamp(opt.PreRollSec, 10, 600);
		int num2 = Math.Clamp(opt.MbPerMin, 30, 800);
		int num3 = Math.Clamp(opt.Fps, 15, 240);
		Rectangle? region = opt.Region;
		int num4;
		if (region.HasValue)
		{
			Rectangle valueOrDefault = region.GetValueOrDefault();
			if (valueOrDefault.Height >= 2)
			{
				num4 = valueOrDefault.Height;
				goto IL_00e3;
			}
		}
		num4 = Screen.PrimaryScreen?.Bounds.Height ?? 1440;
		goto IL_00e3;
		IL_00e3:
		int srcH = num4;
		double resFactor = ResFactor(opt.ScaleH.GetValueOrDefault(), srcH);
		long num5 = RingBytesForSave(num2, num, num3, resFactor, opt.PostRollSec);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!CapacityMeetsWindow(num5))
		{
			_ring?.Dispose();
			_ring = null;
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhX();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehx());
			defaultInterpolatedStringHandler.AppendFormatted(num5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhY());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			Notify();
			return false;
		}
		int num6 = EngineMbFor(opt.LowRam);
		long num7 = num5 + (long)num6 * 1024L * 1024;
		ReplayRingBuffer ring2 = _ring;
		if (ring2 != null && ring2.CapacityBytes != ReplayRingBuffer.CapacityFor(num5))
		{
			ring2.Dispose();
			_ring = null;
		}
		long num8 = AvailablePhysicalBytes();
		if (num8 > 0)
		{
			num8 += _ring?.CapacityBytes ?? 0;
		}
		if (RamGateBlocks(num5, num6, num8))
		{
			_ring?.Dispose();
			_ring = null;
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehy());
			defaultInterpolatedStringHandler.AppendFormatted(num7 >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uP());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EhZ());
			defaultInterpolatedStringHandler.AppendFormatted(num5 >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ehz());
			defaultInterpolatedStringHandler.AppendFormatted(num6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIA());
			defaultInterpolatedStringHandler.AppendFormatted(num8 >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DSY());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIa());
			defaultInterpolatedStringHandler.AppendFormatted(num7 >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIB());
			defaultInterpolatedStringHandler.AppendFormatted(num8 >> 20);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIb());
			LastError = defaultInterpolatedStringHandler.ToStringAndClear();
			Notify();
			return false;
		}
		_pipeName = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIC() + Environment.ProcessId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bsb() + ++_instance;
		try
		{
			_pipe = new NamedPipeServerStream(_pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 8388608, 8388608);
		}
		catch (Exception ex)
		{
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIc() + ex.GetType().Name;
			Notify();
			return false;
		}
		ReplayRingBuffer ring3 = _ring;
		if (ring3 != null)
		{
			ring3.BeginStream();
			if (ring3.HasContent)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(59, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EID());
				defaultInterpolatedStringHandler.AppendFormatted(ring3.HeldSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EId());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		else
		{
			_ring = new ReplayRingBuffer(ReplayRingBuffer.CapacityFor(num5));
			_ring.Dropped += OnRingDropped;
		}
		_ffmpegExe = ffmpegExe;
		_opt = opt with
		{
			PreRollSec = num,
			MbPerMin = num2,
			Fps = num3
		};
		_stopping = false;
		bool flag = false;
		bool flag2 = false;
		if (opt.SysAudio || opt.Mic)
		{
			_audio = new AudioCaptureService(StoreEdition.RuntimeName(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIE()) + _instance)
			{
				HoldForVideo = true
			};
			(flag, flag2) = _audio.Start(opt.SysAudio, opt.Mic, opt.MicDevId);
			if (!flag && !flag2)
			{
				_audio.Dispose();
				_audio = null;
			}
		}
		(string In, string Graph, string Map, string Enc) obj = _audio?.BuildArgs(flag, flag2, opt.SepTrack, opt.ACodec, opt.Abr) ?? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		string item = obj.In;
		string item2 = obj.Graph;
		string item3 = obj.Map;
		string item4 = obj.Enc;
		bool gated = _audio?.HoldForVideo ?? false;
		RingPlan ringPlan = RingArgs(_opt, srcH, item, item2, item3, item4, gated, _pipeName, TestOmitTap);
		_zeroCopy = ringPlan.ZeroCopy;
		string args = ringPlan.Args;
		if (!TestNoGateGuard)
		{
			_audio?.ArmGate(args);
		}
		_runner.Exited -= OnExited;
		_runner.Exited += OnExited;
		_runner.FirstVideoFrame -= OnFirstVideoFrame;
		_runner.FirstVideoFrame += OnFirstVideoFrame;
		_runner.CaptureEpochUtc -= OnCaptureEpoch;
		_runner.CaptureEpochUtc += OnCaptureEpoch;
		if (!_runner.Start(ffmpegExe, args, gpuBoost: true))
		{
			_runner.Exited -= OnExited;
			Cleanup();
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUb();
			Notify();
			return false;
		}
		_reader = new Thread(ReadLoop)
		{
			IsBackground = true,
			Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIe(),
			Priority = ThreadPriority.AboveNormal
		};
		_reader.Start();
		Running = true;
		_startedUtc = DateTime.UtcNow;
		HookSystemEvents();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 5);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIF());
		defaultInterpolatedStringHandler.AppendFormatted(num2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIf());
		defaultInterpolatedStringHandler.AppendFormatted(ringPlan.Kbps);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIG());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIg());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIH());
		defaultInterpolatedStringHandler.AppendFormatted(num5 / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIh());
		defaultInterpolatedStringHandler.AppendFormatted(_ring.Locked);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 6);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EII());
		defaultInterpolatedStringHandler.AppendFormatted(opt.Encoder);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIi());
		defaultInterpolatedStringHandler.AppendFormatted(_zeroCopy ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSa());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDU());
		defaultInterpolatedStringHandler.AppendFormatted(ringPlan.HwDev);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIJ());
		defaultInterpolatedStringHandler.AppendFormatted(opt.OutputIdx);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIj());
		defaultInterpolatedStringHandler.AppendFormatted(ringPlan.GrabRate);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIK());
		defaultInterpolatedStringHandler.AppendFormatted(num3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		int? scaleH = ringPlan.ScaleH;
		string text2;
		if (scaleH.HasValue)
		{
			int valueOrDefault2 = scaleH.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIL());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIk();
		}
		LogService.Info(text + text2);
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIl() + args);
		Notify();
		Task.Run(() => SweepPartFilesAsync(_ffmpegExe));
		return true;
	}

	public static Task<int> SweepPartFilesAsync(string ffmpegExe)
	{
		return SweepPartFilesAsync(ffmpegExe, RecorderService.HighlightDir);
	}

	internal static async Task<int> SweepPartFilesAsync(string ffmpegExe, string directory)
	{
		int fixedCount = 0;
		if (Interlocked.Exchange(ref _sweeping, 1) == 1)
		{
			return 0;
		}
		try
		{
			if (!Directory.Exists(directory))
			{
				return 0;
			}
			if (string.IsNullOrEmpty(ffmpegExe) || !File.Exists(ffmpegExe))
			{
				return 0;
			}
			string[] array = Directory.EnumerateFiles(directory, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvx()).ToArray();
			string[] array2 = array;
			foreach (string part in array2)
			{
				try
				{
					FileInfo fileInfo = new FileInfo(part);
					if ((DateTime.UtcNow - fileInfo.LastWriteTimeUtc).TotalSeconds < 15.0 || !WebcamDevices.FileHasMediaData(part))
					{
						continue;
					}
					string final = part.Substring(0, part.Length - _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ().Length) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV();
					if (File.Exists(final))
					{
						if (CopyContainsMedia(new string[1] { part }, final))
						{
							try
							{
								File.Delete(part);
							}
							catch
							{
							}
						}
						else
						{
							LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glf() + Path.GetFileName(final) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlG());
						}
						continue;
					}
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
					defaultInterpolatedStringHandler.AppendFormatted(part);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHE());
					defaultInterpolatedStringHandler.AppendFormatted(final);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
					int num = await FfmpegRunner.RunAsync(ffmpegExe, defaultInterpolatedStringHandler.ToStringAndClear()).ConfigureAwait(continueOnCapturedContext: false);
					if (num == 0 && CopyContainsMedia(new string[1] { part }, final))
					{
						try
						{
							File.Delete(part);
						}
						catch
						{
						}
						fixedCount++;
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glg() + Path.GetFileName(final) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlH());
						continue;
					}
					try
					{
						if (File.Exists(final))
						{
							File.Delete(final);
						}
					}
					catch
					{
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(56, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glh());
					defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(part));
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlI());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gli());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				catch (Exception ex)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlJ());
					defaultInterpolatedStringHandler2.AppendFormatted(Path.GetFileName(part));
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
			}
		}
		catch
		{
		}
		finally
		{
			Interlocked.Exchange(ref _sweeping, 0);
		}
		return fixedCount;
	}

	private void ReadLoop()
	{
		NamedPipeServerStream pipe = _pipe;
		ReplayRingBuffer ring = _ring;
		if (pipe == null || ring == null)
		{
			return;
		}
		try
		{
			pipe.WaitForConnection();
		}
		catch
		{
			return;
		}
		byte[] array = new byte[262144];
		try
		{
			while (!_stopping)
			{
				int num = pipe.Read(array, 0, array.Length);
				if (num > 0)
				{
					ring.Append(array, 0, num);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			if (!_stopping)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIM() + ex.GetType().Name);
			}
		}
		ring.EndStream();
	}

	private void OnFirstVideoFrame()
	{
		_audio?.ReleaseForVideo();
	}

	private void OnCaptureEpoch(DateTime utc)
	{
		_ring?.SetCaptureEpochUtc(utc);
	}

	private void OnExited(int code)
	{
		if (_stopping)
		{
			return;
		}
		bool flag = (DateTime.UtcNow - _startedUtc).TotalSeconds >= 30.0;
		string errTail = _runner.ErrTail;
		string level = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIm());
		defaultInterpolatedStringHandler.AppendFormatted(code);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIN());
		defaultInterpolatedStringHandler.AppendFormatted((DateTime.UtcNow - _startedUtc).TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		LogService.Block(level, defaultInterpolatedStringHandler.ToStringAndClear(), new string[1] { errTail }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
		if (HeldSeconds >= 1.0)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(58, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIn());
			defaultInterpolatedStringHandler.AppendFormatted(HeldSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIO());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		Running = false;
		int adapterIdx = _opt?.AdapterIdx ?? 0;
		BufOptions opt = _opt;
		bool flag2 = (object)opt != null && HwEncoder.Of(opt.Encoder) == HwEncoder.Backend.Amf && !flag;
		if (_zeroCopy && (HwEncoder.EncoderOpenFailed(errTail) || flag2) && !HwEncoder.ZeroCopyDenied(adapterIdx))
		{
			HwEncoder.DenyZeroCopy(adapterIdx);
			ScheduleRestart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIo(), 800);
			Notify();
			return;
		}
		if (flag)
		{
			_retry = 0;
		}
		string text = RecorderService.CaptureLossCause(errTail);
		if (text != null && _knownCauseRestarts < 40)
		{
			_knownCauseRestarts++;
			if (_knownCauseRestarts == 1 || _knownCauseRestarts % 10 == 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(99, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIP());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIp());
				defaultInterpolatedStringHandler.AppendFormatted(_knownCauseRestarts);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aez());
				defaultInterpolatedStringHandler.AppendFormatted(40);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			ScheduleRestart(text, 1200);
			Notify();
		}
		else
		{
			ScheduleRestart(text ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIQ());
			Notify();
		}
	}

	private void OnRingDropped(ReplayRingBuffer.RingDrop d)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIq();
		string text2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!d.SizeChanged)
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIR();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIr());
			defaultInterpolatedStringHandler.AppendFormatted(d.OldW);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(d.OldH);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
			defaultInterpolatedStringHandler.AppendFormatted(d.NewW);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			defaultInterpolatedStringHandler.AppendFormatted(d.NewH);
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
		defaultInterpolatedStringHandler.AppendFormatted(d.LostSec, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIS());
		LogService.Warn(text + text2 + defaultInterpolatedStringHandler.ToStringAndClear());
		if (d.SizeChanged)
		{
			ResetNotice = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIs();
			Notify();
		}
	}

	private bool ClipWasSilent(BufOptions opt, DateTime clipEndUtc, double span)
	{
		if (!opt.SysAudio && !opt.Mic)
		{
			return false;
		}
		AudioCaptureService audio = _audio;
		if (audio == null)
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		double num = audio.SecondsSinceSignal();
		if (_prevSignalTicks > 0)
		{
			num = Math.Min(num, (double)(utcNow.Ticks - _prevSignalTicks) / 10000000.0);
		}
		return SilentWindow(num, utcNow, clipEndUtc, span);
	}

	internal static bool SilentWindow(double quietForSec, DateTime nowUtc, DateTime clipEndUtc, double spanSec)
	{
		return quietForSec >= (nowUtc - clipEndUtc.AddSeconds(0.0 - spanSec)).TotalSeconds;
	}

	private void ScheduleRestart(string why, int? delayMs = null)
	{
		if (_userStopped)
		{
			Recovering = false;
			return;
		}
		if (!delayMs.HasValue && _retry >= RetryDelaysMs.Length)
		{
			Recovering = false;
			LastError = why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIT();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIt() + _retry + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIU());
			_userStopped = true;
			GaveUp = true;
			UnhookSystemEvents();
			Notify();
			return;
		}
		int num = delayMs ?? RetryDelaysMs[_retry++];
		Recovering = true;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIu());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Max(1, num / 1000));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIV());
		LastError = defaultInterpolatedStringHandler.ToStringAndClear();
		_retryCts?.Cancel();
		_retryCts = new CancellationTokenSource();
		CancellationToken token = _retryCts.Token;
		Task.Delay(num, token).ContinueWith(delegate(Task t)
		{
			if (t.IsCanceled || _userStopped)
			{
				return;
			}
			try
			{
				this.RestartRequested?.Invoke();
			}
			catch
			{
			}
		}, TaskScheduler.Default);
	}

	public bool Restart()
	{
		if (_userStopped || Running)
		{
			return false;
		}
		BufOptions bufOptions = null;
		try
		{
			bufOptions = OptionsProvider?.Invoke();
		}
		catch
		{
		}
		BufOptions bufOptions2 = bufOptions ?? _opt;
		if ((object)bufOptions2 == null || string.IsNullOrEmpty(_ffmpegExe))
		{
			return false;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIv() + _retry + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		bool num = Start(_ffmpegExe, bufOptions2, userInitiated: false);
		if (!num)
		{
			ScheduleRestart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIW());
		}
		return num;
	}

	public async Task StopAsync()
	{
		_userStopped = true;
		Recovering = false;
		GaveUp = false;
		ResetNotice = null;
		_retryCts?.Cancel();
		UnhookSystemEvents();
		if (!Running && _pipe == null)
		{
			Cleanup();
			Notify();
			return;
		}
		_stopping = true;
		_runner.Exited -= OnExited;
		await _runner.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
		Cleanup();
		Running = false;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlF());
		Notify();
	}

	public async Task PauseForRecordingAsync()
	{
		if (Running)
		{
			_stopping = true;
			_runner.Exited -= OnExited;
			_retryCts?.Cancel();
			await _runner.StopAsync().ConfigureAwait(continueOnCapturedContext: false);
			Cleanup();
			Running = false;
			Recovering = true;
			LastError = null;
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLU());
			Notify();
		}
	}

	private void HookSystemEvents()
	{
		if (_sysEventsHooked)
		{
			return;
		}
		try
		{
			SystemEvents.PowerModeChanged += OnPowerModeChanged;
			SystemEvents.DisplaySettingsChanged += OnDisplayChanged;
			_sysEventsHooked = true;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIw() + ex.GetType().Name);
		}
	}

	private void UnhookSystemEvents()
	{
		if (_sysEventsHooked)
		{
			try
			{
				SystemEvents.PowerModeChanged -= OnPowerModeChanged;
				SystemEvents.DisplaySettingsChanged -= OnDisplayChanged;
			}
			catch
			{
			}
			_sysEventsHooked = false;
		}
	}

	private void OnPowerModeChanged(object? s, PowerModeChangedEventArgs e)
	{
		if (_userStopped)
		{
			return;
		}
		if (e.Mode == PowerModes.Suspend)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIX());
			_stopping = true;
			_runner.Exited -= OnExited;
			try
			{
				_runner.StopAsync().Wait(3000);
			}
			catch
			{
			}
			Cleanup();
			Running = false;
			Recovering = true;
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIx();
			Notify();
		}
		else if (e.Mode == PowerModes.Resume)
		{
			_retry = 0;
			ScheduleRestart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIY(), 4000);
			Notify();
		}
	}

	private void OnDisplayChanged(object? s, EventArgs e)
	{
		if (!_userStopped && Running)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIy());
		}
	}

	private void Cleanup()
	{
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		_pipe = null;
		try
		{
			_reader?.Join(1500);
		}
		catch
		{
		}
		_reader = null;
		AudioCaptureService audio = _audio;
		if (audio != null)
		{
			double num = audio.SecondsSinceSignal();
			if (!double.IsInfinity(num))
			{
				_prevSignalTicks = Math.Max(_prevSignalTicks, DateTime.UtcNow.Ticks - (long)(num * 10000000.0));
			}
			audio.Dispose();
		}
		_audio = null;
		_ring?.Dispose();
		_ring = null;
	}

	public async Task<string?> SaveAsync()
	{
		BufOptions opt = _opt;
		ReplayRingBuffer ring = _ring;
		if (!CanSave || ring == null || (object)opt == null)
		{
			return null;
		}
		DateTime pressUtc = DateTime.UtcNow;
		_lastPct = -1.0;
		Saving = true;
		LastError = null;
		LastClipSilent = false;
		LastClipTimeline = Array.Empty<WebcamDevices.Segment>();
		Notify();
		try
		{
			int post = Math.Clamp(opt.PostRollSec, 0, 60);
			double waitEst = (double)post + 3.0 + (double)((!Running) ? 2 : 0);
			Report(0.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UU());
			DateTime reviveBy = pressUtc.AddSeconds(6.0);
			while (!Running && Recovering && !_userStopped && _ring == ring && DateTime.UtcNow < reviveBy)
			{
				WaitReport();
				await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
			}
			long wantThru = pressUtc.AddSeconds(post).Ticks;
			DateTime postEnd = pressUtc.AddSeconds(post);
			DateTime deadline = ((DateTime.UtcNow > postEnd) ? DateTime.UtcNow : postEnd).AddSeconds(5.0);
			while (Running && _ring == ring)
			{
				DateTime utcNow = DateTime.UtcNow;
				if ((utcNow >= postEnd && ring.CompleteThroughTicks >= wantThru) || utcNow >= deadline)
				{
					break;
				}
				WaitReport();
				await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
			}
			Report(0.55, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UU());
			if (!RecorderService.EnsureOutputDirUsable())
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLu();
				return null;
			}
			try
			{
				if (new DriveInfo(Path.GetPathRoot(RecorderService.OutputDir)).AvailableFreeSpace < (long)ring.CapacityBytes + 268435456L)
				{
					LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UY();
					return null;
				}
			}
			catch
			{
			}
			string text = UniqueClipStem(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKD() + DateTime.Now.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EGf(), CultureInfo.InvariantCulture));
			string part = Path.Combine(RecorderService.HighlightDir, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ());
			string final = Path.Combine(RecorderService.HighlightDir, text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
			string stem = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLV() + DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLv(), CultureInfo.InvariantCulture);
			double span = (double)opt.PreRollSec + Math.Clamp((DateTime.UtcNow - pressUtc).TotalSeconds, 0.0, 120.0);
			DateTime clipEndUtc = DateTime.UtcNow;
			List<string> raws = new List<string>();
			IReadOnlyList<WebcamDevices.Segment> clipTimeline;
			List<long> sizes = ring.WritePiecesTimed(span, delegate(int k)
			{
				string text5;
				if (k != 0)
				{
					string path = JoinWorkDir();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(10, 2);
					defaultInterpolatedStringHandler3.AppendFormatted(stem);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
					defaultInterpolatedStringHandler3.AppendFormatted(k);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ());
					text5 = Path.Combine(path, defaultInterpolatedStringHandler3.ToStringAndClear());
				}
				else
				{
					text5 = part;
				}
				string text6 = text5;
				raws.Add(text6);
				return new FileStream(text6, FileMode.Create, FileAccess.Write, FileShare.None, 1048576);
			}, out clipTimeline, delegate(double f)
			{
				Report(0.55 + f * 0.25, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UV());
			});
			long written = sizes.Sum();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			if (!SnapshotMayContainMedia(raws))
			{
				foreach (string item in raws)
				{
					try
					{
						File.Delete(item);
					}
					catch
					{
					}
				}
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLW();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(87, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLw());
				defaultInterpolatedStringHandler.AppendFormatted(HeldSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIg());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VC());
				defaultInterpolatedStringHandler.AppendFormatted(_runner.LastFps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler.AppendFormatted(opt.Fps);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLX());
				defaultInterpolatedStringHandler.AppendFormatted(Running);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			LastClipTimeline = clipTimeline;
			try
			{
				this.ClipCaptured?.Invoke(final, clipTimeline);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLx() + ex.GetType().Name);
			}
			string joinNote = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
			string remuxSource = part;
			Report(0.8, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UW());
			if (raws.Count > 1)
			{
				var (flag, value) = await JoinPiecesAsync(_ffmpegExe, raws, final, JoinWorkDir(), stem, delegate(double f)
				{
					Report(0.8 + f * 0.19999999999999996, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UW());
				}).ConfigureAwait(continueOnCapturedContext: false);
				if (flag)
				{
					foreach (string item2 in raws)
					{
						try
						{
							File.Delete(item2);
						}
						catch
						{
						}
					}
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLY());
					defaultInterpolatedStringHandler.AppendFormatted(raws.Count);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLy());
					return Saved(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLZ());
				defaultInterpolatedStringHandler.AppendFormatted(raws.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLz());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlA());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				List<string> list = raws;
				remuxSource = list[list.Count - 1];
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gla());
				defaultInterpolatedStringHandler.AppendFormatted(raws.Count);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlB());
				joinNote = defaultInterpolatedStringHandler.ToStringAndClear();
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glb();
				ReplayBufferService replayBufferService = this;
				WebcamDevices.Segment[] array;
				if (clipTimeline.Count != raws.Count)
				{
					array = Array.Empty<WebcamDevices.Segment>();
				}
				else
				{
					array = new WebcamDevices.Segment[1];
					WebcamDevices.Segment[] array2 = array;
					IReadOnlyList<WebcamDevices.Segment> readOnlyList = clipTimeline;
					array2[0] = readOnlyList[readOnlyList.Count - 1];
				}
				replayBufferService.LastClipTimeline = array;
				written = sizes[sizes.Count - 1];
				if (LastClipTimeline.Count == 1)
				{
					span = LastClipTimeline[0].Sec;
					clipEndUtc = LastClipTimeline[0].T0Utc.AddSeconds(span);
				}
			}
			if (await FinalizePieceAsync(_ffmpegExe, remuxSource, raws, final, 60000, delegate(double t)
			{
				Report(0.8 + Math.Clamp(t / Math.Max(1.0, span), 0.0, 1.0) * 0.19999999999999996, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UW());
			}).ConfigureAwait(continueOnCapturedContext: false))
			{
				return Saved(joinNote);
			}
			LastFile = remuxSource;
			LastError = ((raws.Count > 1) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Glc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlC());
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlD());
			defaultInterpolatedStringHandler.AppendFormatted(raws.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gld());
			defaultInterpolatedStringHandler.AppendFormatted(remuxSource);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return remuxSource;
			string Saved(string note)
			{
				LastFile = final;
				ResetNotice = null;
				LastClipSilent = ClipWasSilent(opt, clipEndUtc, span);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(33, 5);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLP());
				defaultInterpolatedStringHandler2.AppendFormatted(Path.GetFileName(final));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
				defaultInterpolatedStringHandler2.AppendFormatted(written / 1048576);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
				defaultInterpolatedStringHandler2.AppendFormatted(note);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpI());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VC());
				defaultInterpolatedStringHandler2.AppendFormatted(_runner.LastFps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
				defaultInterpolatedStringHandler2.AppendFormatted(opt.Fps);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN());
				string text2 = defaultInterpolatedStringHandler2.ToStringAndClear();
				string text3;
				if (!LastClipSilent)
				{
					text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				}
				else
				{
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(61, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLp());
					defaultInterpolatedStringHandler2.AppendFormatted(span, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLQ());
					string text4 = defaultInterpolatedStringHandler2.ToStringAndClear();
					AudioCaptureService audio = _audio;
					text3 = text4 + ((audio != null && audio.LoopbackDown) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLK() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLq());
				}
				LogService.Info(text2 + text3);
				return final;
			}
			void WaitReport()
			{
				Report(Math.Min(0.53, (DateTime.UtcNow - pressUtc).TotalSeconds / Math.Max(0.5, waitEst) * 0.55), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UU());
			}
		}
		catch (Exception ex2)
		{
			LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GlE() + ex2.GetType().Name;
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gle(), ex2);
			return null;
		}
		finally
		{
			Saving = false;
			Notify();
		}
	}

	internal static bool SnapshotMayContainMedia(IReadOnlyList<string> raws)
	{
		foreach (string raw in raws)
		{
			try
			{
				using FileStream s = new FileStream(raw, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				if (WebcamDevices.HasMediaData(s))
				{
					return true;
				}
			}
			catch (IOException)
			{
				return true;
			}
			catch (UnauthorizedAccessException)
			{
				return true;
			}
		}
		return false;
	}

	internal static async Task<bool> FinalizePieceAsync(string ffmpeg, string source, IReadOnlyList<string> raws, string final, int timeoutMs, Action<double>? onTime = null)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(83, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLR());
		defaultInterpolatedStringHandler.AppendFormatted(source);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHE());
		defaultInterpolatedStringHandler.AppendFormatted(final);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		if (await FfmpegRunner.RunAsync(ffmpeg, defaultInterpolatedStringHandler.ToStringAndClear(), timeoutMs, onTime).ConfigureAwait(continueOnCapturedContext: false) == 0 && CopyContainsMedia(new string[1] { source }, final))
		{
			foreach (string raw in raws)
			{
				try
				{
					File.Delete(raw);
				}
				catch
				{
				}
			}
			return true;
		}
		try
		{
			if (File.Exists(final))
			{
				File.Delete(final);
			}
		}
		catch
		{
		}
		return false;
	}

	private static string JoinWorkDir()
	{
		string text = Path.Combine(RecorderService.HighlightDir, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EIZ());
		if (!Directory.Exists(text))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
			try
			{
				directoryInfo.Attributes |= FileAttributes.Hidden;
			}
			catch
			{
			}
		}
		return text;
	}

	internal static async Task<(bool Ok, string Why)> JoinPiecesAsync(string ffmpeg, IReadOnlyList<string> raws, string final, string workDir, string stem, Action<double>? progress = null)
	{
		List<string> made = new List<string>();
		string list = Path.Combine(workDir, stem + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bmg());
		try
		{
			try
			{
				foreach (string item in Directory.EnumerateFiles(workDir))
				{
					if (!item.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgQ(), StringComparison.OrdinalIgnoreCase) && (DateTime.UtcNow - File.GetLastWriteTimeUtc(item)).TotalMinutes > 10.0)
					{
						File.Delete(item);
					}
				}
			}
			catch
			{
			}
			long total = 0L;
			foreach (string raw in raws)
			{
				try
				{
					total += new FileInfo(raw).Length;
				}
				catch
				{
				}
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			for (int i = 0; i < raws.Count; i++)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendFormatted(stem);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw());
				defaultInterpolatedStringHandler.AppendFormatted(i);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BrV());
				string fixedPath = Path.Combine(workDir, defaultInterpolatedStringHandler.ToStringAndClear());
				long bytes = 0L;
				try
				{
					bytes = new FileInfo(raws[i]).Length;
				}
				catch
				{
				}
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bvr());
				defaultInterpolatedStringHandler.AppendFormatted(raws[i]);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cgG());
				defaultInterpolatedStringHandler.AppendFormatted(fixedPath);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				int num = await FfmpegRunner.RunAsync(ffmpeg, defaultInterpolatedStringHandler.ToStringAndClear(), RecorderService.FinalizeTimeoutMs(bytes)).ConfigureAwait(continueOnCapturedContext: false);
				if (num != 0 || !CopyContainsMedia(new string[1] { raws[i] }, fixedPath))
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLr());
					defaultInterpolatedStringHandler.AppendFormatted(i + 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLS());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLs());
					return (Ok: false, Why: defaultInterpolatedStringHandler.ToStringAndClear());
				}
				made.Add(fixedPath);
				progress?.Invoke((double)(i + 1) / (double)raws.Count * 0.5);
			}
			File.WriteAllLines(list, made.Select((string m) => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQf() + Path.GetFileName(m) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()));
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(86, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLT());
			defaultInterpolatedStringHandler.AppendFormatted(list);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EHE());
			defaultInterpolatedStringHandler.AppendFormatted(final);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
			int num2 = await FfmpegRunner.RunAsync(ffmpeg, defaultInterpolatedStringHandler.ToStringAndClear(), RecorderService.FinalizeTimeoutMs(total)).ConfigureAwait(continueOnCapturedContext: false);
			progress?.Invoke(1.0);
			if (num2 == 0 && CopyContainsMedia(raws, final))
			{
				return (Ok: true, Why: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			}
			try
			{
				if (File.Exists(final))
				{
					File.Delete(final);
				}
			}
			catch
			{
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLt());
			defaultInterpolatedStringHandler.AppendFormatted(num2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLs());
			return (Ok: false, Why: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			return (Ok: false, Why: ex.GetType().Name);
		}
		finally
		{
			foreach (string item2 in made)
			{
				try
				{
					File.Delete(item2);
				}
				catch
				{
				}
			}
			try
			{
				File.Delete(list);
			}
			catch
			{
			}
		}
	}

	private static bool CopyContainsMedia(IReadOnlyList<string> sources, string output)
	{
		if (!WebcamDevices.FileHasMediaData(output))
		{
			return false;
		}
		long num = 0L;
		foreach (string source in sources)
		{
			long num2 = MediaDataBytes(source);
			if (num2 <= 0)
			{
				return false;
			}
			num += num2;
		}
		long num3 = MediaDataBytes(output);
		if (num > 0)
		{
			return (double)num3 >= (double)num * 0.9;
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
			long length;
			ulong num3;
			for (length = fileStream.Length; num + 8 <= length; num += (long)num3)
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
				if (num3 < (ulong)num4 || num3 > (ulong)(length - num))
				{
					return -1L;
				}
				if (span[4] == 109 && span[5] == 100 && span[6] == 97 && span[7] == 116)
				{
					num2 += (long)num3 - (long)num4;
				}
			}
			return (num == length) ? num2 : (-1);
		}
		catch
		{
			return -1L;
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buf);

	public static long AvailablePhysicalBytes()
	{
		try
		{
			MEMORYSTATUSEX mEMORYSTATUSEX = default(MEMORYSTATUSEX);
			mEMORYSTATUSEX.dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();
			MEMORYSTATUSEX buf = mEMORYSTATUSEX;
			return (long)(GlobalMemoryStatusEx(ref buf) ? buf.ullAvailPhys : 0);
		}
		catch
		{
			return 0L;
		}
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

	internal void TestKillEngine()
	{
		try
		{
			_runner.Proc?.Kill();
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		_userStopped = true;
		_stopping = true;
		_retryCts?.Cancel();
		UnhookSystemEvents();
		_runner.Dispose();
		Cleanup();
	}
}
