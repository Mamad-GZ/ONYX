using System;
using System.Linq;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class HidPort : IRgbPortControl
{
	private readonly IHidBackend _backend;

	private readonly HidReportPolicy _identityPolicy;

	private readonly HoldGate _hold;

	private readonly IRgbClock _clock;

	private readonly DeviceHealth _health;

	private readonly IHidTimingClock _timingClock;

	private readonly HidFeatureTimingJournal? _featureTiming;

	private readonly RateGate _identityGate = new RateGate(0, 100);

	private readonly object _sync = new object();

	private HidReportPolicy? _activePolicy;

	private RgbDeviceCaps? _caps;

	private RateGate? _streamGate;

	private RateGate? _configGate;

	private bool _burstOpen;

	private int _burstReports;

	private bool _streamCharged;

	private bool _configCharged;

	private int _identityExchanges;

	private int _terminalFailure = -1;

	private bool _closed;

	private long _frameSequence;

	private long _publishSequence;

	private long _featureOperationSequence;

	public string DeviceId { get; }

	public HidCandidate Info => _backend.Info;

	public bool Promoted => _activePolicy != null;

	public RgbDeviceCaps? Caps => _caps;

	public DeviceHealthState Health => _health.State;

	public TxResult? TerminalFailure
	{
		get
		{
			if ((uint)(Health - 3) > 2u)
			{
				return null;
			}
			int num = Volatile.Read(ref _terminalFailure);
			if (num >= 0)
			{
				return (TxResult)num;
			}
			return null;
		}
	}

	public int IdentityExchanges
	{
		get
		{
			lock (_sync)
			{
				return _identityExchanges;
			}
		}
	}

	public bool LostWindow { get; set; }

	public HidPort(IHidBackend backend, HidReportPolicy identityPolicy, HoldGate hold, IRgbClock clock, string deviceId, BusHealth? bus = null, IHidTimingClock? timingClock = null)
	{
		_backend = backend;
		_identityPolicy = identityPolicy;
		_hold = hold;
		_clock = clock;
		DeviceId = deviceId;
		_health = new DeviceHealth(deviceId, bus ?? new BusHealth());
		_timingClock = timingClock ?? SystemHidTimingClock.Instance;
		if (backend.Info.Vid == 3504 && backend.Info.Pid == 118)
		{
			_featureTiming = new HidFeatureTimingJournal(deviceId);
		}
	}

	public TxResult TryReadProductString(out string product)
	{
		product = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		lock (_sync)
		{
			if (_closed)
			{
				return TxResult.DeviceDisabled;
			}
			if (Promoted || !(_identityPolicy is IHidIdentityMetadataPolicy hidIdentityMetadataPolicy) || !(_backend is IHidIdentityMetadataBackend hidIdentityMetadataBackend))
			{
				return TxResult.NotPermitted;
			}
			TxResult txResult = Gate(HidReportKind.InputRead, ReadOnlySpan<byte>.Empty, -1);
			if (txResult != 0)
			{
				return txResult;
			}
			if (!hidIdentityMetadataBackend.TryGetProductString(out var product2))
			{
				return Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTy());
			}
			bool flag = product2 == null;
			if (!flag)
			{
				int length = product2.Length;
				flag = ((length < 1 || length > 125) ? true : false);
			}
			if (!flag && !product2.Any(char.IsControl))
			{
				HidCandidate candidate = _backend.Info;
				if (hidIdentityMetadataPolicy.AcceptsProductString(in candidate, product2))
				{
					product = product2;
					_identityExchanges++;
					return TxResult.Ok;
				}
			}
			return TxResult.ShapeRefused;
		}
	}

	public TxResult Send(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		if ((uint)kind > 1u)
		{
			return TxResult.ProgrammingError;
		}
		if (_featureTiming != null && HidFeatureTimingJournal.Eligible(_backend.Info, kind, report))
		{
			return SendMeasured(kind, report);
		}
		lock (_sync)
		{
			int capsLen = ((kind == HidReportKind.Output) ? _backend.Info.OutputLen : _backend.Info.FeatureLen);
			TxResult txResult = Gate(kind, report, capsLen);
			if (txResult != 0)
			{
				return txResult;
			}
			if (!((kind == HidReportKind.Output) ? _backend.Write(report) : _backend.SetFeature(report)))
			{
				return Failed(kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
			}
			if (Promoted)
			{
				_health.Activated();
			}
			return TxResult.Ok;
		}
	}

	private TxResult SendMeasured(HidReportKind kind, ReadOnlySpan<byte> report)
	{
		long nowUs = _timingClock.NowUs;
		long num = -1L;
		long num2 = -1L;
		long num3 = -1L;
		HidFeatureBackendTiming timing = HidFeatureBackendTiming.NotCalled;
		TxResult result = TxResult.ProgrammingError;
		bool gateRefused = false;
		bool backendAttempted = false;
		bool exception = true;
		long frameSequence = 0L;
		long publishSequence = 0L;
		long operationSequence = 0L;
		RgbLog.BeginDefer();
		try
		{
			num3 = _timingClock.NowUs;
			lock (_sync)
			{
				num = _timingClock.NowUs;
				frameSequence = _frameSequence;
				publishSequence = _publishSequence;
				operationSequence = ++_featureOperationSequence;
				TxResult txResult = Gate(kind, report, _backend.Info.FeatureLen);
				num2 = _timingClock.NowUs;
				if (txResult != 0)
				{
					gateRefused = true;
					result = txResult;
				}
				else
				{
					backendAttempted = true;
					timing = HidFeatureBackendTiming.Unknown;
					if (!((_backend is IHidFeatureTimingBackend hidFeatureTimingBackend) ? hidFeatureTimingBackend.SetFeatureWithTiming(report, out timing) : _backend.SetFeature(report)))
					{
						result = Failed(kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHz());
					}
					else
					{
						if (Promoted)
						{
							_health.Activated();
						}
						result = TxResult.Ok;
					}
				}
				exception = false;
			}
			return result;
		}
		finally
		{
			long nowUs2 = _timingClock.NowUs;
			RgbLog.EndDefer();
			HidFeatureTimingJournal? featureTiming = _featureTiming;
			HidFeatureSendTiming sample = new HidFeatureSendTiming(report[0], report.Length, _backend.Info.FeatureLen, (num < 0 || num3 < 0) ? (-1) : Math.Max(0L, num - num3), (num2 < 0 || num < 0) ? (-1) : Math.Max(0L, num2 - num), Math.Max(0L, nowUs2 - nowUs), nowUs, nowUs2, result, gateRefused, backendAttempted, exception, timing, frameSequence, publishSequence, operationSequence, _timingClock is SystemHidTimingClock);
			featureTiming.Record(in sample);
		}
	}

	public TxResult GetFeature(Span<byte> buffer, out int count)
	{
		count = 0;
		lock (_sync)
		{
			if (buffer.Length < 1 || buffer.Length > 1024)
			{
				return TxResult.ShapeRefused;
			}
			TxResult txResult = Gate(HidReportKind.FeatureGet, buffer, 0);
			if (txResult != 0)
			{
				return txResult;
			}
			int feature = _backend.GetFeature(buffer);
			if (feature <= 0 || feature > buffer.Length + 1)
			{
				return Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTZ() + feature);
			}
			count = feature;
			if (!Promoted)
			{
				_identityExchanges++;
			}
			return TxResult.Ok;
		}
	}

	public TxResult GetInputReport(Span<byte> buffer, out int count)
	{
		count = 0;
		lock (_sync)
		{
			if (buffer.Length < 1 || buffer.Length > 1024)
			{
				return TxResult.ShapeRefused;
			}
			TxResult txResult = Gate(HidReportKind.InputGet, buffer, 0);
			if (txResult != 0)
			{
				return txResult;
			}
			int inputReport = _backend.GetInputReport(buffer);
			if (inputReport <= 0 || inputReport > buffer.Length + 1)
			{
				return Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eTz() + inputReport);
			}
			count = inputReport;
			if (!Promoted)
			{
				_identityExchanges++;
			}
			return TxResult.Ok;
		}
	}

	public TxResult ReadMatching(Span<byte> into, HidReportMatch match, int timeoutMs, int maxReports, out int count)
	{
		count = 0;
		if (match == null || maxReports < 1 || maxReports > 64 || into.Length < 1 || into.Length > 1024 || timeoutMs < 0 || timeoutMs > 5000)
		{
			return TxResult.ProgrammingError;
		}
		lock (_sync)
		{
			TxResult txResult = Gate(HidReportKind.InputRead, ReadOnlySpan<byte>.Empty, -1);
			if (txResult != 0)
			{
				return txResult;
			}
			long num = _clock.NowMs + timeoutMs;
			for (int i = 0; i < maxReports; i++)
			{
				int num2 = (int)Math.Max(0L, num - _clock.NowMs);
				if (num2 <= 0 && i > 0)
				{
					break;
				}
				int num3 = _backend.Read(into, num2);
				if (num3 < 0)
				{
					return TxResult.Timeout;
				}
				if (num3 > into.Length)
				{
					return Failed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etA() + num3);
				}
				if (match(into.Slice(0, num3)))
				{
					count = num3;
					if (!Promoted)
					{
						_identityExchanges++;
					}
					return TxResult.Ok;
				}
			}
			return TxResult.Timeout;
		}
	}

	public void Promote(HidReportPolicy activePolicy, RgbDeviceCaps caps)
	{
		if (activePolicy == null)
		{
			throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eta());
		}
		if ((object)caps == null)
		{
			throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etB());
		}
		lock (_sync)
		{
			if (Promoted)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etb());
			}
			if (_identityExchanges < 1)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etC());
			}
			if (!_health.Usable)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etc());
			}
			_activePolicy = activePolicy;
			_caps = caps;
			int maxPerSecond = ((caps.StreamMaxFps > 0) ? Math.Min(caps.StreamMaxFps, 30) : 10);
			_streamGate = new RateGate(0, maxPerSecond);
			_configGate = new RateGate(0, Math.Max(1, activePolicy.ConfigMaxPerSecond));
			_health.Identified();
		}
	}

	public void MarkLost()
	{
		_health.Lose();
	}

	public void Close()
	{
		lock (_sync)
		{
			if (_closed)
			{
				return;
			}
			_closed = true;
			try
			{
				_backend.Dispose();
			}
			catch
			{
			}
		}
	}

	public bool BeginBurst(long revision)
	{
		lock (_sync)
		{
			bool result = (_burstOpen = _hold.TryBeginBurst(DeviceId, revision));
			_frameSequence = (_publishSequence = 0L);
			_burstReports = 0;
			_streamCharged = false;
			_configCharged = false;
			return result;
		}
	}

	public bool BeginBurst(RgbOutput output)
	{
		if (output == null)
		{
			return false;
		}
		lock (_sync)
		{
			if (!BeginBurst(output.Revision))
			{
				return false;
			}
			_frameSequence = output.FrameSequence;
			_publishSequence = output.PublishSequence;
			return true;
		}
	}

	public void EndBurst()
	{
		lock (_sync)
		{
			_burstOpen = false;
			_frameSequence = (_publishSequence = 0L);
		}
	}

	private TxResult Gate(HidReportKind kind, ReadOnlySpan<byte> report, int capsLen)
	{
		HidReportPolicy hidReportPolicy = _activePolicy ?? _identityPolicy;
		if (!hidReportPolicy.Allows(kind, report, out var rate, out var reason))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etD() + DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etd() + DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + reason);
			return TxResult.NotPermitted;
		}
		if (hidReportPolicy.IsSaveShaped(kind, report))
		{
			return TxResult.SaveRefused;
		}
		if (kind != HidReportKind.InputRead)
		{
			int num = Math.Min(hidReportPolicy.MaxReportLength, 1024);
			if (report.Length < 1 || report.Length > num || (capsLen > 0 && report.Length > capsLen))
			{
				return TxResult.ShapeRefused;
			}
		}
		if (!Promoted)
		{
			if (!_hold.DetectionAllowed)
			{
				return TxResult.Held;
			}
		}
		else if (_hold.Policy != 0 && !_burstOpen)
		{
			return TxResult.Held;
		}
		long nowMs = _clock.NowMs;
		RateGate rateGate;
		if (!Promoted || rate == HidRateClass.Identity)
		{
			rateGate = _identityGate;
		}
		else if (_burstOpen)
		{
			if (++_burstReports > 256)
			{
				return TxResult.RateLimited;
			}
			if (rate == HidRateClass.Stream)
			{
				rateGate = (_streamCharged ? null : _streamGate);
				_streamCharged = true;
			}
			else
			{
				rateGate = (_configCharged ? null : _configGate);
				_configCharged = true;
			}
		}
		else
		{
			rateGate = ((rate == HidRateClass.Stream) ? _streamGate : _configGate);
		}
		if (rateGate != null && !rateGate.TryPass(nowMs))
		{
			if (rateGate.Tripped)
			{
				if (_health.Usable)
				{
					Volatile.Write(ref _terminalFailure, 9);
				}
				_health.Fail(TxResult.RateLimited, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FP());
			}
			return TxResult.RateLimited;
		}
		if (!_health.Usable)
		{
			return TxResult.DeviceDisabled;
		}
		return TxResult.Ok;
	}

	private TxResult Failed(string detail)
	{
		if (_health.Usable)
		{
			Volatile.Write(ref _terminalFailure, 4);
		}
		if (LostWindow)
		{
			_health.Lose();
		}
		else
		{
			_health.Fail(TxResult.BusError, detail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + _backend.Info.Vid.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + _backend.Info.Pid.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()));
		}
		return TxResult.BusError;
	}
}
