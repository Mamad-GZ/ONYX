using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionListResponse : SimpleResponse
{
	[JsonPropertyName("devices")]
	public List<SessionDeviceDto>? Devices { get; set; }

	[JsonPropertyName("sessions")]
	public List<SessionRowDto>? Sessions { get; set; }
}
