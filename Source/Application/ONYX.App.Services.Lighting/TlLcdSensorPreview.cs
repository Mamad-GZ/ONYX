using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdSensorPreview
{
	[JsonPropertyName("metric")]
	public string Metric { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("label")]
	public string Label { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("value")]
	public string Value { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nf();


	[JsonPropertyName("unit")]
	public string Unit { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("caption")]
	public string Caption { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("fraction")]
	public float Fraction { get; set; }
}
