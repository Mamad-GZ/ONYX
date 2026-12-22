using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace ONYX.Rgb.Testing;

public static class RgbSelftestRunner
{
	public static CaptureLogSink Capture { get; } = new CaptureLogSink();

	public static int RunAll(RgbHostKind host, TextWriter output)
	{
		RgbHardwareGuard.SelftestRunning = true;
		IRgbLogSink sink = RgbLog.Sink;
		RgbLog.Sink = Capture;
		int failures = 0;
		try
		{
			foreach (IRgbSelftestSuite item in Discover(host, output, ref failures))
			{
				RgbLog.ResetLatchesForTest();
				Capture.Clear();
				Capture.Trace = null;
				RgbTest rgbTest = new RgbTest(item.Name, output);
				try
				{
					item.Run(rgbTest);
				}
				catch (Exception ex)
				{
					rgbTest.Check("unhandled-exception", ok: false, ex.GetType().Name + ": " + ex.Message);
				}
				failures += rgbTest.Failures;
			}
			RgbTest rgbTest2 = new RgbTest("guard", output);
			rgbTest2.Check("no-real-transport", RgbHardwareGuard.Constructed == 0 && RgbHardwareGuard.BlockedAttempts == 0, "constructed=" + RgbHardwareGuard.Constructed + " blocked=" + RgbHardwareGuard.BlockedAttempts);
			bool flag = false;
			try
			{
				RgbHardwareGuard.OnConstruct("positive-control");
			}
			catch (RgbHardwareGuardException)
			{
				flag = true;
			}
			rgbTest2.Check("positive-control", flag && RgbHardwareGuard.Constructed == 0 && RgbHardwareGuard.BlockedAttempts == 1, "threw=" + flag + " blocked=" + RgbHardwareGuard.BlockedAttempts);
			failures += rgbTest2.Failures;
		}
		catch (Exception ex3)
		{
			output.WriteLine("FAIL runner/unhandled: " + ex3.GetType().Name + ": " + ex3.Message);
			failures++;
		}
		finally
		{
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
		output.WriteLine((failures == 0) ? "rgb-selftest: ALL PASS" : ("rgb-selftest: " + failures + " FAILED"));
		output.Flush();
		return (failures != 0) ? 1 : 0;
	}

	private static List<IRgbSelftestSuite> Discover(RgbHostKind host, TextWriter output, ref int failures)
	{
		List<IRgbSelftestSuite> list = new List<IRgbSelftestSuite>();
		Type[] types;
		try
		{
			types = typeof(RgbSelftestRunner).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			if ((object)type == null || !type.IsClass || type.IsAbstract || !typeof(IRgbSelftestSuite).IsAssignableFrom(type))
			{
				continue;
			}
			ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
			if ((object)constructor == null)
			{
				output.WriteLine("FAIL runner/" + type.Name + ": suite has no public parameterless constructor");
				failures++;
				continue;
			}
			try
			{
				IRgbSelftestSuite rgbSelftestSuite = (IRgbSelftestSuite)constructor.Invoke(null);
				if (rgbSelftestSuite.Host == host)
				{
					list.Add(rgbSelftestSuite);
				}
			}
			catch (Exception ex2)
			{
				output.WriteLine("FAIL runner/" + type.Name + ": ctor " + (ex2.InnerException ?? ex2).GetType().Name);
				failures++;
			}
		}
		return list.OrderBy((IRgbSelftestSuite s) => s.Order).ThenBy((IRgbSelftestSuite s) => s.Name, StringComparer.Ordinal).ToList();
	}
}
