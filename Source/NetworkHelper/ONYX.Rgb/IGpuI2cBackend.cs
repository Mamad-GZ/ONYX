using System;
using System.Collections.Generic;

namespace ONYX.Rgb;

public interface IGpuI2cBackend : IDisposable
{
	GpuBusType Type { get; }

	IReadOnlyList<GpuBusInfo> Enumerate();

	int Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto);
}
