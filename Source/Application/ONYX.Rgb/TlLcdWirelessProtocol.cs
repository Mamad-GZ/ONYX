using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class TlLcdWirelessProtocol
{
	public sealed class PacketBuilder
	{
		private readonly Func<long> _milliseconds;

		private readonly object _gate = new object();

		private uint _lastTimestamp;

		public PacketBuilder(Func<long>? milliseconds = null)
		{
			Stopwatch watch = Stopwatch.StartNew();
			_milliseconds = milliseconds ?? ((Func<long>)(() => watch.ElapsedMilliseconds));
		}

		public byte[] FirmwareQuery()
		{
			return Build(10, ReadOnlySpan<byte>.Empty);
		}

		public byte[] RevisionQuery()
		{
			return Build(128, ReadOnlySpan<byte>.Empty, revision: true);
		}

		public byte[] FrameRate()
		{
			return Build(15, "x"u8);
		}

		public byte[] Brightness(int percent)
		{
			return Build(14, new byte[1] { MapBrightness(percent) });
		}

		public byte[] Rotation(int degrees)
		{
			bool flag;
			switch (degrees)
			{
			case 0:
			case 90:
			case 180:
			case 270:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (!flag)
			{
				throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NI());
			}
			return Build(13, new byte[1] { (byte)(degrees / 90) });
		}

		public byte[] Frame(ReadOnlySpan<byte> jpeg)
		{
			int length = jpeg.Length;
			if (length < 32 || length > 101888)
			{
				throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.no());
			}
			byte[] array = new byte[102400];
			jpeg.CopyTo(array.AsSpan(512));
			if (!ValidateJpeg(array.AsSpan(512, jpeg.Length), out var reason))
			{
				throw new ArgumentException(reason, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.no());
			}
			Span<byte> span = stackalloc byte[4];
			BinaryPrimitives.WriteUInt32BigEndian(span, (uint)jpeg.Length);
			Build(101, span).CopyTo(array, 0);
			return array;
		}

		private byte[] Build(byte command, ReadOnlySpan<byte> parameters, bool revision = false)
		{
			lock (_gate)
			{
				long num = _milliseconds();
				if (num < 0 || num > uint.MaxValue || _lastTimestamp == uint.MaxValue)
				{
					throw new TlLcdWirelessClockException();
				}
				uint num2 = (uint)num;
				if (num2 <= _lastTimestamp)
				{
					num2 = _lastTimestamp + 1;
				}
				_lastTimestamp = num2;
				byte[] array = new byte[revision ? 500 : 504];
				array[0] = command;
				array[2] = 26;
				array[3] = 109;
				BinaryPrimitives.WriteUInt32LittleEndian(array.AsSpan(4, 4), num2);
				parameters.CopyTo(array.AsSpan(8));
				using DES dES = CreateDes();
				byte[] array2 = dES.EncryptCbc(array, Key);
				if (!revision)
				{
					return array2;
				}
				byte[] array3 = new byte[512];
				array2.CopyTo(array3, 0);
				array3[510] = 161;
				array3[511] = 26;
				return array3;
			}
		}
	}

	public const ushort Vid = 7358;

	public const ushort Pid = 6;

	public const int HeaderSize = 512;

	public const int PacketSize = 102400;

	public const int MaxJpegBytes = 101888;

	public const int Side = 400;

	public const byte CmdFirmware = 10;

	public const byte CmdRotation = 13;

	public const byte CmdBrightness = 14;

	public const byte CmdFrameRate = 15;

	public const byte CmdJpeg = 101;

	public const byte CmdRevision = 128;

	private static readonly byte[] Key = Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QO());

	public static byte MapBrightness(int percent)
	{
		if (percent < 0 || percent > 100)
		{
			throw new ArgumentOutOfRangeException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nh());
		}
		ReadOnlySpan<byte> readOnlySpan = new byte[5] { 0, 25, 50, 75, 100 };
		ReadOnlySpan<byte> readOnlySpan2 = new byte[5] { 0, 10, 30, 40, 100 };
		for (int i = 1; i < readOnlySpan.Length; i++)
		{
			if (percent <= readOnlySpan[i])
			{
				int num = readOnlySpan[i] - readOnlySpan[i - 1];
				return (byte)(readOnlySpan2[i - 1] + ((percent - readOnlySpan[i - 1]) * (readOnlySpan2[i] - readOnlySpan2[i - 1]) + num / 2) / num);
			}
		}
		return 100;
	}

	public static bool Allowed(ReadOnlySpan<byte> packet)
	{
		int length = packet.Length;
		if (length != 512 && length != 102400)
		{
			return false;
		}
		if (packet.Length == 512 && packet[510] == 161 && packet[511] == 26 && Zero(packet.Slice(504, 6)) && TryDecode(packet.Slice(0, 504), revision: true, out var plain) && ValidPrefix(plain) && plain[0] == 128 && Zero(plain.AsSpan(8)))
		{
			return true;
		}
		if (TryDecode(packet.Slice(0, 512), revision: false, out var plain2))
		{
			if (!ValidPrefix(plain2))
			{
				return false;
			}
			switch (plain2[0])
			{
			case 10:
				if (packet.Length == 512)
				{
					return Zero(plain2.AsSpan(8));
				}
				return false;
			case 13:
				if (packet.Length == 512 && plain2[8] <= 3)
				{
					return Zero(plain2.AsSpan(9));
				}
				return false;
			case 14:
				if (packet.Length == 512 && plain2[8] <= 100)
				{
					return Zero(plain2.AsSpan(9));
				}
				return false;
			case 15:
				if (packet.Length == 512 && plain2[8] == 120)
				{
					return Zero(plain2.AsSpan(9));
				}
				return false;
			case 101:
			{
				if (packet.Length != 102400 || !Zero(plain2.AsSpan(12)))
				{
					return false;
				}
				uint num = BinaryPrimitives.ReadUInt32BigEndian(plain2.AsSpan(8, 4));
				if (num >= 32 && num <= 101888 && ValidateJpeg(packet.Slice(512, (int)num), out var _))
				{
					length = (int)(512 + num);
					return Zero(packet.Slice(length, packet.Length - length));
				}
				return false;
			}
			default:
				return false;
			}
		}
		return false;
	}

	private static DES CreateDes()
	{
		DES dES = DES.Create();
		dES.Key = Key;
		return dES;
	}

	private static bool TryDecode(ReadOnlySpan<byte> encoded, bool revision, out byte[] plain)
	{
		plain = Array.Empty<byte>();
		try
		{
			using DES dES = CreateDes();
			plain = dES.DecryptCbc(encoded, Key);
			return plain.Length == (revision ? 500 : 504);
		}
		catch (CryptographicException)
		{
			return false;
		}
	}

	private static bool ValidPrefix(byte[] plain)
	{
		if (plain[1] == 0 && plain[2] == 26 && plain[3] == 109)
		{
			return BinaryPrimitives.ReadUInt32LittleEndian(plain.AsSpan(4, 4)) != 0;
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

	public static bool ValidateJpeg(ReadOnlySpan<byte> jpeg, out string reason)
	{
		reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ml();
		int length = jpeg.Length;
		if (length < 32 || length > 101888)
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
}
