using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App;
using ONYX.App.Services;

namespace ONYX.NetworkHelper;

internal static class PingTunnelEngine
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct StartupInfo
	{
		public int Size;

		public string? Reserved;

		public string? Desktop;

		public string? Title;

		public uint X;

		public uint Y;

		public uint XSize;

		public uint YSize;

		public uint XCountChars;

		public uint YCountChars;

		public uint FillAttribute;

		public uint Flags;

		public ushort ShowWindow;

		public ushort ReservedSize;

		public nint ReservedPointer;

		public nint StdInput;

		public nint StdOutput;

		public nint StdError;
	}

	private struct ProcessInfo
	{
		public nint Process;

		public nint Thread;

		public uint ProcessId;

		public uint ThreadId;
	}

	private struct BasicLimits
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

	private struct IoCounters
	{
		public ulong ReadOperationCount;

		public ulong WriteOperationCount;

		public ulong OtherOperationCount;

		public ulong ReadTransferCount;

		public ulong WriteTransferCount;

		public ulong OtherTransferCount;
	}

	private struct JobLimits
	{
		public BasicLimits BasicLimitInformation;

		public IoCounters IoInfo;

		public nuint ProcessMemoryLimit;

		public nuint JobMemoryLimit;

		public nuint PeakProcessMemoryUsed;

		public nuint PeakJobMemoryUsed;
	}

	private static readonly object Gate = new object();

	private static string _owner = "";

	private static string _phase = "off";

	private static string _error = "";

	private static string _trace = "legacy";

	private static string? _adapterId;

	private static long _connectedAt;

	private static long _deadline;

	private static long _lastSeen;

	private static long _expires;

	private static Process? _process;

	private static EventWaitHandle? _exit;

	private static CancellationTokenSource? _runCancellation;

	private static readonly PingTunnelStartGuard Starts = new PingTunnelStartGuard();

	private static bool _stop;

	private static string Runtime => Path.Combine(AppContext.BaseDirectory, "PingRuntime", "openvpn.exe");

	internal static bool IsIdleForSelectedStart
	{
		get
		{
			lock (Gate)
			{
				return _phase == "off" && _process == null && _runCancellation == null;
			}
		}
	}

	public static HelperResponse Handle(string op, string? arg)
	{
		return HandleWithRuntimeInspection(op, arg, RuntimeSafe);
	}

	internal static HelperResponse HandleWithRuntimeInspection(string op, string? arg, Func<bool> inspectRuntime, Func<bool>? inspectRetiredGame = null)
	{
		if (InstallationIdentity.Current.Edition != "iran")
		{
			return Fail(op, "region_unavailable");
		}
		PingTunnelStartGuard.Attempt attempt = null;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(arg ?? "{}");
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.TryGetProperty("routing", out var value) && value.ValueKind != JsonValueKind.Null && (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty("mode", out var value2) || value2.ValueKind != JsonValueKind.String || value2.GetString() != "all"))
			{
				return Fail(op, "selected_routing_requires_native_handler");
			}
			string text = rootElement.GetProperty("owner").GetString() ?? "";
			if (!Guid.TryParseExact(text, "D", out var _))
			{
				return Fail(op, "invalid_owner");
			}
			bool flag = ((op == "ping_reduce_probe" || op == "ping_reduce_start") ? true : false);
			if (flag && !(inspectRetiredGame ?? new Func<bool>(RetiredGameInactive))())
			{
				return Fail(op, "retired_game_tunnel_active");
			}
			if (op == "ping_reduce_start")
			{
				lock (Gate)
				{
					if (_phase != "off")
					{
						if (text != _owner)
						{
							return Fail(op, "tunnel_in_use");
						}
						return _stop ? Fail(op, "start_cancelled") : Snapshot(op);
					}
					attempt = Starts.Begin(text);
				}
				if (attempt == null)
				{
					return Fail(op, "start_cancelled");
				}
			}
			flag = ((op == "ping_reduce_probe" || op == "ping_reduce_start") ? true : false);
			bool flag2 = flag && inspectRuntime();
			lock (Gate)
			{
				if (op == "ping_reduce_probe")
				{
					return new HelperResponse
					{
						Ok = true,
						Op = op,
						Supported = flag2,
						PingTunnelState = "off",
						PingTunnelInterfaceId = _adapterId
					};
				}
				if (op == "ping_reduce_stop")
				{
					Starts.Stop(text);
				}
				if (_phase != "off" && text != _owner)
				{
					return Fail(op, "tunnel_in_use");
				}
				switch (op)
				{
				case "ping_reduce_stop":
					if (_phase != "off")
					{
						PingDiagnosticLog.Write(helper: true, _trace, "stop_requested", new Dictionary<string, long> { ["phase"] = PingDiagnosticLog.Phase(_phase) });
					}
					_stop = true;
					_runCancellation?.Cancel();
					_exit?.Set();
					if (_phase != "off")
					{
						_phase = "disconnecting";
					}
					return Snapshot(op);
				case "ping_reduce_start":
				{
					if (!Starts.Current(attempt))
					{
						return Fail(op, "start_cancelled");
					}
					if (_phase != "off")
					{
						return Snapshot(op);
					}
					if (!flag2)
					{
						return Fail(op, "runtime_unavailable");
					}
					string host = rootElement.GetProperty("host").GetString() ?? "";
					int @int = rootElement.GetProperty("port").GetInt32();
					string profile = PingTunnelProfile.Canonical(rootElement.GetProperty("profile").GetString() ?? "", host, @int);
					string trace = ((rootElement.TryGetProperty("trace", out var value3) && value3.ValueKind == JsonValueKind.String) ? value3.GetString() : "legacy");
					if (trace != "legacy" && !Regex.IsMatch(trace, "\\A[a-f0-9]{16}\\z"))
					{
						return Fail(op, "invalid_trace");
					}
					_expires = 0L;
					SetDeadline(rootElement.GetProperty("expires").GetInt64());
					_owner = text;
					_trace = trace;
					_phase = "connecting";
					_error = "";
					_connectedAt = 0L;
					_stop = false;
					_lastSeen = Environment.TickCount64;
					CancellationTokenSource cancellation = (_runCancellation = new CancellationTokenSource());
					Task.Run(() => RunAsync(profile, trace, cancellation));
					return Snapshot(op);
				}
				case "ping_reduce_status":
					if (_phase != "off")
					{
						SetDeadline(rootElement.GetProperty("expires").GetInt64());
						_lastSeen = Environment.TickCount64;
					}
					return Snapshot(op);
				default:
					return Fail(op, "unknown_op");
				}
			}
		}
		catch
		{
			return Fail(op, "invalid_tunnel_request");
		}
		finally
		{
			if (attempt != null)
			{
				lock (Gate)
				{
					Starts.End(attempt);
				}
			}
		}
	}

	private static void SetDeadline(long expires)
	{
		long num = expires - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if ((num < 1 || num > 150) ? true : false)
		{
			throw new FormatException();
		}
		if (expires != _expires)
		{
			_deadline = Environment.TickCount64 + num * 1000;
			_expires = expires;
		}
	}

	private static HelperResponse Snapshot(string op)
	{
		return new HelperResponse
		{
			Ok = true,
			Op = op,
			PingTunnelState = _phase,
			PingTunnelConnectedAt = _connectedAt,
			Error = ((_error.Length == 0) ? null : _error),
			PingTunnelInterfaceId = _adapterId
		};
	}

	private static HelperResponse Fail(string op, string error)
	{
		return new HelperResponse
		{
			Ok = false,
			Op = op,
			Error = error
		};
	}

	internal static bool IsRetiredGameProfile(string name)
	{
		if (name.StartsWith("ONYX ", StringComparison.Ordinal))
		{
			int length = "ONYX ".Length;
			Guid result;
			return Guid.TryParseExact(name.Substring(length, name.Length - length), "D", out result);
		}
		return false;
	}

	private static bool RetiredGameInactive()
	{
		try
		{
			string[] array = new string[3] { "ONYX.PingCarrier", "ONYX.VpnManagementHost", "ONYX.VpnNativeHost" };
			for (int i = 0; i < array.Length; i++)
			{
				Process[] processesByName = Process.GetProcessesByName(array[i]);
				try
				{
					if (processesByName.Length != 0)
					{
						return false;
					}
				}
				finally
				{
					Process[] array2 = processesByName;
					for (int j = 0; j < array2.Length; j++)
					{
						array2[j].Dispose();
					}
				}
			}
			return !NetworkInterface.GetAllNetworkInterfaces().Any((NetworkInterface adapter) => adapter.OperationalStatus == OperationalStatus.Up && IsRetiredGameProfile(adapter.Name));
		}
		catch
		{
			return false;
		}
	}

	private static bool RuntimeSafe()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Runtime);
			if (!File.Exists(Runtime) || !PingRuntimeManifest.Verify(directoryName))
			{
				return false;
			}
			for (DirectoryInfo directoryInfo = new DirectoryInfo(directoryName); directoryInfo != null; directoryInfo = directoryInfo.Parent)
			{
				if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0)
				{
					return false;
				}
			}
			if ((File.GetAttributes(Runtime) & FileAttributes.ReparsePoint) != 0)
			{
				return false;
			}
			List<string> reasons;
			return !InstallSecurity.IsBroadWritable(AppContext.BaseDirectory, out reasons) && !InstallSecurity.IsBroadWritable(directoryName, out reasons) && !InstallSecurity.IsBroadWritable(new FileInfo(Runtime).GetAccessControl(), out reasons) && Directory.EnumerateFiles(directoryName, "*.dll").All((string file) => (File.GetAttributes(file) & FileAttributes.ReparsePoint) == 0 && !InstallSecurity.IsBroadWritable(new FileInfo(file).GetAccessControl(), out List<string> _));
		}
		catch
		{
			return false;
		}
	}

	internal static string PrivateDirectory()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "PingSessions");
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		WellKnownSidType[] array = new WellKnownSidType[2]
		{
			WellKnownSidType.LocalSystemSid,
			WellKnownSidType.BuiltinAdministratorsSid
		};
		foreach (WellKnownSidType sidType in array)
		{
			directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sidType, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create(directorySecurity);
		}
		if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(text, out List<string> _))
		{
			throw new IOException();
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.Combine(text, Guid.NewGuid().ToString("N")));
		directoryInfo2.Create(directorySecurity);
		return directoryInfo2.FullName;
	}

	private static void DiagnosticSample(string adapterId, string trace)
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		dictionary["game_loss_measured"] = 0L;
		lock (Gate)
		{
			dictionary["phase"] = PingDiagnosticLog.Phase(_phase);
			dictionary["lease_left_ms"] = Math.Max(0L, _deadline - Environment.TickCount64);
			dictionary["ui_seen_ago_ms"] = Math.Max(0L, Environment.TickCount64 - _lastSeen);
		}
		try
		{
			dictionary["route_ok"] = (PingTunnelEvidence.HasOwnedRoutes(adapterId, out string _) ? 1 : 0);
			Guid id = Guid.Parse(adapterId);
			NetworkInterface networkInterface = NetworkInterface.GetAllNetworkInterfaces().SingleOrDefault((NetworkInterface n) => Guid.TryParse(n.Id, out var result) && result == id);
			if (networkInterface != null)
			{
				IPv4InterfaceStatistics iPv4Statistics = networkInterface.GetIPv4Statistics();
				dictionary["adapter_up"] = ((networkInterface.OperationalStatus == OperationalStatus.Up) ? 1 : 0);
				dictionary["bytes_received"] = iPv4Statistics.BytesReceived;
				dictionary["bytes_sent"] = iPv4Statistics.BytesSent;
				dictionary["in_errors"] = iPv4Statistics.IncomingPacketsWithErrors;
				dictionary["out_errors"] = iPv4Statistics.OutgoingPacketsWithErrors;
				dictionary["in_discards"] = iPv4Statistics.IncomingPacketsDiscarded;
				dictionary["out_discards"] = iPv4Statistics.OutgoingPacketsDiscarded;
			}
		}
		catch
		{
			dictionary["inspection_failed"] = 1L;
		}
		PingDiagnosticLog.Write(helper: true, trace, "sample", dictionary);
	}

	private static async Task RunAsync(string profile, string trace, CancellationTokenSource cancellation)
	{
		string directory = null;
		Process process = null;
		EventWaitHandle exit = null;
		nint job = 0;
		try
		{
			_ = 4;
			try
			{
				cancellation.Token.ThrowIfCancellationRequested();
				long preparationStarted = Environment.TickCount64;
				directory = PrivateDirectory();
				string adapter = await PingTunnelAdapter.CreateAsync(cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
				lock (Gate)
				{
					_adapterId = adapter;
				}
				cancellation.Token.ThrowIfCancellationRequested();
				HelperLog.Info("ping tunnel: adapter_created elapsed_ms=" + (Environment.TickCount64 - preparationStarted));
				PingDiagnosticLog.Write(helper: true, trace, "adapter_created", new Dictionary<string, long> { ["elapsed_ms"] = Environment.TickCount64 - preparationStarted });
				profile = profile + "dev-node " + adapter + "\n";
				string text = Path.Combine(directory, "session.ovpn");
				string log = Path.Combine(directory, "session.log");
				File.WriteAllText(text, profile, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				profile = "";
				string text2 = "Global\\ONYXPing_" + Guid.NewGuid().ToString("N");
				exit = new EventWaitHandle(initialState: false, EventResetMode.ManualReset, text2);
				ProcessStartInfo processStartInfo = new ProcessStartInfo(Runtime)
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					WorkingDirectory = Path.GetDirectoryName(Runtime)
				};
				string[] array = new string[7] { "--config", text, "--service", text2, "0", "--log", log };
				foreach (string item in array)
				{
					processStartInfo.ArgumentList.Add(item);
				}
				job = CreateJobObject(IntPtr.Zero, null);
				if (job == 0)
				{
					throw new IOException();
				}
				JobLimits info = new JobLimits
				{
					BasicLimitInformation = new BasicLimits
					{
						LimitFlags = 8192u
					}
				};
				if (!SetInformationJobObject(job, 9, ref info, Marshal.SizeOf<JobLimits>()))
				{
					throw new IOException();
				}
				lock (Gate)
				{
					if (_stop)
					{
						return;
					}
					process = (_process = StartInJob(processStartInfo, job));
					_exit = exit;
					goto IL_0386;
				}
				IL_0386:
				HelperLog.Info("ping tunnel: runtime_started elapsed_ms=" + (Environment.TickCount64 - preparationStarted));
				PingDiagnosticLog.Write(helper: true, trace, "runtime_started", new Dictionary<string, long> { ["elapsed_ms"] = Environment.TickCount64 - preparationStarted });
				long position = 0L;
				long started = Environment.TickCount64;
				long nextDiagnostic = 0L;
				string observedPhase = "connecting";
				string partialLine = "";
				while (!process.HasExited)
				{
					bool flag;
					lock (Gate)
					{
						flag = _stop || Environment.TickCount64 >= _deadline || Environment.TickCount64 - _lastSeen > 20000 || (_phase == "connecting" && Environment.TickCount64 - started > 45000);
						if (flag && !_stop)
						{
							_error = "tunnel_expired";
						}
						if (flag)
						{
							_phase = "disconnecting";
						}
					}
					if (flag)
					{
						break;
					}
					if (File.Exists(log))
					{
						using FileStream file = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
						if (file.Length > 8388608)
						{
							throw new IOException();
						}
						file.Position = position;
						using StreamReader reader = new StreamReader(file);
						string text3 = partialLine;
						string text4 = text3 + await reader.ReadToEndAsync().ConfigureAwait(continueOnCapturedContext: false);
						position = file.Position;
						int num = text4.LastIndexOf('\n');
						string text5 = ((num >= 0) ? text4.Substring(0, num + 1) : "");
						string text6;
						if (num < 0)
						{
							text6 = text4;
						}
						else
						{
							string text7 = text4;
							int i = num + 1;
							text6 = text7.Substring(i, text7.Length - i);
						}
						partialLine = text6;
						if (partialLine.Length > 16384)
						{
							throw new IOException();
						}
						foreach (string item2 in PingTunnelEvidence.DiagnosticEvents(text5))
						{
							HelperLog.Info("ping tunnel: runtime_event=" + item2);
							PingDiagnosticLog.Write(helper: true, trace, item2, new Dictionary<string, long>());
						}
						lock (Gate)
						{
							string text8 = PingTunnelEvidence.LogState(text5, _phase);
							switch (text8)
							{
							case "connected":
							{
								if (PingTunnelEvidence.HasOwnedRoutes(adapter, out string reason))
								{
									_phase = "connected";
									if (_connectedAt == 0L)
									{
										_connectedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
									}
								}
								else
								{
									HelperLog.Warn("ping tunnel: route validation failed reason=" + reason);
									PingDiagnosticLog.Write(helper: true, trace, reason, new Dictionary<string, long>());
									_stop = true;
									_error = "tunnel_routes_missing";
								}
								break;
							}
							case "reconnecting":
								_phase = text8;
								_connectedAt = 0L;
								break;
							case "failed":
								_stop = true;
								_error = "tunnel_failed";
								break;
							}
						}
					}
					string phase;
					lock (Gate)
					{
						phase = _phase;
					}
					if (phase != observedPhase)
					{
						observedPhase = phase;
						PingDiagnosticLog.Write(helper: true, trace, "state_changed", new Dictionary<string, long> { ["phase"] = PingDiagnosticLog.Phase(phase) });
					}
					if (Environment.TickCount64 >= nextDiagnostic)
					{
						nextDiagnostic = Environment.TickCount64 + 10000;
						DiagnosticSample(adapter, trace);
					}
					try
					{
						await Task.Delay(250, cancellation.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
					{
					}
				}
				exit.Set();
				if (!process.HasExited)
				{
					using CancellationTokenSource timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5.0));
					try
					{
						await process.WaitForExitAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException)
					{
						process.Kill(entireProcessTree: true);
						await process.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				lock (Gate)
				{
					if (!_stop && _error.Length == 0)
					{
						_error = "tunnel_failed";
					}
				}
				HelperLog.Info("ping tunnel: runtime_exit code=" + process.ExitCode);
				PingDiagnosticLog.Write(helper: true, trace, "runtime_exit", new Dictionary<string, long> { ["exit_code"] = process.ExitCode });
				DiagnosticSample(adapter, trace);
				goto end_IL_0055;
			}
			catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
			{
				goto end_IL_0055;
			}
			catch (Exception ex4)
			{
				HelperLog.Warn("ping tunnel: exception=" + ex4.GetType().Name);
				PingDiagnosticLog.Write(helper: true, trace, "runtime_exception", new Dictionary<string, long> { ["hresult"] = ex4.HResult });
				lock (Gate)
				{
					_error = "tunnel_failed";
				}
				goto end_IL_0055;
			}
			end_IL_0055:;
		}
		finally
		{
			lock (Gate)
			{
				_process = null;
				_exit = null;
			}
			if (job != 0)
			{
				CloseHandle(job);
			}
			try
			{
				if (process != null && !process.HasExited)
				{
					process.Kill(entireProcessTree: true);
				}
			}
			catch
			{
			}
			process?.Dispose();
			exit?.Dispose();
			while (true)
			{
				try
				{
					await PingTunnelAdapter.CleanupAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				catch
				{
					lock (Gate)
					{
						_phase = "disconnecting";
						_error = "adapter_cleanup_pending";
					}
					await Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
				break;
			}
			if (directory != null)
			{
				string[] array = new string[2] { "session.ovpn", "session.log" };
				foreach (string path in array)
				{
					try
					{
						File.Delete(Path.Combine(directory, path));
					}
					catch
					{
					}
				}
				try
				{
					Directory.Delete(directory, recursive: false);
				}
				catch
				{
				}
			}
			lock (Gate)
			{
				PingDiagnosticLog.Write(helper: true, trace, "end_" + ((_error.Length == 0) ? "requested" : _error), new Dictionary<string, long>());
				_process = null;
				_exit = null;
				_runCancellation = null;
				_phase = "off";
				_connectedAt = 0L;
			}
			cancellation.Dispose();
		}
	}

	public static async Task RecoverAsync()
	{
		if (InstallationIdentity.Current.Edition != "iran" || !RuntimeSafe())
		{
			return;
		}
		try
		{
			Directory.Delete(PrivateDirectory(), recursive: false);
			await PingTunnelAdapter.CleanupAsync().ConfigureAwait(continueOnCapturedContext: false);
			CleanupStaleProfiles();
		}
		catch
		{
			lock (Gate)
			{
				_phase = "disconnecting";
				_error = "adapter_cleanup_pending";
			}
			_ = Task.Run(async () =>
			{
				while (true)
				{
					await Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
					try
					{
						await PingTunnelAdapter.CleanupAsync().ConfigureAwait(continueOnCapturedContext: false);
						CleanupStaleProfiles();
					}
					catch
					{
						continue;
					}
					break;
				}
				lock (Gate)
				{
					_phase = "off";
					_error = "";
				}
			});
		}
	}

	private static void CleanupStaleProfiles()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "PingSessions");
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			return;
		}
		if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0 || InstallSecurity.IsBroadWritable(path, out List<string> _))
		{
			throw new IOException();
		}
		foreach (string item in Directory.EnumerateDirectories(path))
		{
			DirectoryInfo directoryInfo2 = new DirectoryInfo(item);
			if (!Guid.TryParseExact(directoryInfo2.Name, "N", out var _) || (directoryInfo2.Attributes & FileAttributes.ReparsePoint) != 0)
			{
				continue;
			}
			string[] array = new string[2] { "session.ovpn", "session.log" };
			foreach (string path2 in array)
			{
				string path3 = Path.Combine(item, path2);
				if (File.Exists(path3) && (File.GetAttributes(path3) & FileAttributes.ReparsePoint) == 0)
				{
					File.Delete(path3);
				}
			}
			if (!Directory.EnumerateFileSystemEntries(item).Any())
			{
				Directory.Delete(item, recursive: false);
			}
		}
	}

	public static void Stop()
	{
		lock (Gate)
		{
			_stop = true;
			_runCancellation?.Cancel();
			try
			{
				_exit?.Set();
			}
			catch
			{
			}
		}
	}

	internal static Process StartInJob(ProcessStartInfo start, nint job)
	{
		StringBuilder command = new StringBuilder("\"" + start.FileName + "\" " + string.Join(" ", start.ArgumentList.Select((string x) => "\"" + x + "\"")));
		StartupInfo startup = new StartupInfo
		{
			Size = Marshal.SizeOf<StartupInfo>()
		};
		if (!CreateProcess(start.FileName, command, 0, 0, inherit: false, 134217732u, 0, start.WorkingDirectory, ref startup, out var info))
		{
			throw new IOException();
		}
		Process process = null;
		try
		{
			process = Process.GetProcessById((int)info.ProcessId);
			_ = process.Handle;
			if (!AssignProcessToJobObject(job, info.Process) || ResumeThread(info.Thread) == uint.MaxValue)
			{
				TerminateProcess(info.Process, 1u);
				throw new IOException();
			}
			return process;
		}
		catch
		{
			TerminateProcess(info.Process, 1u);
			process?.Dispose();
			throw;
		}
		finally
		{
			CloseHandle(info.Thread);
			CloseHandle(info.Process);
		}
	}

	internal static nint CreateOwnedJob()
	{
		nint num = CreateJobObject(0, null);
		if (num == 0)
		{
			throw new IOException();
		}
		JobLimits info = new JobLimits
		{
			BasicLimitInformation = new BasicLimits
			{
				LimitFlags = 8192u
			}
		};
		if (!SetInformationJobObject(num, 9, ref info, Marshal.SizeOf<JobLimits>()))
		{
			CloseHandle(num);
			throw new IOException();
		}
		return num;
	}

	internal static void CloseOwnedJob(nint job)
	{
		if (job != 0)
		{
			CloseHandle(job);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateProcessW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CreateProcess(string application, StringBuilder command, nint processAttributes, nint threadAttributes, [MarshalAs(UnmanagedType.Bool)] bool inherit, uint flags, nint environment, string directory, ref StartupInfo startup, out ProcessInfo info);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint ResumeThread(nint thread);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool TerminateProcess(nint process, uint exitCode);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateJobObject(nint attributes, string? name);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetInformationJobObject(nint job, int infoClass, ref JobLimits info, int size);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool AssignProcessToJobObject(nint job, nint process);

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseHandle(nint handle);
}
