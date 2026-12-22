using System;

namespace ONYX.NetworkHelper.Lighting.Transports;

public interface IPawnIoDevice : IDisposable
{
	string? InstalledVersion();

	PawnIoOpenResult Open();

	int LoadModule(ReadOnlySpan<byte> image);

	int Execute(string function, ReadOnlySpan<ulong> input, Span<ulong> output, out int returnedCells);

	void Close();
}
