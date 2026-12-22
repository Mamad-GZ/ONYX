using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbSceneDto
{
	[JsonPropertyName("v")]
	public int V { get; set; } = 1;


	[JsonPropertyName("rev")]
	public long Rev { get; set; }

	[JsonPropertyName("on")]
	public bool On { get; set; } = true;


	[JsonPropertyName("sleep_off")]
	public bool SleepOff { get; set; } = true;


	[JsonPropertyName("system_power")]
	public bool SystemPower { get; set; }

	[JsonPropertyName("looks")]
	public Dictionary<string, RgbLookDto>? Looks { get; set; }

	[JsonPropertyName("dev_on")]
	public Dictionary<string, bool>? DevOn { get; set; }

	[JsonPropertyName("prem")]
	public RgbPremDto? Prem { get; set; }

	[JsonPropertyName("prem_until")]
	public long PremUntilUnix { get; set; }

	[JsonPropertyName("smooth")]
	public bool? Smooth { get; set; }

	[JsonPropertyName("argb_leds")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, int>? ArgbLeds { get; set; }

	[JsonPropertyName("argb_segments")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, List<RgbArgbSegmentDto>>? ArgbSegments { get; set; }

	[JsonPropertyName("dev_opt")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public Dictionary<string, string>? DevOpt { get; set; }

	[JsonPropertyName("mine")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public List<RgbMineDto>? Mine { get; set; }

	[JsonPropertyName("power_fx")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? PowerFx { get; set; }
}
