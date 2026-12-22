using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class TlLcdRequestDto
{
	[JsonPropertyName("act")]
	public string? Act { get; set; }

	[JsonPropertyName("target")]
	public string? Target { get; set; }

	[JsonPropertyName("type")]
	public string? Type { get; set; }

	[JsonPropertyName("data")]
	public byte[]? Data { get; set; }

	[JsonPropertyName("clear_data")]
	public byte[]? ClearData { get; set; }

	[JsonPropertyName("size")]
	public int Size { get; set; }

	[JsonPropertyName("seq")]
	public int Seq { get; set; }

	[JsonPropertyName("token")]
	public string? Token { get; set; }

	[JsonPropertyName("brightness")]
	public int? Brightness { get; set; }

	[JsonPropertyName("rotation")]
	public int? Rotation { get; set; }

	[JsonPropertyName("group")]
	public string? Group { get; set; }

	[JsonPropertyName("layout")]
	public string? Layout { get; set; }

	[JsonPropertyName("members")]
	public List<TlLcdGroupMemberDto>? Members { get; set; }

	[JsonPropertyName("speed")]
	public double? Speed { get; set; }

	[JsonPropertyName("loop")]
	public bool? Loop { get; set; }

	[JsonPropertyName("position_ms")]
	public long? PositionMs { get; set; }

	[JsonPropertyName("controller_id")]
	public string? ControllerId { get; set; }

	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("position")]
	public int? Position { get; set; }
}
