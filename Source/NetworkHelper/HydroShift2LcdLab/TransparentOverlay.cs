using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace ONYX.HydroShift2LcdLab;

internal static class TransparentOverlay
{
	private static readonly byte[] Canonical = Create();

	internal static byte[] Bytes()
	{
		return (byte[])Canonical.Clone();
	}

	internal static bool Matches(byte[] packet, int offset)
	{
		if (packet == null || offset < 0 || packet.Length - offset != Canonical.Length)
		{
			return false;
		}
		for (int i = 0; i < Canonical.Length; i++)
		{
			if (packet[offset + i] != Canonical[i])
			{
				return false;
			}
		}
		return true;
	}

	private static byte[] Create()
	{
		byte[] array = new byte[922080];
		byte[] payload;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			memoryStream.WriteByte(120);
			memoryStream.WriteByte(156);
			using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionLevel.Optimal, leaveOpen: true))
			{
				deflateStream.Write(array, 0, array.Length);
			}
			WriteUInt(memoryStream, (uint)((array.Length % 65521 << 16) | 1));
			payload = memoryStream.ToArray();
		}
		using MemoryStream memoryStream2 = new MemoryStream();
		byte[] array2 = new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };
		memoryStream2.Write(array2, 0, array2.Length);
		byte[] payload2 = new byte[13]
		{
			0, 0, 1, 224, 0, 0, 1, 224, 8, 6,
			0, 0, 0
		};
		Chunk(memoryStream2, "IHDR", payload2);
		Chunk(memoryStream2, "IDAT", payload);
		Chunk(memoryStream2, "IEND", Array.Empty<byte>());
		return memoryStream2.ToArray();
	}

	private static void Chunk(Stream output, string type, byte[] payload)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(type);
		WriteUInt(output, (uint)payload.Length);
		output.Write(bytes, 0, bytes.Length);
		output.Write(payload, 0, payload.Length);
		uint num = uint.MaxValue;
		byte[] array = bytes;
		foreach (byte value in array)
		{
			num = CrcByte(num, value);
		}
		array = payload;
		foreach (byte value2 in array)
		{
			num = CrcByte(num, value2);
		}
		WriteUInt(output, num ^ 0xFFFFFFFFu);
	}

	private static uint CrcByte(uint crc, byte value)
	{
		crc ^= value;
		for (int i = 0; i < 8; i++)
		{
			crc = (((crc & 1) != 0) ? ((crc >> 1) ^ 0xEDB88320u) : (crc >> 1));
		}
		return crc;
	}

	private static void WriteUInt(Stream stream, uint value)
	{
		stream.WriteByte((byte)(value >> 24));
		stream.WriteByte((byte)(value >> 16));
		stream.WriteByte((byte)(value >> 8));
		stream.WriteByte((byte)value);
	}
}
