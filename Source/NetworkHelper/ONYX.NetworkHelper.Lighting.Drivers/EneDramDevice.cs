using System;
using System.Collections.Generic;
using System.Globalization;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class EneDramDevice : IRgbDevice, IRgbPersistentFault, IRgbFrameOutcomeSource
{
	internal readonly record struct MotionCounts(long ChangedAttempts, long UnchangedSkips, long ColourComplete, long ColourIncomplete, long ColourBatchesOk, TxResult LastResult);

	private enum BlockMode
	{
		Single,
		Trial,
		Multi
	}

	public const int HealthIdleMs = 60000;

	private readonly SmbusDeviceHandle _handle;

	private readonly IRgbClock _clock;

	private readonly ushort _base;

	private readonly RgbZone[] _zones;

	private readonly object _sync = new object();

	private readonly Rgb8?[] _shadow;

	private bool _direct;

	private bool _dead;

	private bool _closed;

	private long _lastIoMs = long.MinValue;

	private readonly bool _persistentBreaker;

	private readonly bool _xtreem;

	private readonly bool _reverseLogical;

	private string? _fault;

	private MotionCounts _motion;

	private MotionCounts _motionLogged;

	private long _motionWindowStartMs = long.MinValue;

	private long _motionApplyMsTotal;

	private long _motionApplyMsMax;

	private TxResult _frameResult;

	private RgbFrameOutcome _frameOutcome;

	private int _frameColourBatches;

	private BlockMode _mode;

	internal MotionCounts MotionStats
	{
		get
		{
			lock (_sync)
			{
				return _motion;
			}
		}
	}

	internal string BlockState
	{
		get
		{
			lock (_sync)
			{
				return _mode.ToString().ToLowerInvariant();
			}
		}
	}

	public string Id { get; }

	public RgbFamily Family => RgbFamily.EneDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "ene";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public byte Address => _handle.Address;

	public int LedCount { get; }

	public int ZoneIndex { get; }

	internal bool ReverseLogical => _reverseLogical;

	internal EneDramDevice(SmbusDeviceHandle handle, IRgbClock clock, string name, int leds, ushort colourBase, string fieldLine, int? zoneIndex = null, bool persistentBreaker = false, bool xtreem = false, bool reverseLogical = true)
	{
		_persistentBreaker = persistentBreaker;
		_xtreem = xtreem;
		_reverseLogical = reverseLogical;
		_handle = handle;
		_clock = clock;
		_base = colourBase;
		LedCount = leds;
		Id = DeviceIdFor(handle.Address);
		Name = name;
		ZoneIndex = zoneIndex ?? ZoneIndexFor(handle.Address);
		Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		_zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, ZoneIndex, leds)
		};
		_shadow = new Rgb8?[leds];
		FieldLine = fieldLine;
		_mode = ((!xtreem) ? BlockMode.Trial : BlockMode.Single);
	}

	public static string DeviceIdFor(byte addr7)
	{
		return "ram:e" + addr7.ToString("x2");
	}

	public static int ZoneIndexFor(byte addr7)
	{
		if (addr7 < 112)
		{
			return 8 + (addr7 - 57);
		}
		return addr7 - 112;
	}

	public void Apply(RgbOutput output)
	{
		lock (_sync)
		{
			_frameOutcome = RgbFrameOutcome.Unknown;
			_frameColourBatches = 0;
			if (output == null)
			{
				return;
			}
			bool flag = _closed || _dead;
			if (!flag)
			{
				DeviceHealthState health = _handle.Health;
				bool flag2 = (uint)(health - 1) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				_frameOutcome = RgbFrameOutcome.Failed;
				return;
			}
			Rgb8[] array;
			switch (output.Kind)
			{
			case RgbOutputKind.Off:
				array = Array.Empty<Rgb8>();
				break;
			case RgbOutputKind.Frame:
				array = output.Frame;
				break;
			default:
				RgbLog.Once("ene:hw-output:" + Id, "ene " + Id + ": unexpected hw output ignored");
				return;
			}
			int ledCount = LedCount;
			Rgb8[] array2 = new Rgb8[ledCount];
			List<int> list = new List<int>(ledCount);
			for (int i = 0; i < ledCount; i++)
			{
				int num;
				if (_xtreem)
				{
					num = ((i < EneDram.XtFold.Length) ? EneDram.XtFold[i] : i);
				}
				else
				{
					num = (_reverseLogical ? (ledCount - 1 - i) : i);
				}
				array2[i] = ((num < array.Length) ? array[num] : Rgb8.Black);
				if (!_direct || _shadow[i] != array2[i])
				{
					list.Add(i);
				}
			}
			if (_direct && list.Count == 0)
			{
				_frameOutcome = RgbFrameOutcome.CompletedUnchanged;
				_motion = _motion with
				{
					UnchangedSkips = _motion.UnchangedSkips + 1
				};
				LogMotion();
				return;
			}
			long nowMs = _clock.NowMs;
			if (_motionWindowStartMs == long.MinValue)
			{
				_motionWindowStartMs = nowMs;
			}
			_motion = _motion with
			{
				ChangedAttempts = _motion.ChangedAttempts + 1
			};
			_frameResult = TxResult.ProgrammingError;
			if (_lastIoMs != long.MinValue && nowMs - _lastIoMs > 60000 && !HealthOk())
			{
				FinishMotion(complete: false, nowMs);
				return;
			}
			_handle.BeginFrame();
			bool complete = false;
			try
			{
				if (!_direct)
				{
					TxResult txResult = _handle.Execute(_xtreem ? EneDram.EnterDirectXtreem : EneDram.EnterDirect);
					if (txResult != TxResult.Ok)
					{
						_frameResult = txResult;
						NoteFailure(txResult);
						return;
					}
					_direct = true;
					_lastIoMs = _clock.NowMs;
				}
				List<(int, int)> blocks = Plan(list, (_mode == BlockMode.Single) ? 1 : 5);
				(int, int)? tuple = null;
				if (_mode == BlockMode.Trial)
				{
					tuple = Verifiable(blocks, array2);
					if (!tuple.HasValue)
					{
						blocks = Plan(list, 1);
					}
				}
				if (Send(blocks, array2))
				{
					if (tuple.HasValue)
					{
						(int, int) valueOrDefault = tuple.GetValueOrDefault();
						complete = Verify(valueOrDefault, blocks, array2);
					}
					else
					{
						complete = true;
					}
				}
			}
			finally
			{
				_handle.EndFrame();
				FinishMotion(complete, nowMs);
			}
		}
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		lock (_sync)
		{
			RgbFrameOutcome frameOutcome = _frameOutcome;
			_frameOutcome = RgbFrameOutcome.Unknown;
			return frameOutcome;
		}
	}

	private ushort Reg(int k)
	{
		return (ushort)(_base + 3 * k);
	}

	internal static List<(int Start, int Count)> Plan(IReadOnlyList<int> changed, int maxLeds)
	{
		List<(int, int)> list = new List<(int, int)>();
		int i = 0;
		while (i < changed.Count)
		{
			int num = changed[i];
			int num2 = num;
			for (i++; i < changed.Count && changed[i] - num < maxLeds; i++)
			{
				num2 = changed[i];
			}
			list.Add((num, num2 - num + 1));
		}
		return list;
	}

	private (int Start, int Count)? Verifiable(List<(int Start, int Count)> blocks, Rgb8[] wire)
	{
		foreach (var block in blocks)
		{
			int num = block.Start + block.Count - 1;
			if (block.Count > 1)
			{
				Rgb8? rgb = _shadow[num];
				if (rgb.HasValue && rgb.GetValueOrDefault().G != wire[num].G)
				{
					return block;
				}
			}
		}
		return null;
	}

	private bool Send(List<(int Start, int Count)> blocks, Rgb8[] wire)
	{
		for (int i = 0; i < blocks.Count; i += 2)
		{
			(int, int) tuple = blocks[i];
			SmbusBatch batch = ((i + 1 < blocks.Count) ? new SmbusBatch(EneDram.Pointer(Reg(tuple.Item1)), Block(wire, tuple), EneDram.Pointer(Reg(blocks[i + 1].Start)), Block(wire, blocks[i + 1])) : new SmbusBatch(EneDram.Pointer(Reg(tuple.Item1)), Block(wire, tuple)));
			TxResult txResult = _handle.Execute(batch);
			if (txResult != TxResult.Ok)
			{
				_frameResult = txResult;
				if (_mode == BlockMode.Trial && (tuple.Item2 > 1 || (i + 1 < blocks.Count && blocks[i + 1].Count > 1)))
				{
					Fall("write " + txResult);
				}
				NoteFailure(txResult);
				return false;
			}
			_motion = _motion with
			{
				ColourBatchesOk = _motion.ColourBatchesOk + 1
			};
			_frameColourBatches++;
			(int, int)[] array = ((i + 1 >= blocks.Count) ? new (int, int)[1] { tuple } : new (int, int)[2]
			{
				tuple,
				blocks[i + 1]
			});
			for (int j = 0; j < array.Length; j++)
			{
				(int, int) tuple2 = array[j];
				var (k, _) = tuple2;
				for (; k < tuple2.Item1 + tuple2.Item2; k++)
				{
					_shadow[k] = wire[k];
				}
			}
			_lastIoMs = _clock.NowMs;
		}
		return true;
	}

	private bool Verify((int Start, int Count) p, List<(int Start, int Count)> blocks, Rgb8[] wire)
	{
		int num = p.Start + p.Count - 1;
		byte g = wire[num].G;
		Span<byte> readInto = stackalloc byte[1];
		TxResult txResult = _handle.Execute(EneDram.ReadRegs((ushort)(Reg(num) + 2)), readInto);
		if (txResult == TxResult.Ok && readInto[0] == g)
		{
			_mode = BlockMode.Multi;
			RgbLog.Once("ene:blocks:" + Id, "ene " + Id + ": " + 15 + "-byte colour blocks verified (read back " + readInto[0].ToString("X2") + ")");
			return true;
		}
		Fall((txResult == TxResult.Ok) ? ("read back " + readInto[0].ToString("X2") + " expected " + g.ToString("X2")) : ("read " + txResult));
		if (txResult != TxResult.Ok)
		{
			_frameResult = txResult;
			NoteFailure(txResult);
		}
		List<int> list = new List<int>();
		foreach (var block in blocks)
		{
			if (block.Count > 1)
			{
				var (i, _) = block;
				for (; i < block.Start + block.Count; i++)
				{
					_shadow[i] = null;
					list.Add(i);
				}
			}
		}
		if (txResult == TxResult.Ok)
		{
			return Send(Plan(list, 1), wire);
		}
		return false;
	}

	private void FinishMotion(bool complete, long startMs)
	{
		RgbFrameOutcome frameOutcome;
		if (complete)
		{
			frameOutcome = RgbFrameOutcome.CompletedChanged;
		}
		else
		{
			RgbFrameOutcome rgbFrameOutcome;
			if (_frameColourBatches > 0)
			{
				rgbFrameOutcome = RgbFrameOutcome.Partial;
			}
			else
			{
				RgbFrameOutcome rgbFrameOutcome2;
				if (_frameResult == TxResult.Held)
				{
					rgbFrameOutcome2 = RgbFrameOutcome.Held;
				}
				else
				{
					TxResult frameResult = _frameResult;
					bool flag = ((frameResult == TxResult.Busy || frameResult == TxResult.RateLimited) ? true : false);
					rgbFrameOutcome2 = (flag ? RgbFrameOutcome.Deferred : RgbFrameOutcome.Failed);
				}
				rgbFrameOutcome = rgbFrameOutcome2;
			}
			frameOutcome = rgbFrameOutcome;
		}
		_frameOutcome = frameOutcome;
		_motion = _motion with
		{
			ColourComplete = _motion.ColourComplete + (complete ? 1 : 0),
			ColourIncomplete = _motion.ColourIncomplete + ((!complete) ? 1 : 0),
			LastResult = ((!complete) ? _frameResult : TxResult.Ok)
		};
		long num = Math.Max(0L, _clock.NowMs - startMs);
		_motionApplyMsTotal += num;
		_motionApplyMsMax = Math.Max(_motionApplyMsMax, num);
		LogMotion();
	}

	private void LogMotion()
	{
		if (_motionWindowStartMs != long.MinValue)
		{
			long num = _clock.NowMs - _motionWindowStartMs;
			if (num >= 60000)
			{
				long num2 = _motion.ColourComplete - _motionLogged.ColourComplete;
				RgbLog.Info("ene motion device=" + Id + " addr=" + Address.ToString("X2") + " window_ms=" + num + " changed_attempts=" + (_motion.ChangedAttempts - _motionLogged.ChangedAttempts) + " unchanged_skips=" + (_motion.UnchangedSkips - _motionLogged.UnchangedSkips) + " colour_complete=" + num2 + " colour_incomplete=" + (_motion.ColourIncomplete - _motionLogged.ColourIncomplete) + " colour_batches_ok=" + (_motion.ColourBatchesOk - _motionLogged.ColourBatchesOk) + " completed_changed_hz=" + ((double)num2 * 1000.0 / (double)num).ToString("F3", CultureInfo.InvariantCulture) + " apply_ms_total=" + _motionApplyMsTotal + " apply_ms_max=" + _motionApplyMsMax + " frame_cap_drops_total=" + _handle.FramesDropped + " raw_governor_drops_total=" + _handle.Rate.Dropped + " last_result=" + _motion.LastResult.ToString() + " block=" + BlockState + " policy_cap=" + Caps.StreamMaxFps + " evidence=software_protocol_completion");
				_motionLogged = _motion;
				_motionWindowStartMs = _clock.NowMs;
				_motionApplyMsTotal = (_motionApplyMsMax = 0L);
			}
		}
	}

	private void Fall(string why)
	{
		if (_mode == BlockMode.Trial)
		{
			_mode = BlockMode.Single;
			RgbLog.Once("ene:blocks-off:" + Id, "ene " + Id + ": multi-LED colour block not accepted (" + why + "); 3-byte blocks for this session");
		}
	}

	private static SmbusOp Block(Rgb8[] wire, (int Start, int Count) b)
	{
		byte[] array = new byte[3 * b.Count];
		for (int i = 0; i < b.Count; i++)
		{
			Rgb8 rgb = wire[b.Start + i];
			array[3 * i] = rgb.R;
			array[3 * i + 1] = rgb.B;
			array[3 * i + 2] = rgb.G;
		}
		return SmbusOp.WriteBlockData(3, array);
	}

	private bool HealthOk()
	{
		TxResult txResult = _handle.ReadByteData(160, out var value);
		if (txResult == TxResult.Ok && value == (_xtreem ? 32 : 0))
		{
			_lastIoMs = _clock.NowMs;
			return true;
		}
		if (txResult == TxResult.Ok)
		{
			_frameResult = TxResult.DeviceDisabled;
			_dead = true;
			RgbLog.Once("ene:health:" + Id, "ene " + Id + ": health read 0xA0=" + value.ToString("X2") + ", not driven this session");
			if (_persistentBreaker && _fault == null)
			{
				_fault = "identity_changed";
			}
		}
		else
		{
			_frameResult = txResult;
			NoteFailure(txResult);
		}
		return false;
	}

	private void NoteFailure(TxResult r)
	{
		bool flag = _persistentBreaker;
		if (flag)
		{
			DeviceHealthState health = _handle.Health;
			bool flag2 = (uint)(health - 3) <= 1u;
			flag = flag2;
		}
		if (flag && _fault == null)
		{
			_fault = "io_" + r.ToString().ToLowerInvariant();
		}
	}

	public string? TakeFault()
	{
		lock (_sync)
		{
			string fault = _fault;
			if (!string.IsNullOrEmpty(fault))
			{
				_fault = "";
				return fault;
			}
			return null;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		lock (_sync)
		{
			_direct = false;
			Array.Clear(_shadow);
		}
	}

	public void Close()
	{
		lock (_sync)
		{
			_closed = true;
			Array.Clear(_shadow);
		}
	}
}
