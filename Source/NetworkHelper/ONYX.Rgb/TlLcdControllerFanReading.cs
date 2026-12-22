using System.Text.Json.Serialization;

namespace ONYX.Rgb;

public sealed record TlLcdControllerFanReading([property: JsonPropertyName("port")] int Port, [property: JsonPropertyName("index")] int Index, [property: JsonPropertyName("rpm")] int? Rpm, [property: JsonPropertyName("detected")] bool Detected, [property: JsonPropertyName("upgrading")] bool Upgrading);
