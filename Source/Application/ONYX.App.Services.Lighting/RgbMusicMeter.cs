using System;
using System.Threading;
using NAudio.CoreAudioApi;
using NAudio.Dmo;
using NAudio.Wave;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbMusicMeter : IDisposable
{
	private sealed class Loopback : WasapiCapture
	{
		public Loopback(MMDevice dev)
			: base(dev, useEventSync: false, 20)
		{
		}

		protected override AudioClientStreamFlags GetAudioClientStreamFlags()
		{
			return AudioClientStreamFlags.Loopback;
		}
	}

	private const int CaptureBufferMs = 20;

	private const int RetryMs = 2000;

	private const int SectionRetryMs = 5000;

	private const int WebPushMs = 33;

	private readonly object _gate = new object();

	private readonly RgbMusicAnalyzer _an = new RgbMusicAnalyzer();

	private readonly Action<RgbAudio>? _onLevels;

	private WasapiCapture? _cap;

	private string _devId = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private RgbAudioSection? _section;

	private long _sectionTry;

	private long _lastPush;

	private long _lastTry;

	private long _lastDevCheck;

	private float[] _mono = new float[4096];

	private bool _on;

	private Timer? _timer;

	public bool Running
	{
		get
		{
			lock (_gate)
			{
				return _on;
			}
		}
	}

	public RgbMusicMeter(Action<RgbAudio>? onLevels)
	{
		_onLevels = onLevels;
	}

	public void SetActive(bool on)
	{
		lock (_gate)
		{
			if (on == _on)
			{
				return;
			}
			_on = on;
			if (on)
			{
				if (_timer == null)
				{
					_timer = new Timer(delegate
					{
						Tick();
					}, null, 0, 500);
				}
				TryStart();
			}
			else
			{
				DisposeLater(Detach());
				_section?.Write(in RgbAudio.Silent, Environment.TickCount64);
			}
		}
		if (!on)
		{
			_onLevels?.Invoke(RgbAudio.Silent);
		}
	}

	private void Tick()
	{
		lock (_gate)
		{
			if (!_on)
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			if (_cap == null && tickCount - _lastTry >= 2000)
			{
				TryStart();
			}
			else if (_cap != null && tickCount - _lastDevCheck >= 2000)
			{
				_lastDevCheck = tickCount;
				string text = DefaultId();
				if (text != null && text != _devId)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExD());
					DisposeLater(Detach());
					TryStart();
				}
			}
		}
	}

	private static string? DefaultId()
	{
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			return mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console).ID;
		}
		catch
		{
			return null;
		}
	}

	private void TryStart()
	{
		_lastTry = Environment.TickCount64;
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			MMDevice defaultAudioEndpoint = mMDeviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console);
			Loopback loopback = new Loopback(defaultAudioEndpoint);
			loopback.DataAvailable += OnData;
			loopback.RecordingStopped += OnStopped;
			loopback.StartRecording();
			_cap = loopback;
			_devId = defaultAudioEndpoint.ID;
			_lastDevCheck = _lastTry;
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exd(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExE() + loopback.WaveFormat.Encoding.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + loopback.WaveFormat.SampleRate + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exe() + loopback.WaveFormat.Channels + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + loopback.WaveFormat.BitsPerSample + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRW());
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExF(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exf() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
			DisposeLater(Detach());
		}
	}

	private WasapiCapture? Detach()
	{
		WasapiCapture cap = _cap;
		_cap = null;
		if (cap != null)
		{
			cap.DataAvailable -= OnData;
			cap.RecordingStopped -= OnStopped;
		}
		return cap;
	}

	private static void DisposeLater(WasapiCapture? cap)
	{
		WasapiCapture cap2 = cap;
		if (cap2 == null)
		{
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				cap2.StopRecording();
			}
			catch
			{
			}
			try
			{
				cap2.Dispose();
			}
			catch
			{
			}
		});
	}

	private void OnStopped(object? sender, StoppedEventArgs e)
	{
		lock (_gate)
		{
			if (sender == _cap)
			{
				Exception exception = e.Exception;
				if (exception != null)
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExG(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exg() + exception.GetType().Name);
				}
				DisposeLater(Detach());
			}
		}
	}

	private void OnData(object? sender, WaveInEventArgs e)
	{
		RgbAudio a;
		lock (_gate)
		{
			if (!_on || sender != _cap || _cap == null)
			{
				return;
			}
			int length = ToMono(_cap.WaveFormat, e.Buffer.AsSpan(0, e.BytesRecorded));
			if (!_an.Push(_mono.AsSpan(0, length), _cap.WaveFormat.SampleRate))
			{
				return;
			}
			a = _an.Current;
			long tickCount = Environment.TickCount64;
			if (_section == null && tickCount - _sectionTry >= 5000)
			{
				_sectionTry = tickCount;
				_section = RgbAudioSection.Open(out var error);
				if (_section == null)
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exh() + error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExI());
				}
			}
			_section?.Write(in a, tickCount);
			if (tickCount - _lastPush < 33)
			{
				return;
			}
			_lastPush = tickCount;
		}
		_onLevels?.Invoke(a);
	}

	private int ToMono(WaveFormat f, ReadOnlySpan<byte> b)
	{
		int num = Math.Max(1, f.Channels);
		int num2 = Math.Max(1, f.BitsPerSample / 8);
		int num3 = b.Length / (num2 * num);
		if (_mono.Length < num3)
		{
			_mono = new float[num3 * 2];
		}
		bool flag = f.Encoding == WaveFormatEncoding.IeeeFloat || (f is WaveFormatExtensible waveFormatExtensible && waveFormatExtensible.SubFormat == AudioMediaSubtypes.MEDIASUBTYPE_IEEE_FLOAT);
		for (int i = 0; i < num3; i++)
		{
			double num4 = 0.0;
			for (int j = 0; j < num; j++)
			{
				int num5 = (i * num + j) * num2;
				double num6 = num4;
				double num7 = ((!flag || num2 != 4) ? (num2 switch
				{
					4 => (double)BitConverter.ToInt32(b.Slice(num5, 4)) / 2147483648.0, 
					3 => (double)(b[num5] | (b[num5 + 1] << 8) | ((sbyte)b[num5 + 2] << 16)) / 8388608.0, 
					2 => (double)BitConverter.ToInt16(b.Slice(num5, 2)) / 32768.0, 
					_ => 0.0, 
				}) : ((double)BitConverter.ToSingle(b.Slice(num5, 4))));
				num4 = num6 + num7;
			}
			_mono[i] = (float)(num4 / (double)num);
		}
		return num3;
	}

	public void Dispose()
	{
		lock (_gate)
		{
			_on = false;
			DisposeLater(Detach());
			_timer?.Dispose();
			_timer = null;
			_section?.Write(in RgbAudio.Silent, Environment.TickCount64);
			_section?.Dispose();
			_section = null;
		}
	}
}
