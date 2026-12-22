using System;
using System.Reflection;
using LibreHardwareMonitor.Hardware;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class LhmNvml
{
	private const string TypeName = "LibreHardwareMonitor.Interop.NvidiaML";

	private const string SensorTypeName = "LibreHardwareMonitor.Hardware.Sensor";

	public static bool Detach(out string why)
	{
		try
		{
			if (!Bind(out PropertyInfo isAvailable, out MethodInfo close, out why))
			{
				return false;
			}
			bool num = (bool)isAvailable.GetValue(null);
			if (num)
			{
				close.Invoke(null, null);
			}
			bool flag = (bool)isAvailable.GetValue(null);
			string text = ((!num) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHf() : (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHd()));
			why = text;
			return !flag;
		}
		catch (Exception ex)
		{
			Exception ex2;
			if (ex is TargetInvocationException)
			{
				Exception innerException = ex.InnerException;
				if (innerException != null)
				{
					ex2 = innerException;
					goto IL_0085;
				}
			}
			ex2 = ex;
			goto IL_0085;
			IL_0085:
			why = ex2.GetType().Name;
			return false;
		}
	}

	public static int ClearNvmlSensors(IComputer computer)
	{
		PropertyInfo propertyInfo = typeof(Computer).Assembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDD(), throwOnError: false)?.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDd(), BindingFlags.Instance | BindingFlags.Public);
		if ((object)propertyInfo == null || !propertyInfo.CanWrite)
		{
			return 0;
		}
		int num = 0;
		foreach (IHardware item in computer.Hardware)
		{
			if (item.HardwareType != HardwareType.GpuNvidia)
			{
				continue;
			}
			ISensor[] sensors = item.Sensors;
			foreach (ISensor sensor in sensors)
			{
				bool flag = sensor.SensorType == SensorType.Power && sensor.Name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CHw();
				if (!flag)
				{
					bool flag2 = sensor.SensorType == SensorType.Throughput;
					if (flag2)
					{
						string name = sensor.Name;
						flag2 = ((name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDE() || name == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDe()) ? true : false);
					}
					flag = flag2;
				}
				if (flag && propertyInfo.DeclaringType.IsInstanceOfType(sensor))
				{
					try
					{
						propertyInfo.SetValue(sensor, null);
						num++;
					}
					catch
					{
					}
				}
			}
		}
		return num;
	}

	internal static bool Bind(out PropertyInfo? isAvailable, out MethodInfo? close, out string why)
	{
		isAvailable = null;
		close = null;
		Type type = typeof(Computer).Assembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDF(), throwOnError: false);
		if ((object)type == null)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDf();
			return false;
		}
		isAvailable = type.GetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDG(), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		close = type.GetMethod(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDg(), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
		if (isAvailable?.PropertyType != typeof(bool) || (object)close == null)
		{
			why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDH();
			return false;
		}
		why = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDT();
		return true;
	}

	internal static bool TestInitialize()
	{
		object obj = (typeof(Computer).Assembly.GetType(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDF(), throwOnError: false)?.GetMethod(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDh(), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes))?.Invoke(null, null);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}
}
