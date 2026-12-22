using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace ONYX.Shared;

internal sealed class RuntimeDiagnostics : IDisposable
{
	private struct MemoryStatus
	{
		public uint Length;

		public uint Load;

		public ulong TotalPhys;

		public ulong AvailablePhys;

		public ulong TotalPageFile;

		public ulong AvailablePageFile;

		public ulong TotalVirtual;

		public ulong AvailableVirtual;

		public ulong AvailableExtended;
	}

	private readonly Timer _timer;

	private readonly Action<string> _log;

	private readonly ProcessResourceSample _sample = new ProcessResourceSample();

	private readonly string _role;

	private int _busy;

	private long _lastIdle;

	private long _lastTotal;

	public RuntimeDiagnostics(string role, Action<string> log)
	{
		_role = role;
		_log = log;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			log($"perf startup: system_work_revision=1 role={role} pid={Environment.ProcessId} logical_cpus={Environment.ProcessorCount} build={registryKey?.GetValue("CurrentBuildNumber")}.{registryKey?.GetValue("UBR")} display_version={registryKey?.GetValue("DisplayVersion")} uptime_ms={Environment.TickCount64} cpu_percent=machine_normalized io_bytes=process_IO_not_disk_latency");
		}
		catch (Exception ex)
		{
			log("perf startup unavailable: " + ex.GetType().Name);
		}
		_timer = new Timer((object? _) =>
		{
			Tick();
		}, null, TimeSpan.FromSeconds(5.0), TimeSpan.FromMinutes(1.0));
	}

	private void Tick()
	{
		if (Interlocked.Exchange(ref _busy, 1) != 0)
		{
			return;
		}
		try
		{
			using Process p = Process.GetCurrentProcess();
			MemoryStatus memory = new MemoryStatus
			{
				Length = (uint)Marshal.SizeOf<MemoryStatus>()
			};
			bool flag = GlobalMemoryStatusEx(ref memory);
			long value = (flag ? ((long)(memory.AvailablePhys >> 20)) : (-1L));
			long value2 = (flag ? ((long)(memory.TotalPhys >> 20)) : (-1L));
			long value3 = (flag ? ((long)memory.Load) : (-1L));
			string value4 = "unknown";
			if (GetSystemTimes(out var idle, out var kernel, out var user))
			{
				long num = kernel + user;
				if (_lastTotal > 0 && num > _lastTotal)
				{
					value4 = Math.Clamp(100.0 * (double)(num - _lastTotal - (idle - _lastIdle)) / (double)(num - _lastTotal), 0.0, 100.0).ToString("F2", CultureInfo.InvariantCulture);
				}
				_lastIdle = idle;
				_lastTotal = num;
			}
			_log(_sample.Read(p, _role) + $" system_cpu_percent={value4} available_ram_mb={value} total_ram_mb={value2} ram_load_percent={value3} gc_heap_mb={GC.GetTotalMemory(forceFullCollection: false) / 1048576} gc2_count={GC.CollectionCount(2)}");
		}
		catch (Exception ex)
		{
			_log("perf sample unavailable role=" + _role + " error=" + ex.GetType().Name);
		}
		finally
		{
			Volatile.Write(ref _busy, 0);
		}
	}

	public void Dispose()
	{
		_timer.Dispose();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GlobalMemoryStatusEx(ref MemoryStatus memory);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
}
