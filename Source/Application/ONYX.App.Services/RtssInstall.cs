using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;
using ONYX.Shared;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

internal static class RtssInstall
{
	internal enum LaunchResult
	{
		AlreadyRunning,
		NotInstalled,
		ByTask,
		Elevated,
		Declined,
		Failed
	}

	private static bool? _osdOn;

	private static long _osdOnAt;

	internal const string DownloadPage = "https://www.guru3d.com/download/rtss-rivatuner-statistics-server-download/";

	public static string? InstallDir()
	{
		string[] array = new string[2]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJQ(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJq()
		};
		foreach (string name in array)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
				if (registryKey?.GetValue(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJR()) is string text && Directory.Exists(text))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static bool? OsdMasterOn()
	{
		bool? flag = RtssHooks.OsdOn();
		if (flag.HasValue)
		{
			return flag.GetValueOrDefault();
		}
		long tickCount = Environment.TickCount64;
		if (_osdOnAt != 0L && tickCount - _osdOnAt < 3000)
		{
			return _osdOn;
		}
		_osdOnAt = tickCount;
		try
		{
			string text = InstallDir();
			string text2 = ((text == null) ? null : Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chr(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJr()));
			_osdOn = ((text2 != null && File.Exists(text2)) ? ParseSharedFlagsBit0(File.ReadAllText(text2)) : null);
		}
		catch
		{
			_osdOn = null;
		}
		return _osdOn;
	}

	internal static bool? ParseSharedFlagsBit0(string ini)
	{
		bool flag = false;
		string[] array = ini.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.StartsWith('['))
			{
				flag = text.Equals(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJS(), StringComparison.OrdinalIgnoreCase);
			}
			else if (flag && text.StartsWith(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJs(), StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text;
				if (!uint.TryParse(text2.Substring(6, text2.Length - 6).Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
				{
					return null;
				}
				return (result & 1) != 0;
			}
		}
		return null;
	}

	public static bool IsRunning(string mapName = "RTSSSharedMemoryV2")
	{
		return (object)RtssOsdClient.Probe(mapName) != null;
	}

	public static bool? OwnStatsOn(string? exe, string? rtssDir = null)
	{
		try
		{
			string text = rtssDir ?? InstallDir();
			if (text == null)
			{
				return null;
			}
			string path = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chr());
			string text2 = null;
			if (exe != null && exe.Length > 0 && Path.GetFileName(exe) == exe)
			{
				string path2 = Path.Combine(path, exe + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJT());
				if (File.Exists(path2))
				{
					text2 = RtssIni.Get(File.ReadAllText(path2, Encoding.Latin1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJU());
				}
			}
			string path3 = Path.Combine(path, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.chS());
			if (text2 == null && File.Exists(path3))
			{
				text2 = RtssIni.Get(File.ReadAllText(path3, Encoding.Latin1), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJt(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJU());
			}
			return (text2 == null) ? null : new bool?(text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
		}
		catch
		{
			return null;
		}
	}

	public static LaunchResult Start()
	{
		if (IsRunning(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx()))
		{
			return LaunchResult.AlreadyRunning;
		}
		string text = InstallDir();
		if (text == null)
		{
			return LaunchResult.NotInstalled;
		}
		string text2 = Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJu());
		if (RunQuiet(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJv(), out var stdout) == 0)
		{
			string text3 = TaskCommandFromXml(stdout);
			if (text3 != null && string.Equals(Path.GetFullPath(text3), Path.GetFullPath(text2), StringComparison.OrdinalIgnoreCase) && RunQuiet(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJV(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJW(), out var _) == 0)
			{
				return LaunchResult.ByTask;
			}
		}
		try
		{
			Process.Start(new ProcessStartInfo(text2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJw())
			{
				UseShellExecute = true,
				WorkingDirectory = text
			});
			return LaunchResult.Elevated;
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
		{
			return LaunchResult.Declined;
		}
		catch
		{
			return LaunchResult.Failed;
		}
	}

	internal static string? TaskCommandFromXml(string xml)
	{
		Match match = Regex.Match(xml, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EJX(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		if (!match.Success)
		{
			return null;
		}
		return Environment.ExpandEnvironmentVariables(match.Groups[1].Value.Trim());
	}

	private static int RunQuiet(string file, string args, out string stdout)
	{
		stdout = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		try
		{
			using Process process = Process.Start(new ProcessStartInfo(file, args)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			});
			if (process == null)
			{
				return -1;
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			if (!process.WaitForExit(8000))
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
			stdout = task.Result;
			return process.ExitCode;
		}
		catch
		{
			return -1;
		}
	}
}
