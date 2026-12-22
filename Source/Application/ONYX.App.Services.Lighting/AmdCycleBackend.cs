using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

internal sealed class AmdCycleBackend : IGpuI2cBackend, IDisposable
{
	[CompilerGenerated]
	private IGpuI2cBackend _003Cinner_003EP;

	[CompilerGenerated]
	private IRgbClock _003Cclock_003EP;

	[CompilerGenerated]
	private Func<bool> _003Callowed_003EP;

	[CompilerGenerated]
	private Func<bool> _003CsessionStopped_003EP;

	internal bool Streaming;

	private readonly HashSet<GpuBusKey> _keys;

	internal const int Interrupted = -920010;

	internal bool Stopped { get; private set; }

	internal long Calls { get; private set; }

	public GpuBusType Type => _003Cinner_003EP.Type;

	public AmdCycleBackend(IGpuI2cBackend inner, IRgbClock clock, Func<bool> allowed, Func<bool> sessionStopped)
	{
		_003Cinner_003EP = inner;
		_003Cclock_003EP = clock;
		_003Callowed_003EP = allowed;
		_003CsessionStopped_003EP = sessionStopped;
		_keys = new HashSet<GpuBusKey>();
	}

	public IReadOnlyList<GpuBusInfo> Enumerate()
	{
		IReadOnlyList<GpuBusInfo> readOnlyList = _003Cinner_003EP.Enumerate();
		_keys.Clear();
		foreach (GpuBusInfo item in readOnlyList)
		{
			if (GpuAllowlist.For(item.Quad, GpuBusType.Amd).Any((GpuAllowRow r) => r.Family == RgbFamily.MsiGpu && r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB()))
			{
				_keys.Add(item.Key);
			}
		}
		return readOnlyList;
	}

	public int Execute(GpuBusKey key, byte address, in GpuOp op, Span<byte> readInto)
	{
		if (_keys.Contains(key) && address == 104 && _003CsessionStopped_003EP())
		{
			return -920005;
		}
		if (!Streaming || !_keys.Contains(key) || address != 104)
		{
			return _003Cinner_003EP.Execute(key, address, in op, readInto);
		}
		if (Stopped || !_003Callowed_003EP())
		{
			return -920010;
		}
		long nowMs = _003Cclock_003EP.NowMs;
		Calls++;
		int num;
		try
		{
			num = _003Cinner_003EP.Execute(key, address, in op, readInto);
		}
		catch
		{
			Stopped = true;
			throw;
		}
		long num2 = _003Cclock_003EP.NowMs - nowMs;
		if (num != 0 || num2 > 50)
		{
			Stopped = true;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpz() + num + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf() + num2);
			if (num != 0)
			{
				return num;
			}
			return -920005;
		}
		return num;
	}

	public void Dispose()
	{
		_003Cinner_003EP.Dispose();
	}

	int IGpuI2cBackend.Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		return Execute(key, addr7, in op, readInto);
	}
}
