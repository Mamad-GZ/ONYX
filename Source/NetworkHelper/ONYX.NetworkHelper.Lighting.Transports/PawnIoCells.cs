using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Transports;

public static class PawnIoCells
{
	public const uint DeviceType = 41394u;

	public const uint MethodBuffered = 0u;

	public const uint FileAnyAccess = 0u;

	public const uint IoctlLoadBinary = 2712805508u;

	public const uint IoctlExecuteFn = 2712805636u;

	public const int NameFieldBytes = 32;

	public const int MaxNameChars = 31;

	public const string NamePrefix = "ioctl_";

	public const int MaxCells = 64;

	public const int XferInCells = 9;

	public const int XferOutCells = 5;

	public const int IdentityOutCells = 3;

	public const int PositiveControlInCells = 3;

	public const string FnIdentity = "ioctl_identity";

	public const string FnXfer = "ioctl_smbus_xfer";

	public const string FnSleepMode = "ioctl_set_sleep_mode";

	public const string FnPortSel = "ioctl_piix4_port_sel";

	public const string FnWriteProtection = "ioctl_write_protection";

	public const string FnClockFreq = "ioctl_clock_freq";

	public const ulong PortQueryCell = ulong.MaxValue;

	public const int SleepModeAlwaysSleep = 2;

	public const string IdentityI801 = "i801";

	public const string IdentityPiix4 = "PIIX4";

	public const ulong Piix4PrimaryBase = 2816uL;

	public const int StatusSuccess = 0;

	public const int StatusPending = 259;

	public const int StatusDeviceBusy = -2147483631;

	public const int StatusUnsuccessful = -1073741823;

	public const int StatusNotImplemented = -1073741822;

	public const int StatusInvalidHandle = -1073741816;

	public const int StatusInvalidParameter = -1073741811;

	public const int StatusNoSuchDevice = -1073741810;

	public const int StatusBufferTooSmall = -1073741789;

	public const int StatusObjectNameNotFound = -1073741772;

	public const int StatusIoTimeout = -1073741643;

	public const int StatusNotSupported = -1073741637;

	public const int StatusIoDeviceError = -1073741435;

	public const int StatusDeviceProtocolError = -1073741434;

	public const int StatusRetry = -1073741267;

	public const int StatusInvalidImageHash = -1073740760;

	private static readonly HashSet<uint> DramControllers = new HashSet<uint>
	{
		270694667u, 2156280368u, 2156306723u, 2156273797u, 2156307107u, 2156307235u, 2156267171u, 2156307363u, 2156282787u, 2156296867u,
		2156296739u, 2156298019u
	};

	public static int DramControllerCount => DramControllers.Count;

	public static uint CtlCode(uint deviceType, uint function, uint method, uint access)
	{
		return (deviceType << 16) | (access << 14) | (function << 2) | method;
	}

	public static bool NtSuccess(int status)
	{
		return status >= 0;
	}

	public static TxResult ClassifyXfer(int status)
	{
		if (status < 0)
		{
			switch (status)
			{
			case -1073741810:
				return TxResult.Nack;
			case -1073741643:
				return TxResult.Timeout;
			case -2147483631:
				return TxResult.Busy;
			case -1073741435:
			case -1073741434:
			case -1073741267:
				return TxResult.BusError;
			case -1073741816:
			case -1073741811:
			case -1073741789:
			case -1073741772:
			case -1073741637:
				return TxResult.ProgrammingError;
			default:
				return TxResult.BusError;
			}
		}
		return TxResult.Ok;
	}

	public static PawnIoLoadOutcome ClassifyLoad(int status)
	{
		if (status >= 0)
		{
			return PawnIoLoadOutcome.Loaded;
		}
		bool flag = ((status == -1073741822 || status == -1073741637) ? true : false);
		return flag ? PawnIoLoadOutcome.NoController : PawnIoLoadOutcome.Failed;
	}

	public static string Describe(int status)
	{
		(string, int) tuple = status switch
		{
			0 => ("SUCCESS", 0), 
			259 => ("PENDING", 997), 
			-2147483631 => ("DEVICE_BUSY", 170), 
			-1073741823 => ("UNSUCCESSFUL", 31), 
			-1073741822 => ("NOT_IMPLEMENTED", 1), 
			-1073741816 => ("INVALID_HANDLE", 6), 
			-1073741811 => ("INVALID_PARAMETER", 87), 
			-1073741810 => ("NO_SUCH_DEVICE", 2), 
			-1073741789 => ("BUFFER_TOO_SMALL", 122), 
			-1073741772 => ("OBJECT_NAME_NOT_FOUND", 2), 
			-1073741643 => ("IO_TIMEOUT", 121), 
			-1073741637 => ("NOT_SUPPORTED", 50), 
			-1073741435 => ("IO_DEVICE_ERROR", 1117), 
			-1073741434 => ("DEVICE_PROTOCOL_ERROR", 1117), 
			-1073741267 => ("RETRY", 1237), 
			-1073740760 => ("INVALID_IMAGE_HASH", 577), 
			_ => ("?", -1), 
		};
		string item = tuple.Item1;
		int item2 = tuple.Item2;
		uint num = (uint)status;
		string text = "0x" + num.ToString("X8");
		if (item2 < 0)
		{
			return text;
		}
		return text + " " + item + " (win32 " + item2 + ")";
	}

	public static bool TryEncodeName(string? name, Span<byte> field)
	{
		if (field.Length != 32 || name == null || name.Length <= "ioctl_".Length || name.Length > 31)
		{
			return false;
		}
		if (!name.StartsWith("ioctl_", StringComparison.Ordinal))
		{
			return false;
		}
		foreach (char c in name)
		{
			if (c < '!' || c > '~')
			{
				return false;
			}
		}
		field.Clear();
		Encoding.ASCII.GetBytes(name, field);
		return true;
	}

	public static bool TryBuildExecuteInput(string? name, ReadOnlySpan<ulong> cells, out byte[] buffer)
	{
		buffer = Array.Empty<byte>();
		if (cells.Length > 64)
		{
			return false;
		}
		byte[] array = new byte[32 + 8 * cells.Length];
		if (!TryEncodeName(name, array.AsSpan(0, 32)))
		{
			return false;
		}
		for (int i = 0; i < cells.Length; i++)
		{
			BinaryPrimitives.WriteUInt64LittleEndian(array.AsSpan(32 + 8 * i, 8), cells[i]);
		}
		buffer = array;
		return true;
	}

	public static void CellsFromBytes(ReadOnlySpan<byte> bytes, Span<ulong> cells)
	{
		for (int i = 0; i < cells.Length; i++)
		{
			cells[i] = ((8 * i + 8 <= bytes.Length) ? BinaryPrimitives.ReadUInt64LittleEndian(bytes.Slice(8 * i, 8)) : 0);
		}
	}

	public static bool TryPackXfer(byte addr7, in SmbusOp op, Span<ulong> cells)
	{
		if (cells.Length != 9 || addr7 > 127)
		{
			return false;
		}
		cells.Clear();
		cells[0] = addr7;
		cells[1] = (ulong)((!op.Write) ? 1 : 0);
		cells[2] = op.Command;
		cells[3] = (ulong)op.Protocol;
		byte[] data = op.Data;
		int num = data?.Length ?? 0;
		switch (op.Protocol)
		{
		case SmbusProtocol.ByteData:
			if (op.Write)
			{
				if (num != 1 || op.ReadLen != 0)
				{
					return false;
				}
				cells[4] = data[0];
				return true;
			}
			if (num == 0)
			{
				return op.ReadLen == 1;
			}
			return false;
		case SmbusProtocol.WordData:
			if (op.Write)
			{
				if (num != 2 || op.ReadLen != 0)
				{
					return false;
				}
				cells[4] = (ulong)(data[0] | (data[1] << 8));
				return true;
			}
			if (num == 0)
			{
				return op.ReadLen == 2;
			}
			return false;
		case SmbusProtocol.BlockData:
			if (op.Write)
			{
				if (num < 1 || num > 32 || op.ReadLen != 0)
				{
					return false;
				}
				Span<byte> span = stackalloc byte[40];
				span.Clear();
				span[0] = (byte)num;
				data.AsSpan().CopyTo(span.Slice(1));
				for (int i = 0; i < 5; i++)
				{
					cells[4 + i] = BinaryPrimitives.ReadUInt64LittleEndian(span.Slice(8 * i, 8));
				}
				return true;
			}
			if (num == 0 && op.ReadLen >= 1)
			{
				return op.ReadLen <= 32;
			}
			return false;
		case SmbusProtocol.I2cBlockData:
			if (op.Write || num != 0 || op.ReadLen < 1 || op.ReadLen > 32)
			{
				return false;
			}
			cells[4] = (ulong)op.ReadLen;
			return true;
		default:
			return false;
		}
	}

	public static TxResult DecodeRead(in SmbusOp op, bool piix4, ReadOnlySpan<ulong> outCells, Span<byte> readInto, out int readLen)
	{
		readLen = 0;
		if (op.Write || outCells.Length < 1)
		{
			return TxResult.ProgrammingError;
		}
		switch (op.Protocol)
		{
		case SmbusProtocol.ByteData:
			if (readInto.Length < 1)
			{
				return TxResult.ProgrammingError;
			}
			readInto[0] = (byte)(outCells[0] & 0xFF);
			readLen = 1;
			return TxResult.Ok;
		case SmbusProtocol.WordData:
		{
			if (readInto.Length < 2)
			{
				return TxResult.ProgrammingError;
			}
			ulong num = outCells[0] & 0xFFFF;
			readInto[0] = (byte)(num & 0xFF);
			readInto[1] = (byte)(num >> 8);
			readLen = 2;
			return TxResult.Ok;
		}
		case SmbusProtocol.BlockData:
			return DecodeBlock(piix4, outCells, readInto, out readLen);
		case SmbusProtocol.I2cBlockData:
			if (!piix4)
			{
				return DecodeBlock(piix4: false, outCells, readInto, out readLen);
			}
			return TxResult.ProgrammingError;
		default:
			return TxResult.ProgrammingError;
		}
	}

	public static TxResult DecodeBlock(bool piix4, ReadOnlySpan<ulong> outCells, Span<byte> readInto, out int readLen)
	{
		readLen = 0;
		if (outCells.Length != 5)
		{
			return TxResult.ProgrammingError;
		}
		Span<byte> span = stackalloc byte[40];
		for (int i = 0; i < 5; i++)
		{
			BinaryPrimitives.WriteUInt64LittleEndian(span.Slice(8 * i, 8), outCells[i]);
		}
		int num;
		int start;
		if (piix4)
		{
			num = span[0];
			start = 1;
		}
		else
		{
			if (outCells[0] > 32)
			{
				return TxResult.BusError;
			}
			num = (int)outCells[0];
			start = 8;
		}
		if (num < 1 || num > 32 || num > readInto.Length)
		{
			return TxResult.BusError;
		}
		span.Slice(start, num).CopyTo(readInto);
		readInto.Slice(num).Clear();
		readLen = num;
		return TxResult.Ok;
	}

	public static string DecodeAscii(ulong cell)
	{
		StringBuilder stringBuilder = new StringBuilder(8);
		for (int i = 0; i < 8; i++)
		{
			byte b = (byte)(cell >> 8 * i);
			if (b == 0)
			{
				break;
			}
			stringBuilder.Append((char)((b >= 32 && b < 127) ? b : 63));
		}
		return stringBuilder.ToString();
	}

	public static ulong PackAscii(string s)
	{
		ulong num = 0uL;
		for (int i = 0; i < s.Length && i < 8; i++)
		{
			num |= (ulong)(byte)s[i] << 8 * i;
		}
		return num;
	}

	public static (ushort Vendor, ushort Device, ushort SubVendor, ushort SubDevice) DecodePciIds(ulong cell)
	{
		return (Vendor: (ushort)cell, Device: (ushort)(cell >> 16), SubVendor: (ushort)(cell >> 32), SubDevice: (ushort)(cell >> 48));
	}

	public static string FormatControllerId(ushort vendor, ushort device)
	{
		return vendor.ToString("X4") + ":" + device.ToString("X4");
	}

	public static bool IsDramController(ushort vendor, ushort device)
	{
		return DramControllers.Contains((uint)((vendor << 16) | device));
	}
}
