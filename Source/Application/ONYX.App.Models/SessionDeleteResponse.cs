using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class SessionDeleteResponse : SimpleResponse
{
	[JsonPropertyName("deleted")]
	public int Deleted { get; set; }
}
