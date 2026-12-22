using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdGroupMemberDto
{
	[JsonPropertyName("target")]
	public string Target { get; set; } = "";

	[JsonPropertyName("token")]
	public string Token { get; set; } = "";

	[JsonPropertyName("slot")]
	public int Slot { get; set; }

	[JsonPropertyName("brightness")]
	public int? Brightness { get; set; }

	[JsonPropertyName("rotation")]
	public int? Rotation { get; set; }
}
