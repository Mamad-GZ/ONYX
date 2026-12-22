using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class SimSmbusBackend : ISmbusBackend, IDisposable
{
	public RgbTrace Trace { get; }

	public bool IsPiix4 { get; }

	public SmbusDimmGen Gen { get; set; }

	public string ControllerId { get; }

	public Dictionary<byte, SimSmbusDevice> Devices { get; } = new Dictionary<byte, SimSmbusDevice>();


	public int CallCount { get; private set; }

	public int DeniedCount { get; private set; }

	public int PortCalls { get; private set; }

	public Dictionary<int, TxResult> FailAt { get; } = new Dictionary<int, TxResult>();


	public Action<int>? OnXfer { get; set; }

	public int Port { get; set; }

	public List<(byte Addr, SmbusOp Op)> Log { get; } = new List<(byte, SmbusOp)>();


	public SmbusOpenResult OpenResult { get; set; } = new SmbusOpenResult(SmbusOpenStatus.Ok, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fua());


	public SimSmbusBackend(RgbTrace trace, bool isPiix4 = false, SmbusDimmGen gen = SmbusDimmGen.Ddr4)
	{
		Trace = trace;
		IsPiix4 = isPiix4;
		Gen = gen;
		ControllerId = (isPiix4 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fub() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuB());
	}

	public void ResetCounters()
	{
		CallCount = 0;
		DeniedCount = 0;
		PortCalls = 0;
		Log.Clear();
		FailAt.Clear();
	}

	public SimSmbusDevice AddDevice(byte addr7)
	{
		SimSmbusDevice simSmbusDevice = new SimSmbusDevice();
		Devices[addr7] = simSmbusDevice;
		return simSmbusDevice;
	}

	public SmbusOpenResult Open()
	{
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.duQ());
		return OpenResult;
	}

	public TxResult Xfer(byte addr7, in SmbusOp op, Span<byte> readInto, out int readLen)
	{
		readLen = 0;
		if (SmbusDenylist.Denies(addr7, op.Write, op.Protocol, Gen) || !SmbusAllowlist.Allows(addr7, op.Write, Gen))
		{
			DeniedCount++;
			Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuC() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return TxResult.Denied;
		}
		CallCount++;
		int callCount = CallCount;
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fuc() + addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + (op.Write ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ks()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + op.Command.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuD() + (int)op.Protocol);
		Log.Add((addr7, op));
		OnXfer?.Invoke(callCount);
		if (FailAt.TryGetValue(callCount, out var value))
		{
			return value;
		}
		if (!Devices.TryGetValue(addr7, out var value2))
		{
			return TxResult.Nack;
		}
		if (op.Write)
		{
			byte[] array = op.Data ?? Array.Empty<byte>();
			value2.Writes.Add((op.Command, op.Protocol, (byte[])array.Clone()));
			Func<SmbusOp, bool> onWrite = value2.OnWrite;
			if (onWrite != null)
			{
				if (!onWrite(op))
				{
					return TxResult.Nack;
				}
				return TxResult.Ok;
			}
			if (op.Protocol != SmbusProtocol.BlockData)
			{
				for (int i = 0; i < array.Length && op.Command + i < 256; i++)
				{
					value2.Regs[op.Command + i] = array[i];
				}
			}
			return TxResult.Ok;
		}
		value2.Reads++;
		Func<SmbusOp, byte[]> onRead = value2.OnRead;
		if (onRead != null)
		{
			byte[] array2 = onRead(op);
			if (array2 == null)
			{
				return TxResult.Nack;
			}
			int num = Math.Min(Math.Min(op.ReadLen, readInto.Length), array2.Length);
			array2.AsSpan(0, num).CopyTo(readInto);
			readLen = num;
			return TxResult.Ok;
		}
		int num2 = Math.Min(op.ReadLen, readInto.Length);
		for (int j = 0; j < num2; j++)
		{
			readInto[j] = value2.Regs[(op.Command + j) & 0xFF];
		}
		readLen = num2;
		return TxResult.Ok;
	}

	public TxResult PortQuery(out int port)
	{
		PortCalls++;
		port = Port;
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fud() + Port);
		if (!IsPiix4)
		{
			return TxResult.ProgrammingError;
		}
		return TxResult.Ok;
	}

	public TxResult PortSelect(int port)
	{
		PortCalls++;
		if (!IsPiix4 || port < 0 || port > 4)
		{
			return TxResult.ProgrammingError;
		}
		Port = port;
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FuE() + port);
		return TxResult.Ok;
	}

	public void Dispose()
	{
		Trace.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eal());
	}

	TxResult ISmbusBackend.Xfer(byte addr7, in SmbusOp op, Span<byte> readInto, out int readLen)
	{
		return Xfer(addr7, in op, readInto, out readLen);
	}
}
