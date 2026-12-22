using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticLightDevice : IRgbDevice, IRgbDeviceExtras, IRgbFrameOutcomeSource
{
	private static readonly IReadOnlyDictionary<string, RgbGroup> EmptyNamedZoneGroups = new ReadOnlyDictionary<string, RgbGroup>(new Dictionary<string, RgbGroup>());

	private static readonly IReadOnlyDictionary<string, RgbGroup> Legacy761NamedZoneGroups = new ReadOnlyDictionary<string, RgbGroup>(new Dictionary<string, RgbGroup>
	{
		["jargb1"] = RgbGroup.Argb,
		["jargb2"] = RgbGroup.Argb,
		["jargb3"] = RgbGroup.Argb,
		["jaf"] = RgbGroup.Argb
	});

	private static readonly IReadOnlyDictionary<string, RgbGroup> Pro761NamedZoneGroups = new ReadOnlyDictionary<string, RgbGroup>(new Dictionary<string, RgbGroup>
	{
		["jargb1"] = RgbGroup.Argb,
		["jargb2"] = RgbGroup.Argb,
		["jargb3"] = RgbGroup.Argb,
		["jrgb1"] = RgbGroup.Mb
	});

	private static readonly int[] SendOrder761 = new int[4] { 3, 0, 1, 2 };

	internal const int Set52DebounceMs = 150;

	public static readonly RgbDeviceCaps CapsDirect185 = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 30, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

	public static readonly RgbDeviceCaps CapsZone = new RgbDeviceCaps(RgbClass.UsbZone, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

	public static readonly RgbDeviceCaps Caps761 = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 15, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	public static readonly RgbDeviceCaps Caps761Native = Caps761 with
	{
		HwModes = (RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Rainbow),
		HwSpeed = true,
		HwBrightness = true,
		PreferHwForFree = true,
		PreferHwForStatic = true
	};

	public static readonly RgbDeviceCaps Caps761NativePro = Caps761Native with
	{
		HwModes = (Caps761Native.HwModes | RgbHwModes.Meteor | RgbHwModes.UserWave)
	};

	private readonly HidPort _port;

	private readonly RgbDriverContext _ctx;

	private readonly MysticVariant _variant;

	private readonly MysticBoard185? _b185;

	private readonly MysticBoard162? _b162;

	private readonly byte[]? _baseline;

	private readonly MysticActivePolicy? _policy;

	private readonly Mystic761Policy? _policy761;

	private readonly IReadOnlyList<MysticZonePlan> _plan;

	private readonly int _frameLen;

	private byte[]? _lastState;

	private byte[]? _lastFrame53;

	private byte[]?[] _last761 = new byte[4][];

	private bool _direct;

	private long _last52Ms = long.MinValue;

	private readonly Queue<long> _set52Times = new Queue<long>();

	private bool _dead;

	private const int TimingWindowMs = 60000;

	private readonly long[] _sendCount761 = new long[5];

	private readonly long[] _sendMs761 = new long[5];

	private readonly long[] _sendMaxMs761 = new long[5];

	private readonly long[] _acceptedSendCount761 = new long[4];

	private readonly long[] _acceptedSendMs761 = new long[4];

	private readonly int[] _sendResult761 = new int[5] { -1, -1, -1, -1, -1 };

	private long _timingAt761 = long.MinValue;

	private long _applyCount761;

	private long _completeCount761;

	private long _applyMs761;

	private long _applyMaxMs761;

	private long _unchanged761;

	private long _changedCompleteCount761;

	private long _changedCompleteHeaders761;

	private long _changedCompleteStreamMs761;

	private long _reinitCount761;

	private long _clearCount761;

	private long _clearMs761;

	private long _disabledSkipped761;

	private int _enabledMask761 = 15;

	private bool _failureLogged761;

	private byte[]? _lastHardware761;

	private long _lastHardwareAt761 = long.MinValue;

	private RgbReinitReason? _lastReinit761;

	private RgbFrameOutcome _frameOutcome;

	private const int Set52WindowMs = 1000;

	private static readonly int ZoneSlots = Enum.GetValues<MysticZone>().Length;

	private IReadOnlyList<string> HeaderKeys761 => _policy761?.Profile.Keys ?? Mystic761Profile.Legacy.Keys;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.MysticLight;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "msi";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public RgbFanInfo? Fans => null;

	public IReadOnlyList<string> NamedZones
	{
		get
		{
			if (_variant != MysticVariant.V761)
			{
				return Array.Empty<string>();
			}
			return HeaderKeys761;
		}
	}

	public IReadOnlyDictionary<string, RgbGroup> NamedZoneGroups
	{
		get
		{
			if (_variant == MysticVariant.V761)
			{
				Mystic761Policy? policy = _policy761;
				if (policy == null || !policy.Profile.HasJrgb)
				{
					return Legacy761NamedZoneGroups;
				}
				return Pro761NamedZoneGroups;
			}
			return EmptyNamedZoneGroups;
		}
	}

	internal MysticVariant Variant => _variant;

	internal MysticActivePolicy? Policy => _policy;

	internal Mystic761Policy? Policy761 => _policy761;

	internal HidPort HidPort => _port;

	internal bool InDirectMode => _direct;

	internal bool Dead => _dead;

	internal byte[]? Baseline => _baseline;

	internal static RgbDeviceCaps CapsFor761(Mystic761Profile profile, bool native)
	{
		if (native)
		{
			if (!profile.ProB850P)
			{
				if ((object)profile.WaveProfile == null)
				{
					return Caps761Native;
				}
				return Caps761Native with
				{
					HwModes = (Caps761Native.HwModes | RgbHwModes.UserWave),
					PreferHwForFree = (profile.WaveProfile.MsNumber == "7e56"),
					PreferHwForStatic = (profile.WaveProfile.MsNumber == "7e56")
				};
			}
			return Caps761NativePro;
		}
		return Caps761;
	}

	private MysticLightDevice(HidPort port, RgbDriverContext ctx, MysticVariant variant, string id, string name, RgbDeviceCaps caps, IReadOnlyList<MysticZonePlan> plan, string fieldLine, MysticBoard185? b185, MysticBoard162? b162, byte[]? baseline, MysticActivePolicy? policy, Mystic761Policy? policy761)
	{
		_port = port;
		_ctx = ctx;
		_variant = variant;
		Id = id;
		Name = Printable(name);
		Caps = caps;
		_plan = plan;
		IReadOnlyList<RgbZone> readOnlyList = MysticBoardTable.ToRgbZones(plan);
		IReadOnlyList<RgbZone> readOnlyList2;
		if (variant != MysticVariant.V761)
		{
			readOnlyList2 = readOnlyList;
		}
		else
		{
			IReadOnlyList<RgbZone> readOnlyList3 = readOnlyList.Select((RgbZone z) =>
			{
				if (z.Kind != RgbZoneKind.Rgb12vHeader)
				{
					return z with
					{
						MaxLeds = 240
					};
				}
				Mystic761Policy? mystic761Policy = policy761;
				return (mystic761Policy == null || !mystic761Policy.Profile.HasJrgb) ? z : z with
				{
					Group = RgbGroup.Mb
				};
			}).ToArray();
			readOnlyList2 = readOnlyList3;
		}
		Zones = readOnlyList2;
		FieldLine = fieldLine;
		_b185 = b185;
		_b162 = b162;
		_baseline = baseline;
		_policy = policy;
		_policy761 = policy761;
		_frameLen = plan.Sum((MysticZonePlan p) => p.LedCount);
	}

	internal static MysticLightDevice Create185(HidPort port, RgbDriverContext ctx, string id, string name, RgbDeviceCaps caps, MysticBoard185 b, byte[] baseline, MysticActivePolicy policy, string fieldLine)
	{
		return new MysticLightDevice(port, ctx, MysticVariant.V185, id, name, caps, MysticBoardTable.Plan185(b), fieldLine, b, null, baseline, policy, null);
	}

	internal static MysticLightDevice Create162(HidPort port, RgbDriverContext ctx, string id, string name, MysticBoard162 b, byte[] baseline, MysticActivePolicy policy, string fieldLine)
	{
		return new MysticLightDevice(port, ctx, MysticVariant.V162, id, name, CapsZone, MysticBoardTable.Plan162(b), fieldLine, null, b, baseline, policy, null);
	}

	internal static MysticLightDevice Create761(HidPort port, RgbDriverContext ctx, string id, string name, Mystic761Policy policy, string fieldLine)
	{
		return new MysticLightDevice(port, ctx, MysticVariant.V761, id, name, CapsFor761(policy.Profile, policy.HardwareBaseline != null), MysticBoardTable.Plan761((int h) => Count761(ctx, id, h), policy.Profile), fieldLine, null, null, null, null, policy);
	}

	private static int Count761(RgbDriverContext ctx, string id, int header)
	{
		int num = 0;
		try
		{
			num = ctx.ArgbLeds?.Invoke(id, header) ?? 0;
		}
		catch
		{
		}
		return Math.Clamp((num > 0) ? num : 240, 1, 240);
	}

	internal static int UserWaveCycle761(RgbDriverContext ctx, string id, int header)
	{
		int num = 0;
		try
		{
			num = ctx.ArgbLeds?.Invoke(id, header) ?? 0;
		}
		catch
		{
		}
		return Math.Clamp((num > 0) ? num : 30, 1, 240);
	}

	public void Apply(RgbOutput output)
	{
		_frameOutcome = RgbFrameOutcome.Unknown;
		bool flag = _dead || output == null;
		if (!flag)
		{
			DeviceHealthState health = _port.Health;
			bool flag2 = (uint)(health - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			_frameOutcome = RgbFrameOutcome.Failed;
		}
		else if (_variant == MysticVariant.V761)
		{
			Apply761(output);
		}
		else
		{
			Apply52(output);
		}
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome frameOutcome = _frameOutcome;
		_frameOutcome = RgbFrameOutcome.Unknown;
		return frameOutcome;
	}

	public void Reinit(RgbReinitReason reason)
	{
		if (_variant == MysticVariant.V761)
		{
			_reinitCount761++;
			_lastReinit761 = reason;
		}
		_lastState = null;
		_lastFrame53 = null;
		_last761 = new byte[4][];
		_lastHardware761 = null;
		if (Caps.PreferHwForFree && _policy761?.HardwareBaseline != null)
		{
			_policy761.ForgetConfig();
		}
		_direct = false;
		_policy?.NoteDirect(on: false);
	}

	public void Close()
	{
		_port.Close();
	}

	private void Apply52(RgbOutput o)
	{
		switch (o.Kind)
		{
		case RgbOutputKind.Off:
			if (_direct)
			{
				SendFrame53(Array.Empty<Rgb8>(), black: true);
			}
			else
			{
				ApplyState(AllZones(MysticLightStateBuilder.Off));
			}
			break;
		case RgbOutputKind.Hw:
			if (o.Hw.Length != _plan.Count)
			{
				RgbLog.Once("mystic:hw_shape:" + Id, "mystic hw intents " + o.Hw.Length + " != zones " + _plan.Count + " on " + Id);
			}
			else
			{
				MysticZoneSetting?[] array = new MysticZoneSetting?[ZoneSlots];
				for (int i = 0; i < _plan.Count; i++)
				{
					array[(int)_plan[i].Zone] = MysticLightStateBuilder.FromIntent(in o.Hw[i]);
				}
				ApplyState(array);
			}
			break;
		case RgbOutputKind.Frame:
			if (o.Frame.Length != _frameLen)
			{
				RgbLog.Once("mystic:frame_shape:" + Id, "mystic frame " + o.Frame.Length + " != leds " + _frameLen + " on " + Id);
			}
			else
			{
				bool flag = _policy?.PerLed ?? false;
				if (flag && (o.Streaming || !EveryZoneUniform(o.Frame)))
				{
					SendFrame53(o.Frame, black: false);
				}
				else if (o.Streaming && !flag)
				{
					RgbLog.Once("mystic:stream_on_zone:" + Id, "mystic streaming frame ignored on zone board " + Id);
				}
				else
				{
					ApplyState(ZoneStatics(o.Frame));
				}
			}
			break;
		}
	}

	private void ApplyState(IReadOnlyList<MysticZoneSetting?> settings)
	{
		byte[] array;
		bool flag;
		string reason;
		if ((object)_b185 != null)
		{
			array = MysticLightStateBuilder.Build185(_b185, _baseline, settings);
			flag = MysticGuard5.CheckState185(_b185, _baseline, array, out reason);
		}
		else
		{
			array = MysticLightStateBuilder.Build162(_b162, _baseline, settings);
			flag = MysticGuard5.CheckState162(_b162, _baseline, array, out reason);
		}
		if (!flag)
		{
			RgbLog.Once("mystic:state_refused:" + Id + ":" + reason, "mystic state refused on " + Id + ": " + reason);
		}
		else
		{
			if (!_direct && _lastState != null && _lastState.AsSpan().SequenceEqual(array))
			{
				return;
			}
			Reserve52(((object)_b185 == null) ? 1 : 2);
			TxResult feature;
			if ((object)_b185 != null)
			{
				byte[] array2 = MysticLightStateBuilder.ProbeRequest(82, 200);
				feature = _port.GetFeature(array2, out var count);
				if (feature != TxResult.Ok)
				{
					Refused(feature, "get52");
					return;
				}
				if ((count != 185 && count != 186) || array2[0] != 82)
				{
					Kill("step1_len_" + count);
					return;
				}
				byte[] array3 = array2.AsSpan(0, 185).ToArray();
				array3[184] = 0;
				_policy.Arm(MysticSetKind.Replay, array3);
				feature = _port.Send(HidReportKind.FeatureSet, array3);
				Note52(feature);
				if (feature != TxResult.Ok)
				{
					_last52Ms = _ctx.Clock.NowMs;
					Refused(feature, "replay");
					return;
				}
			}
			_policy.Arm(MysticSetKind.State, _baseline);
			feature = _port.Send(HidReportKind.FeatureSet, array);
			Note52(feature);
			_last52Ms = _ctx.Clock.NowMs;
			if (feature != TxResult.Ok)
			{
				Refused(feature, "state");
				return;
			}
			_lastState = array;
			_lastFrame53 = null;
			_direct = false;
			_policy.NoteDirect(on: false);
		}
	}

	private void SendFrame53(Rgb8[] frame, bool black)
	{
		if (!_direct && !EnterDirect())
		{
			return;
		}
		byte[] array = (black ? MysticLightStateBuilder.Frame185(_b185, Array.Empty<MysticZonePlan>(), ReadOnlySpan<Rgb8>.Empty) : MysticLightStateBuilder.Frame185(_b185, _plan, frame));
		if (_lastFrame53 == null || !_lastFrame53.AsSpan().SequenceEqual(array))
		{
			TxResult txResult = _port.Send(HidReportKind.FeatureSet, array);
			if (txResult != TxResult.Ok)
			{
				Refused(txResult, "frame53");
			}
			else
			{
				_lastFrame53 = array;
			}
		}
	}

	private bool EnterDirect()
	{
		Reserve52(1);
		_policy.Arm(MysticSetKind.Enable, null);
		TxResult txResult = _port.Send(HidReportKind.FeatureSet, MysticLightStateBuilder.EnableSync185());
		Note52(txResult);
		_last52Ms = _ctx.Clock.NowMs;
		if (txResult != TxResult.Ok)
		{
			Refused(txResult, "enable");
			return false;
		}
		_direct = true;
		_policy.NoteDirect(on: true);
		_lastFrame53 = null;
		_lastState = null;
		return true;
	}

	private void Apply761(RgbOutput o)
	{
		if (_policy761.HardwareBaseline != null && (o.Kind == RgbOutputKind.Hw || (o.Kind == RgbOutputKind.Off && (Caps.PreferHwForFree || _lastHardware761 != null))))
		{
			ApplyHardware761(o);
			return;
		}
		RgbOutputKind kind = o.Kind;
		Rgb8[] array;
		if (kind != RgbOutputKind.Off)
		{
			if (kind != RgbOutputKind.Frame || o.Frame.Length != _frameLen)
			{
				_frameOutcome = RgbFrameOutcome.Failed;
				RgbLog.Once("mystic:761_output:" + Id, "mystic 761 ignored output " + o.Kind.ToString() + " len " + o.Frame.Length + " on " + Id);
				return;
			}
			array = o.Frame;
		}
		else
		{
			array = new Rgb8[_frameLen];
		}
		long nowMs = _ctx.Clock.NowMs;
		bool flag = false;
		int num = 0;
		int num2 = 0;
		long num3 = 0L;
		_enabledMask761 = 0;
		for (int i = 0; i < HeaderKeys761.Count; i++)
		{
			if (_ctx.OptFor(Id, "z:" + HeaderKeys761[i]) != "off")
			{
				_enabledMask761 |= 1 << i;
			}
		}
		_applyCount761++;
		try
		{
			if (!_policy761.ConfigDone)
			{
				WaitConfig761();
				TxResult txResult = SendTimed761(4, _policy761.Config);
				if (_policy761.HardwareBaseline != null)
				{
					_lastHardwareAt761 = _ctx.Clock.NowMs;
				}
				if (txResult != TxResult.Ok)
				{
					Refused(txResult, "config761");
					return;
				}
				_policy761.NoteConfigSent();
				num2++;
				_lastHardware761 = null;
			}
			int[] sendOrder = SendOrder761;
			foreach (int num4 in sendOrder)
			{
				MysticZonePlan mysticZonePlan = _plan[num4];
				bool flag2 = o.Kind == RgbOutputKind.Off || (_enabledMask761 & (1 << num4)) == 0;
				byte[] array2 = (flag2 ? MysticLightStateBuilder.Frame761(num4, ReadOnlySpan<Rgb8>.Empty, 240, _policy761.Profile) : MysticLightStateBuilder.Frame761(num4, array.AsSpan(mysticZonePlan.FrameStart, mysticZonePlan.LedCount), mysticZonePlan.LedCount, _policy761.Profile));
				byte[] array3 = _last761[num4];
				if (array3 != null && array3.AsSpan().SequenceEqual(array2))
				{
					_unchanged761++;
					if (flag2 && o.Kind != RgbOutputKind.Off)
					{
						_disabledSkipped761++;
					}
					continue;
				}
				if (!flag2 && mysticZonePlan.Zone != MysticZone.Jrgb1 && mysticZonePlan.LedCount < 240 && NeedsClear761(_last761[num4], mysticZonePlan.LedCount))
				{
					byte[] array4 = MysticLightStateBuilder.Frame761(num4, ReadOnlySpan<Rgb8>.Empty, 240, _policy761.Profile);
					long nowMs2 = _ctx.Clock.NowMs;
					TxResult txResult2 = SendTimed761(num4, array4);
					long num5 = Math.Max(0L, _ctx.Clock.NowMs - nowMs2);
					num3 += num5;
					_clearCount761++;
					_clearMs761 += num5;
					if (txResult2 != TxResult.Ok)
					{
						Refused(txResult2, "clear761 header=" + mysticZonePlan.Zone);
						return;
					}
					_last761[num4] = array4;
					num2++;
				}
				long nowMs3 = _ctx.Clock.NowMs;
				TxResult txResult3 = SendTimed761(num4, array2);
				num3 += Math.Max(0L, _ctx.Clock.NowMs - nowMs3);
				if (txResult3 != TxResult.Ok)
				{
					Refused(txResult3, "frame761 header=" + mysticZonePlan.Zone);
					return;
				}
				_last761[num4] = array2;
				num++;
				num2++;
			}
			flag = true;
			_frameOutcome = ((num2 > 0) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
			_completeCount761++;
			if (num > 0)
			{
				_changedCompleteCount761++;
				_changedCompleteHeaders761 += num;
				_changedCompleteStreamMs761 += num3;
			}
			RgbLog.Once("mystic:761_ready:" + Id, "mystic 761 first frame accepted on " + Id + " config_done=1 protocol=set_only headers=" + string.Join(",", SendOrder761.Select((int h) => _plan[h].Zone)));
		}
		finally
		{
			if (!flag)
			{
				_frameOutcome = ((num2 > 0) ? RgbFrameOutcome.Partial : RgbFrameOutcome.Failed);
			}
			long num6 = Math.Max(0L, _ctx.Clock.NowMs - nowMs);
			_applyMs761 += num6;
			_applyMaxMs761 = Math.Max(_applyMaxMs761, num6);
			ReportTiming761(nowMs, !flag);
		}
	}

	private void ApplyHardware761(RgbOutput output)
	{
		RgbHwIntent[] intents = ((output.Kind == RgbOutputKind.Off) ? Enumerable.Repeat(new RgbHwIntent(HwMode.Off, Rgb8.Black, 0, 0), 4).ToArray() : output.Hw);
		if (intents.Length != 4 || intents.Where((RgbHwIntent intent, int header) => !Mystic761Hardware.ValidIntent(intent, _policy761.Profile, header)).Any())
		{
			_frameOutcome = RgbFrameOutcome.Failed;
			RgbLog.Once("mystic:761_hw_shape:" + Id, "mystic 761 native refused unsupported intent device=" + Id);
			return;
		}
		int num = 0;
		for (int num2 = 0; num2 < 4; num2++)
		{
			if (_ctx.OptFor(Id, "z:" + HeaderKeys761[num2]) != "off")
			{
				num |= 1 << num2;
			}
		}
		int[] counts = _plan.Select((MysticZonePlan p, int header) => (intents[header].Mode != HwMode.UserWave) ? p.LedCount : UserWaveCycle761(_ctx, Id, header)).ToArray();
		byte[] array = Mystic761Hardware.Build(_policy761.HardwareBaseline, intents, counts, num, _policy761.Profile);
		if (_lastHardware761 != null && _lastHardware761.AsSpan().SequenceEqual(array))
		{
			_frameOutcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		WaitConfig761();
		long nowMs = _ctx.Clock.NowMs;
		_policy761.ArmHardware(array);
		TxResult txResult;
		try
		{
			txResult = _port.Send(HidReportKind.FeatureSet, array);
		}
		finally
		{
			_policy761.ArmHardware(null);
			_lastHardwareAt761 = _ctx.Clock.NowMs;
		}
		RgbLog.Info("mystic 761 native device=" + Id + " modes=" + string.Join(",", intents.Select((RgbHwIntent i) => i.Mode)) + " enabled_mask=" + num + " result=" + txResult.ToString() + " config_ms=" + Math.Max(0L, _ctx.Clock.NowMs - nowMs) + NativeFields761(array, intents, _policy761.Profile) + " requested_autonomous=1 physical_fps=unknown stream_accelerated=0");
		if (txResult != TxResult.Ok)
		{
			_frameOutcome = RgbFrameOutcome.Failed;
			Refused(txResult, "native761");
			return;
		}
		_policy761.NoteHardwareSent();
		_lastHardware761 = array;
		_frameOutcome = RgbFrameOutcome.CompletedChanged;
		_last761 = new byte[4][];
	}

	internal static string NativeFields761(byte[] packet, IReadOnlyList<RgbHwIntent> intents, Mystic761Profile? profile = null)
	{
		return " header_order=" + (profile ?? Mystic761Profile.Legacy).WireHeaderOrder + " wire_modes=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select packet[1 + (profile?.Row(h) ?? h) * 16]) + " wire_rgb=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select Convert.ToHexString(packet.AsSpan(2 + (profile?.Row(h) ?? h) * 16, 3))) + " wire_palettes=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select Convert.ToHexString(packet.AsSpan(2 + (profile?.Row(h) ?? h) * 16, 12))) + " wire_color_counts=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select packet[14 + (profile?.Row(h) ?? h) * 16] + 1) + " wire_usercolor=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select (packet[15 + (profile?.Row(h) ?? h) * 16] >> 5) & 1) + " wire_reverse=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select (packet[15 + (profile?.Row(h) ?? h) * 16] >> 6) & 1) + " requested_speed_pct=" + string.Join(",", intents.Select((RgbHwIntent i) => i.Speed)) + " requested_brightness_pct=" + string.Join(",", intents.Select((RgbHwIntent i) => i.Bright)) + " wire_speed_levels=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select packet[1 + (profile?.Row(h) ?? h) * 16 + 14] & 3) + " brightness_levels=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select (packet[1 + (profile?.Row(h) ?? h) * 16 + 14] >> 2) & 7) + " cycle_counts=" + string.Join(",", from h in Enumerable.Range(0, 4)
			select packet[1 + (profile?.Row(h) ?? h) * 16 + 15]) + " store=" + packet[289];
	}

	private void WaitConfig761()
	{
		if (_policy761?.HardwareBaseline != null && _lastHardwareAt761 != long.MinValue)
		{
			long num = 150 - (_ctx.Clock.NowMs - _lastHardwareAt761);
			if (num > 0)
			{
				_ctx.Clock.Sleep((int)Math.Min(num, 150L));
			}
		}
	}

	private static bool NeedsClear761(byte[]? previous, int count)
	{
		if (previous == null)
		{
			return true;
		}
		if (previous[6] <= count)
		{
			return false;
		}
		for (int i = 7 + 3 * count; i < previous.Length; i++)
		{
			if (previous[i] != 0)
			{
				return true;
			}
		}
		return false;
	}

	private TxResult SendTimed761(int slot, byte[] bytes)
	{
		long nowMs = _ctx.Clock.NowMs;
		_sendResult761[slot] = -1;
		try
		{
			TxResult txResult = _port.Send(HidReportKind.FeatureSet, bytes);
			_sendResult761[slot] = (int)txResult;
			return txResult;
		}
		finally
		{
			long num = Math.Max(0L, _ctx.Clock.NowMs - nowMs);
			_sendCount761[slot]++;
			_sendMs761[slot] += num;
			_sendMaxMs761[slot] = Math.Max(_sendMaxMs761[slot], num);
			if (slot < 4 && _sendResult761[slot] == 0)
			{
				_acceptedSendCount761[slot]++;
				_acceptedSendMs761[slot] += num;
			}
		}
	}

	private void ReportTiming761(long started, bool force)
	{
		long nowMs = _ctx.Clock.NowMs;
		bool flag = _timingAt761 == long.MinValue || nowMs - _timingAt761 >= 60000;
		if (!flag && (!force || _failureLogged761))
		{
			return;
		}
		if (flag)
		{
			_failureLogged761 = false;
		}
		if (force)
		{
			_failureLogged761 = true;
		}
		long num = Math.Max(0L, nowMs - ((_timingAt761 == long.MinValue) ? started : _timingAt761));
		string text = ((num > 0) ? (_changedCompleteCount761 * 1000000 / num).ToString() : "unknown");
		string text2 = ((_changedCompleteStreamMs761 > 0) ? (_changedCompleteCount761 * 1000000 / _changedCompleteStreamMs761).ToString() : "unknown");
		string text3;
		if (_changedCompleteCount761 <= 0 || _changedCompleteStreamMs761 <= 0)
		{
			text3 = "unknown";
		}
		else
		{
			text3 = ((Caps.StreamMaxFps * _changedCompleteStreamMs761 > 1000 * _changedCompleteCount761) ? "1" : "0");
		}
		int num2 = 0;
		double num3 = 0.0;
		DeviceHealthState health = _port.Health;
		bool flag2 = (uint)(health - 1) <= 1u;
		bool flag3 = flag2;
		for (int i = 0; i < 4; i++)
		{
			if ((_enabledMask761 & (1 << i)) != 0)
			{
				num2++;
				if (_sendResult761[i] != 0 || _acceptedSendCount761[i] == 0L || _acceptedSendMs761[i] <= 0)
				{
					flag3 = false;
				}
				else
				{
					num3 += (double)_acceptedSendMs761[i] / (double)_acceptedSendCount761[i];
				}
			}
		}
		string text4 = ((((num2 > 0) & flag3) && num3 > 0.0) ? ((long)(1000000.0 / num3)).ToString() : "unknown");
		string text5 = "mystic 761 timing device=" + Id + " protocol=set_only revision=3 cap_fps=" + Caps.StreamMaxFps + " feature_len=" + _port.Info.FeatureLen + " window_ms=" + num + " applies=" + _applyCount761 + " completed=" + _completeCount761 + " apply_ms=" + _applyMs761 + " apply_max_ms=" + _applyMaxMs761 + " unchanged_headers=" + _unchanged761 + " reinits=" + _reinitCount761 + " last_reinit=" + (_lastReinit761?.ToString() ?? "none") + " health=" + _port.Health.ToString() + " readback=not_sampled changed_completed=" + _changedCompleteCount761 + " changed_headers=" + _changedCompleteHeaders761 + " changed_stream_ms=" + _changedCompleteStreamMs761 + " accepted_changed_fps_x1000=" + text + " io_ceiling_fps_x1000=" + text2 + " transport_bound=" + text3 + " connected_headers=unknown padded_len=" + _port.Info.FeatureLen + " enabled_headers=" + num2 + " enabled_mask=" + _enabledMask761 + " configured_leds=" + string.Join(",", _plan.Select((MysticZonePlan p) => p.LedCount)) + " predicted_enabled_io_ceiling_fps_x1000=" + text4 + " tail_clears=" + _clearCount761 + " tail_clear_ms=" + _clearMs761 + " disabled_skipped=" + _disabledSkipped761;
		int[] array = new int[5] { 4, 3, 0, 1, 2 };
		foreach (int num5 in array)
		{
			string text6 = ((num5 == 4) ? "config50" : _plan[num5].Zone.ToString());
			string text7;
			if (_sendCount761[num5] != 0L)
			{
				if (_sendResult761[num5] >= 0)
				{
					TxResult txResult = (TxResult)_sendResult761[num5];
					text7 = txResult.ToString();
				}
				else
				{
					text7 = "exception";
				}
			}
			else
			{
				text7 = "none";
			}
			string text8 = text7;
			text5 = text5 + " " + text6 + "[len=" + ((num5 == 4) ? _policy761.Config.Length : 727) + ",n=" + _sendCount761[num5] + ",ms=" + _sendMs761[num5] + ",max_ms=" + _sendMaxMs761[num5] + ",last=" + text8 + "]";
		}
		RgbLog.Info(text5);
		_timingAt761 = nowMs;
		_applyCount761 = (_completeCount761 = (_applyMs761 = (_applyMaxMs761 = (_unchanged761 = (_reinitCount761 = 0L)))));
		_changedCompleteCount761 = (_changedCompleteHeaders761 = (_changedCompleteStreamMs761 = 0L));
		_clearCount761 = (_clearMs761 = (_disabledSkipped761 = 0L));
		Array.Clear(_sendCount761);
		Array.Clear(_sendMs761);
		Array.Clear(_sendMaxMs761);
		Array.Clear(_acceptedSendCount761);
		Array.Clear(_acceptedSendMs761);
	}

	private void Debounce52()
	{
		if (_last52Ms != long.MinValue)
		{
			long num = 150 - (_ctx.Clock.NowMs - _last52Ms);
			if (num > 0)
			{
				_ctx.Clock.Sleep((int)num);
			}
		}
	}

	private void Reserve52(int count)
	{
		Debounce52();
		int num = 10;
		for (int i = 0; i < 3; i++)
		{
			long nowMs = _ctx.Clock.NowMs;
			while (_set52Times.Count > 0 && nowMs - _set52Times.Peek() >= 1000)
			{
				_set52Times.Dequeue();
			}
			int num2 = _set52Times.Count + count - num;
			if (num2 <= 0)
			{
				break;
			}
			long value = _set52Times.ElementAt(num2 - 1) + 1000 - nowMs;
			_ctx.Clock.Sleep((int)Math.Clamp(value, 1L, 1000L));
		}
	}

	private void Note52(TxResult tx)
	{
		if (((uint)(tx - 5) > 5u && (uint)(tx - 12) > 2u) || 1 == 0)
		{
			_set52Times.Enqueue(_ctx.Clock.NowMs);
			while (_set52Times.Count > 10)
			{
				_set52Times.Dequeue();
			}
		}
	}

	private void Refused(TxResult tx, string what)
	{
		switch (tx)
		{
		case TxResult.Ok:
		case TxResult.RateLimited:
		case TxResult.Held:
		case TxResult.DeviceDisabled:
		case TxResult.TransportClosed:
			break;
		case TxResult.Timeout:
		case TxResult.BusError:
			RgbLog.Once("mystic:io:" + Id + ":" + what, "mystic transfer failed on " + Id + " stage=" + what + " result=" + tx);
			break;
		default:
			RgbLog.Once("mystic:refused:" + Id + ":" + what + ":" + tx, "mystic " + what + " refused on " + Id + ": " + tx);
			break;
		}
	}

	private void Kill(string reason)
	{
		_dead = true;
		RgbLog.Once("mystic:dead:" + Id, "mystic disabled " + Id + ": " + reason);
	}

	private MysticZoneSetting?[] AllZones(MysticZoneSetting s)
	{
		MysticZoneSetting?[] array = new MysticZoneSetting?[ZoneSlots];
		foreach (MysticZonePlan item in _plan)
		{
			array[(int)item.Zone] = s;
		}
		return array;
	}

	private bool EveryZoneUniform(Rgb8[] frame)
	{
		foreach (MysticZonePlan item in _plan)
		{
			Rgb8 rgb = frame[item.FrameStart];
			for (int i = 1; i < item.LedCount; i++)
			{
				if (frame[item.FrameStart + i] != rgb)
				{
					return false;
				}
			}
		}
		return true;
	}

	private MysticZoneSetting?[] ZoneStatics(Rgb8[] frame)
	{
		MysticZoneSetting?[] array = new MysticZoneSetting?[ZoneSlots];
		foreach (MysticZonePlan item in _plan)
		{
			array[(int)item.Zone] = MysticLightStateBuilder.StaticOf(frame[item.FrameStart + item.LedCount / 2]);
		}
		return array;
	}

	private static string Printable(string s)
	{
		string text = new string(s.Where((char ch) => ch >= ' ' && ch <= '~').ToArray()).Trim();
		if (text.Length <= 64)
		{
			return text;
		}
		return text.Substring(0, 64);
	}
}
