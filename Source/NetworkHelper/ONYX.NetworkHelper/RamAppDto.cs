using System.Text.Json.Serialization;

namespace ONYX.NetworkHelper;

public sealed class RamAppDto
{
	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("freed")]
	public long Freed { get; set; }
}
