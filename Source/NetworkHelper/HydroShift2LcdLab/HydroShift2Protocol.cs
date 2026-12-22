using System;
using System.Security.Cryptography;
using System.Text;

namespace ONYX.HydroShift2LcdLab;

internal static class HydroShift2Protocol
{
	internal const int HeaderLength = 512;

	internal const int MaxJpegLength = 153600;

	private const int PlainLength = 500;

	private const int EncryptedLength = 504;

	private static readonly byte[] Key = Encoding.ASCII.GetBytes("slv3tuzx");

	internal static byte[] BuildGetVersion(uint tick)
	{
		return Header(H2Command.GetVersion, tick, 0);
	}

	internal static byte[] BuildStopPlay(uint tick)
	{
		return Header(H2Command.StopPlay, tick, 0);
	}

	internal static byte[] BuildStopClock(uint tick)
	{
		return Header(H2Command.StopClock, tick, 0);
	}

	internal static byte[] BuildQueryBufferLevel(uint tick)
	{
		return Header(H2Command.QueryBufferLevel, tick, 0);
	}

	internal static byte[] BuildBrightness(int value, uint tick)
	{
		if (value < 0 || value > 100)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		return Header(H2Command.Brightness, tick, value);
	}

	internal static byte[] BuildTransparentOverlay(uint tick)
	{
		byte[] array = TransparentOverlay.Bytes();
		byte[] array2 = Header(H2Command.TransparentOverlay, tick, array.Length);
		byte[] array3 = new byte[array2.Length + array.Length];
		Buffer.BlockCopy(array2, 0, array3, 0, array2.Length);
		Buffer.BlockCopy(array, 0, array3, array2.Length, array.Length);
		return array3;
	}

	internal static byte[] BuildJpeg(byte[] jpeg, uint tick)
	{
		ValidateJpeg(jpeg);
		byte[] src = Header(H2Command.Jpeg, tick, jpeg.Length);
		byte[] array = new byte[512 + jpeg.Length];
		Buffer.BlockCopy(src, 0, array, 0, 512);
		Buffer.BlockCopy(jpeg, 0, array, 512, jpeg.Length);
		return array;
	}

	private static byte[] Header(H2Command command, uint tick, int payloadLength)
	{
		if (tick == 0)
		{
			throw new ArgumentOutOfRangeException("tick", "Protocol timestamps must start above zero.");
		}
		byte[] array = new byte[500];
		array[0] = (byte)command;
		array[2] = 26;
		array[3] = 109;
		array[4] = (byte)tick;
		array[5] = (byte)(tick >> 8);
		array[6] = (byte)(tick >> 16);
		array[7] = (byte)(tick >> 24);
		switch (command)
		{
		case H2Command.Brightness:
			if (payloadLength < 0 || payloadLength > 100)
			{
				throw new ArgumentOutOfRangeException("payloadLength");
			}
			array[8] = (byte)payloadLength;
			break;
		case H2Command.GetVersion:
		case H2Command.StopClock:
		case H2Command.QueryBufferLevel:
		case H2Command.StopPlay:
			if (payloadLength != 0)
			{
				throw new ArgumentException("Control commands cannot carry a payload.");
			}
			break;
		case H2Command.Jpeg:
		case H2Command.TransparentOverlay:
			if (payloadLength <= 0 || payloadLength > 153600)
			{
				throw new ArgumentOutOfRangeException("payloadLength");
			}
			array[8] = (byte)(payloadLength >> 24);
			array[9] = (byte)(payloadLength >> 16);
			array[10] = (byte)(payloadLength >> 8);
			array[11] = (byte)payloadLength;
			break;
		default:
			throw new ArgumentException("Command is outside the phase-one allowlist.");
		}
		using DES dES = NewDes();
		using ICryptoTransform cryptoTransform = dES.CreateEncryptor();
		byte[] array2 = cryptoTransform.TransformFinalBlock(array, 0, 500);
		if (array2.Length != 504)
		{
			throw new CryptographicException("Unexpected DES envelope length.");
		}
		byte[] array3 = new byte[512];
		Buffer.BlockCopy(array2, 0, array3, 0, 504);
		array3[510] = 161;
		array3[511] = 26;
		return array3;
	}

	private static DES NewDes()
	{
		DES dES = DES.Create();
		dES.Key = Key;
		dES.IV = Key;
		dES.Mode = CipherMode.CBC;
		dES.Padding = PaddingMode.PKCS7;
		return dES;
	}

	internal static bool Allowed(byte[] packet)
	{
		H2Command command;
		uint tick;
		return TryClassify(packet, out command, out tick);
	}

	internal static bool TryClassify(byte[] packet, out H2Command command, out uint tick)
	{
		command = (H2Command)0;
		tick = 0u;
		if (packet == null || packet.Length < 512 || packet.Length > 154112)
		{
			return false;
		}
		if (packet[510] != 161 || packet[511] != 26)
		{
			return false;
		}
		for (int i = 504; i < 510; i++)
		{
			if (packet[i] != 0)
			{
				return false;
			}
		}
		byte[] array;
		try
		{
			using DES dES = NewDes();
			using ICryptoTransform cryptoTransform = dES.CreateDecryptor();
			array = cryptoTransform.TransformFinalBlock(packet, 0, 504);
		}
		catch (CryptographicException)
		{
			return false;
		}
		if (array.Length != 500 || array[1] != 0 || array[2] != 26 || array[3] != 109)
		{
			return false;
		}
		uint num = (uint)(array[4] | (array[5] << 8) | (array[6] << 16) | (array[7] << 24));
		if (num == 0)
		{
			return false;
		}
		H2Command h2Command = (H2Command)array[0];
		int num2 = 8;
		switch (h2Command)
		{
		case H2Command.Brightness:
			if (packet.Length != 512 || array[8] > 100)
			{
				return false;
			}
			num2 = 9;
			break;
		case H2Command.GetVersion:
		case H2Command.StopClock:
		case H2Command.QueryBufferLevel:
		case H2Command.StopPlay:
			if (packet.Length != 512)
			{
				return false;
			}
			break;
		case H2Command.TransparentOverlay:
			if ((uint)((array[8] << 24) | (array[9] << 16) | (array[10] << 8) | array[11]) != packet.Length - 512 || !TransparentOverlay.Matches(packet, 512))
			{
				return false;
			}
			num2 = 12;
			break;
		case H2Command.Jpeg:
		{
			uint num3 = (uint)((array[8] << 24) | (array[9] << 16) | (array[10] << 8) | array[11]);
			if (num3 == 0 || num3 > 153600 || num3 != packet.Length - 512)
			{
				return false;
			}
			byte[] array2 = new byte[num3];
			Buffer.BlockCopy(packet, 512, array2, 0, array2.Length);
			try
			{
				ValidateJpeg(array2);
			}
			catch (ArgumentException)
			{
				return false;
			}
			num2 = 12;
			break;
		}
		default:
			return false;
		}
		for (int j = num2; j < 500; j++)
		{
			if (array[j] != 0)
			{
				return false;
			}
		}
		command = h2Command;
		tick = num;
		return true;
	}

	internal static bool TryParseFirmware(byte[] reply, out string firmware)
	{
		firmware = null;
		if (reply == null || reply.Length < 40 || reply.Length > 512 || reply[0] != 10)
		{
			return false;
		}
		int i;
		for (i = 8; i < 40 && reply[i] != 0; i++)
		{
			if (reply[i] < 32 || reply[i] > 126)
			{
				return false;
			}
		}
		if (i == 8)
		{
			return false;
		}
		firmware = Encoding.ASCII.GetString(reply, 8, i - 8);
		return true;
	}

	internal static void ValidateJpeg(byte[] jpeg)
	{
		if (jpeg == null || jpeg.Length < 4 || jpeg.Length > 153600)
		{
			Invalid("JPEG size is outside the phase-one limit.");
		}
		if (jpeg[0] != byte.MaxValue || jpeg[1] != 216)
		{
			Invalid("Only a JPEG image is permitted.");
		}
		int i = 2;
		bool flag = false;
		int restartInterval = 0;
		int[] array = new int[3];
		int[] array2 = new int[3];
		bool[] array3 = new bool[4];
		bool[] array4 = new bool[4];
		bool[] array5 = new bool[4];
		while (i < jpeg.Length)
		{
			if (jpeg[i++] != byte.MaxValue)
			{
				Invalid("Invalid JPEG marker alignment.");
			}
			for (; i < jpeg.Length && jpeg[i] == byte.MaxValue; i++)
			{
			}
			if (i >= jpeg.Length)
			{
				Invalid("Truncated JPEG marker.");
			}
			byte b = jpeg[i++];
			switch (b)
			{
			case 0:
			case 1:
			case 208:
			case 209:
			case 210:
			case 211:
			case 212:
			case 213:
			case 214:
			case 215:
			case 216:
			case 217:
				Invalid("Unexpected JPEG marker before image data.");
				break;
			}
			if (i + 2 > jpeg.Length)
			{
				Invalid("Truncated JPEG segment.");
			}
			int num = Read16(jpeg, i);
			if (num < 2 || num > jpeg.Length - i)
			{
				Invalid("Invalid JPEG segment length.");
			}
			int num2 = i + 2;
			int num3 = i + num;
			switch (b)
			{
			case 192:
			{
				if (flag || num != 17 || jpeg[num2] != 8 || Read16(jpeg, num2 + 1) != 480 || Read16(jpeg, num2 + 3) != 480 || jpeg[num2 + 5] != 3)
				{
					Invalid("The lab requires one 480x480, eight-bit, three-component baseline JPEG.");
				}
				flag = true;
				int num7 = 0;
				for (int m = 0; m < 3; m++)
				{
					int num8 = num2 + 6 + m * 3;
					byte b4 = jpeg[num8 + 1];
					int num9 = b4 >> 4;
					int num10 = b4 & 0xF;
					if (num9 < 1 || num9 > 2 || num10 < 1 || num10 > 2 || jpeg[num8 + 2] > 3)
					{
						Invalid("Unsupported JPEG component sampling or table.");
					}
					for (int n = 0; n < m; n++)
					{
						if (array[n] == jpeg[num8])
						{
							Invalid("Duplicate JPEG component.");
						}
					}
					array[m] = jpeg[num8];
					array2[m] = jpeg[num8 + 2];
					num7 += num9 * num10;
				}
				if (num7 > 10)
				{
					Invalid("Unsupported JPEG sampling block count.");
				}
				break;
			}
			case 219:
			{
				int k;
				for (k = num2; k < num3; k += 64)
				{
					byte b3 = jpeg[k++];
					if (b3 >> 4 != 0 || (b3 & 0xF) > 3 || num3 - k < 64)
					{
						Invalid("Invalid baseline JPEG quantization table.");
					}
					for (int l = 0; l < 64; l++)
					{
						if (jpeg[k + l] == 0)
						{
							Invalid("Zero JPEG quantization value.");
						}
					}
					array3[b3 & 0xF] = true;
				}
				if (k == num2)
				{
					Invalid("Empty JPEG quantization segment.");
				}
				break;
			}
			case 196:
			{
				int num11 = num2;
				while (num11 < num3)
				{
					byte b5 = jpeg[num11++];
					int num12 = b5 >> 4;
					int num13 = b5 & 0xF;
					if (num12 > 1 || num13 > 3 || num3 - num11 < 16)
					{
						Invalid("Invalid JPEG Huffman table.");
					}
					int num14 = 0;
					int num15 = 1;
					for (int num16 = 0; num16 < 16; num16++)
					{
						num14 += jpeg[num11 + num16];
						num15 = num15 * 2 - jpeg[num11 + num16];
						if (num15 < 0)
						{
							Invalid("Oversubscribed JPEG Huffman table.");
						}
					}
					num11 += 16;
					if (num14 == 0 || num14 > 256 || num14 > num3 - num11)
					{
						Invalid("Invalid JPEG Huffman symbol count.");
					}
					if (num12 == 0)
					{
						array4[num13] = true;
					}
					else
					{
						array5[num13] = true;
					}
					num11 += num14;
				}
				if (num11 == num2)
				{
					Invalid("Empty JPEG Huffman segment.");
				}
				break;
			}
			case 221:
				if (num != 4)
				{
					Invalid("Invalid JPEG restart interval.");
				}
				restartInterval = Read16(jpeg, num2);
				break;
			case 218:
			{
				if (!flag || num != 12 || jpeg[num2] != 3 || jpeg[num3 - 3] != 0 || jpeg[num3 - 2] != 63 || jpeg[num3 - 1] != 0)
				{
					Invalid("Only a single interleaved baseline JPEG scan is permitted.");
				}
				bool[] array6 = new bool[3];
				for (int j = 0; j < 3; j++)
				{
					int num4 = Array.IndexOf(array, jpeg[num2 + 1 + j * 2]);
					byte b2 = jpeg[num2 + 2 + j * 2];
					int num5 = b2 >> 4;
					int num6 = b2 & 0xF;
					if (num4 < 0 || array6[num4] || num5 > 3 || num6 > 3 || !array4[num5] || !array5[num6] || !array3[array2[num4]])
					{
						Invalid("JPEG scan refers to a missing component or table.");
					}
					array6[num4] = true;
				}
				ValidateEntropy(jpeg, num3, restartInterval);
				return;
			}
			default:
				if (b != 254)
				{
					Invalid("Unsupported JPEG coding marker; progressive, lossless and multiscan media are excluded.");
				}
				break;
			case 224:
			case 225:
			case 226:
			case 227:
			case 228:
			case 229:
			case 230:
			case 231:
			case 232:
			case 233:
			case 234:
			case 235:
			case 236:
			case 237:
			case 238:
			case 239:
				break;
			}
			i = num3;
		}
		Invalid("JPEG scan or end marker is missing.");
	}

	private static void ValidateEntropy(byte[] jpeg, int start, int restartInterval)
	{
		bool flag = false;
		int num = 0;
		int i = start;
		while (i < jpeg.Length)
		{
			if (jpeg[i++] != byte.MaxValue)
			{
				flag = true;
				continue;
			}
			if (i >= jpeg.Length)
			{
				Invalid("Truncated JPEG entropy marker.");
			}
			for (; i < jpeg.Length && jpeg[i] == byte.MaxValue; i++)
			{
			}
			if (i >= jpeg.Length)
			{
				Invalid("Truncated JPEG entropy marker.");
			}
			byte b = jpeg[i++];
			switch (b)
			{
			case 0:
				flag = true;
				break;
			case 208:
			case 209:
			case 210:
			case 211:
			case 212:
			case 213:
			case 214:
			case 215:
				if (restartInterval == 0 || b != 208 + num)
				{
					Invalid("Unexpected JPEG restart marker.");
				}
				num = (num + 1) & 7;
				break;
			default:
				if (((b == 217) & flag) && i == jpeg.Length)
				{
					return;
				}
				Invalid("Unexpected JPEG scan/end marker or trailing data.");
				break;
			}
		}
		Invalid("JPEG end marker is missing.");
	}

	private static int Read16(byte[] bytes, int offset)
	{
		return (bytes[offset] << 8) | bytes[offset + 1];
	}

	private static void Invalid(string reason)
	{
		throw new ArgumentException(reason, "jpeg");
	}
}
