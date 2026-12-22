using System.Text.Json.Serialization;

namespace ONYX.App.Models;

public sealed class ReplayInitResponse
{
	[JsonPropertyName("ok")]
	public bool Ok { get; set; }

	[JsonPropertyName("error")]
	public string? Error { get; set; }

	[JsonPropertyName("message")]
	public string? Message { get; set; }

	[JsonPropertyName("upload_id")]
	public string? UploadId { get; set; }

	[JsonPropertyName("chunk_size")]
	public int ChunkSize { get; set; }

	[JsonPropertyName("max_bytes")]
	public long MaxBytes { get; set; }
}
