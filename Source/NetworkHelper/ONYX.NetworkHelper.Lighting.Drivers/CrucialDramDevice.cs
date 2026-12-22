using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class CrucialDramDevice : IRgbDevice, IRgbFrameOutcomeSource
{
	private readonly SmbusDeviceHandle _handle;

	private readonly object _sync = new object();

	private Rgb8[]? _shadow;

	private bool _direct;

	private bool _closed;

	private RgbFrameOutcome _outcome;

	public string Id { get; }

	public string Name => "Crucial Ballistix RGB";

	public string Brand => "ene";

	public RgbFamily Family => RgbFamily.CrucialDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public RgbDeviceCaps Caps => CrucialDramFamily.DeviceCaps;

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	internal CrucialDramDevice(SmbusDeviceHandle handle, string fieldLine)
	{
		_handle = handle;
		Id = CrucialDram.Id(handle.Address);
		FieldLine = fieldLine;
		Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, CrucialDram.Zone(handle.Address), 8)
		};
	}

	public void Apply(RgbOutput output)
	{
		lock (_sync)
		{
			_outcome = RgbFrameOutcome.Failed;
			bool flag = _closed || output == null;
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
			Rgb8[] array = new Rgb8[8];
			if (output.Kind == RgbOutputKind.Frame)
			{
				Array.Copy(output.Frame, array, Math.Min(output.Frame.Length, array.Length));
			}
			if (_direct && _shadow != null && array.AsSpan().SequenceEqual(_shadow))
			{
				_outcome = RgbFrameOutcome.CompletedUnchanged;
				return;
			}
			_handle.BeginFrame();
			bool flag3 = false;
			bool changed = false;
			try
			{
				if (!_direct)
				{
					if (!Write(CrucialDram.Mode, ref changed) || !Write(CrucialDram.Apply, ref changed))
					{
						return;
					}
					_direct = true;
				}
				byte[][] array2 = new byte[3][]
				{
					new byte[8],
					new byte[8],
					new byte[8]
				};
				for (int i = 0; i < array.Length; i++)
				{
					Rgb8 rgb = array[array.Length - 1 - i];
					array2[0][i] = rgb.R;
					array2[1][i] = rgb.G;
					array2[2][i] = rgb.B;
				}
				for (int j = 0; j < array2.Length; j++)
				{
					SmbusBatch batch = new SmbusBatch(CrucialDram.Pointer((ushort)(33536 + j * 64)), SmbusOp.WriteBlockData(3, array2[j]));
					if (!Write(batch, ref changed))
					{
						return;
					}
				}
				_shadow = array;
				flag3 = true;
				_outcome = RgbFrameOutcome.CompletedChanged;
			}
			finally
			{
				_handle.EndFrame();
				if (!flag3)
				{
					_shadow = null;
					_direct = false;
					if (changed && _outcome != RgbFrameOutcome.Failed)
					{
						_outcome = RgbFrameOutcome.Partial;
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

	public void Reinit(RgbReinitReason reason)
	{
		lock (_sync)
		{
			_shadow = null;
			_direct = false;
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
