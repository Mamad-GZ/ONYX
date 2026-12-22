using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting.AuraDram;

internal sealed class AuraWorkerProcess : IDisposable
{
	private struct BasicLimits
	{
		internal long UserTime;

		internal long JobTime;

		internal uint Flags;

		internal nuint MinWorkingSet;

		internal nuint MaxWorkingSet;

		internal uint ActiveProcesses;

		internal nuint Affinity;

		internal uint Priority;

		internal uint Scheduling;
	}

	private struct IoCounters
	{
		internal ulong ReadOperations;

		internal ulong WriteOperations;

		internal ulong OtherOperations;

		internal ulong ReadBytes;

		internal ulong WriteBytes;

		internal ulong OtherBytes;
	}

	private struct JobLimits
	{
		internal BasicLimits Basic;

		internal IoCounters Io;

		internal nuint ProcessMemory;

		internal nuint JobMemory;

		internal nuint PeakProcessMemory;

		internal nuint PeakJobMemory;
	}

	private nint _job;

	private Process? _process;

	private readonly EventWaitHandle _gate;

	private readonly EventWaitHandle _cancel;

	private readonly Task<string> _stderr;

	internal string Nonce { get; } = Guid.NewGuid().ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Co());


	internal Stream Input => _process.StandardInput.BaseStream;

	internal Stream Output => _process.StandardOutput.BaseStream;

	internal bool Ended
	{
		get
		{
			if (_process != null)
			{
				return _process.HasExited;
			}
			return true;
		}
	}

	internal int? ExitCode
	{
		get
		{
			Process process = _process;
			if (process == null || !process.HasExited)
			{
				return null;
			}
			return _process.ExitCode;
		}
	}

	internal string ErrorText
	{
		get
		{
			if (!_stderr.IsCompletedSuccessfully)
			{
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eat();
			}
			return _stderr.Result;
		}
	}

	internal AuraWorkerProcess(Func<string[], ProcessStartInfo> start, Action<AuraWorkerOwner> register)
	{
		RgbHardwareGuard.OnConstruct(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaS());
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaJ() + Nonce;
		string text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaj() + Nonce;
		_gate = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text);
		_cancel = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text2);
		_stderr = Task.FromResult(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		try
		{
			_job = CreateJobObject(IntPtr.Zero, null);
			if (_job == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			JobLimits limits = new JobLimits
			{
				Basic = new BasicLimits
				{
					Flags = 8192u
				}
			};
			if (!SetInformationJobObject(_job, 9, ref limits, (uint)Marshal.SizeOf<JobLimits>()))
			{
				throw new Win32Exception();
			}
			using Process process = Process.GetCurrentProcess();
			ProcessStartInfo processStartInfo = start(new string[5]
			{
				Nonce,
				text,
				text2,
				process.Id.ToString(),
				process.StartTime.ToUniversalTime().Ticks.ToString()
			});
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			bool flag2 = (processStartInfo.RedirectStandardError = true);
			bool flag3 = flag2;
			flag2 = (processStartInfo.RedirectStandardOutput = flag3);
			bool redirectStandardInput = flag2;
			processStartInfo.RedirectStandardInput = redirectStandardInput;
			_process = Process.Start(processStartInfo) ?? throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eas());
			_stderr = DrainError(_process.StandardError);
			if (!AssignProcessToJobObject(_job, _process.Handle))
			{
				throw new Win32Exception();
			}
			register(new AuraWorkerOwner(_process.Id, _process.StartTime.ToUniversalTime().Ticks));
			_gate.Set();
		}
		catch (Exception ex)
		{
			try
			{
				Dispose();
			}
			catch (Exception ex2)
			{
				throw new AggregateException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eaT(), ex, ex2);
			}
			throw;
		}
	}

	internal void Revoke()
	{
		_cancel.Set();
	}

	internal bool End(bool force, int timeoutMs)
	{
		if (_process == null)
		{
			return true;
		}
		if (force && _job != IntPtr.Zero)
		{
			CloseHandle(_job);
			_job = IntPtr.Zero;
		}
		if (_process.WaitForExit(timeoutMs))
		{
			return true;
		}
		if (!force)
		{
			return false;
		}
		_process.Kill();
		return _process.WaitForExit(timeoutMs);
	}

	private static async Task<string> DrainError(StreamReader reader)
	{
		StringBuilder text = new StringBuilder();
		char[] chars = new char[512];
		try
		{
			int val;
			while ((val = await reader.ReadAsync(chars)) != 0)
			{
				if (text.Length < 8192)
				{
					text.Append(chars, 0, Math.Min(val, 8192 - text.Length));
				}
			}
		}
		catch (IOException)
		{
		}
		return text.ToString();
	}

	public void Dispose()
	{
		try
		{
			End(force: true, 3000);
		}
		finally
		{
			if (_job != IntPtr.Zero)
			{
				CloseHandle(_job);
				_job = IntPtr.Zero;
			}
			_process?.Dispose();
			_process = null;
			_gate.Dispose();
			_cancel.Dispose();
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateJobObject(nint security, string? name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetInformationJobObject(nint job, int infoClass, ref JobLimits limits, uint size);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AssignProcessToJobObject(nint job, nint process);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(nint handle);
}
