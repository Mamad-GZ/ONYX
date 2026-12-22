using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbRamDto
{
	[JsonPropertyName("aura_scope")]
	public int? AuraScope { get; set; }

	[JsonPropertyName("route")]
	public string Route { get; set; } = "direct";

	[JsonPropertyName("route_ready")]
	public bool RouteReady { get; set; }

	[JsonPropertyName("route_issue")]
	public string? RouteIssue { get; set; }

	[JsonPropertyName("aura_available")]
	public bool AuraAvailable { get; set; }

	[JsonPropertyName("consent")]
	public bool Consent { get; set; }

	[JsonPropertyName("tripped")]
	public bool Tripped { get; set; }

	[JsonPropertyName("smbios")]
	public string? Smbios { get; set; }

	[JsonPropertyName("sticks")]
	public int Sticks { get; set; }

	[JsonPropertyName("slots")]
	public List<int>? Slots { get; set; }
}
