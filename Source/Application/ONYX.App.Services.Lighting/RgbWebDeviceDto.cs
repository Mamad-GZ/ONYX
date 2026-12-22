using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbWebDeviceDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("count")]
	public int Count { get; set; }

	[JsonPropertyName("kind")]
	public string Kind { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("on")]
	public bool On { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();


	[JsonPropertyName("issue")]
	public string? Issue { get; set; }

	[JsonPropertyName("anim")]
	public string Anim { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HT();


	[JsonPropertyName("leds")]
	public string Leds { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exk();


	[JsonPropertyName("fps")]
	public int Fps { get; set; }
}
