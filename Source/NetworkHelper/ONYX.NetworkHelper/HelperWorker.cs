using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using ONYX.App;
using ONYX.App.Services;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.NetworkHelper.Lighting.Transports;
using ONYX.Rgb;
using ONYX.Shared;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
public sealed class HelperWorker : BackgroundService
{
	private static readonly Lazy<RgbLcdRouter> Lcd = new Lazy<RgbLcdRouter>(() => new RgbLcdRouter(new RgbLcdService(RyujinLinkWin32.Open, () => Environment.TickCount64, (Action a) =>
	{
		Task.Run(a);
	}, RyujinLinkWin32.OpenHid), new LianLiLcdService(LianLiLinkWin32.Open, () => Environment.TickCount64, (Action a) =>
	{
		Thread thread = new Thread(() =>
		{
			a();
		});
		thread.IsBackground = true;
		thread.Name = "lcd-lianli";
		thread.Start();
	}, LConnectRunning), LcdDetectWin32.Detect, () => Environment.TickCount64, new DeepCoolService(DeepCoolLinkWin32.Open, () => Environment.TickCount64, (Action a) =>
	{
		Task.Run(a);
	}, DeepCoolRunning), new Lc3LcdService(Lc3LinkWin32.Open, () => Environment.TickCount64, (Action a) =>
	{
		Task.Run(a);
	}, Lc3LinkWin32.OpenHid), HydroShift2Upload.Create()));

	private static readonly Lazy<TlLcdService> TlLcd = new Lazy<TlLcdService>(() => new TlLcdService(TlLcdSourceWin32.Discover, TlLcdSourceWin32.Open, () => Environment.TickCount64, (Action action) =>
	{
		Thread thread = new Thread(() =>
		{
			action();
		});
		thread.IsBackground = true;
		thread.Name = "lcd-tl";
		thread.Start();
	}, TlLcdForeignRunning, TlLcdTelemetryWin32.Snapshot, TlLcdTelemetryWin32.SnapshotControllers, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "tl-lcd-cache")));

	private static long _tlForeignAt = -4611686018427387904L;

	private static bool _tlForeign;

	private const int Listeners = 4;

	private const long FanDeadmanMs = 45000L;

	private static long _fanLastSetMs;

	private static volatile bool _fanManualActive;

	private static volatile bool _gpuPowerFailLogged;

	private static volatile bool _gpuHotspotFailLogged;

	private static readonly string HelperVersion = typeof(HelperWorker).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";

	private static volatile bool _installRootSecure = true;

	private static readonly bool UseFirewallLayer = File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "use_firewall_layer"));

	private static int _bootReappliedBlocks;

	private static int _clientSeen;

	private static readonly TimeSpan UnclaimedBlockGrace = TimeSpan.FromMinutes(5.0);

	internal static bool InstallRootSecure => _installRootSecure;

	private static bool TlLcdForeignRunning()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _tlForeignAt < 1000)
		{
			return _tlForeign;
		}
		_tlForeignAt = tickCount;
		Process[] processes = Process.GetProcesses();
		try
		{
			_tlForeign = processes.Any((Process process) => process.ProcessName.StartsWith("L-Connect", StringComparison.OrdinalIgnoreCase) || process.ProcessName.StartsWith("LConnect", StringComparison.OrdinalIgnoreCase) || process.ProcessName.Contains("SignalRGB", StringComparison.OrdinalIgnoreCase) || process.ProcessName.Equals("SignalRgbLauncher", StringComparison.OrdinalIgnoreCase));
			return _tlForeign;
		}
		finally
		{
			Process[] array = processes;
			for (int num = 0; num < array.Length; num++)
			{
				array[num].Dispose();
			}
		}
	}

	private static bool DeepCoolRunning()
	{
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				if (process.ProcessName.Contains("deepcool", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool LConnectRunning()
	{
		Process[] processes = Process.GetProcesses();
		try
		{
			Process[] array = processes;
			foreach (Process process in array)
			{
				if (process.ProcessName.StartsWith("L-Connect", StringComparison.OrdinalIgnoreCase) || process.ProcessName.StartsWith("LConnect", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}
		finally
		{
			Process[] array = processes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
	}

	private static void NoteFanSet()
	{
		Interlocked.Exchange(ref _fanLastSetMs, Environment.TickCount64);
		_fanManualActive = true;
	}

	private static void NoteFanReset()
	{
		_fanManualActive = false;
	}

	private static async Task FanDeadmanLoopAsync(CancellationToken ct)
	{
		while (!ct.IsCancellationRequested)
		{
			try
			{
				await Task.Delay(5000, ct);
			}
			catch
			{
				break;
			}
			if (!_fanManualActive)
			{
				continue;
			}
			long num = Environment.TickCount64 - Interlocked.Read(in _fanLastSetMs);
			if (num > 45000)
			{
				bool flag = GpuCommandGate.Run("hw_gpu_fan_reset", GpuFanEngine.Reset, () => false);
				if (flag)
				{
					_fanManualActive = false;
				}
				HelperLog.Warn($"fan deadman: no fan_set for {num / 1000}s → reset to auto ({(flag ? "ok" : "failed")})");
			}
		}
	}

	private static void AuditAndHardenInstallRoot()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
			if (!string.IsNullOrEmpty(directoryName) && InstallSecurity.IsBroadWritable(directoryName, out List<string> reasons))
			{
				HelperLog.Error("SECURITY: install root is writable by a non-admin principal (" + string.Join(",", reasons) + "). A standard user could replace this SYSTEM service binary and get SYSTEM code at next boot. Repairing the ACL…");
				InstallSecurity.HardenResult hardenResult = InstallSecurity.Harden(directoryName, setOwner: true);
				List<string> reasons2;
				if (!hardenResult.Applied)
				{
					_installRootSecure = false;
					HelperLog.Error("SECURITY: install root ACL repair FAILED (" + (hardenResult.Error ?? "?") + "). Bundled tools (PawnIO/PresentMon) will NOT be launched as SYSTEM from this tree until it is secured.");
				}
				else if (InstallSecurity.IsBroadWritable(directoryName, out reasons2))
				{
					_installRootSecure = false;
					HelperLog.Error("SECURITY: install root STILL writable after repair (" + string.Join(",", reasons2) + "). Bundled tools will NOT be launched as SYSTEM.");
				}
				else
				{
					HelperLog.Warn("SECURITY: install root ACL repaired (children reset=" + hardenResult.ChildrenReset + "). It had been writable by: " + string.Join(",", reasons));
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("SECURITY: install root audit threw", ex);
		}
	}

	private static void MigrateLegacyFirewallRules()
	{
		try
		{
			List<(string, string)> list = FirewallRuleEngine.ListHelperRules();
			if (list.Count == 0)
			{
				return;
			}
			if (!WfpBlockEngine.ProbeAvailable())
			{
				HelperLog.Warn("migrate: WFP unavailable — keeping legacy firewall rules as fallback");
				return;
			}
			int num = 0;
			foreach (var (text, text2) in list)
			{
				if (HelperProtocol.IsValidRuleName(text) && File.Exists(text2))
				{
					BlockStore.Add(text, text2);
					WfpBlockEngine.Block(text, text2);
					num++;
				}
			}
			int value = FirewallRuleEngine.RestoreAllHelperRules();
			HelperLog.Info($"migrate: {num} legacy rule(s) → store+wfp; removed {value} firewall rule(s)");
		}
		catch (Exception ex)
		{
			HelperLog.Error("migrate: legacy firewall rules failed", ex);
		}
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		string value;
		try
		{
			value = WindowsIdentity.GetCurrent().Name;
		}
		catch
		{
			value = "?";
		}
		HelperLog.Info($"helper service started v{HelperVersion} identity='{value}' pipe='{HelperProtocol.PipeName}' listeners={4}");
		using (new RuntimeDiagnostics("helper", (string message) =>
		{
			HelperLog.Info(message);
		}))
		{
			SysRestoreEngine.LogRecoveryState("startup");
			AuditAndHardenInstallRoot();
			await PingTunnelEngine.RecoverAsync();
			try
			{
				NvmlProbeEngine.LogSurvey();
				GpuClockEngine.LogPstateSurvey();
			}
			catch (Exception ex)
			{
				HelperLog.Info("gpu read-only probes failed (" + ex.GetType().Name + ")");
			}
			NetUsageTracker usage = null;
			try
			{
				usage = NetUsageTracker.StartShared();
			}
			catch (Exception ex2)
			{
				HelperLog.Error("net usage: tracker start failed", ex2);
			}
			try
			{
				if (UseFirewallLayer)
				{
					WfpBlockEngine.SyncFromFirewallRules();
				}
				else
				{
					MigrateLegacyFirewallRules();
					_bootReappliedBlocks = WfpBlockEngine.SyncFromStore();
				}
			}
			catch (Exception ex3)
			{
				HelperLog.Error("wfp: startup sync failed", ex3);
			}
			if (_bootReappliedBlocks > 0)
			{
				_ = Task.Run(async () =>
				{
					try
					{
						await Task.Delay(UnclaimedBlockGrace, stoppingToken);
						if (Volatile.Read(in _clientSeen) == 0)
						{
							int value2 = WfpBlockEngine.UnblockAll();
							HelperLog.Warn($"wfp: released {value2} block(s) — no ONYX client contacted this service within {UnclaimedBlockGrace.TotalMinutes:0} minute(s) of start, so nobody " + "owns them (crash/power loss). The store is kept; they come back when the app runs.");
						}
					}
					catch (OperationCanceledException)
					{
					}
					catch (Exception ex12)
					{
						HelperLog.Error("wfp: unclaimed-block release failed", ex12);
					}
				}, stoppingToken);
			}
			try
			{
				PingStabQos.CleanupOrphans();
			}
			catch (Exception ex4)
			{
				HelperLog.Error("pingstab: boot orphan cleanup failed", ex4);
			}
			PingStabEngine pingstab = null;
			try
			{
				pingstab = PingStabEngine.StartShared();
			}
			catch (Exception ex5)
			{
				HelperLog.Error("pingstab: engine start failed", ex5);
			}
			if (_installRootSecure)
			{
				try
				{
					PawnIoProvisioner.EnsureAtBoot();
				}
				catch (Exception ex6)
				{
					HelperLog.Error("pawnio: boot provisioning failed", ex6);
				}
			}
			else
			{
				HelperLog.Warn("pawnio: skipped — install root is not admin-only (see SECURITY log above)");
			}
			try
			{
				SensorEngine.Shared.Warmup();
			}
			catch (Exception ex7)
			{
				HelperLog.Error("sensors: warmup failed", ex7);
			}
			try
			{
				RgbHost.StartShared(stoppingToken);
			}
			catch (Exception ex8)
			{
				HelperLog.Error("rgb: host start failed", ex8);
			}
			if (_installRootSecure)
			{
				try
				{
					FpsRelayEngine.Shared.EnsureAlwaysOn();
				}
				catch (Exception ex9)
				{
					HelperLog.Error("fps: always-on session start failed", ex9);
				}
			}
			else
			{
				HelperLog.Warn("fps: always-on skipped — install root is not admin-only (see SECURITY log above)");
			}
			Task[] array = new Task[5];
			for (int num = 0; num < 4; num++)
			{
				int id = num;
				array[num] = Task.Run(() => ListenLoopAsync(id, stoppingToken), stoppingToken);
			}
			array[4] = Task.Run(() => FanDeadmanLoopAsync(stoppingToken), stoppingToken);
			try
			{
				await Task.WhenAll(array);
			}
			catch (OperationCanceledException)
			{
			}
			try
			{
				usage?.Dispose();
			}
			catch
			{
			}
			try
			{
				WfpBlockEngine.Close();
			}
			catch
			{
			}
			PingTunnelEngine.Stop();
			try
			{
				pingstab?.Dispose();
			}
			catch
			{
			}
			try
			{
				RgbHost.StopShared();
			}
			catch
			{
			}
			try
			{
				SensorEngine.StopShared();
			}
			catch
			{
			}
			try
			{
				FpsRelayEngine.StopShared();
			}
			catch
			{
			}
			HelperLog.Info("helper service stopping");
		}
	}

	private static long? SafeFirstBucket()
	{
		try
		{
			return NetUsageStore.FirstBucket();
		}
		catch
		{
			return null;
		}
	}

	private static (long From, long To) ResolveRange(string range, long? from, long? to)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		long item = now.ToUnixTimeSeconds() + 1;
		if (from.HasValue)
		{
			long valueOrDefault = from.GetValueOrDefault();
			if (to.HasValue)
			{
				long valueOrDefault2 = to.GetValueOrDefault();
				if (valueOrDefault2 > valueOrDefault && valueOrDefault2 - valueOrDefault <= 158112000)
				{
					return (From: valueOrDefault, To: valueOrDefault2);
				}
			}
		}
		DateTimeOffset dateTimeOffset = now.ToLocalTime();
		DateTimeOffset dateTimeOffset2 = new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 0, 0, 0, dateTimeOffset.Offset);
		return range switch
		{
			"day" => (From: dateTimeOffset2.ToUnixTimeSeconds(), To: item), 
			"week" => (From: dateTimeOffset2.AddDays(-6.0).ToUnixTimeSeconds(), To: item), 
			"month" => (From: dateTimeOffset2.AddDays(-29.0).ToUnixTimeSeconds(), To: item), 
			_ => (From: 0L, To: item), 
		};
	}

	private static async Task ListenLoopAsync(int listenerId, CancellationToken stoppingToken)
	{
		HelperLog.Info($"pipe server starting (listener {listenerId}) pipe='{HelperProtocol.PipeName}'");
		bool loggedCreateError = false;
		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				await using NamedPipeServerStream server = CreateServer();
				loggedCreateError = false;
				await server.WaitForConnectionAsync(stoppingToken);
				try
				{
					server.ReadMode = PipeTransmissionMode.Message;
				}
				catch (Exception ex)
				{
					HelperLog.Warn("set ReadMode failed: " + ex.Message);
				}
				await HandleConnectionAsync(server, stoppingToken);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex3)
			{
				if (!loggedCreateError)
				{
					HelperLog.Error($"pipe loop error (listener {listenerId})", ex3);
					loggedCreateError = true;
				}
				try
				{
					await Task.Delay(1000, stoppingToken);
					goto end_IL_0279;
				}
				catch
				{
				}
				break;
				end_IL_0279:;
			}
		}
		HelperLog.Info($"pipe listener {listenerId} exited");
	}

	private static NamedPipeServerStream CreateServer()
	{
		PipeSecurity pipeSecurity = new PipeSecurity();
		pipeSecurity.AddAccessRule(new PipeAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), PipeAccessRights.FullControl, AccessControlType.Allow));
		pipeSecurity.AddAccessRule(new PipeAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), PipeAccessRights.FullControl, AccessControlType.Allow));
		pipeSecurity.AddAccessRule(new PipeAccessRule(new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null), PipeAccessRights.ReadWrite, AccessControlType.Allow));
		return NamedPipeServerStreamAcl.Create(HelperProtocol.PipeName, PipeDirection.InOut, 4, PipeTransmissionMode.Message, PipeOptions.WriteThrough | PipeOptions.Asynchronous, 65536, 65536, pipeSecurity);
	}

	private static async Task HandleConnectionAsync(NamedPipeServerStream pipe, CancellationToken ct)
	{
		Stopwatch operationWatch = Stopwatch.StartNew();
		string requestId = "legacy";
		string operation = "unknown";
		HelperResponse helperResponse;
		try
		{
			HelperRequest helperRequest = await ReadRequestAsync(pipe, ct);
			Volatile.Write(ref _clientSeen, 1);
			if (helperRequest == null)
			{
				helperResponse = Fail(null, "bad_request");
			}
			else
			{
				string text = (helperRequest.Op ?? string.Empty).Trim().ToLowerInvariant();
				operation = text;
				string requestId2 = helperRequest.RequestId;
				requestId = ((requestId2 != null && requestId2.Length == 32 && requestId2.All(Uri.IsHexDigit)) ? requestId2 : "legacy");
				bool flag = HelperProtocol.IsSuccessSilentOp(text);
				if (!flag)
				{
					HelperLog.Info("command received: " + helperRequest.Op + " id=" + requestId);
				}
				if (HelperProtocol.IsReadOnlyOp(text) || ClientAuthorizer.IsAuthorized(pipe, out string clientPath) || (text == "sys_restore_all" && ClientAuthorizer.IsOwnHelperBinary(pipe, out clientPath)))
				{
					helperResponse = ((!text.StartsWith("ping_reduce_game_", StringComparison.Ordinal)) ? Handle(helperRequest) : Fail(text, "selected_routing_removed"));
				}
				else
				{
					HelperLog.Warn($"unauthorized client rejected op='{text}' client='{clientPath}'");
					helperResponse = Fail(text, "unauthorized");
				}
				if ((!flag || operationWatch.ElapsedMilliseconds >= 1000 || !helperResponse.Ok || !string.IsNullOrEmpty(helperResponse.Error)) && !HelperProtocol.IsSteadyFailure(helperResponse.Op, helperResponse.Error))
				{
					HelperLog.Info($"command result: id={requestId} op='{helperResponse.Op}' elapsed_ms={operationWatch.ElapsedMilliseconds} ok={helperResponse.Ok} applied={helperResponse.Applied} pending={helperResponse.Pending} removed={helperResponse.Removed} rejected={helperResponse.Rejected} fw={helperResponse.FirewallAccess}" + (string.IsNullOrEmpty(helperResponse.Error) ? string.Empty : (" err='" + helperResponse.Error + "'")));
				}
			}
		}
		catch (Exception ex)
		{
			HelperLog.Error("request handling failed", ex);
			helperResponse = Fail(null, "internal_error");
		}
		try
		{
			byte[] array = JsonSerializer.SerializeToUtf8Bytes(helperResponse, HelperJsonContext.Default.HelperResponse);
			await pipe.WriteAsync(array, ct);
			await pipe.FlushAsync(ct);
			pipe.WaitForPipeDrain();
		}
		catch (Exception ex2)
		{
			HelperLog.Warn($"response write failed: id={requestId} op={operation} elapsed_ms={operationWatch.ElapsedMilliseconds} {ex2.GetType().Name} {ex2.Message}");
		}
		finally
		{
			try
			{
				pipe.Disconnect();
			}
			catch
			{
			}
		}
	}

	private static async Task<HelperRequest?> ReadRequestAsync(NamedPipeServerStream pipe, CancellationToken ct)
	{
		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
		timeout.CancelAfter(TimeSpan.FromSeconds(5.0));
		using MemoryStream ms = new MemoryStream();
		byte[] buffer = new byte[16384];
		while (true)
		{
			int num;
			try
			{
				num = await pipe.ReadAsync(buffer, timeout.Token);
			}
			catch (OperationCanceledException) when (!ct.IsCancellationRequested)
			{
				HelperLog.Warn("request read timeout");
				return null;
			}
			if (num <= 0)
			{
				break;
			}
			ms.Write(buffer, 0, num);
			if (ms.Length > 524288)
			{
				HelperLog.Warn("request too large; rejected");
				return null;
			}
			if (pipe.TransmissionMode != PipeTransmissionMode.Message || pipe.ReadMode != PipeTransmissionMode.Message || pipe.IsMessageComplete)
			{
				try
				{
					return JsonSerializer.Deserialize(ms.ToArray(), HelperJsonContext.Default.HelperRequest);
				}
				catch (JsonException)
				{
				}
			}
		}
		return (ms.Length == 0L) ? null : SafeParse(ms.ToArray());
	}

	private static HelperRequest? SafeParse(byte[] data)
	{
		try
		{
			return JsonSerializer.Deserialize(data, HelperJsonContext.Default.HelperRequest);
		}
		catch
		{
			return null;
		}
	}

	private static HelperResponse Handle(HelperRequest req)
	{
		string op = (req.Op ?? string.Empty).Trim().ToLowerInvariant();
		if (!HelperProtocol.IsValidOp(op))
		{
			HelperLog.Warn("rejected unknown op '" + op + "'");
			return Fail(op, "unknown_op");
		}
		return GpuCommandGate.Run(op, () => HandleCore(req, op), () => Fail(op, "gpu_busy"));
	}

	private static HelperResponse HandleCore(HelperRequest req, string op)
	{
		NetUsageTracker instance2;
		long item;
		long item2;
		int tier;
		string arg;
		(List<NetUsageStore.AppRow> Apps, List<NetUsageStore.SeriesPoint> Series) tuple15;
		List<NetUsageStore.AppRow> item3;
		List<NetUsageStore.SeriesPoint> item4;
		HelperResponse helperResponse2;
		object error16;
		switch (op)
		{
		case "probe":
		{
			bool flag17 = WfpBlockEngine.ProbeAvailable();
			string error11 = (flag17 ? string.Empty : WfpBlockEngine.LastError);
			if (!flag17)
			{
				flag17 = FirewallRuleEngine.Probe(out error11);
			}
			HelperLog.Info("probe → " + (flag17 ? "OK" : ("FAIL " + error11)));
			return new HelperResponse
			{
				Ok = flag17,
				Op = op,
				FirewallAccess = flag17,
				Error = (flag17 ? null : error11),
				HelperVersion = HelperVersion
			};
		}
		case "status":
		{
			bool flag25 = WfpBlockEngine.ProbeAvailable();
			if (!flag25)
			{
				flag25 = FirewallRuleEngine.Probe(out arg);
			}
			int count = WfpBlockEngine.Count;
			HelperLog.Info($"status → enforce_available={flag25} blocks={count}");
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				FirewallAccess = flag25,
				RuleCount = count,
				Error = (flag25 ? null : "enforcement_unavailable"),
				HelperVersion = HelperVersion
			};
		}
		case "hw_sensors":
		{
			SensorEngine.Shared.NoteDemand(SensorCadence.ParseDemandMs(req.Arg));
			if (req.WantPartnerSnapshot)
			{
				SensorEngine.Shared.NotePartnerDemand();
			}
			SensorEngine.CpuSnapshot cpu = SensorEngine.Snapshot();
			int valueOrDefault7 = GpuPowerEngine.ReadUsagePcm(out string fail11).GetValueOrDefault();
			if (valueOrDefault7 == 0 && !_gpuPowerFailLogged && fail11.Length > 0)
			{
				_gpuPowerFailLogged = true;
				HelperLog.Info("hwopt: gpu power topology unavailable (" + fail11 + ")");
			}
			float? value5 = GpuHotspotEngine.ReadC(out string fail12, out bool firstOk);
			if (firstOk)
			{
				HelperLog.Info($"sensors: gpu hotspot via NVAPI register 0x{11340448u:X} = {value5:0.0}°C");
			}
			else if (!value5.HasValue && !_gpuHotspotFailLogged && fail12.Length > 0)
			{
				_gpuHotspotFailLogged = true;
				HelperLog.Info("sensors: gpu hotspot register unavailable (" + fail12 + ")");
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				GpuPowerPcm = valueOrDefault7,
				GpuHotspotC = value5.GetValueOrDefault(),
				HelperVersion = HelperVersion
			}.WithCpuSnapshot(cpu, req.WantInventory).WithPartnerSnapshot(req.WantPartnerSnapshot ? SensorEngine.PartnerSnapshot() : null, req.WantPartnerSnapshot);
		}
		case "fps_start":
		{
			bool flag31 = FpsRelayEngine.Shared.Start(req.Arg, out string error18);
			return new HelperResponse
			{
				Ok = flag31,
				Op = op,
				Error = (flag31 ? null : error18),
				HelperVersion = HelperVersion
			};
		}
		case "fps_stop":
			FpsRelayEngine.Shared.Stop();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				HelperVersion = HelperVersion
			};
		case "fps_status":
			var (fpsAlive, fpsLines, text) = FpsRelayEngine.Shared.Status();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				FpsAlive = fpsAlive,
				FpsLines = fpsLines,
				Fail = ((text.Length > 0) ? text : null),
				HelperVersion = HelperVersion
			};
		case "apply":
		{
			List<HelperRuleDto> list4 = req.Rules ?? new List<HelperRuleDto>();
			if (list4.Count > 200)
			{
				return Fail(op, "too_many_rules");
			}
			int num15 = 0;
			int num16 = 0;
			string text7 = string.Empty;
			foreach (HelperRuleDto item5 in list4)
			{
				string text8 = item5.Name ?? string.Empty;
				string text9 = item5.Path ?? string.Empty;
				if (!HelperProtocol.IsValidRuleName(text8) || !HelperProtocol.IsValidExePath(text9) || FirewallRuleEngine.IsNeverBlock(text9) || !File.Exists(text9))
				{
					num16++;
					HelperLog.Warn("apply rejected name='" + text8 + "' (validation/never-block/missing-file)");
				}
				else if (WfpBlockEngine.Block(text8, text9))
				{
					BlockStore.Add(text8, text9);
					if (UseFirewallLayer)
					{
						FirewallRuleEngine.TryAddBlockRule(text8, text9, enabled: true, out arg);
					}
					num15++;
				}
				else
				{
					num16++;
					text7 = WfpBlockEngine.LastError;
				}
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = num15,
				Rejected = num16,
				Error = ((text7 == string.Empty) ? null : text7),
				HelperVersion = HelperVersion
			};
		}
		case "remove":
		{
			List<string> list = req.Names ?? new List<string>();
			if (list.Count > 200)
			{
				return Fail(op, "too_many_rules");
			}
			int num6 = 0;
			int num7 = 0;
			foreach (string item6 in list)
			{
				if (!HelperProtocol.IsValidRuleName(item6))
				{
					num7++;
					continue;
				}
				WfpBlockEngine.Unblock(item6);
				BlockStore.Remove(item6);
				FirewallRuleEngine.TryRemoveRule(item6, out arg);
				num6++;
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Removed = num6,
				Rejected = num7,
				HelperVersion = HelperVersion
			};
		}
		case "restore_all":
		{
			int num14 = WfpBlockEngine.UnblockAll();
			BlockStore.Clear();
			int value6 = FirewallRuleEngine.RestoreAllHelperRules();
			HelperLog.Info($"restore_all → wfp={num14} firewall_legacy={value6}");
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Removed = num14,
				HelperVersion = HelperVersion
			};
		}
		case "hw_services_stop":
		{
			List<string> list2 = HwOptEngine.StopServices(req.Services ?? new List<string>(), out var rejected8, out var pending);
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Services = list2,
				Applied = list2.Count - pending,
				Pending = pending,
				Rejected = rejected8,
				HelperVersion = HelperVersion
			};
		}
		case "hw_services_start":
		{
			int applied10 = HwOptEngine.StartServices(req.Services ?? new List<string>(), out var rejected7);
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied10,
				Rejected = rejected7,
				HelperVersion = HelperVersion
			};
		}
		case "hw_purge_ram":
		{
			bool flag10 = HwOptEngine.PurgeStandbyList(out string error7);
			return new HelperResponse
			{
				Ok = flag10,
				Op = op,
				Error = (flag10 ? null : error7),
				HelperVersion = HelperVersion
			};
		}
		case "hw_ram_release":
		{
			bool manual = (req.Arg ?? string.Empty).StartsWith("manual", StringComparison.OrdinalIgnoreCase);
			RamReleaseDto ramReleaseDto = RamReleaseEngine.Release(req.Pids, req.PidsFlat, req.Names, manual, req.Arg);
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Ram = ramReleaseDto,
				Applied = ramReleaseDto.Trimmed,
				HelperVersion = HelperVersion
			};
		}
		case "sys_policy_set":
			var (applied4, rejected3) = SysPolicyEngine.Set(req.Policies ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied4,
				Rejected = rejected3,
				HelperVersion = HelperVersion
			};
		case "sys_policy_restore":
			var (applied5, rejected4) = SysPolicyEngine.Restore(req.Policies ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied5,
				Rejected = rejected4,
				HelperVersion = HelperVersion
			};
		case "sys_task_disable":
			var (applied9, rejected6) = SysTaskEngine.Disable(req.Tasks ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied9,
				Rejected = rejected6,
				HelperVersion = HelperVersion
			};
		case "sys_task_restore":
			var (applied2, rejected) = SysTaskEngine.Restore(req.Tasks ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied2,
				Rejected = rejected,
				HelperVersion = HelperVersion
			};
		case "sys_svcstart_disable":
			var (applied3, rejected2) = SysServiceStartEngine.Disable(req.Services ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied3,
				Rejected = rejected2,
				HelperVersion = HelperVersion
			};
		case "sys_3p_list":
		{
			List<ThirdPartyDto> list3 = (from i in SysThirdPartyEngine.Services()
				select new ThirdPartyDto
				{
					Key = i.Key,
					Name = i.Name,
					Publisher = i.Publisher,
					RamBytes = i.RamBytes,
					Running = i.Running,
					Risk = i.Risk.ToString().ToLowerInvariant(),
					Why = i.Why
				}).ToList();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = list3.Count,
				ThirdParty = list3,
				HelperVersion = HelperVersion
			};
		}
		case "sys_ifeo_set":
			var (applied11, num12) = SysIfeoEngine.Set();
			return new HelperResponse
			{
				Ok = (num12 == 0),
				Op = op,
				Applied = applied11,
				Rejected = num12,
				HelperVersion = HelperVersion
			};
		case "sys_ifeo_restore":
			var (applied, num) = SysIfeoEngine.Restore();
			return new HelperResponse
			{
				Ok = (num == 0),
				Op = op,
				Applied = applied,
				Rejected = num,
				HelperVersion = HelperVersion
			};
		case "sys_svchost_merge":
		{
			int num5 = SvcHostMergeEngine.Set();
			return new HelperResponse
			{
				Ok = (num5 > 0 || SvcHostMergeEngine.IsSeated()),
				Op = op,
				Applied = num5,
				HelperVersion = HelperVersion
			};
		}
		case "sys_svchost_unmerge":
			var (applied7, num10) = SvcHostMergeEngine.Restore();
			return new HelperResponse
			{
				Ok = (num10 == 0),
				Op = op,
				Applied = applied7,
				Rejected = num10,
				HelperVersion = HelperVersion
			};
		case "rtss_stat_off":
			var (applied6, text5) = RtssProfileEngine.DisableOwnStats(req.Arg);
			return new HelperResponse
			{
				Ok = (text5 == null),
				Op = op,
				Applied = applied6,
				Error = text5,
				HelperVersion = HelperVersion
			};
		case "sys_restore_point":
		{
			bool flag30 = SysServiceStartEngine.CreateRestorePoint(out string error17);
			return new HelperResponse
			{
				Ok = flag30,
				Op = op,
				Error = (flag30 ? null : error17),
				HelperVersion = HelperVersion
			};
		}
		case "sys_svcstart_restore":
			var (applied8, rejected5) = SysServiceStartEngine.Restore(req.Services ?? new List<string>());
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Applied = applied8,
				Rejected = rejected5,
				HelperVersion = HelperVersion
			};
		case "sys_restore_all":
		{
			SysRestoreResult sysRestoreResult = SysRestoreEngine.RestoreAll();
			int value3 = RgbHost.Shared?.RestoreConflictBlock() ?? RgbConflictBlockRestore.FromDisk();
			HelperLog.Info($"sys_restore_all → rgb_block_restored={value3}");
			return new HelperResponse
			{
				Ok = sysRestoreResult.Clean,
				Op = op,
				Applied = sysRestoreResult.PolicyOk + sysRestoreResult.TaskOk + sysRestoreResult.ServiceOk,
				Rejected = sysRestoreResult.PolicyFailed + sysRestoreResult.TaskFailed + sysRestoreResult.ServiceFailed,
				Error = (sysRestoreResult.Clean ? null : "restore_incomplete"),
				Fail = (sysRestoreResult.Clean ? null : string.Join(",", sysRestoreResult.Failed)),
				HelperVersion = HelperVersion
			};
		}
		case "net_usage_live":
		{
			NetUsageTracker instance = NetUsageTracker.Instance;
			List<NetUsageLive.Row> source2 = instance?.LiveSnapshot() ?? new List<NetUsageLive.Row>();
			HelperResponse helperResponse = new HelperResponse
			{
				Ok = true,
				Op = op,
				Tracking = (instance?.Running ?? false)
			};
			object error12;
			if (instance == null || !instance.Running)
			{
				string text4 = instance?.LastError;
				error12 = ((text4 != null && text4.Length > 0) ? text4 : "not_tracking");
			}
			else
			{
				error12 = null;
			}
			helperResponse.Error = (string?)error12;
			helperResponse.LiveSlotSec = 1;
			helperResponse.LiveRateSec = 1;
			helperResponse.Live = source2.Select((NetUsageLive.Row r) => new NetUsageLiveDto
			{
				Key = r.Key,
				Name = r.Name,
				Exe = r.Exe,
				Via = r.Via,
				Up10 = r.Up10,
				Down10 = r.Down10,
				Up60 = r.Up60,
				Down60 = r.Down60,
				Spark = r.Spark
			}).ToList();
			return helperResponse;
		}
		case "net_usage_query":
		{
			instance2 = NetUsageTracker.Instance;
			try
			{
				instance2?.Flush();
			}
			catch
			{
			}
			string range = req.Range ?? "day";
			(long From, long To) tuple9 = ResolveRange(range, req.From, req.To);
			item = tuple9.From;
			item2 = tuple9.To;
			long? num9 = req.From;
			if (num9.HasValue)
			{
				long valueOrDefault4 = num9.GetValueOrDefault();
				num9 = req.To;
				if (num9.HasValue)
				{
					long valueOrDefault5 = num9.GetValueOrDefault();
					if (item == valueOrDefault4 && item2 == valueOrDefault5)
					{
						tier = HelperProtocol.TierForCustom(item, item2, DateTimeOffset.Now.ToUnixTimeSeconds());
						goto IL_16d6;
					}
				}
			}
			tier = HelperProtocol.TierForRange(range);
			goto IL_16d6;
		}
		case "net_usage_purge":
			NetUsageStore.Purge();
			HelperLog.Info("net usage: history purged by client request");
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Tracking = (NetUsageTracker.Instance?.Running ?? false),
				HelperVersion = HelperVersion
			};
		case "pwr_requests":
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PowerItems = PowerCfgEngine.Requests(),
				HelperVersion = HelperVersion
			};
		case "pwr_waketimers":
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PowerItems = PowerCfgEngine.WakeTimers(),
				HelperVersion = HelperVersion
			};
		case "pwr_wake_devs":
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PowerItems = PowerCfgEngine.WakeDevices(),
				HelperVersion = HelperVersion
			};
		case "pwr_dev_wake":
		{
			arg = req.Arg;
			(bool, string) tuple29 = arg != null && arg.Length > 0 ? PowerCfgEngine.SetDeviceWake(arg, req.Value == 1) : (Ok: false, Error: "invalid_device");
			HelperLog.Info($"pwr: device wake '{req.Arg}' → {((req.Value == 1) ? "on" : "off")} ({(tuple29.Item1 ? "ok" : "failed")}{(tuple29.Item2 != null ? ": " + tuple29.Item2 : "")})");
			return new HelperResponse
			{
				Ok = tuple29.Item1,
				Op = op,
				Error = (tuple29.Item1 ? null : (tuple29.Item2 ?? "set_failed")),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_allow_wake":
		{
			bool flag23 = PowerCfgEngine.SetAllowWakeTimers(req.Value == 1);
			HelperLog.Info($"pwr: allow wake timers → {((req.Value == 1) ? "on" : "off")} ({(flag23 ? "ok" : "failed")})");
			return new HelperResponse
			{
				Ok = flag23,
				Op = op,
				Error = (flag23 ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_wake_task_set":
		{
			arg = req.Arg;
			bool flag14;
			string text3;
			if (arg != null && arg.Length > 0)
			{
				(flag14, text3) = WakeTaskEngine.Create(req.Arg, req.WakeTime ?? "", req.WakeDays.GetValueOrDefault());
			}
			else
			{
				flag14 = false;
				text3 = "bad_id";
			}
			HelperLog.Info($"pwr: wake task '{req.Arg}' @ {req.WakeTime} days={req.WakeDays} ({(flag14 ? "ok" : ("failed:" + text3))})");
			return new HelperResponse
			{
				Ok = flag14,
				Op = op,
				Error = text3,
				HelperVersion = HelperVersion
			};
		}
		case "pwr_wake_task_del":
		{
			arg = req.Arg;
			bool flag5 = arg != null && arg.Length > 0 && WakeTaskEngine.Delete(req.Arg);
			HelperLog.Info($"pwr: wake task del '{req.Arg}' ({(flag5 ? "ok" : "failed")})");
			return new HelperResponse
			{
				Ok = flag5,
				Op = op,
				Error = (flag5 ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_wake_task_list":
		{
			List<string> source = WakeTaskEngine.List();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PowerItems = source.Select((string i) => new PowerInfoDto
				{
					Id = i,
					Title = i
				}).ToList(),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_boot_entries":
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PowerItems = BootEngine.BootEntries(),
				HelperVersion = HelperVersion
			};
		case "pwr_reboot_fw":
		{
			bool flag28 = BootEngine.RebootFirmware(req.Value ?? 30);
			HelperLog.Info($"pwr: reboot to UEFI in {req.Value ?? 30}s ({(flag28 ? "ok" : "failed")})");
			return new HelperResponse
			{
				Ok = flag28,
				Op = op,
				Error = (flag28 ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_boot_once":
		{
			arg = req.Arg;
			bool flag22 = arg != null && arg.Length > 0 && BootEngine.BootOnce(req.Arg, req.Value ?? 30);
			HelperLog.Info($"pwr: boot-once '{req.Arg}' ({(flag22 ? "ok" : "failed")})");
			return new HelperResponse
			{
				Ok = flag22,
				Op = op,
				Error = (flag22 ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "pwr_safeboot":
		{
			bool flag20 = BootEngine.SafebootWithAutoRevert(req.Value ?? 30, out string error14);
			HelperLog.Info("pwr: safeboot one-shot (" + (flag20 ? "ok" : ("failed: " + error14)) + ")");
			return new HelperResponse
			{
				Ok = flag20,
				Op = op,
				Error = (flag20 ? null : error14),
				HelperVersion = HelperVersion
			};
		}
		case "hw_mm_set":
			var (flag12, mmPrevSysResp, mmPrevNetThrottle, text2) = HwOptEngine.MmSet();
			return new HelperResponse
			{
				Ok = flag12,
				Op = op,
				Error = (flag12 ? null : text2),
				MmPrevSysResp = mmPrevSysResp,
				MmPrevNetThrottle = mmPrevNetThrottle,
				HelperVersion = HelperVersion
			};
		case "hw_mm_restore":
		{
			bool flag15 = HwOptEngine.MmRestore(req.MmSysResp, req.MmNetThrottle, out string error9);
			return new HelperResponse
			{
				Ok = flag15,
				Op = op,
				Error = (flag15 ? null : error9),
				HelperVersion = HelperVersion
			};
		}
		case "hw_hags_get":
		{
			int? value4 = HwOptAdvancedEngine.HagsGet();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Value = value4,
				Supported = value4.HasValue,
				HelperVersion = HelperVersion
			};
		}
		case "hw_hags_set":
		{
			bool flag6 = HwOptAdvancedEngine.HagsSet(req.Value ?? (-1), out string error3);
			return new HelperResponse
			{
				Ok = flag6,
				Op = op,
				Error = (flag6 ? null : error3),
				HelperVersion = HelperVersion
			};
		}
		case "hw_msi_gpu_get":
			var (value2, num8) = HwOptAdvancedEngine.MsiGpuGet();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Value = value2,
				Supported = (num8 > 0),
				DeviceCount = num8,
				HelperVersion = HelperVersion
			};
		case "hw_msi_gpu_set":
		{
			bool flag8 = HwOptAdvancedEngine.MsiGpuSet(req.Value ?? (-1), out int deviceCount, out string error5);
			return new HelperResponse
			{
				Ok = flag8,
				Op = op,
				Error = (flag8 ? null : error5),
				DeviceCount = deviceCount,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_power_max":
		{
			RgbGpuQuiet.Note();
			GpuPowerService.PcmState pcmState2 = GpuPowerService.ReadPcm(out string fail14);
			if ((object)pcmState2 == null)
			{
				return new HelperResponse
				{
					Ok = false,
					Op = op,
					Error = "nvapi_unavailable",
					Fail = fail14,
					HelperVersion = HelperVersion
				};
			}
			if (pcmState2.CurrentPcm >= pcmState2.MaxPcm)
			{
				HelperLog.Info($"hwopt: gpu power already at max ({pcmState2.CurrentPcm})");
				return new HelperResponse
				{
					Ok = true,
					Op = op,
					Value = 0,
					HelperVersion = HelperVersion
				};
			}
			GpuPowerService.SetResult setResult2 = GpuPowerService.SetVerified(pcmState2.MaxPcm);
			HelperLog.Info($"hwopt: gpu power cap {pcmState2.CurrentPcm} → {pcmState2.MaxPcm} pcm " + (setResult2.Ok ? $"(ok via {setResult2.Via}, enforced ~{setResult2.AchievedPcm / 1000}%)" : ("(NOT APPLIED — " + setResult2.Fail + ")")));
			return new HelperResponse
			{
				Ok = setResult2.Ok,
				Op = op,
				Value = (setResult2.Ok ? pcmState2.CurrentPcm : 0),
				Via = setResult2.Via,
				Fail = (setResult2.Ok ? null : setResult2.Fail),
				Error = (setResult2.Ok ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_power_get":
		{
			RgbGpuQuiet.Note();
			GpuPowerService.PcmState pcmState = GpuPowerService.ReadPcm(out string fail13);
			if ((object)pcmState != null)
			{
				return new HelperResponse
				{
					Ok = true,
					Op = op,
					Value = pcmState.CurrentPcm,
					PowerMinPcm = pcmState.MinPcm,
					PowerDefaultPcm = pcmState.DefaultPcm,
					PowerMaxPcm = pcmState.MaxPcm,
					HelperVersion = HelperVersion
				};
			}
			return new HelperResponse
			{
				Ok = false,
				Op = op,
				Error = "nvapi_unavailable",
				Fail = fail13,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_power_set":
		{
			RgbGpuQuiet.Note();
			int? value = req.Value;
			if (value.HasValue)
			{
				int valueOrDefault6 = value.GetValueOrDefault();
				GpuPowerService.SetResult setResult = GpuPowerService.SetVerified(valueOrDefault6);
				HelperLog.Info($"hwopt: gpu power cap set {valueOrDefault6} pcm " + (setResult.Ok ? $"(ok via {setResult.Via}, enforced ~{setResult.AchievedPcm / 1000}%)" : ("(NOT APPLIED — " + setResult.Fail + ")")));
				return new HelperResponse
				{
					Ok = setResult.Ok,
					Op = op,
					Value = setResult.AchievedPcm,
					Via = setResult.Via,
					Fail = (setResult.Ok ? null : setResult.Fail),
					Error = (setResult.Ok ? null : "set_failed"),
					HelperVersion = HelperVersion
				};
			}
			return new HelperResponse
			{
				Ok = false,
				Op = op,
				Error = "set_failed",
				Fail = "no value",
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_clock_get":
		{
			RgbGpuQuiet.Note();
			int? physicalGpuCount2 = null;
			string fail8 = null;
			if (string.Equals(req.Arg, "owned_recovery", StringComparison.Ordinal))
			{
				physicalGpuCount2 = GpuClockEngine.PhysicalGpuCountForRecovery(out string fail9);
				if (fail9.Length > 0)
				{
					fail8 = fail9;
				}
			}
			GpuClockEngine.ClockState clockState2 = GpuClockEngine.ReadBestEx(0, out string via5, out string fail10);
			if ((object)clockState2 == null)
			{
				HelperLog.Info("hwopt: gpu clock read failed — " + fail10);
				return new HelperResponse
				{
					Ok = false,
					Op = op,
					Error = "nvapi_unavailable",
					Fail = fail10,
					Via = via5,
					PhysicalGpuCount = physicalGpuCount2,
					HelperVersion = HelperVersion
				};
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Value = clockState2.DeltaKhz,
				Supported = clockState2.Editable,
				ClockMinKhz = clockState2.MinKhz,
				ClockMaxKhz = clockState2.MaxKhz,
				Via = via5,
				Fail = fail8,
				PhysicalGpuCount = physicalGpuCount2,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_clock_set":
		{
			RgbGpuQuiet.Note();
			string via2 = GpuClockEngine.ProviderName(0);
			string fail2 = "";
			int? value = req.Value;
			int num3;
			if (value.HasValue)
			{
				int valueOrDefault2 = value.GetValueOrDefault();
				num3 = (GpuClockEngine.SetBest(valueOrDefault2, 0, out via2, out fail2) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			bool flag2 = (byte)num3 != 0;
			HelperLog.Info($"hwopt: gpu clock offset set to {req.Value} kHz ({(flag2 ? "ok" : "failed")}, via {via2})" + ((flag2 || fail2.Length == 0) ? "" : (" — " + fail2)));
			return new HelperResponse
			{
				Ok = flag2,
				Op = op,
				Error = (flag2 ? null : "set_failed"),
				Fail = (flag2 ? null : ((fail2.Length > 0) ? fail2 : "no evidence")),
				Via = via2,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_lock_set":
		{
			RgbGpuQuiet.Note();
			int usedMin = 0;
			int usedMax = 0;
			int? value = req.Value;
			int num11;
			if (value.HasValue)
			{
				int valueOrDefault8 = value.GetValueOrDefault();
				num11 = (GpuLockEngine.SetLockedForTune(valueOrDefault8, out usedMin, out usedMax) ? 1 : 0);
			}
			else
			{
				num11 = 0;
			}
			bool flag24 = (byte)num11 != 0;
			HelperLog.Info($"hwopt: gpu locked clock set to [{usedMin}..{usedMax}] MHz (asked {req.Value}) ({(flag24 ? "ok" : "failed")})" + (flag24 ? "" : (" — " + (GpuLockEngine.LastFail ?? "no evidence"))));
			return new HelperResponse
			{
				Ok = flag24,
				Op = op,
				Error = (flag24 ? null : "set_failed"),
				ClockMinKhz = usedMin,
				ClockMaxKhz = usedMax,
				Fail = (flag24 ? null : GpuLockEngine.LastFail),
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_lock_reset":
		{
			RgbGpuQuiet.Note();
			bool flag18 = GpuLockEngine.Reset();
			HelperLog.Info("hwopt: gpu locked clock reset (" + (flag18 ? "ok" : "failed") + ")" + (flag18 ? "" : (" — " + (GpuLockEngine.LastFail ?? "no evidence"))));
			return new HelperResponse
			{
				Ok = flag18,
				Op = op,
				Error = (flag18 ? null : "set_failed"),
				Fail = (flag18 ? null : GpuLockEngine.LastFail),
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_memclock_get":
		{
			RgbGpuQuiet.Note();
			bool flag11 = string.Equals(req.Arg, "owned_recovery", StringComparison.Ordinal);
			int? physicalGpuCount = null;
			string fail4 = null;
			if (flag11)
			{
				physicalGpuCount = GpuClockEngine.PhysicalGpuCountForRecovery(out string fail5);
				if (fail5.Length > 0)
				{
					fail4 = fail5;
				}
			}
			GpuClockEngine.ClockState clockState = GpuClockEngine.ReadBestEx(4, out string via4, out string fail6);
			if ((object)clockState == null)
			{
				HelperLog.Info("hwopt: gpu mem clock read failed — " + fail6);
				return new HelperResponse
				{
					Ok = false,
					Op = op,
					Error = "nvapi_unavailable",
					Fail = fail6,
					Via = via4,
					PhysicalGpuCount = physicalGpuCount,
					HelperVersion = HelperVersion
				};
			}
			int? clockMaxHwKhz = null;
			if (!flag11)
			{
				clockMaxHwKhz = NvmlProbeEngine.MaxClockKhz(4, out string fail7);
				if (!clockMaxHwKhz.HasValue)
				{
					HelperLog.Info("hwopt: factory max mem clock unavailable — " + fail7);
				}
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Value = clockState.DeltaKhz,
				Supported = clockState.Editable,
				ClockMinKhz = clockState.MinKhz,
				ClockMaxKhz = clockState.MaxKhz,
				ClockMaxHwKhz = clockMaxHwKhz,
				Via = via4,
				Fail = fail4,
				PhysicalGpuCount = physicalGpuCount,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_memclock_set":
		{
			RgbGpuQuiet.Note();
			string via3 = GpuClockEngine.ProviderName(4);
			string fail3 = "";
			int? value = req.Value;
			int num4;
			if (value.HasValue)
			{
				int valueOrDefault3 = value.GetValueOrDefault();
				num4 = (GpuClockEngine.SetBest(valueOrDefault3, 4, out via3, out fail3) ? 1 : 0);
			}
			else
			{
				num4 = 0;
			}
			bool flag4 = (byte)num4 != 0;
			HelperLog.Info($"hwopt: gpu mem clock offset set to {req.Value} kHz ({(flag4 ? "ok" : "failed")}, via {GpuClockEngine.ProviderName(4)})");
			return new HelperResponse
			{
				Ok = flag4,
				Op = op,
				Error = (flag4 ? null : "set_failed"),
				Fail = (flag4 ? null : fail3),
				Via = via3,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_throttle_get":
		{
			RgbGpuQuiet.Note();
			ulong? num2 = NvmlClockEngine.ReadThrottleReasons(out string via, out string fail);
			if (num2.HasValue)
			{
				ulong valueOrDefault = num2.GetValueOrDefault();
				return new HelperResponse
				{
					Ok = true,
					Op = op,
					Reasons = valueOrDefault,
					Via = via,
					HelperVersion = HelperVersion
				};
			}
			return new HelperResponse
			{
				Ok = false,
				Op = op,
				Error = "nvml_unavailable",
				Fail = fail,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_fan_set":
		{
			RgbGpuQuiet.Note();
			int? value = req.Value;
			int num13;
			if (value.HasValue)
			{
				int valueOrDefault9 = value.GetValueOrDefault();
				num13 = (GpuFanEngine.SetPercent(valueOrDefault9) ? 1 : 0);
			}
			else
			{
				num13 = 0;
			}
			bool flag29 = (byte)num13 != 0;
			if (!flag29)
			{
				HelperLog.Info($"hwopt: gpu fan set to {req.Value}% failed");
			}
			else
			{
				NoteFanSet();
			}
			return new HelperResponse
			{
				Ok = flag29,
				Op = op,
				Error = (flag29 ? null : "set_failed"),
				Via = GpuFanEngine.LastVia,
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_fan_reset":
		{
			RgbGpuQuiet.Note();
			bool flag26 = GpuFanEngine.Reset();
			if (flag26)
			{
				NoteFanReset();
			}
			HelperLog.Info("hwopt: gpu fan reset to auto (" + (flag26 ? "ok" : "failed") + ")");
			return new HelperResponse
			{
				Ok = flag26,
				Op = op,
				Error = (flag26 ? null : "set_failed"),
				HelperVersion = HelperVersion
			};
		}
		case "hw_gpu_fan_get":
		{
			RgbGpuQuiet.Note();
			int? percent = GpuFanEngine.GetPercent();
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				Value = percent,
				Supported = percent.HasValue,
				HelperVersion = HelperVersion
			};
		}
		case "ping_reduce_stop":
		case "ping_reduce_probe":
		case "ping_reduce_start":
		case "ping_reduce_status":
			return PingTunnelEngine.Handle(op, req.Arg);
		case "pingstab_status":
		{
			PingStabEngine instance3 = PingStabEngine.Instance;
			if (instance3 == null)
			{
				return new HelperResponse
				{
					Ok = false,
					Op = op,
					Error = "engine_unavailable",
					HelperVersion = HelperVersion
				};
			}
			instance3.Configure(req.PsEnabled == true, req.PsGameActive == true, req.PsGameName, req.PsGame, req.PsGames, req.PsManualUp ?? 3.0);
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				PingStab = instance3.ToDto(),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_status":
		{
			RgbHost shared8 = RgbHost.Shared;
			if (shared8 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			return new HelperResponse
			{
				Ok = true,
				Op = op,
				RgbStatus = shared8.Status(req.RgbLease),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_apply":
		{
			RgbHost shared7 = RgbHost.Shared;
			if (shared7 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag21 = shared7.Apply(req.RgbScene, out RgbStatusDto status5, out string error15);
			return new HelperResponse
			{
				Ok = flag21,
				Op = op,
				RgbStatus = status5,
				Error = (flag21 ? null : error15),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_lifecycle":
		{
			RgbHost shared6 = RgbHost.Shared;
			if (shared6 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag19 = shared6.Lifecycle(req.Value, req.RgbLease, out RgbStatusDto status4, out string error13);
			return new HelperResponse
			{
				Ok = flag19,
				Op = op,
				RgbStatus = status4,
				Error = (flag19 ? null : error13),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_rescan":
		{
			RgbHost shared5 = RgbHost.Shared;
			if (shared5 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag16 = shared5.Rescan(req.Value, out string error10);
			return new HelperResponse
			{
				Ok = flag16,
				Op = op,
				RgbStatus = shared5.Status(null),
				Error = (flag16 ? null : error10),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_ram_route":
		{
			RgbHost shared4 = RgbHost.Shared;
			if (shared4 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag13 = shared4.SelectRamRoute(req.Value, out RgbStatusDto status3, out string error8);
			return new HelperResponse
			{
				Ok = flag13,
				Op = op,
				RgbStatus = status3,
				Error = (flag13 ? null : error8),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_ram_consent":
		{
			RgbHost shared3 = RgbHost.Shared;
			if (shared3 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag9 = shared3.RamConsent(req.Value, out RgbStatusDto status2, out string error6);
			return new HelperResponse
			{
				Ok = flag9,
				Op = op,
				RgbStatus = status2,
				Error = (flag9 ? null : error6),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_conflict_block":
		{
			RgbHost shared2 = RgbHost.Shared;
			if (shared2 == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag7 = shared2.ConflictBlock(req.Value, out RgbStatusDto status, out string error4);
			return new HelperResponse
			{
				Ok = flag7,
				Op = op,
				RgbStatus = status,
				Error = (flag7 ? null : error4),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_conflict_close":
		{
			RgbHost shared = RgbHost.Shared;
			if (shared == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag3 = shared.ConflictClose(req.Value, out RgbCloseResultDto result, out string error2);
			return new HelperResponse
			{
				Ok = flag3,
				Op = op,
				RgbClose = result,
				Error = (flag3 ? null : error2),
				HelperVersion = HelperVersion
			};
		}
		case "rgb_tl_lcd":
		{
			if (RgbHost.Shared == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool ok = TlLcd.Value.Handle(req.TlLcd, out TlLcdDto dto2, out string error);
			return new HelperResponse
			{
				Ok = ok,
				Op = op,
				TlLcd = dto2,
				Error = error,
				HelperVersion = HelperVersion
			};
		}
		case "rgb_lcd":
		{
			if (RgbHost.Shared == null)
			{
				return Fail(op, "rgb_unavailable");
			}
			bool flag = Lcd.Value.Handle(req.RgbLcd, out RgbLcdDto dto, out string err);
			return new HelperResponse
			{
				Ok = flag,
				Op = op,
				RgbLcd = dto,
				Error = (flag ? null : err),
				HelperVersion = HelperVersion
			};
		}
		default:
			{
				return Fail(op, "unknown_op");
			}
			IL_16d6:
			tuple15 = NetUsageStore.Query(tier, item, item2);
			item3 = tuple15.Apps;
			item4 = tuple15.Series;
			helperResponse2 = new HelperResponse
			{
				Ok = true,
				Op = op,
				Tracking = (instance2?.Running ?? false)
			};
			if (instance2 == null || !instance2.Running)
			{
				string text6 = instance2?.LastError;
				error16 = ((text6 != null && text6.Length > 0) ? text6 : "not_tracking");
			}
			else
			{
				error16 = null;
			}
			helperResponse2.Error = (string?)error16;
			helperResponse2.Usage = item3.Select((NetUsageStore.AppRow a) => new NetUsageAppDto
			{
				Key = a.AppKey,
				Name = a.Name,
				Exe = a.Exe,
				Publisher = a.Publisher,
				Up = a.Up,
				Down = a.Down,
				Via = a.Via
			}).ToList();
			helperResponse2.Series = item4.Select((NetUsageStore.SeriesPoint s) => new NetUsagePointDto
			{
				Bucket = s.Bucket,
				Up = s.Up,
				Down = s.Down
			}).ToList();
			helperResponse2.First = SafeFirstBucket();
			helperResponse2.HelperVersion = HelperVersion;
			return helperResponse2;
		}
	}

	private static HelperResponse Fail(string? op, string error)
	{
		return new HelperResponse
		{
			Ok = false,
			Op = op,
			Error = error,
			HelperVersion = HelperVersion
		};
	}
}
