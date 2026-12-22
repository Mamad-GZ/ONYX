namespace ONYX.App.Engine;

internal enum MeasurementFailureKind
{
	None,
	LaunchFailed,
	InvalidOutput,
	BackendUnavailable,
	Cancelled,
	CoverageUnavailable
}
