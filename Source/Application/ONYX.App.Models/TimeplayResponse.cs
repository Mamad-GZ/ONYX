using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class TimeplayResponse : SimpleResponse
{
	[JsonPropertyName("games")]
	public List<TimeplayGameDto>? Games { get; set; }

	[JsonPropertyName("total_seconds")]
	public long TotalSeconds { get; set; }
}
