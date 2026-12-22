namespace ONYX.Rgb;

public sealed record TlLcdEndpoint(string Id, string? Serial = null, int? Port = null, int? Index = null, string State = "ok", string? Why = null, string Transport = "hid");
