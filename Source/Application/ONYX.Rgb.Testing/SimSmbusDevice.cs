using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Testing;

public sealed class SimSmbusDevice
{
	public byte[] Regs { get; } = new byte[256];


	public List<(byte Cmd, SmbusProtocol Protocol, byte[] Data)> Writes { get; } = new List<(byte, SmbusProtocol, byte[])>();


	public int Reads { get; set; }

	public Func<SmbusOp, byte[]?>? OnRead { get; set; }

	public Func<SmbusOp, bool>? OnWrite { get; set; }
}
