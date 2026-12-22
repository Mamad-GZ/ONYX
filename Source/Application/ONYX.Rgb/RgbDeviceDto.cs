using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbDeviceDto
{
	[JsonPropertyName("id")]
	public string? Id { get; set; }

	[JsonPropertyName("family")]
	public string? Family { get; set; }

	[JsonPropertyName("brand")]
	public string? Brand { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("groups")]
	public List<string>? Groups { get; set; }

	[JsonPropertyName("state")]
	public string? State { get; set; }

	[JsonPropertyName("reason")]
	public string? Reason { get; set; }

	[JsonPropertyName("argb_headers")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<RgbArgbHeaderDto>? ArgbHeaders { get; set; }

	[JsonPropertyName("fans")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public RgbFanDto? Fans { get; set; }

	[JsonPropertyName("zone_keys")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<string>? ZoneKeys { get; set; }

	[JsonPropertyName("zone_groups")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, string>? ZoneGroups { get; set; }

	[JsonPropertyName("native_meteor")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool NativeMeteor { get; set; }

	[JsonPropertyName("native_wave")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool NativeWave { get; set; }
}
