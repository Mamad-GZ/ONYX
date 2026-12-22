using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairCommanderCoreDevice : IRgbDevice, IRgbDeviceExtras, IRgbPortControl, IRgbFrameDropSource, IRgbFrameOutcomeSource, IRgbOwnedSessionRestoration
{
	internal const int KeepAliveMs = 5000;

	private readonly HidPort _port;

	private readonly CorsairCommanderCoreProfile _profile;

	private RgbFrameOutcome _outcome;

	private readonly ICorsairCommanderCoreGuard _guard;

	private readonly IRgbClock _clock;

	private readonly CorsairCommanderCoreTiming _timing;

	private readonly int[] _counts;

	private readonly RgbZone[] _zones;

	private Rgb8[]? _last;

	private long _lastSent = long.MinValue;

	private long _retryAt = long.MinValue;

	private bool _configured;

	private volatile bool _failed;

	private volatile bool _closed;

	private int _mutexWaits;

	private readonly CorsairCommanderCoreSession? _session;

	private readonly RgbDriverContext? _context;

	private readonly string _fieldLine;

	private long _lastRevision;

	private volatile bool _sessionReleaseRequested;

	public bool HasOwnedSession => _session?.Pending ?? false;

	private bool ReleaseRequested
	{
		get
		{
			bool flag = _sessionReleaseRequested;
			bool flag2;
			if (!flag)
			{
				RgbPolicy? rgbPolicy = _context?.Hold.Policy;
				if (rgbPolicy.HasValue)
				{
					RgbPolicy valueOrDefault = rgbPolicy.GetValueOrDefault();
					if ((uint)(valueOrDefault - 1) <= 1u)
					{
						flag2 = true;
						goto IL_004f;
					}
				}
				flag2 = false;
				goto IL_004f;
			}
			goto IL_0051;
			IL_004f:
			flag = flag2;
			goto IL_0051;
			IL_0051:
			return flag;
		}
	}

	private int MaintenanceMs
	{
		get
		{
			if (_session != null)
			{
				return 1000;
			}
			return 5000;
		}
	}

	public string Id => _port.DeviceId;

	public RgbFamily Family => RgbFamily.CorsairCommanderCore;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "corsair";

	public string Name => "Corsair Commander " + _profile.Name + " RGB";

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => this;

	public string FieldLine => _fieldLine + ((_session == null) ? "" : (" guarded_ticket238=true session=" + _session.State));

	public RgbFanInfo? Fans => new RgbFanInfo("corsair", _counts.Skip(1).Count((int n) => n > 0), _zones.Length);

	public IReadOnlyList<string> NamedZones => Array.Empty<string>();

	public DeviceHealthState Health
	{
		get
		{
			if (_port.Health != DeviceHealthState.Lost)
			{
				if (!_closed && !_failed)
				{
					return _port.Health;
				}
				return DeviceHealthState.Disabled;
			}
			return DeviceHealthState.Lost;
		}
	}

	public void RequestSessionRelease(bool requested)
	{
		if (_session != null)
		{
			_sessionReleaseRequested = requested;
		}
	}

	internal CorsairCommanderCoreDevice(HidPort port, ICorsairCommanderCoreGuard guard, IRgbClock clock, int[] counts, string firmware, CorsairCommanderCoreProfile? profile = null, CorsairCommanderCorePolicy? sessionPolicy = null, ICorsairCoreJournal? journal = null, CorsairCoreReceipt? receipt = null, RgbDriverContext? context = null, Action<int>? wait = null)
	{
		CorsairCommanderCoreDevice corsairCommanderCoreDevice = this;
		_profile = profile ?? CorsairCommanderCoreProfile.Original;
		_port = port;
		_guard = guard;
		_clock = clock;
		_counts = (int[])counts.Clone();
		_timing = new CorsairCommanderCoreTiming(clock, port.DeviceId);
		_context = context;
		if (sessionPolicy != null && journal != null && CorsairCommanderCoreProtocol.Ticket238(_profile, firmware, counts))
		{
			_session = new CorsairCommanderCoreSession(CorsairCoreReceipt.Key(port.Info.Path), port.DeviceId, journal, receipt, sessionPolicy, clock, SessionExchange, (bool fresh) => context?.CorsairOwnershipAllowed?.Invoke(corsairCommanderCoreDevice.Id, fresh) ?? true, wait ?? new Action<int>(Thread.Sleep));
		}
		Caps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 0, StreamKeepAlive: false, MaintenanceMs);
		_zones = (from z in counts.Select((int count, int channel) => new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, channel, count))
			where z.LedCount > 0
			select z).ToArray();
		_fieldLine = "commander_core identity id=" + Id + " pid=" + _profile.Pid.ToString("X4") + " firmware=" + firmware + " report_out=" + _profile.ReportLength + " report_in=" + port.Info.InputLen + " pump=capellix channels=7 leds=" + string.Join(",", counts) + " wire_stride=" + counts[0] + "+6x34 rgb_only=true cooling_writes=0 keepalive_ms=" + MaintenanceMs;
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public bool BeginBurst(long revision)
	{
		if (!_failed && !_closed)
		{
			return _port.BeginBurst(revision);
		}
		return false;
	}

	public bool BeginBurst(RgbOutput output)
	{
		if (!_failed && !_closed)
		{
			return _port.BeginBurst(output);
		}
		return false;
	}

	public void EndBurst()
	{
		_port.EndBurst();
	}

	public bool TakeFrameDrop(out long retryAtMs)
	{
		retryAtMs = _retryAt;
		_retryAt = long.MinValue;
		return retryAtMs != long.MinValue;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		DeviceHealthState health = Health;
		if ((uint)(health - 1) > 1u)
		{
			return;
		}
		Rgb8[] array = ((output.Kind == RgbOutputKind.Off) ? new Rgb8[_counts.Sum()] : output.Frame);
		RgbOutputKind kind = output.Kind;
		bool flag = (uint)kind <= 1u;
		if (!flag || array.Length != _counts.Sum())
		{
			RgbLog.Once("commander-core:frame:" + Id, "commander_core frame rejected id=" + Id + " reason=length_or_kind");
			return;
		}
		if (_session != null)
		{
			ApplyGuarded(output, array);
			return;
		}
		bool flag2 = _configured && _last != null && _last.AsSpan().SequenceEqual(array);
		if (flag2 && _clock.NowMs - _lastSent < 5000)
		{
			_retryAt = _lastSent + 5000;
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		_retryAt = long.MinValue;
		long nowMs = _clock.NowMs;
		if (!_guard.TryEnter())
		{
			RgbLog.Once("commander-core:busy:" + Id, "commander_core waiting id=" + Id + " reason=corsair_mutex retry_ms=500");
			if (++_mutexWaits >= 8)
			{
				Fail("mutex_wait_limit");
				return;
			}
			_retryAt = _clock.NowMs + 500;
			_outcome = RgbFrameOutcome.Deferred;
			return;
		}
		bool completed = false;
		RgbLog.BeginDefer();
		try
		{
			_mutexWaits = 0;
			if (flag2)
			{
				if (!Exchange(CorsairCommanderCoreProtocol.Firmware(), "keepalive"))
				{
					return;
				}
				byte[][] array2 = CorsairCommanderCoreProtocol.FramePackets(_counts, array, _profile);
				foreach (byte[] packet in array2)
				{
					if (!Exchange(packet, "rgb_keepalive"))
					{
						return;
					}
				}
			}
			else
			{
				if (!_configured)
				{
					if (!Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "rgb_topology_wake") || !Exchange(CorsairCommanderCoreProtocol.Open(30), "rgb_topology_open") || !Exchange(CorsairCommanderCoreProtocol.Topology(), "rgb_topology") || !Exchange(CorsairCommanderCoreProtocol.CloseEndpoint(), "rgb_topology_close") || !Exchange(CorsairCommanderCoreProtocol.Mode(software: true), "rgb_software"))
					{
						return;
					}
					_configured = true;
					RgbLog.Once("commander-core:software:" + Id, "commander_core acquired id=" + Id + " topology=capellix_6ql_rgb cooling_writes=0");
				}
				byte[][] array2 = CorsairCommanderCoreProtocol.FramePackets(_counts, array, _profile);
				foreach (byte[] packet2 in array2)
				{
					if (!Exchange(packet2, "rgb_frame"))
					{
						return;
					}
				}
				_last = array.ToArray();
			}
			_lastSent = _clock.NowMs;
			completed = true;
			_outcome = ((!flag2) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
		}
		finally
		{
			_guard.Exit();
			RgbLog.EndDefer();
			_timing.Summary(flag2 ? "keepalive" : "frame", nowMs, completed);
		}
	}

	private byte[] SessionExchange(byte[] packet, string stage)
	{
		if (!_timing.Send(_port, packet, stage, out byte[] payload, out string reason))
		{
			throw new IOException("commander_core_" + stage + "_" + reason);
		}
		return payload;
	}

	private void ApplyGuarded(RgbOutput output, Rgb8[] colors)
	{
		CorsairCommanderCoreSession session = _session;
		_lastRevision = output.Revision;
		bool releaseRequested = ReleaseRequested;
		bool flag = session.Ready && _last != null && _last.AsSpan().SequenceEqual(colors);
		if ((!releaseRequested & flag) && _clock.NowMs - _lastSent < MaintenanceMs)
		{
			_retryAt = _lastSent + MaintenanceMs;
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		_retryAt = long.MinValue;
		if (!_guard.TryEnter())
		{
			if (++_mutexWaits >= 8)
			{
				Fail("mutex_wait_limit");
				return;
			}
			_retryAt = _clock.NowMs + 500;
			_outcome = RgbFrameOutcome.Deferred;
			return;
		}
		long nowMs = _clock.NowMs;
		bool completed = false;
		RgbLog.BeginDefer();
		try
		{
			_mutexWaits = 0;
			session.BeginOperation();
			if (releaseRequested)
			{
				if (!session.Restore())
				{
					throw new InvalidOperationException("commander_core_hold_restore_pending");
				}
				_configured = false;
				_last = null;
				_outcome = RgbFrameOutcome.CompletedUnchanged;
				completed = true;
				return;
			}
			if (!session.EnsureReady())
			{
				_retryAt = _clock.NowMs + 50;
				_outcome = RgbFrameOutcome.Deferred;
				return;
			}
			session.Monitor();
			if (ReleaseRequested)
			{
				if (!session.Restore())
				{
					throw new InvalidOperationException("commander_core_lifecycle_restore_pending");
				}
				_configured = false;
				_last = null;
				_outcome = RgbFrameOutcome.CompletedUnchanged;
				completed = true;
				return;
			}
			byte[][] array = CorsairCommanderCoreProtocol.FramePackets(_counts, colors, _profile);
			foreach (byte[] packet in array)
			{
				session.Exchange(packet, "session_rgb_frame");
			}
			session.Monitor();
			_configured = true;
			_last = colors.ToArray();
			_lastSent = _clock.NowMs;
			_outcome = ((!flag) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
			completed = true;
		}
		catch (Exception ex)
		{
			bool flag2 = session.Restore();
			Fail(ex.Message + (flag2 ? "_restored" : "_restore_pending"));
		}
		finally
		{
			session.EndOperation();
			_guard.Exit();
			RgbLog.EndDefer();
			_timing.Summary("guarded_frame", nowMs, completed);
		}
	}

	public bool RestoreOwnedState()
	{
		if (_session == null || !_session.Pending)
		{
			return true;
		}
		if (_closed || !_guard.TryEnter())
		{
			return false;
		}
		bool flag = false;
		try
		{
			flag = _port.BeginBurst(_lastRevision);
			if (!flag)
			{
				return false;
			}
			bool flag2 = _session.Restore();
			if (flag2)
			{
				_configured = false;
				_last = null;
			}
			return flag2;
		}
		finally
		{
			if (flag)
			{
				_port.EndBurst();
			}
			_guard.Exit();
		}
	}

	private bool Exchange(byte[] packet, string stage)
	{
		if (_timing.Send(_port, _profile.Resize(packet), stage, out byte[] payload, out string reason))
		{
			if (packet[2] != 2 || _profile.Firmware(payload, out string _))
			{
				return true;
			}
			reason = "firmware_changed";
		}
		Fail(stage + "_" + reason);
		return false;
	}

	private void Fail(string reason)
	{
		_failed = true;
		_retryAt = long.MinValue;
		RgbLog.Once("commander-core:failure:" + Id, "commander_core stopped id=" + Id + " reason=" + reason + " retry=session_latched cooling_writes=0");
	}

	public void Reinit(RgbReinitReason reason)
	{
		if (!_failed && !_closed)
		{
			_session?.Invalidate();
			_configured = false;
			_last = null;
			_lastSent = (_retryAt = long.MinValue);
			RgbLog.Once("commander-core:reinit:" + Id + ":" + reason, "commander_core reinit id=" + Id + " reason=" + reason.ToString() + " writes=0");
		}
	}

	public void Close()
	{
		if (!_closed)
		{
			_closed = true;
			_guard.Dispose();
			_port.Close();
		}
	}
}
