using System;
using System.Runtime.InteropServices;

namespace ONYX.NetworkHelper;

internal static class NvmlDevicePicker
{
	private struct MemoryInfo
	{
		public ulong Total;

		public ulong Free;

		public ulong Used;
	}

	private const string Nvml = "nvml.dll";

	private const int Success = 0;

	internal static string LastChoice { get; private set; } = "not resolved yet";

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetCount_v2")]
	private static extern int GetCount(out uint count);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int GetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetMemoryInfo")]
	private static extern int GetMemoryInfo(nint device, ref MemoryInfo info);

	internal static uint PrimaryIndex()
	{
		try
		{
			if (GetCount(out var count) == 0)
			{
				switch (count)
				{
				case 0u:
					break;
				case 1u:
					LastChoice = "single NVIDIA device";
					return 0u;
				default:
				{
					uint num = 0u;
					ulong num2 = 0uL;
					int num3 = 0;
					for (uint num4 = 0u; num4 < count; num4++)
					{
						if (GetHandle(num4, out var device) != 0)
						{
							continue;
						}
						MemoryInfo info = default;
						if (GetMemoryInfo(device, ref info) == 0)
						{
							num3++;
							if (info.Total > num2)
							{
								num2 = info.Total;
								num = num4;
							}
						}
					}
					if (num3 == 0)
					{
						LastChoice = $"{count} devices but none reported memory — falling back to index 0";
						return 0u;
					}
					LastChoice = $"{count} NVIDIA devices, {num3} readable — picked index {num} ({num2 / 1048576}MB, the largest)";
					return num;
				}
				}
			}
			LastChoice = "device count unavailable — falling back to index 0";
			return 0u;
		}
		catch (DllNotFoundException)
		{
			LastChoice = "nvml.dll missing — index 0";
			return 0u;
		}
		catch (EntryPointNotFoundException)
		{
			LastChoice = "old nvml.dll — index 0";
			return 0u;
		}
		catch (Exception ex3)
		{
			LastChoice = ex3.GetType().Name + " — index 0";
			return 0u;
		}
	}
}
