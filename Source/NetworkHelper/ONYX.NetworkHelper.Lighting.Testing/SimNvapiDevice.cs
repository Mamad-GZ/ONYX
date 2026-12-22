using System.Collections.Generic;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class SimNvapiDevice
{
	public byte[] Regs { get; } = new byte[256];

	public byte[]? RawReply { get; set; }

	public List<byte[]> Writes { get; } = new List<byte[]>();
}
