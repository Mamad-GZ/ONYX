using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbStrimerDeviceDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("kind")]
	public string Kind { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("lanes")]
	public int Lanes { get; set; }

	[JsonPropertyName("ledsPerLane")]
	public int LedsPerLane { get; set; }
}
