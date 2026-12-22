using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingSetResponse : SimpleResponse
{
	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }

	[JsonPropertyName("capability")]
	public int Capability { get; set; }
}
