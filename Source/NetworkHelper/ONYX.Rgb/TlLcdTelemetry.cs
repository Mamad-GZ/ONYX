using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed record TlLcdTelemetry([property: JsonPropertyName("controller_id")] string? ControllerId, [property: JsonPropertyName("controller_name")] string? ControllerName, [property: JsonPropertyName("rpm")] int? Rpm, [property: JsonPropertyName("sample_at_ms")] long SampleAtMs, [property: JsonPropertyName("association")] string? Association);
