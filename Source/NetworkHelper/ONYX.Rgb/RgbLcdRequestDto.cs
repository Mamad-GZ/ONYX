using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLcdRequestDto
{
	[JsonPropertyName("temporary_service_consent")]
	public bool TemporaryServiceConsent { get; set; }

	[JsonPropertyName("expected_family")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ExpectedFamily { get; set; }

	[JsonPropertyName("expected_target")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ExpectedTarget { get; set; }

	[JsonPropertyName("expected_control_epoch")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public long? ExpectedControlEpoch { get; set; }

	[JsonPropertyName("expected_control_instance")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? ExpectedControlInstance { get; set; }

	[JsonPropertyName("act")]
	public string? Act { get; set; }

	[JsonPropertyName("type")]
	public string? Type { get; set; }

	[JsonPropertyName("slot")]
	public int Slot { get; set; }

	[JsonPropertyName("size")]
	public int Size { get; set; }

	[JsonPropertyName("seq")]
	public int Seq { get; set; }

	[JsonPropertyName("data")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public byte[]? Data { get; set; }

	[JsonPropertyName("value")]
	public int Value { get; set; }

	[JsonPropertyName("items")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<RgbLcdSysItemDto>? Items { get; set; }

	[JsonPropertyName("dc")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public RgbLcdDcDto? Dc { get; set; }
}
