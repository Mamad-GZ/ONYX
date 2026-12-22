using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ONYX.Rgb;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class RgbProtocolSuite : IRgbSelftestSuite
{
	private static readonly string[] RgbOps = new string[5] { "rgb_status", "rgb_apply", "rgb_rescan", "rgb_ram_consent", "rgb_conflict_close" };

	public string Name => "rgb-protocol";

	public int Order => 12;

	public RgbHostKind Host => RgbHostKind.Helper;

	public void Run(RgbTest t)
	{
		t.Eq("ops/wire-names", "rgb_status,rgb_apply,rgb_rescan,rgb_ram_consent,rgb_conflict_close", string.Join(",", RgbOps));
		t.Check("ops/valid-has-five", RgbOps.All(HelperProtocol.IsValidOp));
		t.Check("ops/ram-route-valid-state-changing-and-visible", HelperProtocol.IsValidOp("rgb_ram_route") && !HelperProtocol.IsReadOnlyOp("rgb_ram_route") && !HelperProtocol.IsChattyPollOp("rgb_ram_route") && !HelperProtocol.IsSuccessSilentOp("rgb_ram_route"));
		t.Check("ops/none-read-only", !RgbOps.Any(HelperProtocol.IsReadOnlyOp));
		t.Check("ops/status-is-chatty", HelperProtocol.IsChattyPollOp("rgb_status"));
		t.Check("ops/state-changing-not-chatty", !RgbOps.Skip(1).Any(HelperProtocol.IsChattyPollOp));
		t.Check("ops/apply-success-silent-not-chatty", HelperProtocol.IsSuccessSilentOp("rgb_apply") && !HelperProtocol.IsChattyPollOp("rgb_apply") && HelperProtocol.IsSuccessSilentOp("rgb_status"));
		t.Check("ops/user-clicks-not-success-silent", !HelperProtocol.IsSuccessSilentOp("rgb_rescan") && !HelperProtocol.IsSuccessSilentOp("rgb_ram_consent") && !HelperProtocol.IsSuccessSilentOp("rgb_conflict_close"));
		t.Check("ops/steady-failure-only-polls-unavailable", HelperProtocol.IsSteadyFailure("rgb_status", "rgb_unavailable") && HelperProtocol.IsSteadyFailure("rgb_apply", "rgb_unavailable") && !HelperProtocol.IsSteadyFailure("rgb_rescan", "rgb_unavailable") && !HelperProtocol.IsSteadyFailure("rgb_status", "rgb_internal") && !HelperProtocol.IsSteadyFailure("rgb_apply", "bad_scene:x"));
		t.Check("ops/unknown-rgb-op-invalid", !HelperProtocol.IsValidOp("rgb_raw") && !HelperProtocol.IsValidOp("rgb_save"));
		RgbSceneDto rgbSceneDto = RgbScene.Default.ToDto();
		rgbSceneDto.Rev = 12L;
		rgbSceneDto.PremUntilUnix = 1790000000L;
		rgbSceneDto.Prem = new RgbPremDto
		{
			Active = "onyx",
			Bright = 60,
			Cfg = new Dictionary<string, RgbPremCfgDto> { ["onyx"] = new RgbPremCfgDto
			{
				Speed = 40,
				Dir = "u"
			} }
		};
		RoundTrip(t, "dto/scene", rgbSceneDto);
		RoundTrip(t, "dto/look", new RgbLookDto
		{
			Fx = "wave",
			Color = "#010203",
			Bright = 1,
			Speed = 2
		});
		RoundTrip(t, "dto/prem", rgbSceneDto.Prem);
		RoundTrip(t, "dto/prem-cfg", new RgbPremCfgDto
		{
			Speed = 3,
			Dir = ""
		});
		RoundTrip(t, "dto/lease", new RgbLeaseDto
		{
			Game = true,
			GpuBusy = false
		});
		RgbStatusDto rgbStatusDto = new RgbStatusDto
		{
			Rev = 5L,
			EpochMs = 1790000000123L,
			Policy = "animate",
			LeaseOk = true,
			Configured = true,
			Scanned = true,
			Scanning = false,
			OffReason = null,
			Transports = new RgbTransportsDto
			{
				Hid = "ok",
				Smbus = "not_ddr4",
				Nvapi = "session0_denied"
			},
			Ram = new RgbRamDto
			{
				Consent = true,
				Smbios = "corsair_ddr5",
				Sticks = 0,
				Slots = new List<int>()
			},
			Groups = new List<RgbGroupDto>
			{
				new RgbGroupDto
				{
					Id = "argb",
					Name = "ARGB",
					Count = 3,
					Kind = "headers",
					Anim = "full",
					Fps = 30,
					Leds = "multi",
					State = "ok"
				}
			},
			Devices = new List<RgbDeviceDto>
			{
				new RgbDeviceDto
				{
					Id = "aura:19af:0",
					Family = "AuraUsb",
					Brand = "asus",
					Name = "Aura",
					Groups = new List<string> { "mb", "argb" },
					State = "owned",
					Reason = null
				}
			},
			ConflictSources = new List<string> { "C1" },
			Conflict = new RgbConflictDto
			{
				Src = "C1",
				Name = "Armoury Crate",
				CloseId = 1,
				Devices = new List<string> { "mb", "argb" }
			}
		};
		RoundTrip(t, "dto/status", rgbStatusDto);
		rgbStatusDto.RecoveryAvailable = true;
		string text = JsonSerializer.Serialize(rgbStatusDto, Info<RgbStatusDto>());
		t.Check("recovery/status-capability-is-pinned-and-roundtrips", text.Contains("\"recovery_available\":true", StringComparison.Ordinal) && (JsonSerializer.Deserialize(text, Info<RgbStatusDto>())?.RecoveryAvailable ?? false));
		HelperRequest helperRequest = JsonSerializer.Deserialize(JsonSerializer.Serialize(new HelperRequest
		{
			Op = "rgb_rescan",
			Value = 1
		}, Info<HelperRequest>()), Info<HelperRequest>());
		t.Check("recovery/explicit-intent-uses-existing-state-changing-op", helperRequest?.Op == "rgb_rescan" && helperRequest.Value == 1 && !HelperProtocol.IsReadOnlyOp(helperRequest.Op));
		RoundTrip(t, "dto/transports", rgbStatusDto.Transports);
		RoundTrip(t, "dto/ram", rgbStatusDto.Ram);
		RoundTrip(t, "dto/group", rgbStatusDto.Groups[0]);
		RoundTrip(t, "dto/device", rgbStatusDto.Devices[0]);
		RoundTrip(t, "dto/conflict", rgbStatusDto.Conflict);
		RoundTrip(t, "dto/close-result", new RgbCloseResultDto
		{
			Found = new List<string> { "RGBFusion" },
			Stopped = new List<string>(),
			Terminated = new List<string> { "RGBFusion" },
			CameBack = true
		});
		HelperRequest value = new HelperRequest
		{
			Op = "rgb_apply",
			RgbScene = rgbSceneDto,
			RgbLease = new RgbLeaseDto
			{
				Game = false,
				GpuBusy = true
			},
			Value = 1
		};
		string text2 = RoundTrip(t, "request/rgb-fields", value);
		t.Check("request/pinned-keys", text2.Contains("\"rgb_scene\":", StringComparison.Ordinal) && text2.Contains("\"rgb_lease\":", StringComparison.Ordinal));
		HelperRequest helperRequest2 = JsonSerializer.Deserialize(text2, Info<HelperRequest>());
		t.Check("request/scene-survives-and-validates", helperRequest2?.RgbScene != null && RgbSceneValidator.TryParse(helperRequest2.RgbScene, new DateTime(2026, 9, 26, 0, 0, 0, DateTimeKind.Utc), out RgbScene scene, out string _) && scene.PremActive == "onyx" && scene.Rev == 12);
		HelperResponse value2 = new HelperResponse
		{
			Ok = true,
			Op = "rgb_status",
			RgbStatus = rgbStatusDto,
			RgbClose = new RgbCloseResultDto
			{
				CameBack = false
			}
		};
		string text3 = RoundTrip(t, "response/rgb-fields", value2);
		t.Check("response/pinned-keys", text3.Contains("\"rgb_status\":", StringComparison.Ordinal) && text3.Contains("\"rgb_close\":", StringComparison.Ordinal));
		HelperRequest helperRequest3 = JsonSerializer.Deserialize("{\"op\":\"status\"}", Info<HelperRequest>());
		t.Check("request/old-client-without-rgb-fields", helperRequest3 != null && helperRequest3.RgbScene == null && helperRequest3.RgbLease == null);
	}

	private static JsonTypeInfo<T> Info<T>()
	{
		return (JsonTypeInfo<T>)HelperJsonContext.Default.GetTypeInfo(typeof(T));
	}

	private static string RoundTrip<T>(RgbTest t, string row, T value)
	{
		string text = "";
		string text2 = "";
		bool ok = false;
		try
		{
			JsonTypeInfo<T> jsonTypeInfo = Info<T>();
			text = JsonSerializer.Serialize(value, jsonTypeInfo);
			text2 = JsonSerializer.Serialize(JsonSerializer.Deserialize(text, jsonTypeInfo), jsonTypeInfo);
			ok = text == text2 && text.Length > 2;
		}
		catch (Exception ex)
		{
			text2 = ex.GetType().Name + ": " + ex.Message;
		}
		t.Check(row, ok, text + " <> " + text2);
		return text;
	}
}
