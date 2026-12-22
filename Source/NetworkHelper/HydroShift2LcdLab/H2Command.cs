namespace ONYX.HydroShift2LcdLab;

internal enum H2Command : byte
{
	GetVersion = 10,
	Brightness = 14,
	StopClock = 52,
	Jpeg = 101,
	TransparentOverlay = 102,
	QueryBufferLevel = 122,
	StopPlay = 123
}
