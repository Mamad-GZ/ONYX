using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class SimGpuI2cBackend : IGpuI2cBackend, IDisposable
{
	public RgbTrace Trace { get; }

	public GpuBusType Type { get; }

	public List<GpuBusInfo> Buses { get; } = new List<GpuBusInfo>();


	public Dictionary<(GpuBusKey Key, byte Addr), SimGpuResponder> Responders { get; } = new Dictionary<(GpuBusKey, byte), SimGpuResponder>();


	public Dictionary<int, int> StatusAt { get; } = new Dictionary<int, int>();


	public Dictionary<(GpuBusKey Key, byte Addr), Queue<int>> StatusNext { get; } = new Dictionary<(GpuBusKey, byte), Queue<int>>();


	public int CallCount { get; private set; }

	public int DeniedCount { get; private set; }

	public List<(GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen)> Calls { get; } = new List<(GpuBusKey, byte, GpuOpKind, byte, byte[], int)>();


	public SimGpuI2cBackend(RgbTrace trace, GpuBusType type = GpuBusType.Nv)
	{
		Trace = trace;
		Type = type;
	}

	public IReadOnlyList<GpuBusInfo> Enumerate()
	{
		return Buses.ToArray();
	}

	public GpuBusInfo AddBus(int index, int busNumber, GpuQuad quad)
	{
		GpuBusInfo gpuBusInfo = new GpuBusInfo(new GpuBusKey(Type, index, busNumber), quad);
		Buses.Add(gpuBusInfo);
		return gpuBusInfo;
	}

	public byte[] SetRegisters(GpuBusKey key, byte addr7, byte[]? regs = null)
	{
		byte[] r = regs ?? new byte[256];
		Responders[(key, addr7)] = delegate(in GpuOp op, Span<byte> into)
		{
			switch (op.Kind)
			{
			case GpuOpKind.ReadByte:
				into[0] = r[0];
				return 0;
			case GpuOpKind.ReadByteData:
				into[0] = r[op.Reg];
				return 0;
			case GpuOpKind.ReadWordData:
				into[0] = r[op.Reg];
				into[1] = r[(op.Reg + 1) & 0xFF];
				return 0;
			case GpuOpKind.ReadI2cBlock:
			{
				for (int i = 0; i < op.ReadLen; i++)
				{
					into[i] = r[(op.Reg + i) & 0xFF];
				}
				return 0;
			}
			case GpuOpKind.WriteByteData:
				r[op.Reg] = op.Data.Span[0];
				return 0;
			case GpuOpKind.WriteWordData:
			case GpuOpKind.WriteSmbusBlock:
			case GpuOpKind.WriteI2cBlock:
			case GpuOpKind.RawWrite:
				return 0;
			default:
				return -1;
			}
		};
		return r;
	}

	public void SetRawReply(GpuBusKey key, byte addr7, byte[] reply)
	{
		Responders[(key, addr7)] = delegate(in GpuOp op, Span<byte> into)
		{
			if (op.Kind == GpuOpKind.RawWrite)
			{
				return 0;
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				for (int i = 0; i < op.ReadLen; i++)
				{
					into[i] = (byte)((i < reply.Length) ? reply[i] : 0);
				}
				return 0;
			}
			return -1;
		};
	}

	public int CallsTo(byte addr7)
	{
		return Calls.Count(((GpuBusKey Key, byte Addr, GpuOpKind Kind, byte Reg, byte[] Data, int ReadLen) c) => c.Addr == addr7);
	}

	public int Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		if (GpuDenylist.Denies(addr7))
		{
			DeniedCount++;
			Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUR() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return -2;
		}
		CallCount++;
		Calls.Add((key, addr7, op.Kind, op.Reg, op.Data.ToArray(), op.ReadLen));
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUr() + key.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + op.Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + op.Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (op.IsWrite ? op.Data.Length : op.ReadLen));
		if (StatusAt.TryGetValue(CallCount, out var value))
		{
			return value;
		}
		if (StatusNext.TryGetValue((key, addr7), out var value2) && value2.Count > 0)
		{
			int num = value2.Dequeue();
			if (num != 0)
			{
				return num;
			}
		}
		if (!Responders.TryGetValue((key, addr7), out var value3))
		{
			return -1;
		}
		return value3(in op, readInto);
	}

	public void Dispose()
	{
	}

	int IGpuI2cBackend.Execute(GpuBusKey key, byte addr7, in GpuOp op, Span<byte> readInto)
	{
		return Execute(key, addr7, in op, readInto);
	}
}
