namespace ONYX.Rgb;

public readonly record struct RyujinOpen(IRyujinLink? Link, string State, string Why, RyujinModel? Model = null);
