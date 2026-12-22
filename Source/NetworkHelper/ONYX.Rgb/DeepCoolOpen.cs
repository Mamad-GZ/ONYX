namespace ONYX.Rgb;

public readonly record struct DeepCoolOpen(IDeepCoolLink? Link, string State, string Why, DeepCoolModel? Model = null, bool Se = false);
