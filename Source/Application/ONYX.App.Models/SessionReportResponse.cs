using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionReportResponse : SimpleResponse
{
	[JsonPropertyName("accepted")]
	public int Accepted { get; set; }

	[JsonPropertyName("duplicates")]
	public int Duplicates { get; set; }

	[JsonPropertyName("rejected")]
	public int Rejected { get; set; }
}
