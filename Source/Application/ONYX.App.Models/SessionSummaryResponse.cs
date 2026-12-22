using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionSummaryResponse : SimpleResponse
{
	[JsonPropertyName("devices")]
	public List<SessionDeviceDto>? Devices { get; set; }

	[JsonPropertyName("games")]
	public List<SessionGameDto>? Games { get; set; }
}
