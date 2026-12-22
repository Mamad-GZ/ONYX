using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class NetworkHelperClient
{
	internal static class ThreadDeadline
	{
		private sealed class Scope : IDisposable
		{
			private readonly long _prev;

			internal Scope(long prev)
			{
				_prev = prev;
			}

			public void Dispose()
			{
				_ticksUtc = _prev;
			}
		}

		[ThreadStatic]
		private static long _ticksUtc;

		internal static TimeSpan? Remaining
		{
			get
			{
				if (_ticksUtc != 0L)
				{
					return TimeSpan.FromTicks(Math.Max(0L, _ticksUtc - DateTime.UtcNow.Ticks));
				}
				return null;
			}
		}

		internal static long TicksUtc => _ticksUtc;

		internal static IDisposable Begin(TimeSpan budget)
		{
			long ticksUtc = _ticksUtc;
			long ticks = DateTime.UtcNow.Add(budget).Ticks;
			_ticksUtc = ((ticksUtc == 0L) ? ticks : Math.Min(ticksUtc, ticks));
			return new Scope(ticksUtc);
		}
	}

	public sealed record StartFailureRecord(int Win32, string Kind, string Message, string Config, DateTime Utc, int Count)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIh());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GII());
			builder.Append(Win32.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ck());
			builder.Append((object?)Kind);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fTa());
			builder.Append((object?)Message);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIi());
			builder.Append((object?)Config);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etH());
			builder.Append(Utc.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kO());
			builder.Append(Count.ToString());
			return true;
		}
	}

	private sealed class HelperRequest
	{
		[JsonPropertyName("request_id")]
		public string RequestId { get; set; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());


		[JsonPropertyName("op")]
		public string Op { get; set; } = string.Empty;


		[JsonPropertyName("rules")]
		public List<HelperRuleDto>? Rules { get; set; }

		[JsonPropertyName("names")]
		public List<string>? Names { get; set; }

		[JsonPropertyName("client_version")]
		public string ClientVersion { get; set; } = AppInfo.Version;


		[JsonPropertyName("services")]
		public List<string>? Services { get; set; }

		[JsonPropertyName("mm_sysresp")]
		public int? MmSysResp { get; set; }

		[JsonPropertyName("mm_netthrottle")]
		public int? MmNetThrottle { get; set; }

		[JsonPropertyName("value")]
		public int? Value { get; set; }

		[JsonPropertyName("policies")]
		public List<string>? Policies { get; set; }

		[JsonPropertyName("pids")]
		public List<int>? Pids { get; set; }

		[JsonPropertyName("pids_flat")]
		public List<int>? PidsFlat { get; set; }

		[JsonPropertyName("tasks")]
		public List<string>? Tasks { get; set; }

		[JsonPropertyName("range")]
		public string? Range { get; set; }

		[JsonPropertyName("from")]
		public long? From { get; set; }

		[JsonPropertyName("to")]
		public long? To { get; set; }

		[JsonPropertyName("arg")]
		public string? Arg { get; set; }

		[JsonPropertyName("wake_time")]
		public string? WakeTime { get; set; }

		[JsonPropertyName("wake_days")]
		public int? WakeDays { get; set; }

		[JsonPropertyName("want_inventory")]
		public bool WantInventory { get; set; }

		[JsonPropertyName("want_partner_snapshot")]
		public bool WantPartnerSnapshot { get; set; }

		[JsonPropertyName("rgb_scene")]
		public RgbSceneDto? RgbScene { get; set; }

		[JsonPropertyName("rgb_lease")]
		public RgbLeaseDto? RgbLease { get; set; }

		[JsonPropertyName("rgb_lcd")]
		public RgbLcdRequestDto? RgbLcd { get; set; }

		[JsonPropertyName("rgb_tl_lcd")]
		public TlLcdRequestDto? TlLcd { get; set; }

		[JsonPropertyName("ps_enabled")]
		public bool? PsEnabled { get; set; }

		[JsonPropertyName("ps_game_active")]
		public bool? PsGameActive { get; set; }

		[JsonPropertyName("ps_game")]
		public string? PsGame { get; set; }

		[JsonPropertyName("ps_game_name")]
		public string? PsGameName { get; set; }

		[JsonPropertyName("ps_games")]
		public List<string>? PsGames { get; set; }

		[JsonPropertyName("ps_manual_up")]
		public double? PsManualUp { get; set; }
	}

	public sealed class PowerInfo
	{
		[JsonPropertyName("id")]
		public string Id { get; set; } = string.Empty;


		[JsonPropertyName("title")]
		public string Title { get; set; } = string.Empty;


		[JsonPropertyName("detail")]
		public string Detail { get; set; } = string.Empty;


		[JsonPropertyName("kind")]
		public string Kind { get; set; } = string.Empty;


		[JsonPropertyName("on")]
		public bool On { get; set; }
	}

	public sealed class NetUsageApp
	{
		[JsonPropertyName("key")]
		public string Key { get; set; } = string.Empty;


		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;


		[JsonPropertyName("exe")]
		public string Exe { get; set; } = string.Empty;


		[JsonPropertyName("publisher")]
		public string Publisher { get; set; } = string.Empty;


		[JsonPropertyName("up")]
		public long Up { get; set; }

		[JsonPropertyName("down")]
		public long Down { get; set; }

		[JsonPropertyName("via")]
		public string Via { get; set; } = string.Empty;

	}

	public sealed class NetUsageLiveRow
	{
		[JsonPropertyName("key")]
		public string Key { get; set; } = string.Empty;


		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;


		[JsonPropertyName("exe")]
		public string Exe { get; set; } = string.Empty;


		[JsonPropertyName("via")]
		public string Via { get; set; } = string.Empty;


		[JsonPropertyName("up10")]
		public long Up10 { get; set; }

		[JsonPropertyName("down10")]
		public long Down10 { get; set; }

		[JsonPropertyName("up60")]
		public long Up60 { get; set; }

		[JsonPropertyName("down60")]
		public long Down60 { get; set; }

		[JsonPropertyName("spark")]
		public long[]? Spark { get; set; }
	}

	public sealed class NetUsagePoint
	{
		[JsonPropertyName("b")]
		public long Bucket { get; set; }

		[JsonPropertyName("up")]
		public long Up { get; set; }

		[JsonPropertyName("down")]
		public long Down { get; set; }
	}

	private sealed class HelperRuleDto
	{
		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;


		[JsonPropertyName("path")]
		public string Path { get; set; } = string.Empty;

	}

	public sealed class ThirdPartyDto
	{
		[JsonPropertyName("key")]
		public string Key { get; set; } = string.Empty;


		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;


		[JsonPropertyName("publisher")]
		public string Publisher { get; set; } = string.Empty;


		[JsonPropertyName("ram")]
		public long RamBytes { get; set; }

		[JsonPropertyName("running")]
		public bool Running { get; set; }

		[JsonPropertyName("risk")]
		public string Risk { get; set; } = string.Empty;


		[JsonPropertyName("why")]
		public string Why { get; set; } = string.Empty;

	}

	public sealed class PsStatusDto
	{
		[JsonPropertyName("enabled")]
		public bool Enabled { get; set; }

		[JsonPropertyName("phase")]
		public string Phase { get; set; } = "idle";

		[JsonPropertyName("note")]
		public string Note { get; set; } = "";

		[JsonPropertyName("vpn")]
		public bool Vpn { get; set; }

		[JsonPropertyName("game_active")]
		public bool GameActive { get; set; }

		[JsonPropertyName("game_name")]
		public string GameName { get; set; } = "";

		[JsonPropertyName("game_exe")]
		public string GameExe { get; set; } = "";

		[JsonPropertyName("rtt_base_ms")]
		public int RttBaseMs { get; set; }

		[JsonPropertyName("rtt_now_ms")]
		public int RttNowMs { get; set; }

		[JsonPropertyName("added_ms")]
		public int AddedMs { get; set; }

		[JsonPropertyName("manual_up_mbps")]
		public double ManualUpMbps { get; set; }

		[JsonPropertyName("manual_locked")]
		public int ManualLocked { get; set; }

		[JsonPropertyName("protected_sec")]
		public int ProtectedSec { get; set; }

		[JsonPropertyName("hogs")]
		public List<PsHogDto>? Hogs { get; set; }

		[JsonPropertyName("history")]
		public List<PsSessionDto>? History { get; set; }
	}

	public sealed class PsHogDto
	{
		[JsonPropertyName("name")]
		public string Name { get; set; } = "";

		[JsonPropertyName("exe")]
		public string Exe { get; set; } = "";

		[JsonPropertyName("down")]
		public double DownMbps { get; set; }

		[JsonPropertyName("up")]
		public double UpMbps { get; set; }

		[JsonPropertyName("state")]
		public string State { get; set; } = "free";

		[JsonPropertyName("cap")]
		public double CapMbps { get; set; }
	}

	public sealed class PsSessionDto
	{
		[JsonPropertyName("game")]
		public string Game { get; set; } = "";

		[JsonPropertyName("ended_ts")]
		public long EndedTs { get; set; }

		[JsonPropertyName("dur_sec")]
		public int DurationSec { get; set; }

		[JsonPropertyName("apps")]
		public List<PsSessionAppDto>? Apps { get; set; }
	}

	public sealed class PsSessionAppDto
	{
		[JsonPropertyName("exe")]
		public string Exe { get; set; } = "";

		[JsonPropertyName("up_b")]
		public long UpBytes { get; set; }

		[JsonPropertyName("down_b")]
		public long DownBytes { get; set; }
	}

	public sealed class HelperResponse
	{
		[JsonPropertyName("pingstab")]
		public PsStatusDto? PingStab { get; set; }

		[JsonPropertyName("ping_tunnel_state")]
		public string? PingTunnelState { get; set; }

		[JsonPropertyName("ping_tunnel_interface_id")]
		public string? PingTunnelInterfaceId { get; set; }

		[JsonPropertyName("ping_tunnel_connected_at")]
		public long PingTunnelConnectedAt { get; set; }

		[JsonPropertyName("ping_routing_modes")]
		public List<string>? PingRoutingModes { get; set; }

		[JsonPropertyName("ping_routing_mode")]
		public string? PingRoutingMode { get; set; }

		[JsonPropertyName("ping_routing_selection_digest")]
		public string? PingRoutingSelectionDigest { get; set; }

		[JsonPropertyName("ping_product_carrier_channel")]
		public string? PingProductCarrierChannel { get; set; }

		[JsonPropertyName("ping_product_management_channel")]
		public string? PingProductManagementChannel { get; set; }

		[JsonPropertyName("pending")]
		public int Pending { get; set; }

		[JsonPropertyName("ok")]
		public bool Ok { get; set; }

		[JsonPropertyName("third_party")]
		public List<ThirdPartyDto>? ThirdParty { get; set; }

		[JsonPropertyName("op")]
		public string? Op { get; set; }

		[JsonPropertyName("applied")]
		public int Applied { get; set; }

		[JsonPropertyName("removed")]
		public int Removed { get; set; }

		[JsonPropertyName("rejected")]
		public int Rejected { get; set; }

		[JsonPropertyName("rule_count")]
		public int RuleCount { get; set; }

		[JsonPropertyName("firewall_access")]
		public bool FirewallAccess { get; set; }

		[JsonPropertyName("error")]
		public string? Error { get; set; }

		[JsonPropertyName("helper_version")]
		public string? HelperVersion { get; set; }

		[JsonPropertyName("services")]
		public List<string>? Services { get; set; }

		[JsonPropertyName("mm_prev_sysresp")]
		public int? MmPrevSysResp { get; set; }

		[JsonPropertyName("mm_prev_netthrottle")]
		public int? MmPrevNetThrottle { get; set; }

		[JsonPropertyName("value")]
		public int? Value { get; set; }

		[JsonPropertyName("supported")]
		public bool Supported { get; set; }

		[JsonPropertyName("device_count")]
		public int DeviceCount { get; set; }

		[JsonPropertyName("clock_min")]
		public int ClockMinKhz { get; set; }

		[JsonPropertyName("clock_max")]
		public int ClockMaxKhz { get; set; }

		[JsonPropertyName("clock_max_hw")]
		public int? ClockMaxHwKhz { get; set; }

		[JsonPropertyName("fail")]
		public string? Fail { get; set; }

		[JsonPropertyName("via")]
		public string? Via { get; set; }

		[JsonPropertyName("gpu_target_count")]
		public int? PhysicalGpuCount { get; set; }

		[JsonPropertyName("reasons")]
		public ulong? Reasons { get; set; }

		[JsonPropertyName("usage")]
		public List<NetUsageApp>? Usage { get; set; }

		[JsonPropertyName("series")]
		public List<NetUsagePoint>? Series { get; set; }

		[JsonPropertyName("live")]
		public List<NetUsageLiveRow>? Live { get; set; }

		[JsonPropertyName("live_slot_sec")]
		public int LiveSlotSec { get; set; }

		[JsonPropertyName("live_rate_sec")]
		public int LiveRateSec { get; set; }

		[JsonPropertyName("tracking")]
		public bool Tracking { get; set; }

		[JsonPropertyName("first")]
		public long? First { get; set; }

		[JsonPropertyName("power_items")]
		public List<PowerInfo>? PowerItems { get; set; }

		[JsonPropertyName("cpu_temp")]
		public float CpuTemp { get; set; }

		[JsonPropertyName("cpu_power")]
		public float CpuPower { get; set; }

		[JsonPropertyName("cpu_clock")]
		public float CpuClock { get; set; }

		[JsonPropertyName("cpu_age_ms")]
		public int? CpuAgeMs { get; set; }

		[JsonPropertyName("cpu_temp_src")]
		public string? CpuTempSrc { get; set; }

		[JsonPropertyName("cpu_power_src")]
		public string? CpuPowerSrc { get; set; }

		[JsonPropertyName("cpu_clock_src")]
		public string? CpuClockSrc { get; set; }

		[JsonPropertyName("cpu_sensors")]
		public List<string>? CpuSensors { get; set; }

		[JsonPropertyName("partner_snapshot")]
		public PartnerSensorSnapshot? PartnerSnapshot { get; set; }

		[JsonPropertyName("gpu_power_pcm")]
		public int GpuPowerPcm { get; set; }

		[JsonPropertyName("gpu_hotspot_c")]
		public float GpuHotspotC { get; set; }

		[JsonPropertyName("power_min_pcm")]
		public int PowerMinPcm { get; set; }

		[JsonPropertyName("power_default_pcm")]
		public int PowerDefaultPcm { get; set; }

		[JsonPropertyName("power_max_pcm")]
		public int PowerMaxPcm { get; set; }

		[JsonPropertyName("fps_alive")]
		public bool FpsAlive { get; set; }

		[JsonPropertyName("fps_lines")]
		public long FpsLines { get; set; }

		[JsonPropertyName("ram")]
		public RamRelease? Ram { get; set; }

		[JsonPropertyName("rgb_status")]
		public RgbStatusDto? RgbStatus { get; set; }

		[JsonPropertyName("rgb_close")]
		public RgbCloseResultDto? RgbClose { get; set; }

		[JsonPropertyName("rgb_lcd")]
		public RgbLcdDto? RgbLcd { get; set; }

		[JsonPropertyName("rgb_tl_lcd")]
		public TlLcdDto? TlLcd { get; set; }
	}

	public sealed class RamRelease
	{
		[JsonPropertyName("total")]
		public long Total { get; set; }

		[JsonPropertyName("before")]
		public long Before { get; set; }

		[JsonPropertyName("after")]
		public long After { get; set; }

		[JsonPropertyName("standby_before")]
		public long StandbyBefore { get; set; } = -1L;


		[JsonPropertyName("standby_after")]
		public long StandbyAfter { get; set; } = -1L;


		[JsonPropertyName("free_before")]
		public long FreeBefore { get; set; } = -1L;


		[JsonPropertyName("free_after")]
		public long FreeAfter { get; set; } = -1L;


		[JsonPropertyName("purged")]
		public bool Purged { get; set; }

		[JsonPropertyName("trimmed")]
		public int Trimmed { get; set; }

		[JsonPropertyName("skipped")]
		public int Skipped { get; set; }

		[JsonPropertyName("failed")]
		public int Failed { get; set; }

		[JsonPropertyName("ms")]
		public int Ms { get; set; }

		[JsonPropertyName("apps")]
		public List<RamReleaseApp> Apps { get; set; } = new List<RamReleaseApp>();


		[JsonPropertyName("skipped_active")]
		public int SkippedActive { get; set; }

		[JsonPropertyName("skipped_regrow")]
		public int SkippedRegrow { get; set; }

		[JsonPropertyName("flushed")]
		public bool Flushed { get; set; }

		[JsonPropertyName("note")]
		public string Note { get; set; } = string.Empty;


		[JsonPropertyName("nonce")]
		public string Nonce { get; set; } = string.Empty;

	}

	public sealed class RamReleaseApp
	{
		[JsonPropertyName("name")]
		public string Name { get; set; } = string.Empty;


		[JsonPropertyName("freed")]
		public long Freed { get; set; }
	}

	public sealed record CpuSensorReading(float Temp, float Power, float Clock, int GpuPowerPcm, int? AgeMs, string? TempSrc, string? PowerSrc, string? ClockSrc, IReadOnlyList<string>? Sensors, float GpuHotspotC = 0f)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIJ());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIj());
			builder.Append(Temp.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DPA());
			builder.Append(Power.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIK());
			builder.Append(Clock.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIk());
			builder.Append(GpuPowerPcm.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cp());
			builder.Append(AgeMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfV());
			builder.Append((object?)TempSrc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gfv());
			builder.Append((object?)PowerSrc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GfW());
			builder.Append((object?)ClockSrc);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cR());
			builder.Append(Sensors);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIL());
			builder.Append(GpuHotspotC.ToString());
			return true;
		}
	}

	public sealed record RgbReply(bool Reached, bool Ok, bool OldHelper, string? Error, RgbStatusDto? Status, RgbCloseResultDto? Close)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIl());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIM());
			builder.Append(Reached.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIm());
			builder.Append(OldHelper.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExN());
			builder.Append(Status);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIN());
			builder.Append(Close);
			return true;
		}
	}

	public sealed record RgbLcdReply(bool Reached, bool Ok, bool OldHelper, string? Error, RgbLcdDto? Lcd)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIn());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIM());
			builder.Append(Reached.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIm());
			builder.Append(OldHelper.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIO());
			builder.Append(Lcd);
			return true;
		}
	}

	public sealed record TlLcdReply(bool Reached, bool Ok, bool OldHelper, string? Error, TlLcdDto? Lcd)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIo());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIM());
			builder.Append(Reached.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgc());
			builder.Append(Ok.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIm());
			builder.Append(OldHelper.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QM());
			builder.Append((object?)Error);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIO());
			builder.Append(Lcd);
			return true;
		}
	}

	private const int ConnectTimeoutMs = 1500;

	private const int ConnectAttempts = 2;

	private const int IoTimeoutMs = 8000;

	private const int AvailabilityCacheSeconds = 30;

	private const int StartAttemptCooldownSeconds = 60;

	private const int ProbeKeepAliveMinutes = 30;

	private readonly object _lock = new object();

	private bool? _available;

	private DateTime _availableCheckedUtc = DateTime.MinValue;

	private DateTime _lastStartAttemptUtc = DateTime.MinValue;

	private string _helperVersion = string.Empty;

	private string _lastError = string.Empty;

	private DateTime _lastProbeLogUtc = DateTime.MinValue;

	private string _lastProbeLogVersion = string.Empty;

	private string _lastProbeFailSig = string.Empty;

	private static readonly object _versionGate = new object();

	private static string _lastKnownVersion = string.Empty;

	private static readonly object _startDiagLock = new object();

	private static StartFailureRecord? _lastStartFailure;

	private static string? _lastStartFailureSig;

	private static readonly object _repairLock = new object();

	private static DateTime _lastRepairUtc = DateTime.MinValue;

	// set when the app begins quitting: after OnyxBgProcesses has stopped the
	// helper service, nothing may bring it back up again
	private static volatile bool _appShuttingDown;

	internal const string OpRgbStatus = "rgb_status";

	internal const string OpRgbApply = "rgb_apply";

	internal const string OpRgbLifecycle = "rgb_lifecycle";

	internal const string OpRgbRescan = "rgb_rescan";

	internal const string OpRgbRamConsent = "rgb_ram_consent";

	internal const string OpRgbRamRoute = "rgb_ram_route";

	internal const string OpRgbConflictClose = "rgb_conflict_close";

	internal const string OpRgbConflictBlock = "rgb_conflict_block";

	internal const string OpRgbLcd = "rgb_lcd";

	internal const string OpRgbTlLcd = "rgb_tl_lcd";

	internal Func<string, int?, HelperResponse?>? HarnessTransport;

	public static string PipeName => InstallationIdentity.Current.PipeName;

	public static string ServiceName => InstallationIdentity.Current.ServiceName;

	internal static double WorstCallSec => 19.0;

	public static string LastKnownHelperVersion
	{
		get
		{
			lock (_versionGate)
			{
				return _lastKnownVersion;
			}
		}
	}

	public string HelperVersion
	{
		get
		{
			lock (_lock)
			{
				if (_helperVersion.Length > 0)
				{
					return _helperVersion;
				}
			}
			return LastKnownHelperVersion;
		}
	}

	public string LastError
	{
		get
		{
			lock (_lock)
			{
				return _lastError;
			}
		}
	}

	public static StartFailureRecord? LastStartFailure
	{
		get
		{
			lock (_startDiagLock)
			{
				return _lastStartFailure;
			}
		}
	}

	public static string LastCoreVia { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public static string LastMemVia { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	public (int Min, int Max) LastLockRange { get; private set; }

	public int? LastMemMaxHwKhz { get; private set; }

	private void CaptureHelperVersion(string? version)
	{
		if (string.IsNullOrWhiteSpace(version))
		{
			return;
		}
		lock (_lock)
		{
			_helperVersion = version;
		}
		lock (_versionGate)
		{
			_lastKnownVersion = version;
		}
	}

	public HelperServiceState GetServiceState()
	{
		try
		{
			using ServiceController serviceController = new ServiceController(ServiceName);
			ServiceControllerStatus status = serviceController.Status;
			HelperServiceState helperServiceState = ((status == ServiceControllerStatus.Running) ? HelperServiceState.Running : HelperServiceState.NotRunning);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbN());
			defaultInterpolatedStringHandler.AppendFormatted(ServiceName);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebn());
			defaultInterpolatedStringHandler.AppendFormatted(status);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(helperServiceState);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return helperServiceState;
		}
		catch (InvalidOperationException)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbN() + ServiceName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbO());
			return HelperServiceState.NotInstalled;
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebo() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.Message);
			return HelperServiceState.Unknown;
		}
	}

	// Called when the app starts quitting (OnyxBgProcesses.ShutdownAll). Any
	// EnsureServiceRunning call still in flight or fired afterwards becomes a
	// no-op so the helper service cannot be restarted behind the exit path.
	public static void BeginAppShutdown()
	{
		_appShuttingDown = true;
	}

	private static string HelperExePath()
	{
		return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "NetworkHelper", "ONYX.NetworkHelper.exe"));
	}

	// A moved copy (or a service registered to an old path) can leave the
	// Windows service pointing at a path that no longer exists: sc start then
	// fails with win32=2 (binary-missing) and the RGB tab shows "Can't reach
	// the ONYX service". The app runs elevated, so repair the registration in
	// place, pointing it at the helper shipped next to this app.
	private static void EnsureServiceRegistered()
	{
		try
		{
			string helperExe = HelperExePath();
			if (!File.Exists(helperExe))
			{
				// no trustworthy binary here to register; keep the registration as-is
				return;
			}
			string registered = HelperServiceDiag.RegisteredExePath() ?? string.Empty;
			if (string.Equals(registered, helperExe, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			lock (_repairLock)
			{
				if ((DateTime.UtcNow - _lastRepairUtc).TotalSeconds < 30.0)
				{
					return;
				}
				_lastRepairUtc = DateTime.UtcNow;
			}
			bool create = registered.Length == 0;
			string scExe = Path.Combine(Environment.SystemDirectory, "sc.exe");
			LogService.Info("NetHelper: service registration is " + (create ? "missing" : ("stale (" + registered + ")")) + " — pointing it at " + helperExe);
			RunSc(ServiceRegistration.Configure(scExe, create ? "create" : "config", ServiceName, helperExe, InstallationIdentity.Current.ServiceDisplayName));
			if (create)
			{
				// match the shipped installers: describe it and auto-restart on crash
				RunSc(scExe, "description", ServiceName, "ONYX privileged RGB and network helper service");
				RunSc(scExe, "failure", ServiceName, "reset=", "86400", "actions=", "restart/5000/restart/10000/restart/30000");
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("NetHelper: service registration repair failed: " + ex.GetType().Name + " — " + ex.Message);
		}
	}

	private static void RunSc(ProcessStartInfo psi)
	{
		using Process? process = Process.Start(psi);
		process?.WaitForExit(5000);
	}

	private static void RunSc(string exe, params string[] args)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(exe)
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden
		};
		foreach (string arg in args)
		{
			processStartInfo.ArgumentList.Add(arg);
		}
		RunSc(processStartInfo);
	}

	private const int ErrorFileNotFound = 2;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool WaitNamedPipe(string name, int timeoutMs);

	// Cheap probe: is any named-pipe server there at all? WaitNamedPipe with a
	// zero timeout returns immediately; ERROR_FILE_NOT_FOUND means no server has
	// created the pipe, so a connect would only burn its full timeout.
	private static bool PipeServerPresent(string pipeName)
	{
		try
		{
			if (WaitNamedPipe("\\\\.\\pipe\\" + pipeName, 0))
			{
				return true;
			}
			return Marshal.GetLastWin32Error() != ErrorFileNotFound;
		}
		catch
		{
			return true;
		}
	}

	public bool EnsureServiceRunning(bool force = false, int waitMs = 8000)
	{
		if (_appShuttingDown)
		{
			return false;
		}
		EnsureServiceRegistered();
		try
		{
			using ServiceController serviceController = new ServiceController(ServiceName);
			ServiceControllerStatus status = serviceController.Status;
			if (status == ServiceControllerStatus.StopPending)
			{
				// an app quit may be racing this start: wait for the stop to finish
				// so Start() below does not throw against a stopping service
				try
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromMilliseconds(waitMs));
				}
				catch
				{
				}
				status = RefreshedStatus(serviceController);
			}
			switch (status)
			{
			case ServiceControllerStatus.Running:
				ClearStartFailure();
				return true;
			case ServiceControllerStatus.StartPending:
				try
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromMilliseconds(waitMs));
				}
				catch
				{
				}
				return RefreshedStatus(serviceController) == ServiceControllerStatus.Running;
			default:
			{
				if (!force)
				{
					lock (_lock)
					{
						if ((DateTime.UtcNow - _lastStartAttemptUtc).TotalSeconds < 60.0)
						{
							return false;
						}
						_lastStartAttemptUtc = DateTime.UtcNow;
					}
				}
				else
				{
					lock (_lock)
					{
						_lastStartAttemptUtc = DateTime.UtcNow;
					}
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbP());
				defaultInterpolatedStringHandler.AppendFormatted(ServiceName);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebp());
				defaultInterpolatedStringHandler.AppendFormatted(status);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbQ());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				serviceController.Start();
				try
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromMilliseconds(waitMs));
				}
				catch
				{
				}
				bool flag = RefreshedStatus(serviceController) == ServiceControllerStatus.Running;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebq() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbR()));
				if (flag)
				{
					ClearStartFailure();
				}
				else
				{
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbS());
					defaultInterpolatedStringHandler.AppendFormatted(waitMs);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uM());
					RecordStartFailure(-1, defaultInterpolatedStringHandler.ToStringAndClear());
				}
				return flag;
			}
			}
		}
		catch (InvalidOperationException ex)
		{
			RecordStartFailure(Win32Of(ex), ex.InnerException?.Message ?? ex.Message);
			return false;
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebs() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex2.Message);
			return false;
		}
	}

	public Task<bool> EnsureServiceRunningAsync(bool force = false, int waitMs = 8000)
	{
		return Task.Run(() => EnsureServiceRunning(force, waitMs));
	}

	internal static int Win32Of(InvalidOperationException ex)
	{
		return (ex.InnerException as Win32Exception)?.NativeErrorCode ?? 0;
	}

	private static void RecordStartFailure(int win32, string message)
	{
		string text = ((win32 < 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbT() : HelperServiceDiag.Token(HelperServiceDiag.Classify(win32)));
		string text2 = HelperServiceDiag.DescribeConfig();
		int num;
		bool flag;
		lock (_startDiagLock)
		{
			StartFailureRecord lastStartFailure = _lastStartFailure;
			num = (((object)lastStartFailure != null && lastStartFailure.Win32 == win32) ? lastStartFailure.Count : 0) + 1;
			_lastStartFailure = new StartFailureRecord(win32, text, message, text2, DateTime.UtcNow, num);
			string text3 = win32 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + text2;
			flag = text3 != _lastStartFailureSig;
			_lastStartFailureSig = text3;
		}
		if (flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebt());
			defaultInterpolatedStringHandler.AppendFormatted(win32);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bkZ());
			defaultInterpolatedStringHandler.AppendFormatted(message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.asa());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(65, 3);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebt());
			defaultInterpolatedStringHandler2.AppendFormatted(win32);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbU());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
	}

	private static void ClearStartFailure()
	{
		StartFailureRecord lastStartFailure;
		lock (_startDiagLock)
		{
			lastStartFailure = _lastStartFailure;
			_lastStartFailure = null;
			_lastStartFailureSig = null;
		}
		if ((object)lastStartFailure != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(73, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebu());
			defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbV());
			defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Win32);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
			defaultInterpolatedStringHandler.AppendFormatted(lastStartFailure.Kind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static ServiceControllerStatus RefreshedStatus(ServiceController sc)
	{
		try
		{
			sc.Refresh();
			return sc.Status;
		}
		catch
		{
			return ServiceControllerStatus.Stopped;
		}
	}

	public Task<HelperResponse?> NetUsageQueryAsync(string range, long? fromUnix = null, long? toUnix = null)
	{
		return SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebv(),
			Range = range,
			From = fromUnix,
			To = toUnix
		});
	}

	public Task<HelperResponse?> NetUsageLiveAsync()
	{
		return SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbW()
		});
	}

	public async Task<bool> NetUsagePurgeAsync()
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiF()
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	private async Task<List<PowerInfo>> PowerItemsAsync(string op)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = op
		}).ConfigureAwait(continueOnCapturedContext: false);
		List<PowerInfo> result;
		if (helperResponse != null && helperResponse.Ok)
		{
			List<PowerInfo> powerItems = helperResponse.PowerItems;
			if (powerItems != null)
			{
				result = powerItems;
				goto IL_00ad;
			}
		}
		result = new List<PowerInfo>();
		goto IL_00ad;
		IL_00ad:
		return result;
	}

	public Task<List<PowerInfo>> SleepBlockersAsync()
	{
		return PowerItemsAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebw());
	}

	public Task<List<PowerInfo>> WakeTimersAsync()
	{
		return PowerItemsAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbX());
	}

	public Task<List<PowerInfo>> WakeDevicesAsync()
	{
		return PowerItemsAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebx());
	}

	public Task<List<PowerInfo>> BootEntriesAsync()
	{
		return PowerItemsAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbY());
	}

	public async Task<(bool Ok, string? Error)> SetDeviceWakeAsync(string deviceName, bool enable)
	{
		return Outcome(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJf(),
			Arg = deviceName,
			Value = (enable ? 1 : 0)
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	private static (bool Ok, string? Error) Outcome(HelperResponse? res)
	{
		return (Ok: res?.Ok ?? false, Error: (res == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eby() : res.Error);
	}

	public async Task<(bool Ok, string? Error)> SetAllowWakeTimersAsync(bool enable)
	{
		(bool, string) result = Outcome(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJE(),
			Value = (enable ? 1 : 0)
		}).ConfigureAwait(continueOnCapturedContext: false));
		if (!result.Item1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJe());
			defaultInterpolatedStringHandler.AppendFormatted(enable);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJF());
			defaultInterpolatedStringHandler.AppendFormatted(result.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return result;
	}

	public async Task<(bool Ok, string? Error)> WakeTaskSetAsync(string id, string time, int days)
	{
		(bool, string) result = Outcome(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJj(),
			Arg = id,
			WakeTime = time,
			WakeDays = days
		}).ConfigureAwait(continueOnCapturedContext: false));
		if (!result.Item1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJK());
			defaultInterpolatedStringHandler.AppendFormatted(id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emG());
			defaultInterpolatedStringHandler.AppendFormatted(time);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.emg());
			defaultInterpolatedStringHandler.AppendFormatted(days);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJk());
			defaultInterpolatedStringHandler.AppendFormatted(result.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return result;
	}

	public async Task<(bool Ok, string? Error)> WakeTaskDeleteAsync(string id)
	{
		(bool, string) result = Outcome(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJh(),
			Arg = id
		}).ConfigureAwait(continueOnCapturedContext: false));
		if (!result.Item1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJI());
			defaultInterpolatedStringHandler.AppendFormatted(id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJi());
			defaultInterpolatedStringHandler.AppendFormatted(result.Item2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return result;
	}

	public async Task<List<string>?> WakeTaskListAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJJ()
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse != null && helperResponse.Ok)
		{
			List<PowerInfo> powerItems = helperResponse.PowerItems;
			if (powerItems != null)
			{
				return (from i in powerItems
					select i.Id into s
					where !string.IsNullOrEmpty(s)
					select s).ToList();
			}
		}
		return null;
	}

	public async Task<bool> RebootToFirmwareAsync(int graceSec)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gii(),
			Value = graceSec
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<bool> BootOnceAsync(string entryId, int graceSec)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIQ(),
			Arg = entryId,
			Value = graceSec
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<(bool Ok, string? Error)> RebootSafeModeAsync(int graceSec)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiI(),
			Value = graceSec
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (Ok: helperResponse?.Ok ?? false, Error: helperResponse?.Error);
	}

	public async Task<bool> IsAvailableAsync(bool forceRefresh = false)
	{
		lock (_lock)
		{
			if (!forceRefresh)
			{
				bool? available = _available;
				if (available.HasValue)
				{
					bool valueOrDefault = available.GetValueOrDefault();
					if ((DateTime.UtcNow - _availableCheckedUtc).TotalSeconds < 30.0)
					{
						return valueOrDefault;
					}
				}
			}
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU()
		}).ConfigureAwait(continueOnCapturedContext: false);
		bool flag = helperResponse != null && helperResponse.Ok && helperResponse.FirewallAccess;
		string helperVersion = HelperVersion;
		bool flag2;
		bool flag3;
		lock (_lock)
		{
			bool num = _available != flag;
			_available = flag;
			_availableCheckedUtc = DateTime.UtcNow;
			if ((helperResponse != null && (!helperResponse.Ok || !helperResponse.FirewallAccess)) ? true : false)
			{
				_lastError = helperResponse?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIZ();
			}
			string text;
			if (!flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
				defaultInterpolatedStringHandler.AppendFormatted(helperResponse?.Ok);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(helperResponse?.FirewallAccess);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc());
				defaultInterpolatedStringHandler.AppendFormatted(helperResponse?.Error);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				text = string.Empty;
			}
			string text2 = text;
			flag2 = !num && string.Equals(helperVersion, _lastProbeLogVersion, StringComparison.Ordinal) && string.Equals(text2, _lastProbeFailSig, StringComparison.Ordinal);
			flag3 = !flag2 || (DateTime.UtcNow - _lastProbeLogUtc).TotalMinutes >= 30.0;
			if (flag3)
			{
				_lastProbeLogUtc = DateTime.UtcNow;
				_lastProbeLogVersion = helperVersion;
				_lastProbeFailSig = text2;
			}
		}
		if (flag)
		{
			if (flag3)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIz() + ((helperVersion.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiA() + helperVersion + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : string.Empty) + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gia() : string.Empty));
			}
		}
		else if (helperResponse != null)
		{
			if (flag3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(58, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiB());
				defaultInterpolatedStringHandler2.AppendFormatted(helperResponse.Ok);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gib());
				defaultInterpolatedStringHandler2.AppendFormatted(helperResponse.FirewallAccess);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiC());
				defaultInterpolatedStringHandler2.AppendFormatted(helperResponse.Error);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
				LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear() + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gia() : string.Empty));
			}
		}
		else if (flag3)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gic());
		}
		return flag;
	}

	public async Task<bool> AddBlockRuleAsync(string ruleName, string exePath)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.azU(),
			Rules = new List<HelperRuleDto>
			{
				new HelperRuleDto
				{
					Name = ruleName,
					Path = exePath
				}
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
		bool num = helperResponse != null && helperResponse.Ok && helperResponse.Applied >= 1;
		if (!num)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIP());
			defaultInterpolatedStringHandler.AppendFormatted(ruleName);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIp());
			defaultInterpolatedStringHandler.AppendFormatted(helperResponse?.Error);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return num;
	}

	public async Task<bool> RemoveRuleAsync(string ruleName)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fQZ(),
			Names = new List<string> { ruleName }
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Removed >= 1;
	}

	public async Task<int> RestoreAllAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiJ()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? helperResponse.Removed : (-1);
	}

	internal static string? SensorDemandArg(int wantGapMs)
	{
		if (wantGapMs <= 0)
		{
			return null;
		}
		return wantGapMs.ToString(CultureInfo.InvariantCulture);
	}

	public async Task<CpuSensorReading?> GetCpuSensorsAsync(int wantGapMs = -1, bool wantInventory = false)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECE(),
			Arg = SensorDemandArg(wantGapMs),
			WantInventory = wantInventory
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? new CpuSensorReading(helperResponse.CpuTemp, helperResponse.CpuPower, helperResponse.CpuClock, helperResponse.GpuPowerPcm, helperResponse.CpuAgeMs, helperResponse.CpuTempSrc, helperResponse.CpuPowerSrc, helperResponse.CpuClockSrc, helperResponse.CpuSensors, helperResponse.GpuHotspotC) : null;
	}

	public async Task<PartnerSensorSnapshot?> PartnerSnapshotAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECE(),
			WantPartnerSnapshot = true
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? helperResponse.PartnerSnapshot : null;
	}

	public async Task<bool> FpsStartAsync(string exeName)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIq(),
			Arg = exeName
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public Task FpsStopAsync()
	{
		return SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EbZ()
		});
	}

	public async Task<(bool Alive, long Lines, string? Fail)?> FpsStatusAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIR()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? new(bool, long, string)?((helperResponse.FpsAlive, helperResponse.FpsLines, helperResponse.Fail)) : null;
	}

	public Task<HelperResponse?> GetStatusAsync(bool verbose = false)
	{
		return SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()
		}, verbose);
	}

	public async Task<List<string>?> StopServicesAsync(IReadOnlyList<string> names)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cD(),
			Services = names.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 5);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJG());
			defaultInterpolatedStringHandler.AppendFormatted(names.Count);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.COu());
			defaultInterpolatedStringHandler.AppendFormatted(helperResponse.Applied);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVb());
			defaultInterpolatedStringHandler.AppendFormatted(helperResponse.Pending);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
			defaultInterpolatedStringHandler.AppendFormatted(helperResponse.Rejected);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJg());
			defaultInterpolatedStringHandler.AppendFormatted(helperResponse.Services?.Count ?? 0);
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return (helperResponse != null && helperResponse.Ok) ? (helperResponse.Services ?? new List<string>()) : null;
	}

	public async Task<bool> StartServicesAsync(IReadOnlyList<string> names)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ce(),
			Services = names.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Rejected == 0;
	}

	public async Task<bool> PolicySetAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return true;
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gig(),
			Policies = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Rejected == 0;
	}

	public async Task<bool> PolicyRestoreAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return true;
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiG(),
			Policies = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Rejected == 0;
	}

	public async Task<bool> TaskDisableAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return true;
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cd(),
			Tasks = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Rejected == 0;
	}

	public async Task<bool> TaskRestoreAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return true;
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cE(),
			Tasks = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return helperResponse != null && helperResponse.Ok && helperResponse.Rejected == 0;
	}

	public async Task<bool> PurgeStandbyAsync()
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiH()
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<RamRelease?> RamReleaseAsync(IReadOnlyList<int> excludePids, IReadOnlyList<int> flatPids, IReadOnlyList<string> excludeNames, bool manual, long nonce)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gih(),
			Pids = excludePids.ToList(),
			PidsFlat = flatPids.ToList(),
			Names = excludeNames.ToList(),
			Arg = (manual ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pr() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKF()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fH() + nonce.ToString(CultureInfo.InvariantCulture)
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? helperResponse.Ram : null;
	}

	public async Task<(bool Ok, int Applied, int Rejected)> PolicySetCountAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return (Ok: true, Applied: 0, Rejected: 0);
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gig(),
			Policies = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse == null) ? (Ok: false, Applied: 0, Rejected: 0) : (Ok: helperResponse.Ok, Applied: helperResponse.Applied, Rejected: helperResponse.Rejected);
	}

	public async Task<(bool Ok, int Applied, int Rejected)> PolicyRestoreCountAsync(IReadOnlyList<string> ids)
	{
		if (ids.Count == 0)
		{
			return (Ok: true, Applied: 0, Rejected: 0);
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiG(),
			Policies = ids.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse == null) ? (Ok: false, Applied: 0, Rejected: 0) : (Ok: helperResponse.Ok, Applied: helperResponse.Applied, Rejected: helperResponse.Rejected);
	}

	public async Task<(bool Ok, int Applied, int Rejected)> SvcStartDisableAsync(IReadOnlyList<string> names)
	{
		if (names.Count == 0)
		{
			return (Ok: true, Applied: 0, Rejected: 0);
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cG(),
			Services = names.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse == null) ? (Ok: false, Applied: 0, Rejected: 0) : (Ok: helperResponse.Ok, Applied: helperResponse.Applied, Rejected: helperResponse.Rejected);
	}

	public async Task<List<ThirdPartyDto>?> ThirdPartyListAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJH()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? helperResponse.ThirdParty : null;
	}

	public async Task<HelperResponse?> PingStabStatusAsync(bool enabled, bool gameActive, string? gameName, string? gameExe, IReadOnlyCollection<string>? protectedExes, double manualUpMbps)
	{
		return await SendAsync(new HelperRequest
		{
			Op = "pingstab_status",
			PsEnabled = enabled,
			PsGameActive = gameActive,
			PsGame = gameExe,
			PsGameName = gameName,
			PsGames = protectedExes?.ToList(),
			PsManualUp = manualUpMbps
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<bool> IfeoBlockAsync(bool on)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = (on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIy() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIY())
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<(bool Ok, int Changed, string? Error)> RtssStatOffAsync(string? exe)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiO(),
			Arg = exe
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (Ok: helperResponse?.Ok ?? false, Changed: helperResponse?.Applied ?? 0, Error: (helperResponse == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC() : helperResponse.Error);
	}

	public async Task<(bool Ok, int Applied)> SvcHostMergeAsync(bool on)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = (on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cf() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ch())
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse == null) ? (Ok: false, Applied: 0) : (Ok: helperResponse.Ok, Applied: helperResponse.Applied);
	}

	public async Task<bool> RestorePointAsync()
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cF()
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<(bool Ok, int Applied, int Rejected)> SvcStartRestoreAsync(IReadOnlyList<string> names)
	{
		if (names.Count == 0)
		{
			return (Ok: true, Applied: 0, Rejected: 0);
		}
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cg(),
			Services = names.ToList()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse == null) ? (Ok: false, Applied: 0, Rejected: 0) : (Ok: helperResponse.Ok, Applied: helperResponse.Applied, Rejected: helperResponse.Rejected);
	}

	public async Task<(bool Ok, int? PrevSysResp, int? PrevNetThrottle)> MmSetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gid()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, PrevSysResp: helperResponse.MmPrevSysResp, PrevNetThrottle: helperResponse.MmPrevNetThrottle) : (Ok: false, PrevSysResp: null, PrevNetThrottle: null);
	}

	public async Task<bool> MmRestoreAsync(int? prevSysResp, int? prevNetThrottle)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiD(),
			MmSysResp = prevSysResp,
			MmNetThrottle = prevNetThrottle
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<(bool Ok, int? Value, bool Supported)> HagsGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIX()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Value: helperResponse.Value, Supported: helperResponse.Supported) : (Ok: false, Value: null, Supported: false);
	}

	public async Task<(bool Ok, string? Error)> HagsSetAsync(int value)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIx(),
			Value = value
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Error: null) : (Ok: false, Error: helperResponse?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC());
	}

	public async Task<(bool Ok, int? Value, int Count)> MsiGpuGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiE()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Value: helperResponse.Value, Count: helperResponse.DeviceCount) : (Ok: false, Value: null, Count: 0);
	}

	public async Task<(bool Ok, int Count, string? Error)> MsiGpuSetAsync(int value)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gie(),
			Value = value
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Count: helperResponse.DeviceCount, Error: null) : (Ok: false, Count: 0, Error: helperResponse?.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC());
	}

	public async Task<(bool Ok, int PrevPcm)> GpuPowerMaxAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIW()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, PrevPcm: helperResponse.Value.GetValueOrDefault()) : (Ok: false, PrevPcm: 0);
	}

	public async Task<(bool Ok, int CurPcm, int MinPcm, int DefPcm, int MaxPcm)> GpuPowerGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIv()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok && helperResponse.PowerDefaultPcm > 0) ? (Ok: true, CurPcm: helperResponse.Value.GetValueOrDefault(), MinPcm: helperResponse.PowerMinPcm, DefPcm: helperResponse.PowerDefaultPcm, MaxPcm: helperResponse.PowerMaxPcm) : (Ok: false, CurPcm: 0, MinPcm: 0, DefPcm: 0, MaxPcm: 0);
	}

	public async Task<bool> GpuPowerSetAsync(int pcm)
	{
		return (await GpuPowerSetExAsync(pcm).ConfigureAwait(continueOnCapturedContext: false)).Item1;
	}

	public async Task<(bool Ok, string Via, int AchievedPcm, string? Fail)> GpuPowerSetExAsync(int pcm)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECa(),
			Value = pcm
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Via: helperResponse.Via ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), AchievedPcm: helperResponse.Value.GetValueOrDefault(), Fail: null) : (Ok: false, Via: helperResponse?.Via ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), AchievedPcm: 0, Fail: helperResponse?.Fail ?? helperResponse?.Error);
	}

	public async Task<(bool Ok, int DeltaKhz, int MinKhz, int MaxKhz, bool Editable, string? Fail)> GpuClockGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL()
		}).ConfigureAwait(continueOnCapturedContext: false);
		string text = helperResponse?.Via;
		if (text != null && text.Length > 0)
		{
			LastCoreVia = text;
		}
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, DeltaKhz: helperResponse.Value.GetValueOrDefault(), MinKhz: helperResponse.ClockMinKhz, MaxKhz: helperResponse.ClockMaxKhz, Editable: helperResponse.Supported, Fail: null) : (Ok: false, DeltaKhz: 0, MinKhz: 0, MaxKhz: 0, Editable: false, Fail: helperResponse?.Fail);
	}

	public async Task<(bool Ok, ulong Reasons, string Via)> GpuThrottleGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIw()
		}).ConfigureAwait(continueOnCapturedContext: false);
		(bool, ulong, string) result;
		if (helperResponse != null && helperResponse.Ok)
		{
			ulong? reasons = helperResponse.Reasons;
			if (reasons.HasValue)
			{
				ulong valueOrDefault = reasons.GetValueOrDefault();
				result = (true, valueOrDefault, helperResponse.Via ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
				goto IL_00da;
			}
		}
		result = (false, 0uL, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		goto IL_00da;
		IL_00da:
		return result;
	}

	public async Task<bool> GpuClockSetAsync(int deltaKhz)
	{
		return (await GpuClockSetExAsync(deltaKhz).ConfigureAwait(continueOnCapturedContext: false)).Item1;
	}

	public async Task<(bool Ok, string? Error)> GpuClockSetExAsync(int deltaKhz)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebz(),
			Value = deltaKhz
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, Error: null) : (Ok: false, Error: helperResponse?.Error ?? helperResponse?.Fail ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIs());
	}

	internal Task<GpuRecoveryMutationResult> GpuClockSetForRecoveryAsync(int deltaKhz)
	{
		return SendGpuRecoveryMutationAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ebz(),
			Value = deltaKhz
		});
	}

	internal Task<GpuRecoveryMutationResult> GpuMemClockSetForRecoveryAsync(int deltaKhz)
	{
		return SendGpuRecoveryMutationAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECA(),
			Value = deltaKhz
		});
	}

	internal Task<GpuRecoveryMutationResult> GpuPowerSetForRecoveryAsync(int pcm)
	{
		return SendGpuRecoveryMutationAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECa(),
			Value = pcm
		});
	}

	internal Task<GpuRecoveryMutationResult> GpuUnlockClockForRecoveryAsync()
	{
		return SendGpuRecoveryMutationAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEo()
		});
	}

	internal async Task<GpuRecoveryMutationResult> GpuLockClockForRecoveryAsync(int mhz)
	{
		try
		{
			HelperResponse helperResponse = await SendAsync(new HelperRequest
			{
				Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIU(),
				Value = mhz
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (helperResponse == null)
			{
				return new GpuRecoveryMutationResult(HasResponse: false, Ok: false, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dga(), null);
			}
			if (helperResponse.Ok)
			{
				LastLockRange = ((helperResponse.ClockMaxKhz > 0) ? (Min: helperResponse.ClockMinKhz, Max: helperResponse.ClockMaxKhz) : (Min: mhz, Max: mhz));
			}
			return new GpuRecoveryMutationResult(HasResponse: true, helperResponse.Ok, helperResponse.Via, helperResponse.Fail, helperResponse.Error, helperResponse.Value);
		}
		catch (Exception ex)
		{
			return new GpuRecoveryMutationResult(HasResponse: false, Ok: false, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIu() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), null);
		}
	}

	private async Task<GpuRecoveryMutationResult> SendGpuRecoveryMutationAsync(HelperRequest request)
	{
		try
		{
			HelperResponse helperResponse = await SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
			return (helperResponse == null) ? new GpuRecoveryMutationResult(HasResponse: false, Ok: false, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dga(), null) : new GpuRecoveryMutationResult(HasResponse: true, helperResponse.Ok, helperResponse.Via, helperResponse.Fail, helperResponse.Error, helperResponse.Value);
		}
		catch (Exception ex)
		{
			return new GpuRecoveryMutationResult(HasResponse: false, Ok: false, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIu() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), null);
		}
	}

	internal async Task<GpuRecoveryClockResult> GpuClockGetForRecoveryAsync()
	{
		try
		{
			HelperResponse helperResponse = await SendAsync(new HelperRequest
			{
				Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEL(),
				Arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIr()
			}).ConfigureAwait(continueOnCapturedContext: false);
			GpuRecoveryClockResult result;
			if (helperResponse != null)
			{
				bool ok = helperResponse.Ok && helperResponse.Value.HasValue;
				int valueOrDefault = helperResponse.Value.GetValueOrDefault();
				string via = helperResponse.Via;
				string fail = helperResponse.Fail;
				string error = helperResponse.Error;
				int? physicalGpuCount = helperResponse.PhysicalGpuCount;
				result = new GpuRecoveryClockResult(HasResponse: true, ok, valueOrDefault, via, fail, error, (physicalGpuCount.HasValue && physicalGpuCount.GetValueOrDefault() > 0) ? helperResponse.PhysicalGpuCount : null);
			}
			else
			{
				result = new GpuRecoveryClockResult(HasResponse: false, Ok: false, 0, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgE(), null);
			}
			return result;
		}
		catch (Exception ex)
		{
			return new GpuRecoveryClockResult(HasResponse: false, Ok: false, 0, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIS() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), null);
		}
	}

	internal async Task<GpuRecoveryClockResult> GpuMemClockGetForRecoveryAsync()
	{
		try
		{
			HelperResponse helperResponse = await SendAsync(new HelperRequest
			{
				Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIV(),
				Arg = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIr()
			}).ConfigureAwait(continueOnCapturedContext: false);
			GpuRecoveryClockResult result;
			if (helperResponse != null)
			{
				bool ok = helperResponse.Ok && helperResponse.Value.HasValue;
				int valueOrDefault = helperResponse.Value.GetValueOrDefault();
				string via = helperResponse.Via;
				string fail = helperResponse.Fail;
				string error = helperResponse.Error;
				int? physicalGpuCount = helperResponse.PhysicalGpuCount;
				result = new GpuRecoveryClockResult(HasResponse: true, ok, valueOrDefault, via, fail, error, (physicalGpuCount.HasValue && physicalGpuCount.GetValueOrDefault() > 0) ? helperResponse.PhysicalGpuCount : null);
			}
			else
			{
				result = new GpuRecoveryClockResult(HasResponse: false, Ok: false, 0, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dgE(), null);
			}
			return result;
		}
		catch (Exception ex)
		{
			return new GpuRecoveryClockResult(HasResponse: false, Ok: false, 0, null, null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIS() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh(), null);
		}
	}

	public async Task<bool> GpuLockClockAsync(int mhz)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIU(),
			Value = mhz
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse != null && helperResponse.Ok)
		{
			LastLockRange = ((helperResponse.ClockMaxKhz > 0) ? (Min: helperResponse.ClockMinKhz, Max: helperResponse.ClockMaxKhz) : (Min: mhz, Max: mhz));
			return true;
		}
		return false;
	}

	public async Task<bool> GpuUnlockClockAsync()
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEo()
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<(bool Ok, int DeltaKhz, int MinKhz, int MaxKhz, bool Editable, string? Fail)> GpuMemClockGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIV()
		}).ConfigureAwait(continueOnCapturedContext: false);
		string text = helperResponse?.Via;
		if (text != null && text.Length > 0)
		{
			LastMemVia = text;
		}
		LastMemMaxHwKhz = ((helperResponse != null && helperResponse.Ok) ? helperResponse.ClockMaxHwKhz : null);
		return (helperResponse != null && helperResponse.Ok) ? (Ok: true, DeltaKhz: helperResponse.Value.GetValueOrDefault(), MinKhz: helperResponse.ClockMinKhz, MaxKhz: helperResponse.ClockMaxKhz, Editable: helperResponse.Supported, Fail: null) : (Ok: false, DeltaKhz: 0, MinKhz: 0, MaxKhz: 0, Editable: false, Fail: helperResponse?.Fail);
	}

	public async Task<bool> GpuMemClockSetAsync(int deltaKhz)
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECA(),
			Value = deltaKhz
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public volatile bool LastFanSetViaNvapi;

	public async Task<bool> GpuFanSetAsync(int percent)
	{
		HelperResponse? r = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIt(),
			Value = percent
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (r == null || !r.Ok)
		{
			LastFanSetViaNvapi = false;
			return false;
		}
		LastFanSetViaNvapi = string.Equals(r.Via, "nvapi", StringComparison.OrdinalIgnoreCase);
		return true;
	}

	public async Task<bool> GpuFanResetAsync()
	{
		return (await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CEl()
		}).ConfigureAwait(continueOnCapturedContext: false))?.Ok ?? false;
	}

	public async Task<int?> GpuFanGetAsync()
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GIT()
		}).ConfigureAwait(continueOnCapturedContext: false);
		return (helperResponse != null && helperResponse.Ok && helperResponse.Supported) ? helperResponse.Value : null;
	}

	private static RgbReply ToRgbReply(HelperResponse? res)
	{
		if (res == null)
		{
			return new RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
		}
		bool oldHelper = !res.Ok && string.Equals(res.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), StringComparison.Ordinal);
		return new RgbReply(Reached: true, res.Ok, oldHelper, res.Ok ? null : (res.Error ?? res.Fail), res.RgbStatus, res.RgbClose);
	}

	public async Task<RgbReply> RgbStatusAsync(RgbLeaseDto? lease)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiN(),
			RgbLease = lease
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbApplyAsync(RgbSceneDto scene)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gij(),
			RgbScene = scene
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbRescanAsync()
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gim()
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbUsbRecoverAsync()
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gim(),
			Value = 2
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbRecoverAsync()
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gim(),
			Value = 1
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbRamRouteAsync(bool aura)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiM(),
			Value = (aura ? 1 : 0)
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbRamConsentAsync(bool on)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gil(),
			Value = (on ? 1 : 0)
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbConflictCloseAsync(int closeId)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gik(),
			Value = closeId
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbReply> RgbConflictBlockAsync(bool on)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiK(),
			Value = (on ? 1 : 0)
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public Task<RgbReply> RgbStatusAsync(RgbLeaseDto? lease, TimeSpan budget)
	{
		using (ThreadDeadline.Begin(budget))
		{
			return RgbStatusAsync(lease);
		}
	}

	public Task<RgbReply> RgbLifecycleAsync(int value, RgbLeaseDto? lease, TimeSpan? budget = null)
	{
		if (value < 1 || value > 3)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lk());
		}
		if (budget.HasValue)
		{
			using (ThreadDeadline.Begin(budget.GetValueOrDefault()))
			{
				return SendRgbLifecycleAsync(value, lease);
			}
		}
		return SendRgbLifecycleAsync(value, lease);
	}

	private async Task<RgbReply> SendRgbLifecycleAsync(int value, RgbLeaseDto? lease)
	{
		return ToRgbReply(await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJd(),
			Value = value,
			RgbLease = lease
		}).ConfigureAwait(continueOnCapturedContext: false));
	}

	public async Task<RgbLcdReply> RgbLcdAsync(RgbLcdRequestDto req)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiL(),
			RgbLcd = req
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse == null)
		{
			return new RgbLcdReply(Reached: false, Ok: false, OldHelper: false, null, null);
		}
		bool oldHelper = !helperResponse.Ok && string.Equals(helperResponse.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), StringComparison.Ordinal);
		return new RgbLcdReply(Reached: true, helperResponse.Ok, oldHelper, helperResponse.Ok ? null : (helperResponse.Error ?? helperResponse.Fail), helperResponse.RgbLcd);
	}

	public async Task<TlLcdReply> RgbTlLcdAsync(TlLcdRequestDto request)
	{
		HelperResponse helperResponse = await SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gin(),
			TlLcd = request
		}).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse == null)
		{
			return new TlLcdReply(Reached: false, Ok: false, OldHelper: false, null, null);
		}
		bool oldHelper = !helperResponse.Ok && string.Equals(helperResponse.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akA(), StringComparison.Ordinal);
		return new TlLcdReply(Reached: true, helperResponse.Ok, oldHelper, helperResponse.Ok ? null : (helperResponse.Error ?? helperResponse.Fail), helperResponse.TlLcd);
	}

	private static bool IsQuietOp(string op)
	{
		bool flag = op.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECB(), StringComparison.Ordinal) || op.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECb(), StringComparison.Ordinal) || op.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECC(), StringComparison.Ordinal) || op.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECc(), StringComparison.Ordinal) || op.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECD(), StringComparison.Ordinal) || op.EndsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECd(), StringComparison.Ordinal);
		if (!flag)
		{
			flag = ((op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy() || op == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECE()) ? true : false);
		}
		return flag;
	}

	private async Task<HelperResponse?> SendAsync(HelperRequest request, bool verbose = false)
	{
		Func<string, int?, HelperResponse> harnessTransport = HarnessTransport;
		if (harnessTransport != null)
		{
			return harnessTransport(request.Op, request.Value);
		}
		if (!(request.Op?.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECB(), StringComparison.Ordinal) ?? false))
		{
			return await SendPhasedAsync(request, verbose).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (GpuWakeHold.SeenNotPowered)
		{
			GpuWakeHold.Touch(request.Op);
		}
		HelperResponse helperResponse = await SendPhasedAsync(request, verbose).ConfigureAwait(continueOnCapturedContext: false);
		if (helperResponse == null || helperResponse.Ok || (!GpuWakeHold.IsNotPowered(helperResponse.Fail) && !GpuWakeHold.IsNotPowered(helperResponse.Error)) || !GpuWakeHold.OnNotPowered(request.Op))
		{
			return helperResponse;
		}
		for (int attempt = 1; attempt <= 2; attempt++)
		{
			if (attempt > 1)
			{
				await Task.Delay(400).ConfigureAwait(continueOnCapturedContext: false);
			}
			helperResponse = await SendPhasedAsync(request, verbose).ConfigureAwait(continueOnCapturedContext: false);
			bool flag = helperResponse != null && !helperResponse.Ok && (GpuWakeHold.IsNotPowered(helperResponse.Fail) || GpuWakeHold.IsNotPowered(helperResponse.Error));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dQC());
			defaultInterpolatedStringHandler.AppendFormatted(request.Op);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gio());
			defaultInterpolatedStringHandler.AppendFormatted(attempt);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiP());
			string text = defaultInterpolatedStringHandler.ToStringAndClear();
			string text2 = ((helperResponse == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiQ() : ((!helperResponse.Ok) ? (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gip() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGE() + (helperResponse.Fail ?? helperResponse.Error) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()));
			LogService.Info(text + text2);
			if (!flag)
			{
				break;
			}
		}
		return helperResponse;
	}

	private async Task<HelperResponse?> SendPhasedAsync(HelperRequest request, bool verbose)
	{
		if (IsQuietOp(request.Op))
		{
			return await SendCoreAsync(request, verbose).ConfigureAwait(continueOnCapturedContext: false);
		}
		string prev = RunMarkerService.CurrentPhase;
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJD() + request.Op);
		try
		{
			return await SendCoreAsync(request, verbose).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			RunMarkerService.SetPhase(prev);
		}
	}

	private async Task<HelperResponse?> SendCoreAsync(HelperRequest request, bool verbose = false)
	{
		string op = request.Op;
		Stopwatch callWatch = Stopwatch.StartNew();
		int operationTimeout = HelperRequestTiming.IoBudgetMs(op, request.Services?.Count ?? 0, request.Tasks?.Count ?? 0);
		long deadlineTicks = ThreadDeadline.TicksUtc;
		for (int attempt = 1; attempt <= 2; attempt++)
		{
			bool dispatched = false;
			int num = Left(1500);
			if (num <= 0)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giq() + op + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiR());
				return null;
			}
			if (!PipeServerPresent(PipeName))
			{
				// no pipe server at all (the helper service is not listening): fail
				// fast instead of burning the connect timeout on every attempt -
				// this is what made tray-quit wait seconds on the restore calls
				MarkUnavailable("pipe_not_listening", op);
				return null;
			}
			try
			{
				using NamedPipeClientStream pipe = new NamedPipeClientStream(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd(), PipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
				if (verbose || attempt > 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 4);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gir());
					defaultInterpolatedStringHandler.AppendFormatted(attempt);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL());
					defaultInterpolatedStringHandler.AppendFormatted(2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECf());
					defaultInterpolatedStringHandler.AppendFormatted(PipeName);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiS());
					defaultInterpolatedStringHandler.AppendFormatted(op);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				using CancellationTokenSource connectCts = new CancellationTokenSource(num);
				await pipe.ConnectAsync(connectCts.Token).ConfigureAwait(continueOnCapturedContext: false);
				try
				{
					pipe.ReadMode = PipeTransmissionMode.Message;
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gis() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiT());
				}
				if (verbose)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(40, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Git());
					defaultInterpolatedStringHandler2.AppendFormatted(PipeName);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiS());
					defaultInterpolatedStringHandler2.AppendFormatted(op);
					defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
					LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
				using CancellationTokenSource ioCts = new CancellationTokenSource(Math.Max(250, Left(operationTimeout)));
				byte[] array = JsonSerializer.SerializeToUtf8Bytes(request);
				dispatched = true;
				await pipe.WriteAsync(array, ioCts.Token).ConfigureAwait(continueOnCapturedContext: false);
				await pipe.FlushAsync(ioCts.Token).ConfigureAwait(continueOnCapturedContext: false);
				using MemoryStream ms = new MemoryStream();
				byte[] buffer = new byte[16384];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3;
				while (true)
				{
					int num2 = await pipe.ReadAsync(buffer, ioCts.Token).ConfigureAwait(continueOnCapturedContext: false);
					if (num2 <= 0)
					{
						break;
					}
					ms.Write(buffer, 0, num2);
					if (pipe.ReadMode == PipeTransmissionMode.Message && !pipe.IsMessageComplete)
					{
						continue;
					}
					try
					{
						HelperResponse helperResponse = JsonSerializer.Deserialize<HelperResponse>(ms.ToArray());
						if (helperResponse != null)
						{
							lock (_lock)
							{
								_lastError = helperResponse.Error ?? string.Empty;
							}
							CaptureHelperVersion(helperResponse.HelperVersion);
							if (callWatch.ElapsedMilliseconds >= 1000 || !helperResponse.Ok || helperResponse.Rejected > 0 || helperResponse.Pending > 0)
							{
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(83, 8);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiU());
								defaultInterpolatedStringHandler3.AppendFormatted(request.RequestId);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKo());
								defaultInterpolatedStringHandler3.AppendFormatted(op);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf());
								defaultInterpolatedStringHandler3.AppendFormatted(callWatch.ElapsedMilliseconds);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giu());
								defaultInterpolatedStringHandler3.AppendFormatted(operationTimeout);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LY());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Applied);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EVb());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Pending);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drA());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Rejected);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eO());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Ok);
								LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
							}
							if (verbose)
							{
								defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(40, 4);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiV());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Op);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giv());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Ok);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiW());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.FirewallAccess);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiC());
								defaultInterpolatedStringHandler3.AppendFormatted(helperResponse.Error);
								defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
								LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
							}
							return helperResponse;
						}
					}
					catch (JsonException)
					{
					}
				}
				defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(91, 2);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giw());
				defaultInterpolatedStringHandler3.AppendFormatted(op);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiX());
				defaultInterpolatedStringHandler3.AppendFormatted(ms.Length);
				defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vH());
				LogService.Warn(defaultInterpolatedStringHandler3.ToStringAndClear());
				MarkUnavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gix());
				return null;
			}
			catch (OperationCanceledException)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4;
				if (HelperRequestTiming.MayRetry(dispatched, attempt))
				{
					defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(65, 2);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiY());
					defaultInterpolatedStringHandler4.AppendFormatted(attempt);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giy());
					defaultInterpolatedStringHandler4.AppendFormatted(op);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GiZ());
					LogService.Warn(defaultInterpolatedStringHandler4.ToStringAndClear());
					continue;
				}
				defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(82, 6);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giz());
				defaultInterpolatedStringHandler4.AppendFormatted(request.RequestId);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aKo());
				defaultInterpolatedStringHandler4.AppendFormatted(op);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf());
				defaultInterpolatedStringHandler4.AppendFormatted(callWatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Giu());
				defaultInterpolatedStringHandler4.AppendFormatted(operationTimeout);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJA());
				defaultInterpolatedStringHandler4.AppendFormatted(dispatched);
				defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJa());
				defaultInterpolatedStringHandler4.AppendFormatted(dispatched ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJB());
				LogService.Warn(defaultInterpolatedStringHandler4.ToStringAndClear());
				if (dispatched)
				{
					lock (_lock)
					{
						_lastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJb();
					}
				}
				else
				{
					MarkUnavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJC(), op);
				}
				return null;
			}
			catch (System.TimeoutException)
			{
				if (HelperRequestTiming.MayRetry(dispatched, attempt))
				{
					continue;
				}
				MarkUnavailable(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJC(), op);
				return null;
			}
			catch (Exception ex5)
			{
				NetworkHelperClient networkHelperClient = this;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(7, 3);
				defaultInterpolatedStringHandler5.AppendFormatted(ex5.GetType().Name);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJc());
				defaultInterpolatedStringHandler5.AppendFormatted((uint)ex5.HResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler5.AppendFormatted(ex5.Message);
				networkHelperClient.MarkUnavailable(defaultInterpolatedStringHandler5.ToStringAndClear(), op);
				return null;
			}
		}
		return null;
		int Left(int cap)
		{
			if (deadlineTicks != 0L)
			{
				return (int)Math.Min(cap, Math.Max(0L, (deadlineTicks - DateTime.UtcNow.Ticks) / 10000));
			}
			return cap;
		}
	}

	private void MarkUnavailable(string reason, string? op = null)
	{
		lock (_lock)
		{
			_available = false;
			_availableCheckedUtc = DateTime.UtcNow;
			_lastError = reason;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECe());
		defaultInterpolatedStringHandler.AppendFormatted(reason);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		defaultInterpolatedStringHandler.AppendFormatted((op == null) ? string.Empty : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECF() + op + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj()));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECf());
		defaultInterpolatedStringHandler.AppendFormatted(PipeName);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECG());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	internal Task<HelperResponse?> PingTunnelAsync(string operation, string owner, long expires = 0L, PingConnection? connection = null, string? trace = null)
	{
		bool flag = ReleaseIdentity.Current.Edition != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc();
		if (!flag)
		{
			flag = (!(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zU()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BxN()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iy()) && !(operation == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq())) || 1 == 0;
		}
		if (flag)
		{
			return Task.FromResult<HelperResponse>(null);
		}
		string arg = JsonSerializer.Serialize(new
		{
			owner = owner,
			expires = expires,
			host = connection?.Host,
			port = connection?.Port,
			profile = connection?.ProfileBase64,
			trace = trace
		});
		return SendAsync(new HelperRequest
		{
			Op = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ECg() + operation,
			Arg = arg
		});
	}
}
