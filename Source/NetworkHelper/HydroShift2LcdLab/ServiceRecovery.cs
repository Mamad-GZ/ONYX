using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace ONYX.HydroShift2LcdLab;

internal static class ServiceRecovery
{
	private sealed class HeldMutex : IDisposable
	{
		private Mutex mutex;

		internal HeldMutex(Mutex value)
		{
			mutex = value;
		}

		public void Dispose()
		{
			if (mutex != null)
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
				mutex = null;
			}
		}
	}

	internal const string WatchdogArgument = "--service-recovery";

	internal const int MaximumJournalBytes = 65536;

	internal const int WatchdogReadyTimeoutMilliseconds = 5000;

	internal const string RecordSchema = "onyx-h2-service-recovery-v1";

	private const string GlobalMutexName = "Global\\OnyxHydroShift2Lab.ServiceRecovery.Reservation.v1";

	private const string RecoveryFolder = "OnyxHydroShift2LabRecovery";

	private const string ReadyPrefix = "Global\\OnyxHydroShift2Lab.ServiceRecovery.Ready.";

	private static readonly object WatchdogsLock = new object();

	private static readonly List<Process> Watchdogs = new List<Process>();

	private static readonly SecurityIdentifier Administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);

	private static readonly SecurityIdentifier SystemAccount = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);

	private static string RootPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "OnyxHydroShift2LabRecovery");

	internal static bool IsWatchdogCommand(string[] args)
	{
		if (args != null && args.Length != 0)
		{
			return args[0] == "--service-recovery";
		}
		return false;
	}

	internal static bool TryParseWatchdogArguments(string[] args, out string sessionId, out int ownerPid, out long ownerStartTicks)
	{
		sessionId = null;
		ownerPid = 0;
		ownerStartTicks = 0L;
		if (args == null || args.Length != 4 || args[0] != "--service-recovery" || !IsSessionId(args[1]) || !int.TryParse(args[2], NumberStyles.None, CultureInfo.InvariantCulture, out ownerPid) || ownerPid <= 0 || !long.TryParse(args[3], NumberStyles.None, CultureInfo.InvariantCulture, out ownerStartTicks) || ownerStartTicks <= 0 || ownerStartTicks > DateTime.MaxValue.Ticks)
		{
			return false;
		}
		sessionId = args[1];
		return true;
	}

	internal static bool IsSessionId(string value)
	{
		if (value != null && value.Length == 32 && Guid.TryParseExact(value, "N", out var result) && result != Guid.Empty)
		{
			return result.ToString("N") == value;
		}
		return false;
	}

	internal static void ValidateRecord(ServiceRecoveryRecord record, string expectedSessionId)
	{
		if (record == null || record.Schema != "onyx-h2-service-recovery-v1" || !IsSessionId(record.SessionId) || record.SessionId != expectedSessionId || record.OwnerProcessId <= 0 || record.OwnerStartUtcTicks <= 0 || record.OwnerStartUtcTicks > DateTime.MaxValue.Ticks)
		{
			throw new InvalidDataException("recovery_journal_invalid");
		}
		if (record.Journal != null)
		{
			ServicePolicy.ValidateJournal(record.Journal);
			if (record.Journal.SessionId != record.SessionId)
			{
				throw new InvalidDataException("recovery_session_mismatch");
			}
		}
	}

	internal static string SerializeRecord(ServiceRecoveryRecord record)
	{
		ValidateRecord(record, record.SessionId);
		string text = Serializer().Serialize(record);
		if (Encoding.UTF8.GetByteCount(text) > 65536)
		{
			throw new InvalidDataException("recovery_journal_too_large");
		}
		return text;
	}

	internal static ServiceRecoveryRecord ParseRecord(string text, string expectedSessionId)
	{
		if (text == null || Encoding.UTF8.GetByteCount(text) > 65536)
		{
			throw new InvalidDataException("recovery_journal_too_large");
		}
		ServiceRecoveryRecord? serviceRecoveryRecord = Serializer().Deserialize<ServiceRecoveryRecord>(text);
		ValidateRecord(serviceRecoveryRecord, expectedSessionId);
		return serviceRecoveryRecord;
	}

	private static JsonSerializerAdapter Serializer()
	{
		return new JsonSerializerAdapter
		{
			MaxJsonLength = 65536,
			RecursionLimit = 16
		};
	}

	internal static bool TryBegin(out ServiceRecoveryLease lease, out string code)
	{
		lease = null;
		code = "recovery_store_unavailable";
		if (!ElevationSupport.IsElevated())
		{
			code = "administrator_required";
			return false;
		}
		try
		{
			using (AcquireMutex("Global\\OnyxHydroShift2Lab.ServiceRecovery.Reservation.v1"))
			{
				EnsureRoot();
				if (Directory.EnumerateFiles(RootPath, "*.json", SearchOption.TopDirectoryOnly).Any())
				{
					code = "service_recovery_pending";
					return false;
				}
				using Process process = Process.GetCurrentProcess();
				ServiceRecoveryRecord record = new ServiceRecoveryRecord
				{
					SessionId = Guid.NewGuid().ToString("N"),
					OwnerProcessId = process.Id,
					OwnerStartUtcTicks = process.StartTime.ToUniversalTime().Ticks
				};
				WriteRecord(record);
				lease = new ServiceRecoveryLease(record, armWatchdog: true);
				code = "recovery_reserved";
				return true;
			}
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static ServiceRecoveryPending[] GetPending()
	{
		try
		{
			try
			{
				File.GetAttributes(RootPath);
			}
			catch (DirectoryNotFoundException)
			{
				return new ServiceRecoveryPending[0];
			}
			catch (FileNotFoundException)
			{
				return new ServiceRecoveryPending[0];
			}
			EnsureRoot();
			string[] files = Directory.GetFiles(RootPath, "*.json", SearchOption.TopDirectoryOnly);
			if (files.Length > 64)
			{
				throw new InvalidDataException();
			}
			List<ServiceRecoveryPending> list = new List<ServiceRecoveryPending>();
			string[] array = files;
			for (int i = 0; i < array.Length; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(array[i]);
				try
				{
					using (AcquireSession(fileNameWithoutExtension))
					{
						if (JournalExists(fileNameWithoutExtension))
						{
							ServiceRecoveryRecord serviceRecoveryRecord = ReadRecord(fileNameWithoutExtension);
							bool flag = OwnerIsAlive(serviceRecoveryRecord, out var unknown);
							list.Add(new ServiceRecoveryPending
							{
								SessionId = fileNameWithoutExtension,
								Journal = serviceRecoveryRecord.Journal,
								OwnerAlive = flag,
								Code = (unknown ? "recovery_owner_unverified" : (flag ? "recovery_owner_active" : "service_recovery_pending"))
							});
						}
					}
				}
				catch (Exception error)
				{
					list.Add(PendingReadFailure(fileNameWithoutExtension, error));
				}
			}
			return list.ToArray();
		}
		catch (Exception)
		{
			return new ServiceRecoveryPending[1]
			{
				new ServiceRecoveryPending
				{
					OwnerAlive = true,
					Code = "recovery_store_unavailable"
				}
			};
		}
	}

	internal static ServiceRecoveryPending PendingReadFailure(string sessionId, Exception error)
	{
		return new ServiceRecoveryPending
		{
			SessionId = (IsSessionId(sessionId) ? sessionId : null),
			OwnerAlive = true,
			Code = ((error is TimeoutException) ? "recovery_lock_busy" : "recovery_journal_invalid")
		};
	}

	internal static ServiceOperationResult RestorePending(string sessionId)
	{
		if (!ElevationSupport.IsElevated())
		{
			return Result(success: false, "administrator_required", null);
		}
		try
		{
			using (AcquireSession(sessionId))
			{
				if (!JournalExists(sessionId))
				{
					return Result(success: true, "services_restored", null);
				}
				ServiceRecoveryRecord serviceRecoveryRecord = ReadRecord(sessionId);
				if (OwnerIsAlive(serviceRecoveryRecord, out var unknown))
				{
					return Result(success: false, unknown ? "recovery_owner_unverified" : "recovery_owner_active", serviceRecoveryRecord.Journal);
				}
				return RestoreRecord(serviceRecoveryRecord);
			}
		}
		catch (TimeoutException)
		{
			return Result(success: false, "recovery_lock_busy", null);
		}
		catch (Exception)
		{
			return Result(success: false, "recovery_restore_failed", null);
		}
	}

	private static ServiceOperationResult RestoreRecord(ServiceRecoveryRecord record)
	{
		if (record.Journal == null || !record.Journal.PendingRecovery)
		{
			DeleteRecord(record.SessionId);
			return Result(success: true, "services_restored", record.Journal);
		}
		using ServiceRecoveryLease serviceRecoveryLease = new ServiceRecoveryLease(record, armWatchdog: false);
		ServiceSession serviceSession = new ServiceSession(new NativeServiceControl(), serviceRecoveryLease, record.Journal);
		ServiceOperationResult serviceOperationResult = serviceSession.Restore();
		if (serviceOperationResult.Success && !serviceSession.Journal.PendingRecovery)
		{
			serviceRecoveryLease.Complete();
		}
		return serviceOperationResult;
	}

	private static ServiceOperationResult Result(bool success, string code, ServiceJournal journal)
	{
		return new ServiceOperationResult
		{
			Success = success,
			Code = code,
			Journal = journal
		};
	}

	internal static int RunWatchdog(string[] args)
	{
		if (!TryParseWatchdogArguments(args, out string sessionId, out int ownerPid, out long ownerStartTicks) || !ElevationSupport.IsElevated())
		{
			return 2;
		}
		Process owner = null;
		try
		{
			ServiceRecoveryRecord serviceRecoveryRecord;
			using (AcquireSession(sessionId))
			{
				serviceRecoveryRecord = ReadRecord(sessionId);
			}
			if (serviceRecoveryRecord.OwnerProcessId != ownerPid || serviceRecoveryRecord.OwnerStartUtcTicks != ownerStartTicks)
			{
				return 2;
			}
			owner = OpenOwner(serviceRecoveryRecord, out var missing);
			return WatchOwner(missing, () =>
			{
				using EventWaitHandle eventWaitHandle = OpenReady(sessionId);
				eventWaitHandle.Set();
			}, () => owner.WaitForExit(1000), () => JournalExists(sessionId), () => RestorePending(sessionId), () =>
			{
				Thread.Sleep(1000);
			});
		}
		catch (Exception)
		{
			return 1;
		}
		finally
		{
			if (owner != null)
			{
				owner.Dispose();
			}
		}
	}

	internal static int WatchOwner(bool alreadyExited, Action signalReady, Func<bool> waitForOwnerExit, Func<bool> journalExists, Func<ServiceOperationResult> restore, Action retryDelay)
	{
		try
		{
			if (!alreadyExited)
			{
				signalReady();
				while (!waitForOwnerExit())
				{
					try
					{
						if (!journalExists())
						{
							return 0;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			for (int i = 0; i < 3; i++)
			{
				try
				{
					if (restore().Success)
					{
						return 0;
					}
				}
				catch (Exception)
				{
				}
				if (i != 2)
				{
					retryDelay();
				}
			}
			return 1;
		}
		catch (Exception)
		{
			return 1;
		}
	}

	private static Process OpenOwner(ServiceRecoveryRecord record, out bool missing)
	{
		missing = false;
		Process process = null;
		try
		{
			process = Process.GetProcessById(record.OwnerProcessId);
			_ = process.Handle;
			if (process.HasExited || process.StartTime.ToUniversalTime().Ticks != record.OwnerStartUtcTicks)
			{
				missing = true;
				process.Dispose();
				return null;
			}
			return process;
		}
		catch (ArgumentException)
		{
			process?.Dispose();
			missing = true;
			return null;
		}
		catch (InvalidOperationException)
		{
			process?.Dispose();
			missing = true;
			return null;
		}
		catch
		{
			process?.Dispose();
			throw;
		}
	}

	private static bool OwnerIsAlive(ServiceRecoveryRecord record, out bool unknown)
	{
		unknown = false;
		try
		{
			bool missing;
			using (OpenOwner(record, out missing))
			{
				return !missing;
			}
		}
		catch (Exception)
		{
			unknown = true;
			return true;
		}
	}

	internal static bool IsOwnWatchdog(int processId)
	{
		lock (WatchdogsLock)
		{
			for (int num = Watchdogs.Count - 1; num >= 0; num--)
			{
				Process process = Watchdogs[num];
				try
				{
					if (!process.HasExited)
					{
						if (process.Id == processId)
						{
							return true;
						}
						continue;
					}
				}
				catch (Exception)
				{
				}
				Watchdogs.RemoveAt(num);
				process.Dispose();
			}
			return false;
		}
	}

	internal static Process ArmWatchdog(ServiceRecoveryRecord record)
	{
		bool created;
		using EventWaitHandle eventWaitHandle = CreateReady(record.SessionId, out created);
		if (!created)
		{
			throw new InvalidOperationException("recovery_handshake_already_exists");
		}
		string processPath = Environment.ProcessPath;
		if (string.IsNullOrWhiteSpace(processPath) || processPath.Length < 4 || !char.IsLetter(processPath[0]) || processPath[1] != ':' || processPath[2] != '\\' || processPath.IndexOf(':', 2) >= 0 || !string.Equals(Path.GetExtension(processPath), ".exe", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("recovery_executable_invalid");
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = processPath;
		processStartInfo.WorkingDirectory = Path.GetDirectoryName(processPath);
		processStartInfo.Arguments = "--service-recovery " + record.SessionId + " " + record.OwnerProcessId.ToString(CultureInfo.InvariantCulture) + " " + record.OwnerStartUtcTicks.ToString(CultureInfo.InvariantCulture);
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		bool flag = (processStartInfo.RedirectStandardError = true);
		bool redirectStandardInput = (processStartInfo.RedirectStandardOutput = flag);
		processStartInfo.RedirectStandardInput = redirectStandardInput;
		Process process = Process.Start(processStartInfo);
		if (process == null)
		{
			throw new InvalidOperationException("recovery_watchdog_launch_failed");
		}
		try
		{
			process.StandardInput.Close();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			_ = process.Handle;
			if (!eventWaitHandle.WaitOne(5000) || process.HasExited)
			{
				throw new InvalidOperationException("recovery_watchdog_not_ready");
			}
			lock (WatchdogsLock)
			{
				Watchdogs.Add(process);
			}
			return process;
		}
		catch
		{
			process.Dispose();
			throw;
		}
	}

	internal static void ReleaseWatchdog(Process process)
	{
		if (process == null)
		{
			return;
		}
		lock (WatchdogsLock)
		{
			ReleaseExitedWatchdog(() => process.HasExited, () =>
			{
				Watchdogs.Remove(process);
				process.Dispose();
			});
		}
	}

	internal static bool ReleaseExitedWatchdog(Func<bool> hasExited, Action release)
	{
		try
		{
			if (!hasExited())
			{
				return false;
			}
		}
		catch (Exception)
		{
			return false;
		}
		release();
		return true;
	}

	internal static IDisposable AcquireSession(string sessionId)
	{
		if (!IsSessionId(sessionId))
		{
			throw new InvalidDataException("recovery_session_invalid");
		}
		return AcquireMutex("Global\\OnyxHydroShift2Lab.ServiceRecovery." + sessionId);
	}

	private static IDisposable AcquireMutex(string name)
	{
		MutexSecurity mutexSecurity = new MutexSecurity();
		mutexSecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		mutexSecurity.SetOwner(Administrators);
		mutexSecurity.AddAccessRule(new MutexAccessRule(Administrators, MutexRights.FullControl, AccessControlType.Allow));
		mutexSecurity.AddAccessRule(new MutexAccessRule(SystemAccount, MutexRights.FullControl, AccessControlType.Allow));
		Mutex mutex = MutexAcl.Create(initiallyOwned: false, name, out var _, mutexSecurity);
		try
		{
			ValidateAcl(mutex.GetAccessControl(), requireProtected: false);
			try
			{
				if (!mutex.WaitOne(5000))
				{
					throw new TimeoutException("recovery_lock_busy");
				}
			}
			catch (AbandonedMutexException)
			{
			}
			return new HeldMutex(mutex);
		}
		catch
		{
			mutex.Dispose();
			throw;
		}
	}

	private static EventWaitHandleSecurity EventSecurity()
	{
		EventWaitHandleSecurity eventWaitHandleSecurity = new EventWaitHandleSecurity();
		eventWaitHandleSecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		eventWaitHandleSecurity.SetOwner(Administrators);
		eventWaitHandleSecurity.AddAccessRule(new EventWaitHandleAccessRule(Administrators, EventWaitHandleRights.FullControl, AccessControlType.Allow));
		eventWaitHandleSecurity.AddAccessRule(new EventWaitHandleAccessRule(SystemAccount, EventWaitHandleRights.FullControl, AccessControlType.Allow));
		return eventWaitHandleSecurity;
	}

	private static EventWaitHandle OpenReady(string sessionId)
	{
		return EventWaitHandleAcl.OpenExisting(ReadyName(sessionId), EventWaitHandleRights.Modify);
	}

	private static EventWaitHandle CreateReady(string sessionId, out bool created)
	{
		return EventWaitHandleAcl.Create(initialState: false, EventResetMode.ManualReset, ReadyName(sessionId), out created, EventSecurity());
	}

	private static void EnsureRoot()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(RootPath);
		if (!directoryInfo.Exists)
		{
			DirectorySecurity directorySecurity = new DirectorySecurity();
			directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
			directorySecurity.SetOwner(Administrators);
			SecurityIdentifier[] array = new SecurityIdentifier[2] { Administrators, SystemAccount };
			foreach (SecurityIdentifier identity in array)
			{
				directorySecurity.AddAccessRule(new FileSystemAccessRule(identity, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			}
			directorySecurity.CreateDirectory(RootPath);
			directoryInfo.Refresh();
		}
		if ((directoryInfo.Attributes & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("recovery_store_reparse_point");
		}
		ValidateAcl(directoryInfo.GetAccessControl());
	}

	internal static void ValidateAcl(CommonObjectSecurity security, bool requireProtected = true)
	{
		IdentityReference owner = security.GetOwner(typeof(SecurityIdentifier));
		if (!owner.Equals(Administrators) && !owner.Equals(SystemAccount))
		{
			throw new InvalidDataException("recovery_store_owner_invalid");
		}
		if (requireProtected && !security.AreAccessRulesProtected)
		{
			throw new InvalidDataException("recovery_store_acl_unprotected");
		}
		foreach (AuthorizationRule accessRule2 in security.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			if (accessRule2 is AccessRule { AccessControlType: AccessControlType.Allow } accessRule && !accessRule.IdentityReference.Equals(Administrators) && !accessRule.IdentityReference.Equals(SystemAccount))
			{
				throw new InvalidDataException("recovery_store_acl_invalid");
			}
		}
	}

	internal static FileSecurity JournalSecurity()
	{
		FileSecurity fileSecurity = new FileSecurity();
		fileSecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		fileSecurity.SetOwner(Administrators);
		fileSecurity.AddAccessRule(new FileSystemAccessRule(Administrators, FileSystemRights.FullControl, AccessControlType.Allow));
		fileSecurity.AddAccessRule(new FileSystemAccessRule(SystemAccount, FileSystemRights.FullControl, AccessControlType.Allow));
		return fileSecurity;
	}

	private static string JournalPath(string sessionId)
	{
		if (!IsSessionId(sessionId))
		{
			throw new InvalidDataException("recovery_session_invalid");
		}
		return Path.Combine(RootPath, sessionId + ".json");
	}

	private static string ReadyName(string sessionId)
	{
		if (!IsSessionId(sessionId))
		{
			throw new InvalidDataException("recovery_session_invalid");
		}
		return "Global\\OnyxHydroShift2Lab.ServiceRecovery.Ready." + sessionId;
	}

	private static bool JournalExists(string sessionId)
	{
		try
		{
			File.GetAttributes(JournalPath(sessionId));
			return true;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (DirectoryNotFoundException)
		{
			return false;
		}
	}

	internal static ServiceRecoveryRecord ReadRecord(string sessionId)
	{
		EnsureRoot();
		string text = JournalPath(sessionId);
		if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("recovery_journal_reparse_point");
		}
		ValidateAcl(new FileInfo(text).GetAccessControl());
		using FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
		if (fileStream.Length > 65536)
		{
			throw new InvalidDataException("recovery_journal_too_large");
		}
		using StreamReader streamReader = new StreamReader(fileStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
		return ParseRecord(streamReader.ReadToEnd(), sessionId);
	}

	internal static void WriteRecord(ServiceRecoveryRecord record)
	{
		EnsureRoot();
		byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(SerializeRecord(record));
		string text = JournalPath(record.SessionId);
		if (File.Exists(text) && (File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("recovery_journal_reparse_point");
		}
		string text2 = Path.Combine(RootPath, record.SessionId + "." + Guid.NewGuid().ToString("N") + ".tmp");
		try
		{
			using (FileStream fileStream = new FileInfo(text2).Create(FileMode.CreateNew, FileSystemRights.Write, FileShare.None, 4096, FileOptions.WriteThrough, JournalSecurity()))
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			if (File.Exists(text))
			{
				File.Replace(text2, text, null);
			}
			else
			{
				File.Move(text2, text);
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	internal static void DeleteRecord(string sessionId)
	{
		EnsureRoot();
		string path = JournalPath(sessionId);
		if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException();
		}
		File.Delete(path);
	}
}
