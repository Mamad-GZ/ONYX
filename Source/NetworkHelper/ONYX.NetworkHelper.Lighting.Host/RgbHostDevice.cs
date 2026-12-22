using System;
using System.Collections.Generic;
using System.Threading;
using ONYX.NetworkHelper.Lighting.Drivers;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Host;

internal sealed class RgbHostDevice : IRgbDevice, IRgbPortControl, IRgbOutputObserver
{
	private const int NoReinit = 0;

	internal const long NoRetry = long.MinValue;

	private readonly IRgbClock _clock;

	private readonly Func<bool>? _defer;

	private readonly Action? _onDeferred;

	private int _pendingReinit;

	private int _republish;

	private bool _began;

	private bool _burstDeferred;

	private RgbRuntimeGate _burstGate;

	private RgbOutput? _burstOutput;

	private bool _burstApplyReturned;

	private int _closed;

	private long _sent;

	private long _held;

	private long _deferred;

	private long _retries;

	private long _retryAt = long.MinValue;

	private long _refreshAt = long.MinValue;

	private long _dutyReadyAt = long.MinValue;

	internal int Ordinal;

	internal RgbLedPoint[] Points = Array.Empty<RgbLedPoint>();

	internal RgbScene? PointsScene;

	internal Rgb8[] Scratch = Array.Empty<Rgb8>();

	internal RgbDevicePlan? Plan;

	internal bool PlanValid;

	internal RgbScene? PlanScene;

	internal RgbPolicy PlanPolicy;

	internal int PlanRamFps;

	internal int PlanRamShare;

	internal int RamDutyPct = 25;

	internal bool PlanPremium;

	internal int IntervalMs;

	internal long NextFrameMs;

	internal long NextKeepAliveMs;

	internal RgbOutput? LastComposed;

	internal bool PlanLogPending;

	internal long NextPlanLogMs = long.MinValue;

	internal bool NeedPublish;

	internal bool ConflictChecked;

	public volatile bool Yielded;

	public volatile string? YieldSource;

	internal volatile string? OwnershipHold;

	internal long StrictOwnerClearAt = long.MaxValue;

	public volatile bool Removed;

	internal Action? EngineWake;

	internal Func<RgbOutput, bool>? LifecycleOutputAllowed;

	internal long LifecycleArrivalAtMs = long.MinValue;

	internal long LifecycleArrivalFadeAtMs = long.MinValue;

	internal RgbScene? LifecycleArrivalSource;

	internal RgbScene? LifecycleArrivalScene;

	internal long LastOffRevision;

	internal RgbFrameOutcome LastOffOutcome;

	internal Action<string, string>? PersistentFault;

	public IRgbDevice Inner { get; }

	public RgbHostLane Lane { get; }

	public HidPort? HidPort { get; }

	public string? HidPath { get; }

	public IReadOnlyList<RgbGroup> Groups { get; }

	public long Sent => Interlocked.Read(in _sent);

	internal RgbFrameTelemetry Telemetry { get; } = new RgbFrameTelemetry();

	internal RgbRuntimeEvidence RuntimeEvidence { get; } = new RgbRuntimeEvidence();

	public long HeldByHost => Interlocked.Read(in _held);

	public long Deferred => Interlocked.Read(in _deferred);

	public long Retries => Interlocked.Read(in _retries);

	internal long RetryAtMs => Interlocked.Read(in _retryAt);

	internal long RefreshAtMs => Interlocked.Read(in _refreshAt);

	internal long RamDutyReadyAtMs => Interlocked.Read(in _dutyReadyAt);

	public string Id => Inner.Id;

	public RgbFamily Family => Inner.Family;

	public RgbBusKind Bus => Inner.Bus;

	public string Brand => Inner.Brand;

	public string Name => Inner.Name;

	public RgbDeviceCaps Caps => Inner.Caps;

	public IReadOnlyList<RgbZone> Zones => Inner.Zones;

	public IRgbPortControl Port => this;

	public string FieldLine => Inner.FieldLine;

	public DeviceHealthState Health => Inner.Port.Health;

	public RgbHostDevice(IRgbDevice inner, RgbHostLane lane, IRgbClock clock, Func<bool>? defer = null, HidPort? hidPort = null, string? hidPath = null, Action? onDeferred = null)
	{
		Inner = inner ?? throw new ArgumentNullException("inner");
		Lane = lane;
		_clock = clock;
		_defer = defer;
		_onDeferred = onDeferred;
		HidPort = hidPort;
		HidPath = hidPath;
		List<RgbGroup> list = new List<RgbGroup>();
		foreach (RgbZone zone in inner.Zones)
		{
			if (!list.Contains(zone.Group))
			{
				list.Add(zone.Group);
			}
		}
		Groups = list.AsReadOnly();
	}

	public void OutputDequeued(RgbOutput output, long nowUs)
	{
		Telemetry.Dequeued(output, nowUs);
	}

	public void OutputSkipped(RgbOutput output, RgbFrameOutcome outcome)
	{
		if (outcome == RgbFrameOutcome.Held && _burstDeferred)
		{
			outcome = RgbFrameOutcome.Deferred;
		}
		Telemetry.Completed(outcome, 0L, applyReturned: false);
		ObserveRuntime(output, RgbRuntimeStage.Skipped, RuntimeGate((outcome == RgbFrameOutcome.Failed) ? RgbRuntimeGate.Unusable : _burstGate), outcome, returned: false, 0L);
	}

	private RgbRuntimeGate RuntimeGate(RgbRuntimeGate fallback)
	{
		if (!Removed)
		{
			if (!Yielded)
			{
				if (OwnershipHold == null)
				{
					return fallback;
				}
				return RgbRuntimeGate.OwnershipHold;
			}
			return RgbRuntimeGate.Yielded;
		}
		return RgbRuntimeGate.Removed;
	}

	private void ObserveRuntime(RgbOutput output, RgbRuntimeStage stage, RgbRuntimeGate gate, RgbFrameOutcome outcome, bool returned, long applyUs, int reinitMask = 0, string? exceptionType = null, int exceptionHResult = 0)
	{
		try
		{
			if (RuntimeEvidence.Complete(output, _clock.NowMs, stage, gate, outcome, returned, applyUs, Health, reinitMask, exceptionType, exceptionHResult))
			{
				EngineWake?.Invoke();
			}
		}
		catch
		{
		}
	}

	internal bool TakeRepublish()
	{
		return Interlocked.Exchange(ref _republish, 0) != 0;
	}

	internal bool TakeRetry(long seen)
	{
		if (seen != long.MinValue)
		{
			return Interlocked.CompareExchange(ref _retryAt, long.MinValue, seen) == seen;
		}
		return false;
	}

	internal bool TakeRefresh(long seen)
	{
		if (seen != long.MinValue)
		{
			return Interlocked.CompareExchange(ref _refreshAt, long.MinValue, seen) == seen;
		}
		return false;
	}

	private void NoteOutputRefresh()
	{
		if (Inner is IRgbOutputRefreshSource { NextRefreshAtMs: var nextRefreshAtMs } && Interlocked.Exchange(ref _refreshAt, nextRefreshAtMs) != nextRefreshAtMs)
		{
			EngineWake?.Invoke();
		}
	}

	private bool NoteFrameDrop()
	{
		if (!(Inner.Port is IRgbFrameDropSource rgbFrameDropSource) || !rgbFrameDropSource.TakeFrameDrop(out var retryAtMs))
		{
			return false;
		}
		if (retryAtMs == long.MinValue)
		{
			retryAtMs = _clock.NowMs + 1;
		}
		Interlocked.Exchange(ref _retryAt, retryAtMs);
		Interlocked.Increment(ref _retries);
		EngineWake?.Invoke();
		return true;
	}

	internal void ApplyInBurst(RgbOutput output)
	{
		Telemetry.Dequeued(output, _clock.NowUs);
		DeviceHealthState health = Health;
		if ((uint)(health - 3) <= 2u)
		{
			Telemetry.Completed(RgbFrameOutcome.Failed, 0L, applyReturned: false);
			ObserveRuntime(output, RgbRuntimeStage.Skipped, RgbRuntimeGate.Unusable, RgbFrameOutcome.Failed, returned: false, 0L);
			return;
		}
		if (!BeginBurst(output))
		{
			OutputSkipped(output, RgbFrameOutcome.Held);
			return;
		}
		try
		{
			Apply(output);
		}
		finally
		{
			EndBurst();
		}
	}

	public void Apply(RgbOutput output)
	{
		long nowMs = _clock.NowMs;
		long nowUs = _clock.NowUs;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int pending = 0;
		try
		{
			if (!Yielded && !Removed && OwnershipHold == null)
			{
				Func<RgbOutput, bool>? lifecycleOutputAllowed = LifecycleOutputAllowed;
				if (lifecycleOutputAllowed == null || lifecycleOutputAllowed(output))
				{
					flag3 = true;
					ApplyPendingReinit(out pending);
					flag3 = false;
					if (!Yielded && !Removed && OwnershipHold == null)
					{
						Func<RgbOutput, bool>? lifecycleOutputAllowed2 = LifecycleOutputAllowed;
						if (lifecycleOutputAllowed2 == null || lifecycleOutputAllowed2(output))
						{
							flag = true;
							Inner.Apply(output);
							flag2 = true;
							_burstApplyReturned = true;
							Interlocked.Increment(ref _sent);
							bool flag4 = NoteFrameDrop();
							RgbFrameOutcome rgbFrameOutcome = ((Inner is IRgbFrameOutcomeSource rgbFrameOutcomeSource) ? rgbFrameOutcomeSource.TakeFrameOutcome() : RgbFrameOutcome.Unknown);
							DeviceHealthState health = Health;
							bool flag5 = (uint)(health - 3) <= 2u;
							if (flag5 && rgbFrameOutcome != RgbFrameOutcome.Partial)
							{
								rgbFrameOutcome = RgbFrameOutcome.Failed;
							}
							else if (flag4 && rgbFrameOutcome != RgbFrameOutcome.Partial)
							{
								rgbFrameOutcome = RgbFrameOutcome.Deferred;
							}
							if (rgbFrameOutcome == RgbFrameOutcome.Partial && output.Kind == RgbOutputKind.Off)
							{
								// a partially-applied OFF frame leaves some LEDs lit (multi-page
								// RAM writes can fail midway); schedule an immediate re-assert so
								// the off state actually completes - the exit flush waits for
								// pending retries, so this also gates app-quit teardown
								Interlocked.Exchange(ref _retryAt, _clock.NowMs + 15);
								EngineWake?.Invoke();
							}
							if (Inner is IRgbPersistentFault rgbPersistentFault)
							{
								string text = rgbPersistentFault.TakeFault();
								if (text != null)
								{
									PersistentFault?.Invoke(Id, text);
								}
							}
							Telemetry.Completed(rgbFrameOutcome, Math.Max(0L, _clock.NowUs - nowUs), applyReturned: true);
							ObserveRuntime(output, RgbRuntimeStage.ApplyReturned, RgbRuntimeGate.None, rgbFrameOutcome, returned: true, Math.Max(0L, _clock.NowUs - nowUs), pending);
							if (output.Kind == RgbOutputKind.Off)
							{
								LastOffOutcome = rgbFrameOutcome;
								Interlocked.Exchange(ref LastOffRevision, output.Revision);
							}
							return;
						}
					}
					Telemetry.Completed(RgbFrameOutcome.Held, Math.Max(0L, _clock.NowUs - nowUs), applyReturned: false);
					ObserveRuntime(output, RgbRuntimeStage.Skipped, RuntimeGate(RgbRuntimeGate.Lifecycle), RgbFrameOutcome.Held, returned: false, Math.Max(0L, _clock.NowUs - nowUs), pending);
					return;
				}
			}
			Telemetry.Completed(RgbFrameOutcome.Held, Math.Max(0L, _clock.NowUs - nowUs), applyReturned: false);
			ObserveRuntime(output, RgbRuntimeStage.Skipped, RuntimeGate(RgbRuntimeGate.Lifecycle), RgbFrameOutcome.Held, returned: false, Math.Max(0L, _clock.NowUs - nowUs));
		}
		catch (Exception ex)
		{
			Telemetry.Completed(RgbFrameOutcome.Failed, Math.Max(0L, _clock.NowUs - nowUs), applyReturned: false);
			RgbHostDevice rgbHostDevice = this;
			RgbOutput output2 = output;
			RgbRuntimeStage stage;
			if (flag3)
			{
				stage = RgbRuntimeStage.ReinitException;
			}
			else
			{
				stage = ((flag && !flag2) ? RgbRuntimeStage.ApplyException : RgbRuntimeStage.HostException);
			}
			rgbHostDevice.ObserveRuntime(output2, stage, RgbRuntimeGate.None, RgbFrameOutcome.Failed, flag2, Math.Max(0L, _clock.NowUs - nowUs), pending, ex.GetType().Name, ex.HResult);
			throw;
		}
		finally
		{
			if (flag)
			{
				NoteOutputRefresh();
				long num = Math.Max(0L, _clock.NowMs - nowMs);
				Lane.RecordApply(num);
				long num2 = nowMs + num * 100 / Math.Max(1, RamDutyPct);
				if (num2 > Interlocked.Read(in _dutyReadyAt))
				{
					Interlocked.Exchange(ref _dutyReadyAt, num2);
				}
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		Interlocked.Or(ref _pendingReinit, ReinitBit(reason));
		RuntimeEvidence.ReinitRequested(reason);
	}

	private static int ReinitBit(RgbReinitReason reason)
	{
		return 1 << (int)reason;
	}

	private void ApplyPendingReinit(out int pending)
	{
		pending = Interlocked.Exchange(ref _pendingReinit, 0);
		if (pending == 0)
		{
			return;
		}
		if ((pending & ReinitBit(RgbReinitReason.Reenumerated)) != 0)
		{
			ReinitInner(RgbReinitReason.Reenumerated);
			return;
		}
		if ((pending & ReinitBit(RgbReinitReason.ReOwn)) != 0)
		{
			ReinitInner(RgbReinitReason.ReOwn);
		}
		else if ((pending & ReinitBit(RgbReinitReason.Resume)) != 0)
		{
			ReinitInner(RgbReinitReason.Resume);
		}
		else if ((pending & ReinitBit(RgbReinitReason.GameEdge)) != 0)
		{
			ReinitInner(RgbReinitReason.GameEdge);
		}
		if ((pending & ReinitBit(RgbReinitReason.Takeover)) != 0)
		{
			ReinitInner(RgbReinitReason.Takeover);
		}
		void ReinitInner(RgbReinitReason reason)
		{
			Inner.Reinit(reason);
			RuntimeEvidence.ReinitReturned(reason);
		}
	}

	internal bool RestoreBeforeClose()
	{
		if (Volatile.Read(in _closed) != 0 || Yielded || Removed || OwnershipHold != null)
		{
			return false;
		}
		if (!(Inner is IRgbOwnedSessionRestoration rgbOwnedSessionRestoration))
		{
			return true;
		}
		try
		{
			bool flag = rgbOwnedSessionRestoration.RestoreOwnedState();
			if (!flag)
			{
				RgbLog.Info("commander_core shutdown restore pending id=" + Id + " journal=retained");
			}
			return flag;
		}
		catch (Exception ex)
		{
			RgbLog.Info("commander_core shutdown restore pending id=" + Id + " reason=" + ex.GetType().Name + " journal=retained");
			return false;
		}
	}

	public void Close()
	{
		if (Interlocked.Exchange(ref _closed, 1) != 0)
		{
			return;
		}
		try
		{
			Inner.Close();
		}
		catch (Exception ex)
		{
			RgbLog.Once("host:close:" + Id, "close " + Id + " failed " + ex.GetType().Name);
		}
	}

	public bool BeginBurst(long revision)
	{
		return BeginBurstCore(revision, null);
	}

	public bool BeginBurst(RgbOutput output)
	{
		return BeginBurstCore(output.Revision, output);
	}

	private bool BeginBurstCore(long revision, RgbOutput? output)
	{
		_began = false;
		_burstDeferred = false;
		_burstGate = RgbRuntimeGate.PortHeld;
		_burstOutput = output;
		_burstApplyReturned = false;
		if (Yielded || Removed || OwnershipHold != null)
		{
			Interlocked.Increment(ref _held);
			return false;
		}
		if (_defer != null && _defer())
		{
			_burstDeferred = true;
			_burstGate = RgbRuntimeGate.NvDeferred;
			Interlocked.Increment(ref _deferred);
			Interlocked.Exchange(ref _republish, 1);
			_onDeferred?.Invoke();
			return false;
		}
		try
		{
			_began = ((output == null) ? Inner.Port.BeginBurst(revision) : Inner.Port.BeginBurst(output));
		}
		catch (Exception ex)
		{
			if (output != null)
			{
				ObserveRuntime(output, RgbRuntimeStage.PortBeginException, RgbRuntimeGate.None, RgbFrameOutcome.Failed, returned: false, 0L, 0, ex.GetType().Name, ex.HResult);
			}
			_burstOutput = null;
			throw;
		}
		if (!_began)
		{
			_burstDeferred = NoteFrameDrop();
			_burstGate = (_burstDeferred ? RgbRuntimeGate.PortDeferred : RgbRuntimeGate.PortHeld);
			if (_burstDeferred)
			{
				Interlocked.Increment(ref _deferred);
			}
			else
			{
				Interlocked.Increment(ref _held);
			}
			_burstOutput = null;
		}
		return _began;
	}

	public void EndBurst()
	{
		if (!_began)
		{
			return;
		}
		_began = false;
		try
		{
			Inner.Port.EndBurst();
		}
		catch (Exception ex)
		{
			RgbOutput burstOutput = _burstOutput;
			if (burstOutput != null)
			{
				ObserveRuntime(burstOutput, RgbRuntimeStage.PortEndException, RgbRuntimeGate.None, RgbFrameOutcome.Failed, _burstApplyReturned, 0L, 0, ex.GetType().Name, ex.HResult);
			}
			throw;
		}
		finally
		{
			_burstOutput = null;
		}
	}
}
