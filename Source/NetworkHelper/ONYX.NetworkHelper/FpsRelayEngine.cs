using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal sealed class FpsRelayEngine : IDisposable
{
	private static readonly Lazy<FpsRelayEngine> _lazy = new Lazy<FpsRelayEngine>(() => new FpsRelayEngine(), LazyThreadSafetyMode.ExecutionAndPublication);

	private readonly FpsRelayEngine? _owner;

	private readonly FpsRelayEngine? _runtime;

	private bool _runtimeSelected;

	private long _runtimeLastRowTicks;

	private readonly FpsRelaySourceSelection _sourceSelection = new FpsRelaySourceSelection();

	private long _lastSourceEvidenceAt = -1L;

	private bool _disposed;

	private int _runtimeKindColumn = -1;

	private int _runtimeFrameColumn = -1;

	private int _runtimeFieldCount;

	private const long FlushEveryMs = 100L;

	private const int WatchPeriodMs = 30000;

	private readonly object _gate = new object();

	private Process? _proc;

	private Timer? _watch;

	private long _lastStartTicks;

	private int _startFailures;

	private readonly object _sink = new object();

	private StreamWriter? _writer;

	private volatile string _target = "";

	private string _header = "";

	private bool _headerWritten;

	private long _relayed;

	private long _seen;

	private int _argLevel;

	private volatile bool _degrading;

	private string _lastWarn = "";

	private long _warnCount;

	private int? _lastExitCode;

	private string _lastError = "";

	private bool _etwDenied;

	private bool _lastErrorDenial;

	private readonly ProcessResourceSample _resources = new ProcessResourceSample();

	private long _lastPerfTick;

	private long _runtimeLastFlushTicks;

	internal static string OutputFile { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "fps_stream.csv");

	public static FpsRelayEngine Shared => _lazy.Value;

	private string SessionName => StoreEdition.RuntimeName((_owner == null) ? "OnyxFps" : "OnyxFpsRuntime");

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

	internal FpsRelayEngine(FpsRelayEngine? owner = null)
	{
		_owner = owner;
		if (owner == null)
		{
			_runtime = new FpsRelayEngine(this);
		}
	}

	public void EnsureAlwaysOn()
	{
		_runtime?.EnsureAlwaysOn();
		lock (_gate)
		{
			if (_disposed)
			{
				return;
			}
			if (_watch == null)
			{
				_watch = new Timer((object? _) =>
				{
					WatchTick();
				}, null, 30000, 30000);
			}
			if (!EnsureProcessLocked(out string error))
			{
				HelperLog.Warn("fps: always-on session could not start yet (" + error + ") — will retry");
			}
		}
	}

	private void WatchTick()
	{
		try
		{
			lock (_gate)
			{
				if (!_disposed)
				{
					EnsureProcessLocked(out string _);
					Process proc = _proc;
					if (proc != null && !proc.HasExited && Environment.TickCount64 - _lastPerfTick >= 60000)
					{
						_lastPerfTick = Environment.TickCount64;
						HelperLog.Info(_resources.Read(proc, "presentmon"));
					}
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("fps: watchdog tick failed", ex);
		}
	}

	public (bool alive, long lines, string fail) Status()
	{
		lock (_gate)
		{
			Process proc = _proc;
			bool flag;
			try
			{
				flag = proc != null && !proc.HasExited;
			}
			catch
			{
				flag = false;
			}
			string text = "";
			if (!flag)
			{
				int? lastExitCode = _lastExitCode;
				if (lastExitCode.HasValue)
				{
					int valueOrDefault = lastExitCode.GetValueOrDefault();
					text = ((Math.Abs(valueOrDefault) > 9999) ? $"exit={valueOrDefault} (0x{valueOrDefault:X8})" : $"exit={valueOrDefault}");
				}
				if (_etwDenied)
				{
					text = text + ((text.Length > 0) ? "; " : "") + "etw_denied";
				}
				if (_lastError.Length > 0)
				{
					text = text + ((text.Length > 0) ? "; " : "") + "stderr: " + _lastError;
				}
				if (_startFailures > 0)
				{
					text = text + ((text.Length > 0) ? "; " : "") + $"always-on restart failed ×{_startFailures}";
				}
			}
			if (_warnCount > 0)
			{
				text = text + ((text.Length > 0) ? "; " : "") + $"presentmon warned ×{_warnCount}: {_lastWarn}";
			}
			if (_argLevel > 0)
			{
				text = text + ((text.Length > 0) ? "; " : "") + $"arg level={_argLevel}";
			}
			if (_runtime != null && Volatile.Read(in _runtimeSelected))
			{
				(bool, long, string) tuple = _runtime.Status();
				(flag, _, _) = tuple;
				if (tuple.Item3.Length > 0)
				{
					text = text + "; runtime: " + tuple.Item3;
				}
			}
			return (alive: flag, lines: Interlocked.Read(in _relayed), fail: text);
		}
	}

	private static bool IsValidExeName(string? n)
	{
		if (string.IsNullOrWhiteSpace(n) || n.Length > 100)
		{
			return false;
		}
		if (!n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		foreach (char c in n)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2;
				switch (c)
				{
				case ' ':
				case '-':
				case '.':
				case '_':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private static string? DiscoverPresentMon()
	{
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "tools"));
			string text = Path.Combine(fullPath, "PresentMon.exe");
			if (File.Exists(text))
			{
				return text;
			}
			if (Directory.Exists(fullPath))
			{
				string[] files = Directory.GetFiles(fullPath, "PresentMon*.exe");
				if (files.Length != 0)
				{
					return files[0];
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public bool Start(string? exeName, out string error)
	{
		error = string.Empty;
		if (!IsValidExeName(exeName))
		{
			error = "bad_exe_name";
			return false;
		}
		_runtime?.EnsureAlwaysOn();
		lock (_gate)
		{
			if (!EnsureProcessLocked(out error))
			{
				return false;
			}
			SetTarget(exeName);
			HelperLog.Info($"fps: target set to '{exeName}' (always-on session, level={_argLevel}) → {OutputFile}");
			return true;
		}
	}

	public void Stop()
	{
		lock (_sink)
		{
			if (_target.Length == 0 && _writer == null)
			{
				return;
			}
			_target = "";
			try
			{
				_writer?.Flush();
			}
			catch
			{
			}
			try
			{
				_writer?.Dispose();
			}
			catch
			{
			}
			_writer = null;
			_headerWritten = false;
			_runtimeSelected = false;
			_sourceSelection.Reset();
		}
		long value = Interlocked.Read(in _relayed);
		long value2 = Interlocked.Read(in _seen);
		HelperLog.Info($"fps: target cleared (relayed {value} rows of {value2} seen; ETW session stays open)");
	}

	private void SetTarget(string exeName)
	{
		lock (_sink)
		{
			try
			{
				_writer?.Dispose();
			}
			catch
			{
			}
			_writer = null;
			_headerWritten = false;
			_runtimeSelected = false;
			_runtimeLastRowTicks = 0L;
			_sourceSelection.Reset();
			_lastSourceEvidenceAt = -1L;
			Interlocked.Exchange(ref _relayed, 0L);
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(OutputFile));
				FileStream stream = new FileStream(OutputFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
				_writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 65536)
				{
					AutoFlush = false
				};
				if (_header.Length > 0)
				{
					_writer.WriteLine(_header);
					_writer.Flush();
					_headerWritten = true;
				}
			}
			catch (Exception ex)
			{
				HelperLog.Error("fps: could not open the relay file", ex);
			}
			_target = exeName;
		}
	}

	private static long RetryDelayMs(int failures)
	{
		return Math.Min(5000 * (1L << Math.Min(failures, 6)), 300000L);
	}

	private bool EnsureProcessLocked(out string error)
	{
		error = string.Empty;
		if (_disposed)
		{
			error = "disposed";
			return false;
		}
		Process proc = _proc;
		try
		{
			if (proc != null && !proc.HasExited)
			{
				return true;
			}
		}
		catch
		{
		}
		long tickCount = Environment.TickCount64;
		if (_lastStartTicks != 0L && tickCount - _lastStartTicks < RetryDelayMs(_startFailures))
		{
			error = ((_lastError.Length > 0) ? _lastError : "presentmon_down");
			if (_etwDenied)
			{
				error = "etw_denied; " + error;
			}
			return false;
		}
		_lastStartTicks = tickCount;
		if (StartProcessLocked(_argLevel, out error))
		{
			_startFailures = 0;
			return true;
		}
		if (_startFailures < 8)
		{
			_startFailures++;
		}
		return false;
	}

	private bool StartProcessLocked(int level, out string error)
	{
		error = string.Empty;
		KillProcessLocked();
		string text = DiscoverPresentMon();
		if (text == null)
		{
			error = "presentmon_missing";
			return false;
		}
		try
		{
			_lastExitCode = null;
			_lastError = "";
			_lastErrorDenial = false;
			_etwDenied = false;
			_lastWarn = "";
			_warnCount = 0L;
			Interlocked.Exchange(ref _seen, 0L);
			ProcessStartInfo processStartInfo = new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			};
			processStartInfo.ArgumentList.Add("--output_stdout");
			processStartInfo.ArgumentList.Add("--session_name");
			processStartInfo.ArgumentList.Add(SessionName);
			processStartInfo.ArgumentList.Add("--stop_existing_session");
			processStartInfo.ArgumentList.Add("--set_circular_buffer_size");
			processStartInfo.ArgumentList.Add("8192");
			if (_owner != null)
			{
				processStartInfo.ArgumentList.Add("--no_track_display");
			}
			if (level == 0)
			{
				processStartInfo.ArgumentList.Add("--no_track_input");
				processStartInfo.ArgumentList.Add("--no_track_gpu");
			}
			Process process = Process.Start(processStartInfo);
			if (process == null)
			{
				error = "start_failed";
				return false;
			}
			_proc = process;
			try
			{
				using FileStream source = File.OpenRead(processStartInfo.FileName);
				string value = Convert.ToHexString(SHA256.HashData(source));
				HelperLog.Info($"fps: binary pid={process.Id} sha256={value} expected_release=2.6.0 mode=standalone-console");
			}
			catch (Exception ex)
			{
				HelperLog.Warn("fps: binary fingerprint unavailable: " + ex.Message);
			}
			_header = "";
			string target = _target;
			if (target.Length > 0)
			{
				SetTarget(target);
			}
			StartRelayTask(process, level);
			StartStderrTask(process, level);
			HelperLog.Info($"fps: always-on presentmon started level={level} args=[{string.Join(' ', processStartInfo.ArgumentList)}]");
			return true;
		}
		catch (Exception ex2)
		{
			error = ex2.GetType().Name;
			HelperLog.Error("fps: presentmon start failed", ex2);
			return false;
		}
	}

	private static bool FirstFieldEquals(string line, string value)
	{
		int num = line.IndexOf(',');
		int num2 = ((num < 0) ? line.Length : num);
		if (num2 == value.Length)
		{
			return string.Compare(line, 0, value, 0, num2, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	private void StartRelayTask(Process p, int level)
	{
		Task.Run(async () =>
		{
			try
			{
				using StreamReader rd = new StreamReader(p.StandardOutput.BaseStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true, 65536);
				int pending = 0;
				long lastFlush = Environment.TickCount64;
				string text;
				while ((text = await rd.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false)) != null)
				{
					Interlocked.Increment(ref _seen);
					if (FirstFieldEquals(text, "Application"))
					{
						if (!TakeHeader(p, text, level))
						{
							return;
						}
					}
					else if (_owner != null)
					{
						_owner.TakeRuntimeRow(this, p, text);
					}
					else
					{
						string target = _target;
						bool flag = target.Length > 0 && FirstFieldEquals(text, target);
						long tickCount = Environment.TickCount64;
						if (flag || (pending != 0 && tickCount - lastFlush >= 100))
						{
							lock (_sink)
							{
								StreamWriter writer;
								if (_proc == p)
								{
									flag = flag && FirstFieldEquals(text, _target);
									if (flag && _sourceSelection.NeedsDisplayEvidence)
									{
										_sourceSelection.Observe(runtime: false, text.Split(','), tickCount);
									}
									if (flag && _runtimeSelected)
									{
										if (_sourceSelection.PreferDisplay(tickCount))
										{
											_runtimeSelected = false;
											_headerWritten = false;
											HelperLog.Info("fps: source=display reason=unique-displayed-output-with-multiple-runtime-chains");
										}
										else if (tickCount - _runtimeLastRowTicks <= 3000)
										{
											flag = false;
										}
										else
										{
											_runtimeSelected = false;
											_headerWritten = false;
											HelperLog.Warn("fps: runtime source stalled; reverting to display trace");
										}
									}
									writer = _writer;
									if (writer == null)
									{
										pending = 0;
									}
									else
									{
										if (!flag)
										{
											goto IL_030b;
										}
										if (_headerWritten)
										{
											goto IL_0283;
										}
										if (_header.Length != 0)
										{
											writer.WriteLine(_header);
											_headerWritten = true;
											goto IL_0283;
										}
									}
								}
								goto end_IL_0125;
								IL_0283:
								writer.WriteLine(text);
								pending++;
								if (Interlocked.Increment(ref _relayed) == 1)
								{
									HelperLog.Info($"fps: first csv row for '{target}' relayed (enc={rd.CurrentEncoding.WebName})");
								}
								goto IL_030b;
								IL_030b:
								if (pending >= 256 || tickCount - lastFlush >= 100)
								{
									try
									{
										writer.Flush();
									}
									catch
									{
										break;
									}
									pending = 0;
									lastFlush = tickCount;
								}
								end_IL_0125:;
							}
						}
					}
				}
				lock (_sink)
				{
					try
					{
						_writer?.Flush();
					}
					catch
					{
					}
				}
				int? lastExitCode = null;
				try
				{
					if (p.HasExited)
					{
						lastExitCode = p.ExitCode;
					}
				}
				catch
				{
				}
				lock (_gate)
				{
					if (_proc == p)
					{
						_lastExitCode = lastExitCode;
					}
				}
				object obj4;
				if (lastExitCode.HasValue)
				{
					int valueOrDefault = lastExitCode.GetValueOrDefault();
					obj4 = ((Math.Abs(valueOrDefault) > 9999) ? $"{valueOrDefault} (0x{valueOrDefault:X8})" : valueOrDefault.ToString());
				}
				else
				{
					obj4 = "?";
				}
				string text2 = (string)obj4;
				long num = Interlocked.Read(in _seen);
				if (num == 0L)
				{
					HelperLog.Warn("fps: presentmon produced no stdout at all (exit=" + text2 + ")");
				}
				else
				{
					HelperLog.Info($"fps: presentmon stdout closed after {num} rows seen / {Interlocked.Read(in _relayed)} relayed (exit={text2})");
				}
			}
			catch
			{
			}
			finally
			{
				if (_owner != null)
				{
					_owner.RuntimeStopped(this, p);
				}
			}
		});
	}

	private void TakeRuntimeRow(FpsRelayEngine source, Process process, string line)
	{
		if (Environment.TickCount64 - _runtimeLastFlushTicks >= 100)
		{
			lock (_sink)
			{
				if (source._proc == process && _runtimeSelected && _writer != null)
				{
					_writer.Flush();
					_runtimeLastFlushTicks = Environment.TickCount64;
				}
			}
		}
		string target = _target;
		if (target.Length == 0 || !FirstFieldEquals(line, target))
		{
			return;
		}
		string[] array = line.Split(',');
		int runtimeKindColumn = source._runtimeKindColumn;
		int runtimeFrameColumn = source._runtimeFrameColumn;
		bool flag = runtimeKindColumn < 0 || runtimeFrameColumn < 0 || array.Length != source._runtimeFieldCount;
		if (!flag)
		{
			string text = array[runtimeKindColumn].Trim();
			bool flag2 = ((text == "DXGI" || text == "D3D9") ? true : false);
			flag = !flag2;
		}
		if (flag || !double.TryParse(array[runtimeFrameColumn], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result) || result <= 0.0 || result > 60000.0)
		{
			return;
		}
		lock (_sink)
		{
			if (_runtime != source || source._proc != process || _writer == null || _target != target)
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			_sourceSelection.Observe(runtime: true, array, tickCount);
			if (_sourceSelection.RuntimeAmbiguous && (_lastSourceEvidenceAt < 0 || tickCount - _lastSourceEvidenceAt >= 30000))
			{
				_lastSourceEvidenceAt = tickCount;
				HelperLog.Info("fps: source evidence runtime=multiple-active-chains display=" + _sourceSelection.DisplayReason + "; no frame-rate ranking is used");
			}
			if (_sourceSelection.PreferDisplay(tickCount))
			{
				if (_runtimeSelected)
				{
					_runtimeSelected = false;
					_headerWritten = false;
					HelperLog.Info("fps: source=display reason=unique-displayed-output-with-multiple-runtime-chains");
				}
				return;
			}
			if (!_runtimeSelected)
			{
				_writer.WriteLine(source._header);
				_runtimeSelected = true;
				_headerWritten = true;
				HelperLog.Info("fps: source=runtime target=" + target + "; display fallback retained for Other runtimes");
			}
			_writer.WriteLine(line);
			Interlocked.Increment(ref _relayed);
			_runtimeLastRowTicks = tickCount;
			if (tickCount - _runtimeLastFlushTicks >= 100)
			{
				_writer.Flush();
				_runtimeLastFlushTicks = tickCount;
			}
		}
	}

	private void RuntimeStopped(FpsRelayEngine source, Process process)
	{
		lock (_sink)
		{
			if (_runtime != source || source._proc != process)
			{
				return;
			}
			_sourceSelection.Header(runtime: true, source._header);
			if (_runtimeSelected)
			{
				_runtimeSelected = false;
				_headerWritten = false;
				try
				{
					_writer?.Flush();
				}
				catch
				{
				}
				HelperLog.Warn("fps: runtime source closed; reverting to display trace");
			}
		}
	}

	private bool TakeHeader(Process p, string line, int level)
	{
		string text = line.ToLowerInvariant();
		if (level == 0 && !text.Contains("msbetweenpresents") && !text.Contains("frametime"))
		{
			HelperLog.Warn("fps: header has no frame-time column with the lean flags — falling back to the proven argument set. header: " + line.Substring(0, Math.Min(200, line.Length)));
			Degrade("no frame-time column in header");
			return false;
		}
		lock (_sink)
		{
			if (_proc != p)
			{
				return true;
			}
			_header = line;
			if (_owner == null)
			{
				_sourceSelection.Header(runtime: false, line);
			}
			string[] array = line.Split(',');
			_runtimeKindColumn = Array.FindIndex(array, (string c) => c.Trim().Equals("PresentRuntime", StringComparison.OrdinalIgnoreCase));
			_runtimeFrameColumn = Array.FindIndex(array, (string c) => c.Trim().Equals("MsBetweenPresents", StringComparison.OrdinalIgnoreCase));
			_runtimeFieldCount = array.Length;
			StreamWriter writer = _writer;
			if (writer != null && !_headerWritten && !_runtimeSelected)
			{
				try
				{
					writer.WriteLine(line);
					writer.Flush();
					_headerWritten = true;
				}
				catch
				{
				}
			}
		}
		HelperLog.Info("fps: csv header captured (" + line.Substring(0, Math.Min(160, line.Length)) + ")");
		if (_owner != null)
		{
			_owner.RuntimeHeader(this, p, line);
		}
		return true;
	}

	private void RuntimeHeader(FpsRelayEngine source, Process process, string header)
	{
		lock (_sink)
		{
			if (_runtime != source || source._proc != process)
			{
				return;
			}
			_sourceSelection.Header(runtime: true, header);
			if (_runtimeSelected)
			{
				_runtimeSelected = false;
				_headerWritten = false;
				try
				{
					_writer?.Flush();
				}
				catch
				{
				}
				HelperLog.Info("fps: runtime source restarted; awaiting its new clock boundary");
			}
		}
	}

	private void StartStderrTask(Process p, int level)
	{
		Task.Run(async () =>
		{
			try
			{
				using StreamReader er = new StreamReader(p.StandardError.BaseStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true);
				int kept = 0;
				string text;
				while ((text = await er.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false)) != null)
				{
					text = text.Trim();
					if (text.Length != 0)
					{
						string text2 = text.ToLowerInvariant();
						if (level == 0 && text2.Contains("unrecognized option"))
						{
							HelperLog.Warn("fps: presentmon rejected a flag — " + text);
							Degrade("unrecognized option: " + text);
							return;
						}
						if (text2.Contains("overflow") || text2.Contains("were lost") || text2.Contains("dropped") || text2.Contains("circular buffer"))
						{
							lock (_gate)
							{
								if (_proc == p)
								{
									_lastWarn = text;
									_warnCount++;
								}
							}
							HelperLog.Warn("fps: presentmon LOSS warning: " + text);
						}
						else
						{
							if (kept < 10)
							{
								kept++;
								HelperLog.Warn("fps: presentmon stderr: " + text.Substring(0, Math.Min(300, text.Length)));
							}
							bool flag = EtwDenial.Matches(text);
							lock (_gate)
							{
								if (_proc == p)
								{
									if (flag)
									{
										_etwDenied = true;
									}
									if (_lastError.Length == 0 || (flag && !_lastErrorDenial))
									{
										_lastError = text.Substring(0, Math.Min(300, text.Length));
										_lastErrorDenial = flag;
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
		});
	}

	private void Degrade(string why)
	{
		lock (_gate)
		{
			if (_disposed || _argLevel >= 1 || _degrading)
			{
				return;
			}
			_degrading = true;
			_argLevel = 1;
		}
		HelperLog.Warn("fps: dropping to argument level 1 — " + why);
		try
		{
			lock (_gate)
			{
				_lastStartTicks = 0L;
				_startFailures = 0;
				if (!StartProcessLocked(1, out string error))
				{
					HelperLog.Warn("fps: restart after degrade failed: " + error);
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("fps: degrade restart failed", ex);
		}
		finally
		{
			_degrading = false;
		}
	}

	private void KillProcessLocked()
	{
		Process proc = _proc;
		_proc = null;
		if (proc == null)
		{
			return;
		}
		try
		{
			if (!proc.HasExited)
			{
				proc.Kill(entireProcessTree: true);
			}
		}
		catch
		{
		}
		try
		{
			proc.Dispose();
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		lock (_gate)
		{
			_disposed = true;
		}
		_runtime?.Dispose();
		try
		{
			_watch?.Dispose();
		}
		catch
		{
		}
		_watch = null;
		Stop();
		lock (_gate)
		{
			KillProcessLocked();
		}
		HelperLog.Info("fps: always-on presentmon stopped (service shutdown)");
		try
		{
			string text = DiscoverPresentMon();
			if (text == null)
			{
				return;
			}
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				ArgumentList = { "--session_name", SessionName, "--terminate_existing_session" }
			});
			if (process != null && !process.WaitForExit(1500))
			{
				try
				{
					process.Kill(entireProcessTree: true);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
