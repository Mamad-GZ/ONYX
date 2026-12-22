using System;
using System.Collections.Generic;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class S40GDevice : IRgbDevice, IRgbFrameOutcomeSource
{
	private readonly S40GPort _port;

	private readonly S40GProfile _profile;

	private byte[]? _shadow;

	private bool _direct;

	private RgbFrameOutcome _outcome;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.S40G;

	public RgbBusKind Bus => RgbBusKind.Storage;

	public string Brand => "xpg";

	public string Name => "XPG SPECTRIX S40G RGB";

	public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.StorageDirect, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 250);

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	internal S40GDevice(string key, string firmware, S40GProfile profile, IS40GIdentityIo io, HoldGate hold, Func<bool> allowed, IRgbClock? clock = null)
		: this(key, firmware, profile, io, hold, (bool _) => allowed(), clock)
	{
	}

	internal S40GDevice(string key, string firmware, S40GProfile profile, IS40GIdentityIo io, HoldGate hold, Func<bool, bool> allowed, IRgbClock? clock = null)
	{
		Id = "ssd:s40g:" + key;
		_profile = profile;
		_port = new S40GPort(io, profile, Id, hold, allowed, clock ?? SystemRgbClock.Instance);
		Zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.StorageStrip, 0, profile.Leds)
		};
		FieldLine = "model=XPG_SPECTRIX_S40G firmware=" + firmware + " ene=" + profile.Name + " generation=" + profile.Generation + " leds=" + profile.Leds + " identity_reads=160 command_effects=FA:00000001,FB:00000001 profile=verified physical_state=unverified";
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Unknown;
		DeviceHealthState health = _port.Health;
		if ((uint)(health - 4) <= 1u)
		{
			_outcome = RgbFrameOutcome.Failed;
			return;
		}
		RgbOutputKind kind = output.Kind;
		if ((uint)kind > 1u)
		{
			_outcome = RgbFrameOutcome.Failed;
			return;
		}
		if (output.Kind == RgbOutputKind.Frame && output.Frame.Length != _profile.Leds)
		{
			_outcome = RgbFrameOutcome.Failed;
			return;
		}
		byte[] array = new byte[_profile.Leds * 3];
		if (output.Kind == RgbOutputKind.Frame)
		{
			for (int i = 0; i < _profile.Leds; i++)
			{
				Rgb8 rgb = output.Frame[i];
				array[i * 3] = rgb.R;
				array[i * 3 + 1] = rgb.B;
				array[i * 3 + 2] = rgb.G;
			}
		}
		if (_direct && _shadow != null && array.AsSpan().SequenceEqual(_shadow))
		{
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		int num = 0;
		if (!_direct)
		{
			TxResult txResult = _port.Write(S40GControlProtocol.Control(32800));
			if (txResult != TxResult.Ok)
			{
				Finish(txResult, num);
				return;
			}
			num++;
			txResult = _port.Write(S40GControlProtocol.Control(32928));
			if (txResult != TxResult.Ok)
			{
				Finish(txResult, num);
				return;
			}
			num++;
			_direct = true;
		}
		for (int j = 0; j < array.Length; j += 24)
		{
			int length = Math.Min(24, array.Length - j);
			TxResult txResult = _port.Write(S40GControlProtocol.Colors(_profile, j, array.AsSpan(j, length)));
			if (txResult != TxResult.Ok)
			{
				_shadow = null;
				Finish(txResult, num);
				return;
			}
			num++;
		}
		_shadow = array;
		_outcome = RgbFrameOutcome.CompletedChanged;
	}

	private void Finish(TxResult result, int completed)
	{
		_outcome = ((completed > 0) ? RgbFrameOutcome.Partial : (result switch
		{
			TxResult.RateLimited => RgbFrameOutcome.Deferred, 
			TxResult.Held => RgbFrameOutcome.Held, 
			_ => RgbFrameOutcome.Failed, 
		}));
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_shadow = null;
		_direct = false;
		_outcome = RgbFrameOutcome.Unknown;
	}

	public void Close()
	{
		_port.Dispose();
	}
}
