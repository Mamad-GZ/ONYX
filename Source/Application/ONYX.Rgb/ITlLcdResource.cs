using System;

namespace ONYX.Rgb;

internal interface ITlLcdResource : IDisposable
{
	long DiskBytes { get; }

	long MemoryBytes { get; }
}
