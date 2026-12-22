using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticActivePolicy : HidReportPolicy
{
	private readonly MysticBoard185? _b185;

	private readonly MysticBoard162? _b162;

	private readonly bool _perLed;

	private readonly int _n;

	private MysticSetKind _armed;

	private byte[]? _armRef;

	private bool _direct;

	public bool Is185 => (object)_b185 != null;

	public bool PerLed => _perLed;

	public bool Direct => _direct;

	public override int MaxReportLength
	{
		get
		{
			if (!_perLed)
			{
				return Math.Max(_n, Is185 ? 200 : 0);
			}
			return 725;
		}
	}

	public override int ConfigMaxPerSecond => 10;

	public MysticActivePolicy(MysticBoard185 b, bool perLed)
	{
		_b185 = b;
		_perLed = perLed && b.PerLed;
		_n = 185;
	}

	public MysticActivePolicy(MysticBoard162 b)
	{
		_b162 = b;
		_n = 162;
	}

	public void Arm(MysticSetKind kind, byte[]? reference)
	{
		_armed = kind;
		_armRef = reference;
	}

	public void NoteDirect(bool on)
	{
		_direct = on && _perLed;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		reason = "";
		switch (kind)
		{
		case HidReportKind.FeatureGet:
			if (Is185 && MysticReports.IsZeroRequest(r, 82, 200))
			{
				return true;
			}
			reason = "get_shape";
			return false;
		case HidReportKind.FeatureSet:
			if (r.Length >= 1 && r[0] == 82)
			{
				MysticSetKind armed = _armed;
				byte[] armRef = _armRef;
				_armed = MysticSetKind.None;
				_armRef = null;
				return Check52(armed, armRef, r, out reason);
			}
			if (r.Length >= 1 && r[0] == 83)
			{
				rate = HidRateClass.Stream;
				if (!_perLed)
				{
					reason = "per_led_not_allowed";
					return false;
				}
				if (!_direct)
				{
					reason = "per_led_not_entered";
					return false;
				}
				if (r.Length != 725 || !MysticReports.IsSyncFrameHeader(r))
				{
					reason = "frame_shape";
					return false;
				}
				return true;
			}
			break;
		}
		reason = "report_not_allowed";
		return false;
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> r)
	{
		if (kind == HidReportKind.FeatureSet && r.Length == _n && r[0] == 82)
		{
			return r[_n - 1] == 1;
		}
		return false;
	}

	private bool Check52(MysticSetKind armed, byte[]? aref, ReadOnlySpan<byte> r, out string reason)
	{
		if (r.Length != _n)
		{
			reason = "length_" + r.Length;
			return false;
		}
		if (r[_n - 1] > 1)
		{
			reason = "save_byte";
			return false;
		}
		ReadOnlySpan<byte> span = r.Slice(0, _n - 1);
		switch (armed)
		{
		case MysticSetKind.Replay:
			if (aref == null || aref.Length != _n || !span.SequenceEqual(aref.AsSpan(0, _n - 1)))
			{
				reason = "replay_mismatch";
				return false;
			}
			reason = "";
			return true;
		case MysticSetKind.Enable:
			if (!_perLed || !span.SequenceEqual(MysticReports.EnableSync.AsSpan(0, _n - 1)))
			{
				reason = "enable_mismatch";
				return false;
			}
			reason = "";
			return true;
		case MysticSetKind.State:
			if (aref == null || aref.Length != _n)
			{
				reason = "no_baseline";
				return false;
			}
			if ((object)_b185 == null)
			{
				return MysticGuard5.CheckState162(_b162, aref, r, out reason);
			}
			return MysticGuard5.CheckState185(_b185, aref, r, out reason);
		default:
			reason = "unarmed";
			return false;
		}
	}
}
