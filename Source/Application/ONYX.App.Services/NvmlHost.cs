using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class NvmlHost
{
	private struct MemoryInfo
	{
		public ulong Total;

		public ulong Free;

		public ulong Used;
	}

	private struct Utilization
	{
		public uint Gpu;

		public uint Memory;
	}

	private struct FieldValue
	{
		public uint FieldId;

		public uint ScopeId;

		public long Timestamp;

		public long LatencyUsec;

		public int ValueType;

		public int Rc;

		public ulong Value;
	}

	internal const string Flag = "--nvml-host";

	internal const int ExitUnavailable = 2;

	internal const int ExitStale = 3;

	internal const int IntervalMs = 500;

	private const int FailingForMs = 60000;

	internal const int Success = 0;

	internal const int NotSupported = 3;

	internal const int RcNotQueried = -1;

	internal const int RcNoEntryPoint = -2;

	private static volatile int _inNvml;

	private static TextWriter _out = TextWriter.Null;

	internal static readonly NvmlSample FakeSample = new NvmlSample(0, 123456u, -1, -1, 0uL, -1, 0uL, 0, 42u, 0, 250000u, 0, 220000u);

	private const string Nvml = "nvml.dll";

	private const uint FieldPowerAverage = 185u;

	private const uint FieldPowerInstant = 186u;

	private const uint SemFailCriticalErrors = 1u;

	private const uint SemNoGpFaultErrorBox = 2u;

	private const uint SemNoOpenFileErrorBox = 32768u;

	private const uint StatusAccessViolation = 3221225477u;

	internal static bool IsStaleRc(int rc)
	{
		switch (rc)
		{
		case 1:
		case 9:
		case 15:
		case 16:
		case 18:
			return true;
		default:
			return false;
		}
	}

	public static int Run(string[] args)
	{
		try
		{
			SetErrorMode(32771u);
		}
		catch
		{
		}
		InstallSilentDeath();
		try
		{
			_out = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
			{
				AutoFlush = true
			};
		}
		catch
		{
			return 0;
		}
		WatchParent();
		string text = ArgAfter(args, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BIX());
		if (text != null)
		{
			return RunFake(text);
		}
		int num;
		try
		{
			num = Nv(Init);
		}
		catch (DllNotFoundException)
		{
			return Quit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), -1, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecc(), 2);
		}
		catch (EntryPointNotFoundException)
		{
			return Quit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), -2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcD(), 2);
		}
		if (num != 0)
		{
			return Quit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), num, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecd(), 2);
		}
		var (dev, text2) = Nv(PickDevice);
		if (dev == IntPtr.Zero)
		{
			return Quit(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), -3, text2, 2);
		}
		Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), 0, text2);
		long num2 = 0L;
		NvmlSample nvmlSample;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		while (true)
		{
			nvmlSample = Nv(() => Sample(dev));
			Emit(nvmlSample);
			if (IsStaleRc(nvmlSample.UsageRc))
			{
				string kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcE());
				defaultInterpolatedStringHandler.AppendFormatted(nvmlSample.UsageRc);
				return Quit(kind, 3, defaultInterpolatedStringHandler.ToStringAndClear(), 3);
			}
			if (nvmlSample.PowerCallsFailing)
			{
				long tickCount = Environment.TickCount64;
				if (num2 == 0L)
				{
					num2 = tickCount;
				}
				else if (tickCount - num2 >= 60000)
				{
					break;
				}
			}
			else
			{
				num2 = 0L;
			}
			Thread.Sleep(500);
		}
		string kind2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bZC();
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(49, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ece());
		defaultInterpolatedStringHandler.AppendFormatted(60);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcF());
		defaultInterpolatedStringHandler.AppendFormatted(nvmlSample.UsageRc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dvC());
		defaultInterpolatedStringHandler.AppendFormatted(nvmlSample.FieldsRc);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		return Quit(kind2, 3, defaultInterpolatedStringHandler.ToStringAndClear(), 3);
	}

	private static NvmlSample Sample(nint dev)
	{
		uint milliWatts3;
		uint value;
		int num = Call(() => (Rc: GetPowerUsage(dev, out milliWatts3), Value: milliWatts3), out value);
		int fieldsRc = -1;
		int instantRc = -1;
		int averageRc = -1;
		ulong instantValue = 0uL;
		ulong averageValue = 0uL;
		if (num != 0 || value == 0)
		{
			FieldValue[] array = new FieldValue[2]
			{
				new FieldValue
				{
					FieldId = 186u
				},
				new FieldValue
				{
					FieldId = 185u
				}
			};
			try
			{
				fieldsRc = GetFieldValues(dev, array.Length, array);
			}
			catch (EntryPointNotFoundException)
			{
				fieldsRc = -2;
			}
			instantRc = array[0].Rc;
			instantValue = array[0].Value;
			averageRc = array[1].Rc;
			averageValue = array[1].Value;
		}
		Utilization util;
		uint value2;
		int utilRc = Call(() => (Rc: GetUtilization(dev, out util), Value: util.Gpu), out value2);
		uint milliWatts2;
		uint value3;
		int limitRc = Call(() => (Rc: GetPowerLimit(dev, out milliWatts2), Value: milliWatts2), out value3);
		uint milliWatts;
		uint value4;
		int defaultRc = Call(() => (Rc: GetPowerDefaultLimit(dev, out milliWatts), Value: milliWatts), out value4);
		return new NvmlSample(num, value, fieldsRc, instantRc, instantValue, averageRc, averageValue, utilRc, value2, limitRc, value3, defaultRc, value4);
	}

	private static int Call(Func<(int Rc, uint Value)> f, out uint value)
	{
		try
		{
			(int, uint) tuple = f();
			int item = tuple.Item1;
			uint item2 = tuple.Item2;
			value = ((item == 0) ? item2 : 0u);
			return item;
		}
		catch (EntryPointNotFoundException)
		{
			value = 0u;
			return -2;
		}
	}

	private static (nint Dev, string Why) PickDevice()
	{
		uint count;
		try
		{
			if (GetCount(out count) != 0 || count == 0)
			{
				count = 1u;
			}
		}
		catch (EntryPointNotFoundException)
		{
			count = 1u;
		}
		uint num = uint.MaxValue;
		ulong num2 = 0uL;
		for (uint num3 = 0u; num3 < count; num3++)
		{
			if (GetHandle(num3, out var device) != 0)
			{
				continue;
			}
			MemoryInfo info = default(MemoryInfo);
			ulong num4 = 0uL;
			try
			{
				if (GetMemoryInfo(device, ref info) == 0)
				{
					num4 = info.Total;
				}
			}
			catch (EntryPointNotFoundException)
			{
			}
			if (num == uint.MaxValue || num4 > num2)
			{
				num = num3;
				num2 = num4;
			}
		}
		if (num == uint.MaxValue)
		{
			nint zero = IntPtr.Zero;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecf());
			defaultInterpolatedStringHandler.AppendFormatted(count);
			return (Dev: zero, Why: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		GetHandle(num, out var device2);
		nint item = device2;
		string item2;
		if (count != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(49, 3);
			defaultInterpolatedStringHandler2.AppendFormatted(count);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcG());
			defaultInterpolatedStringHandler2.AppendFormatted(num);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler2.AppendFormatted(num2 / 1048576);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecg());
			item2 = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			item2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcH();
		}
		return (Dev: item, Why: item2);
	}

	private static T Nv<T>(Func<T> f)
	{
		_inNvml = 1;
		try
		{
			return f();
		}
		finally
		{
			_inNvml = 0;
		}
	}

	private unsafe static void InstallSilentDeath()
	{
		try
		{
			AddVectoredExceptionHandler(1u, (nint)(delegate* unmanaged<nint, int>)(&OnVectoredException));
		}
		catch
		{
		}
	}

	[UnmanagedCallersOnly]
	private unsafe static int OnVectoredException(nint exceptionPointers)
	{
		if (_inNvml != 0 && exceptionPointers != IntPtr.Zero)
		{
			nint num = *(nint*)exceptionPointers;
			if (num != IntPtr.Zero && *(uint*)num == 3221225477u)
			{
				TerminateProcess(new IntPtr(-1), 3221225477u);
			}
		}
		return 0;
	}

	private static void WatchParent()
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				while (Console.In.ReadLine() != null)
				{
				}
			}
			catch
			{
			}
			Environment.Exit(0);
		});
		thread.IsBackground = true;
		thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ech();
		thread.Start();
	}

	private static void Emit(NvmlSample s)
	{
		Write(s.ToLine());
	}

	private static void Say(string kind, int code, string text)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler.AppendFormatted(kind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcI());
		defaultInterpolatedStringHandler.AppendFormatted(code.ToString(CultureInfo.InvariantCulture));
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcI());
		defaultInterpolatedStringHandler.AppendFormatted(text.Replace('\t', ' '));
		Write(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static int Quit(string kind, int code, string text, int exit)
	{
		Say(kind, code, text);
		return exit;
	}

	private static void Write(string line)
	{
		try
		{
			_out.WriteLine(line);
		}
		catch
		{
			Environment.Exit(0);
		}
	}

	private static string? ArgAfter(string[] args, string name)
	{
		int num = Array.IndexOf(args, name);
		if (num < 0 || num + 1 >= args.Length)
		{
			return null;
		}
		return args[num + 1];
	}

	private static int RunFake(string script)
	{
		string[] array = script.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.wy())
			{
				Say(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CxC(), 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eci());
				continue;
			}
			int num;
			if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT(), StringComparison.Ordinal))
			{
				if (text.Length > 2)
				{
					string text2 = text;
					if (int.TryParse(text2.Substring(2, text2.Length - 2), out var result))
					{
						num = result;
						goto IL_010f;
					}
				}
				num = int.MaxValue;
				goto IL_010f;
			}
			if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.So(), StringComparison.Ordinal))
			{
				string text3 = text;
				if (int.TryParse(text3.Substring(4, text3.Length - 4), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
				{
					return result2;
				}
			}
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aDC())
			{
				Nv(delegate
				{
					RtlMoveMemory(IntPtr.Zero, new IntPtr(70368744177664L), 4u);
					return 0;
				});
			}
			else if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcJ())
			{
				RtlMoveMemory(IntPtr.Zero, new IntPtr(70368744177664L), 4u);
			}
			continue;
			IL_010f:
			int num2 = num;
			for (int j = 0; j < num2; j++)
			{
				Emit(FakeSample);
				Thread.Sleep(100);
			}
		}
		return 0;
	}

	[DllImport("nvml.dll", EntryPoint = "nvmlInit_v2")]
	private static extern int Init();

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetCount_v2")]
	private static extern int GetCount(out uint count);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
	private static extern int GetHandle(uint index, out nint device);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetMemoryInfo")]
	private static extern int GetMemoryInfo(nint device, ref MemoryInfo info);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerUsage")]
	private static extern int GetPowerUsage(nint device, out uint milliWatts);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetFieldValues")]
	private static extern int GetFieldValues(nint device, int count, [In][Out] FieldValue[] values);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetUtilizationRates")]
	private static extern int GetUtilization(nint device, out Utilization util);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerManagementLimit")]
	private static extern int GetPowerLimit(nint device, out uint milliWatts);

	[DllImport("nvml.dll", EntryPoint = "nvmlDeviceGetPowerManagementDefaultLimit")]
	private static extern int GetPowerDefaultLimit(nint device, out uint milliWatts);

	[DllImport("kernel32.dll")]
	private static extern uint SetErrorMode(uint mode);

	[DllImport("kernel32.dll")]
	private static extern void RtlMoveMemory(nint dest, nint src, nuint length);

	[DllImport("kernel32.dll")]
	private static extern nint AddVectoredExceptionHandler(uint first, nint handler);

	[DllImport("kernel32.dll")]
	private static extern bool TerminateProcess(nint process, uint exitCode);
}
