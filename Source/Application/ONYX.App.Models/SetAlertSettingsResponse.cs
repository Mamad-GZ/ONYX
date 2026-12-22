using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public class SetAlertSettingsResponse : SimpleResponse
{
	[JsonPropertyName("alert_settings")]
	public AlertSettingsDto? AlertSettings { get; set; }
}
