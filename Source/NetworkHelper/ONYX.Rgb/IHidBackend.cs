using System;

namespace ONYX.Rgb;

public interface IHidBackend : IDisposable
{
	HidCandidate Info { get; }

	bool Write(ReadOnlySpan<byte> report);

	bool SetFeature(ReadOnlySpan<byte> report);

	int GetFeature(Span<byte> buffer);

	int Read(Span<byte> buffer, int timeoutMs);

	int GetInputReport(Span<byte> buffer)
	{
		return -1;
	}
}
