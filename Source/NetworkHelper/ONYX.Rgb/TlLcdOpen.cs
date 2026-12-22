namespace ONYX.Rgb;

public sealed record TlLcdOpen(ITlLcdLink? Link, string State, string? Why = null, ITlLcdDevice? Device = null);
