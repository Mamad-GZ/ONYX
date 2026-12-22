using System.Text.Json.Serialization;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdFanDto
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	[JsonPropertyName("transport")]
	public string Transport { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.PQ();


	[JsonPropertyName("serial")]
	public string? Serial { get; set; }

	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("position")]
	public int? Position { get; set; }

	[JsonPropertyName("state")]
	public string State { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();


	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("brightness")]
	public int Brightness { get; set; } = 100;


	[JsonPropertyName("rotation")]
	public int Rotation { get; set; }

	[JsonPropertyName("content")]
	public string Content { get; set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();


	[JsonPropertyName("stage_token")]
	public string? StageToken { get; set; }

	[JsonPropertyName("staged")]
	public int Staged { get; set; }

	[JsonPropertyName("job")]
	public TlLcdJobDto? Job { get; set; }

	[JsonPropertyName("group_id")]
	public string? GroupId { get; set; }

	[JsonPropertyName("playback")]
	public TlLcdPlaybackDto? Playback { get; set; }

	[JsonPropertyName("prepared_token")]
	public string? PreparedToken { get; set; }

	[JsonPropertyName("prepared_frames")]
	public int PreparedFrames { get; set; }

	[JsonPropertyName("prepared_duration_ms")]
	public long PreparedDurationMs { get; set; }

	[JsonPropertyName("prepare_job")]
	public TlLcdJobDto? PrepareJob { get; set; }

	[JsonPropertyName("telemetry")]
	public TlLcdTelemetry? Telemetry { get; set; }

	[JsonPropertyName("controller_id")]
	public string? ControllerId { get; set; }

	[JsonPropertyName("rpm")]
	public int? Rpm { get; set; }
}
