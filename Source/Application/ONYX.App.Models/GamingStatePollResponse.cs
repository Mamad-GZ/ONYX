using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GamingStatePollResponse : SimpleResponse
{
	[JsonPropertyName("gaming")]
	public GamingStateDto? Gaming { get; set; }
}
