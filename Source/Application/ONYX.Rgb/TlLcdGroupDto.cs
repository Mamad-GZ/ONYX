using System.Collections.Generic;
using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdGroupDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Po();


	[JsonPropertyName("layout")]
	public string Layout { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PP();


	[JsonPropertyName("members")]
	public List<string> Members { get; set; } = new List<string>();


	[JsonPropertyName("position_ms")]
	public long PositionMs { get; set; }

	[JsonPropertyName("duration_ms")]
	public long DurationMs { get; set; }

	[JsonPropertyName("speed")]
	public double Speed { get; set; } = 1.0;


	[JsonPropertyName("loop")]
	public bool Loop { get; set; } = true;


	[JsonPropertyName("job")]
	public TlLcdJobDto? Job { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }
}
