using System;
using LibreHardwareMonitor.Hardware;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class GpuLoadResolver
{
	private static readonly Type? IntelIntegratedProviderType = typeof(IHardware).Assembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGt());

	internal static bool IsIntelIntegrated(IHardware hardware)
	{
		if (hardware.HardwareType == HardwareType.GpuIntel)
		{
			return IntelIntegratedProviderType?.IsInstanceOfType(hardware) ?? false;
		}
		return false;
	}

	internal static float? ReadIntelIntegratedD3dLoad(IHardware hardware)
	{
		if (!IsIntelIntegrated(hardware))
		{
			return null;
		}
		float? result = null;
		ISensor[] sensors = hardware.Sensors;
		foreach (ISensor sensor in sensors)
		{
			if (sensor.SensorType != SensorType.Load || !sensor.Name.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dGT(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			float? value = sensor.Value;
			if (value.HasValue)
			{
				float valueOrDefault = value.GetValueOrDefault();
				if (float.IsFinite(valueOrDefault) && !(valueOrDefault < 0f) && !(valueOrDefault > 100f))
				{
					result = ((!result.HasValue) ? valueOrDefault : Math.Max(result.Value, valueOrDefault));
				}
			}
		}
		return result;
	}
}
