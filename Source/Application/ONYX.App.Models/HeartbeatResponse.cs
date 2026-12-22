using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class HeartbeatResponse : SimpleResponse
{
	[JsonPropertyName("alert_settings")]
	public AlertSettingsDto? AlertSettings { get; set; }

	[JsonPropertyName("game_catalog")]
	public List<GameCatalogEntryDto>? GameCatalog { get; set; }

}
