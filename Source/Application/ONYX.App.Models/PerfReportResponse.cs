using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class PerfReportResponse : SimpleResponse
{
	[JsonPropertyName("sessions")]
	public List<PerfSessionDto>? Sessions { get; set; }
}
