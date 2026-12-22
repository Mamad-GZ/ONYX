using System.Collections.Generic;
using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdWebState
{
	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("devices")]
	public List<TlLcdWebDevice> Devices { get; set; } = new List<TlLcdWebDevice>();


	[JsonPropertyName("metrics")]
	public List<TlLcdWebMetric> Metrics { get; set; } = new List<TlLcdWebMetric>();


	[JsonPropertyName("order")]
	public List<string> Order { get; set; } = new List<string>();


	[JsonPropertyName("result")]
	public TlLcdWebResult Result { get; set; } = new TlLcdWebResult();


	[JsonPropertyName("busy")]
	public bool Busy { get; set; }

	[JsonPropertyName("library")]
	public List<TlLcdLibraryItem> Library { get; set; } = new List<TlLcdLibraryItem>();


	[JsonPropertyName("presets")]
	public List<TlLcdLibraryItem> Presets { get; set; } = new List<TlLcdLibraryItem>();


	[JsonPropertyName("groups")]
	public List<TlLcdGroupDto> Groups { get; set; } = new List<TlLcdGroupDto>();


	[JsonPropertyName("controllers")]
	public List<TlLcdControllerDto> Controllers { get; set; } = new List<TlLcdControllerDto>();


	[JsonPropertyName("mediaPreview")]
	public TlLcdMediaPreview? MediaPreview { get; set; }

	[JsonPropertyName("progress")]
	public TlLcdProgress? Progress { get; set; }
}
