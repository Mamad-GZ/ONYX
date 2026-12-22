using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class EncodeQueueService : IDisposable
{
	public enum JobState
	{
		Waiting,
		Running,
		Paused,
		Done,
		Failed,
		Canceled
	}

	public sealed record Step(string Args, string Out, double Dur)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyU());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUa());
			builder.Append((object?)Args);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUB());
			builder.Append((object?)Out);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lm());
			builder.Append(Dur.ToString());
			return true;
		}
	}

	public sealed class Job
	{
		public int Id;

		public string Title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Kind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.elg();

		public string Args = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public List<Step>? Steps;

		public List<string> Temps = new List<string>();

		internal int StepIdx;

		public string OutPath = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public double DurSec;

		public JobState State;

		public double Pct;

		public string Eta = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string? Error;

		public string? DeleteOnDone;

		public Func<bool>? ValidateOutput;

		public string SrcPath = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Detail = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public double EstMb;

		public string EstKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public bool HoldWhileGame;

		internal FfmpegRunner? Runner;

		internal Stopwatch Wall = new Stopwatch();
	}

	private readonly List<Job> _jobs = new List<Job>();

	private readonly object _lock = new object();

	private int _nextId = 1;

	private string _ffmpegExe = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private readonly Func<bool> _gameActive;

	private readonly Timer _limiterTick;

	private double _lastCpuPct;

	private TimeSpan _lastCpuTime;

	private DateTime _lastCpuStamp;

	private bool _disposed;

	private int _canceling;

	private int _tickCount;

	public IReadOnlyList<Job> Jobs
	{
		get
		{
			lock (_lock)
			{
				return _jobs.ToList();
			}
		}
	}

	public double LiveCpuPct => _lastCpuPct;

	public bool GameActiveNow => SafeGameActive();

	public event Action? Changed;

	public EncodeQueueService(Func<bool> gameActive)
	{
		_gameActive = gameActive;
		_limiterTick = new Timer(delegate
		{
			Tick();
		}, null, 1000, 100);
	}

	public void Configure(string ffmpegExe)
	{
		_ffmpegExe = ffmpegExe;
	}

	public Job Enqueue(string title, string kind, string args, string outPath, double durSec, string? deleteOnDone = null, bool holdWhileGame = false, string detail = "", double estMb = 0.0, string estKind = "", string srcPath = "", List<Step>? steps = null, List<string>? temps = null, Func<bool>? validateOutput = null)
	{
		Job job;
		lock (_lock)
		{
			ObjectDisposedException.ThrowIf(_disposed, this);
			job = new Job
			{
				Id = _nextId++,
				Title = title,
				Kind = kind,
				Args = args,
				OutPath = outPath,
				DurSec = durSec,
				DeleteOnDone = deleteOnDone,
				HoldWhileGame = holdWhileGame,
				Detail = detail,
				EstMb = estMb,
				EstKind = estKind,
				SrcPath = srcPath,
				Steps = steps,
				ValidateOutput = validateOutput
			};
			if (temps != null)
			{
				job.Temps.AddRange(temps);
			}
			_jobs.Add(job);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtY());
		defaultInterpolatedStringHandler.AppendFormatted(kind);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dty());
		defaultInterpolatedStringHandler.AppendFormatted(title);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		defaultInterpolatedStringHandler.AppendFormatted(detail);
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2;
		if (!(estMb > 0.0))
		{
			text2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DtZ();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtz());
			defaultInterpolatedStringHandler.AppendFormatted(estMb, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUa());
			defaultInterpolatedStringHandler.AppendFormatted(estKind);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		LogService.Info(text + text2 + (holdWhileGame ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUB() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		Notify();
		Pump();
		return job;
	}

	private void Pump()
	{
		Job job;
		lock (_lock)
		{
			if (_disposed || _canceling > 0 || _jobs.Any((Job j) => (uint)(j.State - 1) <= 1u))
			{
				return;
			}
			bool gaming = SafeGameActive();
			job = _jobs.FirstOrDefault((Job j) => j.State == JobState.Waiting && !(j.HoldWhileGame && gaming));
			if (job == null)
			{
				return;
			}
			job.State = JobState.Running;
			job.StepIdx = 0;
		}
		Job job2 = job;
		job2.Wall.Restart();
		StartStep(job2);
	}

	private void StartStep(Job job)
	{
		int stepIndex;
		lock (_lock)
		{
			if (_disposed || job.State != JobState.Running || job.Runner != null)
			{
				return;
			}
			stepIndex = job.StepIdx;
		}
		List<Step> steps = job.Steps;
		Step step = ((steps == null) ? null : steps[stepIndex]);
		string args = step?.Args ?? job.Args;
		string stepOut = step?.Out ?? job.OutPath;
		double doneSec = 0.0;
		double totalSec = job.DurSec;
		if (steps != null)
		{
			totalSec = steps.Sum((Step s) => Math.Max(s.Dur, 0.1));
			for (int i = 0; i < stepIndex; i++)
			{
				doneSec += Math.Max(steps[i].Dur, 0.1);
			}
		}
		FfmpegRunner runner = new FfmpegRunner();
		runner.Progress += delegate(double sec, double _)
		{
			job.Pct = ((totalSec > 0.0) ? Math.Clamp((doneSec + sec) / totalSec * 100.0, 0.0, 99.5) : 0.0);
			double num = doneSec + sec;
			double num2 = ((job.Wall.Elapsed.TotalSeconds > 1.0) ? (num / job.Wall.Elapsed.TotalSeconds) : 0.0);
			job.Eta = ((num2 > 0.05 && totalSec > num) ? (Math.Max(1, (int)Math.Ceiling((totalSec - num) / num2 / 60.0)) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dlz()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
			Notify();
		};
		runner.Exited += delegate(int code)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			bool flag2 = false;
			if ((steps == null || stepIndex == steps.Count - 1) && code == 0 && File.Exists(stepOut) && File.Exists(job.OutPath))
			{
				Func<bool> validateOutput = job.ValidateOutput;
				if (validateOutput != null)
				{
					lock (_lock)
					{
						bool flag3 = job.Runner != runner;
						if (!flag3)
						{
							flag3 = (uint)(job.State - 1) > 1u;
						}
						if (flag3)
						{
							return;
						}
					}
					try
					{
						if (!validateOutput())
						{
							text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUb();
						}
					}
					catch (Exception ex)
					{
						text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUC() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex.Message;
					}
				}
			}
			lock (_lock)
			{
				if (job.Runner != runner)
				{
					return;
				}
				if (job.State == JobState.Running || job.State == JobState.Paused)
				{
					bool flag4 = code == 0 && File.Exists(stepOut);
					if (flag4 && steps != null && job.StepIdx < steps.Count - 1)
					{
						job.StepIdx++;
						job.Runner = null;
						flag2 = true;
					}
					else
					{
						bool flag5 = flag4 && File.Exists(job.OutPath) && text3 == null;
						long outLen = 0L;
						try
						{
							if (File.Exists(job.OutPath))
							{
								outLen = new FileInfo(job.OutPath).Length;
							}
						}
						catch
						{
						}
						text = BuildDoneLine(job, code, flag5, outLen);
						if (!flag5)
						{
							text2 = runner.ErrTail;
						}
						ref JobState state = ref job.State;
						JobState jobState = ((job.State == JobState.Canceled) ? JobState.Canceled : (flag5 ? JobState.Done : JobState.Failed));
						state = jobState;
						if (!flag5 && job.State == JobState.Failed)
						{
							job.Error = ((text3 == null) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUD() + code + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUc());
							TryDelete(job.OutPath);
						}
						if (flag5)
						{
							string deleteOnDone = job.DeleteOnDone;
							if (deleteOnDone != null)
							{
								TryDelete(deleteOnDone);
							}
						}
						job.Pct = (flag5 ? 100.0 : job.Pct);
					}
				}
				job.Runner = null;
			}
			runner.Dispose();
			if (!flag2)
			{
				foreach (string temp in job.Temps)
				{
					TryDelete(temp);
				}
			}
			if (text != null)
			{
				LogService.Info(text);
			}
			if (text3 != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUd());
				defaultInterpolatedStringHandler.AppendFormatted(job.Kind);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dty());
				defaultInterpolatedStringHandler.AppendFormatted(job.Title);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string level = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aZj();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(31, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fUE());
				defaultInterpolatedStringHandler2.AppendFormatted(job.Kind);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dty());
				defaultInterpolatedStringHandler2.AppendFormatted(job.Title);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vk());
				LogService.Block(level, defaultInterpolatedStringHandler2.ToStringAndClear(), new string[1] { text2 }, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DJC(), 25);
			}
			Notify();
			if (flag2)
			{
				StartStep(job);
			}
			else
			{
				Pump();
			}
		};
		bool flag;
		lock (_lock)
		{
			if (_disposed || job.State != JobState.Running || job.Runner != null || job.StepIdx != stepIndex)
			{
				runner.Dispose();
				return;
			}
			job.Runner = runner;
			flag = runner.Start(_ffmpegExe, args);
			if (!flag)
			{
				job.State = JobState.Failed;
				job.Error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUb();
				job.Runner = null;
			}
		}
		if (!flag)
		{
			runner.Dispose();
			foreach (string temp2 in job.Temps)
			{
				TryDelete(temp2);
			}
			Notify();
			Pump();
		}
		else
		{
			AttachCap(runner);
			Notify();
		}
	}

	private static string BuildDoneLine(Job job, int code, bool ok, long outLen)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		double totalSeconds = job.Wall.Elapsed.TotalSeconds;
		double num = (double)outLen / 1048576.0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUc() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUC());
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 3, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cx());
		handler.AppendFormatted(job.Kind);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dty());
		handler.AppendFormatted(job.Title);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BTA());
		handler.AppendFormatted(job.Detail);
		stringBuilder3.Append(ref handler);
		stringBuilder.Append((totalSeconds > 0.0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUD() + totalSeconds.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (totalSeconds > 0.1 && job.DurSec > 0.0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DV());
			handler.AppendFormatted((job.DurSec / totalSeconds).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DH(), invariantCulture));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
			stringBuilder4.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DEQ());
		handler.AppendFormatted(num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
		handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUd());
		stringBuilder5.Append(ref handler);
		if (job.EstMb > 0.0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(11, 2, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dtz());
			handler.AppendFormatted(job.EstMb.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUA(), invariantCulture));
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUa());
			handler.AppendFormatted(job.EstKind);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			stringBuilder6.Append(ref handler);
			if (num > 0.0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUE());
				handler.AppendFormatted(((num - job.EstMb) / job.EstMb * 100.0).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BSI(), invariantCulture));
				handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BUR());
				stringBuilder7.Append(ref handler);
			}
		}
		if (!ok)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
			handler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUe());
			handler.AppendFormatted(code);
			stringBuilder8.Append(ref handler);
		}
		return stringBuilder.ToString();
	}

	public void Cancel(int id)
	{
		FfmpegRunner ffmpegRunner = null;
		string text = null;
		Job job2;
		lock (_lock)
		{
			Job job = _jobs.FirstOrDefault((Job x) => x.Id == id);
			if (job == null)
			{
				return;
			}
			if (job.State == JobState.Waiting)
			{
				job.State = JobState.Canceled;
			}
			else
			{
				if ((uint)(job.State - 1) > 1u)
				{
					return;
				}
				bool flag = job.State == JobState.Paused;
				job.State = JobState.Canceled;
				if (flag)
				{
					Process process = job.Runner?.Proc;
					if (process != null)
					{
						try
						{
							NtResumeProcess(process.Handle);
						}
						catch
						{
						}
					}
				}
				ffmpegRunner = job.Runner;
				job.Runner = null;
				if (ffmpegRunner != null)
				{
					_canceling++;
				}
				text = job.OutPath;
				job.Wall.Stop();
			}
			job2 = job;
		}
		try
		{
			if (ffmpegRunner != null)
			{
				StopCanceledRunner(ffmpegRunner);
			}
			if (text != null)
			{
				TryDelete(text);
			}
			foreach (string temp in job2.Temps)
			{
				TryDelete(temp);
			}
		}
		finally
		{
			if (ffmpegRunner != null)
			{
				lock (_lock)
				{
					_canceling--;
				}
			}
		}
		Notify();
		Pump();
	}

	private static void StopCanceledRunner(FfmpegRunner runner)
	{
		Process process = null;
		try
		{
			try
			{
				Process proc = runner.Proc;
				if (proc != null)
				{
					process = Process.GetProcessById(proc.Id);
					_ = process.Handle;
				}
			}
			catch
			{
				process?.Dispose();
				process = null;
			}
			runner.Dispose();
			if (process != null && !process.WaitForExit(5000))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUF());
			}
		}
		finally
		{
			process?.Dispose();
		}
	}

	public void TogglePause(int id)
	{
		Job job = null;
		lock (_lock)
		{
			Job job2 = _jobs.FirstOrDefault((Job x) => x.Id == id);
			bool flag = _disposed || job2 == null;
			if (!flag)
			{
				flag = (uint)(job2.State - 1) > 1u;
			}
			if (flag)
			{
				return;
			}
			try
			{
				Process process = job2.Runner?.Proc;
				if (process != null)
				{
					if (job2.State == JobState.Running && NtSuspendProcess(process.Handle) == 0)
					{
						job2.State = JobState.Paused;
						job2.Wall.Stop();
					}
					else if (job2.State == JobState.Paused && NtResumeProcess(process.Handle) == 0)
					{
						job2.State = JobState.Running;
						job2.Wall.Start();
					}
				}
				else if (job2.State == JobState.Running)
				{
					job2.State = JobState.Paused;
					job2.Wall.Stop();
				}
				else
				{
					job2.State = JobState.Running;
					job2.Wall.Start();
					if (job2.Runner == null)
					{
						job = job2;
					}
				}
			}
			catch
			{
			}
		}
		Notify();
		if (job != null)
		{
			StartStep(job);
		}
	}

	public void ClearFinished()
	{
		lock (_lock)
		{
			_jobs.RemoveAll((Job j) => (uint)(j.State - 3) <= 2u);
		}
		Notify();
	}

	public void ClearFinishedFor(string srcPath)
	{
		lock (_lock)
		{
			_jobs.RemoveAll((Job j) => (uint)(j.State - 3) <= 2u && string.Equals(j.SrcPath, srcPath, StringComparison.OrdinalIgnoreCase));
		}
		Notify();
	}

	private void Notify()
	{
		try
		{
			this.Changed?.Invoke();
		}
		catch
		{
		}
	}

	private static void TryDelete(string p)
	{
		try
		{
			if (File.Exists(p))
			{
				File.Delete(p);
			}
		}
		catch
		{
		}
	}

	private void AttachCap(FfmpegRunner runner)
	{
		try
		{
			if (runner.Proc == null)
			{
				return;
			}
			lock (_lock)
			{
				_lastCpuTime = TimeSpan.Zero;
				_lastCpuStamp = DateTime.UtcNow;
				_lastCpuPct = 0.0;
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DUf() + ex.GetType().Name);
		}
	}

	private bool SafeGameActive()
	{
		try
		{
			return _gameActive();
		}
		catch
		{
			return false;
		}
	}

	private void Tick()
	{
		bool flag = false;
		lock (_lock)
		{
			_tickCount++;
			if (_tickCount % 20 == 0)
			{
				flag = !_jobs.Any((Job j) => (uint)(j.State - 1) <= 1u) && _jobs.Any((Job j) => j.State == JobState.Waiting);
				try
				{
					Process process = _jobs.FirstOrDefault((Job x) => x.State == JobState.Running)?.Runner?.Proc;
					if (process != null && !process.HasExited)
					{
						DateTime utcNow = DateTime.UtcNow;
						TimeSpan totalProcessorTime = process.TotalProcessorTime;
						if (_lastCpuStamp != default(DateTime) && utcNow > _lastCpuStamp)
						{
							double num = (totalProcessorTime - _lastCpuTime).TotalSeconds / (utcNow - _lastCpuStamp).TotalSeconds / (double)Environment.ProcessorCount;
							_lastCpuPct = Math.Clamp(Math.Round(num * 100.0), 0.0, 100.0);
						}
						_lastCpuTime = totalProcessorTime;
						_lastCpuStamp = utcNow;
					}
					else
					{
						_lastCpuPct = 0.0;
					}
				}
				catch
				{
				}
			}
		}
		if (flag)
		{
			Pump();
		}
	}

	[DllImport("ntdll.dll")]
	private static extern int NtSuspendProcess(nint h);

	[DllImport("ntdll.dll")]
	private static extern int NtResumeProcess(nint h);

	public void Dispose()
	{
		lock (_lock)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
		}
		using (ManualResetEvent manualResetEvent = new ManualResetEvent(initialState: false))
		{
			if (_limiterTick.Dispose(manualResetEvent))
			{
				manualResetEvent.WaitOne(3000);
			}
		}
		foreach (Job job in Jobs)
		{
			if ((uint)job.State <= 2u)
			{
				Cancel(job.Id);
			}
		}
	}
}
