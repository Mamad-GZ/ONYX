using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingAppsListResponse : SimpleResponse
{
	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }

	[JsonPropertyName("capability")]
	public int Capability { get; set; }

	[JsonPropertyName("apps")]
	public List<GamingAppDto>? Apps { get; set; }
}
