using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed record TlLcdControllerTelemetry([property: JsonPropertyName("id")] string ControllerId, [property: JsonPropertyName("name")] string Name, [property: JsonPropertyName("fans")] List<TlLcdControllerFanReading> Fans, [property: JsonPropertyName("sample_at_ms")] long SampleAtMs, [property: JsonPropertyName("state")] string State = "ok", [property: JsonPropertyName("error")] string? Error = null);
