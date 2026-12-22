using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.Hardware.Cpu;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

internal static class PartnerSensorCollector
{
	internal readonly record struct Semantic(string Scope, int? PhysicalCore, string CoreType, bool Exclude = false);

	private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

	private static readonly Version VerifiedLhmVersion = new Version(0, 9, 6, 0);

	internal static Semantic Meaning(IHardware hardware, ISensor sensor)
	{
		Semantic semantic = new Semantic((IsGpu(hardware.HardwareType) && sensor.SensorType == SensorType.Temperature) ? "gpu_temperature" : "other", null, "unknown");
		Type type = hardware.GetType();
		if (type.FullName != "LibreHardwareMonitor.Hardware.Cpu.IntelCpu" || type.Assembly.GetName().Version != VerifiedLhmVersion)
		{
			return semantic;
		}
		try
		{
			if (type.GetField("_distToTjMaxTemperatures", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(hardware) is ISensor[] source && source.Any((ISensor s) => s == sensor))
			{
				return semantic with
				{
					Exclude = true
				};
			}
			if (type.GetField("_packageTemperature", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(hardware) == sensor)
			{
				return new Semantic("cpu_package", null, "unknown");
			}
			if (!(type.GetField("_coreTemperatures", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(hardware) is ISensor[] array) || !(type.BaseType?.GetField("_cpuId", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(hardware) is CpuId[][] array2))
			{
				return semantic;
			}
			int num = Array.FindIndex(array, (ISensor s) => s == sensor);
			if (num >= 0 && num < array2.Length)
			{
				CpuId[] array3 = array2[num];
				if (array3 != null && array3.Length > 0)
				{
					CpuId first = array3[0];
					if (first == null || first.CoreId > int.MaxValue || array3.Any((CpuId t) => t == null || t.CoreId != first.CoreId))
					{
						return semantic;
					}
					CoreType coreType = (array3.All((CpuId t) => t.CoreType == first.CoreType) ? first.CoreType : CoreType.Unknown);
					int? physicalCore = (int)first.CoreId;
					return new Semantic("cpu_core", physicalCore, coreType switch
					{
						CoreType.Performance => "p", 
						CoreType.Efficient => "e", 
						_ => "unknown", 
					});
				}
			}
			return semantic;
		}
		catch
		{
			return semantic;
		}
	}

	internal static bool IsGpu(HardwareType type)
	{
		if ((uint)(type - 4) <= 2u)
		{
			return true;
		}
		return false;
	}

	internal static PartnerSensorReading? Read(IHardware hardware, ISensor sensor)
	{
		Semantic semantic = Meaning(hardware, sensor);
		if (semantic.Exclude)
		{
			return null;
		}
		var (text, unit) = sensor.SensorType switch
		{
			SensorType.Temperature => ("temperature", "celsius"), 
			SensorType.Load => ("load", "percent"), 
			SensorType.Power => ("power", "watt"), 
			SensorType.Clock => ("clock", "mhz"), 
			SensorType.Fan => ("fan", "rpm"), 
			_ => ("", ""), 
		};
		if (text.Length == 0)
		{
			return null;
		}
		string text2 = sensor.Identifier.ToString();
		string text3 = hardware.Identifier.ToString();
		if (text2.Length == 0 || text3.Length == 0)
		{
			return null;
		}
		float? value = sensor.Value;
		int num;
		if (value.HasValue)
		{
			float valueOrDefault = value.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault))
			{
				num = (ValidValue(text, valueOrDefault) ? 1 : 0);
				goto IL_0121;
			}
		}
		num = 0;
		goto IL_0121;
		IL_0121:
		bool flag = (byte)num != 0;
		return new PartnerSensorReading
		{
			SensorId = text2,
			HardwareId = text3,
			Name = sensor.Name,
			Kind = text,
			Unit = unit,
			Value = (flag ? new double?(value.Value) : ((double?)null)),
			Available = flag,
			PhysicalCore = semantic.PhysicalCore,
			CoreType = semantic.CoreType,
			Scope = semantic.Scope
		};
	}

	internal static bool ValidValue(string kind, float value)
	{
		return kind switch
		{
			"temperature" => value >= -50f && value <= 200f, 
			"load" => value >= 0f && value <= 100f, 
			"power" => value >= 0f && value <= 5000f, 
			"clock" => value >= 0f && value <= 20000f, 
			"fan" => value >= 0f && value <= 100000f, 
			_ => false, 
		};
	}

	internal static void Collect(IHardware hardware, List<PartnerSensorReading> readings)
	{
		ISensor[] sensors = hardware.Sensors;
		foreach (ISensor sensor in sensors)
		{
			PartnerSensorReading partnerSensorReading = Read(hardware, sensor);
			if ((object)partnerSensorReading != null)
			{
				readings.Add(partnerSensorReading);
			}
		}
		IHardware[] subHardware = hardware.SubHardware;
		foreach (IHardware obj in subHardware)
		{
			obj.Update();
			Collect(obj, readings);
		}
	}

	internal static PartnerSensorReading[] Bound(IEnumerable<PartnerSensorReading> readings)
	{
		return readings.OrderBy((PartnerSensorReading s) => (!(s.Kind == "temperature")) ? 1 : 0).ThenBy((PartnerSensorReading s) => s.HardwareId, StringComparer.Ordinal).ThenBy((PartnerSensorReading s) => s.SensorId, StringComparer.Ordinal)
			.DistinctBy((PartnerSensorReading s) => (HardwareId: s.HardwareId, SensorId: s.SensorId))
			.Take(128)
			.ToArray();
	}
}
