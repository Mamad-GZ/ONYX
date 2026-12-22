using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AorusDramDevice : IRgbDevice, IRgbFrameOutcomeSource
{
	public const string DeviceId = "ram:a67";

	public const int LedCount = 6;

	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.Static, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true);

	private readonly SmbusDeviceHandle _handle;

	private readonly object _sync = new object();

	private readonly RgbZone[] _zones = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 6)
	};

	private Rgb8[]? _shadow;

	private Rgb8? _nativeColour;

	private bool _direct;

	private bool _closed;

	private bool _off;

	private RgbFrameOutcome _outcome;

	public string Id => "ram:a67";

	public RgbFamily Family => RgbFamily.AorusDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "gigabyte";

	public string Name => "AORUS RGB DDR4 (shared 6-LED controller)";

	public RgbDeviceCaps Caps => DeviceCaps;

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public int Sticks { get; }

	internal AorusDramDevice(SmbusDeviceHandle handle, int sticks, string fieldLine)
	{
		_handle = handle;
		Sticks = sticks;
		FieldLine = fieldLine;
	}

	public void Apply(RgbOutput output)
	{
		if (output == null)
		{
			return;
		}
		lock (_sync)
		{
			_outcome = RgbFrameOutcome.Unknown;
			bool flag = _closed;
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
			if (output.Kind == RgbOutputKind.Off)
			{
				if (_off)
				{
					_outcome = RgbFrameOutcome.CompletedUnchanged;
					return;
				}
				TxResult txResult = _handle.Execute(Packet(63, 0, Rgb8.Black, full: true));
				if (txResult == TxResult.Ok)
				{
					ClearState();
					_off = true;
					_outcome = RgbFrameOutcome.CompletedChanged;
				}
				else
				{
					Fail(txResult, partial: false);
				}
			}
			else if (output.Kind == RgbOutputKind.Hw)
			{
				if (output.Hw.Length != 1 || output.Hw[0].Mode != HwMode.Static)
				{
					return;
				}
				Rgb8 color = output.Hw[0].Color;
				if (!_direct && !_off && _nativeColour == color)
				{
					_outcome = RgbFrameOutcome.CompletedUnchanged;
					return;
				}
				TxResult txResult2 = _handle.Execute(Packet(63, 1, color, full: true));
				if (txResult2 == TxResult.Ok)
				{
					ClearState();
					_nativeColour = color;
					_outcome = RgbFrameOutcome.CompletedChanged;
				}
				else
				{
					Fail(txResult2, partial: false);
				}
			}
			else
			{
				if (output.Kind != RgbOutputKind.Frame)
				{
					return;
				}
				Rgb8[] array = new Rgb8[6];
				for (int i = 0; i < array.Length && i < output.Frame.Length; i++)
				{
					array[i] = output.Frame[i];
				}
				if (!_direct || _shadow == null || !array.AsSpan().SequenceEqual(_shadow))
				{
					_handle.BeginFrame();
					int num = 0;
					try
					{
						for (int j = 0; j < 6; j++)
						{
							if (!_direct || _shadow == null || !(_shadow[j] == array[j]))
							{
								TxResult txResult3 = _handle.Execute(Packet((byte)(1 << j), 2, array[j], !_direct));
								if (txResult3 != TxResult.Ok)
								{
									Fail(txResult3, num > 0);
									return;
								}
								_direct = true;
								num++;
							}
						}
						_shadow = array;
						_nativeColour = null;
						_off = false;
						_outcome = RgbFrameOutcome.CompletedChanged;
						return;
					}
					finally
					{
						_handle.EndFrame();
					}
				}
				_outcome = RgbFrameOutcome.CompletedUnchanged;
			}
		}
	}

	internal static SmbusBatch Packet(byte mask, byte mode, Rgb8 colour, bool full)
	{
		byte[] array = new byte[full ? 32 : 15];
		array[0] = mask;
		array[9] = mode;
		array[10] = 100;
		array[12] = colour.B;
		array[13] = colour.G;
		array[14] = colour.R;
		if ((mode == 2) & full)
		{
			array[16] = 1;
			array[22] = 2;
			array[29] = 1;
			array[30] = 1;
		}
		return new SmbusBatch(SmbusOp.WriteBlockData(32, array), SmbusOp.WriteByteData(40, 15));
	}

	private void ClearState()
	{
		_shadow = null;
		_nativeColour = null;
		_direct = false;
		_off = false;
	}

	private void Fail(TxResult result, bool partial)
	{
		ClearState();
		RgbFrameOutcome outcome;
		if (partial)
		{
			outcome = RgbFrameOutcome.Partial;
		}
		else
		{
			RgbFrameOutcome rgbFrameOutcome;
			if (result == TxResult.Held)
			{
				rgbFrameOutcome = RgbFrameOutcome.Held;
			}
			else
			{
				bool flag = ((result == TxResult.Timeout || result == TxResult.RateLimited || result == TxResult.Aborted) ? true : false);
				rgbFrameOutcome = (flag ? RgbFrameOutcome.Deferred : RgbFrameOutcome.Failed);
			}
			outcome = rgbFrameOutcome;
		}
		_outcome = outcome;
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
			ClearState();
		}
	}

	public void Close()
	{
		lock (_sync)
		{
			_closed = true;
			ClearState();
		}
	}
}
