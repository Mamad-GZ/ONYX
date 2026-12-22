using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class PowerCommandDto
{
	[JsonPropertyName("command_id")]
	public long CommandId { get; set; }

	[JsonPropertyName("command_type")]
	public string? CommandType { get; set; }

	[JsonPropertyName("expires_at_utc")]
	public string? ExpiresAtUtc { get; set; }

	[JsonPropertyName("label")]
	public string? Label { get; set; }
}
