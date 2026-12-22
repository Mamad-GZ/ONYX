using System;
using System.Diagnostics;
using System.Text;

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
		_link = link ?? throw new ArgumentNullException("link");
	}

	public string? Configure(int brightness, int rotation, Func<bool>? cancelled = null)
	{
		bool flag = ((brightness < 0 || brightness > 100) ? true : false);
		bool flag2 = flag;
		if (!flag2)
		{
			bool flag3;
			switch (rotation)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			flag2 = !flag3;
		}
		if (flag2)
		{
			return "bad_value";
		}
		lock (ChainGate)
		{
			if (cancelled != null && cancelled())
			{
				return "cancelled";
			}
			if (!Drain())
			{
				return "input_busy";
			}
			if (!Write(TlLcdProtocol.Control(brightness, rotation, 5)))
			{
				return "write_failed";
			}
			if (!TlLcdProtocol.TryPayload(_link.Read(500), 64, out byte[] payload))
			{
				return "bad_response";
			}
			if (cancelled != null && cancelled())
			{
				return "cancelled";
			}
			if (!Write(TlLcdProtocol.Control(brightness, rotation, 1)))
			{
				return "write_failed";
			}
			byte[] array = _link.Read(500);
			return (array == null || TlLcdProtocol.TryPayload(array, 64, out payload)) ? null : "bad_response";
		}
	}

	public string? SendFrame(byte[] jpeg, bool streaming = true, Func<bool>? cancelled = null)
	{
		if (jpeg == null || jpeg.Length > 65535)
		{
			return "bad_size";
		}
		byte[] array = (byte[])jpeg.Clone();
		if (!TlLcdProtocol.ValidateJpeg(array, out string reason))
		{
			return reason;
		}
		lock (ChainGate)
		{
			if (cancelled != null && cancelled())
			{
				return "cancelled";
			}
			if (!streaming && !Drain())
			{
				return "input_busy";
			}
			byte command = (byte)(streaming ? 70 : 65);
			long num = Stopwatch.GetTimestamp() + 10000 * Stopwatch.Frequency / 1000;
			int num2 = 0;
			int num3 = 0;
			while (num2 < array.Length)
			{
				if (cancelled != null && cancelled())
				{
					return "cancelled";
				}
				if (Stopwatch.GetTimestamp() >= num)
				{
					return "transfer_timeout";
				}
				int length = Math.Min(501, array.Length - num2);
				if (!Write(TlLcdProtocol.FrameChunk(command, array.Length, num3, array.AsSpan(num2, length))))
				{
					return "write_failed";
				}
				if (!streaming && !TlLcdProtocol.TryPayload(_link.Read(500), command, out byte[] _))
				{
					return "bad_response";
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
				error = "bad_identity";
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
				error = "bad_handshake";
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
			if (!TlLcdProtocol.TryPayload(_link.Read(3000), 61, out byte[] _))
			{
				error = "bad_firmware_date";
				return null;
			}
			return Text(array);
		}
	}

	private byte[]? ReadQuery(byte command, out string? error)
	{
		byte[] array = ReadQueryResponse(command, out error);
		if (array == null || !TlLcdProtocol.TryPayload(array, command, out byte[] payload))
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
			error = "input_busy";
			return null;
		}
		if (!Write(TlLcdProtocol.Query(command)))
		{
			error = "write_failed";
			return null;
		}
		byte[] array = _link.Read(3000);
		if (TlLcdProtocol.TryPayload(array, command, out byte[] _))
		{
			return array;
		}
		error = "bad_response";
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
