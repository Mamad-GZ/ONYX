using System;

namespace ONYX.Rgb;

public sealed class GpuI2cTarget : IRgbPortControl, IRgbFrameDropSource
{
	private readonly GuardedGpuI2c _owner;

	internal GpuEndpoint Endpoint { get; }

	public string DeviceId => Endpoint.Id;

	public GpuAllowRow Row => Endpoint.Row;

	public int MinSpacingMs
	{
		get
		{
			return Endpoint.MinSpacingMs;
		}
		set
		{
			Endpoint.MinSpacingMs = Math.Max(0, value);
		}
	}

	public DeviceHealthState Health => Endpoint.Health.State;

	bool IRgbFrameDropSource.TakeFrameDrop(out long retryAtMs)
	{
		return Endpoint.TakeDrop(out retryAtMs);
	}

	internal GpuI2cTarget(GuardedGpuI2c owner, GpuEndpoint ep)
	{
		_owner = owner;
		Endpoint = ep;
	}

	internal int SpacingFor(in GpuOp op)
	{
		return Endpoint.SpacingFor(in op);
	}

	public TxResult Execute(in GpuOp op, Span<byte> readInto = default(Span<byte>))
	{
		return _owner.Run(Endpoint, op, pair: false, default(GpuOp), readInto, save: false);
	}

	public TxResult ExecutePair(in GpuOp first, in GpuOp second, Span<byte> readInto = default(Span<byte>))
	{
		return _owner.Run(Endpoint, first, pair: true, second, readInto, save: false);
	}

	public TxResult SaveWrite(UserSaveToken token, in GpuOp op)
	{
		if (token == null || !string.Equals(token.DeviceId, Endpoint.Id, StringComparison.Ordinal))
		{
			return TxResult.NotPermitted;
		}
		return _owner.Run(Endpoint, op, pair: false, default(GpuOp), Span<byte>.Empty, save: true);
	}

	public bool BeginBurst(long revision)
	{
		return _owner.BeginBurst(Endpoint, revision);
	}

	public void EndBurst()
	{
		Endpoint.BurstOpen = false;
	}
}
