using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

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
		string value = ((num > 0) ? CpuPercent(totalMilliseconds - _lastCpu, num, Environment.ProcessorCount).ToString("F2", CultureInfo.InvariantCulture) : "baseline");
		bool processIoCounters = GetProcessIoCounters(p.Handle, out var io);
		string value2 = ((((num > 0) & processIoCounters) && io.ReadBytes >= _lastRead) ? (io.ReadBytes - _lastRead).ToString(CultureInfo.InvariantCulture) : "unknown");
		string value3 = ((((num > 0) & processIoCounters) && io.WriteBytes >= _lastWrite) ? (io.WriteBytes - _lastWrite).ToString(CultureInfo.InvariantCulture) : "unknown");
		_pid = p.Id;
		_lastTime = tickCount;
		_lastCpu = totalMilliseconds;
		_lastRead = io.ReadBytes;
		_lastWrite = io.WriteBytes;
		return $"perf sample: role={role} pid={p.Id} window_ms={num} cpu_percent={value} private_mb={p.PrivateMemorySize64 / 1048576} working_set_mb={p.WorkingSet64 / 1048576} handles={p.HandleCount} io_read_bytes={value2} io_write_bytes={value3}";
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetProcessIoCounters(nint process, out IoCounters io);
}
