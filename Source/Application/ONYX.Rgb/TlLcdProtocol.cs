using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class TlLcdProtocol
{
	public const ushort Vid = 1276;

	public const ushort Pid = 29587;

	public const ushort UsagePage = 65286;

	public const int PacketSize = 512;

	public const int HeaderSize = 11;

	public const int ChunkSize = 501;

	public const int Side = 400;

	public const int MaxJpegBytes = 65535;

	public const int MaxFps = 30;

	public const byte ReportId = 2;

	public const byte CmdHandshake = 60;

	public const byte CmdFirmware = 61;

	public const byte CmdIdentity = 62;

	public const byte CmdControl = 64;

	public const byte CmdJpeg = 65;

	public const byte CmdStream = 70;

	public static byte[] Query(byte command)
	{
		if ((uint)(command - 60) > 2u)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NF());
		}
		return Packet(command, 0, 0, ReadOnlySpan<byte>.Empty);
	}

	public static byte[] Control(int brightness, int rotation, byte mode = 1)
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
		bool flag3 = flag;
		if (!flag3)
		{
			flag3 = (mode != 1 && mode != 5) || 1 == 0;
		}
		if (flag3)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KQ());
		}
		Span<byte> span = stackalloc byte[11];
		span.Clear();
		span[0] = mode;
		span[4] = (byte)brightness;
		span[5] = 30;
		span[6] = (byte)(rotation / 90);
		return Packet(64, span.Length, 0, span);
	}

	public static byte[] FrameChunk(byte command, int total, int index, ReadOnlySpan<byte> payload)
	{
		byte[] array = Packet(command, total, index, payload);
		if ((command != 65 && command != 70) || !Allowed(array))
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pz());
		}
		return array;
	}

	private static byte[] Packet(byte command, int total, int index, ReadOnlySpan<byte> payload)
	{
		bool flag = total < 0;
		if (!flag)
		{
			flag = ((index < 0 || index > 16777215) ? true : false);
		}
		if (flag || payload.Length > 501)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pA());
		}
		byte[] array = new byte[512];
		array[0] = 2;
		array[1] = command;
		array[2] = (byte)(total >> 24);
		array[3] = (byte)(total >> 16);
		array[4] = (byte)(total >> 8);
		array[5] = (byte)total;
		array[6] = (byte)(index >> 16);
		array[7] = (byte)(index >> 8);
		array[8] = (byte)index;
		array[9] = (byte)(payload.Length >> 8);
		array[10] = (byte)payload.Length;
		payload.CopyTo(array.AsSpan(11));
		return array;
	}

	public static bool Allowed(ReadOnlySpan<byte> packet)
	{
		if (packet.Length != 512 || packet[0] != 2)
		{
			return false;
		}
		uint num = (uint)((packet[2] << 24) | (packet[3] << 16) | (packet[4] << 8) | packet[5]);
		int num2 = (packet[6] << 16) | (packet[7] << 8) | packet[8];
		int num3 = (packet[9] << 8) | packet[10];
		if (num3 <= 501)
		{
			int num4 = 11 + num3;
			if (Zero(packet.Slice(num4, packet.Length - num4)))
			{
				byte b = packet[1];
				if ((uint)(b - 60) <= 2u)
				{
					if (num == 0 && num2 == 0)
					{
						return num3 == 0;
					}
					return false;
				}
				bool flag;
				bool flag2;
				if (packet[1] == 64)
				{
					ReadOnlySpan<byte> readOnlySpan = packet.Slice(11, num3);
					flag = num == 11 && num2 == 0 && num3 == 11;
					if (flag)
					{
						b = readOnlySpan[0];
						flag2 = ((b == 1 || b == 5) ? true : false);
						flag = flag2;
					}
					if (flag && readOnlySpan[4] <= 100 && readOnlySpan[5] == 30 && readOnlySpan[6] <= 3 && Zero(readOnlySpan.Slice(1, 3)))
					{
						return Zero(readOnlySpan.Slice(7, readOnlySpan.Length - 7));
					}
					return false;
				}
				b = packet[1];
				flag = ((b == 65 || b == 70) ? true : false);
				flag2 = !flag;
				if (!flag2)
				{
					flag2 = ((num < 32 || num > 65535) ? true : false);
				}
				if (flag2)
				{
					return false;
				}
				long num5 = (long)num2 * 501L;
				if (num5 < num)
				{
					return num3 == Math.Min(501L, num - num5);
				}
				return false;
			}
		}
		return false;
	}

	private static bool Zero(ReadOnlySpan<byte> bytes)
	{
		ReadOnlySpan<byte> readOnlySpan = bytes;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			if (readOnlySpan[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool ValidateJpeg(byte[]? jpeg, out string reason)
	{
		if (jpeg == null)
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
			return false;
		}
		return ValidateJpeg(jpeg.AsSpan(), out reason);
	}

	public static bool ValidateJpeg(ReadOnlySpan<byte> jpeg, out string reason)
	{
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
		int length = jpeg.Length;
		if (length < 32 || length > 65535)
		{
			return false;
		}
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mL();
		if (jpeg[0] == byte.MaxValue && jpeg[1] == 216 && jpeg[jpeg.Length - 2] == byte.MaxValue && jpeg[jpeg.Length - 1] == 217)
		{
			bool flag = false;
			int num;
			for (int i = 2; i < jpeg.Length - 2; i += num)
			{
				if (jpeg[i++] != byte.MaxValue)
				{
					return false;
				}
				for (; i < jpeg.Length && jpeg[i] == byte.MaxValue; i++)
				{
				}
				if (i >= jpeg.Length)
				{
					return false;
				}
				byte b = jpeg[i++];
				if (b == 0 || (uint)(b - 216) <= 1u || false || (b >= 208 && b <= 215))
				{
					return false;
				}
				if (i + 2 > jpeg.Length)
				{
					return false;
				}
				num = (jpeg[i] << 8) | jpeg[i + 1];
				if (num < 2 || i + num > jpeg.Length - 2)
				{
					return false;
				}
				bool flag2 = b >= 192 && b <= 207;
				if (flag2)
				{
					flag2 = (b != 196 && b != 200 && b != 204) || 1 == 0;
				}
				if (flag2)
				{
					if (b != 192 || flag || num < 17 || jpeg[i + 2] != 8 || jpeg[i + 7] != 3)
					{
						return false;
					}
					int num2 = (jpeg[i + 3] << 8) | jpeg[i + 4];
					if (((jpeg[i + 5] << 8) | jpeg[i + 6]) != 400 || num2 != 400)
					{
						reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mw();
						return false;
					}
					flag = true;
				}
				if (b == 218)
				{
					if (!flag || num < 6)
					{
						return false;
					}
					reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public static bool TryPayload(byte[]? response, byte command, out byte[] payload)
	{
		payload = Array.Empty<byte>();
		if (response == null || response.Length < 11 || response[0] != 2 || response[1] != command)
		{
			return false;
		}
		int num = (response[9] << 8) | response[10];
		if (num > response.Length - 11 || num > 501)
		{
			return false;
		}
		payload = response.AsSpan(11, num).ToArray();
		return true;
	}
}
