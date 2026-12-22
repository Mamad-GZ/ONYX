using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class GuardedGpuI2c
{
	private readonly IGpuI2cBackend _backend;

	private readonly HoldGate _hold;

	private readonly IRgbClock _clock;

	private readonly object _sync = new object();

	private readonly BusHealth _bus = new BusHealth();

	private readonly RateGate _rate = new RateGate(0, 100);

	private readonly SaveLimiter _saves = new SaveLimiter();

	public GpuBusInfo Bus { get; }

	public BusHealth Health => _bus;

	public GuardedGpuI2c(IGpuI2cBackend backend, GpuBusInfo bus, HoldGate hold, IRgbClock clock)
	{
		_backend = backend;
		Bus = bus;
		_hold = hold;
		_clock = clock;
	}

	public GpuIdentityChannel ForCandidate(GpuAllowRow row)
	{
		if ((object)row == null)
		{
			throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Em());
		}
		if (row.Quad != Bus.Quad || row.Bus != Bus.Key.Type)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EN() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.En() + Bus.Quad);
		}
		if (!GpuAllowlist.Contains(row))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EO());
		}
		string text = CandidateId(row);
		return new GpuIdentityChannel(this, new GpuEndpoint(row, GpuShapeTable.For(row.Family, row.Variant), new DeviceHealth(text, _bus), text, identity: true));
	}

	public GpuI2cTarget Bind(GpuIdentityChannel ch, string deviceId, RgbDeviceCaps caps, GpuRegisterPolicy? policy = null)
	{
		if (ch == null)
		{
			throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eo());
		}
		if (ch.Owner != this)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EP());
		}
		GpuEndpoint endpoint = ch.Endpoint;
		lock (_sync)
		{
			if (endpoint.Bound || endpoint.Health.State != 0 || !endpoint.Evidence)
			{
				throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ep());
			}
			endpoint.Bound = true;
		}
		DeviceHealth deviceHealth = new DeviceHealth(deviceId, _bus);
		deviceHealth.Identified();
		GpuEndpoint ep = new GpuEndpoint(endpoint.Row, endpoint.Shapes, deviceHealth, deviceId, identity: false)
		{
			Policy = policy,
			Caps = caps
		};
		return new GpuI2cTarget(this, ep);
	}

	internal static string CandidateId(GpuAllowRow row)
	{
		return ((row.Bus == GpuBusType.Nv) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EQ()) + row.Quad.ToString().ToLowerInvariant() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ER());
	}

	internal bool BeginBurst(GpuEndpoint ep, long revision)
	{
		return ep.BurstOpen = _hold.TryBeginBurst(ep.Id, revision);
	}

	internal TxResult Run(GpuEndpoint ep, GpuOp first, bool pair, GpuOp second, Span<byte> readInto, bool save)
	{
		GpuAllowRow row = ep.Row;
		GpuFamilyShapes shapes = ep.Shapes;
		int num = ((!pair) ? 1 : 2);
		if (GpuDenylist.Denies(row.Addr7))
		{
			return TxResult.Denied;
		}
		if (row.Quad != Bus.Quad || row.Bus != Bus.Key.Type || !GpuAllowlist.Contains(row))
		{
			return TxResult.NotPermitted;
		}
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			GpuOp op = ((i == 0) ? first : second);
			if (!shapes.AllowsShape(in op, row))
			{
				return TxResult.ShapeRefused;
			}
			if (op.IsRead)
			{
				num2 += op.ReadLen;
			}
		}
		if (num2 > readInto.Length)
		{
			return TxResult.ProgrammingError;
		}
		if (ep.Bound || !ep.Health.Usable)
		{
			return TxResult.DeviceDisabled;
		}
		if (ep.Identity)
		{
			if (pair && shapes.UsesEnePairs)
			{
				return TxResult.NotPermitted;
			}
			for (int j = 0; j < num; j++)
			{
				GpuOp op2 = ((j == 0) ? first : second);
				if (!shapes.IdentityAllows(in op2, row))
				{
					return TxResult.NotPermitted;
				}
			}
			if (shapes.UsesEnePairs)
			{
				if (first.Kind == GpuOpKind.ReadByte && ep.PresenceTried)
				{
					return TxResult.NotPermitted;
				}
				if ((first.Kind == GpuOpKind.ReadByteData && first.Reg == 0) != ep.FallbackArmed)
				{
					return TxResult.NotPermitted;
				}
			}
		}
		else if (!save && ep.Policy != null)
		{
			for (int k = 0; k < num; k++)
			{
				GpuOp op3 = ((k == 0) ? first : second);
				if (!ep.Policy.Allows(in op3))
				{
					return TxResult.NotPermitted;
				}
			}
		}
		if (shapes.UsesEnePairs && !ep.Identity)
		{
			if (!pair || !shapes.IsEnePointer(in first) || !shapes.IsEneDataOp(in second))
			{
				return TxResult.NotPermitted;
			}
			if (shapes.IsEneHardDenied(in first, in second))
			{
				return TxResult.NotPermitted;
			}
		}
		bool flag = (pair && shapes.IsSavePair(in first, in second)) || shapes.IsSave(in first) || (pair && shapes.IsSave(in second));
		if (!save && flag)
		{
			return TxResult.SaveRefused;
		}
		if (save && (!flag || pair || shapes.UsesEnePairs))
		{
			return TxResult.NotPermitted;
		}
		if (ep.Identity)
		{
			if (!_hold.DetectionAllowed)
			{
				return TxResult.Held;
			}
		}
		else if (_hold.Policy != 0 && !ep.BurstOpen)
		{
			return TxResult.Held;
		}
		long nowMs = _clock.NowMs;
		bool flag2 = first.IsWrite || (pair && second.IsWrite);
		int num3 = (pair ? ep.MinSpacingMs : ep.SpacingFor(in first));
		if (!ep.Identity && flag2 && num3 > 0 && ep.LastWriteMs != long.MinValue && nowMs - ep.LastWriteMs < num3)
		{
			return TxResult.RateLimited;
		}
		if (save && !_saves.TryPass(ep.Id, nowMs))
		{
			return TxResult.RateLimited;
		}
		if (!ep.Identity && nowMs < ep.BackoffUntilMs)
		{
			ep.NoteDrop(ep.BackoffUntilMs);
			return TxResult.RateLimited;
		}
		bool flag3 = true;
		for (int l = 0; l < num; l++)
		{
			flag3 &= _rate.TryPass(nowMs);
		}
		if (!flag3)
		{
			if (_rate.Tripped && !ep.Identity)
			{
				ep.Health.Fail(TxResult.RateLimited, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Er() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			}
			return TxResult.RateLimited;
		}
		if (_bus.Closed)
		{
			return TxResult.TransportClosed;
		}
		int num4 = 0;
		int num5 = -1;
		lock (_sync)
		{
			int num6 = 0;
			for (int m = 0; m < num; m++)
			{
				GpuOp op4 = ((m == 0) ? first : second);
				Span<byte> readInto2 = (op4.IsRead ? readInto.Slice(num6, op4.ReadLen) : Span<byte>.Empty);
				readInto2.Clear();
				int num8 = (ep.LastBackendStatus = _backend.Execute(Bus.Key, row.Addr7, in op4, readInto2));
				num4 = num8;
				if (num4 != 0)
				{
					num5 = m;
					break;
				}
				if (op4.IsRead)
				{
					num6 += op4.ReadLen;
					continue;
				}
				ep.LastWriteMs = _clock.NowMs;
				ep.LastWriteWasDirect = !pair && ep.IsBlackwellDirect(in first);
			}
		}
		if (ep.Identity && shapes.UsesEnePairs)
		{
			if (first.Kind == GpuOpKind.ReadByte)
			{
				ep.PresenceTried = true;
			}
			if (first.Kind == GpuOpKind.ReadByteData && first.Reg == 0)
			{
				ep.FallbackArmed = false;
			}
		}
		if (num5 < 0)
		{
			if (ep.Identity)
			{
				if (first.IsRead || (pair && second.IsRead))
				{
					ep.Evidence = true;
				}
			}
			else if (flag2)
			{
				ep.Health.Activated();
			}
			return TxResult.Ok;
		}
		GpuOp gpuOp = ((num5 == 0) ? first : second);
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Es() + num4 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + gpuOp.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		GpuOpKind kind = gpuOp.Kind;
		if (kind != 0 && (uint)(kind - 8) > 1u)
		{
			text = text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Et() + gpuOp.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
		}
		string text2 = text;
		string text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dv();
		int num9;
		ReadOnlyMemory<byte> data;
		if (!gpuOp.IsWrite)
		{
			num9 = gpuOp.ReadLen;
		}
		else
		{
			data = gpuOp.Data;
			num9 = data.Length;
		}
		int num10 = num9;
		text = text2 + text3 + num10;
		if (gpuOp.Kind == GpuOpKind.WriteByteData)
		{
			data = gpuOp.Data;
			if (data.Length == 1)
			{
				string text4 = text;
				string text5 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EU();
				data = gpuOp.Data;
				text = text4 + text5 + data.Span[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
			}
		}
		if (ep.Identity)
		{
			if (shapes.UsesEnePairs && gpuOp.Kind == GpuOpKind.ReadByte && !ep.FallbackUsed)
			{
				ep.FallbackArmed = true;
				ep.FallbackUsed = true;
				return TxResult.BusError;
			}
			ep.Health.Reject(text);
		}
		else
		{
			if (ep.Health.State == DeviceHealthState.Active)
			{
				int num11 = ep.Strike(nowMs);
				if (num11 < 8)
				{
					int num12 = (int)Math.Min(5000L, 200L << Math.Min(num11 - 1, 16));
					ep.BackoffUntilMs = nowMs + num12;
					ep.NoteDrop(nowMs + num12);
					if (ep.TakeTransientLog(nowMs, out var suppressed))
					{
						RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eu() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + num11 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CL() + 8 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ev() + num12 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EW() + suppressed);
					}
					return TxResult.BusError;
				}
			}
			ep.Health.Fail(TxResult.BusError, text);
		}
		return TxResult.BusError;
	}
}
