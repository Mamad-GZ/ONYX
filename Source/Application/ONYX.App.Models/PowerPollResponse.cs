using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class PowerPollResponse : SimpleResponse
{
	[JsonPropertyName("command")]
	public PowerCommandDto? Command { get; set; }
}
