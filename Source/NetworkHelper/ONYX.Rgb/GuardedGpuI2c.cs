using System;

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
			throw new ArgumentNullException("row");
		}
		if (row.Quad != Bus.Quad || row.Bus != Bus.Key.Type)
		{
			throw new InvalidOperationException("ProgrammingError: candidate row " + row.Quad.ToString() + " is not this GPU " + Bus.Quad);
		}
		if (!GpuAllowlist.Contains(row))
		{
			throw new InvalidOperationException("ProgrammingError: candidate row is not an enabled allowlist row");
		}
		string text = CandidateId(row);
		return new GpuIdentityChannel(this, new GpuEndpoint(row, GpuShapeTable.For(row.Family, row.Variant), new DeviceHealth(text, _bus), text, identity: true));
	}

	public GpuI2cTarget Bind(GpuIdentityChannel ch, string deviceId, RgbDeviceCaps caps, GpuRegisterPolicy? policy = null)
	{
		if (ch == null)
		{
			throw new ArgumentNullException("ch");
		}
		if (ch.Owner != this)
		{
			throw new InvalidOperationException("ProgrammingError: channel belongs to another GPU");
		}
		GpuEndpoint endpoint = ch.Endpoint;
		lock (_sync)
		{
			if (endpoint.Bound || endpoint.Health.State != DeviceHealthState.Unknown || !endpoint.Evidence)
			{
				throw new InvalidOperationException("ProgrammingError: Bind needs identity evidence and a non-rejected candidate");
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
		return ((row.Bus == GpuBusType.Nv) ? "nv:" : "amd:") + row.Quad.ToString().ToLowerInvariant() + ":" + row.Addr7.ToString("x2");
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
				if (!shapes.IdentityAllows((j == 0) ? first : second, row))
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
				GpuOp op2 = ((k == 0) ? first : second);
				if (!ep.Policy.Allows(in op2))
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
		if (!save & flag)
		{
			return TxResult.SaveRefused;
		}
		if (save && ((!flag | pair) || shapes.UsesEnePairs))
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
		else if (_hold.Policy != RgbPolicy.Animate && !ep.BurstOpen)
		{
			return TxResult.Held;
		}
		long nowMs = _clock.NowMs;
		bool flag2 = first.IsWrite || (pair && second.IsWrite);
		int num3 = (pair ? ep.MinSpacingMs : ep.SpacingFor(in first));
		if ((!ep.Identity & flag2) && num3 > 0 && ep.LastWriteMs != long.MinValue && nowMs - ep.LastWriteMs < num3)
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
				ep.Health.Fail(TxResult.RateLimited, "governor trip " + row.Quad.ToString() + " 0x" + row.Addr7.ToString("X2"));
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
				GpuOp op3 = ((m == 0) ? first : second);
				Span<byte> readInto2 = (op3.IsRead ? readInto.Slice(num6, op3.ReadLen) : Span<byte>.Empty);
				readInto2.Clear();
				num4 = (ep.LastBackendStatus = _backend.Execute(Bus.Key, row.Addr7, in op3, readInto2));
				if (num4 != 0)
				{
					num5 = m;
					break;
				}
				if (op3.IsRead)
				{
					num6 += op3.ReadLen;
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
		string text = "status " + num4 + " " + gpuOp.Kind.ToString() + " " + row.Quad.ToString() + " 0x" + row.Addr7.ToString("X2");
		GpuOpKind kind = gpuOp.Kind;
		if ((kind != GpuOpKind.ReadByte && (uint)(kind - 8) > 1u) || 1 == 0)
		{
			text = text + " reg=0x" + gpuOp.Reg.ToString("X2");
		}
		string text2 = text;
		int num8;
		ReadOnlyMemory<byte> data;
		if (!gpuOp.IsWrite)
		{
			num8 = gpuOp.ReadLen;
		}
		else
		{
			data = gpuOp.Data;
			num8 = data.Length;
		}
		int num9 = num8;
		text = text2 + " len=" + num9;
		if (gpuOp.Kind == GpuOpKind.WriteByteData)
		{
			data = gpuOp.Data;
			if (data.Length == 1)
			{
				string text3 = text;
				data = gpuOp.Data;
				text = text3 + " value=0x" + data.Span[0].ToString("X2");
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
				int num10 = ep.Strike(nowMs);
				if (num10 < 8)
				{
					int num11 = (int)Math.Min(5000L, 200L << Math.Min(num10 - 1, 16));
					ep.BackoffUntilMs = nowMs + num11;
					ep.NoteDrop(nowMs + num11);
					if (ep.TakeTransientLog(nowMs, out var suppressed))
					{
						RgbLog.Info("gpu i2c: transient " + text + " (" + num10 + "/" + 8 + " in 60s), retried in " + num11 + "ms suppressed=" + suppressed);
					}
					return TxResult.BusError;
				}
			}
			ep.Health.Fail(TxResult.BusError, text);
		}
		return TxResult.BusError;
	}
}
