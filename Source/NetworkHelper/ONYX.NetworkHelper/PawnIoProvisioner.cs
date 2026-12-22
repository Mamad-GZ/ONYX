using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;
using Microsoft.Win32;
using ONYX.App;

namespace ONYX.NetworkHelper;

[SupportedOSPlatform("windows")]
internal static class PawnIoProvisioner
{
	private struct SERVICE_STATUS
	{
		public uint dwServiceType;

		public uint dwCurrentState;

		public uint dwControlsAccepted;

		public uint dwWin32ExitCode;

		public uint dwServiceSpecificExitCode;

		public uint dwCheckPoint;

		public uint dwWaitHint;
	}

	private static readonly Version BundledVersion = new Version(2, 2, 0);

	private const string SetupFileName = "PawnIO_setup.exe";

	private const string LegacyRing0Service = "R0ONYX_NetworkHelper";

	private const int ErrorSuccessRebootRequired = 3010;

	private const int ErrorAlreadyExists = 183;

	private const string DriverService = "PawnIO";

	public static void EnsureAtBoot()
	{
		CleanupLegacyWinRing0();
		InstallOrUpgradePawnIo();
	}

	private static void CleanupLegacyWinRing0()
	{
		bool retryAfterStop = RemoveLegacyService();
		try
		{
		}
		catch
		{
		}
	}

	private static bool RemoveLegacyService()
	{
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		try
		{
			num = OpenSCManager(null, null, 1u);
			if (num == IntPtr.Zero)
			{
				return false;
			}
			num2 = OpenService(num, "R0ONYX_NetworkHelper", 65572u);
			if (num2 == IntPtr.Zero)
			{
				return false;
			}
			bool flag = false;
			SERVICE_STATUS status = default;
			if (QueryServiceStatus(num2, ref status) && status.dwCurrentState != 1)
			{
				flag = ControlService(num2, 1u, ref status);
				Thread.Sleep(500);
			}
			bool flag2 = DeleteService(num2);
			HelperLog.Info($"winring0 legacy: service '{"R0ONYX_NetworkHelper"}' found → stop={(flag ? "sent" : "n/a")} delete={(flag2 ? "ok" : $"failed (err={Marshal.GetLastWin32Error()})")}");
			return true;
		}
		catch (Exception ex)
		{
			HelperLog.Warn("winring0 legacy: service cleanup failed: " + ex.Message);
			return false;
		}
		finally
		{
			if (num2 != IntPtr.Zero)
			{
				CloseServiceHandle(num2);
			}
			if (num != IntPtr.Zero)
			{
				CloseServiceHandle(num);
			}
		}
	}


	private static void InstallOrUpgradePawnIo()
	{
		Version version = ReadInstalledVersion();
		string text = DriverState();
		if ((object)version != null && version >= BundledVersion && text == "running")
		{
			HelperLog.Info($"pawnio: present v{version} — ok (driver running)");
			return;
		}
		string text2 = Path.Combine(AppContext.BaseDirectory, "PawnIO_setup.exe");
		if (!File.Exists(text2))
		{
			HelperLog.Warn($"pawnio: {(((object)version == null) ? "not installed" : $"v{version}")} driver={text} and bundled setup missing — cpu msr sensors and ram lighting stay unavailable");
			return;
		}
		if ((object)version != null && version >= BundledVersion)
		{
			if (RepairAlreadyTried())
			{
				HelperLog.Warn($"pawnio: present v{version} but driver={text}; repair already tried for this helper version");
				return;
			}
			HelperLog.Info($"pawnio: present v{version} but driver={text} → reinstall (silent)");
			MarkRepairTried();
			int num = RunSetup(text2, "-uninstall -silent", "uninstall");
			if ((num == 0 || num == 3010) ? true : false)
			{
				Report(RunSetup(text2, "-install -silent", "install"));
			}
			return;
		}
		HelperLog.Info($"pawnio: {(((object)version == null) ? "not installed" : $"upgrading v{version}")} driver={text} → running setup v{BundledVersion} (silent)");
		int num2 = RunSetup(text2, "-install -silent", "install");
		if (num2 == 183 && (object)version != null)
		{
			HelperLog.Info($"pawnio: setup refuses to install over v{version} → uninstall first");
			int num3 = RunSetup(text2, "-uninstall -silent", "uninstall");
			if ((num3 != 0 && num3 != 3010) || 1 == 0)
			{
				HelperLog.Warn($"pawnio: uninstall of v{version} exited with {num3}");
				return;
			}
			num2 = RunSetup(text2, "-install -silent", "install");
		}
		Report(num2);
	}

	private static void Report(int rc)
	{
		switch (rc)
		{
		case 0:
			HelperLog.Info($"pawnio: installed v{BundledVersion} driver={DriverState()}");
			break;
		case 3010:
			HelperLog.Info("pawnio: installed; windows restart required before cpu sensors and ram lighting appear");
			break;
		default:
			HelperLog.Warn($"pawnio: setup exited with {rc}");
			break;
		case int.MinValue:
			break;
		}
	}

	private static int RunSetup(string setup, string args, string what)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = setup,
				Arguments = args,
				UseShellExecute = false,
				CreateNoWindow = true,
				WorkingDirectory = AppContext.BaseDirectory
			});
			if (process == null)
			{
				HelperLog.Warn("pawnio: " + what + " process failed to start");
				return int.MinValue;
			}
			if (!process.WaitForExit(60000))
			{
				try
				{
					process.Kill(entireProcessTree: true);
				}
				catch
				{
				}
				HelperLog.Warn("pawnio: " + what + " timed out after 60s; killed — will retry next boot");
				return int.MinValue;
			}
			return process.ExitCode;
		}
		catch (Exception ex)
		{
			HelperLog.Error("pawnio: " + what + " run failed", ex);
			return int.MinValue;
		}
	}

	private static string RepairMarkerPath()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, "pawnio_repair.txt");
	}

	private static string HelperVersion()
	{
		return typeof(PawnIoProvisioner).Assembly.GetName().Version?.ToString() ?? "?";
	}

	private static bool RepairAlreadyTried()
	{
		try
		{
			return File.Exists(RepairMarkerPath()) && File.ReadAllText(RepairMarkerPath()).Trim() == HelperVersion();
		}
		catch
		{
			return false;
		}
	}

	private static void MarkRepairTried()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(RepairMarkerPath()));
			File.WriteAllText(RepairMarkerPath(), HelperVersion());
		}
		catch
		{
		}
	}

	internal static string DriverState()
	{
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		try
		{
			num = OpenSCManager(null, null, 1u);
			if (num == IntPtr.Zero)
			{
				return "error";
			}
			num2 = OpenService(num, "PawnIO", 4u);
			if (num2 == IntPtr.Zero)
			{
				return "missing";
			}
			SERVICE_STATUS status = default;
			if (!QueryServiceStatus(num2, ref status))
			{
				return "error";
			}
			return (status.dwCurrentState == 4) ? "running" : ("state" + status.dwCurrentState);
		}
		catch
		{
			return "error";
		}
		finally
		{
			if (num2 != IntPtr.Zero)
			{
				CloseServiceHandle(num2);
			}
			if (num != IntPtr.Zero)
			{
				CloseServiceHandle(num);
			}
		}
	}

	private static Version? ReadInstalledVersion()
	{
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry64,
			RegistryView.Registry32
		};
		foreach (RegistryView view in array)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PawnIO");
				if (registryKey2?.GetValue("DisplayVersion") is string text && Version.TryParse(text.Trim(), out Version result))
				{
					return result;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenSCManagerW", SetLastError = true)]
	private static extern nint OpenSCManager(string? machine, string? database, uint access);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenServiceW", SetLastError = true)]
	private static extern nint OpenService(nint scm, string name, uint access);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool QueryServiceStatus(nint svc, ref SERVICE_STATUS status);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool ControlService(nint svc, uint control, ref SERVICE_STATUS status);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool DeleteService(nint svc);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool CloseServiceHandle(nint handle);
}
