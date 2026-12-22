using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class BenchWorkloads
{
	private struct MEMORYSTATUSEX
	{
		public uint Length;

		public uint MemoryLoad;

		public ulong TotalPhys;

		public ulong AvailPhys;

		public ulong TotalPageFile;

		public ulong AvailPageFile;

		public ulong TotalVirtual;

		public ulong AvailVirtual;

		public ulong AvailExtendedVirtual;
	}

	private static ulong _sink;

	private static ulong Chunk(ulong x, int iterations)
	{
		for (int i = 0; i < iterations; i++)
		{
			x ^= x << 13;
			x ^= x >> 7;
			x ^= x << 17;
		}
		return x;
	}

	public static void Warmup(TimeSpan duration)
	{
		RunOnAllCores(duration, out var _);
	}

	public static double CpuScoreMops(TimeSpan duration)
	{
		long totalIterations;
		TimeSpan timeSpan = RunOnAllCores(duration, out totalIterations);
		return (double)totalIterations / timeSpan.TotalSeconds / 1000000.0;
	}

	private static TimeSpan RunOnAllCores(TimeSpan duration, out long totalIterations)
	{
		int num = Math.Max(2, Environment.ProcessorCount);
		long total = 0L;
		Stopwatch sw = Stopwatch.StartNew();
		Thread[] array = new Thread[num];
		for (int i = 0; i < num; i++)
		{
			ulong seed = (ulong)(-7046029254386353131L + i * 2685821657736338717L);
			array[i] = new Thread((ThreadStart)delegate
			{
				ulong num2 = seed;
				long num3 = 0L;
				while (sw.Elapsed < duration)
				{
					num2 = Chunk(num2, 10000);
					num3 += 10000;
				}
				Interlocked.Add(ref total, num3);
				_sink ^= num2;
			})
			{
				IsBackground = true
			};
		}
		Thread[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].Start();
		}
		array2 = array;
		for (int k = 0; k < array2.Length; k++)
		{
			array2[k].Join();
		}
		sw.Stop();
		totalIterations = total;
		return sw.Elapsed;
	}

	public static double ClockRampMedianMs()
	{
		double[] array = new double[12];
		ulong num = (ulong)(Environment.TickCount64 | 1);
		for (int i = 0; i < 12; i++)
		{
			Thread.Sleep(350);
			Stopwatch stopwatch = Stopwatch.StartNew();
			num = Chunk(num, 10000000);
			stopwatch.Stop();
			array[i] = stopwatch.Elapsed.TotalMilliseconds;
		}
		_sink ^= num;
		return Median(array);
	}

	public static double FramePacingP99Ms(TimeSpan duration)
	{
		CancellationTokenSource stop = new CancellationTokenSource();
		try
		{
			int num = Math.Max(1, Environment.ProcessorCount / 2);
			Thread[] array = new Thread[num];
			int t;
			for (t = 0; t < num; t++)
			{
				array[t] = new Thread((ThreadStart)delegate
				{
					ulong num6 = (ulong)(2779096485u + t);
					while (!stop.IsCancellationRequested)
					{
						num6 = Chunk(num6, 50000);
					}
					_sink ^= num6;
				})
				{
					IsBackground = true,
					Priority = ThreadPriority.BelowNormal
				};
				array[t].Start();
			}
			List<double> list = new List<double>(2048);
			try
			{
				ulong num2 = (ulong)(Environment.TickCount64 | 1);
				Stopwatch stopwatch = Stopwatch.StartNew();
				double num3 = 16.666666666666668;
				double num4 = 0.0;
				while (stopwatch.Elapsed < duration)
				{
					num2 = Chunk(num2, 400000);
					while (true)
					{
						double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
						double num5 = num3 - totalMilliseconds;
						if (num5 <= 0.0)
						{
							break;
						}
						if (num5 > 3.0)
						{
							Thread.Sleep(1);
						}
						else
						{
							Thread.SpinWait(80);
						}
					}
					double totalMilliseconds2 = stopwatch.Elapsed.TotalMilliseconds;
					if (num4 > 0.0)
					{
						list.Add(totalMilliseconds2 - num4);
					}
					num4 = totalMilliseconds2;
					num3 = Math.Max(num3 + 16.666666666666668, totalMilliseconds2 + 1.0);
				}
				_sink ^= num2;
			}
			finally
			{
				stop.Cancel();
				Thread[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Join();
				}
			}
			if (list.Count < 60)
			{
				return 0.0;
			}
			list.Sort();
			int index = Math.Clamp((int)Math.Ceiling((double)list.Count * 0.99) - 1, 0, list.Count - 1);
			return list[index];
		}
		finally
		{
			if (stop != null)
			{
				((IDisposable)stop).Dispose();
			}
		}
	}

	public static double RamBandwidthGBps(TimeSpan duration)
	{
		byte[] array = new byte[134217728];
		byte[] array2 = new byte[134217728];
		new Random(7).NextBytes(array);
		Buffer.BlockCopy(array, 0, array2, 0, 134217728);
		TimeSpan timeSpan = TimeSpan.FromTicks(Math.Max(1L, duration.Ticks / 3));
		double[] array3 = new double[3];
		for (int i = 0; i < 3; i++)
		{
			long num = 0L;
			Stopwatch stopwatch = Stopwatch.StartNew();
			while (stopwatch.Elapsed < timeSpan)
			{
				Buffer.BlockCopy(array, 0, array2, 0, 134217728);
				num += 134217728;
			}
			stopwatch.Stop();
			array3[i] = (double)num / stopwatch.Elapsed.TotalSeconds / 1000000000.0;
		}
		_sink ^= array2[array2.Length / 2];
		array = null;
		array2 = null;
		GC.Collect(2, GCCollectionMode.Forced, blocking: false);
		return Median(array3);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	public static double AvailableRamGB()
	{
		try
		{
			MEMORYSTATUSEX mEMORYSTATUSEX = default(MEMORYSTATUSEX);
			mEMORYSTATUSEX.Length = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();
			MEMORYSTATUSEX buffer = mEMORYSTATUSEX;
			if (GlobalMemoryStatusEx(ref buffer))
			{
				return (double)buffer.AvailPhys / 1073741824.0;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	public static string RunPassCli(bool boosted, int divisor)
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			process.PriorityClass = (boosted ? ProcessPriorityClass.High : ProcessPriorityClass.Normal);
		}
		catch
		{
		}
		int num = Math.Clamp(divisor, 1, 30);
		double num2 = AvailableRamGB();
		Warmup(TimeSpan.FromSeconds(30.0 / (double)num));
		double num3 = CpuScoreMops(TimeSpan.FromSeconds(12.0 / (double)num));
		double num4 = ClockRampMedianMs();
		double num5 = FramePacingP99Ms(TimeSpan.FromSeconds(12.0 / (double)num));
		double num6 = RamBandwidthGBps(TimeSpan.FromSeconds(6.0 / (double)num));
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		return string.Join(' ', num3.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture), num4.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture), num5.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture), num6.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture), num2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), invariantCulture));
	}

	private static double Median(double[] values)
	{
		double[] array = (double[])values.Clone();
		Array.Sort(array);
		int num = array.Length / 2;
		if (array.Length % 2 != 1)
		{
			return (array[num - 1] + array[num]) / 2.0;
		}
		return array[num];
	}
}
