using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class NvmlHostClient
{
	private sealed record Stamped(NvmlSample Sample, long AtMs)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJL());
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
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJl());
			builder.Append(Sample);
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GBv());
			builder.Append(AtMs.ToString());
			return true;
		}
	}

	private sealed class ErrTail
	{
		private readonly object _l = new object();

		private string _text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

		public string Text
		{
			get
			{
				lock (_l)
				{
					return _text;
				}
			}
		}

		public void Add(string? line)
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				return;
			}
			lock (_l)
			{
				if (_text.Length <= 0)
				{
					string text = line.Trim();
					_text = ((text.Length > 160) ? text.Substring(0, 160) : text);
				}
			}
		}
	}

	internal const int FreshMs = 2000;

	private const int UnavailableRetryMs = 600000;

	private const int StaleRetryMs = 3000;

	private const int QuickDeathMs = 30000;

	private const int HealthyLifeMs = 300000;

	private static readonly object Gate = new object();

	private static Process? _proc;

	private static long _nextStartAtMs;

	private static int _quickDeaths;

	private static bool _shutdown;

	private static bool _nvidiaHint;

	private static bool _unavailable;

	private static bool _everWorked;

	private static int _notReady;

	private static string? _lastUnavailableWhy;

	private static volatile Stamped? _last;

	internal static string[]? TestHostArgs;

	internal static bool TestIgnoreVendor;

	internal static Func<int, int>? TestDelay;

	internal static int Starts;

	internal static int? LastExitCode;

	internal static int? LastPid;

	public static NvmlSample? Current
	{
		get
		{
			EnsureStarted();
			Stamped last = _last;
			if ((object)last == null || Environment.TickCount64 - last.AtMs > 2000)
			{
				return null;
			}
			return last.Sample;
		}
	}

	public static bool WillNotAnswer
	{
		get
		{
			lock (Gate)
			{
				return _unavailable || _shutdown || !VendorAllows();
			}
		}
	}

	internal static Process? TestCurrentProcess
	{
		get
		{
			lock (Gate)
			{
				return _proc;
			}
		}
	}

	public static void NoteNvidiaPresent()
	{
		lock (Gate)
		{
			_nvidiaHint = true;
		}
	}

	private static bool VendorAllows()
	{
		if (!TestIgnoreVendor && !_nvidiaHint)
		{
			return GpuInfo.HasNvidia;
		}
		return true;
	}

	public static NvmlSample? WaitForSample(int timeoutMs)
	{
		long num = Environment.TickCount64 + timeoutMs;
		while (true)
		{
			NvmlSample current = Current;
			if ((object)current != null)
			{
				return current;
			}
			lock (Gate)
			{
				if (_unavailable || _shutdown)
				{
					return null;
				}
			}
			if (Environment.TickCount64 >= num)
			{
				break;
			}
			Thread.Sleep(50);
		}
		return null;
	}

	public static void EnsureStarted()
	{
		if (Volatile.Read(ref _proc) != null)
		{
			return;
		}
		lock (Gate)
		{
			if (_proc == null && !_shutdown && VendorAllows() && Environment.TickCount64 >= _nextStartAtMs)
			{
				StartLocked();
			}
		}
	}

	private static void StartLocked()
	{
		string processPath = Environment.ProcessPath;
		if (string.IsNullOrEmpty(processPath))
		{
			_shutdown = true;
			return;
		}
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(processPath)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
			};
			processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.UR());
			string[] array = TestHostArgs ?? Array.Empty<string>();
			foreach (string item in array)
			{
				processStartInfo.ArgumentList.Add(item);
			}
			Process p = Process.Start(processStartInfo);
			if (p == null)
			{
				ScheduleRetryLocked(3000);
				return;
			}
			WorkerRunner.JoinWorkerJob(p);
			_proc = p;
			Starts++;
			LastPid = p.Id;
			long startedMs = Environment.TickCount64;
			ErrTail errTail = new ErrTail();
			p.ErrorDataReceived += delegate(object _, DataReceivedEventArgs e)
			{
				errTail.Add(e.Data);
			};
			p.BeginErrorReadLine();
			Thread thread = new Thread((ThreadStart)delegate
			{
				ReadLoop(p, startedMs, errTail);
			});
			thread.IsBackground = true;
			thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcR();
			thread.Start();
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(89, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecr());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcS());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			ScheduleRetryLocked(600000);
		}
	}

	private static void ReadLoop(Process p, long startedMs, ErrTail errTail)
	{
		int id = p.Id;
		bool flag = false;
		string hello = null;
		string reason = null;
		try
		{
			while (true)
			{
				string text = p.StandardOutput.ReadLine();
				if (text == null)
				{
					break;
				}
				if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecs(), StringComparison.Ordinal))
				{
					NvmlSample nvmlSample = NvmlSample.Parse(text);
					if ((object)nvmlSample == null)
					{
						continue;
					}
					_last = new Stamped(nvmlSample, Environment.TickCount64);
					if (!flag)
					{
						flag = true;
						lock (Gate)
						{
							_everWorked = true;
							_notReady = 0;
						}
					}
				}
				else if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcT(), StringComparison.Ordinal))
				{
					string text2 = text;
					hello = text2.Substring(2, text2.Length - 2).Replace('\t', ' ');
				}
				else if (text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ect(), StringComparison.Ordinal))
				{
					string text3 = text;
					reason = text3.Substring(2, text3.Length - 2).Replace('\t', ' ');
				}
			}
		}
		catch
		{
		}
		int? code = null;
		try
		{
			if (p.WaitForExit(3000))
			{
				p.WaitForExit();
				code = p.ExitCode;
			}
		}
		catch
		{
		}
		try
		{
			p.Dispose();
		}
		catch
		{
		}
		OnExit(p, id, code, Environment.TickCount64 - startedMs, hello, reason, errTail.Text);
	}

	private static void OnExit(Process p, int pid, int? code, long livedMs, string? hello, string? reason, string errTail)
	{
		lock (Gate)
		{
			if (_proc != p)
			{
				return;
			}
			_proc = null;
			LastExitCode = code;
			if (_shutdown)
			{
				return;
			}
			string text = ((livedMs >= 60000) ? FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecu(), (double)livedMs / 60000.0)) : FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcU(), (double)livedMs / 1000.0)));
			if (code.GetValueOrDefault() == 2)
			{
				int num = (_everWorked ? BackoffMs(++_notReady) : 600000);
				_unavailable = !_everWorked;
				ScheduleRetryLocked(num);
				if (hello != _lastUnavailableWhy)
				{
					_lastUnavailableWhy = hello;
					string message;
					if (!_everWorked)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcV());
						defaultInterpolatedStringHandler.AppendFormatted(hello ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecv());
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcW());
						defaultInterpolatedStringHandler.AppendFormatted(10);
						defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bu());
						message = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(52, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecw());
						defaultInterpolatedStringHandler2.AppendFormatted(hello ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecv());
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcX());
						defaultInterpolatedStringHandler2.AppendFormatted(num / 1000);
						defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
						message = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					LogService.Info(message);
				}
			}
			else
			{
				_unavailable = false;
				_lastUnavailableWhy = null;
				if (code.GetValueOrDefault() == 3)
				{
					ScheduleRetryLocked(3000);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(90, 4);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecx());
					defaultInterpolatedStringHandler3.AppendFormatted(pid);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcY());
					defaultInterpolatedStringHandler3.AppendFormatted(text);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecy());
					defaultInterpolatedStringHandler3.AppendFormatted(reason ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oj());
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcZ());
					defaultInterpolatedStringHandler3.AppendFormatted(3);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
					LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
				}
				else
				{
					_quickDeaths = ((livedMs < 30000) ? (_quickDeaths + 1) : ((livedMs < 300000) ? _quickDeaths : 0));
					int delayMs = BackoffMs(_quickDeaths);
					ScheduleRetryLocked(delayMs);
					LogService.Warn(DeathLine(pid, text, code, errTail, delayMs));
				}
			}
		}
	}

	internal static string DeathLine(int pid, string lived, int? code, string errTail, int delayMs)
	{
		string text;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (code.HasValue)
		{
			int valueOrDefault = code.GetValueOrDefault();
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dY());
			defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CS());
			text = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();
		}
		string value = text;
		string text2 = errTail.Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ecz(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cgx(), StringComparison.OrdinalIgnoreCase).Replace(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDa(), StringComparison.OrdinalIgnoreCase);
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDB());
		defaultInterpolatedStringHandler.AppendFormatted(pid);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EcY());
		defaultInterpolatedStringHandler.AppendFormatted(lived);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDb());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		string text3 = defaultInterpolatedStringHandler.ToStringAndClear();
		string text4 = ((text2.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CzO() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cY()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(128, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDC());
		defaultInterpolatedStringHandler.AppendFormatted(delayMs / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
		return text3 + text4 + defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static int BackoffMs(int quickDeaths)
	{
		if (quickDeaths > 1)
		{
			return quickDeaths switch
			{
				2 => 10000, 
				3 => 30000, 
				4 => 60000, 
				_ => 300000, 
			};
		}
		return 3000;
	}

	private static void ScheduleRetryLocked(int delayMs)
	{
		_nextStartAtMs = Environment.TickCount64 + (TestDelay?.Invoke(delayMs) ?? delayMs);
	}

	public static void Shutdown()
	{
		Process proc;
		lock (Gate)
		{
			_shutdown = true;
			proc = _proc;
			_proc = null;
		}
		if (proc == null)
		{
			return;
		}
		try
		{
			proc.StandardInput.Close();
		}
		catch
		{
		}
		try
		{
			if (!proc.WaitForExit(300))
			{
				proc.Kill();
			}
		}
		catch
		{
		}
	}

	internal static void TestReset()
	{
		Shutdown();
		lock (Gate)
		{
			_shutdown = false;
			_nextStartAtMs = 0L;
			_quickDeaths = 0;
			_unavailable = false;
			_everWorked = false;
			_notReady = 0;
			_lastUnavailableWhy = null;
			_last = null;
			Starts = 0;
			LastExitCode = null;
			LastPid = null;
		}
	}
}
