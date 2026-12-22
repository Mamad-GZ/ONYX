namespace ONYX.App.Services;

internal interface IHudPlacementSink
{
	void AdoptCustomPosition(int x, int y);

	void AdoptCustomMode();
}
