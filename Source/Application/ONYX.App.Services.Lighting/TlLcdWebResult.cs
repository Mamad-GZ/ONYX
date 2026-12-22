using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdWebResult
{
	[JsonPropertyName("seq")]
	public long Seq { get; set; }

	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("act")]
	public string? Act { get; set; }

	[JsonPropertyName("ids")]
	public List<string> Ids { get; set; } = new List<string>();

}
