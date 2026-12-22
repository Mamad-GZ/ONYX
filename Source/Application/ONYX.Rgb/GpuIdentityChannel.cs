using System;

namespace ONYX.Rgb;

public sealed class GpuIdentityChannel
{
	internal GuardedGpuI2c Owner { get; }

	internal GpuEndpoint Endpoint { get; }

	public GpuAllowRow Row => Endpoint.Row;

	public DeviceHealthState State => Endpoint.Health.State;

	public bool HasEvidence => Endpoint.Evidence;

	internal GpuIdentityChannel(GuardedGpuI2c owner, GpuEndpoint ep)
	{
		Owner = owner;
		Endpoint = ep;
	}

	public TxResult Execute(in GpuOp op, Span<byte> readInto = default(Span<byte>))
	{
		return Owner.Run(Endpoint, op, pair: false, default(GpuOp), readInto, save: false);
	}

	public TxResult ExecutePair(in GpuOp first, in GpuOp second, Span<byte> readInto = default(Span<byte>))
	{
		return Owner.Run(Endpoint, first, pair: true, second, readInto, save: false);
	}

	public void MarkRejected(string reason)
	{
		Endpoint.Health.Reject(reason);
	}
}
