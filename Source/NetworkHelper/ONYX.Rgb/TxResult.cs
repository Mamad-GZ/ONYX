namespace ONYX.Rgb;

public enum TxResult
{
	Ok,
	Nack,
	Timeout,
	Busy,
	BusError,
	Denied,
	NotPermitted,
	ShapeRefused,
	SaveRefused,
	RateLimited,
	Held,
	Aborted,
	DeviceDisabled,
	TransportClosed,
	ProgrammingError
}
