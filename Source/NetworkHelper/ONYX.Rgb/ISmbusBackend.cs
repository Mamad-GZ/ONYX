using System;

namespace ONYX.Rgb;

public interface ISmbusBackend : IDisposable
{
	bool IsPiix4 { get; }

	string ControllerId { get; }

	SmbusOpenResult Open();

	TxResult Xfer(byte addr7, in SmbusOp op, Span<byte> readInto, out int readLen);

	TxResult PortQuery(out int port);

	TxResult PortSelect(int port);
}
