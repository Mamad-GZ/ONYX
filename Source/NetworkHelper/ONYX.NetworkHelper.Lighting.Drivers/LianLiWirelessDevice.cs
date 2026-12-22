using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiWirelessDevice : IRgbDevice, IRgbDeviceExtras, IRgbPortControl, IRgbFrameDropSource, IRgbFrameOutcomeSource, IRgbWirelessStrimer
{
	private sealed class PowerIoLease : IDisposable
	{
		private object? _gate;

		public PowerIoLease(object gate)
		{
			_gate = gate;
		}

		public void Dispose()
		{
			object obj = Interlocked.Exchange(ref _gate, null);
			if (obj != null)
			{
				Monitor.Exit(obj);
			}
		}
	}

	private sealed class LoopBudgetException(int group, int frames, int bytes) : Exception
	{
		public int Group { get; } = group;

		public int Frames { get; } = frames;

		public int Bytes { get; } = bytes;
	}

	private sealed record LoopPlan(byte[] Raw, byte[] Compressed, int Frames, int IntervalMs, int RequestedFrames);

	public const int MaxLoopBytes = 2400;

	public const int LoopFrames = 32;

	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 2, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

	private static readonly double[] FanY = new double[3] { 76.0, 170.0, 264.0 };

	private readonly LianLiLink _link;

	private readonly List<LianLiGroup> _groups;

	private readonly RgbZone[] _zones;

	private readonly RgbFxPoint[][] _points;

	private readonly RgbFxPoint[][] _strimerPoints;

	private readonly HoldGate _hold;

	private readonly DeviceHealth _health;

	private readonly IRgbClock _clock;

	private readonly Func<DateTime> _now;

	private readonly IDisposable? _beat;

	private readonly object _io = new object();

	private string? _shadow;

	private readonly Dictionary<string, string> _confirmedLoops = new Dictionary<string, string>(StringComparer.Ordinal);

	private string? _unconfirmedKey;

	private string? _rejectedKey;

	private long _retryAt;

	private long _frameDropAt = long.MinValue;

	private RgbFrameOutcome _outcome;

	private long _lastBeatAt;

	private volatile bool _closed;

	private readonly Func<bool> _accessAllowed;

	internal bool IsClosed => _closed;

	internal bool LcdVideoModeReady
	{
		get
		{
			if (_link.LcdVideoModeReady)
			{
				return CanContinue();
			}
			return false;
		}
	}

	public string Id { get; }

	public RgbFamily Family => RgbFamily.LianLiWireless;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "lianli";

	public string Name => "Lian Li Wireless";

	public bool HasStrimer { get; }

	internal IEnumerable<(string Key, int Lanes, int LedsPerLane)> StrimerGeometry => from g in _groups
		where StrimerLanes(g.Type) > 0
		select (MacHex: g.MacHex, StrimerLanes(g.Type), LianLiProtocol.GroupLeds(g) / StrimerLanes(g.Type));

	public RgbDeviceCaps Caps => DeviceCaps;

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => this;

	public string FieldLine { get; }

	public RgbFanInfo? Fans { get; }

	public IReadOnlyList<string> NamedZones { get; } = Array.Empty<string>();

	public DeviceHealthState Health => _health.State;

	public int Uploads { get; private set; }

	internal LianLiWirelessDevice(LianLiLink link, List<LianLiGroup> groups, RgbDriverContext ctx, string id, Func<Action, IDisposable?> every, Func<DateTime>? now = null, Func<bool>? accessAllowed = null)
	{
		_accessAllowed = accessAllowed ?? ((Func<bool>)(() => true));
		_link = link;
		_groups = groups;
		_hold = ctx.Hold;
		_clock = ctx.Clock;
		_now = now ?? ((Func<DateTime>)(() => DateTime.Now));
		Id = id;
		_health = new DeviceHealth(id, new BusHealth());
		_health.Identified();
		_zones = groups.Select((LianLiGroup g, int i) => new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 10 + i, LianLiProtocol.GroupLeds(g))).ToArray();
		_points = BuildPoints(groups);
		_strimerPoints = groups.Select((LianLiGroup g, int index) => BuildStrimerPoints(g) ?? _points[index]).ToArray();
		HasStrimer = groups.Any((LianLiGroup g) => StrimerLanes(g.Type) > 0);
		int fans = groups.Sum((LianLiGroup g) => g.Fans);
		Fans = new RgbFanInfo("lianli", fans, groups.Count);
		FieldLine = "lianli id=" + id + " ch=" + link.Channel + " fw=0x" + link.Firmware.ToString("X4") + " groups=" + string.Join(",", groups.Select((LianLiGroup g) => g.MacHex + ":" + g.Type + "x" + g.FanCount + ":" + LianLiProtocol.GroupLeds(g)));
		Beat();
		_beat = every(Beat);
	}

	public bool TakeFrameDrop(out long retryAtMs)
	{
		retryAtMs = Interlocked.Exchange(ref _frameDropAt, long.MinValue);
		return retryAtMs != long.MinValue;
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public bool BeginBurst(long revision)
	{
		if (!_closed && _accessAllowed())
		{
			return _hold.TryBeginBurst(Id, revision);
		}
		return false;
	}

	internal string? EnsureLcdVideoMode(Func<bool> requested)
	{
		lock (_io)
		{
			if (_closed || !CanContinue())
			{
				return "wireless_rf_unavailable";
			}
			if (!requested())
			{
				return "wireless_rf_busy";
			}
			try
			{
				if (_link.VideoDeviceCount == 0)
				{
					return "wireless_rf_unavailable";
				}
				return _link.EnsureLcdVideoMode(_link.VideoDeviceCount, () => requested() && CanContinue()) ? null : "wireless_rf_busy";
			}
			catch (Exception ex)
			{
				Fail(ex);
				return "wireless_rf_io";
			}
		}
	}

	public void EndBurst()
	{
	}

	private static RgbFxPoint[][] BuildPoints(List<LianLiGroup> groups)
	{
		int num = groups.Sum((LianLiGroup g) => LianLiProtocol.GroupLeds(g));
		RgbFxPoint[][] array = new RgbFxPoint[groups.Count][];
		int num2 = 0;
		int num3 = 0;
		for (int num4 = 0; num4 < groups.Count; num4++)
		{
			LianLiGroup d = groups[num4];
			int num5 = LianLiProtocol.GroupLeds(d);
			int num6 = LianLiProtocol.LedsPerFanOf(d);
			int num7 = Math.Max(1, (num6 > 0) ? num6 : num5);
			RgbFxPoint[] array2 = new RgbFxPoint[num5];
			for (int num8 = 0; num8 < num5; num8++)
			{
				int num9 = num2 + num8 / num7;
				double num10 = (-90.0 + 360.0 * ((double)(num8 % num7) + 0.5) / (double)num7) * Math.PI / 180.0;
				array2[num8] = new RgbFxPoint(330.0 + 36.0 * Math.Cos(num10), FanY[num9 % 3] + 36.0 * Math.Sin(num10), 70000 + num9 * 100 + num8 % num7, (num > 0) ? ((double)(num3 + num8) / (double)num) : 0.0);
			}
			num2 += Math.Max(1, (num5 + num7 - 1) / num7);
			num3 += num5;
			array[num4] = array2;
		}
		return array;
	}

	internal static int StrimerLanes(int type)
	{
		switch (type)
		{
		case 1:
		case 4:
			return 4;
		case 2:
		case 3:
			return 6;
		default:
			return 0;
		}
	}

	private static RgbFxPoint[]? BuildStrimerPoints(LianLiGroup group)
	{
		int lanes = StrimerLanes(group.Type);
		if (lanes == 0)
		{
			return null;
		}
		int num = LianLiProtocol.GroupLeds(group);
		int perLane = num / lanes;
		return Enumerable.Range(0, num).Select((int i) =>
		{
			double num2 = ((double)(i % perLane) + 0.5) / (double)perLane;
			return new RgbFxPoint(num2 * 400.0, ((double)(i / perLane) + 0.5) * 430.0 / (double)lanes, 70000 + i, num2);
		}).ToArray();
	}

	private RgbF StrimerColour(RgbF color, int group, int index, double time, RgbStrimerSettings settings)
	{
		int num = StrimerLanes(_groups[group].Type);
		if (num == 0 || !settings.Adjusted)
		{
			return color;
		}
		int num2 = _strimerPoints[group].Length / num;
		return RgbFxMath.Mix(in RgbEffects.OffBlack, in color, settings.Gain(_strimerPoints[group][index].U, index / num2, time));
	}

	private void Beat()
	{
		if (!CanContinue())
		{
			return;
		}
		try
		{
			lock (_io)
			{
				if (CanContinue())
				{
					_link.Beat(_now());
					_lastBeatAt = _clock.NowMs;
				}
			}
		}
		catch (Exception ex)
		{
			Fail(ex);
		}
	}

	internal IDisposable? TryEnterPowerQuiescence(int timeoutMs)
	{
		if (Monitor.IsEntered(_io))
		{
			return null;
		}
		if (!Monitor.TryEnter(_io, Math.Max(0, timeoutMs)))
		{
			return null;
		}
		try
		{
			if (!_closed && _accessAllowed())
			{
				Monitor.Exit(_io);
				return null;
			}
			return new PowerIoLease(_io);
		}
		catch
		{
			Monitor.Exit(_io);
			return null;
		}
	}

	private void Fail(Exception ex)
	{
		RgbLog.Once("lianli:fail:" + Id + ":" + ex.GetType().Name, "lianli " + Id + " " + ex.GetType().Name + " " + ex.Message);
		_health.Fail(TxResult.BusError, ex.Message);
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		Interlocked.Exchange(ref _frameDropAt, long.MinValue);
		bool flag = _closed || !_accessAllowed() || output == null;
		if (!flag)
		{
			DeviceHealthState state = _health.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		try
		{
			RgbStrimerSettings strimer = output.Strimer ?? new RgbStrimerSettings(null, null, 100, 100);
			switch (output.Kind)
			{
			case RgbOutputKind.Off:
				Upload("off", (int _) => Rgb8.Black, 1, 0);
				break;
			case RgbOutputKind.Hw:
				ApplyHw(output.Hw, strimer);
				break;
			case RgbOutputKind.Frame:
			{
				RgbPremIntent prem = output.Prem;
				if ((object)prem != null && prem.Motion != "music" && (!HasStrimer || !strimer.Adjusted || _hold.Policy == RgbPolicy.Animate))
				{
					ApplyPremium(prem, strimer);
				}
				else
				{
					ApplyFrame(output.Frame, strimer);
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Fail(ex);
		}
	}

	private void ApplyFrame(Rgb8[] frame, RgbStrimerSettings strimer)
	{
		int num = _zones.Sum((RgbZone z) => z.LedCount);
		if (frame.Length != num)
		{
			RgbLog.Once("lianli:frame:" + Id, "lianli frame of " + frame.Length + " leds on " + Id);
			return;
		}
		Rgb8[] copy = (Rgb8[])frame.Clone();
		int[] offsets = new int[_groups.Count];
		int num2 = 0;
		int num3 = 0;
		for (; num2 < _groups.Count; num2++)
		{
			offsets[num2] = num3;
			if (strimer.Adjusted && StrimerLanes(_groups[num2].Type) > 0)
			{
				double time = ((_hold.Policy == RgbPolicy.Animate) ? ((double)_clock.NowMs / 1000.0) : 3.1);
				for (int num4 = 0; num4 < _zones[num2].LedCount; num4++)
				{
					Rgb8 c = copy[num3 + num4];
					copy[num3 + num4] = StrimerColour(RgbF.From(c), num2, num4, time, strimer).ToRgb8();
				}
			}
			num3 += _zones[num2].LedCount;
		}
		string key = "frame:" + Convert.ToHexString(RgbFrameHash(copy));
		UploadPer(key, (int g, int i, double _) => copy[offsets[g] + i], 1, 0);
	}

	private static byte[] RgbFrameHash(Rgb8[] f)
	{
		byte[] array = new byte[f.Length * 3];
		for (int i = 0; i < f.Length; i++)
		{
			array[i * 3] = f[i].R;
			array[i * 3 + 1] = f[i].G;
			array[i * 3 + 2] = f[i].B;
		}
		return LianLiProtocol.Fnv(array);
	}

	private void ApplyHw(RgbHwIntent[] hw, RgbStrimerSettings strimer)
	{
		RgbHwIntent rgbHwIntent = hw.FirstOrDefault((RgbHwIntent x) => x.Mode != HwMode.Off);
		if (rgbHwIntent.Mode == HwMode.Off)
		{
			Upload("off", (int _) => Rgb8.Black, 1, 0);
			return;
		}
		FreeFx freeFx = rgbHwIntent.Mode switch
		{
			HwMode.Rainbow => FreeFx.Wave, 
			HwMode.Cycle => FreeFx.Cycle, 
			HwMode.Breath => FreeFx.Breath, 
			_ => FreeFx.Static, 
		};
		RgbLook look = new RgbLook(freeFx, rgbHwIntent.Color, Math.Clamp(rgbHwIntent.Bright, 0, 100), Math.Clamp(rgbHwIntent.Speed, 0, 100));
		string text = "hw:" + freeFx.ToString() + ":" + rgbHwIntent.Color.ToHex() + ":" + look.Bright + ":" + look.Speed;
		bool adjusted = HasStrimer && strimer.Adjusted;
		bool animateStrimer = adjusted && strimer.Animated && _hold.Policy == RgbPolicy.Animate;
		if (adjusted)
		{
			text = text + ":" + strimer.ToString() + ":" + animateStrimer;
		}
		if (freeFx == FreeFx.Static && !animateStrimer)
		{
			UploadPer(text, Paint, 1, 0);
			return;
		}
		double num = (double)look.Speed / 100.0;
		double period = freeFx switch
		{
			FreeFx.Wave => 360.0 / (40.0 + 200.0 * num), 
			FreeFx.Cycle => 360.0 / (20.0 + 110.0 * num), 
			FreeFx.Static => 3.2, 
			_ => 6.2 - 4.6 * num, 
		};
		UploadLoop(text, Paint, period, blend: false, animateStrimer, freeFx == FreeFx.Static);
		Rgb8 Paint(int g, int i, double t)
		{
			RgbFxPoint l = (adjusted ? _strimerPoints[g][i] : _points[g][i]);
			RgbF color = RgbEffects.Free(look, in l, t, in RgbEffects.OffBlack);
			return StrimerColour(color, g, i, animateStrimer ? t : 3.1, strimer).ToRgb8();
		}
	}

	private void ApplyPremium(RgbPremIntent p, RgbStrimerSettings strimer)
	{
		string text = string.Concat("prem:", p.Id, ":", p.Motion, ":", string.Concat(p.Palette.Select((Rgb8 c) => c.ToHex())), ":", p.Speed.ToString(), ":", p.Dir.ToString(), ":", p.Style.ToString(), ":", p.Bright.ToString());
		double k = (double)Math.Clamp(p.Bright, 0, 100) / 100.0;
		PremiumDef def = p.Def;
		bool adjusted = HasStrimer && strimer.Adjusted;
		if (adjusted)
		{
			text = text + ":" + strimer;
		}
		UploadLoop(text, (int g, int i, double t) =>
		{
			RgbFxPoint l = (adjusted ? _strimerPoints[g][i] : _points[g][i]);
			RgbF b = (((object)def != null) ? RgbEffects.Premium(def, p.Speed, p.Dir, p.Style, in l, t, in RgbEffects.OffBlack) : RgbEffects.Premium(p.Id, p.Speed, p.Dir, p.Style, in l, t, in RgbEffects.OffBlack));
			return StrimerColour(RgbFxMath.Mix(in RgbEffects.OffBlack, in b, k), g, i, t, strimer).ToRgb8();
		}, 3.2, blend: true);
	}

	private void Upload(string key, Func<int, Rgb8> colour, int frames, int intervalMs)
	{
		UploadPer(key, (int g, int i, double _) => colour(i), frames, intervalMs);
	}

	private void UploadPer(string key, Func<int, int, double, Rgb8> colour, int frames, int intervalMs)
	{
		if (key == _shadow)
		{
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		lock (_io)
		{
			_shadow = null;
			_confirmedLoops.Clear();
			_unconfirmedKey = null;
			_rejectedKey = null;
			_retryAt = 0L;
			for (int i = 0; i < _groups.Count; i++)
			{
				if (_closed || !_accessAllowed())
				{
					return;
				}
				byte[] array = Render(i, colour, frames, (double)intervalMs / 1000.0, blend: false, 0.0);
				if (array != null)
				{
					_link.Paint(_groups[i], array, frames, intervalMs);
					Uploads++;
				}
			}
			_health.Activated();
			_shadow = key;
			_outcome = RgbFrameOutcome.CompletedChanged;
		}
	}

	private void UploadLoop(string key, Func<int, int, double, Rgb8> colour, double period, bool blend, bool strimerBlend = false, bool strimerOnlyAnimation = false)
	{
		if (key == _rejectedKey)
		{
			_outcome = RgbFrameOutcome.Failed;
			return;
		}
		if (key == _shadow)
		{
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		if (key == _unconfirmedKey && _clock.NowMs < _retryAt)
		{
			DeferLoop();
			return;
		}
		period = Math.Clamp(period, 0.4, 20.0);
		lock (_io)
		{
			_shadow = null;
			_rejectedKey = null;
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(StringComparer.Ordinal);
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
			Dictionary<int, LoopPlan> dictionary3 = new Dictionary<int, LoopPlan>();
			for (int i = 0; i < _groups.Count; i++)
			{
				if (_closed || !_accessAllowed())
				{
					return;
				}
				string macHex = _groups[i].MacHex;
				if (_confirmedLoops.TryGetValue(macHex, out string value) && value == key)
				{
					continue;
				}
				int frames = ((strimerOnlyAnimation && !IsStrimer(i)) ? 1 : 32);
				try
				{
					LoopPlan loopPlan = PrepareLoop(i, colour, period, Blend(i), frames);
					if ((object)loopPlan != null)
					{
						dictionary3[i] = loopPlan;
					}
				}
				catch (LoopBudgetException ex)
				{
					RejectLoop(key, ex);
					return;
				}
			}
			foreach (var (num2, loopPlan3) in dictionary3)
			{
				if (!CanContinue())
				{
					return;
				}
				string macHex2 = _groups[num2].MacHex;
				_confirmedLoops.Remove(macHex2);
				dictionary[macHex2] = PaintLoop(num2, loopPlan3);
				dictionary2[macHex2] = loopPlan3.Frames;
			}
			if (!ConfirmLoops(key, dictionary))
			{
				return;
			}
			for (int j = 0; j < _groups.Count; j++)
			{
				string macHex3 = _groups[j].MacHex;
				if (dictionary.ContainsKey(macHex3))
				{
					if (!CanContinue())
					{
						return;
					}
					RgbLog.Once("lianli:not-echoed:" + macHex3 + ":" + dictionary2[macHex3], "lianli group " + macHex3 + " did not take a " + dictionary2[macHex3] + "-frame loop, retrying with fewer frames");
					int frames2 = ((dictionary2[macHex3] == 1) ? 1 : Math.Max(4, dictionary2[macHex3] / 2));
					LoopPlan loopPlan4;
					try
					{
						loopPlan4 = PrepareLoop(j, colour, period, Blend(j), frames2);
					}
					catch (LoopBudgetException ex2)
					{
						RejectLoop(key, ex2);
						return;
					}
					if ((object)loopPlan4 != null)
					{
						dictionary[macHex3] = PaintLoop(j, loopPlan4);
					}
				}
			}
			if (ConfirmLoops(key, dictionary))
			{
				if (dictionary.Count == 0)
				{
					_health.Activated();
					_shadow = key;
					_unconfirmedKey = null;
					_outcome = RgbFrameOutcome.CompletedChanged;
				}
				else
				{
					_unconfirmedKey = key;
					_retryAt = _clock.NowMs + 3000;
					DeferLoop();
					RgbLog.Once("lianli:loop-unconfirmed:" + Id, "lianli loop confirmation pending; applied cache not committed, retry cooldown_ms=3000");
				}
			}
		}
		bool Blend(int group)
		{
			if (!blend)
			{
				if (strimerBlend)
				{
					return IsStrimer(group);
				}
				return false;
			}
			return true;
		}
		bool IsStrimer(int group)
		{
			return StrimerLanes(_groups[group].Type) > 0;
		}
	}

	private void DeferLoop()
	{
		_outcome = RgbFrameOutcome.Deferred;
		if (_hold.Policy == RgbPolicy.Animate && !_closed && _accessAllowed())
		{
			Interlocked.Exchange(ref _frameDropAt, _retryAt);
		}
	}

	private void RejectLoop(string key, LoopBudgetException ex)
	{
		_rejectedKey = key;
		_outcome = RgbFrameOutcome.Failed;
		_unconfirmedKey = null;
		_retryAt = 0L;
		Interlocked.Exchange(ref _frameDropAt, long.MinValue);
		RgbLog.Once("lianli:budget:" + Id + ":" + ex.Group + ":" + ex.Bytes, "lianli loop_rejected group=" + ex.Group + " frames=" + ex.Frames + " compressed_bytes=" + ex.Bytes + " budget_bytes=" + 2400 + " reason=minimum_loop_exceeds_budget rejected_payload_written=0");
	}

	private bool CanContinue()
	{
		bool flag = !_closed && _accessAllowed();
		if (flag)
		{
			DeviceHealthState state = _health.State;
			bool flag2 = (uint)(state - 1) <= 1u;
			flag = flag2;
		}
		return flag;
	}

	private bool ConfirmLoops(string key, Dictionary<string, byte[]> pending)
	{
		int num = 0;
		while (pending.Count > 0 && num < 3)
		{
			if (!CanContinue())
			{
				return false;
			}
			_clock.Sleep(400);
			if (!CanContinue())
			{
				return false;
			}
			if (_clock.NowMs - _lastBeatAt >= 900)
			{
				Beat();
			}
			if (!CanContinue())
			{
				return false;
			}
			foreach (LianLiGroup item in _link.Discover())
			{
				if (pending.TryGetValue(item.MacHex, out byte[] value) && item.EffectIndex.AsSpan().SequenceEqual(value))
				{
					pending.Remove(item.MacHex);
					_confirmedLoops[item.MacHex] = key;
				}
			}
			num++;
		}
		return CanContinue();
	}

	private LoopPlan? PrepareLoop(int g, Func<int, int, double, Rgb8> colour, double period, bool blend, int frames)
	{
		int requestedFrames = frames;
		double num;
		byte[] array;
		byte[] array2;
		while (true)
		{
			num = period / (double)frames;
			array = Render(g, colour, frames, num, blend, period);
			if (array == null)
			{
				return null;
			}
			array2 = Tinyuz.Compress(array);
			if (array2.Length <= 2400 || frames <= 4)
			{
				break;
			}
			frames /= 2;
		}
		if (array2.Length > 2400)
		{
			throw new LoopBudgetException(g, frames, array2.Length);
		}
		int intervalMs = ((frames != 1) ? Math.Max(1, (int)Math.Round(num * 1000.0)) : 0);
		return new LoopPlan(array, array2, frames, intervalMs, requestedFrames);
	}

	private byte[] PaintLoop(int g, LoopPlan plan)
	{
		byte[] array = _link.Paint(_groups[g], plan.Raw, plan.Frames, plan.IntervalMs, plan.Compressed);
		string text = ((plan.Frames < plan.RequestedFrames) ? "size_budget" : "none");
		int requestedFrames = plan.RequestedFrames;
		if (requestedFrames > 1 && requestedFrames < 32)
		{
			text = ((text == "none") ? "missing_echo" : ("missing_echo+" + text));
		}
		RgbLog.Once("lianli:encoded:" + Id + ":" + g + ":" + Convert.ToHexString(array), "lianli loop_encoded group=" + g + " leds=" + LianLiProtocol.GroupLeds(_groups[g]) + " requested_frames=" + ((plan.Frames == 1) ? 1 : 32) + " encoded_frames=" + plan.Frames + " interval_ms=" + plan.IntervalMs + " encoded_fps=" + ((plan.IntervalMs == 0) ? 0.0 : (1000.0 / (double)plan.IntervalMs)).ToString("0.###", CultureInfo.InvariantCulture) + " compressed_bytes=" + plan.Compressed.Length + " raw_bytes=" + plan.Raw.Length + " budget_bytes=" + 2400 + " reduction=" + text + " physical_playback=unverified");
		Uploads++;
		return array;
	}

	private byte[]? Render(int g, Func<int, int, double, Rgb8> colour, int frames, double dt, bool blend, double period)
	{
		LianLiGroup lianLiGroup = _groups[g];
		int num = LianLiProtocol.GroupLeds(lianLiGroup);
		if (num <= 0)
		{
			return null;
		}
		byte[] array = new byte[num * 3 * frames];
		int num2 = Math.Max(1, frames / 4);
		for (int i = 0; i < frames; i++)
		{
			double num3 = (double)i * dt;
			double num4 = ((blend && i >= frames - num2) ? ((double)(i - (frames - num2) + 1) / (double)(num2 + 1)) : 0.0);
			for (int j = 0; j < num; j++)
			{
				Rgb8 rgb = colour(g, j, num3);
				if (num4 > 0.0)
				{
					Rgb8 rgb2 = colour(g, j, num3 - period);
					rgb = new Rgb8((byte)Math.Round((double)(int)rgb.R * (1.0 - num4) + (double)(int)rgb2.R * num4), (byte)Math.Round((double)(int)rgb.G * (1.0 - num4) + (double)(int)rgb2.G * num4), (byte)Math.Round((double)(int)rgb.B * (1.0 - num4) + (double)(int)rgb2.B * num4));
				}
				int num5 = (i * num + j) * 3;
				array[num5] = rgb.R;
				array[num5 + 1] = rgb.G;
				array[num5 + 2] = rgb.B;
			}
		}
		if (lianLiGroup.RightAttach)
		{
			int ledsPerFan = LianLiProtocol.LedsPerFanOf(lianLiGroup);
			byte[] array2 = new byte[array.Length];
			for (int k = 0; k < frames; k++)
			{
				LianLiProtocol.ReverseFans(array.AsSpan(k * num * 3, num * 3).ToArray(), ledsPerFan, lianLiGroup.FanCount).CopyTo(array2, k * num * 3);
			}
			array = array2;
		}
		return array;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_link.InvalidateVideoMode();
		_shadow = null;
		_unconfirmedKey = null;
		_rejectedKey = null;
		_retryAt = 0L;
		_confirmedLoops.Clear();
		Interlocked.Exchange(ref _frameDropAt, long.MinValue);
	}

	internal void TurnOffAndClose(Func<bool> stillOwned)
	{
		lock (_io)
		{
			try
			{
				foreach (LianLiGroup group in _groups)
				{
					bool flag = _closed;
					if (!flag)
					{
						DeviceHealthState state = _health.State;
						bool flag2 = (uint)(state - 1) <= 1u;
						flag = !flag2;
					}
					if (!flag && stillOwned())
					{
						_link.Paint(group, new byte[LianLiProtocol.GroupLeds(group) * 3], 1, 0);
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				RgbLog.Once("lianli:off-release:" + ex.GetType().Name, "lianli off before release skipped " + ex.GetType().Name);
			}
			finally
			{
				Close();
			}
		}
	}

	public void Close()
	{
		lock (_io)
		{
			if (_closed)
			{
				return;
			}
			_closed = true;
			Interlocked.Exchange(ref _frameDropAt, long.MinValue);
			try
			{
				_beat?.Dispose();
			}
			finally
			{
				_link.Dispose();
			}
		}
	}
}
