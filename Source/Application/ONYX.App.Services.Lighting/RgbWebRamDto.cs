using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbWebRamDto
{
	[JsonPropertyName("route")]
	public string Route { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();


	[JsonPropertyName("auraAvailable")]
	public bool AuraAvailable { get; set; }

	[JsonPropertyName("routeBusy")]
	public bool RouteBusy { get; set; }

	[JsonPropertyName("routeIssue")]
	public string? RouteIssue { get; set; }

	[JsonPropertyName("consent")]
	public bool Consent { get; set; }

	[JsonPropertyName("smbios")]
	public string Smbios { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();


	[JsonPropertyName("needsConsent")]
	public bool NeedsConsent { get; set; }

	[JsonPropertyName("tripped")]
	public bool Tripped { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

}
