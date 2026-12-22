using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using LibreHardwareMonitor.Hardware;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal sealed class SensorEngine : IDisposable
{
	internal sealed record CpuSample(float Temp, float Power, float Clock, string TempSrc, string PowerSrc, string ClockSrc, List<string> Inventory, long MeasuredTicks);

	private sealed record PartnerSample(PartnerSensorSnapshot Snapshot, long MeasuredTicks);

	internal readonly record struct CpuSnapshot(float Temp, float Power, float Clock, string? TempSrc, string? PowerSrc, string? ClockSrc, List<string>? Inventory, int AgeMs);

	private static class TimerRes
	{
		private struct PowerThrottling
		{
			public uint Version;

			public uint ControlMask;

			public uint StateMask;
		}

		[DllImport("winmm.dll")]
		private static extern uint timeBeginPeriod(uint p);

		[DllImport("winmm.dll")]
		private static extern uint timeEndPeriod(uint p);

		[DllImport("kernel32.dll")]
		private static extern bool SetProcessInformation(nint h, int cls, ref PowerThrottling info, int len);

		static TimerRes()
		{
			try
			{
				PowerThrottling info = new PowerThrottling
				{
					Version = 1u,
					ControlMask = 4u,
					StateMask = 0u
				};
				using Process process = Process.GetCurrentProcess();
				SetProcessInformation(process.Handle, 4, ref info, Marshal.SizeOf<PowerThrottling>());
			}
			catch
			{
			}
		}

		public static void Begin()
		{
			try
			{
				timeBeginPeriod(1u);
			}
			catch
			{
			}
		}

		public static void End()
		{
			try
			{
				timeEndPeriod(1u);
			}
			catch
			{
			}
		}
	}

	private const int UpdateGapMs = 2000;

	private const int MinGapMs = 500;

	private const int MaxInventory = 200;

	private static readonly Lazy<SensorEngine> _lazy = new Lazy<SensorEngine>(() => new SensorEngine(), LazyThreadSafetyMode.ExecutionAndPublication);

	private readonly object _gate = new object();

	private Computer? _computer;

	private readonly bool _available;

	private Timer? _timer;

	private bool _disposed;

	private static CpuSample? _last;

	private static PartnerSample? _partnerLast;

	private long _partnerRequestedAt = -1L;

	private static readonly object _demandGate = new object();

	private static int _demandGapMs = -1;

	private static long _demandAtMs = -1L;

	private static int _costMs;

	private static int _notedGapMs;

	private static long _notedGapAtMs = -1L;

	private string _noted = string.Empty;

	public static SensorEngine Shared => _lazy.Value;

	internal static CpuSample? Last => Volatile.Read(in _last);

	public static void StopShared()
	{
		if (_lazy.IsValueCreated)
		{
			try
			{
				_lazy.Value.Dispose();
			}
			catch
			{
			}
		}
	}

	public void NotePartnerDemand()
	{
		Volatile.Write(ref _partnerRequestedAt, Environment.TickCount64);
	}

	internal static PartnerSensorSnapshot? PartnerSnapshot()
	{
		PartnerSample partnerSample = Volatile.Read(in _partnerLast);
		return partnerSample?.Snapshot.AtAge(AgeOf(partnerSample.MeasuredTicks, Environment.TickCount64));
	}

	internal static int AgeMs()
	{
		return Snapshot().AgeMs;
	}

	internal static int AgeOf(long measuredTicks, long nowTicks)
	{
		long num = nowTicks - measuredTicks;
		if (num > 0)
		{
			return (int)Math.Min(2147483647L, num);
		}
		return 0;
	}

	internal static CpuSnapshot SnapshotOf(CpuSample? s, long nowTicks)
	{
		if ((object)s != null)
		{
			return new CpuSnapshot(s.Temp, s.Power, s.Clock, s.TempSrc, s.PowerSrc, s.ClockSrc, s.Inventory, AgeOf(s.MeasuredTicks, nowTicks));
		}
		return new CpuSnapshot(0f, 0f, 0f, null, null, null, null, -1);
	}

	internal static CpuSnapshot Snapshot()
	{
		return SnapshotOf(Volatile.Read(in _last), Environment.TickCount64);
	}

	private SensorEngine()
	{
		try
		{
			_computer = new Computer
			{
				IsCpuEnabled = true
			};
			TimerRes.Begin();
			try
			{
				_computer.Open();
			}
			finally
			{
				try
				{
					TimerRes.End();
				}
				catch
				{
				}
			}
			_available = true;
			_timer = new Timer((object? _) =>
			{
				Tick();
			});
			_timer.Change(0, -1);
			HelperLog.Info("sensors: LHM opened (cpu MSR)");
		}
		catch (Exception ex)
		{
			_available = false;
			_computer = null;
			HelperLog.Warn("sensors: LHM open failed (" + ex.GetType().Name + "): " + ex.Message);
		}
	}

	public void Warmup()
	{
	}

	public void NoteDemand(int gapMs)
	{
		if (gapMs <= 0)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		lock (_demandGate)
		{
			(_demandGapMs, _demandAtMs) = SensorCadence.FoldDemand(_demandGapMs, _demandAtMs, gapMs, tickCount);
		}
	}

	private void Tick()
	{
		long tickCount = Environment.TickCount64;
		try
		{
			TimerRes.Begin();
			lock (_gate)
			{
				if (!_disposed && _available && _computer != null)
				{
					Update();
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("sensors: update failed: " + ex.Message);
		}
		finally
		{
			try
			{
				TimerRes.End();
			}
			catch
			{
			}
			long tickCount2 = Environment.TickCount64;
			int num = (int)Math.Clamp(tickCount2 - tickCount, 0L, 2147483647L);
			_costMs = SensorCadence.FoldSweepCost(_costMs, num);
			int num2;
			lock (_demandGate)
			{
				num2 = SensorCadence.SweepGapMs(_demandGapMs, _demandAtMs, tickCount2, _costMs);
			}
			NoteThrottle(num2, num);
			int dueTime = Math.Max(500, num2 - num);
			try
			{
				if (!_disposed)
				{
					_timer?.Change(dueTime, -1);
				}
			}
			catch
			{
			}
		}
	}

	private void Update()
	{
		bool flag = PartnerSensorSnapshot.DemandActive(Volatile.Read(in _partnerRequestedAt), Environment.TickCount64);
		try
		{
			if (_computer.IsGpuEnabled != flag)
			{
				_computer.IsGpuEnabled = flag;
			}
		}
		catch (Exception ex)
		{
			HelperLog.Warn("partner sensors: GPU provider unavailable (" + ex.GetType().Name + ")");
		}
		List<PartnerSensorReading> readings = (flag ? new List<PartnerSensorReading>() : null);
		string text = string.Empty;
		string text2 = string.Empty;
		List<(string, float)> list = new List<(string, float)>();
		List<(string, float)> list2 = new List<(string, float)>();
		List<string> list3 = new List<string>(200);
		float num = 0f;
		string powerSrc = string.Empty;
		foreach (IHardware item5 in _computer.Hardware)
		{
			if (flag && PartnerSensorCollector.IsGpu(item5.HardwareType))
			{
				try
				{
					item5.Update();
					PartnerSensorCollector.Collect(item5, readings);
					if (text2.Length == 0)
					{
						text2 = item5.Name;
					}
				}
				catch (Exception ex2)
				{
					HelperLog.Warn("partner sensors: GPU sweep unavailable (" + ex2.GetType().Name + ")");
				}
			}
			else
			{
				if (item5.HardwareType != HardwareType.Cpu)
				{
					continue;
				}
				item5.Update();
				if (flag)
				{
					if (text.Length == 0)
					{
						text = item5.Name;
					}
					try
					{
						PartnerSensorCollector.Collect(item5, readings);
					}
					catch (Exception ex3)
					{
						HelperLog.Warn("partner sensors: CPU inventory unavailable (" + ex3.GetType().Name + ")");
					}
				}
				ISensor[] sensors = item5.Sensors;
				foreach (ISensor sensor in sensors)
				{
					float? value;
					if (list3.Count < 200)
					{
						value = sensor.Value;
						string text3 = ((!value.HasValue) ? string.Empty : value.GetValueOrDefault().ToString("0.###", CultureInfo.InvariantCulture));
						list3.Add(sensor.SensorType.ToString() + "|" + text3 + "|" + sensor.Name);
					}
					value = sensor.Value;
					if (!value.HasValue)
					{
						continue;
					}
					float valueOrDefault = value.GetValueOrDefault();
					switch (sensor.SensorType)
					{
					case SensorType.Temperature:
						list.Add((sensor.Name, valueOrDefault));
						break;
					case SensorType.Power:
						if (valueOrDefault > 0f && valueOrDefault < 1000f && sensor.Name.Contains("package", StringComparison.OrdinalIgnoreCase) && valueOrDefault > num)
						{
							num = valueOrDefault;
							powerSrc = sensor.Name;
						}
						break;
					case SensorType.Clock:
						if (valueOrDefault > 0f && valueOrDefault < 10000f && sensor.Name.Contains("core", StringComparison.OrdinalIgnoreCase))
						{
							list2.Add((sensor.Name, valueOrDefault));
						}
						break;
					}
				}
			}
		}
		(float Value, string Name) tuple = PickCpuTemp(list);
		float item = tuple.Value;
		string item2 = tuple.Name;
		(float Value, string Name) tuple2 = PickCpuClock(list2);
		float item3 = tuple2.Value;
		string item4 = tuple2.Name;
		CpuSample cpuSample = new CpuSample(item, num, item3, item2, powerSrc, item4, list3, Environment.TickCount64);
		Volatile.Write(ref _last, cpuSample);
		if (flag)
		{
			Volatile.Write(ref _partnerLast, new PartnerSample(new PartnerSensorSnapshot
			{
				CapturedAt = DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture),
				AgeMs = 0,
				CpuModel = text,
				GpuModel = text2,
				Sensors = PartnerSensorCollector.Bound(readings)
			}, cpuSample.MeasuredTicks));
		}
		else
		{
			Volatile.Write(ref _partnerLast, null);
		}
		Note(cpuSample);
	}

	internal static (float Value, string Name) PickCpuClock(IReadOnlyList<(string Name, float Value)> clocks)
	{
		float num = 0f;
		int num2 = 0;
		foreach (var clock in clocks)
		{
			float item = clock.Value;
			if (!(item <= 0f) && !(item >= 10000f))
			{
				num += item;
				num2++;
			}
		}
		if (num2 != 0)
		{
			float item2 = num / (float)num2;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(15, 1, invariantCulture);
			handler.AppendLiteral("Cores (avg of ");
			handler.AppendFormatted(num2);
			handler.AppendLiteral(")");
			return (Value: item2, Name: string.Create(invariantCulture, ref handler));
		}
		return (Value: 0f, Name: string.Empty);
	}

	internal static (float Value, string Name) PickCpuTemp(IReadOnlyList<(string Name, float Value)> temps)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		string item = string.Empty;
		string item2 = string.Empty;
		string item3 = string.Empty;
		string item4 = string.Empty;
		int num5 = int.MaxValue;
		foreach (var (text, num6) in temps)
		{
			if (string.IsNullOrEmpty(text) || !(num6 > 0f) || !(num6 < 130f) || text.Contains("Distance", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (num6 > num4)
			{
				num4 = num6;
				item4 = text;
			}
			int num7 = PackageRank(text);
			if (num7 >= 0)
			{
				if (num7 < num5 || (num7 == num5 && num6 > num))
				{
					num5 = num7;
					num = num6;
					item = text;
				}
			}
			else if (text.Equals("Core Max", StringComparison.OrdinalIgnoreCase))
			{
				if (num6 > num2)
				{
					num2 = num6;
					item2 = text;
				}
			}
			else if (!text.Equals("Core Average", StringComparison.OrdinalIgnoreCase) && (text.Contains("Core", StringComparison.OrdinalIgnoreCase) || text.Contains("CCD", StringComparison.OrdinalIgnoreCase)) && num6 > num3)
			{
				num3 = num6;
				item3 = text;
			}
		}
		if (num > 0f)
		{
			return (Value: num, Name: item);
		}
		if (num2 > 0f)
		{
			return (Value: num2, Name: item2);
		}
		if (num3 > 0f)
		{
			return (Value: num3, Name: item3);
		}
		return (Value: num4, Name: item4);
	}

	internal static int PackageRank(string name)
	{
		if (name.Contains("CCD", StringComparison.OrdinalIgnoreCase))
		{
			return -1;
		}
		if (name.Equals("Core (Tdie)", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		if (name.Equals("Core (Tctl/Tdie)", StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		if (name.Equals("CPU Package", StringComparison.OrdinalIgnoreCase))
		{
			return 2;
		}
		if (name.Contains("Package", StringComparison.OrdinalIgnoreCase))
		{
			return 3;
		}
		if (name.Contains("Tdie", StringComparison.OrdinalIgnoreCase))
		{
			return 4;
		}
		if (name.Contains("Tctl", StringComparison.OrdinalIgnoreCase))
		{
			return 5;
		}
		return -1;
	}

	private static void NoteThrottle(int gapMs, int sweptMs)
	{
		long tickCount = Environment.TickCount64;
		if (_notedGapMs <= 0 || (Math.Abs(gapMs - _notedGapMs) * 4 >= _notedGapMs && tickCount - _notedGapAtMs >= 30000))
		{
			_notedGapMs = gapMs;
			_notedGapAtMs = tickCount;
			string value;
			if (gapMs > 2000)
			{
				value = "duty floor (this machine is slow)";
			}
			else
			{
				value = ((gapMs < 2000) ? "on demand" : "default (nobody asked)");
			}
			HelperLog.Info($"sensors: sweep gap {gapMs}ms · {value} · last sweep {sweptMs}ms, decayed cost {_costMs}ms");
		}
	}

	private void Note(CpuSample s)
	{
		string text = s.TempSrc + "|" + s.PowerSrc + "|" + s.ClockSrc + "|" + s.Inventory.Count;
		if (!(text == _noted))
		{
			_noted = text;
			HelperLog.Info($"sensors: pick temp={s.Temp.ToString("0.#", CultureInfo.InvariantCulture)}C({N(s.TempSrc)}) power={s.Power.ToString("0.#", CultureInfo.InvariantCulture)}W({N(s.PowerSrc)}) clock={s.Clock.ToString("0", CultureInfo.InvariantCulture)}MHz({N(s.ClockSrc)}) · {s.Inventory.Count} cpu sensors");
			for (int i = 0; i < s.Inventory.Count; i += 8)
			{
				HelperLog.Info("sensors: inv " + string.Join("  ", s.Inventory.Skip(i).Take(8)));
			}
		}
		static string N(string n)
		{
			if (n.Length != 0)
			{
				return n;
			}
			return "—";
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			if (!_disposed)
			{
				_disposed = true;
				try
				{
					_timer?.Dispose();
				}
				catch
				{
				}
				_timer = null;
				try
				{
					_computer?.Close();
				}
				catch
				{
				}
				_computer = null;
			}
		}
	}
}
