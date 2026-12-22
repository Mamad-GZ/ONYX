using System;

namespace ONYX.HydroShift2LcdLab;

public sealed class ServiceActionEvent
{
	public string TimestampUtc { get; set; } = DateTime.UtcNow.ToString("o");

	public string Name { get; set; } = "";

	public string Code { get; set; } = "";

	public int NativeError { get; set; }
}
