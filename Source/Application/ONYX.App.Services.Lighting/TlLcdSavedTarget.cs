using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdSavedTarget
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("serial")]
	public string Serial { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("position")]
	public int? Position { get; set; }

	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; }

	[JsonPropertyName("settings")]
	public TlLcdSettings Settings { get; set; } = new TlLcdSettings();


	[JsonPropertyName("mediaFile")]
	public string? MediaFile { get; set; }

	[JsonPropertyName("mediaType")]
	public string? MediaType { get; set; }

	[JsonPropertyName("mediaKind")]
	public string? MediaKind { get; set; }

	[JsonPropertyName("mediaName")]
	public string? MediaName { get; set; }

	[JsonPropertyName("thumb")]
	public string? Thumb { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("sourceId")]
	public string? SourceId { get; set; }

	[JsonPropertyName("source")]
	public TlLcdLibraryItem? Source { get; set; }

	[JsonPropertyName("presetId")]
	public string? PresetId { get; set; }

	[JsonPropertyName("framing")]
	public TlLcdFraming Framing { get; set; } = new TlLcdFraming();


	[JsonPropertyName("composition")]
	public TlLcdComposition Composition { get; set; } = new TlLcdComposition();


	[JsonPropertyName("animation")]
	public TlLcdAnimation? Animation { get; set; }

	[JsonPropertyName("groupId")]
	public string? GroupId { get; set; }

	[JsonPropertyName("calibration")]
	public TlLcdCalibration? Calibration { get; set; }

	[JsonPropertyName("playback")]
	public TlLcdPlaybackDto? Playback { get; set; }
}
