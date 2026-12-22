using System;

namespace ONYX.Rgb.Testing;

public delegate int SimGpuResponder(in GpuOp op, Span<byte> readInto);
