using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class RgbLcdJobDto
{
	[JsonPropertyName("act")]
	public string Act { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("running")]
	public bool Running { get; set; }

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("err")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Err { get; set; }

	[JsonPropertyName("pct")]
	public int Pct { get; set; }

	[JsonPropertyName("type")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Type { get; set; }

	[JsonPropertyName("slot")]
	public int Slot { get; set; } = -1;


	[JsonPropertyName("id")]
	public int Id { get; set; }
}
