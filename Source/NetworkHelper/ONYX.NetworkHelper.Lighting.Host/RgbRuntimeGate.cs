namespace ONYX.NetworkHelper.Lighting.Host;

internal enum RgbRuntimeGate
{
	None,
	Removed,
	Yielded,
	OwnershipHold,
	Lifecycle,
	ConflictUnchecked,
	Unusable,
	RouteDisabled,
	ReadOnly,
	NvDeferred,
	PortHeld,
	PortDeferred
}
