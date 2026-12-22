using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using ONYX.Rgb;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

[JsonSerializable(typeof(HelperRequest))]
[JsonSerializable(typeof(HelperResponse))]
[JsonSerializable(typeof(HelperRuleDto))]
[JsonSerializable(typeof(BlockEntry))]
[JsonSerializable(typeof(List<BlockEntry>))]
[JsonSerializable(typeof(NetUsageAppDto))]
[JsonSerializable(typeof(NetUsagePointDto))]
[JsonSerializable(typeof(PowerInfoDto))]
[JsonSerializable(typeof(List<NetUsageAppDto>))]
[JsonSerializable(typeof(List<NetUsagePointDto>))]
[JsonSerializable(typeof(List<PowerInfoDto>))]
[JsonSerializable(typeof(List<HwOptAdvancedEngine.MsiBackupEntry>))]
[JsonSerializable(typeof(PingStabStatusDto))]
[JsonSerializable(typeof(PingStabHogDto))]
[JsonSerializable(typeof(List<PingStabHogDto>))]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(RamReleaseDto))]
[JsonSerializable(typeof(RamAppDto))]
[JsonSerializable(typeof(List<RamAppDto>))]
[JsonSerializable(typeof(Dictionary<string, List<double>>))]
[JsonSerializable(typeof(RgbSceneDto))]
[JsonSerializable(typeof(RgbLookDto))]
[JsonSerializable(typeof(RgbPremDto))]
[JsonSerializable(typeof(RgbPremCfgDto))]
[JsonSerializable(typeof(RgbLeaseDto))]
[JsonSerializable(typeof(RgbStatusDto))]
[JsonSerializable(typeof(RgbTransportsDto))]
[JsonSerializable(typeof(RgbRamDto))]
[JsonSerializable(typeof(RgbGroupDto))]
[JsonSerializable(typeof(RgbDeviceDto))]
[JsonSerializable(typeof(RgbConflictDto))]
[JsonSerializable(typeof(RgbCloseResultDto))]
[JsonSerializable(typeof(RgbLastCloseDto))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.14.26413")]
internal class HelperJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<bool?>? _NullableBoolean;

	private JsonTypeInfo<byte[]>? _ByteArray;

	private JsonTypeInfo<double>? _Double;

	private JsonTypeInfo<double?>? _NullableDouble;

	private JsonTypeInfo<float>? _Single;

	private JsonTypeInfo<BlockEntry>? _BlockEntry;

	private JsonTypeInfo<HelperRequest>? _HelperRequest;

	private JsonTypeInfo<HelperResponse>? _HelperResponse;

	private JsonTypeInfo<HelperRuleDto>? _HelperRuleDto;

	private JsonTypeInfo<HwOptAdvancedEngine.MsiBackupEntry>? _MsiBackupEntry;

	private JsonTypeInfo<NetUsageAppDto>? _NetUsageAppDto;

	private JsonTypeInfo<NetUsageLiveDto>? _NetUsageLiveDto;

	private JsonTypeInfo<NetUsagePointDto>? _NetUsagePointDto;

	private JsonTypeInfo<PingStabHogDto>? _PingStabHogDto;

	private JsonTypeInfo<PingStabSessionAppDto>? _PingStabSessionAppDto;

	private JsonTypeInfo<PingStabSessionDto>? _PingStabSessionDto;

	private JsonTypeInfo<PingStabStatusDto>? _PingStabStatusDto;

	private JsonTypeInfo<PowerInfoDto>? _PowerInfoDto;

	private JsonTypeInfo<RamAppDto>? _RamAppDto;

	private JsonTypeInfo<RamReleaseDto>? _RamReleaseDto;

	private JsonTypeInfo<ThirdPartyDto>? _ThirdPartyDto;

	private JsonTypeInfo<RgbArgbHeaderDto>? _RgbArgbHeaderDto;

	private JsonTypeInfo<RgbArgbSegmentDto>? _RgbArgbSegmentDto;

	private JsonTypeInfo<RgbCloseResultDto>? _RgbCloseResultDto;

	private JsonTypeInfo<RgbConflictDto>? _RgbConflictDto;

	private JsonTypeInfo<RgbDeviceDto>? _RgbDeviceDto;

	private JsonTypeInfo<RgbFanDto>? _RgbFanDto;

	private JsonTypeInfo<RgbGroupDto>? _RgbGroupDto;

	private JsonTypeInfo<RgbLastCloseDto>? _RgbLastCloseDto;

	private JsonTypeInfo<RgbLcdDcDto>? _RgbLcdDcDto;

	private JsonTypeInfo<RgbLcdDto>? _RgbLcdDto;

	private JsonTypeInfo<RgbLcdJobDto>? _RgbLcdJobDto;

	private JsonTypeInfo<RgbLcdRequestDto>? _RgbLcdRequestDto;

	private JsonTypeInfo<RgbLcdSysItemDto>? _RgbLcdSysItemDto;

	private JsonTypeInfo<RgbLeaseDto>? _RgbLeaseDto;

	private JsonTypeInfo<RgbLookDto>? _RgbLookDto;

	private JsonTypeInfo<RgbMineDto>? _RgbMineDto;

	private JsonTypeInfo<RgbPremCfgDto>? _RgbPremCfgDto;

	private JsonTypeInfo<RgbPremDto>? _RgbPremDto;

	private JsonTypeInfo<RgbRamDto>? _RgbRamDto;

	private JsonTypeInfo<RgbSceneDto>? _RgbSceneDto;

	private JsonTypeInfo<RgbStatusDto>? _RgbStatusDto;

	private JsonTypeInfo<RgbStrimerDeviceDto>? _RgbStrimerDeviceDto;

	private JsonTypeInfo<RgbTransportsDto>? _RgbTransportsDto;

	private JsonTypeInfo<TlLcdControllerDto>? _TlLcdControllerDto;

	private JsonTypeInfo<TlLcdControllerFanReading>? _TlLcdControllerFanReading;

	private JsonTypeInfo<TlLcdDto>? _TlLcdDto;

	private JsonTypeInfo<TlLcdFanDto>? _TlLcdFanDto;

	private JsonTypeInfo<TlLcdGroupDto>? _TlLcdGroupDto;

	private JsonTypeInfo<TlLcdGroupMemberDto>? _TlLcdGroupMemberDto;

	private JsonTypeInfo<TlLcdJobDto>? _TlLcdJobDto;

	private JsonTypeInfo<TlLcdPlaybackDto>? _TlLcdPlaybackDto;

	private JsonTypeInfo<TlLcdRequestDto>? _TlLcdRequestDto;

	private JsonTypeInfo<TlLcdTelemetry>? _TlLcdTelemetry;

	private JsonTypeInfo<PartnerSensorReading>? _PartnerSensorReading;

	private JsonTypeInfo<PartnerSensorReading[]>? _PartnerSensorReadingArray;

	private JsonTypeInfo<PartnerSensorSnapshot>? _PartnerSensorSnapshot;

	private JsonTypeInfo<Dictionary<string, bool>>? _DictionaryStringBoolean;

	private JsonTypeInfo<Dictionary<string, RgbLookDto>>? _DictionaryStringRgbLookDto;

	private JsonTypeInfo<Dictionary<string, RgbPremCfgDto>>? _DictionaryStringRgbPremCfgDto;

	private JsonTypeInfo<Dictionary<string, List<double>>>? _DictionaryStringListDouble;

	private JsonTypeInfo<Dictionary<string, List<RgbArgbSegmentDto>>>? _DictionaryStringListRgbArgbSegmentDto;

	private JsonTypeInfo<Dictionary<string, int>>? _DictionaryStringInt32;

	private JsonTypeInfo<Dictionary<string, string>>? _DictionaryStringString;

	private JsonTypeInfo<List<double>>? _ListDouble;

	private JsonTypeInfo<List<BlockEntry>>? _ListBlockEntry;

	private JsonTypeInfo<List<HelperRuleDto>>? _ListHelperRuleDto;

	private JsonTypeInfo<List<HwOptAdvancedEngine.MsiBackupEntry>>? _ListMsiBackupEntry;

	private JsonTypeInfo<List<NetUsageAppDto>>? _ListNetUsageAppDto;

	private JsonTypeInfo<List<NetUsageLiveDto>>? _ListNetUsageLiveDto;

	private JsonTypeInfo<List<NetUsagePointDto>>? _ListNetUsagePointDto;

	private JsonTypeInfo<List<PingStabHogDto>>? _ListPingStabHogDto;

	private JsonTypeInfo<List<PingStabSessionAppDto>>? _ListPingStabSessionAppDto;

	private JsonTypeInfo<List<PingStabSessionDto>>? _ListPingStabSessionDto;

	private JsonTypeInfo<List<PowerInfoDto>>? _ListPowerInfoDto;

	private JsonTypeInfo<List<RamAppDto>>? _ListRamAppDto;

	private JsonTypeInfo<List<ThirdPartyDto>>? _ListThirdPartyDto;

	private JsonTypeInfo<List<RgbArgbHeaderDto>>? _ListRgbArgbHeaderDto;

	private JsonTypeInfo<List<RgbArgbSegmentDto>>? _ListRgbArgbSegmentDto;

	private JsonTypeInfo<List<RgbDeviceDto>>? _ListRgbDeviceDto;

	private JsonTypeInfo<List<RgbGroupDto>>? _ListRgbGroupDto;

	private JsonTypeInfo<List<RgbLcdSysItemDto>>? _ListRgbLcdSysItemDto;

	private JsonTypeInfo<List<RgbMineDto>>? _ListRgbMineDto;

	private JsonTypeInfo<List<RgbStrimerDeviceDto>>? _ListRgbStrimerDeviceDto;

	private JsonTypeInfo<List<TlLcdControllerDto>>? _ListTlLcdControllerDto;

	private JsonTypeInfo<List<TlLcdControllerFanReading>>? _ListTlLcdControllerFanReading;

	private JsonTypeInfo<List<TlLcdFanDto>>? _ListTlLcdFanDto;

	private JsonTypeInfo<List<TlLcdGroupDto>>? _ListTlLcdGroupDto;

	private JsonTypeInfo<List<TlLcdGroupMemberDto>>? _ListTlLcdGroupMemberDto;

	private JsonTypeInfo<List<int>>? _ListInt32;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<int?>? _NullableInt32;

	private JsonTypeInfo<long>? _Int64;

	private JsonTypeInfo<long?>? _NullableInt64;

	private JsonTypeInfo<long[]>? _Int64Array;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<string[]>? _StringArray;

	private JsonTypeInfo<ulong>? _UInt64;

	private JsonTypeInfo<ulong?>? _NullableUInt64;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions();

	private static readonly JsonEncodedText PropName_name = JsonEncodedText.Encode("name");

	private static readonly JsonEncodedText PropName_path = JsonEncodedText.Encode("path");

	private static readonly JsonEncodedText PropName_request_id = JsonEncodedText.Encode("request_id");

	private static readonly JsonEncodedText PropName_op = JsonEncodedText.Encode("op");

	private static readonly JsonEncodedText PropName_rules = JsonEncodedText.Encode("rules");

	private static readonly JsonEncodedText PropName_names = JsonEncodedText.Encode("names");

	private static readonly JsonEncodedText PropName_client_version = JsonEncodedText.Encode("client_version");

	private static readonly JsonEncodedText PropName_services = JsonEncodedText.Encode("services");

	private static readonly JsonEncodedText PropName_mm_sysresp = JsonEncodedText.Encode("mm_sysresp");

	private static readonly JsonEncodedText PropName_mm_netthrottle = JsonEncodedText.Encode("mm_netthrottle");

	private static readonly JsonEncodedText PropName_value = JsonEncodedText.Encode("value");

	private static readonly JsonEncodedText PropName_policies = JsonEncodedText.Encode("policies");

	private static readonly JsonEncodedText PropName_pids = JsonEncodedText.Encode("pids");

	private static readonly JsonEncodedText PropName_pids_flat = JsonEncodedText.Encode("pids_flat");

	private static readonly JsonEncodedText PropName_tasks = JsonEncodedText.Encode("tasks");

	private static readonly JsonEncodedText PropName_range = JsonEncodedText.Encode("range");

	private static readonly JsonEncodedText PropName_from = JsonEncodedText.Encode("from");

	private static readonly JsonEncodedText PropName_to = JsonEncodedText.Encode("to");

	private static readonly JsonEncodedText PropName_arg = JsonEncodedText.Encode("arg");

	private static readonly JsonEncodedText PropName_wake_time = JsonEncodedText.Encode("wake_time");

	private static readonly JsonEncodedText PropName_wake_days = JsonEncodedText.Encode("wake_days");

	private static readonly JsonEncodedText PropName_want_inventory = JsonEncodedText.Encode("want_inventory");

	private static readonly JsonEncodedText PropName_want_partner_snapshot = JsonEncodedText.Encode("want_partner_snapshot");

	private static readonly JsonEncodedText PropName_ps_enabled = JsonEncodedText.Encode("ps_enabled");

	private static readonly JsonEncodedText PropName_ps_game_active = JsonEncodedText.Encode("ps_game_active");

	private static readonly JsonEncodedText PropName_ps_game = JsonEncodedText.Encode("ps_game");

	private static readonly JsonEncodedText PropName_ps_game_name = JsonEncodedText.Encode("ps_game_name");

	private static readonly JsonEncodedText PropName_ps_games = JsonEncodedText.Encode("ps_games");

	private static readonly JsonEncodedText PropName_ps_threshold = JsonEncodedText.Encode("ps_threshold");

	private static readonly JsonEncodedText PropName_ps_manual = JsonEncodedText.Encode("ps_manual");

	private static readonly JsonEncodedText PropName_ps_manual_up = JsonEncodedText.Encode("ps_manual_up");

	private static readonly JsonEncodedText PropName_rgb_scene = JsonEncodedText.Encode("rgb_scene");

	private static readonly JsonEncodedText PropName_rgb_lease = JsonEncodedText.Encode("rgb_lease");

	private static readonly JsonEncodedText PropName_rgb_lcd = JsonEncodedText.Encode("rgb_lcd");

	private static readonly JsonEncodedText PropName_rgb_tl_lcd = JsonEncodedText.Encode("rgb_tl_lcd");

	private static readonly JsonEncodedText PropName_ping_routing_modes = JsonEncodedText.Encode("ping_routing_modes");

	private static readonly JsonEncodedText PropName_ping_routing_mode = JsonEncodedText.Encode("ping_routing_mode");

	private static readonly JsonEncodedText PropName_ping_routing_selection_digest = JsonEncodedText.Encode("ping_routing_selection_digest");

	private static readonly JsonEncodedText PropName_ping_product_carrier_channel = JsonEncodedText.Encode("ping_product_carrier_channel");

	private static readonly JsonEncodedText PropName_ping_product_management_channel = JsonEncodedText.Encode("ping_product_management_channel");

	private static readonly JsonEncodedText PropName_ping_tunnel_state = JsonEncodedText.Encode("ping_tunnel_state");

	private static readonly JsonEncodedText PropName_ping_tunnel_interface_id = JsonEncodedText.Encode("ping_tunnel_interface_id");

	private static readonly JsonEncodedText PropName_ping_tunnel_connected_at = JsonEncodedText.Encode("ping_tunnel_connected_at");

	private static readonly JsonEncodedText PropName_pending = JsonEncodedText.Encode("pending");

	private static readonly JsonEncodedText PropName_ok = JsonEncodedText.Encode("ok");

	private static readonly JsonEncodedText PropName_applied = JsonEncodedText.Encode("applied");

	private static readonly JsonEncodedText PropName_removed = JsonEncodedText.Encode("removed");

	private static readonly JsonEncodedText PropName_rejected = JsonEncodedText.Encode("rejected");

	private static readonly JsonEncodedText PropName_rule_count = JsonEncodedText.Encode("rule_count");

	private static readonly JsonEncodedText PropName_firewall_access = JsonEncodedText.Encode("firewall_access");

	private static readonly JsonEncodedText PropName_error = JsonEncodedText.Encode("error");

	private static readonly JsonEncodedText PropName_helper_version = JsonEncodedText.Encode("helper_version");

	private static readonly JsonEncodedText PropName_mm_prev_sysresp = JsonEncodedText.Encode("mm_prev_sysresp");

	private static readonly JsonEncodedText PropName_mm_prev_netthrottle = JsonEncodedText.Encode("mm_prev_netthrottle");

	private static readonly JsonEncodedText PropName_supported = JsonEncodedText.Encode("supported");

	private static readonly JsonEncodedText PropName_device_count = JsonEncodedText.Encode("device_count");

	private static readonly JsonEncodedText PropName_clock_min = JsonEncodedText.Encode("clock_min");

	private static readonly JsonEncodedText PropName_clock_max = JsonEncodedText.Encode("clock_max");

	private static readonly JsonEncodedText PropName_clock_max_hw = JsonEncodedText.Encode("clock_max_hw");

	private static readonly JsonEncodedText PropName_fail = JsonEncodedText.Encode("fail");

	private static readonly JsonEncodedText PropName_via = JsonEncodedText.Encode("via");

	private static readonly JsonEncodedText PropName_gpu_target_count = JsonEncodedText.Encode("gpu_target_count");

	private static readonly JsonEncodedText PropName_reasons = JsonEncodedText.Encode("reasons");

	private static readonly JsonEncodedText PropName_usage = JsonEncodedText.Encode("usage");

	private static readonly JsonEncodedText PropName_series = JsonEncodedText.Encode("series");

	private static readonly JsonEncodedText PropName_live = JsonEncodedText.Encode("live");

	private static readonly JsonEncodedText PropName_live_slot_sec = JsonEncodedText.Encode("live_slot_sec");

	private static readonly JsonEncodedText PropName_live_rate_sec = JsonEncodedText.Encode("live_rate_sec");

	private static readonly JsonEncodedText PropName_tracking = JsonEncodedText.Encode("tracking");

	private static readonly JsonEncodedText PropName_first = JsonEncodedText.Encode("first");

	private static readonly JsonEncodedText PropName_power_items = JsonEncodedText.Encode("power_items");

	private static readonly JsonEncodedText PropName_pingstab = JsonEncodedText.Encode("pingstab");

	private static readonly JsonEncodedText PropName_cpu_temp = JsonEncodedText.Encode("cpu_temp");

	private static readonly JsonEncodedText PropName_cpu_power = JsonEncodedText.Encode("cpu_power");

	private static readonly JsonEncodedText PropName_cpu_clock = JsonEncodedText.Encode("cpu_clock");

	private static readonly JsonEncodedText PropName_cpu_age_ms = JsonEncodedText.Encode("cpu_age_ms");

	private static readonly JsonEncodedText PropName_cpu_temp_src = JsonEncodedText.Encode("cpu_temp_src");

	private static readonly JsonEncodedText PropName_cpu_power_src = JsonEncodedText.Encode("cpu_power_src");

	private static readonly JsonEncodedText PropName_cpu_clock_src = JsonEncodedText.Encode("cpu_clock_src");

	private static readonly JsonEncodedText PropName_cpu_sensors = JsonEncodedText.Encode("cpu_sensors");

	private static readonly JsonEncodedText PropName_partner_snapshot = JsonEncodedText.Encode("partner_snapshot");

	private static readonly JsonEncodedText PropName_gpu_power_pcm = JsonEncodedText.Encode("gpu_power_pcm");

	private static readonly JsonEncodedText PropName_gpu_hotspot_c = JsonEncodedText.Encode("gpu_hotspot_c");

	private static readonly JsonEncodedText PropName_power_min_pcm = JsonEncodedText.Encode("power_min_pcm");

	private static readonly JsonEncodedText PropName_power_default_pcm = JsonEncodedText.Encode("power_default_pcm");

	private static readonly JsonEncodedText PropName_power_max_pcm = JsonEncodedText.Encode("power_max_pcm");

	private static readonly JsonEncodedText PropName_fps_alive = JsonEncodedText.Encode("fps_alive");

	private static readonly JsonEncodedText PropName_fps_lines = JsonEncodedText.Encode("fps_lines");

	private static readonly JsonEncodedText PropName_ram = JsonEncodedText.Encode("ram");

	private static readonly JsonEncodedText PropName_third_party = JsonEncodedText.Encode("third_party");

	private static readonly JsonEncodedText PropName_rgb_status = JsonEncodedText.Encode("rgb_status");

	private static readonly JsonEncodedText PropName_rgb_close = JsonEncodedText.Encode("rgb_close");

	private static readonly JsonEncodedText PropName_Path = JsonEncodedText.Encode("Path");

	private static readonly JsonEncodedText PropName_Prev = JsonEncodedText.Encode("Prev");

	private static readonly JsonEncodedText PropName_key = JsonEncodedText.Encode("key");

	private static readonly JsonEncodedText PropName_exe = JsonEncodedText.Encode("exe");

	private static readonly JsonEncodedText PropName_publisher = JsonEncodedText.Encode("publisher");

	private static readonly JsonEncodedText PropName_up = JsonEncodedText.Encode("up");

	private static readonly JsonEncodedText PropName_down = JsonEncodedText.Encode("down");

	private static readonly JsonEncodedText PropName_up10 = JsonEncodedText.Encode("up10");

	private static readonly JsonEncodedText PropName_down10 = JsonEncodedText.Encode("down10");

	private static readonly JsonEncodedText PropName_up60 = JsonEncodedText.Encode("up60");

	private static readonly JsonEncodedText PropName_down60 = JsonEncodedText.Encode("down60");

	private static readonly JsonEncodedText PropName_spark = JsonEncodedText.Encode("spark");

	private static readonly JsonEncodedText PropName_b = JsonEncodedText.Encode("b");

	private static readonly JsonEncodedText PropName_state = JsonEncodedText.Encode("state");

	private static readonly JsonEncodedText PropName_cap = JsonEncodedText.Encode("cap");

	private static readonly JsonEncodedText PropName_up_b = JsonEncodedText.Encode("up_b");

	private static readonly JsonEncodedText PropName_down_b = JsonEncodedText.Encode("down_b");

	private static readonly JsonEncodedText PropName_game = JsonEncodedText.Encode("game");

	private static readonly JsonEncodedText PropName_ended_ts = JsonEncodedText.Encode("ended_ts");

	private static readonly JsonEncodedText PropName_dur_sec = JsonEncodedText.Encode("dur_sec");

	private static readonly JsonEncodedText PropName_apps = JsonEncodedText.Encode("apps");

	private static readonly JsonEncodedText PropName_enabled = JsonEncodedText.Encode("enabled");

	private static readonly JsonEncodedText PropName_phase = JsonEncodedText.Encode("phase");

	private static readonly JsonEncodedText PropName_note = JsonEncodedText.Encode("note");

	private static readonly JsonEncodedText PropName_vpn = JsonEncodedText.Encode("vpn");

	private static readonly JsonEncodedText PropName_game_active = JsonEncodedText.Encode("game_active");

	private static readonly JsonEncodedText PropName_game_name = JsonEncodedText.Encode("game_name");

	private static readonly JsonEncodedText PropName_game_exe = JsonEncodedText.Encode("game_exe");

	private static readonly JsonEncodedText PropName_rtt_base_ms = JsonEncodedText.Encode("rtt_base_ms");

	private static readonly JsonEncodedText PropName_rtt_now_ms = JsonEncodedText.Encode("rtt_now_ms");

	private static readonly JsonEncodedText PropName_added_ms = JsonEncodedText.Encode("added_ms");

	private static readonly JsonEncodedText PropName_manual_up_mbps = JsonEncodedText.Encode("manual_up_mbps");

	private static readonly JsonEncodedText PropName_manual_locked = JsonEncodedText.Encode("manual_locked");

	private static readonly JsonEncodedText PropName_protected_sec = JsonEncodedText.Encode("protected_sec");

	private static readonly JsonEncodedText PropName_hogs = JsonEncodedText.Encode("hogs");

	private static readonly JsonEncodedText PropName_history = JsonEncodedText.Encode("history");

	private static readonly JsonEncodedText PropName_id = JsonEncodedText.Encode("id");

	private static readonly JsonEncodedText PropName_title = JsonEncodedText.Encode("title");

	private static readonly JsonEncodedText PropName_detail = JsonEncodedText.Encode("detail");

	private static readonly JsonEncodedText PropName_kind = JsonEncodedText.Encode("kind");

	private static readonly JsonEncodedText PropName_on = JsonEncodedText.Encode("on");

	private static readonly JsonEncodedText PropName_freed = JsonEncodedText.Encode("freed");

	private static readonly JsonEncodedText PropName_total = JsonEncodedText.Encode("total");

	private static readonly JsonEncodedText PropName_before = JsonEncodedText.Encode("before");

	private static readonly JsonEncodedText PropName_after = JsonEncodedText.Encode("after");

	private static readonly JsonEncodedText PropName_standby_before = JsonEncodedText.Encode("standby_before");

	private static readonly JsonEncodedText PropName_standby_after = JsonEncodedText.Encode("standby_after");

	private static readonly JsonEncodedText PropName_free_before = JsonEncodedText.Encode("free_before");

	private static readonly JsonEncodedText PropName_free_after = JsonEncodedText.Encode("free_after");

	private static readonly JsonEncodedText PropName_purged = JsonEncodedText.Encode("purged");

	private static readonly JsonEncodedText PropName_trimmed = JsonEncodedText.Encode("trimmed");

	private static readonly JsonEncodedText PropName_skipped = JsonEncodedText.Encode("skipped");

	private static readonly JsonEncodedText PropName_failed = JsonEncodedText.Encode("failed");

	private static readonly JsonEncodedText PropName_ms = JsonEncodedText.Encode("ms");

	private static readonly JsonEncodedText PropName_skipped_excluded = JsonEncodedText.Encode("skipped_excluded");

	private static readonly JsonEncodedText PropName_skipped_protected = JsonEncodedText.Encode("skipped_protected");

	private static readonly JsonEncodedText PropName_skipped_small = JsonEncodedText.Encode("skipped_small");

	private static readonly JsonEncodedText PropName_skipped_active = JsonEncodedText.Encode("skipped_active");

	private static readonly JsonEncodedText PropName_skipped_regrow = JsonEncodedText.Encode("skipped_regrow");

	private static readonly JsonEncodedText PropName_denied = JsonEncodedText.Encode("denied");

	private static readonly JsonEncodedText PropName_flushed = JsonEncodedText.Encode("flushed");

	private static readonly JsonEncodedText PropName_modified_before = JsonEncodedText.Encode("modified_before");

	private static readonly JsonEncodedText PropName_modified_after = JsonEncodedText.Encode("modified_after");

	private static readonly JsonEncodedText PropName_nonce = JsonEncodedText.Encode("nonce");

	private static readonly JsonEncodedText PropName_running = JsonEncodedText.Encode("running");

	private static readonly JsonEncodedText PropName_risk = JsonEncodedText.Encode("risk");

	private static readonly JsonEncodedText PropName_why = JsonEncodedText.Encode("why");

	private static readonly JsonEncodedText PropName_h = JsonEncodedText.Encode("h");

	private static readonly JsonEncodedText PropName_leds = JsonEncodedText.Encode("leds");

	private static readonly JsonEncodedText PropName_max = JsonEncodedText.Encode("max");

	private static readonly JsonEncodedText PropName_segments_supported = JsonEncodedText.Encode("segments_supported");

	private static readonly JsonEncodedText PropName_offset = JsonEncodedText.Encode("offset");

	private static readonly JsonEncodedText PropName_count = JsonEncodedText.Encode("count");

	private static readonly JsonEncodedText PropName_order = JsonEncodedText.Encode("order");

	private static readonly JsonEncodedText PropName_reverse = JsonEncodedText.Encode("reverse");

	private static readonly JsonEncodedText PropName_found = JsonEncodedText.Encode("found");

	private static readonly JsonEncodedText PropName_stopped = JsonEncodedText.Encode("stopped");

	private static readonly JsonEncodedText PropName_terminated = JsonEncodedText.Encode("terminated");

	private static readonly JsonEncodedText PropName_came_back = JsonEncodedText.Encode("came_back");

	private static readonly JsonEncodedText PropName_refused = JsonEncodedText.Encode("refused");

	private static readonly JsonEncodedText PropName_src = JsonEncodedText.Encode("src");

	private static readonly JsonEncodedText PropName_close_id = JsonEncodedText.Encode("close_id");

	private static readonly JsonEncodedText PropName_devices = JsonEncodedText.Encode("devices");

	private static readonly JsonEncodedText PropName_family = JsonEncodedText.Encode("family");

	private static readonly JsonEncodedText PropName_brand = JsonEncodedText.Encode("brand");

	private static readonly JsonEncodedText PropName_groups = JsonEncodedText.Encode("groups");

	private static readonly JsonEncodedText PropName_reason = JsonEncodedText.Encode("reason");

	private static readonly JsonEncodedText PropName_argb_headers = JsonEncodedText.Encode("argb_headers");

	private static readonly JsonEncodedText PropName_fans = JsonEncodedText.Encode("fans");

	private static readonly JsonEncodedText PropName_zone_keys = JsonEncodedText.Encode("zone_keys");

	private static readonly JsonEncodedText PropName_zone_groups = JsonEncodedText.Encode("zone_groups");

	private static readonly JsonEncodedText PropName_native_meteor = JsonEncodedText.Encode("native_meteor");

	private static readonly JsonEncodedText PropName_native_wave = JsonEncodedText.Encode("native_wave");

	private static readonly JsonEncodedText PropName_anim = JsonEncodedText.Encode("anim");

	private static readonly JsonEncodedText PropName_fps = JsonEncodedText.Encode("fps");

	private static readonly JsonEncodedText PropName_seq = JsonEncodedText.Encode("seq");

	private static readonly JsonEncodedText PropName_done = JsonEncodedText.Encode("done");

	private static readonly JsonEncodedText PropName_result = JsonEncodedText.Encode("result");

	private static readonly JsonEncodedText PropName_mode = JsonEncodedText.Encode("mode");

	private static readonly JsonEncodedText PropName_temp = JsonEncodedText.Encode("temp");

	private static readonly JsonEncodedText PropName_power = JsonEncodedText.Encode("power");

	private static readonly JsonEncodedText PropName_freq = JsonEncodedText.Encode("freq");

	private static readonly JsonEncodedText PropName_target_key = JsonEncodedText.Encode("target_key");

	private static readonly JsonEncodedText PropName_service_state = JsonEncodedText.Encode("service_state");

	private static readonly JsonEncodedText PropName_recovery_error = JsonEncodedText.Encode("recovery_error");

	private static readonly JsonEncodedText PropName_pending_recovery = JsonEncodedText.Encode("pending_recovery");

	private static readonly JsonEncodedText PropName_streaming = JsonEncodedText.Encode("streaming");

	private static readonly JsonEncodedText PropName_media = JsonEncodedText.Encode("media");

	private static readonly JsonEncodedText PropName_width = JsonEncodedText.Encode("width");

	private static readonly JsonEncodedText PropName_height = JsonEncodedText.Encode("height");

	private static readonly JsonEncodedText PropName_rotation = JsonEncodedText.Encode("rotation");

	private static readonly JsonEncodedText PropName_storage_map_known = JsonEncodedText.Encode("storage_map_known");

	private static readonly JsonEncodedText PropName_total_kb = JsonEncodedText.Encode("total_kb");

	private static readonly JsonEncodedText PropName_free_kb = JsonEncodedText.Encode("free_kb");

	private static readonly JsonEncodedText PropName_jpg = JsonEncodedText.Encode("jpg");

	private static readonly JsonEncodedText PropName_gif = JsonEncodedText.Encode("gif");

	private static readonly JsonEncodedText PropName_backlight = JsonEncodedText.Encode("backlight");

	private static readonly JsonEncodedText PropName_native_power = JsonEncodedText.Encode("native_power");

	private static readonly JsonEncodedText PropName_control_epoch = JsonEncodedText.Encode("control_epoch");

	private static readonly JsonEncodedText PropName_control_instance = JsonEncodedText.Encode("control_instance");

	private static readonly JsonEncodedText PropName_standby_backlight = JsonEncodedText.Encode("standby_backlight");

	private static readonly JsonEncodedText PropName_staged = JsonEncodedText.Encode("staged");

	private static readonly JsonEncodedText PropName_job = JsonEncodedText.Encode("job");

	private static readonly JsonEncodedText PropName_model = JsonEncodedText.Encode("model");

	private static readonly JsonEncodedText PropName_gen = JsonEncodedText.Encode("gen");

	private static readonly JsonEncodedText PropName_sys_max = JsonEncodedText.Encode("sys_max");

	private static readonly JsonEncodedText PropName_sys = JsonEncodedText.Encode("sys");

	private static readonly JsonEncodedText PropName_fw = JsonEncodedText.Encode("fw");

	private static readonly JsonEncodedText PropName_content = JsonEncodedText.Encode("content");

	private static readonly JsonEncodedText PropName_foreign = JsonEncodedText.Encode("foreign");

	private static readonly JsonEncodedText PropName_coolant = JsonEncodedText.Encode("coolant");

	private static readonly JsonEncodedText PropName_pump_rpm = JsonEncodedText.Encode("pump_rpm");

	private static readonly JsonEncodedText PropName_fan_rpm = JsonEncodedText.Encode("fan_rpm");

	private static readonly JsonEncodedText PropName_act = JsonEncodedText.Encode("act");

	private static readonly JsonEncodedText PropName_err = JsonEncodedText.Encode("err");

	private static readonly JsonEncodedText PropName_pct = JsonEncodedText.Encode("pct");

	private static readonly JsonEncodedText PropName_type = JsonEncodedText.Encode("type");

	private static readonly JsonEncodedText PropName_slot = JsonEncodedText.Encode("slot");

	private static readonly JsonEncodedText PropName_temporary_service_consent = JsonEncodedText.Encode("temporary_service_consent");

	private static readonly JsonEncodedText PropName_expected_family = JsonEncodedText.Encode("expected_family");

	private static readonly JsonEncodedText PropName_expected_target = JsonEncodedText.Encode("expected_target");

	private static readonly JsonEncodedText PropName_expected_control_epoch = JsonEncodedText.Encode("expected_control_epoch");

	private static readonly JsonEncodedText PropName_expected_control_instance = JsonEncodedText.Encode("expected_control_instance");

	private static readonly JsonEncodedText PropName_size = JsonEncodedText.Encode("size");

	private static readonly JsonEncodedText PropName_data = JsonEncodedText.Encode("data");

	private static readonly JsonEncodedText PropName_items = JsonEncodedText.Encode("items");

	private static readonly JsonEncodedText PropName_dc = JsonEncodedText.Encode("dc");

	private static readonly JsonEncodedText PropName_label = JsonEncodedText.Encode("label");

	private static readonly JsonEncodedText PropName_gpu_busy = JsonEncodedText.Encode("gpu_busy");

	private static readonly JsonEncodedText PropName_fx = JsonEncodedText.Encode("fx");

	private static readonly JsonEncodedText PropName_color = JsonEncodedText.Encode("color");

	private static readonly JsonEncodedText PropName_bright = JsonEncodedText.Encode("bright");

	private static readonly JsonEncodedText PropName_speed = JsonEncodedText.Encode("speed");

	private static readonly JsonEncodedText PropName_rainbow = JsonEncodedText.Encode("rainbow");

	private static readonly JsonEncodedText PropName_m = JsonEncodedText.Encode("m");

	private static readonly JsonEncodedText PropName_pal = JsonEncodedText.Encode("pal");

	private static readonly JsonEncodedText PropName_devs = JsonEncodedText.Encode("devs");

	private static readonly JsonEncodedText PropName_bands = JsonEncodedText.Encode("bands");

	private static readonly JsonEncodedText PropName_dir = JsonEncodedText.Encode("dir");

	private static readonly JsonEncodedText PropName_style = JsonEncodedText.Encode("style");

	private static readonly JsonEncodedText PropName_active = JsonEncodedText.Encode("active");

	private static readonly JsonEncodedText PropName_cfg = JsonEncodedText.Encode("cfg");

	private static readonly JsonEncodedText PropName_aura_scope = JsonEncodedText.Encode("aura_scope");

	private static readonly JsonEncodedText PropName_route = JsonEncodedText.Encode("route");

	private static readonly JsonEncodedText PropName_route_ready = JsonEncodedText.Encode("route_ready");

	private static readonly JsonEncodedText PropName_route_issue = JsonEncodedText.Encode("route_issue");

	private static readonly JsonEncodedText PropName_aura_available = JsonEncodedText.Encode("aura_available");

	private static readonly JsonEncodedText PropName_consent = JsonEncodedText.Encode("consent");

	private static readonly JsonEncodedText PropName_tripped = JsonEncodedText.Encode("tripped");

	private static readonly JsonEncodedText PropName_smbios = JsonEncodedText.Encode("smbios");

	private static readonly JsonEncodedText PropName_sticks = JsonEncodedText.Encode("sticks");

	private static readonly JsonEncodedText PropName_slots = JsonEncodedText.Encode("slots");

	private static readonly JsonEncodedText PropName_v = JsonEncodedText.Encode("v");

	private static readonly JsonEncodedText PropName_rev = JsonEncodedText.Encode("rev");

	private static readonly JsonEncodedText PropName_sleep_off = JsonEncodedText.Encode("sleep_off");

	private static readonly JsonEncodedText PropName_system_power = JsonEncodedText.Encode("system_power");

	private static readonly JsonEncodedText PropName_looks = JsonEncodedText.Encode("looks");

	private static readonly JsonEncodedText PropName_dev_on = JsonEncodedText.Encode("dev_on");

	private static readonly JsonEncodedText PropName_prem = JsonEncodedText.Encode("prem");

	private static readonly JsonEncodedText PropName_prem_until = JsonEncodedText.Encode("prem_until");

	private static readonly JsonEncodedText PropName_smooth = JsonEncodedText.Encode("smooth");

	private static readonly JsonEncodedText PropName_argb_leds = JsonEncodedText.Encode("argb_leds");

	private static readonly JsonEncodedText PropName_argb_segments = JsonEncodedText.Encode("argb_segments");

	private static readonly JsonEncodedText PropName_dev_opt = JsonEncodedText.Encode("dev_opt");

	private static readonly JsonEncodedText PropName_mine = JsonEncodedText.Encode("mine");

	private static readonly JsonEncodedText PropName_power_fx = JsonEncodedText.Encode("power_fx");

	private static readonly JsonEncodedText PropName_proto = JsonEncodedText.Encode("proto");

	private static readonly JsonEncodedText PropName_epoch_ms = JsonEncodedText.Encode("epoch_ms");

	private static readonly JsonEncodedText PropName_policy = JsonEncodedText.Encode("policy");

	private static readonly JsonEncodedText PropName_lease_ok = JsonEncodedText.Encode("lease_ok");

	private static readonly JsonEncodedText PropName_configured = JsonEncodedText.Encode("configured");

	private static readonly JsonEncodedText PropName_lifecycle = JsonEncodedText.Encode("lifecycle");

	private static readonly JsonEncodedText PropName_lifecycle_done = JsonEncodedText.Encode("lifecycle_done");

	private static readonly JsonEncodedText PropName_block = JsonEncodedText.Encode("block");

	private static readonly JsonEncodedText PropName_scanned = JsonEncodedText.Encode("scanned");

	private static readonly JsonEncodedText PropName_scanning = JsonEncodedText.Encode("scanning");

	private static readonly JsonEncodedText PropName_off_reason = JsonEncodedText.Encode("off_reason");

	private static readonly JsonEncodedText PropName_recovery_available = JsonEncodedText.Encode("recovery_available");

	private static readonly JsonEncodedText PropName_usb_recovery_available = JsonEncodedText.Encode("usb_recovery_available");

	private static readonly JsonEncodedText PropName_usb_recovery_seq = JsonEncodedText.Encode("usb_recovery_seq");

	private static readonly JsonEncodedText PropName_usb_recovery_state = JsonEncodedText.Encode("usb_recovery_state");

	private static readonly JsonEncodedText PropName_usb_recovery_error = JsonEncodedText.Encode("usb_recovery_error");

	private static readonly JsonEncodedText PropName_transports = JsonEncodedText.Encode("transports");

	private static readonly JsonEncodedText PropName_strimer_devices = JsonEncodedText.Encode("strimer_devices");

	private static readonly JsonEncodedText PropName_conflict_sources = JsonEncodedText.Encode("conflict_sources");

	private static readonly JsonEncodedText PropName_conflict = JsonEncodedText.Encode("conflict");

	private static readonly JsonEncodedText PropName_last_close = JsonEncodedText.Encode("last_close");

	private static readonly JsonEncodedText PropName_lanes = JsonEncodedText.Encode("lanes");

	private static readonly JsonEncodedText PropName_ledsPerLane = JsonEncodedText.Encode("ledsPerLane");

	private static readonly JsonEncodedText PropName_hid = JsonEncodedText.Encode("hid");

	private static readonly JsonEncodedText PropName_smbus = JsonEncodedText.Encode("smbus");

	private static readonly JsonEncodedText PropName_nvapi = JsonEncodedText.Encode("nvapi");

	private static readonly JsonEncodedText PropName_sample_at_ms = JsonEncodedText.Encode("sample_at_ms");

	private static readonly JsonEncodedText PropName_port = JsonEncodedText.Encode("port");

	private static readonly JsonEncodedText PropName_index = JsonEncodedText.Encode("index");

	private static readonly JsonEncodedText PropName_rpm = JsonEncodedText.Encode("rpm");

	private static readonly JsonEncodedText PropName_detected = JsonEncodedText.Encode("detected");

	private static readonly JsonEncodedText PropName_upgrading = JsonEncodedText.Encode("upgrading");

	private static readonly JsonEncodedText PropName_controllers = JsonEncodedText.Encode("controllers");

	private static readonly JsonEncodedText PropName_transport = JsonEncodedText.Encode("transport");

	private static readonly JsonEncodedText PropName_serial = JsonEncodedText.Encode("serial");

	private static readonly JsonEncodedText PropName_position = JsonEncodedText.Encode("position");

	private static readonly JsonEncodedText PropName_brightness = JsonEncodedText.Encode("brightness");

	private static readonly JsonEncodedText PropName_stage_token = JsonEncodedText.Encode("stage_token");

	private static readonly JsonEncodedText PropName_group_id = JsonEncodedText.Encode("group_id");

	private static readonly JsonEncodedText PropName_playback = JsonEncodedText.Encode("playback");

	private static readonly JsonEncodedText PropName_prepared_token = JsonEncodedText.Encode("prepared_token");

	private static readonly JsonEncodedText PropName_prepared_frames = JsonEncodedText.Encode("prepared_frames");

	private static readonly JsonEncodedText PropName_prepared_duration_ms = JsonEncodedText.Encode("prepared_duration_ms");

	private static readonly JsonEncodedText PropName_prepare_job = JsonEncodedText.Encode("prepare_job");

	private static readonly JsonEncodedText PropName_telemetry = JsonEncodedText.Encode("telemetry");

	private static readonly JsonEncodedText PropName_controller_id = JsonEncodedText.Encode("controller_id");

	private static readonly JsonEncodedText PropName_layout = JsonEncodedText.Encode("layout");

	private static readonly JsonEncodedText PropName_members = JsonEncodedText.Encode("members");

	private static readonly JsonEncodedText PropName_position_ms = JsonEncodedText.Encode("position_ms");

	private static readonly JsonEncodedText PropName_duration_ms = JsonEncodedText.Encode("duration_ms");

	private static readonly JsonEncodedText PropName_loop = JsonEncodedText.Encode("loop");

	private static readonly JsonEncodedText PropName_target = JsonEncodedText.Encode("target");

	private static readonly JsonEncodedText PropName_token = JsonEncodedText.Encode("token");

	private static readonly JsonEncodedText PropName_frame_index = JsonEncodedText.Encode("frame_index");

	private static readonly JsonEncodedText PropName_frame_count = JsonEncodedText.Encode("frame_count");

	private static readonly JsonEncodedText PropName_clear_data = JsonEncodedText.Encode("clear_data");

	private static readonly JsonEncodedText PropName_group = JsonEncodedText.Encode("group");

	private static readonly JsonEncodedText PropName_controller_name = JsonEncodedText.Encode("controller_name");

	private static readonly JsonEncodedText PropName_association = JsonEncodedText.Encode("association");

	private static readonly JsonEncodedText PropName_sensor_id = JsonEncodedText.Encode("sensor_id");

	private static readonly JsonEncodedText PropName_hardware_id = JsonEncodedText.Encode("hardware_id");

	private static readonly JsonEncodedText PropName_unit = JsonEncodedText.Encode("unit");

	private static readonly JsonEncodedText PropName_available = JsonEncodedText.Encode("available");

	private static readonly JsonEncodedText PropName_physical_core = JsonEncodedText.Encode("physical_core");

	private static readonly JsonEncodedText PropName_core_type = JsonEncodedText.Encode("core_type");

	private static readonly JsonEncodedText PropName_scope = JsonEncodedText.Encode("scope");

	private static readonly JsonEncodedText PropName_captured_at = JsonEncodedText.Encode("captured_at");

	private static readonly JsonEncodedText PropName_age_ms = JsonEncodedText.Encode("age_ms");

	private static readonly JsonEncodedText PropName_cpu_model = JsonEncodedText.Encode("cpu_model");

	private static readonly JsonEncodedText PropName_gpu_model = JsonEncodedText.Encode("gpu_model");

	private static readonly JsonEncodedText PropName_sensors = JsonEncodedText.Encode("sensors");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<bool?> NullableBoolean => _NullableBoolean ?? (_NullableBoolean = (JsonTypeInfo<bool?>)Options.GetTypeInfo(typeof(bool?)));

	public JsonTypeInfo<byte[]> ByteArray => _ByteArray ?? (_ByteArray = (JsonTypeInfo<byte[]>)Options.GetTypeInfo(typeof(byte[])));

	public JsonTypeInfo<double> Double => _Double ?? (_Double = (JsonTypeInfo<double>)Options.GetTypeInfo(typeof(double)));

	public JsonTypeInfo<double?> NullableDouble => _NullableDouble ?? (_NullableDouble = (JsonTypeInfo<double?>)Options.GetTypeInfo(typeof(double?)));

	public JsonTypeInfo<float> Single => _Single ?? (_Single = (JsonTypeInfo<float>)Options.GetTypeInfo(typeof(float)));

	public JsonTypeInfo<BlockEntry> BlockEntry => _BlockEntry ?? (_BlockEntry = (JsonTypeInfo<BlockEntry>)Options.GetTypeInfo(typeof(BlockEntry)));

	public JsonTypeInfo<HelperRequest> HelperRequest => _HelperRequest ?? (_HelperRequest = (JsonTypeInfo<HelperRequest>)Options.GetTypeInfo(typeof(HelperRequest)));

	public JsonTypeInfo<HelperResponse> HelperResponse => _HelperResponse ?? (_HelperResponse = (JsonTypeInfo<HelperResponse>)Options.GetTypeInfo(typeof(HelperResponse)));

	public JsonTypeInfo<HelperRuleDto> HelperRuleDto => _HelperRuleDto ?? (_HelperRuleDto = (JsonTypeInfo<HelperRuleDto>)Options.GetTypeInfo(typeof(HelperRuleDto)));

	public JsonTypeInfo<HwOptAdvancedEngine.MsiBackupEntry> MsiBackupEntry => _MsiBackupEntry ?? (_MsiBackupEntry = (JsonTypeInfo<HwOptAdvancedEngine.MsiBackupEntry>)Options.GetTypeInfo(typeof(HwOptAdvancedEngine.MsiBackupEntry)));

	public JsonTypeInfo<NetUsageAppDto> NetUsageAppDto => _NetUsageAppDto ?? (_NetUsageAppDto = (JsonTypeInfo<NetUsageAppDto>)Options.GetTypeInfo(typeof(NetUsageAppDto)));

	public JsonTypeInfo<NetUsageLiveDto> NetUsageLiveDto => _NetUsageLiveDto ?? (_NetUsageLiveDto = (JsonTypeInfo<NetUsageLiveDto>)Options.GetTypeInfo(typeof(NetUsageLiveDto)));

	public JsonTypeInfo<NetUsagePointDto> NetUsagePointDto => _NetUsagePointDto ?? (_NetUsagePointDto = (JsonTypeInfo<NetUsagePointDto>)Options.GetTypeInfo(typeof(NetUsagePointDto)));

	public JsonTypeInfo<PingStabHogDto> PingStabHogDto => _PingStabHogDto ?? (_PingStabHogDto = (JsonTypeInfo<PingStabHogDto>)Options.GetTypeInfo(typeof(PingStabHogDto)));

	public JsonTypeInfo<PingStabSessionAppDto> PingStabSessionAppDto => _PingStabSessionAppDto ?? (_PingStabSessionAppDto = (JsonTypeInfo<PingStabSessionAppDto>)Options.GetTypeInfo(typeof(PingStabSessionAppDto)));

	public JsonTypeInfo<PingStabSessionDto> PingStabSessionDto => _PingStabSessionDto ?? (_PingStabSessionDto = (JsonTypeInfo<PingStabSessionDto>)Options.GetTypeInfo(typeof(PingStabSessionDto)));

	public JsonTypeInfo<PingStabStatusDto> PingStabStatusDto => _PingStabStatusDto ?? (_PingStabStatusDto = (JsonTypeInfo<PingStabStatusDto>)Options.GetTypeInfo(typeof(PingStabStatusDto)));

	public JsonTypeInfo<PowerInfoDto> PowerInfoDto => _PowerInfoDto ?? (_PowerInfoDto = (JsonTypeInfo<PowerInfoDto>)Options.GetTypeInfo(typeof(PowerInfoDto)));

	public JsonTypeInfo<RamAppDto> RamAppDto => _RamAppDto ?? (_RamAppDto = (JsonTypeInfo<RamAppDto>)Options.GetTypeInfo(typeof(RamAppDto)));

	public JsonTypeInfo<RamReleaseDto> RamReleaseDto => _RamReleaseDto ?? (_RamReleaseDto = (JsonTypeInfo<RamReleaseDto>)Options.GetTypeInfo(typeof(RamReleaseDto)));

	public JsonTypeInfo<ThirdPartyDto> ThirdPartyDto => _ThirdPartyDto ?? (_ThirdPartyDto = (JsonTypeInfo<ThirdPartyDto>)Options.GetTypeInfo(typeof(ThirdPartyDto)));

	public JsonTypeInfo<RgbArgbHeaderDto> RgbArgbHeaderDto => _RgbArgbHeaderDto ?? (_RgbArgbHeaderDto = (JsonTypeInfo<RgbArgbHeaderDto>)Options.GetTypeInfo(typeof(RgbArgbHeaderDto)));

	public JsonTypeInfo<RgbArgbSegmentDto> RgbArgbSegmentDto => _RgbArgbSegmentDto ?? (_RgbArgbSegmentDto = (JsonTypeInfo<RgbArgbSegmentDto>)Options.GetTypeInfo(typeof(RgbArgbSegmentDto)));

	public JsonTypeInfo<RgbCloseResultDto> RgbCloseResultDto => _RgbCloseResultDto ?? (_RgbCloseResultDto = (JsonTypeInfo<RgbCloseResultDto>)Options.GetTypeInfo(typeof(RgbCloseResultDto)));

	public JsonTypeInfo<RgbConflictDto> RgbConflictDto => _RgbConflictDto ?? (_RgbConflictDto = (JsonTypeInfo<RgbConflictDto>)Options.GetTypeInfo(typeof(RgbConflictDto)));

	public JsonTypeInfo<RgbDeviceDto> RgbDeviceDto => _RgbDeviceDto ?? (_RgbDeviceDto = (JsonTypeInfo<RgbDeviceDto>)Options.GetTypeInfo(typeof(RgbDeviceDto)));

	public JsonTypeInfo<RgbFanDto> RgbFanDto => _RgbFanDto ?? (_RgbFanDto = (JsonTypeInfo<RgbFanDto>)Options.GetTypeInfo(typeof(RgbFanDto)));

	public JsonTypeInfo<RgbGroupDto> RgbGroupDto => _RgbGroupDto ?? (_RgbGroupDto = (JsonTypeInfo<RgbGroupDto>)Options.GetTypeInfo(typeof(RgbGroupDto)));

	public JsonTypeInfo<RgbLastCloseDto> RgbLastCloseDto => _RgbLastCloseDto ?? (_RgbLastCloseDto = (JsonTypeInfo<RgbLastCloseDto>)Options.GetTypeInfo(typeof(RgbLastCloseDto)));

	public JsonTypeInfo<RgbLcdDcDto> RgbLcdDcDto => _RgbLcdDcDto ?? (_RgbLcdDcDto = (JsonTypeInfo<RgbLcdDcDto>)Options.GetTypeInfo(typeof(RgbLcdDcDto)));

	public JsonTypeInfo<RgbLcdDto> RgbLcdDto => _RgbLcdDto ?? (_RgbLcdDto = (JsonTypeInfo<RgbLcdDto>)Options.GetTypeInfo(typeof(RgbLcdDto)));

	public JsonTypeInfo<RgbLcdJobDto> RgbLcdJobDto => _RgbLcdJobDto ?? (_RgbLcdJobDto = (JsonTypeInfo<RgbLcdJobDto>)Options.GetTypeInfo(typeof(RgbLcdJobDto)));

	public JsonTypeInfo<RgbLcdRequestDto> RgbLcdRequestDto => _RgbLcdRequestDto ?? (_RgbLcdRequestDto = (JsonTypeInfo<RgbLcdRequestDto>)Options.GetTypeInfo(typeof(RgbLcdRequestDto)));

	public JsonTypeInfo<RgbLcdSysItemDto> RgbLcdSysItemDto => _RgbLcdSysItemDto ?? (_RgbLcdSysItemDto = (JsonTypeInfo<RgbLcdSysItemDto>)Options.GetTypeInfo(typeof(RgbLcdSysItemDto)));

	public JsonTypeInfo<RgbLeaseDto> RgbLeaseDto => _RgbLeaseDto ?? (_RgbLeaseDto = (JsonTypeInfo<RgbLeaseDto>)Options.GetTypeInfo(typeof(RgbLeaseDto)));

	public JsonTypeInfo<RgbLookDto> RgbLookDto => _RgbLookDto ?? (_RgbLookDto = (JsonTypeInfo<RgbLookDto>)Options.GetTypeInfo(typeof(RgbLookDto)));

	public JsonTypeInfo<RgbMineDto> RgbMineDto => _RgbMineDto ?? (_RgbMineDto = (JsonTypeInfo<RgbMineDto>)Options.GetTypeInfo(typeof(RgbMineDto)));

	public JsonTypeInfo<RgbPremCfgDto> RgbPremCfgDto => _RgbPremCfgDto ?? (_RgbPremCfgDto = (JsonTypeInfo<RgbPremCfgDto>)Options.GetTypeInfo(typeof(RgbPremCfgDto)));

	public JsonTypeInfo<RgbPremDto> RgbPremDto => _RgbPremDto ?? (_RgbPremDto = (JsonTypeInfo<RgbPremDto>)Options.GetTypeInfo(typeof(RgbPremDto)));

	public JsonTypeInfo<RgbRamDto> RgbRamDto => _RgbRamDto ?? (_RgbRamDto = (JsonTypeInfo<RgbRamDto>)Options.GetTypeInfo(typeof(RgbRamDto)));

	public JsonTypeInfo<RgbSceneDto> RgbSceneDto => _RgbSceneDto ?? (_RgbSceneDto = (JsonTypeInfo<RgbSceneDto>)Options.GetTypeInfo(typeof(RgbSceneDto)));

	public JsonTypeInfo<RgbStatusDto> RgbStatusDto => _RgbStatusDto ?? (_RgbStatusDto = (JsonTypeInfo<RgbStatusDto>)Options.GetTypeInfo(typeof(RgbStatusDto)));

	public JsonTypeInfo<RgbStrimerDeviceDto> RgbStrimerDeviceDto => _RgbStrimerDeviceDto ?? (_RgbStrimerDeviceDto = (JsonTypeInfo<RgbStrimerDeviceDto>)Options.GetTypeInfo(typeof(RgbStrimerDeviceDto)));

	public JsonTypeInfo<RgbTransportsDto> RgbTransportsDto => _RgbTransportsDto ?? (_RgbTransportsDto = (JsonTypeInfo<RgbTransportsDto>)Options.GetTypeInfo(typeof(RgbTransportsDto)));

	public JsonTypeInfo<TlLcdControllerDto> TlLcdControllerDto => _TlLcdControllerDto ?? (_TlLcdControllerDto = (JsonTypeInfo<TlLcdControllerDto>)Options.GetTypeInfo(typeof(TlLcdControllerDto)));

	public JsonTypeInfo<TlLcdControllerFanReading> TlLcdControllerFanReading => _TlLcdControllerFanReading ?? (_TlLcdControllerFanReading = (JsonTypeInfo<TlLcdControllerFanReading>)Options.GetTypeInfo(typeof(TlLcdControllerFanReading)));

	public JsonTypeInfo<TlLcdDto> TlLcdDto => _TlLcdDto ?? (_TlLcdDto = (JsonTypeInfo<TlLcdDto>)Options.GetTypeInfo(typeof(TlLcdDto)));

	public JsonTypeInfo<TlLcdFanDto> TlLcdFanDto => _TlLcdFanDto ?? (_TlLcdFanDto = (JsonTypeInfo<TlLcdFanDto>)Options.GetTypeInfo(typeof(TlLcdFanDto)));

	public JsonTypeInfo<TlLcdGroupDto> TlLcdGroupDto => _TlLcdGroupDto ?? (_TlLcdGroupDto = (JsonTypeInfo<TlLcdGroupDto>)Options.GetTypeInfo(typeof(TlLcdGroupDto)));

	public JsonTypeInfo<TlLcdGroupMemberDto> TlLcdGroupMemberDto => _TlLcdGroupMemberDto ?? (_TlLcdGroupMemberDto = (JsonTypeInfo<TlLcdGroupMemberDto>)Options.GetTypeInfo(typeof(TlLcdGroupMemberDto)));

	public JsonTypeInfo<TlLcdJobDto> TlLcdJobDto => _TlLcdJobDto ?? (_TlLcdJobDto = (JsonTypeInfo<TlLcdJobDto>)Options.GetTypeInfo(typeof(TlLcdJobDto)));

	public JsonTypeInfo<TlLcdPlaybackDto> TlLcdPlaybackDto => _TlLcdPlaybackDto ?? (_TlLcdPlaybackDto = (JsonTypeInfo<TlLcdPlaybackDto>)Options.GetTypeInfo(typeof(TlLcdPlaybackDto)));

	public JsonTypeInfo<TlLcdRequestDto> TlLcdRequestDto => _TlLcdRequestDto ?? (_TlLcdRequestDto = (JsonTypeInfo<TlLcdRequestDto>)Options.GetTypeInfo(typeof(TlLcdRequestDto)));

	public JsonTypeInfo<TlLcdTelemetry> TlLcdTelemetry => _TlLcdTelemetry ?? (_TlLcdTelemetry = (JsonTypeInfo<TlLcdTelemetry>)Options.GetTypeInfo(typeof(TlLcdTelemetry)));

	public JsonTypeInfo<PartnerSensorReading> PartnerSensorReading => _PartnerSensorReading ?? (_PartnerSensorReading = (JsonTypeInfo<PartnerSensorReading>)Options.GetTypeInfo(typeof(PartnerSensorReading)));

	public JsonTypeInfo<PartnerSensorReading[]> PartnerSensorReadingArray => _PartnerSensorReadingArray ?? (_PartnerSensorReadingArray = (JsonTypeInfo<PartnerSensorReading[]>)Options.GetTypeInfo(typeof(PartnerSensorReading[])));

	public JsonTypeInfo<PartnerSensorSnapshot> PartnerSensorSnapshot => _PartnerSensorSnapshot ?? (_PartnerSensorSnapshot = (JsonTypeInfo<PartnerSensorSnapshot>)Options.GetTypeInfo(typeof(PartnerSensorSnapshot)));

	public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean => _DictionaryStringBoolean ?? (_DictionaryStringBoolean = (JsonTypeInfo<Dictionary<string, bool>>)Options.GetTypeInfo(typeof(Dictionary<string, bool>)));

	public JsonTypeInfo<Dictionary<string, RgbLookDto>> DictionaryStringRgbLookDto => _DictionaryStringRgbLookDto ?? (_DictionaryStringRgbLookDto = (JsonTypeInfo<Dictionary<string, RgbLookDto>>)Options.GetTypeInfo(typeof(Dictionary<string, RgbLookDto>)));

	public JsonTypeInfo<Dictionary<string, RgbPremCfgDto>> DictionaryStringRgbPremCfgDto => _DictionaryStringRgbPremCfgDto ?? (_DictionaryStringRgbPremCfgDto = (JsonTypeInfo<Dictionary<string, RgbPremCfgDto>>)Options.GetTypeInfo(typeof(Dictionary<string, RgbPremCfgDto>)));

	public JsonTypeInfo<Dictionary<string, List<double>>> DictionaryStringListDouble => _DictionaryStringListDouble ?? (_DictionaryStringListDouble = (JsonTypeInfo<Dictionary<string, List<double>>>)Options.GetTypeInfo(typeof(Dictionary<string, List<double>>)));

	public JsonTypeInfo<Dictionary<string, List<RgbArgbSegmentDto>>> DictionaryStringListRgbArgbSegmentDto => _DictionaryStringListRgbArgbSegmentDto ?? (_DictionaryStringListRgbArgbSegmentDto = (JsonTypeInfo<Dictionary<string, List<RgbArgbSegmentDto>>>)Options.GetTypeInfo(typeof(Dictionary<string, List<RgbArgbSegmentDto>>)));

	public JsonTypeInfo<Dictionary<string, int>> DictionaryStringInt32 => _DictionaryStringInt32 ?? (_DictionaryStringInt32 = (JsonTypeInfo<Dictionary<string, int>>)Options.GetTypeInfo(typeof(Dictionary<string, int>)));

	public JsonTypeInfo<Dictionary<string, string>> DictionaryStringString => _DictionaryStringString ?? (_DictionaryStringString = (JsonTypeInfo<Dictionary<string, string>>)Options.GetTypeInfo(typeof(Dictionary<string, string>)));

	public JsonTypeInfo<List<double>> ListDouble => _ListDouble ?? (_ListDouble = (JsonTypeInfo<List<double>>)Options.GetTypeInfo(typeof(List<double>)));

	public JsonTypeInfo<List<BlockEntry>> ListBlockEntry => _ListBlockEntry ?? (_ListBlockEntry = (JsonTypeInfo<List<BlockEntry>>)Options.GetTypeInfo(typeof(List<BlockEntry>)));

	public JsonTypeInfo<List<HelperRuleDto>> ListHelperRuleDto => _ListHelperRuleDto ?? (_ListHelperRuleDto = (JsonTypeInfo<List<HelperRuleDto>>)Options.GetTypeInfo(typeof(List<HelperRuleDto>)));

	public JsonTypeInfo<List<HwOptAdvancedEngine.MsiBackupEntry>> ListMsiBackupEntry => _ListMsiBackupEntry ?? (_ListMsiBackupEntry = (JsonTypeInfo<List<HwOptAdvancedEngine.MsiBackupEntry>>)Options.GetTypeInfo(typeof(List<HwOptAdvancedEngine.MsiBackupEntry>)));

	public JsonTypeInfo<List<NetUsageAppDto>> ListNetUsageAppDto => _ListNetUsageAppDto ?? (_ListNetUsageAppDto = (JsonTypeInfo<List<NetUsageAppDto>>)Options.GetTypeInfo(typeof(List<NetUsageAppDto>)));

	public JsonTypeInfo<List<NetUsageLiveDto>> ListNetUsageLiveDto => _ListNetUsageLiveDto ?? (_ListNetUsageLiveDto = (JsonTypeInfo<List<NetUsageLiveDto>>)Options.GetTypeInfo(typeof(List<NetUsageLiveDto>)));

	public JsonTypeInfo<List<NetUsagePointDto>> ListNetUsagePointDto => _ListNetUsagePointDto ?? (_ListNetUsagePointDto = (JsonTypeInfo<List<NetUsagePointDto>>)Options.GetTypeInfo(typeof(List<NetUsagePointDto>)));

	public JsonTypeInfo<List<PingStabHogDto>> ListPingStabHogDto => _ListPingStabHogDto ?? (_ListPingStabHogDto = (JsonTypeInfo<List<PingStabHogDto>>)Options.GetTypeInfo(typeof(List<PingStabHogDto>)));

	public JsonTypeInfo<List<PingStabSessionAppDto>> ListPingStabSessionAppDto => _ListPingStabSessionAppDto ?? (_ListPingStabSessionAppDto = (JsonTypeInfo<List<PingStabSessionAppDto>>)Options.GetTypeInfo(typeof(List<PingStabSessionAppDto>)));

	public JsonTypeInfo<List<PingStabSessionDto>> ListPingStabSessionDto => _ListPingStabSessionDto ?? (_ListPingStabSessionDto = (JsonTypeInfo<List<PingStabSessionDto>>)Options.GetTypeInfo(typeof(List<PingStabSessionDto>)));

	public JsonTypeInfo<List<PowerInfoDto>> ListPowerInfoDto => _ListPowerInfoDto ?? (_ListPowerInfoDto = (JsonTypeInfo<List<PowerInfoDto>>)Options.GetTypeInfo(typeof(List<PowerInfoDto>)));

	public JsonTypeInfo<List<RamAppDto>> ListRamAppDto => _ListRamAppDto ?? (_ListRamAppDto = (JsonTypeInfo<List<RamAppDto>>)Options.GetTypeInfo(typeof(List<RamAppDto>)));

	public JsonTypeInfo<List<ThirdPartyDto>> ListThirdPartyDto => _ListThirdPartyDto ?? (_ListThirdPartyDto = (JsonTypeInfo<List<ThirdPartyDto>>)Options.GetTypeInfo(typeof(List<ThirdPartyDto>)));

	public JsonTypeInfo<List<RgbArgbHeaderDto>> ListRgbArgbHeaderDto => _ListRgbArgbHeaderDto ?? (_ListRgbArgbHeaderDto = (JsonTypeInfo<List<RgbArgbHeaderDto>>)Options.GetTypeInfo(typeof(List<RgbArgbHeaderDto>)));

	public JsonTypeInfo<List<RgbArgbSegmentDto>> ListRgbArgbSegmentDto => _ListRgbArgbSegmentDto ?? (_ListRgbArgbSegmentDto = (JsonTypeInfo<List<RgbArgbSegmentDto>>)Options.GetTypeInfo(typeof(List<RgbArgbSegmentDto>)));

	public JsonTypeInfo<List<RgbDeviceDto>> ListRgbDeviceDto => _ListRgbDeviceDto ?? (_ListRgbDeviceDto = (JsonTypeInfo<List<RgbDeviceDto>>)Options.GetTypeInfo(typeof(List<RgbDeviceDto>)));

	public JsonTypeInfo<List<RgbGroupDto>> ListRgbGroupDto => _ListRgbGroupDto ?? (_ListRgbGroupDto = (JsonTypeInfo<List<RgbGroupDto>>)Options.GetTypeInfo(typeof(List<RgbGroupDto>)));

	public JsonTypeInfo<List<RgbLcdSysItemDto>> ListRgbLcdSysItemDto => _ListRgbLcdSysItemDto ?? (_ListRgbLcdSysItemDto = (JsonTypeInfo<List<RgbLcdSysItemDto>>)Options.GetTypeInfo(typeof(List<RgbLcdSysItemDto>)));

	public JsonTypeInfo<List<RgbMineDto>> ListRgbMineDto => _ListRgbMineDto ?? (_ListRgbMineDto = (JsonTypeInfo<List<RgbMineDto>>)Options.GetTypeInfo(typeof(List<RgbMineDto>)));

	public JsonTypeInfo<List<RgbStrimerDeviceDto>> ListRgbStrimerDeviceDto => _ListRgbStrimerDeviceDto ?? (_ListRgbStrimerDeviceDto = (JsonTypeInfo<List<RgbStrimerDeviceDto>>)Options.GetTypeInfo(typeof(List<RgbStrimerDeviceDto>)));

	public JsonTypeInfo<List<TlLcdControllerDto>> ListTlLcdControllerDto => _ListTlLcdControllerDto ?? (_ListTlLcdControllerDto = (JsonTypeInfo<List<TlLcdControllerDto>>)Options.GetTypeInfo(typeof(List<TlLcdControllerDto>)));

	public JsonTypeInfo<List<TlLcdControllerFanReading>> ListTlLcdControllerFanReading => _ListTlLcdControllerFanReading ?? (_ListTlLcdControllerFanReading = (JsonTypeInfo<List<TlLcdControllerFanReading>>)Options.GetTypeInfo(typeof(List<TlLcdControllerFanReading>)));

	public JsonTypeInfo<List<TlLcdFanDto>> ListTlLcdFanDto => _ListTlLcdFanDto ?? (_ListTlLcdFanDto = (JsonTypeInfo<List<TlLcdFanDto>>)Options.GetTypeInfo(typeof(List<TlLcdFanDto>)));

	public JsonTypeInfo<List<TlLcdGroupDto>> ListTlLcdGroupDto => _ListTlLcdGroupDto ?? (_ListTlLcdGroupDto = (JsonTypeInfo<List<TlLcdGroupDto>>)Options.GetTypeInfo(typeof(List<TlLcdGroupDto>)));

	public JsonTypeInfo<List<TlLcdGroupMemberDto>> ListTlLcdGroupMemberDto => _ListTlLcdGroupMemberDto ?? (_ListTlLcdGroupMemberDto = (JsonTypeInfo<List<TlLcdGroupMemberDto>>)Options.GetTypeInfo(typeof(List<TlLcdGroupMemberDto>)));

	public JsonTypeInfo<List<int>> ListInt32 => _ListInt32 ?? (_ListInt32 = (JsonTypeInfo<List<int>>)Options.GetTypeInfo(typeof(List<int>)));

	public JsonTypeInfo<List<string>> ListString => _ListString ?? (_ListString = (JsonTypeInfo<List<string>>)Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<int?> NullableInt32 => _NullableInt32 ?? (_NullableInt32 = (JsonTypeInfo<int?>)Options.GetTypeInfo(typeof(int?)));

	public JsonTypeInfo<long> Int64 => _Int64 ?? (_Int64 = (JsonTypeInfo<long>)Options.GetTypeInfo(typeof(long)));

	public JsonTypeInfo<long?> NullableInt64 => _NullableInt64 ?? (_NullableInt64 = (JsonTypeInfo<long?>)Options.GetTypeInfo(typeof(long?)));

	public JsonTypeInfo<long[]> Int64Array => _Int64Array ?? (_Int64Array = (JsonTypeInfo<long[]>)Options.GetTypeInfo(typeof(long[])));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<string[]> StringArray => _StringArray ?? (_StringArray = (JsonTypeInfo<string[]>)Options.GetTypeInfo(typeof(string[])));

	public JsonTypeInfo<ulong> UInt64 => _UInt64 ?? (_UInt64 = (JsonTypeInfo<ulong>)Options.GetTypeInfo(typeof(ulong)));

	public JsonTypeInfo<ulong?> NullableUInt64 => _NullableUInt64 ?? (_NullableUInt64 = (JsonTypeInfo<ulong?>)Options.GetTypeInfo(typeof(ulong?)));

	public static HelperJsonContext Default { get; } = new HelperJsonContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<bool?> Create_NullableBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<bool>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<byte[]> Create_ByteArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<byte[]> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<byte[]>(options, JsonMetadataServices.ByteArrayConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double> Create_Double(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double>(options, JsonMetadataServices.DoubleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<double?> Create_NullableDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<double?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<double>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<double?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<float> Create_Single(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<float> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<float>(options, JsonMetadataServices.SingleConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<BlockEntry> Create_BlockEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<BlockEntry> jsonTypeInfo))
		{
			JsonObjectInfoValues<BlockEntry> objectInfo = new JsonObjectInfoValues<BlockEntry>
			{
				ObjectCreator = () => new BlockEntry(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => BlockEntryPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = BlockEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] BlockEntryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BlockEntry),
			Converter = null,
			Getter = (object obj) => ((BlockEntry)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((BlockEntry)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(BlockEntry),
			Converter = null,
			Getter = (object obj) => ((BlockEntry)obj).Path,
			Setter = (object obj, string? value) =>
			{
				((BlockEntry)obj).Path = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Path",
			JsonPropertyName = "path"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void BlockEntrySerializeHandler(Utf8JsonWriter writer, BlockEntry? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_path, value.Path);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<HelperRequest> Create_HelperRequest(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HelperRequest> jsonTypeInfo))
		{
			JsonObjectInfoValues<HelperRequest> objectInfo = new JsonObjectInfoValues<HelperRequest>
			{
				ObjectCreator = () => new HelperRequest(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HelperRequestPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = HelperRequestSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HelperRequestPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[33];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).RequestId,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).RequestId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RequestId",
			JsonPropertyName = "request_id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Op,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).Op = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Op",
			JsonPropertyName = "op"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<HelperRuleDto>> propertyInfo3 = new JsonPropertyInfoValues<List<HelperRuleDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Rules,
			Setter = (object obj, List<HelperRuleDto>? value) =>
			{
				((HelperRequest)obj).Rules = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rules",
			JsonPropertyName = "rules"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Names,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperRequest)obj).Names = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Names",
			JsonPropertyName = "names"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).ClientVersion,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).ClientVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClientVersion",
			JsonPropertyName = "client_version"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<List<string>> propertyInfo6 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Services,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperRequest)obj).Services = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Services",
			JsonPropertyName = "services"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int?> propertyInfo7 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).MmSysResp,
			Setter = (object obj, int? value) =>
			{
				((HelperRequest)obj).MmSysResp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MmSysResp",
			JsonPropertyName = "mm_sysresp"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int?> propertyInfo8 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).MmNetThrottle,
			Setter = (object obj, int? value) =>
			{
				((HelperRequest)obj).MmNetThrottle = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MmNetThrottle",
			JsonPropertyName = "mm_netthrottle"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Value,
			Setter = (object obj, int? value) =>
			{
				((HelperRequest)obj).Value = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = "value"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<List<string>> propertyInfo10 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Policies,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperRequest)obj).Policies = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Policies",
			JsonPropertyName = "policies"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<List<int>> propertyInfo11 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Pids,
			Setter = (object obj, List<int>? value) =>
			{
				((HelperRequest)obj).Pids = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pids",
			JsonPropertyName = "pids"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<List<int>> propertyInfo12 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PidsFlat,
			Setter = (object obj, List<int>? value) =>
			{
				((HelperRequest)obj).PidsFlat = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PidsFlat",
			JsonPropertyName = "pids_flat"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<List<string>> propertyInfo13 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Tasks,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperRequest)obj).Tasks = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tasks",
			JsonPropertyName = "tasks"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Range,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).Range = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Range",
			JsonPropertyName = "range"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<long?> propertyInfo15 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).From,
			Setter = (object obj, long? value) =>
			{
				((HelperRequest)obj).From = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "From",
			JsonPropertyName = "from"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<long?> propertyInfo16 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).To,
			Setter = (object obj, long? value) =>
			{
				((HelperRequest)obj).To = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "To",
			JsonPropertyName = "to"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).Arg,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).Arg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Arg",
			JsonPropertyName = "arg"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string> propertyInfo18 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).WakeTime,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).WakeTime = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WakeTime",
			JsonPropertyName = "wake_time"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<int?> propertyInfo19 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).WakeDays,
			Setter = (object obj, int? value) =>
			{
				((HelperRequest)obj).WakeDays = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WakeDays",
			JsonPropertyName = "wake_days"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<bool> propertyInfo20 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).WantInventory,
			Setter = (object obj, bool value) =>
			{
				((HelperRequest)obj).WantInventory = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WantInventory",
			JsonPropertyName = "want_inventory"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<bool> propertyInfo21 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).WantPartnerSnapshot,
			Setter = (object obj, bool value) =>
			{
				((HelperRequest)obj).WantPartnerSnapshot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WantPartnerSnapshot",
			JsonPropertyName = "want_partner_snapshot"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<bool?> propertyInfo22 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsEnabled,
			Setter = (object obj, bool? value) =>
			{
				((HelperRequest)obj).PsEnabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsEnabled",
			JsonPropertyName = "ps_enabled"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<bool?> propertyInfo23 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsGameActive,
			Setter = (object obj, bool? value) =>
			{
				((HelperRequest)obj).PsGameActive = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsGameActive",
			JsonPropertyName = "ps_game_active"
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<string> propertyInfo24 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsGame,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).PsGame = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsGame",
			JsonPropertyName = "ps_game"
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<string> propertyInfo25 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsGameName,
			Setter = (object obj, string? value) =>
			{
				((HelperRequest)obj).PsGameName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsGameName",
			JsonPropertyName = "ps_game_name"
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<List<string>> propertyInfo26 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsGames,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperRequest)obj).PsGames = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsGames",
			JsonPropertyName = "ps_games"
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<int?> propertyInfo27 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsThreshold,
			Setter = (object obj, int? value) =>
			{
				((HelperRequest)obj).PsThreshold = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsThreshold",
			JsonPropertyName = "ps_threshold"
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<bool?> propertyInfo28 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsManual,
			Setter = (object obj, bool? value) =>
			{
				((HelperRequest)obj).PsManual = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsManual",
			JsonPropertyName = "ps_manual"
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<double?> propertyInfo29 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).PsManualUp,
			Setter = (object obj, double? value) =>
			{
				((HelperRequest)obj).PsManualUp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PsManualUp",
			JsonPropertyName = "ps_manual_up"
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<RgbSceneDto> propertyInfo30 = new JsonPropertyInfoValues<RgbSceneDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).RgbScene,
			Setter = (object obj, RgbSceneDto? value) =>
			{
				((HelperRequest)obj).RgbScene = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbScene",
			JsonPropertyName = "rgb_scene"
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<RgbLeaseDto> propertyInfo31 = new JsonPropertyInfoValues<RgbLeaseDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).RgbLease,
			Setter = (object obj, RgbLeaseDto? value) =>
			{
				((HelperRequest)obj).RgbLease = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbLease",
			JsonPropertyName = "rgb_lease"
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<RgbLcdRequestDto> propertyInfo32 = new JsonPropertyInfoValues<RgbLcdRequestDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).RgbLcd,
			Setter = (object obj, RgbLcdRequestDto? value) =>
			{
				((HelperRequest)obj).RgbLcd = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbLcd",
			JsonPropertyName = "rgb_lcd"
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<TlLcdRequestDto> propertyInfo33 = new JsonPropertyInfoValues<TlLcdRequestDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRequest),
			Converter = null,
			Getter = (object obj) => ((HelperRequest)obj).TlLcd,
			Setter = (object obj, TlLcdRequestDto? value) =>
			{
				((HelperRequest)obj).TlLcd = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TlLcd",
			JsonPropertyName = "rgb_tl_lcd"
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		return array;
	}

	private void HelperRequestSerializeHandler(Utf8JsonWriter writer, HelperRequest? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_request_id, value.RequestId);
		writer.WriteString(PropName_op, value.Op);
		writer.WritePropertyName(PropName_rules);
		ListHelperRuleDtoSerializeHandler(writer, value.Rules);
		writer.WritePropertyName(PropName_names);
		ListStringSerializeHandler(writer, value.Names);
		writer.WriteString(PropName_client_version, value.ClientVersion);
		writer.WritePropertyName(PropName_services);
		ListStringSerializeHandler(writer, value.Services);
		writer.WritePropertyName(PropName_mm_sysresp);
		JsonSerializer.Serialize(writer, value.MmSysResp, NullableInt32);
		writer.WritePropertyName(PropName_mm_netthrottle);
		JsonSerializer.Serialize(writer, value.MmNetThrottle, NullableInt32);
		writer.WritePropertyName(PropName_value);
		JsonSerializer.Serialize(writer, value.Value, NullableInt32);
		writer.WritePropertyName(PropName_policies);
		ListStringSerializeHandler(writer, value.Policies);
		writer.WritePropertyName(PropName_pids);
		ListInt32SerializeHandler(writer, value.Pids);
		writer.WritePropertyName(PropName_pids_flat);
		ListInt32SerializeHandler(writer, value.PidsFlat);
		writer.WritePropertyName(PropName_tasks);
		ListStringSerializeHandler(writer, value.Tasks);
		writer.WriteString(PropName_range, value.Range);
		writer.WritePropertyName(PropName_from);
		JsonSerializer.Serialize(writer, value.From, NullableInt64);
		writer.WritePropertyName(PropName_to);
		JsonSerializer.Serialize(writer, value.To, NullableInt64);
		writer.WriteString(PropName_arg, value.Arg);
		writer.WriteString(PropName_wake_time, value.WakeTime);
		writer.WritePropertyName(PropName_wake_days);
		JsonSerializer.Serialize(writer, value.WakeDays, NullableInt32);
		writer.WriteBoolean(PropName_want_inventory, value.WantInventory);
		writer.WriteBoolean(PropName_want_partner_snapshot, value.WantPartnerSnapshot);
		writer.WritePropertyName(PropName_ps_enabled);
		JsonSerializer.Serialize(writer, value.PsEnabled, NullableBoolean);
		writer.WritePropertyName(PropName_ps_game_active);
		JsonSerializer.Serialize(writer, value.PsGameActive, NullableBoolean);
		writer.WriteString(PropName_ps_game, value.PsGame);
		writer.WriteString(PropName_ps_game_name, value.PsGameName);
		writer.WritePropertyName(PropName_ps_games);
		ListStringSerializeHandler(writer, value.PsGames);
		writer.WritePropertyName(PropName_ps_threshold);
		JsonSerializer.Serialize(writer, value.PsThreshold, NullableInt32);
		writer.WritePropertyName(PropName_ps_manual);
		JsonSerializer.Serialize(writer, value.PsManual, NullableBoolean);
		writer.WritePropertyName(PropName_ps_manual_up);
		JsonSerializer.Serialize(writer, value.PsManualUp, NullableDouble);
		writer.WritePropertyName(PropName_rgb_scene);
		RgbSceneDtoSerializeHandler(writer, value.RgbScene);
		writer.WritePropertyName(PropName_rgb_lease);
		RgbLeaseDtoSerializeHandler(writer, value.RgbLease);
		writer.WritePropertyName(PropName_rgb_lcd);
		RgbLcdRequestDtoSerializeHandler(writer, value.RgbLcd);
		writer.WritePropertyName(PropName_rgb_tl_lcd);
		TlLcdRequestDtoSerializeHandler(writer, value.TlLcd);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<HelperResponse> Create_HelperResponse(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HelperResponse> jsonTypeInfo))
		{
			JsonObjectInfoValues<HelperResponse> objectInfo = new JsonObjectInfoValues<HelperResponse>
			{
				ObjectCreator = () => new HelperResponse(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HelperResponsePropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = HelperResponseSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HelperResponsePropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[62];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingRoutingModes,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperResponse)obj).PingRoutingModes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingRoutingModes",
			JsonPropertyName = "ping_routing_modes"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingRoutingMode,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingRoutingMode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingRoutingMode",
			JsonPropertyName = "ping_routing_mode"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingRoutingSelectionDigest,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingRoutingSelectionDigest = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingRoutingSelectionDigest",
			JsonPropertyName = "ping_routing_selection_digest"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingProductCarrierChannel,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingProductCarrierChannel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingProductCarrierChannel",
			JsonPropertyName = "ping_product_carrier_channel"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingProductManagementChannel,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingProductManagementChannel = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingProductManagementChannel",
			JsonPropertyName = "ping_product_management_channel"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingTunnelState,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingTunnelState = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingTunnelState",
			JsonPropertyName = "ping_tunnel_state"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingTunnelInterfaceId,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).PingTunnelInterfaceId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingTunnelInterfaceId",
			JsonPropertyName = "ping_tunnel_interface_id"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<long> propertyInfo8 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingTunnelConnectedAt,
			Setter = (object obj, long value) =>
			{
				((HelperResponse)obj).PingTunnelConnectedAt = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingTunnelConnectedAt",
			JsonPropertyName = "ping_tunnel_connected_at"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Pending,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).Pending = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pending",
			JsonPropertyName = "pending"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Ok,
			Setter = (object obj, bool value) =>
			{
				((HelperResponse)obj).Ok = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ok",
			JsonPropertyName = "ok"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Op,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).Op = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Op",
			JsonPropertyName = "op"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Applied,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).Applied = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Applied",
			JsonPropertyName = "applied"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Removed,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).Removed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Removed",
			JsonPropertyName = "removed"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Rejected,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).Rejected = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rejected",
			JsonPropertyName = "rejected"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).RuleCount,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).RuleCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RuleCount",
			JsonPropertyName = "rule_count"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<bool> propertyInfo16 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).FirewallAccess,
			Setter = (object obj, bool value) =>
			{
				((HelperResponse)obj).FirewallAccess = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FirewallAccess",
			JsonPropertyName = "firewall_access"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<string> propertyInfo18 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).HelperVersion,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).HelperVersion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HelperVersion",
			JsonPropertyName = "helper_version"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<List<string>> propertyInfo19 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Services,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperResponse)obj).Services = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Services",
			JsonPropertyName = "services"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<int?> propertyInfo20 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).MmPrevSysResp,
			Setter = (object obj, int? value) =>
			{
				((HelperResponse)obj).MmPrevSysResp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MmPrevSysResp",
			JsonPropertyName = "mm_prev_sysresp"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<int?> propertyInfo21 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).MmPrevNetThrottle,
			Setter = (object obj, int? value) =>
			{
				((HelperResponse)obj).MmPrevNetThrottle = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "MmPrevNetThrottle",
			JsonPropertyName = "mm_prev_netthrottle"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<int?> propertyInfo22 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Value,
			Setter = (object obj, int? value) =>
			{
				((HelperResponse)obj).Value = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = "value"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<bool> propertyInfo23 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Supported,
			Setter = (object obj, bool value) =>
			{
				((HelperResponse)obj).Supported = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Supported",
			JsonPropertyName = "supported"
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<int> propertyInfo24 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).DeviceCount,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).DeviceCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DeviceCount",
			JsonPropertyName = "device_count"
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<int> propertyInfo25 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).ClockMinKhz,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).ClockMinKhz = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClockMinKhz",
			JsonPropertyName = "clock_min"
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<int> propertyInfo26 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).ClockMaxKhz,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).ClockMaxKhz = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClockMaxKhz",
			JsonPropertyName = "clock_max"
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<int?> propertyInfo27 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).ClockMaxHwKhz,
			Setter = (object obj, int? value) =>
			{
				((HelperResponse)obj).ClockMaxHwKhz = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClockMaxHwKhz",
			JsonPropertyName = "clock_max_hw"
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<string> propertyInfo28 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Fail,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).Fail = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fail",
			JsonPropertyName = "fail"
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<string> propertyInfo29 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Via,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).Via = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Via",
			JsonPropertyName = "via"
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<int?> propertyInfo30 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PhysicalGpuCount,
			Setter = (object obj, int? value) =>
			{
				((HelperResponse)obj).PhysicalGpuCount = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhysicalGpuCount",
			JsonPropertyName = "gpu_target_count"
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<ulong?> propertyInfo31 = new JsonPropertyInfoValues<ulong?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Reasons,
			Setter = (object obj, ulong? value) =>
			{
				((HelperResponse)obj).Reasons = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reasons",
			JsonPropertyName = "reasons"
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<List<NetUsageAppDto>> propertyInfo32 = new JsonPropertyInfoValues<List<NetUsageAppDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Usage,
			Setter = (object obj, List<NetUsageAppDto>? value) =>
			{
				((HelperResponse)obj).Usage = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Usage",
			JsonPropertyName = "usage"
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<List<NetUsagePointDto>> propertyInfo33 = new JsonPropertyInfoValues<List<NetUsagePointDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Series,
			Setter = (object obj, List<NetUsagePointDto>? value) =>
			{
				((HelperResponse)obj).Series = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Series",
			JsonPropertyName = "series"
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		JsonPropertyInfoValues<List<NetUsageLiveDto>> propertyInfo34 = new JsonPropertyInfoValues<List<NetUsageLiveDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Live,
			Setter = (object obj, List<NetUsageLiveDto>? value) =>
			{
				((HelperResponse)obj).Live = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Live",
			JsonPropertyName = "live"
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo34);
		JsonPropertyInfoValues<int> propertyInfo35 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).LiveSlotSec,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).LiveSlotSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LiveSlotSec",
			JsonPropertyName = "live_slot_sec"
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo35);
		JsonPropertyInfoValues<int> propertyInfo36 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).LiveRateSec,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).LiveRateSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LiveRateSec",
			JsonPropertyName = "live_rate_sec"
		};
		array[35] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo36);
		JsonPropertyInfoValues<bool> propertyInfo37 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Tracking,
			Setter = (object obj, bool value) =>
			{
				((HelperResponse)obj).Tracking = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tracking",
			JsonPropertyName = "tracking"
		};
		array[36] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo37);
		JsonPropertyInfoValues<long?> propertyInfo38 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).First,
			Setter = (object obj, long? value) =>
			{
				((HelperResponse)obj).First = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "First",
			JsonPropertyName = "first"
		};
		array[37] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo38);
		JsonPropertyInfoValues<List<PowerInfoDto>> propertyInfo39 = new JsonPropertyInfoValues<List<PowerInfoDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PowerItems,
			Setter = (object obj, List<PowerInfoDto>? value) =>
			{
				((HelperResponse)obj).PowerItems = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PowerItems",
			JsonPropertyName = "power_items"
		};
		array[38] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo39);
		JsonPropertyInfoValues<PingStabStatusDto> propertyInfo40 = new JsonPropertyInfoValues<PingStabStatusDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PingStab,
			Setter = (object obj, PingStabStatusDto? value) =>
			{
				((HelperResponse)obj).PingStab = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PingStab",
			JsonPropertyName = "pingstab"
		};
		array[39] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo40);
		JsonPropertyInfoValues<float> propertyInfo41 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuTemp,
			Setter = (object obj, float value) =>
			{
				((HelperResponse)obj).CpuTemp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuTemp",
			JsonPropertyName = "cpu_temp"
		};
		array[40] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo41);
		JsonPropertyInfoValues<float> propertyInfo42 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuPower,
			Setter = (object obj, float value) =>
			{
				((HelperResponse)obj).CpuPower = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuPower",
			JsonPropertyName = "cpu_power"
		};
		array[41] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo42);
		JsonPropertyInfoValues<float> propertyInfo43 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuClock,
			Setter = (object obj, float value) =>
			{
				((HelperResponse)obj).CpuClock = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuClock",
			JsonPropertyName = "cpu_clock"
		};
		array[42] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo43);
		JsonPropertyInfoValues<int> propertyInfo44 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuAgeMs,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).CpuAgeMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuAgeMs",
			JsonPropertyName = "cpu_age_ms"
		};
		array[43] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo44);
		JsonPropertyInfoValues<string> propertyInfo45 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuTempSrc,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).CpuTempSrc = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuTempSrc",
			JsonPropertyName = "cpu_temp_src"
		};
		array[44] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo45);
		JsonPropertyInfoValues<string> propertyInfo46 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuPowerSrc,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).CpuPowerSrc = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuPowerSrc",
			JsonPropertyName = "cpu_power_src"
		};
		array[45] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo46);
		JsonPropertyInfoValues<string> propertyInfo47 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuClockSrc,
			Setter = (object obj, string? value) =>
			{
				((HelperResponse)obj).CpuClockSrc = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuClockSrc",
			JsonPropertyName = "cpu_clock_src"
		};
		array[46] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo47);
		JsonPropertyInfoValues<List<string>> propertyInfo48 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).CpuSensors,
			Setter = (object obj, List<string>? value) =>
			{
				((HelperResponse)obj).CpuSensors = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuSensors",
			JsonPropertyName = "cpu_sensors"
		};
		array[47] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo48);
		JsonPropertyInfoValues<PartnerSensorSnapshot> propertyInfo49 = new JsonPropertyInfoValues<PartnerSensorSnapshot>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PartnerSnapshot,
			Setter = (object obj, PartnerSensorSnapshot? value) =>
			{
				((HelperResponse)obj).PartnerSnapshot = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PartnerSnapshot",
			JsonPropertyName = "partner_snapshot"
		};
		array[48] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo49);
		JsonPropertyInfoValues<int> propertyInfo50 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).GpuPowerPcm,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).GpuPowerPcm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GpuPowerPcm",
			JsonPropertyName = "gpu_power_pcm"
		};
		array[49] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo50);
		JsonPropertyInfoValues<float> propertyInfo51 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).GpuHotspotC,
			Setter = (object obj, float value) =>
			{
				((HelperResponse)obj).GpuHotspotC = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GpuHotspotC",
			JsonPropertyName = "gpu_hotspot_c"
		};
		array[50] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo51);
		JsonPropertyInfoValues<int> propertyInfo52 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PowerMinPcm,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).PowerMinPcm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PowerMinPcm",
			JsonPropertyName = "power_min_pcm"
		};
		array[51] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo52);
		JsonPropertyInfoValues<int> propertyInfo53 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PowerDefaultPcm,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).PowerDefaultPcm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PowerDefaultPcm",
			JsonPropertyName = "power_default_pcm"
		};
		array[52] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo53);
		JsonPropertyInfoValues<int> propertyInfo54 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).PowerMaxPcm,
			Setter = (object obj, int value) =>
			{
				((HelperResponse)obj).PowerMaxPcm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PowerMaxPcm",
			JsonPropertyName = "power_max_pcm"
		};
		array[53] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo54);
		JsonPropertyInfoValues<bool> propertyInfo55 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).FpsAlive,
			Setter = (object obj, bool value) =>
			{
				((HelperResponse)obj).FpsAlive = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FpsAlive",
			JsonPropertyName = "fps_alive"
		};
		array[54] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo55);
		JsonPropertyInfoValues<long> propertyInfo56 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).FpsLines,
			Setter = (object obj, long value) =>
			{
				((HelperResponse)obj).FpsLines = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FpsLines",
			JsonPropertyName = "fps_lines"
		};
		array[55] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo56);
		JsonPropertyInfoValues<RamReleaseDto> propertyInfo57 = new JsonPropertyInfoValues<RamReleaseDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).Ram,
			Setter = (object obj, RamReleaseDto? value) =>
			{
				((HelperResponse)obj).Ram = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ram",
			JsonPropertyName = "ram"
		};
		array[56] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo57);
		JsonPropertyInfoValues<List<ThirdPartyDto>> propertyInfo58 = new JsonPropertyInfoValues<List<ThirdPartyDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).ThirdParty,
			Setter = (object obj, List<ThirdPartyDto>? value) =>
			{
				((HelperResponse)obj).ThirdParty = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ThirdParty",
			JsonPropertyName = "third_party"
		};
		array[57] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo58);
		JsonPropertyInfoValues<RgbStatusDto> propertyInfo59 = new JsonPropertyInfoValues<RgbStatusDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).RgbStatus,
			Setter = (object obj, RgbStatusDto? value) =>
			{
				((HelperResponse)obj).RgbStatus = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbStatus",
			JsonPropertyName = "rgb_status"
		};
		array[58] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo59);
		JsonPropertyInfoValues<RgbCloseResultDto> propertyInfo60 = new JsonPropertyInfoValues<RgbCloseResultDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).RgbClose,
			Setter = (object obj, RgbCloseResultDto? value) =>
			{
				((HelperResponse)obj).RgbClose = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbClose",
			JsonPropertyName = "rgb_close"
		};
		array[59] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo60);
		JsonPropertyInfoValues<RgbLcdDto> propertyInfo61 = new JsonPropertyInfoValues<RgbLcdDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).RgbLcd,
			Setter = (object obj, RgbLcdDto? value) =>
			{
				((HelperResponse)obj).RgbLcd = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RgbLcd",
			JsonPropertyName = "rgb_lcd"
		};
		array[60] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo61);
		JsonPropertyInfoValues<TlLcdDto> propertyInfo62 = new JsonPropertyInfoValues<TlLcdDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperResponse),
			Converter = null,
			Getter = (object obj) => ((HelperResponse)obj).TlLcd,
			Setter = (object obj, TlLcdDto? value) =>
			{
				((HelperResponse)obj).TlLcd = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TlLcd",
			JsonPropertyName = "rgb_tl_lcd"
		};
		array[61] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo62);
		return array;
	}

	private void HelperResponseSerializeHandler(Utf8JsonWriter writer, HelperResponse? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_ping_routing_modes);
		ListStringSerializeHandler(writer, value.PingRoutingModes);
		writer.WriteString(PropName_ping_routing_mode, value.PingRoutingMode);
		writer.WriteString(PropName_ping_routing_selection_digest, value.PingRoutingSelectionDigest);
		writer.WriteString(PropName_ping_product_carrier_channel, value.PingProductCarrierChannel);
		writer.WriteString(PropName_ping_product_management_channel, value.PingProductManagementChannel);
		writer.WriteString(PropName_ping_tunnel_state, value.PingTunnelState);
		writer.WriteString(PropName_ping_tunnel_interface_id, value.PingTunnelInterfaceId);
		writer.WriteNumber(PropName_ping_tunnel_connected_at, value.PingTunnelConnectedAt);
		writer.WriteNumber(PropName_pending, value.Pending);
		writer.WriteBoolean(PropName_ok, value.Ok);
		writer.WriteString(PropName_op, value.Op);
		writer.WriteNumber(PropName_applied, value.Applied);
		writer.WriteNumber(PropName_removed, value.Removed);
		writer.WriteNumber(PropName_rejected, value.Rejected);
		writer.WriteNumber(PropName_rule_count, value.RuleCount);
		writer.WriteBoolean(PropName_firewall_access, value.FirewallAccess);
		writer.WriteString(PropName_error, value.Error);
		writer.WriteString(PropName_helper_version, value.HelperVersion);
		writer.WritePropertyName(PropName_services);
		ListStringSerializeHandler(writer, value.Services);
		writer.WritePropertyName(PropName_mm_prev_sysresp);
		JsonSerializer.Serialize(writer, value.MmPrevSysResp, NullableInt32);
		writer.WritePropertyName(PropName_mm_prev_netthrottle);
		JsonSerializer.Serialize(writer, value.MmPrevNetThrottle, NullableInt32);
		writer.WritePropertyName(PropName_value);
		JsonSerializer.Serialize(writer, value.Value, NullableInt32);
		writer.WriteBoolean(PropName_supported, value.Supported);
		writer.WriteNumber(PropName_device_count, value.DeviceCount);
		writer.WriteNumber(PropName_clock_min, value.ClockMinKhz);
		writer.WriteNumber(PropName_clock_max, value.ClockMaxKhz);
		writer.WritePropertyName(PropName_clock_max_hw);
		JsonSerializer.Serialize(writer, value.ClockMaxHwKhz, NullableInt32);
		writer.WriteString(PropName_fail, value.Fail);
		writer.WriteString(PropName_via, value.Via);
		int? physicalGpuCount = value.PhysicalGpuCount;
		if (physicalGpuCount.HasValue)
		{
			writer.WritePropertyName(PropName_gpu_target_count);
			JsonSerializer.Serialize(writer, physicalGpuCount, NullableInt32);
		}
		writer.WritePropertyName(PropName_reasons);
		JsonSerializer.Serialize(writer, value.Reasons, NullableUInt64);
		writer.WritePropertyName(PropName_usage);
		ListNetUsageAppDtoSerializeHandler(writer, value.Usage);
		writer.WritePropertyName(PropName_series);
		ListNetUsagePointDtoSerializeHandler(writer, value.Series);
		writer.WritePropertyName(PropName_live);
		ListNetUsageLiveDtoSerializeHandler(writer, value.Live);
		writer.WriteNumber(PropName_live_slot_sec, value.LiveSlotSec);
		writer.WriteNumber(PropName_live_rate_sec, value.LiveRateSec);
		writer.WriteBoolean(PropName_tracking, value.Tracking);
		writer.WritePropertyName(PropName_first);
		JsonSerializer.Serialize(writer, value.First, NullableInt64);
		writer.WritePropertyName(PropName_power_items);
		ListPowerInfoDtoSerializeHandler(writer, value.PowerItems);
		writer.WritePropertyName(PropName_pingstab);
		PingStabStatusDtoSerializeHandler(writer, value.PingStab);
		writer.WriteNumber(PropName_cpu_temp, value.CpuTemp);
		writer.WriteNumber(PropName_cpu_power, value.CpuPower);
		writer.WriteNumber(PropName_cpu_clock, value.CpuClock);
		writer.WriteNumber(PropName_cpu_age_ms, value.CpuAgeMs);
		string cpuTempSrc = value.CpuTempSrc;
		if (cpuTempSrc != null)
		{
			writer.WriteString(PropName_cpu_temp_src, cpuTempSrc);
		}
		string cpuPowerSrc = value.CpuPowerSrc;
		if (cpuPowerSrc != null)
		{
			writer.WriteString(PropName_cpu_power_src, cpuPowerSrc);
		}
		string cpuClockSrc = value.CpuClockSrc;
		if (cpuClockSrc != null)
		{
			writer.WriteString(PropName_cpu_clock_src, cpuClockSrc);
		}
		List<string> cpuSensors = value.CpuSensors;
		if (cpuSensors != null)
		{
			writer.WritePropertyName(PropName_cpu_sensors);
			ListStringSerializeHandler(writer, cpuSensors);
		}
		PartnerSensorSnapshot partnerSnapshot = value.PartnerSnapshot;
		if (partnerSnapshot != null)
		{
			writer.WritePropertyName(PropName_partner_snapshot);
			PartnerSensorSnapshotSerializeHandler(writer, partnerSnapshot);
		}
		writer.WriteNumber(PropName_gpu_power_pcm, value.GpuPowerPcm);
		writer.WriteNumber(PropName_gpu_hotspot_c, value.GpuHotspotC);
		writer.WriteNumber(PropName_power_min_pcm, value.PowerMinPcm);
		writer.WriteNumber(PropName_power_default_pcm, value.PowerDefaultPcm);
		writer.WriteNumber(PropName_power_max_pcm, value.PowerMaxPcm);
		writer.WriteBoolean(PropName_fps_alive, value.FpsAlive);
		writer.WriteNumber(PropName_fps_lines, value.FpsLines);
		writer.WritePropertyName(PropName_ram);
		RamReleaseDtoSerializeHandler(writer, value.Ram);
		writer.WritePropertyName(PropName_third_party);
		ListThirdPartyDtoSerializeHandler(writer, value.ThirdParty);
		writer.WritePropertyName(PropName_rgb_status);
		RgbStatusDtoSerializeHandler(writer, value.RgbStatus);
		writer.WritePropertyName(PropName_rgb_close);
		RgbCloseResultDtoSerializeHandler(writer, value.RgbClose);
		writer.WritePropertyName(PropName_rgb_lcd);
		RgbLcdDtoSerializeHandler(writer, value.RgbLcd);
		writer.WritePropertyName(PropName_rgb_tl_lcd);
		TlLcdDtoSerializeHandler(writer, value.TlLcd);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<HelperRuleDto> Create_HelperRuleDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HelperRuleDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<HelperRuleDto> objectInfo = new JsonObjectInfoValues<HelperRuleDto>
			{
				ObjectCreator = () => new HelperRuleDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => HelperRuleDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = HelperRuleDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] HelperRuleDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRuleDto),
			Converter = null,
			Getter = (object obj) => ((HelperRuleDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((HelperRuleDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HelperRuleDto),
			Converter = null,
			Getter = (object obj) => ((HelperRuleDto)obj).Path,
			Setter = (object obj, string? value) =>
			{
				((HelperRuleDto)obj).Path = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Path",
			JsonPropertyName = "path"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void HelperRuleDtoSerializeHandler(Utf8JsonWriter writer, HelperRuleDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_path, value.Path);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<HwOptAdvancedEngine.MsiBackupEntry> Create_MsiBackupEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<HwOptAdvancedEngine.MsiBackupEntry> jsonTypeInfo))
		{
			JsonObjectInfoValues<HwOptAdvancedEngine.MsiBackupEntry> objectInfo = new JsonObjectInfoValues<HwOptAdvancedEngine.MsiBackupEntry>
			{
				ObjectCreator = () => new HwOptAdvancedEngine.MsiBackupEntry(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => MsiBackupEntryPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = MsiBackupEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] MsiBackupEntryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HwOptAdvancedEngine.MsiBackupEntry),
			Converter = null,
			Getter = (object obj) => ((HwOptAdvancedEngine.MsiBackupEntry)obj).Path,
			Setter = (object obj, string? value) =>
			{
				((HwOptAdvancedEngine.MsiBackupEntry)obj).Path = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Path",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int?> propertyInfo2 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(HwOptAdvancedEngine.MsiBackupEntry),
			Converter = null,
			Getter = (object obj) => ((HwOptAdvancedEngine.MsiBackupEntry)obj).Prev,
			Setter = (object obj, int? value) =>
			{
				((HwOptAdvancedEngine.MsiBackupEntry)obj).Prev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Prev",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void MsiBackupEntrySerializeHandler(Utf8JsonWriter writer, HwOptAdvancedEngine.MsiBackupEntry? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_Path, value.Path);
		writer.WritePropertyName(PropName_Prev);
		JsonSerializer.Serialize(writer, value.Prev, NullableInt32);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<NetUsageAppDto> Create_NetUsageAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NetUsageAppDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<NetUsageAppDto> objectInfo = new JsonObjectInfoValues<NetUsageAppDto>
			{
				ObjectCreator = () => new NetUsageAppDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => NetUsageAppDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = NetUsageAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NetUsageAppDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Key,
			Setter = (object obj, string? value) =>
			{
				((NetUsageAppDto)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = "key"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((NetUsageAppDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Exe,
			Setter = (object obj, string? value) =>
			{
				((NetUsageAppDto)obj).Exe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Exe",
			JsonPropertyName = "exe"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Publisher,
			Setter = (object obj, string? value) =>
			{
				((NetUsageAppDto)obj).Publisher = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Publisher",
			JsonPropertyName = "publisher"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Up,
			Setter = (object obj, long value) =>
			{
				((NetUsageAppDto)obj).Up = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Up",
			JsonPropertyName = "up"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Down,
			Setter = (object obj, long value) =>
			{
				((NetUsageAppDto)obj).Down = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Down",
			JsonPropertyName = "down"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageAppDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageAppDto)obj).Via,
			Setter = (object obj, string? value) =>
			{
				((NetUsageAppDto)obj).Via = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Via",
			JsonPropertyName = "via"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		return array;
	}

	private void NetUsageAppDtoSerializeHandler(Utf8JsonWriter writer, NetUsageAppDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_key, value.Key);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_exe, value.Exe);
		writer.WriteString(PropName_publisher, value.Publisher);
		writer.WriteNumber(PropName_up, value.Up);
		writer.WriteNumber(PropName_down, value.Down);
		writer.WriteString(PropName_via, value.Via);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<NetUsageLiveDto> Create_NetUsageLiveDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NetUsageLiveDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<NetUsageLiveDto> objectInfo = new JsonObjectInfoValues<NetUsageLiveDto>
			{
				ObjectCreator = () => new NetUsageLiveDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => NetUsageLiveDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = NetUsageLiveDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NetUsageLiveDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[9];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Key,
			Setter = (object obj, string? value) =>
			{
				((NetUsageLiveDto)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = "key"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((NetUsageLiveDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Exe,
			Setter = (object obj, string? value) =>
			{
				((NetUsageLiveDto)obj).Exe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Exe",
			JsonPropertyName = "exe"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Via,
			Setter = (object obj, string? value) =>
			{
				((NetUsageLiveDto)obj).Via = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Via",
			JsonPropertyName = "via"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Up10,
			Setter = (object obj, long value) =>
			{
				((NetUsageLiveDto)obj).Up10 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Up10",
			JsonPropertyName = "up10"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Down10,
			Setter = (object obj, long value) =>
			{
				((NetUsageLiveDto)obj).Down10 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Down10",
			JsonPropertyName = "down10"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<long> propertyInfo7 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Up60,
			Setter = (object obj, long value) =>
			{
				((NetUsageLiveDto)obj).Up60 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Up60",
			JsonPropertyName = "up60"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<long> propertyInfo8 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Down60,
			Setter = (object obj, long value) =>
			{
				((NetUsageLiveDto)obj).Down60 = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Down60",
			JsonPropertyName = "down60"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<long[]> propertyInfo9 = new JsonPropertyInfoValues<long[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsageLiveDto),
			Converter = null,
			Getter = (object obj) => ((NetUsageLiveDto)obj).Spark,
			Setter = (object obj, long[]? value) =>
			{
				((NetUsageLiveDto)obj).Spark = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Spark",
			JsonPropertyName = "spark"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		return array;
	}

	private void NetUsageLiveDtoSerializeHandler(Utf8JsonWriter writer, NetUsageLiveDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_key, value.Key);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_exe, value.Exe);
		writer.WriteString(PropName_via, value.Via);
		writer.WriteNumber(PropName_up10, value.Up10);
		writer.WriteNumber(PropName_down10, value.Down10);
		writer.WriteNumber(PropName_up60, value.Up60);
		writer.WriteNumber(PropName_down60, value.Down60);
		writer.WritePropertyName(PropName_spark);
		Int64ArraySerializeHandler(writer, value.Spark);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<NetUsagePointDto> Create_NetUsagePointDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<NetUsagePointDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<NetUsagePointDto> objectInfo = new JsonObjectInfoValues<NetUsagePointDto>
			{
				ObjectCreator = () => new NetUsagePointDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => NetUsagePointDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = NetUsagePointDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] NetUsagePointDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsagePointDto),
			Converter = null,
			Getter = (object obj) => ((NetUsagePointDto)obj).Bucket,
			Setter = (object obj, long value) =>
			{
				((NetUsagePointDto)obj).Bucket = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bucket",
			JsonPropertyName = "b"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsagePointDto),
			Converter = null,
			Getter = (object obj) => ((NetUsagePointDto)obj).Up,
			Setter = (object obj, long value) =>
			{
				((NetUsagePointDto)obj).Up = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Up",
			JsonPropertyName = "up"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(NetUsagePointDto),
			Converter = null,
			Getter = (object obj) => ((NetUsagePointDto)obj).Down,
			Setter = (object obj, long value) =>
			{
				((NetUsagePointDto)obj).Down = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Down",
			JsonPropertyName = "down"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void NetUsagePointDtoSerializeHandler(Utf8JsonWriter writer, NetUsagePointDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_b, value.Bucket);
		writer.WriteNumber(PropName_up, value.Up);
		writer.WriteNumber(PropName_down, value.Down);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<PingStabHogDto> Create_PingStabHogDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PingStabHogDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PingStabHogDto> objectInfo = new JsonObjectInfoValues<PingStabHogDto>
			{
				ObjectCreator = () => new PingStabHogDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PingStabHogDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = PingStabHogDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PingStabHogDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((PingStabHogDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).Exe,
			Setter = (object obj, string? value) =>
			{
				((PingStabHogDto)obj).Exe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Exe",
			JsonPropertyName = "exe"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<double> propertyInfo3 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).DownMbps,
			Setter = (object obj, double value) =>
			{
				((PingStabHogDto)obj).DownMbps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DownMbps",
			JsonPropertyName = "down"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<double> propertyInfo4 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).UpMbps,
			Setter = (object obj, double value) =>
			{
				((PingStabHogDto)obj).UpMbps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpMbps",
			JsonPropertyName = "up"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((PingStabHogDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabHogDto),
			Converter = null,
			Getter = (object obj) => ((PingStabHogDto)obj).CapMbps,
			Setter = (object obj, double value) =>
			{
				((PingStabHogDto)obj).CapMbps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CapMbps",
			JsonPropertyName = "cap"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void PingStabHogDtoSerializeHandler(Utf8JsonWriter writer, PingStabHogDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_exe, value.Exe);
		writer.WriteNumber(PropName_down, value.DownMbps);
		writer.WriteNumber(PropName_up, value.UpMbps);
		writer.WriteString(PropName_state, value.State);
		writer.WriteNumber(PropName_cap, value.CapMbps);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<PingStabSessionAppDto> Create_PingStabSessionAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PingStabSessionAppDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PingStabSessionAppDto> objectInfo = new JsonObjectInfoValues<PingStabSessionAppDto>
			{
				ObjectCreator = () => new PingStabSessionAppDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PingStabSessionAppDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = PingStabSessionAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PingStabSessionAppDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionAppDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionAppDto)obj).Exe,
			Setter = (object obj, string? value) =>
			{
				((PingStabSessionAppDto)obj).Exe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Exe",
			JsonPropertyName = "exe"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionAppDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionAppDto)obj).UpBytes,
			Setter = (object obj, long value) =>
			{
				((PingStabSessionAppDto)obj).UpBytes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UpBytes",
			JsonPropertyName = "up_b"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionAppDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionAppDto)obj).DownBytes,
			Setter = (object obj, long value) =>
			{
				((PingStabSessionAppDto)obj).DownBytes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DownBytes",
			JsonPropertyName = "down_b"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void PingStabSessionAppDtoSerializeHandler(Utf8JsonWriter writer, PingStabSessionAppDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_exe, value.Exe);
		writer.WriteNumber(PropName_up_b, value.UpBytes);
		writer.WriteNumber(PropName_down_b, value.DownBytes);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<PingStabSessionDto> Create_PingStabSessionDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PingStabSessionDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PingStabSessionDto> objectInfo = new JsonObjectInfoValues<PingStabSessionDto>
			{
				ObjectCreator = () => new PingStabSessionDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PingStabSessionDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = PingStabSessionDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PingStabSessionDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionDto)obj).Game,
			Setter = (object obj, string? value) =>
			{
				((PingStabSessionDto)obj).Game = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Game",
			JsonPropertyName = "game"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionDto)obj).EndedTs,
			Setter = (object obj, long value) =>
			{
				((PingStabSessionDto)obj).EndedTs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EndedTs",
			JsonPropertyName = "ended_ts"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionDto)obj).DurationSec,
			Setter = (object obj, int value) =>
			{
				((PingStabSessionDto)obj).DurationSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DurationSec",
			JsonPropertyName = "dur_sec"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<PingStabSessionAppDto>> propertyInfo4 = new JsonPropertyInfoValues<List<PingStabSessionAppDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabSessionDto),
			Converter = null,
			Getter = (object obj) => ((PingStabSessionDto)obj).Apps,
			Setter = (object obj, List<PingStabSessionAppDto>? value) =>
			{
				((PingStabSessionDto)obj).Apps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Apps",
			JsonPropertyName = "apps"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void PingStabSessionDtoSerializeHandler(Utf8JsonWriter writer, PingStabSessionDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_game, value.Game);
		writer.WriteNumber(PropName_ended_ts, value.EndedTs);
		writer.WriteNumber(PropName_dur_sec, value.DurationSec);
		writer.WritePropertyName(PropName_apps);
		ListPingStabSessionAppDtoSerializeHandler(writer, value.Apps);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<PingStabStatusDto> Create_PingStabStatusDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PingStabStatusDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PingStabStatusDto> objectInfo = new JsonObjectInfoValues<PingStabStatusDto>
			{
				ObjectCreator = () => new PingStabStatusDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PingStabStatusDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = PingStabStatusDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PingStabStatusDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).Enabled,
			Setter = (object obj, bool value) =>
			{
				((PingStabStatusDto)obj).Enabled = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Enabled",
			JsonPropertyName = "enabled"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).Phase,
			Setter = (object obj, string? value) =>
			{
				((PingStabStatusDto)obj).Phase = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Phase",
			JsonPropertyName = "phase"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).Note,
			Setter = (object obj, string? value) =>
			{
				((PingStabStatusDto)obj).Note = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Note",
			JsonPropertyName = "note"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).Vpn,
			Setter = (object obj, bool value) =>
			{
				((PingStabStatusDto)obj).Vpn = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Vpn",
			JsonPropertyName = "vpn"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).GameActive,
			Setter = (object obj, bool value) =>
			{
				((PingStabStatusDto)obj).GameActive = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameActive",
			JsonPropertyName = "game_active"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).GameName,
			Setter = (object obj, string? value) =>
			{
				((PingStabStatusDto)obj).GameName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameName",
			JsonPropertyName = "game_name"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).GameExe,
			Setter = (object obj, string? value) =>
			{
				((PingStabStatusDto)obj).GameExe = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GameExe",
			JsonPropertyName = "game_exe"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).RttBaseMs,
			Setter = (object obj, int value) =>
			{
				((PingStabStatusDto)obj).RttBaseMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RttBaseMs",
			JsonPropertyName = "rtt_base_ms"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).RttNowMs,
			Setter = (object obj, int value) =>
			{
				((PingStabStatusDto)obj).RttNowMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RttNowMs",
			JsonPropertyName = "rtt_now_ms"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).AddedMs,
			Setter = (object obj, int value) =>
			{
				((PingStabStatusDto)obj).AddedMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AddedMs",
			JsonPropertyName = "added_ms"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<double> propertyInfo11 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).ManualUpMbps,
			Setter = (object obj, double value) =>
			{
				((PingStabStatusDto)obj).ManualUpMbps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ManualUpMbps",
			JsonPropertyName = "manual_up_mbps"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).ManualLocked,
			Setter = (object obj, int value) =>
			{
				((PingStabStatusDto)obj).ManualLocked = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ManualLocked",
			JsonPropertyName = "manual_locked"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).ProtectedSec,
			Setter = (object obj, int value) =>
			{
				((PingStabStatusDto)obj).ProtectedSec = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ProtectedSec",
			JsonPropertyName = "protected_sec"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<List<PingStabHogDto>> propertyInfo14 = new JsonPropertyInfoValues<List<PingStabHogDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).Hogs,
			Setter = (object obj, List<PingStabHogDto>? value) =>
			{
				((PingStabStatusDto)obj).Hogs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hogs",
			JsonPropertyName = "hogs"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<List<PingStabSessionDto>> propertyInfo15 = new JsonPropertyInfoValues<List<PingStabSessionDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PingStabStatusDto),
			Converter = null,
			Getter = (object obj) => ((PingStabStatusDto)obj).History,
			Setter = (object obj, List<PingStabSessionDto>? value) =>
			{
				((PingStabStatusDto)obj).History = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "History",
			JsonPropertyName = "history"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		return array;
	}

	private void PingStabStatusDtoSerializeHandler(Utf8JsonWriter writer, PingStabStatusDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBoolean(PropName_enabled, value.Enabled);
		writer.WriteString(PropName_phase, value.Phase);
		writer.WriteString(PropName_note, value.Note);
		writer.WriteBoolean(PropName_vpn, value.Vpn);
		writer.WriteBoolean(PropName_game_active, value.GameActive);
		writer.WriteString(PropName_game_name, value.GameName);
		writer.WriteString(PropName_game_exe, value.GameExe);
		writer.WriteNumber(PropName_rtt_base_ms, value.RttBaseMs);
		writer.WriteNumber(PropName_rtt_now_ms, value.RttNowMs);
		writer.WriteNumber(PropName_added_ms, value.AddedMs);
		writer.WriteNumber(PropName_manual_up_mbps, value.ManualUpMbps);
		writer.WriteNumber(PropName_manual_locked, value.ManualLocked);
		writer.WriteNumber(PropName_protected_sec, value.ProtectedSec);
		writer.WritePropertyName(PropName_hogs);
		ListPingStabHogDtoSerializeHandler(writer, value.Hogs);
		writer.WritePropertyName(PropName_history);
		ListPingStabSessionDtoSerializeHandler(writer, value.History);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<PowerInfoDto> Create_PowerInfoDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PowerInfoDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<PowerInfoDto> objectInfo = new JsonObjectInfoValues<PowerInfoDto>
			{
				ObjectCreator = () => new PowerInfoDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => PowerInfoDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = PowerInfoDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PowerInfoDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PowerInfoDto),
			Converter = null,
			Getter = (object obj) => ((PowerInfoDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((PowerInfoDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PowerInfoDto),
			Converter = null,
			Getter = (object obj) => ((PowerInfoDto)obj).Title,
			Setter = (object obj, string? value) =>
			{
				((PowerInfoDto)obj).Title = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Title",
			JsonPropertyName = "title"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PowerInfoDto),
			Converter = null,
			Getter = (object obj) => ((PowerInfoDto)obj).Detail,
			Setter = (object obj, string? value) =>
			{
				((PowerInfoDto)obj).Detail = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Detail",
			JsonPropertyName = "detail"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PowerInfoDto),
			Converter = null,
			Getter = (object obj) => ((PowerInfoDto)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				((PowerInfoDto)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "kind"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PowerInfoDto),
			Converter = null,
			Getter = (object obj) => ((PowerInfoDto)obj).On,
			Setter = (object obj, bool value) =>
			{
				((PowerInfoDto)obj).On = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "On",
			JsonPropertyName = "on"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void PowerInfoDtoSerializeHandler(Utf8JsonWriter writer, PowerInfoDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_title, value.Title);
		writer.WriteString(PropName_detail, value.Detail);
		writer.WriteString(PropName_kind, value.Kind);
		writer.WriteBoolean(PropName_on, value.On);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RamAppDto> Create_RamAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RamAppDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RamAppDto> objectInfo = new JsonObjectInfoValues<RamAppDto>
			{
				ObjectCreator = () => new RamAppDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RamAppDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RamAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RamAppDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamAppDto),
			Converter = null,
			Getter = (object obj) => ((RamAppDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RamAppDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamAppDto),
			Converter = null,
			Getter = (object obj) => ((RamAppDto)obj).Freed,
			Setter = (object obj, long value) =>
			{
				((RamAppDto)obj).Freed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Freed",
			JsonPropertyName = "freed"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void RamAppDtoSerializeHandler(Utf8JsonWriter writer, RamAppDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_name, value.Name);
		writer.WriteNumber(PropName_freed, value.Freed);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RamReleaseDto> Create_RamReleaseDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RamReleaseDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RamReleaseDto> objectInfo = new JsonObjectInfoValues<RamReleaseDto>
			{
				ObjectCreator = () => new RamReleaseDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RamReleaseDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RamReleaseDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RamReleaseDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[24];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Total,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).Total = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Total",
			JsonPropertyName = "total"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Before,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).Before = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Before",
			JsonPropertyName = "before"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).After,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).After = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "After",
			JsonPropertyName = "after"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).StandbyBefore,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).StandbyBefore = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StandbyBefore",
			JsonPropertyName = "standby_before"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).StandbyAfter,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).StandbyAfter = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StandbyAfter",
			JsonPropertyName = "standby_after"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).FreeBefore,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).FreeBefore = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FreeBefore",
			JsonPropertyName = "free_before"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<long> propertyInfo7 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).FreeAfter,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).FreeAfter = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FreeAfter",
			JsonPropertyName = "free_after"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Purged,
			Setter = (object obj, bool value) =>
			{
				((RamReleaseDto)obj).Purged = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Purged",
			JsonPropertyName = "purged"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Trimmed,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).Trimmed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Trimmed",
			JsonPropertyName = "trimmed"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Skipped,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).Skipped = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Skipped",
			JsonPropertyName = "skipped"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<int> propertyInfo11 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Failed,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).Failed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Failed",
			JsonPropertyName = "failed"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Ms,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).Ms = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ms",
			JsonPropertyName = "ms"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).SkippedExcluded,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).SkippedExcluded = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkippedExcluded",
			JsonPropertyName = "skipped_excluded"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).SkippedProtected,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).SkippedProtected = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkippedProtected",
			JsonPropertyName = "skipped_protected"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).SkippedSmall,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).SkippedSmall = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkippedSmall",
			JsonPropertyName = "skipped_small"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).SkippedActive,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).SkippedActive = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkippedActive",
			JsonPropertyName = "skipped_active"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).SkippedRegrow,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).SkippedRegrow = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkippedRegrow",
			JsonPropertyName = "skipped_regrow"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int> propertyInfo18 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Denied,
			Setter = (object obj, int value) =>
			{
				((RamReleaseDto)obj).Denied = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Denied",
			JsonPropertyName = "denied"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<bool> propertyInfo19 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Flushed,
			Setter = (object obj, bool value) =>
			{
				((RamReleaseDto)obj).Flushed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Flushed",
			JsonPropertyName = "flushed"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<long> propertyInfo20 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).ModifiedBefore,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).ModifiedBefore = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ModifiedBefore",
			JsonPropertyName = "modified_before"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<long> propertyInfo21 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).ModifiedAfter,
			Setter = (object obj, long value) =>
			{
				((RamReleaseDto)obj).ModifiedAfter = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ModifiedAfter",
			JsonPropertyName = "modified_after"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<string> propertyInfo22 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Note,
			Setter = (object obj, string? value) =>
			{
				((RamReleaseDto)obj).Note = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Note",
			JsonPropertyName = "note"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<string> propertyInfo23 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Nonce,
			Setter = (object obj, string? value) =>
			{
				((RamReleaseDto)obj).Nonce = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Nonce",
			JsonPropertyName = "nonce"
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<List<RamAppDto>> propertyInfo24 = new JsonPropertyInfoValues<List<RamAppDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RamReleaseDto),
			Converter = null,
			Getter = (object obj) => ((RamReleaseDto)obj).Apps,
			Setter = (object obj, List<RamAppDto>? value) =>
			{
				((RamReleaseDto)obj).Apps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Apps",
			JsonPropertyName = "apps"
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		return array;
	}

	private void RamReleaseDtoSerializeHandler(Utf8JsonWriter writer, RamReleaseDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_total, value.Total);
		writer.WriteNumber(PropName_before, value.Before);
		writer.WriteNumber(PropName_after, value.After);
		writer.WriteNumber(PropName_standby_before, value.StandbyBefore);
		writer.WriteNumber(PropName_standby_after, value.StandbyAfter);
		writer.WriteNumber(PropName_free_before, value.FreeBefore);
		writer.WriteNumber(PropName_free_after, value.FreeAfter);
		writer.WriteBoolean(PropName_purged, value.Purged);
		writer.WriteNumber(PropName_trimmed, value.Trimmed);
		writer.WriteNumber(PropName_skipped, value.Skipped);
		writer.WriteNumber(PropName_failed, value.Failed);
		writer.WriteNumber(PropName_ms, value.Ms);
		writer.WriteNumber(PropName_skipped_excluded, value.SkippedExcluded);
		writer.WriteNumber(PropName_skipped_protected, value.SkippedProtected);
		writer.WriteNumber(PropName_skipped_small, value.SkippedSmall);
		writer.WriteNumber(PropName_skipped_active, value.SkippedActive);
		writer.WriteNumber(PropName_skipped_regrow, value.SkippedRegrow);
		writer.WriteNumber(PropName_denied, value.Denied);
		writer.WriteBoolean(PropName_flushed, value.Flushed);
		writer.WriteNumber(PropName_modified_before, value.ModifiedBefore);
		writer.WriteNumber(PropName_modified_after, value.ModifiedAfter);
		writer.WriteString(PropName_note, value.Note);
		writer.WriteString(PropName_nonce, value.Nonce);
		writer.WritePropertyName(PropName_apps);
		ListRamAppDtoSerializeHandler(writer, value.Apps);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<ThirdPartyDto> Create_ThirdPartyDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ThirdPartyDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<ThirdPartyDto> objectInfo = new JsonObjectInfoValues<ThirdPartyDto>
			{
				ObjectCreator = () => new ThirdPartyDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => ThirdPartyDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = ThirdPartyDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ThirdPartyDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Key,
			Setter = (object obj, string? value) =>
			{
				((ThirdPartyDto)obj).Key = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Key",
			JsonPropertyName = "key"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((ThirdPartyDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Publisher,
			Setter = (object obj, string? value) =>
			{
				((ThirdPartyDto)obj).Publisher = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Publisher",
			JsonPropertyName = "publisher"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).RamBytes,
			Setter = (object obj, long value) =>
			{
				((ThirdPartyDto)obj).RamBytes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RamBytes",
			JsonPropertyName = "ram"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Running,
			Setter = (object obj, bool value) =>
			{
				((ThirdPartyDto)obj).Running = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Running",
			JsonPropertyName = "running"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Risk,
			Setter = (object obj, string? value) =>
			{
				((ThirdPartyDto)obj).Risk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Risk",
			JsonPropertyName = "risk"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ThirdPartyDto),
			Converter = null,
			Getter = (object obj) => ((ThirdPartyDto)obj).Why,
			Setter = (object obj, string? value) =>
			{
				((ThirdPartyDto)obj).Why = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Why",
			JsonPropertyName = "why"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		return array;
	}

	private void ThirdPartyDtoSerializeHandler(Utf8JsonWriter writer, ThirdPartyDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_key, value.Key);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_publisher, value.Publisher);
		writer.WriteNumber(PropName_ram, value.RamBytes);
		writer.WriteBoolean(PropName_running, value.Running);
		writer.WriteString(PropName_risk, value.Risk);
		writer.WriteString(PropName_why, value.Why);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbArgbHeaderDto> Create_RgbArgbHeaderDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbArgbHeaderDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbArgbHeaderDto> objectInfo = new JsonObjectInfoValues<RgbArgbHeaderDto>
			{
				ObjectCreator = () => new RgbArgbHeaderDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbArgbHeaderDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbArgbHeaderDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbArgbHeaderDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbHeaderDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbHeaderDto)obj).H,
			Setter = (object obj, int value) =>
			{
				((RgbArgbHeaderDto)obj).H = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "H",
			JsonPropertyName = "h"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbHeaderDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbHeaderDto)obj).Leds,
			Setter = (object obj, int value) =>
			{
				((RgbArgbHeaderDto)obj).Leds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Leds",
			JsonPropertyName = "leds"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbHeaderDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbHeaderDto)obj).Max,
			Setter = (object obj, int value) =>
			{
				((RgbArgbHeaderDto)obj).Max = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Max",
			JsonPropertyName = "max"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbHeaderDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbHeaderDto)obj).SegmentsSupported,
			Setter = (object obj, bool value) =>
			{
				((RgbArgbHeaderDto)obj).SegmentsSupported = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SegmentsSupported",
			JsonPropertyName = "segments_supported"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void RgbArgbHeaderDtoSerializeHandler(Utf8JsonWriter writer, RgbArgbHeaderDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_h, value.H);
		writer.WriteNumber(PropName_leds, value.Leds);
		writer.WriteNumber(PropName_max, value.Max);
		bool segmentsSupported = value.SegmentsSupported;
		if (!EqualityComparer<bool>.Default.Equals(x: false, segmentsSupported))
		{
			writer.WriteBoolean(PropName_segments_supported, segmentsSupported);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbArgbSegmentDto> Create_RgbArgbSegmentDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbArgbSegmentDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbArgbSegmentDto> objectInfo = new JsonObjectInfoValues<RgbArgbSegmentDto>
			{
				ObjectCreator = () => new RgbArgbSegmentDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbArgbSegmentDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbArgbSegmentDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbArgbSegmentDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbSegmentDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbSegmentDto)obj).Offset,
			Setter = (object obj, int value) =>
			{
				((RgbArgbSegmentDto)obj).Offset = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Offset",
			JsonPropertyName = "offset"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbSegmentDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbSegmentDto)obj).Count,
			Setter = (object obj, int value) =>
			{
				((RgbArgbSegmentDto)obj).Count = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = "count"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbSegmentDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbSegmentDto)obj).Order,
			Setter = (object obj, int value) =>
			{
				((RgbArgbSegmentDto)obj).Order = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Order",
			JsonPropertyName = "order"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbArgbSegmentDto),
			Converter = null,
			Getter = (object obj) => ((RgbArgbSegmentDto)obj).Reverse,
			Setter = (object obj, bool value) =>
			{
				((RgbArgbSegmentDto)obj).Reverse = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reverse",
			JsonPropertyName = "reverse"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void RgbArgbSegmentDtoSerializeHandler(Utf8JsonWriter writer, RgbArgbSegmentDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_offset, value.Offset);
		writer.WriteNumber(PropName_count, value.Count);
		writer.WriteNumber(PropName_order, value.Order);
		writer.WriteBoolean(PropName_reverse, value.Reverse);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbCloseResultDto> Create_RgbCloseResultDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbCloseResultDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbCloseResultDto> objectInfo = new JsonObjectInfoValues<RgbCloseResultDto>
			{
				ObjectCreator = () => new RgbCloseResultDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbCloseResultDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbCloseResultDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbCloseResultDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<List<string>> propertyInfo = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbCloseResultDto),
			Converter = null,
			Getter = (object obj) => ((RgbCloseResultDto)obj).Found,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbCloseResultDto)obj).Found = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Found",
			JsonPropertyName = "found"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<List<string>> propertyInfo2 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbCloseResultDto),
			Converter = null,
			Getter = (object obj) => ((RgbCloseResultDto)obj).Stopped,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbCloseResultDto)obj).Stopped = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Stopped",
			JsonPropertyName = "stopped"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<string>> propertyInfo3 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbCloseResultDto),
			Converter = null,
			Getter = (object obj) => ((RgbCloseResultDto)obj).Terminated,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbCloseResultDto)obj).Terminated = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Terminated",
			JsonPropertyName = "terminated"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbCloseResultDto),
			Converter = null,
			Getter = (object obj) => ((RgbCloseResultDto)obj).CameBack,
			Setter = (object obj, bool value) =>
			{
				((RgbCloseResultDto)obj).CameBack = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CameBack",
			JsonPropertyName = "came_back"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbCloseResultDto),
			Converter = null,
			Getter = (object obj) => ((RgbCloseResultDto)obj).Refused,
			Setter = (object obj, string? value) =>
			{
				((RgbCloseResultDto)obj).Refused = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Refused",
			JsonPropertyName = "refused"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RgbCloseResultDtoSerializeHandler(Utf8JsonWriter writer, RgbCloseResultDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_found);
		ListStringSerializeHandler(writer, value.Found);
		writer.WritePropertyName(PropName_stopped);
		ListStringSerializeHandler(writer, value.Stopped);
		writer.WritePropertyName(PropName_terminated);
		ListStringSerializeHandler(writer, value.Terminated);
		writer.WriteBoolean(PropName_came_back, value.CameBack);
		string refused = value.Refused;
		if (refused != null)
		{
			writer.WriteString(PropName_refused, refused);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbConflictDto> Create_RgbConflictDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbConflictDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbConflictDto> objectInfo = new JsonObjectInfoValues<RgbConflictDto>
			{
				ObjectCreator = () => new RgbConflictDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbConflictDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbConflictDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbConflictDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbConflictDto),
			Converter = null,
			Getter = (object obj) => ((RgbConflictDto)obj).Src,
			Setter = (object obj, string? value) =>
			{
				((RgbConflictDto)obj).Src = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Src",
			JsonPropertyName = "src"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbConflictDto),
			Converter = null,
			Getter = (object obj) => ((RgbConflictDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RgbConflictDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbConflictDto),
			Converter = null,
			Getter = (object obj) => ((RgbConflictDto)obj).CloseId,
			Setter = (object obj, int value) =>
			{
				((RgbConflictDto)obj).CloseId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CloseId",
			JsonPropertyName = "close_id"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbConflictDto),
			Converter = null,
			Getter = (object obj) => ((RgbConflictDto)obj).Devices,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbConflictDto)obj).Devices = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Devices",
			JsonPropertyName = "devices"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void RgbConflictDtoSerializeHandler(Utf8JsonWriter writer, RgbConflictDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_src, value.Src);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteNumber(PropName_close_id, value.CloseId);
		writer.WritePropertyName(PropName_devices);
		ListStringSerializeHandler(writer, value.Devices);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbDeviceDto> Create_RgbDeviceDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbDeviceDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbDeviceDto> objectInfo = new JsonObjectInfoValues<RgbDeviceDto>
			{
				ObjectCreator = () => new RgbDeviceDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbDeviceDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbDeviceDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbDeviceDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[13];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Family,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).Family = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Family",
			JsonPropertyName = "family"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Brand,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).Brand = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brand",
			JsonPropertyName = "brand"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<List<string>> propertyInfo5 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Groups,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbDeviceDto)obj).Groups = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Groups",
			JsonPropertyName = "groups"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Reason,
			Setter = (object obj, string? value) =>
			{
				((RgbDeviceDto)obj).Reason = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Reason",
			JsonPropertyName = "reason"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<List<RgbArgbHeaderDto>> propertyInfo8 = new JsonPropertyInfoValues<List<RgbArgbHeaderDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).ArgbHeaders,
			Setter = (object obj, List<RgbArgbHeaderDto>? value) =>
			{
				((RgbDeviceDto)obj).ArgbHeaders = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ArgbHeaders",
			JsonPropertyName = "argb_headers"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<RgbFanDto> propertyInfo9 = new JsonPropertyInfoValues<RgbFanDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).Fans,
			Setter = (object obj, RgbFanDto? value) =>
			{
				((RgbDeviceDto)obj).Fans = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fans",
			JsonPropertyName = "fans"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<List<string>> propertyInfo10 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).ZoneKeys,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbDeviceDto)obj).ZoneKeys = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ZoneKeys",
			JsonPropertyName = "zone_keys"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo11 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).ZoneGroups,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((RgbDeviceDto)obj).ZoneGroups = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ZoneGroups",
			JsonPropertyName = "zone_groups"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<bool> propertyInfo12 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).NativeMeteor,
			Setter = (object obj, bool value) =>
			{
				((RgbDeviceDto)obj).NativeMeteor = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NativeMeteor",
			JsonPropertyName = "native_meteor"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbDeviceDto)obj).NativeWave,
			Setter = (object obj, bool value) =>
			{
				((RgbDeviceDto)obj).NativeWave = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NativeWave",
			JsonPropertyName = "native_wave"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		return array;
	}

	private void RgbDeviceDtoSerializeHandler(Utf8JsonWriter writer, RgbDeviceDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_family, value.Family);
		writer.WriteString(PropName_brand, value.Brand);
		writer.WriteString(PropName_name, value.Name);
		writer.WritePropertyName(PropName_groups);
		ListStringSerializeHandler(writer, value.Groups);
		writer.WriteString(PropName_state, value.State);
		writer.WriteString(PropName_reason, value.Reason);
		List<RgbArgbHeaderDto> argbHeaders = value.ArgbHeaders;
		if (argbHeaders != null)
		{
			writer.WritePropertyName(PropName_argb_headers);
			ListRgbArgbHeaderDtoSerializeHandler(writer, argbHeaders);
		}
		RgbFanDto fans = value.Fans;
		if (fans != null)
		{
			writer.WritePropertyName(PropName_fans);
			RgbFanDtoSerializeHandler(writer, fans);
		}
		List<string> zoneKeys = value.ZoneKeys;
		if (zoneKeys != null)
		{
			writer.WritePropertyName(PropName_zone_keys);
			ListStringSerializeHandler(writer, zoneKeys);
		}
		Dictionary<string, string> zoneGroups = value.ZoneGroups;
		if (zoneGroups != null)
		{
			writer.WritePropertyName(PropName_zone_groups);
			DictionaryStringStringSerializeHandler(writer, zoneGroups);
		}
		bool nativeMeteor = value.NativeMeteor;
		if (!EqualityComparer<bool>.Default.Equals(x: false, nativeMeteor))
		{
			writer.WriteBoolean(PropName_native_meteor, nativeMeteor);
		}
		bool nativeWave = value.NativeWave;
		if (!EqualityComparer<bool>.Default.Equals(x: false, nativeWave))
		{
			writer.WriteBoolean(PropName_native_wave, nativeWave);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbFanDto> Create_RgbFanDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbFanDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbFanDto> objectInfo = new JsonObjectInfoValues<RgbFanDto>
			{
				ObjectCreator = () => new RgbFanDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbFanDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbFanDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbFanDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbFanDto),
			Converter = null,
			Getter = (object obj) => ((RgbFanDto)obj).Brand,
			Setter = (object obj, string? value) =>
			{
				((RgbFanDto)obj).Brand = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brand",
			JsonPropertyName = "brand"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbFanDto),
			Converter = null,
			Getter = (object obj) => ((RgbFanDto)obj).Fans,
			Setter = (object obj, int value) =>
			{
				((RgbFanDto)obj).Fans = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fans",
			JsonPropertyName = "fans"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbFanDto),
			Converter = null,
			Getter = (object obj) => ((RgbFanDto)obj).Groups,
			Setter = (object obj, int value) =>
			{
				((RgbFanDto)obj).Groups = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Groups",
			JsonPropertyName = "groups"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void RgbFanDtoSerializeHandler(Utf8JsonWriter writer, RgbFanDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_brand, value.Brand);
		writer.WriteNumber(PropName_fans, value.Fans);
		writer.WriteNumber(PropName_groups, value.Groups);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbGroupDto> Create_RgbGroupDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbGroupDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbGroupDto> objectInfo = new JsonObjectInfoValues<RgbGroupDto>
			{
				ObjectCreator = () => new RgbGroupDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbGroupDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbGroupDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbGroupDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Count,
			Setter = (object obj, int value) =>
			{
				((RgbGroupDto)obj).Count = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Count",
			JsonPropertyName = "count"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "kind"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Anim,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).Anim = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Anim",
			JsonPropertyName = "anim"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Fps,
			Setter = (object obj, int value) =>
			{
				((RgbGroupDto)obj).Fps = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fps",
			JsonPropertyName = "fps"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).Leds,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).Leds = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Leds",
			JsonPropertyName = "leds"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbGroupDto),
			Converter = null,
			Getter = (object obj) => ((RgbGroupDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((RgbGroupDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void RgbGroupDtoSerializeHandler(Utf8JsonWriter writer, RgbGroupDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteNumber(PropName_count, value.Count);
		writer.WriteString(PropName_kind, value.Kind);
		writer.WriteString(PropName_anim, value.Anim);
		writer.WriteNumber(PropName_fps, value.Fps);
		writer.WriteString(PropName_leds, value.Leds);
		writer.WriteString(PropName_state, value.State);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLastCloseDto> Create_RgbLastCloseDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLastCloseDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLastCloseDto> objectInfo = new JsonObjectInfoValues<RgbLastCloseDto>
			{
				ObjectCreator = () => new RgbLastCloseDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLastCloseDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLastCloseDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLastCloseDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLastCloseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLastCloseDto)obj).Seq,
			Setter = (object obj, long value) =>
			{
				((RgbLastCloseDto)obj).Seq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seq",
			JsonPropertyName = "seq"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLastCloseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLastCloseDto)obj).Id,
			Setter = (object obj, int value) =>
			{
				((RgbLastCloseDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLastCloseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLastCloseDto)obj).Done,
			Setter = (object obj, bool value) =>
			{
				((RgbLastCloseDto)obj).Done = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Done",
			JsonPropertyName = "done"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLastCloseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLastCloseDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((RgbLastCloseDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<RgbCloseResultDto> propertyInfo5 = new JsonPropertyInfoValues<RgbCloseResultDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLastCloseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLastCloseDto)obj).Result,
			Setter = (object obj, RgbCloseResultDto? value) =>
			{
				((RgbLastCloseDto)obj).Result = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Result",
			JsonPropertyName = "result"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RgbLastCloseDtoSerializeHandler(Utf8JsonWriter writer, RgbLastCloseDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_seq, value.Seq);
		writer.WriteNumber(PropName_id, value.Id);
		writer.WriteBoolean(PropName_done, value.Done);
		writer.WriteString(PropName_error, value.Error);
		writer.WritePropertyName(PropName_result);
		RgbCloseResultDtoSerializeHandler(writer, value.Result);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLcdDcDto> Create_RgbLcdDcDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLcdDcDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLcdDcDto> objectInfo = new JsonObjectInfoValues<RgbLcdDcDto>
			{
				ObjectCreator = () => new RgbLcdDcDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLcdDcDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLcdDcDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLcdDcDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDcDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDcDto)obj).Mode,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDcDto)obj).Mode = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Mode",
			JsonPropertyName = "mode"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<float> propertyInfo2 = new JsonPropertyInfoValues<float>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDcDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDcDto)obj).Temp,
			Setter = (object obj, float value) =>
			{
				((RgbLcdDcDto)obj).Temp = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Temp",
			JsonPropertyName = "temp"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDcDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDcDto)obj).Usage,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDcDto)obj).Usage = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Usage",
			JsonPropertyName = "usage"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDcDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDcDto)obj).Power,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDcDto)obj).Power = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Power",
			JsonPropertyName = "power"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDcDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDcDto)obj).Freq,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDcDto)obj).Freq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Freq",
			JsonPropertyName = "freq"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RgbLcdDcDtoSerializeHandler(Utf8JsonWriter writer, RgbLcdDcDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_mode, value.Mode);
		writer.WriteNumber(PropName_temp, value.Temp);
		writer.WriteNumber(PropName_usage, value.Usage);
		writer.WriteNumber(PropName_power, value.Power);
		writer.WriteNumber(PropName_freq, value.Freq);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLcdDto> Create_RgbLcdDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLcdDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLcdDto> objectInfo = new JsonObjectInfoValues<RgbLcdDto>
			{
				ObjectCreator = () => new RgbLcdDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLcdDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLcdDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLcdDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[35];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).TargetKey,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).TargetKey = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TargetKey",
			JsonPropertyName = "target_key"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).ServiceState,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).ServiceState = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ServiceState",
			JsonPropertyName = "service_state"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).RecoveryError,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).RecoveryError = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RecoveryError",
			JsonPropertyName = "recovery_error"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).PendingRecovery,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdDto)obj).PendingRecovery = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PendingRecovery",
			JsonPropertyName = "pending_recovery"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Streaming,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdDto)obj).Streaming = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Streaming",
			JsonPropertyName = "streaming"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string[]> propertyInfo6 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Media,
			Setter = (object obj, string[]? value) =>
			{
				((RgbLcdDto)obj).Media = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Media",
			JsonPropertyName = "media"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Width,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Width = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Width",
			JsonPropertyName = "width"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Height,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Height = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Height",
			JsonPropertyName = "height"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Rotation,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Rotation = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rotation",
			JsonPropertyName = "rotation"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).StorageMapKnown,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdDto)obj).StorageMapKnown = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StorageMapKnown",
			JsonPropertyName = "storage_map_known"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Why,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Why = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Why",
			JsonPropertyName = "why"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<int> propertyInfo13 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).TotalKb,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).TotalKb = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TotalKb",
			JsonPropertyName = "total_kb"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<int> propertyInfo14 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).FreeKb,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).FreeKb = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FreeKb",
			JsonPropertyName = "free_kb"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<int> propertyInfo15 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Jpg,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Jpg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Jpg",
			JsonPropertyName = "jpg"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<int> propertyInfo16 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Gif,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Gif = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Gif",
			JsonPropertyName = "gif"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Backlight,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Backlight = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Backlight",
			JsonPropertyName = "backlight"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<bool> propertyInfo18 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).NativePower,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdDto)obj).NativePower = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "NativePower",
			JsonPropertyName = "native_power"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<long?> propertyInfo19 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).ControlEpoch,
			Setter = (object obj, long? value) =>
			{
				((RgbLcdDto)obj).ControlEpoch = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControlEpoch",
			JsonPropertyName = "control_epoch"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<string> propertyInfo20 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).ControlInstance,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).ControlInstance = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControlInstance",
			JsonPropertyName = "control_instance"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<int> propertyInfo21 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).StandbyBacklight,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).StandbyBacklight = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StandbyBacklight",
			JsonPropertyName = "standby_backlight"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<int> propertyInfo22 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Staged,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Staged = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Staged",
			JsonPropertyName = "staged"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<RgbLcdJobDto> propertyInfo23 = new JsonPropertyInfoValues<RgbLcdJobDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Job,
			Setter = (object obj, RgbLcdJobDto? value) =>
			{
				((RgbLcdDto)obj).Job = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Job",
			JsonPropertyName = "job"
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<string> propertyInfo24 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Model,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Model = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Model",
			JsonPropertyName = "model"
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<int> propertyInfo25 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Gen,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Gen = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Gen",
			JsonPropertyName = "gen"
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		JsonPropertyInfoValues<int> propertyInfo26 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).SysMax,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).SysMax = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SysMax",
			JsonPropertyName = "sys_max"
		};
		array[25] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo26);
		JsonPropertyInfoValues<string> propertyInfo27 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Sys,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Sys = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sys",
			JsonPropertyName = "sys"
		};
		array[26] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo27);
		JsonPropertyInfoValues<string> propertyInfo28 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Kind = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "kind"
		};
		array[27] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo28);
		JsonPropertyInfoValues<string> propertyInfo29 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Family,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Family = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Family",
			JsonPropertyName = "family"
		};
		array[28] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo29);
		JsonPropertyInfoValues<string> propertyInfo30 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Fw,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Fw = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fw",
			JsonPropertyName = "fw"
		};
		array[29] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo30);
		JsonPropertyInfoValues<string> propertyInfo31 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Content,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdDto)obj).Content = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Content",
			JsonPropertyName = "content"
		};
		array[30] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo31);
		JsonPropertyInfoValues<bool> propertyInfo32 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Foreign,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdDto)obj).Foreign = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Foreign",
			JsonPropertyName = "foreign"
		};
		array[31] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo32);
		JsonPropertyInfoValues<int> propertyInfo33 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).Coolant,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).Coolant = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Coolant",
			JsonPropertyName = "coolant"
		};
		array[32] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo33);
		JsonPropertyInfoValues<int> propertyInfo34 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).PumpRpm,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).PumpRpm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PumpRpm",
			JsonPropertyName = "pump_rpm"
		};
		array[33] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo34);
		JsonPropertyInfoValues<int> propertyInfo35 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdDto)obj).FanRpm,
			Setter = (object obj, int value) =>
			{
				((RgbLcdDto)obj).FanRpm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FanRpm",
			JsonPropertyName = "fan_rpm"
		};
		array[34] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo35);
		return array;
	}

	private void RgbLcdDtoSerializeHandler(Utf8JsonWriter writer, RgbLcdDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_target_key, value.TargetKey);
		writer.WriteString(PropName_service_state, value.ServiceState);
		writer.WriteString(PropName_recovery_error, value.RecoveryError);
		writer.WriteBoolean(PropName_pending_recovery, value.PendingRecovery);
		writer.WriteBoolean(PropName_streaming, value.Streaming);
		writer.WritePropertyName(PropName_media);
		StringArraySerializeHandler(writer, value.Media);
		writer.WriteNumber(PropName_width, value.Width);
		writer.WriteNumber(PropName_height, value.Height);
		writer.WriteNumber(PropName_rotation, value.Rotation);
		writer.WriteBoolean(PropName_storage_map_known, value.StorageMapKnown);
		writer.WriteString(PropName_state, value.State);
		string why = value.Why;
		if (why != null)
		{
			writer.WriteString(PropName_why, why);
		}
		writer.WriteNumber(PropName_total_kb, value.TotalKb);
		writer.WriteNumber(PropName_free_kb, value.FreeKb);
		writer.WriteNumber(PropName_jpg, value.Jpg);
		writer.WriteNumber(PropName_gif, value.Gif);
		writer.WriteNumber(PropName_backlight, value.Backlight);
		writer.WriteBoolean(PropName_native_power, value.NativePower);
		writer.WritePropertyName(PropName_control_epoch);
		JsonSerializer.Serialize(writer, value.ControlEpoch, NullableInt64);
		writer.WriteString(PropName_control_instance, value.ControlInstance);
		writer.WriteNumber(PropName_standby_backlight, value.StandbyBacklight);
		writer.WriteNumber(PropName_staged, value.Staged);
		RgbLcdJobDto job = value.Job;
		if (job != null)
		{
			writer.WritePropertyName(PropName_job);
			RgbLcdJobDtoSerializeHandler(writer, job);
		}
		string model = value.Model;
		if (model != null)
		{
			writer.WriteString(PropName_model, model);
		}
		writer.WriteNumber(PropName_gen, value.Gen);
		writer.WriteNumber(PropName_sys_max, value.SysMax);
		string sys = value.Sys;
		if (sys != null)
		{
			writer.WriteString(PropName_sys, sys);
		}
		string kind = value.Kind;
		if (kind != null)
		{
			writer.WriteString(PropName_kind, kind);
		}
		string family = value.Family;
		if (family != null)
		{
			writer.WriteString(PropName_family, family);
		}
		string fw = value.Fw;
		if (fw != null)
		{
			writer.WriteString(PropName_fw, fw);
		}
		string content = value.Content;
		if (content != null)
		{
			writer.WriteString(PropName_content, content);
		}
		writer.WriteBoolean(PropName_foreign, value.Foreign);
		writer.WriteNumber(PropName_coolant, value.Coolant);
		writer.WriteNumber(PropName_pump_rpm, value.PumpRpm);
		writer.WriteNumber(PropName_fan_rpm, value.FanRpm);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLcdJobDto> Create_RgbLcdJobDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLcdJobDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLcdJobDto> objectInfo = new JsonObjectInfoValues<RgbLcdJobDto>
			{
				ObjectCreator = () => new RgbLcdJobDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLcdJobDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLcdJobDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLcdJobDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[8];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Act,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdJobDto)obj).Act = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Act",
			JsonPropertyName = "act"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Running,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdJobDto)obj).Running = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Running",
			JsonPropertyName = "running"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Ok,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdJobDto)obj).Ok = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ok",
			JsonPropertyName = "ok"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Err,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdJobDto)obj).Err = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Err",
			JsonPropertyName = "err"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Pct,
			Setter = (object obj, int value) =>
			{
				((RgbLcdJobDto)obj).Pct = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pct",
			JsonPropertyName = "pct"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Type,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdJobDto)obj).Type = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = "type"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Slot,
			Setter = (object obj, int value) =>
			{
				((RgbLcdJobDto)obj).Slot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slot",
			JsonPropertyName = "slot"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdJobDto)obj).Id,
			Setter = (object obj, int value) =>
			{
				((RgbLcdJobDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		return array;
	}

	private void RgbLcdJobDtoSerializeHandler(Utf8JsonWriter writer, RgbLcdJobDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_act, value.Act);
		writer.WriteBoolean(PropName_running, value.Running);
		writer.WriteBoolean(PropName_ok, value.Ok);
		string err = value.Err;
		if (err != null)
		{
			writer.WriteString(PropName_err, err);
		}
		writer.WriteNumber(PropName_pct, value.Pct);
		string type = value.Type;
		if (type != null)
		{
			writer.WriteString(PropName_type, type);
		}
		writer.WriteNumber(PropName_slot, value.Slot);
		writer.WriteNumber(PropName_id, value.Id);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLcdRequestDto> Create_RgbLcdRequestDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLcdRequestDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLcdRequestDto> objectInfo = new JsonObjectInfoValues<RgbLcdRequestDto>
			{
				ObjectCreator = () => new RgbLcdRequestDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLcdRequestDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLcdRequestDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLcdRequestDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[14];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).TemporaryServiceConsent,
			Setter = (object obj, bool value) =>
			{
				((RgbLcdRequestDto)obj).TemporaryServiceConsent = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "TemporaryServiceConsent",
			JsonPropertyName = "temporary_service_consent"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).ExpectedFamily,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdRequestDto)obj).ExpectedFamily = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExpectedFamily",
			JsonPropertyName = "expected_family"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).ExpectedTarget,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdRequestDto)obj).ExpectedTarget = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExpectedTarget",
			JsonPropertyName = "expected_target"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<long?> propertyInfo4 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).ExpectedControlEpoch,
			Setter = (object obj, long? value) =>
			{
				((RgbLcdRequestDto)obj).ExpectedControlEpoch = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExpectedControlEpoch",
			JsonPropertyName = "expected_control_epoch"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).ExpectedControlInstance,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdRequestDto)obj).ExpectedControlInstance = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ExpectedControlInstance",
			JsonPropertyName = "expected_control_instance"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Act,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdRequestDto)obj).Act = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Act",
			JsonPropertyName = "act"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Type,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdRequestDto)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = "type"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Slot,
			Setter = (object obj, int value) =>
			{
				((RgbLcdRequestDto)obj).Slot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slot",
			JsonPropertyName = "slot"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Size,
			Setter = (object obj, int value) =>
			{
				((RgbLcdRequestDto)obj).Size = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Size",
			JsonPropertyName = "size"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int> propertyInfo10 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Seq,
			Setter = (object obj, int value) =>
			{
				((RgbLcdRequestDto)obj).Seq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seq",
			JsonPropertyName = "seq"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<byte[]> propertyInfo11 = new JsonPropertyInfoValues<byte[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Data,
			Setter = (object obj, byte[]? value) =>
			{
				((RgbLcdRequestDto)obj).Data = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Data",
			JsonPropertyName = "data"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Value,
			Setter = (object obj, int value) =>
			{
				((RgbLcdRequestDto)obj).Value = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = "value"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<List<RgbLcdSysItemDto>> propertyInfo13 = new JsonPropertyInfoValues<List<RgbLcdSysItemDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Items,
			Setter = (object obj, List<RgbLcdSysItemDto>? value) =>
			{
				((RgbLcdRequestDto)obj).Items = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Items",
			JsonPropertyName = "items"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<RgbLcdDcDto> propertyInfo14 = new JsonPropertyInfoValues<RgbLcdDcDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdRequestDto)obj).Dc,
			Setter = (object obj, RgbLcdDcDto? value) =>
			{
				((RgbLcdRequestDto)obj).Dc = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Dc",
			JsonPropertyName = "dc"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		return array;
	}

	private void RgbLcdRequestDtoSerializeHandler(Utf8JsonWriter writer, RgbLcdRequestDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBoolean(PropName_temporary_service_consent, value.TemporaryServiceConsent);
		string expectedFamily = value.ExpectedFamily;
		if (expectedFamily != null)
		{
			writer.WriteString(PropName_expected_family, expectedFamily);
		}
		string expectedTarget = value.ExpectedTarget;
		if (expectedTarget != null)
		{
			writer.WriteString(PropName_expected_target, expectedTarget);
		}
		long? expectedControlEpoch = value.ExpectedControlEpoch;
		if (expectedControlEpoch.HasValue)
		{
			writer.WritePropertyName(PropName_expected_control_epoch);
			JsonSerializer.Serialize(writer, expectedControlEpoch, NullableInt64);
		}
		string expectedControlInstance = value.ExpectedControlInstance;
		if (expectedControlInstance != null)
		{
			writer.WriteString(PropName_expected_control_instance, expectedControlInstance);
		}
		writer.WriteString(PropName_act, value.Act);
		writer.WriteString(PropName_type, value.Type);
		writer.WriteNumber(PropName_slot, value.Slot);
		writer.WriteNumber(PropName_size, value.Size);
		writer.WriteNumber(PropName_seq, value.Seq);
		byte[] data = value.Data;
		if (data != null)
		{
			writer.WriteBase64String(PropName_data, data);
		}
		writer.WriteNumber(PropName_value, value.Value);
		List<RgbLcdSysItemDto> items = value.Items;
		if (items != null)
		{
			writer.WritePropertyName(PropName_items);
			ListRgbLcdSysItemDtoSerializeHandler(writer, items);
		}
		RgbLcdDcDto dc = value.Dc;
		if (dc != null)
		{
			writer.WritePropertyName(PropName_dc);
			RgbLcdDcDtoSerializeHandler(writer, dc);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLcdSysItemDto> Create_RgbLcdSysItemDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLcdSysItemDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLcdSysItemDto> objectInfo = new JsonObjectInfoValues<RgbLcdSysItemDto>
			{
				ObjectCreator = () => new RgbLcdSysItemDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLcdSysItemDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLcdSysItemDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLcdSysItemDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdSysItemDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdSysItemDto)obj).Label,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdSysItemDto)obj).Label = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Label",
			JsonPropertyName = "label"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLcdSysItemDto),
			Converter = null,
			Getter = (object obj) => ((RgbLcdSysItemDto)obj).Value,
			Setter = (object obj, string? value) =>
			{
				((RgbLcdSysItemDto)obj).Value = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = "value"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void RgbLcdSysItemDtoSerializeHandler(Utf8JsonWriter writer, RgbLcdSysItemDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_label, value.Label);
		writer.WriteString(PropName_value, value.Value);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLeaseDto> Create_RgbLeaseDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLeaseDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLeaseDto> objectInfo = new JsonObjectInfoValues<RgbLeaseDto>
			{
				ObjectCreator = () => new RgbLeaseDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLeaseDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLeaseDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLeaseDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<bool> propertyInfo = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLeaseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLeaseDto)obj).Game,
			Setter = (object obj, bool value) =>
			{
				((RgbLeaseDto)obj).Game = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Game",
			JsonPropertyName = "game"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLeaseDto),
			Converter = null,
			Getter = (object obj) => ((RgbLeaseDto)obj).GpuBusy,
			Setter = (object obj, bool value) =>
			{
				((RgbLeaseDto)obj).GpuBusy = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GpuBusy",
			JsonPropertyName = "gpu_busy"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		return array;
	}

	private void RgbLeaseDtoSerializeHandler(Utf8JsonWriter writer, RgbLeaseDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBoolean(PropName_game, value.Game);
		writer.WriteBoolean(PropName_gpu_busy, value.GpuBusy);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbLookDto> Create_RgbLookDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbLookDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbLookDto> objectInfo = new JsonObjectInfoValues<RgbLookDto>
			{
				ObjectCreator = () => new RgbLookDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbLookDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbLookDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbLookDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLookDto),
			Converter = null,
			Getter = (object obj) => ((RgbLookDto)obj).Fx,
			Setter = (object obj, string? value) =>
			{
				((RgbLookDto)obj).Fx = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fx",
			JsonPropertyName = "fx"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLookDto),
			Converter = null,
			Getter = (object obj) => ((RgbLookDto)obj).Color,
			Setter = (object obj, string? value) =>
			{
				((RgbLookDto)obj).Color = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Color",
			JsonPropertyName = "color"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLookDto),
			Converter = null,
			Getter = (object obj) => ((RgbLookDto)obj).Bright,
			Setter = (object obj, int value) =>
			{
				((RgbLookDto)obj).Bright = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bright",
			JsonPropertyName = "bright"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLookDto),
			Converter = null,
			Getter = (object obj) => ((RgbLookDto)obj).Speed,
			Setter = (object obj, int value) =>
			{
				((RgbLookDto)obj).Speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Speed",
			JsonPropertyName = "speed"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbLookDto),
			Converter = null,
			Getter = (object obj) => ((RgbLookDto)obj).Rainbow,
			Setter = (object obj, bool value) =>
			{
				((RgbLookDto)obj).Rainbow = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rainbow",
			JsonPropertyName = "rainbow"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void RgbLookDtoSerializeHandler(Utf8JsonWriter writer, RgbLookDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_fx, value.Fx);
		writer.WriteString(PropName_color, value.Color);
		writer.WriteNumber(PropName_bright, value.Bright);
		writer.WriteNumber(PropName_speed, value.Speed);
		bool rainbow = value.Rainbow;
		if (!EqualityComparer<bool>.Default.Equals(x: false, rainbow))
		{
			writer.WriteBoolean(PropName_rainbow, rainbow);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbMineDto> Create_RgbMineDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbMineDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbMineDto> objectInfo = new JsonObjectInfoValues<RgbMineDto>
			{
				ObjectCreator = () => new RgbMineDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbMineDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbMineDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbMineDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((RgbMineDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RgbMineDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Motion,
			Setter = (object obj, string? value) =>
			{
				((RgbMineDto)obj).Motion = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Motion",
			JsonPropertyName = "m"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Pal,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbMineDto)obj).Pal = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Pal",
			JsonPropertyName = "pal"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<Dictionary<string, bool>> propertyInfo5 = new JsonPropertyInfoValues<Dictionary<string, bool>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Devs,
			Setter = (object obj, Dictionary<string, bool>? value) =>
			{
				((RgbMineDto)obj).Devs = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Devs",
			JsonPropertyName = "devs"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo6 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbMineDto),
			Converter = null,
			Getter = (object obj) => ((RgbMineDto)obj).Bands,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((RgbMineDto)obj).Bands = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bands",
			JsonPropertyName = "bands"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void RgbMineDtoSerializeHandler(Utf8JsonWriter writer, RgbMineDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_m, value.Motion);
		writer.WritePropertyName(PropName_pal);
		ListStringSerializeHandler(writer, value.Pal);
		Dictionary<string, bool> devs = value.Devs;
		if (devs != null)
		{
			writer.WritePropertyName(PropName_devs);
			DictionaryStringBooleanSerializeHandler(writer, devs);
		}
		Dictionary<string, string> bands = value.Bands;
		if (bands != null)
		{
			writer.WritePropertyName(PropName_bands);
			DictionaryStringStringSerializeHandler(writer, bands);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbPremCfgDto> Create_RgbPremCfgDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbPremCfgDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbPremCfgDto> objectInfo = new JsonObjectInfoValues<RgbPremCfgDto>
			{
				ObjectCreator = () => new RgbPremCfgDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbPremCfgDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbPremCfgDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbPremCfgDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremCfgDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremCfgDto)obj).Speed,
			Setter = (object obj, int value) =>
			{
				((RgbPremCfgDto)obj).Speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Speed",
			JsonPropertyName = "speed"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremCfgDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremCfgDto)obj).Dir,
			Setter = (object obj, string? value) =>
			{
				((RgbPremCfgDto)obj).Dir = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Dir",
			JsonPropertyName = "dir"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremCfgDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremCfgDto)obj).Style,
			Setter = (object obj, string? value) =>
			{
				((RgbPremCfgDto)obj).Style = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Style",
			JsonPropertyName = "style"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void RgbPremCfgDtoSerializeHandler(Utf8JsonWriter writer, RgbPremCfgDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_speed, value.Speed);
		writer.WriteString(PropName_dir, value.Dir);
		string style = value.Style;
		if (style != null)
		{
			writer.WriteString(PropName_style, style);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbPremDto> Create_RgbPremDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbPremDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbPremDto> objectInfo = new JsonObjectInfoValues<RgbPremDto>
			{
				ObjectCreator = () => new RgbPremDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbPremDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbPremDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbPremDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremDto)obj).Active,
			Setter = (object obj, string? value) =>
			{
				((RgbPremDto)obj).Active = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Active",
			JsonPropertyName = "active"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremDto)obj).Bright,
			Setter = (object obj, int value) =>
			{
				((RgbPremDto)obj).Bright = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Bright",
			JsonPropertyName = "bright"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<Dictionary<string, RgbPremCfgDto>> propertyInfo3 = new JsonPropertyInfoValues<Dictionary<string, RgbPremCfgDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbPremDto),
			Converter = null,
			Getter = (object obj) => ((RgbPremDto)obj).Cfg,
			Setter = (object obj, Dictionary<string, RgbPremCfgDto>? value) =>
			{
				((RgbPremDto)obj).Cfg = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Cfg",
			JsonPropertyName = "cfg"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void RgbPremDtoSerializeHandler(Utf8JsonWriter writer, RgbPremDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_active, value.Active);
		writer.WriteNumber(PropName_bright, value.Bright);
		writer.WritePropertyName(PropName_cfg);
		DictionaryStringRgbPremCfgDtoSerializeHandler(writer, value.Cfg);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbRamDto> Create_RgbRamDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbRamDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbRamDto> objectInfo = new JsonObjectInfoValues<RgbRamDto>
			{
				ObjectCreator = () => new RgbRamDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbRamDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbRamDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbRamDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<int?> propertyInfo = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).AuraScope,
			Setter = (object obj, int? value) =>
			{
				((RgbRamDto)obj).AuraScope = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AuraScope",
			JsonPropertyName = "aura_scope"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Route,
			Setter = (object obj, string? value) =>
			{
				((RgbRamDto)obj).Route = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Route",
			JsonPropertyName = "route"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).RouteReady,
			Setter = (object obj, bool value) =>
			{
				((RgbRamDto)obj).RouteReady = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RouteReady",
			JsonPropertyName = "route_ready"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).RouteIssue,
			Setter = (object obj, string? value) =>
			{
				((RgbRamDto)obj).RouteIssue = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RouteIssue",
			JsonPropertyName = "route_issue"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).AuraAvailable,
			Setter = (object obj, bool value) =>
			{
				((RgbRamDto)obj).AuraAvailable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AuraAvailable",
			JsonPropertyName = "aura_available"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Consent,
			Setter = (object obj, bool value) =>
			{
				((RgbRamDto)obj).Consent = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Consent",
			JsonPropertyName = "consent"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Tripped,
			Setter = (object obj, bool value) =>
			{
				((RgbRamDto)obj).Tripped = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tripped",
			JsonPropertyName = "tripped"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Smbios,
			Setter = (object obj, string? value) =>
			{
				((RgbRamDto)obj).Smbios = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Smbios",
			JsonPropertyName = "smbios"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Sticks,
			Setter = (object obj, int value) =>
			{
				((RgbRamDto)obj).Sticks = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sticks",
			JsonPropertyName = "sticks"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<List<int>> propertyInfo10 = new JsonPropertyInfoValues<List<int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbRamDto),
			Converter = null,
			Getter = (object obj) => ((RgbRamDto)obj).Slots,
			Setter = (object obj, List<int>? value) =>
			{
				((RgbRamDto)obj).Slots = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slots",
			JsonPropertyName = "slots"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		return array;
	}

	private void RgbRamDtoSerializeHandler(Utf8JsonWriter writer, RgbRamDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WritePropertyName(PropName_aura_scope);
		JsonSerializer.Serialize(writer, value.AuraScope, NullableInt32);
		writer.WriteString(PropName_route, value.Route);
		writer.WriteBoolean(PropName_route_ready, value.RouteReady);
		writer.WriteString(PropName_route_issue, value.RouteIssue);
		writer.WriteBoolean(PropName_aura_available, value.AuraAvailable);
		writer.WriteBoolean(PropName_consent, value.Consent);
		writer.WriteBoolean(PropName_tripped, value.Tripped);
		writer.WriteString(PropName_smbios, value.Smbios);
		writer.WriteNumber(PropName_sticks, value.Sticks);
		writer.WritePropertyName(PropName_slots);
		ListInt32SerializeHandler(writer, value.Slots);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbSceneDto> Create_RgbSceneDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbSceneDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbSceneDto> objectInfo = new JsonObjectInfoValues<RgbSceneDto>
			{
				ObjectCreator = () => new RgbSceneDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbSceneDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbSceneDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbSceneDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[15];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).V,
			Setter = (object obj, int value) =>
			{
				((RgbSceneDto)obj).V = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "V",
			JsonPropertyName = "v"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).Rev,
			Setter = (object obj, long value) =>
			{
				((RgbSceneDto)obj).Rev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rev",
			JsonPropertyName = "rev"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).On,
			Setter = (object obj, bool value) =>
			{
				((RgbSceneDto)obj).On = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "On",
			JsonPropertyName = "on"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).SleepOff,
			Setter = (object obj, bool value) =>
			{
				((RgbSceneDto)obj).SleepOff = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SleepOff",
			JsonPropertyName = "sleep_off"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).SystemPower,
			Setter = (object obj, bool value) =>
			{
				((RgbSceneDto)obj).SystemPower = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SystemPower",
			JsonPropertyName = "system_power"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<Dictionary<string, RgbLookDto>> propertyInfo6 = new JsonPropertyInfoValues<Dictionary<string, RgbLookDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).Looks,
			Setter = (object obj, Dictionary<string, RgbLookDto>? value) =>
			{
				((RgbSceneDto)obj).Looks = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Looks",
			JsonPropertyName = "looks"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<Dictionary<string, bool>> propertyInfo7 = new JsonPropertyInfoValues<Dictionary<string, bool>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).DevOn,
			Setter = (object obj, Dictionary<string, bool>? value) =>
			{
				((RgbSceneDto)obj).DevOn = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DevOn",
			JsonPropertyName = "dev_on"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<RgbPremDto> propertyInfo8 = new JsonPropertyInfoValues<RgbPremDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).Prem,
			Setter = (object obj, RgbPremDto? value) =>
			{
				((RgbSceneDto)obj).Prem = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Prem",
			JsonPropertyName = "prem"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<long> propertyInfo9 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).PremUntilUnix,
			Setter = (object obj, long value) =>
			{
				((RgbSceneDto)obj).PremUntilUnix = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PremUntilUnix",
			JsonPropertyName = "prem_until"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool?> propertyInfo10 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).Smooth,
			Setter = (object obj, bool? value) =>
			{
				((RgbSceneDto)obj).Smooth = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Smooth",
			JsonPropertyName = "smooth"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<Dictionary<string, int>> propertyInfo11 = new JsonPropertyInfoValues<Dictionary<string, int>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).ArgbLeds,
			Setter = (object obj, Dictionary<string, int>? value) =>
			{
				((RgbSceneDto)obj).ArgbLeds = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ArgbLeds",
			JsonPropertyName = "argb_leds"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<Dictionary<string, List<RgbArgbSegmentDto>>> propertyInfo12 = new JsonPropertyInfoValues<Dictionary<string, List<RgbArgbSegmentDto>>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).ArgbSegments,
			Setter = (object obj, Dictionary<string, List<RgbArgbSegmentDto>>? value) =>
			{
				((RgbSceneDto)obj).ArgbSegments = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ArgbSegments",
			JsonPropertyName = "argb_segments"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<Dictionary<string, string>> propertyInfo13 = new JsonPropertyInfoValues<Dictionary<string, string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).DevOpt,
			Setter = (object obj, Dictionary<string, string>? value) =>
			{
				((RgbSceneDto)obj).DevOpt = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DevOpt",
			JsonPropertyName = "dev_opt"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<List<RgbMineDto>> propertyInfo14 = new JsonPropertyInfoValues<List<RgbMineDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).Mine,
			Setter = (object obj, List<RgbMineDto>? value) =>
			{
				((RgbSceneDto)obj).Mine = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Mine",
			JsonPropertyName = "mine"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<string> propertyInfo15 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbSceneDto),
			Converter = null,
			Getter = (object obj) => ((RgbSceneDto)obj).PowerFx,
			Setter = (object obj, string? value) =>
			{
				((RgbSceneDto)obj).PowerFx = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PowerFx",
			JsonPropertyName = "power_fx"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		return array;
	}

	private void RgbSceneDtoSerializeHandler(Utf8JsonWriter writer, RgbSceneDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_v, value.V);
		writer.WriteNumber(PropName_rev, value.Rev);
		writer.WriteBoolean(PropName_on, value.On);
		writer.WriteBoolean(PropName_sleep_off, value.SleepOff);
		writer.WriteBoolean(PropName_system_power, value.SystemPower);
		writer.WritePropertyName(PropName_looks);
		DictionaryStringRgbLookDtoSerializeHandler(writer, value.Looks);
		writer.WritePropertyName(PropName_dev_on);
		DictionaryStringBooleanSerializeHandler(writer, value.DevOn);
		writer.WritePropertyName(PropName_prem);
		RgbPremDtoSerializeHandler(writer, value.Prem);
		writer.WriteNumber(PropName_prem_until, value.PremUntilUnix);
		writer.WritePropertyName(PropName_smooth);
		JsonSerializer.Serialize(writer, value.Smooth, NullableBoolean);
		Dictionary<string, int> argbLeds = value.ArgbLeds;
		if (argbLeds != null)
		{
			writer.WritePropertyName(PropName_argb_leds);
			DictionaryStringInt32SerializeHandler(writer, argbLeds);
		}
		Dictionary<string, List<RgbArgbSegmentDto>> argbSegments = value.ArgbSegments;
		if (argbSegments != null)
		{
			writer.WritePropertyName(PropName_argb_segments);
			DictionaryStringListRgbArgbSegmentDtoSerializeHandler(writer, argbSegments);
		}
		Dictionary<string, string> devOpt = value.DevOpt;
		if (devOpt != null)
		{
			writer.WritePropertyName(PropName_dev_opt);
			DictionaryStringStringSerializeHandler(writer, devOpt);
		}
		List<RgbMineDto> mine = value.Mine;
		if (mine != null)
		{
			writer.WritePropertyName(PropName_mine);
			ListRgbMineDtoSerializeHandler(writer, mine);
		}
		string powerFx = value.PowerFx;
		if (powerFx != null)
		{
			writer.WriteString(PropName_power_fx, powerFx);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbStatusDto> Create_RgbStatusDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbStatusDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbStatusDto> objectInfo = new JsonObjectInfoValues<RgbStatusDto>
			{
				ObjectCreator = () => new RgbStatusDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbStatusDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbStatusDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbStatusDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[25];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Proto,
			Setter = (object obj, int value) =>
			{
				((RgbStatusDto)obj).Proto = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Proto",
			JsonPropertyName = "proto"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Rev,
			Setter = (object obj, long value) =>
			{
				((RgbStatusDto)obj).Rev = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rev",
			JsonPropertyName = "rev"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).EpochMs,
			Setter = (object obj, long value) =>
			{
				((RgbStatusDto)obj).EpochMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "EpochMs",
			JsonPropertyName = "epoch_ms"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Policy,
			Setter = (object obj, string? value) =>
			{
				((RgbStatusDto)obj).Policy = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Policy",
			JsonPropertyName = "policy"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).LeaseOk,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).LeaseOk = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LeaseOk",
			JsonPropertyName = "lease_ok"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<bool> propertyInfo6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Configured,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).Configured = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Configured",
			JsonPropertyName = "configured"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Lifecycle,
			Setter = (object obj, string? value) =>
			{
				((RgbStatusDto)obj).Lifecycle = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lifecycle",
			JsonPropertyName = "lifecycle"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).LifecycleDone,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).LifecycleDone = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LifecycleDone",
			JsonPropertyName = "lifecycle_done"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<bool> propertyInfo9 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Block,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).Block = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Block",
			JsonPropertyName = "block"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<bool> propertyInfo10 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Scanned,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).Scanned = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scanned",
			JsonPropertyName = "scanned"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<bool> propertyInfo11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Scanning,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).Scanning = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scanning",
			JsonPropertyName = "scanning"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).OffReason,
			Setter = (object obj, string? value) =>
			{
				((RgbStatusDto)obj).OffReason = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "OffReason",
			JsonPropertyName = "off_reason"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<bool> propertyInfo13 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).RecoveryAvailable,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).RecoveryAvailable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RecoveryAvailable",
			JsonPropertyName = "recovery_available"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<bool> propertyInfo14 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).UsbRecoveryAvailable,
			Setter = (object obj, bool value) =>
			{
				((RgbStatusDto)obj).UsbRecoveryAvailable = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UsbRecoveryAvailable",
			JsonPropertyName = "usb_recovery_available"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<long> propertyInfo15 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).UsbRecoverySequence,
			Setter = (object obj, long value) =>
			{
				((RgbStatusDto)obj).UsbRecoverySequence = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UsbRecoverySequence",
			JsonPropertyName = "usb_recovery_seq"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<string> propertyInfo16 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).UsbRecoveryState,
			Setter = (object obj, string? value) =>
			{
				((RgbStatusDto)obj).UsbRecoveryState = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UsbRecoveryState",
			JsonPropertyName = "usb_recovery_state"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).UsbRecoveryError,
			Setter = (object obj, string? value) =>
			{
				((RgbStatusDto)obj).UsbRecoveryError = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "UsbRecoveryError",
			JsonPropertyName = "usb_recovery_error"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<RgbTransportsDto> propertyInfo18 = new JsonPropertyInfoValues<RgbTransportsDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Transports,
			Setter = (object obj, RgbTransportsDto? value) =>
			{
				((RgbStatusDto)obj).Transports = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Transports",
			JsonPropertyName = "transports"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<RgbRamDto> propertyInfo19 = new JsonPropertyInfoValues<RgbRamDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Ram,
			Setter = (object obj, RgbRamDto? value) =>
			{
				((RgbStatusDto)obj).Ram = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ram",
			JsonPropertyName = "ram"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<List<RgbGroupDto>> propertyInfo20 = new JsonPropertyInfoValues<List<RgbGroupDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Groups,
			Setter = (object obj, List<RgbGroupDto>? value) =>
			{
				((RgbStatusDto)obj).Groups = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Groups",
			JsonPropertyName = "groups"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<List<RgbDeviceDto>> propertyInfo21 = new JsonPropertyInfoValues<List<RgbDeviceDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Devices,
			Setter = (object obj, List<RgbDeviceDto>? value) =>
			{
				((RgbStatusDto)obj).Devices = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Devices",
			JsonPropertyName = "devices"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<List<RgbStrimerDeviceDto>> propertyInfo22 = new JsonPropertyInfoValues<List<RgbStrimerDeviceDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).StrimerDevices,
			Setter = (object obj, List<RgbStrimerDeviceDto>? value) =>
			{
				((RgbStatusDto)obj).StrimerDevices = value;
			},
			IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StrimerDevices",
			JsonPropertyName = "strimer_devices"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		JsonPropertyInfoValues<List<string>> propertyInfo23 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).ConflictSources,
			Setter = (object obj, List<string>? value) =>
			{
				((RgbStatusDto)obj).ConflictSources = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ConflictSources",
			JsonPropertyName = "conflict_sources"
		};
		array[22] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo23);
		JsonPropertyInfoValues<RgbConflictDto> propertyInfo24 = new JsonPropertyInfoValues<RgbConflictDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).Conflict,
			Setter = (object obj, RgbConflictDto? value) =>
			{
				((RgbStatusDto)obj).Conflict = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Conflict",
			JsonPropertyName = "conflict"
		};
		array[23] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo24);
		JsonPropertyInfoValues<RgbLastCloseDto> propertyInfo25 = new JsonPropertyInfoValues<RgbLastCloseDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStatusDto),
			Converter = null,
			Getter = (object obj) => ((RgbStatusDto)obj).LastClose,
			Setter = (object obj, RgbLastCloseDto? value) =>
			{
				((RgbStatusDto)obj).LastClose = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LastClose",
			JsonPropertyName = "last_close"
		};
		array[24] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo25);
		return array;
	}

	private void RgbStatusDtoSerializeHandler(Utf8JsonWriter writer, RgbStatusDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_proto, value.Proto);
		writer.WriteNumber(PropName_rev, value.Rev);
		writer.WriteNumber(PropName_epoch_ms, value.EpochMs);
		writer.WriteString(PropName_policy, value.Policy);
		writer.WriteBoolean(PropName_lease_ok, value.LeaseOk);
		writer.WriteBoolean(PropName_configured, value.Configured);
		string lifecycle = value.Lifecycle;
		if (lifecycle != null)
		{
			writer.WriteString(PropName_lifecycle, lifecycle);
		}
		writer.WriteBoolean(PropName_lifecycle_done, value.LifecycleDone);
		writer.WriteBoolean(PropName_block, value.Block);
		writer.WriteBoolean(PropName_scanned, value.Scanned);
		writer.WriteBoolean(PropName_scanning, value.Scanning);
		writer.WriteString(PropName_off_reason, value.OffReason);
		writer.WriteBoolean(PropName_recovery_available, value.RecoveryAvailable);
		writer.WriteBoolean(PropName_usb_recovery_available, value.UsbRecoveryAvailable);
		writer.WriteNumber(PropName_usb_recovery_seq, value.UsbRecoverySequence);
		writer.WriteString(PropName_usb_recovery_state, value.UsbRecoveryState);
		writer.WriteString(PropName_usb_recovery_error, value.UsbRecoveryError);
		writer.WritePropertyName(PropName_transports);
		RgbTransportsDtoSerializeHandler(writer, value.Transports);
		writer.WritePropertyName(PropName_ram);
		RgbRamDtoSerializeHandler(writer, value.Ram);
		writer.WritePropertyName(PropName_groups);
		ListRgbGroupDtoSerializeHandler(writer, value.Groups);
		writer.WritePropertyName(PropName_devices);
		ListRgbDeviceDtoSerializeHandler(writer, value.Devices);
		List<RgbStrimerDeviceDto> strimerDevices = value.StrimerDevices;
		if (strimerDevices != null)
		{
			writer.WritePropertyName(PropName_strimer_devices);
			ListRgbStrimerDeviceDtoSerializeHandler(writer, strimerDevices);
		}
		writer.WritePropertyName(PropName_conflict_sources);
		ListStringSerializeHandler(writer, value.ConflictSources);
		writer.WritePropertyName(PropName_conflict);
		RgbConflictDtoSerializeHandler(writer, value.Conflict);
		writer.WritePropertyName(PropName_last_close);
		RgbLastCloseDtoSerializeHandler(writer, value.LastClose);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbStrimerDeviceDto> Create_RgbStrimerDeviceDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbStrimerDeviceDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbStrimerDeviceDto> objectInfo = new JsonObjectInfoValues<RgbStrimerDeviceDto>
			{
				ObjectCreator = () => new RgbStrimerDeviceDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbStrimerDeviceDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbStrimerDeviceDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbStrimerDeviceDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((RgbStrimerDeviceDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((RgbStrimerDeviceDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				((RgbStrimerDeviceDto)obj).Kind = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "kind"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((RgbStrimerDeviceDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).Lanes,
			Setter = (object obj, int value) =>
			{
				((RgbStrimerDeviceDto)obj).Lanes = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Lanes",
			JsonPropertyName = "lanes"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbStrimerDeviceDto),
			Converter = null,
			Getter = (object obj) => ((RgbStrimerDeviceDto)obj).LedsPerLane,
			Setter = (object obj, int value) =>
			{
				((RgbStrimerDeviceDto)obj).LedsPerLane = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LedsPerLane",
			JsonPropertyName = "ledsPerLane"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void RgbStrimerDeviceDtoSerializeHandler(Utf8JsonWriter writer, RgbStrimerDeviceDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_kind, value.Kind);
		writer.WriteString(PropName_state, value.State);
		writer.WriteNumber(PropName_lanes, value.Lanes);
		writer.WriteNumber(PropName_ledsPerLane, value.LedsPerLane);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<RgbTransportsDto> Create_RgbTransportsDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<RgbTransportsDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<RgbTransportsDto> objectInfo = new JsonObjectInfoValues<RgbTransportsDto>
			{
				ObjectCreator = () => new RgbTransportsDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => RgbTransportsDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = RgbTransportsDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] RgbTransportsDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[3];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbTransportsDto),
			Converter = null,
			Getter = (object obj) => ((RgbTransportsDto)obj).Hid,
			Setter = (object obj, string? value) =>
			{
				((RgbTransportsDto)obj).Hid = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Hid",
			JsonPropertyName = "hid"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbTransportsDto),
			Converter = null,
			Getter = (object obj) => ((RgbTransportsDto)obj).Smbus,
			Setter = (object obj, string? value) =>
			{
				((RgbTransportsDto)obj).Smbus = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Smbus",
			JsonPropertyName = "smbus"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(RgbTransportsDto),
			Converter = null,
			Getter = (object obj) => ((RgbTransportsDto)obj).Nvapi,
			Setter = (object obj, string? value) =>
			{
				((RgbTransportsDto)obj).Nvapi = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Nvapi",
			JsonPropertyName = "nvapi"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		return array;
	}

	private void RgbTransportsDtoSerializeHandler(Utf8JsonWriter writer, RgbTransportsDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_hid, value.Hid);
		writer.WriteString(PropName_smbus, value.Smbus);
		writer.WriteString(PropName_nvapi, value.Nvapi);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdControllerDto> Create_TlLcdControllerDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdControllerDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdControllerDto> objectInfo = new JsonObjectInfoValues<TlLcdControllerDto>
			{
				ObjectCreator = () => new TlLcdControllerDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdControllerDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdControllerDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdControllerDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[6];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((TlLcdControllerDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).Name,
			Setter = (object obj, string? value) =>
			{
				((TlLcdControllerDto)obj).Name = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<TlLcdControllerFanReading>> propertyInfo3 = new JsonPropertyInfoValues<List<TlLcdControllerFanReading>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).Fans,
			Setter = (object obj, List<TlLcdControllerFanReading>? value) =>
			{
				((TlLcdControllerDto)obj).Fans = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fans",
			JsonPropertyName = "fans"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).SampleAtMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdControllerDto)obj).SampleAtMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SampleAtMs",
			JsonPropertyName = "sample_at_ms"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((TlLcdControllerDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((TlLcdControllerDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		return array;
	}

	private void TlLcdControllerDtoSerializeHandler(Utf8JsonWriter writer, TlLcdControllerDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_name, value.Name);
		writer.WritePropertyName(PropName_fans);
		ListTlLcdControllerFanReadingSerializeHandler(writer, value.Fans);
		writer.WriteNumber(PropName_sample_at_ms, value.SampleAtMs);
		writer.WriteString(PropName_state, value.State);
		writer.WriteString(PropName_error, value.Error);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdControllerFanReading> Create_TlLcdControllerFanReading(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdControllerFanReading> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdControllerFanReading> objectInfo = new JsonObjectInfoValues<TlLcdControllerFanReading>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new TlLcdControllerFanReading((int)args[0], (int)args[1], (int?)args[2], (bool)args[3], (bool)args[4]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdControllerFanReadingPropInit(options),
				ConstructorParameterMetadataInitializer = TlLcdControllerFanReadingCtorParamInit,
				SerializeHandler = TlLcdControllerFanReadingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdControllerFanReadingPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<int> propertyInfo = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerFanReading),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerFanReading)obj).Port,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Port",
			JsonPropertyName = "port"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerFanReading),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerFanReading)obj).Index,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Index",
			JsonPropertyName = "index"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int?> propertyInfo3 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerFanReading),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerFanReading)obj).Rpm,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rpm",
			JsonPropertyName = "rpm"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<bool> propertyInfo4 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerFanReading),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerFanReading)obj).Detected,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Detected",
			JsonPropertyName = "detected"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<bool> propertyInfo5 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdControllerFanReading),
			Converter = null,
			Getter = (object obj) => ((TlLcdControllerFanReading)obj).Upgrading,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Upgrading",
			JsonPropertyName = "upgrading"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void TlLcdControllerFanReadingSerializeHandler(Utf8JsonWriter writer, TlLcdControllerFanReading? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_port, value.Port);
		writer.WriteNumber(PropName_index, value.Index);
		writer.WritePropertyName(PropName_rpm);
		JsonSerializer.Serialize(writer, value.Rpm, NullableInt32);
		writer.WriteBoolean(PropName_detected, value.Detected);
		writer.WriteBoolean(PropName_upgrading, value.Upgrading);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] TlLcdControllerFanReadingCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "Port",
				ParameterType = typeof(int),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = 0
			},
			new JsonParameterInfoValues
			{
				Name = "Index",
				ParameterType = typeof(int),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = 0
			},
			new JsonParameterInfoValues
			{
				Name = "Rpm",
				ParameterType = typeof(int?),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null
			},
			new JsonParameterInfoValues
			{
				Name = "Detected",
				ParameterType = typeof(bool),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = false
			},
			new JsonParameterInfoValues
			{
				Name = "Upgrading",
				ParameterType = typeof(bool),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = false
			}
		};
	}

	private JsonTypeInfo<TlLcdDto> Create_TlLcdDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdDto> objectInfo = new JsonObjectInfoValues<TlLcdDto>
			{
				ObjectCreator = () => new TlLcdDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((TlLcdDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((TlLcdDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<List<TlLcdFanDto>> propertyInfo3 = new JsonPropertyInfoValues<List<TlLcdFanDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdDto)obj).Fans,
			Setter = (object obj, List<TlLcdFanDto>? value) =>
			{
				((TlLcdDto)obj).Fans = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Fans",
			JsonPropertyName = "fans"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<TlLcdGroupDto>> propertyInfo4 = new JsonPropertyInfoValues<List<TlLcdGroupDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdDto)obj).Groups,
			Setter = (object obj, List<TlLcdGroupDto>? value) =>
			{
				((TlLcdDto)obj).Groups = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Groups",
			JsonPropertyName = "groups"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<List<TlLcdControllerDto>> propertyInfo5 = new JsonPropertyInfoValues<List<TlLcdControllerDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdDto)obj).Controllers,
			Setter = (object obj, List<TlLcdControllerDto>? value) =>
			{
				((TlLcdDto)obj).Controllers = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Controllers",
			JsonPropertyName = "controllers"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void TlLcdDtoSerializeHandler(Utf8JsonWriter writer, TlLcdDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_state, value.State);
		writer.WriteString(PropName_error, value.Error);
		writer.WritePropertyName(PropName_fans);
		ListTlLcdFanDtoSerializeHandler(writer, value.Fans);
		writer.WritePropertyName(PropName_groups);
		ListTlLcdGroupDtoSerializeHandler(writer, value.Groups);
		writer.WritePropertyName(PropName_controllers);
		ListTlLcdControllerDtoSerializeHandler(writer, value.Controllers);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdFanDto> Create_TlLcdFanDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdFanDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdFanDto> objectInfo = new JsonObjectInfoValues<TlLcdFanDto>
			{
				ObjectCreator = () => new TlLcdFanDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdFanDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdFanDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdFanDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[22];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Transport,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).Transport = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Transport",
			JsonPropertyName = "transport"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Serial,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).Serial = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Serial",
			JsonPropertyName = "serial"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int?> propertyInfo4 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Port,
			Setter = (object obj, int? value) =>
			{
				((TlLcdFanDto)obj).Port = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Port",
			JsonPropertyName = "port"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int?> propertyInfo5 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Position,
			Setter = (object obj, int? value) =>
			{
				((TlLcdFanDto)obj).Position = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Position",
			JsonPropertyName = "position"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<string> propertyInfo6 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<string> propertyInfo7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int> propertyInfo8 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Brightness,
			Setter = (object obj, int value) =>
			{
				((TlLcdFanDto)obj).Brightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brightness",
			JsonPropertyName = "brightness"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int> propertyInfo9 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Rotation,
			Setter = (object obj, int value) =>
			{
				((TlLcdFanDto)obj).Rotation = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rotation",
			JsonPropertyName = "rotation"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Content,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).Content = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Content",
			JsonPropertyName = "content"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).StageToken,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).StageToken = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "StageToken",
			JsonPropertyName = "stage_token"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<int> propertyInfo12 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Staged,
			Setter = (object obj, int value) =>
			{
				((TlLcdFanDto)obj).Staged = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Staged",
			JsonPropertyName = "staged"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<TlLcdJobDto> propertyInfo13 = new JsonPropertyInfoValues<TlLcdJobDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Job,
			Setter = (object obj, TlLcdJobDto? value) =>
			{
				((TlLcdFanDto)obj).Job = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Job",
			JsonPropertyName = "job"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<string> propertyInfo14 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).GroupId,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).GroupId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GroupId",
			JsonPropertyName = "group_id"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<TlLcdPlaybackDto> propertyInfo15 = new JsonPropertyInfoValues<TlLcdPlaybackDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Playback,
			Setter = (object obj, TlLcdPlaybackDto? value) =>
			{
				((TlLcdFanDto)obj).Playback = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Playback",
			JsonPropertyName = "playback"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<string> propertyInfo16 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).PreparedToken,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).PreparedToken = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreparedToken",
			JsonPropertyName = "prepared_token"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<int> propertyInfo17 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).PreparedFrames,
			Setter = (object obj, int value) =>
			{
				((TlLcdFanDto)obj).PreparedFrames = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreparedFrames",
			JsonPropertyName = "prepared_frames"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<long> propertyInfo18 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).PreparedDurationMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdFanDto)obj).PreparedDurationMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PreparedDurationMs",
			JsonPropertyName = "prepared_duration_ms"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<TlLcdJobDto> propertyInfo19 = new JsonPropertyInfoValues<TlLcdJobDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).PrepareJob,
			Setter = (object obj, TlLcdJobDto? value) =>
			{
				((TlLcdFanDto)obj).PrepareJob = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PrepareJob",
			JsonPropertyName = "prepare_job"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		JsonPropertyInfoValues<TlLcdTelemetry> propertyInfo20 = new JsonPropertyInfoValues<TlLcdTelemetry>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Telemetry,
			Setter = (object obj, TlLcdTelemetry? value) =>
			{
				((TlLcdFanDto)obj).Telemetry = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Telemetry",
			JsonPropertyName = "telemetry"
		};
		array[19] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo20);
		JsonPropertyInfoValues<string> propertyInfo21 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).ControllerId,
			Setter = (object obj, string? value) =>
			{
				((TlLcdFanDto)obj).ControllerId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControllerId",
			JsonPropertyName = "controller_id"
		};
		array[20] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo21);
		JsonPropertyInfoValues<int?> propertyInfo22 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdFanDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdFanDto)obj).Rpm,
			Setter = (object obj, int? value) =>
			{
				((TlLcdFanDto)obj).Rpm = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rpm",
			JsonPropertyName = "rpm"
		};
		array[21] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo22);
		return array;
	}

	private void TlLcdFanDtoSerializeHandler(Utf8JsonWriter writer, TlLcdFanDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_transport, value.Transport);
		writer.WriteString(PropName_serial, value.Serial);
		writer.WritePropertyName(PropName_port);
		JsonSerializer.Serialize(writer, value.Port, NullableInt32);
		writer.WritePropertyName(PropName_position);
		JsonSerializer.Serialize(writer, value.Position, NullableInt32);
		writer.WriteString(PropName_state, value.State);
		writer.WriteString(PropName_error, value.Error);
		writer.WriteNumber(PropName_brightness, value.Brightness);
		writer.WriteNumber(PropName_rotation, value.Rotation);
		writer.WriteString(PropName_content, value.Content);
		writer.WriteString(PropName_stage_token, value.StageToken);
		writer.WriteNumber(PropName_staged, value.Staged);
		writer.WritePropertyName(PropName_job);
		TlLcdJobDtoSerializeHandler(writer, value.Job);
		writer.WriteString(PropName_group_id, value.GroupId);
		writer.WritePropertyName(PropName_playback);
		TlLcdPlaybackDtoSerializeHandler(writer, value.Playback);
		writer.WriteString(PropName_prepared_token, value.PreparedToken);
		writer.WriteNumber(PropName_prepared_frames, value.PreparedFrames);
		writer.WriteNumber(PropName_prepared_duration_ms, value.PreparedDurationMs);
		writer.WritePropertyName(PropName_prepare_job);
		TlLcdJobDtoSerializeHandler(writer, value.PrepareJob);
		writer.WritePropertyName(PropName_telemetry);
		TlLcdTelemetrySerializeHandler(writer, value.Telemetry);
		writer.WriteString(PropName_controller_id, value.ControllerId);
		writer.WritePropertyName(PropName_rpm);
		JsonSerializer.Serialize(writer, value.Rpm, NullableInt32);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdGroupDto> Create_TlLcdGroupDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdGroupDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdGroupDto> objectInfo = new JsonObjectInfoValues<TlLcdGroupDto>
			{
				ObjectCreator = () => new TlLcdGroupDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdGroupDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdGroupDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdGroupDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Id,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Layout,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupDto)obj).Layout = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Layout",
			JsonPropertyName = "layout"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<List<string>> propertyInfo4 = new JsonPropertyInfoValues<List<string>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Members,
			Setter = (object obj, List<string>? value) =>
			{
				((TlLcdGroupDto)obj).Members = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Members",
			JsonPropertyName = "members"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<long> propertyInfo5 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).PositionMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdGroupDto)obj).PositionMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PositionMs",
			JsonPropertyName = "position_ms"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<long> propertyInfo6 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).DurationMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdGroupDto)obj).DurationMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DurationMs",
			JsonPropertyName = "duration_ms"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<double> propertyInfo7 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Speed,
			Setter = (object obj, double value) =>
			{
				((TlLcdGroupDto)obj).Speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Speed",
			JsonPropertyName = "speed"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<bool> propertyInfo8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Loop,
			Setter = (object obj, bool value) =>
			{
				((TlLcdGroupDto)obj).Loop = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loop",
			JsonPropertyName = "loop"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<TlLcdJobDto> propertyInfo9 = new JsonPropertyInfoValues<TlLcdJobDto>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Job,
			Setter = (object obj, TlLcdJobDto? value) =>
			{
				((TlLcdGroupDto)obj).Job = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Job",
			JsonPropertyName = "job"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		return array;
	}

	private void TlLcdGroupDtoSerializeHandler(Utf8JsonWriter writer, TlLcdGroupDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_id, value.Id);
		writer.WriteString(PropName_state, value.State);
		writer.WriteString(PropName_layout, value.Layout);
		writer.WritePropertyName(PropName_members);
		ListStringSerializeHandler(writer, value.Members);
		writer.WriteNumber(PropName_position_ms, value.PositionMs);
		writer.WriteNumber(PropName_duration_ms, value.DurationMs);
		writer.WriteNumber(PropName_speed, value.Speed);
		writer.WriteBoolean(PropName_loop, value.Loop);
		writer.WritePropertyName(PropName_job);
		TlLcdJobDtoSerializeHandler(writer, value.Job);
		writer.WriteString(PropName_error, value.Error);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdGroupMemberDto> Create_TlLcdGroupMemberDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdGroupMemberDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdGroupMemberDto> objectInfo = new JsonObjectInfoValues<TlLcdGroupMemberDto>
			{
				ObjectCreator = () => new TlLcdGroupMemberDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdGroupMemberDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdGroupMemberDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdGroupMemberDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupMemberDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupMemberDto)obj).Target,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupMemberDto)obj).Target = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Target",
			JsonPropertyName = "target"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupMemberDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupMemberDto)obj).Token,
			Setter = (object obj, string? value) =>
			{
				((TlLcdGroupMemberDto)obj).Token = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Token",
			JsonPropertyName = "token"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int> propertyInfo3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupMemberDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupMemberDto)obj).Slot,
			Setter = (object obj, int value) =>
			{
				((TlLcdGroupMemberDto)obj).Slot = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Slot",
			JsonPropertyName = "slot"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int?> propertyInfo4 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupMemberDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupMemberDto)obj).Brightness,
			Setter = (object obj, int? value) =>
			{
				((TlLcdGroupMemberDto)obj).Brightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brightness",
			JsonPropertyName = "brightness"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int?> propertyInfo5 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdGroupMemberDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdGroupMemberDto)obj).Rotation,
			Setter = (object obj, int? value) =>
			{
				((TlLcdGroupMemberDto)obj).Rotation = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rotation",
			JsonPropertyName = "rotation"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void TlLcdGroupMemberDtoSerializeHandler(Utf8JsonWriter writer, TlLcdGroupMemberDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_target, value.Target);
		writer.WriteString(PropName_token, value.Token);
		writer.WriteNumber(PropName_slot, value.Slot);
		writer.WritePropertyName(PropName_brightness);
		JsonSerializer.Serialize(writer, value.Brightness, NullableInt32);
		writer.WritePropertyName(PropName_rotation);
		JsonSerializer.Serialize(writer, value.Rotation, NullableInt32);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdJobDto> Create_TlLcdJobDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdJobDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdJobDto> objectInfo = new JsonObjectInfoValues<TlLcdJobDto>
			{
				ObjectCreator = () => new TlLcdJobDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdJobDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdJobDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdJobDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[4];
		JsonPropertyInfoValues<long> propertyInfo = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdJobDto)obj).Id,
			Setter = (object obj, long value) =>
			{
				((TlLcdJobDto)obj).Id = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Id",
			JsonPropertyName = "id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<bool> propertyInfo2 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdJobDto)obj).Running,
			Setter = (object obj, bool value) =>
			{
				((TlLcdJobDto)obj).Running = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Running",
			JsonPropertyName = "running"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<bool> propertyInfo3 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdJobDto)obj).Ok,
			Setter = (object obj, bool value) =>
			{
				((TlLcdJobDto)obj).Ok = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Ok",
			JsonPropertyName = "ok"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdJobDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdJobDto)obj).Error,
			Setter = (object obj, string? value) =>
			{
				((TlLcdJobDto)obj).Error = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Error",
			JsonPropertyName = "error"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		return array;
	}

	private void TlLcdJobDtoSerializeHandler(Utf8JsonWriter writer, TlLcdJobDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_id, value.Id);
		writer.WriteBoolean(PropName_running, value.Running);
		writer.WriteBoolean(PropName_ok, value.Ok);
		writer.WriteString(PropName_error, value.Error);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdPlaybackDto> Create_TlLcdPlaybackDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdPlaybackDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdPlaybackDto> objectInfo = new JsonObjectInfoValues<TlLcdPlaybackDto>
			{
				ObjectCreator = () => new TlLcdPlaybackDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdPlaybackDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdPlaybackDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdPlaybackDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[7];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).State,
			Setter = (object obj, string? value) =>
			{
				((TlLcdPlaybackDto)obj).State = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "State",
			JsonPropertyName = "state"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<long> propertyInfo2 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).PositionMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdPlaybackDto)obj).PositionMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PositionMs",
			JsonPropertyName = "position_ms"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<long> propertyInfo3 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).DurationMs,
			Setter = (object obj, long value) =>
			{
				((TlLcdPlaybackDto)obj).DurationMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DurationMs",
			JsonPropertyName = "duration_ms"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<int> propertyInfo4 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).FrameIndex,
			Setter = (object obj, int value) =>
			{
				((TlLcdPlaybackDto)obj).FrameIndex = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FrameIndex",
			JsonPropertyName = "frame_index"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<int> propertyInfo5 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).FrameCount,
			Setter = (object obj, int value) =>
			{
				((TlLcdPlaybackDto)obj).FrameCount = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FrameCount",
			JsonPropertyName = "frame_count"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double> propertyInfo6 = new JsonPropertyInfoValues<double>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).Speed,
			Setter = (object obj, double value) =>
			{
				((TlLcdPlaybackDto)obj).Speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Speed",
			JsonPropertyName = "speed"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdPlaybackDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdPlaybackDto)obj).Loop,
			Setter = (object obj, bool value) =>
			{
				((TlLcdPlaybackDto)obj).Loop = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loop",
			JsonPropertyName = "loop"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		return array;
	}

	private void TlLcdPlaybackDtoSerializeHandler(Utf8JsonWriter writer, TlLcdPlaybackDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_state, value.State);
		writer.WriteNumber(PropName_position_ms, value.PositionMs);
		writer.WriteNumber(PropName_duration_ms, value.DurationMs);
		writer.WriteNumber(PropName_frame_index, value.FrameIndex);
		writer.WriteNumber(PropName_frame_count, value.FrameCount);
		writer.WriteNumber(PropName_speed, value.Speed);
		writer.WriteBoolean(PropName_loop, value.Loop);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdRequestDto> Create_TlLcdRequestDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdRequestDto> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdRequestDto> objectInfo = new JsonObjectInfoValues<TlLcdRequestDto>
			{
				ObjectCreator = () => new TlLcdRequestDto(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdRequestDtoPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = TlLcdRequestDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdRequestDtoPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[19];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Act,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Act = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Act",
			JsonPropertyName = "act"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Target,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Target = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Target",
			JsonPropertyName = "target"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Type,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Type = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Type",
			JsonPropertyName = "type"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<byte[]> propertyInfo4 = new JsonPropertyInfoValues<byte[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Data,
			Setter = (object obj, byte[]? value) =>
			{
				((TlLcdRequestDto)obj).Data = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Data",
			JsonPropertyName = "data"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<byte[]> propertyInfo5 = new JsonPropertyInfoValues<byte[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).ClearData,
			Setter = (object obj, byte[]? value) =>
			{
				((TlLcdRequestDto)obj).ClearData = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ClearData",
			JsonPropertyName = "clear_data"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<int> propertyInfo6 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Size,
			Setter = (object obj, int value) =>
			{
				((TlLcdRequestDto)obj).Size = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Size",
			JsonPropertyName = "size"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<int> propertyInfo7 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Seq,
			Setter = (object obj, int value) =>
			{
				((TlLcdRequestDto)obj).Seq = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Seq",
			JsonPropertyName = "seq"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<string> propertyInfo8 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Token,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Token = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Token",
			JsonPropertyName = "token"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<int?> propertyInfo9 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Brightness,
			Setter = (object obj, int? value) =>
			{
				((TlLcdRequestDto)obj).Brightness = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Brightness",
			JsonPropertyName = "brightness"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<int?> propertyInfo10 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Rotation,
			Setter = (object obj, int? value) =>
			{
				((TlLcdRequestDto)obj).Rotation = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rotation",
			JsonPropertyName = "rotation"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		JsonPropertyInfoValues<string> propertyInfo11 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Group,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Group = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Group",
			JsonPropertyName = "group"
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo11);
		JsonPropertyInfoValues<string> propertyInfo12 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Layout,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).Layout = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Layout",
			JsonPropertyName = "layout"
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo12);
		JsonPropertyInfoValues<List<TlLcdGroupMemberDto>> propertyInfo13 = new JsonPropertyInfoValues<List<TlLcdGroupMemberDto>>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Members,
			Setter = (object obj, List<TlLcdGroupMemberDto>? value) =>
			{
				((TlLcdRequestDto)obj).Members = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Members",
			JsonPropertyName = "members"
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo13);
		JsonPropertyInfoValues<double?> propertyInfo14 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Speed,
			Setter = (object obj, double? value) =>
			{
				((TlLcdRequestDto)obj).Speed = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Speed",
			JsonPropertyName = "speed"
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo14);
		JsonPropertyInfoValues<bool?> propertyInfo15 = new JsonPropertyInfoValues<bool?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Loop,
			Setter = (object obj, bool? value) =>
			{
				((TlLcdRequestDto)obj).Loop = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Loop",
			JsonPropertyName = "loop"
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo15);
		JsonPropertyInfoValues<long?> propertyInfo16 = new JsonPropertyInfoValues<long?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).PositionMs,
			Setter = (object obj, long? value) =>
			{
				((TlLcdRequestDto)obj).PositionMs = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PositionMs",
			JsonPropertyName = "position_ms"
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo16);
		JsonPropertyInfoValues<string> propertyInfo17 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).ControllerId,
			Setter = (object obj, string? value) =>
			{
				((TlLcdRequestDto)obj).ControllerId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControllerId",
			JsonPropertyName = "controller_id"
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo17);
		JsonPropertyInfoValues<int?> propertyInfo18 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Port,
			Setter = (object obj, int? value) =>
			{
				((TlLcdRequestDto)obj).Port = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Port",
			JsonPropertyName = "port"
		};
		array[17] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo18);
		JsonPropertyInfoValues<int?> propertyInfo19 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdRequestDto),
			Converter = null,
			Getter = (object obj) => ((TlLcdRequestDto)obj).Position,
			Setter = (object obj, int? value) =>
			{
				((TlLcdRequestDto)obj).Position = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Position",
			JsonPropertyName = "position"
		};
		array[18] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo19);
		return array;
	}

	private void TlLcdRequestDtoSerializeHandler(Utf8JsonWriter writer, TlLcdRequestDto? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_act, value.Act);
		writer.WriteString(PropName_target, value.Target);
		writer.WriteString(PropName_type, value.Type);
		writer.WriteBase64String(PropName_data, value.Data);
		writer.WriteBase64String(PropName_clear_data, value.ClearData);
		writer.WriteNumber(PropName_size, value.Size);
		writer.WriteNumber(PropName_seq, value.Seq);
		writer.WriteString(PropName_token, value.Token);
		writer.WritePropertyName(PropName_brightness);
		JsonSerializer.Serialize(writer, value.Brightness, NullableInt32);
		writer.WritePropertyName(PropName_rotation);
		JsonSerializer.Serialize(writer, value.Rotation, NullableInt32);
		writer.WriteString(PropName_group, value.Group);
		writer.WriteString(PropName_layout, value.Layout);
		writer.WritePropertyName(PropName_members);
		ListTlLcdGroupMemberDtoSerializeHandler(writer, value.Members);
		writer.WritePropertyName(PropName_speed);
		JsonSerializer.Serialize(writer, value.Speed, NullableDouble);
		writer.WritePropertyName(PropName_loop);
		JsonSerializer.Serialize(writer, value.Loop, NullableBoolean);
		writer.WritePropertyName(PropName_position_ms);
		JsonSerializer.Serialize(writer, value.PositionMs, NullableInt64);
		writer.WriteString(PropName_controller_id, value.ControllerId);
		writer.WritePropertyName(PropName_port);
		JsonSerializer.Serialize(writer, value.Port, NullableInt32);
		writer.WritePropertyName(PropName_position);
		JsonSerializer.Serialize(writer, value.Position, NullableInt32);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<TlLcdTelemetry> Create_TlLcdTelemetry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<TlLcdTelemetry> jsonTypeInfo))
		{
			JsonObjectInfoValues<TlLcdTelemetry> objectInfo = new JsonObjectInfoValues<TlLcdTelemetry>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new TlLcdTelemetry((string)args[0], (string)args[1], (int?)args[2], (long)args[3], (string)args[4]),
				PropertyMetadataInitializer = (JsonSerializerContext _) => TlLcdTelemetryPropInit(options),
				ConstructorParameterMetadataInitializer = TlLcdTelemetryCtorParamInit,
				SerializeHandler = TlLcdTelemetrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] TlLcdTelemetryPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdTelemetry),
			Converter = null,
			Getter = (object obj) => ((TlLcdTelemetry)obj).ControllerId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControllerId",
			JsonPropertyName = "controller_id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdTelemetry),
			Converter = null,
			Getter = (object obj) => ((TlLcdTelemetry)obj).ControllerName,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "ControllerName",
			JsonPropertyName = "controller_name"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<int?> propertyInfo3 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdTelemetry),
			Converter = null,
			Getter = (object obj) => ((TlLcdTelemetry)obj).Rpm,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Rpm",
			JsonPropertyName = "rpm"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<long> propertyInfo4 = new JsonPropertyInfoValues<long>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdTelemetry),
			Converter = null,
			Getter = (object obj) => ((TlLcdTelemetry)obj).SampleAtMs,
			Setter = (object obj, long value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SampleAtMs",
			JsonPropertyName = "sample_at_ms"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(TlLcdTelemetry),
			Converter = null,
			Getter = (object obj) => ((TlLcdTelemetry)obj).Association,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Association",
			JsonPropertyName = "association"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void TlLcdTelemetrySerializeHandler(Utf8JsonWriter writer, TlLcdTelemetry? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_controller_id, value.ControllerId);
		writer.WriteString(PropName_controller_name, value.ControllerName);
		writer.WritePropertyName(PropName_rpm);
		JsonSerializer.Serialize(writer, value.Rpm, NullableInt32);
		writer.WriteNumber(PropName_sample_at_ms, value.SampleAtMs);
		writer.WriteString(PropName_association, value.Association);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] TlLcdTelemetryCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "ControllerId",
				ParameterType = typeof(string),
				Position = 0,
				HasDefaultValue = false,
				DefaultValue = null
			},
			new JsonParameterInfoValues
			{
				Name = "ControllerName",
				ParameterType = typeof(string),
				Position = 1,
				HasDefaultValue = false,
				DefaultValue = null
			},
			new JsonParameterInfoValues
			{
				Name = "Rpm",
				ParameterType = typeof(int?),
				Position = 2,
				HasDefaultValue = false,
				DefaultValue = null
			},
			new JsonParameterInfoValues
			{
				Name = "SampleAtMs",
				ParameterType = typeof(long),
				Position = 3,
				HasDefaultValue = false,
				DefaultValue = 0L
			},
			new JsonParameterInfoValues
			{
				Name = "Association",
				ParameterType = typeof(string),
				Position = 4,
				HasDefaultValue = false,
				DefaultValue = null
			}
		};
	}

	private JsonTypeInfo<PartnerSensorReading> Create_PartnerSensorReading(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PartnerSensorReading> jsonTypeInfo))
		{
			JsonObjectInfoValues<PartnerSensorReading> objectInfo = new JsonObjectInfoValues<PartnerSensorReading>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new PartnerSensorReading
				{
					SensorId = (string)args[0],
					HardwareId = (string)args[1],
					Name = (string)args[2],
					Kind = (string)args[3],
					Unit = (string)args[4],
					Value = (double?)args[5],
					Available = (bool)args[6],
					PhysicalCore = (int?)args[7],
					CoreType = (string)args[8],
					Scope = (string)args[9]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => PartnerSensorReadingPropInit(options),
				ConstructorParameterMetadataInitializer = PartnerSensorReadingCtorParamInit,
				SerializeHandler = PartnerSensorReadingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PartnerSensorReadingPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[10];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).SensorId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SensorId",
			JsonPropertyName = "sensor_id"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<string> propertyInfo2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).HardwareId,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "HardwareId",
			JsonPropertyName = "hardware_id"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Name,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = "name"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Kind,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Kind",
			JsonPropertyName = "kind"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<string> propertyInfo5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Unit,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Unit",
			JsonPropertyName = "unit"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		JsonPropertyInfoValues<double?> propertyInfo6 = new JsonPropertyInfoValues<double?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Value,
			Setter = (object obj, double? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Value",
			JsonPropertyName = "value"
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo6);
		JsonPropertyInfoValues<bool> propertyInfo7 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Available,
			Setter = (object obj, bool value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Available",
			JsonPropertyName = "available"
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo7);
		JsonPropertyInfoValues<int?> propertyInfo8 = new JsonPropertyInfoValues<int?>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).PhysicalCore,
			Setter = (object obj, int? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PhysicalCore",
			JsonPropertyName = "physical_core"
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo8);
		JsonPropertyInfoValues<string> propertyInfo9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).CoreType,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CoreType",
			JsonPropertyName = "core_type"
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo9);
		JsonPropertyInfoValues<string> propertyInfo10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorReading),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorReading)obj).Scope,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Scope",
			JsonPropertyName = "scope"
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo10);
		return array;
	}

	private void PartnerSensorReadingSerializeHandler(Utf8JsonWriter writer, PartnerSensorReading? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_sensor_id, value.SensorId);
		writer.WriteString(PropName_hardware_id, value.HardwareId);
		writer.WriteString(PropName_name, value.Name);
		writer.WriteString(PropName_kind, value.Kind);
		writer.WriteString(PropName_unit, value.Unit);
		writer.WritePropertyName(PropName_value);
		JsonSerializer.Serialize(writer, value.Value, NullableDouble);
		writer.WriteBoolean(PropName_available, value.Available);
		writer.WritePropertyName(PropName_physical_core);
		JsonSerializer.Serialize(writer, value.PhysicalCore, NullableInt32);
		writer.WriteString(PropName_core_type, value.CoreType);
		writer.WriteString(PropName_scope, value.Scope);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] PartnerSensorReadingCtorParamInit()
	{
		return new JsonParameterInfoValues[10]
		{
			new JsonParameterInfoValues
			{
				Name = "SensorId",
				ParameterType = typeof(string),
				Position = 0
			},
			new JsonParameterInfoValues
			{
				Name = "HardwareId",
				ParameterType = typeof(string),
				Position = 1
			},
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 2
			},
			new JsonParameterInfoValues
			{
				Name = "Kind",
				ParameterType = typeof(string),
				Position = 3
			},
			new JsonParameterInfoValues
			{
				Name = "Unit",
				ParameterType = typeof(string),
				Position = 4
			},
			new JsonParameterInfoValues
			{
				Name = "Value",
				ParameterType = typeof(double?),
				Position = 5
			},
			new JsonParameterInfoValues
			{
				Name = "Available",
				ParameterType = typeof(bool),
				Position = 6
			},
			new JsonParameterInfoValues
			{
				Name = "PhysicalCore",
				ParameterType = typeof(int?),
				Position = 7
			},
			new JsonParameterInfoValues
			{
				Name = "CoreType",
				ParameterType = typeof(string),
				Position = 8
			},
			new JsonParameterInfoValues
			{
				Name = "Scope",
				ParameterType = typeof(string),
				Position = 9
			}
		};
	}

	private JsonTypeInfo<PartnerSensorReading[]> Create_PartnerSensorReadingArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PartnerSensorReading[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<PartnerSensorReading[]> collectionInfo = new JsonCollectionInfoValues<PartnerSensorReading[]>
			{
				ObjectCreator = null,
				SerializeHandler = PartnerSensorReadingArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void PartnerSensorReadingArraySerializeHandler(Utf8JsonWriter writer, PartnerSensorReading[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			PartnerSensorReadingSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<PartnerSensorSnapshot> Create_PartnerSensorSnapshot(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<PartnerSensorSnapshot> jsonTypeInfo))
		{
			JsonObjectInfoValues<PartnerSensorSnapshot> objectInfo = new JsonObjectInfoValues<PartnerSensorSnapshot>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new PartnerSensorSnapshot
				{
					CapturedAt = (string)args[0],
					AgeMs = (int)args[1],
					CpuModel = (string)args[2],
					GpuModel = (string)args[3],
					Sensors = (PartnerSensorReading[])args[4]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => PartnerSensorSnapshotPropInit(options),
				ConstructorParameterMetadataInitializer = PartnerSensorSnapshotCtorParamInit,
				SerializeHandler = PartnerSensorSnapshotSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] PartnerSensorSnapshotPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[5];
		JsonPropertyInfoValues<string> propertyInfo = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorSnapshot),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorSnapshot)obj).CapturedAt,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CapturedAt",
			JsonPropertyName = "captured_at"
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo);
		JsonPropertyInfoValues<int> propertyInfo2 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorSnapshot),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorSnapshot)obj).AgeMs,
			Setter = (object obj, int value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AgeMs",
			JsonPropertyName = "age_ms"
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo2);
		JsonPropertyInfoValues<string> propertyInfo3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorSnapshot),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorSnapshot)obj).CpuModel,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "CpuModel",
			JsonPropertyName = "cpu_model"
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo3);
		JsonPropertyInfoValues<string> propertyInfo4 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorSnapshot),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorSnapshot)obj).GpuModel,
			Setter = (object obj, string? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "GpuModel",
			JsonPropertyName = "gpu_model"
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo4);
		JsonPropertyInfoValues<PartnerSensorReading[]> propertyInfo5 = new JsonPropertyInfoValues<PartnerSensorReading[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(PartnerSensorSnapshot),
			Converter = null,
			Getter = (object obj) => ((PartnerSensorSnapshot)obj).Sensors,
			Setter = (object obj, PartnerSensorReading[]? value) =>
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Sensors",
			JsonPropertyName = "sensors"
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, propertyInfo5);
		return array;
	}

	private void PartnerSensorSnapshotSerializeHandler(Utf8JsonWriter writer, PartnerSensorSnapshot? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_captured_at, value.CapturedAt);
		writer.WriteNumber(PropName_age_ms, value.AgeMs);
		writer.WriteString(PropName_cpu_model, value.CpuModel);
		writer.WriteString(PropName_gpu_model, value.GpuModel);
		writer.WritePropertyName(PropName_sensors);
		PartnerSensorReadingArraySerializeHandler(writer, value.Sensors);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] PartnerSensorSnapshotCtorParamInit()
	{
		return new JsonParameterInfoValues[5]
		{
			new JsonParameterInfoValues
			{
				Name = "CapturedAt",
				ParameterType = typeof(string),
				Position = 0
			},
			new JsonParameterInfoValues
			{
				Name = "AgeMs",
				ParameterType = typeof(int),
				Position = 1
			},
			new JsonParameterInfoValues
			{
				Name = "CpuModel",
				ParameterType = typeof(string),
				Position = 2
			},
			new JsonParameterInfoValues
			{
				Name = "GpuModel",
				ParameterType = typeof(string),
				Position = 3
			},
			new JsonParameterInfoValues
			{
				Name = "Sensors",
				ParameterType = typeof(PartnerSensorReading[]),
				Position = 4
			}
		};
	}

	private JsonTypeInfo<Dictionary<string, bool>> Create_DictionaryStringBoolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, bool>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, bool>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, bool>>
			{
				ObjectCreator = () => new Dictionary<string, bool>(),
				SerializeHandler = DictionaryStringBooleanSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, bool>, string, bool>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<string, bool>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, bool> item in value)
		{
			writer.WriteBoolean(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, RgbLookDto>> Create_DictionaryStringRgbLookDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, RgbLookDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, RgbLookDto>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, RgbLookDto>>
			{
				ObjectCreator = () => new Dictionary<string, RgbLookDto>(),
				SerializeHandler = DictionaryStringRgbLookDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, RgbLookDto>, string, RgbLookDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringRgbLookDtoSerializeHandler(Utf8JsonWriter writer, Dictionary<string, RgbLookDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, RgbLookDto> item in value)
		{
			writer.WritePropertyName(item.Key);
			RgbLookDtoSerializeHandler(writer, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, RgbPremCfgDto>> Create_DictionaryStringRgbPremCfgDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, RgbPremCfgDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, RgbPremCfgDto>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, RgbPremCfgDto>>
			{
				ObjectCreator = () => new Dictionary<string, RgbPremCfgDto>(),
				SerializeHandler = DictionaryStringRgbPremCfgDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, RgbPremCfgDto>, string, RgbPremCfgDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringRgbPremCfgDtoSerializeHandler(Utf8JsonWriter writer, Dictionary<string, RgbPremCfgDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, RgbPremCfgDto> item in value)
		{
			writer.WritePropertyName(item.Key);
			RgbPremCfgDtoSerializeHandler(writer, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, List<double>>> Create_DictionaryStringListDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, List<double>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, List<double>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, List<double>>>
			{
				ObjectCreator = () => new Dictionary<string, List<double>>(),
				SerializeHandler = DictionaryStringListDoubleSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, List<double>>, string, List<double>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringListDoubleSerializeHandler(Utf8JsonWriter writer, Dictionary<string, List<double>>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, List<double>> item in value)
		{
			writer.WritePropertyName(item.Key);
			ListDoubleSerializeHandler(writer, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, List<RgbArgbSegmentDto>>> Create_DictionaryStringListRgbArgbSegmentDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, List<RgbArgbSegmentDto>>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, List<RgbArgbSegmentDto>>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, List<RgbArgbSegmentDto>>>
			{
				ObjectCreator = () => new Dictionary<string, List<RgbArgbSegmentDto>>(),
				SerializeHandler = DictionaryStringListRgbArgbSegmentDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, List<RgbArgbSegmentDto>>, string, List<RgbArgbSegmentDto>>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringListRgbArgbSegmentDtoSerializeHandler(Utf8JsonWriter writer, Dictionary<string, List<RgbArgbSegmentDto>>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, List<RgbArgbSegmentDto>> item in value)
		{
			writer.WritePropertyName(item.Key);
			ListRgbArgbSegmentDtoSerializeHandler(writer, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, int>> Create_DictionaryStringInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, int>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, int>>
			{
				ObjectCreator = () => new Dictionary<string, int>(),
				SerializeHandler = DictionaryStringInt32SerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, int>, string, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringInt32SerializeHandler(Utf8JsonWriter writer, Dictionary<string, int>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, int> item in value)
		{
			writer.WriteNumber(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<Dictionary<string, string>> Create_DictionaryStringString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<Dictionary<string, string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<string, string>> collectionInfo = new JsonCollectionInfoValues<Dictionary<string, string>>
			{
				ObjectCreator = () => new Dictionary<string, string>(),
				SerializeHandler = DictionaryStringStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<string, string>, string, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void DictionaryStringStringSerializeHandler(Utf8JsonWriter writer, Dictionary<string, string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		foreach (KeyValuePair<string, string> item in value)
		{
			writer.WriteString(item.Key, item.Value);
		}
		writer.WriteEndObject();
	}

	private JsonTypeInfo<List<double>> Create_ListDouble(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<double>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<double>> collectionInfo = new JsonCollectionInfoValues<List<double>>
			{
				ObjectCreator = () => new List<double>(),
				SerializeHandler = ListDoubleSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<double>, double>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListDoubleSerializeHandler(Utf8JsonWriter writer, List<double>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteNumberValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<BlockEntry>> Create_ListBlockEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<BlockEntry>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<BlockEntry>> collectionInfo = new JsonCollectionInfoValues<List<BlockEntry>>
			{
				ObjectCreator = () => new List<BlockEntry>(),
				SerializeHandler = ListBlockEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<BlockEntry>, BlockEntry>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListBlockEntrySerializeHandler(Utf8JsonWriter writer, List<BlockEntry>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			BlockEntrySerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<HelperRuleDto>> Create_ListHelperRuleDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<HelperRuleDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<HelperRuleDto>> collectionInfo = new JsonCollectionInfoValues<List<HelperRuleDto>>
			{
				ObjectCreator = () => new List<HelperRuleDto>(),
				SerializeHandler = ListHelperRuleDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<HelperRuleDto>, HelperRuleDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListHelperRuleDtoSerializeHandler(Utf8JsonWriter writer, List<HelperRuleDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			HelperRuleDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<HwOptAdvancedEngine.MsiBackupEntry>> Create_ListMsiBackupEntry(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<HwOptAdvancedEngine.MsiBackupEntry>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<HwOptAdvancedEngine.MsiBackupEntry>> collectionInfo = new JsonCollectionInfoValues<List<HwOptAdvancedEngine.MsiBackupEntry>>
			{
				ObjectCreator = () => new List<HwOptAdvancedEngine.MsiBackupEntry>(),
				SerializeHandler = ListMsiBackupEntrySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<HwOptAdvancedEngine.MsiBackupEntry>, HwOptAdvancedEngine.MsiBackupEntry>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListMsiBackupEntrySerializeHandler(Utf8JsonWriter writer, List<HwOptAdvancedEngine.MsiBackupEntry>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			MsiBackupEntrySerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<NetUsageAppDto>> Create_ListNetUsageAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NetUsageAppDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NetUsageAppDto>> collectionInfo = new JsonCollectionInfoValues<List<NetUsageAppDto>>
			{
				ObjectCreator = () => new List<NetUsageAppDto>(),
				SerializeHandler = ListNetUsageAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NetUsageAppDto>, NetUsageAppDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListNetUsageAppDtoSerializeHandler(Utf8JsonWriter writer, List<NetUsageAppDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			NetUsageAppDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<NetUsageLiveDto>> Create_ListNetUsageLiveDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NetUsageLiveDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NetUsageLiveDto>> collectionInfo = new JsonCollectionInfoValues<List<NetUsageLiveDto>>
			{
				ObjectCreator = () => new List<NetUsageLiveDto>(),
				SerializeHandler = ListNetUsageLiveDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NetUsageLiveDto>, NetUsageLiveDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListNetUsageLiveDtoSerializeHandler(Utf8JsonWriter writer, List<NetUsageLiveDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			NetUsageLiveDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<NetUsagePointDto>> Create_ListNetUsagePointDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<NetUsagePointDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<NetUsagePointDto>> collectionInfo = new JsonCollectionInfoValues<List<NetUsagePointDto>>
			{
				ObjectCreator = () => new List<NetUsagePointDto>(),
				SerializeHandler = ListNetUsagePointDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<NetUsagePointDto>, NetUsagePointDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListNetUsagePointDtoSerializeHandler(Utf8JsonWriter writer, List<NetUsagePointDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			NetUsagePointDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<PingStabHogDto>> Create_ListPingStabHogDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<PingStabHogDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<PingStabHogDto>> collectionInfo = new JsonCollectionInfoValues<List<PingStabHogDto>>
			{
				ObjectCreator = () => new List<PingStabHogDto>(),
				SerializeHandler = ListPingStabHogDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<PingStabHogDto>, PingStabHogDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPingStabHogDtoSerializeHandler(Utf8JsonWriter writer, List<PingStabHogDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			PingStabHogDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<PingStabSessionAppDto>> Create_ListPingStabSessionAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<PingStabSessionAppDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<PingStabSessionAppDto>> collectionInfo = new JsonCollectionInfoValues<List<PingStabSessionAppDto>>
			{
				ObjectCreator = () => new List<PingStabSessionAppDto>(),
				SerializeHandler = ListPingStabSessionAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<PingStabSessionAppDto>, PingStabSessionAppDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPingStabSessionAppDtoSerializeHandler(Utf8JsonWriter writer, List<PingStabSessionAppDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			PingStabSessionAppDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<PingStabSessionDto>> Create_ListPingStabSessionDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<PingStabSessionDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<PingStabSessionDto>> collectionInfo = new JsonCollectionInfoValues<List<PingStabSessionDto>>
			{
				ObjectCreator = () => new List<PingStabSessionDto>(),
				SerializeHandler = ListPingStabSessionDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<PingStabSessionDto>, PingStabSessionDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPingStabSessionDtoSerializeHandler(Utf8JsonWriter writer, List<PingStabSessionDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			PingStabSessionDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<PowerInfoDto>> Create_ListPowerInfoDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<PowerInfoDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<PowerInfoDto>> collectionInfo = new JsonCollectionInfoValues<List<PowerInfoDto>>
			{
				ObjectCreator = () => new List<PowerInfoDto>(),
				SerializeHandler = ListPowerInfoDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<PowerInfoDto>, PowerInfoDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListPowerInfoDtoSerializeHandler(Utf8JsonWriter writer, List<PowerInfoDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			PowerInfoDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RamAppDto>> Create_ListRamAppDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RamAppDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RamAppDto>> collectionInfo = new JsonCollectionInfoValues<List<RamAppDto>>
			{
				ObjectCreator = () => new List<RamAppDto>(),
				SerializeHandler = ListRamAppDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RamAppDto>, RamAppDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRamAppDtoSerializeHandler(Utf8JsonWriter writer, List<RamAppDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RamAppDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<ThirdPartyDto>> Create_ListThirdPartyDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<ThirdPartyDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<ThirdPartyDto>> collectionInfo = new JsonCollectionInfoValues<List<ThirdPartyDto>>
			{
				ObjectCreator = () => new List<ThirdPartyDto>(),
				SerializeHandler = ListThirdPartyDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<ThirdPartyDto>, ThirdPartyDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListThirdPartyDtoSerializeHandler(Utf8JsonWriter writer, List<ThirdPartyDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			ThirdPartyDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbArgbHeaderDto>> Create_ListRgbArgbHeaderDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbArgbHeaderDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbArgbHeaderDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbArgbHeaderDto>>
			{
				ObjectCreator = () => new List<RgbArgbHeaderDto>(),
				SerializeHandler = ListRgbArgbHeaderDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbArgbHeaderDto>, RgbArgbHeaderDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbArgbHeaderDtoSerializeHandler(Utf8JsonWriter writer, List<RgbArgbHeaderDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbArgbHeaderDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbArgbSegmentDto>> Create_ListRgbArgbSegmentDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbArgbSegmentDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbArgbSegmentDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbArgbSegmentDto>>
			{
				ObjectCreator = () => new List<RgbArgbSegmentDto>(),
				SerializeHandler = ListRgbArgbSegmentDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbArgbSegmentDto>, RgbArgbSegmentDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbArgbSegmentDtoSerializeHandler(Utf8JsonWriter writer, List<RgbArgbSegmentDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbArgbSegmentDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbDeviceDto>> Create_ListRgbDeviceDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbDeviceDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbDeviceDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbDeviceDto>>
			{
				ObjectCreator = () => new List<RgbDeviceDto>(),
				SerializeHandler = ListRgbDeviceDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbDeviceDto>, RgbDeviceDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbDeviceDtoSerializeHandler(Utf8JsonWriter writer, List<RgbDeviceDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbDeviceDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbGroupDto>> Create_ListRgbGroupDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbGroupDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbGroupDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbGroupDto>>
			{
				ObjectCreator = () => new List<RgbGroupDto>(),
				SerializeHandler = ListRgbGroupDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbGroupDto>, RgbGroupDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbGroupDtoSerializeHandler(Utf8JsonWriter writer, List<RgbGroupDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbGroupDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbLcdSysItemDto>> Create_ListRgbLcdSysItemDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbLcdSysItemDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbLcdSysItemDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbLcdSysItemDto>>
			{
				ObjectCreator = () => new List<RgbLcdSysItemDto>(),
				SerializeHandler = ListRgbLcdSysItemDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbLcdSysItemDto>, RgbLcdSysItemDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbLcdSysItemDtoSerializeHandler(Utf8JsonWriter writer, List<RgbLcdSysItemDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbLcdSysItemDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbMineDto>> Create_ListRgbMineDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbMineDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbMineDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbMineDto>>
			{
				ObjectCreator = () => new List<RgbMineDto>(),
				SerializeHandler = ListRgbMineDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbMineDto>, RgbMineDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbMineDtoSerializeHandler(Utf8JsonWriter writer, List<RgbMineDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbMineDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<RgbStrimerDeviceDto>> Create_ListRgbStrimerDeviceDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<RgbStrimerDeviceDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<RgbStrimerDeviceDto>> collectionInfo = new JsonCollectionInfoValues<List<RgbStrimerDeviceDto>>
			{
				ObjectCreator = () => new List<RgbStrimerDeviceDto>(),
				SerializeHandler = ListRgbStrimerDeviceDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<RgbStrimerDeviceDto>, RgbStrimerDeviceDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListRgbStrimerDeviceDtoSerializeHandler(Utf8JsonWriter writer, List<RgbStrimerDeviceDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			RgbStrimerDeviceDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<TlLcdControllerDto>> Create_ListTlLcdControllerDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<TlLcdControllerDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<TlLcdControllerDto>> collectionInfo = new JsonCollectionInfoValues<List<TlLcdControllerDto>>
			{
				ObjectCreator = () => new List<TlLcdControllerDto>(),
				SerializeHandler = ListTlLcdControllerDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<TlLcdControllerDto>, TlLcdControllerDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListTlLcdControllerDtoSerializeHandler(Utf8JsonWriter writer, List<TlLcdControllerDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			TlLcdControllerDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<TlLcdControllerFanReading>> Create_ListTlLcdControllerFanReading(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<TlLcdControllerFanReading>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<TlLcdControllerFanReading>> collectionInfo = new JsonCollectionInfoValues<List<TlLcdControllerFanReading>>
			{
				ObjectCreator = () => new List<TlLcdControllerFanReading>(),
				SerializeHandler = ListTlLcdControllerFanReadingSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<TlLcdControllerFanReading>, TlLcdControllerFanReading>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListTlLcdControllerFanReadingSerializeHandler(Utf8JsonWriter writer, List<TlLcdControllerFanReading>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			TlLcdControllerFanReadingSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<TlLcdFanDto>> Create_ListTlLcdFanDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<TlLcdFanDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<TlLcdFanDto>> collectionInfo = new JsonCollectionInfoValues<List<TlLcdFanDto>>
			{
				ObjectCreator = () => new List<TlLcdFanDto>(),
				SerializeHandler = ListTlLcdFanDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<TlLcdFanDto>, TlLcdFanDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListTlLcdFanDtoSerializeHandler(Utf8JsonWriter writer, List<TlLcdFanDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			TlLcdFanDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<TlLcdGroupDto>> Create_ListTlLcdGroupDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<TlLcdGroupDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<TlLcdGroupDto>> collectionInfo = new JsonCollectionInfoValues<List<TlLcdGroupDto>>
			{
				ObjectCreator = () => new List<TlLcdGroupDto>(),
				SerializeHandler = ListTlLcdGroupDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<TlLcdGroupDto>, TlLcdGroupDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListTlLcdGroupDtoSerializeHandler(Utf8JsonWriter writer, List<TlLcdGroupDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			TlLcdGroupDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<TlLcdGroupMemberDto>> Create_ListTlLcdGroupMemberDto(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<TlLcdGroupMemberDto>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<TlLcdGroupMemberDto>> collectionInfo = new JsonCollectionInfoValues<List<TlLcdGroupMemberDto>>
			{
				ObjectCreator = () => new List<TlLcdGroupMemberDto>(),
				SerializeHandler = ListTlLcdGroupMemberDtoSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<TlLcdGroupMemberDto>, TlLcdGroupMemberDto>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListTlLcdGroupMemberDtoSerializeHandler(Utf8JsonWriter writer, List<TlLcdGroupMemberDto>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			TlLcdGroupMemberDtoSerializeHandler(writer, value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<int>> Create_ListInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<int>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<int>> collectionInfo = new JsonCollectionInfoValues<List<int>>
			{
				ObjectCreator = () => new List<int>(),
				SerializeHandler = ListInt32SerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<int>, int>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListInt32SerializeHandler(Utf8JsonWriter writer, List<int>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteNumberValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> collectionInfo = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = ListStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListStringSerializeHandler(Utf8JsonWriter writer, List<string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int?> Create_NullableInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<int?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<int>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long?> Create_NullableInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<long>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<long[]> Create_Int64Array(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<long[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<long[]> collectionInfo = new JsonCollectionInfoValues<long[]>
			{
				ObjectCreator = null,
				SerializeHandler = Int64ArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void Int64ArraySerializeHandler(Utf8JsonWriter writer, long[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteNumberValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> collectionInfo = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = StringArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, collectionInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void StringArraySerializeHandler(Utf8JsonWriter writer, string[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
	}

	private JsonTypeInfo<ulong> Create_UInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ulong> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ulong>(options, JsonMetadataServices.UInt64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ulong?> Create_NullableUInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ulong?> jsonTypeInfo))
		{
			JsonConverter nullableConverter = JsonMetadataServices.GetNullableConverter<ulong>(options);
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ulong?>(options, nullableConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public HelperJsonContext()
		: base(null)
	{
	}

	public HelperJsonContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter jsonConverter = options.Converters[i];
			if (jsonConverter != null && jsonConverter.CanConvert(type))
			{
				return ExpandConverter(type, jsonConverter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory jsonConverterFactory)
		{
			converter = jsonConverterFactory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{jsonConverterFactory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(bool?))
		{
			return Create_NullableBoolean(options);
		}
		if (type == typeof(byte[]))
		{
			return Create_ByteArray(options);
		}
		if (type == typeof(double))
		{
			return Create_Double(options);
		}
		if (type == typeof(double?))
		{
			return Create_NullableDouble(options);
		}
		if (type == typeof(float))
		{
			return Create_Single(options);
		}
		if (type == typeof(BlockEntry))
		{
			return Create_BlockEntry(options);
		}
		if (type == typeof(HelperRequest))
		{
			return Create_HelperRequest(options);
		}
		if (type == typeof(HelperResponse))
		{
			return Create_HelperResponse(options);
		}
		if (type == typeof(HelperRuleDto))
		{
			return Create_HelperRuleDto(options);
		}
		if (type == typeof(HwOptAdvancedEngine.MsiBackupEntry))
		{
			return Create_MsiBackupEntry(options);
		}
		if (type == typeof(NetUsageAppDto))
		{
			return Create_NetUsageAppDto(options);
		}
		if (type == typeof(NetUsageLiveDto))
		{
			return Create_NetUsageLiveDto(options);
		}
		if (type == typeof(NetUsagePointDto))
		{
			return Create_NetUsagePointDto(options);
		}
		if (type == typeof(PingStabHogDto))
		{
			return Create_PingStabHogDto(options);
		}
		if (type == typeof(PingStabSessionAppDto))
		{
			return Create_PingStabSessionAppDto(options);
		}
		if (type == typeof(PingStabSessionDto))
		{
			return Create_PingStabSessionDto(options);
		}
		if (type == typeof(PingStabStatusDto))
		{
			return Create_PingStabStatusDto(options);
		}
		if (type == typeof(PowerInfoDto))
		{
			return Create_PowerInfoDto(options);
		}
		if (type == typeof(RamAppDto))
		{
			return Create_RamAppDto(options);
		}
		if (type == typeof(RamReleaseDto))
		{
			return Create_RamReleaseDto(options);
		}
		if (type == typeof(ThirdPartyDto))
		{
			return Create_ThirdPartyDto(options);
		}
		if (type == typeof(RgbArgbHeaderDto))
		{
			return Create_RgbArgbHeaderDto(options);
		}
		if (type == typeof(RgbArgbSegmentDto))
		{
			return Create_RgbArgbSegmentDto(options);
		}
		if (type == typeof(RgbCloseResultDto))
		{
			return Create_RgbCloseResultDto(options);
		}
		if (type == typeof(RgbConflictDto))
		{
			return Create_RgbConflictDto(options);
		}
		if (type == typeof(RgbDeviceDto))
		{
			return Create_RgbDeviceDto(options);
		}
		if (type == typeof(RgbFanDto))
		{
			return Create_RgbFanDto(options);
		}
		if (type == typeof(RgbGroupDto))
		{
			return Create_RgbGroupDto(options);
		}
		if (type == typeof(RgbLastCloseDto))
		{
			return Create_RgbLastCloseDto(options);
		}
		if (type == typeof(RgbLcdDcDto))
		{
			return Create_RgbLcdDcDto(options);
		}
		if (type == typeof(RgbLcdDto))
		{
			return Create_RgbLcdDto(options);
		}
		if (type == typeof(RgbLcdJobDto))
		{
			return Create_RgbLcdJobDto(options);
		}
		if (type == typeof(RgbLcdRequestDto))
		{
			return Create_RgbLcdRequestDto(options);
		}
		if (type == typeof(RgbLcdSysItemDto))
		{
			return Create_RgbLcdSysItemDto(options);
		}
		if (type == typeof(RgbLeaseDto))
		{
			return Create_RgbLeaseDto(options);
		}
		if (type == typeof(RgbLookDto))
		{
			return Create_RgbLookDto(options);
		}
		if (type == typeof(RgbMineDto))
		{
			return Create_RgbMineDto(options);
		}
		if (type == typeof(RgbPremCfgDto))
		{
			return Create_RgbPremCfgDto(options);
		}
		if (type == typeof(RgbPremDto))
		{
			return Create_RgbPremDto(options);
		}
		if (type == typeof(RgbRamDto))
		{
			return Create_RgbRamDto(options);
		}
		if (type == typeof(RgbSceneDto))
		{
			return Create_RgbSceneDto(options);
		}
		if (type == typeof(RgbStatusDto))
		{
			return Create_RgbStatusDto(options);
		}
		if (type == typeof(RgbStrimerDeviceDto))
		{
			return Create_RgbStrimerDeviceDto(options);
		}
		if (type == typeof(RgbTransportsDto))
		{
			return Create_RgbTransportsDto(options);
		}
		if (type == typeof(TlLcdControllerDto))
		{
			return Create_TlLcdControllerDto(options);
		}
		if (type == typeof(TlLcdControllerFanReading))
		{
			return Create_TlLcdControllerFanReading(options);
		}
		if (type == typeof(TlLcdDto))
		{
			return Create_TlLcdDto(options);
		}
		if (type == typeof(TlLcdFanDto))
		{
			return Create_TlLcdFanDto(options);
		}
		if (type == typeof(TlLcdGroupDto))
		{
			return Create_TlLcdGroupDto(options);
		}
		if (type == typeof(TlLcdGroupMemberDto))
		{
			return Create_TlLcdGroupMemberDto(options);
		}
		if (type == typeof(TlLcdJobDto))
		{
			return Create_TlLcdJobDto(options);
		}
		if (type == typeof(TlLcdPlaybackDto))
		{
			return Create_TlLcdPlaybackDto(options);
		}
		if (type == typeof(TlLcdRequestDto))
		{
			return Create_TlLcdRequestDto(options);
		}
		if (type == typeof(TlLcdTelemetry))
		{
			return Create_TlLcdTelemetry(options);
		}
		if (type == typeof(PartnerSensorReading))
		{
			return Create_PartnerSensorReading(options);
		}
		if (type == typeof(PartnerSensorReading[]))
		{
			return Create_PartnerSensorReadingArray(options);
		}
		if (type == typeof(PartnerSensorSnapshot))
		{
			return Create_PartnerSensorSnapshot(options);
		}
		if (type == typeof(Dictionary<string, bool>))
		{
			return Create_DictionaryStringBoolean(options);
		}
		if (type == typeof(Dictionary<string, RgbLookDto>))
		{
			return Create_DictionaryStringRgbLookDto(options);
		}
		if (type == typeof(Dictionary<string, RgbPremCfgDto>))
		{
			return Create_DictionaryStringRgbPremCfgDto(options);
		}
		if (type == typeof(Dictionary<string, List<double>>))
		{
			return Create_DictionaryStringListDouble(options);
		}
		if (type == typeof(Dictionary<string, List<RgbArgbSegmentDto>>))
		{
			return Create_DictionaryStringListRgbArgbSegmentDto(options);
		}
		if (type == typeof(Dictionary<string, int>))
		{
			return Create_DictionaryStringInt32(options);
		}
		if (type == typeof(Dictionary<string, string>))
		{
			return Create_DictionaryStringString(options);
		}
		if (type == typeof(List<double>))
		{
			return Create_ListDouble(options);
		}
		if (type == typeof(List<BlockEntry>))
		{
			return Create_ListBlockEntry(options);
		}
		if (type == typeof(List<HelperRuleDto>))
		{
			return Create_ListHelperRuleDto(options);
		}
		if (type == typeof(List<HwOptAdvancedEngine.MsiBackupEntry>))
		{
			return Create_ListMsiBackupEntry(options);
		}
		if (type == typeof(List<NetUsageAppDto>))
		{
			return Create_ListNetUsageAppDto(options);
		}
		if (type == typeof(List<NetUsageLiveDto>))
		{
			return Create_ListNetUsageLiveDto(options);
		}
		if (type == typeof(List<NetUsagePointDto>))
		{
			return Create_ListNetUsagePointDto(options);
		}
		if (type == typeof(List<PingStabHogDto>))
		{
			return Create_ListPingStabHogDto(options);
		}
		if (type == typeof(List<PingStabSessionAppDto>))
		{
			return Create_ListPingStabSessionAppDto(options);
		}
		if (type == typeof(List<PingStabSessionDto>))
		{
			return Create_ListPingStabSessionDto(options);
		}
		if (type == typeof(List<PowerInfoDto>))
		{
			return Create_ListPowerInfoDto(options);
		}
		if (type == typeof(List<RamAppDto>))
		{
			return Create_ListRamAppDto(options);
		}
		if (type == typeof(List<ThirdPartyDto>))
		{
			return Create_ListThirdPartyDto(options);
		}
		if (type == typeof(List<RgbArgbHeaderDto>))
		{
			return Create_ListRgbArgbHeaderDto(options);
		}
		if (type == typeof(List<RgbArgbSegmentDto>))
		{
			return Create_ListRgbArgbSegmentDto(options);
		}
		if (type == typeof(List<RgbDeviceDto>))
		{
			return Create_ListRgbDeviceDto(options);
		}
		if (type == typeof(List<RgbGroupDto>))
		{
			return Create_ListRgbGroupDto(options);
		}
		if (type == typeof(List<RgbLcdSysItemDto>))
		{
			return Create_ListRgbLcdSysItemDto(options);
		}
		if (type == typeof(List<RgbMineDto>))
		{
			return Create_ListRgbMineDto(options);
		}
		if (type == typeof(List<RgbStrimerDeviceDto>))
		{
			return Create_ListRgbStrimerDeviceDto(options);
		}
		if (type == typeof(List<TlLcdControllerDto>))
		{
			return Create_ListTlLcdControllerDto(options);
		}
		if (type == typeof(List<TlLcdControllerFanReading>))
		{
			return Create_ListTlLcdControllerFanReading(options);
		}
		if (type == typeof(List<TlLcdFanDto>))
		{
			return Create_ListTlLcdFanDto(options);
		}
		if (type == typeof(List<TlLcdGroupDto>))
		{
			return Create_ListTlLcdGroupDto(options);
		}
		if (type == typeof(List<TlLcdGroupMemberDto>))
		{
			return Create_ListTlLcdGroupMemberDto(options);
		}
		if (type == typeof(List<int>))
		{
			return Create_ListInt32(options);
		}
		if (type == typeof(List<string>))
		{
			return Create_ListString(options);
		}
		if (type == typeof(int))
		{
			return Create_Int32(options);
		}
		if (type == typeof(int?))
		{
			return Create_NullableInt32(options);
		}
		if (type == typeof(long))
		{
			return Create_Int64(options);
		}
		if (type == typeof(long?))
		{
			return Create_NullableInt64(options);
		}
		if (type == typeof(long[]))
		{
			return Create_Int64Array(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		if (type == typeof(ulong))
		{
			return Create_UInt64(options);
		}
		if (type == typeof(ulong?))
		{
			return Create_NullableUInt64(options);
		}
		return null;
	}
}
