using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class ClaimAccount
{
	[JsonPropertyName("first_name")]
	public string? FirstName { get; set; }

	[JsonPropertyName("last_name")]
	public string? LastName { get; set; }

	[JsonPropertyName("username")]
	public string? Username { get; set; }
}
