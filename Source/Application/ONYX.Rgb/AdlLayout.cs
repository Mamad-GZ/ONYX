using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public static class AdlLayout
{
	public const int RecordSize = 40;

	public const int OffSize = 0;

	public const int OffLine = 4;

	public const int OffAddress = 8;

	public const int OffOffset = 12;

	public const int OffAction = 16;

	public const int OffSpeed = 20;

	public const int OffDataSize = 24;

	public const int OffData = 32;

	public const int LineOem = 1;

	public const int SpeedKhz = 100;

	public const int ActionRead = 1;

	public const int ActionWrite = 2;

	public const int EnumConnectedAdapters = 1;

	public const int ThreadingLocked = 1;

	public const byte MinAddr7 = 8;

	public const byte MaxAddr7 = 119;

	public const int MaxRead = 4;

	public const int MaxWrite = 64;

	public const int MaxRegisterPayload = 32;

	public const int MaxAdapters = 64;

	public const int AdapterInfoStride = 1572;

	public const int AdapterInfoX2Stride = 1580;

	public const int AiOffSize = 0;

	public const int AiOffAdapterIndex = 4;

	public const int AiOffBusNumber = 264;

	public const int AiOffDeviceNumber = 268;

	public const int AiOffFunctionNumber = 272;

	public const int AiOffVendorId = 276;

	public const int AiOffExist = 796;

	public const int AiOffPnp = 1312;

	public const int AdlMaxPath = 256;

	public const int AmdVendorIdField = 1002;

	public const ushort AmdPciVendor = 4098;

	public const int AdlErrNoAdmin = -23;

	public const int AdlErrNotSupported = -8;

	public const int StatusDenied = -920001;

	public const int StatusRefused = -920002;

	public const int StatusTransportOff = -920003;

	public const int StatusUnknownAdapter = -920004;

	public const int StatusSlow = -920005;

	public static bool IsEnvironmentError(int rc)
	{
		if (rc != -23)
		{
			return rc == -8;
		}
		return true;
	}

	public static bool IsTransportRefusal(int rc)
	{
		if (rc <= -920000)
		{
			return rc > -930000;
		}
		return false;
	}

	private static int Wire(byte addr7)
	{
		return addr7 << 1;
	}

	public static AdlRefusal TryBuild(byte addr7, in GpuOp op, Span<byte> buffer, out AdlI2cRecord rec)
	{
		rec = default(AdlI2cRecord);
		if (GpuDenylist.Denies(addr7))
		{
			return AdlRefusal.Denied;
		}
		if (addr7 < 8 || addr7 > 119)
		{
			return AdlRefusal.Address;
		}
		ReadOnlySpan<byte> span = op.Data.Span;
		int action;
		int offset;
		int num;
		switch (op.Kind)
		{
		case GpuOpKind.ReadByteData:
			if (op.ReadLen != 1)
			{
				return AdlRefusal.Length;
			}
			action = 1;
			offset = op.Reg;
			num = 1;
			break;
		case GpuOpKind.ReadWordData:
			if (op.ReadLen != 2)
			{
				return AdlRefusal.Length;
			}
			action = 1;
			offset = op.Reg;
			num = 2;
			break;
		case GpuOpKind.ReadI2cBlock:
			if (op.ReadLen < 1 || op.ReadLen > 4)
			{
				return AdlRefusal.Length;
			}
			action = 1;
			offset = op.Reg;
			num = op.ReadLen;
			break;
		case GpuOpKind.ReadByte:
			if (op.ReadLen != 1)
			{
				return AdlRefusal.Length;
			}
			action = 1;
			offset = 0;
			num = 1;
			break;
		case GpuOpKind.RawRead:
			if (op.ReadLen < 1 || op.ReadLen > 4)
			{
				return AdlRefusal.Length;
			}
			action = 1;
			offset = 0;
			num = op.ReadLen;
			break;
		case GpuOpKind.WriteByteData:
			if (span.Length != 1)
			{
				return AdlRefusal.Length;
			}
			action = 2;
			offset = 0;
			num = 2;
			break;
		case GpuOpKind.WriteWordData:
			if (span.Length != 2)
			{
				return AdlRefusal.Length;
			}
			action = 2;
			offset = 0;
			num = 3;
			break;
		case GpuOpKind.WriteSmbusBlock:
			if (span.Length < 1 || span.Length > 32)
			{
				return AdlRefusal.Length;
			}
			action = 2;
			offset = 0;
			num = span.Length + 2;
			break;
		case GpuOpKind.WriteI2cBlock:
			if (span.Length < 1 || span.Length > 32)
			{
				return AdlRefusal.Length;
			}
			action = 2;
			offset = 0;
			num = span.Length + 1;
			break;
		case GpuOpKind.RawWrite:
			if (span.Length < 1 || span.Length > 64)
			{
				return AdlRefusal.Length;
			}
			action = 2;
			offset = 0;
			num = span.Length;
			break;
		default:
			return AdlRefusal.Unsupported;
		}
		if (num > 64 || num > buffer.Length)
		{
			return AdlRefusal.Buffer;
		}
		Span<byte> destination = buffer.Slice(0, num);
		destination.Clear();
		switch (op.Kind)
		{
		case GpuOpKind.WriteByteData:
		case GpuOpKind.WriteWordData:
		case GpuOpKind.WriteI2cBlock:
			destination[0] = op.Reg;
			span.CopyTo(destination.Slice(1));
			break;
		case GpuOpKind.WriteSmbusBlock:
			destination[0] = op.Reg;
			destination[1] = (byte)span.Length;
			span.CopyTo(destination.Slice(2));
			break;
		case GpuOpKind.RawWrite:
			span.CopyTo(destination);
			break;
		}
		rec = new AdlI2cRecord
		{
			Size = 40,
			Line = 1,
			Address = Wire(addr7),
			Offset = offset,
			Action = action,
			Speed = 100,
			DataSize = num,
			Data = IntPtr.Zero
		};
		return AdlRefusal.None;
	}

	public static bool IsWellFormed(in AdlI2cRecord r, int bufferLength)
	{
		if (r.Size != 40 || r.Line != 1 || r.Speed != 100 || r.Data != IntPtr.Zero)
		{
			return false;
		}
		if (r.Address < 0 || r.Address > 255 || ((uint)r.Address & (true ? 1u : 0u)) != 0)
		{
			return false;
		}
		byte b = (byte)(r.Address >> 1);
		if (GpuDenylist.Denies(b) || b < 8 || b > 119)
		{
			return false;
		}
		if (r.Offset < 0 || r.Offset > 255 || r.DataSize < 1 || r.DataSize > bufferLength)
		{
			return false;
		}
		return r.Action switch
		{
			1 => r.DataSize <= 4, 
			2 => r.Offset == 0 && r.DataSize <= 64, 
			_ => false, 
		};
	}

	public static byte[] ToImage(in AdlI2cRecord r, long pcData = 0L)
	{
		byte[] array = new byte[40];
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(0), r.Size);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(4), r.Line);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(8), r.Address);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(12), r.Offset);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(16), r.Action);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(20), r.Speed);
		BinaryPrimitives.WriteInt32LittleEndian(array.AsSpan(24), r.DataSize);
		BinaryPrimitives.WriteInt64LittleEndian(array.AsSpan(32), pcData);
		return array;
	}

	public static IReadOnlyList<AdlAdapterRecord> ParseAdapters(ReadOnlySpan<byte> raw, int stride, out string? refusal)
	{
		refusal = null;
		List<AdlAdapterRecord> list = new List<AdlAdapterRecord>();
		if (stride != 1572 && stride != 1580)
		{
			refusal = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dB() + stride;
			return list;
		}
		if (raw.Length == 0 || raw.Length % stride != 0)
		{
			refusal = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.db() + raw.Length;
			return list;
		}
		int num = raw.Length / stride;
		if (num > 64)
		{
			refusal = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dC() + num;
			return list;
		}
		int num2 = BinaryPrimitives.ReadInt32LittleEndian(raw.Slice(0, 4));
		if (num2 != stride && (stride != 1572 || num2 != 0))
		{
			refusal = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dc() + num2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dD() + stride;
			return list;
		}
		for (int i = 0; i < num; i++)
		{
			ReadOnlySpan<byte> readOnlySpan = raw.Slice(i * stride, stride);
			list.Add(new AdlAdapterRecord(BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(4, 4)), BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(264, 4)), BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(268, 4)), BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(272, 4)), BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(276, 4)), BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(796, 4)), AnsiString(readOnlySpan.Slice(1312, 256))));
		}
		return list;
	}

	public static IReadOnlyList<AdlGpu> SelectGpus(IEnumerable<AdlAdapterRecord> records, out IReadOnlyList<string> notes)
	{
		List<string> list = new List<string>();
		Dictionary<int, AdlGpu> dictionary = new Dictionary<int, AdlGpu>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (AdlAdapterRecord record in records)
		{
			if (record.VendorId != 1002 || record.Exist == 0)
			{
				continue;
			}
			AdlGpu value;
			if (!GpuQuad.TryFromPnp(record.Pnp, out var q) || q.Ven != 4098)
			{
				list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dd() + record.AdapterIndex + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dE());
			}
			else if (record.AdapterIndex < 0 || record.BusNumber < 0)
			{
				list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dd() + record.AdapterIndex + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.de());
			}
			else if (dictionary.TryGetValue(record.BusNumber, out value))
			{
				if (value.Quad != q)
				{
					hashSet.Add(record.BusNumber);
				}
				if (record.AdapterIndex < value.AdapterIndex)
				{
					dictionary[record.BusNumber] = value with
					{
						AdapterIndex = record.AdapterIndex
					};
				}
			}
			else
			{
				dictionary[record.BusNumber] = new AdlGpu(record.AdapterIndex, record.BusNumber, q);
			}
		}
		foreach (int item in hashSet)
		{
			dictionary.Remove(item);
			list.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dF() + item + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.df());
		}
		notes = list;
		return dictionary.Values.OrderBy((AdlGpu g) => g.AdapterIndex).ToList();
	}

	private static string AnsiString(ReadOnlySpan<byte> s)
	{
		int num = s.IndexOf<byte>(0);
		if (num < 0)
		{
			num = s.Length;
		}
		return Encoding.Latin1.GetString(s.Slice(0, num));
	}
}
