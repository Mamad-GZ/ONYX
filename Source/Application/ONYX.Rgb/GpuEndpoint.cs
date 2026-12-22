using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

internal sealed class GpuEndpoint
{
	private readonly Queue<long> _strikes = new Queue<long>();

	private bool _dropPending;

	private long _retryAtMs = long.MinValue;

	private long _transientLogAt = long.MinValue;

	private long _suppressedLogs;

	public GpuAllowRow Row { get; }

	public GpuFamilyShapes Shapes { get; }

	public DeviceHealth Health { get; }

	public string Id { get; }

	public bool Identity { get; }

	public bool Evidence { get; set; }

	public bool Bound { get; set; }

	public bool BurstOpen { get; set; }

	public bool PresenceTried { get; set; }

	public bool FallbackArmed { get; set; }

	public bool FallbackUsed { get; set; }

	public GpuRegisterPolicy? Policy { get; init; }

	public RgbDeviceCaps? Caps { get; init; }

	public int MinSpacingMs { get; set; }

	public long LastWriteMs { get; set; } = long.MinValue;


	public bool LastWriteWasDirect { get; set; }

	public int LastBackendStatus { get; set; }

	public long BackoffUntilMs { get; set; } = long.MinValue;


	public GpuEndpoint(GpuAllowRow row, GpuFamilyShapes shapes, DeviceHealth health, string id, bool identity)
	{
		Row = row;
		Shapes = shapes;
		Health = health;
		Id = id;
		Identity = identity;
	}

	internal bool IsBlackwellDirect(in GpuOp op)
	{
		if (Row.Bus == GpuBusType.Nv && Row.Family == RgbFamily.GigabyteGpu && Row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ED())
		{
			RgbDeviceCaps caps = Caps;
			if ((object)caps != null && caps.StreamMaxFps > 0 && op.Kind == GpuOpKind.RawWrite)
			{
				ReadOnlyMemory<byte> data = op.Data;
				if (data.Length == 64)
				{
					data = op.Data;
					if (data.Span[0] == 22)
					{
						data = op.Data;
						if (data.Span[1] == 1)
						{
							data = op.Data;
							return data.Span[2] == 0;
						}
					}
				}
			}
		}
		return false;
	}

	internal int SpacingFor(in GpuOp op)
	{
		if (!LastWriteWasDirect || !IsBlackwellDirect(in op))
		{
			return MinSpacingMs;
		}
		return Math.Min(MinSpacingMs, 20);
	}

	public bool TakeTransientLog(long now, out long suppressed)
	{
		suppressed = 0L;
		if (_transientLogAt != long.MinValue && now - _transientLogAt < 60000)
		{
			_suppressedLogs++;
			return false;
		}
		_transientLogAt = now;
		suppressed = _suppressedLogs;
		_suppressedLogs = 0L;
		return true;
	}

	public int Strike(long now)
	{
		lock (_strikes)
		{
			while (_strikes.Count > 0 && now - _strikes.Peek() >= 60000)
			{
				_strikes.Dequeue();
			}
			_strikes.Enqueue(now);
			return _strikes.Count;
		}
	}

	public void NoteDrop(long retryAtMs)
	{
		lock (_strikes)
		{
			_dropPending = true;
			_retryAtMs = retryAtMs;
		}
	}

	public bool TakeDrop(out long retryAtMs)
	{
		lock (_strikes)
		{
			retryAtMs = _retryAtMs;
			if (!_dropPending)
			{
				return false;
			}
			_dropPending = false;
			_retryAtMs = long.MinValue;
			return true;
		}
	}
}
