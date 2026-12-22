using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Da());
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(165, 7);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DB());
			defaultInterpolatedStringHandler.AppendFormatted(role);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Db());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DC());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessorCount);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dc());
			defaultInterpolatedStringHandler.AppendFormatted<object>(registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DD()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dd());
			defaultInterpolatedStringHandler.AppendFormatted<object>(registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DE()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.De());
			defaultInterpolatedStringHandler.AppendFormatted<object>(registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DF()));
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Df());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DG());
			log(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			log(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dg() + ex.GetType().Name);
		}
		_timer = new Timer(delegate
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
			MemoryStatus memoryStatus = default(MemoryStatus);
			memoryStatus.Length = (uint)Marshal.SizeOf<MemoryStatus>();
			MemoryStatus memory = memoryStatus;
			bool num = GlobalMemoryStatusEx(ref memory);
			long value = (num ? ((long)(memory.AvailablePhys >> 20)) : (-1L));
			long value2 = (num ? ((long)(memory.TotalPhys >> 20)) : (-1L));
			long value3 = (num ? ((long)memory.Load) : (-1L));
			string value4 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
			if (GetSystemTimes(out var idle, out var kernel, out var user))
			{
				long num2 = kernel + user;
				if (_lastTotal > 0 && num2 > _lastTotal)
				{
					value4 = Math.Clamp(100.0 * (double)(num2 - _lastTotal - (idle - _lastIdle)) / (double)(num2 - _lastTotal), 0.0, 100.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DH(), CultureInfo.InvariantCulture);
				}
				_lastIdle = idle;
				_lastTotal = num2;
			}
			Action<string> log = _log;
			string text = _sample.Read(p, _role);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(93, 6);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dh());
			defaultInterpolatedStringHandler.AppendFormatted(value4);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DI());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Di());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJ());
			defaultInterpolatedStringHandler.AppendFormatted(value3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dj());
			defaultInterpolatedStringHandler.AppendFormatted(GC.GetTotalMemory(forceFullCollection: false) / 1048576);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DK());
			defaultInterpolatedStringHandler.AppendFormatted(GC.CollectionCount(2));
			log(text + defaultInterpolatedStringHandler.ToStringAndClear());
		}
		catch (Exception ex)
		{
			_log(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dk() + _role + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DL() + ex.GetType().Name);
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
