using System.Collections.Generic;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdDto
{
	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("fans")]
	public List<TlLcdFanDto> Fans { get; set; } = new List<TlLcdFanDto>();


	[JsonPropertyName("groups")]
	public List<TlLcdGroupDto> Groups { get; set; } = new List<TlLcdGroupDto>();


	[JsonPropertyName("controllers")]
	public List<TlLcdControllerDto> Controllers { get; set; } = new List<TlLcdControllerDto>();

}
