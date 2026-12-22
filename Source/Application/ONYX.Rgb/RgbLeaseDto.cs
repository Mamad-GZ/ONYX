using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed class RgbLeaseDto
{
	[JsonPropertyName("game")]
	public bool Game { get; set; }

	[JsonPropertyName("gpu_busy")]
	public bool GpuBusy { get; set; }
}
