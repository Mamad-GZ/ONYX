using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class ReplayChunkResponse : SimpleResponse
{
	[JsonPropertyName("received")]
	public long Received { get; set; } = -1L;

}
