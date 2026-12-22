using System.Collections.Generic;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbRamDto
{
	[JsonPropertyName("aura_scope")]
	public int? AuraScope { get; set; }

	[JsonPropertyName("route")]
	public string Route { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();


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
