using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class GamingBenchmarkService
{
	public sealed record PassResult(double CpuScoreMops, double RampMs, double PaceP99Ms, double RamGBps, double AvailRamGB, double GpuMpxs, float? CpuTempC, float? GpuTempC)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvB());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvb());
			builder.Append(CpuScoreMops.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvC());
			builder.Append(RampMs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvc());
			builder.Append(PaceP99Ms.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvD());
			builder.Append(RamGBps.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvd());
			builder.Append(AvailRamGB.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvE());
			builder.Append(GpuMpxs.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fve());
			builder.Append(CpuTempC.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvF());
			builder.Append(GpuTempC.ToString());
			return true;
		}
	}

	public sealed record BenchResult(PassResult Off, PassResult On, bool OnBattery, DateTime FinishedLocal)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvf());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvG());
			builder.Append(Off);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lN());
			builder.Append(On);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvg());
			builder.Append(OnBattery.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fvH());
			builder.Append(FinishedLocal.ToString());
			return true;
		}
	}

	private readonly HardwareOptimizationService _hwOpt;

	private readonly HealthMonitorService _health;

	private readonly GameTrackerService _gameTracker;

	private int _running;

	public bool IsRunning => Volatile.Read(ref _running) == 1;

	public GamingBenchmarkService(HardwareOptimizationService hwOpt, HealthMonitorService health, GameTrackerService gameTracker)
	{
		_hwOpt = hwOpt;
		_health = health;
		_gameTracker = gameTracker;
	}

	public string? BlockReason()
	{
		if (IsRunning)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddF();
		}
		if (_gameTracker.IsGameActive)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddf();
		}
		return null;
	}

	public static bool OnBattery()
	{
		try
		{
			return SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Offline;
		}
		catch
		{
			return false;
		}
	}

	public async Task<BenchResult?> RunAsync(IProgress<string> progress)
	{
		if (RuntimeStatus.BenchmarkRunning || RuntimeStatus.TuneRunning)
		{
			return null;
		}
		if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
		{
			return null;
		}
		RuntimeStatus.BenchmarkRunning = true;
		BenchResult result;
		try
		{
			result = await Task.Run(() => RunCore(progress));
		}
		finally
		{
			RuntimeStatus.BenchmarkRunning = false;
			try
			{
				await Task.Run(delegate
				{
					_hwOpt.SetBenchmarkMode(null);
				});
			}
			catch
			{
			}
			Volatile.Write(ref _running, 0);
		}
		return result;
	}

	private BenchResult? RunCore(IProgress<string> progress)
	{
		bool flag = OnBattery();
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddG());
		_hwOpt.SetBenchmarkMode(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd());
		Thread.Sleep(3000);
		PassResult passResult = RunPass(progress, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddg(), boosted: false);
		if ((object)passResult == null)
		{
			return null;
		}
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddH());
		_hwOpt.SetBenchmarkMode(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv());
		Thread.Sleep(3000);
		PassResult passResult2 = RunPass(progress, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddh(), boosted: true);
		if ((object)passResult2 == null)
		{
			return null;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(98, 13);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddI());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.CpuScoreMops, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.CpuScoreMops, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ui());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddi());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.RampMs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.RampMs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cis());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddJ());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.PaceP99Ms, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.PaceP99Ms, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddj());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.RamGBps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.RamGBps, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vb());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddK());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddk());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.AvailRamGB, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.AvailRamGB, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uo());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddL());
		defaultInterpolatedStringHandler.AppendFormatted(passResult.GpuMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(passResult2.GpuMpxs, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddl());
		defaultInterpolatedStringHandler.AppendFormatted(flag);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		return new BenchResult(passResult, passResult2, flag, DateTime.Now);
	}

	private PassResult? RunPass(IProgress<string> progress, string passName, bool boosted)
	{
		float? lastCpuTempC = _health.LastCpuTempC;
		float? lastGpuTempC = _health.LastGpuTempC;
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddM() + passName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddm());
		string text = WorkerRunner.Run(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddN() + (boosted ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()), 150000);
		if (text == null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddn());
			defaultInterpolatedStringHandler.AppendFormatted(boosted);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddO());
			return null;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string[] array = text.Split(' ');
		if (array.Length < 5 || !double.TryParse(array[0], NumberStyles.Float, invariantCulture, out var result) || !double.TryParse(array[1], NumberStyles.Float, invariantCulture, out var result2) || !double.TryParse(array[2], NumberStyles.Float, invariantCulture, out var result3) || !double.TryParse(array[3], NumberStyles.Float, invariantCulture, out var result4) || !double.TryParse(array[4], NumberStyles.Float, invariantCulture, out var result5))
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddo() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddP());
			return null;
		}
		progress.Report(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddM() + passName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddp());
		double gpuMpxs = RunGpuBenchOutOfProcess(8);
		return new PassResult(result, result2, result3, result4, result5, gpuMpxs, lastCpuTempC, lastGpuTempC);
	}

	private static double RunGpuBenchOutOfProcess(int seconds)
	{
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath))
			{
				return 0.0;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddQ());
			defaultInterpolatedStringHandler.AppendFormatted(seconds);
			using Process process = Process.Start(new ProcessStartInfo(processPath, defaultInterpolatedStringHandler.ToStringAndClear())
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			});
			if (process == null)
			{
				return 0.0;
			}
			string text = process.StandardOutput.ReadToEnd();
			if (!process.WaitForExit((seconds + 25) * 1000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddq());
				return 0.0;
			}
			if (process.ExitCode != 0)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddR());
				defaultInterpolatedStringHandler.AppendFormatted(process.ExitCode);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				return 0.0;
			}
			double result;
			return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? result : 0.0;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ddr() + ex.Message);
			return 0.0;
		}
	}
}
