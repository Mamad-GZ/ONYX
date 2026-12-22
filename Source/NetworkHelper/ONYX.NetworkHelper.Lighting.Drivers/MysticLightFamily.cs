using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class MysticLightFamily : IHidFamily, IRgbFamilyInfo
{
	internal enum Route
	{
		None,
		Own185,
		Own162,
		Own761,
		Common185,
		Common761,
		CommonLegacyGen2
	}

	internal const int FirmwareReplyTimeoutMs = 500;

	internal const int FirmwareReplyMaxReports = 8;

	private readonly MysticBoardTable _table;

	internal static readonly HashSet<string> Extra761Ms = new HashSet<string>(StringComparer.Ordinal);

	public RgbFamily Family => RgbFamily.MysticLight;

	public MysticLightFamily()
		: this(MysticBoardTable.Shared)
	{
	}

	internal MysticLightFamily(MysticBoardTable table)
	{
		_table = table;
	}

	public bool MatchesIds(ushort vid, ushort pid)
	{
		switch (vid)
		{
		case 5218:
			if ((object)_table.Board185Own(pid) == null && (object)_table.Board162(pid) == null)
			{
				return _table.Is761Pid(pid);
			}
			return true;
		case 3504:
			if (pid == 118)
			{
				return _table.Loaded;
			}
			break;
		}
		return false;
	}

	public bool AcceptsCollection(in HidCandidate c)
	{
		Route route = RouteOf(in c, out ushort _, out string _);
		if (route != Route.None)
		{
			return CapsFit(route, c.FeatureLen);
		}
		return false;
	}

	internal bool AcceptsCollection(in HidCandidate c, RgbPlatformFacts facts, out string reason)
	{
		Route route = RouteWithFacts(in c, facts, out var _, out reason);
		if (route == Route.None)
		{
			return false;
		}
		if (!CapsFit(route, c.FeatureLen))
		{
			reason = "feature_len_" + c.FeatureLen;
			return false;
		}
		return true;
	}

	internal string CollectionDiagnostic(in HidCandidate c, RgbPlatformFacts facts)
	{
		Route route = RouteWithFacts(in c, facts, out ushort _, out string reason);
		if (route != Route.None && !CapsFit(route, c.FeatureLen))
		{
			reason = "feature_len_" + c.FeatureLen;
		}
		string text;
		if (MysticBoardTable.TryParseSerialPid(c.Serial, out var pid2))
		{
			text = "parsed_" + pid2.ToString("x4");
		}
		else
		{
			text = (string.IsNullOrEmpty(c.Serial) ? "missing" : "invalid");
		}
		return "route=" + route.ToString() + " serial_pid=" + text + " reason=" + ((reason.Length == 0) ? "accepted" : reason);
	}

	internal HidReportPolicy IdentityPolicy(in HidCandidate c, RgbPlatformFacts facts)
	{
		if (RouteWithFacts(in c, facts, out ushort _, out string _) != Route.CommonLegacyGen2)
		{
			return IdentityPolicy(in c);
		}
		return new MysticIdentityPolicy(any: true, firmwareQuery: false, get50: false);
	}

	private Route RouteWithFacts(in HidCandidate c, RgbPlatformFacts facts, out ushort pid, out string reason)
	{
		Route route = RouteOf(in c, out pid, out reason);
		bool flag = route == Route.None && reason == "serial" && c.Vid == 3504 && c.Pid == 118 && c.UsagePage == 1 && c.Usage == 0;
		if (route != Route.CommonLegacyGen2 && !flag && !MysticLegacyGen2Profile.TryModel(facts, out MysticLegacyGen2Profile _))
		{
			return route;
		}
		if (!_table.Loaded || !MysticLegacyGen2Profile.TryResolve(in c, facts, out MysticLegacyGen2Profile profile2, out reason))
		{
			return Route.None;
		}
		pid = profile2.Pid;
		return Route.CommonLegacyGen2;
	}

	public HidReportPolicy IdentityPolicy(in HidCandidate c)
	{
		Route route = RouteOf(in c, out ushort boardPid, out string _);
		bool flag;
		switch (route)
		{
		case Route.None:
			return MysticIdentityPolicy.DenyAll;
		case Route.Own185:
		case Route.Common185:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		flag = flag && (_table.Board185(boardPid)?.MinFirmware ?? 0) > 0;
		bool get = ((route == Route.Own761 || route == Route.Common761) ? true : false);
		return new MysticIdentityPolicy(any: true, flag, get, route == Route.Common761 && c.InputLen == 64 && c.OutputLen == 64);
	}

	public IRgbDevice? Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		HidCandidate c2 = c;
		string key = c2.Vid.ToString("x4") + ":" + c2.Pid.ToString("x4");
		try
		{
			Route route = RouteWithFacts(in c2, facts, out ushort pid, out string reason);
			if (route == Route.None)
			{
				return Reject(key, reason);
			}
			if (!CapsFit(route, c2.FeatureLen))
			{
				return Reject(key, "feature_len_" + c2.FeatureLen);
			}
			IRgbDevice result;
			switch (route)
			{
			case Route.Own185:
			case Route.Common185:
				result = Identify185(port, c2, pid, ctx, key);
				break;
			case Route.Own162:
				result = Identify162(port, c2, pid, ctx, key);
				break;
			case Route.CommonLegacyGen2:
				result = IdentifyLegacyGen2(port, c2, facts, ctx, key);
				break;
			default:
				result = Identify761(port, c2, route, pid, facts, ctx, key);
				break;
			}
			return result;
		}
		catch (InvalidOperationException ex)
		{
			return Reject(key, "promote " + ex.GetType().Name);
		}
	}

	internal Route RouteOf(in HidCandidate c, out ushort boardPid, out string reason)
	{
		boardPid = 0;
		reason = "";
		if (!_table.Loaded)
		{
			reason = "table_missing";
			return Route.None;
		}
		if (c.Vid == 5218)
		{
			if (c.UsagePage != 1 || c.Usage != 0)
			{
				reason = "usage";
				return Route.None;
			}
			boardPid = c.Pid;
			if ((object)_table.Board185Own(c.Pid) != null)
			{
				return Route.Own185;
			}
			if ((object)_table.Board162(c.Pid) != null)
			{
				return Route.Own162;
			}
			if (_table.Is761Pid(c.Pid))
			{
				return Route.Own761;
			}
			reason = "pid";
			return Route.None;
		}
		if (c.Vid == 3504 && c.Pid == 118)
		{
			if (c.UsagePage == 1 && c.Usage == 0)
			{
				if (!MysticBoardTable.TryParseSerialPid(c.Serial, out var pid))
				{
					reason = "serial";
					return Route.None;
				}
				if (MysticLegacyGen2Profile.SupportsPid(pid))
				{
					boardPid = pid;
					return Route.CommonLegacyGen2;
				}
				if ((object)_table.Board185(pid) == null)
				{
					reason = "serial_pid_" + pid.ToString("x4");
					return Route.None;
				}
				boardPid = pid;
				return Route.Common185;
			}
			if (c.UsagePage == 65280 && c.Usage == 1)
			{
				boardPid = 118;
				return Route.Common761;
			}
			reason = "usage";
			return Route.None;
		}
		reason = "vid";
		return Route.None;
	}

	private bool CapsFit(Route route, int featureLen)
	{
		if (featureLen < 1 || featureLen > 1024)
		{
			return false;
		}
		switch (route)
		{
		case Route.Own185:
		case Route.Common185:
			return featureLen >= 185;
		case Route.Own162:
			return featureLen >= 162;
		case Route.CommonLegacyGen2:
			return featureLen >= 725;
		case Route.Own761:
		case Route.Common761:
			return featureLen >= _table.Min761FeatureLen;
		default:
			return false;
		}
	}

	private IRgbDevice? IdentifyLegacyGen2(HidPort port, HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx, string key)
	{
		if (!MysticLegacyGen2Profile.TryResolve(in c, facts, out MysticLegacyGen2Profile profile, out string reason))
		{
			return Reject(key, reason);
		}
		byte[] array = MysticLightStateBuilder.ProbeRequest(82, 200);
		TxResult feature = port.GetFeature(array, out var count);
		if (feature != TxResult.Ok)
		{
			return Reject(key, "legacy_gen2_probe_" + feature);
		}
		if (count != 185 && count != 186)
		{
			return Reject(key, "legacy_gen2_probe_len_" + count);
		}
		if (array[0] != 82)
		{
			return Reject(key, "legacy_gen2_probe_id");
		}
		ushort pid = profile.Pid;
		string id = "mystic:" + pid.ToString("x4");
		int[] array2 = (from h in Enumerable.Range(0, 3)
			select ctx.ArgbLedsFor(id, h, 200)).ToArray();
		MysticLegacyGen2Policy mysticLegacyGen2Policy = new MysticLegacyGen2Policy(profile, array2);
		port.Promote(mysticLegacyGen2Policy, MysticLegacyGen2Device.DirectCaps);
		string text = (MysticBoardTable.TryParseSerialPid(c.Serial, out pid) ? "serial_and_exact_model" : "exact_model_serial_unavailable");
		string fieldLine = "mystic id=" + id + " variant=185_gen2 profile=" + ((profile.Onboard == 0) ? "tomahawk_max" : "edge_ti_max") + " len=" + count + " identity=" + text + " feature_len=" + c.FeatureLen + " per_led=1 headers=3 rgb12v=1 direct_onboard=" + profile.DirectOnboard + " native_onboard=" + profile.Onboard + " counts=" + string.Join(",", array2) + " default_header_leds=60 count_range=1..200 packet_order=onboard,rgb,jargb1,jargb2,jargb3 gen2_mode=unchanged persistence=volatile physical_output=unverified" + ((profile.Onboard == 0) ? "" : " native_onboard_control=unverified_not_exposed jaf_mapping=unverified_not_exposed");
		return MysticLegacyGen2Device.Create(port, ctx, id, profile, mysticLegacyGen2Policy, fieldLine);
	}

	private IRgbDevice? Identify185(HidPort port, HidCandidate c, ushort pid, RgbDriverContext ctx, string key)
	{
		MysticBoard185 mysticBoard = _table.Board185(pid);
		key = key + "/" + pid.ToString("x4");
		byte[] array = MysticLightStateBuilder.ProbeRequest(82, 200);
		TxResult feature = port.GetFeature(array, out var count);
		if (feature != TxResult.Ok)
		{
			return Reject(key, "probe_" + feature);
		}
		if (count != 185 && count != 186)
		{
			return Reject(key, "probe_len_" + count);
		}
		if (array[0] != 82)
		{
			return Reject(key, "probe_id");
		}
		int version = -1;
		if (mysticBoard.MinFirmware > 0)
		{
			if (!QueryFirmware(port, c, out version, out string why))
			{
				return Reject(key, why);
			}
			if (version < mysticBoard.MinFirmware)
			{
				return Reject(key, "firmware_" + version);
			}
		}
		byte[] baseline = array.AsSpan(0, 185).ToArray();
		bool flag = mysticBoard.PerLed && c.FeatureLen >= 725;
		RgbDeviceCaps caps = (flag ? MysticLightDevice.CapsDirect185 : MysticLightDevice.CapsZone);
		MysticActivePolicy mysticActivePolicy = new MysticActivePolicy(mysticBoard, flag);
		port.Promote(mysticActivePolicy, caps);
		string text = "mystic:" + pid.ToString("x4");
		string fieldLine = "mystic id=" + text + " variant=185 len=" + count + " pid=" + pid.ToString("x4") + " fw=" + version + " per_led=" + (int)(flag ? 1 : 0) + " feature_len=" + c.FeatureLen + " route=" + ((c.Vid == 5218) ? "own" : "common");
		return MysticLightDevice.Create185(port, ctx, text, "MSI " + mysticBoard.Name, caps, mysticBoard, baseline, mysticActivePolicy, fieldLine);
	}

	private IRgbDevice? Identify162(HidPort port, HidCandidate c, ushort pid, RgbDriverContext ctx, string key)
	{
		MysticBoard162 mysticBoard = _table.Board162(pid);
		byte[] array = MysticLightStateBuilder.ProbeRequest(82, 200);
		TxResult feature = port.GetFeature(array, out var count);
		if (feature != TxResult.Ok)
		{
			return Reject(key, "probe_" + feature);
		}
		if (count != 162 && count != 163)
		{
			return Reject(key, "probe_len_" + count);
		}
		if (array[0] != 82)
		{
			return Reject(key, "probe_id");
		}
		byte[] baseline = array.AsSpan(0, 162).ToArray();
		MysticActivePolicy mysticActivePolicy = new MysticActivePolicy(mysticBoard);
		port.Promote(mysticActivePolicy, MysticLightDevice.CapsZone);
		string text = "mystic:" + pid.ToString("x4");
		string fieldLine = "mystic id=" + text + " variant=162 len=" + count + " pid=" + pid.ToString("x4") + " fw=-1 per_led=0 feature_len=" + c.FeatureLen + " route=own";
		return MysticLightDevice.Create162(port, ctx, text, "MSI " + mysticBoard.Name, mysticBoard, baseline, mysticActivePolicy, fieldLine);
	}

	private IRgbDevice? Identify761(HidPort port, HidCandidate c, Route route, ushort pid, RgbPlatformFacts facts, RgbDriverContext ctx, string key)
	{
		string text = facts?.Smbios?.BoardProduct ?? "";
		string text2 = "MSI " + text;
		bool flag = route == Route.Common761 && MsNumber(text2) == "7e48";
		if (text.Length == 0 || (!flag && !_table.IsDmi761(text2) && !Extra761Ms.Contains(MsNumber(text2) ?? "")))
		{
			return Reject(key, "dmi");
		}
		Mystic761Profile profile = Mystic761Profile.ForName(text2);
		if (route == Route.Own761)
		{
			Mystic761WaveProfile waveProfile = profile.WaveProfile;
			if ((object)waveProfile != null && pid.ToString("x4") != waveProfile.MsNumber)
			{
				return Reject(key, "profile_pid_conflict");
			}
		}
		int count = -1;
		TxResult feature;
		if (route != Route.Common761)
		{
			byte[] array = MysticLightStateBuilder.ProbeRequest(82, 200);
			feature = port.GetFeature(array, out count);
			if (feature != TxResult.Ok)
			{
				return Reject(key, "761_probe_" + feature);
			}
			if (((uint)(count - 112) <= 1u || (uint)(count - 162) <= 1u || (uint)(count - 185) <= 1u) ? true : false)
			{
				return Reject(key, "761_probe_len_" + count);
			}
		}
		byte[] array2 = MysticLightStateBuilder.ProbeRequest(80, 290);
		feature = port.GetFeature(array2, out var count2);
		if (feature != TxResult.Ok || count2 <= 0)
		{
			return Reject(key, "761_get50_" + feature);
		}
		if (flag)
		{
			byte[] array3 = ((count2 >= 290) ? MsiGodlikePackets.BaseOf(array2.AsSpan(0, count2)) : null);
			if (array3 == null)
			{
				return Reject(key, "godlike_get50_len_" + count2);
			}
			MsiGodlikePolicy activePolicy = new MsiGodlikePolicy(array3);
			port.Promote(activePolicy, MsiGodlikeDevice.DeviceCaps);
			string text3 = "mystic:7e48";
			return new MsiGodlikeDevice(port, ctx, text3, text2, array3, "mystic id=" + text3 + " variant=godlike get50=" + count2 + " feature_len=" + c.FeatureLen + " output_len=" + c.OutputLen);
		}
		Span<byte> span = ((count2 == 290) ? array2.AsSpan(0, count2) : default(Span<byte>));
		if ((object)profile.WaveProfile != null && (span.Length != 290 || span[0] != 80))
		{
			return Reject(key, "profile_config_invalid");
		}
		int major = -1;
		int extend = -1;
		string status = "not_queried";
		if (profile.ProB850P && route == Route.Common761 && c.InputLen == 64 && c.OutputLen == 64)
		{
			QueryFirmware761(port, out major, out extend, out status);
			DeviceHealthState health = port.Health;
			if ((uint)(health - 3) <= 2u)
			{
				return Reject(key, "761_firmware_" + status);
			}
		}
		else if (profile.ProB850P)
		{
			status = "unsupported_caps";
		}
		byte[] array4 = MysticLightStateBuilder.Config761(span, profile);
		int num = ((!array4.AsSpan().SequenceEqual(MysticReports.Config761)) ? 1 : 0);
		bool flag2 = Mystic761Hardware.Eligible(MsNumber(text2), span, profile);
		Mystic761Policy mystic761Policy = new Mystic761Policy(array4, flag2 ? span.ToArray() : null, profile);
		RgbDeviceCaps rgbDeviceCaps = MysticLightDevice.CapsFor761(profile, flag2);
		port.Promote(mystic761Policy, rgbDeviceCaps);
		string text4 = ((route == Route.Own761) ? pid.ToString("x4") : (MsNumber(text2) ?? ((ushort)118).ToString("x4")));
		string text5 = "mystic:" + text4;
		string fieldLine = "mystic id=" + text5 + " variant=761 len=" + count + " pid=" + text4 + " fw=" + major + " fw_extend=" + extend + " fw_status=" + status + " profile=" + profile.Field + " per_led=1 feature_len=" + c.FeatureLen + " input_len=" + c.InputLen + " output_len=" + c.OutputLen + " interface=" + c.Interface + " usage=" + c.UsagePage.ToString("X4") + ":" + c.Usage.ToString("X4") + " get50=" + count2 + " board_rows=" + ((num == 1) ? "kept" : "v11") + " route=" + ((route == Route.Own761) ? "own" : "common") + " response51=0 protocol=set_only revision=3 maxfps=" + rgbDeviceCaps.StreamMaxFps + " header_controls=explicit default_header_leds=240 count_range=1..240 native_effects=" + (flag2 ? "static,breath,wave" : "none") + " native_user_wave=" + ((flag2 && (object)profile.WaveProfile != null) ? "1" : "0") + " native_user_wave_headers=" + (flag2 ? string.Join(",", from h in Enumerable.Range(0, 4).Where(profile.SupportsUserWave)
			select profile.Keys[h]) : "none") + " native_validation=" + (flag2 ? "exact_model_get50 source_verified physical_unverified" : "not_enabled") + " raw50_headers=" + ((count2 == 290 && array2[0] == 80) ? Convert.ToHexString(array2.AsSpan(1, 64)) : "unavailable") + (profile.HasJrgb ? (" raw50_jrgb1=" + Convert.ToHexString(span.Slice(145, 16))) : "");
		return MysticLightDevice.Create761(port, ctx, text5, text2, mystic761Policy, fieldLine);
	}

	internal static bool TryFirmware761(ReadOnlySpan<byte> r, out int major, out int extend)
	{
		major = (extend = -1);
		bool flag = r.Length < 4 || r[0] != 1 || r[1] != 90;
		if (!flag)
		{
			byte b = r[2];
			bool flag2 = ((b == 0 || b == 204) ? true : false);
			flag = flag2;
		}
		if (flag || r[3] == 204)
		{
			return false;
		}
		major = r[2];
		extend = r[3];
		return true;
	}

	private static void QueryFirmware761(HidPort port, out int major, out int extend, out string status)
	{
		int count = (major = (extend = -1));
		byte[] array = new byte[64];
		TxResult txResult = port.ReadMatching(array, (ReadOnlySpan<byte> _) => false, 10, 8, out count);
		if ((txResult != TxResult.Ok && txResult != TxResult.Timeout) || 1 == 0)
		{
			status = "drain_" + txResult;
			return;
		}
		TxResult txResult2 = port.Send(HidReportKind.Output, MysticLightStateBuilder.FirmwareQuery(176));
		if (txResult2 != TxResult.Ok)
		{
			status = "send_" + txResult2;
			return;
		}
		txResult2 = port.ReadMatching(array, (ReadOnlySpan<byte> r) => TryFirmware761(r, out var _, out var _), 500, 8, out var count2);
		if (txResult2 != TxResult.Ok || !TryFirmware761(array.AsSpan(0, count2), out major, out extend))
		{
			major = (extend = -1);
			status = "read_" + txResult2;
		}
		else
		{
			status = "ok_mb800_5a";
		}
	}

	private static bool QueryFirmware(HidPort port, HidCandidate c, out int version, out string why)
	{
		version = -1;
		TxResult txResult = port.Send(HidReportKind.Output, MysticLightStateBuilder.FirmwareQuery(176));
		if (txResult != TxResult.Ok)
		{
			why = "fw_send_" + txResult;
			return false;
		}
		byte[] array = new byte[Math.Clamp(Math.Max(64, c.InputLen), 64, 1024)];
		txResult = port.ReadMatching(array, (ReadOnlySpan<byte> r) => r.Length >= 3 && r[0] == 1 && r[1] == 176, 500, 8, out var _);
		if (txResult != TxResult.Ok)
		{
			why = "fw_read_" + txResult;
			return false;
		}
		version = array[2];
		why = "";
		return true;
	}

	internal static string? MsNumber(string dmi)
	{
		int num = dmi.LastIndexOf("(MS-", StringComparison.Ordinal);
		if (num < 0 || num + 9 > dmi.Length)
		{
			return null;
		}
		if (!MysticBoardTable.TryParseSerialPid(dmi.Substring(num + 4, 4), out var pid) || dmi[num + 8] != ')')
		{
			return null;
		}
		return pid.ToString("x4");
	}

	private static IRgbDevice? Reject(string key, string reason)
	{
		RgbLog.Once("mystic:reject:" + key + ":" + reason, "mystic reject " + key + ": " + reason);
		return null;
	}

	bool IHidFamily.AcceptsCollection(in HidCandidate c)
	{
		return AcceptsCollection(in c);
	}

	HidReportPolicy IHidFamily.IdentityPolicy(in HidCandidate c)
	{
		return IdentityPolicy(in c);
	}

	IRgbDevice? IHidFamily.Identify(HidPort port, in HidCandidate c, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		return Identify(port, in c, facts, ctx);
	}
}
