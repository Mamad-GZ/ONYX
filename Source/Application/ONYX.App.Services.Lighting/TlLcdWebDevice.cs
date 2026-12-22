using System.Text.Json.Serialization;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class TlLcdWebDevice
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("transport")]
	public string Transport { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PQ();


	[JsonPropertyName("number")]
	public int Number { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("controller")]
	public string? Controller { get; set; }

	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("position")]
	public int? Position { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("settings")]
	public TlLcdSettings Settings { get; set; } = new TlLcdSettings();


	[JsonPropertyName("preview")]
	public string? Preview { get; set; }

	[JsonPropertyName("contentName")]
	public string? ContentName { get; set; }

	[JsonPropertyName("contentKind")]
	public string? ContentKind { get; set; }

	[JsonPropertyName("streaming")]
	public bool Streaming { get; set; }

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

	[JsonPropertyName("rpm")]
	public int? Rpm { get; set; }

	[JsonPropertyName("sensor")]
	public TlLcdSensorPreview? SensorJson { get; set; }

	[JsonPropertyName("previewSensor")]
	public TlLcdSensorPreview? PreviewSensorJson { get; set; }
}
