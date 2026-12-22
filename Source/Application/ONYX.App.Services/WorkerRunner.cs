using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Engine;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class WorkerRunner
{
	private struct JOBOBJECT_BASIC_LIMIT_INFORMATION
	{
		public long PerProcessUserTimeLimit;

		public long PerJobUserTimeLimit;

		public uint LimitFlags;

		public nuint MinimumWorkingSetSize;

		public nuint MaximumWorkingSetSize;

		public uint ActiveProcessLimit;

		public nuint Affinity;

		public uint PriorityClass;

		public uint SchedulingClass;
	}

	private struct IO_COUNTERS
	{
		public ulong ReadOperationCount;

		public ulong WriteOperationCount;

		public ulong OtherOperationCount;

		public ulong ReadTransferCount;

		public ulong WriteTransferCount;

		public ulong OtherTransferCount;
	}

	private struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
	{
		public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;

		public IO_COUNTERS IoInfo;

		public nuint ProcessMemoryLimit;

		public nuint JobMemoryLimit;

		public nuint PeakProcessMemoryUsed;

		public nuint PeakJobMemoryUsed;
	}

	internal readonly record struct WorkerResult(string? Output, bool TimedOut, bool Cancelled, int ExitCode, MeasurementFailure Failure = default(MeasurementFailure))
	{
		internal bool Ok => Output != null;

		internal string Why
		{
			get
			{
				if (!Failure.IsFailure)
				{
					if (!TimedOut)
					{
						if (!Cancelled)
						{
							if (Output != null)
							{
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
							}
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DVV());
							defaultInterpolatedStringHandler.AppendFormatted(ExitCode);
							return defaultInterpolatedStringHandler.ToStringAndClear();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mG();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eEM();
				}
				return Failure.Key;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpt());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GpU());
			builder.Append((object?)Output);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.esn());
			builder.Append(TimedOut.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gpu());
			builder.Append(Cancelled.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fuE());
			builder.Append(ExitCode.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eRj());
			builder.Append(Failure.ToString());
			return true;
		}
	}

	[ThreadStatic]
	public static bool LastRunTimedOut;

	private static readonly Lazy<nint> _killOnCloseJob = new Lazy<nint>(CreateKillOnCloseJob);

	private static bool _jobWarned;

	private const int JobObjectExtendedLimitInformation = 9;

	internal const uint JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE = 8192u;

	internal static bool KillOnCloseJobReady => _killOnCloseJob.Value != IntPtr.Zero;

	internal static void JoinWorkerJob(Process p)
	{
		nint value = _killOnCloseJob.Value;
		bool flag = false;
		int value2 = 0;
		try
		{
			flag = value != IntPtr.Zero && AssignToJob(value, p);
			value2 = ((!flag) ? Marshal.GetLastWin32Error() : 0);
		}
		catch
		{
			flag = false;
		}
		bool flag2;
		try
		{
			flag2 = p.HasExited;
		}
		catch
		{
			flag2 = true;
		}
		if (!flag && !flag2 && !_jobWarned)
		{
			_jobWarned = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvO());
			defaultInterpolatedStringHandler.AppendFormatted(value2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CaH());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evo());
		}
	}

	internal static nint CreateJob(uint limitFlags)
	{
		try
		{
			nint num = CreateJobObject(IntPtr.Zero, null);
			if (num == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			JOBOBJECT_EXTENDED_LIMIT_INFORMATION jOBOBJECT_EXTENDED_LIMIT_INFORMATION = default(JOBOBJECT_EXTENDED_LIMIT_INFORMATION);
			jOBOBJECT_EXTENDED_LIMIT_INFORMATION.BasicLimitInformation.LimitFlags = limitFlags;
			JOBOBJECT_EXTENDED_LIMIT_INFORMATION structure = jOBOBJECT_EXTENDED_LIMIT_INFORMATION;
			int num2 = Marshal.SizeOf<JOBOBJECT_EXTENDED_LIMIT_INFORMATION>();
			nint num3 = Marshal.AllocHGlobal(num2);
			try
			{
				Marshal.StructureToPtr(structure, num3, fDeleteOld: false);
				if (!SetInformationJobObject(num, 9, num3, (uint)num2))
				{
					CloseHandle(num);
					return IntPtr.Zero;
				}
			}
			finally
			{
				Marshal.FreeHGlobal(num3);
			}
			return num;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}

	private static nint CreateKillOnCloseJob()
	{
		return CreateJob(8192u);
	}

	internal static bool AssignToJob(nint job, Process p)
	{
		return AssignProcessToJobObject(job, p.Handle);
	}

	internal static void CloseJob(nint job)
	{
		if (job != IntPtr.Zero)
		{
			CloseHandle(job);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateJobObject(nint lpJobAttributes, string? lpName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetInformationJobObject(nint hJob, int infoClass, nint lpInfo, uint cbInfo);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AssignProcessToJobObject(nint hJob, nint hProcess);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(nint h);

	public static string? Run(string arguments, int timeoutMs, CancellationToken ct = default(CancellationToken), bool dieWithApp = false)
	{
		return RunEx(arguments, timeoutMs, ct, dieWithApp).Output;
	}

	internal static WorkerResult RunEx(string arguments, int timeoutMs, CancellationToken ct = default(CancellationToken), bool dieWithApp = false)
	{
		return RunCore(arguments, timeoutMs, ct, dieWithApp, Environment.ProcessPath, Process.Start);
	}

	internal static WorkerResult RunCore(string arguments, int timeoutMs, CancellationToken ct, bool dieWithApp, string? exe, Func<ProcessStartInfo, Process?> start)
	{
		LastRunTimedOut = false;
		if (ct.IsCancellationRequested)
		{
			return new WorkerResult(null, TimedOut: false, Cancelled: true, -1, new MeasurementFailure(MeasurementFailureKind.Cancelled));
		}
		bool flag = false;
		try
		{
			if (string.IsNullOrEmpty(exe))
			{
				return new WorkerResult(null, TimedOut: false, Cancelled: false, -1, new MeasurementFailure(MeasurementFailureKind.LaunchFailed, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvP()));
			}
			ProcessStartInfo arg = new ProcessStartInfo(exe, arguments)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			Process p = start(arg);
			try
			{
				if (p == null)
				{
					return new WorkerResult(null, TimedOut: false, Cancelled: false, -1, new MeasurementFailure(MeasurementFailureKind.LaunchFailed, 0, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvP()));
				}
				flag = true;
				if (dieWithApp)
				{
					JoinWorkerJob(p);
				}
				using (ct.CanBeCanceled ? ct.Register(delegate
				{
					try
					{
						p.Kill(entireProcessTree: true);
					}
					catch
					{
					}
				}) : default(CancellationTokenRegistration))
				{
					Task<string> task = p.StandardOutput.ReadToEndAsync();
					Task<string> task2 = p.StandardError.ReadToEndAsync();
					if (!p.WaitForExit(timeoutMs))
					{
						try
						{
							p.Kill(entireProcessTree: true);
						}
						catch
						{
						}
						if (ct.IsCancellationRequested)
						{
							return new WorkerResult(null, TimedOut: false, Cancelled: true, -1, new MeasurementFailure(MeasurementFailureKind.Cancelled));
						}
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evp() + arguments + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvQ());
						LastRunTimedOut = true;
						return new WorkerResult(null, TimedOut: true, Cancelled: false, -1);
					}
					string text = (task.Wait(5000) ? task.Result : string.Empty);
					if (p.ExitCode != 0)
					{
						if (ct.IsCancellationRequested)
						{
							LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evp() + arguments + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evq());
							return new WorkerResult(null, TimedOut: false, Cancelled: true, p.ExitCode, new MeasurementFailure(MeasurementFailureKind.Cancelled));
						}
						string text2 = (task2.Wait(2000) ? task2.Result.Trim() : string.Empty);
						if (text2.Length > 300)
						{
							text2 = text2.Substring(0, 300);
						}
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evp());
						defaultInterpolatedStringHandler.AppendFormatted(arguments);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EvR());
						defaultInterpolatedStringHandler.AppendFormatted(p.ExitCode);
						LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear() + ((text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti() + text2) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
						return new WorkerResult(null, TimedOut: false, Cancelled: false, p.ExitCode);
					}
					if (ct.IsCancellationRequested)
					{
						return new WorkerResult(null, TimedOut: false, Cancelled: true, p.ExitCode, new MeasurementFailure(MeasurementFailureKind.Cancelled));
					}
					return new WorkerResult(text.Trim(), TimedOut: false, Cancelled: false, 0);
				}
			}
			finally
			{
				if (p != null)
				{
					((IDisposable)p).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Evp() + arguments + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG() + ex.Message);
			MeasurementFailure failure = (ct.IsCancellationRequested ? new MeasurementFailure(MeasurementFailureKind.Cancelled) : new MeasurementFailure((!flag) ? MeasurementFailureKind.LaunchFailed : MeasurementFailureKind.BackendUnavailable, (ex is Win32Exception ex2) ? ex2.NativeErrorCode : 0, ex.Message));
			return new WorkerResult(null, TimedOut: false, ct.IsCancellationRequested, -1, failure);
		}
	}
}
