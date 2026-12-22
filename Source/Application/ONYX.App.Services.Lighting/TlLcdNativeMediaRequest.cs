using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdNativeMediaRequest
{
	[JsonPropertyName("ids")]
	public List<string> Ids { get; set; } = new List<string>();


	[JsonPropertyName("settings")]
	public TlLcdSettings Settings { get; set; } = new TlLcdSettings();


	[JsonPropertyName("sourceId")]
	public string? SourceId { get; set; }

	[JsonPropertyName("presetId")]
	public string? PresetId { get; set; }

	[JsonPropertyName("composition")]
	public TlLcdComposition Composition { get; set; } = new TlLcdComposition();


	[JsonPropertyName("framing")]
	public TlLcdFraming Framing { get; set; } = new TlLcdFraming();


	[JsonPropertyName("animation")]
	public TlLcdAnimation? Animation { get; set; }

	[JsonPropertyName("key")]
	public string? Key { get; set; }

	[JsonPropertyName("positionMs")]
	public long PositionMs { get; set; }

	[JsonPropertyName("positionIsPlayback")]
	public bool PositionIsPlayback { get; set; }
}
