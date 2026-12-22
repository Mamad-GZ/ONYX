using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class AccountUser
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("call_name")]
	public string? CallName { get; set; }

	[JsonPropertyName("phone")]
	public string? Phone { get; set; }
}
