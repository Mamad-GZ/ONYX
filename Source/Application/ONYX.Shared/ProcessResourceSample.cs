using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Shared;

internal sealed class ProcessResourceSample
{
	private struct IoCounters
	{
		public ulong ReadOps;

		public ulong WriteOps;

		public ulong OtherOps;

		public ulong ReadBytes;

		public ulong WriteBytes;

		public ulong OtherBytes;
	}

	private long _lastTime;

	private double _lastCpu;

	private int _pid;

	private ulong _lastRead;

	private ulong _lastWrite;

	internal static double CpuPercent(double cpuMs, double elapsedMs, int processors)
	{
		if (!(elapsedMs <= 0.0) && processors > 0)
		{
			return Math.Clamp(100.0 * cpuMs / elapsedMs / (double)processors, 0.0, 100.0);
		}
		return 0.0;
	}

	public string Read(Process p, string role)
	{
		p.Refresh();
		long tickCount = Environment.TickCount64;
		double totalMilliseconds = p.TotalProcessorTime.TotalMilliseconds;
		long num = ((_pid == p.Id) ? (tickCount - _lastTime) : 0);
		string value = ((num > 0) ? CpuPercent(totalMilliseconds - _lastCpu, num, Environment.ProcessorCount).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DH(), CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dl());
		IoCounters io;
		bool processIoCounters = GetProcessIoCounters(p.Handle, out io);
		string value2 = ((num > 0 && processIoCounters && io.ReadBytes >= _lastRead) ? (io.ReadBytes - _lastRead).ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
		string value3 = ((num > 0 && processIoCounters && io.WriteBytes >= _lastWrite) ? (io.WriteBytes - _lastWrite).ToString(CultureInfo.InvariantCulture) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP());
		_pid = p.Id;
		_lastTime = tickCount;
		_lastCpu = totalMilliseconds;
		_lastRead = io.ReadBytes;
		_lastWrite = io.WriteBytes;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(115, 9);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DM());
		defaultInterpolatedStringHandler.AppendFormatted(role);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Db());
		defaultInterpolatedStringHandler.AppendFormatted(p.Id);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dm());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DN());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dn());
		defaultInterpolatedStringHandler.AppendFormatted(p.PrivateMemorySize64 / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DO());
		defaultInterpolatedStringHandler.AppendFormatted(p.WorkingSet64 / 1048576);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Do());
		defaultInterpolatedStringHandler.AppendFormatted(p.HandleCount);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DP());
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dp());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetProcessIoCounters(nint process, out IoCounters io);
}
