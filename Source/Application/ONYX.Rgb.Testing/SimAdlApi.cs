using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Testing;

public sealed class SimAdlApi : IAdlApi
{
	public sealed record Adapter(int Index, int Bus, string Pnp, int VendorId = 1002, int Exist = 1, int Device = 0, int Function = 0)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggs());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gGA());
			builder.Append(Index.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dH());
			builder.Append(Bus.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dz());
			builder.Append((object?)Pnp);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dy());
			builder.Append(VendorId.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DZ());
			builder.Append(Exist.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Pv());
			builder.Append(Device.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggT());
			builder.Append(Function.ToString());
			return true;
		}
	}

	public RgbTrace? Trace { get; }

	public List<Adapter> Adapters { get; } = new List<Adapter>();


	public int Stride { get; set; } = 1580;


	public int? SizeFieldOverride { get; set; }

	public int CreateRc { get; set; }

	public Exception? CreateThrows { get; set; }

	public int AdapterCountRc { get; set; }

	public int AdapterInfoRc { get; set; }

	public Exception? I2cThrows { get; set; }

	public List<(int EnumConnected, int Threading)> CreateCalls { get; } = new List<(int, int)>();


	public int DestroyCalls { get; private set; }

	public int AdapterCountCalls { get; private set; }

	public int AdapterInfoCalls { get; private set; }

	public List<SimAdlCall> Calls { get; } = new List<SimAdlCall>();


	public Dictionary<int, int> StatusAt { get; } = new Dictionary<int, int>();


	public Queue<int> StatusNext { get; } = new Queue<int>();


	public Dictionary<(int Index, int Address), byte[]> Registers { get; } = new Dictionary<(int, int), byte[]>();


	public Dictionary<(int Index, int Address), byte[]> RawReplies { get; } = new Dictionary<(int, int), byte[]>();


	public Action<int>? OnCall { get; set; }

	public SimAdlBufferHook? MutateBuffer { get; set; }

	public SimAdlApi(RgbTrace? trace = null)
	{
		Trace = trace;
	}

	public byte[] SetRegisters(int adapterIndex, int iAddress, byte[]? regs = null)
	{
		byte[] array = regs ?? new byte[256];
		Registers[(adapterIndex, iAddress)] = array;
		return array;
	}

	public int CreateContext(int enumConnectedAdapters, int threadingModel)
	{
		CreateCalls.Add((enumConnectedAdapters, threadingModel));
		Trace?.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUO() + enumConnectedAdapters + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + threadingModel);
		if (CreateThrows != null)
		{
			throw CreateThrows;
		}
		return CreateRc;
	}

	public int AdapterCount(out int count)
	{
		AdapterCountCalls++;
		count = Adapters.Count;
		return AdapterCountRc;
	}

	public int AdapterInfo(int count, out byte[] records, out int stride)
	{
		AdapterInfoCalls++;
		stride = Stride;
		records = BuildRaw(Adapters, Stride, SizeFieldOverride);
		return AdapterInfoRc;
	}

	public static byte[] BuildRaw(IReadOnlyList<Adapter> adapters, int stride, int? sizeField = null)
	{
		byte[] array = new byte[adapters.Count * stride];
		for (int i = 0; i < adapters.Count; i++)
		{
			Adapter adapter = adapters[i];
			Span<byte> span = array.AsSpan(i * stride, stride);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0), (i == 0 && sizeField.HasValue) ? sizeField.Value : stride);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(4), adapter.Index);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(264), adapter.Bus);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(268), adapter.Device);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(272), adapter.Function);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(276), adapter.VendorId);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(792), 1);
			BinaryPrimitives.WriteInt32LittleEndian(span.Slice(796), adapter.Exist);
			Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUo() + adapter.Index).CopyTo(span.Slice(8));
			Encoding.ASCII.GetBytes(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUP()).CopyTo(span.Slice(280));
			byte[] bytes = Encoding.ASCII.GetBytes(adapter.Pnp);
			bytes.AsSpan(0, Math.Min(bytes.Length, 256)).CopyTo(span.Slice(1312));
		}
		return array;
	}

	public int WriteAndReadI2C(int adapterIndex, in AdlI2cRecord request, Span<byte> buffer)
	{
		int num = Calls.Count + 1;
		OnCall?.Invoke(num);
		if (I2cThrows != null)
		{
			throw I2cThrows;
		}
		int num2 = 0;
		if (StatusAt.TryGetValue(num, out var value))
		{
			num2 = value;
		}
		else if (StatusNext.Count > 0)
		{
			num2 = StatusNext.Dequeue();
		}
		(int, int) key = (adapterIndex, request.Address);
		int num3 = Math.Min(request.DataSize, buffer.Length);
		byte[] @in = buffer.Slice(0, num3).ToArray();
		if (num2 == 0)
		{
			if (request.Action == 1)
			{
				byte[] value3;
				if (RawReplies.TryGetValue(key, out var value2))
				{
					for (int i = 0; i < num3; i++)
					{
						buffer[i] = (byte)((i < value2.Length) ? value2[i] : 0);
					}
				}
				else if (Registers.TryGetValue(key, out value3))
				{
					for (int j = 0; j < num3; j++)
					{
						buffer[j] = value3[(request.Offset + j) & 0xFF];
					}
				}
				else
				{
					num2 = -1;
				}
			}
			else if (request.Action == 2)
			{
				if (Registers.TryGetValue(key, out var value4))
				{
					if (num3 == 2)
					{
						value4[buffer[0]] = buffer[1];
					}
				}
				else if (!RawReplies.ContainsKey(key))
				{
					num2 = -1;
				}
			}
			else
			{
				num2 = -3;
			}
		}
		byte[] array = buffer.Slice(0, num3).ToArray();
		Calls.Add(new SimAdlCall(adapterIndex, request, @in, array, buffer.Length, num2));
		Trace?.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUp() + adapterIndex + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + request.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO() + RgbTest.ToHex(array) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUQ() + num2);
		MutateBuffer?.Invoke(buffer);
		return num2;
	}

	public void Destroy()
	{
		DestroyCalls++;
		Trace?.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUq());
	}

	int IAdlApi.WriteAndReadI2C(int adapterIndex, in AdlI2cRecord request, Span<byte> buffer)
	{
		return WriteAndReadI2C(adapterIndex, in request, buffer);
	}
}
