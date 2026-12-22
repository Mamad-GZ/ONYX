using System;

namespace ONYX.HydroShift2LcdLab;

public interface IHardwareTransport : IDisposable
{
	string Detail { get; }

	void WriteExact(byte[] data);

	byte[] ReadBounded(int maximumLength, int timeoutMs = 2000);
}
