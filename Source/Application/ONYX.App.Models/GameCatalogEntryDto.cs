using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class GameCatalogEntryDto
{
	[JsonPropertyName("exe_name")]
	public string ExeName { get; set; } = string.Empty;


	[JsonPropertyName("display_name")]
	public string DisplayName { get; set; } = string.Empty;


	[JsonPropertyName("is_launcher")]
	public int IsLauncher { get; set; }
}
