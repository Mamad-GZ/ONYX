using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AudioCaptureService : IDisposable
{
	internal sealed class Source : IDisposable
	{
		public required NamedPipeServerStream Pipe;

		public required bool IsLoopback;

		public required string Label;

		public string? WantedDeviceId;

		public readonly object Gate = new object();

		public IWaveIn? Capture;

		public BufferedWaveProvider? Buffer;

		public AudioLatencySampleProvider? Sampler;

		public readonly AudioGapSmoother GapSmoother = new AudioGapSmoother(2);

		public int LastReadSamples;

		public bool UnderrunRefill;

		public long UnderrunEvents;

		public long UnderrunFrames;

		public long NextUnderrunLogTicks;

		public string BoundDeviceId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public long WrittenFrames;

		public MicLeveler? Leveler;

		public volatile int Generation;

		public int Binds;

		public long LastSignalTicks;

		public volatile bool RefillCushion;

		public volatile bool NeedsRebind;

		public int RebindFails;

		public long NextRebindTicks;

		public double MinBackSec = double.PositiveInfinity;

		public long TrimWinTicks;

		public void DropCapture()
		{
			IWaveIn capture;
			lock (Gate)
			{
				capture = Capture;
				Capture = null;
				Sampler = null;
				Buffer = null;
				Generation++;
			}
			if (capture == null)
			{
				return;
			}
			try
			{
				capture.StopRecording();
			}
			catch
			{
			}
			try
			{
				capture.Dispose();
			}
			catch
			{
			}
		}

		public void Dispose()
		{
			DropCapture();
			try
			{
				Pipe.Dispose();
			}
			catch
			{
			}
		}
	}

	private sealed class LoopbackCapture : WasapiCapture
	{
		public LoopbackCapture(MMDevice dev)
			: base(dev, useEventSync: true, 100)
		{
		}

		protected override AudioClientStreamFlags GetAudioClientStreamFlags()
		{
			return AudioClientStreamFlags.Loopback;
		}
	}

	internal static class Mix
	{
		public static volatile float SysGain = 1f;

		public static volatile float MicGain = 1f;

		public static volatile bool MicGate = true;

		public static volatile bool MicAutoLevel = true;
	}

	private sealed class DownmixToStereoSampleProvider : ISampleProvider
	{
		private enum Pos
		{
			FL,
			FR,
			FC,
			LFE,
			BL,
			BR,
			SL,
			SR,
			BC,
			None
		}

		private const float S = 0.70710677f;

		private readonly ISampleProvider _src;

		private readonly int _inCh;

		private readonly float[] _gl;

		private readonly float[] _gr;

		private float[] _buf = Array.Empty<float>();

		private int _carry;

		public WaveFormat WaveFormat { get; }

		public DownmixToStereoSampleProvider(ISampleProvider src)
		{
			_src = src;
			_inCh = src.WaveFormat.Channels;
			WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(src.WaveFormat.SampleRate, 2);
			_gl = new float[_inCh];
			_gr = new float[_inCh];
			Pos[] array = LayoutOf(_inCh);
			for (int i = 0; i < _inCh; i++)
			{
				switch ((i < array.Length) ? array[i] : Pos.None)
				{
				case Pos.FL:
					_gl[i] = 1f;
					break;
				case Pos.FR:
					_gr[i] = 1f;
					break;
				case Pos.FC:
					_gl[i] = 0.70710677f;
					_gr[i] = 0.70710677f;
					break;
				case Pos.BL:
				case Pos.SL:
					_gl[i] = 0.70710677f;
					break;
				case Pos.BR:
				case Pos.SR:
					_gr[i] = 0.70710677f;
					break;
				case Pos.BC:
					_gl[i] = 0.5f;
					_gr[i] = 0.5f;
					break;
				}
			}
		}

		private static Pos[] LayoutOf(int n)
		{
			return n switch
			{
				3 => new Pos[3]
				{
					Pos.FL,
					Pos.FR,
					Pos.LFE
				}, 
				4 => new Pos[4]
				{
					Pos.FL,
					Pos.FR,
					Pos.BL,
					Pos.BR
				}, 
				5 => new Pos[5]
				{
					Pos.FL,
					Pos.FR,
					Pos.FC,
					Pos.BL,
					Pos.BR
				}, 
				6 => new Pos[6]
				{
					Pos.FL,
					Pos.FR,
					Pos.FC,
					Pos.LFE,
					Pos.BL,
					Pos.BR
				}, 
				7 => new Pos[7]
				{
					Pos.FL,
					Pos.FR,
					Pos.FC,
					Pos.LFE,
					Pos.BC,
					Pos.SL,
					Pos.SR
				}, 
				8 => new Pos[8]
				{
					Pos.FL,
					Pos.FR,
					Pos.FC,
					Pos.LFE,
					Pos.BL,
					Pos.BR,
					Pos.SL,
					Pos.SR
				}, 
				_ => new Pos[2]
				{
					Pos.FL,
					Pos.FR
				}, 
			};
		}

		public int Read(float[] buffer, int offset, int count)
		{
			int num = count / 2;
			if (num == 0)
			{
				return 0;
			}
			int num2 = num * _inCh;
			if (_buf.Length < num2)
			{
				Array.Resize(ref _buf, num2);
			}
			int num3 = _carry + _src.Read(_buf, _carry, num2 - _carry);
			int num4 = num3 / _inCh;
			int num5 = num4 * _inCh;
			_carry = num3 - num5;
			if (_carry > 0)
			{
				Array.Copy(_buf, num5, _buf, 0, _carry);
			}
			int num6 = offset;
			int num7 = 0;
			int num8 = 0;
			while (num7 < num4)
			{
				float num9 = 0f;
				float num10 = 0f;
				for (int i = 0; i < _inCh; i++)
				{
					float num11 = _buf[num8 + i];
					num9 += num11 * _gl[i];
					num10 += num11 * _gr[i];
				}
				buffer[num6++] = Math.Clamp(num9, -1f, 1f);
				buffer[num6++] = Math.Clamp(num10, -1f, 1f);
				num7++;
				num8 += _inCh;
			}
			return num4 * 2;
		}
	}

	private readonly string _prefix;

	private const int Rate = 48000;

	private const int Chans = 2;

	private const int TickMs = 20;

	private const double MaxBurstSec = 0.25;

	private const double TrimTargetSec = 0.04;

	private const double TrimWindowSec = 10.0;

	private const double TrimStepSec = 0.01;

	private const double TrimJumpSec = 0.5;

	private const double BufferCapSec = 4.0;

	private DateTime _captureStartUtc;

	private readonly List<Source> _sources = new List<Source>();

	private Thread? _pump;

	private Thread? _supervisor;

	private readonly ManualResetEventSlim _stop = new ManualResetEventSlim(initialState: false);

	private volatile bool _running;

	private const int CaptureBufferMs = 30;

	private const int LoopbackBufferMs = 100;

	private const int VideoGateTimeoutMs = 3000;

	private readonly ManualResetEventSlim _videoGo = new ManualResetEventSlim(initialState: false);

	internal const string FirstFrameTap = ",metadata=add:key=onyx:value=1,metadata=print:file=-:direct=1:enable='lt(n,1)'";

	public string SysPipeName => _prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRG();

	public string MicPipeName => _prefix + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRg();

	public DateTime? PipeConnectedUtc { get; private set; }

	public bool LoopbackDown
	{
		get
		{
			foreach (Source source in _sources)
			{
				if (source.IsLoopback)
				{
					lock (source.Gate)
					{
						return source.Sampler == null;
					}
				}
			}
			return false;
		}
	}

	public (string Endpoint, int Binds) LoopbackBinding
	{
		get
		{
			foreach (Source source in _sources)
			{
				if (source.IsLoopback)
				{
					lock (source.Gate)
					{
						return (Endpoint: (source.Sampler == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr() : ShortId(source.BoundDeviceId), Binds: source.Binds);
					}
				}
			}
			return (Endpoint: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr(), Binds: 0);
		}
	}

	public bool HoldForVideo { get; set; }

	public AudioCaptureService(string pipePrefix = "onyx_rec")
	{
		_prefix = pipePrefix;
	}

	public static string DefaultMicName()
	{
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			using MMDevice mMDevice = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
			return mMDevice.FriendlyName;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BGr();
		}
	}

	public static (string Id, string Name)[] ListMics()
	{
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			return (from d in mMDeviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
				select (ID: d.ID, FriendlyName: d.FriendlyName)).Take(32).ToArray();
		}
		catch
		{
			return Array.Empty<(string, string)>();
		}
	}

	public static (string Id, bool Missing) ResolveMic((string Id, string Name)[] mics, string savedId, string savedName)
	{
		if (string.IsNullOrEmpty(savedId))
		{
			return (Id: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Missing: false);
		}
		(string, string)[] array = mics;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Item1 == savedId)
			{
				return (Id: savedId, Missing: false);
			}
		}
		if (!string.IsNullOrEmpty(savedName))
		{
			string text = null;
			array = mics;
			for (int j = 0; j < array.Length; j++)
			{
				(string, string) tuple = array[j];
				if (string.Equals(tuple.Item2, savedName, StringComparison.Ordinal))
				{
					if (text != null)
					{
						text = null;
						break;
					}
					(text, _) = tuple;
				}
			}
			if (text != null)
			{
				return (Id: text, Missing: false);
			}
		}
		return (Id: savedId, Missing: true);
	}

	private static string ShortId(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			return id.Substring(Math.Max(0, id.Length - 13)).Trim('}');
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj();
	}

	private static string DefaultRenderId()
	{
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			using MMDevice mMDevice = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console);
			return mMDevice.ID;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
	}

	private static (IWaveIn Cap, string Id) MakeLoopback()
	{
		MMDeviceEnumerator mMDeviceEnumerator = null;
		try
		{
			mMDeviceEnumerator = new MMDeviceEnumerator();
			MMDevice defaultAudioEndpoint = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console);
			return (Cap: new LoopbackCapture(defaultAudioEndpoint), Id: defaultAudioEndpoint.ID);
		}
		finally
		{
			try
			{
				mMDeviceEnumerator?.Dispose();
			}
			catch
			{
			}
		}
	}

	private static (IWaveIn Cap, string Id) MakeMic(string? micId)
	{
		if (!string.IsNullOrEmpty(micId))
		{
			MMDeviceEnumerator mMDeviceEnumerator = null;
			try
			{
				mMDeviceEnumerator = new MMDeviceEnumerator();
				MMDevice device = mMDeviceEnumerator.GetDevice(micId);
				if (device.State != DeviceState.Active)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRH());
					defaultInterpolatedStringHandler.AppendFormatted(device.State);
					throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				return (Cap: new WasapiCapture(device, useEventSync: false, 30), Id: device.ID);
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(72, 4);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRh());
				defaultInterpolatedStringHandler2.AppendFormatted(ShortId(micId));
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRI());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRi());
				defaultInterpolatedStringHandler2.AppendFormatted(DefaultMicName());
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			finally
			{
				try
				{
					mMDeviceEnumerator?.Dispose();
				}
				catch
				{
				}
			}
		}
		MMDeviceEnumerator mMDeviceEnumerator2 = null;
		try
		{
			mMDeviceEnumerator2 = new MMDeviceEnumerator();
			MMDevice defaultAudioEndpoint = mMDeviceEnumerator2.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
			return (Cap: new WasapiCapture(defaultAudioEndpoint, useEventSync: false, 30), Id: defaultAudioEndpoint.ID);
		}
		catch
		{
			return (Cap: new WasapiCapture(), Id: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		finally
		{
			try
			{
				mMDeviceEnumerator2?.Dispose();
			}
			catch
			{
			}
		}
	}

	public (bool sysOk, bool micOk) Start(bool sys, bool mic, string? micId = null)
	{
		bool item = false;
		bool item2 = false;
		_captureStartUtc = DateTime.UtcNow;
		if (sys)
		{
			try
			{
				_sources.Add(Build(SysPipeName, isLoopback: true, null));
				item = true;
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRJ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
			}
		}
		if (mic)
		{
			try
			{
				_sources.Add(Build(MicPipeName, isLoopback: false, micId));
				item2 = true;
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRj() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message);
			}
		}
		if (_sources.Count > 0)
		{
			_running = true;
			_pump = new Thread(Pump)
			{
				IsBackground = true,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRK(),
				Priority = ThreadPriority.AboveNormal
			};
			_pump.Start();
			_supervisor = new Thread(Supervise)
			{
				IsBackground = true,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRk()
			};
			_supervisor.Start();
		}
		return (sysOk: item, micOk: item2);
	}

	internal static float PeakAbs(float[] buf, int count)
	{
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			float num2 = buf[i];
			if (num2 < 0f)
			{
				num2 = 0f - num2;
			}
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	internal static void ScaleInPlace(float[] buf, int count, float gain)
	{
		if (gain != 1f)
		{
			gain = Math.Clamp(gain, 0f, 1f);
			for (int i = 0; i < count; i++)
			{
				buf[i] *= gain;
			}
		}
	}

	public double SecondsSinceSignal()
	{
		double num = double.PositiveInfinity;
		long ticks = DateTime.UtcNow.Ticks;
		foreach (Source source in _sources)
		{
			long num2 = Interlocked.Read(ref source.LastSignalTicks);
			if (num2 > 0)
			{
				num = Math.Min(num, (double)(ticks - num2) / 10000000.0);
			}
		}
		return num;
	}

	internal void ForceRebind()
	{
		foreach (Source source in _sources)
		{
			if (source.IsLoopback)
			{
				source.NeedsRebind = true;
			}
		}
	}

	public (string In, string Graph, string Map, string Enc) BuildArgs(bool sysOk, bool micOk, bool sepTrack, string aCodec, int abr)
	{
		if (!sysOk && !micOk)
		{
			return (In: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Graph: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Map: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), Enc: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		}
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		int num = 0;
		int value = 0;
		int value2 = 0;
		if (sysOk)
		{
			text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRL() + SysPipeName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET();
			value = num++;
		}
		if (micOk)
		{
			text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRL() + MicPipeName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET();
			value2 = num++;
		}
		string item;
		string item2;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (sysOk && micOk && sepTrack)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(102, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRl());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRM());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRl());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRm());
			item = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRN();
			item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRn();
		}
		else if (sysOk && micOk)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(76, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRl());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRO());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRl());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRo());
			item = defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRP();
			item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRp();
		}
		else
		{
			item = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRQ();
			item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRq();
		}
		string obj = ((aCodec == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRR()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRS() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRr());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRs());
		defaultInterpolatedStringHandler.AppendFormatted(Math.Clamp(abr, 64, 320));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRT());
		string item3 = obj + defaultInterpolatedStringHandler.ToStringAndClear();
		return (In: text, Graph: item, Map: item2, Enc: item3);
	}

	internal static ISampleProvider ToPipeFormat(ISampleProvider s)
	{
		if (s.WaveFormat.Channels == 1)
		{
			s = new MonoToStereoSampleProvider(s);
		}
		else if (s.WaveFormat.Channels > 2)
		{
			s = new DownmixToStereoSampleProvider(s);
		}
		if (s.WaveFormat.SampleRate != 48000)
		{
			s = new WdlResamplingSampleProvider(s, 48000);
		}
		if (s.WaveFormat.Channels != 2 || s.WaveFormat.SampleRate != 48000)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRt());
			defaultInterpolatedStringHandler.AppendFormatted(s.WaveFormat.SampleRate);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
			defaultInterpolatedStringHandler.AppendFormatted(s.WaveFormat.Channels);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRU());
			defaultInterpolatedStringHandler.AppendFormatted(48000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
			defaultInterpolatedStringHandler.AppendFormatted(2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRu());
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return s;
	}

	private static Source Build(string pipeName, bool isLoopback, string? wantedDeviceId)
	{
		NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream(pipeName, PipeDirection.Out, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 0, 1048576);
		Source source = new Source
		{
			Pipe = namedPipeServerStream,
			IsLoopback = isLoopback,
			Label = pipeName,
			WantedDeviceId = wantedDeviceId,
			Leveler = (isLoopback ? null : new MicLeveler())
		};
		try
		{
			Bind(source);
			return source;
		}
		catch
		{
			try
			{
				namedPipeServerStream.Dispose();
			}
			catch
			{
			}
			throw;
		}
	}

	private static void Bind(Source src)
	{
		IWaveIn waveIn;
		string text;
		if (!src.IsLoopback)
		{
			(waveIn, text) = MakeMic(src.WantedDeviceId);
		}
		else
		{
			(waveIn, text) = MakeLoopback();
		}
		try
		{
			BufferedWaveProvider buf = new BufferedWaveProvider(waveIn.WaveFormat)
			{
				DiscardOnBufferOverflow = true,
				ReadFully = src.IsLoopback,
				BufferDuration = TimeSpan.FromSeconds(4.0)
			};
			waveIn.DataAvailable += delegate(object? _, WaveInEventArgs e)
			{
				try
				{
					buf.AddSamples(e.Buffer, 0, e.BytesRecorded);
				}
				catch
				{
				}
			};
			int gen = ++src.Generation;
			waveIn.RecordingStopped += delegate(object? _, StoppedEventArgs e)
			{
				if (src.Generation == gen)
				{
					if (e.Exception != null)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
						defaultInterpolatedStringHandler2.AppendFormatted(src.Label);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTp());
						defaultInterpolatedStringHandler2.AppendFormatted(e.Exception.GetType().Name);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
						defaultInterpolatedStringHandler2.AppendFormatted(e.Exception.Message);
						LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
					}
					src.NeedsRebind = true;
				}
			};
			WaveFormat waveFormat = waveIn.WaveFormat;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
			defaultInterpolatedStringHandler.AppendFormatted(src.Label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRv());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.SampleRate);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BPW());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.Channels);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BpC());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.Encoding);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.BitsPerSample);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRW());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRw());
			defaultInterpolatedStringHandler.AppendFormatted(ShortId(text));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRX());
			defaultInterpolatedStringHandler.AppendFormatted(++src.Binds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			AudioLatencySampleProvider sampler = new AudioLatencySampleProvider(ToPipeFormat(buf.ToSampleProvider()));
			waveIn.StartRecording();
			lock (src.Gate)
			{
				src.Capture = waveIn;
				src.Buffer = buf;
				src.Sampler = sampler;
				src.BoundDeviceId = text;
				src.MinBackSec = double.PositiveInfinity;
				src.TrimWinTicks = DateTime.UtcNow.Ticks;
				src.UnderrunRefill = false;
				if (src.Binds > 1)
				{
					src.RefillCushion = true;
				}
			}
		}
		catch
		{
			try
			{
				waveIn.StopRecording();
			}
			catch
			{
			}
			try
			{
				waveIn.Dispose();
			}
			catch
			{
			}
			throw;
		}
	}

	private static TimeSpan Backoff(int fails)
	{
		return TimeSpan.FromSeconds(Math.Min(30, 1 << Math.Min(5, fails)));
	}

	private void Supervise()
	{
		while (_running)
		{
			try
			{
				long ticks = DateTime.UtcNow.Ticks;
				string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
				bool flag = false;
				foreach (Source source in _sources)
				{
					if (source.IsLoopback)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					text = DefaultRenderId();
				}
				foreach (Source source2 in _sources)
				{
					if (!_running)
					{
						break;
					}
					bool flag2;
					string boundDeviceId;
					lock (source2.Gate)
					{
						flag2 = source2.Sampler != null;
						boundDeviceId = source2.BoundDeviceId;
					}
					bool flag3 = source2.IsLoopback && flag2 && text.Length > 0 && boundDeviceId != text;
					if (!source2.NeedsRebind && !flag3 && flag2)
					{
						source2.RebindFails = 0;
					}
					else
					{
						if (ticks < source2.NextRebindTicks)
						{
							continue;
						}
						if (flag3)
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV() + source2.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRx());
						}
						source2.NeedsRebind = false;
						source2.DropCapture();
						try
						{
							Bind(source2);
							if (source2.RebindFails > 0)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
								defaultInterpolatedStringHandler.AppendFormatted(source2.Label);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRY());
								defaultInterpolatedStringHandler.AppendFormatted(source2.RebindFails);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRy());
								LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
							}
							source2.RebindFails = 0;
						}
						catch (Exception ex)
						{
							source2.RebindFails++;
							TimeSpan value = Backoff(source2.RebindFails);
							source2.NextRebindTicks = DateTime.UtcNow.Add(value).Ticks;
							if (source2.RebindFails == 1 || source2.RebindFails % 10 == 0)
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(41, 5);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
								defaultInterpolatedStringHandler2.AppendFormatted(source2.Label);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRZ());
								defaultInterpolatedStringHandler2.AppendFormatted(source2.RebindFails);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRz());
								defaultInterpolatedStringHandler2.AppendFormatted(value.TotalSeconds, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrA());
								defaultInterpolatedStringHandler2.AppendFormatted(ex.GetType().Name);
								defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
								defaultInterpolatedStringHandler2.AppendFormatted(ex.Message);
								LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
							}
							source2.NeedsRebind = true;
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				if (_stop.Wait(1000))
				{
					break;
				}
			}
			catch
			{
				break;
			}
		}
	}

	public void ReleaseForVideo()
	{
		_videoGo.Set();
	}

	public bool ArmGate(string ffmpegArgs)
	{
		if (HoldForVideo && !GateCanRelease(ffmpegArgs))
		{
			HoldForVideo = false;
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dra());
		}
		return HoldForVideo;
	}

	internal static bool GateCanRelease(string ffmpegArgs)
	{
		return ffmpegArgs.Contains(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cBf());
	}

	internal static string FilterArgs(string vGraph, string aGraph, bool gated)
	{
		if (!gated || aGraph.Length <= 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx() + vGraph + aGraph + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azx());
		defaultInterpolatedStringHandler.AppendFormatted(vGraph);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrB());
		defaultInterpolatedStringHandler.AppendFormatted(aGraph.TrimStart(';'));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private (long WaitedMs, bool Released) WaitForVideo()
	{
		if (!HoldForVideo)
		{
			return (WaitedMs: 0L, Released: true);
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool item = false;
		try
		{
			while (_running && stopwatch.ElapsedMilliseconds < 3000 && !(item = _videoGo.Wait(5)))
			{
			}
		}
		catch (ObjectDisposedException)
		{
		}
		return (WaitedMs: stopwatch.ElapsedMilliseconds, Released: item);
	}

	private void Pump()
	{
		try
		{
			foreach (Source source in _sources)
			{
				source.Pipe.WaitForConnection();
			}
		}
		catch
		{
			return;
		}
		var (value, flag) = WaitForVideo();
		if (!_running)
		{
			return;
		}
		nint num = IntPtr.Zero;
		try
		{
			uint taskIndex = 0u;
			num = AvSetMmThreadCharacteristics(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drb(), ref taskIndex);
		}
		catch
		{
		}
		int num2 = 12000;
		float[] array = new float[48000];
		byte[] array2 = new byte[array.Length * 4];
		DateTime utcNow = DateTime.UtcNow;
		double num3 = ((_captureStartUtc == default(DateTime)) ? 0.0 : (utcNow - _captureStartUtc).TotalSeconds);
		foreach (Source source2 in _sources)
		{
			double bufferedSec;
			lock (source2.Gate)
			{
				bufferedSec = source2.Buffer?.BufferedDuration.TotalSeconds ?? 0.0;
			}
			var (num4, num5) = PlanPreRoll(bufferedSec, num3);
			if (num4 > 0.0)
			{
				Discard(source2, num4, array);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
			defaultInterpolatedStringHandler.AppendFormatted(source2.Label);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrC());
			defaultInterpolatedStringHandler.AppendFormatted(num3 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drc());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrD());
			defaultInterpolatedStringHandler.AppendFormatted(num4 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drd());
			defaultInterpolatedStringHandler.AppendFormatted(40.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			if (num5 > 0.02)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 4);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
				defaultInterpolatedStringHandler.AppendFormatted(source2.Label);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrE());
				defaultInterpolatedStringHandler.AppendFormatted(num3, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akE());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dre());
				defaultInterpolatedStringHandler.AppendFormatted(4.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrF());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drf());
				defaultInterpolatedStringHandler.AppendFormatted(num5 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrG());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drg());
			}
		}
		PipeConnectedUtc = utcNow;
		if (!HoldForVideo)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrH());
		}
		else if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(48, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drh());
			defaultInterpolatedStringHandler2.AppendFormatted(value);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrI());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(61, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dri());
			defaultInterpolatedStringHandler3.AppendFormatted(value);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrJ());
			LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drj());
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		foreach (Source source3 in _sources)
		{
			source3.TrimWinTicks = DateTime.UtcNow.Ticks;
		}
		while (_running)
		{
			long num6 = (long)(stopwatch.Elapsed.TotalSeconds * 48000.0);
			foreach (Source source4 in _sources)
			{
				long num7 = num6 - source4.WrittenFrames;
				if (num7 <= 0)
				{
					continue;
				}
				int num8 = (int)Math.Min(num7, num2);
				int num9 = num8 * 2;
				if (num9 > array.Length)
				{
					array = new float[num9];
					array2 = new byte[num9 * 4];
				}
				string levelOn = null;
				int num10;
				lock (source4.Gate)
				{
					AudioLatencySampleProvider sampler = source4.Sampler;
					if (source4.RefillCushion && sampler != null && HasRefillCushion(source4.Buffer?.BufferedDuration.TotalSeconds ?? 0.0, num8))
					{
						source4.RefillCushion = false;
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV() + source4.Label + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrK() + (source4.UnderrunRefill ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrL() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drk()));
						source4.UnderrunRefill = false;
					}
					if (sampler == null || source4.RefillCushion)
					{
						Array.Clear(array, 0, num9);
						num10 = num9;
						source4.LastReadSamples = 0;
						if (source4.UnderrunRefill)
						{
							source4.UnderrunFrames += num8;
						}
					}
					else
					{
						num10 = ReadPacedSamples(source4, array, num9);
						levelOn = source4.BoundDeviceId;
					}
				}
				ProcessPacedSamples(source4, array, num10, levelOn);
				if (PeakAbs(array, num10) > 0f)
				{
					Interlocked.Exchange(ref source4.LastSignalTicks, DateTime.UtcNow.Ticks);
				}
				Buffer.BlockCopy(array, 0, array2, 0, num10 * 4);
				try
				{
					source4.Pipe.Write(array2, 0, num10 * 4);
				}
				catch (Exception ex)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(58, 3);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
					defaultInterpolatedStringHandler4.AppendFormatted(source4.Label);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drl());
					defaultInterpolatedStringHandler4.AppendFormatted(ex.GetType().Name);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrM());
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
					defaultInterpolatedStringHandler4.AppendFormatted(_sources.Count);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drm());
					LogService.Info(defaultInterpolatedStringHandler4.ToStringAndClear());
					_running = false;
					break;
				}
				source4.WrittenFrames += num10 / 2;
			}
			Thread.Sleep(20);
		}
		if (num == IntPtr.Zero)
		{
			return;
		}
		try
		{
			AvRevertMmThreadCharacteristics(num);
		}
		catch
		{
		}
	}

	[DllImport("avrt.dll", CharSet = CharSet.Unicode)]
	private static extern nint AvSetMmThreadCharacteristics(string taskName, ref uint taskIndex);

	[DllImport("avrt.dll")]
	private static extern bool AvRevertMmThreadCharacteristics(nint handle);

	internal static (double Drop, double Uncorrected) PlanPreRoll(double bufferedSec, double gapSec)
	{
		double item = Math.Max(0.0, bufferedSec - 0.04);
		double item2 = Math.Max(0.0, gapSec - 4.0);
		return (Drop: item, Uncorrected: item2);
	}

	private static void TrimStandingLatency(Source src)
	{
		double num = (src.Buffer?.BufferedDuration.TotalSeconds ?? 0.0) + (src.Sampler?.PendingFrames ?? 0.0) / 48000.0;
		if (num < src.MinBackSec)
		{
			src.MinBackSec = num;
		}
		long ticks = DateTime.UtcNow.Ticks;
		if ((double)(ticks - src.TrimWinTicks) < 100000000.0)
		{
			return;
		}
		src.TrimWinTicks = ticks;
		double num2 = src.MinBackSec - 0.04;
		src.MinBackSec = double.PositiveInfinity;
		if (double.IsFinite(num2) && !(num2 <= 0.005))
		{
			double num3 = ((num2 > 0.5) ? num2 : Math.Min(num2, 0.01));
			if (num2 > 0.5)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
				defaultInterpolatedStringHandler.AppendFormatted(src.Label);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrN());
				defaultInterpolatedStringHandler.AppendFormatted(num3 * 1000.0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drn());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrO());
			}
			src.Sampler?.DiscardFrames((int)(num3 * 48000.0));
		}
	}

	internal static bool HasRefillCushion(double bufferedSec, int outputFrames)
	{
		return bufferedSec >= 0.04 + (double)outputFrames / 48000.0;
	}

	internal static int ReadPacedSamples(Source src, float[] buffer, int count)
	{
		int i;
		int num;
		for (i = 0; i < count; i += num)
		{
			num = src.Sampler.Read(buffer, i, count - i);
			if (num <= 0)
			{
				break;
			}
		}
		src.LastReadSamples = i;
		if (i < count)
		{
			Array.Clear(buffer, i, count - i);
			if (!src.IsLoopback)
			{
				src.RefillCushion = true;
				src.UnderrunRefill = true;
				src.UnderrunEvents++;
				src.UnderrunFrames += (count - i) / 2;
				long ticks = DateTime.UtcNow.Ticks;
				src.MinBackSec = double.PositiveInfinity;
				src.TrimWinTicks = ticks;
				if (ticks >= src.NextUnderrunLogTicks)
				{
					src.NextUnderrunLogTicks = ticks + 300000000;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRV());
					defaultInterpolatedStringHandler.AppendFormatted(src.Label);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dro());
					defaultInterpolatedStringHandler.AppendFormatted((count - i) / 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrP());
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CTD());
					defaultInterpolatedStringHandler.AppendFormatted(src.UnderrunEvents);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Drp());
					defaultInterpolatedStringHandler.AppendFormatted(src.UnderrunFrames);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DrQ());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				return count;
			}
		}
		TrimStandingLatency(src);
		return count;
	}

	internal static void ProcessPacedSamples(Source src, float[] buffer, int count, string? levelOn)
	{
		if (levelOn != null && src.LastReadSamples > 0)
		{
			MicLeveler leveler = src.Leveler;
			if (leveler != null)
			{
				leveler.Process(buffer, src.LastReadSamples, levelOn, Mix.MicGain, Mix.MicGate, Mix.MicAutoLevel);
			}
			else if (src.IsLoopback)
			{
				ScaleInPlace(buffer, count, Mix.SysGain);
			}
		}
		if (!src.IsLoopback)
		{
			src.GapSmoother.Process(buffer, count, src.LastReadSamples);
		}
	}

	private static void Discard(Source src, double sec, float[] scratch)
	{
		int num = (int)(sec * 48000.0) * 2;
		lock (src.Gate)
		{
			AudioLatencySampleProvider sampler = src.Sampler;
			if (sampler != null)
			{
				while (num > 0)
				{
					int num2 = Math.Min(num, scratch.Length);
					ReadExact(sampler, scratch, num2);
					num -= num2;
				}
			}
		}
	}

	private static int ReadExact(ISampleProvider s, float[] dst, int count)
	{
		int num;
		for (int i = 0; i < count; i += num)
		{
			num = s.Read(dst, i, count - i);
			if (num <= 0)
			{
				Array.Clear(dst, i, count - i);
				return count;
			}
		}
		return count;
	}

	public void Dispose()
	{
		_running = false;
		try
		{
			_stop.Set();
		}
		catch
		{
		}
		try
		{
			_pump?.Join(500);
		}
		catch
		{
		}
		try
		{
			_supervisor?.Join(1500);
		}
		catch
		{
		}
		foreach (Source source in _sources)
		{
			source.Dispose();
		}
		_sources.Clear();
	}
}
