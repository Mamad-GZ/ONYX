using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdLibraryItem
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("kind")]
	public string Kind { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("url")]
	public string Url { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("previewUrl")]
	public string? PreviewUrl { get; set; }

	[JsonPropertyName("previewFile")]
	public string? PreviewFile { get; set; }

	[JsonPropertyName("file")]
	public string File { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("thumb")]
	public string? Thumb { get; set; }

	[JsonPropertyName("width")]
	public int? Width { get; set; }

	[JsonPropertyName("height")]
	public int? Height { get; set; }

	[JsonPropertyName("duration")]
	public double? Duration { get; set; }
}
