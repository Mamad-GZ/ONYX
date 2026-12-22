namespace ONYX.App.Engine;

internal enum AbortReason
{
	None,
	Cancelled,
	GameStarted,
	ThermalBrake,
	BenchTimedOut,
	HelperRefused,
	LeverNotSeated,
	MeasurementUnavailable
}
