using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class SimPawnSmbusDevice
{
	public byte[] Regs { get; } = new byte[256];

	public byte[]? BlockReply { get; set; }

	public List<string> Writes { get; } = new List<string>();

	public int Reads { get; set; }
}
