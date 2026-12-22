namespace ONYX.NetworkHelper.Lighting.Drivers;

internal interface IRgbOwnedSessionRestoration
{
	bool HasOwnedSession { get; }

	void RequestSessionRelease(bool requested);

	bool RestoreOwnedState();
}
