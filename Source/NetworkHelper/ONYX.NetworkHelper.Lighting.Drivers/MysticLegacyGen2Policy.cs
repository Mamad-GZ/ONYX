using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class MysticLegacyGen2Policy : HidReportPolicy
{
	private readonly MysticLegacyGen2Profile _profile;

	private readonly byte[] _config;

	private bool _armed;

	internal IReadOnlyList<int> Counts { get; }

	internal byte[] Config => _config.ToArray();

	internal bool ConfigDone { get; private set; }

	internal bool Packed => MysticLegacyGen2Builder.Packed(_profile, Counts);

	public override int MaxReportLength => 725;

	public override int ConfigMaxPerSecond => 10;

	internal MysticLegacyGen2Policy(MysticLegacyGen2Profile profile, IReadOnlyList<int> counts)
	{
		_profile = profile;
		Counts = Array.AsReadOnly(MysticLegacyGen2Builder.CheckedCounts(profile, counts));
		_config = MysticLegacyGen2Builder.Config(profile, Counts);
	}

	internal void ArmConfig()
	{
		_armed = true;
	}

	internal void NoteConfigSent()
	{
		ConfigDone = true;
	}

	internal void ForgetConfig()
	{
		ConfigDone = false;
		_armed = false;
	}

	public override bool Allows(HidReportKind kind, ReadOnlySpan<byte> r, out HidRateClass rate, out string reason)
	{
		rate = HidRateClass.Config;
		reason = "report_not_allowed";
		if (kind != HidReportKind.FeatureSet || r.Length == 0)
		{
			return false;
		}
		if (r[0] == 82)
		{
			bool armed = _armed;
			_armed = false;
			if (!armed)
			{
				reason = "unarmed_config";
				return false;
			}
			if (!r.SequenceEqual(_config))
			{
				reason = "config_vector_or_save";
				return false;
			}
			reason = "";
			return true;
		}
		if (r[0] != 83)
		{
			return false;
		}
		rate = HidRateClass.Stream;
		if (!ConfigDone)
		{
			reason = "direct_not_entered";
			return false;
		}
		if (r.Length != 725 || r[1] != 37 || r[4] != 0)
		{
			reason = "frame_shape";
			return false;
		}
		int num = 0;
		if (Packed && r[2] == 6 && r[3] == 0)
		{
			num = _profile.DirectOnboard + 1 + Counts.Sum();
		}
		else if (!Packed && r[2] == 4 && r[3] <= 2)
		{
			num = Counts[r[3]];
		}
		else
		{
			if (Packed || r[2] != 6 || r[3] != 0)
			{
				reason = "gen2_selector";
				return false;
			}
			num = _profile.DirectOnboard + 1;
		}
		ReadOnlySpan<byte> readOnlySpan = r.Slice(5 + 3 * num);
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			if (readOnlySpan[i] != 0)
			{
				reason = "frame_tail";
				return false;
			}
		}
		reason = "";
		return true;
	}

	public override bool IsSaveShaped(HidReportKind kind, ReadOnlySpan<byte> r)
	{
		if (kind == HidReportKind.FeatureSet && r.Length == 185 && r[0] == 82)
		{
			return r[184] != 0;
		}
		return false;
	}
}
