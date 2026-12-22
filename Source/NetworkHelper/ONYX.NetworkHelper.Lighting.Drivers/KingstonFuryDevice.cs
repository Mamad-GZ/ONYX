using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class KingstonFuryDevice : IRgbDevice, IRgbPersistentFault, IRgbFrameOutcomeSource
{
	private readonly SmbusDeviceHandle _handle;

	private readonly IRgbClock _clock;

	private readonly RgbZone[] _zones;

	private readonly bool _ddr5;

	private readonly object _sync = new object();

	private byte[]? _shadow;

	private bool _configured;

	private bool _closed;

	private string? _fault;

	private RgbFrameOutcome _outcome;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.KingstonFuryDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "ene";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public int Slot { get; }

	public int LedCount { get; }

	internal KingstonFuryDevice(SmbusDeviceHandle handle, IRgbClock clock, bool ddr5, byte model, string fieldLine)
	{
		_handle = handle;
		_clock = clock;
		_ddr5 = ddr5;
		Id = DeviceIdFor(handle.Address);
		Name = KingstonFuryProtocol.ModelName(model);
		LedCount = (ddr5 ? 12 : 10);
		Slot = handle.Address - (ddr5 ? 96 : 88);
		_zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, Slot, LedCount)
		};
		Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		FieldLine = fieldLine;
	}

	public static string DeviceIdFor(byte address)
	{
		return "ram:kf" + address.ToString("x2");
	}

	public void Apply(RgbOutput output)
	{
		lock (_sync)
		{
			_outcome = RgbFrameOutcome.Unknown;
			bool flag = output == null || _closed;
			if (!flag)
			{
				DeviceHealthState health = _handle.Health;
				bool flag2 = (uint)(health - 1) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				return;
			}
			RgbOutputKind kind = output.Kind;
			if ((uint)kind > 1u)
			{
				return;
			}
			byte[] array = KingstonFuryProtocol.Colours((output.Kind == RgbOutputKind.Off) ? ReadOnlySpan<Rgb8>.Empty : ((ReadOnlySpan<Rgb8>)output.Frame), LedCount);
			if (_configured && _shadow != null && array.AsSpan().SequenceEqual(_shadow))
			{
				_outcome = RgbFrameOutcome.CompletedUnchanged;
				return;
			}
			_handle.BeginFrame();
			bool flag3 = false;
			bool changed = false;
			try
			{
				if (!Write(new SmbusBatch(SmbusOp.WriteByteData(8, 83)), ref changed))
				{
					return;
				}
				_clock.Sleep(10);
				if (!_configured)
				{
					if (!Write(new SmbusBatch(SmbusOp.WriteByteData(11, 0), SmbusOp.WriteByteData(9, 16), SmbusOp.WriteByteData(12, 1), SmbusOp.WriteByteData(32, 80)), ref changed))
					{
						return;
					}
					_clock.Sleep(10);
				}
				for (int i = 0; i < array.Length; i += 4)
				{
					SmbusOp[] array2 = new SmbusOp[Math.Min(4, array.Length - i)];
					for (int j = 0; j < array2.Length; j++)
					{
						array2[j] = SmbusOp.WriteByteData((byte)(80 + i + j), array[i + j]);
					}
					if (!Write(new SmbusBatch(array2), ref changed))
					{
						return;
					}
				}
				if (Write(new SmbusBatch(SmbusOp.WriteByteData(8, 68)), ref changed))
				{
					_clock.Sleep(10);
					_configured = true;
					_shadow = array;
					flag3 = true;
					_outcome = RgbFrameOutcome.CompletedChanged;
				}
			}
			finally
			{
				_handle.EndFrame();
				if (!flag3)
				{
					_configured = false;
					_shadow = null;
					if (changed && _outcome != RgbFrameOutcome.Failed)
					{
						_outcome = RgbFrameOutcome.Partial;
					}
					flag = _ddr5;
					if (flag)
					{
						DeviceHealthState health = _handle.Health;
						bool flag2 = (uint)(health - 3) <= 1u;
						flag = flag2;
					}
					if (flag && _fault == null)
					{
						_fault = "fury_ddr5_io";
					}
				}
			}
		}
	}

	private bool Write(SmbusBatch batch, ref bool changed)
	{
		TxResult txResult = _handle.Execute(batch);
		if (txResult == TxResult.Ok)
		{
			changed = true;
			return true;
		}
		RgbFrameOutcome outcome;
		if (txResult == TxResult.Held)
		{
			outcome = RgbFrameOutcome.Held;
		}
		else
		{
			bool flag = ((txResult == TxResult.Timeout || txResult == TxResult.RateLimited || txResult == TxResult.Aborted) ? true : false);
			outcome = (flag ? RgbFrameOutcome.Deferred : RgbFrameOutcome.Failed);
		}
		_outcome = outcome;
		return false;
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		lock (_sync)
		{
			RgbFrameOutcome outcome = _outcome;
			_outcome = RgbFrameOutcome.Unknown;
			return outcome;
		}
	}

	public string? TakeFault()
	{
		lock (_sync)
		{
			string? fault = _fault;
			_fault = null;
			return fault;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		lock (_sync)
		{
			_configured = false;
			_shadow = null;
		}
	}

	public void Close()
	{
		lock (_sync)
		{
			_closed = true;
			_shadow = null;
		}
	}
}
