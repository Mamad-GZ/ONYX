using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdFileDto
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("slot")]
	public int Slot { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("thumb")]
	public string? Thumb { get; set; }

	[JsonPropertyName("kb")]
	public int Kb { get; set; }
}
