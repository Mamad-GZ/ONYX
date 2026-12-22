using System;
using System.Diagnostics;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class TlLcdDevice : ITlLcdDevice
{
	private const int ReplyMs = 3000;

	private const int AckMs = 500;

	private const int MaxTransferMs = 10000;

	private readonly ITlLcdLink _link;

	public static object ChainGate { get; } = new object();


	public TlLcdDevice(ITlLcdLink link)
	{
		_link = link ?? throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUN());
	}

	public string? Configure(int brightness, int rotation, Func<bool>? cancelled = null)
	{
		bool flag = ((brightness < 0 || brightness > 100) ? true : false);
		if (!flag)
		{
			bool flag2;
			switch (rotation)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
		}
		lock (ChainGate)
		{
			if (cancelled != null && cancelled())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
			}
			if (!Drain())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUn();
			}
			if (!Write(TlLcdProtocol.Control(brightness, rotation, 5)))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
			}
			if (!TlLcdProtocol.TryPayload(_link.Read(500), 64, out var payload))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ens();
			}
			if (cancelled != null && cancelled())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
			}
			if (!Write(TlLcdProtocol.Control(brightness, rotation, 1)))
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
			}
			byte[] array = _link.Read(500);
			return (array == null || TlLcdProtocol.TryPayload(array, 64, out payload)) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ens();
		}
	}

	public string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null)
	{
		if (jpeg == null || jpeg.Length > 65535)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
		}
		byte[] array = (byte[])jpeg.Clone();
		if (!TlLcdProtocol.ValidateJpeg(array, out var reason))
		{
			return reason;
		}
		lock (ChainGate)
		{
			if (cancelled != null && cancelled())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
			}
			if (!streaming && !Drain())
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUn();
			}
			byte command = (byte)(streaming ? 70u : 65u);
			long num = Stopwatch.GetTimestamp() + 10000 * Stopwatch.Frequency / 1000;
			int num2 = 0;
			int num3 = 0;
			while (num2 < array.Length)
			{
				if (cancelled != null && cancelled())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
				}
				if (Stopwatch.GetTimestamp() >= num)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUO();
				}
				int length = Math.Min(501, array.Length - num2);
				if (!Write(TlLcdProtocol.FrameChunk(command, array.Length, num3, array.AsSpan(num2, length))))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
				}
				if (!streaming && !TlLcdProtocol.TryPayload(_link.Read(500), command, out var _))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ens();
				}
				num2 += 501;
				num3++;
			}
			return null;
		}
	}

	public TlLcdIdentity? ReadIdentity(out string? error)
	{
		lock (ChainGate)
		{
			byte[] array = ReadQueryResponse(62, out error);
			if (array == null)
			{
				return null;
			}
			if (array.Length < 45)
			{
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pL();
				return null;
			}
			Span<byte> span = array.AsSpan(11);
			return new TlLcdIdentity(Text(span.Slice(0, 32)), span[32], span[33]);
		}
	}

	public TlLcdHandshake? ReadHandshake(out string? error)
	{
		lock (ChainGate)
		{
			byte[] array = ReadQueryResponse(60, out error);
			if (array == null)
			{
				return null;
			}
			if (array.Length < 14)
			{
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUo();
				return null;
			}
			Span<byte> span = array.AsSpan(11);
			return new TlLcdHandshake(span[0], (span[1] << 8) | span[2]);
		}
	}

	public string? ReadFirmware(out string? error)
	{
		lock (ChainGate)
		{
			byte[] array = ReadQuery(61, out error);
			if (array == null)
			{
				return null;
			}
			if (!TlLcdProtocol.TryPayload(_link.Read(3000), 61, out var _))
			{
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUP();
				return null;
			}
			return Text(array);
		}
	}

	private byte[]? ReadQuery(byte command, out string? error)
	{
		byte[] array = ReadQueryResponse(command, out error);
		if (array == null || !TlLcdProtocol.TryPayload(array, command, out var payload))
		{
			return null;
		}
		return payload;
	}

	private byte[]? ReadQueryResponse(byte command, out string? error)
	{
		error = null;
		if (!Drain())
		{
			error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eUn();
			return null;
		}
		if (!Write(TlLcdProtocol.Query(command)))
		{
			error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pg();
			return null;
		}
		byte[] array = _link.Read(3000);
		if (TlLcdProtocol.TryPayload(array, command, out var _))
		{
			return array;
		}
		error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ens();
		return null;
	}

	private bool Drain()
	{
		for (int i = 0; i < 8; i++)
		{
			if (_link.Read(1) == null)
			{
				return true;
			}
		}
		return false;
	}

	private bool Write(byte[] report)
	{
		if (TlLcdProtocol.Allowed(report))
		{
			return _link.Write(report);
		}
		return false;
	}

	private static string Text(ReadOnlySpan<byte> data)
	{
		int num = data.IndexOf<byte>(0);
		if (num >= 0)
		{
			data = data.Slice(0, num);
		}
		return Encoding.ASCII.GetString(data).Trim();
	}
}
