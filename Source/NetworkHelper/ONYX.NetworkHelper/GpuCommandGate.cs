using System;
using System.Threading;

namespace ONYX.NetworkHelper;

internal static class GpuCommandGate
{
	internal const int WaitMs = 250;

	private static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);

	internal static T Run<T>(string op, Func<T> command, Func<T> busy)
	{
		if (!op.StartsWith("hw_gpu_", StringComparison.Ordinal))
		{
			return command();
		}
		if (!Gate.Wait(250))
		{
			return busy();
		}
		try
		{
			return command();
		}
		finally
		{
			Gate.Release();
		}
	}
}
