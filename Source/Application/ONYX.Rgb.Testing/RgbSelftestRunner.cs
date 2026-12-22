using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
					rgbTest.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qy(), ok: false, ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message);
				}
				failures += rgbTest.Failures;
			}
			RgbTest rgbTest2 = new RgbTest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol(), output);
			rgbTest2.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.QZ(), RgbHardwareGuard.Constructed == 0 && RgbHardwareGuard.BlockedAttempts == 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Qz() + RgbHardwareGuard.Constructed + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qA() + RgbHardwareGuard.BlockedAttempts);
			bool flag = false;
			try
			{
				RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qa());
			}
			catch (RgbHardwareGuardException)
			{
				flag = true;
			}
			rgbTest2.Check(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qa(), flag && RgbHardwareGuard.Constructed == 0 && RgbHardwareGuard.BlockedAttempts == 1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qB() + flag + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qA() + RgbHardwareGuard.BlockedAttempts);
			failures += rgbTest2.Failures;
		}
		catch (Exception ex3)
		{
			output.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qb() + ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex3.Message);
			failures++;
		}
		finally
		{
			RgbLog.Sink = sink;
			RgbLog.ResetLatchesForTest();
		}
		output.WriteLine((failures == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qD() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qC() + failures + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qc()));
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
				output.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qd() + type.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qE());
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
				output.WriteLine(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qd() + type.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qe() + (ex2.InnerException ?? ex2).GetType().Name);
				failures++;
			}
		}
		return list.OrderBy((IRgbSelftestSuite s) => s.Order).ThenBy<IRgbSelftestSuite, string>((IRgbSelftestSuite s) => s.Name, StringComparer.Ordinal).ToList();
	}
}
