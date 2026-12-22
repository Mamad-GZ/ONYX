using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class StartupService
{
	private const string RunKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string TaskName = "ONYX";

	public bool Minimized { get; set; } = true;

	private static string ValueName => InstallationIdentity.Current.StartupValue;

	public string? LastError { get; private set; }

	private static string ExecutablePath
	{
		get
		{
			string text = Environment.ProcessPath;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Application.ExecutablePath;
			}
			return LongPath(text ?? string.Empty);
		}
	}

	private static string SchtasksPath => System.IO.Path.Combine(Environment.SystemDirectory, "schtasks.exe");

	public static string LongPath(string path)
	{
		if (string.IsNullOrEmpty(path) || path.IndexOf('~') < 0)
		{
			return path;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			uint longPathName = GetLongPathName(path, stringBuilder, stringBuilder.Capacity);
			if (longPathName > stringBuilder.Capacity)
			{
				stringBuilder = new StringBuilder((int)longPathName);
				longPathName = GetLongPathName(path, stringBuilder, stringBuilder.Capacity);
			}
			return (longPathName != 0 && longPathName <= stringBuilder.Capacity) ? stringBuilder.ToString(0, (int)longPathName) : path;
		}
		catch
		{
			return path;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern uint GetLongPathName(string shortPath, StringBuilder longPath, int bufferSize);

	private static int RunSchtasks(string arguments)
	{
		try
		{
			ProcessStartInfo psi = new ProcessStartInfo(SchtasksPath, arguments);
			psi.UseShellExecute = false;
			psi.CreateNoWindow = true;
			psi.WindowStyle = ProcessWindowStyle.Hidden;
			using Process process = Process.Start(psi);
			if (process == null)
			{
				return -1;
			}
			if (!process.WaitForExit(15000))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				return -1;
			}
			return process.ExitCode;
		}
		catch
		{
			return -1;
		}
	}

	private static void RemoveLegacyRunValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
			if (registryKey != null && registryKey.GetValue(ValueName) != null)
			{
				registryKey.DeleteValue(ValueName, throwOnMissingValue: false);
			}
		}
		catch
		{
		}
	}

	public bool EnableStartup()
	{
		try
		{
			string exe = ExecutablePath;
			if (string.IsNullOrWhiteSpace(exe))
			{
				LastError = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EnL();
				return false;
			}
			RemoveLegacyRunValue();
			string arguments = "/create /f /tn \"" + TaskName + "\" /tr \"\\\"" + exe + "\\\"" + (Minimized ? " --minimized" : "") + "\" /sc ONLOGON /rl HIGHEST";
			int num = RunSchtasks(arguments);
			if (num != 0)
			{
				LastError = "schtasks exit " + num;
				return false;
			}
			LastError = null;
			return true;
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
			return false;
		}
	}

	public void DisableStartup()
	{
		try
		{
			RunSchtasks("/delete /tn \"" + TaskName + "\" /f");
			RemoveLegacyRunValue();
		}
		catch (Exception ex)
		{
			LastError = ex.Message;
		}
	}

	public bool IsStartupEnabled()
	{
		return RunSchtasks("/query /tn \"" + TaskName + "\"") == 0;
	}

	public bool EnsureStartup()
	{
		// Always re-create the logon task: it can exist yet point at a stale path (a
		// removed installed copy, or a moved install). "schtasks /f"
		// overwrites it, re-pointing the task at the currently running executable.
		return EnableStartup();
	}

	public string GetStartupStatus()
	{
		if (IsStartupEnabled())
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Enl();
		}
		if (LastError == null)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EnM();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Enm();
	}
}
