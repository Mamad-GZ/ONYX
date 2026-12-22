using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class Mystic761Policy : HidReportPolicy
{
	private bool _configDone;

	private byte[]? _armedHardware;

	internal byte[]? HardwareBaseline { get; }

	internal Mystic761Profile Profile { get; }

	public byte[] Config { get; }

	public bool ConfigDone => _configDone;

	public override int MaxReportLength => 727;

	public override int ConfigMaxPerSecond => 10;

	public Mystic761Policy()
		: this(MysticReports.Config761)
	{
	}

	public Mystic761Policy(byte[] config, byte[]? hardwareBaseline = null, Mystic761Profile? profile = null)
	{
		Config = (byte[])config.Clone();
		HardwareBaseline = ((hardwareBaseline == null) ? null : ((byte[])hardwareBaseline.Clone()));
		Profile = profile ?? Mystic761Profile.Legacy;
	}

	internal void ArmHardware(byte[]? packet)
	{
		_armedHardware = ((packet == null) ? null : ((byte[])packet.Clone()));
	}

	internal void NoteHardwareSent()
	{
		_configDone = false;
	}

	internal void ForgetConfig()
	{
		_configDone = false;
	}

	public void NoteConfigSent()
	{
		_configDone = true;
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> r)
	{
		if (kind == HidReportKind.FeatureSet && r.Length > 289 && r[0] == 80)
		{
			return r[289] != 0;
		}
		return false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Stream;
		reason = "";
		if (kind != HidReportKind.FeatureSet || r.Length < 1)
		{
			reason = "report_not_allowed";
			return false;
		}
		if (r[0] == 80)
		{
			rate = HidRateClass.Config;
			if (_armedHardware != null)
			{
				if (HardwareBaseline != null && r.SequenceEqual(_armedHardware) && Mystic761Hardware.Valid(HardwareBaseline, r, Profile))
				{
					return true;
				}
				reason = "hardware_mismatch";
				return false;
			}
			if (_configDone)
			{
				reason = "config_once";
				return false;
			}
			if (!r.SequenceEqual(Config))
			{
				reason = "config_mismatch";
				return false;
			}
			return true;
		}
		if (r[0] == 81)
		{
			if (!_configDone)
			{
				reason = "frame_before_config";
				return false;
			}
			if (r.Length == 727 && MysticReports.Is761FrameHeader(r))
			{
				bool num;
				if (!Profile.HasJrgb)
				{
					num = r[2] == 2;
				}
				else
				{
					if (r[2] == 8)
					{
						goto IL_012b;
					}
					if (r[2] != 2)
					{
						goto IL_0135;
					}
					num = r[6] != 1;
				}
				if (!num)
				{
					goto IL_0135;
				}
			}
			goto IL_012b;
		}
		reason = "report_not_allowed";
		return false;
		IL_012b:
		reason = "frame_shape";
		return false;
		IL_0135:
		return true;
	}
}
