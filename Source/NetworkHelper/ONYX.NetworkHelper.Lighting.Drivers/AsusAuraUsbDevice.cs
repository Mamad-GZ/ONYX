using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsusAuraUsbDevice : IRgbDevice, IRgbFrameOutcomeSource, IRgbOutputRefreshSource
{
	private sealed class ChannelDiagnostic
	{
		public long Packets;

		public long Milliseconds;

		public long MaxMilliseconds;

		public long Completed;

		public long CacheSkips;

		public TxResult? LastResult;

		public string LastOperation = "none";

		public int LastChunk;

		public bool LastApply;

		public long TotalPackets;

		public long TotalAccepted;

		public long TotalCompleted;

		public long TotalCacheSkips;

		public long LastAttemptAt = long.MinValue;

		public long LastAcceptedAt = long.MinValue;

		public long LastSequence;

		public long LastGeneration;

		public long CachedAt = long.MinValue;

		public long CachedSequence;

		public TxResult? LatestResult;

		public string LatestOperation = "none";

		public string LatestException = "none";

		public string FirstFailureException = "none";

		public int LatestChunk;

		public bool FirstNonOkSet;

		public TxResult? FirstNonOkResult;

		public long FirstNonOkSequence;

		public bool FirstFailureSet;

		public TxResult? FirstFailureResult;

		public string FirstFailureOperation = "none";

		public int FirstFailureChunk;

		public long FirstFailureAt;

		public long FirstFailureSequence;

		public long FirstFailureGeneration;

		public void Reset()
		{
			Packets = (Milliseconds = (MaxMilliseconds = (Completed = (CacheSkips = 0L))));
			LastResult = null;
			LastOperation = "none";
			LastChunk = 0;
			LastApply = false;
		}
	}

	private sealed record Channel(bool IsFixed, int DirCh, int EffCh, int FirstSlot, int LedCount, int FrameOffset, int FirstZone, int ZoneCount)
	{
		public bool HwCapable { get; init; }
	}

	private const int StateUnknown = -1;

	private static long _nextDiagnosticInstance;

	private readonly HidPort _port;

	private volatile bool _deviceClosed;

	private readonly AuraUsbLayout _layout;

	private readonly int _outLen;

	private readonly Channel[] _channels;

	private readonly RgbZone[] _zones;

	private readonly int _totalLeds;

	private readonly int[] _effState;

	private readonly byte[]?[] _frameShadow;

	private readonly byte[]?[] _hwShadow;

	private readonly IRgbClock _diagnosticClock;

	private readonly ChannelDiagnostic[] _channelDiagnostics;

	private readonly ChannelDiagnostic[] _entryDiagnostics;

	private const int DiagnosticWindowMs = 60000;

	private long _diagnosticAt = long.MinValue;

	private long _diagnosticApplies;

	private long _diagnosticCompleted;

	private long _diagnosticApplyMs;

	private long _diagnosticReinits;

	private readonly long _diagnosticCreatedAt;

	private readonly long _diagnosticInstance;

	private readonly long[] _modeCachedAt;

	private readonly long[] _modeCachedApply;

	private long _diagnosticApplySequence;

	private long _diagnosticRevision;

	private long _diagnosticGeneration;

	private long _diagnosticResetAt = long.MinValue;

	private bool _diagnosticMapped;

	private bool _diagnosticFailureLogged;

	private bool _diagnosticApplyFailed;

	private bool _diagnosticApplyError;

	private bool _diagnosticApplyValid;

	private bool _diagnosticStateChanged;

	private RgbReinitReason? _diagnosticLastReinit;

	private RgbFrameOutcome _outcome;

	private int _acceptedPackets;

	private TxResult? _lastResult;

	private bool _darkAttempted;

	private string _darkStage = "ready";

	private readonly ChannelDiagnostic _darkDiagnostic = new ChannelDiagnostic();

	internal const int DirectRefreshWindowMs = 30000;

	internal const int DirectRefreshIntervalMs = 5000;

	internal const int DirectRefreshMaxAttempts = 6;

	private readonly HoldGate? _refreshHold;

	private bool _refreshArmed = true;

	private bool _refreshAttempt;

	private long _refreshStartedAt = long.MinValue;

	private long _refreshNextAt = long.MinValue;

	private int _refreshAttempts;

	internal bool SupportsUsbRecovery => _layout.BoundedDirectRefresh;

	public string Id => _port.DeviceId;

	public RgbFamily Family => RgbFamily.AuraUsb;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "asus";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public AuraUsbLayout Layout => _layout;

	long IRgbOutputRefreshSource.NextRefreshAtMs => _refreshNextAt;

	internal AsusAuraUsbDevice(HidPort port, AuraUsbLayout layout, int outputLen, string name, string fieldLine, IRgbClock? diagnosticClock = null, HoldGate? hold = null)
	{
		_port = port;
		_layout = layout;
		_outLen = outputLen;
		_diagnosticClock = diagnosticClock ?? SystemRgbClock.Instance;
		_refreshHold = hold;
		_diagnosticCreatedAt = _diagnosticClock.NowMs;
		_diagnosticInstance = Interlocked.Increment(ref _nextDiagnosticInstance);
		Name = name;
		FieldLine = fieldLine;
		Caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		List<RgbZone> list = new List<RgbZone>();
		List<Channel> list2 = new List<Channel>();
		int num = 0;
		if (layout.Gen == AuraUsbGen.B && layout.FixedLeds > 0)
		{
			int count = list.Count;
			if (layout.Onboard > 0)
			{
				list.Add(new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, layout.Onboard)
				{
					FreeWaveStepDegrees = layout.OnboardFreeWaveStepDegrees,
					PreserveFreeWaveHue = layout.OnboardFreeWaveStepDegrees.HasValue
				});
			}
			for (int i = 0; i < layout.Rgb12v; i++)
			{
				list.Add(new RgbZone(RgbGroup.Argb, RgbZoneKind.Rgb12vHeader, i, 1));
			}
			list2.Add(new Channel(IsFixed: true, 4, 0, 0, layout.FixedLeds, num, count, list.Count - count)
			{
				HwCapable = (layout.FixedLeds <= 16)
			});
			num += layout.FixedLeds;
		}
		for (int j = 0; j < layout.ArgbHeaders; j++)
		{
			int count2 = list.Count;
			int num2 = layout.HeaderLedCount(j);
			list.Add(new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, j, num2)
			{
				MaxLeds = 120
			});
			int effCh = ((layout.Gen == AuraUsbGen.B) ? (1 + j) : j);
			int num3 = ((layout.Gen == AuraUsbGen.B) ? (layout.FixedLeds + j) : 0);
			list2.Add(new Channel(IsFixed: false, j, effCh, num3, num2, num, count2, 1)
			{
				HwCapable = (layout.Gen == AuraUsbGen.A || num3 < 16)
			});
			num += num2;
		}
		_zones = list.ToArray();
		_channels = list2.ToArray();
		_totalLeds = num;
		_effState = new int[Math.Max(1, layout.EntryChannelCount)];
		Array.Fill(_effState, -1);
		_modeCachedAt = new long[_effState.Length];
		Array.Fill(_modeCachedAt, long.MinValue);
		_modeCachedApply = new long[_effState.Length];
		_frameShadow = new byte[_channels.Length][];
		_hwShadow = new byte[_channels.Length][];
		_channelDiagnostics = _channels.Select((Channel _) => new ChannelDiagnostic()).ToArray();
		_entryDiagnostics = _effState.Select((int _) => new ChannelDiagnostic()).ToArray();
		LogDarkActivation("identity", layout.DarkCompatibility);
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		bool flag = _deviceClosed || output == null;
		if (!flag)
		{
			DeviceHealthState health = _port.Health;
			bool flag2 = (uint)(health - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			CancelDirectRefresh("unusable_or_invalid_output");
			return;
		}
		long nowMs = _diagnosticClock.NowMs;
		_diagnosticApplySequence++;
		_diagnosticRevision = output.Revision;
		_diagnosticApplies++;
		_acceptedPackets = 0;
		_lastResult = null;
		_diagnosticApplyFailed = false;
		_diagnosticApplyError = false;
		RgbOutputKind kind = output.Kind;
		flag = (uint)kind <= 2u;
		_diagnosticApplyValid = flag;
		try
		{
			ApplyCore(output);
			if (_diagnosticApplyValid && !_diagnosticApplyFailed)
			{
				_diagnosticCompleted++;
			}
		}
		catch
		{
			_diagnosticApplyFailed = true;
			CancelDirectRefresh("apply_exception");
			throw;
		}
		finally
		{
			RgbFrameOutcome outcome;
			if (!_diagnosticApplyValid)
			{
				outcome = RgbFrameOutcome.Failed;
			}
			else
			{
				RgbFrameOutcome rgbFrameOutcome;
				if (!_diagnosticApplyFailed)
				{
					rgbFrameOutcome = ((_acceptedPackets != 0) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
				}
				else
				{
					RgbFrameOutcome rgbFrameOutcome2;
					if (_acceptedPackets > 0)
					{
						rgbFrameOutcome2 = RgbFrameOutcome.Partial;
					}
					else
					{
						RgbFrameOutcome rgbFrameOutcome3;
						if (_lastResult == TxResult.Held)
						{
							rgbFrameOutcome3 = RgbFrameOutcome.Held;
						}
						else
						{
							switch (_lastResult)
							{
							case TxResult.Busy:
							case TxResult.RateLimited:
								flag = true;
								break;
							default:
								flag = false;
								break;
							}
							rgbFrameOutcome3 = (flag ? RgbFrameOutcome.Deferred : RgbFrameOutcome.Failed);
						}
						rgbFrameOutcome2 = rgbFrameOutcome3;
					}
					rgbFrameOutcome = rgbFrameOutcome2;
				}
				outcome = rgbFrameOutcome;
			}
			_outcome = outcome;
			_diagnosticApplyMs += Math.Max(0L, _diagnosticClock.NowMs - nowMs);
			if (!_diagnosticApplyValid)
			{
				CancelDirectRefresh("invalid_output");
			}
			DeviceHealthState health = _port.Health;
			if ((uint)(health - 1) > 1u)
			{
				CancelDirectRefresh("transport_unusable");
			}
			CompleteDirectRefresh();
			ReportDiagnostics(nowMs, output.Kind);
		}
	}

	private void ApplyCore(RgbOutput output)
	{
		switch (output.Kind)
		{
		case RgbOutputKind.Off:
			CancelDirectRefresh("off");
			ResetDarkActivation("off");
			ApplyFrame(new Rgb8[_totalLeds]);
			break;
		case RgbOutputKind.Frame:
			if (output.Frame.Length != _totalLeds)
			{
				_diagnosticApplyValid = false;
				RgbLog.Once("aura:frame-len:" + Id, "aura " + Id + ": frame length " + output.Frame.Length + " != " + _totalLeds);
			}
			else
			{
				PrepareDirectRefresh();
				long? epoch = _refreshHold?.Epoch;
				HoldGate? refreshHold = _refreshHold;
				bool animate = refreshHold != null && refreshHold.Policy == RgbPolicy.Animate;
				if (ApplyFrame(output.Frame))
				{
					TryDarkActivation(output.Frame, epoch, animate);
				}
			}
			break;
		case RgbOutputKind.Hw:
			CancelDirectRefresh("hardware_output");
			if (output.Hw.Length != _zones.Length)
			{
				_diagnosticApplyValid = false;
				RgbLog.Once("aura:hw-len:" + Id, "aura " + Id + ": hw intents " + output.Hw.Length + " != " + _zones.Length);
			}
			else
			{
				ApplyHw(output.Hw);
			}
			break;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		ResetDirectRefresh(reason);
		_diagnosticReinits++;
		_diagnosticGeneration++;
		if (reason != RgbReinitReason.GameEdge)
		{
			ResetDarkActivation("reinit_" + reason);
		}
		_diagnosticResetAt = _diagnosticClock.NowMs;
		_diagnosticStateChanged = true;
		_diagnosticLastReinit = reason;
		Array.Fill(_effState, -1);
		Array.Fill(_modeCachedAt, long.MinValue);
		Array.Clear(_modeCachedApply);
		Array.Clear(_frameShadow);
		Array.Clear(_hwShadow);
		ChannelDiagnostic[] channelDiagnostics = _channelDiagnostics;
		for (int i = 0; i < channelDiagnostics.Length; i++)
		{
			channelDiagnostics[i].CachedAt = long.MinValue;
		}
		RgbLog.Evidence("support/protocol:" + Id + ":reset", "aura:protocol-reset:" + Id + ":" + reason, "aura protocol reset device=" + Id + " instance=" + _diagnosticInstance + " generation=" + _diagnosticGeneration + " reason=" + reason.ToString() + " after_apply=" + _diagnosticApplySequence + " revision=" + _diagnosticRevision + " mode_cache=invalidated frame_cache=invalidated writes=0 physical_state=unverified");
	}

	public void Close()
	{
		_deviceClosed = true;
		CancelDirectRefresh("close");
		_refreshArmed = false;
		_darkAttempted = true;
		_port.Close();
	}

	private bool ApplyFrame(ReadOnlySpan<Rgb8> frame)
	{
		if (!EnsureDirect(all: true, 0))
		{
			return false;
		}
		for (int i = 0; i < _channels.Length; i++)
		{
			Channel channel = _channels[i];
			if (!SendDirect(i, frame.Slice(channel.FrameOffset, channel.LedCount)))
			{
				return false;
			}
		}
		return true;
	}

	private bool EnsureDirect(bool all, int effCh)
	{
		int num = ((!all) ? effCh : 0);
		int num2 = (all ? (_effState.Length - 1) : effCh);
		if (_layout.EntryChannelCount == 0)
		{
			return true;
		}
		for (int i = num; i <= num2; i++)
		{
			if (_effState[i] == 255)
			{
				_entryDiagnostics[i].CacheSkips++;
				_entryDiagnostics[i].TotalCacheSkips++;
				continue;
			}
			byte[] packet = ((_layout.Gen == AuraUsbGen.B) ? AsusAuraUsbPackets.Effect(i, byte.MaxValue, shutdown: false, _outLen) : AsusAuraUsbPackets.EffectArgb(i, byte.MaxValue, Rgb8.Black, _outLen));
			_effState[i] = -1;
			_modeCachedAt[i] = long.MinValue;
			_modeCachedApply[i] = 0L;
			if (SendObserved(packet, _entryDiagnostics[i], "entry", 1) != TxResult.Ok)
			{
				return false;
			}
			_effState[i] = 255;
			_diagnosticStateChanged = true;
			_modeCachedAt[i] = _diagnosticClock.NowMs;
			_modeCachedApply[i] = _diagnosticApplySequence;
			_entryDiagnostics[i].Completed++;
			_entryDiagnostics[i].TotalCompleted++;
			for (int j = 0; j < _channels.Length; j++)
			{
				if (_channels[j].EffCh == i)
				{
					_hwShadow[j] = null;
				}
			}
		}
		return true;
	}

	private bool SendDirect(int index, ReadOnlySpan<Rgb8> leds)
	{
		Channel channel = _channels[index];
		if (channel.LedCount == 0)
		{
			return true;
		}
		byte[] array = new byte[leds.Length * 3];
		for (int i = 0; i < leds.Length; i++)
		{
			array[3 * i] = leds[i].R;
			array[3 * i + 1] = leds[i].G;
			array[3 * i + 2] = leds[i].B;
		}
		byte[] array2 = _frameShadow[index];
		if (array2 != null && array2.AsSpan().SequenceEqual(array))
		{
			_channelDiagnostics[index].CacheSkips++;
			_channelDiagnostics[index].TotalCacheSkips++;
			return true;
		}
		_frameShadow[index] = null;
		_channelDiagnostics[index].CachedAt = long.MinValue;
		_channelDiagnostics[index].CachedSequence = 0L;
		int num = 0;
		foreach (byte[] item in AsusAuraUsbPackets.DirectChunks(channel.DirCh, leds, _outLen))
		{
			if (SendObserved(item, _channelDiagnostics[index], "direct", ++num) != TxResult.Ok)
			{
				_frameShadow[index] = null;
				_channelDiagnostics[index].CachedAt = long.MinValue;
				return false;
			}
		}
		_frameShadow[index] = array;
		_channelDiagnostics[index].Completed++;
		_channelDiagnostics[index].TotalCompleted++;
		_channelDiagnostics[index].CachedAt = _diagnosticClock.NowMs;
		_channelDiagnostics[index].CachedSequence = _diagnosticApplySequence;
		return true;
	}

	private void ApplyHw(RgbHwIntent[] hw)
	{
		for (int i = 0; i < _channels.Length; i++)
		{
			Channel channel = _channels[i];
			if (!channel.HwCapable)
			{
				if (!EnsureDirect(all: false, channel.EffCh) || !SendDirect(i, FallbackLeds(channel, hw)))
				{
					break;
				}
			}
			else if (!SendHwChannel(i, hw))
			{
				break;
			}
		}
	}

	private bool SendHwChannel(int index, RgbHwIntent[] hw)
	{
		Channel channel = _channels[index];
		HwMode hwMode = ChannelMode(channel, hw, out var mixed);
		if (mixed)
		{
			RgbLog.Once("aura:hw-mixed:" + Id, "aura " + Id + ": fixed channel shares one hardware mode, using the first lit zone");
		}
		byte b = AsusAuraUsbPackets.ModeByte(hwMode);
		List<byte[]> list = new List<byte[]>(2);
		if (_layout.Gen == AuraUsbGen.B)
		{
			list.Add(AsusAuraUsbPackets.Effect(channel.EffCh, b, shutdown: false, _outLen));
			if ((uint)(hwMode - 1) <= 1u)
			{
				Rgb8[] array = SlotColours(channel, hw);
				if (!AsusAuraUsbPackets.TryEffectColour(channel.FirstSlot, array, shutdown: false, _outLen, out byte[] packet))
				{
					_diagnosticApplyValid = false;
					return false;
				}
				list.Add(packet);
			}
		}
		else
		{
			bool flag = (uint)(hwMode - 1) <= 1u;
			Rgb8 colour = (flag ? AsusAuraUsbPackets.Scale(hw[channel.FirstZone].Color, hw[channel.FirstZone].Bright) : Rgb8.Black);
			list.Add(AsusAuraUsbPackets.EffectArgb(channel.EffCh, b, colour, _outLen));
		}
		byte[] array2 = Concat(list);
		byte[] array3 = _hwShadow[index];
		if (array3 != null && array3.AsSpan().SequenceEqual(array2) && _effState[channel.EffCh] == b)
		{
			_channelDiagnostics[index].CacheSkips++;
			_channelDiagnostics[index].TotalCacheSkips++;
			return true;
		}
		int num = _effState[channel.EffCh];
		_frameShadow[index] = null;
		_hwShadow[index] = null;
		_effState[channel.EffCh] = -1;
		_modeCachedAt[channel.EffCh] = (_channelDiagnostics[index].CachedAt = long.MinValue);
		_modeCachedApply[channel.EffCh] = (_channelDiagnostics[index].CachedSequence = 0L);
		int num2 = 0;
		foreach (byte[] item in list)
		{
			if (SendObserved(item, _channelDiagnostics[index], "hardware", ++num2) != TxResult.Ok)
			{
				_hwShadow[index] = null;
				_effState[channel.EffCh] = -1;
				_modeCachedAt[channel.EffCh] = (_channelDiagnostics[index].CachedAt = long.MinValue);
				_modeCachedApply[channel.EffCh] = 0L;
				return false;
			}
		}
		_diagnosticStateChanged |= num != b;
		_effState[channel.EffCh] = b;
		_modeCachedAt[channel.EffCh] = _diagnosticClock.NowMs;
		_modeCachedApply[channel.EffCh] = _diagnosticApplySequence;
		_hwShadow[index] = array2;
		_channelDiagnostics[index].Completed++;
		_channelDiagnostics[index].TotalCompleted++;
		_channelDiagnostics[index].CachedAt = _diagnosticClock.NowMs;
		_channelDiagnostics[index].CachedSequence = _diagnosticApplySequence;
		_frameShadow[index] = null;
		return true;
	}

	private TxResult SendObserved(byte[] packet, ChannelDiagnostic d, string operation, int chunk)
	{
		long nowMs = _diagnosticClock.NowMs;
		d.LastResult = null;
		d.LatestException = "none";
		d.LastOperation = operation;
		d.LastChunk = chunk;
		d.LastApply = operation == "direct" && (packet[2] & 0x80) != 0;
		try
		{
			TxResult txResult = (_deviceClosed ? TxResult.DeviceDisabled : _port.Send(HidReportKind.Output, packet));
			d.LastResult = txResult;
			_lastResult = txResult;
			if (txResult == TxResult.Ok)
			{
				_acceptedPackets++;
			}
			return txResult;
		}
		catch (Exception ex)
		{
			string name = ex.GetType().Name;
			d.LatestException = ((name.Length <= 64) ? name : name.Substring(0, 64));
			throw;
		}
		finally
		{
			long nowMs2 = _diagnosticClock.NowMs;
			long num = Math.Max(0L, nowMs2 - nowMs);
			d.Packets++;
			d.TotalPackets++;
			d.LastAttemptAt = nowMs;
			d.LastSequence = _diagnosticApplySequence;
			d.LastGeneration = _diagnosticGeneration;
			d.LatestResult = d.LastResult;
			d.LatestOperation = operation;
			d.LatestChunk = chunk;
			if (d.LastResult == TxResult.Ok)
			{
				d.TotalAccepted++;
				d.LastAcceptedAt = nowMs2;
			}
			else if (!d.FirstNonOkSet)
			{
				_diagnosticStateChanged = true;
				d.FirstNonOkSet = true;
				d.FirstNonOkResult = d.LastResult;
				d.FirstNonOkSequence = _diagnosticApplySequence;
			}
			if (IsProtocolError(d.LastResult, d.LatestException != "none"))
			{
				_diagnosticStateChanged = (_diagnosticApplyError = true);
				if (!d.FirstFailureSet)
				{
					d.FirstFailureSet = true;
					d.FirstFailureResult = d.LastResult;
					d.FirstFailureOperation = operation;
					d.FirstFailureException = d.LatestException;
					d.FirstFailureChunk = chunk;
					d.FirstFailureAt = nowMs2;
					d.FirstFailureSequence = _diagnosticApplySequence;
					d.FirstFailureGeneration = _diagnosticGeneration;
				}
			}
			d.Milliseconds += num;
			d.MaxMilliseconds = Math.Max(d.MaxMilliseconds, num);
			if (d.LastResult != TxResult.Ok)
			{
				_diagnosticApplyFailed = true;
			}
		}
	}

	private void ReportDiagnostics(long started, RgbOutputKind kind)
	{
		if (!_diagnosticMapped)
		{
			for (int i = 0; i < _channels.Length; i++)
			{
				Channel channel = _channels[i];
				RgbLog.Once("aura:map:" + Id + ":" + i + ":" + channel.LedCount, "aura channel map device=" + Id + " channel=" + i + " gen=" + _layout.Gen.ToString() + " fixed=" + channel.IsFixed + " direct=" + channel.DirCh + " effect=" + channel.EffCh + " first_slot=" + channel.FirstSlot + " leds=" + channel.LedCount + " zones=" + channel.FirstZone + ":" + channel.ZoneCount + " hw=" + channel.HwCapable + " header_generation=unknown");
			}
			_diagnosticMapped = true;
		}
		long nowMs = _diagnosticClock.NowMs;
		bool flag = _diagnosticAt == long.MinValue || nowMs - _diagnosticAt >= 60000;
		if (!flag && (!_diagnosticApplyFailed || _diagnosticFailureLogged))
		{
			if (_diagnosticStateChanged)
			{
				ReportProtocolSummary(kind, nowMs);
				for (int j = 0; j < _entryDiagnostics.Length; j++)
				{
					ReportProtocol(_entryDiagnostics[j], "entry", j);
				}
				for (int k = 0; k < _channelDiagnostics.Length; k++)
				{
					ReportProtocol(_channelDiagnostics[k], "output", k);
				}
				_diagnosticStateChanged = false;
			}
			return;
		}
		if (flag)
		{
			_diagnosticFailureLogged = false;
		}
		if (_diagnosticApplyFailed)
		{
			_diagnosticFailureLogged = true;
		}
		RgbLog.Info("aura timing device=" + Id + " window_ms=" + Math.Max(0L, nowMs - ((_diagnosticAt == long.MinValue) ? started : _diagnosticAt)) + " kind=" + kind.ToString() + " applies=" + _diagnosticApplies + " completed=" + _diagnosticCompleted + " apply_ms=" + _diagnosticApplyMs + " reinits=" + _diagnosticReinits + " last_reinit=" + (_diagnosticLastReinit?.ToString() ?? "none") + " health=" + _port.Health.ToString() + " completion=transport_accepted header_generation=unknown readback=not_sampled");
		ReportProtocolSummary(kind, nowMs);
		for (int l = 0; l < _entryDiagnostics.Length; l++)
		{
			ReportChannel(_entryDiagnostics[l], "entry", l);
		}
		for (int m = 0; m < _channelDiagnostics.Length; m++)
		{
			ReportChannel(_channelDiagnostics[m], "output", m);
		}
		_diagnosticAt = nowMs;
		_diagnosticStateChanged = false;
		_diagnosticApplies = (_diagnosticCompleted = (_diagnosticApplyMs = (_diagnosticReinits = 0L)));
	}

	private void ReportProtocolSummary(RgbOutputKind kind, long now)
	{
		RgbLog.Evidence("support/protocol:" + Id + ":summary", "aura:protocol-summary:" + Id, "aura protocol summary device=" + Id + " instance=" + _diagnosticInstance + " apply=" + _diagnosticApplySequence + " revision=" + _diagnosticRevision + " generation=" + _diagnosticGeneration + " driver_age_ms=" + Age(now, _diagnosticCreatedAt) + " reset_age_ms=" + Age(now, _diagnosticResetAt) + " last_reinit=" + (_diagnosticLastReinit?.ToString() ?? "none") + " outcome=" + _outcome.ToString() + " kind=" + kind.ToString() + " health=" + _port.Health.ToString() + " mode_authority=transport_cache physical_state=unverified readback=not_sampled", _diagnosticApplyError);
	}

	private void ReportChannel(ChannelDiagnostic d, string type, int index)
	{
		string text = ((d.Packets == 0L) ? "none" : (d.LastResult?.ToString() ?? "exception"));
		RgbLog.Info("aura channel timing device=" + Id + " type=" + type + " channel=" + index + " packets=" + d.Packets + " completed=" + d.Completed + " cache_skips=" + d.CacheSkips + " send_ms=" + d.Milliseconds + " max_ms=" + d.MaxMilliseconds + " last=" + text + " operation=" + d.LastOperation + " chunk=" + d.LastChunk + " final_apply=" + d.LastApply);
		ReportProtocol(d, type, index);
		d.Reset();
	}

	private void ReportProtocol(ChannelDiagnostic d, string type, int index)
	{
		long nowMs = _diagnosticClock.NowMs;
		int num = ((type == "entry") ? index : _channels[index].EffCh);
		string text = ((d.TotalPackets == 0L) ? "none" : (d.LatestResult?.ToString() ?? "exception"));
		string text2 = ((!d.FirstFailureSet) ? "none" : (d.FirstFailureResult?.ToString() ?? "exception"));
		string text3 = ((!d.FirstNonOkSet) ? "none" : (d.FirstNonOkResult?.ToString() ?? "exception"));
		string text4;
		if (type == "entry")
		{
			text4 = ((_effState[num] == -1) ? "none" : "mode");
		}
		else if (_frameShadow[index] != null)
		{
			text4 = "frame";
		}
		else
		{
			text4 = ((_hwShadow[index] != null) ? "hardware" : "none");
		}
		long at = ((type == "entry") ? _modeCachedAt[num] : d.CachedAt);
		long num2 = ((type == "entry") ? _modeCachedApply[num] : d.CachedSequence);
		RgbLog.Evidence("support/protocol:" + Id + ":" + type + index, "aura:protocol-channel:" + Id + ":" + type + index, "aura protocol state device=" + Id + " type=" + type + " channel=" + index + " effect=" + num + " instance=" + _diagnosticInstance + " apply=" + _diagnosticApplySequence + " revision=" + _diagnosticRevision + " generation=" + _diagnosticGeneration + " mode_cache=" + ((_effState[num] == -1) ? "unknown" : _effState[num].ToString("X2")) + " mode_cache_age_ms=" + Age(nowMs, _modeCachedAt[num]) + " cache=" + text4 + " cache_apply=" + num2 + " cache_age_ms=" + Age(nowMs, at) + " attempts=" + d.TotalPackets + " accepted=" + d.TotalAccepted + " completed=" + d.TotalCompleted + " cache_skips=" + d.TotalCacheSkips + " last=" + text + " operation=" + d.LatestOperation + " chunk=" + d.LatestChunk + " last_apply=" + d.LastSequence + " last_generation=" + d.LastGeneration + " attempt_age_ms=" + Age(nowMs, d.LastAttemptAt) + " accepted_age_ms=" + Age(nowMs, d.LastAcceptedAt) + " first_non_ok=" + text3 + " first_non_ok_apply=" + d.FirstNonOkSequence + " first_failure=" + text2 + " first_failure_operation=" + d.FirstFailureOperation + " first_failure_chunk=" + d.FirstFailureChunk + " first_failure_apply=" + d.FirstFailureSequence + " first_failure_generation=" + d.FirstFailureGeneration + " first_failure_age_ms=" + (d.FirstFailureSet ? Age(nowMs, d.FirstFailureAt) : (-1)) + " exception_type=" + d.LatestException + " first_failure_exception=" + d.FirstFailureException + " physical_state=unverified", d.LastSequence == _diagnosticApplySequence && IsProtocolError(d.LatestResult, d.LatestException != "none"));
	}

	private static long Age(long now, long at)
	{
		if (at != long.MinValue)
		{
			return Math.Max(0L, now - at);
		}
		return -1L;
	}

	internal static bool IsProtocolError(TxResult? result, bool exception = false)
	{
		bool flag = exception;
		if (!flag)
		{
			bool flag2;
			switch (result)
			{
			case TxResult.Nack:
			case TxResult.Timeout:
			case TxResult.BusError:
			case TxResult.ShapeRefused:
			case TxResult.TransportClosed:
			case TxResult.ProgrammingError:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	private static HwMode ChannelMode(Channel ch, RgbHwIntent[] hw, out bool mixed)
	{
		mixed = false;
		HwMode hwMode = HwMode.Off;
		for (int i = ch.FirstZone; i < ch.FirstZone + ch.ZoneCount; i++)
		{
			HwMode mode = hw[i].Mode;
			if (mode != HwMode.Off)
			{
				if (hwMode == HwMode.Off)
				{
					hwMode = mode;
				}
				else if (mode != hwMode)
				{
					mixed = true;
				}
			}
		}
		return hwMode;
	}

	private Rgb8[] SlotColours(Channel ch, RgbHwIntent[] hw)
	{
		int num = ((!ch.IsFixed) ? 1 : ch.LedCount);
		Rgb8[] array = new Rgb8[num];
		int num2 = 0;
		for (int i = ch.FirstZone; i < ch.FirstZone + ch.ZoneCount; i++)
		{
			if (num2 >= num)
			{
				break;
			}
			Rgb8 rgb = HwColour(hw[i]);
			int num3 = ((num == 1) ? 1 : _zones[i].LedCount);
			for (int j = 0; j < num3; j++)
			{
				if (num2 >= num)
				{
					break;
				}
				array[num2++] = rgb;
			}
		}
		return array;
	}

	private Rgb8[] FallbackLeds(Channel ch, RgbHwIntent[] hw)
	{
		Rgb8[] array = new Rgb8[ch.LedCount];
		int num = 0;
		for (int i = ch.FirstZone; i < ch.FirstZone + ch.ZoneCount; i++)
		{
			Rgb8 rgb = HwColour(hw[i]);
			for (int j = 0; j < _zones[i].LedCount; j++)
			{
				if (num >= array.Length)
				{
					break;
				}
				array[num++] = rgb;
			}
		}
		return array;
	}

	private static Rgb8 HwColour(RgbHwIntent i)
	{
		if (i.Mode != HwMode.Off)
		{
			return AsusAuraUsbPackets.Scale(i.Color, i.Bright);
		}
		return Rgb8.Black;
	}

	private static byte[] Concat(List<byte[]> packets)
	{
		int num = 0;
		foreach (byte[] packet in packets)
		{
			num += packet.Length;
		}
		byte[] array = new byte[num];
		int num2 = 0;
		foreach (byte[] packet2 in packets)
		{
			packet2.CopyTo(array, num2);
			num2 += packet2.Length;
		}
		return array;
	}

	private void ResetDarkActivation(string reason)
	{
		if (_darkAttempted)
		{
			_darkAttempted = false;
			_darkStage = "ready";
			LogDarkActivation("rearmed", reason);
		}
	}

	private bool DarkAuthority(long? epoch)
	{
		bool flag = !_deviceClosed && epoch.HasValue && _refreshHold != null && _refreshHold.Policy == RgbPolicy.Animate && _refreshHold.Epoch == epoch;
		if (flag)
		{
			DeviceHealthState health = _port.Health;
			bool flag2 = (uint)(health - 1) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	private void TryDarkActivation(ReadOnlySpan<Rgb8> frame, long? epoch, bool animate)
	{
		if (_darkAttempted)
		{
			return;
		}
		AsusAuraUsbDarkProfile? darkProfile = _layout.DarkProfile;
		if (darkProfile == null || !darkProfile.Allows(_layout, _outLen) || !animate)
		{
			return;
		}
		bool flag = false;
		ReadOnlySpan<Rgb8> readOnlySpan = frame;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			Rgb8 rgb = readOnlySpan[i];
			if (rgb.R != 0 || rgb.G != 0 || rgb.B != 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!DarkAuthority(epoch))
		{
			RefuseDarkActivation("authority_changed_before_pair");
			return;
		}
		_darkAttempted = true;
		_darkStage = "incomplete";
		try
		{
			byte[] array = new byte[2] { 1, 0 };
			foreach (byte b in array)
			{
				if (!DarkAuthority(epoch))
				{
					RefuseDarkActivation("authority_changed_between_commands");
					return;
				}
				if (SendObserved(AsusAuraUsbPackets.Enable(b), _darkDiagnostic, "dark_enable", (b == 1) ? 1 : 2) != TxResult.Ok)
				{
					LogDarkActivation("incomplete", "send_" + (_lastResult?.ToString() ?? "unknown"));
					return;
				}
			}
			_darkStage = "transport_complete";
			LogDarkActivation(_darkStage, "both_commands_accepted");
		}
		catch
		{
			LogDarkActivation("incomplete", "exception_" + _darkDiagnostic.LatestException);
			throw;
		}
	}

	private void RefuseDarkActivation(string reason)
	{
		_lastResult = TxResult.Held;
		_diagnosticApplyFailed = true;
		LogDarkActivation("incomplete", reason);
	}

	private void LogDarkActivation(string stage, string reason)
	{
		RgbLog.Evidence("support/protocol:" + Id + ":dark-activation", "aura:dark-activation:" + Id + ":" + _diagnosticInstance + ":" + stage + ":" + reason, "aura dark activation device=" + Id + " instance=" + _diagnosticInstance + " generation=" + _diagnosticGeneration + " stage=" + stage + " state=" + _darkStage + " reason=" + reason + " profile=" + ((_layout.DarkProfile == null) ? "none" : "19af-ar32-0309-table60-v1") + " attempted=" + _darkAttempted + " attempts=" + _darkDiagnostic.TotalPackets + " accepted=" + _darkDiagnostic.TotalAccepted + " revision=" + _diagnosticRevision + " dark_state=unknown physical_state=unverified readback=not_sampled explicit_save=false", stage == "incomplete");
	}

	private void ResetDirectRefresh(RgbReinitReason reason)
	{
		if (reason != RgbReinitReason.GameEdge)
		{
			CancelDirectRefresh("reinit_" + reason);
			_refreshArmed = true;
			_refreshStartedAt = long.MinValue;
			_refreshAttempts = 0;
		}
	}

	private void CancelDirectRefresh(string reason)
	{
		if (_refreshNextAt != long.MinValue)
		{
			LogDirectRefresh("cancelled", reason);
		}
		_refreshNextAt = long.MinValue;
	}

	private void PrepareDirectRefresh()
	{
		_refreshAttempt = false;
		if (_layout.BoundedDirectRefresh && _refreshArmed)
		{
			HoldGate? refreshHold = _refreshHold;
			if (refreshHold != null && refreshHold.Policy == RgbPolicy.Animate)
			{
				long nowMs = _diagnosticClock.NowMs;
				if (_refreshStartedAt == long.MinValue)
				{
					_refreshStartedAt = nowMs;
					_refreshNextAt = nowMs + 5000;
					LogDirectRefresh("armed", "first_direct_frame");
					return;
				}
				long num = _refreshStartedAt + 30000;
				if (nowMs > num || _refreshAttempts >= 6)
				{
					CancelDirectRefresh("budget_exhausted");
					_refreshArmed = false;
				}
				else if (_refreshNextAt == long.MinValue)
				{
					_refreshNextAt = ((nowMs + 5000 <= num) ? (nowMs + 5000) : long.MinValue);
				}
				else if (nowMs >= _refreshNextAt)
				{
					_refreshAttempts++;
					_refreshAttempt = true;
					_refreshNextAt = ((_refreshAttempts < 6 && nowMs + 5000 <= num) ? (nowMs + 5000) : long.MinValue);
					Array.Fill(_effState, -1);
					Array.Fill(_modeCachedAt, long.MinValue);
					Array.Clear(_modeCachedApply);
					Array.Clear(_frameShadow);
					Array.Clear(_hwShadow);
					ChannelDiagnostic[] channelDiagnostics = _channelDiagnostics;
					for (int i = 0; i < channelDiagnostics.Length; i++)
					{
						channelDiagnostics[i].CachedAt = long.MinValue;
					}
					_diagnosticGeneration++;
					_diagnosticStateChanged = true;
					LogDirectRefresh("attempt", "mode_and_full_current_frame");
				}
				return;
			}
		}
		CancelDirectRefresh("policy");
	}

	private void CompleteDirectRefresh()
	{
		if (_refreshAttempt)
		{
			_refreshAttempt = false;
			LogDirectRefresh("result", _outcome.ToString());
		}
	}

	private void LogDirectRefresh(string stage, string reason)
	{
		RgbLog.Evidence("support/protocol:" + Id + ":direct-refresh", "aura:direct-refresh:" + Id + ":" + stage + ":" + _refreshAttempts, "aura direct refresh device=" + Id + " instance=" + _diagnosticInstance + " generation=" + _diagnosticGeneration + " stage=" + stage + " reason=" + reason + " attempt=" + _refreshAttempts + " max_attempts=" + 6 + " window_ms=" + 30000 + " elapsed_ms=" + ((_refreshStartedAt == long.MinValue) ? 0 : Math.Max(0L, _diagnosticClock.NowMs - _refreshStartedAt)) + " next_in_ms=" + ((_refreshNextAt == long.MinValue) ? (-1) : Math.Max(0L, _refreshNextAt - _diagnosticClock.NowMs)) + " revision=" + _diagnosticRevision + " accepted_packets=" + _acceptedPackets + " transport_only=true physical_state=unverified readback=not_sampled");
	}
}
