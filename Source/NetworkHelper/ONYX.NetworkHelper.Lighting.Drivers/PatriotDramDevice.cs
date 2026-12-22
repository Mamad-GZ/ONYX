using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class PatriotDramDevice : IRgbDevice
{
	private readonly SmbusDeviceHandle _handle;

	private readonly PatriotKind _kind;

	private readonly RgbZone[] _zones;

	private readonly object _sync = new object();

	private Rgb8[]? _shadow;

	private bool _closed;

	public const string DeviceId = "ram:p77";

	public string Id => "ram:p77";

	public RgbFamily Family => RgbFamily.PatriotDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "patriot";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public int Sticks { get; }

	internal PatriotDramDevice(SmbusDeviceHandle handle, PatriotKind kind, int sticks, string fieldLine)
	{
		_handle = handle;
		_kind = kind;
		Sticks = sticks;
		Name = ((kind == PatriotKind.Steel) ? "Patriot Viper Steel RGB" : "Patriot Viper RGB");
		Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);
		_zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, 0, 5)
		};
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
				RgbLog.Once("patriot:hw-output", "patriot: unexpected hw output ignored");
				return;
			}
			Rgb8[] array2 = new Rgb8[5];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = ((i < array.Length) ? array[i] : Rgb8.Black);
			}
			if (_shadow != null && _shadow.AsSpan().SequenceEqual(array2))
			{
				return;
			}
			List<SmbusOp[]> list = new List<SmbusOp[]>();
			if (_kind == PatriotKind.Viper)
			{
				byte[][] viperEnter = PatriotDram.ViperEnter;
				foreach (byte[] array3 in viperEnter)
				{
					list.Add(PatriotDram.Frame(array3[0], array3[1], array3[2], array3[3]));
				}
			}
			byte b = (byte)((_kind == PatriotKind.Steel) ? 23 : 59);
			for (int k = 0; k < array2.Length; k++)
			{
				list.Add(PatriotDram.Colour((byte)(b + k), array2[k]));
			}
			_handle.BeginFrame();
			try
			{
				for (int l = 0; l < list.Count; l += 2)
				{
					SmbusBatch batch = ((l + 1 < list.Count) ? new SmbusBatch(list[l][0], list[l][1], list[l + 1][0], list[l + 1][1]) : new SmbusBatch(list[l][0], list[l][1]));
					if (_handle.Execute(batch) != TxResult.Ok)
					{
						return;
					}
				}
				_shadow = array2;
			}
			finally
			{
				_handle.EndFrame();
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		lock (_sync)
		{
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
