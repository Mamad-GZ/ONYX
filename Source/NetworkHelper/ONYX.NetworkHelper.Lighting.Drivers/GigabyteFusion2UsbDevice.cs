using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class GigabyteFusion2UsbDevice : IRgbDevice
{
	private readonly record struct SlotTarget(int Zone, int LedOffset, int Index);

	private sealed class DirectTarget
	{
		public int Zone { get; }

		public int LedOffset { get; }

		public Fusion2DirectChannel Channel { get; }

		public Fusion2ColorOrder Order { get; }

		public Rgb8[]? Shadow { get; set; }

		public DirectTarget(int zone, int ledOffset, Fusion2DirectChannel channel, Fusion2ColorOrder order)
		{
			Zone = zone;
			LedOffset = ledOffset;
			Channel = channel;
			Order = order;
		}
	}

	private readonly record struct SlotState(byte Type, Rgb8 Color, byte Bright, int Speed)
	{
		public static SlotState StaticOf(Rgb8 c)
		{
			return new SlotState(1, c, byte.MaxValue, 0);
		}

		public static SlotState From(RgbHwIntent h)
		{
			int num = Math.Clamp(h.Bright, 0, 100);
			int speed = Fusion2Packets.SpeedIndex(h.Speed);
			switch (h.Mode)
			{
			case HwMode.Static:
				return new SlotState(1, h.Color.ScalePct(num), byte.MaxValue, 0);
			case HwMode.Breath:
				return new SlotState(2, h.Color.ScalePct(num), 100, speed);
			case HwMode.Cycle:
			case HwMode.Rainbow:
				return new SlotState(4, Rgb8.Black, RgbMath.ClampByte((double)(num * 255) / 100.0), speed);
			default:
				return StaticOf(Rgb8.Black);
			}
		}

		public byte[] Packet(int index, uint mask)
		{
			return Type switch
			{
				2 => Fusion2Packets.Breathing(index, mask, Color, Speed, Bright), 
				4 => Fusion2Packets.ColorCycle(index, mask, Speed, Bright), 
				_ => Fusion2Packets.Static(index, mask, Color, Bright), 
			};
		}
	}

	private const int HeaderModeSettleMs = 50;

	private const int ConfigSpacingMs = 100;

	private readonly HidPort _port;

	private readonly GigabyteFusion2UsbActivePolicy _policy;

	private readonly IRgbClock _clock;

	private readonly int _len;

	private readonly RgbZone[] _zones;

	private readonly SlotTarget[] _slots;

	private readonly DirectTarget[] _direct;

	private readonly int _totalLeds;

	private readonly byte _directMask;

	private readonly int[] _tableNibbles;

	private readonly Dictionary<int, SlotState> _slotShadow = new Dictionary<int, SlotState>();

	private readonly int[] _zoneSlot;

	private bool _needControl = true;

	private RgbReinitReason? _controlReason;

	private bool _x1Pending;

	private bool _countsPending = true;

	private int[] _knownNibbles;

	private int _mode32 = -1;

	private long _lastConfigMs = long.MinValue;

	private bool _configOpen;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.Fusion2Usb;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "gigabyte";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; } = CapsFor();

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public Fusion2ConfigTable Table { get; }

	public Fusion2Layout Layout { get; }

	public int LampArrayOffSent { get; private set; }

	private bool Usable
	{
		get
		{
			DeviceHealthState health = _port.Health;
			if ((uint)(health - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	internal GigabyteFusion2UsbDevice(HidPort port, GigabyteFusion2UsbActivePolicy policy, Fusion2ConfigTable table, uint[]? cal2, Fusion2Layout layout, in HidCandidate c, RgbDriverContext ctx)
	{
		_port = port;
		_policy = policy;
		Table = table;
		Layout = layout;
		_clock = ctx.Clock;
		_len = Math.Clamp(c.FeatureLen, 64, 1024);
		Id = "fusion2:" + c.Pid.ToString("x4") + ":" + table.DeviceNum;
		string text = "Gigabyte RGB Fusion 2 " + table.ProductString;
		Name = ((text.Length > 64) ? text.Substring(0, 64) : text);
		_tableNibbles = (from ch in Enumerable.Range(0, 6)
			select table.RawNibble(ch)).ToArray();
		_knownNibbles = (int[])_tableNibbles.Clone();
		List<RgbZone> list = new List<RgbZone>();
		List<SlotTarget> list2 = new List<SlotTarget>();
		List<DirectTarget> list3 = new List<DirectTarget>();
		List<int> list4 = new List<int>();
		int num = 0;
		int num2 = 0;
		foreach (var (num3, fusion2DirectChannel) in from x in layout.SingleSlots.Select((int i) => ((int Index, Fusion2DirectChannel Strip))(Index: i, Strip: null)).Concat(layout.OnboardStrips.Select((Fusion2DirectChannel s) => (Index: s.Index, Strip: s)))
			orderby x.Index
			select x)
		{
			if ((object)fusion2DirectChannel == null)
			{
				list2.Add(new SlotTarget(list.Count, num, num3));
				list.Add(new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, num2++, 1));
				num++;
			}
			else
			{
				list3.Add(new DirectTarget(list.Count, num, fusion2DirectChannel, OrderFor(table, cal2, fusion2DirectChannel.CalSlot)));
				list.Add(new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, num2++, fusion2DirectChannel.StreamLeds));
				num += fusion2DirectChannel.StreamLeds;
			}
			list4.Add(num3);
		}
		int num4 = 0;
		foreach (Fusion2DirectChannel header in layout.Headers)
		{
			list3.Add(new DirectTarget(list.Count, num, header, OrderFor(table, cal2, header.CalSlot)));
			list.Add(new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, num4++, header.StreamLeds)
			{
				MaxLeds = Fusion2Layout.HeaderMax(header)
			});
			list4.Add(header.Index);
			num += header.StreamLeds;
		}
		_zones = list.ToArray();
		_slots = list2.ToArray();
		_direct = list3.ToArray();
		_zoneSlot = list4.ToArray();
		_totalLeds = num;
		_directMask = layout.DirectModeBits;
		string text2 = string.Join(",", _direct.Select((DirectTarget d) => d.Channel.Name + "=" + d.Order.Name));
		FieldLine = "fusion2 pid=" + c.Pid.ToString("x4") + " chip=" + layout.Chip.ToString() + " fw=" + table.Firmware + " mi=" + c.Interface + " profile=" + layout.Profile + " argb_headers=" + layout.Headers.Count + " slots=" + string.Join(",", layout.AllSlots) + " fw_id=0x" + table.FwId.ToString("X2") + " product=" + table.ProductString + " devnum=" + table.DeviceNum + " flags=0x" + table.Flags.ToString("X2") + " counts=" + HexBytes(table.RawCountBytes) + " chip_id=" + table.ChipIdText + " rgb_cali=" + Fusion2ColorOrder.Decode(table.RgbCali).Name + " cal2=" + ((layout.Chip != Fusion2Chip.It5711) ? "n/a" : ((cal2 == null) ? "unread" : "ok")) + " orders=[" + text2 + "] onboard=" + layout.Onboard9Leds + "/" + layout.Onboard10Leds;
	}

	public static RgbDeviceCaps CapsFor()
	{
		return new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle, 30, HwSpeed: true, HwBrightness: false, PreferHwForFree: false);
	}

	public void Apply(RgbOutput output)
	{
		if (output == null || !Usable)
		{
			return;
		}
		_configOpen = false;
		if ((!_needControl || TakeControl()) && (!_countsPending || SyncLedCounts()))
		{
			switch (output.Kind)
			{
			case RgbOutputKind.Off:
				ApplyOff();
				break;
			case RgbOutputKind.Frame:
				ApplyFrame(output);
				break;
			case RgbOutputKind.Hw:
				ApplyHw(output);
				break;
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		switch (reason)
		{
		case RgbReinitReason.Takeover:
		case RgbReinitReason.Reenumerated:
			_needControl = true;
			_controlReason = reason;
			_x1Pending = Table.HasLampArray;
			if (reason == RgbReinitReason.Reenumerated)
			{
				_knownNibbles = (int[])_tableNibbles.Clone();
				_countsPending = true;
			}
			ForgetAll();
			break;
		case RgbReinitReason.ReOwn:
			_needControl = true;
			_controlReason = reason;
			ForgetAll();
			break;
		case RgbReinitReason.Resume:
			ForgetAll();
			break;
		case RgbReinitReason.GameEdge:
			ForgetColors();
			break;
		}
	}

	public void Close()
	{
		_port.Close();
	}

	private bool TakeControl()
	{
		if (!BeginConfig(mayDefer: false))
		{
			return false;
		}
		if (_x1Pending)
		{
			if (Table.HasLampArray)
			{
				_policy.ArmLampArrayOff();
				TxResult txResult;
				try
				{
					txResult = Send(Fusion2Packets.LampArrayOff());
				}
				finally
				{
					_policy.DisarmLampArrayOff();
				}
				if (txResult != TxResult.Ok)
				{
					return false;
				}
				LampArrayOffSent++;
			}
			_x1Pending = false;
		}
		RgbReinitReason? controlReason = _controlReason;
		bool flag = _policy.ControllerWideResetSupported;
		if (flag)
		{
			bool flag2;
			switch (controlReason)
			{
			case RgbReinitReason.Takeover:
			case RgbReinitReason.ReOwn:
			case RgbReinitReason.Reenumerated:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		bool flag3 = flag;
		IReadOnlyList<int> readOnlyList;
		if (!flag3)
		{
			readOnlyList = Layout.AllSlots;
		}
		else
		{
			IReadOnlyList<int> readOnlyList2 = Enumerable.Range(0, 11).ToArray();
			readOnlyList = readOnlyList2;
		}
		IReadOnlyList<int> readOnlyList3 = readOnlyList;
		uint num = (flag3 ? 2047u : Layout.FullMask);
		if (flag3 && !_policy.ArmControllerReset(controlReason.GetValueOrDefault()))
		{
			return ControlResetFailed("arm", flag3, num);
		}
		try
		{
			foreach (int item in readOnlyList3)
			{
				if (Ok(Fusion2Packets.ClearSlot(item)))
				{
					continue;
				}
				flag = ControlResetFailed("slot" + item, flag3, num);
				goto end_IL_0119;
			}
			if (!Ok(Fusion2Packets.Apply(num)))
			{
				flag = ControlResetFailed("apply", flag3, num);
			}
			else
			{
				if (Ok(Fusion2Packets.BeatOff()))
				{
					goto IL_01c6;
				}
				flag = ControlResetFailed("beat", flag3, num);
			}
			end_IL_0119:;
		}
		finally
		{
			if (flag3)
			{
				_policy.DisarmControllerReset();
			}
		}
		return flag;
		IL_01c6:
		_needControl = false;
		string text = "fusion2 control id=" + Id + " reason=" + (_controlReason?.ToString() ?? "Initial") + " lamparray=" + (Table.HasLampArray ? 1 : 0) + " x1_sent_total=" + LampArrayOffSent + " full_mask=0x" + Layout.FullMask.ToString("X2") + " reset_scope=" + (flag3 ? "controller" : "physical") + " reset_banks=" + readOnlyList3.Count + " reset_mask=0x" + num.ToString("X2") + " output_mask=0x" + Layout.FullMask.ToString("X2");
		RgbLog.Info(text);
		RgbDiagnosticJournal.Current?.State("fusion2_control_" + Id, "rgb: " + text);
		ForgetAll();
		return true;
	}

	private bool ControlResetFailed(string stage, bool controllerReset, uint resetMask)
	{
		string text = "fusion2 reset failed id=" + Id + " reason=" + (_controlReason?.ToString() ?? "Initial") + " stage=" + stage + " reset_scope=" + (controllerReset ? "controller" : "physical") + " reset_mask=0x" + resetMask.ToString("X2") + " output_mask=0x" + Layout.FullMask.ToString("X2");
		RgbLog.Once("fusion2:reset-failed:" + Id + ":" + stage, text);
		RgbDiagnosticJournal.Current?.State("fusion2_reset_failed_" + Id, "rgb: " + text);
		return false;
	}

	private bool SyncLedCounts()
	{
		int[] array = (int[])_knownNibbles.Clone();
		bool flag = false;
		DirectTarget[] direct = _direct;
		foreach (DirectTarget directTarget in direct)
		{
			int num = Fusion2Packets.CountEnum(directTarget.Channel.StreamLeds);
			if (num > Fusion2Packets.DecodeCountNibble(array[directTarget.Channel.CountChannel]))
			{
				array[directTarget.Channel.CountChannel] = num;
				flag = true;
			}
		}
		if (flag)
		{
			if (!BeginConfig(mayDefer: false) || !Ok(Fusion2Packets.LedCounts(array)))
			{
				return false;
			}
			_knownNibbles = array;
		}
		_countsPending = false;
		return true;
	}

	private bool EnsureHeaderMode(int desired)
	{
		if (_direct.Length == 0 || _mode32 == desired)
		{
			return true;
		}
		if (!BeginConfig(mayDefer: false) || !Ok(Fusion2Packets.HeaderMode((byte)desired)))
		{
			return false;
		}
		_mode32 = desired;
		DirectTarget[] direct = _direct;
		for (int i = 0; i < direct.Length; i++)
		{
			direct[i].Shadow = null;
		}
		_clock.Sleep(50);
		return true;
	}

	private bool BeginConfig(bool mayDefer)
	{
		if (_configOpen)
		{
			return true;
		}
		if (_lastConfigMs != long.MinValue)
		{
			long num = _lastConfigMs + 100 - _clock.NowMs;
			if (num > 0)
			{
				if (mayDefer)
				{
					return false;
				}
				_clock.Sleep((int)num);
			}
		}
		_configOpen = true;
		_lastConfigMs = _clock.NowMs;
		return true;
	}

	private void ApplyFrame(RgbOutput o)
	{
		Rgb8[] frame = o.Frame;
		if (frame.Length != _totalLeds)
		{
			RgbLog.Once("fusion2:frame-size:" + Id, "fusion2 " + Id + " frame size " + frame.Length + " != " + _totalLeds);
		}
		else
		{
			if (!EnsureHeaderMode(_directMask))
			{
				return;
			}
			DirectTarget[] direct = _direct;
			foreach (DirectTarget directTarget in direct)
			{
				Span<Rgb8> span = frame.AsSpan(directTarget.LedOffset, directTarget.Channel.StreamLeds);
				if (directTarget.Shadow == null || !span.SequenceEqual(directTarget.Shadow))
				{
					if (!SendDirect(directTarget, span))
					{
						return;
					}
					directTarget.Shadow = span.ToArray();
				}
			}
			List<(int, SlotState)> list = new List<(int, SlotState)>();
			SlotTarget[] slots = _slots;
			for (int i = 0; i < slots.Length; i++)
			{
				SlotTarget slotTarget = slots[i];
				SlotState slotState = SlotState.StaticOf(frame[slotTarget.LedOffset]);
				if (!_slotShadow.TryGetValue(slotTarget.Index, out var value) || value != slotState)
				{
					list.Add((slotTarget.Index, slotState));
				}
			}
			if (list.Count > 0 && BeginConfig(o.Streaming))
			{
				SendSlots(list);
			}
		}
	}

	private void ApplyHw(RgbOutput o)
	{
		if (o.Hw.Length != _zones.Length)
		{
			RgbLog.Once("fusion2:hw-size:" + Id, "fusion2 " + Id + " hw size " + o.Hw.Length + " != " + _zones.Length);
		}
		else
		{
			if (!EnsureHeaderMode(0))
			{
				return;
			}
			List<(int, SlotState)> list = new List<(int, SlotState)>();
			for (int i = 0; i < _zones.Length; i++)
			{
				SlotState slotState = SlotState.From(o.Hw[i]);
				int num = _zoneSlot[i];
				if (!_slotShadow.TryGetValue(num, out var value) || value != slotState)
				{
					list.Add((num, slotState));
				}
			}
			if (list.Count > 0 && BeginConfig(mayDefer: false))
			{
				SendSlots(list);
			}
		}
	}

	private void ApplyOff()
	{
		SlotState black = SlotState.StaticOf(Rgb8.Black);
		bool flag = Layout.AllSlots.All((int i) => _slotShadow.TryGetValue(i, out var value) && value == black);
		bool flag2 = _direct.All((DirectTarget d) => d.Shadow != null && d.Shadow.All((Rgb8 c) => c == Rgb8.Black));
		if (!flag)
		{
			if (!BeginConfig(mayDefer: false))
			{
				return;
			}
			if (Layout.HasSlot(0))
			{
				if (!Ok(Fusion2Packets.Static(-1, Layout.FullMask, Rgb8.Black, byte.MaxValue)))
				{
					return;
				}
			}
			else
			{
				foreach (int allSlot in Layout.AllSlots)
				{
					if (!Ok(Fusion2Packets.Static(allSlot, (uint)(1 << allSlot), Rgb8.Black, byte.MaxValue)))
					{
						return;
					}
				}
			}
			if (!Ok(Fusion2Packets.Apply(Layout.FullMask)))
			{
				return;
			}
			foreach (int allSlot2 in Layout.AllSlots)
			{
				_slotShadow[allSlot2] = black;
			}
		}
		if (flag2)
		{
			return;
		}
		DirectTarget[] direct = _direct;
		foreach (DirectTarget directTarget in direct)
		{
			Rgb8[] array = new Rgb8[directTarget.Channel.StreamLeds];
			if (!SendDirect(directTarget, array))
			{
				break;
			}
			directTarget.Shadow = array;
		}
	}

	private void SendSlots(List<(int Index, SlotState State)> changes)
	{
		uint num = 0u;
		foreach (var change in changes)
		{
			int item = change.Index;
			SlotState item2 = change.State;
			uint num2 = (uint)(1 << item);
			if (!Ok(item2.Packet(item, num2)))
			{
				return;
			}
			num |= num2;
		}
		if (!Ok(Fusion2Packets.Apply(num)))
		{
			return;
		}
		foreach (var (key, value) in changes)
		{
			_slotShadow[key] = value;
		}
	}

	private bool SendDirect(DirectTarget d, ReadOnlySpan<Rgb8> leds)
	{
		for (int i = 0; i < leds.Length; i += 19)
		{
			int length = Math.Min(19, leds.Length - i);
			if (!Ok(Fusion2Packets.Direct(d.Channel.DirectId, i, leds.Slice(i, length), d.Order)))
			{
				return false;
			}
		}
		return true;
	}

	private TxResult Send(byte[] packet)
	{
		return _port.Send(HidReportKind.FeatureSet, Fusion2Packets.Fit(packet, _len));
	}

	private bool Ok(byte[] packet)
	{
		return Send(packet) == TxResult.Ok;
	}

	private void ForgetAll()
	{
		_mode32 = -1;
		ForgetColors();
	}

	private void ForgetColors()
	{
		_slotShadow.Clear();
		DirectTarget[] direct = _direct;
		for (int i = 0; i < direct.Length; i++)
		{
			direct[i].Shadow = null;
		}
	}

	private static Fusion2ColorOrder OrderFor(Fusion2ConfigTable table, uint[]? cal2, int calSlot)
	{
		return Fusion2ColorOrder.Decode(calSlot switch
		{
			0 => table.CalStrip0, 
			1 => table.CalStrip1, 
			_ => (cal2 != null && calSlot - 2 < cal2.Length) ? cal2[calSlot - 2] : 0u, 
		});
	}

	private static string HexBytes(byte[] b)
	{
		return string.Join(" ", b.Select((byte x) => x.ToString("X2")));
	}
}
