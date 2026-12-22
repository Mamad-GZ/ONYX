using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb.Testing;

namespace ONYX.NetworkHelper.Lighting.Testing;

public sealed class SimNvapiApi : INvapiApi
{
	public RgbTrace? Trace { get; }

	public int InitStatus { get; set; }

	public int EnumStatus { get; set; }

	public int? EnumCountOverride { get; set; }

	public List<(nint Handle, uint DeviceId, uint SubSystemId, int Status)> Gpus { get; } = new List<(nint, uint, uint, int)>();

	public Dictionary<(nint Handle, byte Dev8), SimNvapiDevice> Devices { get; } = new Dictionary<(nint, byte), SimNvapiDevice>();

	public Queue<int> StatusNext { get; } = new Queue<int>();

	public Action? OnI2c { get; set; }

	public uint? ReturnedSizeNext { get; set; }

	public bool FillFullBuffer { get; set; }

	public int InitCalls { get; private set; }

	public int EnumCalls { get; private set; }

	public int IdsCalls { get; private set; }

	public List<nint> IdsHandles { get; } = new List<nint>();

	public List<SimNvCall> Calls { get; } = new List<SimNvCall>();

	public int Malformed { get; private set; }

	public List<string> MalformedReasons { get; } = new List<string>();

	public int I2cCalls => Calls.Count;

	public int WriteCalls => Enumerable.Count(Calls, (SimNvCall c) => c.Write);

	public int ReadCalls => Enumerable.Count(Calls, (SimNvCall c) => !c.Write);

	public int TotalApiCalls => InitCalls + EnumCalls + IdsCalls + Calls.Count + Malformed;

	public SimNvapiApi(RgbTrace? trace = null)
	{
		Trace = trace;
	}

	public void AddGpu(long handle, uint deviceId, uint subSystemId, int status = 0)
	{
		Gpus.Add((new IntPtr(handle), deviceId, subSystemId, status));
	}

	public SimNvapiDevice AddDevice(long handle, byte addr7)
	{
		SimNvapiDevice simNvapiDevice = new SimNvapiDevice();
		Devices[(new IntPtr(handle), (byte)(addr7 << 1))] = simNvapiDevice;
		return simNvapiDevice;
	}

	public int Initialize()
	{
		InitCalls++;
		Trace?.Add("nv init " + InitStatus);
		return InitStatus;
	}

	public int EnumPhysicalGpus(nint[] handles, out int count)
	{
		EnumCalls++;
		count = 0;
		if (handles == null || handles.Length != 64)
		{
			return -910002;
		}
		if (EnumStatus != 0)
		{
			return EnumStatus;
		}
		for (int i = 0; i < Gpus.Count && i < handles.Length; i++)
		{
			handles[i] = Gpus[i].Handle;
		}
		count = EnumCountOverride ?? Gpus.Count;
		return 0;
	}

	public int GetPciIdentifiers(nint gpuHandle, out uint deviceId, out uint subSystemId, out uint revisionId, out uint extDeviceId)
	{
		int result = IdsCalls++;
		IdsHandles.Add(gpuHandle);
		deviceId = (subSystemId = (revisionId = (extDeviceId = 0u)));
		foreach (var gpu in Gpus)
		{
			if (gpu.Handle != gpuHandle)
			{
				continue;
			}
			if (gpu.Status != 0)
			{
				result = gpu.Status;
			}
			else
			{
				deviceId = gpu.DeviceId;
				subSystemId = gpu.SubSystemId;
				revisionId = 161u;
				result = 0;
			}
			goto IL_0097;
		}
		return -1;
		IL_0097:
		return result;
	}

	public int I2CWriteEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data)
	{
		return I2c(write: true, gpuHandle, info, reg, data);
	}

	public int I2CReadEx(nint gpuHandle, byte[] info, byte[]? reg, byte[] data)
	{
		return I2c(write: false, gpuHandle, info, reg, data);
	}

	private int I2c(bool write, nint handle, byte[] info, byte[]? reg, byte[] data)
	{
		if (!NvI2cInfo.Validate(info, reg, data, write, out string reason))
		{
			Malformed++;
			MalformedReasons.Add(reason);
			Trace?.Add("nv malformed " + reason);
			return -910009;
		}
		byte item = NvI2cInfo.DevAddress(info);
		OnI2c?.Invoke();
		bool zeroedBeforeRead = write || data.All((byte b2) => b2 == 0);
		int num = ((StatusNext.Count > 0) ? StatusNext.Dequeue() : 0);
		Calls.Add(new SimNvCall(write, handle, (byte[])info.Clone(), (reg == null) ? null : ((byte[])reg.Clone()), (byte[])data.Clone(), zeroedBeforeRead, num));
		Trace?.Add("nv " + (write ? "w " : "r ") + ((IntPtr)handle).ToInt64().ToString("X") + " " + item.ToString("X2") + " " + ((reg == null) ? "--" : reg[0].ToString("X2")) + " " + data.Length);
		if (num != 0)
		{
			return num;
		}
		if (!Devices.TryGetValue((handle, item), out SimNvapiDevice value))
		{
			return -1;
		}
		if (write)
		{
			value.Writes.Add((byte[])data.Clone());
			if (reg != null && data.Length == 1)
			{
				value.Regs[reg[0]] = data[0];
			}
			return 0;
		}
		uint num2 = (uint)(((int?)ReturnedSizeNext) ?? data.Length);
		ReturnedSizeNext = null;
		int num3 = (FillFullBuffer ? data.Length : ((int)Math.Min(num2, (uint)data.Length)));
		for (int num4 = 0; num4 < num3; num4++)
		{
			ref byte reference = ref data[num4];
			sbyte b;
			if (reg != null)
			{
				b = (sbyte)value.Regs[(reg[0] + num4) & 0xFF];
			}
			else
			{
				b = (sbyte)((value.RawReply != null) ? ((num4 < value.RawReply.Length) ? value.RawReply[num4] : 0) : value.Regs[num4]);
			}
			reference = (byte)b;
		}
		if (num2 != (uint)data.Length)
		{
			BinaryPrimitives.WriteUInt32LittleEndian(info.AsSpan(40), num2);
		}
		return 0;
	}
}
